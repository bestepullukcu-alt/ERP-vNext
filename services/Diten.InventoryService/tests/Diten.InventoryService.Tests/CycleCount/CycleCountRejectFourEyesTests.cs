using System.Text.Json;
using Xunit;
using static Diten.InventoryService.Tests.CycleCounting.CycleCountScenario;

namespace Diten.InventoryService.Tests.CycleCounting;

/// <summary>
/// MOD-0181 DL-7 — four eyes on reject (pack r9 / 9b, owner decision AA-7 / D-26; §8.5, §13, §14; AC-53, AC-54, AC-55, AC-56) over the REAL host and
/// the REAL ledger. The line's counter (<c>CountedBy</c>) and the count's submitter (<c>SubmittedBy</c>) may not reject — 403
/// <c>COUNT_SELF_APPROVAL_FORBIDDEN</c>, nothing written — in both reject states: (a) <c>AwaitingApproval</c>, (b) <c>Approved</c> +
/// <c>Adjustment.Refused</c> (the AC-27 set-up). Recount and resolve-integrity stay outside four eyes. The four-eyes check sits AFTER
/// <c>CanReject</c> (9b, F-1): a Rejected line answers the counter 409, not 403. Every 403 body is measured against the frozen WMS-COUNT-BUNDLE
/// with <see cref="CycleCountContract.CodeProblem"/> (an undeclared 403 is measured as AuthError by the contract handler, so the code list is
/// checked here — AC-58 (e)).
/// </summary>
public sealed class CycleCountRejectFourEyesTests(CycleCountApiFactory factory) : IClassFixture<CycleCountApiFactory>
{
    private static string Status(JsonElement line) => line.GetProperty("status").GetString()!;

    private static string AdjustmentStatus(JsonElement line) => line.GetProperty("adjustment").GetProperty("status").GetString()!;

    private static string DecisionText(JsonElement line) => line.TryGetProperty("decision", out var d) ? d.GetRawText() : "";

