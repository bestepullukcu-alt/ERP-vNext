using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Application.Features.Contract;

// ── Contract version sabiti (CONTRACTING owned contract; contracting.openapi.yaml) ──
public static class ContractingContract
{
    public const string Version = "v1";

    // MOD-0144 DL-6 (sahip kararı M-4): sunucu tarafı para birimi varsayılanı KALKTI — boş para birimi oluşturma ve
    // güncellemede 422 VALIDATION_FAILED alır (handler'da). Şirketin taban para biriminin MDM'den okunması ayrı revizyondur.

    /// <summary>MOD-0144 DL-6 (sahip kararı X-2 / Q-5; ad CT önerisi): süresi geçmiş <c>EffectiveTo</c> ile etkinleştirme.</summary>
    public const string EffectiveToPast = "CONTRACT_EFFECTIVE_TO_PAST";

    /// <summary>MOD-0144 DL-6 (düzeltme planı D-02, sahip kararı J-4; ad CT önerisi): RFx Awarded değil ya da ödülü başka tedarikçiye.</summary>
    public const string RfxNotAwardedToSupplier = "CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER";
}

// ══ READ DTOs (contracting.openapi.yaml şekilleriyle uyumlu) ═══════════════════════

/// <summary>Contract.clauses[] öğesi — contract ClauseRef {clauseId, deviation?, deviationText?}.</summary>
public sealed record ClauseRefDto(
    string ClauseId,
    bool? Deviation,
    string? DeviationText);

/// <summary>Contract read DTO — contract Contract {contractId, supplierId, rfxId?, title, status, effectiveFrom,
/// effectiveTo?, currency?, clauses[], workflowInstanceId?, contractVersion}. (Id/Version house-style zarf alanı;
/// concurrency için.)</summary>
public sealed record ContractDto(
    Guid Id,
    string ContractId,
    string SupplierId,
    string? RfxId,
    string Title,
    ContractStatus Status,
    string EffectiveFrom,
    string? EffectiveTo,
    string? Currency,
    IReadOnlyList<ClauseRefDto> Clauses,
    string? WorkflowInstanceId,
    IReadOnlyList<string> EvidenceRefs,
    int Version,
    string ContractVersion);

/// <summary>Sayfalı liste sonucu (contract listContracts {items, nextCursor, contractVersion}).</summary>
public sealed record ContractListResultDto(
    IReadOnlyList<ContractDto> Items,
    string? NextCursor,
    string ContractVersion);

// ══ REQUEST / INPUT records (controller body binding — contract ContractUpsert/ClauseRef) ══

/// <summary>contract ClauseRef request satırı.</summary>
public sealed record ClauseRefInput(
    string ClauseId,
    bool? Deviation,
    string? DeviationText);

/// <summary>contract ContractUpsert body. TenantId/LegalEntityId server-resolved (payload'da YOK); Idempotency-Key header.</summary>
public sealed record ContractUpsertBody(
    string SupplierId,
    string? RfxId,
    string Title,
    string EffectiveFrom,
    string? EffectiveTo,
    string? Currency,
    List<ClauseRefInput>? Clauses,
    List<string>? EvidenceRefs);
