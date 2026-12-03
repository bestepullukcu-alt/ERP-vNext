using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.Grn;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5, AC-C5) — the GRN list export's columns, in the screen's order: <c>grnId</c>, <c>poId</c>, <c>receivedAt</c>, <c>status</c>. Header rows only: no lines, lots, serials, stock quantities or balances (shadow-stock rule). Headers and statuses are the screen's words, in
/// the request culture (Resources/GrnExport.*.resx, seven tenant languages).
/// </summary>
internal static class GrnExportColumns
{
    public const string Screen = "grn";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.GrnExport", typeof(GrnExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    private static string Date(DateTimeOffset? value, CultureInfo culture) =>
        value is { } v ? v.UtcDateTime.ToString("g", culture) : string.Empty;

    public static readonly ListExportColumnSet<GrnResponseDto> Set = new(
    [
        new("grnId", c => Label("GrnId", c), (x, _) => x.GrnId),
        new("poId", c => Label("PoId", c), (x, _) => x.PoId),
        new("receivedAt", c => Label("ReceivedAt", c), (x, c) => Date(x.ReceivedAt, c)),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString())
    ]);
}
