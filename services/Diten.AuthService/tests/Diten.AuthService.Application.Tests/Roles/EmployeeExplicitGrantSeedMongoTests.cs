using System.Reflection;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Features.Roles.Commands;
using Diten.AuthService.Application.Features.Roles.Handlers.CommandHandlers;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Repositories;
using Diten.AuthService.Persistence.Seed;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0018-FU36 DL-1 (AC-8, AC-5 (iii)) on a REAL Mongo — the acceptance host's own ephemeral mongod, never the application
/// port. AC-8: the PRODUCTION <see cref="DataSeeder.SeedAsync(IMongoDatabase, Microsoft.Extensions.Logging.ILogger?)"/> puts the
/// three MOD-0251 keys into the catalog of a fresh and of an existing database and gives them to NO role of any tenant.
/// The seed swallows an exception of its own steps, so before every later start-up an ordinary MOD-0251 row of the Admin is taken
/// away: its return proves that the role steps of THAT start-up really ran. The filter of the seed's module assignment is measured
/// on its own as well (the seed's lists carry none of the three keys, so a start-up alone cannot show it).
/// AC-5 (iii): the production repositories and handler refuse a role of another tenant (404) and write nothing.
/// The seed tests use their own fixed databases (dropped first); the cross-tenant test uses the host's seeded database with fresh
/// tenant ids.
/// </summary>
[Trait("Category", "Mongo")]
public sealed class EmployeeExplicitGrantSeedMongoTests : IClassFixture<AccountKindAcceptance.AuthTestHost>
{
    private const string LinkAccountKey = "mod0251.employee.link-account";
    private const string ViewKey = "mod0251.employee.view";
    private const string CustomRoleName = "HR Specialist";
    private static readonly string[] ThreeKeys =
        ["mod0251.employee.cancel-any-draft", LinkAccountKey, "mod0251.employee.read-tenant-wide"];

    private static readonly Guid SeedTenantId = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly string[] SeedRoles = ["SuperAdmin", "Admin", "Viewer"];
    private static readonly string[] SecondTenantRoles = ["Admin", "Viewer", CustomRoleName];

    private readonly AccountKindAcceptance.AuthTestHost _host;

    public EmployeeExplicitGrantSeedMongoTests(AccountKindAcceptance.AuthTestHost host) => _host = host;

    // ── AC-8: the seed ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_seed_adds_the_three_catalog_rows_and_changes_no_role_of_either_tenant()
    {
        var w = await SeededWorldAsync("diten_auth_itest_fu36_roles");

        // (i) after the first start-up: no role of either tenant holds one of the three keys …
        Assert.Equal(ThreeKeys, (await w.ThreeRowsAsync()).Select(p => p.Key));
        await w.AssertNoRoleHoldsTheKeysAsync(SeedTenantId, SeedRoles);
        await w.AssertNoRoleHoldsTheKeysAsync(w.SecondTenant, SecondTenantRoles);
        // … while the seed's MOD-0251 assignment did run: 14 mod0251.* keys + the two platform integration keys for the Admin.
        var adminRows = await w.SeedModuleRowsAsync("Admin");
        Assert.Equal(16, adminRows.Count);
        Assert.Equal(14, adminRows.Count(p => p.Module == "mod0251"));
        var viewerRows = await w.SeedModuleRowsAsync("Viewer");
        Assert.Equal(3, viewerRows.Count);
        Assert.Equal(3, viewerRows.Count(p => p.Module == "mod0251"));

        // (ii) an existing database whose catalog predates the three keys
        var before = await w.GrantSetsAsync();
        await w.DeleteTheThreeRowsAsync();
        Assert.Empty(await w.ThreeRowsAsync());

        await w.StartUpAgainAsync();

        var rows = await w.ThreeRowsAsync();
        Assert.Equal(ThreeKeys, rows.Select(p => p.Key)); // back, once each
        Assert.All(rows, p => Assert.True(p.IsSystem));
        Assert.All(rows, p => Assert.Equal(PermissionScope.Tenant, p.Scope));
        AssertSameSets(before, await w.GrantSetsAsync());

        // (iii) the next start-up writes nothing (but the ordinary row taken away before it)
        var permissions = await w.Permissions.CountDocumentsAsync(_ => true);
        var grants = await w.Grants.CountDocumentsAsync(_ => true);

        await w.StartUpAgainAsync();

        Assert.Equal(permissions, await w.Permissions.CountDocumentsAsync(_ => true));
        Assert.Equal(grants, await w.Grants.CountDocumentsAsync(_ => true));
        AssertSameSets(before, await w.GrantSetsAsync());
    }

