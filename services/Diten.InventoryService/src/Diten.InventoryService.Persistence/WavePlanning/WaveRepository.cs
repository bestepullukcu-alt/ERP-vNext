using System.Text.RegularExpressions;
using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.WavePlanning;

/// <summary>
/// MOD-0180 waves on MongoDB (the MOD-0181 count-repository pattern). Every query starts from the caller's Tenant + LegalEntity — there is no
/// overload without the scope (AC-3 sabotage: drop the tenant / company predicate → the isolation tests are red). Each command runs in ONE
/// multi-document transaction; every wave write is a compare-and-set on <c>Version</c>; the timeline rows are insert-only; a membership is
/// closed, never deleted; the central audit event is enlisted only when a record changed (pack §8.13). Only the <c>wms_wave_*</c> collections
/// are written here — MOD-0178's are not touched (pack §2.3 rule 2).
/// </summary>
public sealed class WaveRepository : IWaveRepository
{
    private readonly IMongoClient _client;
    private readonly IMongoCollection<Wave> _waves;
    private readonly IMongoCollection<WaveOrder> _orders;
    private readonly IMongoCollection<WaveEvent> _events;
    private readonly IMongoCollection<WaveWarehouseSettings> _settings;
    private readonly IMongoCollection<WaveException> _exceptions;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public WaveRepository(IMongoClient client, IMongoDatabase database, ITenantContext tenant)
    {
        _client = client;
        _waves = database.GetCollection<Wave>(WaveCollections.Waves);
        _orders = database.GetCollection<WaveOrder>(WaveCollections.Orders);
        _events = database.GetCollection<WaveEvent>(WaveCollections.Events);
        _settings = database.GetCollection<WaveWarehouseSettings>(WaveCollections.Settings);
        _exceptions = database.GetCollection<WaveException>(WaveCollections.Exceptions);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _legalEntityId);

