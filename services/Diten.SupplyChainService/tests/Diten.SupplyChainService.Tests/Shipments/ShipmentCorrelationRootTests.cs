using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.SupplyChainService.Tests.Common;
using Diten.SupplyChainService.Tests.Shipments.Dispatch;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;

namespace Diten.SupplyChainService.Tests.Shipments;

/// <summary>
/// MOD-0183 r11 §26 (DL-8) — the correlation root is decided by the service. Behind the Gateway every request arrives with
/// a correlation the Gateway minted, so these tests send a NEW X-Correlation-Id on every request, which the older suites
/// (one fixed correlation per test class) could not see. Real host, real repository on the owned replica set, the real
/// INVENTORY client over <see cref="FakeInventory"/>. CR-1, CR-3 and CR-4 are here; CR-2 is in ShipmentDispatchTests and
/// CR-9 in SourceIntakeTests.
/// </summary>
public sealed class ShipmentCorrelationRootTests(ITestOutputHelper output)
{
    private const string TestSecret = "mod0183-dl8-test-signing-secret-not-for-production-123456";
    private static string Connection => Environment.GetEnvironmentVariable("MOD0183_TEST_MONGO")
        ?? throw new InvalidOperationException("MOD0183_TEST_MONGO must point to an isolated replica set.");
    private static readonly string[] StateCollections =
        ["sce_shipments", "sce_shipment_receipts", "sce_shipment_history", "sce_shipment_audit", "sce_shipment_outbox"];
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _le = Guid.NewGuid();
    private readonly Guid _actor = Guid.NewGuid();

