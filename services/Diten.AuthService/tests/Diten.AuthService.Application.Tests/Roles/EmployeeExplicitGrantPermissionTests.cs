using System.Reflection;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Features.Roles.Commands;
using Diten.AuthService.Application.Features.Roles.Handlers.CommandHandlers;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Seed;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0018-FU36 DL-1 (AC-1…AC-5 (i), (ii)) — the three MOD-0251 keys are given by a person only: not by the default role
/// template (AC-2), not by the SuperAdmin full-catalog grant (AC-3), not by the module-entitlement sync (AC-4). A person's
/// explicit assignment still grants them, once, with exactly one audit record (AC-5). Every test calls the PRODUCTION class of
/// its pathway over hand-written repositories. The keys are written out on purpose: the test holds the exact names, not the
/// constants that could drift with them. The cross-tenant assignment (AC-5 (iii)) is measured on a real Mongo in
/// <see cref="EmployeeExplicitGrantSeedMongoTests"/>, because the role repository here does not read the tenant.
/// </summary>
public sealed class EmployeeExplicitGrantPermissionTests
{
    private const string TenantWideKey = "mod0251.employee.read-tenant-wide";
    private const string CancelAnyKey = "mod0251.employee.cancel-any-draft";
    private const string LinkAccountKey = "mod0251.employee.link-account";
    private const string ViewKey = "mod0251.employee.view";
    private const string CreateDraftKey = "mod0251.employee.create_draft";
    private const string OrdinaryReadKey = "mod0251.employee-types.read";

    // In DefaultRolePermissionTemplate.AdminModules: the Admin breadth clause reaches it, so the exclusion is not vacuous.
    private const string AdminReachableModule = "access-governance";

    private static readonly Guid TenantId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid ActorId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    public static TheoryData<string> ThreeKeys => new() { TenantWideKey, CancelAnyKey, LinkAccountKey };

    private static Permission Employee(string action, string? module = null) => new(
        "mod0251", "employee", action, "Employee " + action, null, moduleOverride: module, scope: PermissionScope.Tenant);

    private static Permission ByKey(string key, string? module = null) => Employee(key["mod0251.employee.".Length..], module);

    private static Permission OrdinaryRead(string module) => new(
        "mod0251", "employee-types", "read", "Read Employee Types", null, moduleOverride: module, scope: PermissionScope.Tenant);

    private static List<Permission> Catalog(string module)
    {
        var catalog = new List<Permission>
        {
            ByKey(TenantWideKey, module), ByKey(CancelAnyKey, module), ByKey(LinkAccountKey, module), OrdinaryRead(module)
        };
        Assert.Equal(new[] { TenantWideKey, CancelAnyKey, LinkAccountKey, OrdinaryReadKey }, catalog.Select(p => p.Key));
        return catalog;
    }

    // ── AC-1: the set ──

    [Theory]
    [InlineData("EmployeeReadTenantWide", TenantWideKey)]
    [InlineData("EmployeeCancelAnyDraft", CancelAnyKey)]
    [InlineData("EmployeeLinkAccount", LinkAccountKey)]
    public void The_constant_carries_its_exact_name_and_key(string constant, string key)
    {
        var field = typeof(ExplicitGrantOnlyPermissions).GetField(constant, BindingFlags.Public | BindingFlags.Static);

        Assert.True(field is { IsLiteral: true }, $"ExplicitGrantOnlyPermissions.{constant} is missing.");
        Assert.Equal(key, field!.GetRawConstantValue());
    }

    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public void The_key_is_in_the_explicit_grant_set_in_any_casing(string key)
    {
        Assert.Contains(key, ExplicitGrantOnlyPermissions.Keys);
        Assert.Contains(key.ToUpperInvariant(), ExplicitGrantOnlyPermissions.Keys); // case-insensitive, like the catalog
    }

    [Fact]
    public void The_set_grew_by_exactly_the_three_keys()
        => Assert.Equal(17 + 3, ExplicitGrantOnlyPermissions.Keys.Count);