    private void Stamp(EntityBase entity)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
    }

    // ── reads ─────────────────────────────────────────────────────────────────────────────────────────────

    public async Task<Wave?> FindAsync(Guid waveId, CancellationToken cancellationToken = default)
        => await _waves.Find(Company<Wave>() & Builders<Wave>.Filter.Eq(x => x.Id, waveId)).FirstOrDefaultAsync(cancellationToken);

    public async Task<Wave?> FindByCreateKeyAsync(Guid createdBy, string idempotencyKey, CancellationToken cancellationToken = default)
        => await _waves.Find(Company<Wave>() & Builders<Wave>.Filter.Eq(x => x.CreatedBy, createdBy)
                             & Builders<Wave>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey)).FirstOrDefaultAsync(cancellationToken);

    public async Task<WavePage> ListAsync(WaveQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<Wave>.Filter;
        var filter = Company<Wave>() & f.Eq(x => x.WarehouseId, query.WarehouseId);
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);
        if (query.WaveType is { } type) filter &= f.Eq(x => x.WaveType, type);
        if (query.Search is not null) filter &= f.Regex(x => x.Number, new BsonRegularExpression(Regex.Escape(query.Search), "i"));
        if (query.CutoffFrom is { } from) filter &= f.Gte(x => x.CutoffAtUtc, from);
        if (query.CutoffTo is { } to) filter &= f.Lte(x => x.CutoffAtUtc, to);

        var total = await _waves.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _waves.Find(filter).Sort(Builders<Wave>.Sort.Ascending(x => x.CutoffAtUtc).Ascending(x => x.Number))
            .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
        return new WavePage(items, total);
    }

    public async Task<IReadOnlyDictionary<Guid, WaveTotals>> TotalsAsync(IReadOnlyCollection<Guid> waveIds, CancellationToken cancellationToken = default)
    {
        if (waveIds.Count == 0) return new Dictionary<Guid, WaveTotals>();
        var active = await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.In(x => x.WaveId, waveIds)
                                        & Builders<WaveOrder>.Filter.Eq(x => x.Active, true)).ToListAsync(cancellationToken);
        return active.GroupBy(o => o.WaveId)
            .ToDictionary(g => g.Key, g => new WaveTotals(g.Count(), g.Sum(o => o.LineCount), g.Sum(o => o.PlannedTaskCount)));
    }

    public async Task<WaveOrderPage> OrdersAsync(Guid waveId, IReadOnlyCollection<WaveOrderState> states, int page, int pageSize,
        CancellationToken cancellationToken = default)
    {
        var filter = Company<WaveOrder>() & Builders<WaveOrder>.Filter.Eq(x => x.WaveId, waveId);
        if (states.Count > 0) filter &= Builders<WaveOrder>.Filter.In(x => x.State, states);
        var total = await _orders.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _orders.Find(filter)
            .Sort(Builders<WaveOrder>.Sort.Ascending(x => x.AddedAt).Ascending(x => x.OutboundNumber).Ascending(x => x.Id))
            .Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync(cancellationToken);
        return new WaveOrderPage(items, total);
    }

    public async Task<IReadOnlyList<WaveOrder>> ActiveOrdersAsync(Guid waveId, CancellationToken cancellationToken = default)
        => await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.Eq(x => x.WaveId, waveId)
                              & Builders<WaveOrder>.Filter.Eq(x => x.Active, true)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WaveOrder>> OrdersInStatesAsync(Guid waveId, IReadOnlyCollection<WaveOrderState> states, CancellationToken cancellationToken = default)
        => await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.Eq(x => x.WaveId, waveId)
                              & Builders<WaveOrder>.Filter.In(x => x.State, states))
            .Sort(Builders<WaveOrder>.Sort.Ascending(x => x.AddedAt).Ascending(x => x.OutboundNumber).Ascending(x => x.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WaveOrder>> MembershipsAsync(Guid waveId, IReadOnlyCollection<Guid> outboundIds, CancellationToken cancellationToken = default)
        => outboundIds.Count == 0
            ? []
            : await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.Eq(x => x.WaveId, waveId)
                                 & Builders<WaveOrder>.Filter.In(x => x.OutboundId, outboundIds))
                .Sort(Builders<WaveOrder>.Sort.Descending(x => x.AddedAt).Descending(x => x.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WaveOrder>> ActiveMembershipsAsync(IReadOnlyCollection<Guid> outboundIds, CancellationToken cancellationToken = default)
        => outboundIds.Count == 0
            ? []
            : await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.In(x => x.OutboundId, outboundIds)
                                 & Builders<WaveOrder>.Filter.Eq(x => x.Active, true)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ActiveOutboundIdsAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.Eq(x => x.WarehouseId, warehouseId)
                              & Builders<WaveOrder>.Filter.Eq(x => x.Active, true)).Project(x => x.OutboundId).ToListAsync(cancellationToken);

    public async Task<long> ReleasingOrderCountAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var releasing = await _waves.Find(Company<Wave>() & Builders<Wave>.Filter.Eq(x => x.WarehouseId, warehouseId)
                                          & Builders<Wave>.Filter.Eq(x => x.Status, WaveStatus.Releasing)).Project(x => x.Id).ToListAsync(cancellationToken);
        if (releasing.Count == 0) return 0;
        return await _orders.CountDocumentsAsync(Company<WaveOrder>() & Builders<WaveOrder>.Filter.In(x => x.WaveId, releasing)
                                                 & Builders<WaveOrder>.Filter.Eq(x => x.State, WaveOrderState.Planned), cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> ReleasingOutboundIdsAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var releasing = await _waves.Find(Company<Wave>() & Builders<Wave>.Filter.Eq(x => x.WarehouseId, warehouseId)
                                          & Builders<Wave>.Filter.Eq(x => x.Status, WaveStatus.Releasing)).Project(x => x.Id).ToListAsync(cancellationToken);
        if (releasing.Count == 0) return [];
        return await _orders.Find(Company<WaveOrder>() & Builders<WaveOrder>.Filter.In(x => x.WaveId, releasing)
                                  & Builders<WaveOrder>.Filter.Eq(x => x.Active, true)).Project(x => x.OutboundId).ToListAsync(cancellationToken);
    }

    public async Task<WaveEvent?> LastSettingsUpdateAsync(Guid settingsId, CancellationToken cancellationToken = default)
        => await _events.Find(Company<WaveEvent>() & Builders<WaveEvent>.Filter.Eq(x => x.WaveId, settingsId)
                              & Builders<WaveEvent>.Filter.Eq(x => x.Stream, WaveEventStream.Settings)
                              & Builders<WaveEvent>.Filter.Eq(x => x.Kind, WaveEventKind.SettingsUpdated))
            .SortByDescending(x => x.Seq).FirstOrDefaultAsync(cancellationToken);

    public async Task<WaveEventPage> EventsAsync(Guid streamId, WaveEventStream stream, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var filter = Company<WaveEvent>() & Builders<WaveEvent>.Filter.Eq(x => x.WaveId, streamId) & Builders<WaveEvent>.Filter.Eq(x => x.Stream, stream);
        var total = await _events.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _events.Find(filter).SortBy(x => x.Seq).Skip((page - 1) * pageSize).Limit(pageSize).ToListAsync(cancellationToken);
        return new WaveEventPage(items, total);
    }

    public async Task<WaveEvent?> FindKeyEventAsync(Guid streamId, Guid actorUserId, string requestOp, string idempotencyKey,
        CancellationToken cancellationToken = default)
        => await _events.Find(Company<WaveEvent>() & Builders<WaveEvent>.Filter.Eq(x => x.WaveId, streamId)
                              & Builders<WaveEvent>.Filter.Eq(x => x.ActorUserId, actorUserId)
                              & Builders<WaveEvent>.Filter.Eq(x => x.RequestOp, requestOp)
                              & Builders<WaveEvent>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey)).FirstOrDefaultAsync(cancellationToken);

    public async Task<WaveWarehouseSettings?> FindSettingsAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => await _settings.Find(Company<WaveWarehouseSettings>() & Builders<WaveWarehouseSettings>.Filter.Eq(x => x.WarehouseId, warehouseId))
            .FirstOrDefaultAsync(cancellationToken);

    // ── DL-3: the exception queue and the dashboard's counts ──

    public async Task<WaveException?> FindExceptionAsync(Guid exceptionId, CancellationToken cancellationToken = default)
        => await _exceptions.Find(Company<WaveException>() & Builders<WaveException>.Filter.Eq(x => x.Id, exceptionId)).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<WaveException>> WaveExceptionsAsync(Guid waveId, CancellationToken cancellationToken = default)
        => await _exceptions.Find(Company<WaveException>() & Builders<WaveException>.Filter.Eq(x => x.WaveId, waveId)).ToListAsync(cancellationToken);

    public async Task<WaveExceptionPage> ExceptionsAsync(WaveExceptionQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<WaveException>.Filter;
        var filter = Company<WaveException>() & f.Eq(x => x.WarehouseId, query.WarehouseId);
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);
        if (query.Kinds.Count > 0) filter &= f.In(x => x.Kind, query.Kinds);
        if (query.WaveId is { } waveId) filter &= f.Eq(x => x.WaveId, waveId);
        var total = await _exceptions.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var items = await _exceptions.Find(filter).Sort(Builders<WaveException>.Sort.Descending(x => x.DetectedAt).Ascending(x => x.SubjectKey))
            .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
        return new WaveExceptionPage(items, total);
    }

    public async Task<long> OpenExceptionCountAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        var f = Builders<WaveException>.Filter;
        return await _exceptions.CountDocumentsAsync(Company<WaveException>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Eq(x => x.Status, WaveExceptionStatus.Open),
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Wave>> WavesInStatusesAsync(Guid warehouseId, IReadOnlyCollection<WaveStatus> statuses, DateTimeOffset? completedSince = null,
        CancellationToken cancellationToken = default)
    {
        var f = Builders<Wave>.Filter;
        var filter = Company<Wave>() & f.Eq(x => x.WarehouseId, warehouseId) & f.In(x => x.Status, statuses);
        if (completedSince is { } since) filter &= f.Gte(x => x.CompletedAt, since);
        return await _waves.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task<long> ReleasedCountAsync(Guid warehouseId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default)
    {
        var f = Builders<Wave>.Filter;
        return await _waves.CountDocumentsAsync(Company<Wave>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Gte(x => x.ReleasedAt, from) & f.Lt(x => x.ReleasedAt, to),
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Wave>> KpiWavesAsync(Guid warehouseId, WaveType? waveType, DateTimeOffset fromUtc, DateTimeOffset toUtc,
        CancellationToken cancellationToken = default)
    {
        var f = Builders<Wave>.Filter;
        var alive = f.Lt(x => x.ReleasedAt, toUtc) & f.Or(f.Eq(x => x.CompletedAt, null), f.Gte(x => x.CompletedAt, fromUtc));
        var cutoff = f.Gte(x => x.CutoffAtUtc, fromUtc) & f.Lt(x => x.CutoffAtUtc, toUtc);
        var filter = Company<Wave>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Ne(x => x.ReleasedAt, null) & f.Or(alive, cutoff);
        if (waveType is { } type) filter &= f.Eq(x => x.WaveType, type);
        return await _waves.Find(filter).Project<Wave>(Builders<Wave>.Projection.Exclude(x => x.PickPlan).Exclude(x => x.Recalls)).ToListAsync(cancellationToken);
    }

    // ── writes ────────────────────────────────────────────────────────────────────────────────────────────

    public async Task<WaveWriteOutcome> InTransactionAsync(Func<IWaveWriteSession, CancellationToken, Task<WaveWriteOutcome>> work,
        CancellationToken cancellationToken = default)
    {
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        try
        {
            return await session.WithTransactionAsync(
                async (s, ct) =>
                {
                    var outcome = await work(new WriteSession(this, s), ct);
                    // BL-501: the marked command's central-audit event commits with this transaction — and only when it changed a record.
                    if (outcome.Affected > 0) await CentralAuditTransaction.EnlistAsync(s, outcome.EntityId, ct);
                    return outcome;
                },
                new TransactionOptions(ReadConcern.Snapshot, writeConcern: WriteConcern.WMajority),
                cancellationToken);
        }
        catch (MongoWriteException ex) when (UniqueIndexOf(ex.WriteError?.Category, ex.WriteError?.Message) is { } index)
        {
            throw new WaveDuplicateException(index, ex);
        }
        catch (MongoBulkWriteException ex) when (ex.WriteErrors.Select(e => UniqueIndexOf(e.Category, e.Message)).FirstOrDefault(i => i is not null) is { } index)
        {
            throw new WaveDuplicateException(index, ex);
        }
    }

    internal static WaveUniqueIndex? UniqueIndexOf(ServerErrorCategory? category, string? message)
    {
        if (category != ServerErrorCategory.DuplicateKey || message is null) return null;
        if (message.Contains(WaveIndexConfiguration.ActiveOrderIndex, StringComparison.Ordinal)) return WaveUniqueIndex.ActiveOrder;
        if (message.Contains(WaveIndexConfiguration.NumberIndex, StringComparison.Ordinal)) return WaveUniqueIndex.Number;
        if (message.Contains(WaveIndexConfiguration.CreateKeyIndex, StringComparison.Ordinal)) return WaveUniqueIndex.CreateKey;
        if (message.Contains(WaveIndexConfiguration.SettingsWarehouseIndex, StringComparison.Ordinal)) return WaveUniqueIndex.Settings;
        if (message.Contains(WaveIndexConfiguration.ExceptionSubjectIndex, StringComparison.Ordinal)) return WaveUniqueIndex.Exception;
        return message.Contains(WaveIndexConfiguration.EventSeqIndex, StringComparison.Ordinal)
               || message.Contains(WaveIndexConfiguration.EventKeyIndex, StringComparison.Ordinal)
            ? WaveUniqueIndex.Event
            : null;
    }

    private sealed class WriteSession(WaveRepository owner, IClientSessionHandle session) : IWaveWriteSession
    {
        public Task InsertWaveAsync(Wave wave, CancellationToken cancellationToken = default)
        {
            owner.Stamp(wave);
            return owner._waves.InsertOneAsync(session, wave, cancellationToken: cancellationToken);
        }

        public async Task<bool> ReplaceWaveAsync(Wave wave, int expectedVersion, CancellationToken cancellationToken = default)
        {
            owner.Stamp(wave);
            var filter = owner.Company<Wave>() & Builders<Wave>.Filter.Eq(x => x.Id, wave.Id) & Builders<Wave>.Filter.Eq(x => x.Version, expectedVersion);
            var result = await owner._waves.ReplaceOneAsync(session, filter, wave, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertOrdersAsync(IReadOnlyList<WaveOrder> orders, CancellationToken cancellationToken = default)
        {
            if (orders.Count == 0) return Task.CompletedTask;
            foreach (var o in orders) owner.Stamp(o);
            return owner._orders.InsertManyAsync(session, orders, new InsertManyOptions { IsOrdered = true }, cancellationToken);
        }

        public async Task<bool> MarkOrderIssuedAsync(Guid orderId, int expectedVersion, IReadOnlyList<Guid> taskIds, IReadOnlyList<string> taskNumbers,
            DateTimeOffset at, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveOrder>.Filter;
            var filter = owner.Company<WaveOrder>() & f.Eq(x => x.Id, orderId) & f.Eq(x => x.Version, expectedVersion) & f.Eq(x => x.State, WaveOrderState.Planned);
            var update = Builders<WaveOrder>.Update.Set(x => x.State, WaveOrderState.Issued).Set(x => x.IssuedTaskIds, taskIds.ToList())
                .Set(x => x.IssuedTaskNumbers, taskNumbers.ToList()).Set(x => x.IssuedAtUtc, at).Set(x => x.UpdatedAt, at).Inc(x => x.Version, 1);
            var result = await owner._orders.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task<bool> CloseOrderAsync(Guid orderId, int expectedVersion, WaveOrderState from, WaveOrderState to, string? reason, Guid? closedBy,
            DateTimeOffset at, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveOrder>.Filter;
            var filter = owner.Company<WaveOrder>() & f.Eq(x => x.Id, orderId) & f.Eq(x => x.Version, expectedVersion) & f.Eq(x => x.State, from);
            var update = Builders<WaveOrder>.Update.Set(x => x.State, to).Set(x => x.Active, false).Set(x => x.ClosedBy, closedBy).Set(x => x.ClosedAt, at)
                .Set(x => x.CloseReason, reason).Set(x => x.UpdatedAt, at).Inc(x => x.Version, 1);
            var result = await owner._orders.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertEventsAsync(IReadOnlyList<WaveEvent> events, CancellationToken cancellationToken = default)
        {
            if (events.Count == 0) return Task.CompletedTask;
            foreach (var e in events) owner.Stamp(e);
            return owner._events.InsertManyAsync(session, events, new InsertManyOptions { IsOrdered = true }, cancellationToken);
        }

        public async Task MarkOrderMovedAsync(Guid orderId, Guid targetWaveId, DateTimeOffset at, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveOrder>.Filter;
            await owner._orders.UpdateOneAsync(session, owner.Company<WaveOrder>() & f.Eq(x => x.Id, orderId) & f.Eq(x => x.Active, false),
                Builders<WaveOrder>.Update.Set(x => x.MovedToWaveId, targetWaveId).Set(x => x.UpdatedAt, at).Inc(x => x.Version, 1),
                cancellationToken: cancellationToken);
        }

        public Task InsertExceptionsAsync(IReadOnlyList<WaveException> exceptions, CancellationToken cancellationToken = default)
        {
            if (exceptions.Count == 0) return Task.CompletedTask;
            foreach (var e in exceptions) owner.Stamp(e);
            return owner._exceptions.InsertManyAsync(session, exceptions, new InsertManyOptions { IsOrdered = true }, cancellationToken);
        }

        public async Task<bool> CloseExceptionAsync(Guid exceptionId, int expectedVersion, WaveExceptionStatus to, WaveExceptionResolution resolution,
            CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveException>.Filter;
            var filter = owner.Company<WaveException>() & f.Eq(x => x.Id, exceptionId) & f.Eq(x => x.Version, expectedVersion)
                         & f.Eq(x => x.Status, WaveExceptionStatus.Open);
            var update = Builders<WaveException>.Update.Set(x => x.Status, to).Set(x => x.Resolution, resolution).Set(x => x.UpdatedAt, resolution.At)
                .Inc(x => x.Version, 1);
            var result = await owner._exceptions.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertSettingsAsync(WaveWarehouseSettings settings, CancellationToken cancellationToken = default)
        {
            owner.Stamp(settings);
            return owner._settings.InsertOneAsync(session, settings, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateSettingsAsync(WaveWarehouseSettings settings, int expectedVersion, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            var filter = owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.Id, settings.Id) & f.Eq(x => x.Version, expectedVersion);
            // EventSeq is NOT written here: the stream's seq is taken from the stored record (TakeSettingsEventSeqAsync)
            var update = Builders<WaveWarehouseSettings>.Update.Set(x => x.WaveManaged, settings.WaveManaged).Set(x => x.TimeZoneId, settings.TimeZoneId)
                .Set(x => x.RiskMinutesBeforeCutoff, settings.RiskMinutesBeforeCutoff).Set(x => x.RiskProgressPercent, settings.RiskProgressPercent)
                .Set(x => x.PendingTaskMinutes, settings.PendingTaskMinutes).Set(x => x.UpdatedAt, settings.UpdatedAt)
                .Set(x => x.Version, settings.Version);
            var result = await owner._settings.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task<int> TakeSettingsEventSeqAsync(Guid settingsId, int count, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            var after = await owner._settings.FindOneAndUpdateAsync(session, owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.Id, settingsId),
                Builders<WaveWarehouseSettings>.Update.Inc(x => x.EventSeq, count),
                new FindOneAndUpdateOptions<WaveWarehouseSettings> { ReturnDocument = ReturnDocument.After }, cancellationToken);
            return after?.EventSeq ?? throw new InvalidOperationException("The wave setting vanished inside its own transaction.");
        }

        public async Task<bool> PassClosedGateAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            var filter = owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Eq(x => x.WaveManaged, false);
            var result = await owner._settings.UpdateOneAsync(session, filter, Builders<WaveWarehouseSettings>.Update.Inc(x => x.GateSeq, 1),
                cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public async Task<WaveStuckWrite> ApplyStuckDeltaAsync(Guid settingsId, IReadOnlyList<WaveStuckOrder> entering, IReadOnlyCollection<Guid> leaving, int max,
            CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            // read INSIDE the transaction: the delta is applied to the list as it is stored now, not as the round read it earlier
            var current = await owner._settings.Find(session, owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.Id, settingsId)).FirstOrDefaultAsync(cancellationToken);
            if (current is null || current.WaveManaged) return new WaveStuckWrite(false, [], [], current?.PendingReleaseStuck.Count ?? 0);
            var left = current.PendingReleaseStuck.Where(s => leaving.Contains(s.OutboundId)).ToList();
            var list = current.PendingReleaseStuck.Where(s => !leaving.Contains(s.OutboundId)).ToList();
            var entered = new List<WaveStuckOrder>();
            foreach (var order in entering)
            {
                if (list.Count >= max) break;
                if (list.Any(s => s.OutboundId == order.OutboundId)) continue;
                list.Add(order);
                entered.Add(order);
            }

            if (entered.Count == 0 && left.Count == 0) return new WaveStuckWrite(true, [], [], list.Count);
            var written = await owner._settings.UpdateOneAsync(session,
                owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.Id, settingsId) & f.Eq(x => x.WaveManaged, false),
                Builders<WaveWarehouseSettings>.Update.Set(x => x.PendingReleaseStuck, list), cancellationToken: cancellationToken);
            return written.MatchedCount == 1 ? new WaveStuckWrite(true, entered, left, list.Count) : new WaveStuckWrite(false, [], [], current.PendingReleaseStuck.Count);
        }

        public async Task<IReadOnlyList<WaveStuckOrder>> ClearStuckAsync(Guid settingsId, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            var filter = owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.Id, settingsId);
            var current = await owner._settings.Find(session, filter).FirstOrDefaultAsync(cancellationToken);
            if (current is null || current.PendingReleaseStuck.Count == 0) return [];
            await owner._settings.UpdateOneAsync(session, filter, Builders<WaveWarehouseSettings>.Update.Set(x => x.PendingReleaseStuck, new List<WaveStuckOrder>()),
                cancellationToken: cancellationToken);
            return current.PendingReleaseStuck;
        }

        public async Task PassGateAsync(Guid warehouseId, int expectedSettingsVersion, CancellationToken cancellationToken = default)
        {
            var f = Builders<WaveWarehouseSettings>.Filter;
            var filter = owner.Company<WaveWarehouseSettings>() & f.Eq(x => x.WarehouseId, warehouseId) & f.Eq(x => x.WaveManaged, true)
                         & f.Eq(x => x.Version, expectedSettingsVersion);
            var result = await owner._settings.UpdateOneAsync(session, filter, Builders<WaveWarehouseSettings>.Update.Inc(x => x.GateSeq, 1),
                cancellationToken: cancellationToken);
            if (result.MatchedCount != 1) throw new WaveGateClosedException();
        }
    }
}
