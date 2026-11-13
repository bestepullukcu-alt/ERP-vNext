using Diten.InventoryService.Domain.WavePlanning.Entities;

namespace Diten.InventoryService.Domain.WavePlanning.Rules;

/// <summary>One planned pick as the route sees it: the member order's allocation + bin, the bin's code and its zone key (LOCATION, read once).</summary>
public sealed record WaveRouteInput(Guid OutboundId, int LineSeq, int AllocSeq, Guid LocationId, string BinCode, string ZoneKey);

public sealed record WaveRoute(IReadOnlyList<WavePickPlanItem> Plan, WaveRouteSummary Summary);

/// <summary>
/// The wave's pick route (pack §8.7, D-2, Y-3) — <c>S-SHAPE-v1</c>: a deterministic serpentine walk, not an optimum. Pure: no read, no clock
/// but the one handed in; the same picks and the same LOCATION data give the same sequence whatever the input order (AC-24).
/// <list type="number">
/// <item>zones in ordinal order of their key;</item>
/// <item>inside a zone the aisles ascending (letters before numbers); in the k-th aisle walked (from 0) the racks ascend when k is even
/// and descend when it is odd;</item>
/// <item>inside a rack: level, then position, ascending;</item>
/// <item>ties: bin code (ordinal), outbound id (ordinal "D"), allocation;</item>
/// <item>a bin whose code is not in the bulk format comes after the zone's parsed bins, in code order, marked <c>RouteFallback</c>.</item>
/// </list>
/// The proxy distance (pack §8.7 "Ölçü") is the sum of Manhattan steps between consecutive PARSED picks on
/// (zone index × 1000 + aisle rank, rack); fallback picks are not measured.
/// </summary>
public static class WaveRouteRules
{
    public const string Algorithm = "S-SHAPE-v1";

    private const int ZoneStride = 1000;

    public static WaveRoute Compute(IEnumerable<WaveRouteInput> picks, DateTimeOffset computedAtUtc)
    {
        var plan = new List<WavePickPlanItem>();
        var distance = 0;
        (int X, int Rack)? last = null;
        var zoneIndex = 0;
        foreach (var zone in picks.GroupBy(p => p.ZoneKey, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
        {
            var parsed = new List<(WaveRouteInput Pick, WaveBinAddress Address)>();
            var fallback = new List<WaveRouteInput>();
            foreach (var pick in zone)
            {
                if (WaveLocationRules.Parse(pick.BinCode) is { } address) parsed.Add((pick, address));
                else fallback.Add(pick);
            }

            var walked = 0;
            foreach (var aisle in parsed.GroupBy(p => p.Address.AisleRank).OrderBy(g => g.Key))
            {
                var ascending = walked % 2 == 0;
                var inAisle = aisle
                    .OrderBy(p => ascending ? p.Address.Rack : -p.Address.Rack)
                    .ThenBy(p => p.Address.Level)
                    .ThenBy(p => p.Address.Position)
                    .ThenBy(p => p.Pick.BinCode, StringComparer.Ordinal)
                    .ThenBy(p => p.Pick.OutboundId.ToString("D"), StringComparer.Ordinal)
                    .ThenBy(p => p.Pick.AllocSeq);
                foreach (var (pick, address) in inAisle)
                {
                    var here = (X: zoneIndex * ZoneStride + address.AisleRank, address.Rack);
                    if (last is { } before) distance += Math.Abs(here.X - before.X) + Math.Abs(here.Rack - before.Rack);
                    last = here;
                    plan.Add(Item(pick, address));
                }

                walked++;
            }

            plan.AddRange(fallback.OrderBy(p => p.BinCode, StringComparer.Ordinal).ThenBy(p => p.OutboundId.ToString("D"), StringComparer.Ordinal)
                .ThenBy(p => p.AllocSeq).Select(p => Item(p, null)));
            zoneIndex++;
        }

        for (var i = 0; i < plan.Count; i++) plan[i].Sequence = i + 1;
        return new WaveRoute(plan, new WaveRouteSummary
        {
            TaskCount = plan.Count, FallbackCount = plan.Count(p => p.RouteFallback), ProxyDistance = distance, ComputedAtUtc = computedAtUtc, Algorithm = Algorithm
        });
    }

    private static WavePickPlanItem Item(WaveRouteInput pick, WaveBinAddress? address) => new()
    {
        OutboundId = pick.OutboundId, LineSeq = pick.LineSeq, AllocSeq = pick.AllocSeq, LocationId = pick.LocationId, BinCode = pick.BinCode, ZoneKey = pick.ZoneKey,
        Aisle = address?.Aisle, Rack = address?.Rack, Level = address?.Level, Position = address?.Position, RouteFallback = address is null
    };
}
