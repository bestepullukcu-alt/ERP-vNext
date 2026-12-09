using System.Net;
using System.Text.Json;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0142 DL-4 on the REAL host (<c>Inventory:Mode = Mock</c>, the FU01 DL-1 behaviour as
/// merged) + real Mongo: AC-D1 permission matrix (the two FU01 endpoints are in the matrix only so that "every endpoint"
/// is checked; their rules stay in <c>Grn/Fu01/GrnApiHostTests.cs</c>), AC-D2 tenant and company isolation (read, list,
/// reverse, delete, bulk delete, retry, resolve), the bulk-delete criterion (a mixed batch answers the same for unknown
/// and foreign ids and soft-deletes only the caller's deletable record), AC-D3 soft delete. Deletable records are written
/// to the store directly as a <c>Draft</c> with no posting started (MOD-0142 §16 "Tohumlama"; which state is deletable
/// is FU01 AC-10's rule and is not restated here).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Collection = GrnIndexConfiguration.GrnCollectionName;

    protected override Type[] Controllers => [typeof(GrnController)];

    protected override Task PrepareDatabaseAsync(IMongoDatabase database) =>
        database.GetCollection<GoodsReceipt>(Collection).Indexes.CreateManyAsync(GrnIndexConfiguration.BuildGrn());

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/grn", "procurement.grn.read", async () =>
        {
            await SeedAsync(GrnStatus.Posted);
            return new HostCall("/api/grn", null, HttpStatusCode.OK);
        }),
        new("GET", "api/grn/export", "procurement.grn.read", async () =>
        {
            await SeedAsync(GrnStatus.Posted);
            return new HostCall("/api/grn/export?format=csv", null, HttpStatusCode.OK);
        }),
        // MOD-0142 DL-6 (additive row): the PO-line picker; its own rules are in Grn/PoLink/GrnPoLinkApiHostTests.cs.
        new("GET", "api/grn/po-lines/{poId}", "procurement.grn.create", async () =>
        {
            var poId = "PO-MATRIX-" + Guid.NewGuid().ToString("N")[..8];
            await Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertOneAsync(new PurchaseOrder
            {
                TenantId = Tenant, LegalEntityId = Company, PoId = poId, SupplierId = "SUP-1", Status = PoStatus.Approved, Currency = "EUR",
                Lines = [new PoLine { PoLineId = "1", ItemId = "item-1", Quantity = "1", UomId = "BOX" }]
            });
            return new HostCall($"/api/grn/po-lines/{poId}", null, HttpStatusCode.OK);
        }),
        new("GET", "api/grn/{grnId}", "procurement.grn.read", async () =>
            new HostCall($"/api/grn/{(await SeedAsync(GrnStatus.Posted)).GrnId}", null, HttpStatusCode.OK)),
        new("POST", "api/grn", "procurement.grn.create", () =>
            Task.FromResult(new HostCall("/api/grn", NewBody(), HttpStatusCode.Created, Next("grn-key")))),
        new("POST", "api/grn/{grnId}/reverse", "procurement.grn.reverse", async () =>
            new HostCall($"/api/grn/{await RecordAsync()}/reverse", null, HttpStatusCode.OK, Next("rev-key"))),
        new("POST", "api/grn/{grnId}/compensation/resolve", "procurement.grn.reverse", async () =>
            new HostCall($"/api/grn/{(await SeedAsync(GrnStatus.Draft, GrnPostingState.CompensationBlocked)).GrnId}/compensation/resolve",
                new { note = "host test: resolved by hand" }, HttpStatusCode.OK)),
        new("POST", "api/grn/{grnId}/posting/retry", "procurement.grn.create", async () =>
            new HostCall($"/api/grn/{(await SeedAsync(GrnStatus.Draft, GrnPostingState.Uncertain)).GrnId}/posting/retry", null, HttpStatusCode.OK)),
        new("DELETE", "api/grn/{grnId}", "procurement.grn.delete", async () =>
            new HostCall($"/api/grn/{(await SeedAsync()).GrnId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/grn/bulk", "procurement.grn.bulk-delete", async () =>
            new HostCall("/api/grn/bulk", new[] { (await SeedAsync()).GrnId }, HttpStatusCode.OK))
    ];

    private static object NewBody() => new
    {
        warehouseId = "WH-1",
        locationId = "LOC-1",
        lines = new[] { new { itemId = "ITEM-1", skuId = "SKU-1", skuLevel = "Lsku", quantity = "5", uomId = "EA", toStockStatus = "AVAILABLE" } }
    };

    /// <summary>A Posted GRN recorded through the API by the owner (Mock inventory) — its code.</summary>
    private async Task<string> RecordAsync()
    {
        var data = await Data(await Send(Operator(), "POST", "/api/grn", NewBody(), Next("grn-key")), HttpStatusCode.Created);
        Assert.Equal("Posted", data.GetProperty("status").GetString());
        return data.GetProperty("grnId").GetString()!;
    }

    /// <summary>A GRN written to the store: by default a Draft with no posting started (deletable under FU01 AC-10).</summary>
    private async Task<GoodsReceipt> SeedAsync(GrnStatus status = GrnStatus.Draft, GrnPostingState? state = null, Guid? tenant = null, Guid? company = null)
    {
        var code = Next("GRN");
        var entity = new GoodsReceipt
        {
            GrnId = code,
            WarehouseId = "WH-1",
            LocationId = "LOC-1",
            Status = status,
            PostingState = state,
            PostingAttempt = state is null ? 0 : 1,
            IdempotencyKey = "seed-" + code + "-" + (tenant ?? Tenant).ToString("N")[..8],
            Lines =
            [
                new GrnLine
                {
                    ItemId = "ITEM-1", SkuId = "SKU-1", SkuLevel = GrnSkuLevel.Lsku, Quantity = "5", UomId = "EA",
                    ToStockStatus = GrnStockStatus.AVAILABLE, InventoryTransactionId = status == GrnStatus.Posted ? "txn-" + code : string.Empty
                }
            ],
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company
        };
        await Database.GetCollection<GoodsReceipt>(Collection).InsertOneAsync(entity);
        return entity;
    }

    private async Task<GoodsReceipt> StoredByCodeAsync(string code) =>
        await Database.GetCollection<GoodsReceipt>(Collection).Find(x => x.GrnId == code && x.TenantId == Tenant).SingleAsync();

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_list_and_change_nothing()
    {
        var posted = await StoredByCodeAsync(await RecordAsync());
        var draft = await SeedAsync();
        var blocked = await SeedAsync(GrnStatus.Draft, GrnPostingState.CompensationBlocked);

        foreach (var (who, client) in Strangers())
        {
            foreach (var record in new[] { posted, draft, blocked })
            {
                await AssertStatus(await client.GetAsync($"/api/grn/{record.GrnId}"), HttpStatusCode.NotFound, $"{who} read {record.GrnId}");
                Assert.Equal((false, false), await Listed(client, "/api/grn", "grnId", record.GrnId));
            }

            await AssertStatus(await Send(client, "POST", $"/api/grn/{posted.GrnId}/reverse", idempotencyKey: Next("rev-key")), HttpStatusCode.NotFound, $"{who} reverse");
            await AssertStatus(await Send(client, "DELETE", $"/api/grn/{draft.GrnId}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/grn/bulk", new[] { draft.GrnId }))).GetInt32());
            await AssertStatus(await Send(client, "POST", $"/api/grn/{blocked.GrnId}/posting/retry"), HttpStatusCode.NotFound, $"{who} retry");
            await AssertStatus(await Send(client, "POST", $"/api/grn/{blocked.GrnId}/compensation/resolve", new { note = "not mine" }), HttpStatusCode.NotFound, $"{who} resolve");

            foreach (var record in new[] { posted, draft, blocked })
            {
                await AssertUntouchedAsync(Collection, record);
            }

            Assert.Equal(GrnStatus.Posted, (await StoredAsync<GoodsReceipt>(Collection, posted.Id)).Status);
            Assert.Equal(GrnPostingState.CompensationBlocked, (await StoredAsync<GoodsReceipt>(Collection, blocked.Id)).PostingState);
        }

        var owner = Operator();
        await AssertStatus(await owner.GetAsync($"/api/grn/{posted.GrnId}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/grn", "grnId", draft.GrnId));
    }

    /// <summary>MOD-0142 §16 bulk-delete criterion (Revizyon 4 F-3, Revizyon 8 measurement): all-or-nothing, unknown and foreign ids skipped alike.</summary>
    [Fact]
    public async Task Bulk_delete_of_a_mixed_batch_answers_the_same_for_unknown_and_foreign_ids_and_soft_deletes_only_the_callers_record()
    {
        var own = await SeedAsync();
        var otherTenants = await SeedAsync(tenant: OtherTenant);                 // same company id, another tenant
        var otherCompanys = await SeedAsync(company: OtherCompany);              // same tenant, another company
        var owner = Owner("procurement.grn.bulk-delete");

        var unknownOnly = await Send(owner, "DELETE", "/api/grn/bulk", new[] { "GRN-NO-SUCH-1", "GRN-NO-SUCH-2" });
        var foreignOnly = await Send(owner, "DELETE", "/api/grn/bulk", new[] { otherTenants.GrnId, otherCompanys.GrnId });
        var unknownText = await unknownOnly.Content.ReadAsStringAsync();
        var foreignText = await foreignOnly.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, unknownOnly.StatusCode);
        Assert.Equal(unknownOnly.StatusCode, foreignOnly.StatusCode);
        Assert.Equal(Shape(unknownText), Shape(foreignText));
        Assert.Equal(0, JsonDocument.Parse(foreignText).RootElement.GetProperty("data").GetInt32());

        var mixed = await Data(await Send(owner, "DELETE", "/api/grn/bulk", new[] { own.GrnId, "GRN-NO-SUCH-3", otherTenants.GrnId, otherCompanys.GrnId }));
        Assert.Equal(1, mixed.GetInt32());
        await AssertSoftDeletedAsync<GoodsReceipt>(Collection, own.Id);
        await AssertUntouchedAsync(Collection, otherTenants);
        await AssertUntouchedAsync(Collection, otherCompanys);
    }

    private static string Shape(string json)
    {
        var root = JsonDocument.Parse(json).RootElement;
        return string.Join(",", root.EnumerateObject().Select(p => $"{p.Name}:{p.Value.ValueKind}"));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_record_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var first = await SeedAsync();
        var second = await SeedAsync();
        var third = await SeedAsync(GrnStatus.Draft, GrnPostingState.Compensated);

        await AssertStatus(await Send(owner, "DELETE", $"/api/grn/{first.GrnId}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/grn/bulk", new[] { second.GrnId, third.GrnId }))).GetInt32());

        foreach (var record in new[] { first, second, third })
        {
            await AssertStatus(await owner.GetAsync($"/api/grn/{record.GrnId}"), HttpStatusCode.NotFound, $"read deleted {record.GrnId}");
            Assert.Equal((false, false), await Listed(owner, "/api/grn", "grnId", record.GrnId));
            await AssertSoftDeletedAsync<GoodsReceipt>(Collection, record.Id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/grn/{first.GrnId}"), HttpStatusCode.NotFound, "delete again");
    }
}
