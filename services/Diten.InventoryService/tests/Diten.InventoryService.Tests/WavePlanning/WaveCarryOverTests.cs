using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.Architecture;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-2 — what the slice carries over from DL-1 (WP-0180-DL2 §1.3): D-2 (a membership close is conditional on the state AND the
/// version read), (b) the setting stream's seq under concurrent writers, plus AC-19's one-construction rule and AC-15 (j2).
/// </summary>
[Collection("wave-pending-release")]
public sealed class WaveCarryOverTests : IClassFixture<WaveApiFactory>
{
    private readonly WaveApiFactory _factory;

    public WaveCarryOverTests(WaveApiFactory factory) => _factory = factory;

    private void BumpVersion(BsonDocument membership)
        => _factory.Collection(WaveCollections.Orders).UpdateOne(new BsonDocument("_id", membership["_id"]), new BsonDocument("$inc", new BsonDocument("Version", 1)));

    /// <summary>S-D2: drop the version condition of the membership close → the stale close below is written.</summary>
    [Fact]
    public async Task D2_a_membership_close_needs_the_state_and_the_version_that_were_read()
    {
        var s = await WaveScenario.ManagedAsync(_factory);
        var wave = await s.AddedAsync(await s.CreatedAsync(), s.SeedOutbound());
        var member = s.Orders(Id(wave)).Single();
        var id = Guid.Parse(member["_id"].AsString);
        var read = member["Version"].AsInt32;
        BumpVersion(member);                                                                  // another writer touched it; it is still Planned

        async Task<bool> CloseAsync(int version) => await s.WithRepositoryAsync(async repository =>
        {
            var closed = false;
            await repository.InTransactionAsync(async (session, ct) =>
            {
                closed = await session.CloseOrderAsync(id, version, WaveOrderState.Planned, WaveOrderState.Removed, "test", s.User, DateTimeOffset.UtcNow, ct);
                return new WaveWriteOutcome(0, id);
            });
            return closed;
        });

        Assert.False(await CloseAsync(read));
        Assert.Equal("Planned", s.Orders(Id(wave)).Single()["State"].AsString);
        Assert.True(await CloseAsync(read + 1));
        Assert.False(await CloseAsync(read + 2));                                             // the state condition: it is Removed now
        Assert.Equal(("Removed", false), (s.Orders(Id(wave)).Single()["State"].AsString, s.Orders(Id(wave)).Single()["Active"].AsBoolean));
    }

    /// <summary>D-2 at the command: a remove / cancel whose membership changed after it was read writes NOTHING (409), one event at most.</summary>
    [Fact]
    public async Task D2_a_remove_whose_membership_changed_after_the_read_is_a_conflict_and_writes_nothing()
    {
        var s = await WaveScenario.ManagedAsync(_factory);
        var outbound = s.SeedOutbound();
        var wave = await s.AddedAsync(await s.CreatedAsync(), outbound);
        var armed = true;
        _factory.BeforeWaveTransaction[s.Tenant] = () =>
        {
            if (armed)
            {
                armed = false;
                BumpVersion(s.Orders(Id(wave)).Single());                                     // between the command's read and its transaction
            }

            return Task.CompletedTask;
        };

        var code = await ErrorCode(s.RemoveAsync(Id(wave), [outbound], ETag(wave)), 409);
        _factory.BeforeWaveTransaction.TryRemove(s.Tenant, out _);

        Assert.Equal("WAVE_CONFLICT", code);
        Assert.Equal(("Planned", true), (s.Orders(Id(wave)).Single()["State"].AsString, s.Orders(Id(wave)).Single()["Active"].AsBoolean));
        Assert.Equal(wave.GetProperty("version").GetInt32(), s.StoredWave(Id(wave))["Version"].AsInt32);
        Assert.DoesNotContain("OrdersRemoved", s.Events(Id(wave)).Select(e => e["Kind"].AsString));

        var removed = await Expect(s.RemoveAsync(Id(wave), [outbound], ETag(wave)), 200);     // read again: it goes through, once
        Assert.Equal("Removed", removed.GetProperty("orders")[0].GetProperty("outcome").GetString());
        Assert.Single(s.Events(Id(wave)), e => e["Kind"].AsString == "OrdersRemoved");
    }

    /// <summary>
    /// §1.3 (b): rounds and setting writes add rows to ONE setting stream at the same time — every seq is taken from the stored record
    /// inside its transaction, so the stream is gapless and unique and the stored EventSeq is the last row's.
    /// </summary>
    [Fact]
    public async Task The_setting_streams_seq_is_gapless_and_unique_under_concurrent_writers()
    {
        var s = await WaveScenario.ManagedAsync(_factory);
        var settingsId = Guid.Parse(s.Stored(WaveCollections.Settings).Single()["_id"].AsString);
        using var start = new ManualResetEventSlim(false);

        var writers = Enumerable.Range(0, 8).Select(i => Task.Run(async () =>
        {
            start.Wait();
            await s.WithRepositoryAsync(async repository =>
            {
                await repository.InTransactionAsync(async (session, ct) =>
                {
                    var last = await session.TakeSettingsEventSeqAsync(settingsId, 2, ct);
                    await session.InsertEventsAsync(
                    [
                        Row(settingsId, last - 1, WaveEventKind.PendingOrdersIssued), Row(settingsId, last, WaveEventKind.PendingOrdersStuckChanged)
                    ], ct);
                    return new WaveWriteOutcome(0, settingsId);
                });
                return true;
            });
        })).ToList();
        start.Set();
        await Task.WhenAll(writers);

        var seqs = s.Events(settingsId.ToString("D")).Select(e => e["Seq"].AsInt32).ToList();
        Assert.Equal(Enumerable.Range(1, 17), seqs);                                          // the SettingsUpdated of the fixture + 8 × 2
        Assert.Equal(17, s.Stored(WaveCollections.Settings).Single()["EventSeq"].AsInt32);
    }

    private static Diten.InventoryService.Domain.WavePlanning.Entities.WaveEvent Row(Guid stream, int seq, WaveEventKind kind) => new()
    {
        Id = Guid.NewGuid(), CreatedAt = DateTimeOffset.UtcNow, WaveId = stream, Stream = WaveEventStream.Settings, Seq = seq, Kind = kind, System = true,
        At = DateTimeOffset.UtcNow, CorrelationId = Guid.NewGuid()
    };

    /// <summary>
    /// AC-19 (S-19b): MOD-0178's deferred issuance builds no task of its own — it calls the SAME factory the allocation calls
    /// (pack §5.1 X-3 a), and nothing but that factory constructs an outbound's pick task.
    /// </summary>
    [Fact]
    public void AC19_the_issuance_service_and_the_allocation_build_pick_tasks_through_the_one_factory()
    {
        var folder = Path.Combine(RepoPaths.ServiceRoot, "src", "Diten.InventoryService.Application", "Features", "OutboundShipments", "Services");
        string Code(string file) => SourceScan.WithoutComments(File.ReadAllText(Path.Combine(folder, file)));
        var construction = new Regex(@"new\s+WarehouseTask\s*(\(\s*\))?\s*\{|new\s*\(\s*\)\s*\{\s*Id\s*=\s*Guid\.NewGuid\(\)\s*,\s*CreatedAt\s*=\s*now\s*,\s*Version\s*=\s*1\s*,\s*Number");

        foreach (var file in new[] { "WavePickIssuanceService.cs", "OutboundAllocationService.cs" })
        {
            var code = Code(file);
            Assert.DoesNotMatch(construction, code);
            Assert.Contains("OutboundPickTaskFactory.PickTask(", code, StringComparison.Ordinal);
            Assert.Contains("OutboundPickTaskFactory.TaskCreated(", code, StringComparison.Ordinal);
        }

        Assert.Matches(construction, Code("OutboundPickTaskFactory.cs"));
    }

    /// <summary>
    /// AC-15 (j2): the first round and a maintenance round reach MOD-0178 for the SAME order at the same time → one task set, one
    /// <c>PickTasksIssued</c>, the loser gets the winner's tasks (S-15f: drop the Deferred / version condition of the outbound write).
    /// </summary>
    [Fact]
    public async Task AC15_j2_two_rounds_racing_for_one_order_open_one_task_set_and_the_loser_replays()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var o8 = await s.OutboundAsync(40);
        var arrived = 0;
        var both = new TaskCompletionSource();
        var results = new System.Collections.Concurrent.ConcurrentBag<Diten.InventoryService.Application.Features.Warehouse.Ports.WaveIssueResult>();
        _factory.AroundIssuance[s.Tenant] = async (_, work) =>
        {
            if (Interlocked.Increment(ref arrived) == 2) both.TrySetResult();
            await Task.WhenAny(both.Task, Task.Delay(TimeSpan.FromSeconds(20)));              // both calls enter MOD-0178 together
            var result = await work();
            results.Add(result);
            return result;
        };

        var closing = Task.Run(() => s.CloseAsync());                                         // C1, then the first round's call waits at the barrier
        while (Volatile.Read(ref arrived) < 1) await Task.Delay(20);
        var round = Task.Run(() => s.PendingRoundAsync());
        await Task.WhenAll(closing, round);
        s.Unpoison();

        Assert.Equal(2, results.Count);
        Assert.All(results, r => Assert.True(r.Issued));
        Assert.Single(results, r => r.Replay);                                                // the loser answered the winner's tasks
        Assert.Equal(results.First().TaskIds.Order(), results.Last().TaskIds.Order());
        Assert.Equal(2, s.Tasks(o8).Count);                                                    // its planned picks, once
        Assert.Single(s.OutboundEvents(o8), e => e["Kind"].AsString == "PickTasksIssued");
        Assert.Single(s.SettingsEvents(), e => e["Kind"].AsString == "PendingOrdersIssued"); // only the winner reports an opening
    }
}
