using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using Diten.InventoryService.Tests.Warehouse;
using Xunit;
using Xunit.Abstractions;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 AC-27 (b), (c), (d) — the budgets of pack §8.7 measured at the ENDPOINT, on the suite's real replica set, with REAL MOD-0178
/// outbounds for (b) and (d). The assertion is the test threshold (3 × the budget, against CI noise); the measured figure is printed and,
/// with <c>WAVE_AC27_OUT</c> set, appended to that file for the slice record. (a) is <see cref="WaveRouteTests"/>.
/// </summary>
[Collection("wave-pending-release")]
public sealed class WavePerformanceTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;
    private readonly ITestOutputHelper _output;

    public WavePerformanceTests(WaveApiFactory factory, ITestOutputHelper output)
    {
        _factory = factory;
        _output = output;
    }

    private void Record(string line)
    {
        _output.WriteLine(line);
        if (Environment.GetEnvironmentVariable("WAVE_AC27_OUT") is { Length: > 0 } path) File.AppendAllText(path, line + "\n");
    }

    /// <summary>A wave-managed warehouse with <paramref name="orders"/> deferred orders of <paramref name="picks"/> planned picks each.</summary>
    private async Task<(WaveSeam S, List<Guid> Orders)> BigAsync(int orders, int picks)
    {
        var s = await WaveSeam.ReadyAsync(_factory, l1: 0, l2: orders * picks + 100);
        var ids = new List<Guid>();
        for (var i = 0; i < orders; i++)
            ids.Add(Guid.Parse(OutboundScenario.Id(await s.O.CreatedAsync(Enumerable.Range(0, picks).Select(_ => s.O.Line(1)).ToArray()))));
        Assert.Equal(picks, s.Plan(ids[0]).Count);
        return (s, ids);
    }

    /// <summary>(b) releasing 200 orders / 2,000 tasks end to end: budget 15 s, threshold 45 s.</summary>
    [Fact]
    public async Task AC27_b_releasing_200_orders_with_2000_tasks_stays_within_the_budget()
    {
        var (s, orders) = await BigAsync(200, 10);
        var wave = await s.WaveWithAsync([.. orders]);

        var watch = Stopwatch.StartNew();
        var answer = await s.ReleaseAsync(wave);
        watch.Stop();

        Assert.Equal(200, answer.Status);
        Assert.Equal((200, 2000), (answer.Body.GetProperty("issuedOrderCount").GetInt32(), answer.Body.GetProperty("issuedTaskCount").GetInt32()));
        Record(string.Create(CultureInfo.InvariantCulture, $"b release 200 orders / 2000 tasks: {watch.Elapsed.TotalSeconds:F1} s (budget 15 s, threshold 45 s)"));
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(45), $"release took {watch.Elapsed.TotalSeconds:F1} s");
    }

    /// <summary>
    /// (d) the switch-off request (C1 + the first round) in its WORST case: all 200 orders of the first round's budget are Planned in a
    /// Draft wave — two transactions per order (membership close + gate write, then MOD-0178's) — and a 201st order is left to the
    /// maintenance round. Budget 15 s, threshold 45 s, measured from the request to its answer.
    /// </summary>
    [Fact]
    public async Task AC27_d_switching_off_with_200_planned_orders_stays_within_the_budget()
    {
        var (s, orders) = await BigAsync(201, 10);
        var wave = await s.WaveWithAsync([.. orders.Take(200)]);
        var current = await s.SettingsAsync();

        var watch = Stopwatch.StartNew();
        var answer = await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(false), ETag(current)), 200);
        watch.Stop();

        var pending = answer.GetProperty("pendingRelease");
        Assert.Equal((200, 0, 1L), (pending.GetProperty("issuedCount").GetInt32(), pending.GetProperty("failed").GetArrayLength(), pending.GetProperty("remainingCount").GetInt64()));
        Assert.Equal(200, s.Members(wave).Count(m => m["State"].AsString == "Removed"));
        Assert.Equal("Deferred", s.IssuanceState(orders[200]));
        Record(string.Create(CultureInfo.InvariantCulture,
            $"d switch-off, 200 Planned orders / 2000 tasks + 1 left: {watch.Elapsed.TotalSeconds:F1} s (budget 15 s, threshold 45 s)"));
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(45), $"switch-off took {watch.Elapsed.TotalSeconds:F1} s");
    }

    /// <summary>(c) the suggestion list in a warehouse with 5,000 eligible outbounds: budget 1 s, threshold 3 s.</summary>
    [Fact]
    public async Task AC27_c_suggestions_over_5000_eligible_outbounds_stay_within_the_budget()
    {
        var s = await WaveScenario.ManagedAsync(_factory);
        var t0 = DateTime.UtcNow.AddDays(-2);
        for (var i = 0; i < 5000; i++) s.SeedOutbound(createdAt: t0.AddSeconds(i));
        var wave = await s.CreatedAsync();
        await Expect(s.GetAsync($"/api/warehouse/waves/{Id(wave)}/suggestions"), 200);        // warm-up

        var watch = Stopwatch.StartNew();
        var suggestions = await Expect(s.GetAsync($"/api/warehouse/waves/{Id(wave)}/suggestions"), 200);
        watch.Stop();

        Assert.Equal(200, suggestions.GetProperty("items").GetArrayLength());
        Record(string.Create(CultureInfo.InvariantCulture, $"c suggestions over 5000 eligible outbounds: {watch.Elapsed.TotalMilliseconds:F0} ms (budget 1 s, threshold 3 s)"));
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3), $"suggestions took {watch.Elapsed.TotalMilliseconds:F0} ms");
    }
}
