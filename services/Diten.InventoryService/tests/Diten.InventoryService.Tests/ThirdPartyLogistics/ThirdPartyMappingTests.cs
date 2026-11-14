using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static Diten.InventoryService.Tests.ThirdPartyLogistics.ThirdPartyScenario;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 DL-1 — mappings through the REAL host: uniqueness in both directions among the active mappings and "an inactive mapping is not
/// used" (AC-11), our reference's existence (WP B-8), the state machine and idempotency (AC-8).
/// </summary>
public sealed class ThirdPartyMappingTests : IClassFixture<ThirdPartyApiFactory>
{
    private const string Sku = "Product"; // the pack's wire name of the SKU mapping kind (§4.3)
    private readonly ThirdPartyApiFactory _factory;

    public ThirdPartyMappingTests(ThirdPartyApiFactory factory) => _factory = factory;

    /// <summary>The production repository in the scenario's scope — what a later slice asks when it translates a partner value.</summary>
    private async Task<T> InScope<T>(ThirdPartyScenario s, Func<IThirdPartyRepository, Task<T>> ask)
    {
        using var scope = _factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(s.Tenant, s.LegalEntity, s.User);
        return await ask(scope.ServiceProvider.GetRequiredService<IThirdPartyRepository>());
    }

    // ── AC-11 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC11_among_active_mappings_the_partner_value_and_our_reference_are_both_unique()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var partnerId = Guid.Parse(Id(partner, "partnerId"));
        var (skuA, skuB) = (s.Sku("SKU-PARA-500"), s.Sku("SKU-IBU-400"));

        var mapping = await Expect(s.Post("/mappings", s.MappingBody(partner, Sku, skuA.ToString("D"), " P-0001 ")), 201);
        Assert.Equal("Active", mapping.GetProperty("status").GetString());
        Assert.Equal("P-0001", mapping.GetProperty("partnerValue").GetString());
        Assert.Equal(skuA.ToString("D"), mapping.GetProperty("ourRef").GetString());
        Assert.Equal("SKU-PARA-500", mapping.GetProperty("ourDisplay").GetString());

        // direction 1: the same partner value for another SKU → 409
        Assert.Equal("TPL_MAPPING_TAKEN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, Sku, skuB.ToString("D"), "P-0001")), 409));
        // direction 2: the same SKU under another partner value → 409
        Assert.Equal("TPL_MAPPING_TAKEN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, Sku, skuA.ToString("D"), "P-0002")), 409));
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Mappings));

        // another KIND may reuse the value; another PARTNER may reuse both
        await Expect(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Available", "P-0001")), 201);
        var otherPartner = await s.PartnerAsync();
        await Expect(s.Post("/mappings", s.MappingBody(otherPartner, Sku, skuA.ToString("D"), "P-0001")), 201);

        // an edit onto a taken value → 409
        var second = await Expect(s.Post("/mappings", s.MappingBody(partner, Sku, skuB.ToString("D"), "P-0002")), 201);
        Assert.Equal("TPL_MAPPING_TAKEN",
            await ErrorCode(s.Post($"/mappings/{Id(second, "mappingId")}/update", new() { ["partnerValue"] = "P-0001" }, ifMatch: ETag(second)), 409));

        // the ACTIVE mapping is what a translation finds
        var found = await InScope(s, r => r.FindActiveMappingAsync(partnerId, ThirdPartyMappingKind.Product, "P-0001"));
        Assert.Equal(Id(mapping, "mappingId"), found!.Id.ToString("D"));

        // deactivated: it is NOT used any more — a translation finds nothing …
        var inactive = await Expect(s.Post($"/mappings/{Id(mapping, "mappingId")}/deactivate", [], ifMatch: ETag(mapping)), 200);
        Assert.Equal("Inactive", inactive.GetProperty("status").GetString());
        Assert.Null(await InScope(s, r => r.FindActiveMappingAsync(partnerId, ThirdPartyMappingKind.Product, "P-0001")));

        // … and both its value and its reference are free again (the inactive record stays — nothing is deleted)
        var remapped = await Expect(s.Post("/mappings", s.MappingBody(partner, Sku, skuA.ToString("D"), "P-0001")), 201);
        var again = await InScope(s, r => r.FindActiveMappingAsync(partnerId, ThirdPartyMappingKind.Product, "P-0001"));
        Assert.Equal(Id(remapped, "mappingId"), again!.Id.ToString("D"));
        Assert.NotEqual(Id(mapping, "mappingId"), Id(remapped, "mappingId"));

        var all = await Expect(s.GetAsync($"/mappings?partnerId={partnerId:D}&kind={Sku}"), 200);
        Assert.Equal(3, all.GetProperty("total").GetInt32());
        Assert.Equal(1, (await Expect(s.GetAsync($"/mappings?partnerId={partnerId:D}&kind={Sku}&status=Inactive"), 200)).GetProperty("total").GetInt32());
        Assert.Equal(2, (await Expect(s.GetAsync($"/mappings?partnerId={partnerId:D}&kind={Sku}&status=Active"), 200)).GetProperty("total").GetInt32());
        Assert.Equal(1, (await Expect(s.GetAsync($"/mappings?partnerId={partnerId:D}&kind=StockStatus"), 200)).GetProperty("total").GetInt32());
    }

