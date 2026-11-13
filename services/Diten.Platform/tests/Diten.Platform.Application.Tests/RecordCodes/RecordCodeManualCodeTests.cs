using Diten.Platform.Domain.Features.RecordCodes;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 AC-63 / AC-64 — the typed code of an İKİSİ DE record (RCS-001 §5.9, §5.10; Q-11 A, Q-12 A) and its reason
/// (RCS-001 §2; Q-9 A, Q-10 A), measured on the production Domain rule. The handlers' answers for the same values are measured
/// over Mongo in <c>RecordCodeAssignmentMongoTests</c>.
/// </summary>
public sealed class RecordCodeManualCodeTests
{
    [Theory]
    [InlineData("  denetim-01 ", "DENETIM-01")]
    [InlineData("ıslak", "ISLAK")]
    [InlineData("İzmir-Şube", "IZMIR-SUBE")]
    [InlineData("çğöşü", "CGOSU")]
    [InlineData("ÇĞİIÖŞÜ", "CGIIOSU")]
    public void AC63_normalisation_trims_turns_turkish_letters_to_ascii_and_upper_cases(string typed, string stored)
    {
        Assert.Equal(stored, RecordCodeManualCode.Normalize(typed));
        Assert.Equal(RecordCodeManualCodeVerdict.Valid, RecordCodeManualCode.Validate(typed, out var normalized));
        Assert.Equal(stored, normalized);
    }

    [Theory]
    [InlineData("Şube Açılışı")]
    [InlineData("A_B")]
    [InlineData("AB--C")]
    [InlineData("-AB")]
    [InlineData("AB-")]
    [InlineData("A")]
    [InlineData("AB€")]
    [InlineData("ＡＢ")]
    [InlineData("A.B")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AC63_a_malformed_code_is_format_invalid_never_silently_mended(string? typed) =>
        Assert.Equal(RecordCodeManualCodeVerdict.FormatInvalid, RecordCodeManualCode.Validate(typed, out _));

    [Fact]
    public void AC63_the_length_is_2_to_40()
    {
        Assert.Equal(RecordCodeManualCodeVerdict.Valid, RecordCodeManualCode.Validate("AB", out _));
        Assert.Equal(RecordCodeManualCodeVerdict.Valid, RecordCodeManualCode.Validate(new string('A', 40), out _));
        Assert.Equal(RecordCodeManualCodeVerdict.FormatInvalid, RecordCodeManualCode.Validate(new string('A', 41), out _));
        Assert.Equal(RecordCodeManualCodeVerdict.FormatInvalid, RecordCodeManualCode.Validate("A", out _));
    }

    [Theory]
    [InlineData("GMG-TTY-000050")]
    [InlineData("gmg-tty-000050")]
    [InlineData("GMG-TTY-1000000")]
    [InlineData("MYG-PAY-000001")]
    [InlineData("PLN-000001")]
    [InlineData("PLN-1234567")]
    public void AC63_a_code_the_counter_could_issue_is_pattern_reserved(string typed) =>
        Assert.Equal(RecordCodeManualCodeVerdict.PatternReserved, RecordCodeManualCode.Validate(typed, out _));

    [Theory]
    [InlineData("MYG-TTY-12345")]
    [InlineData("GMG-TT-000001")]
    [InlineData("DENETIM")]
    [InlineData("PLN-12345")]
    public void AC63_a_code_outside_both_patterns_is_accepted(string typed) =>
        Assert.Equal(RecordCodeManualCodeVerdict.Valid, RecordCodeManualCode.Validate(typed, out _));

    [Fact]
    public void AC63_the_ban_asks_RecordCodeFormat_not_a_copy_of_its_pattern()
    {
        // Seven digits: a copy written as [0-9]{6} would let it through (S-95).
        Assert.True(RecordCodeFormat.IsValidCode("GMG-TTY-1000000"));
        Assert.Equal(RecordCodeManualCodeVerdict.PatternReserved, RecordCodeManualCode.Validate("GMG-TTY-1000000", out _));
        Assert.True(RecordCodeFormat.IsValidPlatformCode("PLN-000001"));
        Assert.True(RecordCodeFormat.IsValidPlatformCode("PLN-1234567"));
        Assert.False(RecordCodeFormat.IsValidPlatformCode("PLN-12345"));
        Assert.False(RecordCodeFormat.IsValidPlatformCode("PLN-000001\n"));
        Assert.False(RecordCodeFormat.IsValidPlatformCode("GMG-TTY-000001"));
    }

    [Fact]
    public void AC64_reason_bounds()
    {
        foreach (var refused in new[] { null, "", "   ", new string('x', 9), "  " + new string('x', 9) + "  ", new string('x', 501) })
        {
            Assert.False(RecordCodeManualCode.TryReason(refused, out _), $"'{refused}' was accepted");
        }

        Assert.True(RecordCodeManualCode.TryReason(new string('x', 10), out var ten));
        Assert.Equal(10, ten.Length);
        Assert.True(RecordCodeManualCode.TryReason(new string('x', 500), out var fiveHundred));
        Assert.Equal(500, fiveHundred.Length);
        Assert.True(RecordCodeManualCode.TryReason("  Ekip kısaltmasına geçildi  ", out var trimmed));
        Assert.Equal("Ekip kısaltmasına geçildi", trimmed);
    }
}
