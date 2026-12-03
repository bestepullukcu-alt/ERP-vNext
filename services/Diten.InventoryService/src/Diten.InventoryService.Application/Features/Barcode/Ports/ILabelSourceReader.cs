using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Warehouse.Enums;

namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>A LOCATION node a print source names: its code, its type and whether it is a labelable shelf itself.</summary>
public sealed record LabelSourceNode(Guid Id, string Code, LocationType Type, bool Labelable);

/// <summary>
/// One shelf a shelf label is printed for (pack §8.9 <c>Location</c>): the bin code (the barcode's content — the same string MOD-0178 finds a
/// scanned shelf by), the warehouse / zone path (codes, warehouse first) and the WMS roles in force on it (its own and its ancestors').
/// </summary>
public sealed record LabelShelf(Guid Id, string Code, string WarehousePath, IReadOnlyList<WarehouseRole> Roles);

/// <summary>
/// MOD-0182's read of LOCATION and of MOD-0178's location roles for a shelf label (pack §8.9; CT F-5) — <c>Find</c> only, through the owners'
/// collection constants, bound to the caller's Tenant + LegalEntity (another company's node does not exist). A labelable shelf is what a
/// scan resolves a shelf code to: an ACTIVE, stockable Bin or StorageLocation. A failure is <c>BarcodeStoreUnavailableException</c> (503).
/// </summary>
public interface ILabelSourceReader
{
    /// <summary>The company's ACTIVE node; null = none (unknown, inactive, another company's).</summary>
    Task<LabelSourceNode?> NodeAsync(Guid locationId, CancellationToken cancellationToken = default);

    /// <summary>The labelable shelves below <paramref name="nodeId"/>, by code; at most <paramref name="take"/> (the caller asks one more than it accepts).</summary>
    Task<IReadOnlyList<Guid>> LabelableBelowAsync(Guid nodeId, int take, CancellationToken cancellationToken = default);

    /// <summary>The shelves with their path and roles, by code.</summary>
    Task<IReadOnlyList<LabelShelf>> ShelvesAsync(IReadOnlyCollection<Guid> shelfIds, CancellationToken cancellationToken = default);
}
