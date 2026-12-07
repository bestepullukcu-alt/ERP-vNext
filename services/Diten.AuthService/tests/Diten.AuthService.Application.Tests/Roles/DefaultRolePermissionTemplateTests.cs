using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Tests.Roles;

// S1 / AG-INFRA-COMPLETION — the shared baseline template is the single source of truth for both
// the DataSeeder (default tenant) and RoleProvisioningService (every tenant). These tests pin the
// selection so the two cannot drift, and assert the platform-escalation boundary for tenant roles.
public sealed class DefaultRolePermissionTemplateTests
{
    private static Permission RecoveryPermission() => new(
        "mdm",
        "product-identity.lifecycle-operations",
        "recover",
        "Recover Product Identity Lifecycle Operation",
        null,
        moduleOverride: "product-item-sku-master",
        scope: PermissionScope.Tenant);

    private static List<Permission> Catalog() =>
    [
        new("auth", "users", "read", "Read User", null, moduleOverride: "access-governance"),
        new("auth", "users", "create", "Create User", null, moduleOverride: "access-governance"),
        new("mdm", "legal-entities", "read", "Read Legal Entity", null, moduleOverride: "legal-entity"),
        new("mdm", "legal-entities", "delete", "Delete Legal Entity", null, moduleOverride: "legal-entity"),
        new("platform", "tenants", "read", "Read Tenant", null)
    ];

