using System.Text.Json;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Persistence.Barcode;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// MOD-0182 DL-3 — the setting's <c>scanRequiredWarehouseIds</c> (pack §4.4; SCAN-BUNDLE draft §3.9 DL-3 paragraph; WP W-1) through the REAL
/// <c>POST /barcode/settings/update</c>: optional (not sent keeps the stored list), sent writes the whole list (distinct, sorted), every id the
/// company's ACTIVE warehouse — otherwise 422 <c>UNKNOWN_LOCATION</c> (<c>details.locationId</c>) and nothing is written.
/// </summary>
public sealed class BarcodeScanRequiredSettingsTests : IClassFixture<BarcodeApiFactory>
{
    private const string Path = "/api/warehouse/barcode/settings/update";
    private readonly BarcodeApiFactory _factory;

    public BarcodeScanRequiredSettingsTests(BarcodeApiFactory factory) => _factory = factory;

    private static Dictionary<string, object?> Body(IEnumerable<Guid>? scanRequired)
    {
        var body = BarcodeDeviceTests.BarcodeSettingsBody();
        if (scanRequired is not null) body["scanRequiredWarehouseIds"] = scanRequired.Select(id => id.ToString("D")).ToArray();
        return body;
    }

    private static string[] Ids(JsonElement settings)
        => settings.GetProperty("scanRequiredWarehouseIds").EnumerateArray().Select(e => e.GetString()!).ToArray();

    [Fact]
    public async Task W1_the_list_is_optional_written_whole_sorted_and_distinct_and_kept_when_not_sent()
    {
        var s = new BarcodeScenario(_factory);

        // the default answer carries the member, empty
        var defaults = await BarcodeScenario.Expect(s.GetAsync("/api/warehouse/barcode/settings"), 200);
        Assert.Empty(Ids(defaults));

        var first = await BarcodeScenario.Expect(s.Post(Path, Body([s.Warehouse2, s.Warehouse, s.Warehouse]), ifMatch: "W/\"0\""), 200);
        var expected = new[] { s.Warehouse, s.Warehouse2 }.Select(id => id.ToString("D")).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, Ids(first));
        Assert.Equal(expected, Ids(await BarcodeScenario.Expect(s.GetAsync("/api/warehouse/barcode/settings"), 200)));

        // not sent → the stored list stays (an older client keeps working)
        var second = await BarcodeScenario.Expect(s.Post(Path, Body(null), ifMatch: BarcodeScenario.ETag(first)), 200);
        Assert.Equal(expected, Ids(second));

        // sent empty → cleared
        var third = await BarcodeScenario.Expect(s.Post(Path, Body([]), ifMatch: BarcodeScenario.ETag(second)), 200);
        Assert.Empty(Ids(third));
        Assert.Equal(3, third.GetProperty("version").GetInt32());
    }

    /// <summary>S-W1: the warehouse check removed from the handler → every refusal below is 200, red.</summary>
    [Fact]
    public async Task W1_an_id_that_is_not_the_companys_active_warehouse_is_422_UNKNOWN_LOCATION_and_nothing_is_written()
    {
        var s = new BarcodeScenario(_factory);
        var other = new BarcodeScenario(_factory);
        var inactive = s.P.W.Node(LocationType.Warehouse, s.P.Inventory.SiteNode, LocationStatus.Inactive);
        var bin = s.P.A01;

        foreach (var wrong in new[] { Guid.NewGuid(), other.Warehouse, inactive.Id, bin })
        {
            var error = await BarcodeScenario.Expect(s.Post(Path, Body([s.Warehouse, wrong]), ifMatch: "W/\"0\""), 422);
            Assert.Equal("UNKNOWN_LOCATION", error.GetProperty("error").GetProperty("code").GetString());
            Assert.Equal(wrong.ToString("D"), error.GetProperty("error").GetProperty("details").GetProperty("locationId").GetString());
        }

        Assert.Empty(s.Stored(BarcodeCollections.Settings));
    }

    [Fact]
    public async Task W1_more_than_200_ids_or_a_value_that_is_not_a_uuid_is_400()
    {
        var s = new BarcodeScenario(_factory);
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Path, Body(Enumerable.Range(0, 201).Select(_ => Guid.NewGuid())), ifMatch: "W/\"0\""), 400));
        var notUuid = BarcodeDeviceTests.BarcodeSettingsBody();
        notUuid["scanRequiredWarehouseIds"] = new[] { "WH-01" };
        Assert.Equal("INVALID_REQUEST", await BarcodeScenario.ErrorCode(s.Post(Path, notUuid, ifMatch: "W/\"0\""), 400));
        Assert.Empty(s.Stored(BarcodeCollections.Settings));
    }
}
