using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.Sourcing;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5, AC-C5) — the RFx list export's columns, in the screen's order: <c>rfxId</c>, <c>type</c>, <c>title</c>, <c>status</c>, <c>closesAt</c>. No bids, prices or scores. Headers and types and statuses are the screen's words, in
/// the request culture (Resources/RfxEventExport.*.resx, seven tenant languages).
/// </summary>
internal static class RfxEventExportColumns
{
    public const string Screen = "rfx-events";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.RfxEventExport", typeof(RfxEventExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    private static string Date(DateTimeOffset? value, CultureInfo culture) =>
        value is { } v ? v.UtcDateTime.ToString("g", culture) : string.Empty;

    public static readonly ListExportColumnSet<RfxEventDto> Set = new(
    [
        new("rfxId", c => Label("RfxId", c), (x, _) => x.RfxId),
        new("type", c => Label("Type", c), (x, c) => Text.GetString("Type" + x.Type, c) ?? x.Type.ToString()),
        new("title", c => Label("RfxTitle", c), (x, _) => x.Title),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString()),
        new("closesAt", c => Label("ClosesAt", c), (x, c) => Date(x.ClosesAt, c))
    ]);
}