    [Theory]
    [InlineData("update")]
    [InlineData("withdraw")]
    [InlineData("request-correction")]
    [InlineData("request-retirement")]
    public void Gsku_action_additions_are_not_default_Admin_or_Viewer_grants(string action)
    {
        var permission = new Permission("mdm", "gskus", action, action, null,
            moduleOverride: "product-item-sku-master", scope: PermissionScope.Tenant);
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(permission));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor("Admin", [permission]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor("Viewer", [permission]));
    }

    [Theory]
    [InlineData("withdraw")]
    [InlineData("request-retirement")]
    public void Lsku_action_additions_are_not_default_Admin_or_Viewer_grants(string action)
    {
        var permission = new Permission("mdm", "lskus", action, action, null,
            moduleOverride: "product-item-sku-master", scope: PermissionScope.Tenant);
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(permission));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor("Admin", [permission]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor("Viewer", [permission]));
    }

    [Fact]
    public void Recovery_is_catalogued_but_never_assignable_or_selected_for_any_default_human_role()
    {
        var recovery = RecoveryPermission();

        Assert.Equal(
            DefaultRolePermissionTemplate.ProductIdentityLifecycleRecoveryPermission,
            recovery.Key);
        Assert.False(DefaultRolePermissionTemplate.CanBeGrantedToHumanRole(recovery));
        Assert.False(DefaultRolePermissionTemplate.IsTenantAssignable(recovery));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.SuperAdminRole, [recovery]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, [recovery]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, [recovery]));
    }

    // FG FIX1 part B item 14 (CT F6): direct retirement of a GSKU, an LSKU and — since FG FIX1 item 9 (CT decision B)
    // — a Finished Good is a system act: catalogued, never grantable to a human role, never selected for a default
    // human role. Each key is held here by name (removing one from the non-human set turns its row red).
    [Theory]
    [InlineData("gskus")]
    [InlineData("lskus")]
    [InlineData("finished-goods")]
    public void Direct_retirement_is_catalogued_but_never_grantable_to_a_human_role(string resource)
    {
        var retire = new Permission("mdm", resource, "retire", "retire", null,
            moduleOverride: "product-item-sku-master", scope: PermissionScope.Tenant);

        Assert.Equal($"mdm.{resource}.retire", retire.Key);
        Assert.False(DefaultRolePermissionTemplate.CanBeGrantedToHumanRole(retire));
        Assert.False(DefaultRolePermissionTemplate.IsTenantAssignable(retire));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.SuperAdminRole, [retire]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, [retire]));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, [retire]));
    }

    [Fact]
    public void Human_assignability_policy_does_not_change_adjacent_product_permissions()
    {
        var ordinary = new Permission(
            "mdm",
            "gskus",
            "update",
            "Update GSKU",
            null,
            moduleOverride: "product-item-sku-master",
            scope: PermissionScope.Tenant);

        Assert.True(DefaultRolePermissionTemplate.CanBeGrantedToHumanRole(ordinary));
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(ordinary));
        Assert.Equal(
            [ordinary.Id],
            DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.SuperAdminRole, [ordinary])
                .Select(permission => permission.Id));
    }

    [Fact]
    public void SuperAdmin_gets_the_full_catalog()
    {
        var keys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", Catalog()).Select(p => p.Key).ToList();

        Assert.Equal(5, keys.Count);
        Assert.Contains("platform.tenants.read", keys);
    }

    [Fact]
    public void Service_client_provisioning_is_platform_admin_only()
    {
        var catalog = new List<Permission>
        {
            new(
                "auth",
                "service-clients",
                "provision",
                "Provision Service Clients",
                null,
                moduleOverride: "platform",
                scope: PermissionScope.PlatformAdmin)
        };

        Assert.Equal(
            [DefaultRolePermissionTemplate.ServiceClientProvisionPermission],
            DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.SuperAdminRole, catalog)
                .Select(permission => permission.Key));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, catalog));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, catalog));
        Assert.False(DefaultRolePermissionTemplate.IsTenantAssignable(catalog[0]));
    }

    [Fact]
    public void Tenant_workflow_execution_keys_are_assignable_but_not_default_Admin_or_Viewer_grants()
    {
        var catalog = new List<Permission>
        {
            new("platform", "workflow.instances", "start", "Start Workflow Instance", null,
                moduleOverride: "workflow", scope: PermissionScope.Tenant),
            new("platform", "workflow.tasks", "approve", "Approve Workflow Task", null,
                moduleOverride: "workflow", scope: PermissionScope.Tenant),
            new("platform", "workflow.tasks", "reject", "Reject Workflow Task", null,
                moduleOverride: "workflow", scope: PermissionScope.Tenant)
        };

        Assert.All(catalog, permission => Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(permission)));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, catalog));
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, catalog));
        Assert.Equal(3, DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.SuperAdminRole, catalog).Count);
    }

    [Fact]
    public void Admin_gets_auth_and_mdm_only_never_platform()
    {
        var keys = DefaultRolePermissionTemplate.SelectFor("Admin", Catalog()).Select(p => p.Key).ToList();

        Assert.Equal(
            new[] { "auth.users.read", "auth.users.create", "mdm.legal-entities.read", "mdm.legal-entities.delete" }.OrderBy(k => k),
            keys.OrderBy(k => k));
        Assert.DoesNotContain("platform.tenants.read", keys);
    }

    [Fact]
    public void Viewer_gets_read_actions_only_never_platform()
    {
        var keys = DefaultRolePermissionTemplate.SelectFor("Viewer", Catalog()).Select(p => p.Key).ToList();

        Assert.Equal(
            new[] { "auth.users.read", "mdm.legal-entities.read" }.OrderBy(k => k),
            keys.OrderBy(k => k));
        // platform.tenants.read is a read action but platform-scoped → still excluded for tenant roles.
        Assert.DoesNotContain("platform.tenants.read", keys);
    }

    [Fact]
    public void Viewer_baseline_excludes_exact_Product_Item_Sku_Master_entitlement_permissions()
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
            new("mdm", "global-products", "submit", "Submit Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "retire", "Retire Global Products", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "submit", "Submit Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "finished-goods", "retire", "Retire Finished Goods", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "submit", "Submit GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "retire", "Retire GSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "update", "Update GSKU", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "withdraw", "Withdraw GSKU", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "request-correction", "Request GSKU Correction", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "gskus", "request-retirement", "Request GSKU Retirement", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "update", "Update Global Product", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "withdraw", "Withdraw Global Product", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "request-correction", "Request Global Product Correction", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "global-products", "request-retirement", "Request Global Product Retirement", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "submit", "Submit LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "retire", "Retire LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "withdraw", "Withdraw LSKUs", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "lskus", "request-retirement", "Request LSKU Retirement", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "read", "Read Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "request", "Request Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "cancel", "Cancel Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "approve", "Approve Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "reject", "Reject Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "correct", "Correct Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "retire", "Retire Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-abbreviations", "audit", "Audit Product Abbreviations", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scopes", "read", "Read Product Legal Entity Scopes", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scopes", "configure", "Configure Product Legal Entity Scopes", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scopes", "replace", "Replace Product Legal Entity Scopes", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scopes", "end", "End Product Legal Entity Scopes", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scope-rollout", "activate", "Activate Product Legal Entity Scope Rollout", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "product-legal-entity-scope-rollout", "rollback", "Rollback Product Legal Entity Scope Rollout", null,
                moduleOverride: "product-item-sku-master"),
            new("mdm", "legal-entities", "read", "Read Legal Entities", null,
                moduleOverride: "legal-entity")
        };

        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();
        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();

        Assert.Equal(["mdm.legal-entities.read"], viewerKeys);
        Assert.Equal(["mdm.legal-entities.read"], adminKeys);
        Assert.DoesNotContain("mdm.gskus.read", viewerKeys);
        Assert.DoesNotContain("mdm.gskus.create", viewerKeys);
        Assert.DoesNotContain("mdm.gskus.create", adminKeys);
        Assert.DoesNotContain("mdm.lskus.read", viewerKeys);
        Assert.DoesNotContain("mdm.lskus.create", viewerKeys);
        Assert.DoesNotContain("mdm.lskus.create", adminKeys);
        Assert.DoesNotContain("mdm.global-products.submit", adminKeys);
        Assert.DoesNotContain("mdm.finished-goods.retire", viewerKeys);
        Assert.DoesNotContain("mdm.product-abbreviations.read", viewerKeys);
        Assert.DoesNotContain("mdm.product-abbreviations.read", adminKeys);
        Assert.DoesNotContain("mdm.product-legal-entity-scopes.read", viewerKeys);
        Assert.DoesNotContain("mdm.product-legal-entity-scopes.read", adminKeys);
        Assert.Equal(
            [
                // MOD-0018-FU32 DL-0 (K-7 (a), record 16 decision 18): 43 → 44.
                "crm.account-ship-to.read",
                "mdm.finished-goods.create",
                "mdm.finished-goods.read",
                "mdm.finished-goods.retire",
                "mdm.finished-goods.submit",
                "mdm.global-products.create",
                "mdm.global-products.read",
                "mdm.global-products.request-correction",
                "mdm.global-products.request-retirement",
                "mdm.global-products.retire",
                "mdm.global-products.submit",
                "mdm.global-products.update",
                "mdm.global-products.withdraw",
                "mdm.gskus.create",
                "mdm.gskus.read",
                "mdm.gskus.request-correction",
                "mdm.gskus.request-retirement",
                "mdm.gskus.retire",
                "mdm.gskus.submit",
                "mdm.gskus.update",
                "mdm.gskus.withdraw",
                "mdm.items.read",
                "mdm.lskus.create",
                "mdm.lskus.read",
                "mdm.lskus.request-retirement",
                "mdm.lskus.retire",
                "mdm.lskus.submit",
                "mdm.lskus.withdraw",
                "mdm.product-abbreviations.approve",
                "mdm.product-abbreviations.audit",
                "mdm.product-abbreviations.cancel",
                "mdm.product-abbreviations.correct",
                "mdm.product-abbreviations.read",
                "mdm.product-abbreviations.reject",
                "mdm.product-abbreviations.request",
                "mdm.product-abbreviations.retire",
                "mdm.product-legal-entity-scope-rollout.activate",
                "mdm.product-legal-entity-scope-rollout.rollback",
                "mdm.product-legal-entity-scopes.configure",
                "mdm.product-legal-entity-scopes.end",
                "mdm.product-legal-entity-scopes.read",
                "mdm.product-legal-entity-scopes.replace",
                "mdm.product-master.read",
                // MOD-0018-FU31 (pack AC-1, the measured change): 42 → 43.
                "warehouse.outbound-shipments.read"
            ],
            DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions.OrderBy(k => k).ToArray());
    }

    // ── MOD-0018-FU31 ────────────────────────────────────────────────────────────────────────────────────────────────

    private static List<Permission> WarehouseCatalog20() =>
        Diten.AuthService.Application.Common.Services.PutawayPickingPackingEntitlementGrantProfile.CoreKeys
            .Order(StringComparer.Ordinal)
            .Select(key =>
            {
                var resource = key["warehouse.".Length..key.LastIndexOf('.')];
                return new Permission("warehouse", resource, key[(key.LastIndexOf('.') + 1)..], key, null,
                    moduleOverride: "putaway-picking-packing");
            })
            .ToList();

    // AC-1 (MOD-0178 AC-76 (a)) — sabotage (de): the key out of EntitlementOnlyViewerPermissions → this test is red.
    [Fact]
    public void FU31_AC1_default_Viewer_template_excludes_the_outbound_read_and_keeps_the_other_four_warehouse_reads()
    {
        var catalog = WarehouseCatalog20();
        Assert.Equal(20, catalog.Count);

        var viewerKeys = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, catalog)
            .Select(p => p.Key).Order(StringComparer.Ordinal).ToArray();

        Assert.DoesNotContain("warehouse.outbound-shipments.read", viewerKeys);
        Assert.Equal(
            ["warehouse.location-roles.read", "warehouse.packages.read", "warehouse.pick-tasks.read", "warehouse.putaway-tasks.read"],
            viewerKeys);
        Assert.Equal(44, DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions.Count); // FU32 DL-0: 43 → 44
        Assert.Contains("warehouse.outbound-shipments.read", DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions);
    }

    [Fact]
    public void FU31_AC1_ViewerAutoGrantExcludedPermissions_is_exactly_the_outbound_read_and_SelectFor_does_not_read_it()
    {
        // MOD-0018-FU32 DL-0: one key → two (record 16 decision 18).
        Assert.Equal(["crm.account-ship-to.read", "warehouse.outbound-shipments.read"],
            DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.OrderBy(k => k, StringComparer.Ordinal).ToArray());

        // SelectFor's rule stays bound to EntitlementOnlyViewerPermissions alone (so sabotage (de) is measurable): its body
        // names the entitlement-only list and never the auto-grant exclusion list.
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "AGENTS.md"))) root = root.Parent ?? throw new InvalidOperationException("Checkout required");
        var source = File.ReadAllText(Path.Combine(root.FullName,
            "services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs"));
        var start = source.IndexOf("public static IReadOnlyList<Permission> SelectFor(", StringComparison.Ordinal);
        var end = source.IndexOf("public static bool IsPlatform(", start, StringComparison.Ordinal);
        Assert.True(start > 0 && end > start);
        var body = source[start..end];
        Assert.Contains("EntitlementOnlyViewerPermissions", body);
        Assert.DoesNotContain("ViewerAutoGrantExcludedPermissions", body);
    }

    // AC-11 — sabotage: the module code added to AdminModules → the Admin baseline gets warehouse keys and this is red.
    [Fact]
    public void FU31_AC11_the_depot_module_is_not_an_Admin_baseline_module_so_an_unentitled_Admin_gets_no_warehouse_key()
    {
        Assert.DoesNotContain("putaway-picking-packing", DefaultRolePermissionTemplate.AdminModules);
        var adminKeys = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, WarehouseCatalog20())
            .Select(p => p.Key).ToArray();
        Assert.DoesNotContain(adminKeys, key => key.StartsWith("warehouse.", StringComparison.Ordinal));
        Assert.Equal("putaway-picking-packing",
            Diten.AuthService.Application.Common.Services.PutawayPickingPackingEntitlementGrantProfile.ModuleCode);
    }

    // ── MOD-0018-FU32 DL-0 (K-7 (a)) ─────────────────────────────────────────────────────────────────────────────────

    private const string CrmShipToRead = "crm.account-ship-to.read";

    // The CRM manifest's keys (CrmManifestProvider), written as plain text: module "crm", Scope Tenant.
    private static List<Permission> CrmCatalog() =>
    [
        new("crm", "account-ship-to", "read", "Read account ship-to addresses", null, moduleOverride: "crm", scope: PermissionScope.Tenant),
        new("crm", "account", "read", "Read Account", null, moduleOverride: "crm", scope: PermissionScope.Tenant),
        new("crm", "contact", "read", "Read Contact", null, moduleOverride: "crm", scope: PermissionScope.Tenant),
        new("crm", "account", "create", "Create Account", null, moduleOverride: "crm", scope: PermissionScope.Tenant)
    ];

    // AC-30 (i) — sabotage S1: the key out of EntitlementOnlyViewerPermissions → the default Viewer gets it → red.
    [Fact]
    public void FU32_DL0_AC30_i_default_Viewer_template_excludes_the_ship_to_read_and_keeps_the_other_crm_reads()
    {
        var catalog = CrmCatalog();
        Assert.Contains(catalog, p => p.Key == CrmShipToRead && p.Module == "crm" && p.Scope == PermissionScope.Tenant && p.Action == "read");

        var viewerKeys = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, catalog)
            .Select(p => p.Key).OrderBy(k => k, StringComparer.Ordinal).ToArray();
        Assert.DoesNotContain(CrmShipToRead, viewerKeys);
        Assert.Equal(["crm.account.read", "crm.contact.read"], viewerKeys);

        // Admin unchanged: "crm" is not an AdminModules entry, so the Admin template holds no crm key today either.
        Assert.DoesNotContain("crm", DefaultRolePermissionTemplate.AdminModules);
        var adminKeys = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.AdminRole, catalog)
            .Select(p => p.Key).ToArray();
        Assert.DoesNotContain(CrmShipToRead, adminKeys);
    }

    // AC-30 (iii) — the two lists as DL-0 leaves them. (SelectFor's body still names only EntitlementOnlyViewerPermissions:
    // FU31_AC1_ViewerAutoGrantExcludedPermissions_is_exactly_the_outbound_read_and_SelectFor_does_not_read_it.)
    [Fact]
    public void FU32_DL0_AC30_iii_both_Viewer_lists_hold_the_ship_to_read_and_the_auto_grant_list_is_exactly_two_keys()
    {
        Assert.Equal(44, DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions.Count);
        Assert.Contains(CrmShipToRead, DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions);
        Assert.Contains("warehouse.outbound-shipments.read", DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions);
        Assert.Equal([CrmShipToRead, "warehouse.outbound-shipments.read"],
            DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.OrderBy(k => k, StringComparer.Ordinal).ToArray());
    }

    // BL-592 (WP-MDM-PERMS-01): the Items page and the product-master read contract are module keys — the DEFAULT Viewer
    // (no entitlement) never gets them, though both are read actions in the catalog; the product module's entitlement
    // grants them (EntitlementPermissionSyncServiceTests.BL592_*).
    [Fact]
    public void Default_viewer_gets_neither_the_item_read_nor_the_product_master_read_without_the_entitlement()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "items", "read", "Read Items", null, moduleOverride: "product-item-sku-master"),
            new("mdm", "product-master", "read", "Read Product Master", null, moduleOverride: "product-item-sku-master"),
            new("mdm", "legal-entities", "read", "Read Legal Entities", null, moduleOverride: "legal-entity")
        };

        var viewerKeys = DefaultRolePermissionTemplate.SelectFor(DefaultRolePermissionTemplate.ViewerRole, catalog)
            .Select(p => p.Key).ToList();

        Assert.DoesNotContain("mdm.items.read", viewerKeys);
        Assert.DoesNotContain("mdm.product-master.read", viewerKeys);
        Assert.Contains("mdm.legal-entities.read", viewerKeys);
    }

    // FIX-TENANT-SELFSERVICE-PERMS — the tenant Admin receives the curated tenant-scoped platform.* self-service
    // keys, but NO other platform.* permission (escalation boundary preserved).
    [Fact]
    public void Admin_gets_tenant_self_service_platform_keys_but_no_other_platform()
    {
        var catalog = new List<Permission>
        {
            new("auth", "users", "read", "Read User", null, moduleOverride: "access-governance"),
            new("platform", "tenant-security", "read", "Read Tenant Security", null),
            new("platform", "tenant-security", "manage", "Manage Tenant Security", null),
            new("platform", "tenants", "read", "Read Tenant", null),                 // other platform.* → excluded
            new("platform", "workflow.definitions", "view", "View Workflow", null)    // other platform.* → excluded
        };

        var keys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();

        Assert.Contains("auth.users.read", keys);
        Assert.Contains("platform.tenant-security.read", keys);
        Assert.Contains("platform.tenant-security.manage", keys);
        Assert.DoesNotContain("platform.tenants.read", keys);
        Assert.DoesNotContain("platform.workflow.definitions.view", keys);
    }

    // Viewer is unchanged: tenant-security.read is a read action but platform-scoped → still excluded (the
    // self-service exception is Admin-only).
    [Fact]
    public void Viewer_does_not_get_tenant_self_service_platform_keys()
    {
        var catalog = new List<Permission>
        {
            new("auth", "users", "read", "Read User", null, moduleOverride: "access-governance"),
            new("platform", "tenant-security", "read", "Read Tenant Security", null),
            new("platform", "tenant-security", "manage", "Manage Tenant Security", null)
        };

        var keys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.Equal(new[] { "auth.users.read" }, keys);
        Assert.DoesNotContain("platform.tenant-security.read", keys);
        Assert.DoesNotContain("platform.tenant-security.manage", keys);
    }

    // FIX-PERM-ATTRIBUTION-2 — organization is a genuine tenant-facing module (Organization/Position
    // Directory: /OrganizationUnits, /Positions, /PositionAssignments), so its read actions flow through
    // the Viewer branch like auth/mdm. reference-data is platform-admin-only (/Platform/ReferenceData/...)
    // despite having its own distinct Module value — IsPlatform must still treat it as platform-admin, so
    // its reads stay excluded from the tenant Viewer role (escalation boundary).
    [Fact]
    public void Viewer_gets_organization_reads_but_not_reference_data_reads()
    {
        var catalog = new List<Permission>
        {
            new("platform", "organization-units", "read", "Read Organization Units", null, moduleOverride: "organization"),
            new("platform", "positions", "read", "Read Positions", null, moduleOverride: "organization"),
            new("platform", "position-assignments", "read", "Read Position Assignments", null, moduleOverride: "organization"),
            new("platform", "BusinessReferenceData", "Read", "Read Business Reference Data", null, moduleOverride: "reference-data"),
            new("platform", "BusinessReferenceData.Consumer", "Read", "Read Published Business Reference Data", null, moduleOverride: "reference-data")
        };

        var keys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.Contains("platform.organization-units.read", keys);
        Assert.Contains("platform.positions.read", keys);
        Assert.Contains("platform.position-assignments.read", keys);
        Assert.DoesNotContain("platform.businessreferencedata.read", keys);
        Assert.DoesNotContain("platform.businessreferencedata.consumer.read", keys);
    }

    // FEAT-ROLEPERMS-TENANT-SCOPE — IsTenantAssignable is the escalation boundary for MANUAL assignment
    // (the assign guard + the tenant-assignable catalog endpoint). It must agree with SelectFor's boundary:
    // non-platform-admin permissions and the curated tenant self-service platform.* keys are assignable;
    // every other platform.* / reference-data permission is not.
    [Theory]
    [InlineData("auth", "users", "read", true)]
    [InlineData("mdm", "legal-entities", "read", true)]
    [InlineData("goldenslim", "records", "read", true)]
    [InlineData("platform", "tenants", "read", false)]
    [InlineData("platform", "workflow.definitions", "view", false)]
    public void IsTenantAssignable_follows_the_platform_boundary(string module, string resource, string action, bool expected)
    {
        var permission = new Permission(module, resource, action, "x", null);
        Assert.Equal(expected, DefaultRolePermissionTemplate.IsTenantAssignable(permission));
    }

    [Fact]
    public void IsTenantAssignable_true_for_organization_module_and_tenant_self_service_keys()
    {
        // organization is a genuine tenant-facing module (Module="organization" via moduleOverride).
        var org = new Permission("platform", "positions", "read", "Read Positions", null, moduleOverride: "organization");
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(org));

        // curated tenant self-service platform.* keys stay assignable despite the platform module.
        var selfServiceRead = new Permission("platform", "tenant-security", "read", "Read Tenant Security", null);
        var selfServiceManage = new Permission("platform", "tenant-security", "manage", "Manage Tenant Security", null);
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(selfServiceRead));
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(selfServiceManage));
    }

    [Fact]
    public void IsTenantAssignable_false_for_reference_data_module()
    {
        var refData = new Permission("platform", "BusinessReferenceData", "Read", "Read BRD", null, moduleOverride: "reference-data");
        Assert.False(DefaultRolePermissionTemplate.IsTenantAssignable(refData));
    }

    // FEAT-ROLEPERMS-REDESIGN (Part A) — tenant-settings (Security/Menu Settings) is a distinct tenant self-service
    // module: assignable (Admin can hold it), granted to Admin by default, but NOT to the default Viewer.
    [Fact]
    public void IsTenantAssignable_true_for_tenant_settings_module()
    {
        var read = new Permission("platform", "tenant-security", "read", "Read Tenant Security", null, moduleOverride: "tenant-settings");
        var manage = new Permission("platform", "tenant-security", "manage", "Manage Tenant Security", null, moduleOverride: "tenant-settings");
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(read));
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(manage));
    }

    [Fact]
    public void Admin_gets_tenant_settings_keys_but_Viewer_does_not()
    {
        var catalog = new List<Permission>
        {
            new("auth", "users", "read", "Read User", null, moduleOverride: "access-governance"),
            new("platform", "tenant-security", "read", "Read Tenant Security", null, moduleOverride: "tenant-settings"),
            new("platform", "tenant-security", "manage", "Manage Tenant Security", null, moduleOverride: "tenant-settings")
        };

        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        Assert.Contains("platform.tenant-security.read", adminKeys);
        Assert.Contains("platform.tenant-security.manage", adminKeys);

        // Viewer must NOT receive the sensitive tenant-settings read despite it now being a non-platform module.
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();
        Assert.Equal(new[] { "auth.users.read" }, viewerKeys);
    }

    // FIX-MENU-SETTINGS-ACCESS — platform.tenant-navigation.manage is a tenant self-service key (tenant-scoped menu
    // write): tenant-assignable, granted to the default Admin, but NOT to the default Viewer.
    [Fact]
    public void IsTenantAssignable_true_for_tenant_navigation_manage()
    {
        var manage = new Permission("platform", "tenant-navigation", "manage", "Manage Tenant Navigation", null, moduleOverride: "tenant-settings");
        Assert.True(DefaultRolePermissionTemplate.IsTenantAssignable(manage));
    }

    [Fact]
    public void Admin_gets_tenant_navigation_manage_but_Viewer_does_not()
    {
        var catalog = new List<Permission>
        {
            new("auth", "users", "read", "Read User", null, moduleOverride: "access-governance"),
            new("platform", "tenant-navigation", "manage", "Manage Tenant Navigation", null, moduleOverride: "tenant-settings")
        };

        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        Assert.Contains("platform.tenant-navigation.manage", adminKeys);

        // Viewer must NOT receive the sensitive tenant-wide menu write despite it being a non-platform module.
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();
        Assert.DoesNotContain("platform.tenant-navigation.manage", viewerKeys);
        Assert.Equal(new[] { "auth.users.read" }, viewerKeys);
    }

    [Fact]
    public void Unknown_role_gets_nothing()
    {
        Assert.Empty(DefaultRolePermissionTemplate.SelectFor("Nope", Catalog()));
    }

    // BL-359 — MOD-0117-FU01: an explicit-grant-only permission never enters any default/startup role
    // template, including SuperAdmin's otherwise-unfiltered full-catalog branch (owner decision, 2026-09-11).
    [Fact]
    public void SuperAdmin_excludes_explicit_grant_only_permissions()
    {
        var catalog = Catalog();
        catalog.Add(new Permission("ppm", "portfolios", "assign-owner", "Assign Owner", null));

        var superAdminKeys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("ppm.portfolios.assign-owner", superAdminKeys);
        Assert.Equal(5, superAdminKeys.Count); // the base Catalog() rows only
    }

    [Fact]
    public void Admin_and_Viewer_exclude_explicit_grant_only_permissions_even_under_a_matching_module()
    {
        var catalog = new List<Permission>
        {
            new("mdm", "legal-entities", "read", "Read Legal Entity", null, moduleOverride: "legal-entity"),
            new("ppm", "portfolios", "assign-owner", "Assign Owner", null, moduleOverride: "legal-entity")
        };

        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("ppm.portfolios.assign-owner", adminKeys);
        Assert.DoesNotContain("ppm.portfolios.assign-owner", viewerKeys);
    }

    // WP-INFRA-AUTH-ACCOUNT-KIND-01 — the second explicit-grant-only key (K1-a: remove it from
    // ExplicitGrantOnlyPermissions.Keys and this goes red together with its siblings in the other grant paths).
    [Fact]
    public void Account_kind_manage_enters_no_default_role_even_under_the_Admin_module_while_lookup_reaches_Admin()
    {
        var catalog = Catalog();
        catalog.Add(new Permission("auth", "users", "lookup", "Lookup Users", null, moduleOverride: "access-governance"));
        catalog.Add(new Permission("auth", "users.account-kind", "manage", "Manage Account Kind", null, moduleOverride: "access-governance"));

        var superAdminKeys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", catalog).Select(p => p.Key).ToList();
        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("auth.users.account-kind.manage", superAdminKeys);
        Assert.DoesNotContain("auth.users.account-kind.manage", adminKeys);
        Assert.DoesNotContain("auth.users.account-kind.manage", viewerKeys);
        Assert.Contains("auth.users.lookup", adminKeys);      // ordinary tenant key: Admin breadth clause
        Assert.DoesNotContain("auth.users.lookup", viewerKeys); // not a read action
    }

    // MOD0024-TASK-READ-ACCESS-01 (BL-349, owner decision 2026-09-13) — the third explicit-grant-only key. Proven
    // the same way UsersAccountKindManage is proven directly above: even under its OWN module ("tasks", where the
    // Task Engine's other platform.tasks.* keys DO reach Admin's breadth clause were "tasks" listed there), it
    // reaches no default role — a tenant activating Task Engine must not hand every Admin/Viewer "read every task".
    [Fact]
    public void Tasks_read_all_enters_no_default_role_even_under_a_module_ordinary_task_keys_would_reach()
    {
        var catalog = Catalog();
        catalog.Add(new Permission("platform", "tasks", "read", "Read Task", null, moduleOverride: "tasks"));
        catalog.Add(new Permission("platform", "tasks", "read-all", "Read All Tasks", null, moduleOverride: "tasks"));

        var superAdminKeys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", catalog).Select(p => p.Key).ToList();
        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("platform.tasks.read-all", superAdminKeys);
        Assert.DoesNotContain("platform.tasks.read-all", adminKeys);
        Assert.DoesNotContain("platform.tasks.read-all", viewerKeys);
    }

    // WP-PSS-MOD0024-BL392-WORK-REPORT-READ-EXPLICIT-01 (BL-392, owner decision 2026-09-14) — the fourth
    // explicit-grant-only key. Placed under a module the Admin breadth clause DOES reach, with its ordinary sibling
    // report key beside it, so the exclusion is not vacuous: the sibling reaches Admin (and Viewer, being a read),
    // the tenant-wide key reaches no default role. Remove the key from ExplicitGrantOnlyPermissions.Keys and this
    // test goes red (measured 2026-09-14: the SuperAdmin full-catalog assertion is the first to fail).
    [Fact]
    public void Work_report_read_tenant_wide_enters_no_default_role_even_under_the_Admin_module_while_work_report_read_reaches_Admin()
    {
        var catalog = Catalog();
        catalog.Add(new Permission("platform", "tasks.work-report", "read", "Read Work Report", null,
            moduleOverride: "access-governance", scope: PermissionScope.Tenant));
        catalog.Add(new Permission("platform", "tasks.work-report", "read-tenant-wide", "View Work Report Tenant-Wide", null,
            moduleOverride: "access-governance", scope: PermissionScope.Tenant));

        var superAdminKeys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", catalog).Select(p => p.Key).ToList();
        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("platform.tasks.work-report.read-tenant-wide", superAdminKeys);
        Assert.DoesNotContain("platform.tasks.work-report.read-tenant-wide", adminKeys);
        Assert.DoesNotContain("platform.tasks.work-report.read-tenant-wide", viewerKeys);
        Assert.Contains("platform.tasks.work-report.read", adminKeys);  // ordinary key: Admin breadth clause
        Assert.Contains("platform.tasks.work-report.read", viewerKeys); // ordinary read: Viewer read clause
    }

    // WP-WCN-TASK-REQUEST-01 (BL-509, owner decision 2026-10-02) — sending a task request across the assignment
    // scope is switched on by an explicit grant only. Placed under a module the Admin breadth clause DOES reach,
    // beside the ordinary create key, so the exclusion is not vacuous: the sibling reaches Admin, the request key
    // reaches no default role. Remove the key from ExplicitGrantOnlyPermissions.Keys and this test goes red.
    [Fact]
    public void Task_requests_create_enters_no_default_role_even_under_the_Admin_module_while_task_create_reaches_Admin()
    {
        var catalog = Catalog();
        catalog.Add(new Permission("platform", "tasks", "create", "Create Task", null,
            moduleOverride: "access-governance", scope: PermissionScope.Tenant));
        catalog.Add(new Permission("platform", "tasks.requests", "create", "Send Task Request", null,
            moduleOverride: "access-governance", scope: PermissionScope.Tenant));

        var superAdminKeys = DefaultRolePermissionTemplate.SelectFor("SuperAdmin", catalog).Select(p => p.Key).ToList();
        var adminKeys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();
        var viewerKeys = DefaultRolePermissionTemplate.SelectFor("Viewer", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("platform.tasks.requests.create", superAdminKeys);
        Assert.DoesNotContain("platform.tasks.requests.create", adminKeys);
        Assert.DoesNotContain("platform.tasks.requests.create", viewerKeys);
        Assert.Contains("platform.tasks.create", adminKeys); // ordinary key: Admin breadth clause
    }

    [Fact]
    public void Deleted_permissions_are_excluded()
    {
        var catalog = Catalog();
        catalog[0].MarkAsDeletedForTest(); // auth.users.read

        var keys = DefaultRolePermissionTemplate.SelectFor("Admin", catalog).Select(p => p.Key).ToList();

        Assert.DoesNotContain("auth.users.read", keys);
        Assert.Contains("auth.users.create", keys);
    }
}

internal static class PermissionTestExtensions
{
    // Permission has no public delete mutator; IsDeleted is a settable base property.
    public static void MarkAsDeletedForTest(this Permission permission) => permission.IsDeleted = true;
}
