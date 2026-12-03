using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.PurchaseOrder;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C5) — the purchase order list export's columns, in the screen's order: <c>poId</c>, <c>supplierId</c>, <c>status</c>, <c>totalAmount</c>, <c>currency</c>. No personal data is declared. Headers and statuses are the screen's words, in
/// the request culture (Resources/PurchaseOrderExport.*.resx, seven tenant languages).
/// </summary>
internal static class PurchaseOrderExportColumns
{
    public const string Screen = "purchase-orders";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.PurchaseOrderExport", typeof(PurchaseOrderExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    public static readonly ListExportColumnSet<PurchaseOrderDto> Set = new(
    [
        new("poId", c => Label("PoId", c), (x, _) => x.PoId),
        new("supplierId", c => Label("SupplierId", c), (x, _) => x.SupplierId),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString()),
        new("totalAmount", c => Label("TotalAmount", c), (x, _) => x.TotalAmount),
        new("currency", c => Label("Currency", c), (x, _) => x.Currency)
    ]);
}
