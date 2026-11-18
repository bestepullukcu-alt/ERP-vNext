using System.Text.Json;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.Warehouse;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 — the release (pack §8.6, §8.7, §8.5, §8.19 "Sıralama"; AC-21, AC-22, AC-23, AC-15 (n3) / (n4)) on the REAL host with REAL
/// MOD-0178 outbounds: the wave is built through the wave API, the command runs through the production MediatR pipeline, MOD-0178's own port
/// opens the tasks. The port is only ever wrapped to delay a call or to throw (never to decide an outcome).
/// </summary>
public sealed class WaveReleaseTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveReleaseTests(WaveApiFactory factory) => _factory = factory;

    /// <summary>
    /// A wave-managed warehouse with one Draft wave holding an outbound per quantity (the first 40 EA order has two picks). The two bins get
    /// codes in the bulk format — lot L1's bin first — so the route, and with it the order the port is called in, is the same on every run
    /// (the scenario's own bin codes are random).
    /// </summary>
    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders)> DraftAsync(params decimal[] quantities)
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        s.SetBinCode(s.O.A02, "A-01-01-01");
        s.SetBinCode(s.O.A01, "A-02-01-01");
        var orders = new List<Guid>();
        foreach (var quantity in quantities) orders.Add(await s.OutboundAsync(quantity));
        return (s, await s.WaveWithAsync([.. orders]), [.. orders]);
    }

    private static List<BsonDocument> Plan(BsonDocument wave) => wave["PickPlan"].AsBsonArray.Select(p => p.AsBsonDocument).ToList();

    // ── the release ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC19_AC21_a_release_routes_the_wave_opens_one_task_per_planned_pick_and_becomes_Released()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);                                     // lot L1's bin is the first rack of aisle A

        var result = await s.ReleasedAsync(wave);

        Assert.Equal((2, 3), (result.GetProperty("issuedOrderCount").GetInt32(), result.GetProperty("issuedTaskCount").GetInt32()));
        Assert.Empty(result.GetProperty("excludedOrders").EnumerateArray());
        var released = result.GetProperty("wave");
        Assert.Equal("Released", released.GetProperty("status").GetString());
        Assert.Equal(s.O.User.ToString("D"), released.GetProperty("releasedBy").GetString());
        Assert.Equal((3, 0, "S-SHAPE-v1"), (released.GetProperty("routeSummary").GetProperty("taskCount").GetInt32(),
            released.GetProperty("routeSummary").GetProperty("fallbackCount").GetInt32(), released.GetProperty("routeSummary").GetProperty("algorithm").GetString()));

        var stored = s.StoredWave(wave);
        Assert.Equal("Released", stored["Status"].AsString);
        Assert.True(stored["ReleaseLeaseUntilUtc"].IsBsonNull);
        var plan = Plan(stored);
        Assert.Equal([1, 2, 3], plan.Select(p => p["Sequence"].AsInt32));
        Assert.Equal(["A-01-01-01", "A-02-01-01", "A-02-01-01"], plan.Select(p => p["BinCode"].AsString));
        // every task MOD-0178 opened carries the wave and the plan's sequence of its own (order, allocation, bin)
        var tasks = orders.SelectMany(s.Tasks).ToList();
        Assert.Equal(3, tasks.Count);
        foreach (var item in plan)
        {
            var task = Assert.Single(tasks, t => t["OutboundId"].ToString() == item["OutboundId"].ToString() && t["AllocSeq"].AsInt32 == item["AllocSeq"].AsInt32
                                                 && t["FromLocationId"].ToString() == item["LocationId"].ToString());
            Assert.Equal(item["Sequence"].AsInt32, task["WaveRef"]["Sequence"].AsInt32);
            Assert.Equal(Id(wave), task["WaveRef"]["WaveId"].ToString());
            Assert.Equal(released.GetProperty("number").GetString(), task["WaveRef"]["WaveNumber"].AsString);
        }

        // the memberships hold what the port answered; the outbounds are Issued by this wave
        foreach (var order in orders)
        {
            var member = s.Member(wave, order);
            Assert.Equal("Issued", member["State"].AsString);
            Assert.True(member["Active"].AsBoolean);
            Assert.Equal(s.Tasks(order).Select(t => t["_id"].ToString()).Order(), member["IssuedTaskIds"].AsBsonArray.Select(x => x.ToString()).Order());
            Assert.Equal("Issued", s.IssuanceState(order));
            Assert.Equal(Id(wave), s.Stored(order)["PickIssuance"]["WaveId"].ToString());
        }

        Assert.Equal(["Issue", "Issue"], s.Calls.Select(c => c.Kind));
        Assert.Equal(orders[0], s.Calls[0].OutboundId);                                      // the order of the wave's first pick is opened first
        Assert.Equal(["Created", "OrdersAdded", "ReleaseStarted", "Released"], s.EventKinds(wave));
        Assert.Equal((1, 0), s.Central("ReleaseWaveCommand"));                               // MOD-0178's writes enlisted in this one record

        // the wave API shows the result in the draft's shape (the checker validates both answers)
        var read = await s.W.WaveAsync(Id(wave));
        Assert.Equal(3, read.GetProperty("routeSummary").GetProperty("taskCount").GetInt32());
        var members = await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/orders"), 200);
        Assert.All(members.GetProperty("items").EnumerateArray(), m =>
        {
            Assert.Equal("Issued", m.GetProperty("state").GetString());
            Assert.NotEmpty(m.GetProperty("issuedTaskNumbers").EnumerateArray());
            Assert.True(m.TryGetProperty("issuedAtUtc", out _));
        });
    }

    /// <summary>AC-21 (a): the same request again answers the stored result; nothing is opened or written a second time.</summary>
    [Fact]
    public async Task AC21_a_the_same_release_request_twice_opens_one_task_set()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        var key = NewKey();

        var first = await s.ReleaseAsync(wave, key: key);
        var events = s.EventKinds(wave).Count;
        var second = await s.ReleaseAsync(wave, key: key);
        var otherBody = await s.ReleaseAsync(wave, confirm: true, key: key);

        Assert.Equal(200, first.Status);
        Assert.Equal(200, second.Status);
        Assert.Equal(first.Body.GetProperty("issuedTaskCount").GetInt32(), second.Body.GetProperty("issuedTaskCount").GetInt32());
        Assert.Equal(first.Body.GetProperty("wave").GetProperty("version").GetInt32(), second.Body.GetProperty("wave").GetProperty("version").GetInt32());
        Assert.Equal(3, orders.Sum(o => s.Tasks(o).Count));
        Assert.Equal(events, s.EventKinds(wave).Count);
        Assert.Equal(2, s.Calls.Count);                                                      // the replay did not call the port
        Assert.Equal((1, 0), s.Central("ReleaseWaveCommand"));                               // a replay files nothing
        Assert.Equal((400, "IDEMPOTENCY_KEY_REUSED"), (otherBody.Status, WaveSeam.Code(otherBody)));
    }

    // ── AC-21 (b), (c): an interrupted release and its recovery ───────────────────────────────────────────

    /// <summary>
    /// AC-21 (b): the port times out on the second order → 503, the wave stays Releasing; the maintenance service completes it once the
    /// lock has passed; the task count equals the plan — no second task (S-21a: no replay branch in the port → a double set).
    /// </summary>
    [Theory]
    [InlineData(false)] // the timeout came before MOD-0178 wrote
    [InlineData(true)]  // the timeout came AFTER MOD-0178 committed: the outcome was unknown, the recovery meets the port's replay
    public async Task AC21_b_a_port_timeout_leaves_the_wave_Releasing_and_the_maintenance_service_completes_it(bool afterCommit)
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        var calls = 0;
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            if (Interlocked.Increment(ref calls) != 2) return await work();
            if (afterCommit) await work();
            throw new TimeoutException("test: the port timed out");
        };
        var key = NewKey();

        var answer = await s.ReleaseAsync(wave, key: key);

        Assert.Equal((503, "WAVE_RELEASE_OUTCOME_UNKNOWN"), (answer.Status, WaveSeam.Code(answer)));
        var stored = s.StoredWave(wave);
        Assert.Equal("Releasing", stored["Status"].AsString);
        Assert.False(stored["ReleaseLeaseUntilUtc"].IsBsonNull);
        Assert.Equal(3, Plan(stored).Count);
        Assert.Equal("Issued", s.Member(wave, orders[0])["State"].AsString);
        Assert.Equal("Planned", s.Member(wave, orders[1])["State"].AsString);
        Assert.Equal((0, 1), s.Central("ReleaseWaveCommand"));                               // a failed command has no central record
        _factory.AroundIssuance.TryRemove(s.Tenant, out _);

        // while it is Releasing: the same key and a new request are both "in progress"; the recovery waits for the lock
        var again = await s.ReleaseAsync(wave, key: key);
        var fresh = await s.ReleaseAsync(wave, version: stored["Version"].AsInt32);
        Assert.Equal((409, "WAVE_RELEASE_IN_PROGRESS"), (again.Status, WaveSeam.Code(again)));
        Assert.Equal((409, "WAVE_RELEASE_IN_PROGRESS"), (fresh.Status, WaveSeam.Code(fresh)));
        Assert.Equal(0, await s.ReconcileAsync());

        _factory.WaveClock.Advance(TimeSpan.FromSeconds(121));
        Assert.Equal(1, await s.ReconcileAsync());

        var done = s.StoredWave(wave);
        Assert.Equal("Released", done["Status"].AsString);
        Assert.True(done["ReleaseLeaseUntilUtc"].IsBsonNull);
        Assert.Equal(Plan(stored), Plan(done));                                              // the plan R1 wrote, untouched
        Assert.Equal(2, s.Tasks(orders[0]).Count);                                           // plan items, not twice
        Assert.Single(s.Tasks(orders[1]));
        Assert.All(orders, o => Assert.Equal("Issued", s.Member(wave, o)["State"].AsString));
        Assert.Equal(s.Tasks(orders[1]).Select(t => t["_id"].ToString()), s.Member(wave, orders[1])["IssuedTaskIds"].AsBsonArray.Select(x => x.ToString()));
        Assert.Equal(["Created", "OrdersAdded", "ReleaseStarted", "Released"], s.EventKinds(wave));
        Assert.Equal((1, 0), s.Central("CompleteWaveReleaseCommand"));
        Assert.Equal(0, await s.ReconcileAsync());                                           // nothing left to recover

        // the first request's key now answers the stored result
        var replay = await s.ReleaseAsync(wave, key: key);
        Assert.Equal((200, 3), (replay.Status, replay.Body.GetProperty("issuedTaskCount").GetInt32()));
    }

    /// <summary>
    /// AC-21 (c) / AC-28: the process dies after R1 → the recovery finishes from the STORED plan; LOCATION changed meanwhile, the sequence did
    /// not (S-21b: recompute the route in the recovery → the sequences flip).
    /// </summary>
    [Fact]
    public async Task AC21_c_the_recovery_uses_the_stored_plan_even_when_LOCATION_changed_after_R1()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        _factory.AroundIssuance[s.Tenant] = (_, _) => throw new OperationCanceledException("test: the process died after R1");

        var answer = await s.ReleaseAsync(wave);
        _factory.AroundIssuance.TryRemove(s.Tenant, out _);
        Assert.Equal(503, answer.Status);
        var afterR1 = Plan(s.StoredWave(wave));
        Assert.Equal(["A-01-01-01", "A-02-01-01", "A-02-01-01"], afterR1.Select(p => p["BinCode"].AsString));
        Assert.Empty(orders.SelectMany(s.Tasks));

        // the two bins swap their codes: a route computed NOW would start in the other bin
        s.SetBinCode(s.O.A02, "A-09-01-01");
        s.SetBinCode(s.O.A01, "A-01-01-01");
        s.SetBinCode(s.O.A02, "A-02-01-01");
        _factory.WaveClock.Advance(TimeSpan.FromSeconds(121));
        Assert.Equal(1, await s.ReconcileAsync());

        var done = s.StoredWave(wave);
        Assert.Equal("Released", done["Status"].AsString);
        Assert.Equal(afterR1, Plan(done));
        var first = Assert.Single(orders.SelectMany(s.Tasks), t => t["WaveRef"]["Sequence"].AsInt32 == 1);
        Assert.Equal(s.O.A02.ToString("D"), first["FromLocationId"].ToString());              // still the bin R1 put first
        Assert.Equal(3, orders.Sum(o => s.Tasks(o).Count));
    }

    /// <summary>§1.3 (a): the recovery scan is served by the maintenance index <c>(TenantId, Status, ReleaseLeaseUntilUtc)</c>.</summary>
    [Fact]
    public void The_recovery_scan_uses_the_maintenance_index()
    {
        _ = _factory.Services;      // the host first: serializers, class maps and the indexes exist before the scan is explained
        var tenant = Guid.NewGuid();
        var filter = WaveMaintenanceScan.ExpiredReleases(DateTimeOffset.UtcNow, [tenant])
            .Render(BsonSerializer.SerializerRegistry.GetSerializer<Wave>(), BsonSerializer.SerializerRegistry);

        var explained = _factory.Database.RunCommand<BsonDocument>(new BsonDocument("explain", new BsonDocument
        {
            ["find"] = WaveCollections.Waves, ["filter"] = filter, ["hint"] = WaveIndexConfiguration.MaintenanceIndex
        }));

        var plan = explained["queryPlanner"]["winningPlan"].ToJson();
        Assert.Contains("\"IXSCAN\"", plan.Replace(" ", string.Empty).Replace("\"stage\":", string.Empty), StringComparison.Ordinal);
        Assert.Contains(WaveIndexConfiguration.MaintenanceIndex, plan, StringComparison.Ordinal);
        Assert.DoesNotContain("COLLSCAN", plan, StringComparison.Ordinal);
        var names = _factory.Collection(WaveCollections.Waves).Indexes.List().ToList().Select(i => i["name"].AsString).ToList();
        Assert.Contains(WaveIndexConfiguration.MaintenanceIndex, names);
        Assert.DoesNotContain(WaveIndexConfiguration.MaintenanceIndex, WaveIndexConfiguration.UniqueIndexes);
    }

    // ── AC-22: the pre-check and the partial failure ──────────────────────────────────────────────────────

    /// <summary>S-22 (a): drop the eligibility pre-check → the release goes on with an order MOD-0178 no longer holds deferred.</summary>
    [Fact]
    public async Task AC22_a_a_member_that_is_no_longer_eligible_refuses_the_release_and_nothing_is_written()
    {
        var (s, wave, orders) = await DraftAsync(40, 10, 10);
        await s.CancelOutboundAsync(orders[1]);                                               // cancelled in MOD-0178 (PickIssuance stays Deferred)
        await s.IssueImmediateAsync(orders[2]);                                              // its tasks were opened without a wave
        var before = s.StoredWave(wave);

        var answer = await s.ReleaseAsync(wave);

        Assert.Equal((422, "WAVE_ORDERS_INELIGIBLE"), (answer.Status, WaveSeam.Code(answer)));
        var rows = answer.Body.GetProperty("error").GetProperty("details").GetProperty("orders").EnumerateArray()
            .ToDictionary(o => o.GetProperty("outboundId").GetString()!, o => o.GetProperty("code").GetString());
        Assert.Equal(new Dictionary<string, string?> { [orders[1].ToString("D")] = "NotAllocated", [orders[2].ToString("D")] = "NotDeferred" }, rows);
        Assert.Equal(before, s.StoredWave(wave));
        Assert.Equal(["Created", "OrdersAdded"], s.EventKinds(wave));
        Assert.Empty(s.Tasks(orders[0]));
        Assert.All(orders, o => Assert.Equal("Planned", s.Member(wave, o)["State"].AsString));
        Assert.Equal((0, 0), s.Central("ReleaseWaveCommand"));

        // the user removes them and releases again
        var removed = await Expect(s.W.RemoveAsync(Id(wave), [orders[1], orders[2]], ETag(wave)), 200);
        var result = await s.ReleasedAsync(removed.GetProperty("wave"));
        Assert.Equal(1, result.GetProperty("issuedOrderCount").GetInt32());
    }

    /// <summary>
    /// AC-22 (b): an order cancelled in MOD-0178 between the pre-check and its port call is Excluded; the others are issued and the wave is
    /// Released (S-22: treat Ineligible like a technical failure → the wave stays Releasing). The <c>OrderCancelledInWave</c> exception
    /// record is DL-3 (CT decision): DL-2 measures the Excluded membership and the event data.
    /// </summary>
    [Fact]
    public async Task AC22_b_an_order_cancelled_after_the_precheck_is_Excluded_and_the_others_are_issued()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        var cancelled = false;
        _factory.AroundIssuance[s.Tenant] = async (call, work) =>
        {
            if (call.OutboundId == orders[1] && !cancelled)
            {
                cancelled = true;
                await s.CancelOutboundAsync(orders[1]);
            }

            return await work();
        };

        var result = await s.ReleasedAsync(wave);

        _factory.AroundIssuance.TryRemove(s.Tenant, out _);
        Assert.Equal((1, 2), (result.GetProperty("issuedOrderCount").GetInt32(), result.GetProperty("issuedTaskCount").GetInt32()));
        var excluded = Assert.Single(result.GetProperty("excludedOrders").EnumerateArray());
        Assert.Equal((orders[1].ToString("D"), "OutboundCancelled"), (excluded.GetProperty("outboundId").GetString(), excluded.GetProperty("code").GetString()));
        Assert.Equal("Released", s.StoredWave(wave)["Status"].AsString);
        var member = s.Member(wave, orders[1]);
        Assert.Equal(("Excluded", false, "OutboundCancelled"), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString));
        Assert.True(member["ClosedBy"].IsBsonNull);                                           // a system close
        Assert.Empty(s.Tasks(orders[1]));
        Assert.Equal("Issued", s.Member(wave, orders[0])["State"].AsString);
        Assert.Equal(["Created", "OrdersAdded", "ReleaseStarted", "OrderExcluded", "ExceptionRaised", "Released"], s.EventKinds(wave));
        var events = s.W.Events(Id(wave));
        Assert.Equal("OutboundCancelled", events.Single(e => e["Kind"].AsString == "OrderExcluded")["Data"]["code"].AsString);
        Assert.Equal("1", events.Single(e => e["Kind"].AsString == "Released")["Data"]["excludedOrderCount"].AsString);
        Assert.Equal((1, 0), s.Central("ReleaseWaveCommand"));

        // DL-3 (pack §8.6 step 4): the Excluded order has ONE exception, written with the membership (DetectedAt = the release's time)
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("OrderCancelledInWave", $"OrderCancelledInWave:{Id(wave)}:{orders[1]:D}", "Open", orders[1].ToString("D")),
            (exception["Kind"].AsString, exception["SubjectKey"].AsString, exception["Status"].AsString, exception["OutboundId"].ToString()));
        Assert.Equal(member["ClosedAt"], exception["DetectedAt"]);
        Assert.Equal(exception["_id"].ToString(), events.Single(e => e["Kind"].AsString == "ExceptionRaised")["Data"]["exceptionId"].AsString);

        // Y-2 (AC-30): the remaining order picked → the wave ends PartiallyCompleted, never Completed, and no second exception is opened
        await s.Flow.PickAllAsync(orders[0].ToString("D"));
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("PartiallyCompleted", s.StoredWave(wave)["Status"].AsString);
        Assert.Single(Exceptions(s, wave));
    }

    private static List<BsonDocument> Exceptions(WaveSeam s, JsonElement wave)
        => s.W.Stored(WaveCollections.Exceptions).Where(e => e["WaveId"].ToString() == Id(wave)).ToList();

    /// <summary>AC-22 (c) / F-7: nothing could be opened → Draft again, 422, and no Excluded member is left in the Draft.</summary>
    [Fact]
    public async Task AC22_c_when_nothing_is_issued_the_wave_is_a_Draft_again_and_keeps_no_Excluded_member()
    {
        var (s, wave, orders) = await DraftAsync(10);
        var cancelled = false;
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            if (!cancelled)
            {
                cancelled = true;
                await s.CancelOutboundAsync(orders[0]);
            }

            return await work();
        };

        var answer = await s.ReleaseAsync(wave);

        _factory.AroundIssuance.TryRemove(s.Tenant, out _);
        Assert.Equal((422, "WAVE_NOTHING_ISSUED"), (answer.Status, WaveSeam.Code(answer)));
        Assert.Equal("OutboundCancelled", answer.Body.GetProperty("error").GetProperty("details").GetProperty("orders")[0].GetProperty("code").GetString());
        var stored = s.StoredWave(wave);
        Assert.Equal("Draft", stored["Status"].AsString);
        Assert.Empty(Plan(stored));
        Assert.True(stored["RouteSummary"].IsBsonNull);
        Assert.True(stored["ReleaseLeaseUntilUtc"].IsBsonNull);
        var member = Assert.Single(s.Members(wave));
        Assert.Equal(("Removed", false, "ReleaseAborted"), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString));
        Assert.Equal(["Created", "OrdersAdded", "ReleaseStarted", "ExceptionRaised", "ReleaseAborted"], s.EventKinds(wave));
        // DL-3 (pack §8.6 step 5): the attempt's exception stays Open although its membership became Removed
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("OrderCancelledInWave", "Open", orders[0].ToString("D")), (exception["Kind"].AsString, exception["Status"].AsString, exception["OutboundId"].ToString()));
        Assert.Contains("OutboundCancelled", s.W.Events(Id(wave)).Last()["Data"]["orders"].AsString, StringComparison.Ordinal);
        Assert.Equal((0, 1), s.Central("ReleaseWaveCommand"));

        // a later, fully successful release of the same wave is Released with no trace of the aborted attempt in its members
        var next = await s.OutboundAsync(10);
        var draft = await s.W.AddedAsync(await s.W.WaveAsync(Id(wave)), next);
        var result = await s.ReleasedAsync(draft);
        Assert.Equal(1, result.GetProperty("issuedOrderCount").GetInt32());
        Assert.DoesNotContain(s.Members(wave), m => m["State"].AsString == "Excluded");

        // F-7 (AC-30): every task terminal → the wave is COMPLETED (the aborted attempt's Removed member does not make it partial)
        await s.Flow.PickAllAsync(next.ToString("D"));
        Assert.Equal(1, await s.ReconcileAsync());
        Assert.Equal("Completed", s.StoredWave(wave)["Status"].AsString);
        Assert.Equal("Open", Assert.Single(Exceptions(s, wave))["Status"].AsString);          // the first attempt's exception is still in the queue
    }

    /// <summary>
    /// CT decision 2026-11-14 (pack §4.4 as written): an order that is Ineligible again after it was re-added keeps its FIRST exception —
    /// the detection key is unique, also when that row was Ignored meanwhile. The port's answer is staged (the outbound stays Deferred, so
    /// it can be added again); the Ignored status is written by hand (the action is the next commit's).
    /// </summary>
    [Fact]
    public async Task AC22_c_an_order_that_is_ineligible_again_after_being_added_again_gets_no_second_exception()
    {
        var (s, wave, orders) = await DraftAsync(10);
        _factory.AroundIssuance[s.Tenant] = (_, _) => Task.FromResult(Application.Features.Warehouse.Ports.WaveIssueResult.Ineligible(
            Application.Features.Warehouse.Ports.WaveIssueIneligibleCode.PlanMismatch));

        Assert.Equal((422, "WAVE_NOTHING_ISSUED"), await CodeAsync(s.ReleaseAsync(wave)));
        var first = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("OrderNotIssuable", $"OrderNotIssuable:{Id(wave)}:{orders[0]:D}", "Open"), (first["Kind"].AsString, first["SubjectKey"].AsString, first["Status"].AsString));
        Assert.Equal(1, _factory.Collection(WaveCollections.Exceptions).UpdateOne(new BsonDocument("_id", first["_id"]),
            new BsonDocument("$set", new BsonDocument("Status", "Ignored"))).ModifiedCount);

        var again = await s.W.AddedAsync(await s.W.WaveAsync(Id(wave)), orders[0]);
        Assert.Equal((422, "WAVE_NOTHING_ISSUED"), await CodeAsync(s.ReleaseAsync(again)));

        _factory.AroundIssuance.TryRemove(s.Tenant, out _);
        var only = Assert.Single(Exceptions(s, wave));
        Assert.Equal((first["_id"], "Ignored", first["DetectedAt"]), (only["_id"], only["Status"].AsString, only["DetectedAt"]));
        Assert.Equal(1, s.EventKinds(wave).Count(k => k == "ExceptionRaised"));                // the second attempt raised nothing
        Assert.Equal(2, s.EventKinds(wave).Count(k => k == "ReleaseAborted"));
    }

    private static async Task<(int, string)> CodeAsync(Task<(int Status, JsonElement Body)> call)
    {
        var answer = await call;
        return (answer.Status, WaveSeam.Code(answer));
    }

    /// <summary>
    /// The RECOVERY follows the same steps 4–5 (pack §8.6 step 4 "the completion … with the same requests"): the request stops at its first
    /// port call, the order is cancelled in MOD-0178 meanwhile, and <c>CompleteWaveReleaseCommand</c> — sent by the production reconcile
    /// round — excludes it WITH its exception.
    /// </summary>
    [Fact]
    public async Task AC22_b_the_recovery_opens_the_exception_of_an_order_it_excludes()
    {
        var (s, wave, orders) = await DraftAsync(40, 10);
        var calls = 0;
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            if (Interlocked.Increment(ref calls) == 1) throw new TimeoutException("the port did not answer (test seam)");
            return await work();
        };

        Assert.Equal((503, "WAVE_RELEASE_OUTCOME_UNKNOWN"), await CodeAsync(s.ReleaseAsync(wave)));
        Assert.Equal("Releasing", s.StoredWave(wave)["Status"].AsString);
        Assert.Empty(Exceptions(s, wave));
        await s.CancelOutboundAsync(orders[1]);
        _factory.WaveClock.Advance(TimeSpan.FromSeconds(121));                                // the release lease has passed

        Assert.Equal(1, await s.ReconcileAsync());

        _factory.AroundIssuance.TryRemove(s.Tenant, out _);
        Assert.Equal("Released", s.StoredWave(wave)["Status"].AsString);
        Assert.Equal("Excluded", s.Member(wave, orders[1])["State"].AsString);
        var exception = Assert.Single(Exceptions(s, wave));
        Assert.Equal(("OrderCancelledInWave", "Open", orders[1].ToString("D")), (exception["Kind"].AsString, exception["Status"].AsString, exception["OutboundId"].ToString()));
        Assert.Contains("ExceptionRaised", s.EventKinds(wave));
        Assert.Equal((1, 0), s.Central("CompleteWaveReleaseCommand"));
    }

    // ── AC-23 and the other refusals ──────────────────────────────────────────────────────────────────────

    /// <summary>S-23: drop the confirmation check → the unconfirmed release of an over-limit wave goes through.</summary>
    [Fact]
    public async Task AC23_an_exceeded_limit_needs_confirmLimitOverride()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var orders = new[] { await s.OutboundAsync(10), await s.OutboundAsync(10) };
        var wave = await s.WaveWithAsync(s.W.Form(maxOrders: 1), orders);                    // D-7: the add is written, with a warning
        var before = s.StoredWave(wave);

        var unconfirmed = await s.ReleaseAsync(wave);

        Assert.Equal((409, "WAVE_LIMIT_CONFIRMATION_REQUIRED"), (unconfirmed.Status, WaveSeam.Code(unconfirmed)));
        var limit = Assert.Single(unconfirmed.Body.GetProperty("error").GetProperty("details").GetProperty("limits").EnumerateArray());
        Assert.Equal(("MaxOrders", 1, 2), (limit.GetProperty("kind").GetString(), limit.GetProperty("limit").GetInt32(), limit.GetProperty("actual").GetInt32()));
        Assert.Equal(before, s.StoredWave(wave));
        Assert.Empty(orders.SelectMany(s.Tasks));

        var confirmed = await s.ReleasedAsync(wave, confirm: true);
        Assert.Equal(2, confirmed.GetProperty("issuedOrderCount").GetInt32());
        Assert.Equal("true", s.W.Events(Id(wave)).Single(e => e["Kind"].AsString == "ReleaseStarted")["Data"]["confirmLimitOverride"].AsString);
    }

    [Fact]
    public async Task Release_refusals_empty_wave_stale_version_wrong_state_unknown_and_foreign_wave()
    {
        var (s, wave, _) = await DraftAsync(10);
        var empty = await s.W.CreatedAsync();

        var noOrder = await s.ReleaseAsync(empty);
        var stale = await s.ReleaseAsync(wave, version: wave.GetProperty("version").GetInt32() - 1);
        var unknown = await s.SendAsync(new Application.Features.Waves.Commands.ReleaseWaveCommand(Guid.NewGuid(), false, NewKey(), 1));
        var foreign = await s.SendAsync(new Application.Features.Waves.Commands.ReleaseWaveCommand(Guid.Parse(Id(wave)), false, NewKey(),
            wave.GetProperty("version").GetInt32()), legalEntity: Guid.NewGuid());

        Assert.Equal((422, "WAVE_EMPTY"), (noOrder.Status, WaveSeam.Code(noOrder)));
        Assert.Equal((409, "WAVE_CONFLICT"), (stale.Status, WaveSeam.Code(stale)));
        Assert.Equal((404, "WAVE_NOT_FOUND"), (unknown.Status, WaveSeam.Code(unknown)));
        Assert.Equal((404, "WAVE_NOT_FOUND"), (foreign.Status, WaveSeam.Code(foreign)));       // another company's wave does not exist
        Assert.Equal("Draft", s.StoredWave(wave)["Status"].AsString);

        var released = (await s.ReleasedAsync(wave)).GetProperty("wave");
        var again = await s.ReleaseAsync(released);                                           // a new request on a Released wave
        Assert.Equal((409, "WAVE_INVALID_STATE"), (again.Status, WaveSeam.Code(again)));
        Assert.Equal(1, s.Calls.Count);
    }

    // ── §8.19 "Sıralama": the gate write of R1 and of the add ─────────────────────────────────────────────

    /// <summary>
    /// AC-15 (n3) core: the release passed its pre-check, the warehouse is switched off, then R1 runs → 422, the wave stays Draft with no
    /// plan and no task (S-15k: drop the gate write from R1 → the wave is released in a switched-off warehouse).
    /// </summary>
    [Fact]
    public async Task AC15_n3_a_release_whose_R1_comes_after_the_switch_off_is_refused_and_writes_nothing()
    {
        var (s, wave, orders) = await DraftAsync(40);
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            await s.W.ConfiguredAsync(false);                                                // C1 is processed between the pre-check and R1
        };

        var answer = await s.ReleaseAsync(wave);

        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);
        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), (answer.Status, WaveSeam.Code(answer)));
        var stored = s.StoredWave(wave);
        Assert.Equal("Draft", stored["Status"].AsString);
        Assert.Empty(Plan(stored));
        Assert.True(stored["ReleaseRequest"].IsBsonNull);
        Assert.DoesNotContain("ReleaseStarted", s.EventKinds(wave));                         // R1 wrote nothing
        Assert.DoesNotContain(s.Calls, c => c.Kind == "Issue");                              // no order was opened FOR THE WAVE
    }

    /// <summary>
    /// AC-15 (n4): the gate write raises GateSeq only — the setting's version stays, so the If-Match the user read before still works
    /// (S-15u: raise the version in the gate write → that threshold change is 409). A threshold change between the pre-check and the write
    /// is not a refusal: the command runs once more.
    /// </summary>
    [Fact]
    public async Task AC15_n4_the_gate_write_raises_GateSeq_and_keeps_the_settings_version()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var order = await s.OutboundAsync(10);
        var settings = await Expect(s.W.GetSettingsAsync(), 200);
        var stored = () => Assert.Single(s.W.Stored(WaveCollections.Settings));
        var gate = stored()["GateSeq"].AsInt32;

        var wave = await s.WaveWithAsync(order);                                              // addWaveOrders passed the gate

        Assert.Equal(gate + 1, stored()["GateSeq"].AsInt32);
        Assert.Equal(settings.GetProperty("version").GetInt32(), stored()["Version"].AsInt32);
        var changed = await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(riskMinutes: 45), ETag(settings)), 200);   // the If-Match read BEFORE the add
        Assert.Equal(settings.GetProperty("version").GetInt32() + 1, changed.GetProperty("version").GetInt32());

        // a threshold change between the release's pre-check and R1: the first gate write misses, the command runs once more and succeeds
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(riskMinutes: 30), ETag(changed)), 200);
        };
        var result = await s.ReleaseAsync(wave);
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Equal(200, result.Status);
        Assert.Equal(gate + 2, stored()["GateSeq"].AsInt32);                                  // one gate write per command that was written
        Assert.Equal(changed.GetProperty("version").GetInt32() + 1, stored()["Version"].AsInt32);
    }
}
