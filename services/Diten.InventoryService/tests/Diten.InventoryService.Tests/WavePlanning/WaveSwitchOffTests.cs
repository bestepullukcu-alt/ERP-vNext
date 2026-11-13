using System.Text.Json;
using Diten.InventoryService.Persistence.WavePlanning;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 — switching wave management off (pack §8.19, Y-1 = A; AC-15 (f)…(o), (q)) on the REAL host with REAL MOD-0178 outbounds:
/// the switch is never refused, the first round opens the pending orders in the same request, the maintenance round — driven through the
/// PRODUCTION <c>RunPendingReleaseOnceAsync</c>, never by sending the command — opens what is left.
/// </summary>
[Collection("wave-pending-release")]
public sealed class WaveSwitchOffTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveSwitchOffTests(WaveApiFactory factory) => _factory = factory;

    private static JsonElement Pending(JsonElement settings) => settings.GetProperty("pendingRelease");

    private static (int Issued, int Failed, long Remaining, string? Stop) Summary(JsonElement settings)
    {
        var p = Pending(settings);
        return (p.GetProperty("issuedCount").GetInt32(), p.GetProperty("failed").GetArrayLength(), p.GetProperty("remainingCount").GetInt64(),
            p.TryGetProperty("stopReason", out var stop) ? stop.GetString() : null);
    }

    /// <summary>
    /// AC-15 (f), (g), (h): O1 pending, O2 pending and Planned in Draft W1, O3 cancelled in MOD-0178 (still marked Deferred), O4 issued by the
    /// Released W2, O6 pending in another warehouse. S-15b / S-15g: drop a half of the pending filter → O3 / O4 are counted and tried;
    /// S-15d: no first round in the request → nothing is opened by the switch.
    /// </summary>
    [Fact]
    public async Task AC15_fgh_the_switch_off_is_accepted_and_opens_the_pending_orders_in_the_same_request()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o1 = await s.OutboundAsync(40);
        var o2 = await s.OutboundAsync(10);
        var o3 = await s.OutboundAsync(10);
        var o4 = await s.OutboundAsync(10);
        var w1 = await s.WaveWithAsync(o2);
        var w2 = (await s.ReleasedAsync(await s.WaveWithAsync(o4))).GetProperty("wave");
        await s.CancelOutboundAsync(o3);
        await s.W.ConfiguredAsync(true, warehouse: s.W.Warehouse2);
        var o6 = s.W.SeedOutbound(warehouse: s.W.Warehouse2);
        var o4Before = s.Stored(o4);
        var o4Tasks = s.Tasks(o4);
        var before = await s.SettingsAsync();
        Assert.Equal((2L, 0L), (before.GetProperty("deferredOrderCount").GetInt64(), before.GetProperty("releasingOrderCount").GetInt64()));   // (f): O1, O2
        var callsBefore = s.Calls.Count;

        var answer = await s.CloseAsync();

        // (g) 200, the setting is off, version + 1, both orders opened in THIS request
        Assert.False(answer.GetProperty("waveManaged").GetBoolean());
        Assert.Equal(before.GetProperty("version").GetInt32() + 1, answer.GetProperty("version").GetInt32());
        Assert.Equal((2, 0, 0L, (string?)null), Summary(answer));
        Assert.Equal(0, answer.GetProperty("deferredOrderCount").GetInt64());
        Assert.Equal(new[] { o1, o2 }.Order(), s.Calls.Skip(callsBefore).Where(c => c.Kind == "Immediate").Select(c => c.OutboundId).Order());
        foreach (var order in new[] { o1, o2 })
        {
            var stored = s.Stored(order);
            Assert.Equal("Issued", stored["PickIssuance"]["State"].AsString);
            Assert.True(stored["PickIssuance"]["WaveId"].IsBsonNull);
            Assert.All(s.Tasks(order), t => Assert.False(t.Contains("WaveRef")));
            Assert.Equal("WaveManagementDisabled", s.OutboundEvents(order).Single(e => e["Kind"].AsString == "PickTasksIssued")["Data"]["reason"].AsString);
        }

        Assert.Equal(2, s.Tasks(o1).Count);                                                    // = its planned picks
        Assert.Single(s.Tasks(o2));
        var member = Assert.Single(s.Members(w1));
        Assert.Equal(("Removed", false, "WaveManagementDisabled"), (member["State"].AsString, member["Active"].AsBoolean, member["CloseReason"].AsString));
        Assert.True(member["ClosedBy"].IsBsonNull);
        Assert.Equal("Draft", s.StoredWave(w1)["Status"].AsString);                           // no automatic cancel
        Assert.Equal(["Created", "OrdersAdded", "OrdersRemoved"], s.EventKinds(w1));
        Assert.True(s.W.Events(Id(w1)).Last()["System"].AsBoolean);
        Assert.Equal(["SettingsUpdated", "SettingsUpdated", "PendingOrdersIssued"], s.SettingsEventKinds());
        Assert.Equal(Enumerable.Range(1, 3), s.SettingsEvents().Select(e => e["Seq"].AsInt32));
        Assert.Equal((3, 0), s.Central("UpdateWaveWarehouseSettingsCommand"));               // the two "managed" writes of the fixture + this ONE record
        Assert.Equal((0, 0), s.Central("ReleasePendingOrdersCommand"));

        // (h) untouched: the cancelled order, the wave's order and its tasks, the Released wave, the other warehouse
        Assert.Equal(("Cancelled", "Deferred"), (s.Stored(o3)["Status"].AsString, s.IssuanceState(o3)));
        Assert.Empty(s.Tasks(o3));
        Assert.Equal(o4Before, s.Stored(o4));
        Assert.Equal(o4Tasks, s.Tasks(o4));
        Assert.Equal("Released", s.StoredWave(w2)["Status"].AsString);
        Assert.Equal("Deferred", s.W.StoredOutbound(o6)["PickIssuance"]["State"].AsString);
        Assert.Equal(1, (await Expect(s.W.GetSettingsAsync(s.W.Warehouse2), 200)).GetProperty("deferredOrderCount").GetInt64());

        // a round with nothing pending sends nothing and writes nothing
        Assert.Equal(0, await s.PendingRoundAsync());
        Assert.Equal((0, 0), s.Central("ReleasePendingOrdersCommand"));
    }

    /// <summary>AC-15 (m): the keyed switch-off again is a replay — the first round does not run again.</summary>
    [Fact]
    public async Task AC15_m_the_same_switch_off_request_again_is_a_replay_without_a_round()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o1 = await s.OutboundAsync(10);
        var current = await s.SettingsAsync();
        var key = NewKey();

        var first = await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(false), ETag(current), key: key), 200);
        var late = await s.PendingAsync(10);                                                  // a pending order that appears afterwards
        var calls = s.Calls.Count;
        var events = s.SettingsEventKinds().Count;
        var replay = await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(false), ETag(current), key: key), 200);

        Assert.Equal(1, Summary(first).Issued);
        Assert.False(replay.TryGetProperty("pendingRelease", out _));
        Assert.Equal(first.GetProperty("version").GetInt32(), replay.GetProperty("version").GetInt32());
        Assert.Equal(calls, s.Calls.Count);
        Assert.Equal(events, s.SettingsEventKinds().Count);
        Assert.Equal("Deferred", s.IssuanceState(late));                                      // the rest is the maintenance round's
        Assert.Single(s.Tasks(o1));
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.W.PutSettingsAsync(s.W.SettingsBody(false, riskMinutes: 10), ETag(current), key: key), 400));
    }

    /// <summary>
    /// AC-15 (i): an allocation that read the policy BEFORE the switch and wrote its outbound Deferred AFTER it is opened by the next
    /// maintenance round; an allocation that starts after the switch opens its tasks itself (S-15e: the service does not send the command).
    /// </summary>
    [Fact]
    public async Task AC15_i_an_order_deferred_after_the_switch_is_opened_by_the_next_maintenance_round()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var raced = false;
        _factory.AfterPolicyRead[s.Tenant] = async _ =>
        {
            if (raced) return;
            raced = true;
            await s.CloseAsync();                                                             // C1 + first round while the allocation holds "Deferred"
        };
        var o5 = await s.OutboundAsync(10);
        _factory.AfterPolicyRead.TryRemove(s.Tenant, out _);
        Assert.Equal("Deferred", s.IssuanceState(o5));
        Assert.Equal(1, (await s.SettingsAsync()).GetProperty("deferredOrderCount").GetInt64());

        Assert.Equal(1, await s.PendingRoundAsync());

        Assert.Equal("Issued", s.IssuanceState(o5));
        Assert.Single(s.Tasks(o5));
        Assert.Equal((1, 0), s.Central("ReleasePendingOrdersCommand"));
        Assert.Equal("PendingOrdersIssued", s.SettingsEventKinds().Last());
        Assert.True(s.SettingsEvents().Last()["System"].AsBoolean);

        var after = await s.OutboundAsync(10);                                                // a new allocation in the closed warehouse
        Assert.Null(s.IssuanceState(after));
        Assert.Single(s.Tasks(after));
        Assert.Equal(0, await s.PendingRoundAsync());
        Assert.Equal((1, 0), s.Central("ReleasePendingOrdersCommand"));
    }

    /// <summary>
    /// AC-15 (j1): the port times out on the second order → 200, the setting stays off, one opened, one failed row, one left; the maintenance
    /// round opens it — and an order whose outcome was unknown gets exactly its planned tasks.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC15_j1_a_port_timeout_in_the_first_round_leaves_the_rest_to_the_maintenance_round(bool afterCommit)
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o1 = await s.OutboundAsync(10);
        var o2 = await s.OutboundAsync(40);
        var calls = 0;
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            if (Interlocked.Increment(ref calls) != 2) return await work();
            if (afterCommit) await work();
            throw new TimeoutException("test: the port timed out");
        };

        var answer = await s.CloseAsync();
        s.Unpoison();

        Assert.False(answer.GetProperty("waveManaged").GetBoolean());
        var failed = Assert.Single(Pending(answer).GetProperty("failed").EnumerateArray());
        Assert.Equal((o2.ToString("D"), "WAVE_INVENTORY_UNAVAILABLE"), (failed.GetProperty("outboundId").GetString(), failed.GetProperty("code").GetString()));
        Assert.Equal((1, 1, afterCommit ? 0L : 1L, "ConnectionError"), Summary(answer));
        Assert.Single(s.Tasks(o1));

        await s.PendingRoundAsync();

        Assert.Equal("Issued", s.IssuanceState(o2));
        Assert.Equal(2, s.Tasks(o2).Count);                                                    // its planned picks — no second set
        Assert.Single(s.OutboundEvents(o2), e => e["Kind"].AsString == "PickTasksIssued");
        Assert.Equal(0, (await s.SettingsAsync()).GetProperty("deferredOrderCount").GetInt64());
    }

    /// <summary>AC-15 (k) — the DL-2 parts (CT decision): a closed warehouse refuses create, add and release with 422.</summary>
    [Fact]
    public async Task AC15_k_a_closed_warehouse_refuses_wave_create_add_and_release()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var draft = await s.W.CreatedAsync();
        await s.CloseAsync();
        var pending = await s.PendingAsync(10);
        var other = await s.PendingAsync(10);
        s.SetManagedRaw(true);                                                                // fixture: a Draft with a member in a warehouse that is closed
        var withMember = await s.WaveWithAsync(other);
        s.SetManagedRaw(false);

        Assert.Equal("WAVE_SETTINGS_REQUIRED", await ErrorCode(s.W.CreateAsync(), 422));
        Assert.Equal("WAVE_SETTINGS_REQUIRED", await ErrorCode(s.W.AddAsync(Id(draft), [pending], ETag(draft)), 422));
        var release = await s.ReleaseAsync(withMember);
        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), (release.Status, WaveSeam.Code(release)));
        // … while a Draft can still be edited and cancelled
        Assert.Equal(200, (int)(await s.W.CancelAsync(Id(draft), ETag(draft))).StatusCode);
    }

    /// <summary>
    /// AC-15 (l): a member of a Releasing wave (its R1 came before the switch) is not opened by the round — the release opens it WITH its
    /// wave; it is counted in deferred and releasing, not in remaining (S-15h: no skip → opened without a wave; S-15s: remaining counts it).
    /// </summary>
    [Fact]
    public async Task AC15_l_the_members_of_a_Releasing_wave_are_left_to_their_release()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o9 = await s.OutboundAsync(10);
        var o10 = await s.OutboundAsync(10);
        var w3 = await s.WaveWithAsync(o9);
        var hold = new TaskCompletionSource();
        var entered = new TaskCompletionSource();
        _factory.AroundIssuance[s.Tenant] = async (call, work) =>
        {
            if (call.Kind == "Issue")
            {
                entered.TrySetResult();
                await hold.Task;
            }

            return await work();
        };
        var release = Task.Run(() => s.ReleaseAsync(w3));
        await entered.Task;                                                                   // R1 is written, the port call for O9 waits

        var answer = await s.CloseAsync();
        var settings = await s.SettingsAsync();
        var sent = await s.PendingRoundAsync();

        Assert.Equal((1, 0, 0L, (string?)null), Summary(answer));
        Assert.Equal("Issued", s.IssuanceState(o10));
        Assert.Equal((1L, 1L), (settings.GetProperty("deferredOrderCount").GetInt64(), settings.GetProperty("releasingOrderCount").GetInt64()));
        Assert.Equal(0, sent);
        Assert.Equal("Deferred", s.IssuanceState(o9));

        hold.SetResult();
        var released = await release;
        s.Unpoison();
        Assert.Equal(200, released.Status);
        Assert.Equal("Released", s.StoredWave(w3)["Status"].AsString);                        // released although the warehouse is closed now
        Assert.Equal(Id(w3), Assert.Single(s.Tasks(o9))["WaveRef"]["WaveId"].ToString());
        Assert.Equal(0, (await s.SettingsAsync()).GetProperty("deferredOrderCount").GetInt64());
    }

    /// <summary>
    /// AC-15 (n1): the round dies for O2 between its two writes (membership close, task opening) → O2 is pending with NO membership — never
    /// an orphan Planned member; the maintenance round opens it; the wave releases later without it (S-15i: open first, close after).
    /// </summary>
    [Fact]
    public async Task AC15_n1_a_round_cut_between_the_membership_close_and_the_task_opening_leaves_no_orphan_member()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o2 = await s.OutboundAsync(10);
        var w1 = await s.WaveWithAsync(o2);
        s.Poison(id => id == o2 ? new OperationCanceledException("test: the process died between the two writes") : null);

        var answer = await s.CloseAsync();
        s.Unpoison();

        Assert.Equal((0, 1, 1L, "ConnectionError"), Summary(answer));
        Assert.Equal("Deferred", s.IssuanceState(o2));
        Assert.DoesNotContain(s.Members(w1), m => m["Active"].AsBoolean);
        Assert.Equal("Removed", Assert.Single(s.Members(w1))["State"].AsString);
        Assert.Empty(s.Tasks(o2));

        Assert.Equal(1, await s.PendingRoundAsync());
        Assert.Equal("Issued", s.IssuanceState(o2));
        Assert.Single(s.Tasks(o2));

        await s.ReopenAsync();
        var next = await s.OutboundAsync(10);
        var draft = await s.W.AddedAsync(await s.W.WaveAsync(Id(w1)), next);
        Assert.Equal(200, (await s.ReleaseAsync(draft)).Status);                             // no WAVE_ORDERS_INELIGIBLE from a leftover member
    }

    /// <summary>
    /// AC-15 (n2): an add that passed its pre-check before the switch and writes after it → 422, no membership (S-15j: no gate write in
    /// the add → an orphan Planned member of an order whose tasks are open).
    /// </summary>
    [Fact]
    public async Task AC15_n2_an_add_whose_write_comes_after_the_switch_is_refused_and_leaves_no_member()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o7 = await s.OutboundAsync(10);
        var w1 = await s.W.CreatedAsync();
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            await s.CloseAsync();                                                             // C1 + the first round (O7 is opened without a wave)
        };

        var code = await ErrorCode(s.W.AddAsync(Id(w1), [o7], ETag(w1)), 422);
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Equal("WAVE_SETTINGS_REQUIRED", code);
        Assert.Empty(s.Members(w1));
        Assert.Equal("Issued", s.IssuanceState(o7));
        Assert.True(s.Stored(o7)["PickIssuance"]["WaveId"].IsBsonNull);
    }

    /// <summary>
    /// AC-15 (n5): the warehouse is opened again after (i) and before (ii) → the closed-gate write misses: the membership stays Planned, no
    /// task, the round stops with Reopened and GateSeq did not move (S-15al: no gate write in (ii) → the member is removed and the order opened).
    /// </summary>
    [Fact]
    public async Task AC15_n5_reopening_between_the_settings_read_and_the_membership_close_keeps_the_member()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o2 = await s.OutboundAsync(10);
        var w1 = await s.WaveWithAsync(o2);
        var gateBefore = 0;
        var transactions = 0;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            // transaction 1 = C1; transaction 2 = the round's membership close for O2 — (i) has read "closed" by then
            if (Interlocked.Increment(ref transactions) != 2) return;
            gateBefore = s.StoredSettings()["GateSeq"].AsInt32;
            await s.ReopenAsync();
        };

        var answer = await s.CloseAsync();
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Equal((0, 0, "Reopened"), (Summary(answer).Issued, Summary(answer).Failed, Summary(answer).Stop));
        Assert.Equal(("Planned", true), (s.Member(w1, o2)["State"].AsString, s.Member(w1, o2)["Active"].AsBoolean));
        Assert.Equal("Deferred", s.IssuanceState(o2));
        Assert.Empty(s.Tasks(o2));
        Assert.True(s.StoredSettings()["WaveManaged"].AsBoolean);
        Assert.Equal(gateBefore, s.StoredSettings()["GateSeq"].AsInt32);
    }

    /// <summary>
    /// AC-15 (n6) — evidence of the remaining window and its way out: reopened and re-added between (ii) and (iii), O2 is opened without a
    /// wave while Planned in W1 → the release names it (422 <c>WAVE_ORDERS_INELIGIBLE</c>), the user removes it and releases.
    /// </summary>
    [Fact]
    public async Task AC15_n6_the_window_between_close_and_opening_is_recovered_by_the_release_precheck()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o2 = await s.OutboundAsync(10);
        var w1 = await s.WaveWithAsync(o2);
        JsonElement readded = default;
        _factory.AroundIssuance[s.Tenant] = async (call, work) =>
        {
            if (call.Kind == "Immediate" && readded.ValueKind == JsonValueKind.Undefined)
            {
                await s.ReopenAsync();                                                        // after (ii), before (iii)
                readded = await s.W.AddedAsync(await s.W.WaveAsync(Id(w1)), o2);
            }

            return await work();
        };

        await s.CloseAsync();
        s.Unpoison();

        Assert.Equal("Issued", s.IssuanceState(o2));
        Assert.Equal("Planned", s.Member(w1, o2)["State"].AsString);
        var refused = await s.ReleaseAsync(readded);
        Assert.Equal((422, "WAVE_ORDERS_INELIGIBLE"), (refused.Status, WaveSeam.Code(refused)));
        Assert.Equal(o2.ToString("D"), refused.Body.GetProperty("error").GetProperty("details").GetProperty("orders")[0].GetProperty("outboundId").GetString());

        var fit = await s.OutboundAsync(10);
        var cleaned = (await Expect(s.W.RemoveAsync(Id(w1), [o2], ETag(readded)), 200)).GetProperty("wave");
        Assert.Equal(200, (await s.ReleaseAsync(await s.W.AddedAsync(cleaned, fit))).Status);
    }

    /// <summary>AC-15 (n3) second half: the members of a wave whose R1 was refused are opened by the SAME switch-off request's first round.</summary>
    [Fact]
    public async Task AC15_n3_the_members_of_the_refused_release_are_opened_by_the_switch_off_requests_first_round()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o = await s.OutboundAsync(10);
        var w4 = await s.WaveWithAsync(o);
        JsonElement closing = default;
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            closing = await s.CloseAsync();                                                   // while R1 waits
        };

        var release = await s.ReleaseAsync(w4);
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), (release.Status, WaveSeam.Code(release)));
        Assert.Equal(1, Summary(closing).Issued);
        Assert.Equal("Removed", Assert.Single(s.Members(w4))["State"].AsString);
        Assert.Equal("Draft", s.StoredWave(w4)["Status"].AsString);
        Assert.False(Assert.Single(s.Tasks(o)).Contains("WaveRef"));
    }

    /// <summary>
    /// AC-15 (n3) — the gate write of R1 on its own (S-15k): the first round of the switch-off stops BEFORE it reaches the wave's member (an
    /// older pending order times out), so the wave is unchanged and only the gate write stands between R1 and a wave released in a
    /// switched-off warehouse.
    /// </summary>
    [Fact]
    public async Task AC15_n3_the_gate_write_alone_refuses_R1_when_the_first_round_did_not_touch_the_wave()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var older = await s.OutboundAsync(10);
        var member = await s.OutboundAsync(10);
        var w4 = await s.WaveWithAsync(member);
        s.Poison(id => id == older ? new TimeoutException("test: the port timed out") : null);
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            await s.CloseAsync();                                                             // C1; the first round stops at the older order
        };

        var release = await s.ReleaseAsync(w4);
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);
        s.Unpoison();

        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), (release.Status, WaveSeam.Code(release)));
        var stored = s.StoredWave(w4);
        Assert.Equal(("Draft", w4.GetProperty("version").GetInt32()), (stored["Status"].AsString, stored["Version"].AsInt32));   // the round never touched it
        Assert.Equal("Planned", s.Member(w4, member)["State"].AsString);
        Assert.DoesNotContain("ReleaseStarted", s.EventKinds(w4));
        Assert.DoesNotContain(s.Calls, c => c.Kind == "Issue");
    }

    /// <summary>AC-15 (g) "Version": a threshold change of a closed warehouse does not stop the round and is not blocked by it.</summary>
    [Fact]
    public async Task False_to_true_clears_nothing_when_nothing_is_stuck_and_is_always_accepted()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        await s.CloseAsync();

        var reopened = await s.ReopenAsync();

        Assert.True(reopened.GetProperty("waveManaged").GetBoolean());
        Assert.False(reopened.TryGetProperty("pendingRelease", out _));
        Assert.Empty(reopened.GetProperty("stuckOrders").EnumerateArray());
        Assert.False(s.SettingsEvents().Last()["Data"].AsBsonDocument.Contains("clearedStuckOrders"));
        var o = await s.OutboundAsync(10);
        Assert.Equal("Deferred", s.IssuanceState(o));                                         // new allocations are deferred again
    }
}