    [Theory]
    [InlineData(ViewKey)]
    [InlineData("mod0251.employee.search")]
    [InlineData("mod0251.employee.approve")]
    [InlineData("mod0251.employee.change_status")]
    [InlineData(CreateDraftKey)]
    public void An_ordinary_employee_key_is_not_in_the_set(string sibling)
        => Assert.DoesNotContain(sibling, ExplicitGrantOnlyPermissions.Keys);

    // ── AC-2: the default role template ──

    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public void The_template_gives_the_key_to_neither_SuperAdmin_nor_Admin(string key)
    {
        var catalog = Catalog(AdminReachableModule);

        var superAdminKeys = TemplateKeys(DefaultRolePermissionTemplate.SuperAdminRole, catalog);
        var adminKeys = TemplateKeys(DefaultRolePermissionTemplate.AdminRole, catalog);

        Assert.DoesNotContain(key, superAdminKeys);
        Assert.DoesNotContain(key, adminKeys);
        Assert.Contains(OrdinaryReadKey, superAdminKeys); // ordinary key: full catalog
        Assert.Contains(OrdinaryReadKey, adminKeys);      // ordinary key: Admin breadth clause
    }

    /// <summary>
    /// This case guards the template's own Viewer clause, NOT the explicit-grant list: the three actions are not "read", so the
    /// Viewer would not receive them without the list either. The list is guarded by the SuperAdmin / Admin case above.
    /// </summary>
    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public void The_template_gives_the_key_to_no_Viewer(string key)
    {
        var viewerKeys = TemplateKeys(DefaultRolePermissionTemplate.ViewerRole, Catalog(AdminReachableModule));

        Assert.DoesNotContain(key, viewerKeys);
        Assert.Contains(OrdinaryReadKey, viewerKeys);
    }

    [Theory]
    [InlineData(DefaultRolePermissionTemplate.SuperAdminRole)]
    [InlineData(DefaultRolePermissionTemplate.AdminRole)]
    [InlineData(DefaultRolePermissionTemplate.ViewerRole)]
    public void No_default_role_gets_a_key_from_the_production_seed_catalog(string role)
    {
        var catalog = DataSeeder.BuildCanonicalPermissions();
        string[] keys = [TenantWideKey, CancelAnyKey, LinkAccountKey];
        Assert.Equal(keys.Length, catalog.Count(p => keys.Contains(p.Key))); // they are there to be selected

        Assert.Empty(TemplateKeys(role, catalog).Intersect(keys));
    }

    private static List<string> TemplateKeys(string role, IEnumerable<Permission> catalog)
        => DefaultRolePermissionTemplate.SelectFor(role, catalog).Select(p => p.Key).ToList();

    // ── AC-3: the SuperAdmin full-catalog grant ──

    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public async Task The_full_catalog_grant_writes_a_row_for_the_sibling_but_none_for_the_key(string key)
    {
        var superAdmin = new Role("SuperAdmin", "Super Administrator", null, Guid.NewGuid());
        var grants = new RecordingRolePermissionRepository();
        var service = new FullCatalogPermissionGrantService(
            new SingleRoleRepository(superAdmin), grants, NullLogger<FullCatalogPermissionGrantService>.Instance);
        var explicitOnly = ByKey(key);
        var sibling = ByKey(ViewKey);

        await service.GrantToFullCatalogRolesAsync(explicitOnly, CancellationToken.None);
        await service.GrantToFullCatalogRolesAsync(sibling, CancellationToken.None);

        var row = Assert.Single(grants.Rows); // the ordinary sibling arrives (the path works); the key does not
        Assert.Equal(sibling.Id, row.PermissionId);
        Assert.Equal(superAdmin.Id, row.RoleId);
        Assert.Equal(GrantSource.System, row.GrantSource);
    }

