using System.Text.Json;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// The work a scan is checked against. Putaway tasks and cycle counts are made through the REAL MOD-0178 / MOD-0181 endpoints; pick tasks
/// and outbounds are STAGED into MOD-0178's collections with MOD-0178's own entity classes (the allocation flow that opens a pick task is
/// not what these tests measure — MOD-0182 only READS the task; the MOD-0180 wave fixtures stage outbounds the same way).
/// </summary>
public static class BarcodeScanFixtures
{
    private static readonly string[] CountKeys =
        ["cycle-count.counts.read", "cycle-count.counts.create", "cycle-count.counts.update", "cycle-count.counts.cancel", "cycle-count.counts.record"];

    public static Guid TaskId(JsonElement task) => Guid.Parse(PutawayScenario.TaskId(task));

    /// <summary>A MOD-0178 pick task of the scenario's SKU and lot, picking from <paramref name="from"/>.</summary>
    public static Guid SeedPickTask(this BarcodeScenario s, Guid lotId, Guid from, WarehouseTaskStatus status = WarehouseTaskStatus.Open, Guid? outboundId = null,
        decimal confirmed = 0m, Guid? sku = null, Guid? tenant = null, Guid? legalEntity = null, Guid? warehouse = null)
    {
        var id = Guid.NewGuid();
        s.Factory.Database.GetCollection<WarehouseTask>(WarehouseCollections.Tasks).InsertOne(new WarehouseTask
        {
            Id = id, TenantId = tenant ?? s.Tenant, LegalEntityId = legalEntity ?? s.LegalEntity, CreatedAt = DateTimeOffset.UtcNow, Version = 1,
            Number = "GMG-PCK-" + id.ToString("N")[..10], CompanyCodePrefix = "GMG", Kind = WarehouseTaskKind.Pick, Status = status,
            Origin = WarehouseTaskOrigin.Manual, WarehouseId = warehouse ?? s.Warehouse, ItemId = s.P.Item, SkuId = sku ?? s.P.Sku, SkuLevel = SkuLevel.Lsku,
            LotId = lotId.ToString("D"), FromLocationId = from, PlannedQuantity = 5m, ConfirmedQuantity = confirmed, BaseUomId = "EA", CreatedBy = s.User,
            OutboundId = outboundId, AllocSeq = outboundId is null ? null : 1, LineSeq = outboundId is null ? null : 1
        });
        return id;
    }

    /// <summary>A MOD-0178 outbound of the scenario's warehouse whose only picked allocation is the lot (a pick task with a confirmed quantity).</summary>
    public static Guid SeedPickedOutbound(this BarcodeScenario s, Guid lotId, OutboundStatus status = OutboundStatus.Picked)
    {
        var id = Guid.NewGuid();
        s.Factory.Database.GetCollection<OutboundShipment>(WarehouseCollections.OutboundShipments).InsertOne(new OutboundShipment
        {
            Id = id, TenantId = s.Tenant, LegalEntityId = s.LegalEntity, CreatedAt = DateTimeOffset.UtcNow, Version = 1,
            OutboundNumber = "GMG-OUT-" + id.ToString("N")[..10], WarehouseId = s.Warehouse, Status = status
        });
        s.SeedPickTask(lotId, s.P.A01, WarehouseTaskStatus.Completed, id, confirmed: 5m);
        return id;
    }

    private static string CountToken(BarcodeScenario s) => s.TokenFor(s.User, CountKeys);

    /// <summary>A RELEASED MOD-0181 count over the bins, made through the REAL endpoints (the lines and the bin claims are MOD-0181's own).</summary>
    public static async Task<JsonElement> ReleasedCountAsync(this BarcodeScenario s, bool blind, params Guid[] bins)
    {
        var token = CountToken(s);
        var created = await BarcodeScenario.Expect(s.Post("/api/warehouse/cycle-counts", new()
        {
            ["warehouseId"] = s.Warehouse.ToString("D"), ["countType"] = "Cycle", ["blind"] = blind,
            ["scopeLocationIds"] = bins.Select(b => b.ToString("D")).ToArray(), ["scopeSkuIds"] = Array.Empty<string>(),
            ["plannedDate"] = DateTime.UtcNow.ToString("yyyy-MM-dd")
        }, token: token), 201);
        var id = created.GetProperty("countId").GetString()!;
        return await BarcodeScenario.Expect(s.Post($"/api/warehouse/cycle-counts/{id}/release", [], ifMatch: BarcodeScenario.ETag(created), token: token), 200);
    }

    public static Guid CountId(JsonElement count) => Guid.Parse(count.GetProperty("countId").GetString()!);

    /// <summary>Cancels the count through the REAL endpoint — its bin claims close.</summary>
    public static async Task CancelCountAsync(this BarcodeScenario s, JsonElement count)
        => await BarcodeScenario.Expect(s.Post($"/api/warehouse/cycle-counts/{CountId(count):D}/cancel", new() { ["reason"] = "Sayim iptal - DEV-2026-182" },
            ifMatch: BarcodeScenario.ETag(count), token: CountToken(s)), 200);

    /// <summary>The scan events of the tenant as stored.</summary>
    public static List<BsonDocument> Scans(this BarcodeScenario s) => s.Stored("wms_barcode_scan_events");

    public static string Outcome(JsonElement scan) => scan.GetProperty("outcome").GetString()!;

    public static string? Reason(JsonElement scan) => scan.TryGetProperty("reasonCode", out var r) ? r.GetString() : null;

    public static bool Overridable(JsonElement scan) => scan.GetProperty("overridable").GetBoolean();

    public static string ScanId(JsonElement scan) => scan.GetProperty("scanId").GetString()!;
}
