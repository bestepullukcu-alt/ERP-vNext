using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Diten.SupplyChainService.Application.Features.Returns;
using Diten.SupplyChainService.Domain.Features.Returns;
using Diten.SupplyChainService.Tests.Common;
using Diten.SupplyChainService.Tests.Returns.Receipt;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;

namespace Diten.SupplyChainService.Tests.Returns;

/// <summary>
/// MOD-0186 r12 §36 (DL-6), RC-1, RC-2, RC-4, RC-5 and RC-6 behind a Gateway-like host: the Returns reader stub of
/// <see cref="ReturnsClaimsHttpHost"/> answers the shipment root fixed when the host is built
/// (<see cref="ReturnsClaimsHttpHost.ShipmentRoot"/>), never the request's correlation, and every request carries a new
/// correlation, as the Gateway does (it mints its own X-Correlation-Id per call). The return's root is the correlation the
/// service received on createReturn (RR-1); later commands and replays are not compared with it (RR-2, RR-5); events and
/// returns_audit carry the stored root (RR-3); receipts, response header and error.correlationId carry each request's own
/// correlation (RR-4). RC-3 (§34 Received) is in <see cref="ReturnCorrelationRootReceiptTests"/>.
/// </summary>
[Collection("Returns Claims Http")]
public sealed class ReturnCorrelationRootTests(ReturnsClaimsHttpHost host)
{
    private const string Returns = "/api/shipment-bundle/returns";

    private static JsonObject To(string target) => new() { ["targetStatus"] = target, ["occurredAt"] = "2026-09-20T09:00:00Z" };

    /// <summary>A body for a shipment of its own: the shared one carries a return-quantity cap other facts rely on.</summary>
    private JsonObject Body(string quantity = "1")
    {
        var body = host.ReturnBody(quantity); body["shipmentId"] = Guid.NewGuid().ToString();
        return body;
    }

    private async Task<(string Id, Guid C1)> Create(JsonObject? body = null, string? key = null)
    {
        var c1 = Guid.NewGuid();
        Assert.NotEqual(host.ShipmentRoot, c1);
        var created = await host.Send("POST", Returns, body ?? Body(), host.Token(), key ?? "rc-create-" + Guid.NewGuid(), c1.ToString());
        Assert.True(created.Status == 201, "create answered " + created.Status + ": " + created.Body);
        Assert.Equal(c1.ToString(), created.Correlation);
        return (created.Json!["returnId"]!.GetValue<string>(), c1);
    }

    private async Task<ReturnsClaimsHttpHost.Reply> Transition(string id, string target, string key, Guid correlation) =>
        await host.Send("POST", $"{Returns}/{id}/transition", To(target), host.Token(), key, correlation.ToString());

    private Task<List<BsonDocument>> Rows(string collection, string id) =>
        host.Database.GetCollection<BsonDocument>(collection).Find(new BsonDocument("ReturnId", id)).ToListAsync();

    private async Task<long[]> Counts(string id) =>
    [
        (await Rows("returns_receipts", id)).Count, (await Rows("returns_audit", id)).Count, (await Rows("returns_outbox", id)).Count
    ];

    [Fact]
    public async Task Rc1_create_stores_the_request_correlation_as_the_root_while_the_shipment_root_differs()
    {
        var (id, c1) = await Create();

        var stored = await host.Database.GetCollection<BsonDocument>("returns").Find(new BsonDocument("_id", id)).SingleAsync();
        Assert.Equal(c1.ToString(), stored["CorrelationRoot"].AsString);
        var requested = Assert.Single(await Rows("returns_outbox", id));
        Assert.Equal("ReturnRequested", requested["Envelope"]["eventType"].AsString);
        Assert.Equal(c1.ToString(), requested["Envelope"]["correlationId"].AsString);
        Assert.NotEqual(host.ShipmentRoot.ToString(), stored["CorrelationRoot"].AsString);
    }

    [Theory]
    [InlineData("Authorized", "InTransit")]
    [InlineData("Rejected")]
    [InlineData("Authorized", "Cancelled")]
    public async Task Rc2_each_transition_under_a_new_correlation_answers_200(params string[] path)
    {
        var (id, c1) = await Create();
        foreach (var target in path)
        {
            var correlation = Guid.NewGuid();
            var reply = await Transition(id, target, "rc2-" + target + "-" + id, correlation);
            Assert.True(reply.Status == 200, $"{target} answered {reply.Status}: {reply.Body}");
            Assert.Equal(target, reply.Json!["status"]!.GetValue<string>());
            Assert.Equal(correlation.ToString(), reply.Correlation);
            Assert.NotEqual(c1, correlation);
        }
    }

