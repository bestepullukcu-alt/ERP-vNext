using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
using Diten.SupplyChainService.Persistence.Features.SandopPlans;
using CapacityInfra = Diten.SupplyChainService.Infrastructure.Features.CapacityPlans;

namespace Diten.SupplyChainService.Tests.SandopPlans;

/// <summary>
/// MOD-0190 DL-4 — AC-SG11 (f) (GG-2 migration) and AC-SG12 (a)–(f) (S&amp;OP schema health) on the real Program.cs host
/// (<see cref="SandopIsolatedHttpHost"/>). Each scenario runs on its own database (DitenSupplyChain_Mod0190_Test_&lt;guid&gt;),
/// whose data the test writes with its OWN client (OpenIsolated / Open would install the schema), and drops it in finally.
/// </summary>
[Collection(SandopIsolatedHostCollection.Name)]
public sealed class SandopSchemaHealthTests
{
    private const string Plans = "/api/supply-chain/sandop-plans";
    private static readonly string[] Effects = ["sandop_plans", "sandop_snapshots", "sandop_sign_offs", "sandop_receipts", "sandop_audit", "sandop_outbox"];
    private static readonly string[] Permissions =
    [
        SandopPermissions.Read, SandopPermissions.Create, SandopPermissions.Capture, SandopPermissions.SignOff,
        CapacityInfra.CapacityPermissions.Read, CapacityInfra.CapacityPermissions.Create
    ];
    private static readonly string SchemaCategory = typeof(SandopSchema).FullName!;

    private static string NewDatabase() => "DitenSupplyChain_Mod0190_Test_" + Guid.NewGuid().ToString("N");
    private static IMongoClient Own => new MongoClient(SandopIsolatedHttpHost.Uri);

    private sealed record Scenario(string Database, string App, Guid Tenant, Guid LegalEntity)
    {
        public IMongoDatabase Db => Own.GetDatabase(Database);
        public SandopIsolatedHttpHost Host(bool withDemandSeed = true) => new SandopIsolatedHttpHost(Database, App, Tenant, LegalEntity, withDemandSeed).Start();
    }

    private static async Task Run(Func<Scenario, Task> body)
    {
        var scenario = new Scenario(NewDatabase(), "mod0190-dl4-host-" + Guid.NewGuid().ToString("N"), Guid.NewGuid(), Guid.NewGuid());
        try { await body(scenario); }
        finally { await Own.DropDatabaseAsync(scenario.Database); }
    }

    private static void IsolatedName(Scenario s, SandopIsolatedHttpHost host)
    {
        Assert.Equal(s.Database, host.ConfiguredDatabaseName);
        Assert.Equal(s.Database, host.Database.DatabaseNamespace.DatabaseName);
        Assert.NotEqual(SandopIsolatedHttpHost.SharedDatabase, host.Database.DatabaseNamespace.DatabaseName);
    }

    private static async Task<List<string>> Indexes(IMongoDatabase db, string collection) =>
        (await (await db.GetCollection<BsonDocument>(collection).Indexes.ListAsync()).ToListAsync()).Select(i => i["name"].AsString).ToList();

    private static BsonDocument PlanDoc(Scenario s, string horizonStart) => new()
    {
        { "_id", Guid.NewGuid().ToString() }, { "TenantId", s.Tenant.ToString() }, { "LegalEntityId", s.LegalEntity.ToString() },
        { "IsDeleted", false }, { "DeletedAt", BsonNull.Value }, { "Name", "legacy" }, { "HorizonStart", horizonStart }, { "HorizonEnd", "2027-12-31" },
        { "DemandPlanId", "dp-2027" }, { "DemandPlanVersion", "3" }, { "Status", "Draft" }, { "CurrentSnapshotId", BsonNull.Value }, { "Version", 1 }
    };

    /// <summary>The pre-DL-4 active-plan guard and two plans, written by the test's own client (no schema install).</summary>
    private static async Task<List<BsonDocument>> LegacyPlans(Scenario s)
    {
        var plans = s.Db.GetCollection<BsonDocument>("sandop_plans");
        var keys = Builders<BsonDocument>.IndexKeys.Combine(new[] { "TenantId", "LegalEntityId", "IsDeleted", "HorizonStart", "HorizonEnd", "DemandPlanId", "DemandPlanVersion" }.Select(f => Builders<BsonDocument>.IndexKeys.Ascending(f)));
        await plans.Indexes.CreateOneAsync(new CreateIndexModel<BsonDocument>(keys, new CreateIndexOptions { Name = SandopSchema.ActiveHorizonDemandV1, Unique = true, Collation = Collation.Simple }));
        await plans.InsertManyAsync([PlanDoc(s, "2027-01-01"), PlanDoc(s, "2028-01-01")]);
        return await plans.Find(FilterDefinition<BsonDocument>.Empty).SortBy(d => d["_id"]).ToListAsync();
    }

