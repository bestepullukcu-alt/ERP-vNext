using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.PutawayTasks.Services;
using Diten.InventoryService.Application.Features.Warehouse;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Application.Features.WarehouseLayoutView.Queries;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Rules;
using MediatR;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Application.Features.WarehouseLayoutView.Handlers.QueryHandlers;

/// <summary>
/// MOD-0178-FU02 §8.2 — the layout of one warehouse (or one Zone / StorageLocation of it) in ONE read: the visible bins with their place from
/// the code (<see cref="BinCodeLayout"/>), occupied / empty from the balance rows with on-hand ≠ 0 (any stock status, K-9), the stock detail
/// only with <c>inventory.stock.read</c> (AA-17). Read-only: no event, no audit row, nothing stored (AC-10). The reads are not one snapshot —
/// <c>asOf</c> is the moment the read started (AC-14). Another company's or tenant's node, a non-warehouse id and an Archived warehouse / zone
/// are 404 <c>UNKNOWN_LOCATION</c> with no node data in the body (AC-7, AC-41).
/// </summary>
public sealed class GetWarehouseLayoutViewHandler : IRequestHandler<GetWarehouseLayoutViewQuery, Response<WarehouseLayoutViewDto>>
{
    private static readonly LocationStatus[] ActiveOnly = [LocationStatus.Active];
    private static readonly LocationStatus[] ActiveAndInactive = [LocationStatus.Active, LocationStatus.Inactive];

    private readonly IWarehouseLayoutReader _reader;
    private readonly TimeProvider _clock;
    private readonly WarehouseLayoutViewOptions _options;

    public GetWarehouseLayoutViewHandler(IWarehouseLayoutReader reader, TimeProvider clock, IOptions<WarehouseLayoutViewOptions> options)
    {
        _reader = reader;
        _clock = clock;
        _options = options.Value;
    }

