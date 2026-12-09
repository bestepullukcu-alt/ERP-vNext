using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Diten.AuthService.Application.Common.Entitlements;

namespace Diten.AuthService.Application.Tests.Roles;

// S3 / AG-INFRA-COMPLETION — entitlement → role-permission sync. Implements the S2 revoke spec over
// the S1 grant-source fields. Hand-written fakes (codebase convention).
public sealed class EntitlementPermissionSyncServiceTests
{
    [Fact]
    public void OperationalPlanner_WhenApprovedShapeMatches_ProducesOnlyExactSixPlusOneWithoutMutatingSnapshot()
    {
        var (local, authority) = OperationalSnapshot();
        var before = local.Grants.Select(g => g.Id).ToArray();
        var operation = Guid.NewGuid(); var now = DateTimeOffset.UtcNow;
        var plan = EntitlementReconciliationPlanner.Build(local, authority, operation, new string('A', 64), new string('B', 64), new string('c', 40), now);
        Assert.Equal(6, plan.Rows.Count(r => r.Action == "add"));
        Assert.Equal(EntitlementReconciliationPlan.RemovedGrant, Assert.Single(plan.Rows, r => r.Action == "remove").GrantId);
        Assert.Equal(before, local.Grants.Select(g => g.Id));
        Assert.Equal(plan.Sha256(), EntitlementReconciliationPlanner.Build(local, authority, operation, new string('A', 64), new string('B', 64), new string('c', 40), now).Sha256());
        Assert.DoesNotContain(plan.Rows, row => row.PermissionKey == "mdm.gskus.retire" || row.PermissionKey.EndsWith(".recover", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("tenant")]
    [InlineData("operator")]
    [InlineData("keys")]
    [InlineData("existing-add")]
    [InlineData("missing-protected")]
    public void OperationalPlanner_WhenAuthorityOrAdditionalDriftChanges_RejectsRatherThanWidening(string drift)
    {
        var (local, authority) = OperationalSnapshot();
        if (drift == "tenant") authority = authority with { TenantActive = false };
        if (drift == "operator") authority = authority with { OperatorActive = false };
        if (drift == "keys") authority = new(authority.RequestedTenantId, authority.ModuleCode, "uri", "uri", "uri", authority.NormalizedOperatorEmail,
            true, true, authority.PermissionKeys.Skip(1).ToArray(), authority.Fingerprint);
        if (drift is "existing-add" or "missing-protected")
        {
            var grants = local.Grants.ToList();
            if (drift == "existing-add") grants.Add(RolePermission.ModuleGrant(local.Roles.Single(r => r.Name == "ProductDataSteward").Id,
                local.Permissions.Single(p => p.Key == "mdm.gskus.update").Id, local.TenantId, "test", EntitlementReconciliationPlan.Module));
            else grants.RemoveAt(0);
            local = new(local.TenantId, local.RoleAssignmentVersion, local.Permissions, local.Roles, grants, [], [], local.Operator, local.Fingerprint, local.QuiescenceFingerprint);
        }
        Assert.Throws<InvalidOperationException>(() => EntitlementReconciliationPlanner.Build(local, authority, Guid.NewGuid(), "a", "b", "c", DateTimeOffset.UtcNow));
    }

    internal static (EntitlementLocalSnapshot Local, EntitlementAuthoritySnapshot Authority) OperationalSnapshot()
    {
        var tenant = EntitlementReconciliationPlan.TargetTenant; var catalog = ProductIdentityLifecyclePermissionOnboardingMongoTests.Catalog();
        var roles = ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles.Select(d => { var role = new Role(d.RoleName, d.RoleName, null, tenant); role.MarkAsSystem(); return role; }).ToArray();
        var added = new[] { "mdm.gskus.request-correction", "mdm.gskus.update", "mdm.gskus.withdraw", "mdm.lskus.withdraw", "mdm.gskus.request-retirement", "mdm.lskus.request-retirement" };
        var grants = new List<RolePermission>();
        foreach (var definition in ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles)
            foreach (var key in definition.PermissionKeys.Where(key => !added.Contains(key)))
                grants.Add(RolePermission.ModuleGrant(roles.Single(r => r.Name == definition.RoleName).Id,
                    catalog.Single(p => p.Key == key).Id, tenant, "test", EntitlementReconciliationPlan.Module));
        grants.Add(new(roles.Single(r => r.Name == "ProductIdentityRetirementSteward").Id, catalog.Single(p => p.Key == "mdm.lskus.retire").Id,
            tenant, "test", GrantSource.Module, EntitlementReconciliationPlan.Module) { Id = EntitlementReconciliationPlan.RemovedGrant });
        var actor = new EntitlementOperatorSnapshot(Guid.NewGuid(), EntitlementReconciliationPlan.AdminTenant, "operator@example.test", true, "operator");
        var local = new EntitlementLocalSnapshot(tenant, 7, catalog, roles, grants, [], [], actor, "local", "quiet");
        var keys = catalog.Where(p => p.Module == EntitlementReconciliationPlan.Module || ProductIdentityLifecycleEntitlementGrantProfile.IsDeclaredCrossModuleDependencyKey(p.Key)).Select(p => p.Key).ToArray();
        return (local, new(tenant, EntitlementReconciliationPlan.Module, "uri", "uri", "uri", actor.NormalizedEmail, true, true, keys, "authority"));
    }
    private static readonly Guid TenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid TenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    private const string Actor = "entitlement-sync";

    // Catalog spanning two modules that SHARE one permission key shape (different modules, so distinct
    // Permission rows) is not needed; sharing across modules is modelled via two ModuleGrant rows for
    // the SAME permission id below.
    private static List<Permission> Catalog() =>
    [
        new("mdm", "legal-entities", "read", "Read Legal Entity", null, moduleOverride: "legal-entity"),
        new("mdm", "legal-entities", "create", "Create Legal Entity", null, moduleOverride: "legal-entity"),
        new("mdm", "legal-entities", "delete", "Delete Legal Entity", null, moduleOverride: "legal-entity"),
        new("platform", "tenants", "read", "Read Tenant", null)
    ];

    private static List<Permission> ProductItemSkuMasterCatalog() =>
    [
        new("mdm", "global-products", "read", "Read Global Products", null, moduleOverride: "product-item-sku-master"),
        new("mdm", "global-products", "create", "Create Global Products", null, moduleOverride: "product-item-sku-master"),
        .. ProductAbbreviationEntitlementGrantProfile.PermissionKeys
            .Select(key => new Permission(
                "mdm",
                "product-abbreviations",
                key[(key.LastIndexOf('.') + 1)..],
                key,
                null,
                moduleOverride: "product-item-sku-master"))
    ];

    [Fact]
    public async Task Grant_adds_module_permissions_admin_full_viewer_read_with_source_tag()
    {
        var (svc, roles, rolePerms, catalog) = Build();

        // FIX-RBAC-PERM-MODULE-ATTRIBUTION — the entitlement code is the manifest ModuleCode the catalog carries
        // ("legal-entity"), not the service namespace. "MDM" has resolved nothing since the manifest flip.
        await svc.GrantModuleAsync(TenantA, "LEGAL-ENTITY", Actor, CancellationToken.None);

        var adminId = roles.IdOf(TenantA, "Admin");
        var viewerId = roles.IdOf(TenantA, "Viewer");

        // Admin: all 3 mdm permissions; Viewer: only the read.
        Assert.Equal(
            new[] { "mdm.legal-entities.read", "mdm.legal-entities.create", "mdm.legal-entities.delete" }.OrderBy(k => k),
            rolePerms.KeysFor(adminId, catalog).OrderBy(k => k));
        Assert.Equal(new[] { "mdm.legal-entities.read" }, rolePerms.KeysFor(viewerId, catalog));

        // All written as Module grants tagged with the normalized module code; platform.* never added.
        Assert.All(rolePerms.Rows, rp => Assert.Equal(GrantSource.Module, rp.GrantSource));
        Assert.All(rolePerms.Rows, rp => Assert.Equal("legal-entity", rp.SourceModuleCode));
        Assert.DoesNotContain(rolePerms.Rows, rp => catalog.Single(p => p.Id == rp.PermissionId).Key.StartsWith("platform."));
    }

    // BL-412 — entitlement sync is system-initiated: every Module grant it writes carries the actor its caller passed
    // (the consumer's "entitlement-sync", provisioning's "tenant-provisioning"), never a person's id.
    [Fact]
    public async Task Module_grants_carry_the_sync_actor_never_a_person()
    {
        var (svc, _, rolePerms, _) = Build();

        await svc.GrantModuleAsync(TenantA, "LEGAL-ENTITY", Actor, CancellationToken.None);

        Assert.NotEmpty(rolePerms.Rows);
        Assert.All(rolePerms.Rows, rp => Assert.Equal(Actor, rp.AssignedBy));
        Assert.All(rolePerms.Rows, rp => Assert.Equal(Actor, rp.CreatedBy));
        Assert.All(rolePerms.Rows, rp => Assert.False(Guid.TryParse(rp.AssignedBy, out _), "a sync grant must not name a user id"));
    }

    // BL-412 — the second Module-grant write site (the product-abbreviation profile reconcile, incl. its dedicated
    // roles) carries the same sync actor.
    [Fact]
    public async Task Product_abbreviation_profile_grants_carry_the_sync_actor_never_a_person()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, _, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor);

        Assert.NotEmpty(rolePerms.Rows);
        Assert.All(rolePerms.Rows, rp => Assert.Equal(Actor, rp.AssignedBy));
        Assert.All(rolePerms.Rows, rp => Assert.Equal(Actor, rp.CreatedBy));
    }

