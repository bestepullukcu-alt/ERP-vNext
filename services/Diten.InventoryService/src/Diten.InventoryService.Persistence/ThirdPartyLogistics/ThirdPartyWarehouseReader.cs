using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.ThirdPartyLogistics;

/// <summary>
/// MOD-0179's view of LOCATION (MOD-0173-FU02's collection) — <b>Find only</b> (pack §2.3 rule 2; AC-22): the warehouse nodes of the
/// caller's tenant and company, and for each the ids of its ACTIVE stockable descendants at any depth (CT decision B-4: the node's
/// <c>AncestorIds</c> contains the warehouse, <c>IsStockable</c>, <c>Status = Active</c>, not deleted). Nothing is written here and MOD-0179
/// creates no location.
/// </summary>
public sealed class ThirdPartyWarehouseReader : IThirdPartyWarehouseReader
{
    private readonly IMongoCollection<Location> _locations;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public ThirdPartyWarehouseReader(IMongoDatabase database, ITenantContext tenant)
    {
        _locations = database.GetCollection<Location>(InventoryCollections.Locations);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<Location> Company()
        => Builders<Location>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<Location>.Filter.Eq(x => x.LegalEntityId, _legalEntityId)
           & Builders<Location>.Filter.Eq(x => x.IsDeleted, false);

    public async Task<IReadOnlyDictionary<Guid, ThirdPartyWarehouseView>> WarehousesAsync(IReadOnlyCollection<Guid> warehouseIds,
        CancellationToken cancellationToken = default)
    {
        if (warehouseIds.Count == 0) return new Dictionary<Guid, ThirdPartyWarehouseView>();
        var f = Builders<Location>.Filter;
        try
        {
            var warehouses = await _locations.Find(Company() & f.In(x => x.Id, warehouseIds) & f.Eq(x => x.Type, LocationType.Warehouse))
                .ToListAsync(cancellationToken);
            var ids = warehouses.Select(w => w.Id).ToList();
            var stockable = ids.Count == 0
                ? []
                : await _locations.Find(Company() & f.AnyIn(x => x.AncestorIds, ids) & f.Eq(x => x.IsStockable, true) & f.Eq(x => x.Status, LocationStatus.Active))
                    .ToListAsync(cancellationToken);

            return warehouses.ToDictionary(w => w.Id, w => new ThirdPartyWarehouseView(w.Id, w.Code, w.Name, w.OperatingMode, w.Status == LocationStatus.Active,
                stockable.Where(s => s.AncestorIds.Contains(w.Id)).OrderBy(s => s.Code, StringComparer.Ordinal).Select(s => s.Id).ToList()));
        }
        catch (Exception ex) when (ThirdPartyStoreFailure.IsUnavailable(ex))
        {
            throw new ThirdPartyStoreUnavailableException("LOCATION could not be read.", ex);
        }
    }
}
