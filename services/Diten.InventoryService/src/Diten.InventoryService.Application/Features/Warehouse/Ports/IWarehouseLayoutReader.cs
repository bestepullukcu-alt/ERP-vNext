using Diten.InventoryService.Domain.Enums;

namespace Diten.InventoryService.Application.Features.Warehouse.Ports;

/// <summary>A LOCATION node as the layout view reads it (a copy for the request; never stored).</summary>
public sealed record LayoutNode(Guid Id, string Code, string Name, LocationType Type, LocationStatus Status, Guid? ParentId);

/// <summary>A <c>Zone</c> / <c>StorageLocation</c> of the warehouse with the number of visible bins in its SUBTREE (§8.2 step 3, r3 F-4).</summary>
public sealed record LayoutScope(LayoutNode Node, long Bins);

/// <summary>
/// The stock of one node from the balance rows with a non-zero on-hand (§8.2 step 7, §8.3). Without the stock detail (AA-17) only the node
/// id is produced — <see cref="Detail"/> is null and nothing else is computed.
/// </summary>
public sealed record LayoutOccupancy(Guid LocationId, LayoutStockDetail? Detail);

/// <summary>
/// <c>Rows</c> = balance rows, <c>Skus</c> = distinct (SkuId, SkuLevel), <c>Lots</c> = distinct non-empty LotId, <c>Uoms</c> = distinct
/// BaseUomId, <c>Sum</c> = the sum of the rows' on-hand (meaningful only for one SKU in one unit — WMS-BUNDLE rule 10).
/// </summary>
public sealed record LayoutStockDetail(int Rows, int Skus, int Lots, int Uoms, decimal Sum);

/// <summary>
/// MOD-0178-FU02 DL-1 — the layout view's OWN read of LOCATION (MOD-0173-FU02) and of the balance projection (MOD-0173): <c>Find</c> /
/// <c>Aggregate</c> / <c>CountDocuments</c> only, never a write, never <c>$out</c> / <c>$merge</c> (§2 boundary rules, AC-10). Every read
/// starts from the caller's Tenant + company + not deleted (AC-7, AC-40); another company's or tenant's node is simply not found.
/// A store that cannot be read throws <see cref="WarehouseInventoryUnavailableException"/>.
/// </summary>
public interface IWarehouseLayoutReader
{
    /// <summary>Step 1: the node when it is a <c>Warehouse</c> that is not <c>Archived</c>; otherwise null (404).</summary>
    Task<LayoutNode?> WarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>Step 2: the node when it is under the warehouse, a <c>Zone</c> / <c>StorageLocation</c> and not <c>Archived</c>; otherwise null (404).</summary>
    Task<LayoutNode?> ZoneAsync(Guid warehouseId, Guid zoneId, CancellationToken cancellationToken = default);

    /// <summary>Step 3: the bins under <paramref name="root"/> (any depth) whose status is in <paramref name="statuses"/>.</summary>
    Task<long> CountBinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default);

    /// <summary>Step 3: the non-Archived Zones / StorageLocations of the warehouse with at least one such bin in their subtree.</summary>
    Task<IReadOnlyList<LayoutScope>> ScopesAsync(Guid warehouseId, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default);

    /// <summary>Step 5: the bins under <paramref name="root"/> whose status is in <paramref name="statuses"/>.</summary>
    Task<IReadOnlyList<LayoutNode>> BinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default);

    /// <summary>Step 6: <paramref name="root"/> itself and every non-bin node under it, whatever its status.</summary>
    Task<IReadOnlyList<LayoutNode>> NonBinNodesAsync(Guid root, CancellationToken cancellationToken = default);

    /// <summary>Step 7 tree: the warehouse and EVERY non-deleted node under it, whatever its status (r4 F-3).</summary>
    Task<IReadOnlyList<Guid>> TreeAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>Step 7: the occupied nodes among <paramref name="locationIds"/> (balance rows with on-hand ≠ 0, any stock status).</summary>
    Task<IReadOnlyList<LayoutOccupancy>> OccupancyAsync(IReadOnlyCollection<Guid> locationIds, bool stockDetail, CancellationToken cancellationToken = default);

    /// <summary>Step 7, stock detail only: the rows with on-hand ≠ 0 of the warehouse whose location is outside <paramref name="tree"/> or empty.</summary>
    Task<long> CountStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default);

    /// <summary>Step 7 without the stock detail: whether such a row exists (no count is made — r3 F-2).</summary>
    Task<bool> HasStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default);
}
