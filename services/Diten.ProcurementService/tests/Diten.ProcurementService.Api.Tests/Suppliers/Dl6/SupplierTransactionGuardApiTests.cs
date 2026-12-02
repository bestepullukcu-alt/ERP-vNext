using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;
using ContractEntity = Diten.ProcurementService.Domain.Entities.Contract;

namespace Diten.ProcurementService.Api.Tests.Suppliers.Dl6;

/// <summary>
/// MOD-0140 DL-6 on the REAL Procurement host over the test replica set (§16 AC-DL6-1…AC-DL6-7, §17): the five create
/// endpoints refuse a supplier whose relationship with the caller company is not <c>Active</c> — 422
/// <c>SUPPLIER_NOT_TRANSACTABLE</c>, nothing written — behind the real permission check (403 first, no status leak) and the
/// real Tenant + LegalEntity + !IsDeleted supplier read (other tenant / deleted relationship → 404 <c>UNKNOWN_REFERENCE</c>).
/// Every test runs under both <c>Suppliers:Model</c> values (the two sealed subclasses).
/// </summary>
public abstract class SupplierTransactionGuardApiTests(ProcurementMongoReplicaSet mongo, string supplierModel) : IAsyncLifetime
{
    protected const string Item = "b1f2c3d4-0000-0000-0000-000000000001";
    private const string SeedPoId = "PO-DL6SEED";
    private const string SeedPoLineId = "POL-DL6SEED";
    private const string SeedRfxId = "RFX-DL6SEED";
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public static readonly TheoryData<SupplierStatus> ClosedStatuses = new() { SupplierStatus.OnHold, SupplierStatus.Blocked, SupplierStatus.Inactive };

    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid CompanyA = Guid.NewGuid();
    protected readonly Guid CompanyB = Guid.NewGuid();
    protected readonly Guid CompanyC = Guid.NewGuid();
    protected readonly Guid User = Guid.NewGuid();
    protected ProcurementApiFactory Factory = null!;

    /// <summary>One of the five create endpoints: its permission, how to call it for a supplier code, its record's id field and collection count.</summary>
    protected sealed record Endpoint(
        string Name,
        string Permission,
        string IdField,
        Func<HttpClient, string, string?, Task<HttpResponseMessage>> Send,
        Func<IMongoDatabase, Guid, Task<long>> Count)
    {
        public override string ToString() => Name;
    }

