using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Grn.Fu01.GrnHarness;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>
/// MOD-0142-FU01 DL-1 — the commands around the posting, on the PRODUCTION repository (real Mongo): retry from the record
/// (AC-31), manual resolution (AC-22), delete and bulk delete (AC-10) and the work pack's entry items WP-AC-1 (conditional
/// delete), WP-AC-3 (deleted in a race → 404 outside the key path), WP-AC-5 (bulk delete all-or-nothing), WP-AC-6.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnRetryResolveDeleteTests(ProcurementMongoReplicaSet mongo) : GrnMongoTestBase(mongo)
{
    private async Task<GoodsReceipt> Uncertain(string key, params Application.Features.Grn.GrnLineInput[] lines)
    {
        // the LAST line's movement is stored by INVENTORY but its answer is lost
        Upstream.ScriptAfterProcessing(c => c.IsReceipt && c.IdempotencyKey == $"{key}#a1#{Math.Max(lines.Length, 1) - 1}", _ => FakeUpstream.Error(503, null));
        var result = lines.Length == 0 ? await H.Record(key) : await H.Record(key, lines);
        Assert.Equal(503, result.StatusCode);
        return await H.Stored(key);
    }

    private async Task<GoodsReceipt> Compensated(string key)
    {
        Assert.Equal(422, (await H.Record(key, OneGoodOneRejected)).StatusCode);
        return await H.Stored(key);
    }

    private async Task<GoodsReceipt> Blocked(string key)
    {
        Upstream.Script(c => c.IsReversal && c.IdempotencyKey == $"{key}#a1#0#comp", _ => FakeUpstream.Error(422, "REVERSAL_QUALITY_RECORD_LOCKED", "QR-7"));
        Assert.Equal(409, (await H.Record(key, OneGoodOneRejected)).StatusCode);
        return await H.Stored(key);
    }

    // ── AC-31: retry from the record ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC31_a_uncertain_grn_is_finished_by_another_user_with_the_records_own_key_body_and_dates()
    {
        var draft = await Uncertain("k-retry", Line(), Line(itemId: Item2));
        var firstAttempt = Upstream.Movements.Where(m => m.IdempotencyKey == "k-retry#a1#1").ToList();     // line 0 was written; line 1 is open
        var before = Upstream.CallCount;

        // another user of the same company, with only the create permission's token; the form path would refuse them (fingerprint)
        var other = Harness(user: User2, token: "Bearer token-user-2");
        Assert.Equal(409, (await other.Record("k-retry", Line(), Line(itemId: Item2))).StatusCode);
        var result = await other.Retry(draft.GrnId);

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(GrnStatus.Posted, result.Data!.Status);
        var after = Upstream.Since(before);
        Assert.All(after, c => Assert.Equal("Bearer token-user-2", c.Authorization));       // the retrying user's token
        Assert.DoesNotContain(after, c => c.IsLocation);                                    // a continuation, not a new attempt
        var resent = after.Where(c => c.IsMovement).ToList();
        Assert.Equal(firstAttempt.Select(m => m.IdempotencyKey), resent.Select(m => m.IdempotencyKey));
        Assert.Equal(firstAttempt.Select(m => m.Body), resent.Select(m => m.Body));         // byte-identical to the first attempt's requests
        Assert.Equal(2, Upstream.Ledger.Count);                                             // one movement per line
        var stored = await H.Stored("k-retry");
        Assert.Equal(draft.ReceivedAt, stored.ReceivedAt);
        Assert.Equal(Upstream.Ledger.Select(m => m.TransactionId), stored.Lines.Select(l => l.InventoryTransactionId));
    }

    [Fact]
    public async Task AC31_a_pending_compensation_is_finished_with_its_own_date_and_then_the_next_attempt_runs()
    {
        Upstream.ScriptAfterProcessing(c => c.IsReversal, _ => FakeUpstream.Error(503, null));
        Assert.Equal(503, (await H.Record("k-retry-comp", OneGoodOneRejected)).StatusCode);
        var pending = await H.Stored("k-retry-comp");
        Assert.Equal(GrnPostingState.CompensationPending, pending.PostingState);
        Clock.Advance(TimeSpan.FromMinutes(2));
        StopRejecting();
        var before = Upstream.CallCount;

        var result = await H.Retry(pending.GrnId);

        Assert.Equal(200, result.StatusCode);
        var stored = await H.Stored("k-retry-comp");
        Assert.Equal(2, stored.PostingAttempt);
        var reversal = Assert.Single(Upstream.Since(before), c => c.IsReversal);
        Assert.Equal(pending.Lines[0].CompensationStartedAt, DateTimeOffset.Parse(reversal.Text("transactionDate")!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Single(Upstream.Ledger, m => !m.IsReceipt);                                  // the REVERSAL was a replay, not a second one
        Assert.Equal(2, Upstream.OpenReceipts.Count);
    }

    [Fact]
    public async Task AC31_a_blocked_grn_stays_blocked_while_the_block_stands_and_is_finished_once_it_is_lifted()
    {
        var blocked = await Blocked("k-retry-block");
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(422, "REVERSAL_QUALITY_RECORD_LOCKED", "QR-7"));

        var still = await H.Retry(blocked.GrnId);
        Assert.Equal(409, still.StatusCode);
        Assert.Contains("GRN_COMPENSATION_BLOCKED", still.Errors);

        StopRejecting();
        var lifted = await H.Retry(blocked.GrnId);
        Assert.Equal(200, lifted.StatusCode);
        Assert.Equal(GrnStatus.Posted, (await H.Stored("k-retry-block")).Status);
    }

    [Fact]
    public async Task AC31_a_live_lease_is_409_without_a_call_and_an_expired_one_is_taken_over()
    {
        var draft = await Uncertain("k-retry-lease");
        var (entered, release) = Upstream.Hold(c => c.IsReceipt);
        var running = Task.Run(() => H.Retry(draft.GrnId));
        await entered.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Equal(GrnPostingState.InProgress, (await H.Stored("k-retry-lease")).PostingState);
        var calls = Upstream.CallCount;

        var second = await Harness(token: "Bearer token-2").Retry(draft.GrnId);
        Assert.Equal(409, second.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", second.Errors);
        Assert.Equal(calls, Upstream.CallCount);                                            // no upstream call

        Clock.Advance(TimeSpan.FromSeconds(61));                                            // the InProgress record's lease lapses
        var taken = await Harness(token: "Bearer token-2").Retry(draft.GrnId);
        Assert.Equal(200, taken.StatusCode);

        release.SetResult();
        Assert.Equal(503, (await running).StatusCode);
        Assert.Single(Upstream.Ledger);                                                     // every re-send was a replay
    }

    [Fact]
    public async Task AC31_retry_is_409_INVALID_STATE_without_a_call_for_a_grn_that_is_not_half_way()
    {
        var posted = (await H.Record("k-r-posted", Line())).Data!.GrnId;
        var compensated = (await Compensated("k-r-comp")).GrnId;
        var notStarted = await H.SeedLegacy("k-r-legacy", GrnStatus.Draft);
        var blocked = await Blocked("k-r-resolved");
        Assert.True((await H.Resolve(blocked.GrnId)).IsSuccessful);
        var calls = Upstream.CallCount;

        foreach (var grnId in new[] { posted, compensated, notStarted, blocked.GrnId })
        {
            var result = await H.Retry(grnId);
            Assert.Equal(409, result.StatusCode);
            Assert.Contains("INVALID_STATE", result.Errors);
        }

        Assert.Equal(calls, Upstream.CallCount);
        Assert.Equal(404, (await H.Retry("GRN-NONE")).StatusCode);
    }

    [Fact]
    public async Task AC31_g_retry_of_another_tenants_companys_or_a_deleted_grn_is_404_without_a_call()
    {
        var draft = await Uncertain("k-r-404");
        var deleted = await Uncertain("k-r-deleted");
        await H.SoftDeleteDirectly(deleted.Id);
        var calls = Upstream.CallCount;
        var journal = Upstream.Journal.Count;

        foreach (var result in new[]
                 {
                     await Harness(le: LeB).Retry(draft.GrnId),
                     await Harness(tenant: Guid.NewGuid()).Retry(draft.GrnId),
                     await H.Retry(deleted.GrnId)
                 })
        {
            Assert.Equal(404, result.StatusCode);
            Assert.Contains("NOT_FOUND", result.Errors);
        }

        Assert.Equal(calls, Upstream.CallCount);
        Assert.Equal(draft.Version, (await H.Stored("k-r-404")).Version);
        Assert.DoesNotContain(Upstream.Journal.Skip(journal), e => e.StartsWith("repo acquire", StringComparison.Ordinal));   // not found by the lookup itself — no lease attempt
        Assert.Equal(200, (await H.Retry(draft.GrnId)).StatusCode);                         // control: the owner can
    }

    // ── AC-22: manual resolution ───────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC22_a_blocked_grn_is_marked_resolved_with_a_note_and_nothing_else_changes()
    {
        var blocked = await Blocked("k-resolve");
        var calls = Upstream.CallCount;

        Assert.Equal(422, (await H.Resolve(blocked.GrnId, "   ")).StatusCode);
        Assert.Equal(422, (await H.Resolve(blocked.GrnId, new string('x', 501))).StatusCode);
        Assert.Equal(GrnPostingState.CompensationBlocked, (await H.Stored("k-resolve")).PostingState);

        var result = await H.Resolve(blocked.GrnId, "  " + new string('n', 500) + "  ");

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(GrnPostingState.ManuallyResolved, result.Data!.PostingState);
        var stored = await H.Stored("k-resolve");
        Assert.Equal(GrnPostingState.ManuallyResolved, stored.PostingState);
        Assert.Equal(GrnStatus.Draft, stored.Status);
        Assert.Equal(User1.ToString("D"), stored.ResolvedBy);
        Assert.NotNull(stored.ResolvedAt);
        Assert.Equal(new string('n', 500), stored.ResolutionNote);
        Assert.Equal(blocked.Lines[0].InventoryTransactionId, stored.Lines[0].InventoryTransactionId);   // the lines keep their fields
        Assert.Equal("REVERSAL_QUALITY_RECORD_LOCKED", stored.Lines[0].CompensationBlockedCode);
        Assert.Equal(calls, Upstream.CallCount);                                            // no INVENTORY / TRACE call

        // terminal: record with the same key, retry, reverse, delete, a second resolution → 409 INVALID_STATE, no call
        foreach (var refused in new[]
                 {
                     (await H.Record("k-resolve", OneGoodOneRejected)).Errors, (await H.Retry(blocked.GrnId)).Errors,
                     (await H.Reverse(blocked.GrnId)).Errors, (await H.Delete(blocked.GrnId)).Errors, (await H.Resolve(blocked.GrnId)).Errors,
                     (await H.BulkDelete(blocked.GrnId)).Errors
                 })
        {
            Assert.Contains("INVALID_STATE", refused);
        }

        Assert.Equal(calls, Upstream.CallCount);
        Assert.False((await H.Stored("k-resolve")).IsDeleted);
    }

    [Fact]
    public async Task AC22_only_a_blocked_grn_can_be_resolved()
    {
        var uncertain = await Uncertain("k-res-unc");
        var compensated = await Compensated("k-res-comp");
        var posted = (await H.Record("k-res-posted", Line())).Data!.GrnId;

        foreach (var grnId in new[] { uncertain.GrnId, compensated.GrnId, posted })
        {
            var result = await H.Resolve(grnId);
            Assert.Equal(409, result.StatusCode);
            Assert.Contains("INVALID_STATE", result.Errors);
        }

        Assert.Equal(GrnPostingState.Uncertain, (await H.Stored("k-res-unc")).PostingState);
        Assert.Null((await H.Stored("k-res-unc")).ResolvedBy);
        Assert.Equal(404, (await H.Resolve("GRN-NONE")).StatusCode);
    }

    [Fact]
    public async Task AC22_a_blocked_grn_whose_compensation_is_being_retried_cannot_be_resolved()
    {
        var blocked = await Blocked("k-res-lease");
        StopRejecting();
        var (entered, release) = Upstream.Hold(c => c.IsReversal);
        var retry = Task.Run(() => H.Retry(blocked.GrnId));                                 // the compensation retry waits in INVENTORY
        await entered.WaitAsync(TimeSpan.FromSeconds(20));

        var during = await H.Resolve(blocked.GrnId);
        Assert.Equal(409, during.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", during.Errors);
        Assert.Equal(GrnPostingState.CompensationBlocked, (await H.Stored("k-res-lease")).PostingState);

        release.SetResult();
        Assert.Equal(200, (await retry).StatusCode);                                        // compensated, then the next attempt posted
        var stored = await H.Stored("k-res-lease");
        Assert.NotEqual(GrnPostingState.ManuallyResolved, stored.PostingState);
        Assert.Null(stored.ResolvedBy);

        var after = await H.Resolve(blocked.GrnId);
        Assert.Equal(409, after.StatusCode);
        Assert.Contains("INVALID_STATE", after.Errors);
    }

    // ── AC-10 / WP-AC-1: delete ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC10_only_a_not_started_or_compensated_draft_is_deleted()
    {
        var uncertain = await Uncertain("k-d-unc");
        var blocked = await Blocked("k-d-block");
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        Assert.Equal(503, (await H.Record("k-d-pending", OneGoodOneRejected)).StatusCode);
        var pending = await H.Stored("k-d-pending");
        var inProgress = await Uncertain("k-d-inprogress");
        await H.Touch(inProgress.Id, u => u.Set(x => x.PostingState, (GrnPostingState?)GrnPostingState.InProgress));
        var posted = (await H.Record("k-d-posted", Line())).Data!.GrnId;

        foreach (var grnId in new[] { uncertain.GrnId, blocked.GrnId, pending.GrnId, inProgress.GrnId, posted })
        {
            var single = await H.Delete(grnId);
            Assert.Equal(409, single.StatusCode);
            Assert.Contains("INVALID_STATE", single.Errors);
            var bulk = await H.BulkDelete(grnId);
            Assert.Equal(409, bulk.StatusCode);
            Assert.Contains("INVALID_STATE", bulk.Errors);
            Assert.False((await H.StoredByGrnId(grnId)).IsDeleted);
        }

        // WP-AC-1 (c): a Compensated Draft and a pre-FU01 Draft (no PostingState, no fingerprint) are deleted
        var compensated = await Compensated("k-d-comp");
        var legacy = await H.SeedLegacy("k-d-legacy", GrnStatus.Draft);
        Assert.True((await H.Delete(compensated.GrnId)).IsSuccessful);
        Assert.True((await H.Delete(legacy)).IsSuccessful);
        Assert.True((await H.StoredByGrnId(compensated.GrnId)).IsDeleted);
        Assert.True((await H.StoredByGrnId(legacy)).IsDeleted);
        Assert.Equal(404, (await H.Delete(legacy)).StatusCode);
    }

    [Fact]
    public async Task WP_AC1_a_a_draft_whose_lease_is_held_is_not_deleted()
    {
        var compensated = await Compensated("k-d-lease");
        StopRejecting();
        // the resubmission takes the lease and waits in its first upstream call (the LOCATION check of the new attempt):
        // the record is still Compensated — only the lease stands between it and the delete
        var (entered, release) = Upstream.Hold(c => c.IsLocation);
        var resubmit = Task.Run(() => H.Record("k-d-lease", OneGoodOneRejected));
        await entered.WaitAsync(TimeSpan.FromSeconds(20));
        Assert.Equal(GrnPostingState.Compensated, (await H.Stored("k-d-lease")).PostingState);

        var single = await H.Delete(compensated.GrnId);
        var bulk = await H.BulkDelete(compensated.GrnId);

        Assert.Equal(409, single.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", single.Errors);
        Assert.Equal(409, bulk.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", bulk.Errors);
        Assert.False((await H.Stored("k-d-lease")).IsDeleted);

        release.SetResult();
        Assert.Equal(201, (await resubmit).StatusCode);
        Assert.Equal(GrnStatus.Posted, (await H.Stored("k-d-lease")).Status);
    }

    [Fact]
    public async Task WP_AC1_b_a_record_that_changed_between_the_read_and_the_write_is_not_deleted()
    {
        // the handler read a deletable Compensated Draft; before its write the record becomes Uncertain
        var first = await Compensated("k-d-hook");
        H.Repository.BeforeConditionalWrite = () => H.Touch(first.Id, u => u.Set(x => x.PostingState, (GrnPostingState?)GrnPostingState.Uncertain));
        var changedState = await H.Delete(first.GrnId);
        Assert.Equal(409, changedState.StatusCode);
        Assert.Contains("INVALID_STATE", changedState.Errors);
        Assert.False((await H.Stored("k-d-hook")).IsDeleted);

        // only the version moved (someone worked on the record and left it deletable, no lease): not deleted either —
        // the caller retries on the record as it is now
        var second = await Compensated("k-d-hook2");
        H.Repository.BeforeConditionalWrite = () => H.Touch(second.Id, u => u.Set(x => x.ExternalRef, "touched"));
        var changedVersion = await H.Delete(second.GrnId);
        Assert.Equal(409, changedVersion.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", changedVersion.Errors);
        Assert.False((await H.Stored("k-d-hook2")).IsDeleted);
        Assert.True((await H.Delete(second.GrnId)).IsSuccessful);                           // the retry succeeds

        // deleted meanwhile → 404
        var third = await Compensated("k-d-hook3");
        H.Repository.BeforeConditionalWrite = () => H.SoftDeleteDirectly(third.Id);
        Assert.Equal(404, (await H.Delete(third.GrnId)).StatusCode);
    }

    // ── WP-AC-3: deleted between the read and the lease → 404 outside the key path ─────────────────────────────────

    [Fact]
    public async Task WP_AC3_retry_resolve_and_reverse_answer_404_for_a_grn_deleted_in_the_race_and_record_answers_409()
    {
        var retried = await Uncertain("k-race-retry");
        var calls = Upstream.CallCount;
        H.Repository.BeforeAcquire = () => H.SoftDeleteDirectly(retried.Id);
        var retry = await H.Retry(retried.GrnId);
        Assert.Equal(404, retry.StatusCode);
        Assert.Contains("NOT_FOUND", retry.Errors);

        var resolved = await Blocked("k-race-resolve");
        calls = Upstream.CallCount;
        H.Repository.BeforeConditionalWrite = () => H.SoftDeleteDirectly(resolved.Id);
        var resolve = await H.Resolve(resolved.GrnId);
        Assert.Equal(404, resolve.StatusCode);
        Assert.Equal(GrnPostingState.CompensationBlocked, (await H.Stored("k-race-resolve")).PostingState);

        var posted = (await H.Record("k-race-reverse", Line())).Data!;
        calls = Upstream.CallCount;
        H.Repository.BeforeAcquire = () => H.SoftDeleteDirectly(posted.Id);
        var reverse = await H.Reverse(posted.GrnId);
        Assert.Equal(404, reverse.StatusCode);
        Assert.Contains("NOT_FOUND", reverse.Errors);
        Assert.Equal(GrnStatus.Posted, (await H.Stored("k-race-reverse")).Status);
        Assert.Equal(calls, Upstream.CallCount);                                            // no upstream call in any of them

        // the same race on the key path is the key rule (AC-33)
        var recorded = await Uncertain("k-race-record");
        H.Repository.BeforeAcquire = () => H.SoftDeleteDirectly(recorded.Id);
        var record = await H.Record("k-race-record");
        Assert.Equal(409, record.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", record.Errors);
    }

    [Fact]
    public async Task AC23_a_second_reverse_of_the_same_grn_while_one_runs_is_409()
    {
        var posted = (await H.Record("k-rev-lease", Line())).Data!;
        var (entered, release) = Upstream.Hold(c => c.IsReversal);
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Json(201, new System.Text.Json.Nodes.JsonObject { ["transactionId"] = Guid.NewGuid().ToString("D") }));
        var running = Task.Run(() => H.Reverse(posted.GrnId));
        await entered.WaitAsync(TimeSpan.FromSeconds(20));
        var calls = Upstream.CallCount;

        var second = await Harness().Reverse(posted.GrnId, "rev-2");

        Assert.Equal(409, second.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", second.Errors);
        Assert.Equal(calls, Upstream.CallCount);
        release.SetResult();
        Assert.True((await running).IsSuccessful);
    }

    // ── WP-AC-5: bulk delete is all or nothing ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task WP_AC5_bulk_delete_deletes_all_or_none()
    {
        var a = await Compensated("k-b-1");
        var b = await Compensated("k-b-2");
        var uncertain = await Uncertain("k-b-unc");

        // (a) one record that cannot be deleted → none is; the answer names only that record
        var mixed = await H.BulkDelete(a.GrnId, b.GrnId, uncertain.GrnId);
        Assert.Equal(409, mixed.StatusCode);
        Assert.Contains("INVALID_STATE", mixed.Errors);
        var refused = Assert.IsAssignableFrom<IEnumerable<Dictionary<string, object?>>>(
            Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(mixed.ErrorDetails)["refused"]).ToList();
        Assert.Equal(uncertain.GrnId, Assert.Single(refused)["grnId"]);
        Assert.Equal("INVALID_STATE", refused[0]["code"]);
        Assert.All(new[] { "k-b-1", "k-b-2", "k-b-unc" }, key => Assert.False(H.Stored(key).GetAwaiter().GetResult().IsDeleted));

        // (d) nothing found (unknown, another company's) → 200 + 0
        var none = await H.BulkDelete("GRN-NONE-1", "GRN-NONE-2");
        Assert.True(none.IsSuccessful);
        Assert.Equal(0, none.Data);
        Assert.Equal(0, (await Harness(le: LeB).BulkDelete(a.GrnId, b.GrnId)).Data);
        Assert.False((await H.Stored("k-b-1")).IsDeleted);

        // (e) one record's version moves between the read and the write → the transaction is rolled back, none deleted
        var c = await Compensated("k-b-3");
        H.Repository.BeforeConditionalWrite = () => H.Touch(c.Id, u => u.Set(x => x.ExternalRef, "touched"));
        var raced = await H.BulkDelete(a.GrnId, b.GrnId, c.GrnId);
        Assert.Equal(409, raced.StatusCode);
        Assert.All(new[] { "k-b-1", "k-b-2", "k-b-3" }, key => Assert.False(H.Stored(key).GetAwaiter().GetResult().IsDeleted));

        // (c) all deletable (an unknown id is skipped silently) → 200 + 3
        var all = await H.BulkDelete(a.GrnId, b.GrnId, c.GrnId, "GRN-NONE");
        Assert.True(all.IsSuccessful);
        Assert.Equal(3, all.Data);
        Assert.All(new[] { "k-b-1", "k-b-2", "k-b-3" }, key => Assert.True(H.Stored(key).GetAwaiter().GetResult().IsDeleted));
        Assert.False((await H.Stored("k-b-unc")).IsDeleted);
    }
}
