using System.Globalization;
using System.Text.Json;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-4 — the three wire additions the owner decided on 2026-11-18 (Beste), measured on the REAL host through HTTP (every answer
/// passes the closed draft schema): K-3 <c>progress.pickTasksDone / pickTasksTotal</c>; K-5 a membership's <c>pickStatus / packStatus /
/// shipStatus</c>, computed at read time and only for an <c>Issued</c> membership; K-6 <c>listWaves?atRisk=true</c> — the risk is computed
/// first, the page is cut after.
/// </summary>
public sealed class WaveDl4WireTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveDl4WireTests(WaveApiFactory factory) => _factory = factory;

    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders)> ReleasedAsync(params decimal[] quantities)
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var orders = new List<Guid>();
        foreach (var quantity in quantities) orders.Add(await s.OutboundAsync(quantity));
        var wave = await s.WaveWithAsync([.. orders]);
        await s.ReleasedAsync(wave);
        return (s, wave, [.. orders]);
    }

    private static async Task<JsonElement> WaveAsync(WaveSeam s, JsonElement wave) => await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}"), 200);

    private static async Task<Dictionary<string, JsonElement>> MembersAsync(WaveSeam s, JsonElement wave)
        => (await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/orders"), 200)).GetProperty("items").EnumerateArray()
            .ToDictionary(o => o.GetProperty("outboundId").GetString()!);

    private static (string? Pick, string? Pack, string? Ship) Statuses(JsonElement member)
        => (Text(member, "pickStatus"), Text(member, "packStatus"), Text(member, "shipStatus"));

    private static string? Text(JsonElement record, string name) => record.TryGetProperty(name, out var value) ? value.GetString() : null;

    /// <summary>The outbound's status written BY HAND — packing / shipping are MOD-0178's and MVP-6's own flows; the read only reads the status.</summary>
    private void SetOutboundStatus(Guid outbound, string status)
        => Assert.Equal(1, _factory.Collection(WarehouseCollections.OutboundShipments).UpdateOne(new BsonDocument("_id", outbound.ToString("D")),
            new BsonDocument("$set", new BsonDocument("Status", status))).ModifiedCount);

    // ── K-3 ────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K3_progress_carries_the_done_and_total_pick_task_counts_of_the_picking_percentage()
    {
        var (s, wave, orders) = await ReleasedAsync(40, 10);                                        // three tasks (the 40 EA order has two picks)

        static (int Percent, int Done, int Total) Picking(JsonElement w)
            => (w.GetProperty("progress").GetProperty("pickPercent").GetInt32(), w.GetProperty("progress").GetProperty("pickTasksDone").GetInt32(),
                w.GetProperty("progress").GetProperty("pickTasksTotal").GetInt32());

        Assert.Equal((0, 0, 3), Picking(await WaveAsync(s, wave)));
        await s.Flow.PickAllAsync(orders[1].ToString("D"));
        Assert.Equal((33, 1, 3), Picking(await WaveAsync(s, wave)));

        var listed = (await Expect(s.W.GetAsync($"/api/warehouse/waves?warehouseId={s.W.Warehouse:D}"), 200)).GetProperty("items").EnumerateArray()
            .Single(w => w.GetProperty("waveId").GetString() == Id(wave));
        Assert.Equal((33, 1, 3), Picking(listed));                                                  // the list's "done / total" column reads the same members

        await s.Flow.PickAllAsync(orders[0].ToString("D"));
        Assert.Equal((100, 3, 3), Picking(await WaveAsync(s, wave)));

        var draft = await WaveAsync(s, await s.W.CreatedAsync());
        Assert.False(draft.TryGetProperty("progress", out _));                                      // a wave that opened no task has no progress at all
    }

    // ── K-5 ────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K5_an_issued_membership_answers_its_pick_pack_and_ship_status_computed_at_read_time()
    {
        var (s, wave, orders) = await ReleasedAsync(40, 10);
        string Key(int i) => orders[i].ToString("D");
        var before = (s.StoredWave(wave), s.Members(wave));

        var members = await MembersAsync(s, wave);
        Assert.All(members.Values, m => Assert.Equal(("NotStarted", "Pending", "Pending"), Statuses(m)));

        // one of the two picks of the first order is confirmed in part; the second order is picked in full
        var first = (await s.Flow.PickTasksAsync(Key(0)))[0];
        await s.Flow.ConfirmedAsync(first, 3);
        await s.Flow.PickAllAsync(Key(1));
        members = await MembersAsync(s, wave);
        Assert.Equal(("InProgress", "Pending", "Pending"), Statuses(members[Key(0)]));
        Assert.Equal("Done", Statuses(members[Key(1)]).Pick);

        // the outbound's status as MOD-0178 / MVP-6 would leave it (written by hand): Packed → ReadyToShip → Shipped
        SetOutboundStatus(orders[1], "Packed");
        Assert.Equal(("Done", "Packed", "Pending"), Statuses((await MembersAsync(s, wave))[Key(1)]));
        SetOutboundStatus(orders[1], "ReadyToShip");
        Assert.Equal(("Done", "Packed", "ReadyToShip"), Statuses((await MembersAsync(s, wave))[Key(1)]));
        SetOutboundStatus(orders[1], "Shipped");
        Assert.Equal(("Done", "Packed", "Shipped"), Statuses((await MembersAsync(s, wave))[Key(1)]));

        // MOD-0178's own status never reaches the wave's wire, and the reads wrote nothing
        Assert.All((await MembersAsync(s, wave)).Values, m => Assert.False(m.TryGetProperty("outboundStatus", out _)));
        Assert.Equal(before.Item1, s.StoredWave(wave));
        Assert.Equal(before.Item2, s.Members(wave));
    }

    [Fact]
    public async Task K5_a_membership_that_is_not_issued_has_none_of_the_three_members()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var planned = await s.OutboundAsync(10);
        var draft = await s.WaveWithAsync(planned);
        Assert.Equal((null, null, null), Statuses(Assert.Single((await MembersAsync(s, draft)).Values)));          // Planned

        var kept = await s.OutboundAsync(10);
        var recalled = await s.OutboundAsync(10);
        var wave = await s.WaveWithAsync(kept, recalled);
        await s.ReleasedAsync(wave);
        await s.Flow.PickAllAsync(kept.ToString("D"));                                                              // started: the recall leaves it
        var answer = await s.SendAsync(new Diten.InventoryService.Application.Features.Waves.Commands.RecallWaveRemainingCommand(Guid.Parse(Id(wave)),
            "Vardiya bitti - kalan siparis sonraki dalgaya.", "k5-" + Guid.NewGuid().ToString("N"), s.StoredWave(wave)["Version"].AsInt32));
        Assert.Equal(200, answer.Status);

        var members = await MembersAsync(s, wave);
        Assert.Equal("Withdrawn", members[recalled.ToString("D")].GetProperty("state").GetString());
        Assert.Equal((null, null, null), Statuses(members[recalled.ToString("D")]));
        Assert.Equal(("Done", "Pending", "Pending"), Statuses(members[kept.ToString("D")]));
    }

    [Fact]
    public void K5_the_order_level_rules()
    {
        Assert.Equal("NotStarted", WaveReconcileRules.OrderPickStatus([("Open", 0), ("Open", 0)]));
        Assert.Equal("NotStarted", WaveReconcileRules.OrderPickStatus([]));
        Assert.Equal("InProgress", WaveReconcileRules.OrderPickStatus([("Open", 1), ("Open", 0)]));                 // a confirmation exists
        Assert.Equal("InProgress", WaveReconcileRules.OrderPickStatus([("InProgress", 0)]));
        Assert.Equal("InProgress", WaveReconcileRules.OrderPickStatus([("Completed", 1), ("Open", 0)]));
        Assert.Equal("Done", WaveReconcileRules.OrderPickStatus([("Completed", 1), ("Cancelled", 0)]));

        foreach (var (status, pack, ship) in new[]
                 {
                     ("Allocated", "Pending", "Pending"), ("Picking", "Pending", "Pending"), ("Picked", "Pending", "Pending"), ("Packed", "Packed", "Pending"),
                     ("ReadyToShip", "Packed", "ReadyToShip"), ("Shipped", "Packed", "Shipped"), ("Cancelled", "Pending", "Pending")
                 })
            Assert.Equal((pack, ship), (WaveReconcileRules.OrderPackStatus(status), WaveReconcileRules.OrderShipStatus(status)));
        Assert.Equal(("Pending", "Pending"), (WaveReconcileRules.OrderPackStatus(null), WaveReconcileRules.OrderShipStatus(null)));
    }
}

