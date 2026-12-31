using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.Features.Roles.Commands;
using Diten.AuthService.Application.Features.Roles.Handlers.CommandHandlers;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// MOD-0360-FU01 DL-2.0 (AC-28 (a)…(d); Auth owner decision 2026-11-24) — the two supplier-portal keys belong to a
/// supplier's own user, so no automatic pathway hands them to an internal role: not the default role template (a), not
/// the SuperAdmin full-catalog grant (b), not the module-entitlement sync (c). A person's explicit assignment still
/// grants them (d). Every test calls the PRODUCTION class of its pathway over hand-written repositories, so each of the
/// three filters is measured on its own. The keys are written out on purpose: the test holds the exact names, not the
/// constants that could drift with them. In (a) and (c) the keys sit under a module the automatic pathway DOES reach,
/// beside an ordinary read key that arrives, so the exclusion is not vacuous.
/// </summary>
public sealed class SupplierPortalExplicitGrantPermissionTests
{
    private const string ReadKey = "supplychain.supplier-portal.read";
    private const string SubmitKey = "supplychain.supplier-portal.submit";
    private const string SiblingKey = "supplychain.supplier-notices.read";

    // (a) "access-governance" is in DefaultRolePermissionTemplate.AdminModules; (c) "legal-entity" is a module the
    // entitlement sync grants (the precedent of EntitlementPermissionSyncServiceTests).
    private const string AdminReachableModule = "access-governance";
    private const string GrantableModule = "legal-entity";

    private static readonly Guid TenantId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid ActorId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

    private static Permission Portal(string action, string module) => new(
        "supplychain", "supplier-portal", action, "Supplier Portal " + action, null,
        moduleOverride: module, scope: PermissionScope.Tenant);

    private static Permission Sibling(string module) => new(
        "supplychain", "supplier-notices", "read", "Read Supplier Notices", null,
        moduleOverride: module, scope: PermissionScope.Tenant);

    private static List<Permission> Catalog(string module)
    {
        var catalog = new List<Permission> { Portal("read", module), Portal("submit", module), Sibling(module) };
        Assert.Equal(new[] { ReadKey, SubmitKey, SiblingKey }, catalog.Select(p => p.Key));
        return catalog;
    }

    // ── the set ──

    [Fact]
    public void The_two_keys_are_in_the_explicit_grant_set_by_their_exact_names()
    {
        Assert.Equal(ReadKey, ExplicitGrantOnlyPermissions.SupplierPortalRead);
        Assert.Equal(SubmitKey, ExplicitGrantOnlyPermissions.SupplierPortalSubmit);

        Assert.Contains(ReadKey, ExplicitGrantOnlyPermissions.Keys);
        Assert.Contains(SubmitKey, ExplicitGrantOnlyPermissions.Keys);
        Assert.Contains("SUPPLYCHAIN.SUPPLIER-PORTAL.READ", ExplicitGrantOnlyPermissions.Keys); // case-insensitive, like the catalog
        Assert.Contains("SupplyChain.Supplier-Portal.Submit", ExplicitGrantOnlyPermissions.Keys);
        Assert.DoesNotContain(SiblingKey, ExplicitGrantOnlyPermissions.Keys);
        // MOD-0018-FU36 DL-1: 17 → 20, the three mod0251.employee keys.
        Assert.Equal(20, ExplicitGrantOnlyPermissions.Keys.Count);
    }

    // ── (a) default role template ──

    [Theory]
    [InlineData(ReadKey)]
    [InlineData(SubmitKey)]
    public void A_default_role_template_never_selects_a_supplier_portal_key(string portalKey)
    {
        var catalog = Catalog(AdminReachableModule);

        var superAdminKeys = TemplateKeys(DefaultRolePermissionTemplate.SuperAdminRole, catalog);
        var adminKeys = TemplateKeys(DefaultRolePermissionTemplate.AdminRole, catalog);
        var viewerKeys = TemplateKeys(DefaultRolePermissionTemplate.ViewerRole, catalog);

        Assert.DoesNotContain(portalKey, superAdminKeys);
        Assert.DoesNotContain(portalKey, adminKeys);
        Assert.DoesNotContain(portalKey, viewerKeys);
        Assert.Contains(SiblingKey, superAdminKeys); // ordinary key: full catalog
        Assert.Contains(SiblingKey, adminKeys);      // ordinary key: Admin breadth clause
        Assert.Contains(SiblingKey, viewerKeys);     // ordinary read: Viewer read clause
    }