    // ── AC-4: the module-entitlement sync ──

    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public async Task The_entitlement_sync_gives_Admin_the_siblings_but_not_the_key(string key)
    {
        var (adminKeys, _, grants) = await SyncEmployeeMasterAsync();

        Assert.DoesNotContain(key, adminKeys);
        Assert.Contains(ViewKey, adminKeys);        // the siblings arrive: the sync ran
        Assert.Contains(CreateDraftKey, adminKeys);
        Assert.All(grants.Rows, row => Assert.Equal(GrantSource.Module, row.GrantSource));
    }

    /// <summary>
    /// This case is vacuous for the explicit-grant list and says so: the sync gives the Viewer only permissions whose action is
    /// "read", and none of the three is. It measures that action rule; the list is guarded by the Admin case above.
    /// </summary>
    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public async Task The_entitlement_sync_gives_no_Viewer_the_key(string key)
    {
        var (_, viewerKeys, _) = await SyncEmployeeMasterAsync();

        Assert.DoesNotContain(key, viewerKeys);
    }

    private static async Task<(string[] Admin, string[] Viewer, RecordingRolePermissionRepository Grants)> SyncEmployeeMasterAsync()
    {
        string[] declared = [ViewKey, CreateDraftKey, TenantWideKey, CancelAnyKey, LinkAccountKey];
        var catalog = declared.Select(k => ByKey(k)).ToList();
        Assert.Equal(declared, catalog.Select(p => p.Key));
        var admin = SystemRole("Admin");
        var viewer = SystemRole("Viewer");
        var grants = new RecordingRolePermissionRepository();
        var service = new EntitlementPermissionSyncService(
            new CatalogPermissionRepository(catalog),
            new NamedRoleRepository(admin, viewer),
            grants,
            new PpmEntitlementPermissionPolicy(),
            WarehouseWorld.UnusedRoleAudit,
            WarehouseWorld.UnusedAuthAudit,
            NullLogger<EntitlementPermissionSyncService>.Instance);

        await service.GrantModuleWithKeysAsync(TenantId, "hcm-employee-master", declared, "entitlement-sync", CancellationToken.None);

        return (grants.KeysFor(admin.Id, catalog), grants.KeysFor(viewer.Id, catalog), grants);
    }

    // ── AC-5 (i), (ii): a person's explicit assignment ──

    [Theory]
    [MemberData(nameof(ThreeKeys))]
    public async Task A_person_assigns_the_key_once_and_exactly_one_audit_record_says_so(string key)
    {
        var permission = ByKey(key);
        var role = new Role("hr-specialist", "HR Specialist", null, TenantId);
        var grants = new RecordingRolePermissionRepository();
        var version = new FakeRoleAssignmentVersionService();
        var audit = new CapturingAudit();
        var handler = new AssignPermissionCommandHandler(
            new SingleRoleRepository(role),
            new CatalogPermissionRepository([permission]),
            grants,
            version,
            new FixedTenantContext(TenantId),
            RoleAuditForTests.Over(audit),
            new FixedCurrentUser(ActorId));
        var command = new AssignPermissionCommand(role.Id, permission.Id);

        var first = await handler.Handle(command, CancellationToken.None);

        Assert.True(first.IsSuccessful);
        Assert.Equal(204, first.StatusCode);
        var row = Assert.Single(grants.Rows);
        Assert.Equal((role.Id, permission.Id, TenantId), (row.RoleId, row.PermissionId, row.TenantId));
        Assert.Equal(GrantSource.Manual, row.GrantSource);
        Assert.Equal(ActorId.ToString(), row.AssignedBy);
        AssertOneGrantRecord(audit, key);

        var second = await handler.Handle(command, CancellationToken.None);

        Assert.Equal(409, second.StatusCode);
        Assert.Contains(second.ErrorCodes, e => e.Code == RoleErrorCodes.PermissionAlreadyGranted);
        Assert.Single(grants.Rows);
        Assert.Equal(1, version.IncrementCount);
        AssertOneGrantRecord(audit, key); // the refused repeat records nothing
    }

