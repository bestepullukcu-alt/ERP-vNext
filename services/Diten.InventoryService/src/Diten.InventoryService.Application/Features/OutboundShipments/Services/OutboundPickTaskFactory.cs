using System.Globalization;
using Diten.InventoryService.Application.Features.Warehouse;
using Diten.InventoryService.Application.Features.Warehouse.Services;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Rules;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Domain.Warehouse.Rules;

namespace Diten.InventoryService.Application.Features.OutboundShipments.Services;

/// <summary>
/// The ONE construction of an outbound's pick task and of its <c>Created</c> timeline row (pack §8.17 step 5c). Moved here unchanged from
/// <see cref="OutboundAllocationService"/> (MOD-0180 pack §5.1 X-3 (a), F-16) so that the allocation and MOD-0180's deferred issuance
/// (<c>WavePickIssuanceService</c>, pack §8.6) build the SAME task from the same persisted plan — a task opened later differs from one opened
/// at allocation only by what the caller adds afterwards (the wave reference).
/// </summary>
public static class OutboundPickTaskFactory
{
    public static WarehouseTask PickTask(OutboundShipment o, OutboundLine line, OutboundAllocation a, OutboundPlannedBin bin, string number, DateTimeOffset now)
        => new()
        {
            Id = Guid.NewGuid(),
            CreatedAt = now,
            Version = 1,
            Number = number,
            CompanyCodePrefix = o.CompanyCodePrefix,
            WarehouseCode = o.WarehouseCode,
            Kind = WarehouseTaskKind.Pick,
            Status = WarehouseTaskStatus.Open,
            Origin = WarehouseTaskOrigin.Outbound,
            SourceRef = new WarehouseTaskSourceRef
            {
                SourceModule = WarehouseContract.ReservationSourceModule, SourceType = OutboundAllocationRules.ReservationType,
                SourceDocumentId = o.Id.ToString("D"), SourceLineId = line.LineSeq.ToString(CultureInfo.InvariantCulture)
            },
            WarehouseId = o.WarehouseId,
            ItemId = line.ItemId,
            SkuId = line.SkuId,
            SkuLevel = line.SkuLevel,
            LotId = a.LotId,
            LotNumber = a.LotNumber,
            SerialControlled = line.SerialControlled,
            StockStatus = StockStatus.Available,
            FromLocationId = bin.LocationId,
            ToLocationId = o.StagingLocationId,
            PlannedQuantity = bin.Quantity,
            BaseUomId = line.BaseUomId,
            CreatedBy = o.CreatedBy,
            CreatedByName = o.CreatedByName,
            CorrelationId = o.CorrelationId,
            OutboundId = o.Id,
            LineSeq = line.LineSeq,
            AllocSeq = a.AllocSeq,
            ReservationId = a.ReservationId,
            FefoRank = a.FefoRank,
            OutboundNumber = o.OutboundNumber // DL-5: the pick movement's documentGroupId (§8.19)
        };

    public static WarehouseTaskEvent TaskCreated(WarehouseTask task, DateTimeOffset now, WarehouseSupport support) => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = now,
        TaskId = task.Id,
        Seq = ++task.EventSeq,
        Kind = WarehouseTaskEventKind.Created,
        ActorUserId = support.UserId,
        ActorName = support.ActorName,
        AtUtc = now,
        CorrelationId = support.CorrelationId,
        Data = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["number"] = task.Number, ["origin"] = task.Origin.ToString(), ["outboundId"] = task.OutboundId?.ToString("D"),
            ["allocSeq"] = task.AllocSeq?.ToString(CultureInfo.InvariantCulture), ["fromLocationId"] = task.FromLocationId.ToString("D"),
            ["toLocationId"] = task.ToLocationId?.ToString("D"), ["lotId"] = task.LotId, ["plannedQuantity"] = InventoryQuantity.ToWire(task.PlannedQuantity),
            ["reservationId"] = task.ReservationId?.ToString("D")
        }
    };
}
