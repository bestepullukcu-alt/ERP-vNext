using System.Text;
using System.Text.RegularExpressions;

namespace Diten.Platform.Domain.Features.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 §8.17 (RCS-001 §5.9, §5.10; Q-11 A, Q-12 A, Q-9 A, Q-10 A) — a code the user types for an İKİSİ DE
/// record, and the reason that must come with it.
///
/// <para><b>Normalisation</b> is one way and fixed: trim, the Turkish letters to their ASCII capital (§5.10), then
/// <see cref="string.ToUpperInvariant"/>. Nothing else is changed — a space, an underscore, a dot or any other mark is NOT
/// turned into something valid; it is refused, so the user sees exactly what will be stored.</para>
///
/// <para><b>The automatic-pattern ban</b> (§5.9): a normalised code the counter could one day issue is refused. The patterns
/// are <see cref="RecordCodeFormat.IsValidCode"/> and <see cref="RecordCodeFormat.IsValidPlatformCode"/> — never a copy.</para>
/// </summary>
public static class RecordCodeManualCode
{
    public const int MinimumLength = 2;
    public const int MaximumLength = 40;
    public const int MinimumReasonLength = 10;
    public const int MaximumReasonLength = 500;

    private static readonly Regex Shape = new(@"^[A-Z0-9]+(?:-[A-Z0-9]+)*\z", RegexOptions.CultureInvariant);

    private static readonly IReadOnlyDictionary<char, char> TurkishToAscii = new Dictionary<char, char>
    {
        ['Ç'] = 'C', ['Ğ'] = 'G', ['İ'] = 'I', ['I'] = 'I', ['Ö'] = 'O', ['Ş'] = 'S', ['Ü'] = 'U',
        ['ç'] = 'C', ['ğ'] = 'G', ['ı'] = 'I', ['i'] = 'I', ['ö'] = 'O', ['ş'] = 'S', ['ü'] = 'U'
    };

    /// <summary>Trim, Turkish letters to ASCII capitals, upper-case invariant; <c>null</c> stays <c>null</c>.</summary>
    public static string? Normalize(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var trimmed = value.Trim();
        var builder = new StringBuilder(trimmed.Length);
        foreach (var character in trimmed)
        {
            builder.Append(TurkishToAscii.TryGetValue(character, out var ascii) ? ascii : character);
        }

        return builder.ToString().ToUpperInvariant();
    }

    /// <summary>The verdict on a typed code; <paramref name="normalized"/> is what is stored and recorded when it is valid.</summary>
    public static RecordCodeManualCodeVerdict Validate(string? value, out string normalized)
    {
        normalized = Normalize(value) ?? string.Empty;
        if (normalized.Length is < MinimumLength or > MaximumLength || !Shape.IsMatch(normalized))
        {
            return RecordCodeManualCodeVerdict.FormatInvalid;
        }

        return RecordCodeFormat.IsValidCode(normalized) || RecordCodeFormat.IsValidPlatformCode(normalized)
            ? RecordCodeManualCodeVerdict.PatternReserved
            : RecordCodeManualCodeVerdict.Valid;
    }

    /// <summary>The reason, trimmed, holds 10–500 characters; nothing else is changed (Turkish letters are kept).</summary>
    public static bool TryReason(string? value, out string trimmed)
    {
        trimmed = value?.Trim() ?? string.Empty;
        return trimmed.Length is >= MinimumReasonLength and <= MaximumReasonLength;
    }
}

public enum RecordCodeManualCodeVerdict
{
    Valid = 1,
    FormatInvalid = 2,
    PatternReserved = 3
}
