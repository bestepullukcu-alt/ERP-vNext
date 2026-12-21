using Diten.PlanningService.Domain.Features.DemandPlanning;

namespace Diten.PlanningService.Application.Features.DemandPlanning;

// bound-run 1.0.0 (WP-MOD0189-BOUND-RUN-CONTRACT) producer side, K-7: the MOD-0189
// run binding is read inside PlanningService only. There is no HTTP endpoint and
// no Gateway route for it; anything under /api/v2/demand would be exposed.
// MOD-0188 DL-3 ships the seam and a fail-closed production registration; the
// Mongo-backed implementation that reads the durable binding is MOD-0189 DL-2.
public interface IBoundRunBindingReader
{
    // Returns the durable binding of runId for the requested series. The caller
    // re-verifies every returned field; the seam's answer is never trusted alone.
    Task<BoundRunBindingLookup> ReadAsync(Guid tenantId, Guid legalEntityId,
        Guid runId, Guid skuId, Guid warehouseId, CancellationToken cancellationToken);
}

public enum BoundRunBindingLookupOutcome
{
    Bound,
    NotBound,
    RunRevisionMismatch,
    ScopeRevoked,
    SourceUnavailable
}

// Contract §2 field names; warehouseId is a UUID on the binding side (K-3).
public sealed record BoundRunDemandIntegrity(string DefinitionId, string Digest);

public sealed record BoundRunBinding(Guid RunId, Guid TenantId, Guid LegalEntityId,
    Guid PlanningCycleId, Guid DemandRevisionId, long DemandStateVersion,
    int DemandContentVersion, BoundRunDemandIntegrity DemandIntegrity,
    int DemandExpectedRowCount, Guid SkuId, Guid WarehouseId);

public sealed record BoundRunBindingLookup(BoundRunBindingLookupOutcome Outcome,
    BoundRunBinding? Binding = null);

public enum BoundRunReaderKind
{
    // Inside a user request: permission and current scope come from that user (Q-5).
    User,
    // Outside a request (e.g. Suspended -> Running): service-internal system actor,
    // limited to the bound series. No separate service token exists or is accepted.
    System
}

// Actor identity is a UUID only (contract §5, §7 item 7); no name or e-mail.
public sealed record BoundRunReadActor(BoundRunReaderKind Kind, Guid ActorId)
{
    public static BoundRunReadActor User(Guid userId) => new(BoundRunReaderKind.User, userId);
    public static BoundRunReadActor System(Guid systemActorId) =>
        new(BoundRunReaderKind.System, systemActorId);
}

public enum BoundRunReadOutcome
{
    Found,
    NotFound,
    NotBound,
    BindingMismatch,
    ScopeRevoked,
    OutOfSeries,
    PermissionDenied,
    AuthorityUnavailable,
    StateDenied,
    InvalidPageSize,
    InvalidCursor,
    RowCountMismatch,
    InvalidWarehouseId,
    InvalidSnapshot,
    StoreUnavailable
}

// Only the run's own series is returned; the revision's other series identities
// are not part of a bound read (contract §7 item 4).
public sealed record BoundRunDemandPage(Guid RunId, Guid RevisionId,
    Guid PlanningCycleId, string PlanningPeriodKey,
    DemandRevisionState State, int StateVersion,
    int ContentVersion, BoundRunDemandIntegrity DemandIntegrity,
    Guid SkuId, string ProducerWarehouseId, string BaseUomId,
    IReadOnlyList<InternalSnapshotRow> Rows, string? NextCursor);

public sealed record BoundRunReadResult(BoundRunReadOutcome Outcome,
    BoundRunDemandPage? Page = null);

public interface IInternalBoundRunDemandReader
{
    public const int DefaultPageSize = 200;
    public const int MaximumPageSize = 500;

    Task<BoundRunReadResult> ReadPageAsync(Guid tenantId, Guid legalEntityId,
        Guid runId, Guid skuId, Guid warehouseId, BoundRunReadActor actor,
        int? pageSize, string? cursor, CancellationToken cancellationToken);
}
