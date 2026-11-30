using System.Text.Json.Nodes;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;
using YamlDotNet.RepresentationModel;
using static Diten.ProcurementService.Api.Tests.Grn.Fu01.GrnHarness;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>Shared set-up of the MOD-0142-FU01 tests that run the production repository on the test replica set.</summary>
public abstract class GrnMongoTestBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid LeA = Guid.NewGuid();
    protected readonly Guid LeB = Guid.NewGuid();
    protected readonly Guid User1 = Guid.NewGuid();
    protected readonly Guid User2 = Guid.NewGuid();
    protected readonly FakeUpstream Upstream = new();
    protected readonly ManualTimeProvider Clock = new();
    protected IMongoDatabase Database = null!;
    protected GrnHarness H = null!;

    public async Task InitializeAsync()
    {
        // The GRN collection's own indexes are real from the first write (the unique key index is part of the behaviour).
        Database = await mongo.FreshDatabaseAsync();
        await Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName).Indexes.CreateManyAsync(GrnIndexConfiguration.BuildGrn());
        Upstream.LotControlledSkus.Add(LotSku);
        H = Harness();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    protected GrnHarness Harness(Guid? le = null, Guid? user = null, string token = "Bearer token-user-1", GrnPostingOptions? options = null, Guid? tenant = null)
        => new(Database, Upstream, Clock, tenant ?? Tenant, le ?? LeA, user ?? User1, token, options);

    /// <summary>A two-line receipt whose SECOND line INVENTORY refuses (422 LOT_REQUIRED) until the SKU stops being lot-controlled.</summary>
    protected static GrnLineInput[] OneGoodOneRejected => [Line(), RejectedLine()];

    protected void StopRejecting() => Upstream.LotControlledSkus.Remove(LotSku);
}

