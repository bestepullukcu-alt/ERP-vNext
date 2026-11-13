using Diten.Platform.Common.Persistence;
using Diten.Platform.Domain.Enums.RecordCodes;

namespace Diten.Platform.Domain.Entities.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 §4.5 — one ownership row of an İKİSİ DE code: the code a record holds (<see cref="RecordCodeClaimStatus.Active"/>)
/// or held (<see cref="RecordCodeClaimStatus.Retired"/>). The ledger is the code's history and the source of its uniqueness
/// (tenant, type, code — retired codes included, RCS-001 §5.8, §6). Rows are only added, retired once and locked once; never
/// deleted (soft delete included), never re-activated, never unlocked. <see cref="BaseEntity.Id"/> is the claim id (the audit
/// outbox key derives from it).
///
/// <para>Times are UTC <see cref="DateTime"/> (BSON dates), not the pack's <c>DateTimeOffset</c>: owner decision B (2026-11-02)
/// for this service's dates — a <c>DateTimeOffset</c> is stored as a <c>[ticks, offset]</c> array here (no serializer is
/// registered, BL-030), which neither sorts the history nor takes the lock's <c>$ifNull</c> as one date.</para>
/// </summary>
public sealed class RecordCodeClaim : TenantScopedEntity
{
    public required string RecordType { get; init; }
    public required Guid RecordId { get; init; }
    public required string Code { get; init; }
    public required RecordCodeClaimOrigin Origin { get; init; }
    public required RecordCodeClaimStatus Status { get; init; }

    /// <summary>The trimmed reason of a <see cref="RecordCodeClaimOrigin.Manual"/> code; <c>null</c> for a system code.</summary>
    public string? Reason { get; init; }

    public required DateTime ClaimedAtUtc { get; init; }
    public required Guid ClaimedBy { get; init; }

    public DateTime? RetiredAtUtc { get; init; }
    public Guid? RetiredBy { get; init; }
    public string? ReplacedByCode { get; init; }

    /// <summary>The usage lock: written once (<c>$ifNull</c>), never removed. Filled = the code no longer changes.</summary>
    public DateTime? LockedAtUtc { get; init; }
    public Guid? LockedBy { get; init; }

    public required string CorrelationId { get; init; }
}
