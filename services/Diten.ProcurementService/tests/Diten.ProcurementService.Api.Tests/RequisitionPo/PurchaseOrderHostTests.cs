using System.Net;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0141 DL-4 (purchase orders) on the REAL host + real Mongo: AC-D1 permission matrix,
/// AC-D2 tenant and company isolation (read, list, approve, delete, bulk delete), AC-D3 soft delete.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class PurchaseOrderHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Collection = RequisitionPoIndexConfiguration.PurchaseOrderCollectionName;

    protected override Type[] Controllers => [typeof(PurchaseOrdersController)];

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/purchase-orders", "procurement.purchase-orders.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/purchase-orders", null, HttpStatusCode.OK);
        }),
        new("GET", "api/purchase-orders/export", "procurement.purchase-orders.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/purchase-orders/export?format=csv", null, HttpStatusCode.OK);
        }),
        new("GET", "api/purchase-orders/{poId}", "procurement.purchase-orders.read", async () =>
            new HostCall($"/api/purchase-orders/{(await SeedAsync()).PoId}", null, HttpStatusCode.OK)),
        new("POST", "api/purchase-orders", "procurement.purchase-orders.create", async () =>
            new HostCall("/api/purchase-orders", NewBody(await SeedSupplierAsync()), HttpStatusCode.Created, Next("po-key"))),
        new("POST", "api/purchase-orders/{poId}/approve", "procurement.purchase-orders.approve", async () =>
            new HostCall($"/api/purchase-orders/{(await SeedAsync()).PoId}/approve", null, HttpStatusCode.OK)),
        // MOD-0141 DL-6: no If-Match in the matrix (HostCall has none) → the permitted call stops at the handler's 422, past the
        // 403 the matrix measures. The 200 path is PurchaseOrderDl6HostTests'.
        new("PATCH", "api/purchase-orders/{poId}", "procurement.purchase-orders.update", async () =>
            new HostCall($"/api/purchase-orders/{(await SeedAsync()).PoId}", new { currency = "TRY", lines = new[] { new { itemId = "ITEM-1", quantity = "2", uomId = "EA", unitPrice = "10" } } }, HttpStatusCode.UnprocessableEntity)),
        new("DELETE", "api/purchase-orders/{poId}", "procurement.purchase-orders.delete", async () =>
            new HostCall($"/api/purchase-orders/{(await SeedAsync()).PoId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/purchase-orders/bulk", "procurement.purchase-orders.bulk-delete", async () =>
            new HostCall("/api/purchase-orders/bulk", new[] { (await SeedAsync()).PoId }, HttpStatusCode.OK))
    ];

    private static object NewBody(string supplierId) => new
    {
        supplierId,
        currency = "TRY",
        lines = new[] { new { itemId = "ITEM-1", quantity = "2", uomId = "EA", unitPrice = "10" } }
    };

    private async Task<PurchaseOrder> SeedAsync(PoStatus status = PoStatus.Draft)
    {
        var entity = new PurchaseOrder
        {
            PoId = Next("PO"),
            SupplierId = "SUP-SEEDED",
            Status = status,
            Currency = "TRY",
            Lines = [new PoLine { PoLineId = "POL-1", ItemId = "ITEM-1", Quantity = "1", UomId = "EA", UnitPrice = "10", LineAmount = "10" }],
            TotalAmount = "10",
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<PurchaseOrder>(Collection).InsertOneAsync(entity);
        return entity;
    }

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_list_and_change_nothing()
    {
        var record = await SeedAsync();
        var code = record.PoId;

        foreach (var (who, client) in Strangers())
        {
            await AssertStatus(await client.GetAsync($"/api/purchase-orders/{code}"), HttpStatusCode.NotFound, $"{who} read");
            Assert.Equal((false, false), await Listed(client, "/api/purchase-orders", "poId", code));
            await AssertStatus(await Send(client, "POST", $"/api/purchase-orders/{code}/approve"), HttpStatusCode.NotFound, $"{who} approve");
            await AssertStatus(await Send(client, "DELETE", $"/api/purchase-orders/{code}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/purchase-orders/bulk", new[] { code }))).GetInt32());
            await AssertUntouchedAsync(Collection, record);
            Assert.Equal(PoStatus.Draft, (await StoredAsync<PurchaseOrder>(Collection, record.Id)).Status);
        }

        var owner = Operator();
        await AssertStatus(await owner.GetAsync($"/api/purchase-orders/{code}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/purchase-orders", "poId", code));
    }

    [Fact]
    public async Task Another_tenants_or_companys_supplier_is_unknown_to_the_order()
    {
        // the supplier exists, but in the other scope: the create resolves it through the same Tenant + LE filter → 404
        foreach (var (tenant, company) in new[] { (OtherTenant, Company), (Tenant, OtherCompany) })
        {
            var foreign = await SeedSupplierAsync(tenant, company);
            await AssertStatus(await Send(Operator(), "POST", "/api/purchase-orders", NewBody(foreign), Next("po-key")), HttpStatusCode.NotFound, "foreign supplier");
        }

        Assert.Equal(0, await Database.GetCollection<PurchaseOrder>(Collection).CountDocumentsAsync(FilterDefinition<PurchaseOrder>.Empty));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_record_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/purchase-orders", NewBody(await SeedSupplierAsync()), Next("po-key")), HttpStatusCode.Created);
        var first = created.GetProperty("poId").GetString()!;
        var firstId = (await Database.GetCollection<PurchaseOrder>(Collection).Find(x => x.PoId == first).SingleAsync()).Id;
        var second = await SeedAsync();
        var third = await SeedAsync();

        await AssertStatus(await Send(owner, "DELETE", $"/api/purchase-orders/{first}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/purchase-orders/bulk", new[] { second.PoId, third.PoId }))).GetInt32());

        foreach (var (code, id) in new[] { (first, firstId), (second.PoId, second.Id), (third.PoId, third.Id) })
        {
            await AssertStatus(await owner.GetAsync($"/api/purchase-orders/{code}"), HttpStatusCode.NotFound, $"read deleted {code}");
            Assert.Equal((false, false), await Listed(owner, "/api/purchase-orders", "poId", code));
            await AssertSoftDeletedAsync<PurchaseOrder>(Collection, id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/purchase-orders/{first}"), HttpStatusCode.NotFound, "delete again");
    }
}
