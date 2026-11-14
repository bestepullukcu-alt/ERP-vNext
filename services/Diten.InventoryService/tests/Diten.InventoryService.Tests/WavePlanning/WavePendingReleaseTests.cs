using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Text.Json;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Persistence.WavePlanning;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>Reads MOD-0180's real instruments (meter <c>Diten.InventoryService.WavePlanning</c>) of every host in the test process.</summary>
public sealed class WaveMeterProbe : IDisposable
{
    private readonly MeterListener _listener = new();
    private readonly ConcurrentDictionary<string, long> _counters = new();
    private readonly ConcurrentDictionary<string, int> _gauges = new();

    public WaveMeterProbe()
    {
        _listener.InstrumentPublished = (instrument, listener) =>
        {
            if (instrument.Meter.Name == WavePendingReleaseMemory.MeterName) listener.EnableMeasurementEvents(instrument);
        };
        _listener.SetMeasurementEventCallback<long>((instrument, value, tags, _) => _counters.AddOrUpdate(instrument.Name + "|" + Tag(tags), value, (_, n) => n + value));
        _listener.SetMeasurementEventCallback<int>((instrument, value, tags, _) => _gauges[instrument.Name + "|" + Tag(tags)] = value);
        _listener.Start();
    }

    private static string Tag(ReadOnlySpan<KeyValuePair<string, object?>> tags) => tags.Length == 0 ? string.Empty : tags[0].Value?.ToString() ?? string.Empty;

    /// <summary>Order-specific failures counted for a category since the probe started (the counter has no warehouse tag — one class, one collection).</summary>
    public long Errors(string category) => _counters.GetValueOrDefault(WavePendingReleaseMemory.OrderErrorsCounter + "|" + category);

    public int Stuck(Guid warehouseId) => Gauge(WavePendingReleaseMemory.StuckOrdersGauge, warehouseId);

    public int ConnectionStoppedTours(Guid warehouseId) => Gauge(WavePendingReleaseMemory.ConnectionStoppedToursGauge, warehouseId);

    private int Gauge(string name, Guid warehouseId)
    {
        _listener.RecordObservableInstruments();
        return _gauges.GetValueOrDefault(name + "|" + warehouseId.ToString("D"), -1);
    }

    public void Dispose() => _listener.Dispose();
}

/// <summary>
/// MOD-0180 DL-2 — the pending-order rounds of a closed warehouse under failure and under their budgets (pack §8.19 "Kısmi başarısızlık",
/// "Depolar arası sıra"; AC-15 (p1)…(p19), (q)). Every round is the PRODUCTION <c>RunPendingReleaseOnceAsync</c>; MOD-0178's real port is
/// only wrapped to throw for a named order. A closed warehouse with pending orders is arranged by the fixture (the stored flag), the way a
/// first round leaves one behind.
/// </summary>
[Collection("wave-pending-release")]
public sealed class WavePendingReleaseTests : IClassFixture<WaveApiFactory>, IDisposable
{
    private readonly WaveApiFactory _factory;
    private readonly WaveMeterProbe _meters = new();

    public WavePendingReleaseTests(WaveApiFactory factory) => _factory = factory;

    public void Dispose() => _meters.Dispose();

    private static Exception OrderError() => new InvalidOperationException("test: this order cannot be opened (Sokak 12, Ankara)");

    private static Exception Timeout() => new TimeoutException("test: the port timed out");

    /// <summary>A CLOSED warehouse with these pending orders, oldest first (one pick each).</summary>
    private static async Task<(WaveSeam S, Guid[] P)> ClosedAsync(WaveApiFactory factory, int orders)
    {
        var s = await WaveSeam.ReadyAsync(factory, l1: 0);
        var ids = new List<Guid>();
        for (var i = 0; i < orders; i++) ids.Add(await s.OutboundAsync(5));
        s.SetManagedRaw(false);
        return (s, [.. ids]);
    }

    private static List<WaveLogEntry> Log(WaveSeam s, string name) => s.Factory.Logs.Of("wms.wave." + name, s.W.Warehouse);

    private static int Central(WaveSeam s) => s.Central("ReleasePendingOrdersCommand").Forwarded;

    // ── (p1)…(p4), (p9): one poisoned order ───────────────────────────────────────────────────────────────

