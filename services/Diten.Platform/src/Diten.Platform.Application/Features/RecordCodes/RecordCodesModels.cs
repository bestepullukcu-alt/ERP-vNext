using System.Text.Json.Serialization;
using Diten.Platform.Domain.Enums.RecordCodes;

namespace Diten.Platform.Application.Features.RecordCodes;

/// <summary>RECORD-CODE-ALLOCATE 1.0.0 §3 — the 200 <c>data</c>: the code and the counter number it carries, nothing else.</summary>
public sealed record RecordCodeAllocationResult(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("sequence")] long Sequence);

/// <summary>
/// The allocate body after the API parser (step 5): <see cref="PrefixScope"/> has the default applied (a v0 body without
/// <c>prefixScope</c> is LegalEntity) and <see cref="LegalEntityId"/> is the parsed UUID value, whatever its text form.
/// </summary>
public sealed record AllocateRecordCodeRequest(
    string RecordType,
    RecordCodePrefixScope PrefixScope,
    Guid? LegalEntityId,
    string IdempotencyKey);

// ── DL-3 (§3, §8.17) — the İKİSİ DE engine's answers ──

/// <summary>The type's next system code — a suggestion, never reserved.</summary>
public sealed record RecordCodePreviewResult(
    [property: JsonPropertyName("suggestedCode")] string SuggestedCode,
    [property: JsonPropertyName("isReserved")] bool IsReserved);

/// <summary>The record's code after a claim; <see cref="Replayed"/> when it already held it.</summary>
public sealed record RecordCodeClaimResult(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("origin"), JsonConverter(typeof(JsonStringEnumConverter))] RecordCodeClaimOrigin Origin,
    [property: JsonPropertyName("replayed")] bool Replayed);

/// <summary>A reasoned change: the code retired and the code now active.</summary>
public sealed record RecordCodeChangeResult(
    [property: JsonPropertyName("previousCode")] string PreviousCode,
    [property: JsonPropertyName("code")] string Code);

/// <summary>The usage lock; <see cref="LockedNow"/> only for the request that wrote it.</summary>
public sealed record RecordCodeLockResult(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("lockedNow")] bool LockedNow,
    [property: JsonPropertyName("lockedAtUtc")] DateTime? LockedAtUtc);

/// <summary>One ownership row of a record, as the history returns it.</summary>
public sealed record RecordCodeHistoryEntry(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("origin"), JsonConverter(typeof(JsonStringEnumConverter))] RecordCodeClaimOrigin Origin,
    [property: JsonPropertyName("status"), JsonConverter(typeof(JsonStringEnumConverter))] RecordCodeClaimStatus Status,
    [property: JsonPropertyName("reason")] string? Reason,
    [property: JsonPropertyName("claimedAtUtc")] DateTime ClaimedAtUtc,
    [property: JsonPropertyName("claimedBy")] Guid ClaimedBy,
    [property: JsonPropertyName("retiredAtUtc")] DateTime? RetiredAtUtc,
    [property: JsonPropertyName("retiredBy")] Guid? RetiredBy,
    [property: JsonPropertyName("replacedByCode")] string? ReplacedByCode,
    [property: JsonPropertyName("lockedAtUtc")] DateTime? LockedAtUtc,
    [property: JsonPropertyName("lockedBy")] Guid? LockedBy);

/// <summary>The tenant's group-prefix setting as the platform administrator's GET returns it.</summary>
public sealed record RecordCodeGroupPrefixDto(
    Guid TenantId,
    string GroupPrefix,
    DateTime AlignedAtUtc,
    DateTime? LockedAtUtc,
    string EffectiveOrgPrefix);
