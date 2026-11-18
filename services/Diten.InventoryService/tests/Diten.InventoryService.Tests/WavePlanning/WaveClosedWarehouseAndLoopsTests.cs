using System.Text.Json;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Persistence.WavePlanning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — what DL-2 left for this slice (pack §16 AC-15): (k) in a warehouse whose wave management was switched OFF a move is 422
/// and withdraws nothing, while the recall and "remove the order" still work and the withdrawn order gets its tasks WITHOUT a wave in the
/// next pending-order round; (r) the reconcile loop and the pending-order loop of the PRODUCTION maintenance service are two loops — one
/// held in a MOD-0178 call does not delay the other.
/// </summary>
[Collection("wave-pending-release")]
public sealed class WaveClosedWarehouseAndLoopsTests : IClassFixture<WaveApiFactory>
{
    private const string Why = "Depo dalgasiz calismaya gecti - kalanlar tek tek toplanacak.";

    private readonly WaveApiFactory _factory;

    public WaveClosedWarehouseAndLoopsTests(WaveApiFactory factory) => _factory = factory;

    private static string NewKey() => "dl3k-" + Guid.NewGuid().ToString("N");

    private static BsonDocument Member(WaveSeam s, JsonElement wave, Guid order) => s.Members(wave).Single(m => m["OutboundId"].ToString() == order.ToString("D"));

    private static async Task<(int, string)> CodeAsync(Task<(int Status, JsonElement Body)> call)
    {
        var answer = await call;
        return (answer.Status, WaveSeam.Code(answer));
    }