    /// <summary>
    /// S-15m (a failure of one order stops the round), S-15o (event and record written unconditionally), S-15p (stuck first), S-15ae (the
    /// exception's type name as the code), S-15af (a category change counts as a change), S-15z (the stuck write raises the version).
    /// </summary>
    [Fact]
    public async Task AC15_p1_p4_p9_a_poisoned_order_is_skipped_listed_retried_last_and_leaves_the_list_when_it_opens()
    {
        var (s, p) = await ClosedAsync(_factory, 3);
        var before = await s.SettingsAsync();
        var errors = _meters.Errors("Unexpected");
        s.Poison(id => id == p[0] ? OrderError() : null);

        // (p1) the others are opened; the poisoned one is listed with a CATEGORY
        Assert.Equal(1, await s.PendingRoundAsync());
        Assert.Equal(["Deferred", "Issued", "Issued"], p.Select(s.IssuanceState));
        var settings = await s.SettingsAsync();
        var stuck = Assert.Single(settings.GetProperty("stuckOrders").EnumerateArray());
        Assert.Equal((p[0].ToString("D"), "Unexpected"), (stuck.GetProperty("outboundId").GetString(), stuck.GetProperty("code").GetString()));
        Assert.True(stuck.TryGetProperty("firstFailedAtUtc", out _));
        Assert.Equal(["PendingOrdersIssued", "PendingOrdersStuckChanged"], s.SettingsEventKinds().TakeLast(2));
        Assert.Equal(1, Central(s));
        var warning = Assert.Single(Log(s, "pending_release_order_error"));
        Assert.Equal((LogLevel.Warning, "1", "InvalidOperationException", "Unexpected"),
            (warning.Level, warning.Values["consecutiveFailures"], warning.Values["exceptionType"], warning.Values["code"]));
        Assert.DoesNotContain("Sokak", string.Join(" ", warning.Values.Values));               // no message body, no personal data
        Assert.DoesNotContain("InvalidOperation", settings.GetRawText() + s.SettingsEvents().Last().ToJson(), StringComparison.Ordinal);
        Assert.Equal(errors + 1, _meters.Errors("Unexpected"));
        Assert.Equal(1, _meters.Stuck(s.W.Warehouse));

        // (p9) the stuck write did not move the setting's version: the If-Match read before still works
        Assert.Equal(before.GetProperty("version").GetInt32(), settings.GetProperty("version").GetInt32());
        var tuned = await Expect(s.W.PutSettingsAsync(s.W.SettingsBody(false, riskMinutes: 45), ETag(before)), 200);
        Assert.Single(tuned.GetProperty("stuckOrders").EnumerateArray());

        // (p2) a new pending order is tried BEFORE the stuck one
        var p4 = await s.PendingAsync();
        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();
        Assert.Equal([p4, p[0]], s.ImmediateCalls.Skip(calls));
        Assert.Equal("Issued", s.IssuanceState(p4));
        Assert.Equal(2, Central(s));

        // (p3) only the stuck one is left and fails again: NOTHING is written — a log line and the metric only
        var events = s.SettingsEventKinds().Count;
        await s.PendingRoundAsync();
        Assert.Equal(events, s.SettingsEventKinds().Count);
        Assert.Equal(2, Central(s));
        Assert.Equal("3", Log(s, "pending_release_order_error").Last().Values["consecutiveFailures"]);
        Assert.Equal(errors + 3, _meters.Errors("Unexpected"));
        // … also when it now fails in ANOTHER category: the list keeps the first one
        var plan = _meters.Errors("PlanInconsistent");
        s.Poison(id => id == p[0] ? new KeyNotFoundException("test: plan") : null);
        await s.PendingRoundAsync();
        Assert.Equal(events, s.SettingsEventKinds().Count);
        Assert.Equal(2, Central(s));
        Assert.Equal("Unexpected", (await s.SettingsAsync()).GetProperty("stuckOrders")[0].GetProperty("code").GetString());
        Assert.Equal(plan + 1, _meters.Errors("PlanInconsistent"));

        // (p4) the cause is gone: it opens and leaves the list
        s.Unpoison();
        await s.PendingRoundAsync();
        Assert.Equal("Issued", s.IssuanceState(p[0]));
        Assert.Empty((await s.SettingsAsync()).GetProperty("stuckOrders").EnumerateArray());
        Assert.Equal("PendingOrdersStuckChanged", s.SettingsEventKinds().Last());
        Assert.Contains("Issued", s.SettingsEvents().Last()["Data"]["left"].AsString, StringComparison.Ordinal);
        Assert.Equal(3, Central(s));
        Assert.Equal(0, _meters.Stuck(s.W.Warehouse));
    }

    /// <summary>(p5) S-15n: a connection-class failure treated like an order's own → the others are opened during an outage.</summary>
    [Fact]
    public async Task AC15_p5_a_connection_class_failure_stops_the_round_and_lists_nothing()
    {
        var (s, p) = await ClosedAsync(_factory, 3);
        s.Poison(id => id == p[0] ? Timeout() : null);

        await s.PendingRoundAsync();

        Assert.Equal(["Deferred", "Deferred", "Deferred"], p.Select(s.IssuanceState));
        Assert.Empty(s.StuckIds());
        Assert.Equal(0, Central(s));
        Assert.Equal("ConnectionError", Log(s, "pending_release_stopped").Last().Values["stopReason"]);

        s.Unpoison();
        await s.PendingRoundAsync();
        Assert.Equal(["Issued", "Issued", "Issued"], p.Select(s.IssuanceState));
    }