    /// <summary>
    /// A submitted count whose lines <paramref name="counter"/> counted and <paramref name="submitter"/> submitted (stock 10, counted 8 → −2). With
    /// <paramref name="refused"/> the one line is approved by the scenario's approver and the ledger refuses the loss (AC-27: a reservation of 8
    /// would be uncovered; stock 10, counted 1 → −9) → <c>Approved</c> + <c>Refused</c>. With <paramref name="twoLines"/> a second line in
    /// <c>BinB</c> keeps the count <c>Submitted</c> after the first is decided.
    /// </summary>
    private static async Task<(string CountId, List<string> LineIds)> SplitAsync(CycleCountScenario s, Guid counter, Guid submitter, bool refused = false,
        bool twoLines = false)
    {
        await s.ReceiveAsync(10, s.BinA);
        if (twoLines) await s.ReceiveAsync(10, s.BinB);
        if (refused) await s.Inventory.ReserveExpectingAsync(s.Inventory.Reservation("8"), 201);
        var released = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: twoLines ? [s.BinA, s.BinB] : [s.BinA])));
        var countId = Id(released);
        var lines = await s.LinesAsync(countId);
        Assert.Equal(twoLines ? 2 : 1, lines.Count);
        foreach (var open in lines)
            await Expect(s.RecordAsync(countId, LineId(open), refused ? "1" : "8", ETag(open), token: s.TokenFor(counter, Read, CountsRecord)), 200);
        await Expect(s.SubmitAsync(countId, ETag(await s.CurrentAsync(countId)), token: s.TokenFor(submitter, Read, CountsRecord)), 200);
        var ids = lines.Select(LineId).ToList();
        if (refused)
        {
            var answered = await Expect(s.ApproveAsync(await s.LineAsync(countId, ids[0])), 200);
            Assert.Equal("Approved", Status(answered));
            Assert.Equal("Refused", AdjustmentStatus(answered));
        }

        return (countId, ids);
    }

    /// <summary>A reject answered 403 <c>COUNT_SELF_APPROVAL_FORBIDDEN</c> whose code the frozen contract lists for <c>rejectCountVariance</c>.</summary>
    private static async Task AssertForbiddenAsync(CycleCountScenario s, JsonElement line, Guid user, string? key = null)
    {
        using var response = await s.RejectAsync(line, key: key, token: s.TokenFor(user, ApproverKeys)); // the reject key included
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(403 == (int)response.StatusCode, $"expected 403, got {(int)response.StatusCode}: {body}");
        Assert.Equal("COUNT_SELF_APPROVAL_FORBIDDEN", JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("code").GetString());
        var operation = CycleCountContract.Match("POST", $"/api/warehouse/count-variances/{LineId(line)}/reject");
        Assert.NotNull(operation);
        Assert.Equal("rejectCountVariance", operation.OperationId);
        Assert.Null(CycleCountContract.CodeProblem(operation, 403, body));
    }

    /// <summary>Nothing moved: the line's status, decision and version, the count's events, the central audit rows, the ledger.</summary>
    private static async Task<Func<Task>> SnapshotAsync(CycleCountScenario s, string countId, string lineId)
    {
        var line = await s.LineAsync(countId, lineId);
        var events = s.Events(countId).Count;
        var rejects = s.CentralRows("RejectCountVarianceCommand").Count;
        var movements = s.CountMovements();
        return async () =>
        {
            var now = await s.LineAsync(countId, lineId);
            Assert.Equal(Status(line), Status(now));
            Assert.Equal(DecisionText(line), DecisionText(now));
            Assert.Equal(line.GetProperty("version").GetInt32(), now.GetProperty("version").GetInt32());
            Assert.Equal(events, s.Events(countId).Count);
            Assert.Equal(rejects, s.CentralRows("RejectCountVarianceCommand").Count);
            Assert.Equal(movements, s.CountMovements());
        };
    }

    private static int RejectedEvents(CycleCountScenario s, string countId, string lineId)
        => s.Events(countId).Count(e => e["Kind"].AsString == "Rejected" && e.Contains("LineId") && e["LineId"].ToString() == lineId);

    // ── AC-53 — the counter ─────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)] // (a) AwaitingApproval
    [InlineData(true)] // (b) Approved + Refused
    public async Task AC53_the_counter_may_not_reject_403_and_nothing_is_written(bool refused)
    {
        var s = new CycleCountScenario(factory);
        var counter = Guid.NewGuid();
        var (countId, ids) = await SplitAsync(s, counter, Guid.NewGuid(), refused);
        var line = await s.LineAsync(countId, ids[0]);
        Assert.Equal(refused ? "Approved" : "AwaitingApproval", Status(line));
        var unchanged = await SnapshotAsync(s, countId, ids[0]);

        await AssertForbiddenAsync(s, line, counter);

        await unchanged();
        Assert.Equal(0, RejectedEvents(s, countId, ids[0]));
        Assert.Empty(s.CentralRows("RejectCountVarianceCommand"));
        Assert.Equal(0, s.CountMovements());
        Assert.Equal("Submitted", (await s.CurrentAsync(countId)).GetProperty("status").GetString());
    }

    // ── AC-54 — the submitter (who did not count) ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC54_the_submitter_who_did_not_count_may_not_reject_403_and_nothing_is_written(bool refused)
    {
        var s = new CycleCountScenario(factory);
        var submitter = Guid.NewGuid();
        var (countId, ids) = await SplitAsync(s, Guid.NewGuid(), submitter, refused);
        var line = await s.LineAsync(countId, ids[0]);
        var unchanged = await SnapshotAsync(s, countId, ids[0]);

        await AssertForbiddenAsync(s, line, submitter);

        await unchanged();
        Assert.Equal(0, RejectedEvents(s, countId, ids[0]));
        Assert.Empty(s.CentralRows("RejectCountVarianceCommand"));
        Assert.Equal(0, s.CountMovements());
    }

    // ── AC-55 — another user rejects; recount and resolve-integrity stay outside four eyes ─────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC55_another_user_rejects_200_even_after_the_counters_403(bool refused)
    {
        var s = new CycleCountScenario(factory);
        var counter = Guid.NewGuid();
        var submitter = Guid.NewGuid();
        var (countId, ids) = await SplitAsync(s, counter, submitter, refused);
        var line = await s.LineAsync(countId, ids[0]);
        await AssertForbiddenAsync(s, line, counter);
        await AssertForbiddenAsync(s, line, submitter);

        var rejected = await Expect(s.RejectAsync(line), 200); // the scenario's approver: neither the counter nor the submitter
        Assert.Equal("Rejected", Status(rejected));
        var decision = rejected.GetProperty("decision");
        Assert.Equal("Rejected", decision.GetProperty("kind").GetString());
        Assert.Equal("User", decision.GetProperty("source").GetString());
        Assert.Equal(s.Approver.ToString("D"), decision.GetProperty("by").GetString());
        Assert.Equal(Reason, decision.GetProperty("reason").GetString());
        Assert.Equal(0, s.CountMovements());
        Assert.Equal(1, RejectedEvents(s, countId, ids[0]));
        Assert.Single(s.CentralRows("RejectCountVarianceCommand"));
        Assert.Equal("Closed", (await s.CurrentAsync(countId)).GetProperty("status").GetString());
    }

    [Fact]
    public async Task AC55R_the_counter_may_still_recount_the_line_recount_is_outside_four_eyes()
    {
        var s = new CycleCountScenario(factory);
        var counter = Guid.NewGuid();
        var (countId, ids) = await SplitAsync(s, counter, counter);
        await AssertForbiddenAsync(s, await s.LineAsync(countId, ids[0]), counter);

        // the recount answer is 201 Created (a new count — WMS-COUNT-BUNDLE requestCountRecount); no four-eyes 403
        var recount = await Expect(s.RecountAsync(countId, ETag(await s.CurrentAsync(countId)), ids, token: s.TokenFor(counter, ApproverKeys)), 201);
        Assert.Equal(countId, recount.GetProperty("recountOfId").GetString());
        Assert.Equal("Recounted", Status(await s.LineAsync(countId, ids[0])));
        Assert.Equal(0, s.CountMovements());
    }

    [Fact]
    public async Task AC55I_the_counter_may_still_resolve_an_integrity_error_with_Reject_resolve_integrity_is_outside_four_eyes()
    {
        var s = new CycleCountScenario(factory);
        var (countId, line) = await s.SubmittedLineAsync(10, 12); // +2, counted AND submitted by the scenario's user
        var body = s.Inventory.Movement("COUNT_GAIN", Q(1)); // AC-26: the line's key held by another payload (1, not 2)
        body["idempotencyKey"] = "cycle-count:" + LineId(line);
        body["toWarehouseId"] = s.Inventory.Warehouse;
        body["toLocationId"] = s.BinA.ToString("D");
        body["sourceModule"] = "MOD-0181";
        body["sourceType"] = "CYCLE_COUNT";
        body["sourceDocumentId"] = countId;
        body["sourceLineId"] = LineId(line);
        body["transactionDate"] = "2026-10-01T10:00:00Z";
        await s.Inventory.PostExpectingAsync(body, 201);
        Assert.Equal("COUNT_ADJUSTMENT_INTEGRITY", await ErrorCode(s.ApproveAsync(line), 409));
        var integrity = await s.LineAsync(countId, LineId(line));
        Assert.Equal("IntegrityError", AdjustmentStatus(integrity));

        var resolved = await Expect(s.ResolveAsync(integrity, "Reject", token: s.TokenFor(s.User, ApproverKeys)), 200);
        Assert.Equal("Rejected", Status(resolved));
        Assert.Equal("IntegrityError", AdjustmentStatus(resolved));
        Assert.Equal("Reject", resolved.GetProperty("integrityResolution").GetProperty("kind").GetString());
        Assert.Equal(s.User.ToString("D"), resolved.GetProperty("integrityResolution").GetProperty("by").GetString());
        Assert.Single(s.CountLedgerMovements()); // only the holder — no new movement
    }

    // ── AC-56 — repeated requests ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC56_replays_the_counters_403_leaves_no_key_and_the_counter_never_replays_anothers_key()
    {
        var s = new CycleCountScenario(factory);
        var counter = Guid.NewGuid();
        var (countId, ids) = await SplitAsync(s, counter, Guid.NewGuid(), twoLines: true);
        var before = await s.LineAsync(countId, ids[0]);

        // (ii) the counter's 403 under one key, again under the same key → 403 again (a 403 leaves no replay record)
        var counterKey = NewKey();
        await AssertForbiddenAsync(s, before, counter, counterKey);
        await AssertForbiddenAsync(s, before, counter, counterKey);

        // (i) another user's reject, replayed with the same key and body → 200, one event, one central row
        var key = NewKey();
        var rejected = await Expect(s.RejectAsync(before, key: key), 200);
        Assert.Equal("Rejected", Status(rejected));
        var replay = await Expect(s.RejectAsync(before, key: key), 200);
        Assert.Equal(rejected.GetProperty("version").GetInt32(), replay.GetProperty("version").GetInt32());
        Assert.Equal(1, RejectedEvents(s, countId, ids[0]));
        Assert.Single(s.CentralRows("RejectCountVarianceCommand"));

        // (iii) the same key with another reason → 400
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", await ErrorCode(s.RejectAsync(before, reason: "baska gerekce", key: key), 400));

        var unchanged = await SnapshotAsync(s, countId, ids[0]);
        // (iv) the counter, the other's key and body, the CURRENT If-Match → no replay (the key is the caller's), CanReject → 409, not 403
        var current = await s.LineAsync(countId, ids[0]);
        var refusal = await Expect(s.RejectAsync(current, key: key, token: s.TokenFor(counter, ApproverKeys)), 409);
        Assert.Equal("COUNT_INVALID_STATE", refusal.GetProperty("error").GetProperty("code").GetString());
        Assert.Equal("Rejected", refusal.GetProperty("error").GetProperty("details").GetProperty("lineStatus").GetString());
        Assert.Equal("Submitted", (await s.CurrentAsync(countId)).GetProperty("status").GetString()); // the second line still awaits
        Assert.Equal("AwaitingApproval", Status(await s.LineAsync(countId, ids[1])));

        // (v) the same request with the If-Match from BEFORE the reject → 409 COUNT_CONFLICT
        Assert.Equal("COUNT_CONFLICT", await ErrorCode(s.RejectAsync(before, key: key, token: s.TokenFor(counter, ApproverKeys)), 409));

        await unchanged();
        Assert.Equal(s.Approver.ToString("D"), (await s.LineAsync(countId, ids[0])).GetProperty("decision").GetProperty("by").GetString());
        Assert.Equal(1, RejectedEvents(s, countId, ids[0]));
        Assert.Single(s.CentralRows("RejectCountVarianceCommand"));
    }
}
