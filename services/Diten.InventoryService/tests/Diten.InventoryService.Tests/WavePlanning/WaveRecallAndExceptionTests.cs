using System.Text.Json;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Application.Features.Waves.Queries;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — the recall, the exception actions and the read-time progress / risk / dashboard on the REAL host (pack §8.8–§8.11), the
/// commands and queries sent through the mediator as their caller (the endpoints, their permissions and the draft contract are measured in
/// WaveDl3ApiTests). MOD-0178's port, tasks and outbounds are the real ones; a document written by hand is named where it happens.
/// </summary>
public sealed class WaveRecallAndExceptionTests : IClassFixture<WaveApiFactory>
{
    private const string Why = "Carrier pickup moved; the rest goes with the next wave.";

    private readonly WaveApiFactory _factory;

    public WaveRecallAndExceptionTests(WaveApiFactory factory) => _factory = factory;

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

    private static string NewKey() => "dl3-" + Guid.NewGuid().ToString("N");

    private static int Version(WaveSeam s, JsonElement wave) => s.StoredWave(wave)["Version"].AsInt32;

    private static string Status(WaveSeam s, JsonElement wave) => s.StoredWave(wave)["Status"].AsString;

    private static List<BsonDocument> Exceptions(WaveSeam s, JsonElement wave)
        => s.W.Stored(WaveCollections.Exceptions).Where(e => e["WaveId"].ToString() == Id(wave)).OrderBy(e => e["SubjectKey"].AsString, StringComparer.Ordinal).ToList();

    private static BsonDocument Member(WaveSeam s, JsonElement wave, Guid order) => s.Members(wave).Single(m => m["OutboundId"].ToString() == order.ToString("D"));

    private static Task<(int Status, JsonElement Body)> RecallAsync(WaveSeam s, JsonElement wave, string? reason = Why, string? key = null, int? version = null)
        => s.SendAsync(new RecallWaveRemainingCommand(Guid.Parse(Id(wave)), reason, key ?? NewKey(), version ?? Version(s, wave)));

    private static Task<(int Status, JsonElement Body)> ResolveAsync(WaveSeam s, BsonDocument exception, string action, Guid? target = null, string? reason = Why,
        string? key = null, int? version = null)
        => s.SendAsync(new ResolveWaveExceptionCommand(Guid.Parse(exception["_id"].ToString()!), action, target?.ToString("D"), reason, key ?? NewKey(),
            version ?? exception["Version"].AsInt32));

    private static List<string> Ids(JsonElement rows) => rows.EnumerateArray().Select(r => r.GetProperty("outboundId").GetString()!).ToList();

    /// <summary>A Refused confirmation written on a MOD-0178 task BY HAND (the shape MOD-0178 stores; the refusal needs MOD-0177 / the ledger).</summary>
    private void Refuse(BsonDocument task, string code)
        => Assert.Equal(1, _factory.Collection(WarehouseCollections.Tasks).UpdateOne(new BsonDocument("_id", task["_id"]),
            new BsonDocument("$push", new BsonDocument("Confirmations", new BsonDocument
            {
                ["Seq"] = 1, ["Quantity"] = task["PlannedQuantity"], ["ToLocationId"] = task["FromLocationId"], ["Status"] = "Refused", ["PostingKey"] = "hand-1",
                ["ErrorCode"] = code, ["RefusedOnRetry"] = false
            }))).ModifiedCount);

