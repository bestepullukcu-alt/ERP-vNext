using System.Text.Json;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Tests.Persistence;
using Diten.AuthService.Application.Tests.Roles;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Infrastructure.Authorization;
using Diten.AuthService.Infrastructure.Eventing;
using Diten.AuthService.Persistence.Configurations;
using Diten.AuthService.Persistence.Repositories;
using Diten.AuthService.Persistence.Seed;
using Diten.Platform.Application.Contracts.Eventing;
using Diten.Platform.Contracts.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using Action = Diten.AuthService.Domain.Authorization.BaselineGrantRetraction.Action;
using Mode = Diten.AuthService.Domain.Authorization.BaselineGrantRetraction.Mode;
using Point = Diten.AuthService.Persistence.Seed.Q358ShipmentGrantRetractionRunner.Point;

namespace Diten.AuthService.Application.Tests.Authorization;

/// <summary>
/// MOD-0018-FU31 DL-2 — the q10a definition and the generalised decision (design record 02, D-1, D-2): pure tests.
/// </summary>
public sealed class Q10aViewerOutboundReadRetractionPlanTests
{
    private static readonly BaselineGrantRetraction.Definition Q10a = Q10aViewerOutboundReadRetraction.Definition;
    private const string Depot = Q10aViewerOutboundReadRetraction.ModuleCode;
    private const string Outbound = Q10aViewerOutboundReadRetraction.OutboundReadKey;

    private static BaselineGrantRetraction.Grant G(string key, GrantSource source, string? module = null, Guid? role = null)
        => new(Guid.NewGuid(), Guid.NewGuid(), role ?? Guid.NewGuid(), Guid.NewGuid(), key, source, module, DateTime.UtcNow);

    // D-2: the definition, tied to the depot profile's own constants (no second spelling of the module or the key).
    [Fact]
    public void D2_q10a_is_the_viewer_outbound_read_always_revoked_with_lifetime_ids()
    {
        Assert.Equal("q10a", Q10a.Name);
        Assert.Equal("Q10aViewerRetraction:Mode", Q10a.ConfigurationKey);
        Assert.Equal("q10a-viewer-outbound-read-retraction", Q10a.AuditSource);
        Assert.Equal("docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md", Q10a.DecisionRef);
        Assert.Equal("Viewer", Q10a.TargetRoleName);
        Assert.Equal(BaselineGrantRetraction.Policy.AlwaysRevoke, Q10a.RetractionPolicy);
        Assert.Equal(BaselineGrantRetraction.AuditScheme.RowLifetime, Q10a.Audit);
        Assert.Equal(PutawayPickingPackingEntitlementGrantProfile.ModuleCode, Q10a.CandidateModuleCode);
        Assert.Equal([PutawayPickingPackingEntitlementGrantProfile.PersonalDataReadKey], Q10a.AllKeys);
        Assert.Equal(PutawayPickingPackingEntitlementGrantProfile.ModuleCode, Q10a.ModuleOf(Outbound));
        Assert.Equal(Mode.Off, BaselineGrantRetraction.ParseMode(null));
    }

    // AC-19: Q358 and G7 keep the defaults; the host runs exactly three definitions.
    [Fact]
    public void AC19_q358_and_g7_stay_admin_entitlement_aware_system_only_and_the_host_runs_three_definitions()
    {
        foreach (var definition in new[] { Q358ShipmentGrantRetraction.Definition, G7SandopCapacityGrantRetraction.Definition })
        {
            Assert.Equal(BaselineGrantRetraction.AdminRoleName, definition.TargetRoleName);
            Assert.Equal(BaselineGrantRetraction.Policy.EntitlementAware, definition.RetractionPolicy);
            Assert.Null(definition.CandidateModuleCode);
            Assert.Equal(BaselineGrantRetraction.AuditScheme.PerDecision, definition.Audit);
        }

        Assert.Equal(["q358", "g7", "q10a"], Q358ShipmentGrantRetractionHostedService.Definitions.Select(d => d.Name));
    }

    // AC-20 (unit): three sources on the same role and key → only the putaway-picking-packing one is planned; IsCandidate
    // gives the same answer (the runner's tenant skip calls it).
    // Sabotage: the source-module condition removed from IsCandidate → the other-module grant is planned → red.
    [Fact]
    public void AC20_the_plan_and_IsCandidate_take_only_the_putaway_sourced_module_grant()
    {
        var role = Guid.NewGuid();
        var depot = G(Outbound, GrantSource.Module, Depot, role);
        var other = G(Outbound, GrantSource.Module, "other-module", role);
        var manual = G(Outbound, GrantSource.Manual, null, role);

        var plan = BaselineGrantRetraction.Plan(Q10a, [depot, other, manual], null);

        Assert.Equal([depot], plan.Select(p => p.Grant));
        Assert.Equal((Action.SoftDelete, Depot), (plan[0].Action, plan[0].ModuleCode));
        Assert.True(BaselineGrantRetraction.IsCandidate(Q10a, depot));
        Assert.False(BaselineGrantRetraction.IsCandidate(Q10a, other));
        Assert.False(BaselineGrantRetraction.IsCandidate(Q10a, manual));
    }

    // D-1: the module code is compared case-insensitively in ASCII letters only; a non-ASCII value must match ordinally.
    [Fact]
    public void D1_IsCandidate_ignores_ascii_case_only_and_takes_system_but_never_another_key()
    {
        Assert.True(BaselineGrantRetraction.IsCandidate(Q10a, G(Outbound, GrantSource.Module, "PUTAWAY-Picking-PACKING")));
        Assert.False(BaselineGrantRetraction.IsCandidate(Q10a, G(Outbound, GrantSource.Module, "putaway-pıcking-packing"))); // dotless ı
        Assert.False(BaselineGrantRetraction.IsCandidate(Q10a, G(Outbound, GrantSource.Module, null)));
        Assert.True(BaselineGrantRetraction.IsCandidate(Q10a, G(Outbound, GrantSource.System)));
        Assert.False(BaselineGrantRetraction.IsCandidate(Q10a, G("warehouse.outbound-shipments.create", GrantSource.System)));
        // Q358 / G7: System only — a Module grant is never a candidate, whatever its module.
        Assert.False(BaselineGrantRetraction.IsCandidate(Q358ShipmentGrantRetraction.Definition,
            G("supplychain.shipments.read", GrantSource.Module, Q358ShipmentGrantRetraction.ModuleCode)));
        Assert.True(BaselineGrantRetraction.IsCandidate(Q358ShipmentGrantRetraction.Definition, G("supplychain.shipments.read", GrantSource.System)));
    }

    // AlwaysRevoke: the entitlement does not decide — unknown, entitled or not, every candidate is a soft delete.
    [Fact]
    public void AlwaysRevoke_soft_deletes_every_candidate_whatever_the_entitlement_says()
    {
        var grant = G(Outbound, GrantSource.System);
        foreach (var entitled in new IReadOnlyCollection<string>?[] { null, [], [Depot] })
        {
            var plan = BaselineGrantRetraction.Plan(Q10a, [grant], entitled);
            Assert.Equal(Action.SoftDelete, Assert.Single(plan).Action);
        }
    }

    // D-7: the candidate seam replaces IsCandidate in the plan only.
    [Fact]
    public void D7_the_candidate_seam_replaces_IsCandidate_in_the_plan()
    {
        var manual = G(Outbound, GrantSource.Manual);
        Assert.Empty(BaselineGrantRetraction.Plan(Q10a, [manual], null));
        Assert.Equal([manual], BaselineGrantRetraction.Plan(Q10a, [manual], null, (_, _) => true).Select(p => p.Grant));
    }
}