    /// <summary>
    /// A Released wave W2 of two orders and a Draft wave to move to, in a warehouse that is then switched OFF through the real endpoint;
    /// the first order has an Open StockMissing exception (a hand-written refusal, detected by the production round).
    /// </summary>
    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders, BsonDocument Exception, JsonElement Draft)> ClosedAsync()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var orders = new[] { await s.OutboundAsync(), await s.OutboundAsync() };
        var wave = await s.WaveWithAsync(orders);
        await s.ReleasedAsync(wave);
        var draft = await s.W.CreatedAsync();
        var task = Assert.Single(s.Tasks(orders[0]));
        Assert.Equal(1, _factory.Collection(WarehouseCollections.Tasks).UpdateOne(new BsonDocument("_id", task["_id"]),
            new BsonDocument("$push", new BsonDocument("Confirmations", new BsonDocument
            {
                ["Seq"] = 1, ["Quantity"] = task["PlannedQuantity"], ["ToLocationId"] = task["FromLocationId"], ["Status"] = "Refused", ["PostingKey"] = "hand-1",
                ["ErrorCode"] = "INSUFFICIENT_STOCK", ["RefusedOnRetry"] = false
            }))).ModifiedCount);
        Assert.Equal(1, await s.ReconcileAsync());
        await s.CloseAsync();                                                                   // wave management OFF (no pending order: nothing to open)
        var exception = Assert.Single(s.W.Stored(WaveCollections.Exceptions), e => e["WaveId"].ToString() == Id(wave));
        return (s, wave, orders, exception, draft);
    }

    /// <summary>AC-15 (k): in a closed warehouse "move to the next wave" is 422 <c>WAVE_SETTINGS_REQUIRED</c> BEFORE anything is withdrawn.</summary>
    [Fact]
    public async Task AC15_k_in_a_closed_warehouse_a_move_is_422_and_the_order_is_not_withdrawn()
    {
        var (s, wave, orders, exception, draft) = await ClosedAsync();
        var calls = s.Calls.Count;

        var byDefault = s.SendAsync(new ResolveWaveExceptionCommand(Guid.Parse(exception["_id"].ToString()!), "MoveToNextWave", null, Why, NewKey(), 1));
        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), await CodeAsync(byDefault));
        var named = s.SendAsync(new ResolveWaveExceptionCommand(Guid.Parse(exception["_id"].ToString()!), "MoveToNextWave", Id(draft), Why, NewKey(), 1));
        Assert.Equal((422, "WAVE_SETTINGS_REQUIRED"), await CodeAsync(named));

        Assert.Equal(calls, s.Calls.Count);                                                     // MOD-0178's port was not called
        Assert.Equal(("Issued", true), (Member(s, wave, orders[0])["State"].AsString, Member(s, wave, orders[0])["Active"].AsBoolean));
        Assert.Equal("Open", Assert.Single(s.Tasks(orders[0]))["Status"].AsString);
        Assert.Equal(("Open", 1), (s.W.Stored(WaveCollections.Exceptions).Single(e => e["_id"] == exception["_id"])["Status"].AsString, exception["Version"].AsInt32));
        Assert.Empty(s.Members(draft));
        Assert.Equal((0, 0), s.Central("ResolveWaveExceptionCommand"));
    }

    /// <summary>
    /// AC-15 (k) / pack §8.9 last rule: in a closed warehouse the recall (and "remove the order") still work; the withdrawn order is Deferred
    /// and the NEXT pending-order round — the production method — opens its tasks without a wave. It does not stay stuck.
    /// </summary>
    [Fact]
    public async Task AC15_k_in_a_closed_warehouse_a_recalled_order_gets_its_tasks_without_a_wave_in_the_next_round()
    {
        var (s, wave, orders, exception, _) = await ClosedAsync();

        var removed = await s.SendAsync(new ResolveWaveExceptionCommand(Guid.Parse(exception["_id"].ToString()!), "RemoveOrder", null, Why, NewKey(), 1));
        Assert.Equal(200, removed.Status);
        var recalled = await s.SendAsync(new RecallWaveRemainingCommand(Guid.Parse(Id(wave)), Why, NewKey(), s.StoredWave(wave)["Version"].AsInt32));
        Assert.Equal(200, recalled.Status);
        Assert.Equal(orders[1].ToString("D"), Assert.Single(recalled.Body.GetProperty("withdrawn").EnumerateArray()).GetProperty("outboundId").GetString());

        Assert.All(orders, o => Assert.Equal(("Withdrawn", "Deferred"), (Member(s, wave, o)["State"].AsString, s.IssuanceState(o))));
        Assert.All(orders, o => Assert.All(s.Tasks(o), t => Assert.Equal("Cancelled", t["Status"].AsString)));

        Assert.True(await s.PendingRoundAsync() >= 1);                                          // the production pending-order round

        foreach (var order in orders)
        {
            Assert.Equal("Issued", s.IssuanceState(order));
            var open = Assert.Single(s.Tasks(order), t => t["Status"].AsString == "Open");
            Assert.False(open.Contains("WaveRef"));                                             // a task without a wave
            Assert.True(s.Stored(order)["PickIssuance"].AsBsonDocument.GetValue("WaveId", BsonNull.Value).IsBsonNull);
        }

        Assert.Equal(0, await s.PendingRoundAsync());                                           // nothing is left pending
        Assert.Equal(1, await s.ReconcileAsync());                                              // every order withdrawn → the wave ends partial
        Assert.Equal("PartiallyCompleted", s.StoredWave(wave)["Status"].AsString);
    }

    // ── AC-15 (r): two loops ───────────────────────────────────────────────────────────────────────────────

    /// <summary>The host's scopes with the maintenance scan narrowed to one tenant (the suite shares one database).</summary>
    private sealed class TenantScopes(IServiceScopeFactory inner, Guid tenant) : IServiceScopeFactory
    {
        public IServiceScope CreateScope() => new Scope(inner.CreateScope(), tenant);

        private sealed class Scope(IServiceScope inner, Guid tenant) : IServiceScope, IServiceProvider
        {
            public IServiceProvider ServiceProvider => this;

            public object? GetService(Type serviceType)
                => serviceType == typeof(IWaveMaintenanceScan)
                    ? new TenantScan(inner.ServiceProvider.GetRequiredService<IWaveMaintenanceScan>(), tenant)
                    : inner.ServiceProvider.GetService(serviceType);

            public void Dispose() => inner.Dispose();
        }

        private sealed class TenantScan(IWaveMaintenanceScan inner, Guid tenant) : IWaveMaintenanceScan
        {
            public Task<IReadOnlyList<WaveMaintenanceRow>> ExpiredReleasesAsync(DateTimeOffset now, int limit, IReadOnlyCollection<Guid>? onlyTenants = null,
                CancellationToken cancellationToken = default) => inner.ExpiredReleasesAsync(now, limit, [tenant], cancellationToken);

            public Task<IReadOnlyList<WaveClosedWarehouseRow>> ClosedWarehousesAsync(IReadOnlyCollection<Guid>? onlyTenants = null, CancellationToken cancellationToken = default)
                => inner.ClosedWarehousesAsync([tenant], cancellationToken);

            public Task<IReadOnlyList<WaveMaintenanceRow>> OpenWavesAsync(IReadOnlyCollection<Guid>? onlyTenants = null, CancellationToken cancellationToken = default)
                => inner.OpenWavesAsync([tenant], cancellationToken);
        }
    }

    /// <summary>
    /// AC-15 (r): the PRODUCTION <c>WaveMaintenanceHostedService</c> runs with BOTH loops (1 s each). The pending-order loop is held inside a
    /// MOD-0178 call; only AFTER it is held do the tasks of wave W5 become terminal — and the reconcile loop still completes W5 within
    /// 10 seconds. One loop doing both rounds in turn (S-15bb) would sit in the held call and W5 would stay Picking.
    /// </summary>
    [Fact]
    public async Task AC15_r_the_reconcile_loop_runs_while_the_pending_order_loop_is_held_in_a_MOD_0178_call()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var order = await s.OutboundAsync();
        var wave = await s.WaveWithAsync(order);                                                // W5
        await s.ReleasedAsync(wave);
        await s.CloseAsync();
        var pending = await s.PendingAsync();                                                   // a pending order in the closed warehouse
        var held = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            held.TrySetResult();
            await release.Task;
            return await work();
        };

        // the production options (their defaults) with both loops ON at one second each
        var both = new WaveOptions { MaintenanceEnabled = true, ReconcileSeconds = 1, PendingReleaseSeconds = 1 };
        var service = new WaveMaintenanceHostedService(new TenantScopes(_factory.Services.GetRequiredService<IServiceScopeFactory>(), s.Tenant), Options.Create(both),
            _factory.Services.GetRequiredService<WaveTime>(), _factory.Services.GetRequiredService<ILogger<WaveMaintenanceHostedService>>());
        await service.StartAsync(CancellationToken.None);
        try
        {
            await held.Task.WaitAsync(TimeSpan.FromSeconds(20));                                // the pending-order loop is inside MOD-0178's call
            Assert.Equal("Deferred", s.IssuanceState(pending));
            Assert.Contains(s.StoredWave(wave)["Status"].AsString, new[] { "Released", "Picking" });

            await s.Flow.PickAllAsync(order.ToString("D"));                                     // only NOW can W5 be completed

            var deadline = DateTime.UtcNow.AddSeconds(10);
            while (s.StoredWave(wave)["Status"].AsString != "Completed" && DateTime.UtcNow < deadline) await Task.Delay(100);
            Assert.Equal("Completed", s.StoredWave(wave)["Status"].AsString);                   // by the reconcile loop, within 10 s
            Assert.Equal("Deferred", s.IssuanceState(pending));                                 // … while the other loop is still held

            release.TrySetResult();                                                             // the held call goes on and opens the order's tasks
            deadline = DateTime.UtcNow.AddSeconds(10);
            while (s.IssuanceState(pending) != "Issued" && DateTime.UtcNow < deadline) await Task.Delay(100);
            Assert.Equal("Issued", s.IssuanceState(pending));
        }
        finally
        {
            release.TrySetResult();
            _factory.AroundIssuance.TryRemove(s.Tenant, out _);
            await service.StopAsync(CancellationToken.None);
        }
    }
}