    private static void AssertOneGrantRecord(CapturingAudit audit, string key)
    {
        var (eventName, tenantId, metadata) = Assert.Single(audit.Records);
        Assert.Equal("role_permission_granted", eventName);
        Assert.Equal(TenantId, tenantId);
        Assert.Equal(key, Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(metadata)["permissionKey"]);
    }

    private static Role SystemRole(string name)
    {
        var role = new Role(name, name, null, TenantId);
        role.MarkAsSystem();
        return role;
    }

    // ── Hand-written fakes (codebase convention: no Moq) ──

    private sealed class CapturingAudit : IRbacAuditRecorder
    {
        public List<(string EventName, Guid TenantId, object Metadata)> Records { get; } = [];

        public Task RecordAsync(string eventName, Guid tenantId, object metadata, CancellationToken ct = default)
        {
            Records.Add((eventName, tenantId, metadata));
            return Task.CompletedTask;
        }
    }

    private sealed class SingleRoleRepository(Role role) : IRoleRepository
    {
        public Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct)
            => Task.FromResult(id == role.Id ? role : null);
        public Task<Role?> GetByNameAndTenantAsync(string name, Guid tenantId, CancellationToken ct)
            => Task.FromResult(string.Equals(name, role.Name, StringComparison.Ordinal) ? role : null);
        public Task<IEnumerable<Role>> GetAllByTenantAsync(Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> CreateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpsertSystemRoleAsync(string name, string displayName, string? description, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpdateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, Guid tenantId, string deletedBy, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class NamedRoleRepository(params Role[] roles) : IRoleRepository
    {
        public Task<Role?> GetByNameAndTenantAsync(string name, Guid tenantId, CancellationToken ct)
            => Task.FromResult(roles.SingleOrDefault(r => r.TenantId == tenantId && string.Equals(r.Name, name, StringComparison.Ordinal)));
        public Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<Role>> GetAllByTenantAsync(Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> CreateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpsertSystemRoleAsync(string name, string displayName, string? description, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpdateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, Guid tenantId, string deletedBy, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class CatalogPermissionRepository(List<Permission> catalog) : IPermissionRepository
    {
        public Task<IEnumerable<Permission>> GetAllAsync(CancellationToken ct) => Task.FromResult<IEnumerable<Permission>>(catalog);
        public Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(catalog.SingleOrDefault(p => p.Id == id));
        public Task<Permission?> GetByKeyAsync(string key, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission?> GetByKeyIncludingDeletedAsync(string key, CancellationToken ct) => throw new NotSupportedException();
        public Task ReactivateAsync(Guid id, string displayName, string? description, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<Permission>> GetByModuleAsync(string module, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission> CreateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task UpdateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class RecordingRolePermissionRepository : IRolePermissionRepository
    {
        public List<RolePermission> Rows { get; } = [];

        public string[] KeysFor(Guid roleId, List<Permission> catalog)
            => Rows.Where(rp => rp.RoleId == roleId).Select(rp => catalog.Single(p => p.Id == rp.PermissionId).Key).ToArray();

        public Task AssignAsync(RolePermission rolePermission, CancellationToken ct)
        {
            Rows.Add(rolePermission);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<RolePermission>> GetByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<RolePermission>>(Rows.Where(rp => rp.RoleId == roleId).ToList());
        public Task<IEnumerable<string>> GetPermissionsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetPermissionsByRolesAsync(List<Guid> roleIds, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task RevokeAsync(Guid roleId, Guid permissionId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task RemoveByIdAsync(Guid id, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<long> RemoveByPermissionIdAsync(Guid permissionId, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class FixedCurrentUser(Guid userId) : ICurrentUserAccessor
    {
        public Guid? UserId { get; } = userId;
    }

    private sealed class FixedTenantContext(Guid tenantId) : ITenantContext
    {
        public Guid TenantId { get; } = tenantId;
        public bool IsResolved => true;
        public bool IsPlatformContext => false;
        public Guid? TargetTenantId => null;
        public void SetTenant(Guid tenantId) => throw new NotSupportedException();
        public void SetPlatformContext(Guid targetTenantId) => throw new NotSupportedException();
    }
}