    /// <summary>(p6) S-15v (no consecutive-error stop), S-15w (the triggering orders are not listed → the next round starts with them again).</summary>
    [Fact]
    public async Task AC15_p6_three_failures_in_a_row_stop_the_first_round_but_list_the_orders_so_the_next_round_gets_past_them()
    {
        var s = await WaveSeam.ReadyAsync(_factory, l1: 0);
        var p = new[] { await s.OutboundAsync(5), await s.OutboundAsync(5), await s.OutboundAsync(5), await s.OutboundAsync(5) };
        s.Poison(id => id != p[3] ? OrderError() : null);

        var answer = (await s.CloseAsync()).GetProperty("pendingRelease");

        Assert.Equal((0, 4L, "RepeatedOrderErrors"), (answer.GetProperty("issuedCount").GetInt32(), answer.GetProperty("remainingCount").GetInt64(),
            answer.GetProperty("stopReason").GetString()));
        Assert.Equal(p.Take(3).Select(x => (x.ToString("D"), "WAVE_PENDING_ORDER_ERROR")),
            answer.GetProperty("failed").EnumerateArray().Select(f => (f.GetProperty("outboundId").GetString()!, f.GetProperty("code").GetString()!)));
        Assert.Equal(p.Take(3), s.StuckIds());
        Assert.Equal("PendingOrdersStuckChanged", s.SettingsEventKinds().Last());            // in the switch-off's own record
        Assert.Equal("Deferred", s.IssuanceState(p[3]));

        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();
        Assert.Equal(p[3], s.ImmediateCalls[calls]);                                         // the order behind them goes FIRST now
        Assert.Equal("Issued", s.IssuanceState(p[3]));
        Assert.Equal(p.Take(3), s.StuckIds());
        Assert.Equal("PendingOrdersIssued", s.SettingsEventKinds().Last());
        Assert.Equal(1, Central(s));
    }

    /// <summary>(p7) S-15x: no per-batch limit on new stuck orders.</summary>
    [Fact]
    public async Task AC15_p7_two_new_stuck_orders_in_a_batch_stop_the_round()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseMaxNewStuckPerBatch", 2));
        var (s, r) = await ClosedAsync(factory, 5);
        s.Poison(id => id == r[0] || id == r[2] ? OrderError() : null);

        await s.PendingRoundAsync();

        Assert.Equal(["Deferred", "Issued", "Deferred", "Deferred", "Deferred"], r.Select(s.IssuanceState));
        Assert.Equal([r[0], r[2]], s.StuckIds());
        Assert.Equal("NewStuckLimit", Log(s, "pending_release_stopped").Last().Values["stopReason"]);
        Assert.Equal("NewStuckLimit", s.SettingsEvents().Last(e => e["Kind"].AsString == "PendingOrdersIssued")["Data"]["stopReason"].AsString);

