using System.Text.Json;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// MOD-0180 DL-3 — the five endpoints of draft §4.2 (<c>recallWaveRemaining</c>, <c>getWaveDashboard</c>, <c>listWaveExceptions</c>,
/// <c>getWaveException</c>, <c>resolveWaveException</c>) on the REAL host: every answer passes <see cref="WaveDraftContractHandler"/> (closed
/// schemas), each endpoint needs its own <c>warehouse.waves.*</c> key, the request rules (If-Match, the key in header and body, only the
/// draft's members) and the tenant + company scope (another company's or tenant's record is 404).
/// </summary>
public sealed class WaveDl3ApiTests : IClassFixture<WaveApiFactory>
{
    private const string Why = "Vardiya sonu - kalan gorevler sonraki dalgaya.";

    private readonly WaveApiFactory _factory;

    public WaveDl3ApiTests(WaveApiFactory factory) => _factory = factory;

    /// <summary>A Released wave of two orders; the first order's task carries a hand-written refusal and the round opened its exception.</summary>
    private async Task<(WaveSeam S, JsonElement Wave, Guid[] Orders, BsonDocument Exception)> WithExceptionAsync()
    {
        var s = await WaveSeam.ReadyAsync(_factory);
        var orders = new[] { await s.OutboundAsync(), await s.OutboundAsync() };
        var wave = await s.WaveWithAsync(orders);
        await s.ReleasedAsync(wave);
        var task = Assert.Single(s.Tasks(orders[0]));
        Assert.Equal(1, _factory.Collection(WarehouseCollections.Tasks).UpdateOne(new BsonDocument("_id", task["_id"]),
            new BsonDocument("$push", new BsonDocument("Confirmations", new BsonDocument
            {
                ["Seq"] = 1, ["Quantity"] = task["PlannedQuantity"], ["ToLocationId"] = task["FromLocationId"], ["Status"] = "Refused", ["PostingKey"] = "hand-1",
                ["ErrorCode"] = "INSUFFICIENT_STOCK", ["RefusedOnRetry"] = false
            }))).ModifiedCount);
        Assert.Equal(1, await s.ReconcileAsync());
        return (s, wave, orders, Assert.Single(s.W.Stored(WaveCollections.Exceptions), e => e["WaveId"].ToString() == Id(wave)));
    }

    private static string WaveETag(WaveSeam s, JsonElement wave) => $"W/\"{s.StoredWave(wave)["Version"].AsInt32}\"";

    private static string ETagOf(BsonDocument exception) => $"W/\"{exception["Version"].AsInt32}\"";

    private static string ExceptionPath(BsonDocument exception, string tail = "") => $"/api/warehouse/waves/exceptions/{exception["_id"]}{tail}";

    private static Task<HttpResponseMessage> RecallAsync(WaveSeam s, JsonElement wave, string? ifMatch, string? token = null, string? reason = Why)
    {
        var key = NewKey();
        return s.W.Send(HttpMethod.Post, $"/api/warehouse/waves/{Id(wave)}/recall", new { idempotencyKey = key, reason }, key, ifMatch, token);
    }

    private static Task<HttpResponseMessage> ResolveAsync(WaveSeam s, BsonDocument exception, string action, string? ifMatch, string? token = null, string? reason = Why)
    {
        var key = NewKey();
        return s.W.Send(HttpMethod.Post, ExceptionPath(exception, "/resolve"), new { idempotencyKey = key, action, reason }, key, ifMatch, token);
    }

