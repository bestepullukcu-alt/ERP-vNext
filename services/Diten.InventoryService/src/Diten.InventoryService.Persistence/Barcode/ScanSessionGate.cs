using System.Globalization;
using System.Reflection;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using Diten.InventoryService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// <see cref="IScanSessionGate"/> on MongoDB (pack §8.7, §4.10; X-2 / X-3). Every read is bound to the caller's Tenant + LegalEntity and is a
/// <c>Find</c> on MOD-0182's own collections — the setting, the session's events (the <c>(TenantId, LegalEntityId, SessionId)</c> partial
/// index), their overrides and the bindings. The ONLY write is the <c>ScanSessionBinding</c> insert, in the caller's transaction (pack §2.3
/// rule 2's one exception). No other module's collection is read or written here.
/// </summary>
public sealed class ScanSessionGate : IScanSessionGate
{
    private readonly IMongoCollection<BarcodeSettings> _settings;
    private readonly IMongoCollection<ScanEvent> _scans;
    private readonly IMongoCollection<ScanOverride> _overrides;
    private readonly IMongoCollection<ScanSessionBinding> _bindings;
    private readonly BarcodeSupport _support;
    private readonly ITenantContext _tenant;
    private ScanSessionClaim? _held;

    public ScanSessionGate(IMongoDatabase database, ITenantContext tenant, BarcodeSupport support)
    {
        _settings = database.GetCollection<BarcodeSettings>(BarcodeCollections.Settings);
        _scans = database.GetCollection<ScanEvent>(BarcodeCollections.ScanEvents);
        _overrides = database.GetCollection<ScanOverride>(BarcodeCollections.ScanOverrides);
        _bindings = database.GetCollection<ScanSessionBinding>(BarcodeCollections.SessionBindings);
        _support = support;
        _tenant = tenant; // read at use: the MOD-0178 engine (and so this gate) is also built in scopes that never confirm (the reconciler)
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenant.TenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _tenant.LegalEntityId)
           & Builders<T>.Filter.Eq(x => x.IsDeleted, false);

    public async Task<ScanGateDecision> CheckAsync(ScanGateRequest request, CancellationToken cancellationToken = default)
    {
        var settings = await _settings.Find(Company<BarcodeSettings>()).FirstOrDefaultAsync(cancellationToken);
        var entry = ScanSessionRules.Entry(BarcodeSettingsRules.IsScanRequired(settings, request.WarehouseId), request.ScanRef);
        switch (entry)
        {
            case ScanGateEntry.Open:
                return ScanGateDecision.Open;
            case ScanGateEntry.Required:
                return Refuse(BarcodeErrorCodes.SessionRequired);
            case ScanGateEntry.Invalid:
                return Refuse(BarcodeErrorCodes.SessionInvalid);
        }

        ScanSessionRules.TryParseSession(request.ScanRef!.Trim(), out var sessionId);
        if (await _bindings.Find(Company<ScanSessionBinding>() & Builders<ScanSessionBinding>.Filter.Eq(x => x.SessionId, sessionId))
                .AnyAsync(cancellationToken))
            return Refuse(BarcodeErrorCodes.SessionConsumed);

        var events = await _scans.Find(Company<ScanEvent>() & Builders<ScanEvent>.Filter.Eq(x => x.SessionId, sessionId)).ToListAsync(cancellationToken);
        var ids = events.Select(e => e.Id).ToList();
        var overrides = ids.Count == 0
            ? new Dictionary<Guid, ScanOverride>()
            : (await _overrides.Find(Company<ScanOverride>() & Builders<ScanOverride>.Filter.In(x => x.ScanId, ids)).ToListAsync(cancellationToken))
            .ToDictionary(o => o.ScanId);

        var target = request.Target;
        var verdict = ScanSessionRules.Evaluate(events, overrides, request.UserId, target.Kind, target.RefId, target.LineRef, target.LocationId,
            _support.Now(), (settings ?? BarcodeSettingsRules.Defaults()).ScanSessionMaxMinutes);
        if (!verdict.IsValid) return Refuse(BarcodeErrorCodes.SessionInvalid);

        var claim = new ScanSessionClaim(sessionId, target, verdict.ScanIds, request.UserId);
        return new ScanGateDecision(true, null, null, claim, verdict.LocationOverride is { } o ? ServerReason(o) : null);
    }