    public async Task<Response<WarehouseLayoutViewDto>> Handle(GetWarehouseLayoutViewQuery request, CancellationToken ct)
    {
        var asOf = PutawayTaskSupport.Wire(_clock.GetUtcNow());
        var warehouseId = Guid.ParseExact(request.WarehouseId!, "D");          // the validator admitted it
        Guid? zoneId = request.ZoneId is null ? null : Guid.ParseExact(request.ZoneId, "D");
        // Archived (and deleted) never; Inactive only on request (K-7)
        var statuses = request.IncludeInactive == "true" ? ActiveAndInactive : ActiveOnly;

        try
        {
            var warehouse = await _reader.WarehouseAsync(warehouseId, ct);
            if (warehouse is null) return NotFound();
            LayoutNode? zone = null;
            if (zoneId is { } z)
            {
                zone = await _reader.ZoneAsync(warehouseId, z, ct);
                if (zone is null) return NotFound();
            }

            var root = zone?.Id ?? warehouseId;
            var scopes = (await _reader.ScopesAsync(warehouseId, statuses, ct))
                .OrderBy(s => s.Node.Code, StringComparer.Ordinal).ThenBy(s => s.Node.Id)
                .Select(s => new LayoutScopeDto(Id(s.Node.Id), s.Node.Code, s.Node.Name, s.Node.Type.ToString(), s.Node.Status.ToString(), s.Bins))
                .ToList();
            var binCount = await _reader.CountBinsAsync(root, statuses, ct);
            var warehouseDto = new LayoutWarehouseDto(Id(warehouse.Id), warehouse.Code, warehouse.Name, warehouse.Status.ToString());
            var scopeDto = zone is null ? null : new LayoutScopeRefDto(Id(zone.Id), zone.Code, zone.Type.ToString(), zone.Status.ToString());

            // step 4: above the threshold nothing else is read; counts carries bins only and no outside-tree member exists (r3 F-3, r4 F-7)
            if (binCount > _options.MaxBins)
            {
                return Response<WarehouseLayoutViewDto>.Success(new WarehouseLayoutViewDto(asOf, request.IncludeStockDetail, warehouseDto, scopeDto, scopes,
                    RequiresScope: true, new LayoutCountsDto(binCount), HasStockOutsideTree: null, [], [], []));
            }

            var bins = await _reader.BinsAsync(root, statuses, ct);
            var nonBins = await _reader.NonBinNodesAsync(root, ct);
            var occupancy = (await _reader.OccupancyAsync([.. bins.Select(b => b.Id), .. nonBins.Select(n => n.Id)], request.IncludeStockDetail, ct))
                .ToDictionary(o => o.LocationId);

            var placed = new List<(BinSlot Slot, LayoutNode Bin)>();
            var unplaced = new List<LayoutNode>();
            foreach (var bin in bins)
            {
                if (BinCodeLayout.TryParse(bin.Code, out var slot)) placed.Add((slot, bin));
                else unplaced.Add(bin);
            }

            var placedDtos = placed.OrderBy(p => p.Slot, BinCodeLayout.Order).ThenBy(p => p.Bin.Id)
                .Select(p => new LayoutPlacedBinDto(Id(p.Bin.Id), p.Bin.Code, p.Bin.Status.ToString(), p.Slot.Aisle, p.Slot.Rack, p.Slot.Level,
                    p.Slot.Position, p.Bin.ParentId is { } parent ? Id(parent) : null, occupancy.ContainsKey(p.Bin.Id), Occ(occupancy, p.Bin.Id)))
                .ToList();
            var unplacedDtos = unplaced.OrderBy(b => b.Code, StringComparer.Ordinal).ThenBy(b => b.Id)
                .Select(b => new LayoutUnplacedBinDto(Id(b.Id), b.Code, b.Status.ToString(), b.ParentId is { } parent ? Id(parent) : null,
                    occupancy.ContainsKey(b.Id), Occ(occupancy, b.Id)))
                .ToList();
            var stockNodes = nonBins.Where(n => occupancy.ContainsKey(n.Id)).OrderBy(n => n.Code, StringComparer.Ordinal).ThenBy(n => n.Id)
                .Select(n => new LayoutStockNodeDto(Id(n.Id), n.Code, n.Type.ToString(), Occ(occupancy, n.Id)))
                .ToList();

            // step 7, warehouse scope only: stock of the warehouse whose location is outside its (status-independent) tree or empty
            long? outsideCount = null;
            bool? hasOutside = null;
            if (zone is null)
            {
                var tree = await _reader.TreeAsync(warehouseId, ct);
                if (request.IncludeStockDetail)
                {
                    outsideCount = await _reader.CountStockOutsideTreeAsync(warehouseId, tree, ct);
                    hasOutside = outsideCount > 0;
                }
                else
                {
                    hasOutside = await _reader.HasStockOutsideTreeAsync(warehouseId, tree, ct);   // no count without the detail (r3 F-2)
                }
            }

            var occupiedBins = placedDtos.Count(p => p.Occupied) + unplacedDtos.Count(u => u.Occupied);
            var counts = new LayoutCountsDto(bins.Count, placedDtos.Count, unplacedDtos.Count, occupiedBins, bins.Count - occupiedBins, stockNodes.Count,
                outsideCount);
            return Response<WarehouseLayoutViewDto>.Success(new WarehouseLayoutViewDto(asOf, request.IncludeStockDetail, warehouseDto, scopeDto, scopes,
                RequiresScope: false, counts, hasOutside, placedDtos, unplacedDtos, stockNodes));
        }
        catch (WarehouseInventoryUnavailableException)
        {
            return Response<WarehouseLayoutViewDto>.Fail(InventoryErrorCodes.InventoryUnavailable, "The warehouse layout could not be read.", 503);
        }
    }

    /// <summary>
    /// The <c>occ</c> of an occupied node — only when the reader produced the detail (stock detail on). <c>qty</c> only for ONE SKU in ONE unit
    /// (WMS-BUNDLE rule 10, r3 F-1): different SKUs or units are never summed.
    /// </summary>
    private static LayoutOccupancyDto? Occ(IReadOnlyDictionary<Guid, LayoutOccupancy> occupancy, Guid nodeId)
    {
        if (!occupancy.TryGetValue(nodeId, out var o) || o.Detail is not { } d) return null;
        var qty = d.Skus == 1 && d.Uoms == 1 ? InventoryQuantity.ToWire(d.Sum) : null;
        return new LayoutOccupancyDto(d.Rows, d.Skus, d.Lots, d.Uoms, qty);
    }

    private static string Id(Guid id) => id.ToString("D");

    /// <summary>No node data in the body: the same answer for "not there", "another company / tenant", "not a warehouse / zone" and "Archived".</summary>
    private static Response<WarehouseLayoutViewDto> NotFound()
        => Response<WarehouseLayoutViewDto>.Fail(InventoryErrorCodes.UnknownLocation, "The location is not known.", 404);
}
