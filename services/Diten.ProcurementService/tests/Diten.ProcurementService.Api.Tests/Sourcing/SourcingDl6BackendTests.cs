using Diten.ProcurementService.Api.Tests.Contracting;
using Diten.ProcurementService.Api.Tests.Suppliers;
using Diten.ProcurementService.Application.Features.Sourcing;
using Diten.ProcurementService.Application.Features.Sourcing.Commands;
using Diten.ProcurementService.Application.Features.Sourcing.Handlers.CommandHandlers;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using FluentValidation;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// MOD-0145 DL-6 (WP-0144-0145-STATES-01 DL-2) — the PRODUCTION handlers <see cref="RecordBidEvaluationHandler"/> and
/// <see cref="AwardRfxEventHandler"/> over the tenant + company scoped <see cref="FakeRfxRepository"/>, with a pinned clock
/// (<see cref="FixedClock"/>; no real "now" in the closing rules): pack §16 AC-7, AC-8, V-3, W-1 (Revizyon 4 / 5), AC-10,
/// AC-H7 order and the 403 → 404 → 409 → 422 order below the permission check. The transaction, the audit row and real
/// concurrency are measured on the real host (<see cref="SourcingDl6HostTests"/>, <see cref="SourcingRepositoryRaceTests"/>).
/// </summary>
public sealed class SourcingDl6BackendTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid CompanyA = Guid.NewGuid();
    private static readonly Guid CompanyB = Guid.NewGuid();
    private const string Item1 = "b1f2c3d4-0000-0000-0000-000000000001";

    /// <summary>The closing date of a "closing" RFx: far ahead of the real clock (bids are taken by SubmitBidHandler's real clock).</summary>
    private static readonly DateTimeOffset ClosesAt = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private sealed class Fixture
    {
        public readonly List<RfxEvent> RfxStore = new();
        public readonly List<Bid> BidStore = new();
        public readonly List<Supplier> SupplierStore = new();
        public readonly FixedClock Clock = new(ClosesAt.AddDays(-10));
        public FakeRfxRepository Rfx = null!;
        public FakeSupplierRepository Suppliers = null!;

        public RecordBidEvaluationHandler Score() => new(Rfx, Clock);
        public AwardRfxEventHandler Award() => new(Rfx, Clock);
        public SubmitBidHandler Bid() => new(Rfx, Suppliers, new FakeProductReferenceValidator(new[] { Item1 }));
    }

    private static Fixture NewFixture(Guid? company = null)
    {
        var f = new Fixture();
        f.Rfx = new FakeRfxRepository(f.RfxStore, f.BidStore, Tenant, company ?? CompanyA);
        f.Suppliers = new FakeSupplierRepository(f.SupplierStore, Tenant, company ?? CompanyA);
        return f;
    }

    private static RfxEvent SeedRfx(Fixture f, RfxStatus status = RfxStatus.Published, DateTimeOffset? closesAt = null, Guid? company = null)
    {
        var rfx = new RfxEvent
        {
            RfxId = "RFX-" + Guid.NewGuid().ToString("N")[..8], Title = "Seeded", Status = status, ClosesAt = closesAt,
            Lines = [new RfxLine { ItemId = Item1, Quantity = "1", UomId = "EA" }], TenantId = Tenant, LegalEntityId = company ?? CompanyA
        };
        f.RfxStore.Add(rfx);
        return rfx;
    }

    private static Bid SeedBid(Fixture f, RfxEvent rfx, string supplier = "SUP-1")
    {
        var bid = new Bid
        {
            BidId = "BID-" + Guid.NewGuid().ToString("N")[..8], RfxId = rfx.RfxId, SupplierId = supplier,
            Lines = [new BidLine { ItemId = Item1, UnitPrice = "9.5" }], TenantId = rfx.TenantId, LegalEntityId = rfx.LegalEntityId
        };
        f.BidStore.Add(bid);
        return bid;
    }

    private static RecordBidEvaluationCommand Score(RfxEvent rfx, Bid bid, string? score = "87.5", string? ifMatch = "0", string? key = "k-1") =>
        new(rfx.RfxId, bid.BidId, score, ifMatch, key);

    private static string Outcome<T>(Response<T> response) =>
        response.IsSuccessful ? response.StatusCode.ToString() : $"{response.StatusCode} {response.Errors?.FirstOrDefault()}";

    // ============================================================================ AC-7, AC-8 — the score, Evaluating, the bid gate
    [Fact]
    public async Task The_first_score_writes_the_score_moves_the_rfx_to_Evaluating_and_closes_bidding()
    {
        var f = NewFixture();
        await f.Suppliers.CreateAsync(new Supplier { SupplierId = "SUP-2", Name = "SUP-2", Status = SupplierStatus.Active }, default);
        var rfx = SeedRfx(f);   // no closing date
        var first = SeedBid(f, rfx);
        var second = SeedBid(f, rfx, "SUP-2");

        var scored = await f.Score().Handle(Score(rfx, first, " 87.5 "), default);
        Assert.Equal("200", Outcome(scored));
        Assert.Equal(("87.5", 1), (scored.Data!.EvaluationScore, scored.Data.Version));
        Assert.Equal(RfxStatus.Evaluating, f.RfxStore.Single().Status);
        Assert.Equal("k-1", f.BidStore.Single(b => b.BidId == first.BidId).EvaluationIdempotencyKey);

        // AC-8: no new bid on an Evaluating RFx (SubmitBidHandler unchanged)
        var bid = await f.Bid().Handle(new SubmitBidCommand(rfx.RfxId, "SUP-2", [new BidLineInput(Item1, "1", null)], "b-new"), default);
        Assert.Equal("409 INVALID_STATE", Outcome(bid));
        Assert.Equal(2, f.BidStore.Count);

        // the second bid is scored; the RFx is not moved again
        Assert.Equal("200", Outcome(await f.Score().Handle(Score(rfx, second, "12", key: "k-2"), default)));
        Assert.Equal((RfxStatus.Evaluating, 1), (f.RfxStore.Single().Status, f.RfxStore.Single().Version));

        // S28: a NEW key + the current If-Match changes the score
        var changed = await f.Score().Handle(Score(rfx, first, "90", ifMatch: "1", key: "k-3"), default);
        Assert.Equal(("90", 2), (changed.Data!.EvaluationScore, changed.Data.Version));
    }

    [Theory]
    [InlineData("1.5e2")]
    [InlineData("1e3")]
    [InlineData("-1")]
    [InlineData("-0.5")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("12,5")]
    [InlineData("abc")]
    public async Task A_float_negative_empty_or_non_decimal_score_is_422_and_nothing_is_written(string? score)
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var bid = SeedBid(f, rfx);

        Assert.Equal("422 VALIDATION_FAILED", Outcome(await f.Score().Handle(Score(rfx, bid, score), default)));
        Assert.Equal((0, (string?)null, RfxStatus.Published, 0), (f.Rfx.Writes, bid.EvaluationScore, rfx.Status, rfx.Version));

        // control: a plain decimal ≥ 0 (zero included) is accepted on the same records
        Assert.Equal("200", Outcome(await f.Score().Handle(Score(rfx, bid, "0", key: "k-ok"), default)));
    }

    [Fact]
    public async Task Another_rfxs_bid_an_unknown_bid_an_unknown_rfx_and_another_companys_rfx_are_404()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var other = SeedRfx(f);
        var othersBid = SeedBid(f, other);

        Assert.Equal("404 NOT_FOUND", Outcome(await f.Score().Handle(Score(rfx, othersBid), default)));
        Assert.Equal("404 NOT_FOUND", Outcome(await f.Score().Handle(new RecordBidEvaluationCommand(rfx.RfxId, "BID-NONE", "1", "0", "k"), default)));
        Assert.Equal("404 NOT_FOUND", Outcome(await f.Score().Handle(new RecordBidEvaluationCommand("RFX-NONE", othersBid.BidId, "1", "0", "k"), default)));

        // the same stores seen from company B
        var b = new RecordBidEvaluationHandler(new FakeRfxRepository(f.RfxStore, f.BidStore, Tenant, CompanyB), f.Clock);
        Assert.Equal("404 NOT_FOUND", Outcome(await b.Handle(Score(other, othersBid), default)));
        Assert.Equal(0, f.Rfx.Writes);
        Assert.Null(othersBid.EvaluationScore);
    }

    [Theory]
    [InlineData(RfxStatus.Draft)]
    [InlineData(RfxStatus.Awarded)]
    [InlineData(RfxStatus.Closed)]
    [InlineData(RfxStatus.Cancelled)]
    public async Task A_score_on_a_Draft_Awarded_Closed_or_Cancelled_rfx_is_409_even_with_an_invalid_body(RfxStatus status)
    {
        var f = NewFixture();
        var rfx = SeedRfx(f, status);
        var bid = SeedBid(f, rfx);

        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid), default)));
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid, "-1", ifMatch: null, key: null), default)));
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid, ifMatch: "7"), default)));
        Assert.Equal((0, (string?)null, status), (f.Rfx.Writes, bid.EvaluationScore, rfx.Status));
    }

    // ============================================================================ V-3 — the score waits for the closing date
    [Fact]
    public async Task Before_the_closing_date_a_score_is_409_bids_are_still_taken_at_the_boundary_too_and_after_it_the_score_is_200()
    {
        var f = NewFixture();
        await f.Suppliers.CreateAsync(new Supplier { SupplierId = "SUP-2", Name = "SUP-2", Status = SupplierStatus.Active }, default);
        var rfx = SeedRfx(f, closesAt: ClosesAt);
        var bid = SeedBid(f, rfx);

        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid), default)));
        Assert.Equal((RfxStatus.Published, (string?)null, 0), (rfx.Status, bid.EvaluationScore, f.Rfx.Writes));

        // the attempt did not close bidding (the real clock is before 2030)
        Assert.Equal("201", Outcome(await f.Bid().Handle(new SubmitBidCommand(rfx.RfxId, "SUP-2", [new BidLineInput(Item1, "1", null)], "b-2"), default)));

        // S18: now = closesAt → still 409
        f.Clock.UtcNow = ClosesAt;
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid), default)));

        // one tick later → 200, Evaluating
        f.Clock.UtcNow = ClosesAt.AddTicks(1);
        Assert.Equal("200", Outcome(await f.Score().Handle(Score(rfx, bid), default)));
        Assert.Equal(RfxStatus.Evaluating, rfx.Status);
    }

    [Fact]
    public async Task Before_the_closing_date_a_stale_If_Match_is_409_INVALID_STATE_the_closing_gate_comes_first()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f, closesAt: ClosesAt);
        var bid = SeedBid(f, rfx);
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Score().Handle(Score(rfx, bid, ifMatch: "5"), default)));
    }

    // ============================================================================ Revizyon 3 F-3, H-7 — key, replay, If-Match
    [Fact]
    public async Task Without_a_key_the_score_is_422_and_the_same_key_with_another_score_is_a_replay()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var bid = SeedBid(f, rfx);

        foreach (var key in new[] { null, "", "  " })
        {
            Assert.Equal("422 VALIDATION_FAILED", Outcome(await f.Score().Handle(Score(rfx, bid, key: key), default)));
        }

        Assert.Equal(0, f.Rfx.Writes);
        await f.Score().Handle(Score(rfx, bid, "5", key: "k-1"), default);

        // S20 / S32: the same (last) key with another score and a stale If-Match → the stored bid, no write
        var replay = await f.Score().Handle(Score(rfx, bid, "99", ifMatch: "0", key: "k-1"), default);
        Assert.Equal("200", Outcome(replay));
        Assert.Equal(("5", 1), (replay.Data!.EvaluationScore, replay.Data.Version));
        Assert.Equal(1, f.Rfx.Writes);
    }

    [Fact]
    public async Task If_Match_0_is_valid_minus_1_and_a_stale_version_are_409_a_missing_or_non_integer_one_is_422()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var bid = SeedBid(f, rfx);

        foreach (var ifMatch in new[] { null, "", "abc", "1.0", "W/\"x\"" })
        {
            Assert.Equal("422 VALIDATION_FAILED", Outcome(await f.Score().Handle(Score(rfx, bid, ifMatch: ifMatch), default)));
        }

        Assert.Equal("409 CONCURRENCY_CONFLICT", Outcome(await f.Score().Handle(Score(rfx, bid, ifMatch: "-1"), default)));
        Assert.Equal("409 CONCURRENCY_CONFLICT", Outcome(await f.Score().Handle(Score(rfx, bid, ifMatch: "1"), default)));
        Assert.Equal(0, f.Rfx.Writes);

        // S37: 0 is not "missing"
        var first = await f.Score().Handle(Score(rfx, bid, "5", ifMatch: "0", key: "k-1"), default);
        Assert.Equal(("200", 1), (Outcome(first), first.Data!.Version));
        Assert.Equal("200", Outcome(await f.Score().Handle(Score(rfx, bid, "7", ifMatch: "\"1\"", key: "k-2"), default)));

        // S30 (AC-H7 ii): the old key K1 with the old If-Match cannot write the old score over the new one
        Assert.Equal("409 CONCURRENCY_CONFLICT", Outcome(await f.Score().Handle(Score(rfx, bid, "5", ifMatch: "0", key: "k-1"), default)));
        Assert.Equal(("7", 2), (bid.EvaluationScore, bid.Version));
    }

    [Fact]
    public async Task A_lost_rfx_write_is_409_INVALID_STATE_and_a_lost_bid_write_is_409_CONCURRENCY_CONFLICT()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var bid = SeedBid(f, rfx);
        var repository = new LosingRfxRepository(f.Rfx);

        repository.Lose = BidEvaluationWrite.RfxConflict;
        Assert.Equal("409 INVALID_STATE", Outcome(await new RecordBidEvaluationHandler(repository, f.Clock).Handle(Score(rfx, bid), default)));
        repository.Lose = BidEvaluationWrite.BidConflict;
        Assert.Equal("409 CONCURRENCY_CONFLICT", Outcome(await new RecordBidEvaluationHandler(repository, f.Clock).Handle(Score(rfx, bid, key: "k-2"), default)));
    }

    private sealed class LosingRfxRepository(FakeRfxRepository inner) : IRfxRepository
    {
        public BidEvaluationWrite Lose { get; set; }
        public Task<IReadOnlyList<RfxEvent>> GetAllAsync(RfxStatus? status = null, CancellationToken cancellationToken = default) => inner.GetAllAsync(status, cancellationToken);
        public Task<RfxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => inner.GetByIdAsync(id, cancellationToken);
        public Task<RfxEvent?> GetByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default) => inner.GetByRfxIdAsync(rfxId, cancellationToken);
        public Task<RfxEvent?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) => inner.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        public Task<RfxEvent> CreateAsync(RfxEvent entity, CancellationToken cancellationToken = default) => inner.CreateAsync(entity, cancellationToken);
        public Task<bool> UpdateRfxAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default) => inner.UpdateRfxAsync(entity, expectedVersion, cancellationToken);
        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) => inner.DeleteAsync(id, cancellationToken);
        public Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default) => inner.BulkDeleteAsync(ids, cancellationToken);
        public Task<Bid> CreateBidAsync(Bid entity, CancellationToken cancellationToken = default) => inner.CreateBidAsync(entity, cancellationToken);
        public Task<IReadOnlyList<Bid>> GetBidsByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default) => inner.GetBidsByRfxIdAsync(rfxId, cancellationToken);
        public Task<Bid?> GetBidByBidIdAsync(string bidId, CancellationToken cancellationToken = default) => inner.GetBidByBidIdAsync(bidId, cancellationToken);
        public Task<Bid?> GetBidByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default) => inner.GetBidByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        public Task<BidEvaluationWrite> RecordBidEvaluationAsync(Bid bid, int expectedBidVersion, RfxEvent? rfxToEvaluating, int expectedRfxVersion,
            CancellationToken cancellationToken = default) => Task.FromResult(Lose);
        public Task<bool> AwardAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default) => Task.FromResult(false);
    }

    // ============================================================================ Revizyon 3 F-1 — no validator for the new command
    [Fact]
    public void No_validator_is_registered_for_RecordBidEvaluationCommand()
    {
        var assembly = typeof(RecordBidEvaluationCommand).Assembly;
        var validators = assembly.GetTypes()
            .Where(t => !t.IsAbstract && t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>)
                                                                     && i.GetGenericArguments()[0] == typeof(RecordBidEvaluationCommand)))
            .ToList();
        Assert.Empty(validators);
        // control: the award command has its validator (the scan finds validators)
        Assert.Contains(assembly.GetTypes(), t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>)
                                                                             && i.GetGenericArguments()[0] == typeof(AwardRfxEventCommand)));
    }

    // ============================================================================ W-1 — the award waits for the closing date; AC-10
    [Fact]
    public async Task Before_the_closing_date_an_award_is_409_and_writes_nothing_at_the_boundary_too_after_it_one_RfxAwarded_record()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f, closesAt: ClosesAt);
        var bid = SeedBid(f, rfx);

        Assert.Equal("409 INVALID_STATE", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, bid.BidId, "r", "aw-1"), default)));
        f.Clock.UtcNow = ClosesAt;   // S23
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, bid.BidId, "r", "aw-1"), default)));
        Assert.Equal((RfxStatus.Published, (AwardDecision?)null, (string?)null, 0, 0), (rfx.Status, rfx.Award, rfx.AwardIdempotencyKey, rfx.EmittedEvents.Count, f.Rfx.Writes));

        f.Clock.UtcNow = ClosesAt.AddMinutes(1);
        var awarded = await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, bid.BidId, " best ", "aw-1"), default);
        Assert.Equal("200", Outcome(awarded));
        Assert.Equal(ClosesAt.AddMinutes(1), awarded.Data!.DecidedAt);
        var record = Assert.Single(rfx.EmittedEvents);
        Assert.Equal((rfx.RfxId, bid.BidId, "SUP-1", "best", ClosesAt.AddMinutes(1), (string?)null),
            (record.RfxId, record.AwardedBidId, record.AwardedSupplierId, record.Rationale, record.DecidedAt, record.EvaluationScore));

        // the same key → the award as it was, no second record, no write
        Assert.Equal("200", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, bid.BidId, "other", "aw-1"), default)));
        Assert.Single(rfx.EmittedEvents);
        Assert.Equal(1, f.Rfx.Writes);
    }

    [Fact]
    public async Task The_RfxAwarded_record_carries_the_winning_bids_score_and_a_failed_award_writes_none()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f, RfxStatus.Evaluating);
        var winner = SeedBid(f, rfx);
        winner.EvaluationScore = "87.5";
        SeedBid(f, rfx, "SUP-2").EvaluationScore = "99";

        // a failed award (foreign bid → 404) writes no record
        Assert.Equal("404 NOT_FOUND", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, "BID-NONE", null, "aw-0"), default)));
        Assert.Empty(rfx.EmittedEvents);

        Assert.Equal("200", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, winner.BidId, null, "aw-1"), default)));
        Assert.Equal("87.5", Assert.Single(rfx.EmittedEvents).EvaluationScore);

        // Awarded → 409, still one record
        Assert.Equal("409 INVALID_STATE", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, winner.BidId, null, "aw-2"), default)));
        Assert.Single(rfx.EmittedEvents);
    }

    [Fact]
    public async Task Revizyon_5_F_1_a_foreign_bid_on_an_unclosed_rfx_is_409_and_on_a_closed_one_404()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f, closesAt: ClosesAt);
        SeedBid(f, rfx);
        var foreign = SeedBid(f, SeedRfx(f));

        Assert.Equal("409 INVALID_STATE", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, foreign.BidId, null, "aw-1"), default)));
        f.Clock.UtcNow = ClosesAt.AddDays(1);
        Assert.Equal("404 NOT_FOUND", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, foreign.BidId, null, "aw-1"), default)));
        Assert.Equal(0, f.Rfx.Writes);
    }

    [Fact]
    public async Task Without_a_closing_date_an_award_is_taken_at_any_time()
    {
        var f = NewFixture();
        var rfx = SeedRfx(f);
        var bid = SeedBid(f, rfx);
        Assert.Equal("200", Outcome(await f.Award().Handle(new AwardRfxEventCommand(rfx.RfxId, bid.BidId, null, null), default)));
        Assert.Equal(RfxStatus.Awarded, rfx.Status);
    }

    [Fact]
    public void The_award_answer_and_the_bid_answer_do_not_carry_the_record_or_the_score_key()
    {
        Assert.DoesNotContain(typeof(AwardDecisionDto).GetProperties(), p => p.Name.Contains("Event", StringComparison.Ordinal));
        Assert.DoesNotContain(typeof(BidDto).GetProperties(), p => p.Name.Contains("Idempotency", StringComparison.Ordinal));
        Assert.Contains(typeof(BidDto).GetProperties(), p => p.Name == "Version");
    }
}
