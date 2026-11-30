using System.Globalization;
using System.Resources;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

/// <summary>
/// MOD-0180 DL-5 — the words of the KPI CSV's header row in the seven tenant languages (pack §8.16), from ONE source:
/// <c>Features/WaveKpis/Resources/WaveKpiText.{lang}.resx</c> (the MOD-0182 <c>BarcodeText</c> pattern, an own copy). The language is the first
/// tag of the request's <c>Accept-Language</c> by its primary subtag; an unknown or missing language is English. No header text is written
/// in code.
/// </summary>
public static class WaveKpiText
{
    public const string Default = "en";

    public static readonly IReadOnlyList<string> Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    /// <summary>The CSV columns, in order — one resx key each.</summary>
    public static readonly IReadOnlyList<string> Columns =
        ["Csv.Date", "Csv.ReleasedCount", "Csv.AvgCompletionMinutes", "Csv.CutoffHitRate", "Csv.LinesPerPickerHour"];

    private static readonly ResourceManager Resources =
        new("Diten.InventoryService.Application.Features.WaveKpis.Resources.WaveKpiText", typeof(WaveKpiText).Assembly);

    public static string Normal(string? acceptLanguage)
    {
        if (string.IsNullOrWhiteSpace(acceptLanguage)) return Default;
        var first = acceptLanguage.Split(',')[0].Split(';')[0].Trim();
        var primary = first.Split('-', '_')[0].ToLowerInvariant();
        return Languages.Contains(primary, StringComparer.Ordinal) ? primary : Default;
    }

    /// <summary>The text of <paramref name="key"/> in <paramref name="language"/>; null when the key does not exist in that language.</summary>
    public static string? Find(string language, string key)
    {
        try
        {
            return Resources.GetString(key, CultureInfo.GetCultureInfo(language));
        }
        catch (MissingManifestResourceException)
        {
            return null;
        }
    }

    public static string Of(string language, string key) => Find(language, key) ?? Find(Default, key) ?? key;
}