    /// <summary>A Released wave whose first order has an Open exception of the refusal's kind (detected by the production round).</summary>
    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders, BsonDocument Exception)> WithRefusalAsync(string code = "INSUFFICIENT_STOCK")
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        Refuse(Assert.Single(s.Tasks(orders[0])), code);
        Assert.Equal(1, await s.ReconcileAsync());
        return (s, wave, orders, Assert.Single(Exceptions(s, wave)));
    }

    // ── AC-31: recall ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC31_a_recall_withdraws_the_orders_that_did_not_start_and_keeps_the_started_one()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10, 10);
        await s.Flow.ConfirmedAsync(Assert.Single(await s.Flow.PickTasksAsync(orders[2].ToString("D"))), 4);       // the third order started (4 of 10)
        Refuse(Assert.Single(s.Tasks(orders[1])), "INSUFFICIENT_STOCK");                                            // a refusal is NOT a start (S-31b)

        Assert.Equal((400, "WAVE_REASON_REQUIRED"), await CodeAsync(RecallAsync(s, wave, reason: "too short")));
        Assert.Equal((400, "WAVE_REASON_REQUIRED"), await CodeAsync(RecallAsync(s, wave, reason: null)));
        Assert.Equal((409, "WAVE_CONFLICT"), await CodeAsync(RecallAsync(s, wave, version: Version(s, wave) + 7)));
        Assert.All(orders, o => Assert.Equal("Issued", Member(s, wave, o)["State"].AsString));                     // the refusals wrote nothing

        var key = NewKey();
        var answer = await RecallAsync(s, wave, key: key);

        Assert.Equal(200, answer.Status);
        Assert.Equal(new[] { orders[0].ToString("D"), orders[1].ToString("D") }.Order(StringComparer.Ordinal),
            Ids(answer.Body.GetProperty("withdrawn")).Order(StringComparer.Ordinal));
        Assert.Equal([orders[2].ToString("D")], Ids(answer.Body.GetProperty("started")));
        Assert.Empty(answer.Body.GetProperty("failed").EnumerateArray());
        foreach (var order in orders[..2])
        {
            var member = Member(s, wave, order);
            Assert.Equal(("Withdrawn", false, Why, s.O.User.ToString("D")), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString, member["ClosedBy"].ToString()));
            Assert.All(s.Tasks(order), t => Assert.Equal("Cancelled", t["Status"].AsString));                      // MOD-0178 closed them …
            Assert.Contains(s.TaskEvents(order), e => e["Kind"].AsString == "Cancelled" && e["Data"]["waveRecalled"].AsString == "true");
            Assert.Equal("Deferred", s.IssuanceState(order));                                                       // … and the outbound waits again
        }

        Assert.Equal(("Issued", true), (Member(s, wave, orders[2])["State"].AsString, Member(s, wave, orders[2])["Active"].AsBoolean));   // never split (D-8)
        Assert.Equal("InProgress", Assert.Single(s.Tasks(orders[2]))["Status"].AsString);
        var stored = s.StoredWave(wave);
        Assert.Equal("Released", stored["Status"].AsString);                                                        // the recall does not change the status
        var recall = Assert.Single(stored["Recalls"].AsBsonArray);
        Assert.Equal((Why, 2, 1), (recall["Reason"].AsString, recall["WithdrawnOutboundIds"].AsBsonArray.Count, recall["StartedOutboundIds"].AsBsonArray.Count));
        var row = s.W.Events(Id(wave)).Last();
        Assert.Equal(("RemainingRecalled", Why, key), (row["Kind"].AsString, row["Data"]["reason"].AsString, row["IdempotencyKey"].AsString));
        Assert.Equal((1, 0), s.Central("RecallWaveRemainingCommand"));
        Assert.Equal(3, s.Calls.Count(c => c.Kind == "Withdraw"));                                                 // one port call per Issued order

        // the same key again is a replay: the same rows, no second timeline row and no second central record
        var events = s.EventKinds(wave).Count;
        var replay = await RecallAsync(s, wave, key: key, version: 1);
        Assert.Equal(200, replay.Status);
        Assert.Equal(2, replay.Body.GetProperty("withdrawn").GetArrayLength());
        Assert.Equal(events, s.EventKinds(wave).Count);
        Assert.Equal((1, 0), s.Central("RecallWaveRemainingCommand"));
        Assert.Equal((400, "IDEMPOTENCY_KEY_REUSED"), await CodeAsync(RecallAsync(s, wave, reason: Why + " (edited)", key: key)));

        // a withdrawn order is eligible again: it enters another Draft wave
        var next = await s.WaveWithAsync(orders[0]);
        Assert.Equal("Planned", Member(s, next, orders[0])["State"].AsString);

        // the started order finishes → the wave ends PartiallyCompleted (D-9)
        await s.Flow.PickAllAsync(orders[2].ToString("D"));
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("PartiallyCompleted", Status(s, wave));
    }

    private static async Task<(int, string)> CodeAsync(Task<(int Status, JsonElement Body)> call)
    {
        var answer = await call;
        return (answer.Status, WaveSeam.Code(answer));
    }

    [Fact]
    public async Task AC31_a_technical_failure_on_one_order_is_a_failed_row_and_the_same_key_runs_the_recall_again()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        _factory.WithdrawFailure[s.Tenant] = id => id == orders[1] ? new TimeoutException("MOD-0178 did not answer (test seam)") : null;
        var key = NewKey();

        var first = await RecallAsync(s, wave, key: key);

        Assert.Equal(200, first.Status);
        Assert.Equal([orders[0].ToString("D")], Ids(first.Body.GetProperty("withdrawn")));
        var failed = Assert.Single(first.Body.GetProperty("failed").EnumerateArray());
        Assert.Equal((orders[1].ToString("D"), "WAVE_INVENTORY_UNAVAILABLE"), (failed.GetProperty("outboundId").GetString(), failed.GetProperty("code").GetString()));
        Assert.Equal(("Withdrawn", "Issued"), (Member(s, wave, orders[0])["State"].AsString, Member(s, wave, orders[1])["State"].AsString));
        Assert.True(s.W.Events(Id(wave)).Last()["IdempotencyKey"].IsBsonNull);                                    // a recall with a failed row keeps no key

        _factory.WithdrawFailure.TryRemove(s.Tenant, out _);
        var second = await RecallAsync(s, wave, key: key);                                                         // the SAME key: the command runs again

        Assert.Equal(200, second.Status);
        Assert.Equal([orders[1].ToString("D")], Ids(second.Body.GetProperty("withdrawn")));
        Assert.Empty(second.Body.GetProperty("failed").EnumerateArray());
        Assert.Equal("Withdrawn", Member(s, wave, orders[1])["State"].AsString);
        Assert.Equal(2, s.StoredWave(wave)["Recalls"].AsBsonArray.Count);
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("PartiallyCompleted", Status(s, wave));                                                       // every order withdrawn: 0 completed orders
        Assert.Equal((409, "WAVE_INVALID_STATE"), await CodeAsync(RecallAsync(s, wave)));                          // a terminal wave accepts no recall
    }

    [Fact]
    public async Task AC31_a_recall_is_refused_on_a_Draft_wave_and_in_another_company()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var draft = await s.WaveWithAsync(await s.OutboundAsync());

        Assert.Equal((409, "WAVE_INVALID_STATE"), await CodeAsync(RecallAsync(s, draft)));
        var foreign = await s.SendAsync(new RecallWaveRemainingCommand(Guid.Parse(Id(draft)), Why, NewKey(), 1), legalEntity: Guid.NewGuid());
        Assert.Equal((404, "WAVE_NOT_FOUND"), (foreign.Status, WaveSeam.Code(foreign)));
        Assert.Equal((0, 0), s.Central("RecallWaveRemainingCommand"));
    }

    /// <summary>
    /// A request that stopped between MOD-0178's withdrawal and the 0180 membership write: the reconcile round closes the membership
    /// (the outbound is no longer issued by this wave) instead of reading its cancelled tasks as "finished".
    /// </summary>
    [Fact]
    public async Task A_membership_whose_outbound_MOD_0178_already_withdrew_is_closed_by_the_round()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        Assert.Equal("Withdrawn", (await s.WithdrawAsync(orders[0], Guid.Parse(Id(wave)))).Outcome.ToString());   // the port only — no 0180 write

        Assert.Equal(1, await s.ReconcileAsync());

        var member = Member(s, wave, orders[0]);
        Assert.Equal(("Withdrawn", false, "WithdrawnInWarehouse"), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString));
        Assert.True(member["ClosedBy"].IsBsonNull);
        Assert.Equal("OrderWithdrawn", s.EventKinds(wave).Last());
        Assert.Equal("Released", Status(s, wave));                                                                  // the other order is still open
    }

    // ── AC-36: exception actions ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC36_RemoveOrder_withdraws_an_order_that_did_not_start_and_resolves_the_exception()
    {
        var (s, wave, orders, exception) = await WithRefusalAsync();
        Assert.Equal("StockMissing", exception["Kind"].AsString);

        Assert.Equal((400, "WAVE_REASON_REQUIRED"), await CodeAsync(ResolveAsync(s, exception, "RemoveOrder", reason: null)));
        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(ResolveAsync(s, exception, "Delete")));
        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(ResolveAsync(s, exception, "SystemCleared")));
        Assert.Equal((409, "WAVE_CONFLICT"), await CodeAsync(ResolveAsync(s, exception, "RemoveOrder", version: 9)));
        Assert.Equal("Issued", Member(s, wave, orders[0])["State"].AsString);

        var key = NewKey();
        var answer = await ResolveAsync(s, exception, "RemoveOrder", key: key);

        Assert.Equal(200, answer.Status);
        var body = answer.Body.GetProperty("exception");
        Assert.Equal(("Resolved", "RemoveOrder", Why, s.O.User.ToString("D"), 2), (body.GetProperty("status").GetString(),
            body.GetProperty("resolution").GetProperty("action").GetString(), body.GetProperty("resolution").GetProperty("reason").GetString(),
            body.GetProperty("resolution").GetProperty("by").GetString(), body.GetProperty("version").GetInt32()));
        Assert.Equal(Id(wave), answer.Body.GetProperty("wave").GetProperty("waveId").GetString());
        Assert.Equal(("Withdrawn", false), (Member(s, wave, orders[0])["State"].AsString, Member(s, wave, orders[0])["Active"].AsBoolean));
        Assert.Equal("Deferred", s.IssuanceState(orders[0]));
        Assert.Equal(["OrderWithdrawn", "ExceptionResolved"], s.EventKinds(wave).TakeLast(2));
        Assert.Equal(key, s.W.Events(Id(wave)).Last()["IdempotencyKey"].AsString);
        Assert.Equal((1, 0), s.Central("ResolveWaveExceptionCommand"));

        Assert.Equal(200, (await ResolveAsync(s, exception, "RemoveOrder", key: key)).Status);                     // replay
        Assert.Equal((1, 0), s.Central("ResolveWaveExceptionCommand"));
        var resolved = Assert.Single(Exceptions(s, wave));
        Assert.Equal((409, "WAVE_INVALID_STATE"), await CodeAsync(ResolveAsync(s, resolved, "Ignore")));           // a closed exception accepts no action
    }

    [Fact]
    public async Task AC36_RemoveOrder_of_a_started_order_is_409_and_changes_nothing()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        await s.Flow.ConfirmedAsync(Assert.Single(await s.Flow.PickTasksAsync(orders[0].ToString("D"))), 3);        // the order has started (3 of 10) …
        Assert.Equal(1, _factory.Collection(WarehouseCollections.Tasks).UpdateOne(new BsonDocument("_id", Assert.Single(s.Tasks(orders[0]))["_id"]),
            new BsonDocument("$push", new BsonDocument("Confirmations", new BsonDocument
            {
                ["Seq"] = 2, ["Quantity"] = "7", ["Status"] = "Refused", ["PostingKey"] = "hand-2", ["ErrorCode"] = "LOT_UNDER_RECALL", ["RefusedOnRetry"] = false
            }))).ModifiedCount);                                                                                    // … and a later confirmation was refused (by hand)
        Assert.Equal(1, await s.ReconcileAsync());
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal("LotUnderRecall", exception["Kind"].AsString);

        Assert.Equal((409, "WAVE_ORDER_STARTED"), await CodeAsync(ResolveAsync(s, exception, "RemoveOrder")));
        Assert.Equal((409, "WAVE_ORDER_STARTED"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave", Guid.Parse(Id(await s.W.CreatedAsync())))));

        Assert.Equal(("Issued", true), (Member(s, wave, orders[0])["State"].AsString, Member(s, wave, orders[0])["Active"].AsBoolean));
        Assert.Equal(("Open", 1), (Assert.Single(Exceptions(s, wave))["Status"].AsString, Assert.Single(Exceptions(s, wave))["Version"].AsInt32));
        Assert.Equal("InProgress", Assert.Single(s.Tasks(orders[0]))["Status"].AsString);
        Assert.Equal((0, 0), s.Central("ResolveWaveExceptionCommand"));
    }

    /// <summary>D-13: without a target the order goes to the Draft wave of the same warehouse whose cutoff is the NEAREST in the future.</summary>
    [Fact]
    public async Task AC36_MoveToNextWave_picks_the_Draft_wave_with_the_nearest_future_cutoff_or_the_given_one()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        Refuse(Assert.Single(s.Tasks(orders[0])), "INSUFFICIENT_STOCK");
        Refuse(Assert.Single(s.Tasks(orders[1])), "INSUFFICIENT_STOCK");
        Assert.Equal(1, await s.ReconcileAsync());
        var exceptions = Exceptions(s, wave);
        var far = await s.W.CreatedAsync(s.W.Form(cutoffLocal: s.W.Day(5) + "T10:00"));                             // created first, cutoff later
        var near = await s.W.CreatedAsync(s.W.Form(cutoffLocal: s.W.Day(3) + "T10:00"));
        var first = exceptions.Single(e => e["OutboundId"].ToString() == orders[0].ToString("D"));
        var second = exceptions.Single(e => e["OutboundId"].ToString() == orders[1].ToString("D"));

        var moved = await ResolveAsync(s, first, "MoveToNextWave");                                                 // no target given

        Assert.Equal(200, moved.Status);
        Assert.Equal(Id(near), moved.Body.GetProperty("targetWave").GetProperty("waveId").GetString());
        Assert.Equal(1, moved.Body.GetProperty("targetWave").GetProperty("orderCount").GetInt32());
        var source = Member(s, wave, orders[0]);
        Assert.Equal(("Withdrawn", false, Id(near)), (source["State"].AsString, source["Active"].AsBoolean, source["MovedToWaveId"].ToString()));
        Assert.Equal(("Planned", true), (Member(s, near, orders[0])["State"].AsString, Member(s, near, orders[0])["Active"].AsBoolean));
        var resolved = Exceptions(s, wave).Single(e => e["_id"] == first["_id"]);
        Assert.Equal(("Resolved", "MoveToNextWave", Id(near)), (resolved["Status"].AsString, resolved["Resolution"]["Action"].AsString, resolved["Resolution"]["TargetWaveId"].ToString()));
        Assert.Equal(["OrderWithdrawn", "OrderMoved", "ExceptionResolved"], s.EventKinds(wave).TakeLast(3));
        var added = s.W.Events(Id(near)).Last();
        Assert.Equal(("OrdersAdded", Id(wave)), (added["Kind"].AsString, added["Data"]["movedFromWaveId"].AsString));
        Assert.Empty(s.Members(far));

        var given = await ResolveAsync(s, second, "MoveToNextWave", Guid.Parse(Id(far)));                           // the user names another Draft wave
        Assert.Equal(200, given.Status);
        Assert.Equal("Planned", Member(s, far, orders[1])["State"].AsString);
        Assert.Equal((2, 0), s.Central("ResolveWaveExceptionCommand"));
    }

    [Fact]
    public async Task AC36_a_move_without_a_valid_target_is_422_and_the_order_is_not_withdrawn()
    {
        var (s, wave, orders, exception) = await WithRefusalAsync();
        var calls = s.Calls.Count;

        Assert.Equal((422, "WAVE_TARGET_INVALID"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave")));              // no Draft wave at all
        Assert.Equal((422, "WAVE_TARGET_INVALID"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave", Guid.NewGuid())));
        Assert.Equal((422, "WAVE_TARGET_INVALID"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave", Guid.Parse(Id(wave)))));   // not a Draft
        var elsewhere = await s.W.CreatedAsync();
        // a Draft wave of ANOTHER warehouse — its warehouse id is written by hand (the scenario owns one warehouse)
        Assert.Equal(1, _factory.Collection(WaveCollections.Waves).UpdateOne(new BsonDocument("_id", Id(elsewhere)),
            new BsonDocument("$set", new BsonDocument("WarehouseId", Guid.NewGuid().ToString("D")))).ModifiedCount);
        Assert.Equal((422, "WAVE_TARGET_INVALID"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave", Guid.Parse(Id(elsewhere)))));
        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(ResolveAsync(s, exception, "RemoveOrder", Guid.NewGuid())));     // a target belongs to a move

        Assert.Equal(calls, s.Calls.Count);                                                                         // MOD-0178's port was never called
        Assert.Equal(("Issued", true), (Member(s, wave, orders[0])["State"].AsString, Member(s, wave, orders[0])["Active"].AsBoolean));
        Assert.Equal("Open", Assert.Single(Exceptions(s, wave))["Status"].AsString);
        Assert.Equal((0, 0), s.Central("ResolveWaveExceptionCommand"));
    }

    [Fact]
    public async Task AC36_Ignore_closes_the_exception_only_and_each_kind_takes_its_own_actions()
    {
        var (s, wave, orders) = await ReleasedAsync(10);
        await s.Flow.ConfirmedAsync(Assert.Single(await s.Flow.PickTasksAsync(orders[0].ToString("D"))), 4);
        var cutoff = DateTimeOffset.Parse(wave.GetProperty("cutoffAtUtc").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        _factory.WaveClock.Advance(cutoff - _factory.WaveClock.GetUtcNow() + TimeSpan.FromMinutes(1));
        Assert.Equal(1, await s.ReconcileAsync());
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal("CutoffMissed", exception["Kind"].AsString);
        var member = Member(s, wave, orders[0]);

        Assert.Equal((409, "WAVE_INVALID_STATE"), await CodeAsync(ResolveAsync(s, exception, "RemoveOrder")));     // not an action of CutoffMissed
        Assert.Equal((409, "WAVE_INVALID_STATE"), await CodeAsync(ResolveAsync(s, exception, "MoveToNextWave")));

        var answer = await ResolveAsync(s, exception, "Ignore");

        Assert.Equal(200, answer.Status);
        Assert.Equal("Ignored", answer.Body.GetProperty("exception").GetProperty("status").GetString());
        Assert.False(answer.Body.TryGetProperty("wave", out _));
        var stored = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("Ignored", "Ignore", Why, 2), (stored["Status"].AsString, stored["Resolution"]["Action"].AsString, stored["Resolution"]["Reason"].AsString, stored["Version"].AsInt32));
        Assert.Equal("Picking", Status(s, wave));                                                                   // the wave and the order are what they were
        Assert.Equal(member, Member(s, wave, orders[0]));
        Assert.Equal("ExceptionIgnored", s.EventKinds(wave).Last());
        Assert.Equal(0, await s.ReconcileAsync());                                                                  // an Ignored key is never opened again
        Assert.Single(Exceptions(s, wave));
    }

    // ── AC-29 / AC-33: read-time progress and risk; the dashboard; the queue ───────────────────────────────

    /// <summary>AC-29: 3 orders, 6 tasks; 4 tasks terminal, one outbound Packed and one Shipped → 67 / 67 / 33 — and the read writes nothing.</summary>
    [Fact]
    public async Task AC29_progress_is_computed_at_read_time_and_the_read_writes_nothing()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var orders = new List<Guid>();
        for (var i = 0; i < 3; i++) orders.Add(Guid.Parse(OutboundScenario.Id(await s.O.CreatedAsync(s.O.Line(5), s.O.Line(5)))));    // two picks each
        var wave = await s.WaveWithAsync([.. orders]);
        Assert.Equal(6, (await s.ReleasedAsync(wave)).GetProperty("issuedTaskCount").GetInt32());
        await s.Flow.PickAllAsync(orders[0].ToString("D"));
        await s.Flow.PackAllAsync(orders[0].ToString("D"));                                                         // Packed through MOD-0178
        await s.Flow.PickAllAsync(orders[1].ToString("D"));
        await s.Flow.PackAllAsync(orders[1].ToString("D"));
        // the second outbound is Shipped — its status is written by hand (shipping is MVP-6's; the read only reads the status)
        Assert.Equal(1, _factory.Collection(WarehouseCollections.OutboundShipments).UpdateOne(new BsonDocument("_id", orders[1].ToString("D")),
            new BsonDocument("$set", new BsonDocument("Status", "Shipped"))).ModifiedCount);
        var before = (s.StoredWave(wave), s.Members(wave), s.W.Events(Id(wave)).Count, s.W.Stored(WaveCollections.Exceptions).Count);

        var read = await s.SendAsync(new GetWaveByIdQuery(Guid.Parse(Id(wave))));

        Assert.Equal(200, read.Status);
        var progress = read.Body.GetProperty("progress");
        Assert.Equal((67, 67, 33, 0), (progress.GetProperty("pickPercent").GetInt32(), progress.GetProperty("packPercent").GetInt32(),
            progress.GetProperty("shipPercent").GetInt32(), progress.GetProperty("readyToShipCount").GetInt32()));
        Assert.False(read.Body.GetProperty("atRisk").GetBoolean());
        var list = await s.SendAsync(new GetWaveListQuery(s.W.Warehouse.ToString("D"), [], null, null, null, null, null, null));
        Assert.Equal(67, list.Body.GetProperty("items").EnumerateArray().Single(w => w.GetProperty("waveId").GetString() == Id(wave))
            .GetProperty("progress").GetProperty("pickPercent").GetInt32());
        Assert.Equal(before.Item1, s.StoredWave(wave));
        Assert.Equal(before.Item2, s.Members(wave));
        Assert.Equal((before.Item3, before.Item4), (s.W.Events(Id(wave)).Count, s.W.Stored(WaveCollections.Exceptions).Count));

        var draft = await s.SendAsync(new GetWaveByIdQuery(Guid.Parse(Id(await s.W.CreatedAsync()))));
        Assert.False(draft.Body.TryGetProperty("progress", out _));                                                 // a Draft has no progress and no risk
        Assert.False(draft.Body.TryGetProperty("atRisk", out _));
    }

    /// <summary>AC-33 on the host: 60 minutes to the cutoff at 50 % → at risk; with the warehouse at 30 minutes → not; the dashboard counts it.</summary>
    [Fact]
    public async Task AC33_risk_follows_the_warehouse_thresholds_and_the_dashboard_counts_it()
    {
        var (s, wave, orders) = await ReleasedAsync(10, 10);
        await s.Flow.PickAllAsync(orders[0].ToString("D"));                                                         // 1 of 2 tasks: 50 %
        var pending = await s.OutboundAsync(5);                                                                     // a pending order in no wave
        var cutoff = DateTimeOffset.Parse(wave.GetProperty("cutoffAtUtc").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        s.SetPendingTaskMinutes(1440 * 30);
        _factory.WaveClock.Advance(cutoff - _factory.WaveClock.GetUtcNow() - TimeSpan.FromMinutes(60));
        Assert.Equal(1, await s.ReconcileAsync());                                                                  // Picking

        async Task<bool> AtRiskAsync() => (await s.SendAsync(new GetWaveByIdQuery(Guid.Parse(Id(wave))))).Body.GetProperty("atRisk").GetBoolean();
        Assert.True(await AtRiskAsync());                                                                           // 60 < 90 minutes and 50 < 70 %
        var board = (await s.SendAsync(new GetWaveDashboardQuery(s.W.Warehouse.ToString("D")))).Body;
        Assert.Equal((1, 1, 0L, 1L), (board.GetProperty("open").GetInt32(), board.GetProperty("atRisk").GetInt32(), board.GetProperty("openExceptions").GetInt64(),
            board.GetProperty("deferredNotInWave").GetInt64()));
        Assert.False(board.TryGetProperty("avgCompletionMinutes7d", out _));

        SetSetting(s, "RiskMinutesBeforeCutoff", 30);
        Assert.False(await AtRiskAsync());                                                                          // the threshold is the warehouse's (S-33)
        SetSetting(s, "RiskMinutesBeforeCutoff", 90);
        SetSetting(s, "RiskProgressPercent", 50);
        Assert.False(await AtRiskAsync());                                                                          // AT the percentage is not below it
        Assert.Equal(0, (await s.SendAsync(new GetWaveDashboardQuery(s.W.Warehouse.ToString("D")))).Body.GetProperty("atRisk").GetInt32());

        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(s.SendAsync(new GetWaveDashboardQuery(null))));
        var foreign = (await s.SendAsync(new GetWaveDashboardQuery(s.W.Warehouse.ToString("D")), legalEntity: Guid.NewGuid())).Body;
        Assert.Equal((0, 0L), (foreign.GetProperty("open").GetInt32(), foreign.GetProperty("deferredNotInWave").GetInt64()));     // another company sees nothing
        Assert.Equal("Deferred", s.IssuanceState(pending));
    }

    private void SetSetting(WaveSeam s, string member, int value)
        => Assert.Equal(1, _factory.Collection(WaveCollections.Settings).UpdateOne(new BsonDocument("_id", s.StoredSettings()["_id"]),
            new BsonDocument("$set", new BsonDocument(member, value))).MatchedCount);

    [Fact]
    public async Task The_exception_queue_lists_by_status_kind_and_wave_and_is_scoped_to_the_company()
    {
        var (s, wave, orders, exception) = await WithRefusalAsync();
        Refuse(Assert.Single(s.Tasks(orders[1])), "LOT_UNDER_RECALL");
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal(200, (await ResolveAsync(s, exception, "Ignore")).Status);
        var warehouse = s.W.Warehouse.ToString("D");

        async Task<List<string>> KindsAsync(string[] status, string[] kind, string? waveId = null)
            => (await s.SendAsync(new GetWaveExceptionListQuery(warehouse, status, kind, waveId, null, null))).Body.GetProperty("items").EnumerateArray()
                .Select(e => e.GetProperty("kind").GetString() + ":" + e.GetProperty("status").GetString()).Order(StringComparer.Ordinal).ToList();

        Assert.Equal(["LotUnderRecall:Open", "StockMissing:Ignored"], await KindsAsync([], []));
        Assert.Equal(["LotUnderRecall:Open"], await KindsAsync(["Open"], []));
        Assert.Equal(["StockMissing:Ignored"], await KindsAsync([], ["StockMissing"], Id(wave)));
        Assert.Empty(await KindsAsync([], [], Guid.NewGuid().ToString("D")));
        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(s.SendAsync(new GetWaveExceptionListQuery(warehouse, ["Closed"], [], null, null, null))));
        Assert.Equal((400, "INVALID_REQUEST"), await CodeAsync(s.SendAsync(new GetWaveExceptionListQuery(null, [], [], null, null, null))));

        var one = await s.SendAsync(new GetWaveExceptionByIdQuery(Guid.Parse(exception["_id"].ToString()!)));
        Assert.Equal((200, "Ignored", wave.GetProperty("number").GetString()), (one.Status, one.Body.GetProperty("status").GetString(), one.Body.GetProperty("waveNumber").GetString()));
        Assert.Equal((404, "WAVE_EXCEPTION_NOT_FOUND"), await CodeAsync(s.SendAsync(new GetWaveExceptionByIdQuery(Guid.NewGuid()))));

        // another company of the tenant: 404 on the record, an empty queue, and its action is 404 too
        var other = Guid.NewGuid();
        Assert.Equal((404, "WAVE_EXCEPTION_NOT_FOUND"), await CodeAsync(s.SendAsync(new GetWaveExceptionByIdQuery(Guid.Parse(exception["_id"].ToString()!)), legalEntity: other)));
        Assert.Equal(0, (await s.SendAsync(new GetWaveExceptionListQuery(warehouse, [], [], null, null, null), legalEntity: other)).Body.GetProperty("total").GetInt64());
        var open = Exceptions(s, wave).Single(e => e["Status"].AsString == "Open");
        var foreign = await s.SendAsync(new ResolveWaveExceptionCommand(Guid.Parse(open["_id"].ToString()!), "Ignore", null, Why, NewKey(), 1), legalEntity: other);
        Assert.Equal((404, "WAVE_EXCEPTION_NOT_FOUND"), (foreign.Status, WaveSeam.Code(foreign)));
        Assert.Equal("Open", Exceptions(s, wave).Single(e => e["_id"] == open["_id"])["Status"].AsString);
    }
}
