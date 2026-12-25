using System.Net;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0141 DL-4 (requisitions) on the REAL host + real Mongo: AC-D1 permission matrix (the
/// rules in <see cref="ProcurementHostTestsBase"/>), AC-D2 tenant and company isolation (read, list, submit, delete,
/// bulk delete → 404 / not listed / untouched), AC-D3 soft delete (single and bulk).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class RequisitionHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Collection = RequisitionPoIndexConfiguration.RequisitionCollectionName;

    protected override Type[] Controllers => [typeof(RequisitionsController)];

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/requisitions", "procurement.requisitions.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/requisitions", null, HttpStatusCode.OK);
        }),
        new("GET", "api/requisitions/export", "procurement.requisitions.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/requisitions/export?format=csv", null, HttpStatusCode.OK);
        }),
        new("GET", "api/requisitions/{requisitionId}", "procurement.requisitions.read", async () =>
            new HostCall($"/api/requisitions/{(await SeedAsync()).RequisitionId}", null, HttpStatusCode.OK)),
        new("POST", "api/requisitions", "procurement.requisitions.create", () =>
            Task.FromResult(new HostCall("/api/requisitions", NewBody(), HttpStatusCode.Created, Next("req-key")))),
        new("POST", "api/requisitions/{requisitionId}/submit", "procurement.requisitions.submit", async () =>
            new HostCall($"/api/requisitions/{(await SeedAsync()).RequisitionId}/submit", null, HttpStatusCode.OK)),
        // MOD-0141 DL-6: the matrix cannot carry an If-Match header (HostCall has none), so the permitted call stops at the
        // handler's 422 "If-Match missing" — past the 403 the matrix measures. The 200 path is RequisitionDl6Dl7HostTests'.
        new("PATCH", "api/requisitions/{requisitionId}", "procurement.requisitions.update", async () =>
            new HostCall($"/api/requisitions/{(await SeedAsync()).RequisitionId}", NewBody(), HttpStatusCode.UnprocessableEntity)),
        // MOD-0141 DL-7: a Submitted requisition sent by ANOTHER user (four eyes), so the matrix user may decide it.
        new("POST", "api/requisitions/{requisitionId}/approve", "procurement.requisitions.approve", async () =>
            new HostCall($"/api/requisitions/{(await SeedSubmittedByAnotherAsync()).RequisitionId}/approve", null, HttpStatusCode.OK, Next("decision-key"))),
        new("POST", "api/requisitions/{requisitionId}/reject", "procurement.requisitions.approve", async () =>
            new HostCall($"/api/requisitions/{(await SeedSubmittedByAnotherAsync()).RequisitionId}/reject", new { reason = "not needed" }, HttpStatusCode.OK, Next("decision-key"))),
        new("DELETE", "api/requisitions/{requisitionId}", "procurement.requisitions.delete", async () =>
            new HostCall($"/api/requisitions/{(await SeedAsync()).RequisitionId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/requisitions/bulk", "procurement.requisitions.bulk-delete", async () =>
            new HostCall("/api/requisitions/bulk", new[] { (await SeedAsync()).RequisitionId }, HttpStatusCode.OK))
    ];

    private static object NewBody() => new
    {
        lines = new[] { new { itemId = "ITEM-1", quantity = "2", uomId = "EA", needBy = "2026-12-31" } },
        justification = "host test"
    };

    private async Task<Requisition> SeedAsync(RequisitionStatus status = RequisitionStatus.Draft)
    {
        var entity = new Requisition
        {
            RequisitionId = Next("REQ"),
            Status = status,
            Lines = [new RequisitionLine { ItemId = "ITEM-1", Quantity = "1", UomId = "EA" }],
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Requisition>(Collection).InsertOneAsync(entity);
        return entity;
    }

    private async Task<Requisition> SeedSubmittedByAnotherAsync()
    {
        var entity = new Requisition
        {
            RequisitionId = Next("REQ"),
            Status = RequisitionStatus.Submitted,
            SubmittedBy = Guid.NewGuid().ToString("D"),
            SubmittedAt = DateTimeOffset.UtcNow,
            Lines = [new RequisitionLine { ItemId = "ITEM-1", Quantity = "1", UomId = "EA" }],
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Requisition>(Collection).InsertOneAsync(entity);
        return entity;
    }

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_list_and_change_nothing()
    {
        var record = await SeedAsync();
        var code = record.RequisitionId;

        foreach (var (who, client) in Strangers())
        {
            await AssertStatus(await client.GetAsync($"/api/requisitions/{code}"), HttpStatusCode.NotFound, $"{who} read");
            Assert.Equal((false, false), await Listed(client, "/api/requisitions", "requisitionId", code));
            await AssertStatus(await Send(client, "POST", $"/api/requisitions/{code}/submit"), HttpStatusCode.NotFound, $"{who} submit");
            await AssertStatus(await Send(client, "DELETE", $"/api/requisitions/{code}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/requisitions/bulk", new[] { code }))).GetInt32());
            await AssertUntouchedAsync(Collection, record);
            Assert.Equal(RequisitionStatus.Draft, (await StoredAsync<Requisition>(Collection, record.Id)).Status);
        }

        // the owner still reaches it — the 404s above come from the scope, not from a broken record
        var owner = Operator();
        await AssertStatus(await owner.GetAsync($"/api/requisitions/{code}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/requisitions", "requisitionId", code));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_record_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/requisitions", NewBody(), Next("req-key")), HttpStatusCode.Created);
        var first = created.GetProperty("requisitionId").GetString()!;
        var firstId = (await Database.GetCollection<Requisition>(Collection).Find(x => x.RequisitionId == first).SingleAsync()).Id;
        var second = await SeedAsync();
        var third = await SeedAsync();

        await AssertStatus(await Send(owner, "DELETE", $"/api/requisitions/{first}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/requisitions/bulk", new[] { second.RequisitionId, third.RequisitionId }))).GetInt32());

        foreach (var (code, id) in new[] { (first, firstId), (second.RequisitionId, second.Id), (third.RequisitionId, third.Id) })
        {
            await AssertStatus(await owner.GetAsync($"/api/requisitions/{code}"), HttpStatusCode.NotFound, $"read deleted {code}");
            Assert.Equal((false, false), await Listed(owner, "/api/requisitions", "requisitionId", code));
            await AssertSoftDeletedAsync<Requisition>(Collection, id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/requisitions/{first}"), HttpStatusCode.NotFound, "delete again");
    }
}
