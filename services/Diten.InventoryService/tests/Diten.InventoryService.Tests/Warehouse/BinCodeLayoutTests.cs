using Diten.InventoryService.Domain.Rules;
using Xunit;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU02 DL-1 — AC-2 and the order of AC-3 on the production <see cref="BinCodeLayout"/> (pack §8.1): every code
/// <c>LocationHierarchyRules.PlanBulkBins</c> generates parses and formats back byte-equal; the refusal table is unplaced; the pattern is
/// <c>\A…\z</c>-anchored (S-FU02-2, S-FU02-3); digit aisles sort by number (S-FU02-4).
/// </summary>
public sealed class BinCodeLayoutTests
{
    public static TheoryData<string, string, int, int, int, int, int> Plans() => new()
    {
        { "A", "Z", 1, 1, 1, 1, 1 },     // every letter aisle
        { "A", "B", 1, 3, 1, 2, 3 },
        { "1", "12", 1, 2, 1, 1, 2 },    // digit aisles 1…12, no padding
        { "001", "003", 1, 1, 1, 1, 1 }, // three-digit aisles keep their width
        { "C", "C", 98, 99, 98, 99, 99 } // the upper bounds of rack / level / position
    };

    /// <summary>AC-2: round trip over generated codes — parse, then format byte-equal.</summary>
    [Theory]
    [MemberData(nameof(Plans))]
    public void AC2_every_generated_code_parses_and_formats_back_byte_equal(string aisleFrom, string aisleTo, int rackFrom, int rackTo, int levelFrom,
        int levelTo, int positions)
    {
        var plan = LocationHierarchyRules.PlanBulkBins(aisleFrom, aisleTo, rackFrom, rackTo, levelFrom, levelTo, positions, out var error);
        Assert.Null(error);
        var codes = plan!.Codes();
        Assert.NotEmpty(codes);
        foreach (var code in codes)
        {
            Assert.True(BinCodeLayout.TryParse(code, out var slot), code);
            Assert.Equal(code, slot.Code);
        }
    }

    [Fact]
    public void AC2_the_parts_are_read_from_the_code_and_the_aisle_keeps_its_spelling()
    {
        Assert.True(BinCodeLayout.TryParse("A-01-02-03", out var a));
        Assert.Equal(new BinSlot("A", 1, 2, 3), a);
        Assert.True(BinCodeLayout.TryParse("001-99-10-01", out var b));
        Assert.Equal(new BinSlot("001", 99, 10, 1), b);
        Assert.True(BinCodeLayout.TryParse("01-01-01-01", out var c));
        Assert.Equal("01", c.Aisle);
    }

    /// <summary>AC-2 refusal table (S-FU02-2: a 1–2 digit rack or <c>00</c> → red; S-FU02-3: <c>$</c> instead of <c>\z</c> → the "\n" row is red).</summary>
    [Theory]
    [InlineData("A-1-01-01")]          // single-digit rack
    [InlineData("A-00-01-01")]         // 00
    [InlineData("A-01-00-01")]
    [InlineData("A-01-01-00")]
    [InlineData("a-01-01-01")]         // lower case (CodePattern admits it, the layout does not)
    [InlineData("AB-01-01-01")]        // two-letter aisle
    [InlineData("1234-01-01-01")]      // four-digit aisle
    [InlineData("A-01-01-01-01")]      // fifth part
    [InlineData(" A-01-01-01")]        // leading space
    [InlineData("A-01-01-01\n")]       // trailing line break
    [InlineData("A-01-01-01\r\n")]
    [InlineData("A-01-01-01 ")]        // trailing space
    [InlineData("WH2-A-01-01-01")]     // prefix
    [InlineData("A-01-01-100")]        // three-digit position
    [InlineData("A-01-01-1")]
    [InlineData("٣-01-01-01")]         // a non-ASCII digit (\d would admit it)
    [InlineData("")]
    public void AC2_the_refusal_table_is_unplaced(string code)
    {
        Assert.False(BinCodeLayout.TryParse(code, out _));
    }

    [Fact]
    public void AC2_null_is_unplaced() => Assert.False(BinCodeLayout.TryParse(null, out _));

    /// <summary>AC-3 order (§8.1, K-3): letters A→Z, then digit aisles by number (9 &lt; 10; S-FU02-4), equal number shorter first; then rack, level, position.</summary>
    [Fact]
    public void AC3_letter_aisles_first_then_digit_aisles_by_number_then_rack_level_position()
    {
        string[] shuffled = ["10-01-01-01", "B-01-01-01", "9-01-01-01", "001-01-01-01", "A-02-01-01", "01-01-01-01", "A-01-02-01", "1-01-01-01",
            "A-01-01-02", "A-01-01-01", "2-01-01-01"];
        var ordered = shuffled.Select(c => BinCodeLayout.TryParse(c, out var s) ? s : throw new InvalidOperationException(c))
            .OrderBy(s => s, BinCodeLayout.Order).Select(s => s.Code).ToArray();
        Assert.Equal(new[]
        {
            "A-01-01-01", "A-01-01-02", "A-01-02-01", "A-02-01-01", "B-01-01-01",
            "1-01-01-01", "01-01-01-01", "001-01-01-01", "2-01-01-01", "9-01-01-01", "10-01-01-01"
        }, ordered);
    }
}
