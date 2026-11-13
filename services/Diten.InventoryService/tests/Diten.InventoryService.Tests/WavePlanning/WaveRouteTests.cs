using System.Diagnostics;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Xunit;
using Xunit.Abstractions;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 route (pack §8.7; AC-24, AC-25, AC-26, AC-27 (a)) — the pure rule <see cref="WaveRouteRules"/>: no host, no store, no
/// LOCATION read (the bins' codes and zone keys are inputs).
/// </summary>
public sealed class WaveRouteTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 13, 9, 0, 0, TimeSpan.Zero);
    private readonly ITestOutputHelper _output;

    public WaveRouteTests(ITestOutputHelper output) => _output = output;

    private static WaveRouteInput Pick(string binCode, string zone = "Z1", Guid? outbound = null, int allocSeq = 1)
        => new(outbound ?? Guid.Parse("00000000-0000-0000-0000-000000000001"), 1, allocSeq, Guid.NewGuid(), binCode, zone);

    /// <summary>Fixture F1 (pack AC-25): one zone, aisles A…D, racks 01…10, one pick per rack — 40 picks.</summary>
    private static List<WaveRouteInput> F1(string zone = "Z1")
        => (from aisle in new[] { "A", "B", "C", "D" } from rack in Enumerable.Range(1, 10) select Pick($"{aisle}-{rack:D2}-01-01", zone)).ToList();

    /// <summary>The proxy distance of ANY order of parsed picks, by the pack's definition (the route's own figure is not trusted here).</summary>
    private static int Distance(IEnumerable<string> binCodes)
    {
        var total = 0;
        (int Aisle, int Rack)? last = null;
        foreach (var code in binCodes)
        {
            var here = (Aisle: code[0] - 'A', Rack: int.Parse(code.Substring(2, 2)));
            if (last is { } before) total += Math.Abs(here.Aisle - before.Aisle) + Math.Abs(here.Rack - before.Rack);
            last = here;
        }

        return total;
    }

    /// <summary>S-25: drop the direction change → (c) and (d) are red (66).</summary>
    [Fact]
    public void AC25_F1_is_walked_aisle_by_aisle_in_a_serpentine_and_is_shorter_than_code_order()
    {
        var route = WaveRouteRules.Compute(F1(), At);
        var codes = route.Plan.Select(p => p.BinCode).ToList();

        // (a) + (b): each aisle one consecutive block, the blocks in the order A, B, C, D
        Assert.Equal(["A", "B", "C", "D"], route.Plan.Select(p => p.Aisle!).Aggregate(new List<string>(), (blocks, a) =>
        {
            if (blocks.Count == 0 || blocks[^1] != a) blocks.Add(a);
            return blocks;
        }));
        // (c) rack direction: A up, B down, C up, D down
        Assert.Equal(Enumerable.Range(1, 10), route.Plan.Where(p => p.Aisle == "A").Select(p => p.Rack!.Value));
        Assert.Equal(Enumerable.Range(1, 10).Reverse(), route.Plan.Where(p => p.Aisle == "B").Select(p => p.Rack!.Value));
        Assert.Equal(Enumerable.Range(1, 10), route.Plan.Where(p => p.Aisle == "C").Select(p => p.Rack!.Value));
        Assert.Equal(Enumerable.Range(1, 10).Reverse(), route.Plan.Where(p => p.Aisle == "D").Select(p => p.Rack!.Value));
        // (d) 39 = 4 × 9 in the aisles + 3 × 1 between them; the code order of the same picks is 66 = 4 × 9 + 3 × (1 + 9)
        Assert.Equal(39, route.Summary.ProxyDistance);
        Assert.Equal(39, Distance(codes));
        Assert.Equal(66, Distance(codes.Order(StringComparer.Ordinal)));
        Assert.Equal(Enumerable.Range(1, 40), route.Plan.Select(p => p.Sequence));
        Assert.Equal((40, 0, "S-SHAPE-v1", At), (route.Summary.TaskCount, route.Summary.FallbackCount, route.Summary.Algorithm, route.Summary.ComputedAtUtc));
    }

    [Fact]
    public void AC25_F2_every_pick_of_zone_A_comes_before_zone_B_and_each_zone_starts_its_own_serpentine()
    {
        var picks = F1("B").Concat(F1("A")).ToList();

        var route = WaveRouteRules.Compute(picks, At);

        Assert.All(route.Plan.Take(40), p => Assert.Equal("A", p.ZoneKey));
        Assert.All(route.Plan.Skip(40), p => Assert.Equal("B", p.ZoneKey));
        Assert.Equal("A-01-01-01", route.Plan[40].BinCode);                                   // zone B starts ascending in its first aisle again
        Assert.Equal(route.Plan.Take(40).Select(p => p.BinCode), route.Plan.Skip(40).Select(p => p.BinCode));
    }

    [Fact]
    public void Letter_aisles_come_before_numbered_aisles_and_numbers_are_ordered_by_value()
    {
        var route = WaveRouteRules.Compute([Pick("10-01-01-01"), Pick("2-01-01-01"), Pick("b-01-01-01"), Pick("A-01-01-01"), Pick("A-01-02-01"), Pick("A-01-01-02")], At);

        Assert.Equal(["A-01-01-01", "A-01-01-02", "A-01-02-01", "b-01-01-01", "2-01-01-01", "10-01-01-01"], route.Plan.Select(p => p.BinCode));
        Assert.Equal(("A", 1, 2, 1), (route.Plan[2].Aisle, route.Plan[2].Rack, route.Plan[2].Level, route.Plan[2].Position));
    }

    /// <summary>S-24: drop the tie-break → the sequence depends on the input order.</summary>
    [Fact]
    public void AC24_the_sequence_is_the_same_for_100_shuffles_and_ties_break_by_outbound_then_allocation()
    {
        var o1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var o2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var shared = Guid.NewGuid();
        var picks = F1().Concat(F1("Z2")).Concat(
        [
            new WaveRouteInput(o2, 1, 1, shared, "A-05-01-01", "Z1"), new WaveRouteInput(o1, 1, 2, shared, "A-05-01-01", "Z1"),
            new WaveRouteInput(o1, 1, 1, shared, "A-05-01-01", "Z1"), Pick("DOCK-1"), Pick("COLD/7"), Pick("DOCK-1", outbound: o2)
        ]).ToList();
        static string Key(WaveRoute r) => string.Join("|", r.Plan.Select(p => $"{p.Sequence}:{p.ZoneKey}:{p.BinCode}:{p.OutboundId:D}:{p.AllocSeq}"));
        var expected = Key(WaveRouteRules.Compute(picks, At));
        var random = new Random(180);

        for (var i = 0; i < 100; i++)
        {
            var shuffled = picks.OrderBy(_ => random.Next()).ToList();
            Assert.Equal(expected, Key(WaveRouteRules.Compute(shuffled, At)));
        }

        var ties = WaveRouteRules.Compute(picks, At).Plan.Where(p => p.BinCode == "A-05-01-01" && p.ZoneKey == "Z1" && p.LocationId == shared)
            .Select(p => (p.OutboundId, p.AllocSeq)).ToList();
        Assert.Equal([(o1, 1), (o1, 2), (o2, 1)], ties);
    }

    /// <summary>S-26: put the fallback picks first → red.</summary>
    [Fact]
    public void AC26_bins_outside_the_code_format_follow_their_zones_parsed_bins_in_code_order()
    {
        var picks = new List<WaveRouteInput>
        {
            Pick("DOCK-1", "Z1"), Pick("B-01-01-01", "Z1"), Pick("COLD/7", "Z1"), Pick("A-02-01-01", "Z1"),
            Pick("A-01-01-01", "SL-9"), Pick("RAMP", "SL-9")                                   // a path without a Zone: grouped by its StorageLocation code
        };

        var route = WaveRouteRules.Compute(picks, At);

        Assert.Equal(["A-01-01-01", "RAMP", "A-02-01-01", "B-01-01-01", "COLD/7", "DOCK-1"], route.Plan.Select(p => p.BinCode));
        Assert.Equal([false, true, false, false, true, true], route.Plan.Select(p => p.RouteFallback));
        Assert.Equal(3, route.Summary.FallbackCount);
        Assert.All(route.Plan.Where(p => p.RouteFallback), p => Assert.Null(p.Aisle));
        // the measure skips the fallback picks: SL-9 A-01 → Z1 A-02 (one zone apart, one rack) → Z1 B-01 (one aisle, one rack)
        Assert.Equal(1000 + 1 + 1 + 1, route.Summary.ProxyDistance);
    }

    [Fact]
    public void An_empty_plan_has_an_empty_route()
    {
        var route = WaveRouteRules.Compute([], At);

        Assert.Empty(route.Plan);
        Assert.Equal((0, 0, 0), (route.Summary.TaskCount, route.Summary.FallbackCount, route.Summary.ProxyDistance));
    }

    /// <summary>AC-27 (a): 2,000 picks sorted in ≤ 200 ms p95 over 20 runs (test threshold 600 ms). S-27: a LOCATION read per comparison → red.</summary>
    [Fact]
    public void AC27_a_two_thousand_picks_are_sorted_within_the_budget()
    {
        var random = new Random(27);
        var picks = Enumerable.Range(0, 2000).Select(i => new WaveRouteInput(Guid.NewGuid(), 1, 1 + i % 5, Guid.NewGuid(),
            $"{(char)('A' + random.Next(26))}-{random.Next(1, 100):D2}-{random.Next(1, 10):D2}-{random.Next(1, 10):D2}", "Z" + random.Next(1, 9))).ToList();
        WaveRouteRules.Compute(picks, At);                                                    // warm-up (JIT, regex)

        var runs = new List<double>();
        for (var i = 0; i < 20; i++)
        {
            var shuffled = picks.OrderBy(_ => random.Next()).ToList();
            var watch = Stopwatch.StartNew();
            var route = WaveRouteRules.Compute(shuffled, At);
            watch.Stop();
            Assert.Equal(2000, route.Plan.Count);
            runs.Add(watch.Elapsed.TotalMilliseconds);
        }

        runs.Sort();
        var p95 = runs[(int)Math.Ceiling(0.95 * runs.Count) - 1];
        _output.WriteLine($"AC-27 (a) route sort, 2000 picks, 20 runs: p95 {p95:F1} ms, max {runs[^1]:F1} ms (budget 200 ms, threshold 600 ms)");
        if (Environment.GetEnvironmentVariable("WAVE_AC27_OUT") is { Length: > 0 } path)
            File.AppendAllText(path, $"a p95={p95:F1}ms max={runs[^1]:F1}ms\n");
        Assert.True(p95 <= 600, $"p95 {p95:F1} ms");
    }
}
