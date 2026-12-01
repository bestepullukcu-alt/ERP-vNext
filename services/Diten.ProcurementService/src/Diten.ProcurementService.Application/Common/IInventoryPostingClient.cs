namespace Diten.ProcurementService.Application.Common;

/// <summary>
/// One INVENTORY movement as GRN sends it (MOD-0142-FU01 §19.1 / §19.2) — the members are the frozen INVENTORY-BUNDLE
/// <c>MovementRequest</c> members GRN uses; the wire names live in the HTTP client (no inner type is shared with INVENTORY).
/// A receipt carries <c>to*</c> and — for a lot-controlled SKU — the TRACE <see cref="LotId"/> (never a lot number);
/// a compensation REVERSAL carries neither direction, lot nor serials (INVENTORY derives the reverse legs).
/// quantity is a Decimal string (no float).
/// </summary>
public sealed record InventoryMovementRequest(
    string IdempotencyKey,
    string MovementType,
    string ItemId,
    string SkuId,
    string SkuLevel,
    string Quantity,
    string UomId,
    string SourceModule,
    string SourceType,
    string SourceDocumentId,
    DateTimeOffset TransactionDate,
    DateTimeOffset PostingDate,
    string? DocumentGroupId = null,
    string? ToWarehouseId = null,
    string? ToLocationId = null,
    string? ToStockStatus = null,
    string? LotId = null,
    IReadOnlyList<string>? SerialIds = null,
    string? SourceLineId = null);

/// <summary>How an upstream call (INVENTORY / TRACE / LOCATION) ended — MOD-0142-FU01 §13.</summary>
public enum UpstreamOutcomeKind
{
    /// <summary>2xx that could be read.</summary>
    Success = 0,

    /// <summary>Definite rejection, nothing processed: 422, 400, 403.</summary>
    Rejected = 1,

    /// <summary>401 — nothing processed; the caller signs in again and continues.</summary>
    Unauthorized = 2,

    /// <summary>The upstream's own 503 (its error envelope with a code) — nothing processed.</summary>
    Unavailable = 3,

    /// <summary>
    /// Whether the upstream processed the request is unknown: timeout, connection lost, 409, 500 / 502 / 504, a 503 without
    /// the envelope, a 3xx, a 2xx that cannot be read.
    /// </summary>
    Uncertain = 4,

    /// <summary>The lease renewal before the call did not hold — the call was NOT made (§8.2 step 2b).</summary>
    LeaseLost = 5
}

/// <summary>
/// The result of INVENTORY <c>postMovement</c>. GRN keeps only <see cref="TransactionId"/> (a reference, never a balance).
/// <see cref="HttpStatus"/> 0 = no answer; <see cref="ErrorCode"/> / <see cref="RecordNumber"/> come from the error envelope.
/// </summary>
public sealed record InventoryCallOutcome(
    UpstreamOutcomeKind Kind,
    int HttpStatus = 0,
    string? TransactionId = null,
    bool IdempotentReplay = false,
    string? SnapshotLotId = null,
    string? ErrorCode = null,
    string? RecordNumber = null)
{
    public static InventoryCallOutcome Posted(string transactionId, string? lotId = null, bool replay = false, int status = 201)
        => new(UpstreamOutcomeKind.Success, status, transactionId, replay, lotId);
}

/// <summary>
/// INVENTORY (MOD-0173) posting seam — the ONLY way stock changes is the frozen INVENTORY-BUNDLE <c>POST /movements</c>
/// (append-only, idempotent). GRN posts each line through it and keeps the returned <c>transactionId</c> as a reference.
/// SHADOW STOCK FORBIDDEN: GRN holds no balance. Implementations: <c>HttpInventoryPostingClient</c> (Gateway, the caller's
/// token — the default) and <see cref="MockInventoryPostingClient"/> (only in the <c>Testing</c> environment,
/// <c>Inventory:Mode = Mock</c>).
/// </summary>
public interface IInventoryPostingClient
{
    Task<InventoryCallOutcome> PostMovementAsync(InventoryMovementRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// <c>Inventory:Mode = Mock</c> (accepted only in the <c>Testing</c> environment): a deterministic <c>transactionId</c> per
/// idempotency key, no stock anywhere. Never registered in Development / Production.
/// </summary>
public sealed class MockInventoryPostingClient : IInventoryPostingClient
{
    public Task<InventoryCallOutcome> PostMovementAsync(InventoryMovementRequest request, CancellationToken cancellationToken = default)
        => Task.FromResult(InventoryCallOutcome.Posted("txn-" + MockIds.Deterministic(request.IdempotencyKey), request.LotId));
}

internal static class MockIds
{
    public static string Deterministic(string seed)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(seed));
        return Convert.ToHexString(bytes)[..12].ToLowerInvariant();
    }
}
