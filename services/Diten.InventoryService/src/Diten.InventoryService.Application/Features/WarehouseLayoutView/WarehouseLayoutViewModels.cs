using Diten.InventoryService.Application.Features.Warehouse;

namespace Diten.InventoryService.Application.Features.WarehouseLayoutView;

// MOD-0178-FU02 §4.1 wire shapes — read-only, nothing stored. JSON null is never written: a member that does not apply is ABSENT (the host
// omits null members — Program.cs WhenWritingNull). Ids are lower-case "D" strings, status / type the LocationStatus / LocationType names,
// aisle the code's own spelling (zero padding kept), rack / level / position integers 1–99, qty a WMS-BUNDLE Quantity decimal string.

/// <summary>
/// The layout of one warehouse (or one Zone / StorageLocation of it). <see cref="StockDetail"/> is always present; <c>occ</c> and
/// <c>counts.stockOutsideTree</c> only when it is true (AA-17). With <see cref="RequiresScope"/> true the lists are empty and <c>counts</c>
/// carries only <c>bins</c> (r3 F-3).
/// </summary>
public sealed record WarehouseLayoutViewDto(
    string AsOf,
    bool StockDetail,
    LayoutWarehouseDto Warehouse,
    LayoutScopeRefDto? Scope,
    IReadOnlyList<LayoutScopeDto> Scopes,
    bool RequiresScope,
    LayoutCountsDto Counts,
    bool? HasStockOutsideTree,
    IReadOnlyList<LayoutPlacedBinDto> Placed,
    IReadOnlyList<LayoutUnplacedBinDto> Unplaced,
    IReadOnlyList<LayoutStockNodeDto> StockOnNonBin,
    string ContractVersion = WarehouseContract.ContractVersion);

/// <summary>The requested warehouse node; <c>status</c> ∈ Active, Inactive (Archived is 404).</summary>
public sealed record LayoutWarehouseDto(string Id, string Code, string Name, string Status);

/// <summary>The requested <c>zoneId</c> node; <c>type</c> ∈ Zone, StorageLocation; <c>status</c> ∈ Active, Inactive.</summary>
public sealed record LayoutScopeRefDto(string Id, string Code, string Type, string Status);

/// <summary>A non-Archived Zone / StorageLocation of the warehouse with <c>bins</c> = the visible bins of its SUBTREE (r3 F-4, r4 F-4).</summary>
public sealed record LayoutScopeDto(string Id, string Code, string Name, string Type, string Status, long Bins);

/// <summary>
/// <c>bins</c> always; <c>placed</c>, <c>unplaced</c>, <c>occupied</c>, <c>empty</c>, <c>stockOnNonBin</c> only when the bins were read;
/// <c>stockOutsideTree</c> only in the warehouse scope, with the bins read AND the stock detail.
/// </summary>
public sealed record LayoutCountsDto(long Bins, long? Placed = null, long? Unplaced = null, long? Occupied = null, long? Empty = null,
    long? StockOnNonBin = null, long? StockOutsideTree = null);

/// <summary>A bin whose code is the K-12 shape, with its place read from the code (§8.1).</summary>
public sealed record LayoutPlacedBinDto(string Id, string Code, string Status, string Aisle, int Rack, int Level, int Position, string? ParentId,
    bool Occupied, LayoutOccupancyDto? Occ);

/// <summary>A bin whose code is not the K-12 shape — listed, never drawn.</summary>
public sealed record LayoutUnplacedBinDto(string Id, string Code, string Status, string? ParentId, bool Occupied, LayoutOccupancyDto? Occ);

/// <summary>A non-bin node in the scope that holds stock (a stockable StorageLocation, the warehouse itself); being listed means occupied.</summary>
public sealed record LayoutStockNodeDto(string Id, string Code, string Type, LayoutOccupancyDto? Occ);

/// <summary>
/// Stock detail of an occupied node (only with <c>inventory.stock.read</c>): rows / distinct SKUs / distinct lots / distinct units; <c>qty</c>
/// only for ONE SKU in ONE unit — different SKUs and units are never summed (WMS-BUNDLE rule 10, r3 F-1).
/// </summary>
public sealed record LayoutOccupancyDto(int Rows, int Skus, int Lots, int Uoms, string? Qty);
