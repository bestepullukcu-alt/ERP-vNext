using System.Text.Json;
using Diten.AuthService.Api.Controllers;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Features.Roles.Commands;
using Diten.AuthService.Application.Features.Roles.Handlers.CommandHandlers;
using Diten.AuthService.Application.Tests.Persistence;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Configurations;
using Diten.AuthService.Persistence.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>The production audit chain over a real database, for the entitlement-sync constructor (mechanical use in the
/// product onboarding Mongo tests; those paths never audit).</summary>
internal static class AuthSyncTestAudit
{
    public static IRoleAuditRecorder Recorder(IMongoDatabase database, IPlatformAuditForwarder? forwarder = null)
        => new RoleAuditRecorder(
            new RbacAuditRecorder(new AuthAuditService(database), new NoUser(), NullLogger<RbacAuditRecorder>.Instance),
            forwarder ?? new RecordingPlatformAuditForwarder(),
            NullLogger<RoleAuditRecorder>.Instance);

    private sealed class NoUser : ICurrentUserAccessor { public Guid? UserId => null; }
}

/// <summary>
/// MOD-0018-FU31 AC-12 (E4) — the depot profile on the OWNED disposable mongod (DITEN_TEST_MONGOD; with
/// DITEN_REQUIRE_OWNED_MONGO=1 a missing mongod is red, never a skip), fixed database <c>diten_auth_fu31_itest</c>, loopback
/// only, application port 27017 refused. Real repositories, real indexes from the production index setup, the production
/// audit recorders over the real authAuditLogs collection; only the Platform edge is a recording fake.
/// </summary>
[Collection(AuthReconciliationMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class PutawayPickingPackingPermissionOnboardingMongoTests(DisposableAuthMongoReplicaSet ownedMongo)
{
    private const string DatabaseName = "diten_auth_fu31_itest";
    private const string Depot = PutawayPickingPackingEntitlementGrantProfile.ModuleCode;
    private const string Outbound = PutawayPickingPackingEntitlementGrantProfile.PersonalDataReadKey;
    private static readonly string[] AllRoles = ["Admin", "Viewer", "WarehouseSupervisor", "ShippingPlanner", "WarehouseOperator"];
    private static readonly string[] Fixture20 = PutawayPickingPackingEntitlementGrantProfileTests.Fixture20.ToArray();
    private static readonly IReadOnlyDictionary<string, string[]> Expected = PutawayPickingPackingEntitlementGrantProfileTests.Expected20;
    private readonly Guid _tenantA = Guid.NewGuid();
    private readonly Guid _tenantB = Guid.NewGuid();

    /// <summary>A crash: an OperationCanceledException, which every per-module catch of the sync lets through.</summary>
    private sealed class SimulatedCrash() : OperationCanceledException("simulated crash");

    private sealed class Fixture(IMongoDatabase database, IReadOnlyList<Permission> catalog)
    {
        public IMongoDatabase Database { get; } = database;
        public IReadOnlyList<Permission> Catalog { get; } = catalog;
        public PermissionRepository Permissions { get; } = new(database);
        public RoleRepository Roles { get; } = new(database, Tenant());
        public RolePermissionRepository Grants { get; } = new(database, Tenant());
        public AuthAuditService Audit { get; } = new(database);
        public RecordingPlatformAuditForwarder Forwarder { get; } = new();
        public IMongoCollection<RolePermission> GrantRows => Database.GetCollection<RolePermission>("rolePermissions");
        public IMongoCollection<Role> RoleRows => Database.GetCollection<Role>("roles");
        public IMongoCollection<AuthAuditLog> AuditRows => Database.GetCollection<AuthAuditLog>("authAuditLogs");

        private static TenantContext Tenant()
        {
            var context = new TenantContext();
            context.SetTenant(Guid.NewGuid());
            return context;
        }

        public EntitlementPermissionSyncService Service(Func<WarehouseSyncPoint, Guid, Task>? hook = null)
            => new(Permissions, Roles, Grants, new PpmEntitlementPermissionPolicy(), AuthSyncTestAudit.Recorder(Database, Forwarder), Audit,
                NullLogger<EntitlementPermissionSyncService>.Instance) { WarehouseTestHook = hook };

        public string KeyOf(Guid permissionId) => Catalog.Single(p => p.Id == permissionId).Key;
        public Guid IdOf(string key) => Catalog.Single(p => p.Key == key).Id;

        public async Task<Role?> RoleAsync(Guid tenant, string name) => await Roles.GetByNameAndTenantAsync(name, tenant, CancellationToken.None);

        public async Task<List<RolePermission>> RowsAsync(Guid tenant, string roleName)
        {
            var role = await RoleAsync(tenant, roleName);
            return role is null ? [] : (await Grants.GetByRoleAsync(role.Id, tenant, CancellationToken.None)).ToList();
        }

        public async Task<string[]> KeysAsync(Guid tenant, string roleName)
            => (await RowsAsync(tenant, roleName)).Select(g => KeyOf(g.PermissionId)).Order(StringComparer.Ordinal).ToArray();

        public async Task<RolePermission> SeedAsync(Guid tenant, string roleName, string key, GrantSource source, string? module = null)
        {
            var role = await RoleAsync(tenant, roleName) ?? throw new InvalidOperationException(roleName);
            var row = source switch
            {
                GrantSource.Module => RolePermission.ModuleGrant(role.Id, IdOf(key), tenant, "seed", module ?? Depot),
                GrantSource.Manual => RolePermission.ManualGrant(role.Id, IdOf(key), tenant, "seed"),
                _ => RolePermission.SystemGrant(role.Id, IdOf(key), tenant, "seed")
            };
            await GrantRows.InsertOneAsync(row);
            return (await GrantRows.Find(g => g.Id == row.Id).SingleAsync());
        }

        public async Task<Role> CustomRoleAsync(Guid tenant, string name, params string[] manualKeys)
        {
            var role = new Role(name, $"Our {name}", $"Kept as is: {name}", tenant);
            await RoleRows.InsertOneAsync(role);
            foreach (var key in manualKeys) await GrantRows.InsertOneAsync(RolePermission.ManualGrant(role.Id, IdOf(key), tenant, "seed"));
            return role;
        }

        public async Task<List<AuthAuditLog>> AuditAsync(Guid tenant, string? eventName = null)
            => await AuditRows.Find(r => r.TenantId == tenant && (eventName == null || r.EventName == eventName)).ToListAsync();

        public Task<long> CountAsync<T>(string collection, FilterDefinition<T> filter) => Database.GetCollection<T>(collection).CountDocumentsAsync(filter);

        public async Task<bool> ExistsAsync(Guid auditId) => await AuditRows.CountDocumentsAsync(r => r.Id == auditId) == 1;

        public async Task<AuthAuditLog> RowAsync(Guid auditId) => await AuditRows.Find(r => r.Id == auditId).SingleAsync();
    }

    private async Task<Fixture> OpenAsync(IEnumerable<Permission>? catalog = null, bool roles = true)
    {
        var url = new MongoUrl(ownedMongo.ConnectionString);
        if (url.Servers.Count() != 1 || url.Server.Host != "127.0.0.1" || url.Server.Port != ownedMongo.Port || url.Username is not null || url.Password is not null)
            throw new InvalidOperationException("FU31 requires an isolated loopback test Mongo port, never application Mongo.");
        var settings = MongoClientSettings.FromUrl(url);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        var database = new MongoClient(settings).GetDatabase(DatabaseName);
        await MongoDbIndexConfigurations.EnsurePermissionOnboardingIndexesAsync(database);
        var list = (catalog ?? WarehouseWorld.Catalog20()).ToList();
        var fixture = new Fixture(database, list);
        foreach (var permission in list) await fixture.Permissions.CreateAsync(permission, CancellationToken.None);
        if (roles)
            foreach (var tenant in new[] { _tenantA, _tenantB })
            {
                await fixture.Roles.UpsertSystemRoleAsync("Admin", "Admin", null, tenant, CancellationToken.None);
                await fixture.Roles.UpsertSystemRoleAsync("Viewer", "Viewer", null, tenant, CancellationToken.None);
            }
        return fixture;
    }

    private async Task CleanupAsync(Fixture f)
    {
        var tenants = new[] { _tenantA, _tenantB };
        await f.Database.GetCollection<UserRole>("userRoles").DeleteManyAsync(r => tenants.Contains(r.TenantId));
        await f.GrantRows.DeleteManyAsync(g => tenants.Contains(g.TenantId));
        await f.RoleRows.DeleteManyAsync(r => tenants.Contains(r.TenantId));
        await f.AuditRows.DeleteManyAsync(r => tenants.Contains(r.TenantId) || r.TenantId == Guid.Empty);
        var ids = f.Catalog.Select(p => p.Id).ToArray();
        await f.Database.GetCollection<Permission>("permissions").DeleteManyAsync(p => ids.Contains(p.Id));
    }

    private async Task AssertTableAsync(Fixture f, Guid tenant, IReadOnlyDictionary<string, string[]> expected)
    {
        foreach (var role in AllRoles)
        {
            Assert.Equal(expected[role], await f.KeysAsync(tenant, role));
            foreach (var grant in (await f.RowsAsync(tenant, role)).Where(g => f.KeyOf(g.PermissionId).StartsWith("warehouse.", StringComparison.Ordinal)))
            {
                Assert.Equal((GrantSource.Module, Depot, tenant), (grant.GrantSource, grant.SourceModuleCode, grant.TenantId));
            }
        }
        foreach (var name in AllRoles.Skip(2)) Assert.True((await f.RoleAsync(tenant, name))!.IsSystem);
    }

    // AC-10 content snapshots (CT round 1, item 4): every field the isolation claim covers, sorted, compared strictly.
    private static async Task<string[]> RoleContentsAsync(Fixture f, Guid tenant)
        => (await f.RoleRows.Find(r => r.TenantId == tenant).ToListAsync())
            .Select(r => $"{r.Id}|{r.Name}|{r.DisplayName}|{r.Description}|{r.IsSystem}|{r.IsDeleted}")
            .Order(StringComparer.Ordinal).ToArray();

    private static async Task<string[]> GrantContentsAsync(Fixture f, Guid tenant)
        => (await f.GrantRows.Find(g => g.TenantId == tenant).ToListAsync())
            .Select(g => $"{g.Id}|{g.RoleId}|{f.KeyOf(g.PermissionId)}|{g.GrantSource}|{g.SourceModuleCode}|{g.AssignedAt:O}")
            .Order(StringComparer.Ordinal).ToArray();

    private static bool Late(AuthAuditLog row) => JsonDocument.Parse(row.Metadata).RootElement.GetProperty("recordedLate").GetBoolean();

    // ── AC-12: counts, replay, AC-5, AC-4, AC-6, AC-10, AC-27 (iii), AC-28 (a) on real Mongo ───────────────────────────
    // Sabotage (AC-12): the profile's Viewer set made the general read set → the Viewer keeps the outbound read → red.
    // Sabotage (AC-10): ModuleGrant(…, PlatformSystemTenant.Id, …) in the depot plan → rows carry the wrong tenant → red.
    [OwnedMongoFact]
    public async Task AC12_real_mongo_reconciles_replays_narrows_keeps_manual_revokes_restores_and_isolates_tenants()
    {
        var f = await OpenAsync(WarehouseWorld.Catalog20().Concat(WarehouseWorld.Generic("goldenslim", "records")));
        try
        {
            var dispatch = await f.CustomRoleAsync(_tenantA, "Dispatch", Outbound);                      // AC-4: Manual on a custom role
            var viewerManualKey = "goldenslim.records.read";
            var oldA = await f.SeedAsync(_tenantA, "Viewer", Outbound, GrantSource.Module);               // AC-5
            var oldB = await f.SeedAsync(_tenantB, "Viewer", Outbound, GrantSource.Module);               // AC-10: B's own old row
            var manualViewer = await f.SeedAsync(_tenantA, "Viewer", viewerManualKey, GrantSource.Manual);
            var userRolesBefore = await f.CountAsync("userRoles", Builders<UserRole>.Filter.In(r => r.TenantId, [_tenantA, _tenantB]));
            var tenantBRows = await GrantContentsAsync(f, _tenantB);
            var tenantBRoles = await RoleContentsAsync(f, _tenantB);

            await f.Service().GrantModuleWithKeysAsync(_tenantA, "PUTAWAY-PICKING-PACKING", Fixture20, "fu31-mongo");

            // AC-10 "değiştirmez" (CT round 1, item 4): B's roles and rows compared by CONTENT, not only by id — first, so a
            // run that reaches B is reported here and not by a later assertion about A.
            Assert.Equal(tenantBRoles, await RoleContentsAsync(f, _tenantB));
            Assert.Equal(tenantBRows, await GrantContentsAsync(f, _tenantB));
            Assert.Null(await f.GrantRows.Find(g => g.Id == oldA.Id).FirstOrDefaultAsync());
            await AssertTableAsync(f, _tenantA, Expected.ToDictionary(kv => kv.Key,
                kv => kv.Key == "Viewer" ? kv.Value.Append(viewerManualKey).Order(StringComparer.Ordinal).ToArray() : kv.Value));
            var moduleCounts = await Task.WhenAll(AllRoles.Select(async r => (await f.RowsAsync(_tenantA, r)).Count(g => g.GrantSource == GrantSource.Module)));
            Assert.Equal([20, 4, 20, 6, 7], moduleCounts);
            Assert.All(await f.GrantRows.Find(g => g.GrantSource == GrantSource.Module && g.SourceModuleCode == Depot && g.TenantId != _tenantB).ToListAsync(),
                g => Assert.Equal(_tenantA, g.TenantId));
            Assert.NotNull(await f.GrantRows.Find(g => g.Id == oldB.Id).FirstOrDefaultAsync());
            Assert.NotNull(await f.GrantRows.Find(g => g.Id == manualViewer.Id && g.GrantSource == GrantSource.Manual).FirstOrDefaultAsync());
            Assert.Single(await f.GrantRows.Find(g => g.RoleId == dispatch.Id && g.GrantSource == GrantSource.Manual).ToListAsync());

            // AC-28 (a): 3 role_created, 57 granted, 1 revoked (the narrowing), ids by the derivation
            Assert.Equal(3, (await f.AuditAsync(_tenantA, "role_created")).Count);
            var granted = await f.AuditAsync(_tenantA, "role_permission_granted");
            Assert.Equal(58, granted.Count);                                   // 57 + the narrowed row's late "granted" (F-4)
            Assert.Equal(57, granted.Count(r => !Late(r)));
            var revoked = Assert.Single(await f.AuditAsync(_tenantA, "role_permission_revoked"));
            Assert.Equal(PutawayPickingPackingAuditIds.Revoked(oldA.Id, oldA.AssignedAt, 0), revoked.Id);
            foreach (var role in AllRoles)
                foreach (var grant in (await f.RowsAsync(_tenantA, role)).Where(g => g.GrantSource == GrantSource.Module))
                    Assert.True(await f.ExistsAsync(PutawayPickingPackingAuditIds.Granted(grant.Id, grant.AssignedAt)));

            // replay: no new role, grant or audit row
            var counts = (await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA), await f.GrantRows.CountDocumentsAsync(g => g.TenantId == _tenantA),
                await f.AuditRows.CountDocumentsAsync(r => r.TenantId == _tenantA));
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "fu31-mongo");
            Assert.Equal(counts, (await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA), await f.GrantRows.CountDocumentsAsync(g => g.TenantId == _tenantA),
                await f.AuditRows.CountDocumentsAsync(r => r.TenantId == _tenantA)));

            // AC-6: the entitlement goes (reconcile without the module), then comes back
            await f.Service().SyncTenantModulesWithKeysAsync(_tenantA, [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "fu31-mongo");
            Assert.Equal(0, await f.GrantRows.CountDocumentsAsync(g => g.TenantId == _tenantA && g.SourceModuleCode == Depot));
            Assert.NotNull(await f.GrantRows.Find(g => g.Id == manualViewer.Id).FirstOrDefaultAsync());
            Assert.Equal(57, (await f.AuditAsync(_tenantA, "role_permission_revoked")).Count - 1);
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "fu31-mongo");
            foreach (var role in AllRoles.Skip(2)) Assert.Equal(Expected[role], await f.KeysAsync(_tenantA, role));
            Assert.Equal(Expected["Admin"], (await f.KeysAsync(_tenantA, "Admin")).Where(k => k.StartsWith("warehouse.", StringComparison.Ordinal)));

            // AC-27 (iii): no automatic user assignment anywhere
            Assert.Equal(userRolesBefore, await f.CountAsync("userRoles", Builders<UserRole>.Filter.In(r => r.TenantId, [_tenantA, _tenantB])));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // Prompt NASIL (1): the production declaration (read from MOD-0178's source) on real Mongo → state 1 (23 keys) 23 / 7 / 23 / 9 / 7; state 2 (+ warehouse.layout-view.read) 24 / 8 / 24 / 10 / 8.
    // Sabotage: the S3 keys out of the known set → the real manifest is refused → red.
    [OwnedMongoFact]
    public async Task Production_declaration_of_23_keys_converges_on_real_mongo_to_23_7_23_9_7()
    {
        var declared = PutawayPickingPackingEntitlementGrantProfileTests.ProductionDeclaration();
        var f = await OpenAsync(declared.Select(k => WarehouseWorld.Warehouse(k)));
        try
        {
            await f.Service().GrantModuleWithKeysAsync(_tenantA, "PUTAWAY-PICKING-PACKING", declared, "fu31-mongo");
            await AssertTableAsync(f, _tenantA, PutawayPickingPackingEntitlementGrantProfileTests.ExpectedProduction(declared));
            var counts = await Task.WhenAll(AllRoles.Select(async r => (await f.RowsAsync(_tenantA, r)).Count));
            Assert.Equal(declared.Contains("warehouse.layout-view.read", StringComparer.Ordinal) ? new[] { 24, 8, 24, 10, 8 } : new[] { 23, 7, 23, 9, 7 }, counts);
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // AC-21 / AC-30 on real Mongo — the custom ShippingPlanner and goldenslim in one call; the skip once; no throw.
    [OwnedMongoFact]
    public async Task AC21_AC30_real_mongo_custom_ShippingPlanner_is_skipped_untouched_and_recorded_once_while_the_rest_converges()
    {
        var f = await OpenAsync(WarehouseWorld.Catalog20().Concat(WarehouseWorld.Generic("goldenslim", "records")));
        try
        {
            var custom = await f.CustomRoleAsync(_tenantA, "ShippingPlanner", "warehouse.packages.read", "warehouse.pick-tasks.read");
            var old = await f.SeedAsync(_tenantA, "Viewer", Outbound, GrantSource.Module);
            var before = await f.GrantRows.Find(g => g.RoleId == custom.Id).ToListAsync();
            var modules = new[]
            {
                new EntitledModulePermissionKeys("PUTAWAY-PICKING-PACKING", Fixture20),
                new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])
            };

            await f.Service().SyncTenantModulesWithKeysAsync(_tenantA, modules, "fu31-mongo");
            await f.Service().SyncTenantModulesWithKeysAsync(_tenantA, modules, "fu31-mongo");

            var after = await f.RoleRows.Find(r => r.Id == custom.Id).SingleAsync();
            Assert.Equal((custom.Name, custom.DisplayName, custom.Description, false), (after.Name, after.DisplayName, after.Description, after.IsSystem));
            Assert.Equivalent(before.Select(g => (g.Id, g.GrantSource, g.PermissionId)),
                (await f.GrantRows.Find(g => g.RoleId == custom.Id).ToListAsync()).Select(g => (g.Id, g.GrantSource, g.PermissionId)), strict: true);
            Assert.Null(await f.GrantRows.Find(g => g.Id == old.Id).FirstOrDefaultAsync());
            Assert.Equal(Expected["WarehouseSupervisor"], await f.KeysAsync(_tenantA, "WarehouseSupervisor"));
            Assert.Equal(Expected["WarehouseOperator"], await f.KeysAsync(_tenantA, "WarehouseOperator"));
            Assert.Contains("goldenslim.records.read", await f.KeysAsync(_tenantA, "Viewer"));
            var skip = Assert.Single(await f.AuditAsync(_tenantA, "role_provisioning_skipped"));
            Assert.Equal(PutawayPickingPackingAuditIds.Skipped(_tenantA, "ShippingPlanner", custom.Id), skip.Id);
            Assert.Single(f.Forwarder.Events, e => e.RequestType == "role_provisioning_skipped" && e.Operation == 15);
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // AC-26 on real Mongo — no depot role in the tenant without the entitlement; three roles in the one with it.
    [OwnedMongoFact]
    public async Task AC26_real_mongo_no_depot_role_without_the_entitlement()
    {
        var f = await OpenAsync(WarehouseWorld.Catalog20().Concat(WarehouseWorld.Generic("goldenslim", "records")));
        try
        {
            var before = await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantB);
            await f.Service().SyncTenantModulesWithKeysAsync(_tenantB, [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "t");
            await f.Service().RevokeModuleAsync(_tenantB, Depot, "t");
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");
            Assert.Equal(before, await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantB));
            Assert.Equal(3, await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA && AllRoles.Skip(2).Contains(r.Name)));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // ── AC-29: replay and a barriered concurrent first run ────────────────────────────────────────────────────────────
    private sealed class AsyncBarrier(int parties)
    {
        private int _arrived;
        private readonly TaskCompletionSource _open = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task SignalAndWaitAsync()
        {
            if (Interlocked.Increment(ref _arrived) == parties) _open.TrySetResult();
            return _open.Task.WaitAsync(TimeSpan.FromSeconds(30));
        }
    }

    private async Task<(Role Custom, RolePermission Old)> ConcurrencyFixtureAsync(Fixture f)
    {
        var custom = await f.CustomRoleAsync(_tenantA, "ShippingPlanner");
        var old = await f.SeedAsync(_tenantA, "Viewer", Outbound, GrantSource.Module);
        return (custom, old);
    }

    private static async Task RunConcurrentlyAsync(Fixture f, Guid tenant)
    {
        var atCatalog = new AsyncBarrier(2);
        var adminId = (await f.RoleAsync(tenant, "Admin"))!.Id;
        var atAdminPlan = new AsyncBarrier(2);
        Func<WarehouseSyncPoint, Guid, Task> hook = (point, subject) =>
            point == WarehouseSyncPoint.CatalogRead ? atCatalog.SignalAndWaitAsync()
            : point == WarehouseSyncPoint.PlanRead && subject == adminId ? atAdminPlan.SignalAndWaitAsync()
            : Task.CompletedTask;
        // Two service instances; the barrier sits after the catalog read and BEFORE the narrowing and the role resolution,
        // and a second one after both read the Admin's grants, so both insert the same rows.
        await Task.WhenAll(
            Task.Run(() => f.Service(hook).GrantModuleWithKeysAsync(tenant, Depot, Fixture20, "run-1")),
            Task.Run(() => f.Service(hook).GrantModuleWithKeysAsync(tenant, Depot, Fixture20, "run-2")));
    }

    // Sabotages (each red here): granted / revoked / role_created ids made random per call; the skip written with RecordAsync
    // (replay writes a second row); the DuplicateRolePermissionException catch removed (the losing run throws).
    [OwnedMongoFact]
    public async Task AC29_concurrent_first_runs_and_a_replay_leave_one_role_one_row_and_one_record_per_fact()
    {
        var f = await OpenAsync();
        try
        {
            var (custom, old) = await ConcurrencyFixtureAsync(f);

            await RunConcurrentlyAsync(f, _tenantA);

            foreach (var name in AllRoles) Assert.Equal(1, await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA && r.Name == name && !r.IsDeleted));
            var rows = await f.GrantRows.Find(g => g.TenantId == _tenantA).ToListAsync();
            Assert.Equal(rows.Count, rows.Select(g => (g.RoleId, g.PermissionId)).Distinct().Count());
            Assert.Equal(20 + 4 + 20 + 7, rows.Count(g => g.SourceModuleCode == Depot));
            Assert.Equal(2, (await f.AuditAsync(_tenantA, "role_created")).Count);
            Assert.Equal(PutawayPickingPackingAuditIds.Revoked(old.Id, old.AssignedAt, 0), Assert.Single(await f.AuditAsync(_tenantA, "role_permission_revoked")).Id);
            Assert.Equal(PutawayPickingPackingAuditIds.Skipped(_tenantA, "ShippingPlanner", custom.Id), Assert.Single(await f.AuditAsync(_tenantA, "role_provisioning_skipped")).Id);
            // CT round 1, item 5 — timing-free: whether a row's record was written by the inserting run or late by the
            // other run's completion pass depends on the interleaving, so the late count is NOT asserted. Each live depot
            // row has exactly one record under its derived id, the narrowed row has its one, and nothing else is there.
            var granted = await f.AuditAsync(_tenantA, "role_permission_granted");
            var expectedGranted = rows.Where(g => g.SourceModuleCode == Depot)
                .Select(g => PutawayPickingPackingAuditIds.Granted(g.Id, g.AssignedAt))
                .Append(PutawayPickingPackingAuditIds.Granted(old.Id, old.AssignedAt))
                .ToHashSet();
            Assert.Equal(52, expectedGranted.Count);
            Assert.Equal(granted.Count, granted.Select(r => r.Id).Distinct().Count());
            Assert.True(expectedGranted.SetEquals(granted.Select(r => r.Id)));
            Assert.Empty(await f.AuditAsync(_tenantA, PutawayPickingPackingAuditIds.NotAppliedEventName));

            var counts = (await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA), await f.GrantRows.CountDocumentsAsync(g => g.TenantId == _tenantA),
                await f.AuditRows.CountDocumentsAsync(r => r.TenantId == _tenantA));
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "replay");
            Assert.Equal(counts, (await f.RoleRows.CountDocumentsAsync(r => r.TenantId == _tenantA), await f.GrantRows.CountDocumentsAsync(g => g.TenantId == _tenantA),
                await f.AuditRows.CountDocumentsAsync(r => r.TenantId == _tenantA)));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // AC-29 (iii) — the uniqueness comes from the PRODUCTION index setup: the same barriered run without those two
    // indexes writes duplicate grant rows.
    [OwnedMongoFact]
    public async Task AC29_iii_the_production_unique_indexes_are_what_keep_the_concurrent_rows_single()
    {
        var f = await OpenAsync();
        try
        {
            var indexes = await (await f.GrantRows.Indexes.ListAsync()).ToListAsync();
            Assert.Contains(indexes, i => i["key"].AsBsonDocument.Names.SequenceEqual(["RoleId", "PermissionId", "TenantId"]) && i.GetValue("unique", false).ToBoolean());
            var roleIndexes = await (await f.RoleRows.Indexes.ListAsync()).ToListAsync();
            Assert.Contains(roleIndexes, i => i["name"] == "uq_roles_tenant_name_active");

            foreach (var index in indexes.Where(i => i["key"].AsBsonDocument.Names.SequenceEqual(["RoleId", "PermissionId", "TenantId"])))
                await f.GrantRows.Indexes.DropOneAsync(index["name"].AsString);
            await f.RoleRows.Indexes.DropOneAsync("uq_roles_tenant_name_active");

            await RunConcurrentlyAsync(f, _tenantA);

            var rows = await f.GrantRows.Find(g => g.TenantId == _tenantA).ToListAsync();
            Assert.True(rows.Count > rows.Select(g => (g.RoleId, g.PermissionId)).Distinct().Count(),
                "without the production unique index the barriered concurrent run writes duplicate grant rows");
        }
        finally
        {
            await CleanupAsync(f);
            await f.GrantRows.DeleteManyAsync(g => g.TenantId == _tenantA);
            await MongoDbIndexConfigurations.EnsurePermissionOnboardingIndexesAsync(f.Database);
        }
    }

    // ── AC-15: the manual-assignment 409 (K-12 (a)) ─────────────────────────────────────────────────────────────────
    private sealed class NoVersion : IRoleAssignmentVersionService
    {
        public Task<long> GetAsync(Guid tenantId, CancellationToken ct) => Task.FromResult(0L);
        public Task<long> IncrementAsync(Guid tenantId, CancellationToken ct) => Task.FromResult(1L);
    }

    private sealed class Person(Guid id) : ICurrentUserAccessor { public Guid? UserId => id; }

    // Sabotage: the safe narrowing step removed → the refused sync leaves the Module row → the second command is 409 again.
    [OwnedMongoFact]
    public async Task AC15_manual_assign_is_409_while_the_module_row_stands_and_succeeds_as_Manual_after_the_narrowing()
    {
        var f = await OpenAsync(WarehouseWorld.Catalog20().Append(WarehouseWorld.Warehouse("warehouse.outbound-shipments.export")));
        try
        {
            await f.SeedAsync(_tenantA, "Viewer", Outbound, GrantSource.Module);
            var tenant = new TenantContext();
            tenant.SetTenant(_tenantA);
            var viewer = (await f.RoleAsync(_tenantA, "Viewer"))!;
            var handler = new AssignPermissionCommandHandler(new RoleRepository(f.Database, tenant), f.Permissions, new RolePermissionRepository(f.Database, tenant),
                new NoVersion(), tenant, AuthSyncTestAudit.Recorder(f.Database), new Person(Guid.NewGuid()));
            var command = new AssignPermissionCommand(viewer.Id, f.IdOf(Outbound));

            var first = await handler.Handle(command, CancellationToken.None);
            Assert.Equal(409, first.StatusCode);
            Assert.Contains(first.ErrorCodes, e => e.Code == RoleErrorCodes.PermissionAlreadyGranted);
            Assert.DoesNotContain(await f.RowsAsync(_tenantA, "Viewer"), g => g.GrantSource == GrantSource.Manual);

            // A REFUSED sync (unknown key): only the narrowing step can delete the row.
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, [.. Fixture20, "warehouse.outbound-shipments.export"], "t"));

            var second = await handler.Handle(command, CancellationToken.None);
            Assert.Equal(204, second.StatusCode);
            var row = Assert.Single(await f.RowsAsync(_tenantA, "Viewer"), g => g.PermissionId == f.IdOf(Outbound));
            Assert.Equal(GrantSource.Manual, row.GrantSource);
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // ── design record 01 (K-E) and AC-31 crash hooks — real Mongo; a crash stops the WHOLE run ──────────────────────────
    private static Func<WarehouseSyncPoint, Guid, Task> CrashAt(WarehouseSyncPoint point, Guid? subject = null, int times = 1)
    {
        var left = times;
        return (p, s) =>
        {
            if (p == point && (subject is null || s == subject) && Interlocked.Decrement(ref left) >= 0) throw new SimulatedCrash();
            return Task.CompletedTask;
        };
    }

    // E-1 (decision 05 F-1) — an insert crashed before its "granted" record; the next event is the loss of the entitlement:
    // granted(L) late, then revoked(L, 0), then the delete. Sabotage: K-B step 1 removed → granted(L) never written → red.
    [OwnedMongoFact]
    public async Task E1_an_insert_crashed_before_its_record_then_the_revoke_writes_the_late_granted_record_before_the_revoked_one()
    {
        var f = await OpenAsync();
        try
        {
            var adminId = (await f.RoleAsync(_tenantA, "Admin"))!.Id;
            await Assert.ThrowsAsync<SimulatedCrash>(() =>
                f.Service(CrashAt(WarehouseSyncPoint.GrantInserted, adminId)).SyncTenantModulesWithKeysAsync(_tenantA, [new EntitledModulePermissionKeys(Depot, Fixture20)], "t"));
            var rows = await f.RowsAsync(_tenantA, "Admin");
            Assert.Equal(20, rows.Count);
            foreach (var g in rows) Assert.False(await f.ExistsAsync(PutawayPickingPackingAuditIds.Granted(g.Id, g.AssignedAt)));   // precondition

            await f.Service().RevokeModuleAsync(_tenantA, Depot, "t");

            Assert.Empty(await f.RowsAsync(_tenantA, "Admin"));
            foreach (var g in rows)
            {
                var granted = await f.RowAsync(PutawayPickingPackingAuditIds.Granted(g.Id, g.AssignedAt));
                var revoked = await f.RowAsync(PutawayPickingPackingAuditIds.Revoked(g.Id, g.AssignedAt, 0));
                Assert.True(Late(granted));
                Assert.True(granted.OccurredAt <= revoked.OccurredAt);
            }
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // E-2 — revoked_0 written, the run crashes before the delete; the entitlement comes back: the live row's dangling record
    // is withdrawn (K-C). Sabotage: the K-C scan removed → no withdrawal → red.
    // E-3 — then the entitlement goes again: revoked_1 written in K-B step 2 (recordedLate = false). Sabotage: the
    // generation rule removed (always k = 0) → revoked_1 comes only late from the quick check → red.
    [OwnedMongoFact]
    public async Task E2_E3_a_dangling_revoked_record_is_withdrawn_when_the_row_lives_on_and_the_next_removal_uses_generation_1()
    {
        var f = await OpenAsync();
        try
        {
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");
            var target = (await f.RowsAsync(_tenantA, "Admin")).OrderBy(g => g.Id).First();
            await Assert.ThrowsAsync<SimulatedCrash>(() => f.Service(CrashAt(WarehouseSyncPoint.RevocationRecorded, target.Id)).RevokeModuleAsync(_tenantA, Depot, "t"));
            var revoked0 = PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 0);
            Assert.True(await f.ExistsAsync(revoked0));                                                    // precondition
            Assert.NotNull(await f.GrantRows.Find(g => g.Id == target.Id).FirstOrDefaultAsync());

            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");                    // E-2

            Assert.NotNull(await f.GrantRows.Find(g => g.Id == target.Id).FirstOrDefaultAsync());
            var withdrawal = await f.RowAsync(PutawayPickingPackingAuditIds.NotApplied(revoked0));
            Assert.Equal(PutawayPickingPackingAuditIds.NotAppliedEventName, withdrawal.EventName);
            Assert.True(Late(withdrawal));

            await f.Service().RevokeModuleAsync(_tenantA, Depot, "t");                                      // E-3

            Assert.Null(await f.GrantRows.Find(g => g.Id == target.Id).FirstOrDefaultAsync());
            Assert.False(Late(await f.RowAsync(PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 1))));
            Assert.False(await f.ExistsAsync(PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 2)));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // E-4 (pre-review F-1) — B writes revoked_0, A (another run's K-C) withdraws it, B deletes and crashes before the quick
    // check; one more run repairs from the audit log: revoked_1. Sabotage: the K-D repair removed → red.
    [OwnedMongoFact]
    public async Task E4_a_lost_quick_check_is_repaired_from_the_audit_log_by_the_next_run()
    {
        var f = await OpenAsync();
        try
        {
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");
            var target = (await f.RowsAsync(_tenantA, "Admin")).OrderBy(g => g.Id).First();
            var revoked0 = PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 0);
            var aRan = false;
            Func<WarehouseSyncPoint, Guid, Task> b = async (point, subject) =>
            {
                if (subject != target.Id) return;
                if (point == WarehouseSyncPoint.RevocationRecorded && !aRan)
                {
                    aRan = true;
                    await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "run-A");      // A sees the live row
                    Assert.True(await f.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revoked0)));
                }
                if (point == WarehouseSyncPoint.GrantRemoved) throw new SimulatedCrash();
            };

            await Assert.ThrowsAsync<SimulatedCrash>(() => f.Service(b).RevokeModuleAsync(_tenantA, Depot, "run-B"));
            Assert.Null(await f.GrantRows.Find(g => g.Id == target.Id).FirstOrDefaultAsync());             // precondition
            Assert.False(await f.ExistsAsync(PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 1)));

            await f.Service().RevokeModuleAsync(_tenantA, Depot, "one-more-run");

            Assert.True(Late(await f.RowAsync(PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 1))));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // T-1 — the run that loses the race (another run deleted the row after this one wrote revoked_0) writes no withdrawal.
    // Sabotage: "own row and nothing deleted → withdraw" → a withdrawal appears → red.
    [OwnedMongoFact]
    public async Task T1_the_run_that_loses_the_delete_race_writes_no_withdrawal()
    {
        var f = await OpenAsync();
        try
        {
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");
            var target = (await f.RowsAsync(_tenantA, "Admin")).OrderBy(g => g.Id).First();
            var bRan = false;
            Func<WarehouseSyncPoint, Guid, Task> a = async (point, subject) =>
            {
                if (point != WarehouseSyncPoint.RevocationRecorded || subject != target.Id || bRan) return;
                bRan = true;
                await f.Service().RevokeModuleAsync(_tenantA, Depot, "run-B");                            // B: revoked_0 → false, deletes
                Assert.Null(await f.GrantRows.Find(g => g.Id == target.Id).FirstOrDefaultAsync());
            };

            await f.Service(a).RevokeModuleAsync(_tenantA, Depot, "run-A");                                // A: delete → 0

            Assert.True(bRan);
            Assert.Empty(await f.AuditAsync(_tenantA, PutawayPickingPackingAuditIds.NotAppliedEventName));
            Assert.Single(await f.AuditRows.Find(r => r.Id == PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 0)).ToListAsync());
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    private sealed class Authorized : IInternalEventAuthService { public bool IsAuthorized(string? apiKeyHeaderValue) => true; }

    private sealed class NoFullCatalog : IFullCatalogPermissionGrantService
    {
        public Task GrantToFullCatalogRolesAsync(Permission permission, CancellationToken ct) => Task.CompletedTask;
    }

    // T-2 — the permission leaves the catalog through the REAL catalog endpoint between revoked_0 and the delete: the
    // record is withdrawn; and K-D does not repair a withdrawn record of a permission that left the catalog.
    // Sabotage: the catalog check removed (step 5 and K-D) → K-D writes revoked_1 → red.
    [OwnedMongoFact]
    public async Task T2_a_catalog_removal_between_record_and_delete_withdraws_the_record_and_is_not_repaired()
    {
        var catalog = WarehouseWorld.Catalog20();
        foreach (var permission in catalog) permission.MarkAsUserDefined();
        var f = await OpenAsync(catalog);
        try
        {
            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");
            var target = (await f.RowsAsync(_tenantA, "Admin")).Single(g => f.KeyOf(g.PermissionId) == "warehouse.packages.update");
            var revoked0 = PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 0);
            Func<WarehouseSyncPoint, Guid, Task> hook = async (point, subject) =>
            {
                if (point != WarehouseSyncPoint.RevocationRecorded || subject != target.Id) return;
                var controller = new InternalPermissionsController(new Authorized(), f.Permissions, new NoFullCatalog(), f.Grants,
                    new RbacAuditRecorder(f.Audit, new Person(Guid.NewGuid()), NullLogger<RbacAuditRecorder>.Instance), NullLogger<InternalPermissionsController>.Instance)
                {
                    ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
                };
                Assert.IsType<NoContentResult>(await controller.Delete("warehouse.packages.update", CancellationToken.None));
            };

            await f.Service(hook).RevokeModuleAsync(_tenantA, Depot, "t");

            Assert.True(await f.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revoked0)));

            await f.Service().RevokeModuleAsync(_tenantA, Depot, "t");                                     // K-D runs again
            Assert.False(await f.ExistsAsync(PutawayPickingPackingAuditIds.Revoked(target.Id, target.AssignedAt, 1)));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }

    // AC-31 crash hooks — between an insert and its record, and between a removal's record and the removal: the next run
    // completes with exactly one record. Sabotage (4): delete before record → the crash leaves an unrecorded delete → red;
    // (5): the completion pass removed → the insert is never recorded → red.
    [OwnedMongoFact]
    public async Task AC31_crashes_between_change_and_record_are_completed_by_the_next_run_with_one_record_each()
    {
        var f = await OpenAsync();
        try
        {
            var old = await f.SeedAsync(_tenantA, "Viewer", Outbound, GrantSource.Module);
            var crashedOnRemoval = 0;
            Func<WarehouseSyncPoint, Guid, Task> removalCrash = (point, subject) =>
                subject == old.Id && point is WarehouseSyncPoint.RevocationRecorded or WarehouseSyncPoint.GrantRemoved && Interlocked.Increment(ref crashedOnRemoval) == 1
                    ? throw new SimulatedCrash()
                    : Task.CompletedTask;
            await Assert.ThrowsAsync<SimulatedCrash>(() => f.Service(removalCrash).GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t"));
            Assert.NotNull(await f.GrantRows.Find(g => g.Id == old.Id).FirstOrDefaultAsync());              // precondition: not deleted yet

            var adminId = (await f.RoleAsync(_tenantA, "Admin"))!.Id;
            await Assert.ThrowsAsync<SimulatedCrash>(() => f.Service(CrashAt(WarehouseSyncPoint.GrantInserted, adminId)).GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t"));
            Assert.Equal(20, (await f.RowsAsync(_tenantA, "Admin")).Count);
            Assert.Empty(await f.AuditAsync(_tenantA, "role_permission_granted").ContinueWith(t => t.Result.Where(r => !Late(r)).ToList()));

            await f.Service().GrantModuleWithKeysAsync(_tenantA, Depot, Fixture20, "t");

            Assert.Null(await f.GrantRows.Find(g => g.Id == old.Id).FirstOrDefaultAsync());
            Assert.Equal(PutawayPickingPackingAuditIds.Revoked(old.Id, old.AssignedAt, 0), Assert.Single(await f.AuditAsync(_tenantA, "role_permission_revoked")).Id);
            foreach (var role in AllRoles)
                foreach (var grant in await f.RowsAsync(_tenantA, role))
                    Assert.Single(await f.AuditRows.Find(r => r.Id == PutawayPickingPackingAuditIds.Granted(grant.Id, grant.AssignedAt)).ToListAsync());
            Assert.Equal(20, (await f.AuditAsync(_tenantA, "role_permission_granted")).Count(r => Late(r) && JsonDocument.Parse(r.Metadata).RootElement.GetProperty("roleName").GetString() == "Admin"));
        }
        finally
        {
            await CleanupAsync(f);
        }
    }
}
