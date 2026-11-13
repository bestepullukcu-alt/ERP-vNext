using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.CycleCounting.Entities;
using Diten.InventoryService.Domain.CycleCounting.Enums;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Domain.Traceability.Rules;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Persistence.CycleCounting;
using Diten.InventoryService.Persistence.Traceability;
using Diten.InventoryService.Persistence.Warehouse;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// MOD-0182's reads of the other modules (pack §2.3 rule 2, AC-26): MOD-0178 tasks and outbounds, MOD-0181 counts / lines / bin claims,
/// LOCATION, MOD-0174 lots and the MOD-0173 balances — <c>Find</c> ONLY, through the owners' collection constants; no write of any kind and
/// none of the owners' repositories. Every read starts from the caller's Tenant + LegalEntity (another company's work does not exist → 404).
/// A Mongo failure is <see cref="BarcodeStoreUnavailableException"/> (503, nothing written).
/// </summary>
public sealed class ScanContextReader : IScanContextReader
{
    private readonly IMongoCollection<WarehouseTask> _tasks;
    private readonly IMongoCollection<OutboundShipment> _outbounds;
    private readonly IMongoCollection<CycleCount> _counts;
    private readonly IMongoCollection<CycleCountLine> _countLines;
    private readonly IMongoCollection<CycleCountBinClaim> _claims;
    private readonly IMongoCollection<Location> _locations;
    private readonly IMongoCollection<Lot> _lots;
    private readonly IMongoCollection<InventoryBalance> _balances;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public ScanContextReader(IMongoDatabase database, ITenantContext tenant)
    {
        _tasks = database.GetCollection<WarehouseTask>(WarehouseCollections.Tasks);
        _outbounds = database.GetCollection<OutboundShipment>(WarehouseCollections.OutboundShipments);
        _counts = database.GetCollection<CycleCount>(CycleCountCollections.Counts);
        _countLines = database.GetCollection<CycleCountLine>(CycleCountCollections.Lines);
        _claims = database.GetCollection<CycleCountBinClaim>(CycleCountCollections.BinClaims);
        _locations = database.GetCollection<Location>(InventoryCollections.Locations);
        _lots = database.GetCollection<Lot>(TraceCollections.Lots);
        _balances = database.GetCollection<InventoryBalance>(InventoryCollections.Balances);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _legalEntityId)
           & Builders<T>.Filter.Eq(x => x.IsDeleted, false);

