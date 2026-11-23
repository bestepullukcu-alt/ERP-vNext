using System.Text.Json;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 X-7 / AC-50 (Q-12 = A; WMS-BUNDLE 1.2.0 <c>listPickTasks</c>) — MOD-0178's pick task list filtered by a wave and ordered by the
/// wave's pick route, measured on the REAL host with waves released through the real MOD-0178 issuance: <c>waveId</c> returns only that
/// wave's tasks, <c>orderBy=waveSequence</c> is <c>wave.sequence</c> ascending and needs <c>waveId</c> (CT decision S1: 400 without it),
/// the default order stays <c>-createdAt</c>, and another company or tenant reads nothing.
/// </summary>
public sealed class WavePickTaskFilterTests : IClassFixture<WaveApiFactory>
{
    private const string List = "/api/warehouse/pick-tasks";

    private readonly WaveApiFactory _factory;
    private readonly ITestOutputHelper _output;

    public WavePickTaskFilterTests(WaveApiFactory factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    /// <summary>
    /// Two released waves in one warehouse. Wave 1: an order of 40 (30 of lot L1 in one bin + 10 of lot L2 in the other — two picks) and an
    /// order of 10; wave 2: one order. The bins are renamed so that the route visits the bin of the LATER task first: the route order is not
    /// the number order.
    /// </summary>
    private async Task<(WaveSeam S, JsonElement First, JsonElement Second)> TwoWavesAsync()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var big = await s.OutboundAsync(40);
        var small = await s.OutboundAsync(10);
        var other = await s.OutboundAsync(10);
        var first = await s.WaveWithAsync(big, small);
        await s.ReleasedAsync(first);
        var second = await s.WaveWithAsync(other);
        await s.ReleasedAsync(second);
        return (s, first, second);
    }

    private async Task<List<JsonElement>> ItemsAsync(WaveSeam s, string query, string? token = null)
        => (await Expect(s.W.GetAsync($"{List}?{query}", token ?? s.Flow.Supervisor), 200)).GetProperty("items").EnumerateArray().ToList();

    private static string Number(JsonElement task) => task.GetProperty("number").GetString()!;

    private static int Sequence(JsonElement task) => task.GetProperty("wave").GetProperty("sequence").GetInt32();

    private static List<string> StoredRoute(WaveSeam s, JsonElement wave)
        => s.Factory.Collection("wms_tasks").Find(new BsonDocument { ["TenantId"] = s.Tenant.ToString("D"), ["WaveRef.WaveId"] = Id(wave) }).ToList()
            .OrderBy(t => t["WaveRef"]["Sequence"].AsInt32).Select(t => t["Number"].AsString).ToList();

    /// <summary>S-50: sort by <c>Number</c> instead of <c>WaveRef.Sequence</c> → red (the fixture's route is not the number order).</summary>
    [Fact]
    public async Task AC50_waveId_returns_only_that_waves_tasks_and_waveSequence_is_the_waves_pick_route()
    {
        var (s, first, second) = await TwoWavesAsync();
        var route = StoredRoute(s, first);
        Assert.Equal(3, route.Count);
        Assert.NotEqual(route.OrderBy(n => n, StringComparer.Ordinal).ToList(), route);                    // the fixture: route order ≠ number order

        var inRoute = await ItemsAsync(s, $"waveId={Id(first)}&orderBy=waveSequence&pageSize=200");
        Assert.Equal(route, inRoute.Select(Number));
        Assert.Equal([1, 2, 3], inRoute.Select(Sequence));
        Assert.All(inRoute, t => Assert.Equal(Id(first), t.GetProperty("wave").GetProperty("waveId").GetString()));
        Assert.All(inRoute, t => Assert.Equal(first.GetProperty("number").GetString(), t.GetProperty("wave").GetProperty("waveNumber").GetString()));

        // the other wave's task is its own list
        var others = await ItemsAsync(s, $"waveId={Id(second)}&orderBy=waveSequence");
        Assert.Equal(StoredRoute(s, second), others.Select(Number));
        Assert.Single(others);

        // paging follows the route: total = the wave's tasks, page 2 of size 2 is the third pick
        var page = await Expect(s.W.GetAsync($"{List}?waveId={Id(first)}&orderBy=waveSequence&page=2&pageSize=2", s.Flow.Supervisor), 200);
        Assert.Equal(3, page.GetProperty("total").GetInt64());
        Assert.Equal(route[2], Number(Assert.Single(page.GetProperty("items").EnumerateArray())));

        // waveId works with the list's other filters (an intersection)
        Assert.Empty(await ItemsAsync(s, $"waveId={Id(first)}&status=Completed"));
        Assert.Equal(3, (await ItemsAsync(s, $"waveId={Id(first)}&warehouseId={s.W.Warehouse:D}&status=Open")).Count);
        Assert.Empty(await ItemsAsync(s, $"waveId={Guid.NewGuid():D}&orderBy=waveSequence"));               // an unknown wave: an empty page, not an error
    }

