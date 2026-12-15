using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Application.Features.Requisition;

// ── Contract version sabiti (REQUISITION-PO owned contract; requisition-po.openapi.yaml) ──
public static class RequisitionContract
{
    public const string Version = "v1";
}

// ══ READ DTOs (requisition-po.openapi.yaml şekilleriyle uyumlu) ═══════════════════

/// <summary>RequisitionLine read DTO — contract RequisitionLine {itemId, skuId?, quantity, uomId, needBy?}.</summary>
public sealed record RequisitionLineDto(
    string ItemId,
    string? SkuId,
    string Quantity,
    string UomId,
    string? NeedBy);

/// <summary>Requisition read DTO — contract Requisition. (Id/Version house-style zarf alanı; concurrency için.)</summary>
public sealed record RequisitionDto(
    Guid Id,
    string RequisitionId,
    RequisitionStatus Status,
    IReadOnlyList<RequisitionLineDto> Lines,
    string? Justification,
    string? WorkflowInstanceId,
    int Version,
    string ContractVersion,
    string? SubmittedBy = null,
    DateTimeOffset? SubmittedAt = null,
    string? DecidedBy = null,
    DateTimeOffset? DecidedAt = null,
    string? DecisionReason = null);

/// <summary>Sayfalı liste sonucu — contract listRequisitions {items, nextCursor, contractVersion}.</summary>
public sealed record RequisitionListResultDto(
    IReadOnlyList<RequisitionDto> Items,
    string? NextCursor,
    string ContractVersion);

// ══ REQUEST / INPUT records (controller body binding — contract RequisitionUpsert) ══

/// <summary>contract RequisitionLine request satırı.</summary>
public sealed record RequisitionLineInput(
    string ItemId,
    string? SkuId,
    string Quantity,
    string UomId,
    string? NeedBy);

/// <summary>contract RequisitionUpsert request body.</summary>
public sealed record RequisitionUpsertRequest(
    List<RequisitionLineInput>? Lines,
    string? Justification);

// ══ MOD-0141 DL-6 / DL-7 request records (pack §8 Revizyon 3 F-1: every field nullable so a missing field reaches the
//    handler and is refused there with 422 VALIDATION_FAILED, after 403 → 404 → 409 — not by model binding with 400) ══

/// <summary>DL-6 — a requisition line of the <c>PATCH</c> body (contract RequisitionLine; every field nullable).</summary>
public sealed record RequisitionUpdateLineInput(
    string? ItemId,
    string? SkuId,
    string? Quantity,
    string? UomId,
    string? NeedBy);

/// <summary>DL-6 — <c>PATCH /api/requisitions/{requisitionId}</c> body: full replacement of <c>lines</c> and <c>justification</c>.</summary>
public sealed record RequisitionUpdateRequest(
    List<RequisitionUpdateLineInput>? Lines,
    string? Justification);

/// <summary>DL-7 — approve / reject body (contract RequisitionDecision); a body-less request maps to a null reason.</summary>
public sealed record RequisitionDecisionRequest(string? Reason);