    private static List<string> TemplateKeys(string role, IEnumerable<Permission> catalog)
        => DefaultRolePermissionTemplate.SelectFor(role, catalog).Select(p => p.Key).ToList();

    // ── (b) SuperAdmin full-catalog grant ──

    [Fact]
    public async Task The_full_catalog_grant_writes_no_row_for_a_supplier_portal_key()
    {
        var superAdmin = new Role("SuperAdmin", "Super Administrator", null, Guid.NewGuid());
        var grants = new RecordingRolePermissionRepository();
        var service = new FullCatalogPermissionGrantService(
            new SingleRoleRepository(superAdmin), grants, NullLogger<FullCatalogPermissionGrantService>.Instance);
        var catalog = Catalog(AdminReachableModule);

        foreach (var permission in catalog)
        {
            await service.GrantToFullCatalogRolesAsync(permission, CancellationToken.None);
        }

        // The ordinary sibling arrives (the path works); neither portal key does.
        var row = Assert.Single(grants.Rows);
        Assert.Equal(superAdmin.Id, row.RoleId);
        Assert.Equal(catalog.Single(p => p.Key == SiblingKey).Id, row.PermissionId);
        Assert.Equal(GrantSource.System, row.GrantSource);
    }

    // ── (c) module-entitlement sync ──

    [Fact]
    public async Task The_entitlement_sync_gives_Admin_and_Viewer_the_sibling_but_no_supplier_portal_key()
    {
        var catalog = Catalog(GrantableModule);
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

        await service.GrantModuleAsync(TenantId, GrantableModule, "entitlement-sync", CancellationToken.None);

        var adminKeys = grants.KeysFor(admin.Id, catalog);
        var viewerKeys = grants.KeysFor(viewer.Id, catalog);
        Assert.DoesNotContain(ReadKey, adminKeys);
        Assert.DoesNotContain(SubmitKey, adminKeys);
        Assert.DoesNotContain(ReadKey, viewerKeys);
        Assert.DoesNotContain(SubmitKey, viewerKeys);
        Assert.Equal(new[] { SiblingKey }, adminKeys);  // the sibling arrives: the sync ran
        Assert.Equal(new[] { SiblingKey }, viewerKeys);
        Assert.All(grants.Rows, row => Assert.Equal(GrantSource.Module, row.GrantSource));
    }

    // ── (d) a person's explicit assignment ──

    [Theory]
    [InlineData("read", ReadKey)]
    [InlineData("submit", SubmitKey)]
    public async Task A_person_can_still_assign_a_supplier_portal_key_to_a_role(string action, string expectedKey)
    {
        var permission = Portal(action, AdminReachableModule);
        Assert.Equal(expectedKey, permission.Key);
        var role = new Role("supplier-user", "Supplier User", null, TenantId);
        var grants = new RecordingRolePermissionRepository();
        var version = new FakeRoleAssignmentVersionService();
        var handler = new AssignPermissionCommandHandler(
            new SingleRoleRepository(role),
            new CatalogPermissionRepository([permission]),
            grants,
            version,
            new FixedTenantContext(TenantId),
            RoleAuditForTests.Over(new NoOpRbacAuditRecorder()),
            new FixedCurrentUser(ActorId));

        var result = await handler.Handle(new AssignPermissionCommand(role.Id, permission.Id), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(204, result.StatusCode);
        var row = Assert.Single(grants.Rows);
        Assert.Equal(role.Id, row.RoleId);
        Assert.Equal(permission.Id, row.PermissionId);
        Assert.Equal(TenantId, row.TenantId);
        Assert.Equal(GrantSource.Manual, row.GrantSource);
        Assert.Equal(ActorId.ToString(), row.AssignedBy);
        Assert.Equal(1, version.IncrementCount);
    }

    private static Role SystemRole(string name)
    {
        var role = new Role(name, name, null, TenantId);
        role.MarkAsSystem();
        return role;
    }

    // ── Hand-written fakes (codebase convention: no Moq) ──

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

    private sealed class NoOpRbacAuditRecorder : IRbacAuditRecorder
    {
        public Task RecordAsync(string eventName, Guid tenantId, object metadata, CancellationToken ct = default) => Task.CompletedTask;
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
