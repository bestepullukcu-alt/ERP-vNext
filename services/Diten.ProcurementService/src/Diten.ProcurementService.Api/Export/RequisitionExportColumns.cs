using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.ProcurementService.Application.Features.Requisition;

namespace Diten.ProcurementService.Api.Export;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C5; §8 Revizyon 5 / 6) — the requisition list export's columns, in the
/// screen's order: <c>requisitionId</c>, <c>status</c>, <c>lineCount</c>, <c>needBy</c>. No personal data
/// (<c>SubmittedBy</c>, <c>DecidedBy</c>) is declared, so none can be asked for. Headers and statuses are the screen's
/// words, in the request culture (Resources/RequisitionExport.*.resx, seven tenant languages).
/// <c>lineCount</c> = number of lines; <c>needBy</c> = the EARLIEST filled line date, an empty cell when no line has one
/// (the screen's <c>-</c> placeholder is not written) — the same rule as the screen's <c>earliestNeedBy</c>.
/// </summary>
internal static class RequisitionExportColumns
{
    public const string Screen = "requisitions";

    private static readonly ResourceManager Text = new("Diten.ProcurementService.Api.Resources.RequisitionExport", typeof(RequisitionExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    /// <summary>The earliest filled <c>needBy</c> of the lines (a date comparison), or <c>null</c> when none is filled.</summary>
    public static string? EarliestNeedBy(IEnumerable<RequisitionLineDto> lines)
    {
        DateOnly? earliest = null;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line.NeedBy)) continue;
            var text = line.NeedBy.Trim();
            var date = DateOnly.TryParseExact(text.Length >= 10 ? text[..10] : text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? d
                : (DateOnly?)null;
            if (date is null) continue;
            if (earliest is null || date < earliest) earliest = date;
        }

        return earliest?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static readonly ListExportColumnSet<RequisitionDto> Set = new(
    [
        new("requisitionId", c => Label("RequisitionId", c), (x, _) => x.RequisitionId),
        new("status", c => Label("Status", c), (x, c) => Text.GetString("Status" + x.Status, c) ?? x.Status.ToString()),
        new("lineCount", c => Label("LineCount", c), (x, _) => x.Lines.Count.ToString(CultureInfo.InvariantCulture)),
        new("needBy", c => Label("NeedBy", c), (x, _) => EarliestNeedBy(x.Lines))
    ]);
}
