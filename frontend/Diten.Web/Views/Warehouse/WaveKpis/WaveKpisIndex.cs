namespace Diten.Web.Views.Warehouse.WaveKpis;

/// <summary>MOD-0180 DL-5 — the resource marker of the Wave Performance page (<c>WaveKpisIndex.{lang}.resx</c>, 7 languages).</summary>
public sealed class WaveKpisIndex
{
    /// <summary>
    /// The page action's decision (UAS-001, pack AC-54): <c>ViewData[AllowedKey] = true</c> only when the reader holds
    /// <c>warehouse.waves.kpis.read</c>. The view draws the page for <c>true</c> and the access explanation for anything else.
    /// </summary>
    public const string AllowedKey = "WaveKpis.Allowed";

    /// <summary>The four daily series (draft <c>WaveKpiSeries.days[]</c>), in the order the page draws them: resx suffix → wire member.</summary>
    public static readonly IReadOnlyList<(string Name, string Member)> Series =
    [
        ("Released", "releasedCount"),
        ("AvgCompletion", "avgCompletionMinutes"),
        ("CutoffHitRate", "cutoffHitRate"),
        ("LinesPerPickerHour", "linesPerPickerHour")
    ];
}
