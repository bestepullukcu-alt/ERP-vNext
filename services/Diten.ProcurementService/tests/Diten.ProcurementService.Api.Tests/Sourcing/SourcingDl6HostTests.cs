using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Api.Tests.Contracting;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// MOD-0145 DL-6 (WP-0144-0145-STATES-01 DL-2) on the REAL Procurement host (<see cref="ProcurementApiFactory"/>: Program.cs,
/// the [HasPermission] pipeline, the tenant middleware, BL-501 with RequireEnlistment) over the test's own replica set, a fresh
/// database per test — pack §16 AC-7…AC-13 (service part), V-3, W-1, AC-H7, the empty-body rule and the 403 → 404 → 409 → 422
/// order. The host's <see cref="TimeProvider"/> is pinned (<see cref="FixedClock"/>, settable) so the closing rules never read
/// the real clock; bids taken over HTTP use RFx without a closing date or one far ahead (SubmitBidHandler reads the real
/// clock and does not change — pack §8). Concurrency is forced, not timed: a test hook makes both requests read before
/// either writes (<see cref="Rendezvous"/>).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class SourcingDl6HostTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private static readonly object NoBody = new();
    private const string Events = SourcingIndexConfiguration.RfxCollectionName;
    private const string Bids = SourcingIndexConfiguration.BidCollectionName;

    /// <summary>The host's "now" — before <see cref="Closing"/>, after <see cref="Closed"/>.</summary>
    private static readonly DateTimeOffset Now = new(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Closing = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Closed = new(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);

    private static readonly string[] Permissions =
    [
        "procurement.sourcing.read", "procurement.sourcing.create", "procurement.sourcing.publish", "procurement.sourcing.bid",
        "procurement.sourcing.award", "procurement.sourcing.evaluate", "procurement.sourcing.delete", "procurement.sourcing.bulk-delete"
    ];

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();
    private readonly Guid _otherCompany = Guid.NewGuid();
    private readonly FixedClock _clock = new(Now);
    private ProcurementApiFactory _factory = null!;
    private int _sequence;

    private IMongoDatabase Database => _factory.Database;

    public async Task InitializeAsync()
    {
        await mongo.FreshDatabaseAsync();
        _factory = new ProcurementApiFactory(mongo, "PerLegalEntity", _clock);
        _ = _factory.Server;
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    private string Next(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence):D4}";

    private HttpClient Operator(params string[] permissions) =>
        _factory.ClientFor(_tenant, _company, Guid.NewGuid(), permissions.Length == 0 ? Permissions : permissions);

    private IEnumerable<(string Who, HttpClient Client)> Strangers()
    {
        yield return ("another tenant (same company id)", _factory.ClientFor(_otherTenant, _company, Guid.NewGuid(), Permissions));
        yield return ("another company (same tenant)", _factory.ClientFor(_tenant, _otherCompany, Guid.NewGuid(), Permissions));
    }

    /// <summary>ifMatch / key: null = header absent, "" = empty value. body <see cref="NoBody"/> = Content-Length 0.</summary>
    private static async Task<HttpResponseMessage> Send(HttpClient client, string method, string path, object? body = null, string? ifMatch = null, string? key = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (ReferenceEquals(body, NoBody))
        {
            request.Content = new ByteArrayContent([]);
            request.Content.Headers.ContentLength = 0;
        }
        else if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Web);
        }

        if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        if (key is not null) request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> ScoreAsync(HttpClient client, string rfxId, string bidId, string? score, string? ifMatch, string? key) =>
        Send(client, "POST", $"/api/sourcing/events/{rfxId}/bids/{bidId}/evaluation", new { evaluationScore = score }, ifMatch, key);

    private static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected}, got {(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    private static async Task<string> Outcome(HttpResponseMessage response)
    {
        var status = ((int)response.StatusCode).ToString(System.Globalization.CultureInfo.InvariantCulture);
        var text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text)) return status;
        try
        {
            var root = JsonDocument.Parse(text).RootElement;
            return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("errors", out var errors)
                   && errors.ValueKind == JsonValueKind.Array && errors.GetArrayLength() > 0
                ? $"{status} {errors[0].GetString()}"
                : status;
        }
        catch (JsonException)
        {
            return status;
        }
    }

    private static async Task AssertOutcome(HttpResponseMessage response, string expected, string what)
    {
        var actual = await Outcome(response);
        Assert.True(actual == expected, $"{what}: expected {expected}, got {actual} {await response.Content.ReadAsStringAsync()}");
    }

    private async Task<string> SeedSupplierAsync()
    {
        var code = Next("SUP");
        await Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName).InsertOneAsync(new Supplier
        {
            SupplierId = code, Name = "Supplier " + code, Status = SupplierStatus.Active, TenantId = _tenant, LegalEntityId = _company
        });
        return code;
    }

    private async Task<RfxEvent> SeedRfxAsync(RfxStatus status = RfxStatus.Published, DateTimeOffset? closesAt = null, bool deleted = false)
    {
        var entity = new RfxEvent
        {
            RfxId = Next("RFX"), Type = RfxType.RFQ, Title = "Seeded tender", Status = status, ClosesAt = closesAt,
            Lines = [new RfxLine { ItemId = "ITEM-1", Quantity = "10", UomId = "EA" }],
            TenantId = _tenant, LegalEntityId = _company, IsDeleted = deleted, DeletedAt = deleted ? Now : null
        };
        await Database.GetCollection<RfxEvent>(Events).InsertOneAsync(entity);
        return entity;
    }

    private async Task<Bid> SeedBidAsync(RfxEvent rfx, string? supplier = null)
    {
        var bid = new Bid
        {
            BidId = Next("BID"), RfxId = rfx.RfxId, SupplierId = supplier ?? Next("SUP"),
            Lines = [new BidLine { ItemId = "ITEM-1", UnitPrice = "9.5", LeadTimeDays = 7 }],
            TenantId = _tenant, LegalEntityId = _company
        };
        await Database.GetCollection<Bid>(Bids).InsertOneAsync(bid);
        return bid;
    }

    private async Task<RfxEvent> StoredRfxAsync(Guid id) =>
        await Database.GetCollection<RfxEvent>(Events).Find(x => x.Id == id).SingleAsync();

    private async Task<Bid> StoredBidAsync(Guid id) =>
        await Database.GetCollection<Bid>(Bids).Find(x => x.Id == id).SingleAsync();

    /// <summary>The deliverable central-audit rows of this tenant for one command type (BL-501 outbox, real Mongo).</summary>
    private async Task<List<CentralAuditOutboxRecord>> AuditRowsAsync(string requestType) =>
        (await Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName).Find(r => r.TenantId == _tenant).ToListAsync())
        .Where(r => r.Status == CentralAuditOutboxStatus.Pending && r.RequestType == requestType)
        .ToList();

    private static object BidBody(string supplierId) => new { supplierId, lines = new[] { new { itemId = "ITEM-1", unitPrice = "9.5", leadTimeDays = 7 } } };

    // ============================================================================ AC-7…AC-10, AC-12 — the life cycle over HTTP
    [Fact]
    public async Task Draft_Published_Evaluating_Awarded_over_HTTP_with_versions_one_RfxAwarded_record_and_one_audit_row_per_write()
    {
        var owner = Operator();
        var s1 = await SeedSupplierAsync();
        var s2 = await SeedSupplierAsync();
        var s3 = await SeedSupplierAsync();
        var created = await Data(await Send(owner, "POST", "/api/sourcing/events", new
        {
            type = "RFQ", title = "Lifecycle", invitedSupplierIds = new[] { s1, s2, s3 },
            lines = new[] { new { itemId = "ITEM-1", quantity = "10", uomId = "EA" } }
        }, key: Next("rfx")), HttpStatusCode.Created);
        var code = created.GetProperty("rfxId").GetString()!;
        Assert.Equal("Draft", created.GetProperty("status").GetString());
        Assert.Equal("Published", (await Data(await Send(owner, "POST", $"/api/sourcing/events/{code}/publish", key: Next("pub")))).GetProperty("status").GetString());

        var first = await Data(await Send(owner, "POST", $"/api/sourcing/events/{code}/bids", BidBody(s1), key: Next("bid")), HttpStatusCode.Created);
        var second = await Data(await Send(owner, "POST", $"/api/sourcing/events/{code}/bids", BidBody(s2), key: Next("bid")), HttpStatusCode.Created);
        Assert.Equal(0, first.GetProperty("version").GetInt32());
        var firstId = first.GetProperty("bidId").GetString()!;
        var secondId = second.GetProperty("bidId").GetString()!;

        // AC-7 + AC-H7 F-1: the never-scored bid (version 0) is scored with If-Match: 0
        var scored = await Data(await ScoreAsync(owner, code, firstId, "87.5", "0", "e-1"));
        Assert.Equal(("87.5", 1), (scored.GetProperty("evaluationScore").GetString(), scored.GetProperty("version").GetInt32()));
        Assert.False(scored.TryGetProperty("evaluationIdempotencyKey", out _));
        Assert.Equal("Evaluating", (await Data(await owner.GetAsync($"/api/sourcing/events/{code}"))).GetProperty("status").GetString());

        // AC-8: no new bid on Evaluating; the second bid is scored; the bid list carries score and version
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{code}/bids", BidBody(s3), key: Next("bid")), "409 INVALID_STATE", "bid on Evaluating");
        await Data(await ScoreAsync(owner, code, secondId, "60", "0", "e-2"));
        var list = (await Data(await owner.GetAsync($"/api/sourcing/events/{code}/bids"))).GetProperty("items").EnumerateArray()
            .ToDictionary(b => b.GetProperty("bidId").GetString()!, b => (b.GetProperty("evaluationScore").GetString(), b.GetProperty("version").GetInt32()));
        Assert.Equal(2, list.Count);
        Assert.Equal(("87.5", 1), list[firstId]);
        Assert.Equal(("60", 1), list[secondId]);
        // V-6: the score is read with procurement.sourcing.read only
        await Data(await Operator("procurement.sourcing.read").GetAsync($"/api/sourcing/events/{code}/bids"));

        // the score changes with a new key and the current If-Match
        Assert.Equal("90", (await Data(await ScoreAsync(owner, code, firstId, "90", "1", "e-3"))).GetProperty("evaluationScore").GetString());

        // AC-9 / AC-10: the award; one embedded RfxAwarded record with the winner's score; the same key writes no second one
        var award = await Data(await Send(owner, "POST", $"/api/sourcing/events/{code}/award", new { awardedBidId = firstId, rationale = "best score" }, key: "aw-1"));
        Assert.Equal(Now, award.GetProperty("decidedAt").GetDateTimeOffset());
        Assert.False(award.TryGetProperty("emittedEvents", out _));
        await Data(await Send(owner, "POST", $"/api/sourcing/events/{code}/award", new { awardedBidId = secondId }, key: "aw-1"));
        var rfxId = (await Database.GetCollection<RfxEvent>(Events).Find(x => x.RfxId == code).SingleAsync()).Id;
        var stored = await StoredRfxAsync(rfxId);
        Assert.Equal(RfxStatus.Awarded, stored.Status);
        var record = Assert.Single(stored.EmittedEvents);
        Assert.Equal((code, firstId, s1, "best score", Now, "90"),
            (record.RfxId, record.AwardedBidId, record.AwardedSupplierId, record.Rationale, record.DecidedAt, record.EvaluationScore));

        // AC-8: Awarded → 409
        await AssertOutcome(await ScoreAsync(owner, code, secondId, "1", "1", "e-4"), "409 INVALID_STATE", "score on Awarded");

        // AC-12: one row per written command; replays and refusals none
        var firstBid = await Database.GetCollection<Bid>(Bids).Find(x => x.BidId == firstId).SingleAsync();
        var evaluations = await AuditRowsAsync("RecordBidEvaluationCommand");
        Assert.Equal(3, evaluations.Count);
        Assert.All(evaluations, r => Assert.Equal(("Update", "Bid", "procurement-sourcing", "MasterData"), (r.Operation, r.EntityType, r.SourceModule, r.Category)));
        Assert.Equal(2, evaluations.Count(r => r.EntityId == firstBid.Id));
        var awards = Assert.Single(await AuditRowsAsync("AwardRfxEventCommand"));
        Assert.Equal((rfxId, "LifecycleTransition", "RfxEvent", "procurement-sourcing", "MasterData"),
            (awards.EntityId!.Value, awards.Operation, awards.EntityType, awards.SourceModule, awards.Category));
    }

    // ============================================================================ V-3 — scoring waits for the closing date
    [Fact]
    public async Task Before_the_closing_date_a_score_is_409_bids_are_taken_and_after_it_the_score_moves_the_rfx_and_bids_stop()
    {
        var owner = Operator();
        var supplier = await SeedSupplierAsync();
        var rfx = await SeedRfxAsync(closesAt: Closing);
        var bid = await SeedBidAsync(rfx);

        await AssertOutcome(await ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "0", "e-1"), "409 INVALID_STATE", "before closing");
        await AssertOutcome(await ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "3", "e-1"), "409 INVALID_STATE", "before closing, stale If-Match");
        Assert.Equal((RfxStatus.Published, 0), ((await StoredRfxAsync(rfx.Id)).Status, (await StoredRfxAsync(rfx.Id)).Version));
        Assert.Null((await StoredBidAsync(bid.Id)).EvaluationScore);
        Assert.Empty(await AuditRowsAsync("RecordBidEvaluationCommand"));
        await Data(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/bids", BidBody(supplier), key: Next("bid")), HttpStatusCode.Created);

        _clock.UtcNow = Closing;
        await AssertOutcome(await ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "0", "e-1"), "409 INVALID_STATE", "at closing");
        _clock.UtcNow = Closing.AddSeconds(1);
        await Data(await ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "0", "e-1"));
        Assert.Equal(RfxStatus.Evaluating, (await StoredRfxAsync(rfx.Id)).Status);
    }

    // ============================================================================ W-1 — the award waits for the closing date
    [Fact]
    public async Task Before_the_closing_date_an_award_is_409_and_writes_nothing_after_it_one_record_and_one_row()
    {
        var owner = Operator();
        var supplier = await SeedSupplierAsync();
        var rfx = await SeedRfxAsync(closesAt: Closing);
        var bid = await SeedBidAsync(rfx);
        var foreign = await SeedBidAsync(await SeedRfxAsync());

        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-1"), "409 INVALID_STATE", "before closing");
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-1"), "409 INVALID_STATE", "same key again");
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = foreign.BidId }, key: "aw-2"), "409 INVALID_STATE", "foreign bid before closing");
        await AssertOutcome(await Send(Operator("procurement.sourcing.read"), "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-3"), "403", "no permission");
        await AssertOutcome(await Send(owner, "POST", "/api/sourcing/events/RFX-NONE/award", new { awardedBidId = bid.BidId }, key: "aw-4"), "404 NOT_FOUND", "unknown");
        var stored = await StoredRfxAsync(rfx.Id);
        Assert.Equal((RfxStatus.Published, (AwardDecision?)null, (string?)null, 0, 0), (stored.Status, stored.Award, stored.AwardIdempotencyKey, stored.EmittedEvents.Count, stored.Version));
        Assert.Empty(await AuditRowsAsync("AwardRfxEventCommand"));
        await Data(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/bids", BidBody(supplier), key: Next("bid")), HttpStatusCode.Created);

        _clock.UtcNow = Closing.AddHours(1);
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = foreign.BidId }, key: "aw-2"), "404 NOT_FOUND", "foreign bid after closing");
        await Data(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-1"));
        stored = await StoredRfxAsync(rfx.Id);
        Assert.Equal((RfxStatus.Awarded, 1, "aw-1"), (stored.Status, stored.EmittedEvents.Count, stored.AwardIdempotencyKey));
        Assert.Null(stored.EmittedEvents[0].EvaluationScore);
        Assert.Single(await AuditRowsAsync("AwardRfxEventCommand"));
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-9"), "409 INVALID_STATE", "Awarded");
    }

    // ============================================================================ AC-H7 (i)…(iv), F-1
    [Fact]
    public async Task A_stale_If_Match_an_old_key_after_a_newer_score_and_a_missing_If_Match_write_nothing_the_last_key_replays()
    {
        var a = Operator();
        var b = Operator();
        var rfx = await SeedRfxAsync(closesAt: Closed);
        var bid = await SeedBidAsync(rfx);

        // (i) A and B read version 0; A writes; B with If-Match: 0 loses
        Assert.Equal(1, (await Data(await ScoreAsync(a, rfx.RfxId, bid.BidId, "5", "0", "k-1"))).GetProperty("version").GetInt32());
        await AssertOutcome(await ScoreAsync(b, rfx.RfxId, bid.BidId, "6", "0", "k-b"), "409 CONCURRENCY_CONFLICT", "B stale");
        Assert.Equal("5", (await StoredBidAsync(bid.Id)).EvaluationScore);
        Assert.Single(await AuditRowsAsync("RecordBidEvaluationCommand"));

        // (ii) K2 → 7 (version 2); K1 again with If-Match 0 → 409, 7 stays
        await Data(await ScoreAsync(a, rfx.RfxId, bid.BidId, "7", "1", "k-2"));
        await AssertOutcome(await ScoreAsync(a, rfx.RfxId, bid.BidId, "5", "0", "k-1"), "409 CONCURRENCY_CONFLICT", "old key, old If-Match");
        // (iii) K2 again → replay: 200, 7, no second row
        var replay = await Data(await ScoreAsync(a, rfx.RfxId, bid.BidId, "8", "1", "k-2"));
        Assert.Equal(("7", 2), (replay.GetProperty("evaluationScore").GetString(), replay.GetProperty("version").GetInt32()));
        // (iv) no / non-integer If-Match → 422; -1 → 409
        await AssertOutcome(await ScoreAsync(a, rfx.RfxId, bid.BidId, "9", null, "k-3"), "422 VALIDATION_FAILED", "no If-Match");
        await AssertOutcome(await ScoreAsync(a, rfx.RfxId, bid.BidId, "9", "x2", "k-3"), "422 VALIDATION_FAILED", "non-integer If-Match");
        await AssertOutcome(await ScoreAsync(a, rfx.RfxId, bid.BidId, "9", "-1", "k-3"), "409 CONCURRENCY_CONFLICT", "If-Match -1");

        var stored = await StoredBidAsync(bid.Id);
        Assert.Equal(("7", 2, "k-2"), (stored.EvaluationScore, stored.Version, stored.EvaluationIdempotencyKey));
        Assert.Equal(2, (await AuditRowsAsync("RecordBidEvaluationCommand")).Count);
    }

    // ============================================================================ AC-H7 (v) — real concurrency, the overlap forced
    /// <summary>Both requests reach the write only after both have read (the test hook); then they race inside Mongo.</summary>
    private sealed class Rendezvous(int parties)
    {
        private int _arrived;
        private readonly TaskCompletionSource _all = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public async Task ArriveAsync()
        {
            if (Interlocked.Increment(ref _arrived) == parties) _all.TrySetResult();
            await _all.Task.WaitAsync(TimeSpan.FromSeconds(30));
        }
    }

    private sealed class RendezvousRfxRepository(IRfxRepository inner, Rendezvous gate) : IRfxRepository
    {
        public Task<IReadOnlyList<RfxEvent>> GetAllAsync(RfxStatus? status = null, CancellationToken cancellationToken = default) => inner.GetAllAsync(status, cancellationToken);
        public Task<ServerListPage<RfxEvent>> ListPageAsync(RfxEventListCriteria criteria, ServerListOrder order, ServerListWindow window, CancellationToken cancellationToken = default) => inner.ListPageAsync(criteria, order, window, cancellationToken);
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
        public Task<bool> AwardAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default) => inner.AwardAsync(entity, expectedVersion, cancellationToken);

        public async Task<BidEvaluationWrite> RecordBidEvaluationAsync(Bid bid, int expectedBidVersion, RfxEvent? rfxToEvaluating, int expectedRfxVersion,
            CancellationToken cancellationToken = default)
        {
            await gate.ArriveAsync();
            return await inner.RecordBidEvaluationAsync(bid, expectedBidVersion, rfxToEvaluating, expectedRfxVersion, cancellationToken);
        }
    }

    /// <summary>Two requests on a host whose RFx repository holds both writes until both requests have read.</summary>
    private async Task<HttpResponseMessage[]> RaceAsync(Func<HttpClient, int, Task<HttpResponseMessage>> request)
    {
        var gate = new Rendezvous(2);
        using var raced = _factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddScoped<IRfxRepository>(sp => new RendezvousRfxRepository(ActivatorUtilities.CreateInstance<RfxRepository>(sp), gate))));
        var template = Operator();
        var client = raced.CreateClient();
        foreach (var header in template.DefaultRequestHeaders)
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
        }

        return await Task.WhenAll(request(client, 1), request(client, 2));
    }

    [Theory]
    [InlineData(RfxStatus.Published)]
    [InlineData(RfxStatus.Evaluating)]
    public async Task Two_concurrent_scores_of_the_same_bid_one_wins_the_loser_is_409_CONCURRENCY_CONFLICT(RfxStatus status)
    {
        var rfx = await SeedRfxAsync(status);
        var bid = await SeedBidAsync(rfx);

        var answers = await RaceAsync((client, i) => ScoreAsync(client, rfx.RfxId, bid.BidId, i.ToString(), "0", $"k-{i}"));

        var outcomes = await Task.WhenAll(answers.Select(Outcome));
        Assert.Equal(["200", "409 CONCURRENCY_CONFLICT"], outcomes.Order(StringComparer.Ordinal).ToArray());
        var stored = await StoredBidAsync(bid.Id);
        Assert.Equal(1, stored.Version);
        var storedRfx = await StoredRfxAsync(rfx.Id);
        Assert.Equal((RfxStatus.Evaluating, status == RfxStatus.Published ? 1 : 0), (storedRfx.Status, storedRfx.Version));
        Assert.Single(await AuditRowsAsync("RecordBidEvaluationCommand"));
    }

    [Fact]
    public async Task Two_concurrent_first_scores_of_different_bids_one_wins_the_loser_is_409_INVALID_STATE_and_its_bid_stays_unscored()
    {
        var rfx = await SeedRfxAsync();
        var first = await SeedBidAsync(rfx);
        var second = await SeedBidAsync(rfx);
        var bids = new[] { first, second };

        var answers = await RaceAsync((client, i) => ScoreAsync(client, rfx.RfxId, bids[i - 1].BidId, "5", "0", $"k-{i}"));

        var outcomes = await Task.WhenAll(answers.Select(Outcome));
        Assert.Equal(["200", "409 INVALID_STATE"], outcomes.Order(StringComparer.Ordinal).ToArray());
        var loser = bids[Array.FindIndex(outcomes, o => o != "200")];
        var storedLoser = await StoredBidAsync(loser.Id);
        Assert.Equal(((string?)null, 0), (storedLoser.EvaluationScore, storedLoser.Version));
        Assert.Equal((RfxStatus.Evaluating, 1), ((await StoredRfxAsync(rfx.Id)).Status, (await StoredRfxAsync(rfx.Id)).Version));
        Assert.Single(await AuditRowsAsync("RecordBidEvaluationCommand"));

        // the retry succeeds (the RFx is Evaluating now)
        await Data(await ScoreAsync(Operator(), rfx.RfxId, loser.BidId, "5", "0", "k-retry"));
    }

    // ============================================================================ the order 403 → 404 → 409 → 422; empty body; AC-11
    [Fact]
    public async Task Order_403_404_409_422_never_400_and_an_empty_body_is_422()
    {
        var open = await SeedRfxAsync();
        var openBid = await SeedBidAsync(open);
        var awarded = await SeedRfxAsync(RfxStatus.Awarded);
        var awardedBid = await SeedBidAsync(awarded);
        var other = await SeedRfxAsync();
        var othersBid = await SeedBidAsync(other);
        var withoutEvaluate = Operator(Permissions.Where(p => p != "procurement.sourcing.evaluate").ToArray());
        var owner = Operator();

        await AssertOutcome(await ScoreAsync(withoutEvaluate, "RFX-NONE", "BID-NONE", "-1", null, null), "403", "no permission, unknown");
        await AssertOutcome(await ScoreAsync(withoutEvaluate, open.RfxId, openBid.BidId, "5", "0", "k"), "403", "award / bid permissions are not enough");
        foreach (var (score, ifMatch, key, what) in new (string?, string?, string?, string)[]
                 {
                     ("-1", "0", "k", "negative"), ("1e3", "0", "k", "float"), (null, "0", "k", "empty score"),
                     ("5", null, "k", "no If-Match"), ("5", "0", null, "no key"), ("5", "0", "", "empty key")
                 })
        {
            await AssertOutcome(await ScoreAsync(owner, "RFX-NONE", openBid.BidId, score, ifMatch, key), "404 NOT_FOUND", $"unknown RFx, {what}");
            await AssertOutcome(await ScoreAsync(owner, open.RfxId, othersBid.BidId, score, ifMatch, key), "404 NOT_FOUND", $"another RFx's bid, {what}");
            await AssertOutcome(await ScoreAsync(owner, awarded.RfxId, awardedBid.BidId, score, ifMatch, key), "409 INVALID_STATE", $"Awarded, {what}");
            await AssertOutcome(await ScoreAsync(owner, open.RfxId, openBid.BidId, score, ifMatch, key), "422 VALIDATION_FAILED", $"open, {what}");
        }

        await AssertOutcome(await ScoreAsync(owner, awarded.RfxId, awardedBid.BidId, "5", "3", "k"), "409 INVALID_STATE", "Awarded, stale If-Match");
        await AssertOutcome(await ScoreAsync(owner, open.RfxId, "BID-NONE", "5", "0", "k"), "404 NOT_FOUND", "unknown bid");

        // S34: empty body → 422 (not 400); unknown → 404; Awarded → 409
        var path = $"/api/sourcing/events/{open.RfxId}/bids/{openBid.BidId}/evaluation";
        await AssertOutcome(await Send(owner, "POST", path, NoBody, "0", "k-e"), "422 VALIDATION_FAILED", "empty body");
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/RFX-NONE/bids/{openBid.BidId}/evaluation", NoBody, "0", "k-e"), "404 NOT_FOUND", "empty body, unknown");
        await AssertOutcome(await Send(owner, "POST", $"/api/sourcing/events/{awarded.RfxId}/bids/{awardedBid.BidId}/evaluation", NoBody, "0", "k-e"), "409 INVALID_STATE", "empty body, Awarded");
        await AssertOutcome(await Send(owner, "POST", path, new { }, "0", "k-e"), "422 VALIDATION_FAILED", "body without the field");

        Assert.Equal(((string?)null, 0, RfxStatus.Published), ((await StoredBidAsync(openBid.Id)).EvaluationScore, (await StoredBidAsync(openBid.Id)).Version, (await StoredRfxAsync(open.Id)).Status));
        Assert.Empty(await AuditRowsAsync("RecordBidEvaluationCommand"));
    }

    [Fact]
    public async Task Another_tenant_another_company_and_a_deleted_rfx_get_404_whatever_the_If_Match()
    {
        var rfx = await SeedRfxAsync();
        var bid = await SeedBidAsync(rfx);
        var deleted = await SeedRfxAsync(deleted: true);
        var deletedBid = await SeedBidAsync(deleted);

        foreach (var (who, client) in Strangers())
        {
            foreach (var ifMatch in new[] { "0", "1", null })
            {
                await AssertOutcome(await ScoreAsync(client, rfx.RfxId, bid.BidId, "5", ifMatch, Next("k")), "404 NOT_FOUND", $"{who}, If-Match {ifMatch ?? "none"}");
            }
        }

        await AssertOutcome(await ScoreAsync(Operator(), deleted.RfxId, deletedBid.BidId, "5", "0", "k"), "404 NOT_FOUND", "deleted RFx");
        Assert.Equal(((string?)null, 0), ((await StoredBidAsync(bid.Id)).EvaluationScore, (await StoredBidAsync(bid.Id)).Version));
        var storedDeleted = await StoredRfxAsync(deleted.Id);
        Assert.True(storedDeleted.IsDeleted);
        Assert.Equal(RfxStatus.Published, storedDeleted.Status);
        Assert.Empty(await AuditRowsAsync("RecordBidEvaluationCommand"));
    }

    // ============================================================================ "tek işlem" — the audit row and the write share one transaction
    /// <summary>A real failure of the outbox insert (emsal GrnApiHostTests AC24): a unique index every new row violates.</summary>
    private async Task<Func<Task>> BlockOutboxAsync()
    {
        var outbox = Database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);
        await outbox.InsertOneAsync(new CentralAuditOutboxRecord { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), SourceService = "Diten.ProcurementService" });
        await outbox.Indexes.CreateOneAsync(new CreateIndexModel<CentralAuditOutboxRecord>(
            Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.SourceService), new CreateIndexOptions { Name = "ux_test_block", Unique = true }));
        return () => outbox.Indexes.DropOneAsync("ux_test_block");
    }

    private static async Task AssertNotWritten(Func<Task<HttpResponseMessage>> call, string what)
    {
        HttpResponseMessage? response = null;
        try
        {
            response = await call();
        }
        catch (Exception)
        {
            // the test server may surface the aborted transaction as an exception — the request still failed
        }

        Assert.True(response is null || !response.IsSuccessStatusCode, $"{what}: expected a failure, got {(int?)response?.StatusCode}");
    }

    [Fact]
    public async Task A_first_score_whose_audit_row_cannot_be_written_leaves_the_bid_and_the_rfx_unchanged_and_the_same_key_scores_later()
    {
        var rfx = await SeedRfxAsync();
        var bid = await SeedBidAsync(rfx);
        var owner = Operator();
        var unblock = await BlockOutboxAsync();

        await AssertNotWritten(() => ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "0", "e-audit"), "score with a blocked outbox");
        var stored = await StoredBidAsync(bid.Id);
        Assert.Equal(((string?)null, (string?)null, 0), (stored.EvaluationScore, stored.EvaluationIdempotencyKey, stored.Version));
        Assert.Equal((RfxStatus.Published, 0), ((await StoredRfxAsync(rfx.Id)).Status, (await StoredRfxAsync(rfx.Id)).Version));

        await unblock();
        await Data(await ScoreAsync(owner, rfx.RfxId, bid.BidId, "5", "0", "e-audit"));
        Assert.Single(await AuditRowsAsync("RecordBidEvaluationCommand"));
    }

    [Fact]
    public async Task An_award_whose_audit_row_cannot_be_written_leaves_the_rfx_unawarded_without_a_record_and_the_same_key_awards_later()
    {
        var rfx = await SeedRfxAsync(closesAt: Closed);
        var bid = await SeedBidAsync(rfx);
        var owner = Operator();
        var unblock = await BlockOutboxAsync();

        await AssertNotWritten(() => Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-audit"), "award with a blocked outbox");
        var stored = await StoredRfxAsync(rfx.Id);
        Assert.Equal((RfxStatus.Published, (AwardDecision?)null, 0, 0), (stored.Status, stored.Award, stored.EmittedEvents.Count, stored.Version));

        await unblock();
        await Data(await Send(owner, "POST", $"/api/sourcing/events/{rfx.RfxId}/award", new { awardedBidId = bid.BidId }, key: "aw-audit"));
        Assert.Single((await StoredRfxAsync(rfx.Id)).EmittedEvents);
        Assert.Single(await AuditRowsAsync("AwardRfxEventCommand"));
    }

    [Fact]
    public void Guard_every_write_inside_the_rfx_repositorys_transaction_callbacks_uses_its_session()
    {
        var text = Diten.ProcurementService.Api.Tests.Suppliers.Contract.SupplierContractChecks.Read(
            "services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/Repositories/RfxRepository.cs");
        var callbacks = System.Text.RegularExpressions.Regex.Matches(text, @"WithTransactionAsync\(async \(s, ct\) =>(?<body>.*?)\}, cancellationToken",
            System.Text.RegularExpressions.RegexOptions.Singleline);
        Assert.Equal(2, callbacks.Count); // RecordBidEvaluationAsync, AwardAsync
        foreach (System.Text.RegularExpressions.Match callback in callbacks)
        {
            var writes = System.Text.RegularExpressions.Regex.Matches(callback.Groups["body"].Value, @"_(?:rfx|bids)\.(?<op>\w+Async)\((?<first>[^,)]*)");
            Assert.NotEmpty(writes);
            Assert.All(writes, w => Assert.True(w.Groups["first"].Value.Trim() == "s", $"{w.Groups["op"].Value} outside the session"));
            Assert.Contains("CentralAuditTransaction.EnlistAsync(s,", callback.Groups["body"].Value, StringComparison.Ordinal);
        }
    }
}
