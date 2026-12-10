using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Warehouse;

/// <summary>
/// <see cref="IWarehouseLayoutReader"/> on MongoDB (MOD-0178-FU02 §8.2, DL-1) — MOD-0178's own READ of LOCATION (MOD-0173-FU02) and of the
/// balance projection (MOD-0173), the <c>ThirdPartyWarehouseReader</c> precedent: <c>Find</c> / <c>Aggregate</c> / <c>CountDocuments</c>
/// only, no <c>$out</c> / <c>$merge</c>, nothing written (AC-10; the architecture test pins it). Every LOCATION read starts from
/// <see cref="Scope"/> and every balance read from <see cref="BalanceScope"/> — the caller's Tenant + company, not deleted (AC-7, AC-40).
/// The occupancy is fixed to <c>LocationId ∈ tree</c>; <c>WarehouseId</c> never makes a bin occupied (r4 F-2).
/// </summary>
public sealed class WarehouseLayoutReads : IWarehouseLayoutReader
{
    private static readonly LocationType[] ScopeTypes = [LocationType.Zone, LocationType.StorageLocation];

    private readonly IMongoCollection<Location> _locations;
    private readonly IMongoCollection<InventoryBalance> _balances;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public WarehouseLayoutReads(IMongoDatabase database, ITenantContext tenant)
    {
        _locations = database.GetCollection<Location>(InventoryCollections.Locations);
        _balances = database.GetCollection<InventoryBalance>(InventoryCollections.Balances);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private static FilterDefinitionBuilder<Location> L => Builders<Location>.Filter;

    private static FilterDefinitionBuilder<InventoryBalance> B => Builders<InventoryBalance>.Filter;

    /// <summary>Tenant + company + not deleted — the entry filter of every LOCATION read here.</summary>
    private FilterDefinition<Location> Scope()
        => L.Eq(x => x.TenantId, (Guid?)_tenantId) & L.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId) & L.Eq(x => x.IsDeleted, false);

