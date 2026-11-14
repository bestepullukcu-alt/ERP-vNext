namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

/// <summary>
/// What MOD-0179 reads of a LOCATION warehouse (pack §4.1, §8.10.1): its code, name and operating mode, and the ids of its ACTIVE stockable
/// descendants (any depth). Nothing here is stored by MOD-0179 except the warehouse id.
/// </summary>
public sealed record ThirdPartyWarehouseView(Guid Id, string Code, string Name, string? OperatingMode, bool IsActive, IReadOnlyList<Guid> StockLocationIds);

/// <summary>
/// MOD-0179's FIND-ONLY view of the company's LOCATION warehouses (pack §2.3 rule 2; AC-22): a warehouse node of the caller's tenant and
/// company, or nothing. MOD-0179 creates no location and writes nothing to LOCATION.
/// </summary>
public interface IThirdPartyWarehouseReader
{
    /// <summary>The company's warehouse nodes among <paramref name="warehouseIds"/> (an id that is not a warehouse of the company is absent).</summary>
    Task<IReadOnlyDictionary<Guid, ThirdPartyWarehouseView>> WarehousesAsync(IReadOnlyCollection<Guid> warehouseIds, CancellationToken cancellationToken = default);
}
