using System.Net;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Infrastructure;
using Diten.ProcurementService.Infrastructure.Clients;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>
/// MOD-0142-FU01 DL-1 — the three Gateway clients, the mode switch and the start-up checks, without a database:
/// AC-1 (mode × environment), AC-2 (addresses and headers), AC-4 (lot resolution), AC-18 (LOCATION rules), AC-30 (start-up
/// validation), §13 (the class of every upstream answer), the fake's fingerprint list pinned to INVENTORY's code, and the
/// 7-language error texts.
/// </summary>
public sealed class GrnUpstreamClientTests
{
    private static readonly Guid Le = Guid.NewGuid();
    private static readonly IConfiguration Configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Inventory:ReferenceBaseUrl"] = "http://gateway.test/" }).Build();

    private sealed class Kit
    {
        public FakeUpstream Upstream { get; } = new();
        public StubCallContext Caller { get; } = new(Le, Guid.NewGuid(), "Bearer the-callers-token");
        public HttpClient Http => new(Upstream, disposeHandler: false);
        public HttpInventoryPostingClient Inventory => new(Http, Configuration, Caller);
        public HttpTraceLotClient Trace => new(Http, Configuration, Caller);
        public HttpLocationReferenceClient Locations => new(Http, Configuration, Caller);
    }

    private static readonly Func<CancellationToken, Task<bool>> Always = _ => Task.FromResult(true);

    private static InventoryMovementRequest Receipt(string key = "k#a1#0") => new(
        key, "GOODS_RECEIPT_PO", GrnHarness.Item1, GrnHarness.Sku1, "Lsku", "10", "BOX", "MOD-0142", "GOODS_RECEIPT", "GRN-1",
        DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch, "GRN-1", "wh-01", "loc-1", "AVAILABLE");

    // ── AC-2: addresses and headers ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_every_call_goes_to_the_gateway_with_the_callers_token_company_and_one_correlation_id()
    {
        var kit = new Kit();
        kit.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        kit.Upstream.Locations["loc-1"] = new FakeUpstream.Location("Active", true, Le, "wh-01");

        await kit.Locations.ValidateReceivingLocationAsync("wh-01", "loc-1", Always);
        await kit.Trace.CreateOrResolveLotAsync(new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), Always);
        await kit.Inventory.PostMovementAsync(Receipt());