    protected static readonly Endpoint[] Endpoints =
    [
        new("purchase-order", "procurement.purchase-orders.create", "poId",
            (c, code, key) => Post(c, "/api/purchase-orders", new
            {
                supplierId = code, currency = "TRY",
                lines = new[] { new { itemId = Item, quantity = "1", uomId = "BOX", unitPrice = "10" } }
            }, key),
            (db, t) => db.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).CountDocumentsAsync(x => x.TenantId == t)),
        new("invoice", "procurement.invoice-match.create", "invoiceId",
            (c, code, key) => Post(c, "/api/invoice-match/invoices", new
            {
                supplierId = code, poId = SeedPoId, invoiceNumber = "INV-" + Guid.NewGuid().ToString("N")[..10], currency = "TRY",
                lines = new[] { new { poLineId = SeedPoLineId, itemId = Item, quantity = "1", unitPrice = "10", lineAmount = "10" } }
            }, key),
            (db, t) => db.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName).CountDocumentsAsync(x => x.TenantId == t)),
        new("rfx-invitee", "procurement.sourcing.create", "rfxId",
            (c, code, key) => Post(c, "/api/sourcing/events", Rfx([code]), key),
            (db, t) => db.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName).CountDocumentsAsync(x => x.TenantId == t)),
        new("bid", "procurement.sourcing.bid", "bidId",
            (c, code, key) => Post(c, $"/api/sourcing/events/{SeedRfxId}/bids", new
            {
                supplierId = code,
                lines = new[] { new { itemId = Item, unitPrice = "10" } }
            }, key),
            (db, t) => db.GetCollection<Bid>(SourcingIndexConfiguration.BidCollectionName).CountDocumentsAsync(x => x.TenantId == t)),
        new("contract", "procurement.contracts.create", "contractId",
            (c, code, key) => Post(c, "/api/contracts", new
            {
                supplierId = code, title = "DL-6 framework", effectiveFrom = "2026-10-01", effectiveTo = "2027-09-30", currency = "TRY"
            }, key),
            (db, t) => db.GetCollection<ContractEntity>(ContractingIndexConfiguration.ContractCollectionName).CountDocumentsAsync(x => x.TenantId == t))
    ];

    protected static readonly string[] AllCreatePermissions = Endpoints.Select(e => e.Permission).ToArray();

    public static TheoryData<string> EndpointNames => new(Endpoints.Select(e => e.Name));

    public static TheoryData<string, SupplierStatus> EndpointsByClosedStatus
    {
        get
        {
            var data = new TheoryData<string, SupplierStatus>();
            foreach (var endpoint in Endpoints)
            {
                foreach (var status in new[] { SupplierStatus.OnHold, SupplierStatus.Blocked, SupplierStatus.Inactive })
                {
                    data.Add(endpoint.Name, status);
                }
            }

            return data;
        }
    }

    protected IMongoDatabase Database => Factory.Database;

    public async Task InitializeAsync()
    {
        var database = await mongo.FreshDatabaseAsync();
        await database.GetCollection<SupplierMaster>(SupplierTenantModelIndexConfiguration.MasterCollectionName).Indexes
            .CreateManyAsync(SupplierTenantModelIndexConfiguration.BuildMasterIndexes());
        await database.GetCollection<SupplierCompanyRelationship>(SupplierTenantModelIndexConfiguration.RelationshipCollectionName).Indexes
            .CreateManyAsync(SupplierTenantModelIndexConfiguration.BuildRelationshipIndexes());
        Factory = new ProcurementApiFactory(mongo, supplierModel);
        _ = Factory.Server;
        foreach (var company in new[] { CompanyA, CompanyB, CompanyC })
        {
            await SeedPrerequisitesAsync(Tenant, company);
        }
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    // ── model-specific seeding: the caller company's record (PerLegalEntity) or relationship (TenantShared) ──────────

    /// <summary>The supplier <paramref name="code"/> as company <paramref name="company"/> of <paramref name="tenant"/> sees it, in <paramref name="status"/>.</summary>
    protected abstract Task SeedSupplierAsync(Guid tenant, Guid company, string code, SupplierStatus status);

    protected abstract Task SetStatusAsync(Guid tenant, Guid company, string code, SupplierStatus status);

    /// <summary>Soft delete (IsDeleted + DeletedAt) of the company's record / relationship; the status is kept as it was.</summary>
    protected abstract Task SoftDeleteAsync(Guid tenant, Guid company, string code);

    // ── AC-DL6-1 / AC-DL6-2: refusal by name, nothing written, Active passes ─────────────────────────────────────

    [Theory]
    [MemberData(nameof(EndpointsByClosedStatus))]
    public async Task A_closed_relationship_is_refused_422_by_name_and_nothing_is_written_and_Active_passes(string endpointName, SupplierStatus status)
    {
        var endpoint = Find(endpointName);
        var code = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, code, status);
        var client = Client(CompanyA, AllCreatePermissions);

        var before = await endpoint.Count(Database, Tenant);
        await AssertNotTransactable(await endpoint.Send(client, code, null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));

        // gap control: the same request with the relationship Active succeeds and writes one record
        await SetStatusAsync(Tenant, CompanyA, code, SupplierStatus.Active);
        await Data(await endpoint.Send(client, code, null), HttpStatusCode.Created);
        Assert.Equal(before + 1, await endpoint.Count(Database, Tenant));
    }

    [Theory]
    [MemberData(nameof(EndpointNames))]
    public async Task Unknown_supplier_stays_404_UNKNOWN_REFERENCE_and_is_checked_before_the_status(string endpointName)
    {
        var endpoint = Find(endpointName);
        var client = Client(CompanyA, AllCreatePermissions);
        var before = await endpoint.Count(Database, Tenant);

        await AssertUnknown(await endpoint.Send(client, "SUP-NOSUCH00", null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));
    }

    [Theory]
    [MemberData(nameof(EndpointNames))]
    public async Task A_replay_after_the_supplier_closes_returns_the_existing_record_and_a_new_key_is_refused(string endpointName)
    {
        var endpoint = Find(endpointName);
        var code = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, code, SupplierStatus.Active);
        var client = Client(CompanyA, AllCreatePermissions);
        var key = $"dl6-{endpointName}-{Guid.NewGuid():N}";

        var first = await Data(await endpoint.Send(client, code, key), HttpStatusCode.Created);
        var after = await endpoint.Count(Database, Tenant);

        await SetStatusAsync(Tenant, CompanyA, code, SupplierStatus.Blocked);
        var replay = await Data(await endpoint.Send(client, code, key), HttpStatusCode.Created);
        Assert.Equal(first.GetProperty(endpoint.IdField).GetString(), replay.GetProperty(endpoint.IdField).GetString());
        Assert.Equal(after, await endpoint.Count(Database, Tenant));

        await AssertNotTransactable(await endpoint.Send(client, code, $"{key}-new"));
        Assert.Equal(after, await endpoint.Count(Database, Tenant));
    }

    [Fact]
    public async Task Rfx_with_one_closed_invitee_writes_no_rfx_and_an_rfx_without_invitees_is_created_as_today()
    {
        var open = NewCode();
        var closed = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, open, SupplierStatus.Active);
        await SeedSupplierAsync(Tenant, CompanyA, closed, SupplierStatus.OnHold);
        var client = Client(CompanyA, AllCreatePermissions);
        var rfx = Find("rfx-invitee");
        var before = await rfx.Count(Database, Tenant);

        // the closed supplier is the SECOND invitee
        await AssertNotTransactable(await Post(client, "/api/sourcing/events", Rfx([open, closed]), null));
        Assert.Equal(before, await rfx.Count(Database, Tenant));

        await Data(await Post(client, "/api/sourcing/events", Rfx([]), null), HttpStatusCode.Created);
        Assert.Equal(before + 1, await rfx.Count(Database, Tenant));
    }

    // ── AC-DL6-3: company isolation ────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(EndpointNames))]
    public async Task Company_A_closed_is_422_company_B_active_succeeds_unrelated_company_C_is_404(string endpointName)
    {
        var endpoint = Find(endpointName);
        var code = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, code, SupplierStatus.Blocked);
        await SeedSupplierAsync(Tenant, CompanyB, code, SupplierStatus.Active);
        var before = await endpoint.Count(Database, Tenant);

        await AssertNotTransactable(await endpoint.Send(Client(CompanyA, AllCreatePermissions), code, null));
        await Data(await endpoint.Send(Client(CompanyB, AllCreatePermissions), code, null), HttpStatusCode.Created);
        await AssertUnknown(await endpoint.Send(Client(CompanyC, AllCreatePermissions), code, null));
        Assert.Equal(before + 1, await endpoint.Count(Database, Tenant));
    }

    // ── AC-DL6-5: the permission check comes first; a closed supplier's status does not leak ─────────────────────

    [Theory]
    [MemberData(nameof(EndpointsByClosedStatus))]
    public async Task Without_the_endpoint_permission_a_closed_supplier_gives_the_same_403_as_an_active_one(string endpointName, SupplierStatus status)
    {
        var endpoint = Find(endpointName);
        var closed = NewCode();
        var active = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, closed, status);
        await SeedSupplierAsync(Tenant, CompanyA, active, SupplierStatus.Active);
        var withoutIt = Client(CompanyA, AllCreatePermissions.Where(p => p != endpoint.Permission));
        var before = await endpoint.Count(Database, Tenant);

        var closedResponse = await endpoint.Send(withoutIt, closed, null);
        var activeResponse = await endpoint.Send(withoutIt, active, null);
        var closedBody = await closedResponse.Content.ReadAsStringAsync();
        var activeBody = await activeResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Forbidden, closedResponse.StatusCode);
        Assert.Equal(activeResponse.StatusCode, closedResponse.StatusCode);
        Assert.DoesNotContain("SUPPLIER_NOT_TRANSACTABLE", closedBody, StringComparison.Ordinal);
        Assert.Equal(ErrorCodes(activeBody), ErrorCodes(closedBody));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));

        // gap control: the same request with the endpoint's permission is the 422 refusal
        await AssertNotTransactable(await endpoint.Send(Client(CompanyA, [endpoint.Permission]), closed, null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));
    }

    // ── AC-DL6-6: another tenant's supplier id is 404, never its status ─────────────────────────────────────────

    [Theory]
    [MemberData(nameof(EndpointNames))]
    public async Task Another_tenants_supplier_is_404_and_the_same_code_in_both_tenants_reads_only_the_callers_status(string endpointName)
    {
        var endpoint = Find(endpointName);
        var otherTenant = Guid.NewGuid();
        var onlyThere = NewCode();
        var inBoth = NewCode();

        // the other tenant uses the SAME company id: only the tenant filter separates them
        await SeedSupplierAsync(otherTenant, CompanyA, onlyThere, SupplierStatus.Blocked);
        await SeedSupplierAsync(otherTenant, CompanyA, inBoth, SupplierStatus.Blocked);
        await SeedSupplierAsync(Tenant, CompanyA, inBoth, SupplierStatus.Active);
        var client = Client(CompanyA, AllCreatePermissions);
        var before = await endpoint.Count(Database, Tenant);

        await AssertUnknown(await endpoint.Send(client, onlyThere, null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));

        await Data(await endpoint.Send(client, inBoth, null), HttpStatusCode.Created);
        Assert.Equal(before + 1, await endpoint.Count(Database, Tenant));
        Assert.Equal(0, await endpoint.Count(Database, otherTenant));
    }

    [Fact]
    public async Task Rfx_inviting_another_tenants_supplier_is_404_for_the_whole_request()
    {
        var otherTenant = Guid.NewGuid();
        var foreign = NewCode();
        var own = NewCode();
        await SeedSupplierAsync(otherTenant, CompanyA, foreign, SupplierStatus.Blocked);
        await SeedSupplierAsync(Tenant, CompanyA, own, SupplierStatus.Active);
        var rfx = Find("rfx-invitee");
        var before = await rfx.Count(Database, Tenant);

        await AssertUnknown(await Post(Client(CompanyA, AllCreatePermissions), "/api/sourcing/events", Rfx([own, foreign]), null));
        Assert.Equal(before, await rfx.Count(Database, Tenant));
    }

    // ── AC-DL6-7: a deleted relationship is 404 whatever its status was ─────────────────────────────────────────

    [Theory]
    [MemberData(nameof(EndpointsByClosedStatus))]
    public async Task A_deleted_relationship_that_was_closed_is_404_not_422(string endpointName, SupplierStatus status)
    {
        var endpoint = Find(endpointName);
        var code = NewCode();
        await SeedSupplierAsync(Tenant, CompanyA, code, status);
        await SoftDeleteAsync(Tenant, CompanyA, code);
        var before = await endpoint.Count(Database, Tenant);

        await AssertUnknown(await endpoint.Send(Client(CompanyA, AllCreatePermissions), code, null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────────

    protected HttpClient Client(Guid company, IEnumerable<string> permissions) => Factory.ClientFor(Tenant, company, User, permissions);

    protected static Endpoint Find(string name) => Endpoints.Single(e => e.Name == name);

    protected static string NewCode() => "SUP-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    protected static object Rfx(IEnumerable<string> invited) => new
    {
        type = "RFQ", title = "DL-6 sourcing", invitedSupplierIds = invited.ToArray(),
        lines = new[] { new { itemId = Item, quantity = "1", uomId = "BOX" } }
    };

    /// <summary>An approved PO (invoice capture needs one) and a published RFx without invitees (a bid needs one) in the company.</summary>
    private async Task SeedPrerequisitesAsync(Guid tenant, Guid company)
    {
        await Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertOneAsync(new PurchaseOrder
        {
            TenantId = tenant, LegalEntityId = company, PoId = SeedPoId, SupplierId = "SUP-SEEDPO00", Currency = "TRY", Status = PoStatus.Approved,
            Lines = [new PoLine { PoLineId = SeedPoLineId, ItemId = Item, Quantity = "100", UomId = "BOX", UnitPrice = "10", LineAmount = "1000" }],
            TotalAmount = "1000"
        });
        await Database.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName).InsertOneAsync(new RfxEvent
        {
            TenantId = tenant, LegalEntityId = company, RfxId = SeedRfxId, Title = "DL-6 seed", Status = RfxStatus.Published,
            Lines = [new RfxLine { ItemId = Item, Quantity = "1", UomId = "BOX" }]
        });
    }

    protected static async Task<HttpResponseMessage> Post(HttpClient client, string path, object body, string? key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return await client.SendAsync(request);
    }

    protected static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{(int)response.StatusCode} {response.RequestMessage?.Method} {response.RequestMessage?.RequestUri}: {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    protected static async Task AssertNotTransactable(HttpResponseMessage response) =>
        await AssertError(response, HttpStatusCode.UnprocessableEntity, "SUPPLIER_NOT_TRANSACTABLE");

    protected static async Task AssertUnknown(HttpResponseMessage response) =>
        await AssertError(response, HttpStatusCode.NotFound, "UNKNOWN_REFERENCE");

    private static async Task AssertError(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, $"expected {(int)status} {code}, got {(int)response.StatusCode} {response.RequestMessage?.RequestUri}: {text}");
        var body = JsonDocument.Parse(text).RootElement;
        Assert.Equal(code, Assert.Single(body.GetProperty("errors").EnumerateArray()).GetString());
        Assert.Equal((int)status, body.GetProperty("statusCode").GetInt32());
    }

    /// <summary>The envelope's error codes, or the raw body when it is not the envelope (the 403 is written by the framework).</summary>
    private static string ErrorCodes(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return string.Empty;
        }

        try
        {
            var root = JsonDocument.Parse(body).RootElement;
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("errors", out var errors)
                ? string.Join(",", errors.EnumerateArray().Select(e => e.ToString()))
                : root.ValueKind.ToString();
        }
        catch (JsonException)
        {
            return body;
        }
    }
}