    [Fact]
    public async Task AC50_the_default_order_stays_newest_first_with_and_without_waveId()
    {
        var (s, first, _) = await TwoWavesAsync();

        static List<string> NewestFirst(IEnumerable<JsonElement> tasks)
            => tasks.OrderByDescending(t => t.GetProperty("created").GetProperty("atUtc").GetString(), StringComparer.Ordinal).ThenByDescending(Number, StringComparer.Ordinal).Select(Number).ToList();

        var all = await ItemsAsync(s, "pageSize=200");                                                     // no waveId, no orderBy — MOD-0178's list as before
        Assert.Equal(4, all.Count);
        Assert.Equal(NewestFirst(all), all.Select(Number));
        Assert.Equal(NewestFirst(all), (await ItemsAsync(s, "orderBy=-createdAt&pageSize=200")).Select(Number));
        Assert.Equal(NewestFirst(all).AsEnumerable().Reverse(), (await ItemsAsync(s, "orderBy=createdAt&pageSize=200")).Select(Number));

        var ofWave = await ItemsAsync(s, $"waveId={Id(first)}");                                            // waveId alone filters, the order stays -createdAt
        Assert.Equal(3, ofWave.Count);
        Assert.Equal(NewestFirst(ofWave), ofWave.Select(Number));
    }

    /// <summary>CT decision S1 (DL-2 acceptance): the pick route is an order within ONE wave.</summary>
    [Fact]
    public async Task AC50_waveSequence_without_waveId_and_a_malformed_waveId_are_400()
    {
        var (s, first, _) = await TwoWavesAsync();
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"{List}?orderBy=waveSequence", s.Flow.Supervisor), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"{List}?orderBy=waveSequence&warehouseId={s.W.Warehouse:D}", s.Flow.Supervisor), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"{List}?waveId=not-a-uuid", s.Flow.Supervisor), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"{List}?waveId={Id(first)}&orderBy=-waveSequence", s.Flow.Supervisor), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"{List}?waveId={Id(first)}&orderBy=sequence", s.Flow.Supervisor), 400));
    }

    [Fact]
    public async Task AC50_another_company_or_tenant_reads_no_task_of_the_wave_and_the_key_is_pick_tasks_read()
    {
        var (s, first, _) = await TwoWavesAsync();
        var query = $"{List}?waveId={Id(first)}&orderBy=waveSequence";
        string[] keys = ["warehouse.pick-tasks.read", "warehouse.waves.read"];
        foreach (var foreign in new[] { TestTokens.Mint(s.Tenant, Guid.NewGuid(), s.W.User, keys), TestTokens.Mint(Guid.NewGuid(), s.W.LegalEntity, s.W.User, keys) })
        {
            var page = await Expect(s.W.GetAsync(query, foreign), 200);
            Assert.Equal(0, page.GetProperty("total").GetInt64());
            Assert.Empty(page.GetProperty("items").EnumerateArray());
        }

        Assert.Equal(403, (int)(await s.W.GetAsync(query, s.W.TokenFor(s.W.User, "warehouse.waves.read"))).StatusCode);   // a wave key does not open MOD-0178's list
        Assert.Equal(200, (int)(await s.W.GetAsync(query, s.W.TokenFor(s.W.User, "warehouse.pick-tasks.read"))).StatusCode);
    }

    /// <summary>
    /// K-2 (Beste 2026-11-18): no new index — the plan of the filtered, route-ordered read is MEASURED and written to the test output
    /// (winning plan, keys / documents examined). The assertion is only that the plan answers the wave's tasks.
    /// </summary>
    [Fact]
    public async Task K2_the_query_plan_of_the_wave_filter_is_measured()
    {
        var (s, first, _) = await TwoWavesAsync();
        var filter = new BsonDocument
        {
            ["TenantId"] = s.Tenant.ToString("D"), ["LegalEntityId"] = s.W.LegalEntity.ToString("D"), ["Kind"] = "Pick", ["WaveRef.WaveId"] = Id(first)
        };
        var explain = await s.Factory.Database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            ["explain"] = new BsonDocument { ["find"] = "wms_tasks", ["filter"] = filter, ["sort"] = new BsonDocument { ["WaveRef.Sequence"] = 1, ["Number"] = 1 } },
            ["verbosity"] = "executionStats"
        });
        var stats = explain["executionStats"].AsBsonDocument;
        _output.WriteLine("K-2 explain winningPlan: " + explain["queryPlanner"]["winningPlan"].ToJson());
        _output.WriteLine($"K-2 explain nReturned={stats["nReturned"]} totalKeysExamined={stats["totalKeysExamined"]} totalDocsExamined={stats["totalDocsExamined"]}");
        if (Environment.GetEnvironmentVariable("WAVE_K2_OUT") is { Length: > 0 } file)                     // the report's evidence (never read by a test)
        {
            File.WriteAllLines(file,
            [
                "winningPlan: " + explain["queryPlanner"]["winningPlan"].ToJson(),
                $"nReturned={stats["nReturned"]} totalKeysExamined={stats["totalKeysExamined"]} totalDocsExamined={stats["totalDocsExamined"]}"
            ]);
        }

        Assert.Equal(3, stats["nReturned"].ToInt32());
    }
}
