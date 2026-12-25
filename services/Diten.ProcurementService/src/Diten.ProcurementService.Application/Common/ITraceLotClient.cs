namespace Diten.ProcurementService.Application.Common;

/// <summary>
/// TRACE <c>createLot</c> as GRN sends it (MOD-0142-FU01 §8.2 step 3): <c>idempotencyKey, itemId, lotNumber, skuId,
/// skuLevel</c> and nothing else (S-6). <see cref="LotNumber"/> is already normalized (<see cref="Normalize"/>).
/// </summary>
public sealed record TraceLotRequest(string IdempotencyKey, string ItemId, string SkuId, string SkuLevel, string LotNumber)
{
    /// <summary>TRACE's own rule (<c>LotIdentityPolicy</c>): trim + upper case (invariant). Grouping uses this value.</summary>
    public static string Normalize(string lotNumber) => lotNumber.Trim().ToUpperInvariant();
}

/// <summary>
/// The lot of a line. <see cref="UpstreamOutcomeKind.Success"/> carries <see cref="LotId"/>. A lot that exists but cannot be
/// singled out (none, several, or more than 5 pages) is <see cref="UpstreamOutcomeKind.Rejected"/> with
/// <see cref="TraceLotCodes.LotResolutionFailed"/> and <see cref="ResolutionFailed"/> = true.
/// </summary>
public sealed record TraceLotOutcome(
    UpstreamOutcomeKind Kind,
    int HttpStatus = 0,
    string? LotId = null,
    string? ErrorCode = null,
    bool ResolutionFailed = false);

public static class TraceLotCodes
{
    public const string LotAlreadyExists = "LOT_ALREADY_EXISTS";
    public const string LotResolutionFailed = "LOT_RESOLUTION_FAILED";

    /// <summary>§8.2 step 3: the existing lot is looked up page by page — 200 per page, at most 5 pages.</summary>
    public const int ResolvePageSize = 200;
    public const int ResolveMaxPages = 5;
}

/// <summary>
/// TRACE (MOD-0174) seam: create the lot of a lot-controlled line, or — S-4 decision (Beste 2026-11-27) — find the existing
/// lot of the same SKU + lot number and use it (409 <c>LOT_ALREADY_EXISTS</c> → <c>listLots</c>, exact match only).
/// <paramref name="beforeEachCall"/> runs right before EVERY HTTP call (the lease renewal, §8.2 step 2b); false → the call is
/// not made and the outcome is <see cref="UpstreamOutcomeKind.LeaseLost"/>.
/// </summary>
public interface ITraceLotClient
{
    Task<TraceLotOutcome> CreateOrResolveLotAsync(
        TraceLotRequest request,
        Func<CancellationToken, Task<bool>> beforeEachCall,
        CancellationToken cancellationToken = default);
}

/// <summary><c>Inventory:Mode = Mock</c> (Testing only): a deterministic lot id per (SKU, level, lot number).</summary>
public sealed class MockTraceLotClient : ITraceLotClient
{
    public async Task<TraceLotOutcome> CreateOrResolveLotAsync(
        TraceLotRequest request, Func<CancellationToken, Task<bool>> beforeEachCall, CancellationToken cancellationToken = default)
        => await beforeEachCall(cancellationToken)
            ? new TraceLotOutcome(UpstreamOutcomeKind.Success, 201, "lot-" + MockIds.Deterministic($"{request.SkuId}|{request.SkuLevel}|{request.LotNumber}"))
            : new TraceLotOutcome(UpstreamOutcomeKind.LeaseLost);
}
