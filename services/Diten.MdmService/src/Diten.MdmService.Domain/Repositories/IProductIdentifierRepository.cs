using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Domain.Repositories;

/// <summary>
/// MOD-0290-FU07 DL-1 — the identifier ledger (mdm_product_identifiers), tenant-bounded. Every write is refused with
/// <see cref="ProductIdentifierWriteOutcome.StoreUnavailable"/> (503 PRODUCT_IDENTIFIER_STORE_UNAVAILABLE) while the
/// (TenantId, Gtin) unique index is not ready (K-15, the IndexOnce pattern) — nothing is written then.
/// </summary>
public interface IProductIdentifierRepository
{
    /// <summary>The (TenantId, Gtin) unique index exists; without it no ledger write (or a write that carries one) lands.</summary>
    bool Ready { get; }

    /// <summary>A live (not withdrawn) row of the tenant.</summary>
    Task<ProductIdentifier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>A row of the tenant, withdrawn ones included (the replay of a withdraw).</summary>
    Task<ProductIdentifier?> GetByIdIncludingWithdrawnAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>The live row (Active or Retired) that holds the GTIN-14 in the tenant.</summary>
    Task<ProductIdentifier?> GetByGtinAsync(string gtin14, CancellationToken cancellationToken = default);

    /// <summary>The row an assignment with this operation id created (withdrawn ones included) — its replay.</summary>
    Task<ProductIdentifier?> GetByAssignOperationAsync(Guid operationId, CancellationToken cancellationToken = default);

    /// <summary>The live rows (Active and Retired) of one target, by level.</summary>
    Task<IReadOnlyList<ProductIdentifier>> GetOfTargetAsync(
        ProductIdentifierTargetKind kind, Guid targetId, CancellationToken cancellationToken = default);

    /// <summary>Every live row of the tenant matching the filter, in GTIN order (the caller applies the product scope).</summary>
    Task<IReadOnlyList<ProductIdentifier>> ListAsync(ProductIdentifierListFilter filter, CancellationToken cancellationToken = default);

    Task<ProductIdentifierWriteResult> InsertAsync(ProductIdentifier row, CancellationToken cancellationToken = default);

    Task<ProductIdentifierWriteResult> RetireAsync(Guid id, int expectedVersion, string reason,
        ProductIdentifierCommandMark mark, DateTimeOffset atUtc, CancellationToken cancellationToken = default);

    Task<ProductIdentifierWriteResult> WithdrawAsync(Guid id, int expectedVersion, string reasonCode,
        ProductIdentifierCommandMark mark, DateTimeOffset atUtc, CancellationToken cancellationToken = default);

    /// <summary>GTIN migration (K-11): the distinct sales-box GTINs the tenant's Finished Goods carry that no ledger row holds.</summary>
    Task<IReadOnlyList<string>> GetUnmigratedFinishedGoodGtinsAsync(CancellationToken cancellationToken = default);

    /// <summary>GTIN migration: every Finished Good of the tenant (live or retired, not deleted) whose Gtin is this value.</summary>
    Task<IReadOnlyList<FinishedGood>> GetFinishedGoodHoldersAsync(string gtin14, CancellationToken cancellationToken = default);
}

public sealed record ProductIdentifierListFilter(
    ProductIdentifierPackagingLevel? PackagingLevel,
    ProductIdentifierStatus? Status,
    ProductIdentifierOrigin? Origin,
    string? GtinOrCodePrefix);

public enum ProductIdentifierWriteOutcome
{
    Written,
    NotFound,
    VersionConflict,
    IdempotencyConflict,
    Replay,
    GtinConflict,
    LevelOccupied,
    StoreUnavailable
}

public sealed record ProductIdentifierWriteResult(ProductIdentifierWriteOutcome Outcome, ProductIdentifier? Row = null);
