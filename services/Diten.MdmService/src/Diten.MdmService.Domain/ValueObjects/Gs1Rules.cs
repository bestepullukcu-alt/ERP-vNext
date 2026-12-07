namespace Diten.MdmService.Domain.ValueObjects;

/*
 * MOD-0290-FU07 DL-1 — the GS1 rules of the identifier ledger (pack §12):
 *  - a GTIN is entered as 8, 12, 13 or 14 ASCII digits, left-padded with zeros to GTIN-14, and its GS1 mod-10 check
 *    digit must hold (the Finished Good door keeps its own rule: exactly 14 digits, StockBehaviourRules.IsValidGtin14);
 *  - Own: the 13 digits after the indicator start with an ACTIVE company prefix of the tenant; a GTIN-8 is never Own
 *    (a GS1-8 prefix is not a company prefix — external source, not verified in the repository);
 *  - a company prefix is 4–12 digits and is neither a prefix nor an extension of another active prefix.
 */
public static class Gs1Rules
{
    public const int GtinLength = 14;
    public const int MinimumPrefixLength = 4;
    public const int MaximumPrefixLength = 12;

    /// <summary>The GTIN-14 of an 8 / 12 / 13 / 14-digit input with a valid check digit; null otherwise.</summary>
    public static string? ToGtin14(string? input)
    {
        if (input is null || input.Length is not (8 or 12 or 13 or 14) || !input.All(char.IsAsciiDigit)) return null;
        var gtin = input.PadLeft(GtinLength, '0');
        return StockBehaviourRules.IsValidGtin14(gtin) ? gtin : null;
    }

    /// <summary>True when the input was entered as a GTIN-8 (8 digits) — such a GTIN is never Own.</summary>
    public static bool IsGtin8Input(string? input) => input is { Length: 8 };

    public static bool IsValidPrefix(string? prefix) =>
        prefix is { Length: >= MinimumPrefixLength and <= MaximumPrefixLength } && prefix.All(char.IsAsciiDigit);

    /// <summary>True when the GTIN-14 (after its indicator digit) starts with the prefix.</summary>
    public static bool StartsWithPrefix(string gtin14, string prefix) =>
        gtin14.Length == GtinLength && gtin14.AsSpan(1).StartsWith(prefix.AsSpan(), StringComparison.Ordinal);

    /// <summary>
    /// The active prefix an Own GTIN falls under (the longest one), or null when the GTIN is not Own-able: entered as a
    /// GTIN-8, or under no active prefix. The caller passes ACTIVE prefixes only.
    /// </summary>
    public static T? OwnPrefix<T>(string rawInput, string gtin14, IEnumerable<T> activePrefixes, Func<T, string> prefixOf)
        where T : class =>
        IsGtin8Input(rawInput)
            ? null
            : activePrefixes.Where(prefix => StartsWithPrefix(gtin14, prefixOf(prefix)))
                .OrderByDescending(prefix => prefixOf(prefix).Length)
                .FirstOrDefault();

    /// <summary>A new prefix conflicts with an active one it equals, extends or is extended by.</summary>
    public static bool PrefixConflicts(string candidate, IEnumerable<string> activePrefixes) =>
        activePrefixes.Any(active => active.StartsWith(candidate, StringComparison.Ordinal)
                                     || candidate.StartsWith(active, StringComparison.Ordinal));
}
