using System.Text.Json;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.ThirdPartyLogistics.ThirdPartyScenario;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 — the partner link through the REAL host: the MDM rule (AC-2), the warehouse rules and the concurrent link (AC-3), the state
/// machine (AC-4), tenant / company isolation (AC-5), scope members (AC-6), permissions at run time (AC-7), idempotency and If-Match (AC-8),
/// the thresholds (AC-19), the central audit counts (AC-20) and the single stock location rule (AC-61). Every answer is checked against the
/// 3PL-BUNDLE draft's closed schemas (AC-1).
/// </summary>
public sealed class ThirdPartyPartnerTests : IClassFixture<ThirdPartyApiFactory>
{
    private readonly ThirdPartyApiFactory _factory;

    public ThirdPartyPartnerTests(ThirdPartyApiFactory factory) => _factory = factory;

    private static JsonElement Warehouse0(JsonElement partner) => partner.GetProperty("warehouses")[0];

    // ── AC-2 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_linking_needs_an_active_business_partner_with_the_3PL_role_and_copies_only_its_code()
    {
        var s = new ThirdPartyScenario(_factory);
        var warehouse = s.Warehouse();

        // unknown in MDM → 404; inactive → 422; without the role → 422 — nothing is written
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/partners", s.PartnerBody(Guid.NewGuid(), warehouse)), 404));
        Assert.Equal("TPL_PARTNER_NOT_3PL", await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(status: "Inactive"), warehouse)), 422));
        Assert.Equal("TPL_PARTNER_NOT_3PL", await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(roles: ["Carrier"]), warehouse)), 422));
        Assert.Equal("TPL_PARTNER_NOT_3PL", await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(roles: []), warehouse)), 422));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Partners));

        // another tenant's business partner is unknown to this tenant's MDM read
        var other = new ThirdPartyScenario(_factory);
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/partners", s.PartnerBody(other.BusinessPartner(), warehouse)), 404));

        // MDM cannot be reached → 503, nothing written
        var businessPartner = s.BusinessPartner(code: "BP-3PL-KUZEY", displayName: "Kuzey Lojistik A.S.");
        _factory.MdmDown[s.Tenant] = true;
        Assert.Equal("TPL_MDM_UNAVAILABLE", await ErrorCode(s.Post("/partners", s.PartnerBody(businessPartner, warehouse)), 503));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Partners));
        _factory.MdmDown.TryRemove(s.Tenant, out _);

        // linked: Active, the code copied, the responsible user's name from the caller's token
        var partner = await Expect(s.Post("/partners", s.PartnerBody(businessPartner, warehouse)), 201);
        Assert.Equal("Active", partner.GetProperty("status").GetString());
        Assert.Equal("BP-3PL-KUZEY", partner.GetProperty("partnerCode").GetString());
        Assert.Equal(businessPartner.ToString("D"), partner.GetProperty("businessPartnerId").GetString());
        Assert.Equal("Deniz Entegrasyon", partner.GetProperty("responsibleUserName").GetString());
        Assert.Equal("Deniz Entegrasyon", partner.GetProperty("createdByName").GetString());
        Assert.Equal(1, partner.GetProperty("version").GetInt32());

        // the stored link holds the id and the code — no name, address, contact or tax number of the business partner
        var stored = s.StoredPartner(Id(partner, "partnerId"));
        Assert.DoesNotContain("Kuzey Lojistik", stored.ToJson(), StringComparison.Ordinal);
        Assert.DoesNotContain("ops@example.test", stored.ToJson(), StringComparison.Ordinal);
        Assert.Equal(
            ["BusinessPartnerId", "ContractNote", "CreatedAt", "CreatedBy", "CreatedByName", "DeletedAt", "IsDeleted", "LegalEntityId", "PartnerCode",
                "ResponsibleUserId", "ResponsibleUserName", "Status", "StatusChangedAt", "StatusChangedBy", "StatusReason", "TenantId", "Thresholds", "UpdatedAt",
                "Version", "WarehouseIds", "_id"],
            stored.Names.Order(StringComparer.Ordinal));

        // the display name is read from MDM for the single read only; the list shows the code
        var read = await s.GetPartnerAsync(Id(partner, "partnerId"));
        Assert.Equal("Kuzey Lojistik A.S.", read.GetProperty("displayName").GetString());
        Assert.Equal("Available", read.GetProperty("masterData").GetString());
        var list = await Expect(s.GetAsync("/partners?status=Active&q=kuzey"), 200);
        Assert.Equal(1, list.GetProperty("total").GetInt32());
        Assert.False(list.GetProperty("items")[0].TryGetProperty("displayName", out _));

        // MDM down at read time: the code and the "master data unavailable" badge — the read itself still answers
        _factory.MdmDown[s.Tenant] = true;
        var badge = await s.GetPartnerAsync(Id(partner, "partnerId"));
        Assert.Equal("Unavailable", badge.GetProperty("masterData").GetString());
        Assert.False(badge.TryGetProperty("displayName", out _));
        Assert.Equal("BP-3PL-KUZEY", badge.GetProperty("partnerCode").GetString());
        _factory.MdmDown.TryRemove(s.Tenant, out _);

        // the same business partner is linked once per company
        Assert.Equal("TPL_PARTNER_ALREADY_LINKED", await ErrorCode(s.Post("/partners", s.PartnerBody(businessPartner, s.Warehouse())), 409));
    }

    [Fact]
    public async Task AC2_the_link_form_accepts_no_master_data_member()
    {
        var s = new ThirdPartyScenario(_factory);
        foreach (var member in new[] { "name", "displayName", "address", "contactName", "email", "phone", "taxNumber", "partnerCode", "status", "thresholds" })
        {
            var body = s.PartnerBody(s.BusinessPartner(), s.Warehouse());
            body[member] = "x";
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/partners", body), 400));
        }

        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Partners));
    }

    // ── AC-3 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC3_a_warehouse_must_be_external_integrated_and_belongs_to_one_active_partner()
    {
        var s = new ThirdPartyScenario(_factory);

        // an internal warehouse, an unknown id, another company's warehouse and an inactive warehouse are not linkable
        var internalWarehouse = s.Warehouse(external: false);
        var error = await Expect(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), internalWarehouse)), 422);
        Assert.Equal("TPL_WAREHOUSE_NOT_EXTERNAL", error.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(internalWarehouse.ToString("D"), error.GetProperty("error").GetProperty("details").GetProperty("warehouseId").GetString());
        Assert.Equal("TPL_WAREHOUSE_NOT_EXTERNAL", await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), Guid.NewGuid())), 422));
        Assert.Equal("TPL_WAREHOUSE_NOT_EXTERNAL",
            await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), s.Warehouse(legalEntity: Guid.NewGuid()))), 422));
        Assert.Equal("TPL_WAREHOUSE_NOT_EXTERNAL",
            await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), s.Warehouse(status: LocationStatus.Inactive))), 422));
        // one bad warehouse refuses the whole link
        Assert.Equal("TPL_WAREHOUSE_NOT_EXTERNAL", await ErrorCode(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), s.Warehouse(), internalWarehouse)), 422));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Partners));

        // a warehouse of an ACTIVE partner is taken
        var warehouse = s.Warehouse();
        var first = await s.PartnerAsync(warehouse);
        var taken = await Expect(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), warehouse)), 409);
        Assert.Equal("TPL_WAREHOUSE_TAKEN", taken.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(warehouse.ToString("D"), taken.GetProperty("error").GetProperty("details").GetProperty("warehouseId").GetString());

        // … also when an existing partner tries to add it
        var second = await s.PartnerAsync();
        var secondWarehouse = Guid.Parse(Warehouse0(second).GetProperty("warehouseId").GetString()!);
        Assert.Equal("TPL_WAREHOUSE_TAKEN",
            await ErrorCode(s.Post($"/partners/{Id(second, "partnerId")}/update", s.PartnerEditBody(secondWarehouse, warehouse), ifMatch: ETag(second)), 409));

        // a SUSPENDED partner frees its warehouses …
        var suspended = await s.SuspendAsync(first);
        var third = await Expect(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), warehouse)), 201);
        Assert.Equal("Active", third.GetProperty("status").GetString());
        // … and cannot be activated while another active partner holds one of them
        Assert.Equal("TPL_WAREHOUSE_TAKEN",
            await ErrorCode(s.Post($"/partners/{Id(suspended, "partnerId")}/activate", new() { ["reason"] = Reason }, ifMatch: ETag(suspended)), 409));
        Assert.Equal("Suspended", (await s.GetPartnerAsync(Id(suspended, "partnerId"))).GetProperty("status").GetString());
    }

    /// <summary>Two links of the SAME warehouse that both passed the application check: the unique index lets exactly one commit (pack §4.9).</summary>
    [Fact]
    public async Task AC3_of_two_concurrent_links_of_one_warehouse_exactly_one_succeeds()
    {
        var s = new ThirdPartyScenario(_factory);
        var warehouse = s.Warehouse();
        var arrived = 0;
        var bothRead = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.BeforeTransaction[s.Tenant] = async () =>
        {
            // both requests have finished their reads (no active partner holds the warehouse) before either writes
            if (Interlocked.Increment(ref arrived) >= 2) bothRead.TrySetResult();
            await bothRead.Task.WaitAsync(TimeSpan.FromSeconds(30));
        };

        try
        {
            var calls = new[]
            {
                s.Post("/partners", s.PartnerBody(s.BusinessPartner(), warehouse)), s.Post("/partners", s.PartnerBody(s.BusinessPartner(), warehouse))
            };
            var responses = await Task.WhenAll(calls);
            Assert.Equal([201, 409], responses.Select(r => (int)r.StatusCode).Order());
            var refused = responses.Single(r => (int)r.StatusCode == 409);
            Assert.Contains("TPL_WAREHOUSE_TAKEN", await refused.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        }
        finally
        {
            _factory.BeforeTransaction.TryRemove(s.Tenant, out _);
        }

        Assert.Equal(2, arrived);
        var holders = s.Stored(ThirdPartyLogisticsCollections.Partners).Where(p => p["WarehouseIds"].AsBsonArray.Any(w => w.ToString() == warehouse.ToString("D"))).ToList();
        Assert.Single(holders);
        // the refused link left no idempotency record and no central record
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.CommandRequests));
        Assert.Single(s.CentralRows("CreateThirdPartyPartnerCommand"));
    }

    // ── AC-61 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC61_a_linked_warehouse_has_exactly_one_active_stockable_location()
    {
        var s = new ThirdPartyScenario(_factory);

        // none → 422; two → 422 (the count is in the details); nothing is written
        var none = s.Warehouse(stockLocations: 0);
        var zero = await Expect(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), none)), 422);
        Assert.Equal("TPL_WAREHOUSE_STOCK_LOCATION", zero.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(0, zero.GetProperty("error").GetProperty("details").GetProperty("stockLocationCount").GetInt32());

        var twoLocations = s.Warehouse(stockLocations: 2);
        var two = await Expect(s.Post("/partners", s.PartnerBody(s.BusinessPartner(), twoLocations)), 422);
        Assert.Equal("TPL_WAREHOUSE_STOCK_LOCATION", two.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(2, two.GetProperty("error").GetProperty("details").GetProperty("stockLocationCount").GetInt32());
        Assert.Equal(twoLocations.ToString("D"), two.GetProperty("error").GetProperty("details").GetProperty("warehouseId").GetString());
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Partners));

        // exactly one ACTIVE stockable location (an inactive one and a non-stockable one do not count) → linked, the rule is Valid
        var warehouse = s.Warehouse();
        s.AddStockLocation(warehouse, stockable: true, status: LocationStatus.Inactive);
        s.AddStockLocation(warehouse, stockable: false);
        var partner = await s.PartnerAsync(warehouse);
        Assert.Equal("Valid", Warehouse0(partner).GetProperty("locationRule").GetString());
        Assert.Equal(s.WarehouseCode(warehouse), Warehouse0(partner).GetProperty("warehouseCode").GetString());
        var stockLocation = Warehouse0(partner).GetProperty("stockLocationId").GetString();
        Assert.True(Guid.TryParse(stockLocation, out _));

        // adding a warehouse later obeys the same rule
        Assert.Equal("TPL_WAREHOUSE_STOCK_LOCATION",
            await ErrorCode(s.Post($"/partners/{Id(partner, "partnerId")}/update", s.PartnerEditBody(warehouse, twoLocations), ifMatch: ETag(partner)), 422));

        // a second stockable location opened AFTER linking: the partner's answer says the rule is broken (the "Hatalı" health badge is DL-2)
        s.AddStockLocation(warehouse);
        var broken = await s.GetPartnerAsync(Id(partner, "partnerId"));
        Assert.Equal("MultipleStockLocations", Warehouse0(broken).GetProperty("locationRule").GetString());
        Assert.False(Warehouse0(broken).TryGetProperty("stockLocationId", out _));
        var listed = (await Expect(s.GetAsync("/partners"), 200)).GetProperty("items")[0];
        Assert.Equal("MultipleStockLocations", Warehouse0(listed).GetProperty("locationRule").GetString());
        // the already-linked warehouse is not re-checked by an edit that does not add it
        await Expect(s.Post($"/partners/{Id(partner, "partnerId")}/update", s.PartnerEditBody(warehouse), ifMatch: ETag(partner)), 200);
    }

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC4_a_partner_is_suspended_and_activated_with_a_reason_and_never_deleted()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var id = Id(partner, "partnerId");

        // no reason / a short reason → 400, nothing changes
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/suspend", [], ifMatch: ETag(partner)), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/suspend", new() { ["reason"] = "kisa" }, ifMatch: ETag(partner)), 400));
        // an Active partner cannot be activated
        Assert.Equal("TPL_INVALID_STATE", await ErrorCode(s.Post($"/partners/{id}/activate", new() { ["reason"] = Reason }, ifMatch: ETag(partner)), 409));
        Assert.Equal("Active", (await s.GetPartnerAsync(id)).GetProperty("status").GetString());

        var suspended = await s.SuspendAsync(partner);
        Assert.Equal("Suspended", suspended.GetProperty("status").GetString());
        Assert.Equal(Reason, suspended.GetProperty("statusReason").GetString());
        Assert.Equal(s.User.ToString("D"), suspended.GetProperty("statusChangedBy").GetString());
        Assert.Equal(2, suspended.GetProperty("version").GetInt32());

        // a Suspended partner cannot be suspended again; activation needs a reason too
        var again = await Expect(s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason }, ifMatch: ETag(suspended)), 409);
        Assert.Equal("TPL_INVALID_STATE", again.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal("Suspended", again.GetProperty("error").GetProperty("details").GetProperty("status").GetString());
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/activate", [], ifMatch: ETag(suspended)), 400));

        const string activation = "Sozlesme yenilendi - TPL-2026-180";
        var active = await Expect(s.Post($"/partners/{id}/activate", new() { ["reason"] = activation }, ifMatch: ETag(suspended)), 200);
        Assert.Equal("Active", active.GetProperty("status").GetString());
        Assert.Equal(activation, active.GetProperty("statusReason").GetString());

        // there is no way to delete: PUT / DELETE match no route, and the record is still there
        foreach (var method in new[] { HttpMethod.Delete, HttpMethod.Put })
        {
            using var response = await s.Send(method, $"{Base}/partners/{id}", null, NewKey(), ETag(active));
            Assert.Contains((int)response.StatusCode, new[] { 404, 405 });
        }

        Assert.False(s.StoredPartner(id)["IsDeleted"].AsBoolean);
    }

    // ── AC-5 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC5_another_tenant_and_another_company_of_the_tenant_see_nothing(bool otherTenant)
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var channel = await s.ChannelAsync(partner);
        var mapping = await Expect(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Quarantine", "QUAR")), 201);
        var (partnerId, channelId, mappingId) = (Id(partner, "partnerId"), Id(channel, "channelId"), Id(mapping, "mappingId"));

        // the stranger holds EVERY key — in another tenant (carrying the SAME company id, so only the tenant predicate keeps it out), or in
        // another company of the same tenant (only the company predicate keeps it out)
        var stranger = otherTenant
            ? s.TokenFor(s.User, AllKeys, "Deniz Entegrasyon", tenant: Guid.NewGuid())
            : s.TokenFor(s.User, AllKeys, "Deniz Entegrasyon", legalEntity: Guid.NewGuid());
        var foreignWarehouse = Guid.NewGuid();

        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.GetAsync($"/partners/{partnerId}", stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.GetAsync($"/channels/{channelId}", stranger), 404));
        Assert.Equal("TPL_NOT_FOUND",
            await ErrorCode(s.Post($"/partners/{partnerId}/update", s.PartnerEditBody(foreignWarehouse), ifMatch: ETag(partner), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/partners/{partnerId}/suspend", new() { ["reason"] = Reason }, ifMatch: ETag(partner), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/partners/{partnerId}/activate", new() { ["reason"] = Reason }, ifMatch: ETag(partner), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/partners/{partnerId}/thresholds", Thresholds(), ifMatch: ETag(partner), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/channels", s.ChannelBody(partner), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/channels/{channelId}/update", s.ChannelEditBody(channel), ifMatch: ETag(channel), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/channels/{channelId}/close", new() { ["reason"] = Reason }, ifMatch: ETag(channel), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/channels/{channelId}/open", new() { ["reason"] = Reason }, ifMatch: ETag(channel), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Blocked", "BLK"), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/mappings/{mappingId}/update", new() { ["partnerValue"] = "X" }, ifMatch: ETag(mapping), token: stranger), 404));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/mappings/{mappingId}/deactivate", [], ifMatch: ETag(mapping), token: stranger), 404));

        // the lists of the stranger are empty — also when it names the owner's partner
        foreach (var path in new[] { "/partners", "/channels", "/mappings", $"/channels?partnerId={partnerId}", $"/mappings?partnerId={partnerId}" })
            Assert.Equal(0, (await Expect(s.GetAsync(path, stranger), 200)).GetProperty("total").GetInt32());

        // nothing changed for the owner
        Assert.Equal(1, (await s.GetPartnerAsync(partnerId)).GetProperty("version").GetInt32());
        Assert.Equal("Open", (await Expect(s.GetAsync($"/channels/{channelId}"), 200)).GetProperty("status").GetString());
        Assert.Equal(1, (await Expect(s.GetAsync($"/mappings?partnerId={partnerId}"), 200)).GetProperty("total").GetInt32());
    }

    // ── AC-6 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC6_a_tenant_or_company_in_a_body_or_a_query_is_400()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var id = Id(partner, "partnerId");

        foreach (var member in new[] { "tenantId", "legalEntityId", "TenantId", "tenant_id", "legal_entity_id" })
        {
            var create = s.PartnerBody(s.BusinessPartner(), s.Warehouse());
            create[member] = s.Tenant.ToString("D");
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/partners", create), 400));

            var edit = s.PartnerEditBody(Guid.NewGuid());
            edit[member] = s.LegalEntity.ToString("D");
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/update", edit, ifMatch: ETag(partner)), 400));

            Assert.Equal("VALIDATION_FAILED",
                await ErrorCode(s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason, [member] = s.Tenant.ToString("D") }, ifMatch: ETag(partner)), 400));

            // nested objects too
            var api = s.ApiSettings();
            api[member] = s.Tenant.ToString("D");
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/channels", s.ChannelBody(partner, api: api)), 400));

            var mapping = s.MappingBody(partner, "StockStatus", "Damaged", "DMG");
            mapping[member] = s.Tenant.ToString("D");
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", mapping), 400));
        }

        // in a query string
        foreach (var query in new[] { $"tenantId={s.Tenant:D}", $"legalEntityId={s.LegalEntity:D}" })
        {
            foreach (var path in new[] { "/partners", $"/partners/{id}", "/channels", "/mappings" })
            {
                using var response = await s.GetAsync($"{path}?{query}");
                Assert.Equal(400, (int)response.StatusCode);
            }
        }

        // nothing was written by any of them
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Partners));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Channels));
        Assert.Empty(s.Stored(ThirdPartyLogisticsCollections.Mappings));
        Assert.Equal("Active", (await s.GetPartnerAsync(id)).GetProperty("status").GetString());
    }

    // ── AC-7 (run time) ──────────────────────────────────────────────────────────────────────────────────

    public static TheoryData<string, string, string> Endpoints() => new()
    {
        { "GET", "/partners", PartnersRead },
        { "GET", "/partners/{id}", PartnersRead },
        { "POST", "/partners", PartnersCreate },
        { "POST", "/partners/{id}/update", PartnersUpdate },
        { "POST", "/partners/{id}/suspend", PartnersDeactivate },
        { "POST", "/partners/{id}/activate", PartnersActivate },
        { "POST", "/partners/{id}/thresholds", SettingsConfigure },
        { "GET", "/channels", ChannelsRead },
        { "GET", "/channels/{id}", ChannelsRead },
        { "POST", "/channels", ChannelsConfigure },
        { "POST", "/channels/{id}/update", ChannelsConfigure },
        { "POST", "/channels/{id}/close", ChannelsConfigure },
        { "POST", "/channels/{id}/open", ChannelsConfigure },
        { "GET", "/mappings", MappingsRead },
        { "POST", "/mappings", MappingsUpdate },
        { "POST", "/mappings/{id}/update", MappingsUpdate },
        { "POST", "/mappings/{id}/deactivate", MappingsUpdate }
    };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task AC7_every_endpoint_is_403_without_its_own_key_and_401_without_a_token(string method, string path, string key)
    {
        var s = new ThirdPartyScenario(_factory);
        var url = Base + path.Replace("{id}", Guid.NewGuid().ToString("D"));
        var body = method == "POST" ? new Dictionary<string, object?> { ["idempotencyKey"] = "tpl-key-12345678" } : null;

        // every MOD-0179 key EXCEPT the endpoint's own → 403 (before any shape or existence answer)
        var withoutOwn = s.TokenFor(Guid.NewGuid(), AllKeys.Where(k => k != key).ToArray());
        using (var forbidden = await s.Send(new HttpMethod(method), url, body, "tpl-key-12345678", "W/\"1\"", withoutOwn))
            Assert.Equal(403, (int)forbidden.StatusCode);

        // MOD-0178's keys do not open a MOD-0179 endpoint
        var warehouseKeys = s.TokenFor(Guid.NewGuid(), ["warehouse.tasks.read", "warehouse.tasks.create", "warehouse.outbound.read", "warehouse.outbound.release"]);
        using (var forbidden = await s.Send(new HttpMethod(method), url, body, "tpl-key-12345678", "W/\"1\"", warehouseKeys))
            Assert.Equal(403, (int)forbidden.StatusCode);

        using var anonymous = await s.Send(new HttpMethod(method), url, body, "tpl-key-12345678", "W/\"1\"", token: string.Empty);
        Assert.Equal(401, (int)anonymous.StatusCode);

        // with ONLY its own key the endpoint is reached (whatever it then answers, it is not an authorization refusal)
        using var reached = await s.Send(new HttpMethod(method), url, body, "tpl-key-12345678", "W/\"1\"", s.TokenFor(Guid.NewGuid(), [key]));
        Assert.DoesNotContain((int)reached.StatusCode, new[] { 401, 403 });
    }

    // ── AC-8 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC8_the_key_answers_before_existence_if_match_state_and_uniqueness()
    {
        var s = new ThirdPartyScenario(_factory);
        var businessPartner = s.BusinessPartner();
        var warehouse = s.Warehouse();
        var body = s.PartnerBody(businessPartner, warehouse);

        // create + its replay: the FIRST answer (201, the same record) — not 409 "already linked", and nothing new is written
        var key = NewKey();
        var created = await Expect(s.Post("/partners", body, key), 201);
        var replayed = await Expect(s.Post("/partners", body, key), 201);
        Assert.Equal(Id(created, "partnerId"), Id(replayed, "partnerId"));
        Assert.Equal(created.GetProperty("createdAt").GetString(), replayed.GetProperty("createdAt").GetString());
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Partners));
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.CommandRequests));
        // the same request under a NEW key is a new request: uniqueness answers
        Assert.Equal("TPL_PARTNER_ALREADY_LINKED", await ErrorCode(s.Post("/partners", body), 409));

        // the same key with another body → 400; the key in the header must equal the body's
        var other = s.PartnerBody(businessPartner, warehouse);
        other["contractNote"] = "baska govde";
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.Post("/partners", other, key), 400));
        Assert.Equal("VALIDATION_FAILED",
            await ErrorCode(s.Send(HttpMethod.Post, $"{Base}/partners", new Dictionary<string, object?>(body) { ["idempotencyKey"] = "tpl-body-key-1" }, "tpl-header-key-1", null), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Send(HttpMethod.Post, $"{Base}/partners", body, null, null), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/partners", body, "short"), 400));

        // If-Match: missing → 400; stale → 409; unreadable → 409
        var id = Id(created, "partnerId");
        var edit = s.PartnerEditBody(warehouse);
        edit["contractNote"] = "Yillik sozlesme 2027";
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/update", edit), 400));
        Assert.Equal("TPL_CONFLICT", await ErrorCode(s.Post($"/partners/{id}/update", edit, ifMatch: "W/\"7\""), 409));
        Assert.Equal("TPL_CONFLICT", await ErrorCode(s.Post($"/partners/{id}/update", edit, ifMatch: "bozuk"), 409));
        Assert.Equal(1, (await s.GetPartnerAsync(id)).GetProperty("version").GetInt32());

        // a successful edit and its replay with the NOW STALE If-Match: the first answer, not a 409
        var editKey = NewKey();
        var edited = await Expect(s.Post($"/partners/{id}/update", edit, editKey, ETag(created)), 200);
        Assert.Equal(2, edited.GetProperty("version").GetInt32());
        Assert.Equal("Yillik sozlesme 2027", edited.GetProperty("contractNote").GetString());
        var editedAgain = await Expect(s.Post($"/partners/{id}/update", edit, editKey, ETag(created)), 200);
        Assert.Equal(2, editedAgain.GetProperty("version").GetInt32());
        Assert.Equal(2, (await s.GetPartnerAsync(id)).GetProperty("version").GetInt32());

        // a suspension and its replay: the first answer, although the state no longer allows the transition
        var suspendKey = NewKey();
        var suspended = await Expect(s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason }, suspendKey, ETag(edited)), 200);
        var suspendedAgain = await Expect(s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason }, suspendKey, ETag(edited)), 200);
        Assert.Equal(suspended.GetProperty("version").GetInt32(), suspendedAgain.GetProperty("version").GetInt32());
        // … the key belongs to the caller: another user's same key is a new request (409: the state)
        var colleague = s.TokenFor(Guid.NewGuid(), AllKeys, "Baska Kullanici");
        Assert.Equal("TPL_INVALID_STATE",
            await ErrorCode(s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason }, suspendKey, ETag(suspended), colleague), 409));

        // a refused command leaves no key: the same key works once the request is acceptable
        var retryKey = NewKey();
        Assert.Equal("TPL_CONFLICT", await ErrorCode(s.Post($"/partners/{id}/activate", new() { ["reason"] = Reason }, retryKey, "W/\"1\""), 409));
        await Expect(s.Post($"/partners/{id}/activate", new() { ["reason"] = Reason }, retryKey, ETag(suspended)), 200);

        // the ETag header carries the version
        using var read = await s.GetAsync($"/partners/{id}");
        Assert.Equal("W/\"4\"", read.Headers.ETag!.ToString());
    }

    // ── AC-19 ────────────────────────────────────────────────────────────────────────────────────────────

    private static Dictionary<string, object?> Thresholds(int shipment = 180, int receipt = 300, int report = 30, string? localTime = "06:30", decimal errorRate = 2.5m)
    {
        var body = new Dictionary<string, object?>
        {
            ["shipmentConfirmMaxMinutes"] = shipment, ["receiptConfirmMaxMinutes"] = receipt, ["stockReportMaxAgeHours"] = report, ["errorRateTargetPercent"] = errorRate
        };
        if (localTime is not null) body["stockReportExpectedLocalTime"] = localTime;
        return body;
    }

    [Fact]
    public async Task AC19_thresholds_start_at_the_defaults_have_ranges_and_need_settings_configure()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var id = Id(partner, "partnerId");

        // the Q-6 defaults
        var defaults = partner.GetProperty("thresholds");
        Assert.Equal(120, defaults.GetProperty("shipmentConfirmMaxMinutes").GetInt32());
        Assert.Equal(240, defaults.GetProperty("receiptConfirmMaxMinutes").GetInt32());
        Assert.Equal(26, defaults.GetProperty("stockReportMaxAgeHours").GetInt32());
        Assert.Equal(1.0m, defaults.GetProperty("errorRateTargetPercent").GetDecimal());
        Assert.False(defaults.TryGetProperty("stockReportExpectedLocalTime", out _));

        // out of range → 400, nothing changes
        foreach (var bad in new[]
                 {
                     Thresholds(shipment: 4), Thresholds(shipment: 2881), Thresholds(receipt: 4), Thresholds(receipt: 10081), Thresholds(report: 0),
                     Thresholds(report: 169), Thresholds(localTime: "25:00"), Thresholds(errorRate: 100.1m), Thresholds(errorRate: -1m), Thresholds(errorRate: 1.25m)
                 })
        {
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/thresholds", bad, ifMatch: ETag(partner)), 400));
        }

        // a missing member is 400 too (every member is named)
        var missing = Thresholds();
        missing.Remove("stockReportMaxAgeHours");
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/partners/{id}/thresholds", missing, ifMatch: ETag(partner)), 400));
        Assert.Equal(1, (await s.GetPartnerAsync(id)).GetProperty("version").GetInt32());

        // partners.update is NOT enough: thresholds need settings.configure
        var editor = s.TokenFor(Guid.NewGuid(), [PartnersRead, PartnersUpdate, SettingsRead]);
        using (var forbidden = await s.Post($"/partners/{id}/thresholds", Thresholds(), ifMatch: ETag(partner), token: editor))
            Assert.Equal(403, (int)forbidden.StatusCode);

        // inside the ranges (the bounds included) → written, version raised
        var configurer = s.TokenFor(Guid.NewGuid(), [SettingsConfigure], "Ayar Sorumlusu");
        var changed = await Expect(s.Post($"/partners/{id}/thresholds", Thresholds(), ifMatch: ETag(partner), token: configurer), 200);
        var thresholds = changed.GetProperty("thresholds");
        Assert.Equal(180, thresholds.GetProperty("shipmentConfirmMaxMinutes").GetInt32());
        Assert.Equal(300, thresholds.GetProperty("receiptConfirmMaxMinutes").GetInt32());
        Assert.Equal(30, thresholds.GetProperty("stockReportMaxAgeHours").GetInt32());
        Assert.Equal("06:30", thresholds.GetProperty("stockReportExpectedLocalTime").GetString());
        Assert.Equal(2.5m, thresholds.GetProperty("errorRateTargetPercent").GetDecimal());
        Assert.Equal(2, changed.GetProperty("version").GetInt32());

        var bounds = await Expect(s.Post($"/partners/{id}/thresholds", Thresholds(5, 10080, 168, null, 0m), ifMatch: ETag(changed)), 200);
        Assert.False(bounds.GetProperty("thresholds").TryGetProperty("stockReportExpectedLocalTime", out _));
        Assert.Equal(3, (await s.GetPartnerAsync(id)).GetProperty("version").GetInt32());
    }

    // ── AC-20 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>Every DL-1 write command: a success that wrote files ONE central record, its replay none, a refusal none (pack §8.12, §21).</summary>
    [Fact]
    public async Task AC20_each_of_the_12_commands_files_one_central_record_a_replay_none_and_a_refusal_none()
    {
        var s = new ThirdPartyScenario(_factory);
        var expected = new Dictionary<string, int>();

        async Task<JsonElement> Once(string command, int status, Func<string, Task<HttpResponseMessage>> call)
        {
            var key = NewKey();
            var before = s.CentralRows(command).Count;
            var answer = await Expect(call(key), status);
            Assert.True(s.CentralRows(command).Count == before + 1, $"{command}: a successful write must file exactly one central record");
            await Expect(call(key), status); // the replay answers the same status …
            Assert.True(s.CentralRows(command).Count == before + 1, $"{command}: a replay must file no central record"); // … and files nothing
            expected[command] = before + 1;
            return answer;
        }

        async Task Refused(string command, int status, Func<Task<HttpResponseMessage>> call)
        {
            var before = s.CentralRows().Count;
            await Expect(call(), status);
            Assert.True(s.CentralRows().Count == before, $"{command}: a refused command must file no central record");
        }

        var warehouse = s.Warehouse();
        var partnerBody = s.PartnerBody(s.BusinessPartner(), warehouse);
        await Refused("CreateThirdPartyPartnerCommand", 404, () => s.Post("/partners", s.PartnerBody(Guid.NewGuid(), warehouse)));
        var partner = await Once("CreateThirdPartyPartnerCommand", 201, key => s.Post("/partners", partnerBody, key));
        var id = Id(partner, "partnerId");

        await Refused("UpdateThirdPartyPartnerCommand", 409, () => s.Post($"/partners/{id}/update", s.PartnerEditBody(warehouse), ifMatch: "W/\"9\""));
        var edited = await Once("UpdateThirdPartyPartnerCommand", 200, key => s.Post($"/partners/{id}/update", s.PartnerEditBody(warehouse), key, ETag(partner)));
        var tuned = await Once("UpdateThirdPartyThresholdsCommand", 200, key => s.Post($"/partners/{id}/thresholds", Thresholds(), key, ETag(edited)));
        await Refused("ActivateThirdPartyPartnerCommand", 409, () => s.Post($"/partners/{id}/activate", new() { ["reason"] = Reason }, ifMatch: ETag(tuned)));
        var suspended = await Once("SuspendThirdPartyPartnerCommand", 200, key => s.Post($"/partners/{id}/suspend", new() { ["reason"] = Reason }, key, ETag(tuned)));
        await Refused("SuspendThirdPartyPartnerCommand", 400, () => s.Post($"/partners/{id}/suspend", [], ifMatch: ETag(suspended)));
        var active = await Once("ActivateThirdPartyPartnerCommand", 200, key => s.Post($"/partners/{id}/activate", new() { ["reason"] = Reason }, key, ETag(suspended)));

        var channelBody = s.ChannelBody(active, "Ana API kanali");
        await Refused("CreateThirdPartyChannelCommand", 422, () => s.Post("/channels", s.ChannelBody(active, type: "Edi")));
        var channel = await Once("CreateThirdPartyChannelCommand", 201, key => s.Post("/channels", channelBody, key));
        var channelId = Id(channel, "channelId");
        var channelEdit = s.ChannelEditBody(channel, "Ana API kanali v2");
        var channelEdited = await Once("UpdateThirdPartyChannelCommand", 200, key => s.Post($"/channels/{channelId}/update", channelEdit, key, ETag(channel)));
        await Refused("OpenThirdPartyChannelCommand", 409, () => s.Post($"/channels/{channelId}/open", new() { ["reason"] = Reason }, ifMatch: ETag(channelEdited)));
        var closed = await Once("CloseThirdPartyChannelCommand", 200, key => s.Post($"/channels/{channelId}/close", new() { ["reason"] = Reason }, key, ETag(channelEdited)));
        await Once("OpenThirdPartyChannelCommand", 200, key => s.Post($"/channels/{channelId}/open", new() { ["reason"] = Reason }, key, ETag(closed)));

        var mappingBody = s.MappingBody(active, "StockStatus", "Quarantine", "QUAR");
        await Refused("CreateThirdPartyMappingCommand", 422, () => s.Post("/mappings", s.MappingBody(active, "StockStatus", "Yok", "X")));
        var mapping = await Once("CreateThirdPartyMappingCommand", 201, key => s.Post("/mappings", mappingBody, key));
        var mappingId = Id(mapping, "mappingId");
        var mappingEdited = await Once("UpdateThirdPartyMappingCommand", 200, key => s.Post($"/mappings/{mappingId}/update", new() { ["partnerValue"] = "Q2" }, key, ETag(mapping)));
        var inactive = await Once("DeactivateThirdPartyMappingCommand", 200, key => s.Post($"/mappings/{mappingId}/deactivate", [], key, ETag(mappingEdited)));
        await Refused("DeactivateThirdPartyMappingCommand", 409, () => s.Post($"/mappings/{mappingId}/deactivate", [], ifMatch: ETag(inactive)));

        // all twelve — one record each, every record under the module's code, none with a reason, a note or a URL in it
        Assert.Equal(12, expected.Count);
        Assert.All(expected, pair => Assert.Equal(1, pair.Value));
        var rows = s.CentralRows();
        Assert.Equal(12, rows.Count);
        Assert.All(rows, row => Assert.Equal("THIRD-PARTY-LOGISTICS", row["SourceModule"].AsString));
        Assert.All(rows, row => Assert.DoesNotContain(Reason, row.ToJson(), StringComparison.Ordinal));
        Assert.All(rows, row => Assert.DoesNotContain("api.partner.example", row.ToJson(), StringComparison.Ordinal));
        Assert.Equal(["ThirdPartyChannel", "ThirdPartyMapping", "ThirdPartyPartner"], rows.Select(r => r["EntityType"].AsString).Distinct().Order(StringComparer.Ordinal));
        // each success also left ONE idempotency record, in the same transaction
        Assert.Equal(12, s.Stored(ThirdPartyLogisticsCollections.CommandRequests).Count);
    }

    // ── the seven languages ──────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("tr-TR", "Kayıt bulunamadı.")]
    [InlineData("fr", "Enregistrement introuvable.")]
    [InlineData("es-ES", "Registro no encontrado.")]
    [InlineData("zh-CN", "未找到记录。")]
    [InlineData("ar", "السجل غير موجود.")]
    [InlineData("ru", "Запись не найдена.")]
    [InlineData("en", "Record not found.")]
    [InlineData("de", "Record not found.")]
    public async Task An_error_message_follows_accept_language_in_the_seven_languages(string language, string message)
    {
        var s = new ThirdPartyScenario(_factory);
        var error = await Expect(s.GetAsync($"/partners/{Guid.NewGuid():D}", language: language), 404);
        Assert.Equal("TPL_NOT_FOUND", error.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal(message, error.GetProperty("error").GetProperty("message").GetString());
    }

    [Fact]
    public async Task Lists_page_filter_and_refuse_malformed_parameters()
    {
        var s = new ThirdPartyScenario(_factory);
        var first = await s.PartnerAsync();
        var second = await s.PartnerAsync();
        await s.SuspendAsync(second);

        Assert.Equal(2, (await Expect(s.GetAsync("/partners"), 200)).GetProperty("total").GetInt32());
        var active = await Expect(s.GetAsync("/partners?status=Active"), 200);
        Assert.Equal(Id(first, "partnerId"), Id(active.GetProperty("items")[0], "partnerId"));
        Assert.Equal(1, active.GetProperty("total").GetInt32());
        Assert.Equal(2, (await Expect(s.GetAsync("/partners?status=Active&status=Suspended"), 200)).GetProperty("total").GetInt32());
        var paged = await Expect(s.GetAsync("/partners?page=2&pageSize=1"), 200);
        Assert.Equal(1, paged.GetProperty("items").GetArrayLength());
        Assert.Equal(2, paged.GetProperty("page").GetInt32());

        foreach (var bad in new[] { "/partners?status=Deleted", "/partners?status=active", "/partners?page=0", "/partners?pageSize=201", "/partners?pageSize=x",
                     "/channels?status=Paused", "/channels?partnerId=xyz", "/mappings?kind=Lot", "/mappings?status=Deleted", "/mappings?partnerId=1" })
        {
            Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.GetAsync(bad), 400));
        }

        // a path id that is not a UUID matches no route
        using var notAnId = await s.GetAsync("/partners/not-a-uuid");
        Assert.Equal(404, (int)notAnId.StatusCode);
    }
}
