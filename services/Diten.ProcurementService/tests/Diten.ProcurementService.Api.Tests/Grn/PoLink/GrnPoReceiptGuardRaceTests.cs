using Diten.ProcurementService.Api.Tests.Grn.Fu01;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Diten.Shared.Core;
using MongoDB.Driver;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Grn.PoLink.PoLinkHarness;

namespace Diten.ProcurementService.Api.Tests.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 AC-P9 — the receipt guard of an order (§8 (e), CT önerisi) on the test replica set: concurrent receipts of
/// the remaining quantity (with and without a guard document), the duplicate guard key and a WriteConflict mapped to 409,
/// the same Idempotency-Key racing itself (replay, not 409), the F-4 re-read before the order rules' 422, the guard per company.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnPoReceiptGuardRaceTests(ProcurementMongoReplicaSet mongo) : PoLinkMongoTestBase(mongo)
{
    private const string Po = "PO-RACE";

    private static void AssertFailed(Response<GrnResponseDto> result, int status, string code)
    {
        Assert.Equal(status, result.StatusCode);
        Assert.Contains(code, result.Errors);
    }

    /// <summary>Both requests read the guard version and the count, then write at the same moment.</summary>
    private static (PoLinkHarness A, PoLinkHarness B) Paired(PoLinkHarness a, PoLinkHarness b)
    {
        var arrived = 0;
        var both = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Func<Task> barrier = async () =>
        {
            if (Interlocked.Increment(ref arrived) == 2)
            {
                both.SetResult();
            }

            await both.Task;
        };
        a.Repository.BeforeGuardedDraft = barrier;
        b.Repository.BeforeGuardedDraft = barrier;
        return (a, b);
    }

    private async Task AssertOneWinner(Response<GrnResponseDto> ra, Response<GrnResponseDto> rb, string keyA, string keyB, int movementsBefore)
    {
        var results = new[] { (R: ra, Key: keyA), (R: rb, Key: keyB) };
        var winner = Assert.Single(results, x => x.R.StatusCode == 201);
        var loser = Assert.Single(results, x => x.R.StatusCode != 201);
        AssertFailed(loser.R, 409, GrnPoLinkErrorCodes.Conflict);
        Assert.NotNull(await H.Stored(winner.Key));
        Assert.Null(await H.Stored(loser.Key));                                // no Draft for the loser
        Assert.Equal(movementsBefore + 1, Upstream.Movements.Count);           // the loser made no stock call
        Assert.DoesNotContain(Upstream.Movements, c => c.IdempotencyKey!.StartsWith(loser.Key + "#", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ACP9_two_receipts_of_the_whole_remaining_quantity_at_once_one_201_the_other_409_without_draft_or_stock_call()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "1"))).StatusCode);   // the guard document exists
        var movements = Upstream.Movements.Count;
        var (a, b) = Paired(Harness(), Harness());

        var results = await Task.WhenAll(a.Record("k-a", Po, Line("1", "9")), b.Record("k-b", Po, Line("1", "9")));

        await AssertOneWinner(results[0], results[1], "k-a", "k-b", movements);
        Assert.Equal(10m, (await H.StoredAll()).Where(r => r.Status == GrnStatus.Posted).SelectMany(r => r.Lines).Sum(l => decimal.Parse(l.Quantity, System.Globalization.CultureInfo.InvariantCulture)));
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP9_two_first_receipts_of_an_order_without_a_guard_document_one_201_the_other_409_not_500()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        var (a, b) = Paired(Harness(), Harness());

        var results = await Task.WhenAll(a.Record("k-a", Po, Line("1", "10")), b.Record("k-b", Po, Line("1", "10")));

        await AssertOneWinner(results[0], results[1], "k-a", "k-b", 0);
        Assert.Equal(1, (await H.Guard(Po))!.Version);
    }

    [Fact]
    public async Task ACP9_the_guard_inserted_by_another_request_after_the_first_read_is_a_duplicate_key_mapped_to_409()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeGuardedDraft = () => H.Guards.InsertOneAsync(new GrnPoReceiptGuard
        {
            Id = GrnPoReceiptGuard.IdOf(Tenant, LeA, Po), TenantId = Tenant, LegalEntityId = LeA, PoId = Po, Version = 1, UpdatedAt = DateTimeOffset.UtcNow
        });

        var result = await H.Record("k-1", Po, Line("1", "4"));

        AssertFailed(result, 409, GrnPoLinkErrorCodes.Conflict);
        Assert.Null(await H.Stored("k-1"));
        Assert.Empty(Upstream.Movements);
    }

    [Fact]
    public async Task ACP9_the_guard_version_changed_between_the_read_and_the_write_is_409()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "1"))).StatusCode);
        var movements = Upstream.Movements.Count;
        H.Repository.BeforeGuardedDraft = () => H.Guards.UpdateOneAsync(x => x.Id == GrnPoReceiptGuard.IdOf(Tenant, LeA, Po),
            Builders<GrnPoReceiptGuard>.Update.Inc(x => x.Version, 1));

        AssertFailed(await H.Record("k-1", Po, Line("1", "4")), 409, GrnPoLinkErrorCodes.Conflict);
        Assert.Null(await H.Stored("k-1"));
        Assert.Equal(movements, Upstream.Movements.Count);
    }

    [Fact]
    public async Task ACP9_a_write_conflict_on_the_guard_while_another_transaction_holds_it_is_409()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "1"))).StatusCode);
        var movements = Upstream.Movements.Count;

        using var other = await Mongo.Client.StartSessionAsync();
        Task? commit = null;
        H.Repository.BeforeGuardedDraft = async () =>
        {
            // another transaction writes the guard and stays open while this request writes it (WriteConflict, code 112)
            other.StartTransaction();
            await H.Guards.UpdateOneAsync(other, x => x.Id == GrnPoReceiptGuard.IdOf(Tenant, LeA, Po), Builders<GrnPoReceiptGuard>.Update.Inc(x => x.Version, 1));
            commit = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromMilliseconds(700));
                await other.CommitTransactionAsync();
            });
        };

        var result = await H.Record("k-1", Po, Line("1", "4"));
        await commit!;

        AssertFailed(result, 409, GrnPoLinkErrorCodes.Conflict);
        Assert.Null(await H.Stored("k-1"));
        Assert.Equal(movements, Upstream.Movements.Count);
    }

    [Fact]
    public async Task ACP9_the_guard_is_per_company_another_company_with_the_same_poId_does_not_share_it()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedOrderFor(Tenant, LeB, Po, PoStatus.Approved, OrderLine("1", "10"));
        var b = Harness(LeB);

        Assert.Equal(201, (await H.Record("k-a", Po, Line("1", "10"))).StatusCode);
        Upstream.Locations[Location] = new FakeUpstream.Location("Active", true, LeB, Warehouse);   // the bin of company B now
        Assert.Equal(201, (await b.Record("k-b", Po, Line("1", "10"))).StatusCode);   // LeA's full delivery does not count for LeB

        Assert.Equal(1, (await H.Guard(Po))!.Version);
        Assert.Equal(1, (await b.Guard(Po))!.Version);
        Assert.Equal(2, await H.Guards.CountDocumentsAsync(x => x.PoId == Po));
    }

    // ── the same Idempotency-Key racing itself (Revizyon 7 F-2, Revizyon 8 F-4) ───────────────────────────────────

    [Fact]
    public async Task ACP9_the_same_key_twice_at_once_the_guard_loser_re_reads_by_key_and_gets_the_replay_not_409()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        var a = Harness();
        var b = Harness();
        var bAtWrite = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var aDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        b.Repository.BeforeGuardedDraft = async () =>
        {
            bAtWrite.SetResult();
            await aDone.Task;                                                   // B read the same guard version as A
        };

        var bTask = b.Record("k-same", Po, Line("1", "10"));
        await bAtWrite.Task;
        var ra = await a.Record("k-same", Po, Line("1", "10"));
        aDone.SetResult();
        var rb = await bTask;

        Assert.Equal(201, ra.StatusCode);
        Assert.Equal(201, rb.StatusCode);
        Assert.Equal(ra.Data!.GrnId, rb.Data!.GrnId);
        Assert.Single(await H.StoredAll());
        Assert.Single(Upstream.Movements);
    }

    [Fact]
    public async Task ACP9_the_same_key_guard_loser_whose_re_read_finds_nothing_is_409_CONFLICT()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        var a = Harness();
        var b = Harness();
        var bAtWrite = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var aDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        b.Repository.BeforeGuardedDraft = async () =>
        {
            bAtWrite.SetResult();
            await aDone.Task;
        };
        b.Repository.HideKeyRead = n => n == 2;                                 // the re-read after the guard conflict

        var bTask = b.Record("k-same", Po, Line("1", "10"));
        await bAtWrite.Task;
        Assert.Equal(201, (await a.Record("k-same", Po, Line("1", "10"))).StatusCode);
        aDone.SetResult();

        AssertFailed(await bTask, 409, GrnPoLinkErrorCodes.Conflict);
        Assert.Single(Upstream.Movements);
    }

    [Theory]
    [InlineData(false)]   // the first request leaves the line full → PO_QUANTITY_EXCEEDED path
    [InlineData(true)]    // the first request makes the order Received → PO_NOT_RECEIVABLE path
    public async Task ACP9_F4_the_same_key_waiting_after_step_2_re_reads_by_key_before_the_order_rule_422_and_gets_the_replay(bool orderBecomesReceived)
    {
        if (orderBecomesReceived)
        {
            await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        }
        else
        {
            await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));
        }

        var a = Harness();
        var b = Harness();
        var bAfterStep2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var aDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        b.Repository.AfterKeyRead = async n =>
        {
            if (n == 1)
            {
                bAfterStep2.SetResult();
                await aDone.Task;
            }
        };

        var bTask = b.Record("k-same", Po, Line("1", "10"));
        await bAfterStep2.Task;
        var ra = await a.Record("k-same", Po, Line("1", "10"));
        aDone.SetResult();
        var rb = await bTask;

        Assert.Equal(201, ra.StatusCode);
        Assert.Equal(201, rb.StatusCode);
        Assert.Equal(ra.Data!.GrnId, rb.Data!.GrnId);
        Assert.Equal(orderBecomesReceived ? PoStatus.Received : PoStatus.PartiallyReceived, (await H.Order(Po)).Status);
        Assert.Single(await H.StoredAll());
        Assert.Single(Upstream.Movements);
        Assert.Equal(0, b.Repository.GuardedDrafts);                            // B stopped at the rule and replayed
    }

    [Fact]
    public async Task ACP9_F4_when_the_one_re_read_finds_nothing_the_order_rule_answers_422()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));
        var a = Harness();
        var b = Harness();
        var bAfterStep2 = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var aDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        b.Repository.AfterKeyRead = async n =>
        {
            if (n == 1)
            {
                bAfterStep2.SetResult();
                await aDone.Task;
            }
        };
        b.Repository.HideKeyRead = n => n == 2;

        var bTask = b.Record("k-same", Po, Line("1", "10"));
        await bAfterStep2.Task;
        Assert.Equal(201, (await a.Record("k-same", Po, Line("1", "10"))).StatusCode);
        aDone.SetResult();

        AssertFailed(await bTask, 422, GrnPoLinkErrorCodes.PoQuantityExceeded);
    }
}