    private static async Task<T> Read<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (Exception ex) when (BarcodeStoreFailure.IsUnavailable(ex))
        {
            throw new BarcodeStoreUnavailableException("The warehouse data could not be read.", ex);
        }
    }

    public Task<ScanWork?> WorkAsync(ScanContextKind kind, Guid refId, CancellationToken cancellationToken = default) => kind switch
    {
        ScanContextKind.Putaway => TaskAsync(refId, WarehouseTaskKind.Putaway, kind, cancellationToken),
        ScanContextKind.Pick => TaskAsync(refId, WarehouseTaskKind.Pick, kind, cancellationToken),
        ScanContextKind.Pack => OutboundAsync(refId, cancellationToken),
        ScanContextKind.Count => CountAsync(refId, cancellationToken),
        _ => Task.FromResult<ScanWork?>(null)
    };

    private async Task<ScanWork?> TaskAsync(Guid taskId, WarehouseTaskKind taskKind, ScanContextKind kind, CancellationToken ct)
    {
        var f = Builders<WarehouseTask>.Filter;
        var task = await Read(() => _tasks.Find(Company<WarehouseTask>() & f.Eq(x => x.Id, taskId) & f.Eq(x => x.Kind, taskKind)).FirstOrDefaultAsync(ct));
        if (task is null) return null;
        var closed = task.Status is WarehouseTaskStatus.Completed or WarehouseTaskStatus.Cancelled;
        return new ScanWork(kind, task.Id, task.WarehouseId, closed, task.SkuId, task.SkuLevel, task.LotId, task.FromLocationId,
            taskKind == WarehouseTaskKind.Putaway ? task.ToLocationId : null, [], []);
    }

    private async Task<ScanWork?> OutboundAsync(Guid outboundId, CancellationToken ct)
    {
        var outbound = await Read(() => _outbounds.Find(Company<OutboundShipment>() & Builders<OutboundShipment>.Filter.Eq(x => x.Id, outboundId))
            .FirstOrDefaultAsync(ct));
        if (outbound is null) return null;
        var closed = outbound.Status is OutboundStatus.Shipped or OutboundStatus.Cancelled;
        // the outbound's PICKED allocations are its pick tasks with a confirmed quantity (MOD-0178 derives them the same way)
        var f = Builders<WarehouseTask>.Filter;
        var picked = await Read(() => _tasks.Find(Company<WarehouseTask>() & f.Eq(x => x.Kind, WarehouseTaskKind.Pick) & f.Eq(x => x.OutboundId, outboundId)
                                                  & f.Gt(x => x.ConfirmedQuantity, 0m)).ToListAsync(ct));
        var lines = picked.Select(t => new ScanWorkLine(null, t.SkuId, t.SkuLevel, t.LotId)).Distinct().ToList();
        return new ScanWork(ScanContextKind.Pack, outbound.Id, outbound.WarehouseId, closed, null, null, null, null, null, [], lines);
    }

    private async Task<ScanWork?> CountAsync(Guid countId, CancellationToken ct)
    {
        var count = await Read(() => _counts.Find(Company<CycleCount>() & Builders<CycleCount>.Filter.Eq(x => x.Id, countId)).FirstOrDefaultAsync(ct));
        if (count is null) return null;
        var closed = count.Status is not (CycleCountStatus.Released or CycleCountStatus.Counting);
        // the line KEYS only (bin, SKU, lot) — the expected quantity is never read into MOD-0182 (pack §2.3 rule 4, AC-14)
        var keys = await Read(() => _countLines.Find(Company<CycleCountLine>() & Builders<CycleCountLine>.Filter.Eq(x => x.CountId, countId))
            .Project(x => new ScanWorkLine(x.LocationId, x.SkuId, x.SkuLevel, x.LotId)).ToListAsync(ct));
        return new ScanWork(ScanContextKind.Count, count.Id, count.WarehouseId, closed, null, null, null, null, null, count.ScopeBinIds, keys);
    }

    public async Task<ScanBin?> BinByCodeAsync(Guid warehouseId, string code, CancellationToken cancellationToken = default)
    {
        var f = Builders<Location>.Filter;
        var normalized = code.Trim().ToUpperInvariant();
        var node = await Read(() => _locations.Find(Company<Location>() & f.Eq(x => x.CodeNormalized, normalized)
                                                    & f.AnyEq(x => x.AncestorIds, warehouseId) & f.Eq(x => x.Status, LocationStatus.Active)
                                                    & f.Eq(x => x.IsStockable, true)
                                                    & f.In(x => x.Type, new[] { LocationType.Bin, LocationType.StorageLocation }))
            .FirstOrDefaultAsync(cancellationToken));
        return node is null ? null : new ScanBin(node.Id, node.Code);
    }

    public async Task<Lot?> LotOfSkuAsync(Guid skuId, SkuLevel level, string lotNumber, CancellationToken cancellationToken = default)
    {
        var key = LotIdentityPolicy.LotKey(_tenantId, skuId, level, lotNumber);
        return await Read(() => _lots.Find(Company<Lot>() & Builders<Lot>.Filter.Eq(x => x.IdentityKey, key)).FirstOrDefaultAsync(cancellationToken));
    }

    public async Task<IReadOnlyList<Lot>> LotsByNumberAsync(string lotNumber, CancellationToken cancellationToken = default)
    {
        var normalized = LotIdentityPolicy.NormalizeLotNumber(lotNumber);
        return await Read(() => _lots.Find(Company<Lot>() & Builders<Lot>.Filter.Eq(x => x.LotNumber, normalized)).Limit(20).ToListAsync(cancellationToken));
    }

    public async Task<IReadOnlySet<Guid>> OpenBlindCountBinsAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken = default)
    {
        if (binIds.Count == 0) return new HashSet<Guid>();
        var cf = Builders<CycleCountBinClaim>.Filter;
        var open = await Read(() => _claims.Find(Company<CycleCountBinClaim>() & cf.In(x => x.BinId, binIds) & cf.Eq(x => x.Open, true)).ToListAsync(cancellationToken));
        if (open.Count == 0) return new HashSet<Guid>();
        var countIds = open.Select(c => c.CountId).Distinct().ToList();
        var blind = await Read(() => _counts.Find(Company<CycleCount>() & Builders<CycleCount>.Filter.In(x => x.Id, countIds)
                                                  & Builders<CycleCount>.Filter.Eq(x => x.Blind, true)).Project(x => x.Id).ToListAsync(cancellationToken));
        return open.Where(c => blind.Contains(c.CountId)).Select(c => c.BinId).ToHashSet();
    }

    public Task<IReadOnlyList<ScanStockRow>> StockAtBinAsync(Guid binId, CancellationToken cancellationToken = default)
        => StockAsync(Builders<InventoryBalance>.Filter.Eq(x => x.LocationId, binId.ToString("D")), cancellationToken);

    public Task<IReadOnlyList<ScanStockRow>> StockOfLotAsync(Guid warehouseId, Guid lotId, CancellationToken cancellationToken = default)
        => StockAsync(Builders<InventoryBalance>.Filter.Eq(x => x.WarehouseId, warehouseId.ToString("D"))
                      & Builders<InventoryBalance>.Filter.Eq(x => x.LotId, lotId.ToString("D")), cancellationToken);

    private async Task<IReadOnlyList<ScanStockRow>> StockAsync(FilterDefinition<InventoryBalance> filter, CancellationToken ct)
    {
        var rows = await Read(() => _balances.Find(Company<InventoryBalance>() & filter & Builders<InventoryBalance>.Filter.Gt(x => x.OnHand, 0m)).ToListAsync(ct));
        return rows.Where(r => Guid.TryParse(r.LocationId, out _))
            .Select(r => new ScanStockRow(Guid.Parse(r.LocationId!), r.StockStatus, r.OnHand, r.BaseUomId)).ToList();
    }
}
