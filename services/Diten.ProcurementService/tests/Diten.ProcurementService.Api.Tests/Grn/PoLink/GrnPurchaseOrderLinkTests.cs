using Diten.ProcurementService.Api.Tests.Grn.Fu01;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Diten.Shared.Core;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Grn.PoLink.PoLinkHarness;

namespace Diten.ProcurementService.Api.Tests.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 (sipariş bağı) on the PRODUCTION repositories over the test replica set: AC-P1 (status gate), AC-P2 (line
/// match and the order of codes), AC-P3 (order status from the Posted receipts), AC-P4 (one transaction; one re-read + retry;
/// write skew; version counting), AC-P8 (X-1 quantity rule), AC-P16 (cancel / receipt race) and AC-P15 (the FU01 transaction
/// wrapper rolls back the GRN with the order).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnPurchaseOrderLinkTests(ProcurementMongoReplicaSet mongo) : PoLinkMongoTestBase(mongo)
{
    private const string Po = "PO-0001";

    private static void AssertFailed(Response<GrnResponseDto> result, int status, string code)
    {
        Assert.Equal(status, result.StatusCode);
        Assert.Contains(code, result.Errors);
    }

    /// <summary>
    /// INVENTORY's answer to a REVERSAL (the fake answers DL-1's reverse envelope only when scripted, as in FU01's tests): one
    /// transaction per movement key — a repeated key gets the same one. The returned map is "one record per movement key".
    /// </summary>
    private System.Collections.Concurrent.ConcurrentDictionary<string, string> ScriptReversals()
    {
        var byKey = new System.Collections.Concurrent.ConcurrentDictionary<string, string>(StringComparer.Ordinal);
        Upstream.Script(c => c.IsReversal,
            c => FakeUpstream.Json(201, new System.Text.Json.Nodes.JsonObject { ["transactionId"] = byKey.GetOrAdd(c.IdempotencyKey!, _ => Guid.NewGuid().ToString("D")) }),
            times: 100);
        return byKey;
    }

    private async Task AssertNothingWritten(PurchaseOrder before, int callsBefore = 0, long receiptsBefore = 0)
    {
        Assert.Equal(receiptsBefore, await H.Grns.CountDocumentsAsync(x => x.TenantId == Tenant));
        Assert.Equal(callsBefore, Upstream.CallCount);
        var after = await H.Order(before.PoId);
        Assert.Equal(before.Version, after.Version);
        Assert.Equal(before.Status, after.Status);
    }

    // ── AC-P1: only an Approved or PartiallyReceived order takes a receipt ─────────────────────────────────────────

    [Theory]
    [InlineData(PoStatus.Draft)]
    [InlineData(PoStatus.Received)]
    [InlineData(PoStatus.Closed)]
    [InlineData(PoStatus.Cancelled)]
    public async Task ACP1_an_order_that_is_not_open_for_receipt_is_422_PO_NOT_RECEIVABLE_and_nothing_is_written(PoStatus status)
    {
        var order = await H.SeedOrder(Po, status);

        var result = await H.Record("k-1", Po, Line("1", "4"));

        AssertFailed(result, 422, GrnPoLinkErrorCodes.PoNotReceivable);
        await AssertNothingWritten(order);
        Assert.Null(await H.Guard(Po));
    }

    [Theory]
    [InlineData(PoStatus.Approved)]
    [InlineData(PoStatus.PartiallyReceived)]
    public async Task ACP1_an_approved_or_partially_received_order_takes_the_receipt(PoStatus status)
    {
        await H.SeedOrder(Po, status);

        var result = await H.Record("k-1", Po, Line("1", "4"));

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(GrnStatus.Posted, result.Data!.Status);
        Assert.Equal(PoStatus.PartiallyReceived, (await H.Order(Po)).Status);
    }

    // ── AC-P2: every line names a line of the order with the same item / SKU / unit ───────────────────────────────

    [Theory]
    [InlineData("no-po-line-id")]
    [InlineData("unknown-po-line-id")]
    [InlineData("line-of-another-order")]
    [InlineData("other-item")]
    [InlineData("other-sku")]
    [InlineData("other-unit")]
    public async Task ACP2_a_line_that_does_not_match_an_order_line_is_422_PO_LINE_MISMATCH_and_nothing_is_written(string variant)
    {
        var order = await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));
        await H.SeedOrder("PO-OTHER", PoStatus.Approved, OrderLine("7", "10"));
        var line = variant switch
        {
            "no-po-line-id" => Line(null, "1"),
            "unknown-po-line-id" => Line("9", "1"),
            "line-of-another-order" => Line("7", "1"),
            "other-item" => Line("1", "1", itemId: Item2),
            "other-sku" => Line("1", "1", skuId: Sku2),
            _ => Line("1", "1", uomId: "EA")
        };

        // one good line and the bad one: the whole request is refused
        var result = await H.Record("k-" + variant, Po, Line("2", "1", itemId: Item2), line);

        AssertFailed(result, 422, GrnPoLinkErrorCodes.PoLineMismatch);
        await AssertNothingWritten(order);
        Assert.Null(await H.Guard(Po));
    }

    [Fact]
    public async Task ACP2_matching_lines_are_201_and_an_order_line_without_a_sku_takes_any_sku()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2, skuId: null));

        var result = await H.Record("k-ok", Po, Line("1", "1"), Line("2", "1", itemId: Item2, skuId: Sku2));

        Assert.Equal(201, result.StatusCode);
    }

    [Fact]
    public async Task ACP2_order_of_codes_unknown_po_then_not_receivable_then_line_mismatch_and_unknown_item_first()
    {
        await H.SeedOrder(Po, PoStatus.Draft);

        // unknown order + a line that matches nothing → UNKNOWN_PO
        AssertFailed(await H.Record("k-a", "PO-NOPE", Line("9", "1")), 422, "UNKNOWN_PO");
        // Draft order + a line that matches nothing → PO_NOT_RECEIVABLE
        AssertFailed(await H.Record("k-b", Po, Line("9", "1")), 422, GrnPoLinkErrorCodes.PoNotReceivable);
        // unknown item + Draft order → UNKNOWN_ITEM
        AssertFailed(await H.Record("k-c", Po, Line("1", "1", itemId: "unknown-item")), 422, "UNKNOWN_ITEM");
        Assert.Equal(0, Upstream.CallCount);
    }

    // ── AC-P3: the order's status follows its Posted receipts ────────────────────────────────────────────────────

    [Fact]
    public async Task ACP3_partial_full_and_reversed_receipts_move_the_order_between_PartiallyReceived_Received_and_Approved()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));

        var first = await H.Record("k-1", Po, Line("1", "4"));
        Assert.Equal(201, first.StatusCode);
        Assert.Equal(PoStatus.PartiallyReceived, (await H.Order(Po)).Status);

        var second = await H.Record("k-2", Po, Line("1", "6"), Line("2", "5", itemId: Item2));
        Assert.Equal(201, second.StatusCode);
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);

        ScriptReversals();
        Assert.Equal(200, (await H.Reverse(second.Data!.GrnId, "rev-2")).StatusCode);
        Assert.Equal(PoStatus.PartiallyReceived, (await H.Order(Po)).Status);

        Assert.Equal(200, (await H.Reverse(first.Data!.GrnId, "rev-1")).StatusCode);
        Assert.Equal(PoStatus.Approved, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP3_reversed_deleted_and_not_started_receipts_are_not_counted_and_full_delivery_is_Received_with_greater_or_equal()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedReceipt(Po, GrnStatus.Reversed, GrnPostingState.Completed, ("1", "10"));
        var deleted = await H.SeedReceipt(Po, GrnStatus.Posted, GrnPostingState.Completed, ("1", "10"));
        await H.Grns.UpdateOneAsync(x => x.Id == deleted.Id, Builders<GoodsReceipt>.Update.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));
        await H.SeedReceipt(Po, GrnStatus.Draft, GrnPostingState.NotStarted, ("1", "9"));

        Assert.Equal(201, (await H.Record("k-1", Po, Line("1", "4"))).StatusCode);
        Assert.Equal(PoStatus.PartiallyReceived, (await H.Order(Po)).Status);

        // 4 + 6 = 10 = ordered → Received (≥, not >)
        Assert.Equal(201, (await H.Record("k-2", Po, Line("1", "6"))).StatusCode);
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
    }

    // ── AC-P4: the order is written in the GRN's final transaction ────────────────────────────────────────────────

    [Fact]
    public async Task ACP4_order_write_dropped_twice_leaves_the_grn_uncertain_without_audit_and_the_same_key_completes_without_a_second_movement()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeOrderSave = n => n <= 2 ? H.BumpOrderVersion(Po) : Task.CompletedTask;

        var failed = await H.Record("k-1", Po, Line("1", "4"));

        AssertFailed(failed, 503, GrnErrorCodes.PostingUncertain);
        var stored = (await H.Stored("k-1"))!;
        Assert.Equal(GrnStatus.Draft, stored.Status);
        Assert.Equal(GrnPostingState.Uncertain, stored.PostingState);
        Assert.Empty(stored.EmittedEvents);
        Assert.Equal(PoStatus.Approved, (await H.Order(Po)).Status);
        Assert.Single(Upstream.Movements);

        H.Repository.BeforeOrderSave = null;
        var again = await H.Record("k-1", Po, Line("1", "4"));

        Assert.Equal(201, again.StatusCode);
        Assert.Single(Upstream.Ledger);                                       // the movement was replayed, not posted twice
        Assert.Equal(PoStatus.PartiallyReceived, (await H.Order(Po)).Status);
        Assert.Equal(GrnStatus.Posted, (await H.Stored("k-1"))!.Status);
    }

    [Fact]
    public async Task ACP4_a_single_order_version_conflict_is_read_again_and_retried_201_not_503()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeOrderSave = n => n == 1 ? H.BumpOrderVersion(Po) : Task.CompletedTask;

        var result = await H.Record("k-1", Po, Line("1", "10"));

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(2, H.Repository.OrderSaves);
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP4_reverse_order_write_dropped_twice_keeps_the_grn_posted_503_and_the_same_reverse_key_finishes_with_one_reversal()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        var posted = await H.Record("k-1", Po, Line("1", "10"));
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
        var saves = H.Repository.OrderSaves;
        var reversals = ScriptReversals();
        H.Repository.BeforeOrderSave = n => n <= saves + 2 ? H.BumpOrderVersion(Po) : Task.CompletedTask;

        var failed = await H.Reverse(posted.Data!.GrnId, "rev-1");

        AssertFailed(failed, 503, GrnErrorCodes.PostingUncertain);
        var stored = (await H.Stored("k-1"))!;
        Assert.Equal(GrnStatus.Posted, stored.Status);
        Assert.Null(stored.ClaimToken);                                       // the lease was given back
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);

        H.Repository.BeforeOrderSave = null;
        var again = await H.Reverse(posted.Data.GrnId, "rev-1");

        Assert.Equal(200, again.StatusCode);
        Assert.Equal(GrnStatus.Reversed, (await H.Stored("k-1"))!.Status);
        Assert.Single(reversals);                                             // one REVERSAL per movement key ("rev-1#0")
        Assert.Equal(2, Upstream.Movements.Count(c => c.IsReversal));         // the retry replayed the same key
        Assert.Equal(PoStatus.Approved, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP4_reverse_with_a_single_order_version_conflict_is_200()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        var posted = await H.Record("k-1", Po, Line("1", "10"));
        var saves = H.Repository.OrderSaves;
        ScriptReversals();
        H.Repository.BeforeOrderSave = n => n == saves + 1 ? H.BumpOrderVersion(Po) : Task.CompletedTask;

        Assert.Equal(200, (await H.Reverse(posted.Data!.GrnId, "rev-1")).StatusCode);
        Assert.Equal(PoStatus.Approved, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP4_write_skew_two_completions_computed_before_either_commits_end_Received_and_count_four_versions()
    {
        // line 10, 4 delivered before (PartiallyReceived)
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "4"))).StatusCode);
        var start = await H.Order(Po);
        Assert.Equal(PoStatus.PartiallyReceived, start.Status);

        var a = Harness();
        var b = Harness();
        var aComputed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var bComputed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var bDone = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var versionAfterGuards = 0;
        a.Repository.BeforeOrderSave = async n =>
        {
            if (n == 1)
            {
                aComputed.SetResult();
                await bDone.Task;                                             // A computed its status before B's commit …
            }
        };
        b.Repository.BeforeOrderSave = async n =>
        {
            if (n == 1)
            {
                versionAfterGuards = (await H.Order(Po)).Version;           // … and B computed before A's commit
                bComputed.SetResult();
            }
        };

        var aTask = a.Record("k-a", Po, Line("1", "3"));
        await aComputed.Task;
        var bResult = await b.Record("k-b", Po, Line("1", "3"));
        bDone.SetResult();
        var aResult = await aTask;

        Assert.True(bComputed.Task.IsCompleted);
        Assert.Equal(201, aResult.StatusCode);
        Assert.Equal(201, bResult.StatusCode);
        var end = await H.Order(Po);
        Assert.Equal(PoStatus.Received, end.Status);                          // 4 + 3 + 3 = 10: the loser's re-read counted the winner
        Assert.Equal(start.Version + 2, versionAfterGuards);                  // two lock + draft transactions
        Assert.Equal(start.Version + 4, end.Version);                         // + two completions (the loser's retry writes once)
    }

    [Fact]
    public async Task ACP4_version_is_counted_at_each_point_plus_one_at_lock_and_draft_plus_one_at_completion_even_when_status_stays()
    {
        await H.SeedOrder(Po, PoStatus.PartiallyReceived, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "2"))).StatusCode);
        var start = await H.Order(Po);
        Assert.Equal(PoStatus.PartiallyReceived, start.Status);

        var atCompletion = 0;
        H.Repository.BeforeOrderSave = async _ => atCompletion = (await H.Order(Po)).Version;
        Assert.Equal(201, (await H.Record("k-1", Po, Line("1", "2"))).StatusCode);

        var end = await H.Order(Po);
        Assert.Equal(start.Version + 1, atCompletion);                        // lock + draft transaction
        Assert.Equal(start.Version + 2, end.Version);                         // + completion
        Assert.Equal(PoStatus.PartiallyReceived, end.Status);                 // status unchanged, version still written
    }

    [Fact]
    public async Task ACP4_a_stored_draft_completed_by_posting_retry_adds_one_version()
    {
        // the Draft is in the store (its lock + draft transaction is behind it); only the completion runs
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeOrderSave = n => n <= 2 ? H.BumpOrderVersion(Po) : Task.CompletedTask;
        var stopped = await H.Record("k-1", Po, Line("1", "4"));
        AssertFailed(stopped, 503, GrnErrorCodes.PostingUncertain);
        H.Repository.BeforeOrderSave = null;
        var start = await H.Order(Po);

        var result = await H.Retry((await H.Stored("k-1"))!.GrnId);

        Assert.Equal(200, result.StatusCode);
        var end = await H.Order(Po);
        Assert.Equal(start.Version + 1, end.Version);
        Assert.Equal(PoStatus.PartiallyReceived, end.Status);
    }

    [Fact]
    public async Task ACP4_ACP15_the_order_write_failing_inside_the_transaction_rolls_back_the_grn_replace_written_before_it()
    {
        // AC-P15: FU01's InTransactionAsync has no catch — an exception thrown inside the callback (here: the order write takes
        // nothing, AFTER the GRN replace in the same callback) aborts the whole transaction; the GRN is not Posted.
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        GoodsReceipt? atSecondTry = null;
        H.Repository.BeforeOrderSave = async n =>
        {
            if (n == 2)
            {
                atSecondTry = await H.Stored("k-1");                         // after the first, failed transaction
            }

            await H.BumpOrderVersion(Po);
        };

        AssertFailed(await H.Record("k-1", Po, Line("1", "4")), 503, GrnErrorCodes.PostingUncertain);

        Assert.Equal(GrnStatus.Draft, atSecondTry!.Status);                   // the replace of the first try was rolled back
        Assert.NotEqual(GrnPostingState.Completed, atSecondTry.PostingState);
        Assert.Empty(atSecondTry.EmittedEvents);
    }

    [Fact]
    public async Task ACP4_an_order_closed_while_the_receipt_completes_is_not_written_and_the_receipt_completes()
    {
        // the stock has moved: the receipt finishes; a Closed order is not a status this rule writes (§8 (c))
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeOrderSave = n => n == 1 ? H.SetOrderStatus(Po, PoStatus.Closed) : Task.CompletedTask;
        var closedVersion = 0;

        var result = await H.Record("k-1", Po, Line("1", "4"));

        Assert.Equal(201, result.StatusCode);
        var order = await H.Order(Po);
        Assert.Equal(PoStatus.Closed, order.Status);
        closedVersion = order.Version;
        Assert.Equal(1, H.Repository.OrderSaves);                             // the retry found a Closed order and wrote the GRN alone
        Assert.Equal(closedVersion, (await H.Order(Po)).Version);
    }

    // ── AC-P8: X-1 — the accepted total never exceeds the ordered quantity ───────────────────────────────────────

    [Fact]
    public async Task ACP8_over_delivery_is_422_PO_QUANTITY_EXCEEDED_full_delivery_201_and_a_Received_order_422_PO_NOT_RECEIVABLE()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));
        Assert.Equal(201, (await H.Record("k-1", Po, Line("1", "10"))).StatusCode);
        var order = await H.Order(Po);
        var guard = (await H.Guard(Po))!.Version;
        var calls = Upstream.CallCount;

        AssertFailed(await H.Record("k-2", Po, Line("1", "1")), 422, GrnPoLinkErrorCodes.PoQuantityExceeded);
        await AssertNothingWritten(order, calls, 1);
        Assert.Equal(guard, (await H.Guard(Po))!.Version);

        Assert.Equal(201, (await H.Record("k-3", Po, Line("2", "5", itemId: Item2))).StatusCode);
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
        AssertFailed(await H.Record("k-4", Po, Line("2", "1", itemId: Item2)), 422, GrnPoLinkErrorCodes.PoNotReceivable);
    }

    [Fact]
    public async Task ACP8_the_same_order_line_twice_in_one_request_is_summed()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));

        AssertFailed(await H.Record("k-1", Po, Line("1", "6"), Line("1", "5")), 422, GrnPoLinkErrorCodes.PoQuantityExceeded);
        Assert.Equal(0, Upstream.CallCount);

        Assert.Equal(201, (await H.Record("k-2", Po, Line("1", "6"), Line("1", "4"))).StatusCode);
        Assert.Equal(PoStatus.Received, (await H.Order(Po)).Status);
    }

    [Fact]
    public async Task ACP8_a_reversal_opens_the_quantity_again()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"), OrderLine("2", "5", Item2));
        var full = await H.Record("k-1", Po, Line("1", "10"));
        AssertFailed(await H.Record("k-2", Po, Line("1", "10")), 422, GrnPoLinkErrorCodes.PoQuantityExceeded);

        ScriptReversals();
        Assert.Equal(200, (await H.Reverse(full.Data!.GrnId)).StatusCode);

        Assert.Equal(201, (await H.Record("k-3", Po, Line("1", "10"))).StatusCode);
    }

    [Theory]
    [InlineData(GrnPostingState.InProgress, true)]
    [InlineData(GrnPostingState.Uncertain, true)]
    [InlineData(GrnPostingState.NotStarted, false)]
    [InlineData(GrnPostingState.Compensated, false)]
    public async Task ACP8_a_draft_whose_stock_movement_started_is_counted(GrnPostingState state, bool counted)
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedReceipt(Po, GrnStatus.Draft, state, ("1", "8"));

        var result = await H.Record("k-1", Po, Line("1", "3"));

        if (counted)
        {
            AssertFailed(result, 422, GrnPoLinkErrorCodes.PoQuantityExceeded);
        }
        else
        {
            Assert.Equal(201, result.StatusCode);
        }
    }

    [Fact]
    public async Task ACP8_reversed_and_deleted_receipts_are_not_counted()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedReceipt(Po, GrnStatus.Reversed, GrnPostingState.Completed, ("1", "10"));
        var deleted = await H.SeedReceipt(Po, GrnStatus.Posted, GrnPostingState.Completed, ("1", "10"));
        await H.Grns.UpdateOneAsync(x => x.Id == deleted.Id, Builders<GoodsReceipt>.Update.Set(x => x.IsDeleted, true));

        Assert.Equal(201, (await H.Record("k-1", Po, Line("1", "10"))).StatusCode);
    }

    // ── AC-P16: cancel / close against a receipt ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACP16_i_order_cancelled_after_rule_a_passed_is_409_CONFLICT_no_draft_no_call_then_the_same_request_is_422()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        H.Repository.BeforeGuardRead = () => H.SetOrderStatus(Po, PoStatus.Cancelled);

        var raced = await H.Record("k-1", Po, Line("1", "4"));

        AssertFailed(raced, 409, GrnPoLinkErrorCodes.Conflict);
        Assert.Null(await H.Stored("k-1"));
        Assert.Empty(Upstream.Movements);                                     // no stock call (only the LOCATION read ran)
        Assert.Null(await H.Guard(Po));                                       // (iv) the guard is not written either

        AssertFailed(await H.Record("k-1", Po, Line("1", "4")), 422, GrnPoLinkErrorCodes.PoNotReceivable);
    }

    [Fact]
    public async Task ACP16_ii_iii_the_lock_and_draft_transaction_changes_only_the_orders_version_and_updatedAt_and_no_other_company_or_tenant()
    {
        var otherTenant = Guid.NewGuid();
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedOrderFor(Tenant, LeB, Po, PoStatus.Approved, OrderLine("1", "10"));
        await H.SeedOrderFor(otherTenant, LeA, Po, PoStatus.Approved, OrderLine("1", "10"));
        var raw = Database.GetCollection<BsonDocument>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);
        var before = await raw.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
        var versionBefore = (await H.Order(Po)).Version;

        List<BsonDocument>? atDraft = null;
        var versionAtDraft = 0;
        H.Repository.BeforeOrderSave = async _ =>
        {
            atDraft = await raw.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
            versionAtDraft = (await H.Order(Po)).Version;
        };
        Assert.Equal(201, (await H.Record("k-1", Po, Line("1", "4"))).StatusCode);

        // after the lock + draft transaction: this company's order has Version + 1 …
        Assert.Equal(versionBefore + 1, versionAtDraft);
        var changed = before.Where(d => !atDraft!.Single(x => x["_id"] == d["_id"]).Equals(d)).ToList();
        var mine = Assert.Single(changed);                                    // … and it is the only order document that changed
        var mineAtDraft = atDraft!.Single(x => x["_id"] == mine["_id"]);
        Assert.Equal(mine["Version"].AsInt32 + 1, mineAtDraft["Version"].AsInt32);
        foreach (var name in mine.Names.Where(n => n is not "Version" and not "UpdatedAt"))
        {
            Assert.Equal(mine[name], mineAtDraft[name]);                      // Status and everything else as it was
        }

        // the other company's and the other tenant's order with the same poId: never changed
        var after = await raw.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
        foreach (var other in before.Where(d => d["_id"] != mine["_id"]))
        {
            Assert.Equal(other, after.Single(d => d["_id"] == other["_id"]));
        }
    }

    [Fact]
    public async Task ACP16_iv_when_the_order_write_of_the_lock_transaction_fails_neither_guard_nor_draft_is_written()
    {
        await H.SeedOrder(Po, PoStatus.Approved, OrderLine("1", "10"));
        Assert.Equal(201, (await H.Record("k-0", Po, Line("1", "1"))).StatusCode);
        var guard = (await H.Guard(Po))!.Version;
        var movements = Upstream.Movements.Count;
        H.Repository.BeforeGuardedDraft = () => H.BumpOrderVersion(Po);

        AssertFailed(await H.Record("k-1", Po, Line("1", "1")), 409, GrnPoLinkErrorCodes.Conflict);

        Assert.Null(await H.Stored("k-1"));
        Assert.Equal(guard, (await H.Guard(Po))!.Version);
        Assert.Equal(movements, Upstream.Movements.Count);
    }
}
