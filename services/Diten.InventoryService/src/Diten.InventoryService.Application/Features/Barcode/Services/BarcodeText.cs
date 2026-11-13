using System.Globalization;
using System.Resources;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>
/// MOD-0182's user-facing texts in the seven tenant languages (pack §8.3, §8.15, §8.16; AC-28): the scan result messages, the HTTP error
/// messages and the body notices, from <c>Resources/BarcodeText.{lang}.resx</c>. The language comes from the request's
/// <c>Accept-Language</c>; an unknown or missing language is English. No text is hard-coded in a handler — a handler names a key.
/// </summary>
public static class BarcodeText
{
    public const string Default = "en";

    public static readonly IReadOnlyList<string> Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private static readonly ResourceManager Resources =
        new("Diten.InventoryService.Application.Features.Barcode.Resources.BarcodeText", typeof(BarcodeText).Assembly);

    /// <summary>The first language tag of an <c>Accept-Language</c> value, by its primary subtag; anything else → English.</summary>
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

    /// <summary>The text in the language, falling back to English and then to the key itself; arguments are formatted invariantly.</summary>
    public static string Of(string language, string key, params object?[] args)
    {
        var text = Find(language, key) ?? Find(Default, key) ?? key;
        return args.Length == 0 ? text : string.Format(CultureInfo.InvariantCulture, text, args);
    }

    public static string ScanKey(string code) => "Scan." + code;

    public static string ErrorKey(string code) => "Error." + code;

    public static string NoticeKey(string code) => "Notice." + code;
}
