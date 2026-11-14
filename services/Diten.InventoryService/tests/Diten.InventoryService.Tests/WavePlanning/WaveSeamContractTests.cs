using System.Text.Json;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.Warehouse.WarehouseScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 seam members on MOD-0178's records (pack §5.1 X-1, X-2, X-5, X-8), measured on the REAL host through MOD-0178's own API —
/// every answer passes <see cref="WmsContractHandler"/>, i.e. the FROZEN WMS-BUNDLE 1.2.0 with every object closed: a member the contract
/// does not name, a null, or a wrong format fails the call.
/// </summary>
public sealed class WaveSeamContractTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveSeamContractTests(WaveApiFactory factory) => _factory = factory;

    private async Task<(OutboundScenario S, JsonElement Outbound)> OutboundAsync()
    {
        var s = await new OutboundScenario(_factory).ReadyAsync();
        _factory.TrackWaveTenant(s.Tenant);
        var l1 = s.Lot("2027-01-31");
        await s.ReceiveAsync(30, s.A02, l1);
        return (s, await s.CreatedAsync(s.Line(20, orderLineId: "SO-1/1")));
    }

    private void Set(string collection, string id, BsonDocument set)
        => Assert.Equal(1, _factory.Collection(collection).UpdateOne(new BsonDocument("_id", id), new BsonDocument("$set", set)).ModifiedCount);

    /// <summary>AC-18 storage rule: without a wave the two seam members are neither stored nor on the wire.</summary>
    [Fact]
    public async Task X1_X2_an_outbound_of_a_warehouse_without_waves_stores_and_answers_no_seam_member()
    {
        var (s, outbound) = await OutboundAsync();
        var id = OutboundScenario.Id(outbound);

        Assert.False(outbound.TryGetProperty("pickIssuance", out _));
        Assert.All(outbound.GetProperty("pickTasks").EnumerateArray(), t => Assert.False(t.TryGetProperty("wave", out _)));
        Assert.False(s.StoredOutbound(id).Contains("PickIssuance"));
        var task = Assert.Single(s.PickTasks(id));
        Assert.False(task.Contains("WaveRef"));

        var read = await Expect(s.P.W.GetAsync($"/api/warehouse/pick-tasks/{task["_id"]}", s.TokenFor("warehouse.pick-tasks.read")), 200);
        Assert.False(read.TryGetProperty("wave", out _));
    }

    /// <summary>
    /// CT decision 2026-11-13 (S3): the rule lives in MOD-0180's <c>WaveSeamBsonMappings</c>, registered by <c>AddWavePlanning</c> — measured
    /// here on the host (the case above) and, once, WITHOUT it: a class map without the rule stores both members as null, i.e. it adds a
    /// member to every MOD-0178 outbound and task document. Sabotage: drop a SetIgnoreIfNull line → the case above and AC-18's sha are red.
    /// </summary>
    [Fact]
    public void X1_X2_without_the_seam_mapping_a_null_member_would_be_stored()
    {
        _ = _factory.Services;      // the host first: the service registers its serializers and class maps once per process

        static MongoDB.Bson.BsonDocument Stored<T>(T value, bool withRule) where T : class
        {
            var map = new MongoDB.Bson.Serialization.BsonClassMap<T>(m => m.AutoMap());
            if (withRule)
            {
                foreach (var member in map.DeclaredMemberMaps.Where(m => m.MemberName is "PickIssuance" or "WaveRef")) member.SetIgnoreIfNull(true);
            }

            map.Freeze();
            var document = new MongoDB.Bson.BsonDocument();
            using var writer = new MongoDB.Bson.IO.BsonDocumentWriter(document);
            new MongoDB.Bson.Serialization.BsonClassMapSerializer<T>(map).Serialize(MongoDB.Bson.Serialization.BsonSerializationContext.CreateRoot(writer), new MongoDB.Bson.Serialization.BsonSerializationArgs(typeof(T), true, false), value);
            return document;
        }

        var outbound = new Diten.InventoryService.Domain.Warehouse.Entities.OutboundShipment();
        var task = new Diten.InventoryService.Domain.Warehouse.Entities.WarehouseTask();

        Assert.True(Stored(outbound, withRule: false)["PickIssuance"].IsBsonNull);            // no AddWavePlanning: a null member IS written
        Assert.True(Stored(task, withRule: false)["WaveRef"].IsBsonNull);
        Assert.False(Stored(outbound, withRule: true).Contains("PickIssuance"));
        Assert.False(Stored(task, withRule: true).Contains("WaveRef"));
        // … and the host's registered maps carry the rule
        Assert.True(MongoDB.Bson.Serialization.BsonClassMap.LookupClassMap(typeof(Diten.InventoryService.Domain.Warehouse.Entities.OutboundShipment)).GetMemberMap("PickIssuance").IgnoreIfNull);
        Assert.True(MongoDB.Bson.Serialization.BsonClassMap.LookupClassMap(typeof(Diten.InventoryService.Domain.Warehouse.Entities.WarehouseTask)).GetMemberMap("WaveRef").IgnoreIfNull);
    }

    /// <summary>X-8 / CT rule "Deferred: the state only" — the stored wave members of a deferred outbound never reach the wire.</summary>
    [Fact]
    public async Task X8_a_deferred_outbound_answers_pickIssuance_with_the_state_only()
    {
        var (s, outbound) = await OutboundAsync();
        var id = OutboundScenario.Id(outbound);
        Set(WarehouseCollections.OutboundShipments, id, new BsonDocument("PickIssuance", new BsonDocument
        {
            ["State"] = "Deferred", ["WaveId"] = BsonNull.Value, ["WaveNumber"] = BsonNull.Value, ["IssuedAtUtc"] = BsonNull.Value
        }));

        var view = await Expect(s.ViewAsync(id), 200);

        var issuance = view.GetProperty("pickIssuance");
        Assert.Equal("Deferred", issuance.GetProperty("state").GetString());
        Assert.Equal(["state"], issuance.EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task X8_an_outbound_issued_by_a_wave_answers_the_wave_on_pickIssuance_and_on_its_pick_tasks()
    {
        var (s, outbound) = await OutboundAsync();
        var id = OutboundScenario.Id(outbound);
        var wave = Guid.NewGuid();
        Set(WarehouseCollections.OutboundShipments, id, new BsonDocument("PickIssuance", new BsonDocument
        {
            ["State"] = "Issued", ["WaveId"] = wave.ToString("D"), ["WaveNumber"] = "GMG-WAV-000007",
            ["IssuedAtUtc"] = new BsonDateTime(new DateTime(2026, 11, 13, 9, 30, 0, DateTimeKind.Utc))
        }));
        var task = Assert.Single(s.PickTasks(id));
        Set(WarehouseCollections.Tasks, task["_id"].ToString()!, new BsonDocument("WaveRef", new BsonDocument
        {
            ["WaveId"] = wave.ToString("D"), ["WaveNumber"] = "GMG-WAV-000007", ["Sequence"] = 3
        }));

        var view = await Expect(s.ViewAsync(id), 200);
        var issuance = view.GetProperty("pickIssuance");
        Assert.Equal("Issued", issuance.GetProperty("state").GetString());
        Assert.Equal(wave.ToString("D"), issuance.GetProperty("waveId").GetString());
        Assert.Equal("GMG-WAV-000007", issuance.GetProperty("waveNumber").GetString());
        Assert.Equal("2026-11-13T09:30:00.000Z", issuance.GetProperty("issuedAtUtc").GetString());
        var onView = Assert.Single(view.GetProperty("pickTasks").EnumerateArray()).GetProperty("wave");
        Assert.Equal((wave.ToString("D"), "GMG-WAV-000007", 3),
            (onView.GetProperty("waveId").GetString(), onView.GetProperty("waveNumber").GetString(), onView.GetProperty("sequence").GetInt32()));

        var reader = s.TokenFor("warehouse.pick-tasks.read");
        var read = await Expect(s.P.W.GetAsync($"/api/warehouse/pick-tasks/{task["_id"]}", reader), 200);
        Assert.Equal(3, read.GetProperty("wave").GetProperty("sequence").GetInt32());
        var list = await Expect(s.P.W.GetAsync($"/api/warehouse/pick-tasks?warehouseId={s.Warehouse:D}&outboundId={id}", reader), 200);
        Assert.Equal(wave.ToString("D"), Assert.Single(list.GetProperty("items").EnumerateArray()).GetProperty("wave").GetProperty("waveId").GetString());
    }

    /// <summary>Issued after wave management was switched off (pack §8.19): the time, and no wave member.</summary>
    [Fact]
    public async Task X8_an_outbound_issued_without_a_wave_answers_the_time_only()
    {
        var (s, outbound) = await OutboundAsync();
        var id = OutboundScenario.Id(outbound);
        var at = new DateTime(2026, 11, 13, 10, 0, 0, DateTimeKind.Utc);
        Set(WarehouseCollections.OutboundShipments, id, new BsonDocument("PickIssuance", new BsonDocument
        {
            ["State"] = "Issued", ["WaveId"] = BsonNull.Value, ["WaveNumber"] = BsonNull.Value,
            ["IssuedAtUtc"] = new BsonDateTime(at)
        }));

        var issuance = (await Expect(s.ViewAsync(id), 200)).GetProperty("pickIssuance");

        Assert.Equal(["state", "issuedAtUtc"], issuance.EnumerateObject().Select(p => p.Name));
        Assert.Equal("Issued", issuance.GetProperty("state").GetString());
    }
}
