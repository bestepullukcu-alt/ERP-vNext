using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Gate = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillGateKit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T7 (MDM-0220-DL1, rev 2026-12-02b, §22.3.1 G) — no DRAFT window, through the shipped host
/// (MdmHttpHost unchanged, Program.cs as shipped): the start never stops; while the replica's gate is closed every Legal
/// Entity endpoint answers 503 LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING (after 401 / 403), nothing else is affected, and the
/// gate opens once a backfill attempt succeeds. Rows are written on the host's own mongod BEFORE it is built
/// (MdmHttpHost.ConfigureMoreServices runs while the host is built, before Program.cs reaches the gate's start call).
/// Derived hosts and variants set process environment variables, so the class runs in the MDM HTTP collection.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityApprovalBackfillStartupTests(MdmHttpHost host)
{
    private static readonly Guid User = Guid.NewGuid();

    // (a) Healthy start: the first attempt finishes within StartWait, so there is no 503 window at all.
    [Fact]
    public async Task First_answer_after_start_is_approved()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null); // AC-T6 row 1: Active, element absent
        var derived = new GateHost([row]);
        try
        {
            await Gate.StartAsync(derived);

            var client = derived.Client(derived.Token(row.TenantId, User, Kit.Read));
            var first = await client.GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");
            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
            Assert.Equal("APPROVED", (await Envelope.ReadAsync(first)).GetProperty("data").GetProperty("approvalStatus").GetString());

            var list = await client.GetAsync("/api/legal-entities/lookup");
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            var item = Assert.Single((await Envelope.ReadAsync(list)).GetProperty("data").EnumerateArray(),
                x => x.GetProperty("legalEntityId").GetGuid() == row.Id);
            Assert.Equal("APPROVED", item.GetProperty("approvalStatus").GetString());
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (b) The window: the store fails on the server (the receipts collection refuses every insert) → the host OPENS; each
    // of the ten gated requests (G.1 rows 1–10) answers 503 PENDING and changes nothing.
    [Theory]
    [InlineData("G01")]
    [InlineData("G02")]
    [InlineData("G03")]
    [InlineData("G04")]
    [InlineData("G05")]
    [InlineData("G06")]
    [InlineData("G07")]
    [InlineData("G08")]
    [InlineData("G09")]
    [InlineData("G10")]
    public async Task Every_gated_path_answers_503_pending_while_the_backfill_fails(string gatedRow)
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived); // no exception: the start is never stopped
            var database = Gate.OwnDatabase(derived);
            var before = await Kit.RawRowAsync(database, row.Id);
            Assert.False(before.Contains("ApprovalStatus"));
            Assert.Equal(0, before["Version"].AsInt32);

            var response = await SendGatedAsync(derived, row, gatedRow);

            await Gate.AssertPendingAsync(response);
            var after = await Kit.RawRowAsync(database, row.Id);
            Assert.Equal(before, after);
            Assert.False(after.Contains("ApprovalStatus"));
            Assert.Equal(0, after["Version"].AsInt32);
            Assert.Equal(1, await Gate.CountAsync(database, Kit.LegalEntities)); // no row created
            Assert.Equal(0, await Gate.CountAsync(database, Gate.Receipts));
            Assert.Equal(0, await Gate.CountAsync(database, Gate.Markers));
            Assert.DoesNotContain(derived.Audit.Forwarded, x => x.RequestType != "BackfillLegacyLegalEntityApprovalStatusCommand");
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (b) Authorization runs before the gate (UAS-001): no token → 401, no permission → 403 — never the gate's 503.
    [Fact]
    public async Task Auth_answers_401_and_403_before_the_gate()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived);
            var path = $"/api/legal-entities/{row.Id}/lookup-validation";

            // Through the Gateway every call carries the tenant header; without it the tenant middleware answers 400 first
            // (GskuLifecycleHttpTests / BankMasterHttpTests do the same).
            var anonymousClient = derived.Client(null);
            anonymousClient.DefaultRequestHeaders.Add("X-Tenant-Id", row.TenantId.ToString("D"));
            var anonymous = await anonymousClient.GetAsync(path);
            var unpermitted = await derived.Client(derived.Token(row.TenantId, User, "mdm.items.read")).GetAsync(path);

            Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, unpermitted.StatusCode);
            Assert.DoesNotContain(Gate.Pending, await unpermitted.Content.ReadAsStringAsync());
            // The gate is still closed: a permitted caller gets the gate's answer.
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row));
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (b) Not gated: /health, the static Legal Entity lookups, and a non-Legal-Entity data endpoint.
    [Fact]
    public async Task Ungated_paths_answer_while_the_gate_is_closed()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived);
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row)); // closed

            var health = await derived.Client(null).GetAsync("/health");
            var lookups = await derived.Client(derived.Token(row.TenantId, User, Kit.Read))
                .GetAsync("/api/legal-entities/lookups/legal-form");
            var item = await derived.Client(derived.Token(row.TenantId, User, "mdm.product-master.read"))
                .GetAsync($"/api/product-master/items/{Guid.NewGuid():D}");

            Assert.Equal(HttpStatusCode.OK, health.StatusCode);
            Assert.Equal(HttpStatusCode.OK, lookups.StatusCode);
            Assert.DoesNotContain(Gate.Pending, await lookups.Content.ReadAsStringAsync());
            Assert.DoesNotContain(Gate.Pending, await item.Content.ReadAsStringAsync());
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (b) last step: the store failure is removed → within the delay the gate's last Error line names + 10 s the gate
    // opens on a retry: 200 APPROVED, the /lookup item APPROVED, exactly one receipt for the row.
    [Fact]
    public async Task Gate_opens_after_the_store_failure_is_removed()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], rejectReceipts: true);
        try
        {
            await Gate.StartAsync(derived);
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row));
            var database = Gate.OwnDatabase(derived);

            await Gate.LiftReceiptValidatorAsync(database);
            var within = Gate.LastNamedDelay(Gate.GateErrors(derived.Logs)) + TimeSpan.FromSeconds(10);
            await Gate.WaitUntilAsync(async () =>
                (await Gate.LookupValidationAsync(derived, row)).StatusCode == HttpStatusCode.OK, within, "the gate opens");

            var answer = await Gate.LookupValidationAsync(derived, row);
            Assert.Equal("APPROVED", (await Envelope.ReadAsync(answer)).GetProperty("data").GetProperty("approvalStatus").GetString());
            var list = await derived.Client(derived.Token(row.TenantId, User, Kit.Read)).GetAsync("/api/legal-entities/lookup");
            var listed = Assert.Single((await Envelope.ReadAsync(list)).GetProperty("data").EnumerateArray(),
                x => x.GetProperty("legalEntityId").GetGuid() == row.Id);
            Assert.Equal("APPROVED", listed.GetProperty("approvalStatus").GetString());
            Assert.Equal(1, await database.GetCollection<BsonDocument>(Gate.Receipts).CountDocumentsAsync(
                Builders<BsonDocument>.Filter.Eq("LegalEntityId", new BsonBinaryData(row.Id, GuidRepresentation.Standard))));
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    // (c) Mongo away at start: a variant whose client points at a loopback forwarder that refuses → the variant opens
    // within StartWait + 5 s; lookup-validation answers 503 PENDING; /health 200.
    [Fact]
    public async Task Mongo_away_at_start_opens_the_host_and_answers_503_pending()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        Gate.InsertRow1(host.Database, row);
        using var forwarder = new LoopbackForwarder();
        var watch = Stopwatch.StartNew();
        await using var variant = AwayVariant(forwarder);
        watch.Stop();

        Assert.True(watch.Elapsed <= TimeSpan.FromSeconds(15), $"the variant took {watch.Elapsed.TotalSeconds:0.0} s to open");
        await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(host, row, variant));
        Assert.Equal(HttpStatusCode.OK, (await variant.CreateClient().GetAsync("/health")).StatusCode);
    }

    // (d) Mongo returns: the forwarder starts forwarding to the host's own mongod → within the delay the gate's last Error
    // line names + 10 s: 200 APPROVED, the element is 3, one receipt, the tenant's marker exists.
    [Fact]
    public async Task Mongo_returning_opens_the_gate_and_completes_the_backfill()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        Gate.InsertRow1(host.Database, row);
        using var forwarder = new LoopbackForwarder();
        var logged = host.Logs.Entries.Count;
        await using var variant = AwayVariant(forwarder);
        await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(host, row, variant));

        var mongod = new MongoUrl(host.MongoConnectionString).Server;
        forwarder.Target = new DnsEndPoint(mongod.Host, mongod.Port);
        var within = Gate.LastNamedDelay(Gate.GateErrors(host.Logs, logged)) + TimeSpan.FromSeconds(10);
        await Gate.WaitUntilAsync(async () =>
            (await Gate.LookupValidationAsync(host, row, variant)).StatusCode == HttpStatusCode.OK, within, "the gate opens");

        var answer = await Gate.LookupValidationAsync(host, row, variant);
        Assert.Equal("APPROVED", (await Envelope.ReadAsync(answer)).GetProperty("data").GetProperty("approvalStatus").GetString());
        var raw = await Kit.RawRowAsync(host.Database, row.Id);
        Assert.Equal(3, raw["ApprovalStatus"].AsInt32);
        Assert.Equal(1, await host.Database.GetCollection<BsonDocument>(Gate.Receipts).CountDocumentsAsync(
            Builders<BsonDocument>.Filter.Eq("LegalEntityId", new BsonBinaryData(row.Id, GuidRepresentation.Standard))));
        Assert.Equal(1, await host.Database.GetCollection<BsonDocument>(Gate.Markers).CountDocumentsAsync(
            Builders<BsonDocument>.Filter.Eq("_id", $"mdm-0220-dl1-legacy-approval-backfill:{row.TenantId:D}")));
    }

    // (e) The first attempt still running at StartWait: the gate's own Distinct is blocked 15 s on the derived host's own
    // mongod (failCommand) → the host opens after about StartWait, with the gate's Warning; 503 while blocked; then 200.
    [Fact]
    public async Task Attempt_still_running_at_StartWait_answers_503_then_approved()
    {
        var row = Kit.NewRow(Guid.NewGuid(), 4, null);
        var derived = new GateHost([row], blockFirstDistinct: true);
        try
        {
            await Gate.StartAsync(derived);
            var opened = DateTime.UtcNow - derived.FailPointSetUtc!.Value;

            Assert.True(opened >= TimeSpan.FromSeconds(9.5) && opened <= TimeSpan.FromSeconds(14),
                $"the host opened {opened.TotalSeconds:0.0} s after the block began");
            Assert.Contains(derived.Logs.Entries, e => e.Level == LogLevel.Warning
                && e.Category.EndsWith(Gate.GateCategorySuffix, StringComparison.Ordinal) && e.Message.Contains("still running"));
            await Gate.AssertPendingAsync(await Gate.LookupValidationAsync(derived, row)); // the command is still blocked

            await Gate.WaitUntilAsync(async () =>
                (await Gate.LookupValidationAsync(derived, row)).StatusCode == HttpStatusCode.OK, TimeSpan.FromSeconds(30),
                "the attempt ends and opens the gate");
            var answer = await Gate.LookupValidationAsync(derived, row);
            Assert.Equal("APPROVED", (await Envelope.ReadAsync(answer)).GetProperty("data").GetProperty("approvalStatus").GetString());
            Assert.Empty(Gate.GateErrors(derived.Logs)); // no failed attempt
        }
        finally
        {
            try { if (derived.Pinged) derived.FailPointOff(); } catch (InvalidOperationException) { /* host not started */ }
            await derived.DisposeAsync();
        }
    }

    // Control (instruction v1.6): the same derived host class, no seed, no validator — the first attempt succeeds, the
    // host opens and its own mongod answers; it never calls a Legal Entity endpoint.
    [Fact]
    public async Task Derived_host_mongod_answers_ping()
    {
        var derived = new GateHost();
        try
        {
            await Gate.StartAsync(derived);

            var ping = await derived.Factory.Services.GetRequiredService<IMongoClient>().GetDatabase("admin")
                .RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
            Assert.Equal(1, ping["ok"].ToInt32());
            Assert.Equal(HttpStatusCode.OK, (await derived.Client(null).GetAsync("/health")).StatusCode);
        }
        finally
        {
            await derived.DisposeAsync();
        }
    }

    private Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Diten.MdmService.Api.Controllers.GskusController> AwayVariant(
        LoopbackForwarder forwarder, Microsoft.Extensions.Logging.ILoggerProvider? recorder = null)
    {
        var away = forwarder.Client();
        return host.Variant(services =>
        {
            services.RemoveAll<IMongoClient>();
            services.AddSingleton(away);
            services.RemoveAll<IMongoDatabase>();
            services.AddScoped(_ => away.GetDatabase(MdmHttpHost.DatabaseName));
            if (recorder is not null) services.AddSingleton(recorder);
        });
    }

    private static async Task<HttpResponseMessage> SendGatedAsync(GateHost derived, Kit.Row row, string gatedRow)
    {
        var token = derived.Token(row.TenantId, User, Kit.Read, Kit.Create, Kit.Update, "mdm.legal-entities.delete");
        var client = derived.Client(token);
        var path = $"/api/legal-entities/{row.Id}";
        return gatedRow switch
        {
            "G01" => await client.GetAsync("/api/legal-entities"),
            "G02" => await client.GetAsync("/api/legal-entities/lookup"),
            "G03" => await client.GetAsync(path),
            "G04" => await client.GetAsync($"{path}/lookup-validation"),
            "G05" => await client.PostAsync("/api/legal-entities", Body(Body("DL1-G05-NEW", null))),
            "G06" => await client.PutAsync(path, Body(Body(row.Code, 0))),
            "G07" => await client.PatchAsync($"{path}/activate", null),
            "G08" => await client.PatchAsync($"{path}/suspend", null),
            "G09" => await client.PatchAsync($"{path}/archive", null),
            "G10" => await client.DeleteAsync(path),
            _ => throw new ArgumentOutOfRangeException(nameof(gatedRow))
        };
    }

    private static JsonObject Body(string code, int? expectedVersion)
    {
        var body = new JsonObject
        {
            ["code"] = code,
            ["legalName"] = "Gated company",
            ["legalFormCode"] = "CORPORATION",
            ["organizationRoleCode"] = "LEGALENTITY",
            ["countryCode"] = "TR",
            ["baseCurrencyCode"] = "TRY",
            ["registeredAddressJson"] = """{"line1":"1 Market St","city":"Istanbul","country":"TR"}"""
        };
        if (expectedVersion is { } version) body["expectedVersion"] = version;
        return body;
    }

    private static StringContent Body(JsonObject body) => new(body.ToJsonString(), Encoding.UTF8, "application/json");
}