    /// <summary>Tenant + company + not deleted — the entry filter of every balance read here (both the occupancy and the outside-tree branch).</summary>
    private FilterDefinition<InventoryBalance> BalanceScope()
        => B.Eq(x => x.TenantId, (Guid?)_tenantId) & B.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId) & B.Eq(x => x.IsDeleted, false);

    /// <summary>Only the members the view needs (§8.2 step 5: id, code, status, parent; plus name and type for the warehouse / scopes).</summary>
    private static readonly ProjectionDefinition<Location> NodeFields = Builders<Location>.Projection
        .Include(x => x.Id).Include(x => x.Code).Include(x => x.Name).Include(x => x.Type).Include(x => x.Status).Include(x => x.ParentId);

    private static LayoutNode Node(Location x) => new(x.Id, x.Code, x.Name, x.Type, x.Status, x.ParentId);

    private async Task<List<LayoutNode>> NodesAsync(FilterDefinition<Location> filter, CancellationToken ct)
        => (await _locations.Find(filter).Project<Location>(NodeFields).ToListAsync(ct)).Select(Node).ToList();

    public Task<LayoutNode?> WarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => Read(async () => (await NodesAsync(
                Scope() & L.Eq(x => x.Id, warehouseId) & L.Eq(x => x.Type, LocationType.Warehouse) & L.Ne(x => x.Status, LocationStatus.Archived),
                cancellationToken)).SingleOrDefault());

    public Task<LayoutNode?> ZoneAsync(Guid warehouseId, Guid zoneId, CancellationToken cancellationToken = default)
        => Read(async () => (await NodesAsync(
                Scope() & L.Eq(x => x.Id, zoneId) & L.AnyEq(x => x.AncestorIds, warehouseId) & L.In(x => x.Type, ScopeTypes)
                & L.Ne(x => x.Status, LocationStatus.Archived),
                cancellationToken)).SingleOrDefault());

    private FilterDefinition<Location> VisibleBins(Guid root, IReadOnlyCollection<LocationStatus> statuses)
        => Scope() & L.AnyEq(x => x.AncestorIds, root) & L.Eq(x => x.Type, LocationType.Bin) & L.In(x => x.Status, statuses);

    public Task<long> CountBinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default)
        => Read(() => _locations.CountDocumentsAsync(VisibleBins(root, statuses), cancellationToken: cancellationToken));

    public Task<IReadOnlyList<LayoutScope>> ScopesAsync(Guid warehouseId, IReadOnlyCollection<LocationStatus> statuses,
        CancellationToken cancellationToken = default)
        => Read<IReadOnlyList<LayoutScope>>(async () =>
        {
            // the SUBTREE bin count of every ancestor (AncestorIds), not the direct children (ParentId) — r3 F-4
            var counts = await _locations.Aggregate()
                .Match(VisibleBins(warehouseId, statuses))
                .Unwind(x => x.AncestorIds)
                .Group(new BsonDocument { ["_id"] = "$" + nameof(Location.AncestorIds), ["bins"] = new BsonDocument("$sum", 1) })
                .ToListAsync(cancellationToken);
            var byNode = counts.ToDictionary(d => Guid.Parse(d["_id"].AsString), d => d["bins"].ToInt64());
            if (byNode.Count == 0) return [];

            var nodes = await NodesAsync(
                Scope() & L.AnyEq(x => x.AncestorIds, warehouseId) & L.In(x => x.Type, ScopeTypes) & L.Ne(x => x.Status, LocationStatus.Archived)
                & L.In(x => x.Id, byNode.Keys),
                cancellationToken);
            return nodes.Select(n => new LayoutScope(n, byNode[n.Id])).ToList();
        });

    public Task<IReadOnlyList<LayoutNode>> BinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default)
        => Read<IReadOnlyList<LayoutNode>>(async () => await NodesAsync(VisibleBins(root, statuses), cancellationToken));

    public Task<IReadOnlyList<LayoutNode>> NonBinNodesAsync(Guid root, CancellationToken cancellationToken = default)
        => Read<IReadOnlyList<LayoutNode>>(async () => await NodesAsync(
            Scope() & (L.Eq(x => x.Id, root) | L.AnyEq(x => x.AncestorIds, root)) & L.Ne(x => x.Type, LocationType.Bin), cancellationToken));

    public Task<IReadOnlyList<Guid>> TreeAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => Read<IReadOnlyList<Guid>>(async () =>
        {
            // r4 F-3: the tree does not depend on the status — Inactive / Archived nodes are in it
            var below = await _locations.Find(Scope() & L.AnyEq(x => x.AncestorIds, warehouseId)).Project(x => x.Id).ToListAsync(cancellationToken);
            return [warehouseId, .. below];
        });

    public Task<IReadOnlyList<LayoutOccupancy>> OccupancyAsync(IReadOnlyCollection<Guid> locationIds, bool stockDetail,
        CancellationToken cancellationToken = default)
        => Read<IReadOnlyList<LayoutOccupancy>>(async () =>
        {
            if (locationIds.Count == 0) return [];
            var match = BalanceScope() & B.Ne(x => x.OnHand, 0m) & B.In(x => x.LocationId, locationIds.Select(Wire));
            var group = new BsonDocument("_id", "$" + nameof(InventoryBalance.LocationId));
            if (stockDetail)
            {
                group["rows"] = new BsonDocument("$sum", 1);
                group["skus"] = new BsonDocument("$addToSet", new BsonDocument
                {
                    ["s"] = "$" + nameof(InventoryBalance.SkuId), ["l"] = "$" + nameof(InventoryBalance.SkuLevel)
                });
                group["lots"] = new BsonDocument("$addToSet", "$" + nameof(InventoryBalance.LotId));
                group["uoms"] = new BsonDocument("$addToSet", "$" + nameof(InventoryBalance.BaseUomId));
                group["sum"] = new BsonDocument("$sum", "$" + nameof(InventoryBalance.OnHand));
            }

            var groups = await _balances.Aggregate().Match(match).Group(group).ToListAsync(cancellationToken);
            return groups.Select(g => new LayoutOccupancy(Guid.Parse(g["_id"].AsString), stockDetail
                    ? new LayoutStockDetail(g["rows"].ToInt32(), g["skus"].AsBsonArray.Count,
                        g["lots"].AsBsonArray.Count(l => l.IsString && l.AsString.Length > 0), g["uoms"].AsBsonArray.Count,
                        g["sum"].ToDecimal())
                    : null))
                .ToList();
        });

    /// <summary>The ONE filter of the outside-tree branch — the count and the existence query share it (AC-40, S-FU02-35).</summary>
    private FilterDefinition<InventoryBalance> OutsideTree(Guid warehouseId, IReadOnlyCollection<Guid> tree)
        => BalanceScope() & B.Ne(x => x.OnHand, 0m) & B.Eq(x => x.WarehouseId, Wire(warehouseId)) & B.Nin(x => x.LocationId, tree.Select(Wire));

    public Task<long> CountStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default)
        => Read(() => _balances.CountDocumentsAsync(OutsideTree(warehouseId, tree), cancellationToken: cancellationToken));

    public Task<bool> HasStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default)
        => Read(async () => (await _balances.Find(OutsideTree(warehouseId, tree)).Project(x => x.Id).Limit(1).ToListAsync(cancellationToken)).Count > 0);

    /// <summary>The balance rows carry location / warehouse ids as "D" strings.</summary>
    private static string? Wire(Guid id) => id.ToString("D");

    private static async Task<T> Read<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (MongoException ex)
        {
            throw new WarehouseInventoryUnavailableException("The warehouse layout could not be read.", ex);
        }
    }
}
