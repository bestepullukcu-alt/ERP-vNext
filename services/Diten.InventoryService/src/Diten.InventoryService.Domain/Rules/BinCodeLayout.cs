using System.Globalization;
using System.Text.RegularExpressions;

namespace Diten.InventoryService.Domain.Rules;

/// <summary>
/// MOD-0178-FU02 §8.1 (O-5, K-3) — the layout of a bin is read from its code ONLY, strictly. A code is placed when it is exactly the K-12 shape
/// <c>LocationHierarchyRules.PlanBulkBins</c> generates: aisle one letter <c>A</c>–<c>Z</c> or 1–3 digits, rack / level / position
/// <c>01</c>–<c>99</c> (two digits, never <c>00</c>). Anything else — lower case, a prefix, a fifth part, a single-digit rack, a leading or
/// trailing space, a trailing line break — is "unplaced". The pattern is anchored with <c>\A</c> / <c>\z</c> (in .NET <c>$</c> also matches
/// before a final <c>\n</c>), digits are <c>[0-9]</c> (<c>\d</c> admits other Unicode digits), no <c>IgnoreCase</c>, no trimming.
/// Framework-free; no I/O.
/// </summary>
public static partial class BinCodeLayout
{
    /// <summary>Parses <paramref name="code"/> (the stored <c>Location.Code</c>, never <c>CodeNormalized</c>); false = unplaced.</summary>
    public static bool TryParse(string? code, out BinSlot slot)
    {
        slot = null!;
        if (code is null) return false;
        var match = Pattern().Match(code);
        if (!match.Success) return false;
        slot = new BinSlot(match.Groups[1].Value, Part(match.Groups[2].Value), Part(match.Groups[3].Value), Part(match.Groups[4].Value));
        return true;
    }

    /// <summary>
    /// §8.1 order (K-3): letter aisles <c>A</c>→<c>Z</c> first, then digit aisles by their number ascending (equal number: the shorter spelling
    /// first — <c>1</c> &lt; <c>01</c> &lt; <c>001</c>, three different aisles); then rack, level, position ascending.
    /// </summary>
    public static int Compare(BinSlot x, BinSlot y)
    {
        var aisle = CompareAisle(x.Aisle, y.Aisle);
        if (aisle != 0) return aisle;
        var rack = x.Rack.CompareTo(y.Rack);
        if (rack != 0) return rack;
        var level = x.Level.CompareTo(y.Level);
        return level != 0 ? level : x.Position.CompareTo(y.Position);
    }

    /// <summary><see cref="Compare"/> as a comparer (for <c>OrderBy</c>).</summary>
    public static IComparer<BinSlot> Order { get; } = Comparer<BinSlot>.Create(Compare);

    private static int CompareAisle(string x, string y)
    {
        var xLetter = IsLetter(x);
        var yLetter = IsLetter(y);
        if (xLetter != yLetter) return xLetter ? -1 : 1;
        if (xLetter) return string.CompareOrdinal(x, y);
        var number = int.Parse(x, NumberStyles.None, CultureInfo.InvariantCulture).CompareTo(int.Parse(y, NumberStyles.None, CultureInfo.InvariantCulture));
        return number != 0 ? number : x.Length.CompareTo(y.Length);
    }

    private static bool IsLetter(string aisle) => aisle.Length == 1 && aisle[0] is >= 'A' and <= 'Z';

    private static int Part(string twoDigits) => int.Parse(twoDigits, NumberStyles.None, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\A([A-Z]|[0-9]{1,3})-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])\z", RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}
