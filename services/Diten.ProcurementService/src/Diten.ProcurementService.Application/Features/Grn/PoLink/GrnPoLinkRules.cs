using System.Globalization;
using Diten.ProcurementService.Domain.Entities;
using PurchaseOrderEntity = Diten.ProcurementService.Domain.Entities.PurchaseOrder;

namespace Diten.ProcurementService.Application.Features.Grn.PoLink;

/// <summary>MOD-0142 DL-6 — the error codes of the purchase-order link (§8 (a), (b), (e); names: CT önerisi, approved in Revizyon 9).</summary>
public static class GrnPoLinkErrorCodes
{
    /// <summary>§8 (a), X-1: the order is not <c>Approved</c> / <c>PartiallyReceived</c> (422).</summary>
    public const string PoNotReceivable = "PO_NOT_RECEIVABLE";

    /// <summary>§8 (b): a line does not match a line of the order (422).</summary>
    public const string PoLineMismatch = "PO_LINE_MISMATCH";

    /// <summary>§8 (e), X-1: the receipts would exceed the ordered quantity of a line (422).</summary>
    public const string PoQuantityExceeded = "PO_QUANTITY_EXCEEDED";

    /// <summary>§8 (e): the order's receipts changed at the same time — the existing code (409).</summary>
    public const string Conflict = "CONFLICT";
}

/// <summary>
/// MOD-0142 DL-6 (sipariş bağı; K-090, K-158, K-225, K-159; X-1, Y-1) — the pure rules of a receipt against a purchase order.
/// One place for the record handler, the completion, the reverse, the PO-line picker and the legacy relink job: the
/// picker shows exactly the quantity the rule counts. A document quantity, never stock: no balance is kept (no shadow stock).
/// </summary>
public static class GrnPoLinkRules
{
    private const NumberStyles QuantityStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    /// <summary>§8 (a), X-1: only an <c>Approved</c> or <c>PartiallyReceived</c> order takes a new receipt.</summary>
    public static bool IsReceivable(PoStatus status) => status is PoStatus.Approved or PoStatus.PartiallyReceived;

    /// <summary>§8 (c): the status computation applies to these orders only; Draft / Closed / Cancelled are never written.</summary>
    public static bool IsStatusTracked(PoStatus status) => status is PoStatus.Approved or PoStatus.PartiallyReceived or PoStatus.Received;

    /// <summary>
    /// §8 (b): every line carries a <c>poLineId</c> of the order, and its item, unit (and SKU, when the order line has one)
    /// equal the order line's. No unit conversion.
    /// </summary>
    public static bool LinesMatch(PurchaseOrderEntity order, IEnumerable<(string? PoLineId, string ItemId, string SkuId, string UomId)> lines)
    {
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line.PoLineId))
            {
                return false;
            }

            var orderLine = order.Lines.FirstOrDefault(l => string.Equals(l.PoLineId, line.PoLineId.Trim(), StringComparison.Ordinal));
            if (orderLine is null
                || !string.Equals(orderLine.ItemId, line.ItemId?.Trim(), StringComparison.Ordinal)
                || !string.Equals(orderLine.UomId, line.UomId?.Trim(), StringComparison.Ordinal)
                || (!string.IsNullOrWhiteSpace(orderLine.SkuId) && !string.Equals(orderLine.SkuId, line.SkuId?.Trim(), StringComparison.Ordinal)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// §8 (e) "sayılan miktar": live, not <c>Reversed</c> receipts that moved stock or may have — <c>Posted</c>, and a
    /// <c>Draft</c> whose posting state is not <c>NotStarted</c> / <c>Compensated</c> (a state-less Draft reads NotStarted).
    /// </summary>
    public static bool CountsForQuantity(GoodsReceipt receipt)
        => !receipt.IsDeleted
           && (receipt.Status == GrnStatus.Posted
               || (receipt.Status == GrnStatus.Draft
                   && receipt.EffectivePostingState() is not (GrnPostingState.NotStarted or GrnPostingState.Compensated)));

    /// <summary>The quantity per order line of the given receipts' linked lines (lines without a <c>poLineId</c> count nowhere — G-1).</summary>
    public static Dictionary<string, decimal> QuantityByLine(IEnumerable<GoodsReceipt> receipts)
    {
        var sums = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in receipts.SelectMany(r => r.Lines))
        {
            if (string.IsNullOrWhiteSpace(line.PoLineId))
            {
                continue;
            }

            sums[line.PoLineId] = sums.GetValueOrDefault(line.PoLineId) + Parse(line.Quantity);
        }

        return sums;
    }

    /// <summary>§8 (e), X-1: counted + this request's lines on any order line above its ordered quantity. Equality is accepted.</summary>
    public static bool ExceedsOrdered(PurchaseOrderEntity order, IReadOnlyDictionary<string, decimal> counted, IEnumerable<(string PoLineId, string Quantity)> requested)
    {
        var asked = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (poLineId, quantity) in requested)
        {
            asked[poLineId] = asked.GetValueOrDefault(poLineId) + Parse(quantity);
        }

        foreach (var (poLineId, quantity) in asked)
        {
            var orderLine = order.Lines.First(l => string.Equals(l.PoLineId, poLineId, StringComparison.Ordinal));
            if (counted.GetValueOrDefault(poLineId) + quantity > Parse(orderLine.Quantity))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// §8 (c), K-159: from the order's lines and its live <c>Posted</c> receipts — every line delivered ≥ ordered →
    /// <c>Received</c>; any line delivered &gt; 0 → <c>PartiallyReceived</c>; none → <c>Approved</c>. Decimal, no floating point.
    /// The caller selects the receipts (the status writer reads the live <c>Posted</c> ones; the relink job its <c>Posted</c> scan):
    /// one filter, in one place, measured by sabotage.
    /// </summary>
    public static PoStatus ComputeStatus(PurchaseOrderEntity order, IEnumerable<GoodsReceipt> postedReceipts)
    {
        var delivered = QuantityByLine(postedReceipts);
        if (order.Lines.Count > 0 && order.Lines.All(l => delivered.GetValueOrDefault(l.PoLineId) >= Parse(l.Quantity)))
        {
            return PoStatus.Received;
        }

        return order.Lines.Any(l => delivered.GetValueOrDefault(l.PoLineId) > 0m) ? PoStatus.PartiallyReceived : PoStatus.Approved;
    }

    public static decimal Parse(string? quantity)
        => decimal.TryParse(quantity, QuantityStyle, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    public static string Format(decimal value) => value.ToString(CultureInfo.InvariantCulture);
}