        await s.PendingRoundAsync();
        Assert.Equal(["Issued", "Issued"], r.Skip(3).Select(s.IssuanceState));
    }

    /// <summary>(p8) S-15y (no list ceiling), S-15am (a full list stops the round), S-15an (an Error line per skip).</summary>
    [Fact]
    public async Task AC15_p8_while_the_list_is_full_a_failing_order_is_skipped_unlisted_and_the_round_goes_on()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseStuckMax", 2));
        var (s, p) = await ClosedAsync(factory, 2);
        var bad = new HashSet<Guid>(p);
        s.Poison(id => bad.Contains(id) ? OrderError() : null);
        await s.PendingRoundAsync();
        Assert.Equal(p, s.StuckIds());
        var t1 = await s.PendingAsync();
        var t2 = await s.PendingAsync();
        bad.Add(t1);

        await s.PendingRoundAsync();

        Assert.Equal(("Deferred", "Issued"), (s.IssuanceState(t1), s.IssuanceState(t2)));
        Assert.Equal(p, s.StuckIds());
        Assert.DoesNotContain(Log(s, "pending_release_stopped"), l => l.Values["stopReason"] != null && l.Level == LogLevel.Information && l.Values["stopReason"] == "ListFullSkipLimit");
        Assert.Equal("1", Assert.Single(Log(s, "pending_release_list_full_skipped")).Values["skipped"]);
        Assert.Single(Log(s, "pending_release_list_full"));                                  // one Error line when the state is entered

        await s.PendingRoundAsync();
        Assert.Single(Log(s, "pending_release_list_full"));                                  // … and none for the next skip

        bad.Remove(p[0]);
        await s.PendingRoundAsync();
        Assert.Equal([p[1]], s.StuckIds());
        Assert.Single(Log(s, "pending_release_list_full_left"));                             // one Info line when it is left

        await s.PendingRoundAsync();
        Assert.Equal([p[1], t1], s.StuckIds());                                              // there is room now: the order is listed
    }

    /// <summary>(p10a) S-15ab: a delta applied to a list read OUTSIDE the transaction, written whole — one of two concurrent writers loses its entry.</summary>
    [Fact]
    public async Task AC15_p10a_concurrent_stuck_writes_keep_every_entry()
    {
        var (s, _) = await ClosedAsync(_factory, 0);
        var settingsId = Guid.Parse(s.StoredSettings()["_id"].ToString()!);
        var orders = Enumerable.Range(0, 8).Select(i => new WaveStuckOrder
            { OutboundId = Guid.NewGuid(), OutboundNumber = $"GMG-OUT-9000{i}", Code = "Unexpected", FirstFailedAtUtc = DateTimeOffset.UtcNow }).ToList();
        using var start = new ManualResetEventSlim(false);

        var writers = orders.Select(order => Task.Run(async () =>
        {
            start.Wait();
            return await s.W.WithRepositoryAsync(async repository =>
            {
                WaveStuckWrite? write = null;
                await repository.InTransactionAsync(async (session, ct) =>
                {
                    write = await session.ApplyStuckDeltaAsync(settingsId, [order], [], 1000, ct);
                    return new WaveWriteOutcome(0, settingsId);
                });
                return write!;
            });
        })).ToList();
        start.Set();
        var writes = await Task.WhenAll(writers);

        Assert.All(writes, w => Assert.True(w.Applied));
        Assert.Equal(orders.Select(o => o.OutboundId).Order(), s.StuckIds().Order());        // nobody's entry was overwritten
    }

    /// <summary>(p10b) S-15aa: the stuck write without its "not wave managed" condition lists an order in a warehouse that was opened again.</summary>
    [Fact]
    public async Task AC15_p10b_a_stuck_write_into_a_warehouse_opened_again_is_not_made_and_writes_no_event()
    {
        var (s, p) = await ClosedAsync(_factory, 1);
        s.Poison(_ => OrderError());
        var events = s.SettingsEventKinds().Count;
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = async () =>
        {
            if (!armed) return;
            armed = false;
            await s.ReopenAsync();                                                           // after the order was tried, before the batch's write
        };

        await s.PendingRoundAsync();
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Empty(s.StuckIds());
        Assert.Equal(events + 1, s.SettingsEventKinds().Count);                              // only the reopening's own SettingsUpdated
        Assert.Equal("SettingsUpdated", s.SettingsEventKinds().Last());
        Assert.Equal(0, Central(s));
        Assert.Equal("Reopened", Log(s, "pending_release_stopped").Last().Values["stopReason"]);
        Assert.Equal("Deferred", s.IssuanceState(p[0]));
    }

    /// <summary>(p11) S-15ac: the list is not emptied when the warehouse becomes wave managed again.</summary>
    [Fact]
    public async Task AC15_p11_reopening_empties_the_stuck_list_and_names_what_it_held()
    {
        var (s, p) = await ClosedAsync(_factory, 1);
        s.Poison(_ => OrderError());
        await s.PendingRoundAsync();
        Assert.Equal(p, s.StuckIds());

        var reopened = await s.ReopenAsync();

        Assert.Empty(reopened.GetProperty("stuckOrders").EnumerateArray());
        Assert.Empty((await s.SettingsAsync()).GetProperty("stuckOrders").EnumerateArray());
        Assert.Contains(s.Stored(p[0])["OutboundNumber"].AsString, s.SettingsEvents().Last()["Data"]["clearedStuckOrders"].AsString, StringComparison.Ordinal);
        Assert.Equal(0, _meters.Stuck(s.W.Warehouse));

        s.Unpoison();
        var answer = await s.CloseAsync();                                                   // closed again: an ordinary pending order
        Assert.Equal(1, answer.GetProperty("pendingRelease").GetProperty("issuedCount").GetInt32());
        Assert.Equal("Issued", s.IssuanceState(p[0]));
    }

    /// <summary>(p12) S-15ad: no reconciliation at the start of a round (or the round runs only when an order is pending).</summary>
    [Fact]
    public async Task AC15_p12_a_stuck_order_cancelled_in_MOD_0178_leaves_the_list_without_a_port_call()
    {
        var (s, p) = await ClosedAsync(_factory, 1);
        s.Poison(_ => OrderError());
        await s.PendingRoundAsync();
        s.Unpoison();
        await s.CancelOutboundAsync(p[0]);
        var calls = s.ImmediateCalls.Count;
        var central = Central(s);

        Assert.Equal(1, await s.PendingRoundAsync());                                        // the round runs although nothing is pending

        Assert.Equal(calls, s.ImmediateCalls.Count);
        Assert.Empty(s.StuckIds());
        Assert.Contains("NoLongerPending", s.SettingsEvents().Last()["Data"]["left"].AsString, StringComparison.Ordinal);
        Assert.Equal(central + 1, Central(s));
        Assert.Equal(0, _meters.Stuck(s.W.Warehouse));
    }

    // ── (p13)…(p15), (q): the budgets of a round ──────────────────────────────────────────────────────────

    /// <summary>(p13) S-15ag: without the round's "tried" set the order that got stuck in batch 1 is retried in batch 2.</summary>
    [Fact]
    public async Task AC15_p13_an_outbound_is_tried_at_most_once_per_round()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 2));
        var (s, p) = await ClosedAsync(factory, 3);
        s.Poison(id => id == p[0] ? OrderError() : null);

        Assert.Equal(2, await s.PendingRoundAsync());                                        // [P1, P2], then [P3]

        Assert.Equal([p[0], p[1], p[2]], s.ImmediateCalls);
        Assert.Equal(2, Central(s));
        await s.PendingRoundAsync();
        Assert.Equal(2, s.ImmediateCalls.Count(c => c == p[0]));                             // once more in the NEXT round
    }

    /// <summary>(p14) S-15ah: no batch ceiling per round.</summary>
    [Fact]
    public async Task AC15_p14_a_warehouse_gets_at_most_its_batches_per_round()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 1), ("PendingReleaseMaxBatchesPerTour", 2));
        var (s, r) = await ClosedAsync(factory, 3);

        Assert.Equal(2, await s.PendingRoundAsync());

        Assert.Equal(["Issued", "Issued", "Deferred"], r.Select(s.IssuanceState));
        Assert.Equal("RoundBudgetReached", Log(s, "pending_release_stopped").Last().Values["stopReason"]);
        await s.PendingRoundAsync();
        Assert.Equal("Issued", s.IssuanceState(r[2]));
    }

    /// <summary>
    /// (p15) S-15ai (no retry budget), S-15aj (no rotation — always the oldest first failure), S-15ak (retries count towards the
    /// consecutive-error stop).
    /// </summary>
    [Theory]
    [InlineData(4)]
    [InlineData(2)]
    public async Task AC15_p15_stuck_orders_are_retried_within_the_rounds_budget_least_recently_tried_first(int retryPerTour)
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseStuckRetryPerTour", retryPerTour), ("PendingReleaseMaxConsecutiveErrors", 10));
        var (s, x) = await ClosedAsync(factory, 4);
        s.Poison(_ => OrderError());
        await s.PendingRoundAsync();                                                         // all four are stuck now
        Assert.Equal(x, s.StuckIds());

        var rounds = new List<List<Guid>>();
        for (var i = 0; i < 3; i++)
        {
            var calls = s.ImmediateCalls.Count;
            await s.PendingRoundAsync();
            rounds.Add(s.ImmediateCalls.Skip(calls).ToList());
        }

        if (retryPerTour == 4)
        {
            Assert.All(rounds, r => Assert.Equal(x, r));                                     // three failing retries do not stop the fourth
        }
        else
        {
            Assert.Equal(new[] { x[0], x[1] }, rounds[0]);
            Assert.Equal(new[] { x[2], x[3] }, rounds[1]);
            Assert.Equal(new[] { x[0], x[1] }, rounds[2]);
        }

        Assert.Equal(x, s.StuckIds());
    }

    /// <summary>(q) S-15t (no task budget), S-15q (one batch per warehouse per round), S-15e (the service does not send the command).</summary>
    [Fact]
    public async Task AC15_q_the_first_round_keeps_to_its_order_and_task_budget_and_one_maintenance_round_finishes_the_rest()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 3), ("PendingReleaseTaskBudget", 5));
        var s = await WaveSeam.ReadyAsync(factory, l1: 0);
        var q = new List<Guid>();
        foreach (var picks in new[] { 2, 2, 4, 1, 1 })
            q.Add(Guid.Parse(Warehouse.OutboundScenario.Id(await s.O.CreatedAsync(Enumerable.Range(0, picks).Select(_ => s.O.Line(1)).ToArray()))));
        Assert.Equal([2, 2, 4, 1, 1], q.Select(id => s.Plan(id).Count));

        var answer = (await s.CloseAsync()).GetProperty("pendingRelease");

        Assert.Equal((2, 3L), (answer.GetProperty("issuedCount").GetInt32(), answer.GetProperty("remainingCount").GetInt64()));
        Assert.Equal(["Issued", "Issued", "Deferred", "Deferred", "Deferred"], q.Select(s.IssuanceState));   // Q3 would pass the task budget

        Assert.Equal(2, await s.PendingRoundAsync());                                        // ONE round: [Q3, Q4], then [Q5]

        Assert.All(q, id => Assert.Equal("Issued", s.IssuanceState(id)));
        Assert.Equal(2, Central(s));
        Assert.Equal(0, (await s.SettingsAsync()).GetProperty("deferredOrderCount").GetInt64());
    }

    // ── (p16): an order that keeps failing with a connection-class error ──────────────────────────────────

    private static string? Stops(WaveSeam s) => Log(s, "pending_release_connection_stop").LastOrDefault()?.Values["connectionStops"];

    /// <summary>
    /// (p16a) S-15ao (no counter / threshold), S-15ap (no gauge), S-15ay (the suspect is not tried last), S-15ba (a stuck order's
    /// connection-class failure always stops the round), S-15bc (only the round's first order counts).
    /// </summary>
    [Fact]
    public async Task AC15_p16a_a_suspect_is_tried_last_counted_only_with_an_answered_call_and_listed_at_the_threshold()
    {
        var (s, p) = await ClosedAsync(_factory, 3);
        s.Poison(id => id == p[0] ? Timeout() : null);

        await s.PendingRoundAsync();                                                         // round 1: the first call — no proof MOD-0178 answers
        Assert.Equal(("0", 1), (Stops(s), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        Assert.Equal(["Deferred", "Deferred", "Deferred"], p.Select(s.IssuanceState));
        Assert.Empty(s.StuckIds());

        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 2: the suspect goes last
        Assert.Equal([p[1], p[2], p[0]], s.ImmediateCalls.Skip(calls));
        Assert.Equal(("1", 2), (Stops(s), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        Assert.Equal(["Deferred", "Issued", "Issued"], p.Select(s.IssuanceState));

        var p4 = await s.PendingAsync();
        await s.PendingRoundAsync();                                                         // round 3
        Assert.Equal(("2", 3, "Issued"), (Stops(s), _meters.ConnectionStoppedTours(s.W.Warehouse), s.IssuanceState(p4)));

        var p5 = await s.PendingAsync();
        var central = Central(s);
        await s.PendingRoundAsync();                                                         // round 4: the threshold — it is treated as stuck
        Assert.Equal([p[0]], s.StuckIds());
        Assert.Equal("RepeatedConnectionError", (await s.SettingsAsync()).GetProperty("stuckOrders")[0].GetProperty("code").GetString());
        Assert.Equal(["PendingOrdersIssued", "PendingOrdersStuckChanged"], s.SettingsEventKinds().TakeLast(2));
        Assert.Equal((central + 1, 0, "Issued"), (Central(s), _meters.ConnectionStoppedTours(s.W.Warehouse), s.IssuanceState(p5)));
        Assert.Single(Log(s, "pending_release_order_stuck"));

        var p6 = await s.PendingAsync();
        var events = s.SettingsEventKinds().Count;
        await s.PendingRoundAsync();                                                         // round 5: its retry times out again — skipped, no stop
        Assert.Equal(("Issued", 0), (s.IssuanceState(p6), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        Assert.Equal([p[0]], s.StuckIds());
        Assert.Equal(events + 1, s.SettingsEventKinds().Count);
        Assert.Equal("PendingOrdersIssued", s.SettingsEventKinds().Last());
    }

    /// <summary>(p16b) S-15ax: every connection stop raises the counter → an outage lists a healthy order.</summary>
    [Fact]
    public async Task AC15_p16b_without_an_answered_call_the_counter_does_not_rise()
    {
        var (s, p) = await ClosedAsync(_factory, 1);
        s.Poison(_ => Timeout());

        for (var round = 1; round <= 3; round++)
        {
            await s.PendingRoundAsync();
            Assert.Equal(("0", round), (Stops(s), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        }

        Assert.Empty(s.StuckIds());
        Assert.Equal("Deferred", s.IssuanceState(p[0]));
    }

    /// <summary>(p16c) the order that stops the round need not be the first one tried.</summary>
    [Fact]
    public async Task AC15_p16c_an_order_that_stops_the_round_after_an_answered_call_is_counted()
    {
        var (s, p) = await ClosedAsync(_factory, 3);
        s.Poison(id => id == p[1] ? Timeout() : null);

        await s.PendingRoundAsync();
        Assert.Equal(("1", "Issued", "Deferred", "Deferred"), (Stops(s), s.IssuanceState(p[0]), s.IssuanceState(p[1]), s.IssuanceState(p[2])));

        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();
        Assert.Equal([p[2], p[1]], s.ImmediateCalls.Skip(calls));
        Assert.Equal(("2", "Issued"), (Stops(s), s.IssuanceState(p[2])));
    }

    /// <summary>
    /// (p16d) S-15az: resetting the counter when the order cannot be listed (the list is full) makes it stop the round again.
    /// </summary>
    [Fact]
    public async Task AC15_p16d_at_the_threshold_with_a_full_list_the_order_is_skipped_and_keeps_its_counter()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseStuckMax", 1));
        var (s, p) = await ClosedAsync(factory, 1);                                          // Q1
        var failing = new Dictionary<Guid, Func<Exception>> { [p[0]] = OrderError };
        s.Poison(id => failing.TryGetValue(id, out var f) ? f() : null);
        await s.PendingRoundAsync();
        Assert.Equal(p, s.StuckIds());                                                       // the list (max 1) is full: [Q1]
        var p1 = await s.PendingAsync();
        failing[p1] = Timeout;

        await s.PendingRoundAsync();                                                         // round 1: P1 goes first and stops the round
        Assert.Equal("0", Stops(s));
        for (var round = 2; round <= 3; round++)
        {
            var n = await s.PendingAsync();
            await s.PendingRoundAsync();
            Assert.Equal(((round - 1).ToString(), "Issued"), (Stops(s), s.IssuanceState(n)));
        }

        var n4 = await s.PendingAsync();
        await s.PendingRoundAsync();                                                         // round 4: the threshold — but the list is full
        Assert.Equal(("Issued", 0), (s.IssuanceState(n4), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        Assert.Equal(p, s.StuckIds());
        Assert.Contains(Log(s, "pending_release_list_full_skipped"), l => l.Values["skipped"] == "1");
        var stopsBefore = Log(s, "pending_release_stopped").Count(l => l.Values["stopReason"] == "ConnectionError");

        var n5 = await s.PendingAsync();
        await s.PendingRoundAsync();                                                         // round 5: skipped again — the counter stayed at the threshold
        Assert.Equal(("Issued", 0), (s.IssuanceState(n5), _meters.ConnectionStoppedTours(s.W.Warehouse)));
        Assert.Equal(stopsBefore, Log(s, "pending_release_stopped").Count(l => l.Values["stopReason"] == "ConnectionError"));
        Assert.Equal(p, s.StuckIds());
        Assert.Equal("Deferred", s.IssuanceState(p1));
    }

    /// <summary>(p16e) S-15bd: suspects before the stuck retries → the stuck list is starved by a suspect that stops every round first.</summary>
    [Fact]
    public async Task AC15_p16e_stuck_orders_are_retried_before_a_suspect()
    {
        var (s, p) = await ClosedAsync(_factory, 2);                                         // S1, S2
        var failing = new Dictionary<Guid, Func<Exception>> { [p[0]] = OrderError, [p[1]] = OrderError };
        s.Poison(id => failing.TryGetValue(id, out var f) ? f() : null);
        await s.PendingRoundAsync();
        Assert.Equal(p, s.StuckIds());
        var x = await s.PendingAsync();
        failing.Remove(p[0]);
        failing[x] = Timeout;

        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 1: X is fresh and goes first — it stops the round
        Assert.Equal([x], s.ImmediateCalls.Skip(calls));
        Assert.Equal("0", Stops(s));

        calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 2: the stuck ones first, the suspect last
        Assert.Equal([p[0], p[1], x], s.ImmediateCalls.Skip(calls));
        Assert.Equal(("Issued", "1"), (s.IssuanceState(p[0]), Stops(s)));

        calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 3: S2 fails again (no answer) — X's counter stays
        Assert.Equal([p[1], x], s.ImmediateCalls.Skip(calls));
        Assert.Equal("1", Stops(s));
        Assert.Equal([p[1]], s.StuckIds());
    }

    // ── (p17)…(p19): several warehouses, the list-full ceiling ────────────────────────────────────────────

    /// <summary>Two closed warehouses (two tenants of one host) in the order the round visits them, with one shared call log.</summary>
    private static async Task<(WaveSeam First, Guid[] E, WaveSeam Second, Guid[] F, List<Guid> Calls)> TwoWarehousesAsync(WaveApiFactory factory, int first, int second)
    {
        var a = await WaveSeam.ReadyAsync(factory, l1: 0);
        var b = await WaveSeam.ReadyAsync(factory, l1: 0);
        if (string.CompareOrdinal(a.Tenant.ToString("D"), b.Tenant.ToString("D")) > 0) (a, b) = (b, a);
        var e = new List<Guid>();
        var f = new List<Guid>();
        for (var i = 0; i < first; i++) e.Add(await a.OutboundAsync(5));
        for (var i = 0; i < second; i++) f.Add(await b.OutboundAsync(5));
        var calls = new List<Guid>();
        foreach (var s in new[] { a, b })
        {
            factory.AroundIssuance[s.Tenant] = (call, work) =>
            {
                lock (calls) calls.Add(call.OutboundId);
                return work();
            };
        }

        return (a, [.. e], b, [.. f], calls);
    }

    private static Task<int> RoundAsync(WaveApiFactory factory, params WaveSeam[] seams)
        => factory.Services.GetService(typeof(WaveMaintenanceHostedService)) is WaveMaintenanceHostedService service
            ? service.RunPendingReleaseOnceAsync(default, seams.Select(s => s.Tenant).ToList())
            : throw new InvalidOperationException();

    /// <summary>(p17) S-15aq (a warehouse is finished before the next), S-15ar (the batch ceiling counted over the whole round).</summary>
    [Fact]
    public async Task AC15_p17_every_pass_gives_each_closed_warehouse_one_batch_and_the_ceiling_is_per_warehouse()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 1), ("PendingReleaseMaxBatchesPerTour", 2));
        var (d8, e, d9, f, calls) = await TwoWarehousesAsync(factory, 3, 1);
        d8.SetManagedRaw(false);
        d9.SetManagedRaw(false);

        await RoundAsync(factory, d8, d9);

        Assert.Equal([e[0], f[0], e[1]], calls);
        Assert.Equal("Deferred", d8.IssuanceState(e[2]));
        Assert.Equal("RoundBudgetReached", Log(d8, "pending_release_stopped").Last().Values["stopReason"]);
        await RoundAsync(factory, d8, d9);
        Assert.Equal("Issued", d8.IssuanceState(e[2]));
    }

    /// <summary>(p18a) S-15as: the closed warehouses fixed at the start of the round → one closed during it waits for the next round.</summary>
    [Fact]
    public async Task AC15_p18a_a_warehouse_closed_during_the_round_joins_its_next_pass()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 1), ("PendingReleaseMaxBatchesPerTour", 3));
        var (d8, e, d10, g, calls) = await TwoWarehousesAsync(factory, 3, 2);
        d8.SetManagedRaw(false);                                                             // D10 is still wave managed
        var hold = new TaskCompletionSource();
        var entered = new TaskCompletionSource();
        var log = factory.AroundIssuance[d8.Tenant];
        factory.AroundIssuance[d8.Tenant] = async (call, work) =>
        {
            if (call.OutboundId == e[0])
            {
                entered.TrySetResult();
                await hold.Task;                                                             // the round waits in its first pass
            }

            return await log(call, work);
        };

        var round = Task.Run(() => RoundAsync(factory, d8, d10));
        await entered.Task;
        var closing = (await d10.CloseAsync()).GetProperty("pendingRelease");                // C1 + first round: G1 (batch = 1)
        hold.SetResult();
        await round;

        Assert.Equal((1, 1L), (closing.GetProperty("issuedCount").GetInt32(), closing.GetProperty("remainingCount").GetInt64()));
        Assert.Equal([g[0], e[0], e[1], g[1], e[2]], calls);                                 // G2 in the SAME round, in its second pass
        Assert.Equal("Issued", d10.IssuanceState(g[1]));
    }

    /// <summary>(p18b) S-15at: a warehouse with nothing to do in a pass is dropped for the rest of the round.</summary>
    [Fact]
    public async Task AC15_p18b_a_warehouse_that_ran_out_of_work_comes_back_when_a_pending_order_appears()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseBatch", 1), ("PendingReleaseMaxBatchesPerTour", 3));
        var (d8, e, d9, f, calls) = await TwoWarehousesAsync(factory, 1, 3);
        d8.SetManagedRaw(false);
        d9.SetManagedRaw(false);
        Guid e2 = default;
        var log = factory.AroundIssuance[d9.Tenant];
        factory.AroundIssuance[d9.Tenant] = async (call, work) =>
        {
            var result = await log(call, work);
            // pass 2: D8 had nothing to do and was passed over; its new pending order appears while D9's second batch runs
            if (call.OutboundId == f[1]) e2 = await d8.PendingAsync();
            return result;
        };

        await RoundAsync(factory, d8, d9);

        Assert.Equal([e[0], f[0], f[1], e2, f[2]], calls);                                   // D8 is back in pass 3 of the SAME round
        Assert.Equal("Issued", d8.IssuanceState(e2));
    }

    /// <summary>(p19) S-15au (no skip ceiling), S-15av (no cursor), S-15aw (a Warning line per skipped order).</summary>
    [Fact]
    public async Task AC15_p19_the_list_full_skip_ceiling_stops_the_warehouse_and_the_next_round_goes_on_after_the_cursor()
    {
        using var factory = ConfiguredWaveApiFactory.With(("PendingReleaseStuckMax", 1), ("PendingReleaseBatch", 2), ("PendingReleaseListFullSkipsPerTour", 2));
        var (s, p) = await ClosedAsync(factory, 1);
        var bad = new HashSet<Guid> { p[0] };
        s.Poison(id => bad.Contains(id) ? OrderError() : null);
        await s.PendingRoundAsync();
        Assert.Equal(p, s.StuckIds());                                                       // the list (max 1) is full
        var u = new[] { await s.PendingAsync(), await s.PendingAsync(), await s.PendingAsync(), await s.PendingAsync() };
        foreach (var id in u.Take(3)) bad.Add(id);
        using var meters = new WaveMeterProbe();
        var events = s.SettingsEventKinds().Count;
        var central = Central(s);

        var calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 1: U1, U2 skipped → the ceiling
        Assert.Equal([u[0], u[1]], s.ImmediateCalls.Skip(calls));
        Assert.Equal("ListFullSkipLimit", Log(s, "pending_release_stopped").Last().Values["stopReason"]);
        Assert.Equal("2", Assert.Single(Log(s, "pending_release_list_full_skipped")).Values["skipped"]);
        Assert.Empty(Log(s, "pending_release_order_error").Where(l => u.Select(x => x.ToString("D")).Contains(l.Values["outboundId"])));
        Assert.Equal(2, meters.Errors("Unexpected"));
        Assert.Equal((events, central), (s.SettingsEventKinds().Count, Central(s)));

        calls = s.ImmediateCalls.Count;
        await s.PendingRoundAsync();                                                         // round 2: after the cursor — U3, U4, then around to U1
        Assert.Equal([u[2], u[3], u[0]], s.ImmediateCalls.Skip(calls));
        Assert.Equal("Issued", s.IssuanceState(u[3]));
        Assert.Equal(("PendingOrdersIssued", central + 1), (s.SettingsEventKinds().Last(), Central(s)));
        Assert.Equal(p, s.StuckIds());
    }
}