/// <summary>DL-6 under <c>Suppliers:Model = PerLegalEntity</c> (default / roll-back): one per-company <c>suppliers</c> record = the relationship.</summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class SupplierTransactionGuardPerLegalEntityApiTests(ProcurementMongoReplicaSet mongo)
    : SupplierTransactionGuardApiTests(mongo, "PerLegalEntity")
{
    private IMongoCollection<Supplier> Suppliers => Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName);

    protected override Task SeedSupplierAsync(Guid tenant, Guid company, string code, SupplierStatus status) =>
        Suppliers.InsertOneAsync(new Supplier { TenantId = tenant, LegalEntityId = company, SupplierId = code, Name = code, Status = status });

    protected override Task SetStatusAsync(Guid tenant, Guid company, string code, SupplierStatus status) =>
        Suppliers.UpdateOneAsync(Scope(tenant, company, code), Builders<Supplier>.Update.Set(x => x.Status, status));

    protected override Task SoftDeleteAsync(Guid tenant, Guid company, string code) =>
        Suppliers.UpdateOneAsync(Scope(tenant, company, code),
            Builders<Supplier>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));

    private static FilterDefinition<Supplier> Scope(Guid tenant, Guid company, string code) =>
        Builders<Supplier>.Filter.Eq(x => x.TenantId, (Guid?)tenant)
        & Builders<Supplier>.Filter.Eq(x => x.LegalEntityId, (Guid?)company)
        & Builders<Supplier>.Filter.Eq(x => x.SupplierId, code);
}

