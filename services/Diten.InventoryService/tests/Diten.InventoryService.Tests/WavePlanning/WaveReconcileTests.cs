using System.Text.Json;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — the reconcile round on the REAL host (pack §8.3, §8.8, §8.10): the round is the PRODUCTION maintenance method
/// (<c>RunReconcileOnceAsync</c>, narrowed to the scenario's tenant), the tasks are MOD-0178's own, moved through MOD-0178's real APIs
/// (confirm, close short, cancel). Where a case writes a MOD-0178 document by hand it says so (a refusal code that needs another module).
/// </summary>
public sealed class WaveReconcileTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveReconcileTests(WaveApiFactory factory) => _factory = factory;

    /// <summary>A Released wave with one outbound per quantity (a 40 EA order has two picks); bins in the bulk format (a stable route).</summary>
    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders)> ReleasedAsync(params decimal[] quantities)
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        s.SetBinCode(s.O.A02, "A-01-01-01");
        s.SetBinCode(s.O.A01, "A-02-01-01");
        var orders = new List<Guid>();
        foreach (var quantity in quantities) orders.Add(await s.OutboundAsync(quantity));
        var wave = await s.WaveWithAsync([.. orders]);
        await s.ReleasedAsync(wave);
        return (s, wave, [.. orders]);
    }

    private static List<BsonDocument> Exceptions(WaveSeam s, JsonElement wave)
        => s.W.Stored(WaveCollections.Exceptions).Where(e => e["WaveId"].ToString() == Id(wave)).OrderBy(e => e["SubjectKey"].AsString, StringComparer.Ordinal).ToList();

    private static string Status(WaveSeam s, JsonElement wave) => s.StoredWave(wave)["Status"].AsString;

    private static Task<List<JsonElement>> TasksAsync(WaveSeam s, Guid order) => s.Flow.PickTasksAsync(order.ToString("D"));

    private static async Task PickAsync(WaveSeam s, params Guid[] orders)
    {
        foreach (var order in orders) await s.Flow.PickAllAsync(order.ToString("D"));
    }

    /// <summary>Writes a Refused confirmation on a MOD-0178 task BY HAND — the shape MOD-0178 stores; the refusal itself needs MOD-0177 / the ledger.</summary>
    private void Refuse(BsonDocument task, int seq, string code)
        => Assert.Equal(1, _factory.Collection(WarehouseCollections.Tasks).UpdateOne(new BsonDocument("_id", task["_id"]),
            new BsonDocument("$push", new BsonDocument("Confirmations", new BsonDocument
            {
                ["Seq"] = seq, ["Quantity"] = task["PlannedQuantity"], ["ToLocationId"] = task["FromLocationId"], ["Status"] = "Refused", ["PostingKey"] = $"hand-{seq}",
                ["ErrorCode"] = code, ["RefusedOnRetry"] = false
            }))).ModifiedCount);

    // ── AC-30 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC30_the_first_confirmation_makes_the_wave_Picking_and_a_round_with_nothing_to_write_writes_nothing()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        var events = s.EventKinds(wave);
        var version = s.StoredWave(wave)["Version"].AsInt32;

        Assert.Equal(0, await s.ReconcileAsync());                                                  // untouched tasks: nothing to write
        Assert.Equal(("Released", version), (Status(s, wave), s.StoredWave(wave)["Version"].AsInt32));
        Assert.Equal(events, s.EventKinds(wave));
        Assert.Equal((0, 0), s.Central("ReconcileWaveCommand"));
        Assert.Empty(Exceptions(s, wave));

        await PickAsync(s, orders[0]);
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("Picking", Status(s, wave));
        Assert.Equal([.. events, "PickingStarted"], s.EventKinds(wave));
        var started = s.W.Events(Id(wave)).Last();
        Assert.True(started["System"].AsBoolean);
        Assert.True(started["ActorUserId"].IsBsonNull);
        Assert.Equal((1, 0), s.Central("ReconcileWaveCommand"));

        Assert.Equal(0, await s.ReconcileAsync());                                                  // already Picking
        Assert.Equal((1, 0), s.Central("ReconcileWaveCommand"));
        Assert.True(s.StoredWave(wave)["CompletedAt"].IsBsonNull);
    }

    [Fact]
    public async Task AC30_all_tasks_terminal_is_Completed_at_the_last_task_event_not_at_the_round()
    {
        var (s, wave, orders) = await ReleasedAsync(40, 10);                                        // three tasks
        await PickAsync(s, orders);
        var lastEnd = orders.SelectMany(s.TaskEvents).Where(e => e["Kind"].AsString == "Completed").Select(e => e["AtUtc"]).Max()!;
        _factory.WaveClock.Advance(TimeSpan.FromHours(2));                                          // the round runs two hours later

        Assert.Equal(1, await s.ReconcileAsync());

        var stored = s.StoredWave(wave);
        Assert.Equal("Completed", stored["Status"].AsString);
        Assert.Equal(lastEnd, stored["CompletedAt"]);
        Assert.Equal("Completed", s.EventKinds(wave).Last());                                        // Released → Completed in one round
        var data = s.W.Events(Id(wave)).Last()["Data"];
        Assert.Equal(("Released", "Completed", "3", "3"), (data["from"].AsString, data["to"].AsString, data["completedTaskCount"].AsString, data["totalTaskCount"].AsString));
        Assert.All(s.Members(wave), m => Assert.Equal(("Issued", true), (m["State"].AsString, m["Active"].AsBoolean)));
        Assert.Empty(Exceptions(s, wave));

        Assert.Equal(0, await s.ReconcileAsync());                                                  // a terminal wave is not reconciled again
        Assert.Equal((1, 0), s.Central("ReconcileWaveCommand"));
    }

    // ── AC-38 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC38_a_short_close_opens_a_ShortPick_and_the_wave_is_still_Completed()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        await PickAsync(s, orders[0]);
        var task = Assert.Single(await TasksAsync(s, orders[1]));
        task = await s.Flow.ConfirmedAsync(task, 6);                                                // 6 of 10 picked …
        await Expect(s.Flow.CloseShortAsync(task), 200);                                            // … and MOD-0178 closes it short

        Assert.Equal(1, await s.ReconcileAsync());

        Assert.Equal("Completed", Status(s, wave));
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("ShortPick", "Open", orders[1].ToString("D"), PutawayScenario.TaskId(task)),
            (exception["Kind"].AsString, exception["Status"].AsString, exception["OutboundId"].ToString(), exception["TaskId"].ToString()));
        Assert.Equal($"ShortPick:{Id(wave)}:{orders[1]:D}:{PutawayScenario.TaskId(task)}", exception["SubjectKey"].AsString);
        Assert.Equal(wave.GetProperty("number").GetString(), exception["WaveNumber"].AsString);
        Assert.True(exception["Resolution"].IsBsonNull);
        Assert.Equal(["ExceptionRaised", "Completed"], s.EventKinds(wave).TakeLast(2));
        Assert.Equal((1, 0), s.Central("ReconcileWaveCommand"));                                    // one round, one central row
    }

    // ── AC-32 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC32_past_the_cutoff_the_wave_stays_open_with_one_CutoffMissed()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        await PickAsync(s, orders[0]);
        Assert.Equal(1, await s.ReconcileAsync());                                                  // Picking
        var cutoff = DateTimeOffset.Parse(wave.GetProperty("cutoffAtUtc").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        s.SetPendingTaskMinutes(1440 * 30);                                                         // this case is about the cutoff only
        _factory.WaveClock.Advance(cutoff - _factory.WaveClock.GetUtcNow() + TimeSpan.FromMinutes(1));

        Assert.Equal(1, await s.ReconcileAsync());

        Assert.Equal("Picking", Status(s, wave));                                                   // never closed automatically (D-9)
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("CutoffMissed", $"CutoffMissed:{Id(wave)}", "Open"), (exception["Kind"].AsString, exception["SubjectKey"].AsString, exception["Status"].AsString));
        Assert.True(exception["OutboundId"].IsBsonNull);
        Assert.Equal("ExceptionRaised", s.EventKinds(wave).Last());

        Assert.Equal(0, await s.ReconcileAsync());                                                  // the second round opens no second exception
        Assert.Single(Exceptions(s, wave));
    }

    // ── AC-34 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC34_a_task_open_for_31_minutes_opens_TaskWaitingLong_and_it_clears_when_the_task_starts()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        _factory.WaveClock.Advance(TimeSpan.FromMinutes(29));
        Assert.Equal(0, await s.ReconcileAsync());                                                  // 29 minutes: not yet

        _factory.WaveClock.Advance(TimeSpan.FromMinutes(2));
        Assert.Equal(1, await s.ReconcileAsync());                                                  // 31 minutes (limit 30)
        var raised = Exceptions(s, wave);
        Assert.Equal(2, raised.Count);
        Assert.All(raised, e => Assert.Equal(("TaskWaitingLong", "Open"), (e["Kind"].AsString, e["Status"].AsString)));
        Assert.Equal("Released", Status(s, wave));
        Assert.Equal(0, await s.ReconcileAsync());                                                  // still waiting: nothing new

        var task = Assert.Single(await TasksAsync(s, orders[0]));
        await s.Flow.ConfirmedAsync(task, 4);                                                       // the task starts (4 of 10)
        Assert.Equal(1, await s.ReconcileAsync());

        var after = Exceptions(s, wave);
        var cleared = Assert.Single(after, e => e["TaskId"].ToString() == PutawayScenario.TaskId(task));
        Assert.Equal(("Resolved", "SystemCleared", 2), (cleared["Status"].AsString, cleared["Resolution"]["Action"].AsString, cleared["Version"].AsInt32));
        Assert.True(cleared["Resolution"]["By"].IsBsonNull);
        Assert.Equal("Open", Assert.Single(after, e => e["TaskId"].ToString() != PutawayScenario.TaskId(task))["Status"].AsString);
        Assert.Equal(["ExceptionCleared", "PickingStarted"], s.EventKinds(wave).TakeLast(2));
        Assert.Equal("Picking", Status(s, wave));
    }

    [Fact]
    public async Task AC34_with_the_warehouse_at_45_minutes_31_minutes_open_no_exception()
    {
        var (s, wave, _) = await ReleasedAsync(10);
        s.SetPendingTaskMinutes(45);
        _factory.WaveClock.Advance(TimeSpan.FromMinutes(31));

        Assert.Equal(0, await s.ReconcileAsync());
        Assert.Empty(Exceptions(s, wave));

        _factory.WaveClock.Advance(TimeSpan.FromMinutes(14));
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("TaskWaitingLong", Assert.Single(Exceptions(s, wave))["Kind"].AsString);
    }

    // ── AC-35 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_a_recall_refusal_opens_LotUnderRecall_and_leaves_the_order_and_the_task_as_they_are()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        var task = Assert.Single(s.Tasks(orders[0]));
        Refuse(task, 1, "LOT_UNDER_RECALL");
        var taskBefore = Assert.Single(s.Tasks(orders[0]));
        var outboundBefore = s.Stored(orders[0]);
        var calls = s.Calls.Count;

        Assert.Equal(1, await s.ReconcileAsync());

        var exception = Assert.Single(Exceptions(s, wave), e => e["Kind"].AsString == "LotUnderRecall");
        Assert.Equal(($"LotUnderRecall:{Id(wave)}:{orders[0]:D}:{task["_id"]}:1", "Open"), (exception["SubjectKey"].AsString, exception["Status"].AsString));
        Assert.Equal(task["Number"].AsString, exception["TaskNumber"].AsString);
        // no automatic removal (D-10): the membership, the task and the outbound are what they were and MOD-0178's port was not called
        Assert.Equal(("Issued", true), (s.Member(wave, orders[0])["State"].AsString, s.Member(wave, orders[0])["Active"].AsBoolean));
        Assert.Equal(taskBefore, Assert.Single(s.Tasks(orders[0])));
        Assert.Equal(outboundBefore, s.Stored(orders[0]));
        Assert.Equal(calls, s.Calls.Count);
        Assert.Equal("Picking", Status(s, wave));                                                   // a confirmation was recorded: the wave is being picked

        Refuse(Assert.Single(s.Tasks(orders[1])), 1, "INSUFFICIENT_STOCK");
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal(["LotUnderRecall", "StockMissing"], Exceptions(s, wave).Select(e => e["Kind"].AsString).Order(StringComparer.Ordinal));
        Assert.Equal(0, await s.ReconcileAsync());
    }

    // ── AC-37 ──────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_an_outbound_cancelled_in_MOD_0178_becomes_OrderCancelled_with_an_exception_and_the_wave_ends_partial()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        await s.CancelOutboundAsync(orders[1]);                                                     // MOD-0178 cancels the outbound and its pick task

        Assert.Equal(1, await s.ReconcileAsync());

        var member = s.Members(wave).Single(m => m["OutboundId"].ToString() == orders[1].ToString("D"));
        Assert.Equal(("OrderCancelled", false, "Cancelled"), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString));
        Assert.True(member["ClosedBy"].IsBsonNull);
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("OrderCancelledInWave", $"OrderCancelledInWave:{Id(wave)}:{orders[1]:D}", "Open"),
            (exception["Kind"].AsString, exception["SubjectKey"].AsString, exception["Status"].AsString));
        Assert.Equal(["OrderCancelledUpstream", "ExceptionRaised"], s.EventKinds(wave).TakeLast(2));
        Assert.Equal("Released", Status(s, wave));                                                  // the other order is not picked yet

        await PickAsync(s, orders[0]);
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("PartiallyCompleted", Status(s, wave));                                        // Y-2: never Completed with a cancelled member
        Assert.Equal("PartiallyCompleted", s.EventKinds(wave).Last());
        Assert.Single(Exceptions(s, wave));
    }

    // ── the write is a compare-and-set ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_round_that_loses_the_wave_to_another_writer_writes_nothing_and_the_next_round_does()
    {
        var (s, wave, orders) = await ReleasedAsync(10);
        await PickAsync(s, orders);
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);
            // another writer moves the wave's Version between this round's read and its write
            Assert.Equal(1, _factory.Collection(WaveCollections.Waves).UpdateOne(new BsonDocument("_id", Id(wave)),
                new BsonDocument("$inc", new BsonDocument("Version", 1))).ModifiedCount);
            await Task.CompletedTask;
        };

        Assert.Equal(0, await s.ReconcileAsync());
        Assert.Equal("Released", Status(s, wave));
        Assert.Equal((0, 0), s.Central("ReconcileWaveCommand"));

        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("Completed", Status(s, wave));
    }
}