    [Fact]
    public async Task No_start_up_leaves_an_automatic_grant_of_a_key_anywhere_in_the_database()
    {
        // (iv) every tenant, every role, by permission id — the ids of the rows deleted in between stay in the query
        var w = await SeededWorldAsync("diten_auth_itest_fu36_whole");
        await w.AssertNoAutomaticGrantAsync("first start-up");

        await w.DeleteTheThreeRowsAsync();
        await w.StartUpAgainAsync();
        await w.AssertNoAutomaticGrantAsync("second start-up");

        await w.StartUpAgainAsync();
        await w.AssertNoAutomaticGrantAsync("third start-up");
    }

    /// <summary>
    /// The filter of the seeder's private module assignment, called as the seed calls it but with a list that DOES carry the three
    /// keys beside an ordinary one: only the ordinary key becomes a Module row.
    /// </summary>
    [Fact]
    public async Task The_seeds_module_assignment_skips_the_keys_even_when_its_list_carries_them()
    {
        var w = new World(await FreshDatabaseAsync("diten_auth_itest_fu36_filter"));
        var admin = new Role("Admin", "Administrator", null, SeedTenantId);
        string[] listed = [.. ThreeKeys, ViewKey];
        var catalog = DataSeeder.BuildCanonicalPermissions().Where(p => listed.Contains(p.Key)).ToList();
        Assert.Equal(listed.Order(StringComparer.Ordinal), catalog.Select(p => p.Key).Order(StringComparer.Ordinal));
        var assign = typeof(DataSeeder).GetMethod("AssignModuleGrantsAsync", BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException("DataSeeder.AssignModuleGrantsAsync not found.");

        await (Task)assign.Invoke(null, [w.Grants, admin, catalog, new HashSet<string>(listed, StringComparer.OrdinalIgnoreCase), "mod0251"])!;

        var written = (await w.Grants.Find(_ => true).ToListAsync())
            .Select(g => (catalog.Single(p => p.Id == g.PermissionId).Key, g.RoleId, g.GrantSource, g.SourceModuleCode));
        Assert.Equal([(ViewKey, admin.Id, GrantSource.Module, "mod0251")], written);
    }

    // ── AC-5 (iii): an explicit assignment across tenants ──────────────────────────────────────────────

    [Fact]
    public async Task Assigning_the_key_to_a_role_of_another_tenant_is_404_and_writes_nothing()
    {
        var database = _host.Database;
        var (caller, other) = (Guid.NewGuid(), Guid.NewGuid());
        var foreignRole = await CustomRoleAsync(database, other);
        var view = await PermissionAsync(database, ViewKey);
        var grants = database.GetCollection<RolePermission>("rolePermissions");
        await grants.InsertOneAsync(RolePermission.ManualGrant(foreignRole.Id, view.Id, other, "itest"));
        var recordsBefore = await GrantRecordsAsync(database);

        var result = await AssignLinkAccountAsync(database, caller, foreignRole.Id);

        Assert.Equal(404, result.StatusCode);
        Assert.Contains(result.ErrorCodes, e => e.Code == RoleErrorCodes.NotFound);
        var held = Assert.Single(await grants.Find(g => g.RoleId == foreignRole.Id).ToListAsync()); // by role id, whatever tenant a row names
        Assert.Equal(view.Id, held.PermissionId);
        Assert.Equal(recordsBefore, await GrantRecordsAsync(database));
    }

    /// <summary>The control of the 404 above: the same production chain, the caller's own role.</summary>
    [Fact]
    public async Task Assigning_the_key_to_a_role_of_the_callers_own_tenant_is_204_with_one_row_and_one_record()
    {
        var database = _host.Database;
        var caller = Guid.NewGuid();
        var ownRole = await CustomRoleAsync(database, caller);
        var recordsBefore = await GrantRecordsAsync(database);

        var result = await AssignLinkAccountAsync(database, caller, ownRole.Id);

        Assert.Equal(204, result.StatusCode);
        var row = Assert.Single(await database.GetCollection<RolePermission>("rolePermissions").Find(g => g.RoleId == ownRole.Id).ToListAsync());
        Assert.Equal((await PermissionAsync(database, LinkAccountKey)).Id, row.PermissionId);
        Assert.Equal((caller, GrantSource.Manual), (row.TenantId, row.GrantSource));
        Assert.Equal(recordsBefore + 1, await GrantRecordsAsync(database));
    }

    // ── plumbing ───────────────────────────────────────────────────────────────────────────────────────

    private static async Task<Response<NoContent>> AssignLinkAccountAsync(IMongoDatabase database, Guid caller, Guid roleId)
    {
        var tenant = new TenantContext();
        tenant.SetTenant(caller);
        var handler = new AssignPermissionCommandHandler(
            new RoleRepository(database, tenant),
            new PermissionRepository(database),
            new RolePermissionRepository(database, tenant),
            new RoleAssignmentVersionRepository(database),
            tenant,
            AuthSyncTestAudit.Recorder(database),
            new Person(Guid.NewGuid()));
        var key = await PermissionAsync(database, LinkAccountKey);
        return await handler.Handle(new AssignPermissionCommand(roleId, key.Id), CancellationToken.None);
    }

    private static async Task<Role> CustomRoleAsync(IMongoDatabase database, Guid tenant)
    {
        var role = new Role(CustomRoleName, CustomRoleName, null, tenant);
        await database.GetCollection<Role>("roles").InsertOneAsync(role);
        return role;
    }

    private static Task<Permission> PermissionAsync(IMongoDatabase database, string key)
        => database.GetCollection<Permission>("permissions").Find(p => p.Key == key).SingleAsync();

    private static Task<long> GrantRecordsAsync(IMongoDatabase database)
        => database.GetCollection<AuthAuditLog>("authAuditLogs").CountDocumentsAsync(a => a.EventName == RoleAuditEvents.PermissionGranted);

    /// <summary>
    /// A fresh database with a second tenant (Admin, Viewer and a custom role, no grants) BEFORE the first start-up. Permission ids
    /// are minted by the seed, so the second tenant's grants are written after it, with the ids of the real catalog: the default
    /// template for Admin / Viewer, one Manual grant for the custom role.
    /// </summary>
    private async Task<World> SeededWorldAsync(string name)
    {
        var w = new World(await FreshDatabaseAsync(name));
        var roles = SecondTenantRoles.Select(r => new Role(r, r, null, w.SecondTenant)).ToList();
        foreach (var role in roles.Where(r => r.Name != CustomRoleName)) role.MarkAsSystem();
        await w.Roles.InsertManyAsync(roles);

        await DataSeeder.SeedAsync(w.Database);

        var catalog = await w.Permissions.Find(_ => true).ToListAsync();
        foreach (var role in roles)
        {
            var held = (await w.Grants.Find(g => g.RoleId == role.Id).ToListAsync()).Select(g => g.PermissionId).ToHashSet();
            List<RolePermission> rows = role.Name == CustomRoleName
                ? [RolePermission.ManualGrant(role.Id, catalog.Single(p => p.Key == ViewKey).Id, w.SecondTenant, "itest")]
                : DefaultRolePermissionTemplate.SelectFor(role.Name, catalog)
                    .Where(p => !held.Contains(p.Id)) // the Admin already has its self-service keys from the seed
                    .Select(p => RolePermission.SystemGrant(role.Id, p.Id, w.SecondTenant, "itest")).ToList();
            Assert.NotEmpty(rows);
            await w.Grants.InsertManyAsync(rows);
        }

        return w;
    }

    private async Task<IMongoDatabase> FreshDatabaseAsync(string name)
    {
        var client = new MongoClient(_host.ConnectionString);
        await client.DropDatabaseAsync(name);
        return client.GetDatabase(name);
    }

    private static void AssertSameSets(IReadOnlyDictionary<string, string> before, IReadOnlyDictionary<string, string> after)
    {
        Assert.Equal(before.Keys.Order(StringComparer.Ordinal), after.Keys.Order(StringComparer.Ordinal));
        Assert.All(before, role => Assert.Equal(role.Value, after[role.Key]));
    }

    private sealed class World(IMongoDatabase database)
    {
        private readonly HashSet<Guid> _threeIds = [];

        public Guid SecondTenant { get; } = Guid.NewGuid();
        public IMongoDatabase Database { get; } = database;
        public IMongoCollection<Role> Roles => Database.GetCollection<Role>("roles");
        public IMongoCollection<Permission> Permissions => Database.GetCollection<Permission>("permissions");
        public IMongoCollection<RolePermission> Grants => Database.GetCollection<RolePermission>("rolePermissions");

        /// <summary>The catalog rows of the three keys, sorted by key. Their ids are remembered: a deleted row's id stays in the
        /// whole-database query of <see cref="AssertNoAutomaticGrantAsync"/>.</summary>
        public async Task<List<Permission>> ThreeRowsAsync()
        {
            var rows = await Permissions.Find(Builders<Permission>.Filter.In(p => p.Key, ThreeKeys)).ToListAsync();
            _threeIds.UnionWith(rows.Select(p => p.Id));
            return rows.OrderBy(p => p.Key, StringComparer.Ordinal).ToList();
        }

        public async Task DeleteTheThreeRowsAsync()
        {
            await ThreeRowsAsync();
            await Permissions.DeleteManyAsync(Builders<Permission>.Filter.In(p => p.Key, ThreeKeys));
        }

        /// <summary>
        /// A later start-up, with the proof that its role steps ran: the seed-tenant Admin's ordinary <c>mod0251.employee.view</c>
        /// Module row is removed first and must be back afterwards.
        /// </summary>
        public async Task StartUpAgainAsync()
        {
            var admin = await Roles.Find(r => r.TenantId == SeedTenantId && r.Name == "Admin").SingleAsync();
            var view = await Permissions.Find(p => p.Key == ViewKey).SingleAsync();
            var removed = await Grants.DeleteManyAsync(g => g.RoleId == admin.Id && g.PermissionId == view.Id);
            Assert.Equal(1, removed.DeletedCount);

            await DataSeeder.SeedAsync(Database);

            var back = Assert.Single(await Grants.Find(g => g.RoleId == admin.Id && g.PermissionId == view.Id).ToListAsync());
            Assert.Equal((GrantSource.Module, "mod0251"), (back.GrantSource, back.SourceModuleCode));
        }

        public async Task AssertNoRoleHoldsTheKeysAsync(Guid tenant, string[] roleNames)
        {
            var roles = await Roles.Find(r => r.TenantId == tenant).ToListAsync();
            Assert.Equal(roleNames.Order(StringComparer.Ordinal), roles.Select(r => r.Name).Order(StringComparer.Ordinal));
            var keys = (await ThreeRowsAsync()).ToDictionary(p => p.Id, p => p.Key);
            foreach (var role in roles)
            {
                Assert.Empty((await Grants.Find(g => g.RoleId == role.Id).ToListAsync())
                    .Where(g => keys.ContainsKey(g.PermissionId))
                    .Select(g => $"{role.Name}: {keys[g.PermissionId]} ({g.GrantSource})"));
            }
        }

        /// <summary>The permissions of a seed-tenant role's <c>Module</c> grants whose source is the seed's MOD-0251 assignment.</summary>
        public async Task<List<Permission>> SeedModuleRowsAsync(string roleName)
        {
            var role = await Roles.Find(r => r.TenantId == SeedTenantId && r.Name == roleName).SingleAsync();
            var rows = await Grants.Find(g => g.RoleId == role.Id && g.GrantSource == GrantSource.Module && g.SourceModuleCode == "mod0251").ToListAsync();
            var catalog = (await Permissions.Find(_ => true).ToListAsync()).ToDictionary(p => p.Id);
            return rows.Select(g => catalog[g.PermissionId]).ToList();
        }

        /// <summary>"tenant role-id role-name" → the sorted permission ids, for every role of every tenant.</summary>
        public async Task<IReadOnlyDictionary<string, string>> GrantSetsAsync()
        {
            var grants = (await Grants.Find(_ => true).ToListAsync()).ToLookup(g => g.RoleId, g => g.PermissionId);
            return (await Roles.Find(_ => true).ToListAsync())
                .ToDictionary(r => $"{r.TenantId} {r.Id} {r.Name}", r => string.Join('\n', grants[r.Id].Order()));
        }

        public async Task AssertNoAutomaticGrantAsync(string when)
        {
            Assert.Equal(3, (await ThreeRowsAsync()).Count);
            var automatic = await Grants.Find(Builders<RolePermission>.Filter.In(g => g.PermissionId, _threeIds)
                                              & Builders<RolePermission>.Filter.Ne(g => g.GrantSource, GrantSource.Manual)).ToListAsync();
            Assert.True(automatic.Count == 0,
                $"{when}: automatic grant(s) of an explicit-grant-only key: "
                + string.Join("; ", automatic.Select(g => $"tenant {g.TenantId}, role {g.RoleId}, permission {g.PermissionId}, {g.GrantSource}")));
        }
    }

    private sealed class Person(Guid id) : ICurrentUserAccessor
    {
        public Guid? UserId => id;
    }
}
