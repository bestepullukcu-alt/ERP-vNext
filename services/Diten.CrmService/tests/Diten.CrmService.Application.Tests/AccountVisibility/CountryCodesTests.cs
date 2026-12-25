using Diten.CrmService.Application.Features.Account.Visibility;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>MOD-0149-FU02 §4.2 — the country normalisation, the canonical-stored classes and the stored variants (S-22,
/// S-36). <see cref="StoredSamples"/> is the ONE shared sample set; the real-Mongo parity test writes the same set.</summary>
public sealed class CountryCodesTests
{
    /// <summary>§4.2 shared sample set: value, is canonical stored. <c>null</c> stands for both <c>null</c> and "field
    /// absent" (the repository test writes both).</summary>
    public static readonly IReadOnlyList<(string? Value, bool Canonical)> StoredSamples = new (string?, bool)[]
    {
        ("AZ", true), ("az", true), ("Az", false), (" tr ", false), ("TR\n", false), ("TR\r\n", false), ("\nTR", false),
        ("AZE", false), ("other", false), ("", false), (null, false),
    };

    public static TheoryData<string?, string?> NormalizeCases => new()
    {
        { "TR", "TR" }, { "tr", "TR" }, { " tr ", "TR" }, { "Az", "AZ" }, { "TR\n", "TR" }, { "\tuz\r\n", "UZ" },
        { "AZE", null }, { "other", null }, { "Azerbaijan", null }, { "", null }, { "   ", null }, { null, null },
        { "T", null }, { "T1", null }, { "ÇA", null }, { "T R", null },
    };

    [Theory]
    [MemberData(nameof(NormalizeCases))]
    public void Normalize_trims_uppercases_and_accepts_only_two_ascii_letters(string? input, string? expected)
        => Assert.Equal(expected, CountryCodes.Normalize(input));

    [Fact]
    public void IsCanonicalStored_is_exactly_two_ascii_upper_or_two_ascii_lower()
    {
        foreach (var (value, canonical) in StoredSamples)
        {
            Assert.True(canonical == CountryCodes.IsCanonicalStored(value), $"'{value}'");
        }

        Assert.False(CountryCodes.IsCanonicalStored("ÇA"));
        Assert.False(CountryCodes.IsCanonicalStored("A1"));
    }

    [Fact]
    public void Canonical_pattern_has_no_line_anchors_and_agrees_with_IsCanonicalStored()
    {
        Assert.DoesNotContain("^", CountryCodes.CanonicalStoredPattern);
        Assert.DoesNotContain("$", CountryCodes.CanonicalStoredPattern);
        var regex = new System.Text.RegularExpressions.Regex(CountryCodes.CanonicalStoredPattern);
        foreach (var (value, canonical) in StoredSamples.Where(s => s.Value is not null))
        {
            Assert.True(canonical == regex.IsMatch(value!), $"'{value}'");
        }
    }

    [Fact]
    public void StoredVariants_lists_both_cases_of_each_code_sorted()
        => Assert.Equal(new[] { "AZ", "TR", "az", "tr" }.OrderBy(x => x, StringComparer.Ordinal),
            CountryCodes.StoredVariants(new[] { "TR", "AZ" }).OrderBy(x => x, StringComparer.Ordinal));
}