/// <summary>K-6 moves the host's wave clock — its own host, so no other class reads the moved time.</summary>
public sealed class WaveDl4AtRiskFilterTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveDl4AtRiskFilterTests(WaveApiFactory factory) => _factory = factory;

    [Fact]
    public async Task K6_atRisk_true_answers_only_the_open_waves_at_risk_now_and_pages_after_the_filter()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var near = await s.WaveWithAsync(await s.OutboundAsync(10), await s.OutboundAsync(10));                    // the default cutoff: two days ahead
        await s.ReleasedAsync(near);
        var far = await s.WaveWithAsync(s.W.Form(cutoffLocal: s.W.Day(6) + "T14:30"), await s.OutboundAsync(10));
        await s.ReleasedAsync(far);
        var draft = await s.WaveWithAsync(await s.OutboundAsync(10));                                               // same cutoff as "near", never released

        var cutoff = DateTimeOffset.Parse(near.GetProperty("cutoffAtUtc").GetString()!, CultureInfo.InvariantCulture);
        s.SetPendingTaskMinutes(1440 * 30);
        _factory.WaveClock.Advance(cutoff - _factory.WaveClock.GetUtcNow() - TimeSpan.FromMinutes(60));            // 60 < 90 minutes, 0 % < 70 %

        var list = $"/api/warehouse/waves?warehouseId={s.W.Warehouse:D}";
        async Task<(string Ids, long Total)> ListAsync(string tail)                                                // the ids joined: a tuple compares a list by reference
        {
            var page = await Expect(s.W.GetAsync(list + tail), 200);
            return (string.Join(",", page.GetProperty("items").EnumerateArray().Select(Id)), page.GetProperty("total").GetInt64());
        }

        Assert.Equal(3, (await ListAsync(string.Empty)).Total);                                                    // without the filter: all three
        Assert.Equal(3, (await ListAsync("&atRisk=false")).Total);

        var risky = await Expect(s.W.GetAsync(list + "&atRisk=true"), 200);
        var only = Assert.Single(risky.GetProperty("items").EnumerateArray());
        Assert.Equal(Id(near), Id(only));
        Assert.True(only.GetProperty("atRisk").GetBoolean());
        Assert.Equal(1, risky.GetProperty("total").GetInt64());                                                    // the total counts the risky waves, not the warehouse's

        // with a status filter: the intersection — and only an open wave can be at risk
        Assert.Equal((Id(near), 1L), await ListAsync("&atRisk=true&status=Released"));
        Assert.Equal((Id(near), 1L), await ListAsync("&atRisk=true&status=Released&status=Draft"));
        Assert.Equal((string.Empty, 0L), await ListAsync("&atRisk=true&status=Picking"));
        Assert.Equal((string.Empty, 0L), await ListAsync("&atRisk=true&status=Draft"));
        Assert.Equal((string.Empty, 0L), await ListAsync("&atRisk=true&q=NOPE"));                                            // the other filters still apply
        Assert.Equal((string.Empty, 1L), await ListAsync("&atRisk=true&page=2&pageSize=1"));                                 // paged AFTER the filter

        // picking brings the wave to 100 %: no longer at risk, the filter is empty — nothing was stored in between
        foreach (var member in s.Members(near)) await s.Flow.PickAllAsync(member["OutboundId"].ToString()!);
        Assert.Equal((string.Empty, 0L), await ListAsync("&atRisk=true"));

        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync(list + "&atRisk=yes"), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync("/api/warehouse/waves?atRisk=true"), 400));   // the warehouse stays required

        // another company or tenant: an empty page
        string[] keys = ["warehouse.waves.read"];
        foreach (var foreign in new[] { TestTokens.Mint(s.Tenant, Guid.NewGuid(), s.W.User, keys), TestTokens.Mint(Guid.NewGuid(), s.W.LegalEntity, s.W.User, keys) })
            Assert.Equal(0, (await Expect(s.W.GetAsync(list + "&atRisk=true", foreign), 200)).GetProperty("total").GetInt64());
        _ = draft;
    }
}