    /// <summary>Pack §14: recall, the queue and its actions each have their own key; the dashboard is a read.</summary>
    [Fact]
    public async Task Each_DL3_endpoint_needs_its_own_key_and_a_token()
    {
        var (s, wave, orders, exception) = await WithExceptionAsync();
        var others = s.W.TokenFor(s.W.User, Read, Create, Update, Configure, Cancel, Release);
        var queue = $"/api/warehouse/waves/exceptions?warehouseId={s.W.Warehouse:D}";
        var board = $"/api/warehouse/waves/dashboard?warehouseId={s.W.Warehouse:D}";

        Assert.Equal(403, (int)(await RecallAsync(s, wave, WaveETag(s, wave), others)).StatusCode);
        Assert.Equal(403, (int)(await RecallAsync(s, wave, WaveETag(s, wave), s.W.TokenFor(s.W.User, ExceptionsRead, ExceptionsResolve))).StatusCode);
        Assert.Equal(401, (int)(await RecallAsync(s, wave, WaveETag(s, wave), string.Empty)).StatusCode);
        Assert.Equal(403, (int)(await s.W.GetAsync(queue, others)).StatusCode);
        Assert.Equal(403, (int)(await s.W.GetAsync(ExceptionPath(exception), others)).StatusCode);
        Assert.Equal(403, (int)(await s.W.GetAsync(queue, s.W.TokenFor(s.W.User, ExceptionsResolve, WaveScenario.Recall))).StatusCode);
        Assert.Equal(403, (int)(await ResolveAsync(s, exception, "Ignore", ETagOf(exception), others)).StatusCode);
        Assert.Equal(403, (int)(await ResolveAsync(s, exception, "Ignore", ETagOf(exception), s.W.TokenFor(s.W.User, ExceptionsRead, WaveScenario.Recall))).StatusCode);
        Assert.Equal(401, (int)(await ResolveAsync(s, exception, "Ignore", ETagOf(exception), string.Empty)).StatusCode);
        Assert.Equal(403, (int)(await s.W.GetAsync(board, s.W.TokenFor(s.W.User, ExceptionsRead, ExceptionsResolve, WaveScenario.Recall))).StatusCode);
        Assert.Equal(401, (int)(await s.W.GetAsync(queue, string.Empty)).StatusCode);

        // nothing was written by a refused call
        Assert.All(orders, o => Assert.Equal("Issued", s.Member(wave, o)["State"].AsString));
        Assert.Equal("Open", s.W.Stored(WaveCollections.Exceptions).Single(e => e["_id"] == exception["_id"])["Status"].AsString);

        // each key alone is enough for its endpoint
        Assert.Equal(200, (int)(await s.W.GetAsync(board, s.W.TokenFor(s.W.User, Read))).StatusCode);
        Assert.Equal(200, (int)(await s.W.GetAsync(queue, s.W.TokenFor(s.W.User, ExceptionsRead))).StatusCode);
        Assert.Equal(200, (int)(await s.W.GetAsync(ExceptionPath(exception), s.W.TokenFor(s.W.User, ExceptionsRead))).StatusCode);
        Assert.Equal(200, (int)(await ResolveAsync(s, exception, "Ignore", ETagOf(exception), s.W.TokenFor(s.W.User, ExceptionsResolve))).StatusCode);
        Assert.Equal(200, (int)(await RecallAsync(s, wave, WaveETag(s, wave), s.W.TokenFor(s.W.User, WaveScenario.Recall))).StatusCode);
    }

    /// <summary>AC-1: the five operations answer in the draft's shape (the handler validates each body) with the ETag of what they changed.</summary>
    [Fact]
    public async Task The_DL3_operations_answer_in_the_draft_shape_with_their_ETag()
    {
        var (s, wave, orders, exception) = await WithExceptionAsync();
        var before = WaveDraftContract.Validated.ToDictionary(kv => kv.Key, kv => kv.Value);
        int Seen(string op) => WaveDraftContract.Validated.GetValueOrDefault(op) - before.GetValueOrDefault(op);

        var board = await Expect(s.W.GetAsync($"/api/warehouse/waves/dashboard?warehouseId={s.W.Warehouse:D}"), 200);
        Assert.Equal((1, 1L), (board.GetProperty("open").GetInt32(), board.GetProperty("openExceptions").GetInt64()));

        var queue = await Expect(s.W.GetAsync($"/api/warehouse/waves/exceptions?warehouseId={s.W.Warehouse:D}&status=Open&kind=StockMissing&waveId={Id(wave)}"), 200);
        var row = Assert.Single(queue.GetProperty("items").EnumerateArray());
        Assert.Equal((exception["_id"].ToString(), "StockMissing", orders[0].ToString("D")),
            (row.GetProperty("exceptionId").GetString(), row.GetProperty("kind").GetString(), row.GetProperty("outboundId").GetString()));

        using var one = await s.W.GetAsync(ExceptionPath(exception));
        Assert.Equal((200, "W/\"1\""), ((int)one.StatusCode, one.Headers.ETag?.ToString()));

        using var resolved = await ResolveAsync(s, exception, "RemoveOrder", ETagOf(exception));
        Assert.Equal((200, "W/\"2\""), ((int)resolved.StatusCode, resolved.Headers.ETag?.ToString()));
        var body = JsonDocument.Parse(await resolved.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(("Resolved", Id(wave)), (body.GetProperty("exception").GetProperty("status").GetString(), body.GetProperty("wave").GetProperty("waveId").GetString()));

        using var recalled = await RecallAsync(s, wave, WaveETag(s, wave));
        Assert.Equal(200, (int)recalled.StatusCode);
        Assert.Equal(WaveETag(s, wave), recalled.Headers.ETag?.ToString());
        var recall = JsonDocument.Parse(await recalled.Content.ReadAsStringAsync()).RootElement;
        Assert.Equal(orders[1].ToString("D"), Assert.Single(recall.GetProperty("withdrawn").EnumerateArray()).GetProperty("outboundId").GetString());
        Assert.Single(recall.GetProperty("wave").GetProperty("recalls").EnumerateArray());

        // the wave read carries the DL-3 members (progress, atRisk, recalls) and still passes the closed schema
        var detail = await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}"), 200);
        Assert.True(detail.TryGetProperty("progress", out _) && detail.TryGetProperty("atRisk", out _) && detail.TryGetProperty("recalls", out _));
        var members = await Expect(s.W.GetAsync($"/api/warehouse/waves/{Id(wave)}/orders"), 200);
        Assert.All(members.GetProperty("items").EnumerateArray(), m => Assert.Equal("Withdrawn", m.GetProperty("state").GetString()));

        Assert.All(new[] { "getWaveDashboard 200", "listWaveExceptions 200", "getWaveException 200", "resolveWaveException 200", "recallWaveRemaining 200" },
            op => Assert.True(Seen(op) >= 1, op + " was not validated against the draft"));
    }