/// <summary>
/// DL-6 under <c>Suppliers:Model = TenantShared</c>: one <c>supplier_masters</c> record per tenant, the caller company's
/// <c>supplier_company_relationships</c> record carries the status; read by the other modules through
/// <c>TenantSharedSupplierLookup</c> (their files unchanged). Also: a legacy code and the real status endpoint.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class SupplierTransactionGuardTenantSharedApiTests(ProcurementMongoReplicaSet mongo)
    : SupplierTransactionGuardApiTests(mongo, "TenantShared")
{
    private IMongoCollection<SupplierMaster> Masters =>
        Database.GetCollection<SupplierMaster>(SupplierTenantModelIndexConfiguration.MasterCollectionName);

    private IMongoCollection<SupplierCompanyRelationship> Relationships =>
        Database.GetCollection<SupplierCompanyRelationship>(SupplierTenantModelIndexConfiguration.RelationshipCollectionName);

    protected override async Task SeedSupplierAsync(Guid tenant, Guid company, string code, SupplierStatus status)
    {
        var master = await MasterAsync(tenant, code);
        if (master is null)
        {
            master = new SupplierMaster { TenantId = tenant, SupplierId = code, Name = code };
            await Masters.InsertOneAsync(master);
        }

        await Relationships.InsertOneAsync(new SupplierCompanyRelationship
        {
            TenantId = tenant, LegalEntityId = company, SupplierRef = master.Id, Status = status,
            OnboardingStatus = OnboardingStatus.Approved, PurchasingEnabled = true
        });
    }

    protected override async Task SetStatusAsync(Guid tenant, Guid company, string code, SupplierStatus status) =>
        await Relationships.UpdateOneAsync(await ScopeAsync(tenant, company, code), Builders<SupplierCompanyRelationship>.Update.Set(x => x.Status, status));

    protected override async Task SoftDeleteAsync(Guid tenant, Guid company, string code) =>
        await Relationships.UpdateOneAsync(await ScopeAsync(tenant, company, code),
            Builders<SupplierCompanyRelationship>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));

    [Theory]
    [MemberData(nameof(EndpointNames))]
    public async Task A_legacy_code_of_a_closed_relationship_is_refused_too(string endpointName)
    {
        var endpoint = Find(endpointName);
        var code = NewCode();
        var legacy = "OLD-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        await SeedSupplierAsync(Tenant, CompanyA, code, SupplierStatus.Blocked);
        await Relationships.UpdateOneAsync(await ScopeAsync(Tenant, CompanyA, code),
            Builders<SupplierCompanyRelationship>.Update.Set(x => x.LegacySupplierCodes, [legacy]));
        var client = Client(CompanyA, AllCreatePermissions);
        var before = await endpoint.Count(Database, Tenant);

        await AssertNotTransactable(await endpoint.Send(client, legacy, null));
        Assert.Equal(before, await endpoint.Count(Database, Tenant));

        // gap control: the same legacy code with the relationship Active succeeds
        await SetStatusAsync(Tenant, CompanyA, code, SupplierStatus.Active);
        await Data(await endpoint.Send(client, legacy, null), HttpStatusCode.Created);
    }

    [Fact]
    public async Task Closing_through_the_relationship_endpoint_stops_new_transactions_and_the_supplier_stays_visible_and_manageable()
    {
        var supplierPermissions = new[] { "procurement.suppliers.read", "procurement.suppliers.create", "procurement.suppliers.update" };
        var client = Client(CompanyA, [.. supplierPermissions, .. AllCreatePermissions]);
        var created = await Data(await client.PostAsJsonAsync("/api/suppliers",
            new { name = "Closable", country = "TR", taxId = "DL6-" + Guid.NewGuid().ToString("N")[..6], contacts = Array.Empty<object>() }), HttpStatusCode.Created);
        var code = created.GetProperty("supplierId").GetString()!;
        await Data(await Find("contract").Send(client, code, null), HttpStatusCode.Created);

        var relationship = await Data(await client.GetAsync($"/api/suppliers/{code}/relationship"));
        await Data(await PutStatus(client, code, "OnHold", relationship.GetProperty("version").GetInt32()));
        foreach (var endpoint in Endpoints)
        {
            await AssertNotTransactable(await endpoint.Send(client, code, null));
        }

        // still visible and manageable in its company (§8): detail, eligibility (false), and back to Active
        Assert.Equal("OnHold", (await Data(await client.GetAsync($"/api/suppliers/{code}"))).GetProperty("status").GetString());
        Assert.False((await Data(await client.GetAsync($"/api/suppliers/{code}/eligibility"))).GetProperty("eligibleForTransactions").GetBoolean());
        relationship = await Data(await client.GetAsync($"/api/suppliers/{code}/relationship"));
        await Data(await PutStatus(client, code, "Active", relationship.GetProperty("version").GetInt32()));
        await Data(await Find("purchase-order").Send(client, code, null), HttpStatusCode.Created);
    }

    private static async Task<HttpResponseMessage> PutStatus(HttpClient client, string code, string status, int version)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/suppliers/{code}/relationship/status") { Content = JsonContent.Create(new { status }) };
        request.Headers.TryAddWithoutValidation("If-Match", version.ToString());
        return await client.SendAsync(request);
    }

    private async Task<SupplierMaster?> MasterAsync(Guid tenant, string code) =>
        await Masters.Find(m => m.TenantId == tenant && m.SupplierId == code).FirstOrDefaultAsync();

    private async Task<FilterDefinition<SupplierCompanyRelationship>> ScopeAsync(Guid tenant, Guid company, string code)
    {
        var master = await MasterAsync(tenant, code) ?? throw new InvalidOperationException($"no master {code} in {tenant}");
        return Builders<SupplierCompanyRelationship>.Filter.Eq(x => x.TenantId, (Guid?)tenant)
               & Builders<SupplierCompanyRelationship>.Filter.Eq(x => x.LegalEntityId, (Guid?)company)
               & Builders<SupplierCompanyRelationship>.Filter.Eq(x => x.SupplierRef, master.Id);
    }
}
