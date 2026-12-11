using System.Net;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// WP-PROC-COMMON-01 DL-3 = MOD-0145 DL-4 on the REAL host + real Mongo: AC-D1 permission matrix, AC-D2 tenant and
/// company isolation (RFx: read, list, publish, bid, award, delete, bulk delete → 404 / not listed / untouched; bids:
/// not in another scope's bid list), AC-D3 soft delete.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class SourcingHostTests(ProcurementMongoReplicaSet mongo) : ProcurementHostTestsBase(mongo)
{
    private const string Events = SourcingIndexConfiguration.RfxCollectionName;
    private const string Bids = SourcingIndexConfiguration.BidCollectionName;

    protected override Type[] Controllers => [typeof(SourcingController)];

    protected override IReadOnlyList<HostEndpoint> Endpoints =>
    [
        new("GET", "api/sourcing/events", "procurement.sourcing.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/sourcing/events", null, HttpStatusCode.OK);
        }),
        new("GET", "api/sourcing/events/export", "procurement.sourcing.read", async () =>
        {
            await SeedAsync();
            return new HostCall("/api/sourcing/events/export?format=csv", null, HttpStatusCode.OK);
        }),
        new("GET", "api/sourcing/events/{rfxId}", "procurement.sourcing.read", async () =>
            new HostCall($"/api/sourcing/events/{(await SeedAsync()).RfxId}", null, HttpStatusCode.OK)),
        new("POST", "api/sourcing/events", "procurement.sourcing.create", async () =>
            new HostCall("/api/sourcing/events", NewBody(await SeedSupplierAsync()), HttpStatusCode.Created, Next("rfx-key"))),
        new("POST", "api/sourcing/events/{rfxId}/publish", "procurement.sourcing.publish", async () =>
            new HostCall($"/api/sourcing/events/{(await SeedAsync()).RfxId}/publish", null, HttpStatusCode.OK, Next("pub-key"))),
        new("GET", "api/sourcing/events/{rfxId}/bids", "procurement.sourcing.read", async () =>
        {
            var (rfx, _) = await SeedWithBidAsync();
            return new HostCall($"/api/sourcing/events/{rfx.RfxId}/bids", null, HttpStatusCode.OK);
        }),
        new("POST", "api/sourcing/events/{rfxId}/bids", "procurement.sourcing.bid", async () =>
        {
            var supplier = await SeedSupplierAsync();
            var rfx = await SeedAsync(RfxStatus.Published, supplier);
            return new HostCall($"/api/sourcing/events/{rfx.RfxId}/bids", BidBody(supplier), HttpStatusCode.Created, Next("bid-key"));
        }),
        new("POST", "api/sourcing/events/{rfxId}/award", "procurement.sourcing.award", async () =>
        {
            // MOD-0145 DL-6 (W-1): an award only after the closing date → the permitted call is seeded with a closed RFx.
            var (rfx, bid) = await SeedWithBidAsync(PastClosing);
            return new HostCall($"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId, rationale = "best price" }, HttpStatusCode.OK, Next("award-key"));
        }),
        // MOD-0145 DL-6: no If-Match in the matrix (HostCall has none) → the permitted call stops at the handler's 422, past the
        // permission, the lookups and the state / closing checks (emsal PurchaseOrderHostTests PATCH row).
        new("POST", "api/sourcing/events/{rfxId}/bids/{bidId}/evaluation", "procurement.sourcing.evaluate", async () =>
        {
            var (rfx, bid) = await SeedWithBidAsync(PastClosing);
            return new HostCall($"/api/sourcing/events/{rfx.RfxId}/bids/{bid.BidId}/evaluation", new { evaluationScore = "87.5" }, HttpStatusCode.UnprocessableEntity, Next("eval-key"));
        }),
        new("DELETE", "api/sourcing/events/{rfxId}", "procurement.sourcing.delete", async () =>
            new HostCall($"/api/sourcing/events/{(await SeedAsync()).RfxId}", null, HttpStatusCode.OK)),
        new("DELETE", "api/sourcing/events/bulk", "procurement.sourcing.bulk-delete", async () =>
            new HostCall("/api/sourcing/events/bulk", new[] { (await SeedAsync()).RfxId }, HttpStatusCode.OK))
    ];

    private static object NewBody(string supplierId) => new
    {
        type = "RFQ",
        title = "Host test tender",
        closesAt = DateTimeOffset.UtcNow.AddDays(30),
        invitedSupplierIds = new[] { supplierId },
        lines = new[] { new { itemId = "ITEM-1", quantity = "10", uomId = "EA" } }
    };

    private static object BidBody(string supplierId) => new
    {
        supplierId,
        lines = new[] { new { itemId = "ITEM-1", unitPrice = "9.5", leadTimeDays = 7 } }
    };

    /// <summary>MOD-0145 DL-6: a closing date that has passed (score and award need one — V-3, W-1).</summary>
    private static readonly DateTimeOffset PastClosing = new(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private async Task<RfxEvent> SeedAsync(RfxStatus status = RfxStatus.Draft, string? invited = null, DateTimeOffset? closesAt = null)
    {
        var entity = new RfxEvent
        {
            RfxId = Next("RFX"),
            Type = RfxType.RFQ,
            Title = "Seeded tender",
            Status = status,
            ClosesAt = closesAt ?? DateTimeOffset.UtcNow.AddDays(30),
            InvitedSupplierIds = invited is null ? [] : [invited],
            Lines = [new RfxLine { ItemId = "ITEM-1", Quantity = "10", UomId = "EA" }],
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<RfxEvent>(Events).InsertOneAsync(entity);
        return entity;
    }

    /// <summary>A Published RFx of the owner with one bid of an invited, Active supplier.</summary>
    private async Task<(RfxEvent Rfx, Bid Bid)> SeedWithBidAsync(DateTimeOffset? closesAt = null)
    {
        var supplier = await SeedSupplierAsync();
        var rfx = await SeedAsync(RfxStatus.Published, supplier, closesAt);
        var bid = new Bid
        {
            BidId = Next("BID"),
            RfxId = rfx.RfxId,
            SupplierId = supplier,
            Lines = [new BidLine { ItemId = "ITEM-1", UnitPrice = "9.5", LeadTimeDays = 7 }],
            TenantId = Tenant,
            LegalEntityId = Company
        };
        await Database.GetCollection<Bid>(Bids).InsertOneAsync(bid);
        return (rfx, bid);
    }

    // ===================================================================================================== AC-D2
    [Fact]
    public async Task Another_tenant_and_another_company_get_404_see_nothing_in_the_lists_and_change_nothing()
    {
        var draft = await SeedAsync();
        var (published, bid) = await SeedWithBidAsync();

        foreach (var (who, client) in Strangers())
        {
            foreach (var record in new[] { draft, published })
            {
                await AssertStatus(await client.GetAsync($"/api/sourcing/events/{record.RfxId}"), HttpStatusCode.NotFound, $"{who} read {record.RfxId}");
                Assert.Equal((false, false), await Listed(client, "/api/sourcing/events", "rfxId", record.RfxId));
            }

            Assert.Empty(await ListCodes(await client.GetAsync($"/api/sourcing/events/{published.RfxId}/bids"), "bidId"));
            await AssertStatus(await Send(client, "POST", $"/api/sourcing/events/{draft.RfxId}/publish", idempotencyKey: Next("pub-key")), HttpStatusCode.NotFound, $"{who} publish");

            // the stranger bids with a supplier of its own scope — the owner's RFx is still not found
            var strangersSupplier = who.StartsWith("another tenant", StringComparison.Ordinal)
                ? await SeedSupplierAsync(OtherTenant, Company)
                : await SeedSupplierAsync(Tenant, OtherCompany);
            await AssertStatus(await Send(client, "POST", $"/api/sourcing/events/{published.RfxId}/bids", BidBody(strangersSupplier), Next("bid-key")),
                HttpStatusCode.NotFound, $"{who} bid");
            await AssertStatus(await Send(client, "POST", $"/api/sourcing/events/{published.RfxId}/award", new { awardedBidId = bid.BidId }, Next("award-key")),
                HttpStatusCode.NotFound, $"{who} award");
            await AssertStatus(await Send(client, "DELETE", $"/api/sourcing/events/{draft.RfxId}"), HttpStatusCode.NotFound, $"{who} delete");
            Assert.Equal(0, (await Data(await Send(client, "DELETE", "/api/sourcing/events/bulk", new[] { draft.RfxId }))).GetInt32());

            await AssertUntouchedAsync(Events, draft);
            await AssertUntouchedAsync(Events, published);
            await AssertUntouchedAsync(Bids, bid);
            Assert.Equal(RfxStatus.Draft, (await StoredAsync<RfxEvent>(Events, draft.Id)).Status);
            var stored = await StoredAsync<RfxEvent>(Events, published.Id);
            Assert.Equal((RfxStatus.Published, (AwardDecision?)null), (stored.Status, stored.Award));
            Assert.Equal(1, await Database.GetCollection<Bid>(Bids).CountDocumentsAsync(x => x.RfxId == published.RfxId));
        }

        var owner = Operator();
        await AssertStatus(await owner.GetAsync($"/api/sourcing/events/{draft.RfxId}"), HttpStatusCode.OK, "owner read");
        Assert.Equal((true, true), await Listed(owner, "/api/sourcing/events", "rfxId", published.RfxId));
        Assert.Equal([bid.BidId], await ListCodes(await owner.GetAsync($"/api/sourcing/events/{published.RfxId}/bids"), "bidId"));
    }

    [Fact]
    public async Task Another_tenants_or_companys_supplier_cannot_be_invited()
    {
        foreach (var (tenant, company) in new[] { (OtherTenant, Company), (Tenant, OtherCompany) })
        {
            var foreign = await SeedSupplierAsync(tenant, company);
            await AssertStatus(await Send(Operator(), "POST", "/api/sourcing/events", NewBody(foreign), Next("rfx-key")), HttpStatusCode.NotFound, "foreign invitee");
        }

        Assert.Equal(0, await Database.GetCollection<RfxEvent>(Events).CountDocumentsAsync(FilterDefinition<RfxEvent>.Empty));
    }

    // ===================================================================================================== AC-D3
    [Fact]
    public async Task Delete_and_bulk_delete_are_soft_the_rfx_leaves_the_list_and_the_read_but_stays_in_the_collection()
    {
        var owner = Operator();
        var created = await Data(await Send(owner, "POST", "/api/sourcing/events", NewBody(await SeedSupplierAsync()), Next("rfx-key")), HttpStatusCode.Created);
        var first = created.GetProperty("rfxId").GetString()!;
        var firstId = (await Database.GetCollection<RfxEvent>(Events).Find(x => x.RfxId == first).SingleAsync()).Id;
        var second = await SeedAsync();
        var third = await SeedAsync();

        await AssertStatus(await Send(owner, "DELETE", $"/api/sourcing/events/{first}"), HttpStatusCode.OK, "delete");
        Assert.Equal(2, (await Data(await Send(owner, "DELETE", "/api/sourcing/events/bulk", new[] { second.RfxId, third.RfxId }))).GetInt32());

        foreach (var (code, id) in new[] { (first, firstId), (second.RfxId, second.Id), (third.RfxId, third.Id) })
        {
            await AssertStatus(await owner.GetAsync($"/api/sourcing/events/{code}"), HttpStatusCode.NotFound, $"read deleted {code}");
            Assert.Equal((false, false), await Listed(owner, "/api/sourcing/events", "rfxId", code));
            await AssertSoftDeletedAsync<RfxEvent>(Events, id);
        }

        await AssertStatus(await Send(owner, "DELETE", $"/api/sourcing/events/{first}"), HttpStatusCode.NotFound, "delete again");
    }
}