    [Fact]
    public async Task The_DL3_writes_require_If_Match_the_key_in_header_and_body_a_reason_and_only_the_drafts_members()
    {
        var (s, wave, _, exception) = await WithExceptionAsync();
        var resolve = ExceptionPath(exception, "/resolve");
        var recall = $"/api/warehouse/waves/{Id(wave)}/recall";
        var key = NewKey();

        Assert.Equal("INVALID_REQUEST", await ErrorCode(ResolveAsync(s, exception, "Ignore", null), 400));                                                   // no If-Match
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, resolve, new { idempotencyKey = key, action = "Ignore", reason = Why }, NewKey(), ETagOf(exception)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, resolve, new { idempotencyKey = key, action = "Ignore", reason = Why, tenantId = s.Tenant }, key, ETagOf(exception)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, resolve, new { idempotencyKey = key, action = "Ignore", reason = Why, note = "x" }, key, ETagOf(exception)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(ResolveAsync(s, exception, "Delete", ETagOf(exception)), 400));
        Assert.Equal("WAVE_REASON_REQUIRED", await ErrorCode(ResolveAsync(s, exception, "Ignore", ETagOf(exception), reason: "kisa"), 400));
        Assert.Equal("WAVE_CONFLICT", await ErrorCode(ResolveAsync(s, exception, "Ignore", "W/\"999\""), 409));

        Assert.Equal("INVALID_REQUEST", await ErrorCode(RecallAsync(s, wave, null), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, recall, new { idempotencyKey = key, reason = Why }, NewKey(), WaveETag(s, wave)), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.Send(HttpMethod.Post, recall, new { idempotencyKey = key, reason = Why, legalEntityId = Guid.NewGuid() }, key, WaveETag(s, wave)), 400));
        Assert.Equal("WAVE_REASON_REQUIRED", await ErrorCode(RecallAsync(s, wave, WaveETag(s, wave), reason: null), 400));
        Assert.Equal("WAVE_CONFLICT", await ErrorCode(RecallAsync(s, wave, "W/\"999\""), 409));

        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync("/api/warehouse/waves/dashboard"), 400));                                               // warehouseId is required
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync("/api/warehouse/waves/exceptions"), 400));
        Assert.Equal("INVALID_REQUEST", await ErrorCode(s.W.GetAsync($"/api/warehouse/waves/exceptions?warehouseId={s.W.Warehouse:D}&status=Closed"), 400));

        Assert.Equal(("Open", 1), (s.W.Stored(WaveCollections.Exceptions).Single(e => e["_id"] == exception["_id"])["Status"].AsString, exception["Version"].AsInt32));
        Assert.Empty(s.StoredWave(wave)["Recalls"].AsBsonArray);
    }

    /// <summary>AC-3 for the DL-3 endpoints: another company or tenant gets 404 on the records and an empty queue; nothing changes.</summary>
    [Fact]
    public async Task Another_company_or_tenant_sees_no_exception_no_wave_to_recall_and_an_empty_queue()
    {
        var (s, wave, orders, exception) = await WithExceptionAsync();
        foreach (var foreign in new[] { TestTokens.Mint(s.Tenant, Guid.NewGuid(), s.W.User, AllKeys), TestTokens.Mint(Guid.NewGuid(), s.W.LegalEntity, s.W.User, AllKeys) })
        {
            Assert.Equal("WAVE_EXCEPTION_NOT_FOUND", await ErrorCode(s.W.GetAsync(ExceptionPath(exception), foreign), 404));
            Assert.Equal("WAVE_EXCEPTION_NOT_FOUND", await ErrorCode(ResolveAsync(s, exception, "Ignore", ETagOf(exception), foreign), 404));
            Assert.Equal("WAVE_NOT_FOUND", await ErrorCode(RecallAsync(s, wave, WaveETag(s, wave), foreign), 404));
            var queue = await Expect(s.W.GetAsync($"/api/warehouse/waves/exceptions?warehouseId={s.W.Warehouse:D}", foreign), 200);
            Assert.Equal(0, queue.GetProperty("total").GetInt64());
            var board = await Expect(s.W.GetAsync($"/api/warehouse/waves/dashboard?warehouseId={s.W.Warehouse:D}", foreign), 200);
            Assert.Equal((0, 0L), (board.GetProperty("open").GetInt32(), board.GetProperty("openExceptions").GetInt64()));
        }

        Assert.Equal("WAVE_EXCEPTION_NOT_FOUND", await ErrorCode(s.W.GetAsync($"/api/warehouse/waves/exceptions/{Guid.NewGuid():D}"), 404));
        Assert.All(orders, o => Assert.Equal("Issued", s.Member(wave, o)["State"].AsString));
        Assert.Equal("Open", s.W.Stored(WaveCollections.Exceptions).Single(e => e["_id"] == exception["_id"])["Status"].AsString);
    }
}
