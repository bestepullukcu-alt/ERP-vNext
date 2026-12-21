using System.Net;
using System.Text.Json;
using Diten.MdmService.Domain.Enums;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 (pack AC-8) — the product-master-bundle v1.1 (draft.17) additions answer the contract's own
/// schema, read from the pinned contract fixture (no hand-written expected JSON): GET /identifiers/{gtin}
/// (resolveGtin), SkuRef.identifiers[] on getSku, GET /gs1-company-prefixes (listGs1CompanyPrefixes). The v1.0 gtin
/// keeps its meaning: an LSKU's stays null while its GTIN is in identifiers[] (AK-2, AK-11). GTIN-14s only here.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class ProductMasterIdentifierContractTests(MdmHttpHost host)
{
    private const string Base = "api/product-master";
    private readonly ProductIdentifierHttpWorld _world = new(host, Guid.NewGuid());

    [Fact]
    public async Task Resolution_identifiers_and_prefix_reads_match_the_contract_schema()
    {
        var client = _world.Client();
        var finishedGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var caseGtin = ProductIdentifierHttpWorld.Gtin(14);
        var palletGtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, caseGtin, "Case", "FinishedGood", finishedGood.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, palletGtin, "Pallet", "FinishedGood", finishedGood.Id)).StatusCode);
        var pallet = (await _world.RowAsync(palletGtin))!;
        Assert.Equal(HttpStatusCode.OK, (await _world.RetireAsync(client, pallet.Id, pallet.Version, "pallet changed")).StatusCode);
        var prefix = ProductIdentifierHttpWorld.Prefix(9);
        Assert.Equal(HttpStatusCode.Created, (await _world.AddPrefixAsync(client, prefix)).StatusCode);

        var resolved = await OkAsync(await client.GetAsync($"{Base}/identifiers/{caseGtin}"), "resolveGtin");
        Assert.Equal(("Case", "FinishedGood", "FinishedGood", "Active", "v1.1"),
            (resolved.GetProperty("packagingLevel").GetString(), resolved.GetProperty("targetKind").GetString(),
             resolved.GetProperty("skuLevel").GetString(), resolved.GetProperty("targetLifecycleStatus").GetString(),
             resolved.GetProperty("contractVersion").GetString()));
        Assert.Equal(finishedGood.Id, resolved.GetProperty("targetId").GetGuid());

        var sku = await OkAsync(await client.GetAsync($"{Base}/skus/{finishedGood.Id:D}?level=FinishedGood"), "getSku");
        var identifiers = sku.GetProperty("identifiers").EnumerateArray().ToList();
        Assert.Equal(2, identifiers.Count);
        Assert.Contains(identifiers, x => x.GetProperty("gtin").GetString() == caseGtin && x.GetProperty("status").GetString() == "Active");
        Assert.Contains(identifiers, x => x.GetProperty("gtin").GetString() == palletGtin && x.GetProperty("status").GetString() == "Retired");

        var prefixes = await OkAsync(await client.GetAsync($"{Base}/gs1-company-prefixes"), "listGs1CompanyPrefixes");
        Assert.Equal(prefix, Assert.Single(prefixes.GetProperty("items").EnumerateArray()).GetProperty("prefix").GetString());

        // A record without identifiers: the field is not written at all (neither [] nor null) — §16.
        var bare = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var bareSku = await OkAsync(await client.GetAsync($"{Base}/skus/{bare.Id:D}?level=FinishedGood"), "getSku");
        Assert.False(bareSku.TryGetProperty("identifiers", out _));

        // The refusals are the contract's Error shape with their declared codes.
        await ErrorAsync(await client.GetAsync($"{Base}/identifiers/{ProductIdentifierHttpWorld.Gtin(14)}"), 404, "UNKNOWN_GTIN");
        await ErrorAsync(await client.GetAsync($"{Base}/identifiers/4006381333932"), 400, "GTIN_INVALID");
    }

    [Fact]
    public async Task Lsku_gtin_stays_null_while_its_gtin_is_in_identifiers()
    {
        var client = _world.Client();
        var lsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, gtin, "Lsku", "Lsku", lsku.Id)).StatusCode);

        var sku = await OkAsync(await client.GetAsync($"{Base}/skus/{lsku.Id:D}?level=Lsku"), "getSku");

        Assert.Equal(JsonValueKind.Null, sku.GetProperty("gtin").ValueKind);
        var identifier = Assert.Single(sku.GetProperty("identifiers").EnumerateArray());
        Assert.Equal((gtin, "Lsku", "Active", "External"),
            (identifier.GetProperty("gtin").GetString(), identifier.GetProperty("packagingLevel").GetString(),
             identifier.GetProperty("status").GetString(), identifier.GetProperty("origin").GetString()));

        // An item's gtin stays null too, its GTIN in identifiers[].
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var itemGtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, itemGtin, "Item", "Item", item.Id)).StatusCode);
        var itemSku = await OkAsync(await client.GetAsync($"{Base}/skus/{item.Id:D}?level=Item"), "getSku");
        Assert.Equal(JsonValueKind.Null, itemSku.GetProperty("gtin").ValueKind);
        Assert.Equal(itemGtin, Assert.Single(itemSku.GetProperty("identifiers").EnumerateArray()).GetProperty("gtin").GetString());
    }

    // Strict, as ProductMasterS4HttpTests.OkAsync: the operation's 200 schema from the contract file, every property declared.
    private static async Task<JsonElement> OkAsync(HttpResponseMessage response, string operationId)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{operationId}: {(int)response.StatusCode} {text}");
        using var document = JsonDocument.Parse(text);
        var failures = ProductMasterContractSchema.V11.ValidateResponse(operationId, 200, document.RootElement)
            .Concat(ProductMasterContractSchema.StatusFailures(document.RootElement)).ToList();
        Assert.True(failures.Count == 0, $"{operationId} answer is not the contract's: {string.Join("; ", failures)}\n{text}");
        return document.RootElement.Clone();
    }

    private static async Task ErrorAsync(HttpResponseMessage response, int status, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True((int)response.StatusCode == status, $"{(int)response.StatusCode}: {text}");
        using var document = JsonDocument.Parse(text);
        Assert.Empty(ProductMasterContractSchema.V11.ValidateResponse("resolveGtin", status, document.RootElement));
        Assert.Equal(code, document.RootElement.GetProperty("error").GetProperty("code").GetString());
    }
}
