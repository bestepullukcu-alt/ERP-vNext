using Diten.Platform.Common.Persistence;
using Diten.Platform.Domain.Enums.RecordCodes;

namespace Diten.Platform.Domain.Entities.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 §4.6 (Q-18 A) — one ownership row of a tenant-less (Platform) İKİSİ DE code: <see cref="RecordCodeClaim"/>'s
/// fields WITHOUT the tenant. A <see cref="GlobalEntity"/> in its own collection, so the separation from the tenant ledger is
/// the collection itself, not a filter. Rows are only added, retired once and locked once; never deleted, re-activated or
/// unlocked. Times are UTC <see cref="DateTime"/> (BSON dates), as in the tenant ledger.
///
/// <para>A <see cref="RecordCodeClaimOrigin.Legacy"/> row (F-1 c) holds a code given before the engine existed: it is written
/// when that code is changed and retired in the same transaction, so the old code is never given again (RCS-001 §5.8).</para>
/// </summary>
public sealed class RecordCodePlatformClaim : GlobalEntity
{
    /// <summary>(type, code), every status — a retired code is still taken.</summary>
    public const string CodeIndex = "ux_record_code_platform_claims_type_code";

    /// <summary>(type, record), active rows only — one active code per record.</summary>
    public const string ActiveRecordIndex = "ux_record_code_platform_claims_type_record_active";

    public required string RecordType { get; init; }
    public required Guid RecordId { get; init; }
    public required string Code { get; init; }
    public required RecordCodeClaimOrigin Origin { get; init; }
    public required RecordCodeClaimStatus Status { get; init; }

    /// <summary>The trimmed reason of a <see cref="RecordCodeClaimOrigin.Manual"/> code; <c>null</c> otherwise.</summary>
    public string? Reason { get; init; }

    public required DateTime ClaimedAtUtc { get; init; }
    public required Guid ClaimedBy { get; init; }

    public DateTime? RetiredAtUtc { get; init; }
    public Guid? RetiredBy { get; init; }
    public string? ReplacedByCode { get; init; }

    /// <summary>The usage lock: written once (<c>$ifNull</c>), never removed.</summary>
    public DateTime? LockedAtUtc { get; init; }
    public Guid? LockedBy { get; init; }

    public required string CorrelationId { get; init; }
}