    [Fact]
    public async Task Rc4_events_and_audit_carry_the_root_while_receipts_headers_and_errors_carry_each_request()
    {
        var (id, c1) = await Create(key: "rc4-create");
        var sent = new Dictionary<string, Guid> { ["rc4-create"] = c1 };
        foreach (var target in new[] { "Authorized", "InTransit" })
        {
            var correlation = Guid.NewGuid(); var key = "rc4-" + target;
            Assert.Equal(200, (await Transition(id, target, key, correlation)).Status);
            sent[key] = correlation;
        }

        var envelopes = await Rows("returns_outbox", id);
        Assert.Equal(3, envelopes.Count);
        Assert.All(envelopes, e => Assert.Equal(c1.ToString(), e["Envelope"]["correlationId"].AsString));
        var audit = await Rows("returns_audit", id);
        Assert.Equal(3, audit.Count);
        Assert.All(audit, a => Assert.Equal(c1.ToString(), a["CorrelationRoot"].AsString));
        var receipts = await Rows("returns_receipts", id);
        Assert.Equal(sent.Count, receipts.Count);
        Assert.All(receipts, r => Assert.Equal(sent[r["IdempotencyKey"].AsString].ToString(), r["CorrelationRoot"].AsString));

        // A refusal answers under its own request's correlation: header and error.correlationId.
        var refused = Guid.NewGuid();
        var error = await Transition(id, "Closed", "rc4-refused", refused);
        Assert.Equal(422, error.Status);
        Assert.Equal("INVALID_RETURN_TRANSITION", error.Code);
        Assert.Equal(refused.ToString(), error.Correlation);
        Assert.Equal(refused.ToString(), error.Json!["error"]!["correlationId"]!.GetValue<string>());
    }

    [Fact]
    public async Task Rc5_replays_under_a_new_correlation_answer_the_original_and_a_changed_body_is_IDEMPOTENCY_KEY_REUSED()
    {
        var body = Body("2");
        var (id, _) = await Create(body, "rc5-create");
        var authorized = Guid.NewGuid();
        Assert.Equal(200, (await Transition(id, "Authorized", "rc5-authorize", authorized)).Status);
        var before = await Counts(id);

        var replayCorrelation = Guid.NewGuid();
        var replay = await host.Send("POST", Returns, body, host.Token(), "rc5-create", replayCorrelation.ToString());
        Assert.Equal(201, replay.Status);
        Assert.True(replay.Replay, replay.Body);
        Assert.Equal(id, replay.Json!["returnId"]!.GetValue<string>());
        Assert.Equal("Requested", replay.Json!["status"]!.GetValue<string>());
        Assert.Equal(replayCorrelation.ToString(), replay.Correlation);

        var transitionReplayCorrelation = Guid.NewGuid();
        var transitionReplay = await Transition(id, "Authorized", "rc5-authorize", transitionReplayCorrelation);
        Assert.Equal(200, transitionReplay.Status);
        Assert.True(transitionReplay.Replay, transitionReplay.Body);
        Assert.Equal(transitionReplayCorrelation.ToString(), transitionReplay.Correlation);
        Assert.Equal(before, await Counts(id));

        var changed = body.DeepClone().AsObject(); changed["lines"]![0]!["quantity"] = "3";
        var reused = await host.Send("POST", Returns, changed, host.Token(), "rc5-create", Guid.NewGuid().ToString());
        Assert.Equal(409, reused.Status);
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", reused.Code);
        var reusedTransition = await Transition(id, "Rejected", "rc5-authorize", Guid.NewGuid());
        Assert.Equal(409, reusedTransition.Status);
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", reusedTransition.Code);
        Assert.Equal(before, await Counts(id));
    }

    [Fact]
    public async Task Rc6_the_returns_reader_stub_answers_the_root_fixed_at_build_for_every_correlation()
    {
        var correlations = new[] { Guid.NewGuid(), Guid.NewGuid() };
        var roots = new List<Guid>();
        foreach (var correlation in correlations)
        {
            using var scope = host.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ReturnRequestContext>().CorrelationId = correlation;
            var reader = scope.ServiceProvider.GetRequiredService<IReturnReferenceReader>();
            roots.Add((await reader.ObserveAsync(new ReturnOrder { ShipmentId = host.Shipment }, default)).Root);
        }

        Assert.Equal(roots[0], roots[1]);
        Assert.Equal(host.ShipmentRoot, roots[0]);
        Assert.DoesNotContain(roots[0], correlations);
    }
}

