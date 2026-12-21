namespace Diten.CrmService.Application.Features.Account.Visibility;

/// <summary>
/// MOD-0149-FU02 §4.2 — the ONE country-code normalisation of the row visibility (both sides: the stored
/// <c>Account.CountryRef</c> and MDM's <c>LegalEntity.CountryCode</c>). No regular expression: <c>$</c> would also match
/// before a final line break ("TR\n" would pass), so the rules are written as character checks.
/// </summary>
public static class CountryCodes
{
    /// <summary>The Mongo twin of <see cref="IsCanonicalStored"/>: the WHOLE string is two upper-case or two lower-case
    /// ASCII letters. <c>\A</c> / <c>\z</c> are the string anchors (never <c>^</c> / <c>$</c>, never an option): the
    /// unrecognized branch is <c>{ CountryRef: { $not: this } }</c>, which also catches a missing field and null.</summary>
    public const string CanonicalStoredPattern = @"\A(?:[A-Z]{2}|[a-z]{2})\z";

    /// <summary><c>Trim()</c> → upper case (invariant) → kept only when exactly two ASCII letters A–Z; otherwise null
    /// ("other", "AZE", "Azerbaijan", empty and null never match).</summary>
    public static string? Normalize(string? value)
    {
        if (value is null)
        {
            return null;
        }

        var upper = value.Trim().ToUpperInvariant();
        return upper.Length == 2 && IsUpper(upper[0]) && IsUpper(upper[1]) ? upper : null;
    }

    /// <summary>A stored value the country branch can match with an exact <c>$in</c>: not null, exactly two characters,
    /// both ASCII A–Z or both ASCII a–z. Anything else (" tr ", "Az", "TR\n", "AZE", "", null) is UNRECOGNIZED (OD-2).</summary>
    public static bool IsCanonicalStored(string? value)
        => value is { Length: 2 }
           && ((IsUpper(value[0]) && IsUpper(value[1])) || (IsLower(value[0]) && IsLower(value[1])));

    /// <summary>The stored spellings the country branch searches for: each normalised code in upper and lower case.</summary>
    public static IReadOnlyList<string> StoredVariants(IEnumerable<string> normalizedCodes)
        => normalizedCodes
            .Select(Normalize)
            .Where(c => c is not null)
            .Select(c => c!)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(c => c, StringComparer.Ordinal)
            .SelectMany(c => new[] { c, c.ToLowerInvariant() })
            .ToList();

    private static bool IsUpper(char c) => c is >= 'A' and <= 'Z';

    private static bool IsLower(char c) => c is >= 'a' and <= 'z';
}
