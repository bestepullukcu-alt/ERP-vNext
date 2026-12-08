using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.Grn.Fu01;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 on the REAL Procurement host (<see cref="GrnApiFactory"/>: production DI, pipeline, permissions, tenant
/// middleware, BL-501) over the test replica set: AC-P1 (a 422 and a 201; 422 is not the validator's 400), AC-P5 (another
/// company's / tenant's / a deleted order → UNKNOWN_PO and never changed), AC-P8 (a 422 and a 201), AC-P9 (the lock + draft
/// transaction files no central-audit row; one row per successful record), AC-P10 (the PO-line picker: 403 → 404 → 422 →
/// 200, no write, the route does not clash with <c>{grnId}</c>).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnPoLinkApiHostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private const string Create = "procurement.grn.create";
    private const string Read = "procurement.grn.read";
    private const string Po = "PO-HOST-1";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Guid _otherCompany = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();
    private readonly FakeUpstream _upstream = new();
    private GrnApiFactory _factory = null!;

    public async Task InitializeAsync()
    {
        var database = await mongo.FreshDatabaseAsync();
        await PoLinkMongoTestBase.CreatePoLinkIndexesAsync(database);
        _upstream.Locations[GrnHarness.Location] = new FakeUpstream.Location("Active", true, _company, GrnHarness.Warehouse);
        _factory = new GrnApiFactory(mongo, _upstream);
        _ = _factory.Server;
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private HttpClient Client(params string[] permissions) => _factory.ClientFor(_tenant, _company, _user, permissions);

    private IMongoCollection<PurchaseOrder> Orders => _factory.Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    private IMongoCollection<GoodsReceipt> Grns => _factory.Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);

    private async Task<PurchaseOrder> SeedOrder(string poId, PoStatus status, Guid? tenant = null, Guid? company = null, bool deleted = false, params PoLine[] lines)
    {
        var order = new PurchaseOrder
        {
            TenantId = tenant ?? _tenant, LegalEntityId = company ?? _company, PoId = poId, SupplierId = "SUP-1", Status = status, Currency = "EUR",
            Lines = lines.Length == 0 ? [PoLinkHarness.OrderLine("1", "10")] : lines.ToList(), Version = 2, IsDeleted = deleted,
            DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        await Orders.InsertOneAsync(order);
        return order;
    }

    private Task<PurchaseOrder> Order(Guid id) => Orders.Find(x => x.Id == id).SingleAsync();

    private static object Body(string? poId, params object[] lines) => new
    {
        poId,
        warehouseId = GrnHarness.Warehouse,
        locationId = GrnHarness.Location,
        lines
    };

    private static object Line(string? poLineId, string quantity, string item = GrnHarness.Item1) => new
    {
        poLineId, itemId = item, skuId = GrnHarness.Sku1, skuLevel = "Lsku", quantity, uomId = "BOX", toStockStatus = "QUALITY_INSPECTION"
    };

    private static async Task<HttpResponseMessage> Post(HttpClient client, object body, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/grn") { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response) => await response.Content.ReadFromJsonAsync<JsonElement>(Web);

    private static async Task<string> Code(HttpResponseMessage response) => (await Json(response)).GetProperty("errors")[0].GetString()!;

    private async Task<List<CentralAuditOutboxRecord>> Outbox() =>
        await _factory.Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName).Find(r => r.TenantId == _tenant).ToListAsync();

    private async Task<List<CentralAuditOutboxRecord>> Deliverable() => (await Outbox()).Where(r => r.Status == CentralAuditOutboxStatus.Pending).ToList();

    // ── AC-P1 / AC-P8 / AC-P9 on the host ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACP1_draft_order_is_422_PO_NOT_RECEIVABLE_with_nothing_written_then_approved_201_with_one_audit_row()
    {
        var order = await SeedOrder(Po, PoStatus.Draft);
        var client = Client(Create, Read);

        var refused = await Post(client, Body(Po, Line("1", "4")), "host-p1");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);     // the handler's 422, not the validator's 400
        Assert.Equal("PO_NOT_RECEIVABLE", await Code(refused));
        Assert.Equal(0, await Grns.CountDocumentsAsync(x => x.TenantId == _tenant));
        Assert.Equal(0, _upstream.CallCount);
        Assert.Equal(order.Version, (await Order(order.Id)).Version);
        Assert.Empty(await Outbox());

        await Orders.UpdateOneAsync(x => x.Id == order.Id, Builders<PurchaseOrder>.Update.Set(x => x.Status, PoStatus.Approved));
        var accepted = await Post(client, Body(Po, Line("1", "4")), "host-p1");

        Assert.Equal(HttpStatusCode.Created, accepted.StatusCode);
        Assert.Equal(PoStatus.PartiallyReceived, (await Order(order.Id)).Status);
        var row = Assert.Single(await Deliverable());                              // filed by the completion, not by the lock + draft
        Assert.Equal("RecordGrnCommand", row.RequestType);
    }

    [Fact]
    public async Task ACP8_over_delivery_is_422_PO_QUANTITY_EXCEEDED_on_the_host_and_full_delivery_201()
    {
        await SeedOrder(Po, PoStatus.Approved, lines: [PoLinkHarness.OrderLine("1", "10"), PoLinkHarness.OrderLine("2", "5", GrnHarness.Item2)]);
        var client = Client(Create, Read);

        Assert.Equal(HttpStatusCode.Created, (await Post(client, Body(Po, Line("1", "10")), "host-p8-1")).StatusCode);
        var calls = _upstream.CallCount;
        var over = await Post(client, Body(Po, Line("1", "1")), "host-p8-2");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, over.StatusCode);
        Assert.Equal("PO_QUANTITY_EXCEEDED", await Code(over));
        Assert.Equal(calls, _upstream.CallCount);
        Assert.Single(await Outbox());
    }

    [Fact]
    public async Task ACP9_a_stock_call_failing_after_the_guarded_draft_leaves_no_outbox_row_for_that_command()
    {
        await SeedOrder(Po, PoStatus.Approved);
        _upstream.Script(c => c.IsMovement, _ => FakeUpstream.Error(500, null), times: 10);
        var client = Client(Create, Read);

        var failed = await Post(client, Body(Po, Line("1", "4")), "host-p9");

        Assert.NotEqual(HttpStatusCode.Created, failed.StatusCode);
        Assert.Single(await Grns.Find(x => x.TenantId == _tenant).ToListAsync());     // the guarded Draft was written …
        Assert.Empty(await Outbox());                                                  // … and filed no central-audit row
    }

    // ── AC-P5: another company's / tenant's / a deleted order ───────────────────────────────────────────────────

    [Fact]
    public async Task ACP5_another_companys_another_tenants_or_a_deleted_order_is_422_UNKNOWN_PO_and_never_changes()
    {
        var otherCompany = await SeedOrder("PO-B", PoStatus.Approved, company: _otherCompany);
        var otherTenant = await SeedOrder("PO-T", PoStatus.Approved, tenant: _otherTenant);
        var deleted = await SeedOrder("PO-D", PoStatus.Approved, deleted: true);
        var client = Client(Create, Read);

        foreach (var (poId, order) in new[] { ("PO-B", otherCompany), ("PO-T", otherTenant), ("PO-D", deleted) })
        {
            var result = await Post(client, Body(poId, Line("1", "4")), "host-p5-" + poId);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, result.StatusCode);
            Assert.Equal("UNKNOWN_PO", await Code(result));
            var after = await Order(order.Id);
            Assert.Equal(order.Version, after.Version);
            Assert.Equal(order.Status, after.Status);
        }

        Assert.Equal(0, _upstream.CallCount);
        Assert.Equal(0, await _factory.Database.GetCollection<GrnPoReceiptGuard>(GrnIndexConfiguration.ReceiptGuardCollectionName).CountDocumentsAsync(_ => true));
    }

    // ── AC-P10: the PO-line picker ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACP10_picker_without_the_create_permission_is_403_even_for_an_order_that_does_not_exist()
    {
        var response = await Client(Read).GetAsync("/api/grn/po-lines/PO-NOPE");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ACP10_picker_404_for_a_missing_deleted_other_company_or_other_tenant_order()
    {
        await SeedOrder("PO-B", PoStatus.Approved, company: _otherCompany);
        await SeedOrder("PO-T", PoStatus.Approved, tenant: _otherTenant);
        await SeedOrder("PO-D", PoStatus.Approved, deleted: true);
        var client = Client(Create);

        foreach (var poId in new[] { "PO-NOPE", "PO-B", "PO-T", "PO-D" })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/grn/po-lines/" + poId)).StatusCode);
        }
    }

    [Theory]
    [InlineData(PoStatus.Draft)]
    [InlineData(PoStatus.Received)]
    [InlineData(PoStatus.Closed)]
    [InlineData(PoStatus.Cancelled)]
    public async Task ACP10_picker_422_PO_NOT_RECEIVABLE_for_an_order_that_is_not_open(PoStatus status)
    {
        await SeedOrder(Po, status);

        var response = await Client(Create).GetAsync("/api/grn/po-lines/" + Po);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("PO_NOT_RECEIVABLE", await Code(response));
    }

    [Fact]
    public async Task ACP10_picker_lists_every_order_line_with_the_X1_count_marks_completed_lines_and_writes_nothing()
    {
        var order = await SeedOrder(Po, PoStatus.Approved, lines: [PoLinkHarness.OrderLine("1", "10"), PoLinkHarness.OrderLine("2", "5", GrnHarness.Item2)]);
        var client = Client(Create, Read);
        Assert.Equal(HttpStatusCode.Created, (await Post(client, Body(Po, Line("1", "10")), "host-p10")).StatusCode);
        // an in-flight Draft (stock movement started) counts, as in the quantity rule
        await Grns.InsertOneAsync(new GoodsReceipt
        {
            TenantId = _tenant, LegalEntityId = _company, GrnId = "GRN-INFLIGHT", PoId = Po, WarehouseId = GrnHarness.Warehouse, LocationId = GrnHarness.Location,
            Status = GrnStatus.Draft, PostingState = GrnPostingState.InProgress, IdempotencyKey = "seed-inflight",
            Lines = [new GrnLine { PoLineId = "2", ItemId = GrnHarness.Item2, SkuId = GrnHarness.Sku1, Quantity = "2", UomId = "BOX", InventoryTransactionId = "txn-x" }]
        });
        var before = await Order(order.Id);
        var outbox = (await Outbox()).Count;

        var response = await client.GetAsync("/api/grn/po-lines/" + Po);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await Json(response)).GetProperty("data");
        Assert.Equal(Po, data.GetProperty("poId").GetString());
        Assert.Equal("PartiallyReceived", data.GetProperty("poStatus").GetString());
        var lines = data.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        static decimal D(JsonElement e, string name) => decimal.Parse(e.GetProperty(name).GetString()!, CultureInfo.InvariantCulture);
        var first = lines.Single(l => l.GetProperty("poLineId").GetString() == "1");
        Assert.Equal((10m, 10m, 0m, true), (D(first, "orderedQuantity"), D(first, "receivedQuantity"), D(first, "remainingQuantity"), first.GetProperty("completed").GetBoolean()));
        var second = lines.Single(l => l.GetProperty("poLineId").GetString() == "2");
        Assert.Equal((5m, 2m, 3m, false), (D(second, "orderedQuantity"), D(second, "receivedQuantity"), D(second, "remainingQuantity"), second.GetProperty("completed").GetBoolean()));
        Assert.Equal(GrnHarness.Item2, second.GetProperty("itemId").GetString());
        Assert.Equal("BOX", second.GetProperty("uomId").GetString());

        var after = await Order(order.Id);
        Assert.Equal(before.Version, after.Version);
        Assert.Equal(outbox, (await Outbox()).Count);
    }

    [Fact]
    public async Task ACP10_the_po_lines_segment_does_not_clash_with_the_grnId_route()
    {
        await SeedOrder(Po, PoStatus.Approved);
        var client = Client(Create, Read);
        var created = await Post(client, Body(Po, Line("1", "4")), "host-route");
        var grnId = (await Json(created)).GetProperty("data").GetProperty("grnId").GetString();

        // GET /api/grn/po-lines (no order) is the {grnId} route with grnId "po-lines": no such receipt
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/grn/po-lines")).StatusCode);
        // the GRN read still answers the GRN, the picker the order
        var grn = await Json(await client.GetAsync("/api/grn/" + grnId));
        Assert.Equal(grnId, grn.GetProperty("data").GetProperty("grnId").GetString());
        var picker = await Json(await client.GetAsync("/api/grn/po-lines/" + Po));
        Assert.Equal(Po, picker.GetProperty("data").GetProperty("poId").GetString());
    }
}
