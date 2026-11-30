using System.Globalization;
using System.Text;
using Diten.InventoryService.Application.Features.WaveKpis;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// MOD-0180 DL-5 — the KPI series as CSV (pack §8.16): a header row in the reader's language, then one row per day — the SAME rows as the
/// JSON series. UTF-8 with BOM, CRLF, ',' separated. Numbers are written in the INVARIANT culture ('.' decimal) whatever the language; a value
/// the series does not have is an empty cell. A text cell that looks like a formula is neutralised (CSV injection — the MOD-0176 rule, an
/// own copy: another module's class is not shared).
/// </summary>
public static class WaveKpiCsv
{
    private const string LineEnd = "\r\n";

    public static byte[] Render(WaveKpiSeriesDto series, string language)
    {
        var text = new StringBuilder();
        text.Append(string.Join(',', WaveKpiText.Columns.Select(key => Cell(WaveKpiText.Of(language, key))))).Append(LineEnd);
        foreach (var day in series.Days)
        {
            text.Append(string.Join(',', Cell(day.Date), Number(day.ReleasedCount), Number(day.AvgCompletionMinutes), Number(day.CutoffHitRate),
                Number(day.LinesPerPickerHour))).Append(LineEnd);
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    public static string FileName(WaveKpiSeriesDto series) => $"wave-kpis-{series.From}-{series.To}.csv";

    /// <summary>
    /// A number as the file writes it: invariant culture ('.' decimal, no grouping, no trailing zeros), never the request's; a value the series
    /// lacks is an empty cell.
    /// </summary>
    public static string Number(decimal? value) => value?.ToString(NumberFormat, CultureInfo.InvariantCulture) ?? string.Empty;

    private const string NumberFormat = "0.####";

    /// <summary>A TEXT cell: a leading '=', '+', '-', '@', tab or CR is neutralised; a separator, a quote or a line break is quoted.</summary>
    public static string Cell(string? value)
    {
        var v = value ?? string.Empty;
        if (v.Length > 0 && v[0] is '=' or '+' or '-' or '@' or '\t' or '\r') v = "'" + v;
        return v.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? "\"" + v.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : v;
    }
}