/// <summary>
/// MOD-0142-FU01 DL-1 — the recordGrn state machine (§8.2) on the PRODUCTION repository (real Mongo), the PRODUCTION HTTP
/// clients and the fingerprint-checking fake INVENTORY / TRACE / LOCATION: AC-3, AC-4, AC-5, AC-6, AC-7, AC-8, AC-18, AC-20,
/// AC-21, AC-23, AC-25, AC-26, AC-27, AC-28, AC-33, AC-34 and WP-AC-2, WP-AC-4.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnPostingStateMachineTests(ProcurementMongoReplicaSet mongo) : GrnMongoTestBase(mongo)
{
    // ── AC-3 / AC-4: the movement body, and the lot before the movement ────────────────────────────────────────────

    [Fact]
    public async Task AC3_AC4_lot_line_creates_one_trace_lot_per_normalized_number_and_posts_with_its_real_id()
    {
        var result = await H.Record("k-lot", LotLine(" l-1 "), LotLine("L-1"), Line());

        Assert.Equal(201, result.StatusCode);
        Assert.Equal(GrnStatus.Posted, result.Data!.Status);
        Assert.Equal(GrnPostingState.Completed, result.Data.PostingState);

        // `l-1` and `L-1` are one lot: one createLot, the normalized number, before any movement.
        var calls = Upstream.Snapshot();
        var createLot = Assert.Single(calls, c => c.IsCreateLot);
        Assert.Equal("L-1", createLot.Text("lotNumber"));
        Assert.Equal("k-lot#lot#0", createLot.IdempotencyKey);
        Assert.True(createLot.Number < calls.First(c => c.IsMovement).Number);
        var lot = Assert.Single(Upstream.Lots);

        var stored = await H.Stored("k-lot");
        var movements = calls.Where(c => c.IsMovement).ToList();
        Assert.Equal(3, movements.Count);
        var schema = MovementRequestSchema();
        for (var i = 0; i < movements.Count; i++)
        {
            var body = movements[i].Json!;
            Assert.All(schema.Required, name => Assert.True(body.ContainsKey(name), $"required member '{name}' is missing"));
            Assert.All(body.Select(p => p.Key), name => Assert.Contains(name, schema.Properties));
            Assert.Equal($"k-lot#a1#{i}", movements[i].IdempotencyKey);
            Assert.Equal("GOODS_RECEIPT_PO", body["movementType"]!.GetValue<string>());
            Assert.Equal(Warehouse, body["toWarehouseId"]!.GetValue<string>());
            Assert.Equal(Location, body["toLocationId"]!.GetValue<string>());
            Assert.Equal("QUALITY_INSPECTION", body["toStockStatus"]!.GetValue<string>());
            Assert.Equal(stored.GrnId, body["documentGroupId"]!.GetValue<string>());
            Assert.Equal("MOD-0142", body["sourceModule"]!.GetValue<string>());
            Assert.Equal("GOODS_RECEIPT", body["sourceType"]!.GetValue<string>());
            Assert.Equal(stored.GrnId, body["sourceDocumentId"]!.GetValue<string>());
            Assert.Equal(body["transactionDate"]!.GetValue<string>(), body["postingDate"]!.GetValue<string>());
            Assert.Equal(stored.ReceivedAt, DateTimeOffset.Parse(body["transactionDate"]!.GetValue<string>(), System.Globalization.CultureInfo.InvariantCulture));
            Assert.DoesNotContain(body, p => p.Key.StartsWith("from", StringComparison.Ordinal) || p.Key is "lotNumber" or "movementReason" or "sourceSystem");
        }

        Assert.Equal(lot.LotId, movements[0].Text("lotId"));        // the REAL TRACE id — never the number
        Assert.Equal(lot.LotId, movements[1].Text("lotId"));
        Assert.False(movements[2].Json!.ContainsKey("lotId"));      // no lot number → no lotId
        Assert.Equal([lot.LotId, lot.LotId, null], stored.Lines.Select(l => l.LotId));
        Assert.Equal(Upstream.Ledger.Select(m => m.TransactionId), stored.Lines.Select(l => l.InventoryTransactionId));
        Assert.All(stored.Lines, l => Assert.Equal(1, l.PostedAttempt));
        Assert.Equal(3, stored.EmittedEvents.Count);
        Assert.Null(stored.ClaimToken);
    }

    [Fact]
    public async Task AC4_S4_a_lot_that_already_exists_is_reused_and_an_unresolvable_one_is_422_without_a_movement()
    {
        var existing = Upstream.AddLot("L-EXISTING", LotSku);
        Upstream.AddLot("L-EXISTING-2", LotSku);

        var reused = await H.Record("k-reuse", LotLine("l-existing"));
        Assert.Equal(201, reused.StatusCode);
        Assert.Equal(existing.LotId, (await H.Stored("k-reuse")).Lines[0].LotId);

        // TRACE says the lot exists but the list shows no exact match → closed: 422, nothing posted, the Draft is Compensated.
        Upstream.Script(c => c.IsCreateLot, _ => FakeUpstream.Error(409, "LOT_ALREADY_EXISTS"));
        var before = Upstream.Ledger.Count;
        var failed = await H.Record("k-unresolved", LotLine("NOWHERE"));
        Assert.Equal(422, failed.StatusCode);
        Assert.Contains("LOT_RESOLUTION_FAILED", failed.Errors);
        Assert.Equal(before, Upstream.Ledger.Count);
        Assert.Equal(GrnPostingState.Compensated, (await H.Stored("k-unresolved")).PostingState);
    }

    // ── AC-5: a definite rejection compensates at once (S-2 = A) ───────────────────────────────────────────────────

    [Fact]
    public async Task AC5_definite_rejection_is_422_with_the_upstream_code_and_what_was_posted_is_reversed()
    {
        var result = await H.Record("k-reject", OneGoodOneRejected);

        Assert.False(result.IsSuccessful);
        Assert.Equal(422, result.StatusCode);
        Assert.Contains("LOT_REQUIRED", result.Errors);                    // the upstream code, as it came

        var stored = await H.Stored("k-reject");
        Assert.Equal(GrnStatus.Draft, stored.Status);                      // never Posted
        Assert.Equal(GrnPostingState.Compensated, stored.PostingState);
        Assert.Empty(Upstream.OpenReceipts);                               // net stock effect: zero
        Assert.NotNull(stored.Lines[0].CompensationTransactionId);
        Assert.Contains(stored.ReceivingExceptions, e => e.Code == "LOT_REQUIRED" && e.Message.Contains('1'));
        Assert.Null(stored.ClaimToken);
        Assert.Empty(stored.EmittedEvents);

        // the compensation is INVENTORY's REVERSAL envelope, keyed by attempt and line
        var reversal = Assert.Single(Upstream.Snapshot(), c => c.IsReversal);
        Assert.Equal("k-reject#a1#0#comp", reversal.IdempotencyKey);
        Assert.Equal("MOD-0173", reversal.Text("sourceModule"));
        Assert.Equal("REVERSAL", reversal.Text("sourceType"));
        Assert.Equal(stored.Lines[0].InventoryTransactionId, reversal.Text("sourceDocumentId"));
    }

    [Theory]
    [InlineData(400, "INVALID_REQUEST", 422, "INVALID_REQUEST")]
    [InlineData(400, "IDEMPOTENCY_KEY_REUSED", 409, "IDEMPOTENCY_KEY_REUSED")]
    [InlineData(403, null, 403, "INVENTORY_FORBIDDEN")]
    [InlineData(403, "CROSS_LE_FORBIDDEN", 403, "CROSS_LE_FORBIDDEN")]
    [InlineData(422, "ITEM_NOT_ACTIVE", 422, "ITEM_NOT_ACTIVE")]
    public async Task Failure_path_definite_rejections_are_mapped_and_compensated(int upstreamStatus, string? upstreamCode, int status, string code)
    {
        Upstream.Script(c => c.IsReceipt && c.IdempotencyKey!.EndsWith("#1", StringComparison.Ordinal), _ => FakeUpstream.Error(upstreamStatus, upstreamCode));

        var result = await H.Record("k-map", Line(), Line(itemId: Item2));

        Assert.Equal(status, result.StatusCode);
        Assert.Contains(code, result.Errors);
        Assert.Equal(GrnPostingState.Compensated, (await H.Stored("k-map")).PostingState);
        Assert.Empty(Upstream.OpenReceipts);
    }

    // ── AC-6: transient / uncertain → Draft + Uncertain, the same key continues with the same GrnId and dates ─────

    [Fact]
    public async Task AC6_AC27_unavailable_inventory_leaves_an_uncertain_draft_and_the_same_key_finishes_it_with_one_movement_per_line()
    {
        // line 1: INVENTORY stored the movement, but its answer was lost on the way (a bare 503 from the Gateway)
        Upstream.ScriptAfterProcessing(c => c.IsReceipt && c.IdempotencyKey == "k-503#a1#1", _ => FakeUpstream.Error(503, null));

        var first = await H.Record("k-503", Line(), Line(itemId: Item2));

        Assert.Equal(503, first.StatusCode);
        Assert.Contains("GRN_POSTING_UNCERTAIN", first.Errors);
        var draft = await H.Stored("k-503");
        Assert.Equal(GrnStatus.Draft, draft.Status);
        Assert.Equal(GrnPostingState.Uncertain, draft.PostingState);
        Assert.Equal(0, draft.ReceivedAt.Ticks % TimeSpan.TicksPerMillisecond);      // UTC, whole milliseconds
        Assert.Equal(TimeSpan.Zero, draft.ReceivedAt.Offset);
        var firstDate = Upstream.Movements[0].Text("transactionDate");

        Clock.Advance(TimeSpan.FromMinutes(7));
        var locationCalls = Upstream.Snapshot().Count(c => c.IsLocation);
        var second = await H.Record("k-503", Line(), Line(itemId: Item2));

        Assert.Equal(201, second.StatusCode);
        var posted = await H.Stored("k-503");
        Assert.Equal(GrnStatus.Posted, posted.Status);
        Assert.Equal(draft.GrnId, posted.GrnId);                                      // produced once, in the Draft
        Assert.Equal(draft.ReceivedAt, posted.ReceivedAt);
        Assert.Equal(1, posted.PostingAttempt);
        Assert.Equal(2, Upstream.Ledger.Count);                                       // ONE movement per line
        Assert.Equal(locationCalls, Upstream.Snapshot().Count(c => c.IsLocation));    // a continuation does not re-check LOCATION (AC-18)

        // line 0 was written — it is not sent again; line 1 is re-sent byte-identical (same GrnId, same dates): the
        // fingerprint-checking INVENTORY answered 200 replay — a changed body would have been 400 IDEMPOTENCY_KEY_REUSED
        var movements = Upstream.Movements;
        Assert.Equal(["k-503#a1#0", "k-503#a1#1", "k-503#a1#1"], movements.Select(m => m.IdempotencyKey));
        Assert.Equal(movements[1].Body, movements[2].Body);
        Assert.All(movements, m => Assert.Equal(firstDate, m.Text("transactionDate")));
        Assert.All(movements, m => Assert.Equal(firstDate, m.Text("postingDate")));
        Assert.Equal(Upstream.Ledger.Select(m => m.TransactionId), posted.Lines.Select(l => l.InventoryTransactionId));
    }

    [Theory]
    [InlineData(409)]
    [InlineData(500)]
    [InlineData(502)]
    [InlineData(504)]
    [InlineData(503)]
    [InlineData(0)]
    public async Task AC6_uncertain_answers_are_503_GRN_POSTING_UNCERTAIN_and_never_Posted(int status)
    {
        Upstream.Script(c => c.IsReceipt, _ => status == 0 ? throw new TaskCanceledException("timeout") : FakeUpstream.Error(status, null));

        var result = await H.Record("k-unc", Line());

        Assert.Equal(503, result.StatusCode);
        Assert.Contains("GRN_POSTING_UNCERTAIN", result.Errors);
        var stored = await H.Stored("k-unc");
        Assert.Equal(GrnStatus.Draft, stored.Status);
        Assert.Equal(GrnPostingState.Uncertain, stored.PostingState);
    }

    [Fact]
    public async Task Failure_path_401_leaves_an_uncertain_draft_and_answers_401()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(401, null));

        var result = await H.Record("k-401", Line());

        Assert.Equal(401, result.StatusCode);
        Assert.Equal(GrnPostingState.Uncertain, (await H.Stored("k-401")).PostingState);
    }

    // ── AC-7: replay, the fingerprint, the order of step 2, the preconditions ──────────────────────────────────────

    [Fact]
    public async Task AC7_replay_returns_the_same_grn_without_a_call_and_another_body_or_user_is_409_even_when_completed()
    {
        var posted = await H.Record("k-replay", Line(quantity: "100"));
        var calls = Upstream.CallCount;

        var replay = await H.Record("k-replay", Line(quantity: "100.000"));        // the same quantity, written differently
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal(posted.Data!.GrnId, replay.Data!.GrnId);

        var otherBody = await H.Record("k-replay", Line(quantity: "101"));
        Assert.Equal(409, otherBody.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", otherBody.Errors);

        var otherUser = await Harness(user: User2, token: "Bearer token-user-2").Record("k-replay", Line(quantity: "100"));
        Assert.Equal(409, otherUser.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", otherUser.Errors);

        Assert.Equal(calls, Upstream.CallCount);                                    // LOCATION, TRACE, INVENTORY: none
        Assert.Equal(1, await H.Count());
    }

    [Fact]
    public async Task AC7_a_half_way_draft_with_another_body_is_409_without_a_call()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-half", Line(quantity: "1"));
        var calls = Upstream.CallCount;

        var other = await H.Record("k-half", Line(quantity: "2"));

        Assert.Equal(409, other.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", other.Errors);
        Assert.Equal(calls, Upstream.CallCount);
        Assert.Equal(GrnPostingState.Uncertain, (await H.Stored("k-half")).PostingState);
    }

    [Fact]
    public async Task AC7_records_written_before_FU01_have_no_fingerprint_posted_replays_and_a_draft_is_closed()
    {
        var postedId = await H.SeedLegacy("k-old-posted", GrnStatus.Posted);
        await H.SeedLegacy("k-old-draft", GrnStatus.Draft);

        var replay = await H.Record("k-old-posted", Line(quantity: "7"));            // the body cannot be compared — today's behaviour
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal(postedId, replay.Data!.GrnId);

        var draft = await H.Record("k-old-draft", Line());
        Assert.Equal(409, draft.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", draft.Errors);

        Assert.Equal(0, Upstream.CallCount);
    }

    [Fact]
    public async Task AC7_missing_key_or_location_is_422_before_any_call()
    {
        var noKey = await H.Record(null, Location, Line());
        var noLocation = await H.Record("k-noloc", " ", Line());

        Assert.Equal(422, noKey.StatusCode);
        Assert.Contains("VALIDATION_FAILED", noKey.Errors);
        Assert.Equal(422, noLocation.StatusCode);
        Assert.Contains("VALIDATION_FAILED", noLocation.Errors);
        Assert.Equal(0, Upstream.CallCount);
        Assert.Equal(0, await H.Count());
    }

    // ── AC-18: LOCATION before any write ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC18_unknown_inactive_foreign_or_wrong_warehouse_location_is_422_with_no_draft_no_lot_no_movement()
    {
        Upstream.Locations["inactive"] = new FakeUpstream.Location("Inactive", true, LeA, Warehouse);
        Upstream.Locations["zone"] = new FakeUpstream.Location("Active", false, LeA, Warehouse);
        Upstream.Locations["other-le"] = new FakeUpstream.Location("Active", true, LeB, Warehouse);
        Upstream.Locations["other-wh"] = new FakeUpstream.Location("Active", true, LeA, "wh-02");

        foreach (var location in new[] { "missing", "inactive", "zone", "other-le", "other-wh" })
        {
            var result = await H.Record("k-" + location, location, LotLine("L1"));
            Assert.Equal(422, result.StatusCode);
            Assert.Contains("UNKNOWN_LOCATION", result.Errors);
        }

        Upstream.Script(c => c.IsLocation, _ => FakeUpstream.Error(503, "LOCATION_MASTER_UNAVAILABLE"));
        var unavailable = await H.Record("k-loc-503", LotLine("L1"));
        Assert.Equal(503, unavailable.StatusCode);
        Assert.Contains("LOCATION_MASTER_UNAVAILABLE", unavailable.Errors);

        Upstream.Script(c => c.IsLocation, _ => FakeUpstream.Error(403, null));
        var forbidden = await H.Record("k-loc-403", LotLine("L1"));
        Assert.Equal(403, forbidden.StatusCode);
        Assert.Contains("INVENTORY_FORBIDDEN", forbidden.Errors);

        Assert.Equal(0, await H.Count());                                               // no Draft
        Assert.DoesNotContain(Upstream.Snapshot(), c => c.IsCreateLot || c.IsListLots || c.IsMovement);

        // control: the valid location goes on to the lot and the movement; a Completed replay asks LOCATION nothing
        Assert.Equal(201, (await H.Record("k-loc-ok", LotLine("L1"))).StatusCode);
        var calls = Upstream.CallCount;
        Assert.Equal(201, (await H.Record("k-loc-ok", LotLine("L1"))).StatusCode);
        Assert.Equal(calls, Upstream.CallCount);
    }

    [Fact]
    public async Task AC18_a_new_attempt_re_checks_the_location_and_a_failure_leaves_the_draft_compensated()
    {
        await H.Record("k-loc-again", OneGoodOneRejected);                              // attempt 1 → Compensated
        Upstream.Locations.Remove(Location);                                             // the location is gone meanwhile

        var movements = Upstream.Movements.Count;
        var again = await H.Record("k-loc-again", OneGoodOneRejected);

        Assert.Equal(422, again.StatusCode);
        Assert.Contains("UNKNOWN_LOCATION", again.Errors);
        var stored = await H.Stored("k-loc-again");
        Assert.Equal(GrnPostingState.Compensated, stored.PostingState);
        Assert.Equal(1, stored.PostingAttempt);
        Assert.Null(stored.ClaimToken);
        Assert.Equal(movements, Upstream.Movements.Count);
    }

    // ── AC-8 / AC-20: an interrupted compensation, the stable REVERSAL date, the next attempt ──────────────────────

    [Fact]
    public async Task AC8_AC20_interrupted_compensation_stays_pending_resumes_with_the_same_key_and_date_then_the_next_attempt_posts()
    {
        // three lines; the third is refused; the answer of the SECOND line's compensation is lost AFTER INVENTORY stored it
        Upstream.ScriptAfterProcessing(c => c.IsReversal && c.IdempotencyKey == "k-comp#a1#1#comp", _ => FakeUpstream.Error(503, null));

        var first = await H.Record("k-comp", Line(), Line(itemId: Item2), RejectedLine());

        Assert.Equal(503, first.StatusCode);
        Assert.Contains("GRN_POSTING_UNCERTAIN", first.Errors);
        var pending = await H.Stored("k-comp");
        Assert.Equal(GrnPostingState.CompensationPending, pending.PostingState);        // written BEFORE the reversals
        Assert.NotNull(pending.Lines[0].CompensationTransactionId);
        Assert.Null(pending.Lines[1].CompensationTransactionId);
        var startedAt = pending.Lines[1].CompensationStartedAt;
        Assert.NotNull(startedAt);
        Assert.Equal(pending.Lines[0].CompensationStartedAt, startedAt);
        Assert.Equal(0, startedAt!.Value.Ticks % TimeSpan.TicksPerMillisecond);
        Assert.Null(pending.Lines[2].CompensationStartedAt);                             // never posted → nothing to compensate
        var attempt1 = pending.Lines.Take(2).Select(l => l.InventoryTransactionId).ToList();

        Clock.Advance(TimeSpan.FromMinutes(3));
        StopRejecting();
        var before = Upstream.CallCount;
        var second = await H.Record("k-comp", Line(), Line(itemId: Item2), RejectedLine());

        Assert.Equal(201, second.StatusCode);
        var posted = await H.Stored("k-comp");
        Assert.Equal(GrnStatus.Posted, posted.Status);
        Assert.Equal(2, posted.PostingAttempt);

        // the compensation resumed with the SAME key and the SAME date: the fingerprint fake answered a replay, not 400
        var resumed = Upstream.Since(before);
        var reversal = Assert.Single(resumed, c => c.IsReversal);                        // line 0 was done; only line 1 is re-sent
        Assert.Equal("k-comp#a1#1#comp", reversal.IdempotencyKey);
        Assert.Equal(startedAt, DateTimeOffset.Parse(reversal.Text("transactionDate")!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(2, Upstream.Ledger.Count(m => !m.IsReceipt));                       // one compensation movement per line

        // then LOCATION again and a new attempt with attempt-2 keys
        Assert.Equal(2, resumed.Count(c => c.IsLocation));
        Assert.Equal(["k-comp#a2#0", "k-comp#a2#1", "k-comp#a2#2"], resumed.Where(c => c.IsReceipt).Select(c => c.IdempotencyKey));

        // the Posted lines carry attempt 2's ids — never a reversed movement's — and attempt 1 is in the history
        Assert.Equal(Upstream.OpenReceipts.Select(m => m.TransactionId), posted.Lines.Select(l => l.InventoryTransactionId));
        Assert.All(posted.Lines, l => Assert.Equal(2, l.PostedAttempt));
        Assert.All(posted.Lines, l => Assert.Null(l.CompensationTransactionId));
        Assert.Equal(attempt1, posted.Lines.Take(2).Select(l => l.PostingHistory.Single().TransactionId));
        Assert.All(posted.Lines.Take(2), l =>
        {
            Assert.Equal(1, l.PostingHistory.Single().Attempt);
            Assert.NotNull(l.PostingHistory.Single().CompensationTransactionId);
            Assert.Equal(startedAt, l.PostingHistory.Single().CompensationStartedAt);
        });
        Assert.Empty(posted.Lines[2].PostingHistory);
    }

    // ── AC-21: the compensation itself is refused → CompensationBlocked ────────────────────────────────────────────

    [Theory]
    [InlineData(422, "REVERSAL_QUALITY_RECORD_LOCKED")]
    [InlineData(422, "UNKNOWN_LOCATION")]
    [InlineData(400, "INVALID_REQUEST")]
    [InlineData(403, null)]
    public async Task AC21_a_definite_rejection_of_the_compensation_blocks_the_grn_and_the_other_lines_are_still_compensated(int status, string? code)
    {
        Upstream.Script(c => c.IsReversal && c.IdempotencyKey == "k-block#a1#0#comp", _ => FakeUpstream.Error(status, code, code is null ? null : "QR-1"));

        var result = await H.Record("k-block", Line(), Line(itemId: Item2), RejectedLine());

        Assert.Equal(409, result.StatusCode);
        Assert.Contains("GRN_COMPENSATION_BLOCKED", result.Errors);
        var stored = await H.Stored("k-block");
        Assert.Equal(GrnStatus.Draft, stored.Status);
        Assert.Equal(GrnPostingState.CompensationBlocked, stored.PostingState);
        Assert.NotNull(stored.CompensationBlockedAt);
        Assert.Equal(code ?? "403", stored.Lines[0].CompensationBlockedCode);
        Assert.Equal(code is null ? null : "QR-1", stored.Lines[0].CompensationBlockedRecord);
        Assert.NotNull(stored.Lines[1].CompensationTransactionId);                       // the REMAINING line was still compensated
        Assert.Null(stored.Lines[1].CompensationBlockedCode);
        Assert.Contains(stored.ReceivingExceptions, e => e.Code == "GRN_COMPENSATION_BLOCKED" && e.Message.Contains('0'));
        Assert.Single(Upstream.OpenReceipts);                                            // the blocked line's stock stays, visibly
        Assert.Null(stored.ClaimToken);

        var details = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(result.ErrorDetails);
        Assert.Equal("LOT_REQUIRED", details["rejectionCode"]);
        Assert.NotNull(details["blockedLines"]);
    }

    [Theory]
    [InlineData(401, 401, "UNAUTHORIZED")]
    [InlineData(503, 503, "GRN_POSTING_UNCERTAIN")]
    [InlineData(500, 503, "GRN_POSTING_UNCERTAIN")]
    public async Task AC21_401_and_transient_answers_of_the_compensation_do_not_block(int upstreamStatus, int status, string code)
    {
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(upstreamStatus, upstreamStatus == 503 ? "INVENTORY_UNAVAILABLE" : null));

        var result = await H.Record("k-noblock", OneGoodOneRejected);

        Assert.Equal(status, result.StatusCode);
        Assert.Contains(code, result.Errors);
        var stored = await H.Stored("k-noblock");
        Assert.Equal(GrnPostingState.CompensationPending, stored.PostingState);
        Assert.Null(stored.CompensationBlockedAt);
        Assert.Null(stored.Lines[0].CompensationBlockedCode);
    }

    [Fact]
    public async Task AC21_once_the_block_is_lifted_the_same_key_finishes_the_compensation_and_starts_the_next_attempt()
    {
        // a receipt whose line-0 compensation hits the quality lock (MOD-0175 started its decision on the received stock)
        Upstream.BeforeEach = call =>
        {
            if (call.IsReversal && call.IdempotencyKey == "k-lock#a1#0#comp")
            {
                Upstream.QualityLockedTransactions.Add(call.Text("sourceDocumentId")!);
            }

            return Task.CompletedTask;
        };
        var locked = await H.Record("k-lock", Line(), Line(itemId: Item2), RejectedLine());
        Assert.Equal(409, locked.StatusCode);
        var blockedAt = (await H.Stored("k-lock")).CompensationBlockedAt;
        var startedAt = (await H.Stored("k-lock")).Lines[0].CompensationStartedAt;
        Upstream.BeforeEach = null;

        // still locked → the same key tries ONLY the unfinished line again, with the same key and date → 409 again
        Clock.Advance(TimeSpan.FromMinutes(1));
        var before = Upstream.CallCount;
        var still = await H.Record("k-lock", Line(), Line(itemId: Item2), RejectedLine());
        Assert.Equal(409, still.StatusCode);
        var retried = Assert.Single(Upstream.Since(before));
        Assert.Equal("k-lock#a1#0#comp", retried.IdempotencyKey);
        Assert.Equal(startedAt, DateTimeOffset.Parse(retried.Text("transactionDate")!, System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(blockedAt, (await H.Stored("k-lock")).CompensationBlockedAt);     // written once

        // the lock is lifted → Compensated, and by the rule a new attempt (the line is still refused → 422, Compensated again)
        Upstream.QualityLockedTransactions.Clear();
        var lifted = await H.Record("k-lock", Line(), Line(itemId: Item2), RejectedLine());
        Assert.Equal(422, lifted.StatusCode);
        var after = await H.Stored("k-lock");
        Assert.Equal(GrnPostingState.Compensated, after.PostingState);
        Assert.Equal(2, after.PostingAttempt);
        Assert.Empty(Upstream.OpenReceipts);
    }

    // ── AC-23: the lease ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC23_a_second_request_on_the_same_grn_is_409_makes_no_call_and_changes_nothing()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-par", Line(), Line(itemId: Item2));                            // an Uncertain Draft

        var (entered, release) = Upstream.Hold(c => c.IsReceipt && c.IdempotencyKey == "k-par#a1#0");
        var running = Task.Run(() => H.Record("k-par", Line(), Line(itemId: Item2)));
        await entered.WaitAsync(TimeSpan.FromSeconds(20));

        var during = await H.Stored("k-par");
        var calls = Upstream.CallCount;
        var second = await Harness().Record("k-par", Line(), Line(itemId: Item2));     // the same key, at the same time

        Assert.Equal(409, second.StatusCode);
        Assert.Contains("GRN_POSTING_IN_PROGRESS", second.Errors);
        Assert.Equal(calls, Upstream.CallCount);                                         // LOCATION / TRACE / INVENTORY: none
        Assert.Equal(during.Version, (await H.Stored("k-par")).Version);                 // the record is untouched

        release.SetResult();
        var first = await running;
        Assert.Equal(201, first.StatusCode);
        var stored = await H.Stored("k-par");
        Assert.Equal(2, Upstream.Ledger.Count);                                          // one new movement per line
        Assert.Equal(Upstream.Ledger.Select(m => m.TransactionId), stored.Lines.Select(l => l.InventoryTransactionId));
    }

    [Fact]
    public async Task AC23_the_lease_is_renewed_right_before_every_upstream_call_so_a_long_lot_phase_never_loses_it()
    {
        // three lots; the second already exists (409) behind five list pages of near-matches → 3 createLot + 5 listLots + 3 movements
        for (var i = 0; i < 800; i++)
        {
            Upstream.AddLot($"LB-{i:0000}", LotSku);
        }

        Upstream.AddLot("LB", LotSku);                                                    // the exact match is the only item of page 5

        var liveAtEachCall = new List<bool>();
        var takeovers = new List<bool>();
        var other = Harness();
        Upstream.BeforeEach = async call =>
        {
            if (call.IsLocation)
            {
                return;                                                                   // a new receipt checks LOCATION before the Draft exists
            }

            Clock.Advance(TimeSpan.FromSeconds(15));                                      // every upstream call takes 15 s — more than 60 s in total
            var record = await H.Stored("k-lease");
            liveAtEachCall.Add(record.HasLiveClaim(Clock.GetUtcNow()));
            takeovers.Add(await other.Repository.TryAcquireClaimAsync(record.Id, record.Version, Clock.GetUtcNow(), Clock.GetUtcNow().AddSeconds(60)) is not null);
        };

        var result = await H.Record("k-lease", LotLine("LA"), LotLine("LB"), LotLine("LC"));

        Assert.Equal(201, result.StatusCode);
        var calls = Upstream.Snapshot().Where(c => !c.IsLocation).ToList();
        Assert.Equal(3, calls.Count(c => c.IsCreateLot));
        Assert.Equal(5, calls.Count(c => c.IsListLots));
        Assert.Equal(3, calls.Count(c => c.IsReceipt));
        Assert.Equal(11, liveAtEachCall.Count);
        Assert.All(liveAtEachCall, live => Assert.True(live));                                        // the lease never lapsed (11 × 15 s = 165 s > 60 s)
        Assert.All(takeovers, taken => Assert.False(taken));                                            // a second request could not take over

        // measured on the journal: right before EVERY upstream call of the lease holder there is a repository write
        var journal = Upstream.Journal.SkipWhile(e => e != "repo draft").ToList();
        for (var i = 0; i < journal.Count; i++)
        {
            if (journal[i].StartsWith("http ", StringComparison.Ordinal))
            {
                Assert.True(journal[i - 1] is "repo save" or "repo draft", $"upstream call '{journal[i]}' was not preceded by a lease write (found '{journal[i - 1]}')");
            }
        }
    }

    [Fact]
    public async Task AC23_an_expired_lease_is_taken_over_and_the_old_holder_stops_without_another_upstream_call()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-take", Line(), Line(itemId: Item2));                            // an Uncertain Draft

        var (entered, release) = Upstream.Hold(c => c.IsReceipt && c.IdempotencyKey == "k-take#a1#0");
        var slow = Task.Run(() => H.Record("k-take", Line(), Line(itemId: Item2)));       // token-user-1 holds the lease, stuck in INVENTORY
        await entered.WaitAsync(TimeSpan.FromSeconds(20));

        Clock.Advance(TimeSpan.FromSeconds(61));                                          // the lease lapses
        var taker = Harness(token: "Bearer token-taker");
        var taken = await taker.Record("k-take", Line(), Line(itemId: Item2));
        Assert.Equal(201, taken.StatusCode);                                              // the new holder finishes with the same keys

        var before = Upstream.CallCount;
        release.SetResult();
        var old = await slow;

        Assert.Equal(503, old.StatusCode);                                                // its next write did not hold
        Assert.Contains("GRN_POSTING_UNCERTAIN", old.Errors);
        Assert.Equal(before, Upstream.CallCount);                                         // and it made NO further upstream call
        Assert.Equal(2, Upstream.Ledger.Count);                                           // one movement per line (the held call was a replay)
        Assert.Equal(GrnStatus.Posted, (await H.Stored("k-take")).Status);
    }

    [Fact]
    public async Task AC23_a_409_from_inventory_is_uncertain_not_the_grn_lease_answer()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(409, "SOMETHING"));

        var result = await H.Record("k-409", Line());

        Assert.Equal(503, result.StatusCode);
        Assert.Contains("GRN_POSTING_UNCERTAIN", result.Errors);
        Assert.DoesNotContain("GRN_POSTING_IN_PROGRESS", result.Errors);
    }

    // ── AC-25: tenant / legal entity ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC25_the_same_key_in_another_company_or_tenant_is_an_independent_grn_and_every_call_names_the_grns_company()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-le", Line());                                                   // an Uncertain Draft in LE-A
        var draftA = await H.Stored("k-le");

        var companyB = Harness(le: LeB);
        Upstream.Locations[Location] = new FakeUpstream.Location("Active", true, LeB, Warehouse);
        var inB = await companyB.Record("k-le", Line());
        Assert.Equal(201, inB.StatusCode);

        var leC = Guid.NewGuid();
        var otherTenant = Harness(tenant: Guid.NewGuid(), le: leC);
        Upstream.Locations[Location] = new FakeUpstream.Location("Active", true, leC, Warehouse);
        var inOther = await otherTenant.Record("k-le", Line());
        Assert.Equal(201, inOther.StatusCode);

        var stillA = await H.Stored("k-le");                                              // LE-A's Draft was neither found nor changed
        Assert.Equal(draftA.Version, stillA.Version);
        Assert.Equal(GrnPostingState.Uncertain, stillA.PostingState);
        Assert.Equal(3, new[] { stillA.GrnId, inB.Data!.GrnId, inOther.Data!.GrnId }.Distinct().Count());

        // continuation in LE-A: every upstream call carries LE-A
        Upstream.Locations[Location] = new FakeUpstream.Location("Active", true, LeA, Warehouse);
        var before = Upstream.CallCount;
        Assert.Equal(201, (await H.Record("k-le", Line())).StatusCode);
        Assert.All(Upstream.Since(before), c => Assert.Equal(LeA.ToString("D"), c.LegalEntityId));
        Assert.NotEmpty(Upstream.Since(before));

        // another company cannot reverse, resolve, retry or delete it → 404
        Assert.Equal(404, (await companyB.Reverse(stillA.GrnId)).StatusCode);
        Assert.Equal(404, (await companyB.Resolve(stillA.GrnId)).StatusCode);
        Assert.Equal(404, (await companyB.Retry(stillA.GrnId)).StatusCode);
        Assert.Equal(404, (await companyB.Delete(stillA.GrnId)).StatusCode);
        Assert.Equal(404, (await otherTenant.Retry(stillA.GrnId)).StatusCode);
    }

    // ── AC-26 / WP-AC-2: the attempt limit, on every path ──────────────────────────────────────────────────────────

    [Fact]
    public async Task AC26_a_compensated_grn_at_the_attempt_limit_is_409_without_a_call_and_can_be_deleted()
    {
        await H.Record("k-limit", OneGoodOneRejected);
        var stored = await H.Stored("k-limit");
        await H.Touch(stored.Id, u => u.Set(x => x.PostingAttempt, 5));
        var calls = Upstream.CallCount;

        var result = await H.Record("k-limit", OneGoodOneRejected);

        Assert.Equal(409, result.StatusCode);
        Assert.Contains("GRN_POSTING_ATTEMPTS_EXHAUSTED", result.Errors);
        Assert.Equal(calls, Upstream.CallCount);
        Assert.True((await H.Delete(stored.GrnId)).IsSuccessful);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WP_AC2_the_limit_also_closes_the_compensation_path_for_the_form_and_for_retry(bool retry)
    {
        // a CompensationPending Draft whose attempt counter is at the limit (5)
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-wp2", OneGoodOneRejected);
        var pending = await H.Stored("k-wp2");
        Assert.Equal(GrnPostingState.CompensationPending, pending.PostingState);
        await H.Touch(pending.Id, u => u.Set(x => x.PostingAttempt, 5).Set("Lines.0.PostedAttempt", 5));
        var before = Upstream.CallCount;

        var result = retry ? await H.Retry(pending.GrnId) : await H.Record("k-wp2", OneGoodOneRejected);

        Assert.Equal(409, result.StatusCode);
        Assert.Contains("GRN_POSTING_ATTEMPTS_EXHAUSTED", result.Errors);
        var stored = await H.Stored("k-wp2");
        Assert.Equal(GrnPostingState.Compensated, stored.PostingState);                  // the compensation was finished
        Assert.Equal(5, stored.PostingAttempt);
        Assert.Null(stored.ClaimToken);
        var after = Upstream.Since(before);
        Assert.All(after, c => Assert.True(c.IsReversal));                                // INVENTORY: only the compensation REVERSAL
        Assert.Single(after);                                                             // LOCATION 0, TRACE 0, no call of a NEW attempt
        Assert.Empty(Upstream.OpenReceipts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task WP_AC2_below_the_limit_the_same_flow_starts_the_next_attempt(bool retry)
    {
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-wp2b", OneGoodOneRejected);
        var pending = await H.Stored("k-wp2b");
        await H.Touch(pending.Id, u => u.Set(x => x.PostingAttempt, 4).Set("Lines.0.PostedAttempt", 4));
        StopRejecting();

        var result = retry ? await H.Retry(pending.GrnId) : await H.Record("k-wp2b", OneGoodOneRejected);

        Assert.True(result.IsSuccessful);
        var stored = await H.Stored("k-wp2b");
        Assert.Equal(GrnStatus.Posted, stored.Status);
        Assert.Equal(5, stored.PostingAttempt);
        Assert.Contains(Upstream.Movements, m => m.IdempotencyKey == "k-wp2b#a5#0");
    }

    // ── AC-28: INVENTORY answered 201 but the line write did not happen ────────────────────────────────────────────

    [Fact]
    public async Task AC28_a_crash_between_inventorys_201_and_the_line_write_is_healed_by_the_replay_with_the_same_key()
    {
        var saves = 0;
        H.Repository.BeforeSave = entity =>
        {
            // fail the write that would store line 1's transaction id (it is the first save that carries it)
            if (!string.IsNullOrEmpty(entity.Lines[1].InventoryTransactionId) && saves++ == 0)
            {
                throw new IOException("process died after INVENTORY's 201 (injected)");
            }
        };

        await Assert.ThrowsAsync<IOException>(() => H.Record("k-crash", Line(), Line(itemId: Item2), Line(quantity: "3")));

        var crashed = await H.Stored("k-crash");
        Assert.Equal(GrnPostingState.InProgress, crashed.PostingState);
        Assert.Equal(string.Empty, crashed.Lines[1].InventoryTransactionId);              // INVENTORY has it, the GRN does not
        Assert.Equal(2, Upstream.Ledger.Count);

        Clock.Advance(TimeSpan.FromSeconds(61));                                          // the dead request's lease lapses
        var result = await H.Record("k-crash", Line(), Line(itemId: Item2), Line(quantity: "3"));

        Assert.Equal(201, result.StatusCode);
        var stored = await H.Stored("k-crash");
        Assert.Equal(3, Upstream.Ledger.Count);                                           // ONE movement per line — line 1 was a replay
        Assert.Equal(Upstream.Ledger.Select(m => m.TransactionId), stored.Lines.Select(l => l.InventoryTransactionId));
        Assert.Equal(2, Upstream.Movements.Count(m => m.IdempotencyKey == "k-crash#a1#1"));
    }

    // ── AC-33: the key of a deleted receipt ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC33_the_key_of_a_soft_deleted_grn_is_never_reused()
    {
        await H.Record("k-del", OneGoodOneRejected);                                     // Compensated
        var stored = await H.Stored("k-del");
        Assert.True((await H.Delete(stored.GrnId)).IsSuccessful);
        var deleted = await H.Stored("k-del");
        var calls = Upstream.CallCount;
        var reads = H.Repository.Reads;

        var again = await H.Record("k-del", OneGoodOneRejected);

        Assert.Equal(409, again.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", again.Errors);
        Assert.Equal(calls, Upstream.CallCount);                                          // LOCATION / TRACE / INVENTORY: 0
        Assert.Equal(1, await H.Count());                                                 // no new document
        Assert.Equal(deleted.Version, (await H.Stored("k-del")).Version);                 // the deleted one is untouched
        Assert.True(H.Repository.Reads - reads <= 2);                                     // no re-read loop

        // another company's same key is an independent receipt
        Upstream.Locations[Location] = new FakeUpstream.Location("Active", true, LeB, Warehouse);
        StopRejecting();
        Assert.Equal(201, (await Harness(le: LeB).Record("k-del", OneGoodOneRejected)).StatusCode);
        Assert.Equal(2, await H.Count());
    }

    [Fact]
    public async Task AC33_a_grn_deleted_between_the_lookup_and_the_lease_is_409_on_the_key_path()
    {
        Upstream.Script(c => c.IsReceipt, _ => FakeUpstream.Error(503, "INVENTORY_UNAVAILABLE"));
        await H.Record("k-race", Line());
        var draft = await H.Stored("k-race");
        var calls = Upstream.CallCount;
        H.Repository.BeforeAcquire = () => H.SoftDeleteDirectly(draft.Id);               // the lookup saw it alive

        var result = await H.Record("k-race", Line());

        Assert.Equal(409, result.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", result.Errors);
        Assert.Equal(calls, Upstream.CallCount);
    }

    // ── AC-34: a serial-controlled line ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC34_serials_go_with_the_receipt_in_order_on_every_attempt_and_never_with_the_compensation()
    {
        var serials = new List<string> { "SN-2", "SN-1" };
        var first = await H.Record("k-serial", Line(serialIds: serials), RejectedLine());

        Assert.Equal(422, first.StatusCode);                                              // line 1 refused → compensation
        var reversal = Assert.Single(Upstream.Snapshot(), c => c.IsReversal);
        Assert.False(reversal.Json!.ContainsKey("serialIds"));                            // INVENTORY would answer 400 otherwise
        Assert.Equal(GrnPostingState.Compensated, (await H.Stored("k-serial")).PostingState);
        Assert.All(serials, s => Assert.Equal("Consumed", Upstream.Serials[s]));

        StopRejecting();
        var second = await H.Record("k-serial", Line(serialIds: serials), RejectedLine());

        Assert.Equal(201, second.StatusCode);
        var receipts = Upstream.Movements.Where(m => m.IsReceipt && m.Json!.ContainsKey("serialIds")).ToList();
        Assert.Equal(["k-serial#a1#0", "k-serial#a2#0"], receipts.Select(r => r.IdempotencyKey));
        Assert.All(receipts, r => Assert.Equal(serials, r.Json!["serialIds"]!.AsArray().Select(s => s!.GetValue<string>())));
        Assert.All(serials, s => Assert.Equal("Active", Upstream.Serials[s]));

        // a serial that is already Active is a definite rejection: the code passes through, the draft is compensated
        var duplicate = await H.Record("k-serial-dup", Line(itemId: Item2), Line(serialIds: ["SN-1"]));
        Assert.Equal(422, duplicate.StatusCode);
        Assert.Contains("SERIAL_ALREADY_EXISTS", duplicate.Errors);
        Assert.Equal(GrnPostingState.Compensated, (await H.Stored("k-serial-dup")).PostingState);
    }

    // ── WP-AC-4: Reversed receipts ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task WP_AC4_a_reversed_grn_is_completed_for_the_key_rules()
    {
        // (a) written before FU01: Status = Reversed, no PostingState, no fingerprint → the existing GRN, no call
        var legacy = await H.SeedLegacy("k-old-reversed", GrnStatus.Reversed);
        var replay = await H.Record("k-old-reversed", Line());
        Assert.Equal(201, replay.StatusCode);
        Assert.Equal(legacy, replay.Data!.GrnId);
        Assert.Equal(GrnStatus.Reversed, replay.Data.Status);
        Assert.Equal(0, Upstream.CallCount);

        // (b) recorded with FU01, then reversed: PostingState stays Completed
        var posted = await H.Record("k-rev", Line(quantity: "4"));
        Upstream.Script(c => c.IsReversal, _ => FakeUpstream.Json(201, new JsonObject { ["transactionId"] = Guid.NewGuid().ToString("D") }));
        var reversed = await H.Reverse(posted.Data!.GrnId);
        Assert.True(reversed.IsSuccessful);
        var stored = await H.Stored("k-rev");
        Assert.Equal(GrnStatus.Reversed, stored.Status);
        Assert.Equal(GrnPostingState.Completed, stored.PostingState);
        Assert.NotNull(stored.ReverseStartedAt);
        Assert.Equal(0, stored.ReverseStartedAt!.Value.Ticks % TimeSpan.TicksPerMillisecond);
        Assert.Null(stored.ClaimToken);

        var calls = Upstream.CallCount;
        var same = await H.Record("k-rev", Line(quantity: "4"));
        Assert.Equal(201, same.StatusCode);
        Assert.Equal(GrnStatus.Reversed, same.Data!.Status);
        var other = await H.Record("k-rev", Line(quantity: "5"));
        Assert.Equal(409, other.StatusCode);
        Assert.Contains("IDEMPOTENCY_KEY_REUSED", other.Errors);
        Assert.Equal(calls, Upstream.CallCount);
    }

    /// <summary>INVENTORY-BUNDLE's <c>MovementRequest</c>, read from the contract file (not a copy).</summary>
    private static (List<string> Required, List<string> Properties) MovementRequestSchema()
    {
        var path = Path.Combine(GrnUpstreamClientTests.RepoRoot(), "docs", "analysis", "contracts", "inventory-bundle.openapi.yaml");
        var yaml = new YamlStream();
        using (var reader = new StreamReader(path))
        {
            yaml.Load(reader);
        }

        var root = (YamlMappingNode)yaml.Documents[0].RootNode;
        Assert.StartsWith("1.8.", ((YamlScalarNode)((YamlMappingNode)root["info"])["version"]).Value);
        var schema = (YamlMappingNode)((YamlMappingNode)((YamlMappingNode)root["components"])["schemas"])["MovementRequest"];
        return (
            ((YamlSequenceNode)schema["required"]).Select(n => ((YamlScalarNode)n).Value!).ToList(),
            ((YamlMappingNode)schema["properties"]).Children.Keys.Select(k => ((YamlScalarNode)k).Value!).ToList());
    }
}
