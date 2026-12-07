using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// MOD-0182 records on MongoDB (the MOD-0181 / MOD-0180 repository pattern). Every query starts from the caller's Tenant + LegalEntity — there
/// is no overload without the scope (AC-4 sabotage: drop the tenant / company predicate → the isolation tests are red). Multi-document
/// commands run in ONE transaction through <see cref="BarcodeTransactions"/>; scan events and overrides are only inserted; the heartbeat, the
/// PIN counter and the attempt trail are single-document atomic writes outside any transaction. Only the <c>wms_barcode_*</c> collections are
/// written here — no other module's collection is touched (pack §2.3 rule 2). DL-4: label templates (Version CAS; the default handover in
/// the same transaction) and the insert-only print jobs and their PDF files.
/// </summary>
public sealed class BarcodeRepository : IBarcodeRepository
{
    private readonly IMongoClient _client;
    private readonly IMongoCollection<ScanDevice> _devices;
    private readonly IMongoCollection<ScanEvent> _scans;
    private readonly IMongoCollection<ScanOverride> _overrides;
    private readonly IMongoCollection<ScanOverrideAttempt> _attempts;
    private readonly IMongoCollection<SupervisorPin> _pins;
    private readonly IMongoCollection<BarcodeSettings> _settings;
    private readonly IMongoCollection<BarcodeCommandRequest> _requests;
    private readonly IMongoCollection<LabelTemplate> _templates;
    private readonly IMongoCollection<LabelPrintJob> _prints;
    private readonly IMongoCollection<LabelFile> _files;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public BarcodeRepository(IMongoClient client, IMongoDatabase database, ITenantContext tenant)
    {
        _client = client;
        _devices = database.GetCollection<ScanDevice>(BarcodeCollections.Devices);
        _scans = database.GetCollection<ScanEvent>(BarcodeCollections.ScanEvents);
        _overrides = database.GetCollection<ScanOverride>(BarcodeCollections.ScanOverrides);
        _attempts = database.GetCollection<ScanOverrideAttempt>(BarcodeCollections.OverrideAttempts);
        _pins = database.GetCollection<SupervisorPin>(BarcodeCollections.SupervisorPins);
        _settings = database.GetCollection<BarcodeSettings>(BarcodeCollections.Settings);
        _requests = database.GetCollection<BarcodeCommandRequest>(BarcodeCollections.CommandRequests);
        _templates = database.GetCollection<LabelTemplate>(BarcodeCollections.LabelTemplates);
        _prints = database.GetCollection<LabelPrintJob>(BarcodeCollections.LabelPrints);
        _files = database.GetCollection<LabelFile>(BarcodeCollections.LabelFiles);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _legalEntityId)
           & Builders<T>.Filter.Eq(x => x.IsDeleted, false);