    // ── our reference (WP B-8) ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task B8_our_reference_must_exist_an_SKU_a_warehouse_of_the_partner_or_a_stock_status()
    {
        var s = new ThirdPartyScenario(_factory);
        var warehouse = s.Warehouse();
        var partner = await s.PartnerAsync(warehouse);

        // an SKU PRODUCT-MASTER does not know → 422; a reference that is not a UUID → 400
        Assert.Equal("TPL_MAPPING_REF_UNKNOWN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, Sku, Guid.NewGuid().ToString("D"), "X-1")), 422));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, Sku, "SKU-PARA-500", "X-1")), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "Warehouse", "DEPO-1", "X-1")), 400));

        // PRODUCT-MASTER cannot be read → 503, nothing written
        var sku = s.Sku("SKU-AMOX-250");
        _factory.Products.MarkUnavailable(sku);
        Assert.Equal("TPL_INVENTORY_UNAVAILABLE", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, Sku, sku.ToString("D"), "X-1")), 503));

        // a warehouse: one of the PARTNER's (another warehouse of the company is unknown here)
        Assert.Equal("TPL_MAPPING_REF_UNKNOWN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "Warehouse", s.Warehouse().ToString("D"), "WH-EXT")), 422));
        var mapped = await Expect(s.Post("/mappings", s.MappingBody(partner, "Warehouse", warehouse.ToString("D"), "WH-EXT")), 201);
        Assert.Equal(s.WarehouseCode(warehouse), mapped.GetProperty("ourDisplay").GetString());

        // a stock status: the ledger's own list, exact names
        Assert.Equal("TPL_MAPPING_REF_UNKNOWN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Karantina", "Q")), 422));
        Assert.Equal("TPL_MAPPING_REF_UNKNOWN", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "quarantine", "Q")), 422));
        var status = await Expect(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Quarantine", "Q")), 201);
        Assert.Equal("Quarantine", status.GetProperty("ourDisplay").GetString());

        // shapes: an unknown kind, an empty or too long partner value, an unknown partner
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "Lot", "x", "Q")), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Blocked", "   ")), 400));
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Blocked", new string('v', 65))), 400));
        var unknownPartner = s.MappingBody(partner, "StockStatus", "Blocked", "B");
        unknownPartner["partnerId"] = Guid.NewGuid().ToString("D");
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post("/mappings", unknownPartner), 404));

        Assert.Equal(2, s.Stored(ThirdPartyLogisticsCollections.Mappings).Count);
    }

    // ── state machine + AC-8 ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_mapping_is_edited_and_deactivated_once_and_its_key_answers_first()
    {
        var s = new ThirdPartyScenario(_factory);
        var partner = await s.PartnerAsync();
        var key = NewKey();
        var body = s.MappingBody(partner, "StockStatus", "Damaged", "DMG");
        var mapping = await Expect(s.Post("/mappings", body, key), 201);
        var id = Id(mapping, "mappingId");

        // the create's replay: the first answer, not 409 "taken"; another body under the key → 400
        Assert.Equal(id, Id(await Expect(s.Post("/mappings", body, key), 201), "mappingId"));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.Post("/mappings", s.MappingBody(partner, "StockStatus", "Damaged", "DMG-2"), key), 400));
        Assert.Equal("TPL_MAPPING_TAKEN", await ErrorCode(s.Post("/mappings", body), 409));
        Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Mappings));

        // edit: If-Match missing → 400, stale → 409, then written; its replay with the stale If-Match → the first answer
        Assert.Equal("VALIDATION_FAILED", await ErrorCode(s.Post($"/mappings/{id}/update", new() { ["partnerValue"] = "HASAR" }), 400));
        Assert.Equal("TPL_CONFLICT", await ErrorCode(s.Post($"/mappings/{id}/update", new() { ["partnerValue"] = "HASAR" }, ifMatch: "W/\"5\""), 409));
        var editKey = NewKey();
        var edited = await Expect(s.Post($"/mappings/{id}/update", new() { ["partnerValue"] = "HASAR" }, editKey, ETag(mapping)), 200);
        Assert.Equal("HASAR", edited.GetProperty("partnerValue").GetString());
        Assert.Equal("Damaged", edited.GetProperty("ourRef").GetString());
        Assert.Equal(2, edited.GetProperty("version").GetInt32());
        Assert.Equal(2, (await Expect(s.Post($"/mappings/{id}/update", new() { ["partnerValue"] = "HASAR" }, editKey, ETag(mapping)), 200)).GetProperty("version").GetInt32());

        // deactivate: once; an inactive mapping is final (no edit, no second deactivation) and never deleted
        var offKey = NewKey();
        var inactive = await Expect(s.Post($"/mappings/{id}/deactivate", [], offKey, ETag(edited)), 200);
        Assert.Equal("Inactive", inactive.GetProperty("status").GetString());
        Assert.Equal(3, (await Expect(s.Post($"/mappings/{id}/deactivate", [], offKey, ETag(edited)), 200)).GetProperty("version").GetInt32());
        Assert.Equal("TPL_INVALID_STATE", await ErrorCode(s.Post($"/mappings/{id}/deactivate", [], ifMatch: ETag(inactive)), 409));
        Assert.Equal("TPL_INVALID_STATE", await ErrorCode(s.Post($"/mappings/{id}/update", new() { ["partnerValue"] = "X" }, ifMatch: ETag(inactive)), 409));
        Assert.Equal("TPL_NOT_FOUND", await ErrorCode(s.Post($"/mappings/{Guid.NewGuid():D}/deactivate", [], ifMatch: "W/\"1\""), 404));

        foreach (var method in new[] { HttpMethod.Delete, HttpMethod.Put })
        {
            using var response = await s.Send(method, $"{Base}/mappings/{id}", null, NewKey(), ETag(inactive));
            Assert.Contains((int)response.StatusCode, new[] { 404, 405 });
        }

        var stored = Assert.Single(s.Stored(ThirdPartyLogisticsCollections.Mappings));
        Assert.Equal("Inactive", stored["Status"].AsString);
        Assert.False(stored["IsDeleted"].AsBoolean);
    }
}
