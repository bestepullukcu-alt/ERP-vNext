using Diten.ProcurementService.Domain.Entities;
using PurchaseOrderEntity = Diten.ProcurementService.Domain.Entities.PurchaseOrder;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-7 (owner decisions H-5, J-2; pack §3, §8, §12, §13) — whether an invoice may be captured, matched or cleared
/// against a purchase order. The ONE place that names the order statuses: an order that is not approved yet (<c>Draft</c>),
/// closed (<c>Closed</c>) or cancelled (<c>Cancelled</c> — a rejected order is cancelled too) is not invoiceable; an
/// <c>Approved</c>, <c>PartiallyReceived</c> or <c>Received</c> order is. The three invoice-match handlers call this helper and
/// never name a <see cref="PoStatus"/> value themselves, so the set cannot fall behind in one of them.
/// </summary>
public static class PurchaseOrderInvoiceability
{
    /// <summary>422 — the order is not invoiceable: capture, match, and an <c>approve</c> / <c>tolerance-override</c> resolution are refused.</summary>
    public const string NotInvoiceableCode = "PO_NOT_INVOICEABLE";

    private static readonly HashSet<PoStatus> NotInvoiceable = [PoStatus.Draft, PoStatus.Closed, PoStatus.Cancelled];

    /// <summary>True when an invoice may be captured, matched or cleared against <paramref name="order"/>.</summary>
    public static bool IsInvoiceable(PurchaseOrderEntity order) => !NotInvoiceable.Contains(order.Status);
}

/// <summary>
/// MOD-0143 DL-7 (owner decision D-03; pack §8, §12, §13) — segregation of duties: the user who captured an invoice cannot
/// resolve its exception (any of the three decisions, no setting turns it off, no exception for a tenant administrator).
/// </summary>
public static class InvoiceSegregationOfDuties
{
    /// <summary>403 — the caller captured this invoice and may not resolve its exception.</summary>
    public const string SelfResolutionForbiddenCode = "INVOICE_SELF_RESOLUTION_FORBIDDEN";
}