    private static async Task<long[]> Counts(Scenario s) =>
        await Task.WhenAll(Effects.Select(n => s.Db.GetCollection<BsonDocument>(n).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty)));

    private static JsonObject CreateBody() => new()
    {
        ["name"] = "FY2030", ["horizonStart"] = "2030-01-01", ["horizonEnd"] = "2030-12-31", ["demandPlanId"] = "dp-2027", ["demandPlanVersion"] = "3"
    };

    /// <summary>The six S&amp;OP operations, each answering 503 DEPENDENCY_UNAVAILABLE after the gate; no write.</summary>
    private static async Task SixAre503(Scenario s, SandopIsolatedHttpHost host)
    {
        var token = host.Token(Permissions);
        var plan = Guid.NewGuid();
        var before = await Counts(s);
        var calls = new (string Method, string Path, JsonObject? Body)[]
        {
            ("POST", Plans, CreateBody()), ("GET", $"{Plans}/{plan}", null),
            ("POST", $"{Plans}/{plan}/snapshots", new JsonObject()), ("GET", $"{Plans}/{plan}/snapshots", null),
            ("POST", $"{Plans}/{plan}/sign-offs", new JsonObject()), ("GET", $"{Plans}/{plan}/sign-offs", null)
        };
        foreach (var (method, path, body) in calls)
        {
            var reply = await host.Send(method, path, body, token);
            Assert.True(reply.Status == 503 && reply.Code == "DEPENDENCY_UNAVAILABLE", $"{method} {path}: {reply.Status} {reply.Body}");
        }
        // after the gate: without a permission the answer is still the gate's 403
        var gate = await host.Send("GET", $"{Plans}/{plan}", null, host.Token([CapacityInfra.CapacityPermissions.Read]));
        Assert.Equal((403, "FORBIDDEN"), (gate.Status, gate.Code));
        Assert.Equal(before, await Counts(s));
    }

    private static async Task SixAreOpen(SandopIsolatedHttpHost host)
    {
        var token = host.Token(Permissions);
        var created = await host.Send("POST", Plans, CreateBody(), token);
        Assert.True(created.Status == 201, $"{created.Status} {created.Body}");
        var plan = created.Json!["sandopPlanId"]!.GetValue<string>();
        foreach (var path in new[] { $"{Plans}/{plan}", $"{Plans}/{plan}/snapshots", $"{Plans}/{plan}/sign-offs" })
            Assert.Equal(200, (await host.Send("GET", path, null, token)).Status);
    }

    /// <summary>Another SupplyChain module in the same process answers normally: a Capacity plan is created.</summary>
    private static async Task CapacityAnswers(SandopIsolatedHttpHost host)
    {
        var body = new JsonObject
        {
            ["name"] = "Capacity next to a closed S&OP", ["horizonStart"] = "2027-01-01", ["horizonEnd"] = "2027-12-31",
            ["demandPlanId"] = "dp-2027", ["demandPlanVersion"] = "3", ["sourceCapturedAt"] = "2026-09-15T09:45:00Z",
            ["sourceChecksum"] = SandopIsolatedHttpHost.Checksum
        };
        var reply = await host.Send("POST", "/api/supply-chain/capacity-plans", body, host.Token(Permissions));
        Assert.True(reply.Status == 201, $"capacity: {reply.Status} {reply.Body}");
    }

    private static IReadOnlyList<(string Category, LogLevel Level, string Message)> SchemaLog(SandopIsolatedHttpHost host) => host.Logs.From(SchemaCategory);

    private static Task<BsonDocument> FailPoint(BsonDocument data, int times) =>
        Own.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument { { "configureFailPoint", "failCommand" }, { "mode", new BsonDocument("times", times) }, { "data", data } });
    private static Task<BsonDocument> FailPointOff() =>
        Own.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument { { "configureFailPoint", "failCommand" }, { "mode", "off" } });

    // ── AC-SG11 (f) ──────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public Task AC_SG11_f_the_startup_migrates_the_old_active_plan_guard_without_data_loss_and_a_second_start_changes_nothing() => Run(async s =>
    {
        var plans = await LegacyPlans(s);
        using (var host = s.Host())
        {
            IsolatedName(s, host);
            Assert.Equal(200, (await host.Send("GET", "/health/sandop-schema")).Status);
            var names = await Indexes(s.Db, "sandop_plans");
            Assert.Contains(SandopSchema.ActiveHorizonDemandV2, names);
            Assert.DoesNotContain(SandopSchema.ActiveHorizonDemandV1, names);
            Assert.Equal(plans.Select(p => p.ToJson()), (await s.Db.GetCollection<BsonDocument>("sandop_plans").Find(FilterDefinition<BsonDocument>.Empty).SortBy(d => d["_id"]).ToListAsync()).Select(p => p.ToJson()));
            // the migrated guard still holds the key of a legacy Draft plan
            var token = host.Token(Permissions);
            var dup = await host.Send("POST", Plans, new JsonObject { ["name"] = "dup", ["horizonStart"] = "2027-01-01", ["horizonEnd"] = "2027-12-31", ["demandPlanId"] = "dp-2027", ["demandPlanVersion"] = "3" }, token);
            Assert.Equal((409, "SANDOP_PLAN_ALREADY_EXISTS"), (dup.Status, dup.Code));
        }
        var indexesAfterFirst = (await (await s.Db.GetCollection<BsonDocument>("sandop_plans").Indexes.ListAsync()).ToListAsync()).Select(i => i.ToJson()).OrderBy(x => x).ToList();
        using (var again = s.Host())
        {
            Assert.Equal(200, (await again.Send("GET", "/health/sandop-schema")).Status);
            Assert.Empty(SchemaLog(again).Where(e => e.Level >= LogLevel.Warning));
        }
        Assert.Equal(indexesAfterFirst, (await (await s.Db.GetCollection<BsonDocument>("sandop_plans").Indexes.ListAsync()).ToListAsync()).Select(i => i.ToJson()).OrderBy(x => x).ToList());
        Assert.Equal(2, await s.Db.GetCollection<BsonDocument>("sandop_plans").CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
    });

    // ── AC-SG12 (a) + (f1), (f2): permanent class, the rest of SupplyChain serves, restart after the fix opens ─────────

    [Fact]
    public Task AC_SG12_a_one_person_in_two_roles_closes_only_the_six_S_and_OP_operations_and_a_restart_after_the_fix_opens_them() => Run(async s =>
    {
        var snapshot = Guid.NewGuid().ToString();
        var person = Guid.NewGuid().ToString();
        BsonDocument SignOff(string role) => new()
        {
            { "_id", Guid.NewGuid().ToString() }, { "TenantId", s.Tenant.ToString() }, { "LegalEntityId", s.LegalEntity.ToString() }, { "IsDeleted", false },
            { "PlanId", Guid.NewGuid().ToString() }, { "SnapshotId", snapshot }, { "Role", role }, { "Decision", "Approved" }, { "DecidedBy", person }
        };
        var second = SignOff("Executive");
        await s.Db.GetCollection<BsonDocument>("sandop_sign_offs").InsertManyAsync([SignOff("Finance"), second]);

        using (var host = s.Host())
        {
            IsolatedName(s, host);
            await SixAre503(s, host);
            await CapacityAnswers(host);
            var log = SchemaLog(host);
            var error = Assert.Single(log, e => e.Level == LogLevel.Error);
            Assert.Contains(SandopSchema.ActorSnapshot, error.Message);
            Assert.DoesNotContain(log, e => e.Level == LogLevel.Warning);
            // (f1): S&OP closed → its own health 503; /health/central-audit keeps its unsabotaged code, 200
            Assert.Equal(503, (await host.Send("GET", "/health/sandop-schema")).Status);
            Assert.Equal(200, (await host.Send("GET", "/health/central-audit")).Status);
        }
        // the static helper keeps its test-caller behaviour on the same data: it throws
        await Assert.ThrowsAnyAsync<MongoException>(() => SandopSchema.EnsureAsync(s.Db));

        await s.Db.GetCollection<BsonDocument>("sandop_sign_offs").DeleteOneAsync(new BsonDocument("_id", second["_id"]));
        using (var fixedHost = s.Host())
        {
            // (f2): installed → 200; the six operations answer again
            Assert.Equal(200, (await fixedHost.Send("GET", "/health/sandop-schema")).Status);
            Assert.Equal(200, (await fixedHost.Send("GET", "/health/central-audit")).Status);
            await SixAreOpen(fixedHost);
        }
    });

    // ── AC-SG12 (b): step 1 fails permanently → step 2 never runs ────────────────────────────────────────────────────

    [Fact]
    public Task AC_SG12_b_a_failed_first_migration_step_keeps_the_old_guard_and_closes_S_and_OP() => Run(async s =>
    {
        var plans = await LegacyPlans(s);
        // a v2-named index with other keys → createIndexes answers 85 / 86
        await s.Db.GetCollection<BsonDocument>("sandop_plans").Indexes.CreateOneAsync(new CreateIndexModel<BsonDocument>(
            Builders<BsonDocument>.IndexKeys.Ascending("Name"), new CreateIndexOptions { Name = SandopSchema.ActiveHorizonDemandV2 }));
        using var host = s.Host();
        IsolatedName(s, host);
        await SixAre503(s, host);
        Assert.Contains(SandopSchema.ActiveHorizonDemandV1, await Indexes(s.Db, "sandop_plans"));
        Assert.Equal(plans.Select(p => p.ToJson()), (await s.Db.GetCollection<BsonDocument>("sandop_plans").Find(FilterDefinition<BsonDocument>.Empty).SortBy(d => d["_id"]).ToListAsync()).Select(p => p.ToJson()));
        var log = SchemaLog(host);
        var error = Assert.Single(log, e => e.Level == LogLevel.Error);
        Assert.Contains(SandopSchema.ActiveHorizonDemandV2, error.Message);
        Assert.True(error.Message.Contains("code 85") || error.Message.Contains("code 86"), error.Message);
        Assert.DoesNotContain(log, e => e.Level == LogLevel.Warning);
    });

    // ── AC-SG12 (c): step 2 fails transiently → 5 attempts ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public Task AC_SG12_c_a_transient_failure_of_the_second_step_is_retried_up_to_five_attempts(int times, bool opens) => Run(async s =>
    {
        await LegacyPlans(s);
        var data = new BsonDocument { { "failCommands", new BsonArray { "dropIndexes" } }, { "closeConnection", true }, { "appName", s.App } };
        var configured = await FailPoint(data, times);
        BsonDocument disabled;
        SandopIsolatedHttpHost host;
        try { host = s.Host(); }
        finally { disabled = await FailPointOff(); }
        using (host)
        {
            IsolatedName(s, host);
            Assert.Equal(times, disabled["count"].ToInt32() - configured["count"].ToInt32());
            var names = await Indexes(s.Db, "sandop_plans");
            Assert.Contains(SandopSchema.ActiveHorizonDemandV2, names);
            var log = SchemaLog(host);
            if (opens)
            {
                Assert.DoesNotContain(SandopSchema.ActiveHorizonDemandV1, names);
                Assert.Equal(200, (await host.Send("GET", "/health/sandop-schema")).Status);
                Assert.Equal(4, log.Count(e => e.Level == LogLevel.Warning));
                Assert.DoesNotContain(log, e => e.Level == LogLevel.Error);
                await SixAreOpen(host);
            }
            else
            {
                Assert.Contains(SandopSchema.ActiveHorizonDemandV1, names);
                Assert.Equal(503, (await host.Send("GET", "/health/sandop-schema")).Status);
                Assert.Equal(4, log.Count(e => e.Level == LogLevel.Warning));
                Assert.Single(log, e => e.Level == LogLevel.Error);
                await SixAre503(s, host);
            }
        }
    });

    // ── AC-SG12 (d): the permanent class is not retried ──────────────────────────────────────────────────────────────

    [Fact]
    public Task AC_SG12_d_a_permanent_index_error_is_tried_once() => Run(async s =>
    {
        var data = new BsonDocument { { "failCommands", new BsonArray { "createIndexes" } }, { "namespace", s.Database + ".sandop_plans" }, { "errorCode", 85 } };
        var configured = await FailPoint(data, 5);
        BsonDocument disabled;
        SandopIsolatedHttpHost host;
        try { host = s.Host(); }
        finally { disabled = await FailPointOff(); }
        using (host)
        {
            IsolatedName(s, host);
            Assert.Equal(1, disabled["count"].ToInt32() - configured["count"].ToInt32());
            Assert.Equal(503, (await host.Send("GET", "/health/sandop-schema")).Status);
            Assert.Single(SchemaLog(host), e => e.Level == LogLevel.Error);
            Assert.DoesNotContain(SchemaLog(host), e => e.Level == LogLevel.Warning);
            await SixAre503(s, host);
        }
    });

    // ── AC-SG12 (f3): no S&OP composition, no S&OP health endpoint ───────────────────────────────────────────────────

    [Fact]
    public Task AC_SG12_f3_a_host_without_the_demand_seed_has_no_S_and_OP_health_endpoint() => Run(async s =>
    {
        using var host = s.Host(withDemandSeed: false);
        IsolatedName(s, host);
        Assert.Equal(404, (await host.Send("GET", "/health/sandop-schema")).Status);
        Assert.Equal(200, (await host.Send("GET", "/health/central-audit")).Status);
    });
}