        var calls = kit.Upstream.Snapshot();
        Assert.Equal(
            ["GET /api/locations/loc-1", "GET /api/locations/loc-1/path", "POST /api/trace/lots", "POST /api/inventory/movements"],
            calls.Select(c => $"{c.Method} {c.Path}"));
        Assert.All(calls, c =>
        {
            Assert.Equal("Bearer the-callers-token", c.Authorization);
            Assert.Equal(Le.ToString("D"), c.LegalEntityId);
            Assert.Equal(kit.Caller.CorrelationId.ToString("D"), c.CorrelationId);
            Assert.False(c.HasTenantHeader);
        });
        Assert.Null(calls[0].IdempotencyKey);                 // LOCATION reads carry no key
        Assert.Null(calls[1].IdempotencyKey);
        Assert.Equal("k#lot#0", calls[2].IdempotencyKey);     // = the body's key
        Assert.Equal("k#lot#0", calls[2].Text("idempotencyKey"));
        Assert.Equal("k#a1#0", calls[3].IdempotencyKey);
        Assert.Equal("k#a1#0", calls[3].Text("idempotencyKey"));
        Assert.Equal(["idempotencyKey", "itemId", "lotNumber", "skuId", "skuLevel"], calls[2].Json!.Select(p => p.Key).Order());
    }

    // ── §13: the class of every INVENTORY answer ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(422, "LOT_REQUIRED", UpstreamOutcomeKind.Rejected)]
    [InlineData(400, "INVALID_REQUEST", UpstreamOutcomeKind.Rejected)]
    [InlineData(403, "CROSS_LE_FORBIDDEN", UpstreamOutcomeKind.Rejected)]
    [InlineData(403, null, UpstreamOutcomeKind.Rejected)]
    [InlineData(401, null, UpstreamOutcomeKind.Unauthorized)]
    [InlineData(503, "INVENTORY_UNAVAILABLE", UpstreamOutcomeKind.Unavailable)]
    [InlineData(503, null, UpstreamOutcomeKind.Uncertain)]
    [InlineData(409, "ANYTHING", UpstreamOutcomeKind.Uncertain)]
    [InlineData(500, null, UpstreamOutcomeKind.Uncertain)]
    [InlineData(502, null, UpstreamOutcomeKind.Uncertain)]
    [InlineData(504, null, UpstreamOutcomeKind.Uncertain)]
    [InlineData(302, null, UpstreamOutcomeKind.Uncertain)]
    public async Task Failure_path_inventory_answers_are_classified(int status, string? code, UpstreamOutcomeKind expected)
    {
        var kit = new Kit();
        kit.Upstream.Script(c => c.IsMovement, _ => FakeUpstream.Error(status, code));

        var outcome = await kit.Inventory.PostMovementAsync(Receipt());

        Assert.Equal(expected, outcome.Kind);
        Assert.Equal(status, outcome.HttpStatus);
        Assert.Equal(code, outcome.ErrorCode);
    }

    [Fact]
    public async Task Failure_path_unreadable_success_timeout_and_lost_connection_are_uncertain_and_a_replay_is_success()
    {
        var kit = new Kit();
        kit.Upstream.Script(c => c.IsMovement, _ => FakeUpstream.Json(201, new JsonObject { ["postedAt"] = "x" }));   // no transactionId
        Assert.Equal(UpstreamOutcomeKind.Uncertain, (await kit.Inventory.PostMovementAsync(Receipt("a"))).Kind);
        kit.Upstream.Script(c => c.IsMovement, _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<html>") });
        Assert.Equal(UpstreamOutcomeKind.Uncertain, (await kit.Inventory.PostMovementAsync(Receipt("b"))).Kind);
        kit.Upstream.Script(c => c.IsMovement, _ => throw new TaskCanceledException("timeout"));
        Assert.Equal(UpstreamOutcomeKind.Uncertain, (await kit.Inventory.PostMovementAsync(Receipt("c"))).Kind);
        kit.Upstream.Script(c => c.IsMovement, _ => null);                                                              // connection lost
        Assert.Equal(UpstreamOutcomeKind.Uncertain, (await kit.Inventory.PostMovementAsync(Receipt("d"))).Kind);

        var first = await kit.Inventory.PostMovementAsync(Receipt("e"));
        var replay = await kit.Inventory.PostMovementAsync(Receipt("e"));
        Assert.Equal(UpstreamOutcomeKind.Success, first.Kind);
        Assert.Equal(201, first.HttpStatus);
        Assert.Equal(200, replay.HttpStatus);
        Assert.True(replay.IdempotentReplay);
        Assert.Equal(first.TransactionId, replay.TransactionId);
    }

    [Fact]
    public async Task Failure_path_the_record_number_of_a_rejected_reversal_is_read_from_the_envelope()
    {
        var kit = new Kit();
        kit.Upstream.Script(c => c.IsMovement, _ => FakeUpstream.Error(422, "REVERSAL_QUALITY_RECORD_LOCKED", "QR-42"));

        var outcome = await kit.Inventory.PostMovementAsync(Receipt());

        Assert.Equal("REVERSAL_QUALITY_RECORD_LOCKED", outcome.ErrorCode);
        Assert.Equal("QR-42", outcome.RecordNumber);
    }

    // ── AC-18: the LOCATION rules (INVENTORY's own rule; the LE match is unconditional) ────────────────────────────

    [Fact]
    public async Task AC18_location_must_exist_be_active_stockable_of_this_company_and_under_the_warehouse()
    {
        var kit = new Kit();
        var other = Guid.NewGuid();
        kit.Upstream.Locations["ok"] = new FakeUpstream.Location("Active", true, Le, "wh-01");
        kit.Upstream.Locations["inactive"] = new FakeUpstream.Location("Inactive", true, Le, "wh-01");
        kit.Upstream.Locations["zone"] = new FakeUpstream.Location("Active", false, Le, "wh-01");
        kit.Upstream.Locations["other-le"] = new FakeUpstream.Location("Active", true, other, "wh-01");
        kit.Upstream.Locations["other-wh"] = new FakeUpstream.Location("Active", true, Le, "wh-02");

        Assert.Equal(LocationCheckResult.Valid, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "ok", Always));
        Assert.Equal(LocationCheckResult.Unknown, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "missing", Always));
        Assert.Equal(LocationCheckResult.Unknown, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "inactive", Always));
        Assert.Equal(LocationCheckResult.Unknown, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "zone", Always));
        Assert.Equal(LocationCheckResult.Unknown, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "other-le", Always));
        Assert.Equal(LocationCheckResult.Unknown, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "other-wh", Always));
    }

    [Fact]
    public async Task AC18_location_401_403_and_unavailable_answers_are_told_apart()
    {
        var kit = new Kit();
        kit.Upstream.Locations["ok"] = new FakeUpstream.Location("Active", true, Le, "wh-01");

        async Task<LocationCheckResult> With(Func<FakeUpstream.Call, HttpResponseMessage?> answer, bool onPath = false)
        {
            kit.Upstream.Script(c => c.IsLocation && c.Path.EndsWith("/path", StringComparison.Ordinal) == onPath, answer);
            return await kit.Locations.ValidateReceivingLocationAsync("wh-01", "ok", Always);
        }

        Assert.Equal(LocationCheckResult.Unauthorized, await With(_ => FakeUpstream.Error(401, null)));
        Assert.Equal(LocationCheckResult.Forbidden, await With(_ => FakeUpstream.Error(403, null)));
        Assert.Equal(LocationCheckResult.Unavailable, await With(_ => FakeUpstream.Error(503, "LOCATION_MASTER_UNAVAILABLE")));
        Assert.Equal(LocationCheckResult.Unavailable, await With(_ => FakeUpstream.Error(500, null)));
        Assert.Equal(LocationCheckResult.Unavailable, await With(_ => throw new TaskCanceledException("timeout")));
        Assert.Equal(LocationCheckResult.Unavailable, await With(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("not json") }));
        Assert.Equal(LocationCheckResult.Unavailable, await With(_ => FakeUpstream.Error(503, null), onPath: true));
        Assert.Equal(LocationCheckResult.Forbidden, await With(_ => FakeUpstream.Error(403, null), onPath: true));

        // the lease callback refusing means the read is not made
        var before = kit.Upstream.CallCount;
        Assert.Equal(LocationCheckResult.LeaseLost, await kit.Locations.ValidateReceivingLocationAsync("wh-01", "ok", _ => Task.FromResult(false)));
        Assert.Equal(before, kit.Upstream.CallCount);
    }

    // ── AC-4: the existing lot (S-4) is found by an exact match, page by page ──────────────────────────────────────

    [Fact]
    public async Task AC4_existing_lot_is_resolved_by_exact_number_and_sku_only()
    {
        var kit = new Kit();
        kit.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        kit.Upstream.AddLot("L10", GrnHarness.LotSku);
        kit.Upstream.AddLot("XL1", GrnHarness.LotSku);
        kit.Upstream.AddLot("ZZ9", GrnHarness.LotSku, manufacturerLot: "L1");     // q also matches the manufacturer lot
        kit.Upstream.AddLot("L1", GrnHarness.LotSku, skuLevel: "Gsku");           // the same number at another SKU level
        var wanted = kit.Upstream.AddLot("L1", GrnHarness.LotSku);

        var outcome = await kit.Trace.CreateOrResolveLotAsync(new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), Always);

        Assert.Equal(UpstreamOutcomeKind.Success, outcome.Kind);
        Assert.Equal(wanted.LotId, outcome.LotId);
        var list = Assert.Single(kit.Upstream.Snapshot(), c => c.IsListLots);
        Assert.Contains("pageSize=200", list.Query);
        Assert.Contains("page=1", list.Query);
        Assert.Contains("q=L1", list.Query);
    }

    [Fact]
    public async Task AC4_exact_match_on_the_second_page_is_found_and_none_several_or_too_many_pages_fail_closed()
    {
        // second page: 200 near-matches first, the exact one after them
        var paged = new Kit();
        paged.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        for (var i = 0; i < 200; i++)
        {
            paged.Upstream.AddLot($"L1-{i:000}", GrnHarness.LotSku);
        }

        var wanted = paged.Upstream.AddLot("L1", GrnHarness.LotSku);
        var found = await paged.Trace.CreateOrResolveLotAsync(new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), Always);
        Assert.Equal(wanted.LotId, found.LotId);
        Assert.Equal(2, paged.Upstream.Snapshot().Count(c => c.IsListLots));

        // none: TRACE says 409 but the list shows no exact match
        var none = new Kit();
        none.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        none.Upstream.AddLot("L10", GrnHarness.LotSku);
        none.Upstream.Script(c => c.IsCreateLot, _ => FakeUpstream.Error(409, "LOT_ALREADY_EXISTS"));
        var missing = await none.Trace.CreateOrResolveLotAsync(new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), Always);
        Assert.Equal(UpstreamOutcomeKind.Rejected, missing.Kind);
        Assert.True(missing.ResolutionFailed);
        Assert.Equal("LOT_RESOLUTION_FAILED", missing.ErrorCode);

        // several exact matches (not expected — the business key is unique — so it is refused, not guessed)
        var twice = new Kit();
        twice.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        twice.Upstream.AddLot("L1", GrnHarness.LotSku);
        twice.Upstream.AddLot("L1", GrnHarness.LotSku);
        Assert.True((await twice.Trace.CreateOrResolveLotAsync(new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), Always)).ResolutionFailed);

        // more than 5 pages: 1000 near-matches and the exact one on page 6 — not read to the end, refused; 5 pages, each after the callback
        var deep = new Kit();
        deep.Upstream.LotControlledSkus.Add(GrnHarness.LotSku);
        for (var i = 0; i < 1000; i++)
        {
            deep.Upstream.AddLot($"L1-{i:0000}", GrnHarness.LotSku);
        }

        deep.Upstream.AddLot("L1", GrnHarness.LotSku);
        var callbacks = 0;
        var tooDeep = await deep.Trace.CreateOrResolveLotAsync(
            new TraceLotRequest("k#lot#0", GrnHarness.Item1, GrnHarness.LotSku, "Lsku", "L1"), _ => { callbacks++; return Task.FromResult(true); });
        Assert.True(tooDeep.ResolutionFailed);
        Assert.Equal(5, deep.Upstream.Snapshot().Count(c => c.IsListLots));
        Assert.Equal(6, callbacks);     // createLot + 5 pages
    }

    // ── AC-1 / AC-30: mode × environment, and the start-up checks ───────────────────────────────────────────────────

    private sealed class Env(string name) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = name;
        public string ApplicationName { get; set; } = "tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    private static ServiceProvider Build(string environment, params (string Key, string? Value)[] settings)
    {
        var values = new Dictionary<string, string?> { ["Inventory:ReferenceBaseUrl"] = "http://127.0.0.1:5000/" };
        foreach (var (key, value) in settings)
        {
            values[key] = value;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddInfrastructure();
        services.AddGrnInventoryIntegration(configuration, new Env(environment));
        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData("Production", null)]
    [InlineData("Development", null)]
    [InlineData("Production", "Http")]
    [InlineData("Development", "Http")]
    [InlineData("Testing", "Http")]
    public void AC1_absent_or_Http_mode_resolves_the_three_http_clients(string environment, string? mode)
    {
        using var provider = Build(environment, ("Inventory:Mode", mode));
        using var scope = provider.CreateScope();

        Assert.IsType<HttpInventoryPostingClient>(scope.ServiceProvider.GetRequiredService<IInventoryPostingClient>());
        Assert.IsType<HttpTraceLotClient>(scope.ServiceProvider.GetRequiredService<ITraceLotClient>());
        Assert.IsType<HttpLocationReferenceClient>(scope.ServiceProvider.GetRequiredService<ILocationReferenceClient>());
    }

    [Fact]
    public void AC1_Mock_mode_is_accepted_only_in_the_Testing_environment_and_an_unknown_mode_stops_the_start_up()
    {
        using (var provider = Build("Testing", ("Inventory:Mode", "Mock")))
        {
            Assert.IsType<MockInventoryPostingClient>(provider.GetRequiredService<IInventoryPostingClient>());
            Assert.IsType<MockTraceLotClient>(provider.GetRequiredService<ITraceLotClient>());
            Assert.IsType<MockLocationReferenceClient>(provider.GetRequiredService<ILocationReferenceClient>());
        }

        foreach (var environment in new[] { "Development", "Production", "Staging" })
        {
            var refused = Assert.Throws<InvalidOperationException>(() => Build(environment, ("Inventory:Mode", "Mock")));
            Assert.Contains("Inventory:Mode", refused.Message);
        }

        foreach (var mode in new[] { "mock", "HTTP", "Real", "0" })
        {
            Assert.Contains("Inventory:Mode", Assert.Throws<InvalidOperationException>(() => Build("Testing", ("Inventory:Mode", mode))).Message);
        }

        // the Persistence layer registers no mock any more
        var persistence = File.ReadAllText(Path.Combine(RepoRoot(), "services", "Diten.ProcurementService", "src",
            "Diten.ProcurementService.Persistence", "DependencyInjection.cs"));
        Assert.DoesNotContain("AddSingleton<IInventoryPostingClient", persistence);
    }

    [Theory]
    [InlineData("")]
    [InlineData("api/")]
    [InlineData("localhost:5000")]
    [InlineData("ftp://gateway/")]
    [InlineData("//gateway/")]
    public void AC30_Http_mode_refuses_a_missing_relative_or_non_http_reference_base_url(string value)
    {
        var refused = Assert.Throws<InvalidOperationException>(() => Build("Production", ("Inventory:ReferenceBaseUrl", value)));
        Assert.Contains("Inventory:ReferenceBaseUrl", refused.Message);
    }

    [Fact]
    public void AC30_reference_base_url_http_and_https_pass_and_Mock_mode_does_not_need_one()
    {
        Build("Production", ("Inventory:ReferenceBaseUrl", "http://127.0.0.1:5000/")).Dispose();
        Build("Production", ("Inventory:ReferenceBaseUrl", "https://gateway.example/")).Dispose();
        Build("Testing", ("Inventory:Mode", "Mock"), ("Inventory:ReferenceBaseUrl", "")).Dispose();
    }

    [Fact]
    public void AC30_lease_must_cover_three_request_timeouts()
    {
        var refused = Assert.Throws<InvalidOperationException>(() => Build("Production", ("Grn:PostingLeaseSeconds", "29"), ("Inventory:RequestTimeoutSeconds", "10")));
        Assert.Contains("Grn:PostingLeaseSeconds", refused.Message);

        using var equal = Build("Production", ("Grn:PostingLeaseSeconds", "30"), ("Inventory:RequestTimeoutSeconds", "10"));
        Assert.Equal(new GrnPostingOptions(30, 5, 10), equal.GetRequiredService<GrnPostingOptions>());

        using var defaults = Build("Production");
        Assert.Equal(new GrnPostingOptions(60, 5, 10), defaults.GetRequiredService<GrnPostingOptions>());
    }

    [Theory]
    [InlineData("0", false)]
    [InlineData("21", false)]
    [InlineData("-1", false)]
    [InlineData("five", false)]
    [InlineData("1", true)]
    [InlineData("20", true)]
    public void AC30_max_posting_attempts_is_a_number_between_1_and_20(string value, bool accepted)
    {
        if (accepted)
        {
            using var provider = Build("Production", ("Grn:MaxPostingAttempts", value));
            Assert.Equal(int.Parse(value), provider.GetRequiredService<GrnPostingOptions>().MaxPostingAttempts);
        }
        else
        {
            Assert.Contains("Grn:MaxPostingAttempts", Assert.Throws<InvalidOperationException>(() => Build("Production", ("Grn:MaxPostingAttempts", value))).Message);
        }
    }

    // ── the fake INVENTORY is tied to INVENTORY's own fingerprint list (file text, not a copy) ─────────────────────

    [Fact]
    public void Fake_inventory_fingerprint_members_are_the_ones_in_the_Inventory_service_code()
    {
        var source = File.ReadAllText(Path.Combine(RepoRoot(), "services", "Diten.InventoryService", "src", "Diten.InventoryService.Application",
            "Features", "Inventory", "Services", "RequestFingerprint.cs"));
        var initializer = source[source.IndexOf("new SortedDictionary", StringComparison.Ordinal)..source.IndexOf("};", StringComparison.Ordinal)];
        var members = Regex.Matches(initializer, "\\[\"([A-Za-z]+)\"\\]\\s*=").Select(m => m.Groups[1].Value).ToList();

        Assert.NotEmpty(members);
        Assert.Equal(members.Order(), FakeUpstream.FingerprintFields.Order());
        Assert.Contains("movement.TransactionDate.UtcTicks", source);     // dates are compared as UTC ticks — the fake does the same
        Assert.Contains("movement.PostingDate.UtcTicks", source);
    }

    // ── the 7-language error texts ──────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Error_texts_exist_in_the_seven_languages_with_the_same_keys()
    {
        var folder = Path.Combine(RepoRoot(), "services", "Diten.ProcurementService", "src", "Diten.ProcurementService.Application", "Features", "Grn");
        var files = GrnErrorText.Languages.ToDictionary(l => l, l => XDocument.Load(Path.Combine(folder, $"GrnErrorText_{l}.resx"))
            .Root!.Elements("data").ToDictionary(d => d.Attribute("name")!.Value, d => d.Element("value")!.Value));

        Assert.Equal(["ar", "en", "es", "fr", "ru", "tr", "zh"], files.Keys.Order());
        var keys = files["en"].Keys.Order().ToList();
        Assert.Contains("Grn.Error.GRN_COMPENSATION_BLOCKED", keys);
        foreach (var (language, texts) in files)
        {
            Assert.Equal(keys, texts.Keys.Order());
            Assert.All(texts.Values, v => Assert.False(string.IsNullOrWhiteSpace(v)));
            if (language != "en")
            {
                Assert.All(keys, k => Assert.NotEqual(files["en"][k], texts[k]));     // translated, not copied
            }

            // the embedded resource answers the file's text
            Assert.All(keys.Where(k => k != GrnErrorText.UpstreamKey), k => Assert.Equal(texts[k], GrnErrorText.Message(k["Grn.Error.".Length..], language)));
            Assert.Contains("{0}", texts[GrnErrorText.UpstreamKey]);
            Assert.Contains("LOT_REQUIRED", GrnErrorText.Message("LOT_REQUIRED", language));     // an upstream code → the generic text with the code
        }

        Assert.Equal(files["tr"]["Grn.Error.INVALID_STATE"], GrnErrorText.Message("INVALID_STATE", "tr-TR,tr;q=0.9"));
        Assert.Equal(files["en"]["Grn.Error.INVALID_STATE"], GrnErrorText.Message("INVALID_STATE", "de"));
    }

    internal static string RepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "AGENTS.md")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Repository root (AGENTS.md) not found above the test output.");
    }
}
