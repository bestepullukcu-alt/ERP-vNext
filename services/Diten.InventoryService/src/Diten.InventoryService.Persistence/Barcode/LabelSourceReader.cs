using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Persistence.Warehouse;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// MOD-0182's read of LOCATION and MOD-0178's location roles for the shelf label (pack §8.9, §2.3 rule 2; CT F-5) — <c>Find</c> ONLY,
/// through the owners' collection constants (<c>InventoryCollections.Locations</c>, <c>WarehouseCollections.LocationRoles</c>); no write of
/// any kind and none of the owners' repositories. Every read starts from the caller's Tenant + LegalEntity. A labelable shelf is exactly what
/// <c>ScanContextReader.BinByCodeAsync</c> resolves a scanned shelf code to (ACTIVE, stockable, Bin | StorageLocation), so the code printed is
/// the code a scan finds.
/// </summary>
public sealed class LabelSourceReader : ILabelSourceReader
{
    private static readonly LocationType[] ShelfTypes = [LocationType.Bin, LocationType.StorageLocation];

    private readonly IMongoCollection<Location> _locations;
    private readonly IMongoCollection<WarehouseLocationRole> _roles;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public LabelSourceReader(IMongoDatabase database, ITenantContext tenant)
    {
        _locations = database.GetCollection<Location>(InventoryCollections.Locations);
        _roles = database.GetCollection<WarehouseLocationRole>(WarehouseCollections.LocationRoles);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _legalEntityId)
           & Builders<T>.Filter.Eq(x => x.IsDeleted, false);

    private static FilterDefinition<Location> Shelf()
        => Builders<Location>.Filter.Eq(x => x.Status, LocationStatus.Active) & Builders<Location>.Filter.Eq(x => x.IsStockable, true)
           & Builders<Location>.Filter.In(x => x.Type, ShelfTypes);

    private static async Task<T> Read<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (Exception ex) when (BarcodeStoreFailure.IsUnavailable(ex))
        {
            throw new BarcodeStoreUnavailableException("The location data could not be read.", ex);
        }
    }

    public async Task<LabelSourceNode?> NodeAsync(Guid locationId, CancellationToken cancellationToken = default)
    {
        var f = Builders<Location>.Filter;
        var node = await Read(() => _locations.Find(Company<Location>() & f.Eq(x => x.Id, locationId) & f.Eq(x => x.Status, LocationStatus.Active))
            .FirstOrDefaultAsync(cancellationToken));
        return node is null ? null : new LabelSourceNode(node.Id, node.Code, node.Type, node.IsStockable && ShelfTypes.Contains(node.Type));
    }

    public async Task<IReadOnlyList<Guid>> LabelableBelowAsync(Guid nodeId, int take, CancellationToken cancellationToken = default)
        => await Read(() => _locations.Find(Company<Location>() & Shelf() & Builders<Location>.Filter.AnyEq(x => x.AncestorIds, nodeId))
            .Sort(Builders<Location>.Sort.Ascending(x => x.CodeNormalized)).Limit(take).Project(x => x.Id).ToListAsync(cancellationToken));

    public async Task<IReadOnlyList<LabelShelf>> ShelvesAsync(IReadOnlyCollection<Guid> shelfIds, CancellationToken cancellationToken = default)
    {
        if (shelfIds.Count == 0) return [];
        var f = Builders<Location>.Filter;
        var shelves = await Read(() => _locations.Find(Company<Location>() & Shelf() & f.In(x => x.Id, shelfIds)).ToListAsync(cancellationToken));
        var ancestorIds = shelves.SelectMany(s => s.AncestorIds).Distinct().ToList();
        var ancestors = ancestorIds.Count == 0
            ? []
            : await Read(() => _locations.Find(Company<Location>() & f.In(x => x.Id, ancestorIds)).ToListAsync(cancellationToken));
        var byId = ancestors.ToDictionary(a => a.Id);

        // the roles in force on a shelf are its own and every ancestor's (MOD-0178 F-13: a role is inherited by the node's subtree)
        var pathIds = shelves.Select(s => s.Id).Concat(ancestorIds).Distinct().ToList();
        var roles = await Read(() => _roles.Find(Company<WarehouseLocationRole>() & Builders<WarehouseLocationRole>.Filter.In(x => x.LocationId, pathIds))
            .ToListAsync(cancellationToken));
        var rolesByNode = roles.GroupBy(r => r.LocationId).ToDictionary(g => g.Key, g => g.SelectMany(r => r.Roles).ToList());

        return shelves.OrderBy(s => s.CodeNormalized, StringComparer.Ordinal).Select(s =>
        {
            // the path from the warehouse down to the shelf's parent (codes); without a warehouse on the path, the whole path
            var path = s.AncestorIds.Select(id => byId.GetValueOrDefault(id)).Where(n => n is not null).Select(n => n!).ToList();
            var warehouseAt = path.FindIndex(n => n.Type == LocationType.Warehouse);
            var shown = warehouseAt >= 0 ? path.Skip(warehouseAt) : path;
            var nodeRoles = s.AncestorIds.Append(s.Id).SelectMany(id => rolesByNode.GetValueOrDefault(id) ?? []).Distinct().Order().ToList();
            return new LabelShelf(s.Id, s.Code, string.Join(" / ", shown.Select(n => n.Code)), nodeRoles);
        }).ToList();
    }
}