    [Fact]
    public async Task Disable_removes_only_that_modules_grants_and_preserves_system_and_manual()
    {
        var (svc, roles, rolePerms, _) = Build();
        var adminId = roles.IdOf(TenantA, "Admin");
        var mdmRead = CatalogPermissionId("mdm.legal-entities.read");

        // Pre-existing baseline (System) + operator (Manual) grants on the SAME permission key the module also grants.
        rolePerms.Seed(RolePermission.SystemGrant(adminId, mdmRead, TenantA, "system"));
        rolePerms.Seed(RolePermission.ManualGrant(adminId, mdmRead, TenantA, "operator"));

        await svc.GrantModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);
        await svc.RevokeModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);

        var remaining = rolePerms.Rows.Where(rp => rp.RoleId == adminId).ToList();
        Assert.Contains(remaining, rp => rp.GrantSource == GrantSource.System);
        Assert.Contains(remaining, rp => rp.GrantSource == GrantSource.Manual);
        Assert.DoesNotContain(remaining, rp => rp.GrantSource == GrantSource.Module);
    }

    [Fact]
    public async Task Shared_permission_survives_until_the_last_entitlement_is_removed()
    {
        // Two modules ("mdm" and "bank") both granting the same permission row to Admin is simulated by
        // granting "mdm" then seeding a second Module grant from "bank" on one of mdm's permissions.
        var (svc, roles, rolePerms, _) = Build();
        var adminId = roles.IdOf(TenantA, "Admin");
        var mdmRead = CatalogPermissionId("mdm.legal-entities.read");

        await svc.GrantModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, mdmRead, TenantA, Actor, "bank")); // shared via another module

        await svc.RevokeModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);

        var rowsForRead = rolePerms.Rows.Where(rp => rp.RoleId == adminId && rp.PermissionId == mdmRead).ToList();
        Assert.Single(rowsForRead);                              // the mdm row is gone…
        Assert.Equal("bank", rowsForRead[0].SourceModuleCode);   // …the bank row keeps the permission effective
    }

    [Fact]
    public async Task Grant_is_idempotent_no_duplicate_module_grants_on_redelivery()
    {
        var (svc, _, rolePerms, _) = Build();

        await svc.GrantModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);
        var afterFirst = rolePerms.Rows.Count;
        await svc.GrantModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);

        Assert.Equal(afterFirst, rolePerms.Rows.Count);
    }

    [Fact]
    public async Task Disable_is_idempotent_when_nothing_to_remove()
    {
        var (svc, _, rolePerms, _) = Build();

        await svc.RevokeModuleAsync(TenantA, "MDM", Actor, CancellationToken.None); // never granted

        Assert.Empty(rolePerms.Rows);
    }

    [Fact]
    public async Task Only_the_event_tenant_is_affected()
    {
        var (svc, roles, rolePerms, _) = Build();

        await svc.GrantModuleAsync(TenantA, "MDM", Actor, CancellationToken.None);

        var tenantBAdmin = roles.IdOf(TenantB, "Admin");
        Assert.All(rolePerms.Rows, rp => Assert.Equal(TenantA, rp.TenantId));
        Assert.DoesNotContain(rolePerms.Rows, rp => rp.RoleId == tenantBAdmin);
    }

    [Fact]
    public async Task Unmatched_module_code_is_a_no_op()
    {
        var (svc, _, rolePerms, _) = Build();

        await svc.GrantModuleAsync(TenantA, "DOES-NOT-EXIST", Actor, CancellationToken.None);

        Assert.Empty(rolePerms.Rows);
    }

    [Fact]
    public async Task Platform_module_code_is_a_no_op()
    {
        var (svc, _, rolePerms, _) = Build();

        await svc.GrantModuleAsync(TenantA, "platform", Actor, CancellationToken.None);

        Assert.Empty(rolePerms.Rows);
    }

    // ── BL-360: PPM module-code case consistency — grant/revoke gate must accept "PPM"/"ppm"/"Ppm" alike ──

    [Theory]
    [InlineData("PPM")]
    [InlineData("ppm")]
    [InlineData("Ppm")]
    // Padded spellings: NormalizeModuleCode trims + lowercases, so the gate must see the same code the
    // processing sees — gating on the raw string let " PPM " through (Codex review of 0bf3b283).
    [InlineData(" PPM ")]
    [InlineData(" ppm ")]
    [InlineData("\tPpm\n")]
    public async Task GrantModule_is_a_no_op_for_any_case_variant_of_PPM(string moduleCode)
    {
        var (svc, _, rolePerms) = BuildWith(CatalogWithPpm());

        await svc.GrantModuleAsync(TenantA, moduleCode, Actor, CancellationToken.None);

        Assert.Empty(rolePerms.Rows);
    }

    [Theory]
    [InlineData("PPM")]
    [InlineData("ppm")]
    [InlineData("Ppm")]
    // Padded spellings: NormalizeModuleCode trims + lowercases, so the gate must see the same code the
    // processing sees — gating on the raw string let " PPM " through (Codex review of 0bf3b283).
    [InlineData(" PPM ")]
    [InlineData(" ppm ")]
    [InlineData("\tPpm\n")]
    public async Task GrantModuleWithKeys_is_a_no_op_for_any_case_variant_of_PPM(string moduleCode)
    {
        var (svc, _, rolePerms) = BuildWith(CatalogWithPpm());

        await svc.GrantModuleWithKeysAsync(TenantA, moduleCode, ["ppm.portfolios.read"], Actor, CancellationToken.None);

        Assert.Empty(rolePerms.Rows);
    }

    [Theory]
    [InlineData("PPM")]
    [InlineData("ppm")]
    [InlineData("Ppm")]
    // Padded spellings: NormalizeModuleCode trims + lowercases, so the gate must see the same code the
    // processing sees — gating on the raw string let " PPM " through (Codex review of 0bf3b283).
    [InlineData(" PPM ")]
    [InlineData(" ppm ")]
    [InlineData("\tPpm\n")]
    public async Task RevokeModule_is_a_no_op_for_any_case_variant_of_PPM_and_leaves_other_grants_untouched(string moduleCode)
    {
        var (svc, roles, rolePerms, _) = Build();
        var adminId = roles.IdOf(TenantA, "Admin");
        var mdmRead = CatalogPermissionId("mdm.legal-entities.read");
        // A hypothetical pre-existing "ppm"-sourced row: proves the case-insensitive gate blocks the whole
        // revoke path (not just the grant path), so it can never be used to strip a PPM grant either.
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, mdmRead, TenantA, Actor, "ppm"));

        await svc.RevokeModuleAsync(TenantA, moduleCode, Actor, CancellationToken.None);

        var row = Assert.Single(rolePerms.Rows);
        Assert.Equal("ppm", row.SourceModuleCode);
    }

    // ── BL-359: explicit-grant-only keys never enter the module-sync grant set, even under a grantable module ──

    [Fact]
    public async Task Grant_excludes_an_explicit_grant_only_key_even_when_attributed_to_a_grantable_module()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "legal-entities", "read", "Read Legal Entity", null, moduleOverride: "legal-entity"),
            // Hypothetical mis-attribution guard: even if this key ever carried a grantable module override,
            // the explicit-grant-only exclusion must still keep it out of the module-sync grant set.
            new("ppm", "portfolios", "assign-owner", "Assign Owner", null, moduleOverride: "legal-entity")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleAsync(TenantA, "legal-entity", Actor, CancellationToken.None);

        var adminKeys = rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).ToList();
        Assert.Contains("mdm.legal-entities.read", adminKeys);
        Assert.DoesNotContain("ppm.portfolios.assign-owner", adminKeys);
    }

    [Fact]
    public async Task Grant_excludes_account_kind_manage_even_when_attributed_to_a_grantable_module()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "legal-entities", "read", "Read Legal Entity", null, moduleOverride: "legal-entity"),
            // WP-INFRA-AUTH-ACCOUNT-KIND-01 — hypothetical mis-attribution: the exclusion must still hold.
            new("auth", "users.account-kind", "manage", "Manage Account Kind", null, moduleOverride: "legal-entity")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleAsync(TenantA, "legal-entity", Actor, CancellationToken.None);

        var adminKeys = rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).ToList();
        Assert.Contains("mdm.legal-entities.read", adminKeys);
        Assert.DoesNotContain("auth.users.account-kind.manage", adminKeys);
    }

    // ── FIX-2: reconcile against the full entitled set ──

    [Fact]
    public async Task SyncTenantModules_grants_entitled_and_revokes_stale_module_grants_preserving_system_and_manual()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "legal-entities", "read", "", null),
            new("goldenslim", "records", "read", "", null),
            new("goldenslim", "records", "create", "", null)
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var mdmRead = catalog.Single(p => p.Key == "mdm.legal-entities.read").Id;
        var gsRead = catalog.Single(p => p.Key == "goldenslim.records.read").Id;

        // Prior state: mdm Module-granted (will become stale), plus a System + Manual grant that must survive.
        await svc.GrantModuleAsync(TenantA, "mdm", Actor, CancellationToken.None);
        rolePerms.Seed(RolePermission.SystemGrant(adminId, mdmRead, TenantA, "system"));
        rolePerms.Seed(RolePermission.ManualGrant(adminId, gsRead, TenantA, "operator"));

        // Reconcile to entitled = { goldenslim }: grants goldenslim, revokes the stale mdm Module-grants.
        await svc.SyncTenantModulesAsync(TenantA, new[] { "goldenslim" }, Actor, CancellationToken.None);

        var admin = rolePerms.Rows.Where(rp => rp.RoleId == adminId).ToList();
        Assert.Contains(admin, rp => rp.GrantSource == GrantSource.Module && rp.SourceModuleCode == "goldenslim");
        Assert.DoesNotContain(admin, rp => rp.GrantSource == GrantSource.Module && rp.SourceModuleCode == "mdm");
        Assert.Contains(admin, rp => rp.GrantSource == GrantSource.System);
        Assert.Contains(admin, rp => rp.GrantSource == GrantSource.Manual);
    }

    [Fact]
    public async Task SyncTenantModules_grants_platform_hosted_workflow_via_allow_list_but_not_platform_admin()
    {
        var catalog = new List<Permission>
        {
            new("platform", "workflow.definitions", "view", "", null, moduleOverride: "workflow"),
            new("platform", "workflow.tasks", "approve", "", null, moduleOverride: "workflow"),
            new("platform", "tenants", "read", "", null) // platform-admin umbrella → must stay blocked
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");

        await svc.SyncTenantModulesAsync(TenantA, new[] { "workflow" }, Actor, CancellationToken.None);

        var keys = rolePerms.KeysFor(adminId, catalog).ToList();
        Assert.Contains("platform.workflow.definitions.view", keys);
        Assert.Contains("platform.workflow.tasks.approve", keys);
        Assert.DoesNotContain("platform.tenants.read", keys); // escalation boundary preserved
        Assert.All(rolePerms.Rows, rp => Assert.Equal(GrantSource.Module, rp.GrantSource));
        Assert.All(rolePerms.Rows, rp => Assert.Equal("workflow", rp.SourceModuleCode));
    }

    // FIX-2b — a module permission that overlaps an existing System (baseline) grant must NOT cause a duplicate
    // insert (E11000) that aborts the whole sync; later modules (workflow) must still be granted. Idempotent re-run.
    [Fact]
    public async Task SyncTenantModules_with_baseline_overlap_does_not_throw_and_still_grants_other_modules()
    {
        var catalog = new List<Permission>
        {
            new("goldenslim", "records", "read", "", null),
            new("goldenslim", "records", "create", "", null),
            new("platform", "workflow.definitions", "view", "", null, moduleOverride: "workflow")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        rolePerms.EnforceUniqueIndex = true; // behave like the real unique index
        var adminId = roles.IdOf(TenantA, "Admin");
        var gsRead = catalog.Single(p => p.Key == "goldenslim.records.read").Id;

        // The role already holds goldenslim.records.read as a System (baseline) grant — the overlap that the old
        // GrantSource-filtered check missed.
        rolePerms.Seed(RolePermission.SystemGrant(adminId, gsRead, TenantA, "system"));

        // Must not throw, and workflow must be granted despite the goldenslim overlap.
        await svc.SyncTenantModulesAsync(TenantA, new[] { "goldenslim", "workflow" }, Actor, CancellationToken.None);

        var adminKeys = rolePerms.KeysFor(adminId, catalog).ToList();
        Assert.Contains("goldenslim.records.read", adminKeys);                 // still effective (System grant kept)
        Assert.Contains("goldenslim.records.create", adminKeys);              // new Module grant
        Assert.Contains("platform.workflow.definitions.view", adminKeys);    // proves the sync did NOT abort
        // The overlapping permission keeps exactly one row (the System baseline) — never duplicated.
        Assert.Single(rolePerms.Rows, rp => rp.RoleId == adminId && rp.PermissionId == gsRead);
        Assert.Equal(GrantSource.System,
            rolePerms.Rows.Single(rp => rp.RoleId == adminId && rp.PermissionId == gsRead).GrantSource);

        // Idempotent: a second reconcile adds nothing and still does not throw.
        var before = rolePerms.Rows.Count;
        await svc.SyncTenantModulesAsync(TenantA, new[] { "goldenslim", "workflow" }, Actor, CancellationToken.None);
        Assert.Equal(before, rolePerms.Rows.Count);
    }

    // ── FIX-3: catalog-key-driven sync (namespace-agnostic) ──

    // The organization regression: its permissions live across THREE platform.* resource roots, which the
    // Module==ModuleCode convention (and the platform.* escalation boundary) can never resolve. Driving the grant
    // by the module's DECLARED catalog keys grants them anyway — Admin full, Viewer read-only, tagged to the module.
    [Fact]
    public async Task SyncTenantModulesWithKeys_grants_declared_keys_across_platform_namespaces()
    {
        var catalog = new List<Permission>
        {
            new("platform", "organization-units", "read", "", null),
            new("platform", "organization-units", "create", "", null),
            new("platform", "positions", "read", "", null),
            new("platform", "tenants", "read", "", null) // NOT declared by the module → must stay blocked
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var viewerId = roles.IdOf(TenantA, "Viewer");

        var modules = new[]
        {
            new EntitledModulePermissionKeys("ORGANIZATION", new[]
            {
                "platform.organization-units.read",
                "platform.organization-units.create",
                "platform.positions.read"
            })
        };

        await svc.SyncTenantModulesWithKeysAsync(TenantA, modules, Actor, CancellationToken.None);

        var adminKeys = rolePerms.KeysFor(adminId, catalog).ToList();
        Assert.Contains("platform.organization-units.read", adminKeys);
        Assert.Contains("platform.organization-units.create", adminKeys);
        Assert.Contains("platform.positions.read", adminKeys);
        Assert.DoesNotContain("platform.tenants.read", adminKeys); // undeclared key never leaks in

        // Viewer gets only the read-action declared keys.
        var viewerKeys = rolePerms.KeysFor(viewerId, catalog).OrderBy(k => k).ToList();
        Assert.Equal(new[] { "platform.organization-units.read", "platform.positions.read" }, viewerKeys);

        // Everything tagged as a Module grant against the normalized module code (revoke-by-source safe).
        Assert.All(rolePerms.Rows, rp => Assert.Equal(GrantSource.Module, rp.GrantSource));
        Assert.All(rolePerms.Rows, rp => Assert.Equal("organization", rp.SourceModuleCode));
    }

    // Regression guard: a module that declares NO keys (empty list — e.g. ships no descriptors, or the catalog
    // pull failed) must fall back to the convention + allow-list resolver, so workflow / goldenslim still grant.
    [Fact]
    public async Task SyncTenantModulesWithKeys_empty_keys_falls_back_to_convention()
    {
        var catalog = new List<Permission>
        {
            new("goldenslim", "records", "read", "", null),
            new("platform", "workflow.definitions", "view", "", null, moduleOverride: "workflow"),
            new("platform", "tenants", "read", "", null) // platform-admin umbrella → stays blocked
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");

        var modules = new[]
        {
            new EntitledModulePermissionKeys("goldenslim", Array.Empty<string>()),
            new EntitledModulePermissionKeys("workflow", Array.Empty<string>())
        };

        await svc.SyncTenantModulesWithKeysAsync(TenantA, modules, Actor, CancellationToken.None);

        var adminKeys = rolePerms.KeysFor(adminId, catalog).ToList();
        Assert.Contains("goldenslim.records.read", adminKeys);                // convention
        Assert.Contains("platform.workflow.definitions.view", adminKeys);    // allow-list
        Assert.DoesNotContain("platform.tenants.read", adminKeys);           // escalation boundary preserved
    }

    // ── FIX2 (item 1, CT model A): Brand is its own module, granted through the GENERIC path ──

    private const string BrandModuleCode = "brand-product-master";

    private static readonly string[] BrandModuleKeys =
    [
        "mdm.brands.read",
        "mdm.brands.create",
        "mdm.brands.update",
        "mdm.brands.archive",
        "mdm.brands.export",
        "mdm.products.read",
        "mdm.products.create",
        "mdm.products.update",
        "mdm.products.archive"
    ];

    private static List<Permission> BrandModuleCatalog() =>
    [
        .. BrandModuleKeys.Select(key =>
        {
            var parts = key.Split('.');
            return new Permission(parts[0], parts[1], parts[2], key, null,
                moduleOverride: BrandModuleCode, scope: PermissionScope.Tenant);
        }),
        new("goldenslim", "records", "read", "", null),
        new("goldenslim", "records", "create", "", null),
        new("platform", "tenants", "read", "", null)
    ];

    [Fact]
    public async Task Brand_module_entitlement_grants_admin_all_nine_keys_and_viewer_only_reads()
    {
        var catalog = BrandModuleCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var viewerId = roles.IdOf(TenantA, "Viewer");

        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(BrandModuleCode, BrandModuleKeys)],
            Actor,
            CancellationToken.None);

        Assert.Equal(
            BrandModuleKeys.OrderBy(key => key, StringComparer.Ordinal),
            rolePerms.KeysFor(adminId, catalog).OrderBy(key => key, StringComparer.Ordinal));
        Assert.Contains("mdm.brands.export", rolePerms.KeysFor(adminId, catalog));
        Assert.Equal(
            new[] { "mdm.brands.read", "mdm.products.read" },
            rolePerms.KeysFor(viewerId, catalog).OrderBy(key => key, StringComparer.Ordinal));
        Assert.DoesNotContain("platform.tenants.read", rolePerms.KeysFor(adminId, catalog));
        Assert.All(rolePerms.Rows, grant => Assert.Equal(GrantSource.Module, grant.GrantSource));
        Assert.All(rolePerms.Rows, grant => Assert.Equal(BrandModuleCode, grant.SourceModuleCode));
        Assert.All(rolePerms.Rows, grant => Assert.Equal(TenantA, grant.TenantId));
        Assert.False(roles.Exists(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));

        // Idempotent re-delivery.
        var before = rolePerms.Rows.Count;
        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(BrandModuleCode, BrandModuleKeys)],
            Actor,
            CancellationToken.None);
        Assert.Equal(before, rolePerms.Rows.Count);
    }

    [Theory]
    [InlineData("other-module-only")]
    [InlineData("empty")]
    public async Task Tenant_not_entitled_to_brand_module_holds_no_brand_or_product_key(string variant)
    {
        var catalog = BrandModuleCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var viewerId = roles.IdOf(TenantA, "Viewer");
        EntitledModulePermissionKeys[] modules = variant == "empty"
            ? []
            : [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])];

        await svc.SyncTenantModulesWithKeysAsync(TenantA, modules, Actor, CancellationToken.None);

        foreach (var roleId in new[] { adminId, viewerId })
        {
            Assert.DoesNotContain(rolePerms.KeysFor(roleId, catalog), key =>
                key.StartsWith("mdm.brands.", StringComparison.OrdinalIgnoreCase)
                || key.StartsWith("mdm.products.", StringComparison.OrdinalIgnoreCase));
        }

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.SourceModuleCode == BrandModuleCode);
        if (variant == "other-module-only")
        {
            Assert.Contains("goldenslim.records.create", rolePerms.KeysFor(adminId, catalog));
        }
        else
        {
            Assert.Empty(rolePerms.Rows);
        }
    }

    [Fact]
    public async Task Losing_the_brand_module_entitlement_removes_its_module_grants_only()
    {
        var catalog = BrandModuleCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var brandRead = catalog.Single(permission => permission.Key == "mdm.brands.read").Id;

        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(BrandModuleCode, BrandModuleKeys)],
            Actor,
            CancellationToken.None);
        rolePerms.Seed(RolePermission.ManualGrant(adminId, brandRead, TenantA, "operator"));

        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read"])],
            Actor,
            CancellationToken.None);

        Assert.DoesNotContain(rolePerms.Rows, grant =>
            grant.GrantSource == GrantSource.Module && grant.SourceModuleCode == BrandModuleCode);
        Assert.Single(rolePerms.Rows, grant => grant.PermissionId == brandRead && grant.GrantSource == GrantSource.Manual);
        Assert.Contains("goldenslim.records.read", rolePerms.KeysFor(adminId, catalog));
    }

    // ── harness ──

    [Fact]
    public async Task Product_Item_Sku_Master_active_entitlement_grants_exact_role_matrix_idempotently_and_tenant_scoped()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "global-products", "read", "Read Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "create", "Create Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "read", "Read Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "create", "Create Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "read", "Read GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "create", "Create GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "read", "Read LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "create", "Create LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "read", "Read Product Abbreviations", null,
                moduleOverride: "product-abbreviation-register")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var module = new EntitledModulePermissionKeys("product-item-sku-master",
            [
                "mdm.global-products.read",
                "mdm.global-products.create",
                "mdm.finished-goods.read",
                "mdm.finished-goods.create",
                "mdm.gskus.read",
                "mdm.gskus.create",
                "mdm.lskus.read",
                "mdm.lskus.create"
            ]);

        await svc.SyncTenantModulesWithKeysAsync(TenantA, [module], Actor, CancellationToken.None);
        var afterFirst = rolePerms.Rows.Count;
        await svc.SyncTenantModulesWithKeysAsync(TenantA, [module], Actor, CancellationToken.None);

        Assert.Equal(afterFirst, rolePerms.Rows.Count);
        Assert.Equal(
            [
                "mdm.finished-goods.create",
                "mdm.finished-goods.read",
                "mdm.global-products.create",
                "mdm.global-products.read",
                "mdm.gskus.create",
                "mdm.gskus.read",
                "mdm.lskus.create",
                "mdm.lskus.read"
            ],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).OrderBy(k => k).ToArray());
        Assert.Equal(
            ["mdm.finished-goods.read", "mdm.global-products.read", "mdm.gskus.read", "mdm.lskus.read"],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog).OrderBy(k => k).ToArray());
        Assert.DoesNotContain(
            rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog),
            key => key.EndsWith(".create", StringComparison.Ordinal));
        Assert.All(rolePerms.Rows, rp => Assert.Equal("product-item-sku-master", rp.SourceModuleCode));
        Assert.All(rolePerms.Rows, rp => Assert.Equal(TenantA, rp.TenantId));
        Assert.DoesNotContain(rolePerms.Rows, rp => rp.TenantId == TenantB);
        Assert.Empty(rolePerms.KeysFor(roles.IdOf(TenantA, "Custom"), catalog));
        Assert.DoesNotContain(rolePerms.Rows, rp => rp.PermissionId == catalog.Single(p => p.Key == "mdm.product-abbreviations.read").Id);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("disabled")]
    [InlineData("expired")]
    public async Task Product_Item_Sku_Master_non_active_entitlement_denies_both_LSKU_permissions(string entitlementState)
    {
        // The authoritative entitlement reader represents each of these states by omitting the module from the
        // active set. The generic sync must therefore grant nothing; it must not infer an entitlement from the
        // module code or catalog entries.
        Assert.Contains(entitlementState, new[] { "missing", "disabled", "expired" });
        var catalog = new List<Permission>
        {
            new("mdm", "lskus", "read", "Read LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "create", "Create LSKUs", null,
                moduleOverride: "product-item-sku-master")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            Array.Empty<EntitledModulePermissionKeys>(),
            Actor,
            CancellationToken.None);

        Assert.Empty(rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog));
        Assert.Empty(rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog));
        Assert.Empty(rolePerms.Rows);
    }

    [Fact]
    public async Task Product_Item_Sku_Master_revoke_removes_only_matching_module_source_for_the_event_tenant()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "global-products", "read", "Read Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "create", "Create Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "read", "Read Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "create", "Create Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "read", "Read GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "create", "Create GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "read", "Read LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "create", "Create LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "read", "Read Product Abbreviations", null,
                moduleOverride: "product-abbreviation-register")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminA = roles.IdOf(TenantA, "Admin");
        var adminB = roles.IdOf(TenantB, "Admin");

        foreach (var permission in catalog.Where(p => p.Module == "product-item-sku-master"))
        {
            rolePerms.Seed(RolePermission.ModuleGrant(
                adminA, permission.Id, TenantA, Actor, "product-item-sku-master"));
            rolePerms.Seed(RolePermission.ModuleGrant(
                adminB, permission.Id, TenantB, Actor, "product-item-sku-master"));
        }

        var globalProductReadId = catalog[0].Id;
        rolePerms.Seed(RolePermission.ModuleGrant(adminA, globalProductReadId, TenantA, Actor, "another-module"));
        rolePerms.Seed(RolePermission.SystemGrant(adminA, globalProductReadId, TenantA, "system"));
        rolePerms.Seed(RolePermission.ManualGrant(adminA, globalProductReadId, TenantA, "operator"));
        var abbreviationReadId = catalog.Single(p => p.Key == "mdm.product-abbreviations.read").Id;
        rolePerms.Seed(RolePermission.ModuleGrant(
            adminA, abbreviationReadId, TenantA, Actor, "product-abbreviation-register"));

        await svc.RevokeModuleAsync(TenantA, "product-item-sku-master", Actor, CancellationToken.None);

        Assert.DoesNotContain(rolePerms.Rows, rp => rp.TenantId == TenantA
            && rp.GrantSource == GrantSource.Module
            && rp.SourceModuleCode == "product-item-sku-master");
        Assert.Contains(rolePerms.Rows, rp => rp.TenantId == TenantA && rp.SourceModuleCode == "another-module");
        Assert.Contains(rolePerms.Rows, rp => rp.TenantId == TenantA && rp.GrantSource == GrantSource.System);
        Assert.Contains(rolePerms.Rows, rp => rp.TenantId == TenantA && rp.GrantSource == GrantSource.Manual);
        Assert.Contains(rolePerms.Rows, rp => rp.TenantId == TenantB
            && rp.SourceModuleCode == "product-item-sku-master");
        Assert.Contains(rolePerms.Rows, rp => rp.TenantId == TenantA
            && rp.PermissionId == abbreviationReadId
            && rp.SourceModuleCode == "product-abbreviation-register");
    }

    [Fact]
    public async Task Product_Item_Sku_Master_sync_does_not_invent_catalog_missing_permissions()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "global-products", "read", "Read Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "read", "Read Finished Goods", null,
                moduleOverride: "product-item-sku-master")
        };
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var module = new EntitledModulePermissionKeys("product-item-sku-master",
            [
                "mdm.global-products.read",
                "mdm.global-products.create",
                "mdm.finished-goods.read",
                "mdm.finished-goods.create",
                "mdm.gskus.read",
                "mdm.gskus.create",
                "mdm.lskus.read",
                "mdm.lskus.create"
            ]);

        await svc.SyncTenantModulesWithKeysAsync(TenantA, [module], Actor, CancellationToken.None);

        Assert.Equal(
            ["mdm.finished-goods.read", "mdm.global-products.read"],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).OrderBy(k => k).ToArray());
        Assert.Equal(
            ["mdm.finished-goods.read", "mdm.global-products.read"],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog).OrderBy(k => k).ToArray());
        Assert.DoesNotContain(rolePerms.Rows, rp => catalog.All(permission => permission.Id != rp.PermissionId));
    }

    [Fact]
    public async Task Product_abbreviation_profile_reconciles_exact_six_role_matrix_idempotently()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var module = new EntitledModulePermissionKeys(
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray());

        await svc.GrantModuleWithKeysAsync(TenantA, module.ModuleCode, module.PermissionKeys, Actor);
        var firstCount = rolePerms.Rows.Count;
        await svc.GrantModuleWithKeysAsync(TenantA, module.ModuleCode, module.PermissionKeys, Actor);

        Assert.Equal(firstCount, rolePerms.Rows.Count);
        Assert.Equal(
            ["mdm.global-products.create", "mdm.global-products.read", ProductAbbreviationEntitlementGrantProfile.Read],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).OrderBy(key => key, StringComparer.Ordinal));
        Assert.Equal(
            ["mdm.global-products.read", ProductAbbreviationEntitlementGrantProfile.Read],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog).OrderBy(key => key, StringComparer.Ordinal));

        foreach (var template in ProductAbbreviationEntitlementGrantProfile.DedicatedRoles)
        {
            Assert.Equal(
                template.PermissionKeys.OrderBy(key => key, StringComparer.Ordinal),
                rolePerms.KeysFor(roles.IdOf(TenantA, template.RoleName), catalog)
                    .OrderBy(key => key, StringComparer.Ordinal));
        }

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.TenantId == TenantB);
        Assert.All(rolePerms.Rows, grant => Assert.Equal("product-item-sku-master", grant.SourceModuleCode));
    }

    [Fact]
    public async Task Product_abbreviation_profile_removes_only_stale_module_sourced_subset_grants()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var approve = catalog.Single(permission => permission.Key == ProductAbbreviationEntitlementGrantProfile.Approve);
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, approve.Id, TenantA, Actor, "product-item-sku-master"));
        rolePerms.Seed(RolePermission.SystemGrant(adminId, approve.Id, TenantA, "system"));
        rolePerms.Seed(RolePermission.ManualGrant(adminId, approve.Id, TenantA, "operator"));
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, approve.Id, TenantA, Actor, "another-module"));

        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.RoleId == adminId
            && grant.PermissionId == approve.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == "product-item-sku-master");
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == approve.Id && grant.GrantSource == GrantSource.System);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == approve.Id && grant.GrantSource == GrantSource.Manual);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == approve.Id && grant.SourceModuleCode == "another-module");
    }

    [Fact]
    public async Task Product_abbreviation_non_system_role_name_collision_fails_before_grant_or_role_creation()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        roles.SeedNonSystem(TenantA, ProductAbbreviationEntitlementGrantProfile.ApproverRole);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole));
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.StewardRole));
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.AuditorRole));
    }

    [Fact]
    public async Task Product_abbreviation_partial_manifest_fails_before_mutation()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var partial = catalog.Select(permission => permission.Key)
            .Where(key => key != ProductAbbreviationEntitlementGrantProfile.Audit)
            .ToArray();

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            partial,
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole));
    }

    [Fact]
    public async Task Product_abbreviation_cancellation_propagates_before_mutation()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor,
            cancellation.Token));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("disabled")]
    [InlineData("expired")]
    public async Task Product_abbreviation_non_active_entitlement_leaves_no_module_sourced_grant(string state)
    {
        Assert.Contains(state, new[] { "missing", "disabled", "expired" });
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var keys = catalog.Select(permission => permission.Key).ToArray();
        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductAbbreviationEntitlementGrantProfile.ModuleCode,
            keys,
            Actor);

        await svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            Array.Empty<EntitledModulePermissionKeys>(),
            Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.TenantId == TenantA
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == ProductAbbreviationEntitlementGrantProfile.ModuleCode);
        Assert.All(
            ProductAbbreviationEntitlementGrantProfile.DedicatedRoles,
            template => Assert.True(roles.Exists(TenantA, template.RoleName)));
    }

    [Fact]
    public async Task Product_abbreviation_sync_cancellation_is_not_swallowed_by_best_effort_loop()
    {
        var catalog = ProductItemSkuMasterCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(
                ProductAbbreviationEntitlementGrantProfile.ModuleCode,
                catalog.Select(permission => permission.Key).ToArray())],
            Actor,
            cancellation.Token));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole));
    }

    [Fact]
    public async Task Product_legal_entity_scope_composite_profile_reconciles_exact_nine_role_matrix_idempotently()
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var keys = catalog.Select(permission => permission.Key).ToArray();

        await svc.GrantModuleWithKeysAsync(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode, keys, Actor);
        var firstCount = rolePerms.Rows.Count;
        await svc.GrantModuleWithKeysAsync(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode, keys, Actor);

        Assert.Equal(firstCount, rolePerms.Rows.Count);
        Assert.Equal(
            [
                "mdm.global-products.create",
                "mdm.global-products.read",
                ProductAbbreviationEntitlementGrantProfile.Read,
                ProductLegalEntityScopeEntitlementGrantProfile.Read
            ],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Admin"), catalog).OrderBy(key => key, StringComparer.Ordinal));
        Assert.Equal(
            ["mdm.global-products.read", ProductAbbreviationEntitlementGrantProfile.Read],
            rolePerms.KeysFor(roles.IdOf(TenantA, "Viewer"), catalog).OrderBy(key => key, StringComparer.Ordinal));

        foreach (var template in ProductAbbreviationEntitlementGrantProfile.DedicatedRoles)
        {
            Assert.Equal(
                template.PermissionKeys.OrderBy(key => key, StringComparer.Ordinal),
                rolePerms.KeysFor(roles.IdOf(TenantA, template.RoleName), catalog)
                    .OrderBy(key => key, StringComparer.Ordinal));
        }
        foreach (var template in ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles)
        {
            Assert.Equal(
                template.PermissionKeys.OrderBy(key => key, StringComparer.Ordinal),
                rolePerms.KeysFor(roles.IdOf(TenantA, template.RoleName), catalog)
                    .OrderBy(key => key, StringComparer.Ordinal));
        }

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.TenantId == TenantB);
        Assert.All(rolePerms.Rows, grant => Assert.Equal("product-item-sku-master", grant.SourceModuleCode));
    }

    [Theory]
    [MemberData(nameof(AllCompositeDedicatedRoleNames))]
    public async Task Product_legal_entity_scope_collision_preflights_all_ABB_and_scope_roles_before_mutation(
        string collisionRoleName)
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        roles.SeedNonSystem(TenantA, collisionRoleName);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.True(roles.Exists(TenantA, collisionRoleName));
        foreach (var roleName in AllCompositeDedicatedRoleNames().Select(row => (string)row[0]))
        {
            if (!string.Equals(roleName, collisionRoleName, StringComparison.Ordinal))
            {
                Assert.False(roles.Exists(TenantA, roleName));
            }
        }
    }

    public static IEnumerable<object[]> AllCompositeDedicatedRoleNames() =>
        ProductAbbreviationEntitlementGrantProfile.DedicatedRoles
            .Select(template => new object[] { template.RoleName })
            .Concat(ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles
                .Select(template => new object[] { template.RoleName }));

    [Fact]
    public async Task Product_legal_entity_scope_catalog_missing_and_partial_descriptor_fail_before_mutation()
    {
        var complete = ProductItemSkuMasterCompositeCatalog();
        var missingCatalog = complete
            .Where(permission => permission.Key != ProductLegalEntityScopeEntitlementGrantProfile.Rollback)
            .ToList();
        var (missingService, missingRoles, missingGrants) = BuildWith(missingCatalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => missingService.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            complete.Select(permission => permission.Key).ToArray(),
            Actor));
        Assert.Empty(missingGrants.Rows);
        Assert.False(missingRoles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));

        var (partialService, partialRoles, partialGrants) = BuildWith(complete);
        await Assert.ThrowsAsync<InvalidOperationException>(() => partialService.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            complete.Select(permission => permission.Key)
                .Where(key => key != ProductLegalEntityScopeEntitlementGrantProfile.Rollback)
                .ToArray(),
            Actor));
        Assert.Empty(partialGrants.Rows);
        Assert.False(partialRoles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
    }

    [Theory]
    [InlineData("scope-only")]
    [InlineData("generic-only")]
    [InlineData("empty")]
    public async Task Product_legal_entity_scope_rejects_non_authoritative_module_subsets_before_mutation(string variant)
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var keys = variant switch
        {
            "scope-only" => ProductLegalEntityScopeEntitlementGrantProfile.PermissionKeys.ToArray(),
            "generic-only" => catalog
                .Where(permission => !ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey(permission.Key)
                                     && !ProductLegalEntityScopeEntitlementGrantProfile.IsProductLegalEntityScopeKey(permission.Key))
                .Select(permission => permission.Key)
                .ToArray(),
            "empty" => [],
            _ => throw new InvalidOperationException("Unknown test variant.")
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            keys,
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
        Assert.False(roles.Exists(TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole));
    }

    [Fact]
    public async Task Product_legal_entity_scope_authoritative_sync_does_not_swallow_incomplete_snapshot()
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(
                ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
                ProductLegalEntityScopeEntitlementGrantProfile.PermissionKeys.ToArray())],
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
    }

    [Fact]
    public async Task Product_legal_entity_scope_reconcile_removes_only_stale_matching_module_source_grants()
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var orphan = PermissionFor("mdm.product-legal-entity-scopes.orphaned");
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, "Admin");
        var configure = catalog.Single(permission => permission.Key == ProductLegalEntityScopeEntitlementGrantProfile.Configure);
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, configure.Id, TenantA, Actor, "product-item-sku-master"));
        rolePerms.Seed(RolePermission.SystemGrant(adminId, configure.Id, TenantA, "system"));
        rolePerms.Seed(RolePermission.ManualGrant(adminId, configure.Id, TenantA, "operator"));
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, configure.Id, TenantA, Actor, "another-module"));
        rolePerms.Seed(RolePermission.ModuleGrant(adminId, orphan.Id, TenantA, Actor, "product-item-sku-master"));

        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            catalog.Where(permission => permission.Id != orphan.Id).Select(permission => permission.Key).ToArray(),
            Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.RoleId == adminId
            && grant.PermissionId == configure.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == configure.Id && grant.GrantSource == GrantSource.System);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == configure.Id && grant.GrantSource == GrantSource.Manual);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == adminId && grant.PermissionId == configure.Id && grant.SourceModuleCode == "another-module");
        Assert.DoesNotContain(rolePerms.Rows, grant => grant.PermissionId == orphan.Id);
    }

    [Theory]
    [InlineData("duplicate")]
    [InlineData("blank")]
    [InlineData("case-alias")]
    public async Task Product_legal_entity_scope_rejects_non_canonical_descriptor_sets_before_mutation(string variant)
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var keys = catalog.Select(permission => permission.Key).ToList();
        switch (variant)
        {
            case "duplicate": keys.Add(ProductLegalEntityScopeEntitlementGrantProfile.Read); break;
            case "blank": keys.Add(" "); break;
            case "case-alias":
                keys[keys.IndexOf(ProductLegalEntityScopeEntitlementGrantProfile.Read)] =
                    ProductLegalEntityScopeEntitlementGrantProfile.Read.ToUpperInvariant();
                break;
        }

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            keys,
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("disabled")]
    [InlineData("expired")]
    public async Task Product_legal_entity_scope_non_active_entitlement_revokes_all_matching_profile_grants(string state)
    {
        Assert.Contains(state, new[] { "missing", "disabled", "expired" });
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor);

        await svc.SyncTenantModulesWithKeysAsync(TenantA, [], Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.TenantId == TenantA
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode);
        Assert.All(ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles,
            template => Assert.True(roles.Exists(TenantA, template.RoleName)));
    }

    [Fact]
    public async Task Product_legal_entity_scope_cancellation_propagates_before_mutation()
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
            catalog.Select(permission => permission.Key).ToArray(),
            Actor,
            cancellation.Token));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
    }

    [Fact]
    public async Task Repository_cancellation_propagates_even_when_caller_token_is_not_marked_cancelled()
    {
        var catalog = ProductItemSkuMasterCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog, throwRepositoryCancellation: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [new EntitledModulePermissionKeys(
                ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
                catalog.Select(permission => permission.Key).ToArray())],
            Actor,
            CancellationToken.None));

        Assert.Empty(rolePerms.Rows);
        Assert.False(roles.Exists(TenantA, ProductLegalEntityScopeEntitlementGrantProfile.StewardRole));
    }

    // B5 (WP-MDM-GSKU-ACCEPT-01 FIX1): the Retirement Steward's historical grant of direct GSKU retirement is removed by
    // the same sync that granted it — an existing tenant converges without a hand-written migration.
    [Fact]
    public async Task The_retirement_stewards_historical_direct_gsku_retire_grant_is_removed_by_the_sync()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var declaredKeys = ProductIdentityDeclaredKeys(catalog);
        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);
        var steward = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole);
        var retire = catalog.Single(p => p.Key == "mdm.gskus.retire").Id;
        rolePerms.Seed(RolePermission.ModuleGrant(steward, retire, TenantA, "historical",
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode));

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);

        Assert.DoesNotContain(rolePerms.Rows, row => row.RoleId == steward && row.PermissionId == retire);
        Assert.DoesNotContain("mdm.gskus.retire",
            ProductRoleKeys(roles, rolePerms, catalog, DefaultRolePermissionTemplate.AdminRole));
    }

    // WP-MDM-LSKU-ACCEPT-01 FIX2 item 12 (measured): the same for direct LSKU retirement — a historical human grant held
    // by the Retirement Steward is removed by the sync (the key is owned by the profile and no role desires it), and the
    // Admin role does not get it.
    [Fact]
    public async Task The_retirement_stewards_historical_direct_lsku_retire_grant_is_removed_by_the_sync()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var declaredKeys = ProductIdentityDeclaredKeys(catalog);
        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);
        var steward = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole);
        var retire = catalog.Single(p => p.Key == "mdm.lskus.retire").Id;
        rolePerms.Seed(RolePermission.ModuleGrant(steward, retire, TenantA, "historical",
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode));

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);

        Assert.DoesNotContain(rolePerms.Rows, row => row.RoleId == steward && row.PermissionId == retire);
        Assert.DoesNotContain("mdm.lskus.retire",
            ProductRoleKeys(roles, rolePerms, catalog, DefaultRolePermissionTemplate.AdminRole));
    }

    // WP-MDM-FG-ACCEPT-01 FIX1 item 9 (CT decision B): the same for direct Finished Good retirement — a historical
    // human grant held by the Retirement Steward is removed by the sync, and the Admin role does not get it.
    [Fact]
    public async Task The_retirement_stewards_historical_direct_finished_good_retire_grant_is_removed_by_the_sync()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var declaredKeys = ProductIdentityDeclaredKeys(catalog);
        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);
        var steward = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole);
        var retire = catalog.Single(p => p.Key == "mdm.finished-goods.retire").Id;
        rolePerms.Seed(RolePermission.ModuleGrant(steward, retire, TenantA, "historical",
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode));

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys, Actor);

        Assert.DoesNotContain(rolePerms.Rows, row => row.RoleId == steward && row.PermissionId == retire);
        Assert.DoesNotContain("mdm.finished-goods.retire",
            ProductRoleKeys(roles, rolePerms, catalog, DefaultRolePermissionTemplate.AdminRole));
    }

    [Fact]
    public async Task Product_identity_lifecycle_profile_composes_exact_twenty_eight_eleven_roles_with_ABB_and_scope()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var declaredKeys = ProductIdentityDeclaredKeys(catalog);
        // FIX2 (item 1, CT model A) — 41: the product descriptor no longer carries mdm.brands.read.
        // MOD-0290-FU05 slice 2: 41 → 42 (+ mdm.global-products.update-brand).
        Assert.Equal(42, declaredKeys.Length);
        Assert.DoesNotContain(declaredKeys, key => key.StartsWith("mdm.brands.", StringComparison.OrdinalIgnoreCase));

        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor);

        // MOD-0290-FU05 slice 2: 20 → 21 — update-brand on the Steward only.
        Assert.Equal(21, ProductRoleKeys(roles, rolePerms, catalog, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole).Count);
        Assert.Equal(7, ProductRoleKeys(roles, rolePerms, catalog, ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole).Count);
        // FG FIX1 item 9 (CT decision B): 10 → 9 — no direct FG retire for the steward.
        Assert.Equal(9, ProductRoleKeys(roles, rolePerms, catalog, ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole).Count);

        var admin = ProductRoleKeys(roles, rolePerms, catalog, DefaultRolePermissionTemplate.AdminRole);
        var viewer = ProductRoleKeys(roles, rolePerms, catalog, DefaultRolePermissionTemplate.ViewerRole);
        Assert.DoesNotContain(admin, ProductIdentityLifecycleEntitlementGrantProfile.PermissionKeys.Contains);
        Assert.DoesNotContain(viewer, ProductIdentityLifecycleEntitlementGrantProfile.PermissionKeys.Contains);
        Assert.DoesNotContain(admin, ProductIdentityLifecycleEntitlementGrantProfile.SharedDependencyKeys.Contains);
        Assert.DoesNotContain(viewer, ProductIdentityLifecycleEntitlementGrantProfile.SharedDependencyKeys.Contains);
        Assert.DoesNotContain("mdm.brands.read", admin);
        Assert.DoesNotContain("mdm.brands.read", viewer);
        Assert.DoesNotContain(rolePerms.Rows, grant =>
            grant.SourceModuleCode == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode
            && catalog.Single(permission => permission.Id == grant.PermissionId).Key
                .StartsWith("mdm.brands.", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(ProductIdentityLifecycleEntitlementGrantProfile.ProductIdentityLifecycleOperationRecover, admin);
        Assert.DoesNotContain(ProductIdentityLifecycleEntitlementGrantProfile.ProductIdentityLifecycleOperationRecover, viewer);
        Assert.All(
            ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles,
            template => Assert.DoesNotContain(
                ProductIdentityLifecycleEntitlementGrantProfile.ProductIdentityLifecycleOperationRecover,
                ProductRoleKeys(roles, rolePerms, catalog, template.RoleName)));
        Assert.Equal(8 + 1 + 1, admin.Count);
        // MOD-0290-FU05 slice 2: the approved product's brand key — the Steward's, never Admin's or Viewer's.
        Assert.Contains(ProductIdentityLifecycleEntitlementGrantProfile.GlobalProductsUpdateBrand,
            ProductRoleKeys(roles, rolePerms, catalog, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));
        Assert.DoesNotContain(ProductIdentityLifecycleEntitlementGrantProfile.GlobalProductsUpdateBrand, admin);
        Assert.DoesNotContain(ProductIdentityLifecycleEntitlementGrantProfile.GlobalProductsUpdateBrand, viewer);
        Assert.Equal(4 + 1, viewer.Count);

        Assert.All(ProductAbbreviationEntitlementGrantProfile.DedicatedRoles,
            template => Assert.Equal(
                template.PermissionKeys.OrderBy(key => key, StringComparer.Ordinal),
                ProductRoleKeys(roles, rolePerms, catalog, template.RoleName).OrderBy(key => key, StringComparer.Ordinal)));
        Assert.All(ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles,
            template => Assert.Equal(
                template.PermissionKeys.OrderBy(key => key, StringComparer.Ordinal),
                ProductRoleKeys(roles, rolePerms, catalog, template.RoleName).OrderBy(key => key, StringComparer.Ordinal)));
    }

    [Fact]
    public async Task Product_identity_lifecycle_reconcile_fails_when_repository_does_not_converge()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (service, _, grants) = BuildWith(catalog);
        grants.DropAssignments = true;

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog),
            Actor));
    }

    [Fact]
    public async Task Product_identity_lifecycle_reconcile_accepts_existing_manual_dependency_without_duplicate_module_grant()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (service, roles, grants) = BuildWith(catalog);
        var declaredKeys = ProductIdentityDeclaredKeys(catalog);
        await service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor);

        var stewardId = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole);
        var start = catalog.Single(permission =>
            permission.Key == ProductIdentityLifecycleEntitlementGrantProfile.WorkflowInstancesStart);
        grants.Rows.RemoveAll(grant => grant.RoleId == stewardId && grant.PermissionId == start.Id);
        grants.Seed(RolePermission.ManualGrant(stewardId, start.Id, TenantA, "operator"));

        await service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor);

        Assert.Single(grants.Rows, grant =>
            grant.RoleId == stewardId
            && grant.PermissionId == start.Id
            && grant.GrantSource == GrantSource.Manual);
        Assert.DoesNotContain(grants.Rows, grant =>
            grant.RoleId == stewardId
            && grant.PermissionId == start.Id
            && grant.GrantSource == GrantSource.Module);
    }

    [Fact]
    public async Task Product_identity_reconcile_emits_the_exact_six_amendment_grants_and_removes_only_legacy_lsku_direct_retire_delta()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (service, roles, grants) = BuildWith(catalog);
        var retirementRole = await roles.UpsertSystemRoleAsync(
            ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole,
            "Product Identity Retirement Steward",
            null,
            TenantA,
            CancellationToken.None);
        var retirementRoleId = retirementRole.Id;
        var approverRole = await roles.UpsertSystemRoleAsync(
            ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole,
            "Product Identity Approver",
            null,
            TenantA,
            CancellationToken.None);
        var viewerRoleId = roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole);
        var adminRoleId = roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole);
        var lskuRetire = catalog.Single(permission =>
            permission.Key == ProductIdentityLifecycleEntitlementGrantProfile.LskusRetire);
        var recovery = catalog.Single(permission =>
            permission.Key == ProductIdentityLifecycleEntitlementGrantProfile.ProductIdentityLifecycleOperationRecover);
        var historicalRecoveryGrant = RolePermission.ModuleGrant(
            approverRole.Id,
            recovery.Id,
            TenantA,
            "historical-reconciliation",
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode);
        grants.Seed(historicalRecoveryGrant);
        grants.Seed(RolePermission.ModuleGrant(
            retirementRoleId,
            lskuRetire.Id,
            TenantA,
            "legacy-reconciliation",
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode));
        grants.Seed(RolePermission.ManualGrant(
            viewerRoleId,
            lskuRetire.Id,
            TenantA,
            "operator"));
        grants.Seed(RolePermission.SystemGrant(
            approverRole.Id,
            lskuRetire.Id,
            TenantA,
            "system"));
        grants.Seed(RolePermission.ModuleGrant(
            adminRoleId,
            lskuRetire.Id,
            TenantA,
            "other-module",
            "another-module"));

        await service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog),
            Actor);

        var targetKeys = new HashSet<string>(StringComparer.Ordinal)
        {
            ProductIdentityLifecycleEntitlementGrantProfile.GskusRequestCorrection,
            ProductIdentityLifecycleEntitlementGrantProfile.GskusUpdate,
            ProductIdentityLifecycleEntitlementGrantProfile.GskusWithdraw,
            ProductIdentityLifecycleEntitlementGrantProfile.LskusWithdraw,
            ProductIdentityLifecycleEntitlementGrantProfile.GskusRequestRetirement,
            ProductIdentityLifecycleEntitlementGrantProfile.LskusRequestRetirement
        };
        var expected = new HashSet<(string Role, string Permission)>
        {
            (ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.GskusRequestCorrection),
            (ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.GskusUpdate),
            (ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.GskusWithdraw),
            (ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.LskusWithdraw),
            (ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.GskusRequestRetirement),
            (ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole,
                ProductIdentityLifecycleEntitlementGrantProfile.LskusRequestRetirement)
        };
        var actual = ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles
            .SelectMany(template => ProductRoleKeys(roles, grants, catalog, template.RoleName)
                .Where(targetKeys.Contains)
                .Select(permission => (template.RoleName, permission)))
            .ToHashSet();

        Assert.True(expected.SetEquals(actual));
        var recoveryGrants = grants.Rows.Where(grant => grant.PermissionId == recovery.Id).ToArray();
        var preservedRecovery = Assert.Single(recoveryGrants);
        Assert.Equal(historicalRecoveryGrant.Id, preservedRecovery.Id);
        Assert.Equal(approverRole.Id, preservedRecovery.RoleId);
        Assert.Equal(GrantSource.Module, preservedRecovery.GrantSource);
        Assert.Equal(ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, preservedRecovery.SourceModuleCode);
        Assert.DoesNotContain(grants.Rows, grant =>
            grant.RoleId == retirementRoleId
            && grant.PermissionId == lskuRetire.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode);
        Assert.Contains(grants.Rows, grant =>
            grant.RoleId == viewerRoleId
            && grant.PermissionId == lskuRetire.Id
            && grant.GrantSource == GrantSource.Manual);
        Assert.Contains(grants.Rows, grant =>
            grant.RoleId == approverRole.Id
            && grant.PermissionId == lskuRetire.Id
            && grant.GrantSource == GrantSource.System);
        Assert.Contains(grants.Rows, grant =>
            grant.RoleId == adminRoleId
            && grant.PermissionId == lskuRetire.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == "another-module");
    }

    [Fact]
    public async Task Product_identity_profile_dependency_drift_and_collision_fail_before_mutation()
    {
        var missingDependencyCatalog = ProductIdentityLifecycleCompositeCatalog()
            .Where(permission => permission.Key != ProductIdentityLifecycleEntitlementGrantProfile.WorkflowTasksReject)
            .ToList();
        var declaredKeys = ProductIdentityDeclaredKeys(missingDependencyCatalog);
        var (missingService, missingRoles, missingGrants) = BuildWith(missingDependencyCatalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => missingService.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor));
        Assert.Empty(missingGrants.Rows);
        Assert.False(missingRoles.Exists(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));

        var collisionCatalog = ProductIdentityLifecycleCompositeCatalog();
        var (collisionService, collisionRoles, collisionGrants) = BuildWith(collisionCatalog);
        collisionRoles.SeedNonSystem(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole);
        await Assert.ThrowsAsync<InvalidOperationException>(() => collisionService.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(collisionCatalog),
            Actor));
        Assert.Empty(collisionGrants.Rows);
        Assert.False(collisionRoles.Exists(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));
    }

    [Fact]
    public async Task Product_identity_profile_rejects_arbitrary_cross_module_read_before_mutation()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        catalog.Add(new Permission(
            "mdm",
            "products",
            "read",
            "Read Products",
            null,
            moduleOverride: "brand-product-master",
            scope: PermissionScope.Tenant));
        var declaredKeys = ProductIdentityDeclaredKeys(catalog)
            .Append("mdm.products.read")
            .ToArray();
        var (service, roles, grants) = BuildWith(catalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor));

        Assert.Empty(grants.Rows);
        Assert.False(roles.Exists(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));
    }

    [Fact]
    public async Task Product_identity_reconcile_removes_only_stale_product_sourced_brand_grant()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var brandRead = catalog.Single(permission =>
            permission.Key == "mdm.brands.read");
        var (service, roles, grants) = BuildWith(catalog);
        var adminId = roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole);
        grants.Seed(RolePermission.ModuleGrant(
            adminId,
            brandRead.Id,
            TenantA,
            Actor,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode));
        grants.Seed(RolePermission.ManualGrant(adminId, brandRead.Id, TenantA, "operator"));
        grants.Seed(RolePermission.SystemGrant(adminId, brandRead.Id, TenantA, "system"));
        grants.Seed(RolePermission.ModuleGrant(
            adminId,
            brandRead.Id,
            TenantA,
            Actor,
            "brand-product-master"));

        await service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog),
            Actor);

        Assert.DoesNotContain(grants.Rows, grant =>
            grant.PermissionId == brandRead.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode);
        Assert.Contains(grants.Rows, grant =>
            grant.PermissionId == brandRead.Id && grant.GrantSource == GrantSource.Manual);
        Assert.Contains(grants.Rows, grant =>
            grant.PermissionId == brandRead.Id && grant.GrantSource == GrantSource.System);
        Assert.Contains(grants.Rows, grant =>
            grant.PermissionId == brandRead.Id
            && grant.GrantSource == GrantSource.Module
            && grant.SourceModuleCode == "brand-product-master");
    }

    // FIX2 (item 1, CT model A) — a product-item-sku-master descriptor still carrying a Brand key is a stale manifest:
    // the sync refuses it before any role or grant is written.
    [Theory]
    [InlineData("mdm.brands.read")]
    [InlineData("mdm.brands.create")]
    [InlineData("mdm.brands.export")]
    public async Task Product_identity_descriptor_carrying_a_brand_key_is_refused_before_mutation(string brandKey)
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var separator = brandKey.LastIndexOf('.');
        if (catalog.All(permission => permission.Key != brandKey))
        {
            catalog.Add(new Permission("mdm", "brands", brandKey[(separator + 1)..], brandKey, null,
                moduleOverride: "brand-product-master", scope: PermissionScope.Tenant));
        }

        var declaredKeys = ProductIdentityDeclaredKeys(catalog).Append(brandKey).ToArray();
        var (service, roles, grants) = BuildWith(catalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            declaredKeys,
            Actor));

        Assert.Empty(grants.Rows);
        Assert.DoesNotContain(
            ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles,
            template => roles.Exists(TenantA, template.RoleName));
    }

    [Theory]
    [InlineData(ProductIdentityLifecycleEntitlementGrantProfile.StewardRole)]
    [InlineData(ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole)]
    [InlineData(ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole)]
    public async Task Every_product_identity_role_name_collision_fails_before_any_profile_mutation(string roleName)
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        roles.SeedNonSystem(TenantA, roleName);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog),
            Actor));

        Assert.Empty(rolePerms.Rows);
        Assert.DoesNotContain(
            ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles,
            template => template.RoleName != roleName && roles.Exists(TenantA, template.RoleName));
    }

    [Fact]
    public async Task Inactive_lifecycle_profile_cleans_only_matching_module_grants_without_recreating_roles()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var allDeclared = ProductIdentityDeclaredKeys(catalog);
        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            allDeclared,
            Actor);

        var approverId = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole);
        var manualPermission = catalog.Single(permission =>
            permission.Key == ProductIdentityLifecycleEntitlementGrantProfile.GlobalProductsRead);
        rolePerms.Seed(RolePermission.ManualGrant(approverId, manualPermission.Id, TenantA, "operator"));

        var withoutLifecycle = allDeclared
            .Where(key => !ProductIdentityLifecycleEntitlementGrantProfile.PermissionKeys.Contains(key))
            .ToArray();
        await svc.GrantModuleWithKeysAsync(
            TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            withoutLifecycle,
            Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.RoleId == approverId
                                                       && grant.GrantSource == GrantSource.Module
                                                       && grant.SourceModuleCode == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == approverId && grant.GrantSource == GrantSource.Manual);
    }

    [Fact]
    public async Task Sync_with_keys_continues_independent_modules_but_throws_accumulated_failure()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        catalog.Add(new Permission("goldenslim", "records", "read", "Read", null));
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var invalidProductKeys = ProductIdentityDeclaredKeys(catalog)
            .Where(key => key != ProductIdentityLifecycleEntitlementGrantProfile.GskusSubmit)
            .ToArray();

        var failure = await Assert.ThrowsAsync<AggregateException>(() => svc.SyncTenantModulesWithKeysAsync(
            TenantA,
            [
                new EntitledModulePermissionKeys(ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, invalidProductKeys),
                new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read"])
            ],
            Actor));

        Assert.Single(failure.InnerExceptions);
        var adminId = roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole);
        Assert.Contains(rolePerms.KeysFor(adminId, catalog), key => key == "goldenslim.records.read");
        Assert.False(roles.Exists(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole));
    }

    // ------------------------------------------------------------------------------------------------ BL-573 (O-12)
    // WP-AUTH-BL573-01, CT decision A: the three stock-behaviour edit keys are an all-or-nothing optional set.
    // The contract's three keys, written out here — NOT read from the production constant, so a key dropped (or renamed)
    // there cannot shrink the test's own expectation with it.
    private static readonly string[] StockKeys =
        ["mdm.gskus.edit-stock-behaviour", "mdm.lskus.edit-stock-behaviour", "mdm.finished-goods.edit-stock-behaviour"];

    private static List<Permission> WithStockBehaviourKeys(List<Permission> catalog, params string[] keys)
    {
        IEnumerable<string> chosen = keys.Length == 0 ? StockKeys : keys;
        catalog.AddRange(chosen.Select(PermissionFor));
        return catalog;
    }

    private static IReadOnlyList<string> StockKeysHeldBy(FakeRolePermissionRepository rolePerms, List<Permission> catalog, Guid roleId)
        => rolePerms.Rows
            .Where(grant => grant.RoleId == roleId)
            .Select(grant => catalog.Single(permission => permission.Id == grant.PermissionId).Key)
            .Where(StockKeys.Contains)
            .ToList();

    [Fact]
    public async Task BL573_Todays_declaration_without_the_stock_keys_reconciles_and_the_steward_gets_none()
    {
        // The eighteen lifecycle keys of today's MDM manifest: valid, no crash on a catalog without the three keys.
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        var steward = roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole);
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == steward);
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, steward));
    }

    [Fact]
    public async Task BL573_All_three_stock_keys_declared_go_to_the_product_data_steward_only()
    {
        var catalog = WithStockBehaviourKeys(ProductIdentityLifecycleCompositeCatalog());
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.Equal(StockKeys.Order(StringComparer.Ordinal),
            StockKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole))
                .Order(StringComparer.Ordinal));
        // Viewer: a write key, never (read actions only). Admin: like the owned lifecycle write keys, dedicated roles only.
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole)));
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole)));
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole)));
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole)));
    }

    [Theory]
    [InlineData("mdm.gskus.edit-stock-behaviour")]
    [InlineData("mdm.gskus.edit-stock-behaviour", "mdm.lskus.edit-stock-behaviour")]
    [InlineData("mdm.lskus.edit-stock-behaviour", "mdm.finished-goods.edit-stock-behaviour")]
    public async Task BL573_One_or_two_of_the_stock_keys_are_refused_like_any_partial_set(params string[] partial)
    {
        var catalog = WithStockBehaviourKeys(ProductIdentityLifecycleCompositeCatalog(), partial);
        var (svc, roles, rolePerms) = BuildWith(catalog);

        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, ProductIdentityDeclaredKeys(catalog), Actor));

        Assert.Contains("stock-behaviour", refused.Message, StringComparison.Ordinal);
        Assert.Empty(rolePerms.Rows);
        _ = roles;
    }

    [Fact]
    public async Task BL573_All_three_plus_an_unknown_key_of_the_product_resources_is_refused()
    {
        var catalog = WithStockBehaviourKeys(ProductIdentityLifecycleCompositeCatalog());
        catalog.Add(PermissionFor("mdm.gskus.edit-everything"));
        var (svc, _, rolePerms) = BuildWith(catalog);

        await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, ProductIdentityDeclaredKeys(catalog), Actor));
        Assert.Empty(rolePerms.Rows);
    }

    [Fact]
    public async Task BL573_A_role_holding_the_provisional_key_gets_no_stock_key_backfilled()
    {
        // CT decision: no backfill. A custom role that edits GSKU identity (mdm.gskus.update — the provisional value of
        // the stock constant in S3) does not receive mdm.gskus.edit-stock-behaviour by the sync.
        var catalog = WithStockBehaviourKeys(ProductIdentityLifecycleCompositeCatalog());
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var update = catalog.Single(p => p.Key == ProductIdentityLifecycleEntitlementGrantProfile.GskusUpdate).Id;
        var customRole = Guid.NewGuid();
        rolePerms.Seed(RolePermission.ManualGrant(customRole, update, TenantA, "operator"));
        // An operator also gave the tenant Admin identity edit by hand — it still does not get stock edit.
        var admin = roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole);
        rolePerms.Seed(RolePermission.ManualGrant(admin, update, TenantA, "operator"));

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, customRole));
        Assert.Empty(StockKeysHeldBy(rolePerms, catalog, admin));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BL573_A_deactivation_snapshot_reconciles_whether_or_not_the_catalog_carries_the_stock_keys(bool catalogCarriesStockKeys)
    {
        // CT survivor C2: a deactivation snapshot carries neither the owned lifecycle keys nor the stock-behaviour keys,
        // and the authoritative set it is compared with must drop BOTH. If only the lifecycle keys were dropped, a catalog
        // that already carries the three stock keys (after S5) could never be deactivated: the exact-set check would
        // refuse the snapshot. The variant without the stock keys pins the snapshot shape itself.
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        if (catalogCarriesStockKeys)
        {
            WithStockBehaviourKeys(catalog);
        }
        var (svc, roles, rolePerms) = BuildWith(catalog);
        var snapshot = ProductIdentityDeclaredKeys(catalog)
            .Where(key => !ProductIdentityLifecycleEntitlementGrantProfile.PermissionKeys.Contains(key)
                          && !StockKeys.Contains(key))
            .ToArray();

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            snapshot, Actor);

        var stockIds = catalog.Where(p => StockKeys.Contains(p.Key)).Select(p => p.Id).ToHashSet();
        Assert.DoesNotContain(rolePerms.Rows, grant => stockIds.Contains(grant.PermissionId));
        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole));
    }

    [Fact]
    public async Task BL573_A_tenant_without_the_product_module_entitlement_gets_no_stock_key()
    {
        var catalog = WithStockBehaviourKeys(ProductIdentityLifecycleCompositeCatalog());
        catalog.Add(new("goldenslim", "records", "read", "", null));
        var (svc, _, rolePerms) = BuildWith(catalog);

        await svc.SyncTenantModulesAsync(TenantB, new[] { "goldenslim" }, Actor, CancellationToken.None);

        var stockIds = catalog.Where(p => StockKeys.Contains(p.Key))
            .Select(p => p.Id).ToHashSet();
        Assert.DoesNotContain(rolePerms.Rows, grant => stockIds.Contains(grant.PermissionId));
        Assert.Contains(rolePerms.Rows, grant => grant.SourceModuleCode == "goldenslim");
    }

    // ------------------------------------------------------------------------------------------------ BL-592
    // WP-MDM-PERMS-01 (CT decision): the item master keys (all six or none) and the product-master read contract (alone
    // or none). Written out — never read from the production constants.
    private static readonly string[] ItemKeys =
    [
        "mdm.items.read", "mdm.items.create", "mdm.items.update", "mdm.items.submit", "mdm.items.deactivate",
        "mdm.items.retire"
    ];

    private const string ProductMasterReadKey = "mdm.product-master.read";

    private static List<Permission> WithItemAndProductMasterKeys(List<Permission> catalog, IEnumerable<string>? itemKeys = null,
        bool productMaster = true)
    {
        catalog.AddRange((itemKeys ?? ItemKeys).Select(PermissionFor));
        if (productMaster) catalog.Add(PermissionFor(ProductMasterReadKey));
        return catalog;
    }

    private static IReadOnlyList<string> NewKeysHeldBy(FakeRolePermissionRepository rolePerms, List<Permission> catalog, Guid roleId)
        => rolePerms.Rows
            .Where(grant => grant.RoleId == roleId)
            .Select(grant => catalog.Single(permission => permission.Id == grant.PermissionId).Key)
            .Where(key => key.StartsWith("mdm.items.", StringComparison.Ordinal) || key == ProductMasterReadKey)
            .Order(StringComparer.Ordinal)
            .ToList();

    [Fact]
    public async Task BL592_Todays_declaration_without_item_or_product_master_keys_reconciles_and_nobody_gets_them()
    {
        var catalog = ProductIdentityLifecycleCompositeCatalog();
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.Contains(rolePerms.Rows, grant => grant.RoleId == roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole));
        Assert.DoesNotContain(rolePerms.Rows, grant =>
            catalog.Single(p => p.Id == grant.PermissionId).Key is var key && (key.StartsWith("mdm.items.") || key == ProductMasterReadKey));
    }

    // CT decision: with the module's entitlement the Admin receives all six item keys and the read contract; the Viewer
    // the two read keys only — never a write.
    [Fact]
    public async Task BL592_Declared_item_keys_and_read_contract_go_to_admin_in_full_and_to_viewer_as_reads()
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog());
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.Equal(ItemKeys.Append(ProductMasterReadKey).Order(StringComparer.Ordinal),
            NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole)));
        Assert.Equal(new[] { "mdm.items.read", ProductMasterReadKey }.Order(StringComparer.Ordinal),
            NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole)));
    }

    [Theory]
    [InlineData("mdm.items.read")]
    [InlineData("mdm.items.read", "mdm.items.create", "mdm.items.update", "mdm.items.submit", "mdm.items.deactivate")]
    [InlineData("mdm.items.retire", "mdm.items.deactivate")]
    public async Task BL592_One_to_five_item_keys_are_refused_like_any_partial_set(params string[] partial)
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), partial);
        var (svc, _, rolePerms) = BuildWith(catalog);

        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, ProductIdentityDeclaredKeys(catalog), Actor));

        // FIX1: the refusal names the missing keys — not a fixed text that every refusal shares.
        Assert.Contains($"Missing: [{string.Join(", ", ItemKeys.Except(partial).Order(StringComparer.Ordinal))}].",
            refused.Message, StringComparison.Ordinal);
        Assert.Contains("Unexpected: [].", refused.Message, StringComparison.Ordinal);
        Assert.Empty(rolePerms.Rows);
    }

    // An action the code does not check is a stale or wrong manifest, never a key the rule ignores.
    [Theory]
    [InlineData("mdm.items.reactivate")]
    [InlineData("mdm.product-master.write")]
    public async Task BL592_An_unknown_item_or_product_master_action_is_refused(string unknown)
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog());
        catalog.Add(PermissionFor(unknown));
        var (svc, _, rolePerms) = BuildWith(catalog);

        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, ProductIdentityDeclaredKeys(catalog), Actor));
        Assert.Contains($"Unexpected: [{unknown}].", refused.Message, StringComparison.Ordinal);
        Assert.Contains("Missing: [].", refused.Message, StringComparison.Ordinal);
        Assert.Empty(rolePerms.Rows);
    }

    // The two optional parts are independent: the item keys without the read contract (S5 before S4's manifest) and the
    // read contract without the item keys both reconcile.
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task BL592_Item_keys_and_the_read_contract_are_independent_optional_parts(bool items, bool productMaster)
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), items ? ItemKeys : [], productMaster);
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        var expected = (items ? ItemKeys : []).Concat(productMaster ? [ProductMasterReadKey] : Array.Empty<string>())
            .Order(StringComparer.Ordinal);
        Assert.Equal(expected, NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole)));
    }

    // CT decision A: the key reaches roles ONLY through the module's declaration (manifest → Platform catalog → Auth sync;
    // the MDM manifest step after S4 / S5). For this module the catalog IS the declaration — the sync refuses a declared
    // set that differs from the active module catalog (EntitlementPermissionSyncService "complete active module descriptor
    // set") — so "not yet declared" means "not in the module catalog". In that state, today's: the read contract is
    // granted to nobody, nothing is refused, and the item keys still reach Admin and Viewer.
    [Fact]
    public async Task BL592_An_undeclared_read_contract_is_granted_to_nobody_and_refuses_nothing()
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), ItemKeys, productMaster: false);
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant =>
            catalog.Single(p => p.Id == grant.PermissionId).Key.StartsWith("mdm.product-master.", StringComparison.Ordinal));
        Assert.Equal(ItemKeys.Order(StringComparer.Ordinal),
            NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole)));
        Assert.Equal(["mdm.items.read"], NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole)));
    }

    // ------------------------------------------------------------------------------------------- BL-592 FIX1
    private const string ItemsWithdrawKey = "mdm.items.withdraw";

    // Item 1 (CT decision): S2 adds mdm.items.withdraw. The six + withdraw reconcile; Admin holds all seven item keys and
    // the read contract (8), Viewer the two reads only — withdraw is not a read. (Only-the-maker-withdraws is MDM's rule.)
    [Fact]
    public async Task BL592_FIX1_Six_item_keys_and_withdraw_reconcile_admin_eight_and_viewer_two()
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), ItemKeys.Append(ItemsWithdrawKey));
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        var admin = NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole));
        Assert.Equal(ItemKeys.Append(ItemsWithdrawKey).Append(ProductMasterReadKey).Order(StringComparer.Ordinal), admin);
        Assert.Equal(8, admin.Count);
        Assert.Equal(new[] { "mdm.items.read", ProductMasterReadKey }.Order(StringComparer.Ordinal),
            NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole)));
    }

    // absent: the item keys left out next to withdraw; "all" = withdraw alone.
    [Theory]
    [InlineData("all")]
    [InlineData("mdm.items.retire")]
    [InlineData("mdm.items.read mdm.items.create")]
    public async Task BL592_FIX1_Withdraw_without_all_six_item_keys_is_refused_by_name(string absent)
    {
        var expectedMissing = absent == "all" ? ItemKeys : absent.Split(' ');
        var declaredItems = ItemKeys.Except(expectedMissing).Append(ItemsWithdrawKey).ToArray();
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), declaredItems);
        var (svc, _, rolePerms) = BuildWith(catalog);

        var refused = await Assert.ThrowsAsync<InvalidOperationException>(() => svc.GrantModuleWithKeysAsync(TenantA,
            ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode, ProductIdentityDeclaredKeys(catalog), Actor));

        Assert.Contains($"Missing: [{string.Join(", ", expectedMissing.Order(StringComparer.Ordinal))}].",
            refused.Message, StringComparison.Ordinal);
        Assert.Empty(rolePerms.Rows);
    }

    // Item 2: the read contract catalogued under ANOTHER module (brand-product-master) while the product module declares
    // the six item keys only. The product sync succeeds and no role holds the key — this goes red the day the grant is
    // made by key prefix instead of by the module's declaration (mutation P3).
    [Fact]
    public async Task BL592_FIX1_A_read_contract_catalogued_under_another_module_is_granted_to_nobody_by_the_product_sync()
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog(), ItemKeys, productMaster: false);
        var foreign = new Permission("mdm", "product-master", "read", "Read Product Master", null,
            moduleOverride: "brand-product-master", scope: PermissionScope.Tenant);
        catalog.Add(foreign);
        Assert.DoesNotContain(ProductMasterReadKey, ProductIdentityDeclaredKeys(catalog));
        var (svc, roles, rolePerms) = BuildWith(catalog);

        await svc.GrantModuleWithKeysAsync(TenantA, ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode,
            ProductIdentityDeclaredKeys(catalog), Actor);

        Assert.DoesNotContain(rolePerms.Rows, grant => grant.PermissionId == foreign.Id);
        Assert.Equal(ItemKeys.Order(StringComparer.Ordinal),
            NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.AdminRole)));
        Assert.Equal(["mdm.items.read"], NewKeysHeldBy(rolePerms, catalog, roles.IdOf(TenantA, DefaultRolePermissionTemplate.ViewerRole)));
    }

    [Fact]
    public async Task BL592_A_tenant_without_the_product_module_entitlement_gets_neither()
    {
        var catalog = WithItemAndProductMasterKeys(ProductIdentityLifecycleCompositeCatalog());
        catalog.Add(new("goldenslim", "records", "read", "", null));
        var (svc, _, rolePerms) = BuildWith(catalog);

        await svc.SyncTenantModulesAsync(TenantB, new[] { "goldenslim" }, Actor, CancellationToken.None);

        var newIds = catalog.Where(p => ItemKeys.Contains(p.Key) || p.Key == ProductMasterReadKey).Select(p => p.Id).ToHashSet();
        Assert.DoesNotContain(rolePerms.Rows, grant => newIds.Contains(grant.PermissionId));
        Assert.Contains(rolePerms.Rows, grant => grant.SourceModuleCode == "goldenslim");
    }

    private static IReadOnlyList<string> ProductRoleKeys(
        FakeRoleRepository roles,
        FakeRolePermissionRepository rolePerms,
        List<Permission> catalog,
        string roleName)
    {
        var roleId = roles.IdOf(TenantA, roleName);
        return rolePerms.Rows
            .Where(grant => grant.RoleId == roleId
                            && grant.GrantSource == GrantSource.Module
                            && grant.SourceModuleCode == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode)
            .Select(grant => catalog.Single(permission => permission.Id == grant.PermissionId).Key)
            .ToList();
    }

    private static List<Permission> ProductIdentityLifecycleCompositeCatalog() =>
    [
        .. ProductIdentityLifecycleEntitlementGrantProfile.BasePermissionKeys.Select(PermissionFor),
        .. ProductIdentityLifecycleEntitlementGrantProfile.PermissionKeys.Select(PermissionFor),
        .. ProductIdentityLifecycleEntitlementGrantProfile.NonHumanPermissionKeys.Select(PermissionFor),
        .. ProductAbbreviationEntitlementGrantProfile.PermissionKeys.Select(PermissionFor),
        .. ProductLegalEntityScopeEntitlementGrantProfile.PermissionKeys.Select(PermissionFor),
        new("mdm", "brands", "read", "Read Brands", null,
            moduleOverride: "brand-product-master", scope: PermissionScope.Tenant),
        new("platform", "work-aggregation.inbox", "view", "Inbox", null,
            moduleOverride: "work-aggregation", scope: PermissionScope.Tenant),
        new("platform", "workflow.instances", "start", "Start", null,
            moduleOverride: "workflow", scope: PermissionScope.Tenant),
        new("platform", "workflow.tasks", "approve", "Approve", null,
            moduleOverride: "workflow", scope: PermissionScope.Tenant),
        new("platform", "workflow.tasks", "reject", "Reject", null,
            moduleOverride: "workflow", scope: PermissionScope.Tenant)
    ];

    private static string[] ProductIdentityDeclaredKeys(IEnumerable<Permission> catalog)
        => catalog
            .Where(permission =>
                permission.Module == ProductIdentityLifecycleEntitlementGrantProfile.ModuleCode
                || ProductIdentityLifecycleEntitlementGrantProfile.IsDeclaredCrossModuleDependencyKey(permission.Key))
            .Select(permission => permission.Key)
            .ToArray();

    private static List<Permission> ProductItemSkuMasterCompositeCatalog() =>
    [
        new("mdm", "global-products", "read", "Read Global Products", null, moduleOverride: "product-item-sku-master"),
        new("mdm", "global-products", "create", "Create Global Products", null, moduleOverride: "product-item-sku-master"),
        .. ProductAbbreviationEntitlementGrantProfile.PermissionKeys.Select(key => PermissionFor(key)),
        .. ProductLegalEntityScopeEntitlementGrantProfile.PermissionKeys.Select(key => PermissionFor(key))
    ];

    private static Permission PermissionFor(string key)
    {
        var separator = key.LastIndexOf('.');
        return new Permission(
            "mdm",
            key["mdm.".Length..separator],
            key[(separator + 1)..],
            key,
            null,
            moduleOverride: ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode);
    }

    private static (EntitlementPermissionSyncService svc, FakeRoleRepository roles, FakeRolePermissionRepository rolePerms) BuildWith(
        List<Permission> catalog,
        bool throwRepositoryCancellation = false)
    {
        var roles = new FakeRoleRepository(TenantA, TenantB);
        var rolePerms = new FakeRolePermissionRepository();
        var svc = new EntitlementPermissionSyncService(
            new FakePermissionRepository(catalog, throwRepositoryCancellation),
            roles,
            rolePerms,
            new PpmEntitlementPermissionPolicy(),
            WarehouseWorld.UnusedRoleAudit,
            WarehouseWorld.UnusedAuthAudit,
            NullLogger<EntitlementPermissionSyncService>.Instance);
        return (svc, roles, rolePerms);
    }

    /// <summary>
    /// The shared catalog plus real PPM permissions (Module = ppm). Without them the two BL-360 grant-side theories
    /// cannot fail: a lower-case "ppm" that slips past the gate finds nothing to grant, and <c>Assert.Empty</c> passes
    /// anyway. Measured by the Control Tower (2026-09-11): with both grant gates reverted to the exact-case
    /// <c>Applies</c>, all 38 tests in this class stayed green before this catalog was added.
    /// </summary>
    private static List<Permission> CatalogWithPpm() =>
    [
        .. Catalog(),
        new("ppm", "portfolios", "read", "Read Portfolio", null, moduleOverride: "ppm"),
        new("ppm", "portfolios", "update", "Update Portfolio", null, moduleOverride: "ppm")
    ];

    private static readonly List<Permission> SharedCatalog = Catalog();
    private static Guid CatalogPermissionId(string key) => SharedCatalog.Single(p => p.Key == key).Id;

    private static (EntitlementPermissionSyncService svc, FakeRoleRepository roles, FakeRolePermissionRepository rolePerms, List<Permission> catalog) Build()
    {
        var catalog = SharedCatalog;
        var roles = new FakeRoleRepository(TenantA, TenantB);
        var rolePerms = new FakeRolePermissionRepository();
        var svc = new EntitlementPermissionSyncService(new FakePermissionRepository(catalog), roles, rolePerms, new PpmEntitlementPermissionPolicy(), WarehouseWorld.UnusedRoleAudit, WarehouseWorld.UnusedAuthAudit, NullLogger<EntitlementPermissionSyncService>.Instance);
        return (svc, roles, rolePerms, catalog);
    }

    private sealed class FakeRoleRepository : IRoleRepository
    {
        private readonly Dictionary<(Guid, string), Role> _roles = new();

        public FakeRoleRepository(params Guid[] tenants)
        {
            foreach (var t in tenants)
            {
                foreach (var name in new[] { "Admin", "Viewer", "Custom" })
                {
                    var role = new Role(name, name, null, t);
                    role.MarkAsSystem();
                    _roles[(t, name)] = role;
                }
            }
        }

        public Guid IdOf(Guid tenantId, string name) => _roles[(tenantId, name)].Id;

        public bool Exists(Guid tenantId, string name) => _roles.ContainsKey((tenantId, name));

        public void SeedNonSystem(Guid tenantId, string name)
            => _roles[(tenantId, name)] = new Role(name, name, null, tenantId);

        public Task<Role?> GetByNameAndTenantAsync(string name, Guid tenantId, CancellationToken ct)
            => Task.FromResult(_roles.TryGetValue((tenantId, name), out var r) ? r : null);

        public Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<Role>> GetAllByTenantAsync(Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> CreateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpsertSystemRoleAsync(string name, string displayName, string? description, Guid tenantId, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (_roles.TryGetValue((tenantId, name), out var existing))
            {
                return Task.FromResult(existing);
            }

            var role = new Role(name, displayName, description, tenantId);
            role.MarkAsSystem();
            _roles[(tenantId, name)] = role;
            return Task.FromResult(role);
        }
        public Task<Role> UpdateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, Guid tenantId, string deletedBy, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class FakePermissionRepository(List<Permission> catalog, bool throwCancellation = false) : IPermissionRepository
    {
        public Task<IEnumerable<Permission>> GetAllAsync(CancellationToken ct)
        {
            if (throwCancellation)
            {
                throw new OperationCanceledException();
            }
            ct.ThrowIfCancellationRequested();
            return Task.FromResult<IEnumerable<Permission>>(catalog);
        }
        public Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission?> GetByKeyAsync(string key, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission?> GetByKeyIncludingDeletedAsync(string key, CancellationToken ct) => throw new NotSupportedException();
        public Task ReactivateAsync(Guid id, string displayName, string? description, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<Permission>> GetByModuleAsync(string module, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission> CreateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task UpdateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct) => throw new NotSupportedException();
    }

    private sealed class FakeRolePermissionRepository : IRolePermissionRepository
    {
        public List<RolePermission> Rows { get; } = [];

        // Opt-in mirror of the Mongo unique index (RoleId, PermissionId, TenantId): when on, AssignAsync throws
        // on a duplicate exactly like a real E11000. Off by default so unrelated tests are unaffected.
        public bool EnforceUniqueIndex { get; set; }
        public bool DropAssignments { get; set; }

        public void Seed(RolePermission rp) => Rows.Add(rp);

        public IEnumerable<string> KeysFor(Guid roleId, List<Permission> catalog) =>
            Rows.Where(rp => rp.RoleId == roleId).Select(rp => catalog.Single(p => p.Id == rp.PermissionId).Key);

        public Task AssignAsync(RolePermission rolePermission, CancellationToken ct)
        {
            if (DropAssignments)
            {
                return Task.CompletedTask;
            }

            if (EnforceUniqueIndex && Rows.Any(rp =>
                    rp.RoleId == rolePermission.RoleId
                    && rp.PermissionId == rolePermission.PermissionId
                    && rp.TenantId == rolePermission.TenantId
                    && !rp.IsDeleted))
            {
                throw new InvalidOperationException("E11000 duplicate key (RoleId, PermissionId, TenantId).");
            }

            Rows.Add(rolePermission);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<RolePermission>> GetByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<RolePermission>>(
                Rows.Where(rp => rp.RoleId == roleId && rp.TenantId == tenantId && !rp.IsDeleted).ToList());

        public Task RemoveByIdAsync(Guid id, Guid tenantId, CancellationToken ct)
        {
            Rows.RemoveAll(rp => rp.Id == id && rp.TenantId == tenantId);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<string>> GetPermissionsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetPermissionsByRolesAsync(List<Guid> roleIds, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task RevokeAsync(Guid roleId, Guid permissionId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<long> RemoveByPermissionIdAsync(Guid permissionId, CancellationToken ct) => Task.FromResult(0L);
    }
}

// ════════════════════════════════════════════════════════════════════════════════════════════════════════════════════
// MOD-0018-FU31 — the PUTAWAY-PICKING-PACKING depot path over in-memory repositories and the PRODUCTION audit recorders
// (RoleAuditRecorder over RbacAuditRecorder over an in-memory IAuthAuditService). Real-Mongo evidence is in
// PutawayPickingPackingPermissionOnboardingMongoTests.
// ════════════════════════════════════════════════════════════════════════════════════════════════════════════════════

/// <summary>An in-memory tenant world for the depot path: catalog, roles, grants with the unique (role, permission, tenant)
/// index, the local audit log (create-if-absent by id) and a recording Platform forwarder.</summary>
internal sealed class WarehouseWorld
{
    public const string Depot = PutawayPickingPackingEntitlementGrantProfile.ModuleCode;

    public static readonly IRoleAuditRecorder UnusedRoleAudit = new RefusingRoleAudit();
    public static readonly IAuthAuditService UnusedAuthAudit = new RefusingAuthAudit();

    public Guid TenantA { get; } = Guid.NewGuid();
    public Guid TenantB { get; } = Guid.NewGuid();
    public MemPermissions Permissions { get; }
    public MemRoles Roles { get; } = new();
    public MemGrants Grants { get; } = new();
    public MemAudit Audit { get; } = new();
    public Testing.RecordingPlatformAuditForwarder Forwarder { get; } = new();
    public IPlatformAuditForwarder? ForwarderOverride { get; set; }
    public Testing.CapturingLoggerProvider Logs { get; } = new();

    public WarehouseWorld(IEnumerable<Permission> catalog)
    {
        Permissions = new MemPermissions(catalog.ToList());
        foreach (var tenant in new[] { TenantA, TenantB })
        {
            Roles.AddSystem(tenant, "Admin");
            Roles.AddSystem(tenant, "Viewer");
        }
    }

    public IRoleAuditRecorder Recorder() => new RoleAuditRecorder(
        new RbacAuditRecorder(Audit, new NoUser(), Logs.CreateLogger<RbacAuditRecorder>()),
        ForwarderOverride ?? Forwarder,
        Logs.CreateLogger<RoleAuditRecorder>());

    public EntitlementPermissionSyncService Service(IRoleAuditRecorder? recorder = null) => new(
        Permissions, Roles, Grants, new PpmEntitlementPermissionPolicy(), recorder ?? Recorder(), Audit,
        Logs.CreateLogger<EntitlementPermissionSyncService>());

    // ── catalogs ────────────────────────────────────────────────────────────────────────────────────────────────────
    public static Permission Warehouse(string key, string module = Depot, PermissionScope scope = PermissionScope.Tenant)
    {
        var lastDot = key.LastIndexOf('.');
        var firstDot = key.IndexOf('.');
        return new Permission(key[..firstDot], key[(firstDot + 1)..lastDot], key[(lastDot + 1)..], key, null, moduleOverride: module, scope: scope);
    }

    public static List<Permission> Catalog20() => PutawayPickingPackingEntitlementGrantProfileTests.Fixture20.Select(k => Warehouse(k)).ToList();

    public static List<Permission> Generic(string module, string resource) =>
    [
        new(module, resource, "read", $"Read {resource}", null, moduleOverride: module),
        new(module, resource, "create", $"Create {resource}", null, moduleOverride: module)
    ];

    public static List<Permission> ProductAbbreviation() =>
    [
        new("mdm", "global-products", "read", "Read Global Products", null, moduleOverride: ProductAbbreviationEntitlementGrantProfile.ModuleCode),
        new("mdm", "global-products", "create", "Create Global Products", null, moduleOverride: ProductAbbreviationEntitlementGrantProfile.ModuleCode),
        .. ProductAbbreviationEntitlementGrantProfile.PermissionKeys.Select(key => new Permission("mdm", "product-abbreviations",
            key[(key.LastIndexOf('.') + 1)..], key, null, moduleOverride: ProductAbbreviationEntitlementGrantProfile.ModuleCode))
    ];

    // ── reads ───────────────────────────────────────────────────────────────────────────────────────────────────────
    public string KeyOf(Guid permissionId) => Permissions.All.Single(p => p.Id == permissionId).Key;
    public Guid IdOf(string key) => Permissions.All.Single(p => p.Key == key).Id;
    public Role? Role(Guid tenant, string name) => Roles.Find(tenant, name);

    public string[] Keys(Guid tenant, string roleName)
    {
        var role = Role(tenant, roleName);
        return role is null
            ? []
            : Grants.Rows.Where(g => g.RoleId == role.Id && g.TenantId == tenant && !g.IsDeleted).Select(g => KeyOf(g.PermissionId)).Order(StringComparer.Ordinal).ToArray();
    }

    public List<RolePermission> RowsOf(Guid tenant, string roleName)
    {
        var role = Role(tenant, roleName);
        return role is null ? [] : Grants.Rows.Where(g => g.RoleId == role.Id && g.TenantId == tenant && !g.IsDeleted).ToList();
    }

    public RolePermission Seed(Guid tenant, string roleName, string key, GrantSource source, string? sourceModule = null)
    {
        var role = Role(tenant, roleName) ?? throw new InvalidOperationException(roleName);
        var row = source switch
        {
            GrantSource.Module => RolePermission.ModuleGrant(role.Id, IdOf(key), tenant, "seed", sourceModule ?? Depot),
            GrantSource.Manual => RolePermission.ManualGrant(role.Id, IdOf(key), tenant, "seed"),
            _ => RolePermission.SystemGrant(role.Id, IdOf(key), tenant, "seed")
        };
        Grants.Rows.Add(row);
        return row;
    }

    public List<AuthAuditLog> Rows(string eventName, Guid tenant) => Audit.Rows.Where(r => r.EventName == eventName && r.TenantId == tenant).ToList();

    public static System.Text.Json.JsonElement Body(AuthAuditLog row) => System.Text.Json.JsonDocument.Parse(row.Metadata).RootElement;

    // ── fakes ───────────────────────────────────────────────────────────────────────────────────────────────────────
    internal sealed class NoUser : ICurrentUserAccessor { public Guid? UserId => null; }

    internal sealed class MemPermissions(List<Permission> catalog) : IPermissionRepository
    {
        public List<Permission> All { get; } = catalog;
        public Task<IEnumerable<Permission>> GetAllAsync(CancellationToken ct) => Task.FromResult<IEnumerable<Permission>>(All.Where(p => !p.IsDeleted).ToList());
        public Task<Permission?> GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(All.FirstOrDefault(p => p.Id == id && !p.IsDeleted));
        public Task<Permission?> GetByKeyAsync(string key, CancellationToken ct) => Task.FromResult(All.FirstOrDefault(p => p.Key == key && !p.IsDeleted));
        public Task<Permission?> GetByKeyIncludingDeletedAsync(string key, CancellationToken ct) => throw new NotSupportedException();
        public Task ReactivateAsync(Guid id, string displayName, string? description, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<Permission>> GetByModuleAsync(string module, CancellationToken ct) => throw new NotSupportedException();
        public Task<Permission> CreateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task UpdateAsync(Permission permission, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, CancellationToken ct) { All.Single(p => p.Id == id).IsDeleted = true; return Task.CompletedTask; }
    }

    internal sealed class MemRoles : IRoleRepository
    {
        public List<Role> All { get; } = [];
        public int Creations { get; private set; }

        public Role AddSystem(Guid tenant, string name, string? displayName = null, string? description = null)
        {
            var role = new Role(name, displayName ?? name, description, tenant);
            role.MarkAsSystem();
            All.Add(role);
            return role;
        }

        public Role AddCustom(Guid tenant, string name, string displayName, string description)
        {
            var role = new Role(name, displayName, description, tenant);
            All.Add(role);
            return role;
        }

        public Role? Find(Guid tenant, string name) => All.FirstOrDefault(r => r.TenantId == tenant && r.Name == name && !r.IsDeleted);

        public Task<Role?> GetByNameAndTenantAsync(string name, Guid tenantId, CancellationToken ct) => Task.FromResult(Find(tenantId, name));
        public Task<Role?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct)
            => Task.FromResult(All.FirstOrDefault(r => r.Id == id && r.TenantId == tenantId && !r.IsDeleted));
        public Task<IEnumerable<Role>> GetAllByTenantAsync(Guid tenantId, CancellationToken ct) => Task.FromResult<IEnumerable<Role>>(All.Where(r => r.TenantId == tenantId).ToList());
        public Task<Role> CreateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task<Role> UpsertSystemRoleAsync(string name, string displayName, string? description, Guid tenantId, CancellationToken ct)
            => Task.FromResult(Find(tenantId, name) ?? AddSystem(tenantId, name, displayName, description));
        public Task<SystemRoleProvisioning> CreateSystemRoleIfMissingAsync(string name, string displayName, string? description, Guid tenantId, CancellationToken ct)
        {
            var existing = Find(tenantId, name);
            if (existing is not null) return Task.FromResult(new SystemRoleProvisioning(existing, false));
            Creations++;
            return Task.FromResult(new SystemRoleProvisioning(AddSystem(tenantId, name, displayName, description), true));
        }
        public Task<Role> UpdateAsync(Role role, CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(Guid id, Guid tenantId, string deletedBy, CancellationToken ct) => throw new NotSupportedException();
    }

    internal sealed class MemGrants : IRolePermissionRepository
    {
        public List<RolePermission> Rows { get; } = [];
        public int Removals { get; private set; }

        public Task AssignAsync(RolePermission rolePermission, CancellationToken ct)
        {
            if (Rows.Any(g => g.RoleId == rolePermission.RoleId && g.PermissionId == rolePermission.PermissionId && g.TenantId == rolePermission.TenantId))
                throw new Diten.AuthService.Application.Common.Exceptions.DuplicateRolePermissionException(
                    rolePermission.RoleId, rolePermission.PermissionId, new InvalidOperationException("E11000"));
            Rows.Add(rolePermission);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<RolePermission>> GetByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct)
            => Task.FromResult<IReadOnlyList<RolePermission>>(Rows.Where(g => g.RoleId == roleId && g.TenantId == tenantId && !g.IsDeleted).ToList());

        public Task RemoveByIdAsync(Guid id, Guid tenantId, CancellationToken ct)
        {
            Rows.RemoveAll(g => g.Id == id && g.TenantId == tenantId);
            return Task.CompletedTask;
        }

        public Task<bool> TryRemoveByIdAsync(Guid id, Guid tenantId, DateTime assignedAt, CancellationToken ct)
        {
            var removed = Rows.RemoveAll(g => g.Id == id && g.TenantId == tenantId) == 1;
            if (removed) Removals++;
            return Task.FromResult(removed);
        }

        public Task<IEnumerable<string>> GetPermissionsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetPermissionsByRolesAsync(List<Guid> roleIds, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task RevokeAsync(Guid roleId, Guid permissionId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
        public Task<long> RemoveByPermissionIdAsync(Guid permissionId, CancellationToken ct) => Task.FromResult((long)Rows.RemoveAll(g => g.PermissionId == permissionId));
    }

    /// <summary>The local audit log: create-if-absent by id (the Mongo _id), tenant-bounded reads, optional write failure.</summary>
    internal sealed class MemAudit : IAuthAuditService
    {
        public List<AuthAuditLog> Rows { get; } = [];
        public Func<string, string, bool>? FailWrite { get; set; }

        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => throw new NotSupportedException();
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default)
        {
            Rows.Add(new AuthAuditLog(eventName, userId ?? Guid.Empty, tenantId, metadata));
            return Task.CompletedTask;
        }

        public Task<bool> WriteOnceAsync(Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default)
        {
            if (FailWrite?.Invoke(eventName, metadata) == true) throw new TimeoutException("authAuditLogs write failed (injected).");
            if (Rows.Any(r => r.Id == auditId)) return Task.FromResult(false);
            Rows.Add(new AuthAuditLog(eventName, userId ?? Guid.Empty, tenantId, metadata) { Id = auditId });
            return Task.FromResult(true);
        }

        public Task<bool> ExistsAsync(Guid auditId, Guid tenantId, CancellationToken ct = default)
            => Task.FromResult(Rows.Any(r => r.Id == auditId && r.TenantId == tenantId));

        public Task<IReadOnlyList<AuthAuditLog>> ListByEventAsync(string eventName, Guid tenantId, CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<AuthAuditLog>>(Rows.Where(r => r.EventName == eventName && r.TenantId == tenantId).ToList());
    }

    private sealed class RefusingRoleAudit : IRoleAuditRecorder
    {
        public Task RecordAsync(string eventName, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> metadata, CancellationToken ct = default)
            => throw new NotSupportedException("The product paths of these tests never audit.");
    }

    private sealed class RefusingAuthAudit : IAuthAuditService
    {
        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => throw new NotSupportedException();
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) => throw new NotSupportedException();
    }
}

/// <summary>An IRoleAuditRecorder spy over the production recorder: which events passed through IRoleAuditRecorder.</summary>
internal sealed class SpyRoleAudit(IRoleAuditRecorder inner) : IRoleAuditRecorder
{
    public List<string> Events { get; } = [];
    public Task RecordAsync(string eventName, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> metadata, CancellationToken ct = default)
    {
        Events.Add(eventName);
        return inner.RecordAsync(eventName, tenantId, roleId, metadata, ct);
    }

    public Task<bool> RecordOnceAsync(Guid auditId, string eventName, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> metadata, CancellationToken ct = default)
    {
        Events.Add(eventName);
        return inner.RecordOnceAsync(auditId, eventName, tenantId, roleId, metadata, ct);
    }
}

public sealed class PutawayPickingPackingEntitlementSyncTests
{
    private const string Depot = WarehouseWorld.Depot;
    private const string Outbound = PutawayPickingPackingEntitlementGrantProfile.PersonalDataReadKey;
    private static readonly IReadOnlyDictionary<string, string[]> Expected = PutawayPickingPackingEntitlementGrantProfileTests.Expected20;
    private static readonly string[] Fixture20 = PutawayPickingPackingEntitlementGrantProfileTests.Fixture20.ToArray();
    private static readonly string[] AllRoles = ["Admin", "Viewer", "WarehouseSupervisor", "ShippingPlanner", "WarehouseOperator"];

    private static WarehouseWorld World(params IEnumerable<Permission>[] extra)
        => new(WarehouseWorld.Catalog20().Concat(extra.SelectMany(e => e)));

    private static void AssertTable(WarehouseWorld w, Guid tenant, IReadOnlyDictionary<string, string[]>? expected = null)
    {
        foreach (var role in AllRoles)
        {
            Assert.Equal((expected ?? Expected)[role], w.Keys(tenant, role));
            Assert.All(w.RowsOf(tenant, role), g =>
            {
                Assert.Equal(GrantSource.Module, g.GrantSource);
                Assert.Equal(Depot, g.SourceModuleCode);
                Assert.Equal(tenant, g.TenantId);
            });
        }
        foreach (var name in AllRoles.Skip(2)) Assert.True(w.Role(tenant, name)!.IsSystem);
    }

    // ── AC-2: three entry paths, the module code as the manifest spells it, padded; no user assignment ───────────────
    // Sabotage (df): the profile branch in GrantPermissionsToRolesAsync removed → general loop, no dedicated roles → red.
    [Theory]
    [InlineData("GrantModuleAsync", "putaway-picking-packing")]
    [InlineData("GrantModuleAsync", "PUTAWAY-PICKING-PACKING")]
    [InlineData("GrantModuleWithKeysAsync", "PUTAWAY-PICKING-PACKING")]
    [InlineData("GrantModuleWithKeysAsync", "  PUTAWAY-PICKING-PACKING  ")]
    [InlineData("SyncTenantModulesWithKeysAsync", "PUTAWAY-PICKING-PACKING")]
    [InlineData("SyncTenantModulesAsync", " putaway-picking-packing ")]
    public async Task AC2_each_entry_path_reconciles_exactly_the_convention_table(string path, string code)
    {
        var w = World();
        var svc = w.Service();
        switch (path)
        {
            case "GrantModuleAsync": await svc.GrantModuleAsync(w.TenantA, code, "t"); break;
            case "GrantModuleWithKeysAsync": await svc.GrantModuleWithKeysAsync(w.TenantA, code, Fixture20, "t"); break;
            case "SyncTenantModulesWithKeysAsync": await svc.SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys(code, Fixture20)], "t"); break;
            default: await svc.SyncTenantModulesAsync(w.TenantA, [code], "t"); break;
        }

        AssertTable(w, w.TenantA);
        Assert.Equal([20, 4, 20, 6, 7], AllRoles.Select(r => w.Keys(w.TenantA, r).Length).ToArray());
        Assert.Empty(w.Grants.Rows.Where(g => g.TenantId == w.TenantB));
        Assert.Null(w.Role(w.TenantB, "WarehouseSupervisor"));
    }

    // AC-27 (ii) — the sync service never takes a user-role repository: it cannot assign a user.
    [Fact]
    public void AC27_ii_the_sync_service_constructor_takes_no_user_role_repository()
    {
        var parameters = typeof(EntitlementPermissionSyncService).GetConstructors().Single().GetParameters();
        Assert.DoesNotContain(parameters, p => p.ParameterType == typeof(IUserRoleRepository));
        Assert.DoesNotContain(typeof(EntitlementPermissionSyncService).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic),
            f => f.FieldType == typeof(IUserRoleRepository));
    }

    // AC-3 (sync half) — sabotage (dx): the outbound read added to the Operator template → red.
    [Fact]
    public async Task AC3_the_Operator_gets_exactly_seven_keys_and_never_the_outbound_read()
    {
        var w = World();
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.Equal(7, w.Keys(w.TenantA, "WarehouseOperator").Length);
        Assert.DoesNotContain(Outbound, w.Keys(w.TenantA, "WarehouseOperator"));
        Assert.DoesNotContain(Outbound, w.Keys(w.TenantA, "Viewer"));
        foreach (var role in AllRoles)
        {
            var holdsResolve = w.Keys(w.TenantA, role).Any(k => k.EndsWith(".resolve", StringComparison.Ordinal));
            Assert.Equal(role is "Admin" or "WarehouseSupervisor", holdsResolve);
        }
    }

    // AC-4 — Manual rows survive two syncs with the same id and source.
    // Sabotage: the plan's removal filter reduced to !desiredIds.Contains → the Viewer's Manual row is deleted → red.
    [Fact]
    public async Task AC4_manual_rows_on_the_Viewer_and_on_a_custom_role_are_kept_across_two_syncs()
    {
        var w = World();
        w.Roles.AddCustom(w.TenantA, "Dispatch", "Dispatch", "custom");
        var viewerManual = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Manual);
        var customManual = w.Seed(w.TenantA, "Dispatch", Outbound, GrantSource.Manual);
        Assert.Null(viewerManual.SourceModuleCode);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        var v = Assert.Single(w.RowsOf(w.TenantA, "Viewer"), g => g.PermissionId == w.IdOf(Outbound));
        Assert.Equal((viewerManual.Id, GrantSource.Manual), (v.Id, v.GrantSource));
        var c = Assert.Single(w.RowsOf(w.TenantA, "Dispatch"));
        Assert.Equal((customManual.Id, GrantSource.Manual), (c.Id, c.GrantSource));
    }

    // AC-5 — the old Module row on the Viewer goes; Manual, the other four reads, System and other modules' rows stay.
    // Sabotage: the Viewer exclusion removed from the profile's Viewer set → the row stays → red.
    [Fact]
    public async Task AC5_the_sync_removes_the_Viewers_old_module_outbound_row_and_keeps_everything_else()
    {
        var w = World(WarehouseWorld.Generic("goldenslim", "records"));
        w.Roles.AddCustom(w.TenantA, "Dispatch", "Dispatch", "custom");
        var old = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Module, Depot);
        var manual = w.Seed(w.TenantA, "Dispatch", Outbound, GrantSource.Manual);
        var other = w.Seed(w.TenantA, "Viewer", "goldenslim.records.read", GrantSource.Module, "goldenslim");
        var tenantBSystem = w.Seed(w.TenantB, "Viewer", Outbound, GrantSource.System);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == old.Id);
        Assert.Contains(w.Grants.Rows, g => g.Id == manual.Id);
        Assert.Contains(w.Grants.Rows, g => g.Id == other.Id);
        Assert.Contains(w.Grants.Rows, g => g.Id == tenantBSystem.Id);
        Assert.Equal(Expected["Viewer"].Append("goldenslim.records.read").Order(StringComparer.Ordinal), w.Keys(w.TenantA, "Viewer"));
    }

    [Fact]
    public async Task AC5_a_System_outbound_row_on_the_Viewer_is_not_removed_by_the_sync_DL2_owns_it()
    {
        var w = World();
        var system = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.System);
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.Contains(w.Grants.Rows, g => g.Id == system.Id);
    }

    // AC-6 — loss and restore on both paths. Sabotage: the 3 roles out of ReconciliationRoleNames AND the depot revoke
    // branch → their rows stay → red.
    [Theory]
    [InlineData("RevokeModuleAsync")]
    [InlineData("SyncTenantModulesWithKeysAsync")]
    public async Task AC6_entitlement_loss_removes_every_depot_module_row_and_restore_rebuilds_the_table(string path)
    {
        var w = World(WarehouseWorld.Generic("goldenslim", "records"));
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        var manual = w.Seed(w.TenantA, "WarehouseOperator", Outbound, GrantSource.Manual);
        var system = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.System);
        var other = w.Seed(w.TenantA, "Admin", "goldenslim.records.read", GrantSource.Module, "goldenslim");

        if (path == "RevokeModuleAsync") await w.Service().RevokeModuleAsync(w.TenantA, "PUTAWAY-PICKING-PACKING", "t");
        else await w.Service().SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "t");

        Assert.DoesNotContain(w.Grants.Rows, g => g.TenantId == w.TenantA && g.GrantSource == GrantSource.Module && g.SourceModuleCode == Depot);
        Assert.Contains(w.Grants.Rows, g => g.Id == manual.Id);
        Assert.Contains(w.Grants.Rows, g => g.Id == system.Id);
        Assert.Contains(w.Grants.Rows, g => g.Id == other.Id);

        w.Grants.Rows.RemoveAll(g => g.Id == manual.Id || g.Id == system.Id || g.Id == other.Id || g.SourceModuleCode == "goldenslim");
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        AssertTable(w, w.TenantA);
    }

    // ── AC-7 / AC-8 / AC-15 helpers: every refused declaration has the Viewer's old Module outbound row, which must be gone ─
    private static (WarehouseWorld W, RolePermission Old, int AdminRowsBefore) Refusal(IEnumerable<Permission>? catalog = null)
    {
        var w = new WarehouseWorld(catalog ?? WarehouseWorld.Catalog20());
        var old = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Module, Depot);
        return (w, old, w.RowsOf(w.TenantA, "Admin").Count);
    }

    private static void AssertRefusedAndNarrowed(WarehouseWorld w, RolePermission old, Exception error, string expectedMessage)
    {
        Assert.Contains(expectedMessage, error.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == old.Id);                          // narrowed before the refusal (R2-3)
        Assert.Empty(w.RowsOf(w.TenantA, "Admin"));                                          // no profile mutation
        foreach (var name in AllRoles.Skip(2)) Assert.Null(w.Role(w.TenantA, name));         // no dedicated role
        Assert.Single(w.Rows("role_permission_revoked", w.TenantA));                         // the narrowing is recorded
    }

    // AC-7 (i) — sabotage: the depot code out of the blank / duplicate check → red.
    [Theory]
    [InlineData("duplicate")]
    [InlineData("blank")]
    public async Task AC7_i_blank_or_duplicate_descriptors_are_refused_after_the_narrowing(string kind)
    {
        var (w, old, _) = Refusal();
        string[] keys = kind == "duplicate" ? [.. Fixture20, Fixture20[0]] : [.. Fixture20, " "];
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, keys, "t"));
        AssertRefusedAndNarrowed(w, old, error, "rejects blank or duplicate permission descriptors");
    }

    // AC-7 (ii) — sabotage: the depot recognition out of catalogContainsSpecialProfile → the empty set falls to the rule path → red.
    [Fact]
    public async Task AC7_ii_an_empty_descriptor_set_with_a_depot_catalog_is_refused()
    {
        var (w, old, _) = Refusal();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Array.Empty<string>(), "t"));
        AssertRefusedAndNarrowed(w, old, error, "rejects an empty active module descriptor set");
    }

    // AC-7 (iii) — sabotage: the depot code out of the equality block → red.
    [Fact]
    public async Task AC7_iii_a_declaration_unequal_to_the_active_module_catalog_is_refused()
    {
        var (w, old, _) = Refusal();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20.Skip(1).ToArray(), "t"));
        AssertRefusedAndNarrowed(w, old, error, "requires the complete active module descriptor set");
    }

    // AC-7 (iv) — sabotage: ValidateDeclaredPermissionSet accepts the unknown → the three cases are red.
    [Theory]
    [InlineData("warehouse.outbound-shipments.export")]
    [InlineData("WAREHOUSE.PUTAWAY-TASKS.READ")]
    [InlineData("warehouse.*")]
    public async Task AC7_iv_unknown_upper_case_or_wildcard_keys_are_refused_by_the_K3_set_rule(string unknown)
    {
        // The unknown key is also in the module's catalog (as if the manifest declared it), so only the set rule refuses it;
        // the upper-case spelling REPLACES its lower-case key so the descriptor stays free of case-insensitive duplicates.
        var exported = unknown == "warehouse.outbound-shipments.export";
        var (w, old, _) = Refusal(exported ? WarehouseWorld.Catalog20().Append(WarehouseWorld.Warehouse(unknown)) : null);
        string[] keys = unknown == "WAREHOUSE.PUTAWAY-TASKS.READ"
            ? [.. Fixture20.Where(k => k != "warehouse.putaway-tasks.read"), unknown]
            : [.. Fixture20, unknown];
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, keys, "t"));
        AssertRefusedAndNarrowed(w, old, error, PutawayPickingPackingEntitlementGrantProfile.UnknownKeyMessage);
    }

    // AC-8 — sabotage: ValidatePermissionDefinitions emptied → the PlatformAdmin key is granted → red.
    [Fact]
    public async Task AC8_a_platform_admin_scoped_definition_is_refused_after_the_narrowing()
    {
        var catalog = WarehouseWorld.Catalog20().Where(p => p.Key != "warehouse.packages.read")
            .Append(WarehouseWorld.Warehouse("warehouse.packages.read", scope: PermissionScope.PlatformAdmin));
        var (w, old, _) = Refusal(catalog);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t"));
        AssertRefusedAndNarrowed(w, old, error, PutawayPickingPackingEntitlementGrantProfile.DefinitionMessage);
    }

    // AC-8 (CT round 1, item 1) — the other two definition faults on the sync path: the declared key's catalog row belongs
    // to another Module, or is deleted. The declaration then differs from the active module catalog and is refused after
    // the narrowing, with no profile mutation. Sabotage: the depot code out of the :252 equality block → red.
    [Theory]
    [InlineData("other-module")]
    [InlineData("deleted")]
    public async Task AC8_a_declared_key_of_another_module_or_deleted_is_refused_after_the_narrowing(string kind)
    {
        var wrong = kind == "other-module"
            ? WarehouseWorld.Warehouse("warehouse.packages.read", module: "other-module")
            : WarehouseWorld.Warehouse("warehouse.packages.read");
        if (kind == "deleted") wrong.IsDeleted = true;
        var (w, old, _) = Refusal(WarehouseWorld.Catalog20().Where(p => p.Key != "warehouse.packages.read").Append(wrong));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t"));
        AssertRefusedAndNarrowed(w, old, error, "requires the complete active module descriptor set");
    }

    // AC-8 (CT round 1, item 1) — a key OUTSIDE the warehouse. namespace declared under the depot module code (here a
    // PlatformAdmin-scoped one on the descriptor path, a Tenant-scoped one on the catalog path) is refused by K-3 and never
    // reaches Admin. Sabotage: the K-3 unknown filter limited to IsWarehouseKey again → Admin gets the key → red.
    [Theory]
    [InlineData("GrantModuleWithKeysAsync", "platform.tenants.manage")]
    [InlineData("GrantModuleAsync", "goldenslim.records.read")]
    public async Task AC8_a_declared_key_outside_the_warehouse_namespace_is_refused_after_the_narrowing(string path, string outside)
    {
        var scope = outside.StartsWith("platform.", StringComparison.Ordinal) ? PermissionScope.PlatformAdmin : PermissionScope.Tenant;
        var (w, old, _) = Refusal(WarehouseWorld.Catalog20().Append(WarehouseWorld.Warehouse(outside, scope: scope)));
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => path == "GrantModuleAsync"
            ? w.Service().GrantModuleAsync(w.TenantA, Depot, "t")
            : w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, [.. Fixture20, outside], "t"));
        AssertRefusedAndNarrowed(w, old, error, PutawayPickingPackingEntitlementGrantProfile.UnknownKeyMessage);
    }

    // ── AC-9 / AC-21 / AC-30: same-named NON-system roles ────────────────────────────────────────────────────────────
    private static Role SeedCustom(WarehouseWorld w, Guid tenant, string name, params string[] manualKeys)
    {
        var role = w.Roles.AddCustom(tenant, name, $"Our {name}", $"Kept as is: {name}");
        foreach (var key in manualKeys) w.Seed(tenant, name, key, GrantSource.Manual);
        return role;
    }

    private static object Snapshot(WarehouseWorld w, Role role)
        => (role.Id, role.Name, role.DisplayName, role.Description, role.IsSystem,
            string.Join(";", w.Grants.Rows.Where(g => g.RoleId == role.Id).Select(g => $"{g.Id}|{g.GrantSource}|{w.KeyOf(g.PermissionId)}").Order()));

    // AC-9 — parameterised first / middle / last. Sabotage (ii): the IsSystem distinction removed on the depot path →
    // the custom role is adopted → red; (iii) the throwing pre-check on the depot path → throws → red.
    [Theory]
    [InlineData("WarehouseSupervisor")]
    [InlineData("ShippingPlanner")]
    [InlineData("WarehouseOperator")]
    public async Task AC9_a_same_named_custom_role_is_skipped_untouched_the_others_are_provisioned_and_nothing_throws(string name)
    {
        var w = World();
        var custom = SeedCustom(w, w.TenantA, name, "warehouse.packages.read");
        var before = Snapshot(w, custom);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        Assert.Equal(before, Snapshot(w, custom));
        foreach (var other in AllRoles.Skip(2).Where(r => r != name))
        {
            Assert.True(w.Role(w.TenantA, other)!.IsSystem);
            Assert.Equal(Expected[other], w.Keys(w.TenantA, other));
        }
        Assert.Equal(Expected["Admin"], w.Keys(w.TenantA, "Admin"));
        Assert.Equal(Expected["Viewer"], w.Keys(w.TenantA, "Viewer"));
        Assert.Single(w.Rows("role_provisioning_skipped", w.TenantA));
    }

    // AC-9 — the resolution is bounded to the module. Sabotage (i): the depot templates joined into the product resolution
    // (today's :804-822 union) → the product sync throws on the custom warehouse role → red.
    [Fact]
    public async Task AC9_a_custom_WarehouseOperator_does_not_affect_the_product_sync_and_a_custom_product_role_does_not_stop_the_depot()
    {
        var w = World(WarehouseWorld.ProductAbbreviation());
        SeedCustom(w, w.TenantA, "WarehouseOperator");
        var productKeys = WarehouseWorld.ProductAbbreviation().Select(p => p.Key).ToArray();
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, ProductAbbreviationEntitlementGrantProfile.ModuleCode, productKeys, "t");
        Assert.True(w.Role(w.TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole)!.IsSystem);

        SeedCustom(w, w.TenantB, ProductAbbreviationEntitlementGrantProfile.RequesterRole);
        await w.Service().GrantModuleWithKeysAsync(w.TenantB, Depot, Fixture20, "t");
        Assert.Equal(Expected["WarehouseSupervisor"], w.Keys(w.TenantB, "WarehouseSupervisor"));
    }

    // AC-9 / AC-23 — the product profile still fails on ITS OWN collision, after the other modules converged.
    [Fact]
    public async Task AC9_AC23_the_product_collision_still_throws_after_goldenslim_is_granted_and_the_stale_module_revoked()
    {
        var w = World(WarehouseWorld.ProductAbbreviation(), WarehouseWorld.Generic("goldenslim", "records"), WarehouseWorld.Generic("stalemod", "items"));
        SeedCustom(w, w.TenantA, ProductAbbreviationEntitlementGrantProfile.RequesterRole);
        var stale = w.Seed(w.TenantA, "Admin", "stalemod.items.read", GrantSource.Module, "stalemod");

        var error = await Assert.ThrowsAnyAsync<Exception>(() =>
            w.Service().SyncTenantModulesAsync(w.TenantA, [ProductAbbreviationEntitlementGrantProfile.ModuleCode, "goldenslim"], "t"));

        Assert.Contains(ProductAbbreviationEntitlementGrantProfile.ModuleCode, error.Message);
        Assert.Contains("goldenslim.records.read", w.Keys(w.TenantA, "Viewer"));
        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == stale.Id);
    }

    // AC-21 — the MOD-0178 AC-34 custom WarehouseOperator (seven Manual keys) and the Viewer's old Module outbound row.
    // Sabotage: the narrowing and the Admin / Viewer plan moved behind a throwing resolution → the Viewer row stays → red.
    [Fact]
    public async Task AC21_with_a_custom_WarehouseOperator_the_Viewer_is_narrowed_the_rest_provisioned_and_the_skip_recorded_once()
    {
        var w = World();
        var custom = SeedCustom(w, w.TenantA, "WarehouseOperator", Expected["WarehouseOperator"]);
        var old = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Module, Depot);
        var before = Snapshot(w, custom);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == old.Id);
        Assert.Equal(Expected["Viewer"], w.Keys(w.TenantA, "Viewer"));
        Assert.Equal(Expected["Admin"], w.Keys(w.TenantA, "Admin"));
        Assert.Equal(Expected["WarehouseSupervisor"], w.Keys(w.TenantA, "WarehouseSupervisor"));
        Assert.Equal(Expected["ShippingPlanner"], w.Keys(w.TenantA, "ShippingPlanner"));
        Assert.Equal(before, Snapshot(w, custom));
        Assert.Equal(7, w.Grants.Rows.Count(g => g.RoleId == custom.Id && g.GrantSource == GrantSource.Manual));
        Assert.Single(w.Rows("role_provisioning_skipped", w.TenantA));

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.Single(w.Rows("role_provisioning_skipped", w.TenantA));
    }

    // AC-22 — same fixture, the entitlement goes. Sabotage: the throwing pre-check of the dedicated roles before Admin /
    // Viewer on the depot revoke → RevokeModuleAsync throws, rows stay → red.
    [Fact]
    public async Task AC22_with_a_custom_WarehouseOperator_the_revoke_clears_the_rest_does_not_throw_and_writes_no_skip()
    {
        var w = World();
        var custom = SeedCustom(w, w.TenantA, "WarehouseOperator", Expected["WarehouseOperator"]);
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        var before = Snapshot(w, custom);
        var skipsBefore = w.Rows("role_provisioning_skipped", w.TenantA).Count;

        await w.Service().RevokeModuleAsync(w.TenantA, Depot, "t");

        foreach (var role in new[] { "Admin", "Viewer", "WarehouseSupervisor", "ShippingPlanner" }) Assert.Empty(w.Keys(w.TenantA, role));
        Assert.Equal(before, Snapshot(w, custom));
        Assert.Equal(skipsBefore, w.Rows("role_provisioning_skipped", w.TenantA).Count);
    }

    // ── AC-23: a depot failure does not stop the other modules (both rule paths) ──────────────────────────────────────
    // Sabotage: on path (i) the depot failure rethrown at once (today's :457-460) → goldenslim not granted, stale kept → red.
    [Theory]
    [InlineData("SyncTenantModulesAsync")]
    [InlineData("SyncTenantModulesWithKeysAsync")]
    public async Task AC23_a_failing_depot_profile_lets_goldenslim_converge_and_the_stale_module_go_then_throws(string path)
    {
        var bad = WarehouseWorld.Warehouse("warehouse.outbound-shipments.export");
        var w = World([bad], WarehouseWorld.Generic("goldenslim", "records"), WarehouseWorld.Generic("stalemod", "items"));
        var stale = w.Seed(w.TenantA, "Admin", "stalemod.items.read", GrantSource.Module, "stalemod");

        Exception error = path == "SyncTenantModulesAsync"
            ? await Assert.ThrowsAnyAsync<Exception>(() => w.Service().SyncTenantModulesAsync(w.TenantA, [Depot, "goldenslim"], "t"))
            : await Assert.ThrowsAnyAsync<Exception>(() => w.Service().SyncTenantModulesWithKeysAsync(w.TenantA,
                [new EntitledModulePermissionKeys(Depot, [.. Fixture20, bad.Key]), new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "t"));

        var messages = error is AggregateException aggregate ? string.Join("|", aggregate.InnerExceptions.Select(e => e.Message)) : error.Message;
        Assert.Contains(Depot, messages);
        Assert.Equal(["goldenslim.records.create", "goldenslim.records.read"], w.Keys(w.TenantA, "Admin"));
        Assert.Equal(["goldenslim.records.read"], w.Keys(w.TenantA, "Viewer"));
        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == stale.Id);
    }

    // AC-24 — another module declaring the personal-data read: Admin gets it, Viewer never.
    // Sabotage: the exclusion out of SelectForRole's Viewer branch → red.
    [Fact]
    public async Task AC24_another_module_declaring_the_outbound_read_never_gives_it_to_the_Viewer()
    {
        var w = new WarehouseWorld([WarehouseWorld.Warehouse(Outbound, module: "other-module"), new Permission("othermod", "things", "read", "r", null, moduleOverride: "other-module")]);
        await w.Service().GrantModuleAsync(w.TenantA, "other-module", "t");
        Assert.Contains(Outbound, w.Keys(w.TenantA, "Admin"));
        Assert.Equal(["othermod.things.read"], w.Keys(w.TenantA, "Viewer"));
        // MOD-0018-FU32 DL-0: one key → two (record 16 decision 18).
        Assert.Equal(["crm.account-ship-to.read", Outbound],
            DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.OrderBy(k => k, StringComparer.Ordinal).ToArray());
        Assert.Null(w.Role(w.TenantA, "WarehouseSupervisor"));
    }

    // MOD-0018-FU32 DL-0 AC-30 (ii) (K-7 (a)) — "crm" in the exact list: Admin gets the ship-to read as Module + crm, the
    // Viewer never gets it and keeps the other crm.*.read keys. Sabotage S2: the key out of
    // ViewerAutoGrantExcludedPermissions (still in EntitlementOnlyViewerPermissions) → the Viewer gets it → red.
    [Theory]
    [InlineData("GrantModuleWithKeysAsync")]
    [InlineData("SyncTenantModulesWithKeysAsync")]
    public async Task FU32_DL0_AC30_ii_crm_entitlement_sync_never_gives_the_ship_to_read_to_the_Viewer(string path)
    {
        const string shipTo = "crm.account-ship-to.read";
        string[] crmKeys = [shipTo, "crm.account.read", "crm.contact.read", "crm.account.create"];
        var w = new WarehouseWorld(crmKeys.Select(k => WarehouseWorld.Warehouse(k, module: "crm")));
        if (path == "GrantModuleWithKeysAsync") await w.Service().GrantModuleWithKeysAsync(w.TenantA, "CRM", crmKeys, "t");
        else await w.Service().SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys("CRM", crmKeys)], "t");

        Assert.Equal(["crm.account.read", "crm.contact.read"], w.Keys(w.TenantA, "Viewer"));
        Assert.DoesNotContain(shipTo, w.Keys(w.TenantA, "Viewer"));
        Assert.Equal(crmKeys.Order(StringComparer.Ordinal), w.Keys(w.TenantA, "Admin"));
        var adminShipTo = Assert.Single(w.RowsOf(w.TenantA, "Admin"), g => w.KeyOf(g.PermissionId) == shipTo);
        Assert.Equal(GrantSource.Module, adminShipTo.GrantSource);
        Assert.Equal("crm", adminShipTo.SourceModuleCode);
        Assert.Empty(w.Grants.Rows.Where(g => g.TenantId == w.TenantB));
    }

    // AC-25 (sync half) — only S1 declared: no error, roles take the intersection.
    [Fact]
    public async Task AC25_an_S1_only_declaration_converges_to_the_partial_table()
    {
        var s1 = Fixture20.Where(k => k.StartsWith("warehouse.putaway-tasks.", StringComparison.Ordinal)
                                      || k.StartsWith("warehouse.location-roles.", StringComparison.Ordinal) || k == Outbound).ToArray();
        var w = new WarehouseWorld(s1.Select(k => WarehouseWorld.Warehouse(k)));
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, s1, "t");
        Assert.Equal([9, 2, 9, 1, 2], AllRoles.Select(r => w.Keys(w.TenantA, r).Length).ToArray());
        Assert.DoesNotContain(Outbound, w.Keys(w.TenantA, "Viewer"));
    }

    // Prompt NASIL (2) — WAVE-PLANNING declares warehouse.waves.* under its own code: the general loop, no depot profile.
    // Sabotage: recognition bound to the prefix instead of the module code → K-3 refuses warehouse.waves.* → red.
    [Theory]
    [InlineData("GrantModuleWithKeysAsync")]
    [InlineData("SyncTenantModulesWithKeysAsync")]
    public async Task Wave_planning_warehouse_waves_keys_take_the_general_loop_and_never_the_depot_profile(string path)
    {
        string[] waves = ["warehouse.waves.read", "warehouse.waves.create", "warehouse.waves.update", "warehouse.waves.cancel", "warehouse.waves.settings.configure"];
        var w = new WarehouseWorld([.. WarehouseWorld.Catalog20(), .. waves.Select(k => WarehouseWorld.Warehouse(k, module: "wave-planning"))]);
        if (path == "GrantModuleWithKeysAsync") await w.Service().GrantModuleWithKeysAsync(w.TenantA, "WAVE-PLANNING", waves, "t");
        else await w.Service().SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys("WAVE-PLANNING", waves)], "t");

        Assert.Equal(waves.Order(StringComparer.Ordinal), w.Keys(w.TenantA, "Admin"));
        Assert.Equal(["warehouse.waves.read"], w.Keys(w.TenantA, "Viewer"));
        foreach (var name in AllRoles.Skip(2)) Assert.Null(w.Role(w.TenantA, name));
        Assert.Empty(w.Audit.Rows);
    }

    // ── AC-26: roles only where the entitlement is ───────────────────────────────────────────────────────────────────
    // Sabotage (b): createMissing: true on the depot revoke branch → roles appear in B → red.
    [Fact]
    public async Task AC26_no_depot_role_appears_in_a_tenant_without_the_entitlement()
    {
        var w = World(WarehouseWorld.Generic("goldenslim", "records"));
        var rolesBefore = w.Roles.All.Count(r => r.TenantId == w.TenantB);
        await w.Service().SyncTenantModulesWithKeysAsync(w.TenantB, [new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])], "t"); // (i)
        await w.Service().RevokeModuleAsync(w.TenantB, Depot, "t");                                                                                                           // (iii)
        await w.Service().SyncTenantModulesWithKeysAsync(w.TenantB, [], "t");
        Assert.Equal(rolesBefore, w.Roles.All.Count(r => r.TenantId == w.TenantB));

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.All(AllRoles.Skip(2), name => Assert.NotNull(w.Role(w.TenantA, name)));
        Assert.Equal(rolesBefore, w.Roles.All.Count(r => r.TenantId == w.TenantB));
    }

    // ── AC-28: the local rows and the forwards ──────────────────────────────────────────────────────────────────────
    // Sabotage (1): the post-insert RecordOnceAsync AND the completion pass removed → (ii) red; (3): the skip call removed
    // → (iv) red; (4): forwarding without looking at WriteOnceAsync's answer → (b) red on the replay.
    [Fact]
    public async Task AC28_a_first_run_writes_3_role_created_and_57_granted_rows_each_forwarded_once_and_a_replay_writes_nothing()
    {
        var w = World();
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        var created = w.Rows("role_created", w.TenantA);
        var granted = w.Rows("role_permission_granted", w.TenantA);
        Assert.Equal(3, created.Count);
        Assert.Equal(57, granted.Count);
        Assert.Empty(w.Rows("role_permission_revoked", w.TenantA));
        Assert.Empty(w.Rows("role_provisioning_skipped", w.TenantA));

        // ids = the derivation of design record 01 / the pack: H(role id), H(grant lifetime)
        foreach (var name in AllRoles.Skip(2))
            Assert.Contains(created, r => r.Id == PutawayPickingPackingAuditIds.RoleCreated(w.Role(w.TenantA, name)!.Id));
        var live = AllRoles.SelectMany(r => w.RowsOf(w.TenantA, r)).ToList();
        Assert.Equal(57, live.Count);
        Assert.Equal(live.Select(g => PutawayPickingPackingAuditIds.Granted(g.Id, g.AssignedAt)).Order(), granted.Select(r => r.Id).Order());
        Assert.All(granted, r =>
        {
            var body = WarehouseWorld.Body(r);
            Assert.Equal("Module", body.GetProperty("grantSource").GetString());
            Assert.Equal(Depot, body.GetProperty("sourceModuleCode").GetString());
            Assert.Equal("entitlement-sync", body.GetProperty("trigger").GetString());
            Assert.False(body.GetProperty("recordedLate").GetBoolean());
            Assert.False(string.IsNullOrEmpty(body.GetProperty("permissionKey").GetString()));
        });

        // (b) one forward per new local row, entity Role, operation by RoleAuditEvents
        Assert.Equal(60, w.Forwarder.Events.Count);
        Assert.All(w.Forwarder.Events, e => Assert.Equal("Role", e.EntityType));
        Assert.Equal(57, w.Forwarder.Events.Count(e => e.RequestType == "role_permission_granted" && e.Operation == 8));
        Assert.Equal(3, w.Forwarder.Events.Count(e => e.RequestType == "role_created" && e.Operation == 1));

        var rows = w.Audit.Rows.Count;
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.Equal(rows, w.Audit.Rows.Count);
        Assert.Equal(60, w.Forwarder.Events.Count);
    }

    [Fact]
    public async Task AC28_iii_iv_narrowing_and_skip_rows_carry_their_derived_ids_and_the_skip_is_forwarded_as_Execute()
    {
        var w = World();
        var custom = SeedCustom(w, w.TenantA, "ShippingPlanner");
        var old = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Module, Depot);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        var revoked = Assert.Single(w.Rows("role_permission_revoked", w.TenantA));
        Assert.Equal(PutawayPickingPackingAuditIds.Revoked(old.Id, old.AssignedAt, 0), revoked.Id);
        Assert.Equal(Outbound, WarehouseWorld.Body(revoked).GetProperty("permissionKey").GetString());
        var skip = Assert.Single(w.Rows("role_provisioning_skipped", w.TenantA));
        Assert.Equal(PutawayPickingPackingAuditIds.Skipped(w.TenantA, "ShippingPlanner", custom.Id), skip.Id);
        var body = WarehouseWorld.Body(skip);
        Assert.Equal("name_conflict_non_system", body.GetProperty("reason").GetString());
        Assert.Equal(custom.Id, body.GetProperty("roleId").GetGuid());
        var sent = Assert.Single(w.Forwarder.Events, e => e.RequestType == "role_provisioning_skipped");
        Assert.Equal((15, custom.Id, "Role"), (sent.Operation, sent.EntityId, sent.EntityType));
        Assert.Single(w.Forwarder.Events, e => e.RequestType == "role_permission_revoked" && e.Operation == 9);
        // F-4: the legacy row's missing "granted" record is written late (occurredAt null) before its removal
        var late = Assert.Single(w.Rows("role_permission_granted", w.TenantA), r => r.Id == PutawayPickingPackingAuditIds.Granted(old.Id, old.AssignedAt));
        Assert.True(WarehouseWorld.Body(late).GetProperty("recordedLate").GetBoolean());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, WarehouseWorld.Body(late).GetProperty("occurredAt").ValueKind);
    }

    // AC-28 (iii), plan-diff half (CT round 1, item 3): an old Module + depot row whose key is no longer in its role's desired
    // set (ShippingPlanner holding the putaway confirm) is removed by the plan and recorded exactly once as
    // role_permission_revoked under its derived id, forwarded once; a replay writes nothing more. Sabotage: the plan's stale
    // removal done with TryRemoveByIdAsync alone (no RevokeWithAuditAsync) → the row goes unrecorded → red.
    [Fact]
    public async Task AC28_iii_a_plan_diff_removal_writes_one_role_permission_revoked_under_its_derived_id()
    {
        var w = World();
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        var extra = w.Seed(w.TenantA, "ShippingPlanner", "warehouse.putaway-tasks.confirm", GrantSource.Module, Depot);
        Assert.Empty(w.Rows("role_permission_revoked", w.TenantA));

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == extra.Id);
        AssertTable(w, w.TenantA);
        var revoked = Assert.Single(w.Rows("role_permission_revoked", w.TenantA));
        Assert.Equal(PutawayPickingPackingAuditIds.Revoked(extra.Id, extra.AssignedAt, 0), revoked.Id);
        var body = WarehouseWorld.Body(revoked);
        Assert.Equal(("warehouse.putaway-tasks.confirm", "ShippingPlanner", "Module", Depot, extra.Id),
            (body.GetProperty("permissionKey").GetString(), body.GetProperty("roleName").GetString(),
             body.GetProperty("grantSource").GetString(), body.GetProperty("sourceModuleCode").GetString(), body.GetProperty("grantId").GetGuid()));
        Assert.Single(w.Forwarder.Events, e => e.RequestType == "role_permission_revoked" && e.Operation == 9);

        var rows = w.Audit.Rows.Count;
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.Equal(rows, w.Audit.Rows.Count);
    }

    // CT round 1, item 6 — the convention path SyncTenantModulesAsync retains the depot's revoke failure like the WithKeys
    // path: the local revoked record fails → the depot rows stay, goldenslim still converges, the revoke failure is logged
    // and the call fails; the next healthy run removes the rows. Sabotage: the failures list not passed to
    // RevokeStaleModulesAsync on this path (the swallowed failure) → the call returns → red.
    [Fact]
    public async Task Sync_by_codes_returns_the_depot_revoke_failure_and_the_rows_stay()
    {
        var w = new WarehouseWorld(WarehouseWorld.Catalog20().Concat(WarehouseWorld.Generic("goldenslim", "records")));
        await w.Service().GrantModuleAsync(w.TenantA, Depot, "t");
        var depotRows = w.Grants.Rows.Where(g => g.SourceModuleCode == Depot).Select(g => g.Id).ToHashSet();
        Assert.Equal(57, depotRows.Count);
        w.Audit.FailWrite = (eventName, _) => eventName == "role_permission_revoked";

        var error = await Assert.ThrowsAnyAsync<Exception>(() => w.Service().SyncTenantModulesAsync(w.TenantA, ["goldenslim"], "t"));

        Assert.Contains($"Entitlement revoke reconciliation failed for module '{Depot}'.", error.Message, StringComparison.Ordinal);
        Assert.Equal(57, w.Grants.Rows.Count(g => depotRows.Contains(g.Id)));
        Assert.Empty(w.Rows("role_permission_revoked", w.TenantA));
        Assert.Contains("goldenslim.records.read", w.Keys(w.TenantA, "Viewer"));
        Assert.Contains(w.Logs.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Error
                                              && e.Message.Contains("entitlement.sync.revoke_failed", StringComparison.Ordinal)
                                              && e.Message.Contains($"ModuleCode={Depot}", StringComparison.Ordinal));

        w.Audit.FailWrite = null;
        await w.Service().SyncTenantModulesAsync(w.TenantA, ["goldenslim"], "t");
        Assert.DoesNotContain(w.Grants.Rows, g => g.SourceModuleCode == Depot);
        AssertEveryLiveRowRecorded(w, w.TenantA);
    }

    // F-4 — the first FU31 run writes the retroactive records of the Admin / Viewer depot rows the general loop gave
    // before FU31; they are counted apart (recordedLate = true, occurredAt = null) and forwarded as such.
    [Fact]
    public async Task F4_the_first_run_records_pre_FU31_admin_and_viewer_rows_late_and_counts_them_apart()
    {
        var w = World();
        var legacy = Fixture20.Select(k => w.Seed(w.TenantA, "Admin", k, GrantSource.Module, Depot))
            .Concat(Fixture20.Where(k => k.EndsWith(".read", StringComparison.Ordinal)).Select(k => w.Seed(w.TenantA, "Viewer", k, GrantSource.Module, Depot)))
            .ToList();
        Assert.Equal(25, legacy.Count);

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        var granted = w.Rows("role_permission_granted", w.TenantA);
        var late = granted.Where(r => WarehouseWorld.Body(r).GetProperty("recordedLate").GetBoolean()).ToList();
        Assert.Equal(25, late.Count);                     // 20 Admin + 4 Viewer kept + the Viewer outbound row (narrowed)
        Assert.Equal(33, granted.Count - late.Count);     // 20 + 6 + 7 newly inserted on the dedicated roles
        Assert.All(late, r => Assert.Equal(System.Text.Json.JsonValueKind.Null, WarehouseWorld.Body(r).GetProperty("occurredAt").ValueKind));
        Assert.Equal(25, w.Forwarder.Events.Count(e => e.RequestType == "role_permission_granted" && e.Metadata["recordedLate"] is true));
        AssertTable(w, w.TenantA);
    }

    // ── AC-30: the MOD-0178 r27 AC-76 (f) fixture ───────────────────────────────────────────────────────────────────
    // Sabotage (ep): the depot keys added to the skipped role → (ii) red; IsSystem removed → (ii) red; the skip call removed
    // → (iv) red; the throwing pre-check back on the depot path → (i), (iii), (v) red.
    [Fact]
    public async Task AC30_custom_ShippingPlanner_with_goldenslim_in_the_same_call_is_skipped_recorded_once_and_nothing_throws()
    {
        var w = World(WarehouseWorld.Generic("goldenslim", "records"));
        var custom = SeedCustom(w, w.TenantA, "ShippingPlanner", "warehouse.packages.read", "warehouse.pick-tasks.read");
        var before = Snapshot(w, custom);

        await w.Service().SyncTenantModulesWithKeysAsync(w.TenantA,
        [
            new EntitledModulePermissionKeys("PUTAWAY-PICKING-PACKING", Fixture20),
            new EntitledModulePermissionKeys("goldenslim", ["goldenslim.records.read", "goldenslim.records.create"])
        ], "t");                                                                                                  // (i) no throw

        Assert.Equal(before, Snapshot(w, custom));                                                                // (ii)
        Assert.DoesNotContain(w.Grants.Rows, g => g.RoleId == custom.Id && g.PermissionId == w.IdOf(Outbound));
        Assert.Equal(Expected["WarehouseSupervisor"], w.Keys(w.TenantA, "WarehouseSupervisor"));                  // (iii)
        Assert.Equal(Expected["WarehouseOperator"], w.Keys(w.TenantA, "WarehouseOperator"));
        Assert.Equal(Expected["Admin"].Concat(["goldenslim.records.create", "goldenslim.records.read"]).Order(StringComparer.Ordinal), w.Keys(w.TenantA, "Admin"));
        Assert.Equal(Expected["Viewer"].Append("goldenslim.records.read").Order(StringComparer.Ordinal), w.Keys(w.TenantA, "Viewer"));
        var skip = Assert.Single(w.Rows("role_provisioning_skipped", w.TenantA));                                 // (iv)
        Assert.DoesNotContain("email", skip.Metadata, StringComparison.OrdinalIgnoreCase);
        Assert.Single(w.Forwarder.Events, e => e.RequestType == "role_provisioning_skipped");
    }

    // ── AC-31: the error paths of the audit (decision 03 (c)) ────────────────────────────────────────────────────────
    private sealed class StatusHandler(System.Net.HttpStatusCode? status) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => status is { } code ? Task.FromResult(new HttpResponseMessage(code)) : throw new HttpRequestException("Platform is unreachable.");
    }

    private static IPlatformAuditForwarder RealForwarder(WarehouseWorld w, System.Net.HttpStatusCode? status, string apiKey = "key")
        => new Diten.AuthService.Infrastructure.Services.PlatformAuditForwarder(
            new HttpClient(new StatusHandler(status)) { BaseAddress = new Uri("http://platform.test") },
            new Microsoft.AspNetCore.Http.HttpContextAccessor(),
            Microsoft.Extensions.Options.Options.Create(new Diten.AuthService.Infrastructure.Settings.PlatformServiceOptions { InternalApiKey = apiKey }),
            w.Logs.CreateLogger<Diten.AuthService.Infrastructure.Services.PlatformAuditForwarder>());

    // Case 1 (real forwarder, 503 / unreachable) and case 2 (not configured): the setup completes, the local rows stand,
    // the forwarder's Warning is logged, nothing throws.
    [Theory]
    [InlineData("503", "Audit forwarding got 503")]
    [InlineData("unreachable", "Audit forwarding could not reach Platform")]
    [InlineData("unconfigured", "Audit forwarding skipped")]
    public async Task AC31_case1_case2_central_log_down_or_unconfigured_the_setup_completes_with_local_rows_and_a_warning(string kind, string warning)
    {
        var w = World();
        w.ForwarderOverride = kind switch
        {
            "503" => RealForwarder(w, System.Net.HttpStatusCode.ServiceUnavailable),
            "unreachable" => RealForwarder(w, null),
            _ => RealForwarder(w, System.Net.HttpStatusCode.OK, apiKey: "")
        };

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        AssertTable(w, w.TenantA);
        Assert.Equal(60, w.Audit.Rows.Count);
        Assert.Contains(w.Logs.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning && e.Message.Contains(warning, StringComparison.Ordinal));
    }

    private sealed class ThrowingForwarder : IPlatformAuditForwarder
    {
        public Task ForwardAsync(PlatformAuditEvent auditEvent, CancellationToken ct = default) => throw new HttpRequestException("Platform is away.");
    }

    // F-2 — sabotages (1) and (2) of AC-31 measured where the behaviour lives: RoleAuditRecorder.RecordOnceAsync with a
    // throwing forwarder (RoleAuditRecorderTests.cs:56-68 pattern). (1) rethrow → setup incomplete → red; (2) no Warning → red.
    [Fact]
    public async Task AC31_F2_a_throwing_forwarder_cannot_stop_the_setup_and_each_failure_is_a_warning()
    {
        var w = World();
        w.ForwarderOverride = new ThrowingForwarder();

        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");

        AssertTable(w, w.TenantA);
        Assert.Equal(60, w.Audit.Rows.Count);
        Assert.Equal(60, w.Logs.Entries.Count(e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning
                                                     && e.Message.Contains("Role audit forwarding failed", StringComparison.Ordinal)));
    }

    // AC-31 (CT round 1, item 2): every case asserts its ILogger record. Case 3: the Error the sync writes while it
    // RETAINS the module's failure. Sabotage: that LogError removed from the WithKeys loop → 3a and 3b are red.
    private static void AssertFailureRetainedAndLogged(WarehouseWorld w)
        => Assert.Contains(w.Logs.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Error
                                                 && e.Category == typeof(EntitlementPermissionSyncService).FullName
                                                 && e.Message.Contains("entitlement.sync.grant_failed", StringComparison.Ordinal)
                                                 && e.Message.Contains($"ModuleCode={Depot}", StringComparison.Ordinal));

    // Case 3a — the local write of the removal's record fails: the row is NOT deleted, the module fails; the next healthy run
    // deletes it under the same id. Sabotage (3): the local failure swallowed in RecordOnceAsync → deleted unrecorded → red.
    [Fact]
    public async Task AC31_case3_a_failed_local_revoked_record_stops_the_delete_and_the_next_run_completes_under_the_same_id()
    {
        var w = World();
        var old = w.Seed(w.TenantA, "Viewer", Outbound, GrantSource.Module, Depot);
        w.Audit.FailWrite = (eventName, _) => eventName == "role_permission_revoked";

        await Assert.ThrowsAnyAsync<Exception>(() => w.Service().SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys(Depot, Fixture20)], "t"));
        Assert.Contains(w.Grants.Rows, g => g.Id == old.Id);
        Assert.Empty(w.Rows("role_permission_revoked", w.TenantA));
        AssertFailureRetainedAndLogged(w);

        w.Audit.FailWrite = null;
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        Assert.DoesNotContain(w.Grants.Rows, g => g.Id == old.Id);
        Assert.Equal(PutawayPickingPackingAuditIds.Revoked(old.Id, old.AssignedAt, 0), Assert.Single(w.Rows("role_permission_revoked", w.TenantA)).Id);
        AssertEveryLiveRowRecorded(w, w.TenantA);
    }

    // Case 3b — the local write of an insert's record fails: the row stands, the module fails; the next healthy run writes
    // the missing record late through the completion pass. Sabotage (5): the completion pass removed → never written → red.
    [Fact]
    public async Task AC31_case3_a_failed_local_granted_record_leaves_the_insert_and_the_completion_pass_records_it_late()
    {
        var w = World();
        w.Audit.FailWrite = (eventName, _) => eventName == "role_permission_granted";

        await Assert.ThrowsAnyAsync<Exception>(() => w.Service().SyncTenantModulesWithKeysAsync(w.TenantA, [new EntitledModulePermissionKeys(Depot, Fixture20)], "t"));
        Assert.Equal(20, w.Keys(w.TenantA, "Admin").Length);
        Assert.Empty(w.Rows("role_permission_granted", w.TenantA));
        AssertFailureRetainedAndLogged(w);

        w.Audit.FailWrite = null;
        await w.Service().GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        AssertTable(w, w.TenantA);
        var granted = w.Rows("role_permission_granted", w.TenantA);
        Assert.Equal(57, granted.Count);
        Assert.Equal(20, granted.Count(r => WarehouseWorld.Body(r).GetProperty("recordedLate").GetBoolean()));
        AssertEveryLiveRowRecorded(w, w.TenantA);
    }

    private static void AssertEveryLiveRowRecorded(WarehouseWorld w, Guid tenant)
    {
        foreach (var grant in w.Grants.Rows.Where(g => g.TenantId == tenant && g.SourceModuleCode == Depot))
            Assert.Contains(w.Audit.Rows, r => r.Id == PutawayPickingPackingAuditIds.Granted(grant.Id, grant.AssignedAt));
    }

    // ── design record 01, T-4 and the two pinning tests ────────────────────────────────────────────────────────────
    // T-4 — a withdrawal is never forwarded. Sabotage: the withdrawal routed through RecordOnceAsync with the event added to
    // RoleAuditEvents.Operations → the forwarder is called → red (and the Operations pin is red).
    [Fact]
    public async Task T4_a_withdrawal_row_is_local_only_never_through_the_role_recorder_and_never_forwarded()
    {
        var w = World();
        var spy = new SpyRoleAudit(w.Recorder());
        var svc = w.Service(spy);
        await svc.GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");
        var row = w.RowsOf(w.TenantA, "Admin").First();
        // A dangling "revoked" record of a LIVE row (design record 01, E-2): written, then the run "crashed" before the delete.
        await w.Recorder().RecordOnceAsync(PutawayPickingPackingAuditIds.Revoked(row.Id, row.AssignedAt, 0), "role_permission_revoked", w.TenantA, row.RoleId,
            new Dictionary<string, object?> { ["source"] = PutawayPickingPackingAuditIds.Source });
        var forwardsBefore = w.Forwarder.Events.Count;

        await svc.GrantModuleWithKeysAsync(w.TenantA, Depot, Fixture20, "t");   // K-C withdraws it

        var withdrawal = Assert.Single(w.Rows(PutawayPickingPackingAuditIds.NotAppliedEventName, w.TenantA));
        Assert.Equal(PutawayPickingPackingAuditIds.NotApplied(PutawayPickingPackingAuditIds.Revoked(row.Id, row.AssignedAt, 0)), withdrawal.Id);
        Assert.Equal(forwardsBefore, w.Forwarder.Events.Count);
        Assert.DoesNotContain(PutawayPickingPackingAuditIds.NotAppliedEventName, spy.Events);
        Assert.DoesNotContain(w.Forwarder.Events, e => e.RequestType == PutawayPickingPackingAuditIds.NotAppliedEventName);
    }

    [Fact]
    public void Pin_the_withdrawal_event_is_the_Q358_runner_name_and_not_in_the_forwarded_vocabulary()
    {
        Assert.Equal(Diten.AuthService.Persistence.Seed.Q358ShipmentGrantRetractionRunner.NotAppliedEventName, PutawayPickingPackingAuditIds.NotAppliedEventName);
        Assert.DoesNotContain(PutawayPickingPackingAuditIds.NotAppliedEventName, Diten.AuthService.Application.Features.Roles.RoleAuditEvents.Operations.Keys);
    }
}
