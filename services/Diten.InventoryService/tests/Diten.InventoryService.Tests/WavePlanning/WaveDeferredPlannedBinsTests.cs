using System.Globalization;
using System.Text.Json;
using Diten.InventoryService.Application.Features.Waves.Commands;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// B2 (owner decision 2026-11-14, WP-0180-DL3 addendum CT-B2): MOD-0178's allocation planner counts the planned bins of a DEFERRED
/// outbound as taken. One lot lies in two bins, 10 EA each; every outbound is created through MOD-0178's real API in a wave-managed
/// warehouse, and the persisted plans (<c>PlannedBins</c>) are what is measured: no bin is ever planned beyond what it holds.
/// </summary>
public sealed class WaveDeferredPlannedBinsTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveDeferredPlannedBinsTests(WaveApiFactory factory) => _factory = factory;

    private static decimal Number(BsonValue value)
        => value.IsString ? decimal.Parse(value.AsString, CultureInfo.InvariantCulture) : value.ToDecimal();

    /// <summary>The outbound's persisted plan: bin → planned quantity.</summary>
    private static Dictionary<string, decimal> Planned(WaveSeam s, Guid outbound)
        => s.Stored(outbound)["Lines"].AsBsonArray.SelectMany(l => l["Allocations"].AsBsonArray).SelectMany(a => a["PlannedBins"].AsBsonArray)
            .GroupBy(b => b["LocationId"].ToString()!).ToDictionary(g => g.Key, g => g.Sum(b => Number(b["Quantity"])));

    private static void AssertNoBinOverPlanned(WaveSeam s, decimal perBin, params Guid[] outbounds)
    {
        var total = outbounds.SelectMany(o => Planned(s, o)).GroupBy(p => p.Key).ToDictionary(g => g.Key, g => g.Sum(p => p.Value));
        Assert.All(total, bin => Assert.True(bin.Value <= perBin, $"bin {bin.Key} is planned for {bin.Value} of {perBin}"));
    }

    [Fact]
    public async Task B2_a_deferred_outbounds_planned_bins_are_taken_also_after_a_recall_and_free_again_after_a_cancel()
    {
        var s = await WaveSeam.ReadyAsync(_factory, l1: 0, l2: 0);
        await s.O.ReceiveAsync(10, s.O.A02, s.L1);                                             // one lot, two bins, 10 EA each
        await s.O.ReceiveAsync(10, s.O.A01, s.L1);

        var o1 = await s.OutboundAsync(5);                                                     // Deferred: no task, a persisted plan of 5 in one bin
        Assert.Equal("Deferred", s.IssuanceState(o1));
        var first = Assert.Single(Planned(s, o1));
        Assert.Equal(5m, first.Value);

        var o2 = await s.OutboundAsync(10);                                                    // must take only what O1's plan leaves in that bin
        var second = Planned(s, o2);
        Assert.Equal(10m, second.Values.Sum());
        Assert.Equal(5m, second.GetValueOrDefault(first.Key));                                 // the 5 EA O1 left in its bin …
        Assert.Equal(2, second.Count);                                                         // … and the rest from the other bin
        AssertNoBinOverPlanned(s, 10, o1, o2);

        // the same rule after a recall: O1 is issued by a wave, then withdrawn — Deferred again, its tasks Cancelled
        var wave = await s.WaveWithAsync(o1);
        await s.ReleasedAsync(wave);
        var recalled = await s.SendAsync(new RecallWaveRemainingCommand(Guid.Parse(Id(wave)), "Rota degisti - siparis sonraki dalgaya kaldi.",
            "b2-" + Guid.NewGuid().ToString("N"), s.StoredWave(wave)["Version"].AsInt32));
        Assert.Equal(200, recalled.Status);
        Assert.Equal("Deferred", s.IssuanceState(o1));
        Assert.All(s.Tasks(o1), t => Assert.Equal("Cancelled", t["Status"].AsString));

        var o3 = await s.OutboundAsync(5);                                                     // 5 EA are left in the lot — only in the OTHER bin
        var third = Assert.Single(Planned(s, o3));
        Assert.NotEqual(first.Key, third.Key);
        AssertNoBinOverPlanned(s, 10, o1, o2, o3);

        // a cancelled outbound keeps its Deferred mark but is not Allocated: its plan is free again
        await s.CancelOutboundAsync(o1);
        var o4 = await s.OutboundAsync(5);
        Assert.Equal(first.Key, Assert.Single(Planned(s, o4)).Key);                            // O1's 5 EA in its bin can be planned again
        AssertNoBinOverPlanned(s, 10, o2, o3, o4);
    }
}
