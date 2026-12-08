using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.InvoiceMatch;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5, AC-C5) — the exception queue export's columns (sahip kararı V-1), in the screen's order: <c>invoiceId</c>, <c>poId</c>, <c>reasonCode</c>, <c>status</c>. No amounts, prices, lines, resolution notes or personal data. Headers and reasons and statuses are the screen's words, in
/// the request culture (Resources/MatchExceptionExport.*.resx, seven tenant languages).
/// </summary>
internal static class MatchExceptionExportColumns
{
    public const string Screen = "invoice-match-exceptions";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.MatchExceptionExport", typeof(MatchExceptionExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    public static readonly ListExportColumnSet<MatchExceptionDto> Set = new(
    [
        new("invoiceId", c => Label("InvoiceId", c), (x, _) => x.InvoiceId),
        new("poId", c => Label("PoId", c), (x, _) => x.PoId),
        new("reasonCode", c => Label("ReasonCode", c), (x, c) => Text.GetString("Reason" + x.ReasonCode, c) ?? x.ReasonCode.ToString()),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString())
    ]);
}