    private sealed class Host : WebApplicationFactory<Program>
    {
        public readonly FakeInventory Inventory = new();
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(Settings()));
            return base.CreateHost(builder);
        }
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(Settings()));
            builder.ConfigureServices(s => s.StubLegalEntityValidation().UseFakeInventory(Inventory));
        }
        private static Dictionary<string, string?> Settings() => new(AuthServiceToken.JwtSettings(TestSecret))
        {
            ["Mongo:ConnectionString"] = Connection,
            ["Mongo:DatabaseName"] = "diten_mod0183_correlation_root_tests",
            ["Inventory:ReferenceBaseUrl"] = DispatchTestHost.InventoryBaseUrl
        };
    }

    private sealed record Step(string Operation, string Key, Guid Correlation);
    private sealed record Answer(int Status, JsonObject Body, string? Correlation);

    private static JsonObject CreateBody() => JsonNode.Parse("""
        {"sourceModule":"MOD-0141","sourceType":"SALES_ORDER","sourceDocumentId":"SO-DL8","warehouseReferenceId":"wh-01",
         "shipToReference":"CUST-100/ADDR-2","plannedShipAt":"2026-09-20T08:00:00Z","plannedDeliverAt":"2026-09-21T16:00:00Z",
         "lines":[{"lineNumber":"1","itemId":"b1f2c3d4-0000-0000-0000-000000000001","skuId":"c3d4e5f6-0000-0000-0000-000000000002",
         "quantity":"30.000","uomId":"EA","inventoryReferenceId":"rsv-4001","skuLevel":"Lsku","fromLocationId":"loc-01"}]}
        """)!.AsObject();
    private static JsonObject Transition(string status) => new() { ["targetStatus"] = status, ["occurredAt"] = "2026-09-20T08:15:00Z" };
    private static JsonObject Pod() => new()
    {
        ["recipientName"] = "Test Recipient", ["receivedAt"] = "2026-09-21T15:42:00Z",
        ["evidenceReferenceIds"] = new JsonArray("test-evidence"), ["note"] = "Test only"
    };

    private async Task<Answer> Send(HttpClient client, string method, string path, JsonObject? body, string? key, Guid correlation)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), "/api/shipment-bundle/shipments" + path);
        request.Headers.Add("Authorization", "Bearer " + AuthServiceToken.Mint(TestSecret, _tenant, _actor,
            new[] { "read", "create", "dispatch", "pod.capture", "cancel" }.Select(p => "supplychain.shipments." + p)));
        request.Headers.Add("X-Tenant-Id", _tenant.ToString()); request.Headers.Add("X-Legal-Entity-Id", _le.ToString());
        request.Headers.Add("X-Correlation-Id", correlation.ToString());
        if (key is not null) request.Headers.Add("Idempotency-Key", key);
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var header = response.Headers.TryGetValues("X-Correlation-Id", out var values) ? values.Single() : null;
        output.WriteLine($"{method} {path} [{correlation}] => {(int)response.StatusCode} [{header}] {text}");
        return new Answer((int)response.StatusCode, string.IsNullOrEmpty(text) ? new JsonObject() : JsonNode.Parse(text)!.AsObject(), header);
    }
    private static IMongoDatabase Db(Host app) => app.Services.GetRequiredService<IMongoDatabase>();
    private BsonDocument Scope() => new() { { "TenantId", _tenant.ToString() }, { "LegalEntityId", _le.ToString() } };
    private Task<List<BsonDocument>> Rows(Host app, string collection) =>
        Db(app).GetCollection<BsonDocument>(collection).Find(Scope()).Sort(new BsonDocument("_id", 1)).ToListAsync();
    private async Task<string[]> Snapshot(Host app)
    {
        var snapshots = new List<string>();
        foreach (var name in StateCollections) snapshots.Add(new BsonArray(await Rows(app, name)).ToJson());
        return snapshots.ToArray();
    }

    /// <summary>Create with the root correlation, then Planned, Dispatched, InTransit and POD — each with its own new correlation.</summary>
    private async Task<(Guid Id, Guid Root, List<Step> Steps)> CreateToDelivered(Host app, HttpClient client)
    {
        var root = Guid.NewGuid(); var steps = new List<Step> { new("create", "create", root) };
        var created = await Send(client, "POST", "", CreateBody(), "create", root);
        Assert.Equal(201, created.Status); Assert.Equal(root.ToString(), created.Correlation);
        var id = Guid.Parse(created.Body["shipmentId"]!.GetValue<string>());
        foreach (var status in new[] { "Planned", "Dispatched", "InTransit" })
        {
            var correlation = Guid.NewGuid();
            var moved = await Send(client, "POST", $"/{id}/transition", Transition(status), "to-" + status, correlation);
            Assert.True(moved.Status == 200, $"{status} with a new correlation answered {moved.Status} {moved.Body.ToJsonString()}");
            Assert.Equal(status, moved.Body["status"]!.GetValue<string>());
            Assert.Equal(correlation.ToString(), moved.Correlation);
            steps.Add(new("transition", "to-" + status, correlation));
        }
        var podCorrelation = Guid.NewGuid();
        var pod = await Send(client, "POST", $"/{id}/pod", Pod(), "pod", podCorrelation);
        Assert.True(pod.Status == 201, $"POD with a new correlation answered {pod.Status} {pod.Body.ToJsonString()}");
        Assert.Equal(podCorrelation.ToString(), pod.Correlation);
        steps.Add(new("pod", "pod", podCorrelation));
        return (id, root, steps);
    }

    // CR-1 (R11-1, R11-2): a different correlation on a later command is not a refusal; the root never changes.
    [Fact]
    public async Task CR1_TransitionsDispatchAndPodEachWithANewCorrelationAllSucceedAndTheRootStaysTheCreateCorrelation()
    {
        using var app = new Host(); using var client = app.CreateClient();
        var (id, root, steps) = await CreateToDelivered(app, client);
        Assert.Equal(steps.Count, steps.Select(s => s.Correlation).Distinct().Count());
        var detail = await Send(client, "GET", "/" + id, null, null, Guid.NewGuid());
        Assert.Equal(200, detail.Status);
        Assert.Equal("Delivered", detail.Body["status"]!.GetValue<string>());
        Assert.Equal(root.ToString(), detail.Body["lifecycleCorrelationId"]!.GetValue<string>());
        var stored = await Db(app).GetCollection<BsonDocument>("sce_shipments").Find(Scope().Add("_id", id.ToString())).SingleAsync();
        Assert.Equal(root.ToString(), stored["CorrelationId"].AsString);
        Assert.Equal(root.ToString(), stored["LifecycleCorrelationId"].AsString);
        // R11-4: §23.1 still forwards the REQUEST's correlation to INVENTORY at dispatch.
        var issue = Assert.Single(app.Inventory.Calls);
        Assert.Equal(steps.Single(s => s.Key == "to-Dispatched").Correlation.ToString(), issue.Correlation);
    }

    // CR-3 (R11-3, R11-4): every lifecycle entry and outbox event carries the root; each receipt carries its own request's correlation.
    [Fact]
    public async Task CR3_EveryLifecycleEntryAndOutboxEventCarriesTheRootAndEachReceiptItsOwnRequestCorrelation()
    {
        using var app = new Host(); using var client = app.CreateClient();
        var (id, root, steps) = await CreateToDelivered(app, client);

        var history = await Rows(app, "sce_shipment_history");
        Assert.Equal(5, history.Count);
        Assert.All(history, row => { Assert.Equal(id.ToString(), row["ShipmentId"].AsString); Assert.Equal(root.ToString(), row["CorrelationId"].AsString); });

        var outbox = await Rows(app, "sce_shipment_outbox");
        Assert.Equal(new[] { "PodCaptured", "ShipmentCreated", "ShipmentDelivered", "ShipmentDispatched", "ShipmentInTransit", "ShipmentPlanned" },
            outbox.Select(row => row["EventType"].AsString).OrderBy(x => x, StringComparer.Ordinal));
        Assert.All(outbox, row =>
        {
            Assert.Equal(root.ToString(), row["CorrelationId"].AsString);
            using var payload = JsonDocument.Parse(row["PayloadJson"].AsString);
            Assert.Equal(root.ToString(), payload.RootElement.GetProperty("correlationId").GetString());
            // causationId stays the command id, never a correlation.
            Assert.Equal(row["CausationId"].AsString, payload.RootElement.GetProperty("causationId").GetString());
            Assert.DoesNotContain(steps, s => s.Correlation.ToString() == row["CausationId"].AsString);
        });

        var receipts = await Rows(app, "sce_shipment_receipts");
        Assert.Equal(steps.Count, receipts.Count);
        foreach (var step in steps)
        {
            var receipt = Assert.Single(receipts, r => r["Operation"].AsString == step.Operation && r["Key"].AsString == step.Key);
            Assert.Equal(step.Correlation.ToString(), receipt["CorrelationId"].AsString);
        }
    }

    // CR-4 (R11-5): a replay is recognised by its fingerprint alone. Same key + same body + a NEW correlation is the original
    // result with idempotentReplay and the new correlation in the header, and writes nothing; a changed body is 409.
    [Theory]
    [InlineData("create")]
    [InlineData("transition")]
    [InlineData("pod")]
    public async Task CR4_ReplayWithANewCorrelationIsTheOriginalResultAndAChangedBodyIsKeyReused(string operation)
    {
        using var app = new Host(); using var client = app.CreateClient();
        var key = "cr4-" + operation; var first = Guid.NewGuid();
        string path; JsonObject body; JsonObject changed; int firstStatus; int replayStatus; string identity;
        if (operation == "create")
        {
            path = ""; body = CreateBody(); changed = CreateBody(); changed["shipToReference"] = "other";
            firstStatus = 201; replayStatus = 200; identity = "shipmentId";
        }
        else
        {
            var seed = await Send(client, "POST", "", CreateBody(), "seed", first);
            Assert.Equal(201, seed.Status);
            var id = seed.Body["shipmentId"]!.GetValue<string>();
            if (operation == "transition")
            {
                path = $"/{id}/transition"; body = Transition("Planned"); changed = Transition("Cancelled");
                firstStatus = 200; replayStatus = 200; identity = "shipmentId";
            }
            else
            {
                foreach (var status in new[] { "Planned", "Dispatched" })
                    Assert.Equal(200, (await Send(client, "POST", $"/{id}/transition", Transition(status), "seed-" + status, first)).Status);
                path = $"/{id}/pod"; body = Pod(); changed = Pod(); changed["recipientName"] = "Someone Else";
                firstStatus = 201; replayStatus = 201; identity = "podId";
            }
        }
        var original = await Send(client, "POST", path, body, key, first);
        Assert.Equal(firstStatus, original.Status);
        Assert.False(original.Body["idempotentReplay"]!.GetValue<bool>());
        var before = await Snapshot(app); var inventoryCalls = app.Inventory.Calls.Count;

        var second = Guid.NewGuid();
        var replay = await Send(client, "POST", path, body, key, second);
        Assert.True(replay.Status == replayStatus, $"replay with a new correlation answered {replay.Status} {replay.Body.ToJsonString()}");
        Assert.True(replay.Body["idempotentReplay"]!.GetValue<bool>());
        Assert.Equal(original.Body[identity]!.GetValue<string>(), replay.Body[identity]!.GetValue<string>());
        Assert.Equal(second.ToString(), replay.Correlation);
        Assert.Equal(before, await Snapshot(app));
        Assert.Equal(inventoryCalls, app.Inventory.Calls.Count);

        var third = Guid.NewGuid();
        var conflict = await Send(client, "POST", path, changed, key, third);
        Assert.Equal(409, conflict.Status);
        Assert.Equal("IDEMPOTENCY_KEY_REUSED", conflict.Body["error"]!["code"]!.GetValue<string>());
        Assert.Equal(third.ToString(), conflict.Correlation);
        Assert.Equal(third.ToString(), conflict.Body["error"]!["correlationId"]!.GetValue<string>());
        Assert.Equal(before, await Snapshot(app));
        Assert.Equal(inventoryCalls, app.Inventory.Calls.Count);
    }
}
