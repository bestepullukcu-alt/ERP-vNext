using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Domain.Repositories;

/// <summary>
/// MOD-0220 §22.3.1 B.4 (MDM-0220-DL1) — the store of the one-time legacy approval backfill. Every member takes its tenant
/// explicitly (no tenant context exists at start-up). Eligible row (B.3, scope decision-02): <c>IsDeleted == false</c> AND
/// (the ApprovalStatus element does not exist OR it is 1 Draft), whatever the OperationalStatus.
/// </summary>
public interface ILegalEntityApprovalStatusBackfillStore
{
    /// <summary>Every tenant with at least one eligible row.</summary>
    Task<IReadOnlyList<Guid>> GetCandidateTenantsAsync(CancellationToken cancellationToken);

    /// <summary>The eligible row ids of one tenant, in id order.</summary>
    Task<IReadOnlyList<Guid>> GetEligibleIdsAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>
    /// The conditional transfer of one row to APPROVED and its durable receipt, in ONE Mongo transaction (the receipt
    /// trace's writer, §22.3.1 C). <see cref="BrandWriteOutcome.Stale"/>: the row is no longer eligible (nothing written);
    /// <see cref="BrandWriteOutcome.Unavailable"/> / <see cref="BrandWriteOutcome.Ambiguous"/>: not written / unknown.
    /// </summary>
    Task<LegalEntityApprovalBackfillTransfer> TransferAsync(Guid tenantId, Guid legalEntityId, CancellationToken cancellationToken);

    /// <summary>True when the tenant's completion marker exists in <c>mdm_maintenance_markers</c>.</summary>
    Task<bool> MarkerExistsAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>Writes the tenant's completion marker; false when it already existed (another replica marked it first).</summary>
    Task<bool> MarkAsync(Guid tenantId, int transferredCount, CancellationToken cancellationToken);
}

/// <summary>The result of one transfer: the outcome and, when written, the value it replaced (null = element absent).</summary>
public sealed record LegalEntityApprovalBackfillTransfer(BrandWriteOutcome Outcome, LegalEntityApprovalStatus? BeforeApprovalStatus);
