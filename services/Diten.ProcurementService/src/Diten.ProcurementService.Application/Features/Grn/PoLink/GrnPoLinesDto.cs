namespace Diten.ProcurementService.Application.Features.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 §8 (f) — one line of the picker: the order line, its ordered quantity, the quantity the X-1 rule counts
/// (<see cref="GrnPoLinkRules.CountsForQuantity"/>), what remains (never below 0) and whether it is complete. Quantities are
/// decimal strings; no price, no personal data.
/// </summary>
public sealed record GrnPoLineDto(
    string PoLineId,
    string ItemId,
    string? SkuId,
    string UomId,
    string OrderedQuantity,
    string ReceivedQuantity,
    string RemainingQuantity,
    bool Completed);

/// <summary>MOD-0142 DL-6 §8 (f) — <c>{ poId, poStatus, lines }</c>.</summary>
public sealed record GrnPoLinesDto(string PoId, string PoStatus, IReadOnlyList<GrnPoLineDto> Lines);