/// <summary>
/// MOD-0186 r12 §36 (DL-6), RC-3 with RC-4 and RC-5 on the §34 path: the real coordinator, repository and reference reader;
/// the shipment detail's <c>lifecycleCorrelationId</c> is <see cref="ReceiptScenario.Correlation"/>, and every request of this
/// class carries a correlation of its own.
/// </summary>
[Collection("Returns Mongo")]
public sealed class ReturnCorrelationRootReceiptTests(ITestOutputHelper output)
{
    private static async Task<(int Status, JsonObject Body, string? Correlation)> Send(ReturnReceiptHost app, ReceiptScenario s, string path,
        JsonObject body, string key, Guid correlation)
    {
        using var client = app.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/shipment-bundle/returns" + path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Authorization", "Bearer " + s.Token());
        request.Headers.Add("X-Tenant-Id", s.Tenant.ToString()); request.Headers.Add("X-Legal-Entity-Id", s.LegalEntity.ToString());
        request.Headers.Add("X-Correlation-Id", correlation.ToString()); request.Headers.Add("Idempotency-Key", key);
        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var header = response.Headers.TryGetValues("X-Correlation-Id", out var values) ? values.FirstOrDefault() : null;
        return ((int)response.StatusCode, string.IsNullOrEmpty(text) ? new JsonObject() : JsonNode.Parse(text)!.AsObject(), header);
    }

    private static Task<List<BsonDocument>> Rows(ReturnReceiptHost app, string collection, Guid id) =>
        app.Db.GetCollection<BsonDocument>(collection).Find(new BsonDocument("ReturnId", id.ToString())).ToListAsync();

    [Fact]
    public async Task Rc3_received_under_a_new_correlation_reaches_the_receipt_outcome_and_replays_without_a_second_write()
    {
        using var app = new ReturnReceiptHost();
        var s = new ReceiptScenario(app, output);
        app.Shipments.Detail = s.Shipment(true, ("1", "10", "tx-issue-1"));
        var sent = new Dictionary<string, Guid>();

        var c1 = Guid.NewGuid();
        Assert.NotEqual(s.Correlation, c1);
        var created = await Send(app, s, "", new JsonObject
        {
            ["shipmentId"] = s.ShipmentId.ToString(), ["reasonCode"] = "damaged",
            ["lines"] = new JsonArray(new JsonObject { ["shipmentLineNumber"] = "1", ["quantity"] = "4", ["uomId"] = "EA" })
        }, "create", c1);
        Assert.Equal(201, created.Status);
        sent["create"] = c1;
        var id = Guid.Parse(created.Body["returnId"]!.GetValue<string>());
        foreach (var target in new[] { "Authorized", "InTransit" })
        {
            var correlation = Guid.NewGuid();
            Assert.Equal(200, (await Send(app, s, $"/{id}/transition", new JsonObject { ["targetStatus"] = target, ["occurredAt"] = "2026-10-29T07:00:00Z" }, target, correlation)).Status);
            sent[target] = correlation;
        }

        // RC-3: Received under c4 reaches the §34 outcome, never 409 CORRELATION_ROOT_MISMATCH.
        var c4 = Guid.NewGuid();
        var received = await Send(app, s, $"/{id}/transition", ReceiptScenario.Received(), "receive", c4);
        Assert.True(received.Status == 200, $"Received answered {received.Status}: {received.Body.ToJsonString()}");
        Assert.Equal("Received", received.Body["status"]!.GetValue<string>());
        Assert.Equal(c4.ToString(), received.Correlation);
        sent["receive"] = c4;
        // RR-4: §34.1 forwards the command's own correlation to INVENTORY.
        var posted = Assert.Single(app.Inventory.Calls, c => c.MovementType == "CUSTOMER_RETURN");
        Assert.Equal(c4.ToString(), posted.Correlation);

        // RC-4: every envelope and audit row carries c1; each receipt carries its own request's correlation.
        var envelopes = await Rows(app, "returns_outbox", id);
        Assert.Equal(4, envelopes.Count);
        Assert.All(envelopes, e => Assert.Equal(c1.ToString(), e["Envelope"]["correlationId"].AsString));
        var audit = (await Rows(app, "returns_audit", id)).Where(a => a.Contains("ToStatus")).ToArray();
        Assert.Equal(4, audit.Length);
        Assert.All(audit, a => Assert.Equal(c1.ToString(), a["CorrelationRoot"].AsString));
        var receipts = await Rows(app, "returns_receipts", id);
        Assert.Equal(sent.Count, receipts.Count);
        Assert.All(receipts, r => Assert.Equal(sent[r["IdempotencyKey"].AsString].ToString(), r["CorrelationRoot"].AsString));

        // RC-5: the same key and body under c5 is the original answer, with nothing written or posted again.
        var counts = (receipts.Count, (await Rows(app, "returns_audit", id)).Count, envelopes.Count, app.Inventory.Calls.Count);
        var c5 = Guid.NewGuid();
        var replay = await Send(app, s, $"/{id}/transition", ReceiptScenario.Received(), "receive", c5);
        Assert.Equal(200, replay.Status);
        Assert.True(replay.Body["idempotentReplay"]!.GetValue<bool>());
        Assert.Equal("Received", replay.Body["status"]!.GetValue<string>());
        Assert.Equal(c5.ToString(), replay.Correlation);
        var changed = await Send(app, s, $"/{id}/transition", ReceiptScenario.Received(warehouse: "wh-other"), "receive", Guid.NewGuid());
        Assert.Equal(409, changed.Status);
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", ReceiptScenario.Code(changed.Body));
        Assert.Equal(counts, ((await Rows(app, "returns_receipts", id)).Count, (await Rows(app, "returns_audit", id)).Count,
            (await Rows(app, "returns_outbox", id)).Count, app.Inventory.Calls.Count));
    }
}