/// <summary>
/// MOD-0018-FU31 DL-2 — the production runner with the q10a definition on the OWNED disposable mongod (DITEN_TEST_MONGOD;
/// with DITEN_REQUIRE_OWNED_MONGO=1 a missing mongod is red, never a skip), fixed database <c>diten_auth_fu31_dl2_itest</c>,
/// loopback only, application port 27017 refused. Real repositories and indexes, the production audit recorders over the real
/// authAuditLogs collection; only the Platform edge is a recording fake (it counts forwards). AC-18, AC-20, AC-26 (iv) and the
/// cases of design record 02's test table.
/// </summary>
[Collection(AuthReconciliationMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class Q10aViewerOutboundReadRetractionRunnerTests(DisposableAuthMongoReplicaSet ownedMongo)
{
    private const string DatabaseName = "diten_auth_fu31_dl2_itest";
    private static readonly BaselineGrantRetraction.Definition Q10a = Q10aViewerOutboundReadRetraction.Definition;
    private const string Depot = Q10aViewerOutboundReadRetraction.ModuleCode;
    private const string Outbound = Q10aViewerOutboundReadRetraction.OutboundReadKey;
    private const string OtherKey = "goldenslim.records.read";
    private const string Dl1Source = PutawayPickingPackingAuditIds.Source;
    private const string NotApplied = Q358ShipmentGrantRetractionRunner.NotAppliedEventName;
    private const string Revoked = BaselineGrantRetraction.RevokedEventName;

    private sealed record Tenant(Guid Id, Guid Admin, Guid Viewer);

    private sealed class World(IMongoDatabase database, IReadOnlyList<Permission> catalog)
    {
        public IMongoDatabase Db { get; } = database;
        public IReadOnlyList<Permission> Catalog { get; } = catalog;
        public RecordingPlatformAuditForwarder Forwarder { get; } = new();
        public IRoleAuditRecorder Recorder => AuthSyncTestAudit.Recorder(Db, Forwarder);
        public int EntitlementReads { get; private set; }
        public IMongoCollection<RolePermission> Grants => Db.GetCollection<RolePermission>("rolePermissions");
        public IMongoCollection<Role> Roles => Db.GetCollection<Role>("roles");
        public IMongoCollection<AuthAuditLog> Audit => Db.GetCollection<AuthAuditLog>("authAuditLogs");
        public RoleAssignmentVersionRepository Versions => new(Db);

        public Guid IdOf(string key) => Catalog.Single(p => p.Key == key).Id;

        public Task<IReadOnlyCollection<string>?> ReadEntitlement(Guid tenant, CancellationToken ct)
        {
            EntitlementReads++;
            return Task.FromResult<IReadOnlyCollection<string>?>([Depot]);
        }

        public async Task<Tenant> TenantAsync()
        {
            var id = Guid.NewGuid();
            var admin = new Role("Admin", "Admin", "q10a fixture", id); admin.MarkAsSystem();
            var viewer = new Role("Viewer", "Viewer", "q10a fixture", id); viewer.MarkAsSystem();
            await Roles.InsertManyAsync([admin, viewer]);
            return new Tenant(id, admin.Id, viewer.Id);
        }

        /// <summary>Inserts a grant and returns it AS STORED (the lifetime stamp Mongo keeps, to the millisecond).</summary>
        public async Task<RolePermission> SeedAsync(Guid tenant, Guid role, string key, GrantSource source, string? module = null, bool legacy = false)
        {
            var row = source switch
            {
                GrantSource.Module => RolePermission.ModuleGrant(role, IdOf(key), tenant, "seed", module ?? Depot),
                GrantSource.Manual => RolePermission.ManualGrant(role, IdOf(key), tenant, "seed"),
                _ => RolePermission.SystemGrant(role, IdOf(key), tenant, "seed")
            };
            await Grants.InsertOneAsync(row);
            if (legacy)
            {
                // A document from before GrantSource existed: the field is absent (typed reads give System).
                var byId = Builders<RolePermission>.Filter.Eq(g => g.Id, row.Id);
                await Grants.UpdateOneAsync(byId, Builders<RolePermission>.Update.Unset("GrantSource"));
                Assert.Equal(1, await Grants.CountDocumentsAsync(byId & Builders<RolePermission>.Filter.Exists(g => g.GrantSource, false)));
            }
            return await RowAsync(row.Id);
        }

        public async Task<RolePermission> RowAsync(Guid id) => await Grants.Find(g => g.Id == id).SingleAsync();
        public async Task<RolePermission?> MaybeRowAsync(Guid id) => await Grants.Find(g => g.Id == id).FirstOrDefaultAsync();
        public async Task<List<AuthAuditLog>> AuditAsync(Guid tenant, string? eventName = null)
            => await Audit.Find(r => r.TenantId == tenant && (eventName == null || r.EventName == eventName)).ToListAsync();
        public async Task<bool> ExistsAsync(Guid auditId) => await Audit.CountDocumentsAsync(r => r.Id == auditId) == 1;
        public async Task<AuthAuditLog> AuditRowAsync(Guid auditId) => await Audit.Find(r => r.Id == auditId).SingleAsync();
        public List<PlatformAuditEvent> Forwarded(Guid tenant, string? eventName = null)
            => Forwarder.Events.Where(e => e.TenantId == tenant && (eventName == null || e.RequestType == eventName)).ToList();

        public Task<Q358ShipmentGrantRetractionRunner.Result> RunAsync(
            Mode mode,
            IRoleAuditRecorder? recorder = null,
            Func<Point, BaselineGrantRetraction.Planned, Task>? point = null,
            Func<BaselineGrantRetraction.Planned, Task>? hook = null,
            Func<BaselineGrantRetraction.Definition, BaselineGrantRetraction.Grant, bool>? candidates = null,
            IMongoDatabase? database = null)
            => Q358ShipmentGrantRetractionRunner.RunAsync(database ?? Db, Q10a, mode, ReadEntitlement, NullLogger.Instance, CancellationToken.None,
                hook, recorder, point, candidates);

        public Task<Q358ShipmentGrantRetractionRunner.Result> ApplyAsync(
            Func<Point, BaselineGrantRetraction.Planned, Task>? point = null,
            Func<BaselineGrantRetraction.Definition, BaselineGrantRetraction.Grant, bool>? candidates = null)
            => RunAsync(Mode.Apply, Recorder, point, candidates: candidates);
    }

    private async Task<World> OpenAsync(IEnumerable<Permission>? catalog = null)
    {
        var url = new MongoUrl(ownedMongo.ConnectionString);
        if (url.Servers.Count() != 1 || url.Server.Host != "127.0.0.1" || url.Server.Port != ownedMongo.Port || url.Username is not null || url.Password is not null)
            throw new InvalidOperationException("FU31 DL-2 requires an isolated loopback test Mongo port, never application Mongo.");
        var settings = MongoClientSettings.FromUrl(url);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var client = new MongoClient(settings);
        // The runner reads EVERY tenant of the database: each test starts from an empty one of its own fixed name.
        await client.DropDatabaseAsync(DatabaseName);
        var database = client.GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsurePermissionOnboardingIndexesAsync(database);
        var list = (catalog ?? WarehouseWorld.Catalog20().Concat(WarehouseWorld.Generic("goldenslim", "records"))).ToList();
        var permissions = new PermissionRepository(database);
        foreach (var permission in list) await permissions.CreateAsync(permission, CancellationToken.None);
        return new World(database, list);
    }

    private static JsonElement Meta(AuthAuditLog row) => JsonDocument.Parse(row.Metadata).RootElement.Clone();

    private static Guid RevokedId(RolePermission row, int generation) => PutawayPickingPackingAuditIds.Revoked(row.Id, row.AssignedAt, generation);

    private static string Content(RolePermission g)
        => $"{g.Id}|{g.RoleId}|{g.PermissionId}|{g.TenantId}|{g.IsDeleted}|{g.DeletedAt:O}|{g.UpdatedAt:O}|{g.UpdatedBy}|{g.GrantSource}|{g.SourceModuleCode}|{g.AssignedAt:O}";

    private static async Task<string[]> TenantContentAsync(World w, Guid tenant)
    {
        var roles = (await w.Roles.Find(r => r.TenantId == tenant).ToListAsync())
            .Select(r => $"role|{r.Id}|{r.Name}|{r.IsSystem}|{r.IsDeleted}|{r.DeletedAt:O}|{r.UpdatedAt:O}|{r.UpdatedBy}");
        var grants = (await w.Grants.Find(g => g.TenantId == tenant).ToListAsync()).Select(Content);
        return roles.Concat(grants).Order(StringComparer.Ordinal).ToArray();
    }

    private sealed class Stop() : InvalidOperationException("stopped by the test hook");

    // ── AC-18 ─────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage (pack AC-18): the definition's role name left Admin (as if not generalised) → the Viewer rows stay, the
    // Admin row is deleted → red.
    [OwnedMongoFact]
    public async Task AC18_off_reads_nothing_dryrun_writes_nothing_apply_retracts_the_viewer_rows_audit_first_and_a_replay_is_a_no_op()
    {
        var w = await OpenAsync();
        var a = await w.TenantAsync();
        var b = await w.TenantAsync();
        var viewerA = await w.SeedAsync(a.Id, a.Viewer, Outbound, GrantSource.System);
        var viewerB = await w.SeedAsync(b.Id, b.Viewer, Outbound, GrantSource.System, legacy: true);
        var manualA = await w.SeedAsync(a.Id, a.Viewer, OtherKey, GrantSource.Manual);
        var adminA = await w.SeedAsync(a.Id, a.Admin, Outbound, GrantSource.System);
        var adminB = await w.SeedAsync(b.Id, b.Admin, Outbound, GrantSource.System);
        var untouched = new[] { manualA, adminA, adminB };

        // (i) Off: not one command reaches the database, the entitlement is not read.
        var probe = new MongoCommandProbe();
        var probed = ownedMongo.NewClient(probe).GetDatabase(DatabaseName);
        var off = await w.RunAsync(Mode.Off, database: probed);
        Assert.Empty(probe.Commands);
        Assert.Empty(off.Planned);
        Assert.Equal(0, off.RolesScanned);

        // (ii) DryRun (no recorder needed): the plan names both rows as SoftDelete; nothing is written.
        var before = (await w.Grants.Find(FilterDefinition<RolePermission>.Empty).ToListAsync()).Select(Content).Order().ToArray();
        var dry = await w.RunAsync(Mode.DryRun);
        Assert.Equal(new[] { viewerA.Id, viewerB.Id }.Order(), dry.Planned.Select(p => p.Grant.GrantId).Order());
        Assert.All(dry.Planned, p => Assert.Equal(Action.SoftDelete, p.Action));
        Assert.Equal(0, await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty));
        Assert.Equal(before, (await w.Grants.Find(FilterDefinition<RolePermission>.Empty).ToListAsync()).Select(Content).Order().ToArray());
        Assert.Empty(w.Forwarder.Events);

        // (iii) Apply: each row's record exists BEFORE the row changes (checked at the hook), then the soft delete.
        var auditFirst = new List<string>();
        var apply = await w.RunAsync(Mode.Apply, w.Recorder, hook: async item =>
        {
            var row = await w.RowAsync(item.Grant.GrantId);
            auditFirst.Add($"{row.IsDeleted}|{await w.ExistsAsync(RevokedId(row, 0))}");
        });
        Assert.Equal(["False|True", "False|True"], auditFirst);
        Assert.Equal(2, apply.SoftDeleted);
        Assert.Empty(apply.FailedTenants);
        Assert.True(apply.Clean);
        foreach (var (seeded, tenant) in new[] { (viewerA, a), (viewerB, b) })
        {
            var row = await w.RowAsync(seeded.Id);
            Assert.True(row.IsDeleted);
            Assert.NotNull(row.DeletedAt);
            Assert.Equal("system", row.UpdatedBy);
            var record = Assert.Single(await w.AuditAsync(tenant.Id, Revoked));
            Assert.Equal(RevokedId(seeded, 0), record.Id);
            var meta = Meta(record);
            Assert.Equal("Viewer", meta.GetProperty("roleName").GetString());
            Assert.Equal(tenant.Viewer, meta.GetProperty("roleId").GetGuid());
            Assert.Equal(seeded.Id, meta.GetProperty("grantId").GetGuid());
            Assert.Equal(seeded.PermissionId, meta.GetProperty("permissionId").GetGuid());
            Assert.Equal(Q10a.DecisionRef, meta.GetProperty("decision").GetString());
            Assert.Equal(Q10a.AuditSource, meta.GetProperty("source").GetString());
            Assert.Equal("System", meta.GetProperty("before").GetProperty("grantSource").GetString()); // the legacy document too
            Assert.True(meta.GetProperty("after").GetProperty("isDeleted").GetBoolean());
            Assert.Equal(0, meta.GetProperty("generation").GetInt32());
            Assert.False(meta.GetProperty("recordedLate").GetBoolean());
            Assert.Equal(PutawayPickingPackingAuditIds.LifetimeText(seeded.AssignedAt), meta.GetProperty("assignedAt").GetString());
            Assert.Equal(1, await w.Versions.GetAsync(tenant.Id, CancellationToken.None));
            Assert.Single(w.Forwarded(tenant.Id, Revoked));
        }
        foreach (var row in untouched) Assert.Equal(Content(row), Content(await w.RowAsync(row.Id)));
        Assert.Equal(0, w.EntitlementReads); // AlwaysRevoke: the entitlement is never read

        // (iv) A second Apply: nothing to change, nothing written, nothing forwarded.
        var audit = await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty);
        var again = await w.ApplyAsync();
        Assert.Equal(0, again.SoftDeleted + again.Withdrawn + again.Repaired);
        Assert.Equal(audit, await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty));
        Assert.Equal(2, w.Forwarder.Events.Count);
        Assert.Equal(1, await w.Versions.GetAsync(a.Id, CancellationToken.None));
        Assert.Equal(1, await w.Versions.GetAsync(b.Id, CancellationToken.None));
    }

    // Apply needs the recorder (no deletion without its forwarded record); DryRun and Off run without it.
    [OwnedMongoFact]
    public async Task Apply_without_the_recorder_refuses_to_run_dryrun_and_off_do_not_need_it()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);

        await Assert.ThrowsAsync<InvalidOperationException>(() => w.RunAsync(Mode.Apply));
        Assert.Single((await w.RunAsync(Mode.DryRun)).Planned);
        Assert.Empty((await w.RunAsync(Mode.Off)).Planned);
        Assert.False((await w.RowAsync(row.Id)).IsDeleted);
        Assert.Equal(0, await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty));
    }

    // ── AC-20 ─────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage (pack AC-20): the source-module condition removed from IsCandidate → T2 is planned; the filter refuses it, but
    // a role_permission_revoked + …_not_applied pair is written for T2 → red.
    [OwnedMongoFact]
    public async Task AC20_a_tenant_with_only_the_putaway_module_row_is_retracted_other_sources_get_no_audit_row()
    {
        var w = await OpenAsync();
        var t1 = await w.TenantAsync();
        var t2 = await w.TenantAsync();
        var t3 = await w.TenantAsync();
        var depot = await w.SeedAsync(t1.Id, t1.Viewer, Outbound, GrantSource.Module, Depot);
        var other = await w.SeedAsync(t2.Id, t2.Viewer, Outbound, GrantSource.Module, "other-module");
        var manual = await w.SeedAsync(t3.Id, t3.Viewer, Outbound, GrantSource.Manual);

        var result = await w.ApplyAsync();

        Assert.Equal([depot.Id], result.Planned.Select(p => p.Grant.GrantId));
        Assert.True((await w.RowAsync(depot.Id)).IsDeleted);
        var record = Assert.Single(await w.AuditAsync(t1.Id));
        Assert.Equal((Revoked, RevokedId(depot, 0)), (record.EventName, record.Id));
        var before = Meta(record).GetProperty("before");
        Assert.Equal("Module", before.GetProperty("grantSource").GetString());
        Assert.Equal(Depot, before.GetProperty("sourceModuleCode").GetString());
        Assert.Equal(Content(other), Content(await w.RowAsync(other.Id)));
        Assert.Equal(Content(manual), Content(await w.RowAsync(manual.Id)));
        Assert.Empty(await w.AuditAsync(t2.Id));
        Assert.Empty(await w.AuditAsync(t3.Id));
    }

    // ── AC-26 (iv) ────────────────────────────────────────────────────────────────────────────────────────────────────
    // K-1 condition 1 on real Mongo, the pack's AC-26 frame in order for tenant B (no depot entitlement): (i) the keyed sync,
    // (ii) the consumer's depot Grant event (the authoritative read does not list the depot → it revokes), (iii) the revoke,
    // (iv) the runner's Apply — B's role count measured before and after each step; tenant A (entitled, DL-1 sync) gets the
    // three depot roles. The runner creates no role: (iv)'s proof is the count around Apply.
    // Sabotage (pack AC-26 (a)): the consumer's `grantedModule is null` branch grants from the catalog (GrantModuleAsync) → roles
    // in B at (ii) → red. Sabotage (b): RevokeModuleAsync's depot branch with createMissing: true → roles in B at (ii)/(iii) → red.
    [OwnedMongoFact]
    public async Task AC26_iv_no_depot_role_appears_in_a_tenant_without_the_entitlement_through_sync_consumer_revoke_and_runner()
    {
        var w = await OpenAsync();
        string[] depotRoles = ["WarehouseSupervisor", "ShippingPlanner", "WarehouseOperator"];
        var context = new TenantContext();
        context.SetTenant(Guid.NewGuid());
        var roles = new RoleRepository(w.Db, context);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        foreach (var tenant in new[] { tenantA, tenantB })
        {
            await roles.UpsertSystemRoleAsync("Admin", "Admin", null, tenant, CancellationToken.None);
            await roles.UpsertSystemRoleAsync("Viewer", "Viewer", null, tenant, CancellationToken.None);
        }
        var sync = new EntitlementPermissionSyncService(new PermissionRepository(w.Db), roles, new RolePermissionRepository(w.Db, context),
            new PpmEntitlementPermissionPolicy(), w.Recorder, new AuthAuditService(w.Db), NullLogger<EntitlementPermissionSyncService>.Instance);
        var keys = PutawayPickingPackingEntitlementGrantProfileTests.Fixture20.ToArray();
        Task<long> RolesInB() => w.Roles.CountDocumentsAsync(r => r.TenantId == tenantB);
        var start = await RolesInB();

        // (i)
        await sync.SyncTenantModulesWithKeysAsync(tenantB, [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "t");
        Assert.Equal(start, await RolesInB());

        // (ii)
        var consumer = new EntitlementSyncConsumer(sync, new ConfirmedEntitlement(["goldenslim"], []), new ClaimingInbox(),
            NullLogger<EntitlementSyncConsumer>.Instance);
        await consumer.ConsumeAsync(GrantEvent(tenantB, "PUTAWAY-PICKING-PACKING"));
        Assert.Equal(start, await RolesInB());

        // (iii) — only the RevokeModuleAsync half runs on its own in B (the narrowing half needs the grant path; DL-1 note 9).
        await sync.RevokeModuleAsync(tenantB, Depot, "t");
        Assert.Equal(start, await RolesInB());

        // A: the entitled tenant, through the DL-1 sync.
        await sync.GrantModuleWithKeysAsync(tenantA, Depot, keys, "t");
        Assert.Equal(3, await w.Roles.CountDocumentsAsync(r => r.TenantId == tenantA && depotRoles.Contains(r.Name)));

        // (iv)
        var beforeApply = await RolesInB();
        var result = await w.ApplyAsync();
        Assert.Empty(result.FailedTenants);
        Assert.Equal(beforeApply, await RolesInB());
        Assert.Equal(start, await RolesInB());
        Assert.Equal(0, await w.Roles.CountDocumentsAsync(r => r.TenantId == tenantB && depotRoles.Contains(r.Name)));
        Assert.Equal(3, await w.Roles.CountDocumentsAsync(r => r.TenantId == tenantA && depotRoles.Contains(r.Name)));
    }

    // ── design record 02, E-5 ─────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: AssignedAt taken out of the runner's id (a constant in its one id helper) → the revived Manual row matches the
    // old lifetime's record and K-C withdraws it → red.
    [OwnedMongoFact]
    public async Task E5_a_row_revived_as_manual_keeps_the_old_lifetimes_record_and_is_neither_recorded_nor_touched()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var l1Row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);
        await w.ApplyAsync();
        Assert.True((await w.RowAsync(l1Row.Id)).IsDeleted);
        var l1Record = RevokedId(l1Row, 0);
        Assert.True(await w.ExistsAsync(l1Record));

        await Task.Delay(5); // at least 1 ms: a new lifetime stamp
        var context = new TenantContext();
        context.SetTenant(t.Id);
        await new RolePermissionRepository(w.Db, context).AssignAsync(RolePermission.ManualGrant(t.Viewer, w.IdOf(Outbound), t.Id, "admin"), CancellationToken.None);
        var revived = await w.RowAsync(l1Row.Id);
        Assert.Equal((GrantSource.Manual, false), (revived.GrantSource, revived.IsDeleted));
        Assert.NotEqual(l1Row.AssignedAt, revived.AssignedAt);
        var auditBefore = await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty);

        var again = await w.ApplyAsync();

        Assert.Empty(again.FailedTenants);
        Assert.True(await w.ExistsAsync(l1Record));
        Assert.False(await w.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(l1Record)));
        Assert.False(await w.ExistsAsync(RevokedId(revived, 0)));
        Assert.Equal(auditBefore, await w.Audit.CountDocumentsAsync(FilterDefinition<AuthAuditLog>.Empty));
        Assert.Equal(Content(revived), Content(await w.RowAsync(l1Row.Id)));
        Assert.Single(w.Forwarded(t.Id));
    }

    // ── D-4a ──────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: the generation rule "written → k+1" → the rerun writes revoked_1 → two records → red.
    [OwnedMongoFact]
    public async Task D4a_a_run_stopped_after_the_record_finishes_with_the_same_record_forwarded_once()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);

        var first = await w.ApplyAsync((point, _) => point == Point.AfterAudit ? throw new Stop() : Task.CompletedTask);

        Assert.Equal([t.Id], first.FailedTenants);
        Assert.False((await w.RowAsync(row.Id)).IsDeleted);
        Assert.True(await w.ExistsAsync(RevokedId(row, 0)));

        var second = await w.ApplyAsync();

        Assert.Empty(second.FailedTenants);
        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
        Assert.Equal([RevokedId(row, 0)], (await w.AuditAsync(t.Id, Revoked)).Select(r => r.Id));
        Assert.Single(w.Forwarded(t.Id, Revoked));
        Assert.Empty(await w.AuditAsync(t.Id, NotApplied));
    }

    // ── D-4b ──────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: a "missing granted" step added to the runner before the revoked record → granted records appear → red.
    [OwnedMongoFact]
    public async Task D4b_a_module_row_and_a_system_row_each_get_one_revoked_record_forwarded_once_and_no_granted_record()
    {
        var w = await OpenAsync();
        var t1 = await w.TenantAsync();
        var t2 = await w.TenantAsync();
        var module = await w.SeedAsync(t1.Id, t1.Viewer, Outbound, GrantSource.Module, Depot);
        var system = await w.SeedAsync(t2.Id, t2.Viewer, Outbound, GrantSource.System);

        await w.ApplyAsync();

        foreach (var (row, tenant) in new[] { (module, t1), (system, t2) })
        {
            Assert.Equal([RevokedId(row, 0)], (await w.AuditAsync(tenant.Id)).Select(r => r.Id));
            var forwarded = Assert.Single(w.Forwarded(tenant.Id));
            Assert.Equal(Revoked, forwarded.RequestType);
        }
        Assert.Equal(0, await w.Audit.CountDocumentsAsync(r => r.EventName == RoleAuditEvents.PermissionGranted));
        Assert.DoesNotContain(w.Forwarder.Events, e => e.RequestType == RoleAuditEvents.PermissionGranted);
    }

    // ── D-4d, the second guard ────────────────────────────────────────────────────────────────────────────────────────
    // The seam breaks the candidates (plan and tenant skip only): (i) a Manual row, (ii) a Module row of another module.
    // Sabotage: the filter's source condition bound to the values read (Eq(GrantSource, read), Eq(SourceModuleCode, read)) or
    // removed → the rows are deleted → red.
    [OwnedMongoFact]
    public async Task D4d_the_soft_delete_filter_refuses_a_manual_row_and_another_modules_row_that_a_broken_plan_takes()
    {
        var w = await OpenAsync();
        var t1 = await w.TenantAsync();
        var t2 = await w.TenantAsync();
        var manual = await w.SeedAsync(t1.Id, t1.Viewer, Outbound, GrantSource.Manual);
        var other = await w.SeedAsync(t2.Id, t2.Viewer, Outbound, GrantSource.Module, "other-module");

        var result = await w.ApplyAsync(candidates: (definition, grant) => definition.ModuleOf(grant.PermissionKey) is not null);

        Assert.Equal(new[] { manual.Id, other.Id }.Order(), result.Planned.Select(p => p.Grant.GrantId).Order());
        Assert.Equal(0, result.SoftDeleted);
        Assert.Equal(Content(manual), Content(await w.RowAsync(manual.Id)));
        Assert.Equal(Content(other), Content(await w.RowAsync(other.Id)));
    }

    // ── D-5a (K-C) and T-4 ────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage (D-5a): the K-C scan removed → no withdrawal → red. Sabotage (T-4): the withdrawal routed through the recorder
    // with the event added to RoleAuditEvents.Operations → a forward → red.
    [OwnedMongoFact]
    public async Task D5a_T4_kc_withdraws_the_dangling_record_of_a_live_row_locally_and_forwards_nothing()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);
        await w.ApplyAsync((point, _) => point == Point.AfterAudit ? throw new Stop() : Task.CompletedTask);
        var revoked = RevokedId(row, 0);
        Assert.True(await w.ExistsAsync(revoked));
        // Fixture, not a production path: the same lifetime, now Manual — no plan takes it; only K-C can see it.
        await w.Grants.UpdateOneAsync(g => g.Id == row.Id, Builders<RolePermission>.Update.Set(g => g.GrantSource, GrantSource.Manual));
        var forwardsBefore = w.Forwarder.Events.Count;

        var result = await w.ApplyAsync();

        Assert.Empty(result.FailedTenants);
        Assert.Equal(1, result.Withdrawn);
        var live = await w.RowAsync(row.Id);
        Assert.Equal((GrantSource.Manual, false), (live.GrantSource, live.IsDeleted));
        var withdrawal = await w.AuditRowAsync(PutawayPickingPackingAuditIds.NotApplied(revoked));
        Assert.Equal(NotApplied, withdrawal.EventName);
        var meta = Meta(withdrawal);
        Assert.Equal(revoked, meta.GetProperty("withdraws").GetGuid());
        Assert.True(meta.GetProperty("recordedLate").GetBoolean());
        Assert.Equal(0, meta.GetProperty("generation").GetInt32());
        Assert.Equal("Manual", meta.GetProperty("before").GetProperty("grantSource").GetString()); // the live row's real source
        // T-4: no forward for a withdrawal; the event is not in the Platform vocabulary.
        Assert.Equal(forwardsBefore, w.Forwarder.Events.Count);
        Assert.DoesNotContain(w.Forwarder.Events, e => e.RequestType == NotApplied);
        Assert.DoesNotContain(NotApplied, RoleAuditEvents.Operations.Keys);
    }

    // ── D-5b (K-D) ────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotages: (1) K-D bound to the runner's own source (q10a only) → the depot sync's withdrawal is not repaired → red;
    // (2) the completion run only in tenants with live rows → the tenant is not visited → red.
    [OwnedMongoFact]
    public async Task D5b_kd_repairs_a_withdrawn_record_whose_row_is_gone_in_a_tenant_without_live_rows()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, Depot);
        var revoked = RevokedId(row, 0);

        var first = await w.ApplyAsync(async (point, _) =>
        {
            if (point == Point.AfterAudit)
            {
                // Fixture: the depot sync (DL-1 body) withdraws revoked_0 meanwhile.
                await w.Audit.InsertOneAsync(new AuthAuditLog(NotApplied, Guid.Empty, t.Id, JsonSerializer.Serialize(new Dictionary<string, object?>
                {
                    ["roleId"] = t.Viewer,
                    ["roleName"] = "Viewer",
                    ["permissionId"] = row.PermissionId,
                    ["permissionKey"] = Outbound,
                    ["grantId"] = row.Id,
                    ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(row.AssignedAt),
                    ["sourceModuleCode"] = Depot,
                    ["generation"] = 0,
                    ["withdraws"] = revoked,
                    ["source"] = Dl1Source,
                    ["recordedLate"] = true,
                    ["actor"] = "system",
                    ["actorId"] = null
                })) { Id = PutawayPickingPackingAuditIds.NotApplied(revoked) });
            }
            else if (point == Point.AfterDelete)
            {
                throw new Stop(); // before the quick check
            }
        });

        Assert.Equal([t.Id], first.FailedTenants);
        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
        Assert.False(await w.ExistsAsync(RevokedId(row, 1)));
        Assert.Equal(0, await w.Grants.CountDocumentsAsync(g => g.TenantId == t.Id && !g.IsDeleted));

        var second = await w.ApplyAsync();

        Assert.Empty(second.FailedTenants);
        Assert.Equal(1, second.Repaired);
        var repair = await w.AuditRowAsync(RevokedId(row, 1));
        Assert.Equal(Revoked, repair.EventName);
        var meta = Meta(repair);
        Assert.True(meta.GetProperty("recordedLate").GetBoolean());
        Assert.Equal(1, meta.GetProperty("generation").GetInt32());
        Assert.Equal("Viewer", meta.GetProperty("roleName").GetString());
        Assert.Equal(row.Id, meta.GetProperty("grantId").GetGuid());
        Assert.Equal(row.PermissionId, meta.GetProperty("permissionId").GetGuid());
        Assert.Equal(t.Viewer, meta.GetProperty("roleId").GetGuid());
        Assert.Equal(PutawayPickingPackingAuditIds.LifetimeText(row.AssignedAt), meta.GetProperty("assignedAt").GetString());
        // The `before` source comes from the withdrawal (design record 02, D-5): the depot sync's body has none → empty.
        Assert.Empty(meta.GetProperty("before").EnumerateObject());
        var forwarded = w.Forwarded(t.Id, Revoked);
        Assert.Equal(2, forwarded.Count);
        Assert.Single(forwarded, e => Equals(e.Metadata["generation"], 1));
    }

    // ── D-5c ──────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: the q10a id turned back into Q358's AuditId → the runner writes a second valid revoked record → red.
    [OwnedMongoFact]
    public async Task D5c_the_record_the_depot_sync_wrote_for_the_same_lifetime_stays_the_only_one()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, Depot);
        var revoked = RevokedId(row, 0);

        var result = await w.ApplyAsync(async (point, _) =>
        {
            if (point != Point.AfterPlan) return;
            // Fixture: DL-1 records Revoked(L, 0) (its own body) and hard-deletes the row.
            await w.Audit.InsertOneAsync(new AuthAuditLog(Revoked, Guid.Empty, t.Id, JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["roleId"] = t.Viewer, ["roleName"] = "Viewer", ["permissionId"] = row.PermissionId, ["permissionKey"] = Outbound,
                ["grantId"] = row.Id, ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(row.AssignedAt),
                ["grantSource"] = "Module", ["sourceModuleCode"] = Depot, ["generation"] = 0, ["source"] = Dl1Source,
                ["recordedLate"] = false, ["actor"] = "system"
            })) { Id = revoked });
            await w.Grants.DeleteOneAsync(g => g.Id == row.Id);
        });

        Assert.Empty(result.FailedTenants);
        Assert.Equal(0, result.SoftDeleted);
        var record = Assert.Single(await w.AuditAsync(t.Id, Revoked));
        Assert.Equal(revoked, record.Id);
        Assert.Equal(Dl1Source, Meta(record).GetProperty("source").GetString());
        Assert.Empty(w.Forwarder.Events);
        Assert.Empty(await w.AuditAsync(t.Id, NotApplied));
    }

    // ── D-6 ───────────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: the runner's revoked record written with InsertOnceAsync (straight to the local log) instead of the recorder
    // → zero forwards → red.
    [OwnedMongoFact]
    public async Task D6_the_runner_forwards_its_revoked_record_once_when_the_depot_sync_loses_the_race()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, Depot);
        var revoked = RevokedId(row, 0);
        var dl1Forwarder = new RecordingPlatformAuditForwarder();
        var dl1Wrote = true;

        var result = await w.ApplyAsync(async (point, _) =>
        {
            if (point != Point.AfterAudit) return;
            // Fixture: DL-1 hard-deletes the row; its write of the same record finds it there (false) and forwards nothing.
            await w.Grants.DeleteOneAsync(g => g.Id == row.Id);
            dl1Wrote = await AuthSyncTestAudit.Recorder(w.Db, dl1Forwarder).RecordOnceAsync(revoked, Revoked, t.Id, t.Viewer,
                new Dictionary<string, object?> { ["source"] = Dl1Source, ["generation"] = 0 });
        });

        Assert.Empty(result.FailedTenants);
        Assert.False(dl1Wrote);
        Assert.Empty(dl1Forwarder.Events);
        var forwarded = Assert.Single(w.Forwarder.Events);
        Assert.Equal((Revoked, t.Id, "Role", (Guid?)t.Viewer, 9), (forwarded.RequestType, forwarded.TenantId, forwarded.EntityType, forwarded.EntityId, forwarded.Operation));
        Assert.Equal(row.Id, forwarded.Metadata["grantId"]);
        Assert.Equal(row.PermissionId, forwarded.Metadata["permissionId"]);
        Assert.Equal(0, forwarded.Metadata["generation"]);
        Assert.Equal(PutawayPickingPackingAuditIds.LifetimeText(row.AssignedAt), forwarded.Metadata["assignedAt"]);
        Assert.Equal(Q10a.AuditSource, forwarded.Metadata["source"]);
        Assert.Equal("Viewer", forwarded.Metadata["roleName"]);
        Assert.Empty(await w.AuditAsync(t.Id, NotApplied)); // the row went the other way: a true record, no withdrawal
    }

    // ── CT acceptance round 1 ─────────────────────────────────────────────────────────────────────────────────────────
    /// <summary>A withdrawal as the depot sync (DL-1) writes it: lifetime fields, its own source, no <c>before</c>.</summary>
    private static AuthAuditLog Dl1Withdrawal(Tenant t, RolePermission row, Guid revoked, int generation)
        => new(NotApplied, Guid.Empty, t.Id, JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["roleId"] = t.Viewer,
            ["roleName"] = "Viewer",
            ["permissionId"] = row.PermissionId,
            ["permissionKey"] = Outbound,
            ["grantId"] = row.Id,
            ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(row.AssignedAt),
            ["sourceModuleCode"] = row.SourceModuleCode,
            ["generation"] = generation,
            ["withdraws"] = revoked,
            ["source"] = Dl1Source,
            ["recordedLate"] = true,
            ["actor"] = "system",
            ["actorId"] = null
        })) { Id = PutawayPickingPackingAuditIds.NotApplied(revoked) };

    // D-4/4, the quick check: revoked_0 is withdrawn between the soft delete and the quick check, and the run goes on. The
    // quick check writes revoked_1 at delete time (late, forwarded once) — K-D does not have to: Repaired stays 0.
    // Sabotage: the quick check removed → revoked_1 comes only from K-D at the end of the run (Repaired = 1) → red.
    [OwnedMongoFact]
    public async Task D4_4_a_record_withdrawn_between_the_delete_and_the_quick_check_gets_the_next_generation_at_delete_time()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);
        var revoked = RevokedId(row, 0);

        var result = await w.ApplyAsync(async (point, _) =>
        {
            if (point == Point.AfterDelete) await w.Audit.InsertOneAsync(Dl1Withdrawal(t, row, revoked, 0));
        });

        Assert.Empty(result.FailedTenants);
        Assert.Equal(1, result.SoftDeleted);
        Assert.Equal(0, result.Repaired); // the quick check wrote it, not K-D
        var next = await w.AuditRowAsync(RevokedId(row, 1));
        Assert.Equal(Revoked, next.EventName);
        var meta = Meta(next);
        Assert.True(meta.GetProperty("recordedLate").GetBoolean());
        Assert.Equal(1, meta.GetProperty("generation").GetInt32());
        Assert.Equal(row.Id, meta.GetProperty("grantId").GetGuid());
        Assert.Equal("System", meta.GetProperty("before").GetProperty("grantSource").GetString());
        var forwarded = w.Forwarded(t.Id, Revoked);
        Assert.Equal(2, forwarded.Count);
        Assert.Single(forwarded, e => Equals(e.Metadata["generation"], 1));
        Assert.False(await w.ExistsAsync(RevokedId(row, 2)));
    }

    // D-4/3, the filter's regex: (a) the `i` option — a stored upper-case module code is still the definition's.
    // Sabotage: the `i` option dropped → the update returns 0, the row stays → red.
    [OwnedMongoFact]
    public async Task D4_3a_the_filter_matches_the_module_code_case_insensitively()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, "PUTAWAY-PICKING-PACKING");
        Assert.Equal("PUTAWAY-PICKING-PACKING", row.SourceModuleCode);

        var result = await w.ApplyAsync();

        Assert.Equal(1, result.SoftDeleted);
        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
        Assert.Equal([RevokedId(row, 0)], (await w.AuditAsync(t.Id, Revoked)).Select(r => r.Id));
        Assert.Empty(await w.AuditAsync(t.Id, NotApplied));
    }

    // D-4/3, the filter's regex: (b) the ^…$ anchors — a code that only CONTAINS the module code is another module: with
    // text on both sides, only before (x-…: the ^ anchor) and only after (…-y: the $ anchor). One row per tenant (the unique
    // (role, permission, tenant) index). The seam plans all three (IsCandidate would not); the filter must refuse each.
    // Sabotages: both anchors dropped → all three deleted → red; only ^ dropped → x-… deleted → red; only $ dropped → …-y
    // deleted → red.
    [OwnedMongoFact]
    public async Task D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused()
    {
        var w = await OpenAsync();
        var rows = new List<RolePermission>();
        foreach (var code in new[] { "x-putaway-picking-packing-y", "x-putaway-picking-packing", "putaway-picking-packing-y" })
        {
            var t = await w.TenantAsync();
            var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, code);
            Assert.Equal(code, row.SourceModuleCode);
            Assert.False(BaselineGrantRetraction.IsCandidate(Q10a,
                new BaselineGrantRetraction.Grant(row.Id, t.Id, t.Viewer, row.PermissionId, Outbound, GrantSource.Module, row.SourceModuleCode, row.AssignedAt)));
            rows.Add(row);
        }

        var result = await w.ApplyAsync(candidates: (definition, grant) => definition.ModuleOf(grant.PermissionKey) is not null);

        Assert.Equal(rows.Select(r => r.Id).Order(), result.Planned.Select(p => p.Grant.GrantId).Order());
        Assert.Equal(0, result.SoftDeleted);
        foreach (var row in rows) Assert.Equal(Content(row), Content(await w.RowAsync(row.Id)));
    }

    // D-4/5 (F-3) and the K-D catalog exception: revoked_0 is written, then the permission leaves the catalog the production
    // way (InternalPermissionsController: every grant row of it hard-deleted, then the permission soft-deleted), then the run
    // goes on. The update returns 0; THIS run's record is withdrawn locally (not forwarded); K-D, later in the SAME run, writes
    // no revoked_1 — that same-run assertion is the proof of the K-D catalog exception. The second run never reaches K-D: the
    // permission is no longer in the catalog, so the runner returns early (runner :138-139, "permissions.Count == 0"); its
    // assertion only shows that nothing is written afterwards either.
    // Sabotages: the F-3 catalog check forced false (never withdraw) → no withdrawal → red; the K-D catalog check removed →
    // revoked_1 in the same run → red. (The F-3 check removed outright makes this test write the withdrawal it expects; D-6,
    // where the catalog is intact, goes red instead.)
    [OwnedMongoFact]
    public async Task D4_5_a_permission_removed_from_the_catalog_mid_run_gets_a_local_withdrawal_and_no_repair()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);
        var revoked = RevokedId(row, 0);
        // The repository needs a tenant context to be built, but RemoveByPermissionIdAsync ignores it: it hard-deletes the
        // permission's grant rows in EVERY tenant, as in production (catalog removal is global).
        var context = new TenantContext();

        var first = await w.ApplyAsync(async (point, _) =>
        {
            if (point != Point.AfterAudit) return;
            await new RolePermissionRepository(w.Db, context).RemoveByPermissionIdAsync(row.PermissionId, CancellationToken.None);
            await new PermissionRepository(w.Db).DeleteAsync(row.PermissionId, CancellationToken.None);
        });

        Assert.Empty(first.FailedTenants);
        Assert.Equal(0, first.SoftDeleted);
        Assert.Equal(1, first.Withdrawn);
        Assert.Equal(0, first.Repaired);
        Assert.Null(await w.MaybeRowAsync(row.Id));
        var withdrawal = await w.AuditRowAsync(PutawayPickingPackingAuditIds.NotApplied(revoked));
        Assert.Equal(NotApplied, withdrawal.EventName);
        var meta = Meta(withdrawal);
        Assert.Equal(revoked, meta.GetProperty("withdraws").GetGuid());
        Assert.False(meta.GetProperty("recordedLate").GetBoolean());
        Assert.Equal(Q10a.AuditSource, meta.GetProperty("source").GetString());
        Assert.False(await w.ExistsAsync(RevokedId(row, 1)));
        Assert.Equal([Revoked], w.Forwarded(t.Id).Select(e => e.RequestType));

        // The next run returns early (the permission left the catalog) — it does not reach K-D; nothing is written.
        var second = await w.ApplyAsync();

        Assert.Empty(second.FailedTenants);
        Assert.Empty(second.Planned);
        Assert.False(await w.ExistsAsync(RevokedId(row, 1)));
        Assert.Single(w.Forwarded(t.Id));
    }

    // The hosted service hands the q10a run the IRoleAuditRecorder of its own scope (design record 02, D-6).
    // Sabotage: `recorder: recorder` dropped from the hosted service's call → the q10a Apply refuses to run without a
    // recorder → no call, the row stays → red.
    [OwnedMongoFact]
    public async Task Hosted_service_gives_the_q10a_run_the_role_audit_recorder_from_its_scope()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);
        var recorder = new CallRecorder();
        using var services = new ServiceCollection()
            .AddSingleton(w.Db)
            .AddSingleton<ITenantEntitlementClient>(new ConfirmedEntitlement([], []))
            .AddScoped<IRoleAuditRecorder>(_ => recorder)
            .BuildServiceProvider();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { [Q10a.ConfigurationKey] = "Apply" })
            .Build();
        var host = new Q358ShipmentGrantRetractionHostedService(
            services.GetRequiredService<IServiceScopeFactory>(), configuration, NullLogger<Q358ShipmentGrantRetractionHostedService>.Instance);

        await host.StartAsync(CancellationToken.None);
        await host.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(60));
        await host.StopAsync(CancellationToken.None);

        var call = Assert.Single(recorder.Calls);
        Assert.Equal((RevokedId(row, 0), Revoked, t.Id, t.Viewer), call);
        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
    }

    /// <summary>Counts the recorder calls; writes nothing (the hosted-service test measures the wiring only).</summary>
    private sealed class CallRecorder : IRoleAuditRecorder
    {
        private readonly object _gate = new();
        public List<(Guid AuditId, string EventName, Guid TenantId, Guid RoleId)> Calls { get; } = [];

        public Task RecordAsync(string eventName, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> metadata, CancellationToken ct = default)
            => throw new NotSupportedException("The runner records once-only.");

        public Task<bool> RecordOnceAsync(Guid auditId, string eventName, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> metadata, CancellationToken ct = default)
        {
            lock (_gate) Calls.Add((auditId, eventName, tenantId, roleId));
            return Task.FromResult(true);
        }
    }

    // ── D-9: DL-1's hard delete bound to the row's lifetime (owner decisions 10) ──────────────────────────────────────────
    private async Task<(World World, RolePermissionRepository Repository, RolePermission Row)> RepositoryFixtureAsync()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var context = new TenantContext();
        context.SetTenant(t.Id);
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.Module, Depot);
        return (w, new RolePermissionRepository(w.Db, context), row);
    }

    // Sabotage: AssignedAt taken out of the filter → the revived Manual L2 row is hard-deleted → red.
    [OwnedMongoFact]
    public async Task D9a_a_row_revived_with_a_new_lifetime_is_not_removed_by_the_old_lifetime()
    {
        var (w, repository, l1Row) = await RepositoryFixtureAsync();
        var l1 = l1Row.AssignedAt;
        await w.Grants.UpdateOneAsync(g => g.Id == l1Row.Id, Builders<RolePermission>.Update.Set(g => g.IsDeleted, true).Set(g => g.DeletedAt, DateTimeOffset.UtcNow));
        await Task.Delay(5);
        await repository.AssignAsync(RolePermission.ManualGrant(l1Row.RoleId, l1Row.PermissionId, l1Row.TenantId, "admin"), CancellationToken.None);
        var l2Row = await w.RowAsync(l1Row.Id);
        Assert.NotEqual(l1, l2Row.AssignedAt);
        Assert.Equal((GrantSource.Manual, false), (l2Row.GrantSource, l2Row.IsDeleted));

        Assert.False(await repository.TryRemoveByIdAsync(l1Row.Id, l1Row.TenantId, l1, CancellationToken.None));

        Assert.Equal(Content(l2Row), Content(await w.RowAsync(l1Row.Id)));
    }

    // Sabotage: IsDeleted = false taken out of the filter → the soft-deleted document (its history) is removed → red.
    [OwnedMongoFact]
    public async Task D9b_a_soft_deleted_row_is_not_removed()
    {
        var (w, repository, row) = await RepositoryFixtureAsync();
        await w.Grants.UpdateOneAsync(g => g.Id == row.Id, Builders<RolePermission>.Update.Set(g => g.IsDeleted, true).Set(g => g.DeletedAt, DateTimeOffset.UtcNow));
        var stored = await w.RowAsync(row.Id);

        Assert.False(await repository.TryRemoveByIdAsync(row.Id, row.TenantId, stored.AssignedAt, CancellationToken.None));

        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
    }

    // The positive control: D-9a and D-9b are not green for the wrong reason.
    [OwnedMongoFact]
    public async Task D9c_a_live_row_of_the_same_lifetime_is_removed()
    {
        var (w, repository, row) = await RepositoryFixtureAsync();

        Assert.True(await repository.TryRemoveByIdAsync(row.Id, row.TenantId, row.AssignedAt, CancellationToken.None));

        Assert.Null(await w.MaybeRowAsync(row.Id));
    }

    // ── N1 (DL-1 acceptance, verification 01 note) ───────────────────────────────────────────────────────────────────
    // Sabotage: Manual added to the candidate set and to the filter → C's Manual row is soft-deleted → red.
    [OwnedMongoFact]
    public async Task N1_a_tenant_with_only_non_candidate_rows_stays_exactly_as_it_was()
    {
        var w = await OpenAsync();
        var c = await w.TenantAsync();
        var d = await w.TenantAsync();
        await w.SeedAsync(c.Id, c.Viewer, Outbound, GrantSource.Manual);
        await w.SeedAsync(c.Id, c.Admin, Outbound, GrantSource.System);
        await w.SeedAsync(c.Id, c.Viewer, OtherKey, GrantSource.System);
        var dRow = await w.SeedAsync(d.Id, d.Viewer, Outbound, GrantSource.System); // the run does work elsewhere
        var before = await TenantContentAsync(w, c.Id);

        var result = await w.ApplyAsync();

        Assert.Equal(1, result.SoftDeleted);
        Assert.True((await w.RowAsync(dRow.Id)).IsDeleted);
        Assert.Equal(before, await TenantContentAsync(w, c.Id));
        Assert.Empty(await w.AuditAsync(c.Id));
        Assert.Empty(w.Forwarded(c.Id));
        Assert.Equal(0, await w.Versions.GetAsync(c.Id, CancellationToken.None));
    }

    // ── Version ───────────────────────────────────────────────────────────────────────────────────────────────────────
    // Sabotage: the increment taken out of the finally → the failed tenant's cached snapshots are not invalidated → red.
    [OwnedMongoFact]
    public async Task Version_a_tenant_that_fails_after_a_delete_still_has_its_role_assignment_version_bumped()
    {
        var w = await OpenAsync();
        var t = await w.TenantAsync();
        var row = await w.SeedAsync(t.Id, t.Viewer, Outbound, GrantSource.System);

        var result = await w.ApplyAsync((point, _) => point == Point.AfterDelete ? throw new Stop() : Task.CompletedTask);

        Assert.Equal([t.Id], result.FailedTenants);
        Assert.False(result.Clean);
        Assert.True((await w.RowAsync(row.Id)).IsDeleted);
        Assert.Equal(1, await w.Versions.GetAsync(t.Id, CancellationToken.None));
    }

    // ── harness for AC-26 (ii) ────────────────────────────────────────────────────────────────────────────────────────
    private static EventTransportMessage GrantEvent(Guid tenantId, string moduleCode)
        => new(Guid.NewGuid(), TenantEntitlementAddedV1.Name, 1, Guid.NewGuid(), null, tenantId, "platform", DateTimeOffset.UtcNow,
            JsonSerializer.Serialize(new { tenantId, moduleCode }));

    private sealed class ConfirmedEntitlement(IReadOnlyList<string> codes, IReadOnlyList<string> keys) : ITenantEntitlementClient
    {
        public Task<IReadOnlyList<string>> GetEntitledModuleCodesAsync(Guid tenantId, CancellationToken ct) => Task.FromResult(codes);

        public Task<IReadOnlyList<EntitledModulePermissionKeys>> GetEntitledModulesWithPermissionKeysAsync(Guid tenantId, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<EntitledModulePermissionKeys>>(codes.Select(c => new EntitledModulePermissionKeys(c, keys)).ToList());

        public Task<TenantEntitlementReadResult> ReadEntitledModulesWithPermissionKeysAsync(Guid tenantId, CancellationToken ct)
            => Task.FromResult(TenantEntitlementReadResult.Confirmed(codes.Select(c => new EntitledModulePermissionKeys(c, keys)).ToList()));
    }

    private sealed class ClaimingInbox : IIntegrationEventInboxRepository
    {
        public Task<IntegrationEventClaim> TryClaimAsync(Guid eventId, string eventName, Guid tenantId, TimeSpan leaseDuration, CancellationToken ct = default)
            => Task.FromResult(new IntegrationEventClaim(IntegrationEventClaimResult.Claimed, Guid.NewGuid()));

        public Task CompleteClaimAsync(Guid eventId, Guid tenantId, Guid claimId, CancellationToken ct = default) => Task.CompletedTask;
        public Task ReleaseClaimAsync(Guid eventId, Guid tenantId, Guid claimId, CancellationToken ct = default) => Task.CompletedTask;
        public Task<bool> TryInsertAsync(Guid eventId, string eventName, Guid tenantId, CancellationToken ct = default) => Task.FromResult(true);
    }
}