    private void Stamp(EntityBase entity)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
    }

    /// <summary>A store that cannot be reached is one failure for the caller (503, nothing written) — never a half answer.</summary>
    private static async Task<T> ReadAsync<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (Exception ex) when (BarcodeStoreFailure.IsUnavailable(ex))
        {
            throw new BarcodeStoreUnavailableException("The barcode store could not be reached.", ex);
        }
    }

    // ── devices ───────────────────────────────────────────────────────────────────────────────────────────

    public Task<ScanDevice?> FindDeviceAsync(Guid deviceId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanDevice?)await _devices.Find(Company<ScanDevice>() & Builders<ScanDevice>.Filter.Eq(x => x.Id, deviceId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<ScanDevice?> FindDeviceByInstallationAsync(string installationId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanDevice?)await _devices
            .Find(Company<ScanDevice>() & Builders<ScanDevice>.Filter.Eq(x => x.InstallationId, installationId)).FirstOrDefaultAsync(cancellationToken));

    public Task<ScanDevice?> FindDeviceByPairingHashAsync(string pairingCodeHash, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanDevice?)await _devices
            .Find(Company<ScanDevice>() & Builders<ScanDevice>.Filter.Eq(x => x.PairingCodeHash, pairingCodeHash)).FirstOrDefaultAsync(cancellationToken));

    public Task<bool> DeviceNameTakenAsync(string name, Guid? exceptDeviceId, CancellationToken cancellationToken = default)
    {
        var f = Builders<ScanDevice>.Filter;
        var filter = Company<ScanDevice>() & f.Eq(x => x.Name, name) & f.Eq(x => x.NameReserved, true);
        if (exceptDeviceId is { } except) filter &= f.Ne(x => x.Id, except);
        return ReadAsync(async () => await _devices.Find(filter).AnyAsync(cancellationToken));
    }

    public Task<ScanDevicePage> ListDevicesAsync(ScanDeviceQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<ScanDevice>.Filter;
        var filter = Company<ScanDevice>();
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);
        if (query.Types.Count > 0) filter &= f.In(x => x.Type, query.Types);
        if (query.WarehouseId is { } warehouseId) filter &= f.Eq(x => x.WarehouseId, warehouseId);
        if (query.Search is not null)
        {
            var pattern = new BsonRegularExpression(Regex.Escape(query.Search), "i");
            filter &= f.Regex(x => x.Name, pattern) | f.Regex(x => x.Number, pattern);
        }

        return ReadAsync(async () =>
        {
            var total = await _devices.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _devices.Find(filter).Sort(Builders<ScanDevice>.Sort.Ascending(x => x.Number))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new ScanDevicePage(items, total);
        });
    }

    public Task<ScanDevice?> TouchDeviceAsync(Guid deviceId, ScanDeviceHeartbeat heartbeat, CancellationToken cancellationToken = default)
    {
        // ONE atomic $set of the heartbeat members; Version is not part of the filter and is not written (pack §8.2, AC-20).
        var update = Builders<ScanDevice>.Update.Set(x => x.LastSeenAt, heartbeat.SeenAt).Set(x => x.LastUserId, heartbeat.UserId)
            .Set(x => x.LastUserName, heartbeat.UserName);
        if (heartbeat.AppVersion is not null) update = update.Set(x => x.AppVersion, heartbeat.AppVersion);
        if (heartbeat.BatteryPercent is { } battery) update = update.Set(x => x.BatteryPercent, battery).Set(x => x.BatteryReportedAt, heartbeat.SeenAt);
        return ReadAsync(async () => (ScanDevice?)await _devices.FindOneAndUpdateAsync(
            Company<ScanDevice>() & Builders<ScanDevice>.Filter.Eq(x => x.Id, deviceId), update,
            new FindOneAndUpdateOptions<ScanDevice> { ReturnDocument = ReturnDocument.After }, cancellationToken));
    }

    // ── scan events (read + insert only) ──────────────────────────────────────────────────────────────────

    public Task<ScanEvent?> FindScanAsync(Guid scanId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanEvent?)await _scans.Find(Company<ScanEvent>() & Builders<ScanEvent>.Filter.Eq(x => x.Id, scanId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<ScanEvent?> FindScanByKeyAsync(Guid userId, string idempotencyKey, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanEvent?)await _scans.Find(Company<ScanEvent>() & Builders<ScanEvent>.Filter.Eq(x => x.UserId, userId)
                                                               & Builders<ScanEvent>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<bool> SessionHasOtherUserAsync(Guid sessionId, Guid userId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => await _scans.Find(Company<ScanEvent>() & Builders<ScanEvent>.Filter.Eq(x => x.SessionId, sessionId)
                                                   & Builders<ScanEvent>.Filter.Ne(x => x.UserId, userId)).AnyAsync(cancellationToken));

    public Task<bool> SerialSeenInSessionAsync(Guid sessionId, string serial, CancellationToken cancellationToken = default)
        => ReadAsync(async () => await _scans.Find(Company<ScanEvent>() & Builders<ScanEvent>.Filter.Eq(x => x.SessionId, sessionId)
                                                   & Builders<ScanEvent>.Filter.Eq(x => x.Parsed.Serial, serial)
                                                   & (Builders<ScanEvent>.Filter.Eq(x => x.Outcome, ScanOutcome.Accepted)
                                                      // r9 F-4 (DL-3): a Count's expired / recalled lot warning is a TAKEN scan — its serial was counted
                                                      | (Builders<ScanEvent>.Filter.Eq(x => x.Outcome, ScanOutcome.Warning)
                                                         & Builders<ScanEvent>.Filter.In(x => x.ReasonCode, CountTakenWarnings)))).AnyAsync(cancellationToken));

    private static readonly string[] CountTakenWarnings = [Domain.Barcode.Rules.ScanReasonCodes.LotExpired, Domain.Barcode.Rules.ScanReasonCodes.LotRecalled];

    public Task<ScanEventPage> ListScansAsync(ScanEventQuery query, CancellationToken cancellationToken = default)
        => ReadAsync(async () =>
        {
            var f = Builders<ScanEvent>.Filter;
            var filter = Company<ScanEvent>() & f.Eq(x => x.WarehouseId, query.WarehouseId) & f.Gte(x => x.ReceivedAt, query.From)
                         & f.Lte(x => x.ReceivedAt, query.To);
            if (query.UserId is { } userId) filter &= f.Eq(x => x.UserId, userId);
            if (query.DeviceId is { } deviceId) filter &= f.Eq(x => x.DeviceId, deviceId);
            if (query.Outcomes.Count > 0) filter &= f.In(x => x.Outcome, query.Outcomes);
            if (query.ContextKinds.Count > 0) filter &= f.In(x => x.Context.Kind, query.ContextKinds);
            if (query.Manual is { } manual) filter &= manual ? f.Eq(x => x.Source, ScanSource.Manual) : f.Ne(x => x.Source, ScanSource.Manual);
            if (query.Overridden is { } overridden)
            {
                // an override is approved at or after its scan was received
                var overriddenIds = await _overrides.Find(Company<ScanOverride>() & Builders<ScanOverride>.Filter.Gte(x => x.ApprovedAt, query.From))
                    .Project(x => x.ScanId).ToListAsync(cancellationToken);
                filter &= overridden ? f.In(x => x.Id, overriddenIds) : f.Nin(x => x.Id, overriddenIds);
            }

            var total = await _scans.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _scans.Find(filter).Sort(Builders<ScanEvent>.Sort.Descending(x => x.ReceivedAt).Descending(x => x.Id))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new ScanEventPage(items, total);
        });

    public Task<ScanEventCounters> CountScansAsync(Guid warehouseId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
        => ReadAsync(async () =>
        {
            var f = Builders<ScanEvent>.Filter;
            var window = Company<ScanEvent>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Gte(x => x.ReceivedAt, from) & f.Lte(x => x.ReceivedAt, to);
            var total = await _scans.CountDocumentsAsync(window, cancellationToken: cancellationToken);
            var manual = await _scans.CountDocumentsAsync(window & f.Eq(x => x.Source, ScanSource.Manual), cancellationToken: cancellationToken);
            var reasons = await _scans.Find(window & f.Eq(x => x.Outcome, ScanOutcome.Rejected)).Project(x => x.ReasonCode).ToListAsync(cancellationToken);
            var top = reasons.Where(r => r is not null).GroupBy(r => r!, StringComparer.Ordinal)
                .OrderByDescending(g => g.Count()).ThenBy(g => g.Key, StringComparer.Ordinal).Select(g => g.Key).FirstOrDefault();
            return new ScanEventCounters(total, reasons.Count, manual, top);
        });

    // ── overrides and attempts ────────────────────────────────────────────────────────────────────────────

    public Task<ScanOverride?> FindOverrideAsync(Guid scanId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ScanOverride?)await _overrides.Find(Company<ScanOverride>() & Builders<ScanOverride>.Filter.Eq(x => x.ScanId, scanId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<IReadOnlyDictionary<Guid, ScanOverride>> OverridesAsync(IReadOnlyCollection<Guid> scanIds, CancellationToken cancellationToken = default)
        => ReadAsync<IReadOnlyDictionary<Guid, ScanOverride>>(async () =>
        {
            if (scanIds.Count == 0) return new Dictionary<Guid, ScanOverride>();
            var found = await _overrides.Find(Company<ScanOverride>() & Builders<ScanOverride>.Filter.In(x => x.ScanId, scanIds)).ToListAsync(cancellationToken);
            return found.ToDictionary(o => o.ScanId);
        });

    public Task<IReadOnlyList<ScanOverrideAttempt>> AttemptsOfScanAsync(Guid scanId, CancellationToken cancellationToken = default)
        => ReadAsync<IReadOnlyList<ScanOverrideAttempt>>(async () => await _attempts
            .Find(Company<ScanOverrideAttempt>() & Builders<ScanOverrideAttempt>.Filter.Eq(x => x.ScanId, scanId))
            .Sort(Builders<ScanOverrideAttempt>.Sort.Ascending(x => x.At).Ascending(x => x.Id)).ToListAsync(cancellationToken));

    public Task<IReadOnlyList<ScanOverrideAttempt>> AttemptsOfDeviceAsync(Guid deviceId, int take, CancellationToken cancellationToken = default)
        => ReadAsync<IReadOnlyList<ScanOverrideAttempt>>(async () => await _attempts
            .Find(Company<ScanOverrideAttempt>() & Builders<ScanOverrideAttempt>.Filter.Eq(x => x.DeviceId, deviceId))
            .Sort(Builders<ScanOverrideAttempt>.Sort.Descending(x => x.At).Descending(x => x.Id)).Limit(take).ToListAsync(cancellationToken));

    public Task<IReadOnlyDictionary<Guid, DateTimeOffset>> LastLockSetAsync(IReadOnlyCollection<Guid> deviceIds, DateTimeOffset since,
        CancellationToken cancellationToken = default)
        => ReadAsync<IReadOnlyDictionary<Guid, DateTimeOffset>>(async () =>
        {
            if (deviceIds.Count == 0) return new Dictionary<Guid, DateTimeOffset>();
            var f = Builders<ScanOverrideAttempt>.Filter;
            var locks = await _attempts.Find(Company<ScanOverrideAttempt>() & f.In(x => x.DeviceId, deviceIds)
                                             & f.Eq(x => x.Result, OverrideAttemptResult.LockSet) & f.Gte(x => x.At, since)).ToListAsync(cancellationToken);
            return locks.GroupBy(a => a.DeviceId).ToDictionary(g => g.Key, g => g.Max(a => a.At));
        });

    public Task InsertAttemptAsync(ScanOverrideAttempt attempt, CancellationToken cancellationToken = default)
    {
        Stamp(attempt);
        return ReadAsync(async () =>
        {
            await _attempts.InsertOneAsync(attempt, cancellationToken: cancellationToken);
            return true;
        });
    }

    // ── supervisor PIN ────────────────────────────────────────────────────────────────────────────────────

    private FilterDefinition<SupervisorPin> PinOf(Guid userId) => Company<SupervisorPin>() & Builders<SupervisorPin>.Filter.Eq(x => x.UserId, userId);

    public Task<SupervisorPin?> FindPinAsync(Guid userId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (SupervisorPin?)await _pins.Find(PinOf(userId)).FirstOrDefaultAsync(cancellationToken));

    public Task<DateTimeOffset?> LastPinLockSetAsync(Guid supervisorUserId, CancellationToken cancellationToken = default)
        => ReadAsync(async () =>
        {
            var f = Builders<ScanOverrideAttempt>.Filter;
            var last = await _attempts
                .Find(Company<ScanOverrideAttempt>() & f.Eq(x => x.SupervisorUserId, supervisorUserId) & f.Eq(x => x.Result, OverrideAttemptResult.LockSet))
                .Sort(Builders<ScanOverrideAttempt>.Sort.Descending(x => x.At).Descending(x => x.Id)).Limit(1).FirstOrDefaultAsync(cancellationToken);
            return last?.LockedUntil;
        });

    /// <summary>Not locked at <paramref name="now"/>: no lock was ever set, or the lock has passed.</summary>
    private static FilterDefinition<SupervisorPin> Unlocked(DateTimeOffset now)
        => Builders<SupervisorPin>.Filter.Eq(x => x.LockedUntil, null) | Builders<SupervisorPin>.Filter.Lte(x => x.LockedUntil, now);

    public Task<int?> ReservePinAttemptAsync(Guid userId, int maxAttempts, DateTimeOffset now, CancellationToken cancellationToken = default)
        => ReadAsync(async () =>
        {
            // ONE conditional atomic $inc — the filter is the gate: not locked AND a try is left. No read-then-write, so N concurrent
            // requests reserve at most maxAttempts tries and each reserved try has its own number (pack §8.5, AC-18; CT FIX-01 O-1).
            var after = await _pins.FindOneAndUpdateAsync(
                PinOf(userId) & Unlocked(now) & Builders<SupervisorPin>.Filter.Lt(x => x.FailedAttempts, maxAttempts),
                Builders<SupervisorPin>.Update.Inc(x => x.FailedAttempts, 1),
                new FindOneAndUpdateOptions<SupervisorPin> { ReturnDocument = ReturnDocument.After }, cancellationToken);
            return after?.FailedAttempts;
        });

    public Task<bool> LockPinAsync(Guid userId, int maxAttempts, DateTimeOffset lockedUntil, CancellationToken cancellationToken = default)
        => ReadAsync(async () =>
        {
            var result = await _pins.UpdateOneAsync(PinOf(userId) & Builders<SupervisorPin>.Filter.Gte(x => x.FailedAttempts, maxAttempts),
                Builders<SupervisorPin>.Update.Set(x => x.LockedUntil, lockedUntil).Set(x => x.FailedAttempts, 0), cancellationToken: cancellationToken);
            return result.ModifiedCount == 1;
        });

    // ── setting and command idempotency ───────────────────────────────────────────────────────────────────

    public Task<BarcodeSettings?> FindSettingsAsync(CancellationToken cancellationToken = default)
        => ReadAsync(async () => (BarcodeSettings?)await _settings.Find(Company<BarcodeSettings>()).FirstOrDefaultAsync(cancellationToken));

    // ── label templates and print jobs (DL-4) ─────────────────────────────────────────────────────────────

    public Task<LabelTemplate?> FindLabelTemplateAsync(Guid templateId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (LabelTemplate?)await _templates.Find(Company<LabelTemplate>() & Builders<LabelTemplate>.Filter.Eq(x => x.Id, templateId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<bool> LabelTemplateNameTakenAsync(string nameNormalized, Guid? exceptTemplateId, CancellationToken cancellationToken = default)
    {
        var f = Builders<LabelTemplate>.Filter;
        var filter = Company<LabelTemplate>() & f.Eq(x => x.NameNormalized, nameNormalized);
        if (exceptTemplateId is { } except) filter &= f.Ne(x => x.Id, except);
        return ReadAsync(async () => await _templates.Find(filter).AnyAsync(cancellationToken));
    }

    public Task<LabelTemplatePage> ListLabelTemplatesAsync(LabelTemplateQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<LabelTemplate>.Filter;
        var filter = Company<LabelTemplate>();
        if (query.Types.Count > 0) filter &= f.In(x => x.LabelType, query.Types);
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);
        if (query.Search is not null) filter &= f.Regex(x => x.Name, new BsonRegularExpression(Regex.Escape(query.Search), "i"));

        return ReadAsync(async () =>
        {
            var total = await _templates.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _templates.Find(filter).Sort(Builders<LabelTemplate>.Sort.Ascending(x => x.LabelType).Ascending(x => x.NameNormalized))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new LabelTemplatePage(items, total);
        });
    }

    public Task<LabelPrintJob?> FindLabelPrintJobAsync(Guid jobId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (LabelPrintJob?)await _prints.Find(Company<LabelPrintJob>() & Builders<LabelPrintJob>.Filter.Eq(x => x.Id, jobId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<LabelPrintJobPage> ListLabelPrintJobsAsync(LabelPrintJobQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<LabelPrintJob>.Filter;
        var filter = Company<LabelPrintJob>();
        if (query.Types.Count > 0) filter &= f.In(x => x.LabelType, query.Types);
        if (query.Reprint is { } reprint) filter &= f.Eq(x => x.IsReprint, reprint);
        if (query.Search is not null)
        {
            var pattern = new BsonRegularExpression(Regex.Escape(query.Search), "i");
            filter &= f.Regex(x => x.Number, pattern) | f.Regex(x => x.TemplateName, pattern);
        }

        return ReadAsync(async () =>
        {
            var total = await _prints.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _prints.Find(filter).Sort(Builders<LabelPrintJob>.Sort.Descending(x => x.CreatedAt).Descending(x => x.Number))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new LabelPrintJobPage(items, total);
        });
    }

    public Task<LabelFile?> FindLabelFileAsync(Guid fileId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (LabelFile?)await _files.Find(Company<LabelFile>() & Builders<LabelFile>.Filter.Eq(x => x.Id, fileId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<BarcodeCommandRequest?> FindRequestAsync(Guid actorUserId, string requestOp, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var f = Builders<BarcodeCommandRequest>.Filter;
        return ReadAsync(async () => (BarcodeCommandRequest?)await _requests
            .Find(Company<BarcodeCommandRequest>() & f.Eq(x => x.ActorUserId, actorUserId) & f.Eq(x => x.RequestOp, requestOp)
                  & f.Eq(x => x.IdempotencyKey, idempotencyKey)).FirstOrDefaultAsync(cancellationToken));
    }

    // ── writes ────────────────────────────────────────────────────────────────────────────────────────────

    public async Task<BarcodeWriteOutcome> InTransactionAsync(Func<IBarcodeWriteSession, CancellationToken, Task<BarcodeWriteOutcome>> work,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await BarcodeTransactions.InTransactionAsync(_client, (session, ct) => work(new WriteSession(this, session), ct), cancellationToken);
        }
        catch (MongoWriteException ex) when (UniqueIndexOf(ex.WriteError?.Category, ex.WriteError?.Message) is { } index)
        {
            throw new BarcodeDuplicateException(index, ex);
        }
        catch (MongoCommandException ex) when (ex.Code == 11000 && UniqueIndexOf(ServerErrorCategory.DuplicateKey, ex.Message) is { } index)
        {
            // a find-and-update that hit a unique index reports the duplicate as a command error
            throw new BarcodeDuplicateException(index, ex);
        }
        catch (MongoBulkWriteException ex) when (ex.WriteErrors.Select(e => UniqueIndexOf(e.Category, e.Message)).FirstOrDefault(i => i is not null) is { } index)
        {
            throw new BarcodeDuplicateException(index, ex);
        }
        catch (Exception ex) when (BarcodeStoreFailure.IsUnavailable(ex))
        {
            throw new BarcodeStoreUnavailableException("The barcode store could not be written.", ex);
        }
    }

    internal static BarcodeUniqueIndex? UniqueIndexOf(ServerErrorCategory? category, string? message)
    {
        if (category != ServerErrorCategory.DuplicateKey || message is null) return null;
        if (message.Contains(BarcodeIndexConfiguration.DeviceNumberIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.DeviceNumber;
        if (message.Contains(BarcodeIndexConfiguration.DeviceInstallationIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.DeviceInstallation;
        if (message.Contains(BarcodeIndexConfiguration.DeviceNameIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.DeviceName;
        if (message.Contains(BarcodeIndexConfiguration.DevicePairingIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.DevicePairingCode;
        if (message.Contains(BarcodeIndexConfiguration.ScanKeyIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.ScanKey;
        if (message.Contains(BarcodeIndexConfiguration.OverrideScanIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.Override;
        if (message.Contains(BarcodeIndexConfiguration.PinUserIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.Pin;
        if (message.Contains(BarcodeIndexConfiguration.SettingsCompanyIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.Settings;
        if (message.Contains(BarcodeIndexConfiguration.CommandRequestIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.CommandRequest;
        if (message.Contains(BarcodeIndexConfiguration.LabelTemplateNameIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.LabelTemplateName;
        if (message.Contains(BarcodeIndexConfiguration.LabelTemplateDefaultIndex, StringComparison.Ordinal)) return BarcodeUniqueIndex.LabelTemplateDefault;
        return message.Contains(BarcodeIndexConfiguration.LabelPrintNumberIndex, StringComparison.Ordinal) ? BarcodeUniqueIndex.LabelPrintNumber : null;
    }

    private sealed class WriteSession(BarcodeRepository owner, IClientSessionHandle session) : IBarcodeWriteSession
    {
        public Task InsertDeviceAsync(ScanDevice device, CancellationToken cancellationToken = default)
        {
            owner.Stamp(device);
            return owner._devices.InsertOneAsync(session, device, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateDeviceAsync(ScanDevice device, int expectedVersion, CancellationToken cancellationToken = default)
        {
            var f = Builders<ScanDevice>.Filter;
            var filter = owner.Company<ScanDevice>() & f.Eq(x => x.Id, device.Id) & f.Eq(x => x.Version, expectedVersion);
            // the device's OWN members only — the heartbeat members are the heartbeat's (a concurrent heartbeat is not overwritten, AC-20)
            var update = Builders<ScanDevice>.Update.Set(x => x.Name, device.Name).Set(x => x.WarehouseId, device.WarehouseId)
                .Set(x => x.WarehouseCode, device.WarehouseCode).Set(x => x.Note, device.Note).Set(x => x.Status, device.Status)
                .Set(x => x.NameReserved, device.NameReserved).Set(x => x.KeyHash, device.KeyHash).Set(x => x.PairingCodeHash, device.PairingCodeHash)
                .Set(x => x.PairingExpiresAt, device.PairingExpiresAt).Set(x => x.PairingIssuedBy, device.PairingIssuedBy)
                .Set(x => x.BlockedReason, device.BlockedReason).Set(x => x.BlockedAt, device.BlockedAt).Set(x => x.BlockedBy, device.BlockedBy)
                .Set(x => x.ActivatedAt, device.ActivatedAt).Set(x => x.ActivatedBy, device.ActivatedBy).Set(x => x.ActivationReason, device.ActivationReason)
                .Set(x => x.UpdatedAt, device.UpdatedAt).Set(x => x.Version, device.Version);
            var result = await owner._devices.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task<ScanDevice?> ConsumePairingAsync(string pairingCodeHash, string installationId, string newKeyHash, DateTimeOffset now,
            CancellationToken cancellationToken = default)
        {
            var f = Builders<ScanDevice>.Filter;
            // the filter IS the single-use rule: the code's hash (cleared by the first use), not expired, the same installation, not blocked
            var filter = owner.Company<ScanDevice>() & f.Eq(x => x.PairingCodeHash, pairingCodeHash) & f.Gt(x => x.PairingExpiresAt, now)
                         & f.Eq(x => x.InstallationId, installationId) & f.Ne(x => x.Status, ScanDeviceStatus.Blocked);
            var update = Builders<ScanDevice>.Update.Set(x => x.KeyHash, newKeyHash).Set(x => x.PairingCodeHash, null)
                .Set(x => x.PairingExpiresAt, null).Set(x => x.PairedAt, now);
            return await owner._devices.FindOneAndUpdateAsync(session, filter, update,
                new FindOneAndUpdateOptions<ScanDevice> { ReturnDocument = ReturnDocument.After }, cancellationToken);
        }

        public Task InsertScanEventAsync(ScanEvent scan, CancellationToken cancellationToken = default)
        {
            owner.Stamp(scan);
            return owner._scans.InsertOneAsync(session, scan, cancellationToken: cancellationToken);
        }

        public Task InsertOverrideAsync(ScanOverride scanOverride, CancellationToken cancellationToken = default)
        {
            owner.Stamp(scanOverride);
            return owner._overrides.InsertOneAsync(session, scanOverride, cancellationToken: cancellationToken);
        }

        public async Task<bool> ClearPinAttemptsIfUnlockedAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken = default)
        {
            var result = await owner._pins.UpdateOneAsync(session, owner.PinOf(userId) & Unlocked(now),
                Builders<SupervisorPin>.Update.Set(x => x.FailedAttempts, 0), cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task SavePinAsync(SupervisorPin pin, CancellationToken cancellationToken = default)
        {
            owner.Stamp(pin);
            var update = Builders<SupervisorPin>.Update.Set(x => x.PinHash, pin.PinHash).Set(x => x.Salt, pin.Salt).Set(x => x.Iterations, pin.Iterations)
                .Set(x => x.SetAt, pin.SetAt).Set(x => x.ExpiresAt, pin.ExpiresAt).Set(x => x.UserName, pin.UserName).Set(x => x.FailedAttempts, 0)
                .Set(x => x.LockedUntil, null).Set(x => x.UpdatedAt, pin.SetAt).Inc(x => x.Version, 1)
                .SetOnInsert(x => x.Id, pin.Id).SetOnInsert(x => x.TenantId, pin.TenantId).SetOnInsert(x => x.LegalEntityId, pin.LegalEntityId)
                .SetOnInsert(x => x.UserId, pin.UserId).SetOnInsert(x => x.CreatedAt, pin.SetAt).SetOnInsert(x => x.IsDeleted, false);
            await owner._pins.UpdateOneAsync(session, owner.PinOf(pin.UserId), update, new UpdateOptions { IsUpsert = true }, cancellationToken);
        }

        public Task InsertSettingsAsync(BarcodeSettings settings, CancellationToken cancellationToken = default)
        {
            owner.Stamp(settings);
            return owner._settings.InsertOneAsync(session, settings, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateSettingsAsync(BarcodeSettings settings, int expectedVersion, CancellationToken cancellationToken = default)
        {
            owner.Stamp(settings);
            var f = Builders<BarcodeSettings>.Filter;
            var filter = owner.Company<BarcodeSettings>() & f.Eq(x => x.Id, settings.Id) & f.Eq(x => x.Version, expectedVersion);
            var result = await owner._settings.ReplaceOneAsync(session, filter, settings, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertRequestAsync(BarcodeCommandRequest request, CancellationToken cancellationToken = default)
        {
            owner.Stamp(request);
            return owner._requests.InsertOneAsync(session, request, cancellationToken: cancellationToken);
        }

        public Task InsertLabelTemplateAsync(LabelTemplate template, CancellationToken cancellationToken = default)
        {
            owner.Stamp(template);
            return owner._templates.InsertOneAsync(session, template, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateLabelTemplateAsync(LabelTemplate template, int expectedVersion, CancellationToken cancellationToken = default)
        {
            var f = Builders<LabelTemplate>.Filter;
            var filter = owner.Company<LabelTemplate>() & f.Eq(x => x.Id, template.Id) & f.Eq(x => x.Version, expectedVersion);
            // the template's own members; the kind, the creator and the creation time are written once
            var update = Builders<LabelTemplate>.Update.Set(x => x.Name, template.Name).Set(x => x.NameNormalized, template.NameNormalized)
                .Set(x => x.Size, template.Size).Set(x => x.HumanReadableFields, template.HumanReadableFields).Set(x => x.IsDefault, template.IsDefault)
                .Set(x => x.Status, template.Status).Set(x => x.Note, template.Note).Set(x => x.UpdatedBy, template.UpdatedBy)
                .Set(x => x.UpdatedAt, template.UpdatedAt).Set(x => x.Version, template.Version);
            var result = await owner._templates.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task<int> ClearLabelDefaultAsync(LabelType type, Guid exceptTemplateId, DateTimeOffset at, Guid by, CancellationToken cancellationToken = default)
        {
            var f = Builders<LabelTemplate>.Filter;
            var filter = owner.Company<LabelTemplate>() & f.Eq(x => x.LabelType, type) & f.Eq(x => x.IsDefault, true) & f.Ne(x => x.Id, exceptTemplateId);
            var update = Builders<LabelTemplate>.Update.Set(x => x.IsDefault, false).Inc(x => x.Version, 1).Set(x => x.UpdatedAt, at).Set(x => x.UpdatedBy, by);
            var result = await owner._templates.UpdateManyAsync(session, filter, update, cancellationToken: cancellationToken);
            return (int)result.ModifiedCount;
        }

        public Task InsertLabelPrintJobAsync(LabelPrintJob job, CancellationToken cancellationToken = default)
        {
            owner.Stamp(job);
            return owner._prints.InsertOneAsync(session, job, cancellationToken: cancellationToken);
        }

        public Task InsertLabelFileAsync(LabelFile file, CancellationToken cancellationToken = default)
        {
            owner.Stamp(file);
            return owner._files.InsertOneAsync(session, file, cancellationToken: cancellationToken);
        }
    }
}

/// <summary>Which exceptions mean "the store did not answer" (503) rather than a rule or a duplicate.</summary>
internal static class BarcodeStoreFailure
{
    public static bool IsUnavailable(Exception ex)
        => ex is TimeoutException or MongoConnectionException or MongoNotPrimaryException or MongoNodeIsRecoveringException
            or MongoExecutionTimeoutException or MongoClientException { InnerException: TimeoutException };
}
