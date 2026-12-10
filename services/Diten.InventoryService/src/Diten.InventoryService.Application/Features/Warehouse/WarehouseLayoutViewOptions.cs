namespace Diten.InventoryService.Application.Features.Warehouse;

/// <summary>
/// <c>Warehouse:LayoutView</c> (MOD-0178-FU02 §8.2 step 4, K-4): above <see cref="MaxBins"/> bins in the scope the layout view answers
/// <c>requiresScope: true</c> and reads no bin and no balance (memory and answer-size bound). The value is the screen's
/// <c>data_mode_max_rows</c> as well.
/// </summary>
public sealed class WarehouseLayoutViewOptions
{
    public const string SectionName = "Warehouse:LayoutView";

    /// <summary>TEMPORARY 5 000 (K-4, pack r4 F-2) — not measured; the final value is written after the §8.7 measurement (a pack revision).</summary>
    public int MaxBins { get; set; } = 5000;
}
