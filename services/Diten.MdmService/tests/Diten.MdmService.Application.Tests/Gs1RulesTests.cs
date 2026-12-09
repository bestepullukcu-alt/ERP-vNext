using Diten.MdmService.Domain.ValueObjects;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 — the GS1 rules of the identifier ledger (pack §12), on the production rule class: padding to
/// GTIN-14, the check digit, the Own prefix rule (active prefixes only, never a GTIN-8) and the prefix-of-a-prefix conflict.
/// </summary>
public sealed class Gs1RulesTests
{
    [Theory]
    [InlineData("96385074", "00000096385074")]          // GTIN-8
    [InlineData("036000291452", "00036000291452")]      // GTIN-12 (UPC-A)
    [InlineData("4006381333931", "04006381333931")]     // GTIN-13 (EAN-13)
    [InlineData("14006381333938", "14006381333938")]    // GTIN-14 stays as it is
    public void Eight_twelve_and_thirteen_digit_gtins_are_left_padded_to_fourteen(string input, string gtin14)
    {
        Assert.Equal(gtin14, Gs1Rules.ToGtin14(input));
        Assert.True(StockBehaviourRules.IsValidGtin14(Gs1Rules.ToGtin14(input)));
    }

    [Theory]
    [InlineData("4006381333932")]       // wrong check digit
    [InlineData("14006381333939")]      // wrong check digit (14)
    [InlineData("140063813339380")]     // 15 digits
    [InlineData("400638133393A")]       // a letter
    [InlineData("4006381333")]          // 10 digits
    [InlineData("")]
    [InlineData(null)]
    [InlineData("４００６３８１３３３９３１")] // full-width digits are not ASCII
    public void A_wrong_check_digit_fifteen_digits_or_a_letter_is_invalid(string? input) =>
        Assert.Null(Gs1Rules.ToGtin14(input));

    private sealed record Prefix(string Value);

    [Fact]
    public void Own_needs_an_active_prefix_and_gtin8_is_never_own()
    {
        var active = new[] { new Prefix("868001234"), new Prefix("8680012") };
        // The 13 digits after the indicator start with the prefix; the longest active prefix wins.
        Assert.Equal("868001234", Gs1Rules.OwnPrefix("08680012345003", "08680012345003", active, p => p.Value)!.Value);
        Assert.Equal("868001234", Gs1Rules.OwnPrefix("18680012345000", "18680012345000", active, p => p.Value)!.Value);
        // Under no prefix: not Own.
        Assert.Null(Gs1Rules.OwnPrefix("4006381333931", "04006381333931", active, p => p.Value));
        // With no active prefix at all: not Own (the caller passes ACTIVE prefixes only).
        Assert.Null(Gs1Rules.OwnPrefix("08680012345003", "08680012345003", Array.Empty<Prefix>(), p => p.Value));
        // A GTIN-8 is never Own, even when its padded digits happen to start with an active prefix.
        var gtin8 = Gs1Rules.ToGtin14("96385074")!;
        Assert.Null(Gs1Rules.OwnPrefix("96385074", gtin8, new[] { new Prefix("000009") }, p => p.Value));
        Assert.NotNull(Gs1Rules.OwnPrefix("00000096385074", gtin8, new[] { new Prefix("000009") }, p => p.Value));
    }

    [Fact]
    public void A_prefix_that_extends_or_is_extended_by_an_active_prefix_conflicts()
    {
        var active = new[] { "8680012", "5901234" };
        Assert.True(Gs1Rules.PrefixConflicts("868001234", active));   // extends an active prefix
        Assert.True(Gs1Rules.PrefixConflicts("86800", active));       // is extended by one
        Assert.True(Gs1Rules.PrefixConflicts("8680012", active));     // equal
        Assert.False(Gs1Rules.PrefixConflicts("868002", active));
        Assert.False(Gs1Rules.PrefixConflicts("8680013", Array.Empty<string>()));
        // 4–12 digits only.
        Assert.True(Gs1Rules.IsValidPrefix("8680"));
        Assert.True(Gs1Rules.IsValidPrefix("868001234567"));
        Assert.False(Gs1Rules.IsValidPrefix("868"));
        Assert.False(Gs1Rules.IsValidPrefix("8680012345678"));
        Assert.False(Gs1Rules.IsValidPrefix("86800A"));
        Assert.False(Gs1Rules.IsValidPrefix(null));
    }
}