    /// <summary>"Sorumlu onayı — {supervisor}, {approved at, UTC}" in the request's language (pack §8.7; 7 languages; 10..1000).</summary>
    private string ServerReason(ScanOverride o)
    {
        var text = _support.Text("Gate.SupervisorApproval", o.SupervisorName,
            o.ApprovedAt.UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
        return text.Length <= ScanSessionRules.MaxServerReasonLength ? text : text[..ScanSessionRules.MaxServerReasonLength];
    }

    private ScanGateDecision Refuse(string code)
        => new(true, code, _support.Text(code == BarcodeErrorCodes.SessionInvalid ? BarcodeText.ErrorKey(code) + ".Gate" : BarcodeText.ErrorKey(code)), null, null);

    public async Task ConsumeAsync(object callerSession, ScanSessionClaim claim, CancellationToken cancellationToken = default)
    {
        var handle = CallerTransaction.HandleOf(callerSession);
        var binding = new ScanSessionBinding
        {
            Id = Guid.NewGuid(),
            TenantId = _tenant.TenantId,
            LegalEntityId = _tenant.LegalEntityId,
            CreatedAt = _support.Now(),
            SessionId = claim.SessionId,
            Module = claim.Target.Kind is ScanSessionTargetKind.CountEntry or ScanSessionTargetKind.CountFoundLine ? "MOD-0181" : "MOD-0178",
            TargetKind = claim.Target.Kind,
            TargetId = claim.Target.RefId,
            LineRef = claim.Target.LineRef,
            LocationId = claim.Target.LocationId,
            ScanIds = [.. claim.ScanIds],
            ConsumedAt = _support.Now(),
            ConsumedBy = claim.UserId
        };
        try
        {
            await _bindings.InsertOneAsync(handle, binding, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey
                                             && ex.WriteError.Message.Contains(BarcodeIndexConfiguration.SessionBindingIndex, StringComparison.Ordinal))
        {
            throw new ScanSessionConsumedException(_support.Text(BarcodeText.ErrorKey(BarcodeErrorCodes.SessionConsumed)), ex);
        }
    }

    public void Hold(ScanSessionClaim claim) => _held = claim;

    public ScanSessionClaim? TakeHeld()
    {
        var claim = _held;
        _held = null;
        return claim;
    }
}

/// <summary>
/// The Mongo session of a MOD-0178 / MOD-0181 write session (XMC-001 bound: their persistence files are not changed by DL-3, so the
/// transaction handle is found on the caller's write-session object — the handle field its repository gave it). Fail-closed: no handle, or a
/// handle that is not in a transaction, throws — a binding is never written outside the confirmation's transaction (AC-42, S-42b).
/// </summary>
internal static class CallerTransaction
{
    private const int MaxDepth = 3;

    public static IClientSessionHandle HandleOf(object callerSession)
    {
        ArgumentNullException.ThrowIfNull(callerSession);
        var handle = Find(callerSession);
        if (handle is not { IsInTransaction: true })
            throw new InvalidOperationException($"The caller's write session ({callerSession.GetType().Name}) carries no Mongo transaction; the scan-session binding is not written.");
        return handle;
    }

    /// <summary>Breadth-first over instance fields (nearest handle wins), at most <see cref="MaxDepth"/> objects deep.</summary>
    private static IClientSessionHandle? Find(object root)
    {
        var seen = new HashSet<object>(ReferenceEqualityComparer.Instance) { root };
        var level = new List<object> { root };
        for (var depth = 0; depth <= MaxDepth && level.Count > 0; depth++)
        {
            var next = new List<object>();
            foreach (var value in level)
            {
                if (value is IClientSessionHandle direct) return direct;
                for (var type = value.GetType(); type is not null && type != typeof(object); type = type.BaseType)
                {
                    foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    {
                        if (field.FieldType.IsValueType || field.FieldType == typeof(string)) continue;
                        if (field.GetValue(value) is not { } inner) continue;
                        if (inner is IClientSessionHandle handle) return handle;
                        // a client, a database, a collection or a delegate never carries the caller's transaction
                        if (inner is IMongoClient or IMongoDatabase or Delegate || inner.GetType().IsGenericType || !seen.Add(inner)) continue;
                        next.Add(inner);
                    }
                }
            }

            level = next;
        }

        return null;
    }
}
