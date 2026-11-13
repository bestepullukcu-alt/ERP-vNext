using System.Globalization;
using System.Text.RegularExpressions;

namespace Diten.InventoryService.Domain.WavePlanning.Rules;

/// <summary>
/// The bin code as LOCATION v1.1's bulk code format (pack §8.7): <c>{aisle}-{rack}-{level}-{position}</c>, the aisle a letter or 1–3 digits.
/// A code in another format has no aisle (the route falls back to code order, DL-2).
/// </summary>
public static partial class WaveLocationRules
{
    /// <summary>The aisle of a bin code, or null when the code is not in the bulk format.</summary>
    public static string? Aisle(string? binCode)
    {
        var match = binCode is null ? Match.Empty : BinCode().Match(binCode);
        return match.Success ? match.Groups["aisle"].Value : null;
    }

    /// <summary>The four parts of a bin code in the bulk format, or null (the route's fallback, pack §8.7 rule 5).</summary>
    public static WaveBinAddress? Parse(string? binCode)
    {
        var match = binCode is null ? Match.Empty : BinCode().Match(binCode);
        if (!match.Success) return null;
        var aisle = match.Groups["aisle"].Value;
        // letters before numbers inside a zone; a letter by its place in the alphabet, a number by its value
        var rank = char.IsAsciiLetter(aisle[0]) ? char.ToUpperInvariant(aisle[0]) - 'A' : 26 + int.Parse(aisle, CultureInfo.InvariantCulture);
        return new WaveBinAddress(aisle, rank, int.Parse(match.Groups["rack"].Value, CultureInfo.InvariantCulture),
            int.Parse(match.Groups["level"].Value, CultureInfo.InvariantCulture), int.Parse(match.Groups["pos"].Value, CultureInfo.InvariantCulture));
    }

    [GeneratedRegex("^(?<aisle>[A-Za-z]|[0-9]{1,3})-(?<rack>[0-9]{2})-(?<level>[0-9]{2})-(?<pos>[0-9]{2})$", RegexOptions.CultureInvariant)]
    private static partial Regex BinCode();
}

/// <summary>A bin code read as aisle / rack / level / position; <see cref="AisleRank"/> orders the aisles of a zone (letters first).</summary>
public sealed record WaveBinAddress(string Aisle, int AisleRank, int Rack, int Level, int Position);
