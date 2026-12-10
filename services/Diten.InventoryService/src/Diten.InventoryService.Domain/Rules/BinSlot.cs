using System.Globalization;

namespace Diten.InventoryService.Domain.Rules;

/// <summary>
/// MOD-0178-FU02 §8.1 — the place a K-12 bin code names: <see cref="Aisle"/> exactly as written in the code (one letter <c>A</c>–<c>Z</c> or 1–3
/// digits; the zero padding is kept — <c>1</c>, <c>01</c> and <c>001</c> are three aisles), rack / level / position 1–99. Produced only by
/// <see cref="BinCodeLayout.TryParse"/>; <see cref="Code"/> formats it back byte-equal to the parsed code.
/// </summary>
public sealed record BinSlot(string Aisle, int Rack, int Level, int Position)
{
    /// <summary><c>{AISLE}-{RACK:00}-{LEVEL:00}-{POS:00}</c> — the <c>LocationHierarchyRules.PlanBulkBins</c> shape.</summary>
    public string Code => string.Create(CultureInfo.InvariantCulture, $"{Aisle}-{Rack:00}-{Level:00}-{Position:00}");
}
