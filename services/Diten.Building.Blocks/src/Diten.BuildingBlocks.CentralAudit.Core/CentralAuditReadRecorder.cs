using Microsoft.Extensions.Logging;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>MOD-0021-FU03 DL-4 — see <see cref="ICentralAuditReadRecorder"/>. Request-scoped.</summary>
public sealed class CentralAuditReadRecorder : ICentralAuditReadRecorder
{
    private const int MaxEntityTypeLength = 160;

    private readonly ICentralAuditOutboxStore _store;
    private readonly ICentralAuditScope _scope;
    private readonly CentralAuditSource _source;
    private readonly TimeProvider _clock;
    private readonly CentralAuditEventCatalogGuard _catalog;
    private readonly ILogger<CentralAuditReadRecorder> _logger;

    public CentralAuditReadRecorder(
        ICentralAuditOutboxStore store,
        ICentralAuditScope scope,
        CentralAuditSource source,
        TimeProvider clock,
        CentralAuditEventCatalogGuard catalog,
        ILogger<CentralAuditReadRecorder> logger)
    {
        _store = store;
        _scope = scope;
        _source = source;
        _clock = clock;
        _catalog = catalog;
        _logger = logger;
    }

    public async Task<T?> RecordReadAsync<T>(CentralAuditReadRequest request, Func<CancellationToken, Task<T?>> load, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(load);
        var metadata = request.Metadata ?? throw new ArgumentException("CentralAuditReadRequestInvalid: the read request has no metadata.");

        // Everything is checked before load: a refused read never reaches the data. Messages name no value.
        if (!CentralAuditPlatformValues.Categories.ContainsKey(metadata.Category ?? string.Empty))
        {
            throw new ArgumentException("CentralAuditReadRequestInvalid: the category of the read request is not a Platform audit category.");
        }

        if (string.IsNullOrWhiteSpace(metadata.EntityType) || metadata.EntityType.Length > MaxEntityTypeLength)
        {
            throw new ArgumentException("CentralAuditReadRequestInvalid: the entity type of the read request is empty or too long.");
        }

        if (request.EntityId == Guid.Empty)
        {
            throw new ArgumentException("CentralAuditReadRequestInvalid: the entity id of the read request is empty.");
        }

        var requestType = _catalog.EnsureReadRequestType(request.RequestType);
        var eventName = request.EventName is null ? null : _catalog.EnsureEventName(request.EventName, requestType);

        if (!_scope.IsResolved)
        {
            // No tenant, no record — and without its record a single read returns nothing (K-1). Loud, never silent.
            _logger.LogError(
                "Central audit: the read {RequestType} ran without a resolved caller scope; no read record can be filed, the data is not returned.",
                requestType);
            throw new CentralAuditUnavailableException();
        }

        var data = await load(ct);
        if (data is null)
        {
            // Not found and another tenant's entity are the same answer: no record (the id would leak into this tenant's log).
            return default;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var eventId = Guid.NewGuid();
        var row = new CentralAuditOutboxRecord
        {
            Id = eventId,
            TenantId = _scope.TenantId,
            CompanyId = _scope.CompanyId,
            ActorId = _scope.ActorId,
            ActorDisplayName = _scope.ActorDisplayName,
            ActorType = _scope.ActorType,
            SourceService = _source.Service,
            SourceModule = metadata.SourceModule,
            Category = metadata.Category!,
            Operation = CentralAuditPlatformValues.ReadOperation,
            EntityType = metadata.EntityType,
            EntityId = request.EntityId,
            RequestType = requestType,
            CorrelationId = _scope.CorrelationId == Guid.Empty ? eventId : _scope.CorrelationId,
            OccurredAtUtc = now,
            Outcome = CentralAuditOutboxRecord.SucceededOutcome,
            EventName = eventName,
            WrittenInCommandTransaction = false,
            ConfirmedByCommand = true,
            Status = CentralAuditOutboxStatus.PendingV2,
            NextAttemptAtUtc = now,
            CreatedAtUtc = now
        };

        try
        {
            // Awaited: the data leaves only after the row is in the outbox (write-first, closed-fail).
            await _store.InsertAsync(row, CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Central audit: the read record could not be written; the data is not returned. EventId={EventId} RequestType={RequestType} EntityType={EntityType}",
                eventId,
                requestType,
                metadata.EntityType);
            throw new CentralAuditUnavailableException();
        }

        return data;
    }
}
