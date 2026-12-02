using System.Collections.Concurrent;
using System.Globalization;
using System.Resources;

namespace Diten.ProcurementService.Application.Features.Grn;

/// <summary>
/// MOD-0142-FU01 — the text of a GRN error code in the 7 tenant languages, from ONE source: the service family
/// <c>GrnErrorText_{lang}.resx</c> next to this file (embedded in the main assembly; Inventory's <c>ExpiryEvidenceText</c>
/// pattern — no satellite assembly, no culture lookup). A code without its own text (an upstream code passed through)
/// answers the generic <see cref="UpstreamKey"/> text with the code. The Web (DL-3) maps the same codes to its own resx.
/// </summary>
public static class GrnErrorText
{
    public const string UpstreamKey = "Grn.Error.Upstream";

    public static readonly IReadOnlyList<string> Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private static readonly ConcurrentDictionary<string, ResourceManager> Managers = new(StringComparer.Ordinal);

    /// <summary>The primary subtag of a language tag when it is one of the 7; anything else (or none) → en.</summary>
    public static string Normal(string? language)
    {
        var primary = (language ?? string.Empty).Split(',', ';')[0].Split('-', '_')[0].Trim().ToLowerInvariant();
        return Languages.Contains(primary) ? primary : "en";
    }

    public static string? Find(string key, string? language)
        => Managers.GetOrAdd(Normal(language), l => new ResourceManager($"{typeof(GrnErrorText).FullName}_{l}", typeof(GrnErrorText).Assembly))
            .GetString(key, CultureInfo.InvariantCulture);

    public static string Message(string code, string? language)
        => Find("Grn.Error." + code, language)
           ?? string.Format(CultureInfo.InvariantCulture, Find(UpstreamKey, language) ?? "{0}", code);
}
