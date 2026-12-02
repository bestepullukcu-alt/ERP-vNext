using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Application.Features.Grn;

// ── Contract version sabiti (GRN-EVENT owned-frozen contract; grn-event.openapi.yaml) ──
public static class GrnContract
{
    public const string Version = "v1";
}

/// <summary>
/// INVENTORY-BUNDLE canonical MovementType değerleri (CONSUMED — redefine değil, yalnız çağrı için sabit string).
/// GRN yalnız mal-kabul + düzeltme hareketlerini kullanır.
/// </summary>
public static class InventoryMovementTypes
{
    public const string GoodsReceiptPo = "GOODS_RECEIPT_PO";
    public const string SupplierReturn = "SUPPLIER_RETURN";
    public const string Reversal = "REVERSAL";
}

/// <summary>INVENTORY MovementRequest source alanları (contract örneğiyle uyumlu — MOD-0142 §19).</summary>
public static class GrnMovementSource
{
    public const string SourceModule = "MOD-0142";
    public const string SourceType = "GOODS_RECEIPT";
}

/// <summary>
/// MOD-0142-FU01 §19.2 — the envelope INVENTORY requires of a REVERSAL (<c>ReversalRules</c>): source module MOD-0173,
/// source type REVERSAL, source document = the ORIGINAL movement's transaction id. Used by the compensation of a rejected
/// receipt (DL-1); <c>ReverseGrn</c> moves to it in DL-2.
/// </summary>
public static class GrnReversalEnvelope
{
    public const string SourceModule = "MOD-0173";
    public const string SourceType = "REVERSAL";
}

/// <summary>GRN error codes (MOD-0142-FU01 §13). Upstream 422 / 400 codes are passed through as they came.</summary>
public static class GrnErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string NotFound = "NOT_FOUND";
    public const string InvalidState = "INVALID_STATE";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string IdempotencyKeyReused = "IDEMPOTENCY_KEY_REUSED";
    public const string UnknownLocation = "UNKNOWN_LOCATION";
    public const string LocationMasterUnavailable = "LOCATION_MASTER_UNAVAILABLE";
    public const string InventoryForbidden = "INVENTORY_FORBIDDEN";
    public const string CrossLeForbidden = "CROSS_LE_FORBIDDEN";
    public const string UpstreamRejected = "INVENTORY_REJECTED";
    public const string AlreadyReversed = "ALREADY_REVERSED";
    public const string PostingUncertain = "GRN_POSTING_UNCERTAIN";
    public const string PostingInProgress = "GRN_POSTING_IN_PROGRESS";
    public const string CompensationBlocked = "GRN_COMPENSATION_BLOCKED";
    public const string AttemptsExhausted = "GRN_POSTING_ATTEMPTS_EXHAUSTED";
}

// ══ READ DTOs (grn-event.openapi.yaml şekilleriyle uyumlu) ═══════════════════════════

/// <summary>GrnResponse.lines[] öğesi — contract {poLineId, inventoryTransactionId, lotId?, quantity}.</summary>
public sealed record GrnLineResultDto(
    string? PoLineId,
    string InventoryTransactionId,
    string? LotId,
    string Quantity);

/// <summary>GrnResponse read DTO — contract GrnResponse {grnId, poId?, status, lines[], receivedAt, contractVersion}.
/// (Id/Version house-style zarf alanı; concurrency/reverse için.)</summary>
public sealed record GrnResponseDto(
    Guid Id,
    string GrnId,
    string? PoId,
    GrnStatus Status,
    IReadOnlyList<GrnLineResultDto> Lines,
    DateTimeOffset ReceivedAt,
    int Version,
    string ContractVersion,
    GrnPostingState? PostingState = null);

/// <summary>Sayfalı liste sonucu (pack §3 GetGrnList; contract-additive zarf).</summary>
public sealed record GrnListResultDto(
    IReadOnlyList<GrnResponseDto> Items,
    string? NextCursor,
    string ContractVersion);

// ══ REQUEST / INPUT records (controller body binding — contract GrnRequest/GrnLine) ══

/// <summary>contract GrnLine request satırı (inventoryTransactionId/lotId server-computed; girdi değil).</summary>
public sealed record GrnLineInput(
    string? PoLineId,
    string ItemId,
    string SkuId,
    string SkuLevel,
    string? LotNumber,
    List<string>? SerialIds,
    string Quantity,
    string UomId,
    string ToStockStatus);

/// <summary>MOD-0142-FU01: body of <c>POST /api/grn/{grnId}/compensation/resolve</c> — the mandatory note (1–500 characters after trim).</summary>
public sealed record ResolveGrnCompensationBody(string? Note);

/// <summary>contract GrnRequest body. idempotencyKey teknik header; TenantId/LegalEntityId server-resolved (payload'da YOK).</summary>
public sealed record GrnRequestBody(
    string? PoId,
    string WarehouseId,
    string? LocationId,
    List<GrnLineInput>? Lines,
    string? SourceSystem,
    string? ExternalRef);
