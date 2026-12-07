using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Domain.Authorization;

/// <summary>
/// Single source of truth for the baseline permissions each default/system role receives.
/// Shared by the persistence <c>DataSeeder</c> (default tenant) and the runtime
/// <c>RoleProvisioningService</c> (every tenant) so the two cannot drift (OD-FE9-03 Option B).
/// Platform permissions are never granted to tenant roles (privilege-escalation boundary).
/// </summary>
public static class DefaultRolePermissionTemplate
{
    public const string SuperAdminRole = "SuperAdmin";
    public const string AdminRole = "Admin";
    public const string ViewerRole = "Viewer";

    public const string PlatformModule = "platform";
    public const string ReadAction = "read";
    public const string ServiceClientProvisionPermission = "auth.service-clients.provision";
    public const string ProductIdentityLifecycleRecoveryPermission =
        "mdm.product-identity.lifecycle-operations.recover";

    private static readonly IReadOnlySet<string> NonHumanPermissionKeys =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ProductIdentityLifecycleRecoveryPermission,
            // B5 (WP-MDM-GSKU-ACCEPT-01 FIX1): retiring a GSKU directly, without an approved request, is for the
            // system only — separation of duties. Not in the lifecycle profile's own non-human set on purpose: that
            // set PROTECTS historical grants from the sync, and this one's historical grant must be removed.
            "mdm.gskus.retire",
            // WP-MDM-LSKU-ACCEPT-01 S1: the same for an LSKU — the direct retirement endpoint is the system's (MDM's
            // manifest already declares the action "System"); a person retires an LSKU through a retirement request.
            "mdm.lskus.retire",
            // WP-MDM-FG-ACCEPT-01 FIX1 item 9 (CT decision B): the same for a Finished Good — MDM declares the action
            // "System"; no person is granted it (its endpoint comes with the FG lifecycle round).
            "mdm.finished-goods.retire"
        };

    // FIX-PERM-ATTRIBUTION-2 — reference-data is a genuine, distinct Module (RoleAssignments grouping,
    // ModulePermissionResolver entitlement matching) but its screens are ALL platform-admin-only
    // (/Platform/ReferenceData/...; tenant gets 403), same escalation boundary as platform.* itself.
    // İŞ3-FAZ0 — this list is now used ONLY by the seed-time Scope classifier (ClassifyScope); live authz
    // decisions read Permission.Scope. Kept as the transition bridge so Faz 0 changes zero behaviour; Faz 2 removes it.
    public static readonly IReadOnlySet<string> PlatformAdminModules =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase) { PlatformModule, "reference-data" };

    /// <summary>
    /// Modules whose permissions the tenant Admin role receives in full — the curated Admin baseline BREADTH (NOT the
    /// escalation boundary, which is Scope). İŞ3-FAZ1c — now the NEW manifest ModuleCodes only (auth→access-governance,
    /// mdm→legal-entity); the old service-name entries were dropped once the catalog no longer carries them. Owner
    /// decision: the Admin baseline stays a curated module list.
    /// </summary>
    // MOD-0149 — "crm-account" is the module code carried by the seeded crm.account.* permissions (tenant-scoped).
    // Adding it here grants the tenant Admin role the full crm.account.* baseline via the standard SelectFor breadth clause.
    // MOD-0022 CT-D10 — "esign" (the e-Signature manifest's ModuleCode): the tenant Admin holds the whole esign.* namespace,
    // incl. esign.samples.approve (CT-D5 "tenant Admin by default"), policy and meanings management.
    // Q358 retracted (C-13): "shipment-tracking-pod" (MOD-0183) is no longer in the Admin baseline — the tenant Admin gets
    // the five supplychain.shipments.* keys only through a Shipments entitlement (measured over the broker path). Decision:
    // docs/records/decisions/2026-10/mvp6-shipment-admin-baseline-temporary-widening-owner-decision-01.md
    // G7 removed (2026-10-20, before its 2026-11-03 expiry): "sop-workflow-signoffs" (MOD-0190) and "capacity-planning"
    // (MOD-0192) are no longer in the Admin baseline — the tenant Admin gets the eight supplychain.sandop-plans.* /
    // supplychain.capacity-plans.* keys only through an entitlement (measured on the lane: entitled tenant → 8/8 Module).
    // The default Viewer's two .read keys come from the read rule below and are unchanged. Tenants activated while the
    // entries stood are cleaned up by the G7 retraction (G7Retraction:Mode). Decision:
    // docs/records/decisions/2026-10/mvp6-0190-0192-g7-role-grants-owner-decision-01.md
    public static readonly IReadOnlyList<string> AdminModules = new[] { "access-governance", "legal-entity", "crm-account", "crm-contact", "esign" };

    /// <summary>
    /// MOD-0022 CT-D10 — the e-signature keys EVERY default tenant role holds: signing, keeping one's own signature sample
    /// and (CT-Q15, MOD-0175 O-Q3-1) reading a signature — a consumer that is handed a signature id reads the record back
    /// with the signer's token, so a signer without the read key could sign but not submit. Signing authorises nothing by
    /// itself — each consumer action keeps its own key and the consumer decides who may sign a business decision — so these
    /// are safe defaults. Keep this list EXACT: no management key (policy, meanings, sample approval, invalidation, export)
    /// ever enters a non-Admin default role through it. It feeds the role template only; no reconciler grants it to tenants
    /// provisioned earlier (CT-D10 (b)).
    /// </summary>
    public static readonly IReadOnlySet<string> DefaultSignerPermissions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "esign.signatures.sign",
            "esign.my-samples.manage",
            "esign.signatures.read"
        };

    /// <summary>
    /// İŞ3-FAZ0 TRANSITION BRIDGE — derives a permission's authz <see cref="PermissionScope"/> from its existing
    /// (effective) Module classification: <c>PlatformAdmin</c> iff the Module is in <see cref="PlatformAdminModules"/>,
    /// else <c>Tenant</c>. This is by-construction identical to the old Module-name <c>IsPlatform</c>, so wiring Scope
    /// through it keeps the escalation boundary bit-for-bit unchanged in Faz 0. Removed in Faz 2 when Module = ModuleCode.
    /// </summary>
    public static PermissionScope ClassifyScope(string module)
        => PlatformAdminModules.Contains(module) ? PermissionScope.PlatformAdmin : PermissionScope.Tenant;

    /// <summary>
    /// FIX-TENANT-SELFSERVICE-PERMS — curated exception to the platform.* escalation boundary: tenant SELF-SERVICE
    /// capabilities that live under the platform.* namespace but operate ONLY within the tenant's own scope (the
    /// backend forces the caller's tenant_id), so they are NOT an escalation. The tenant Admin role receives exactly
    /// these platform.* keys and no others; matched by Permission.Key (case-insensitive). Add a key here ONLY for a
    /// genuinely tenant-scoped self-service capability.
    /// </summary>
    public static readonly IReadOnlySet<string> TenantSelfServicePermissions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "platform.tenant-security.read",
            "platform.tenant-security.manage",
            // FIX-MENU-SETTINGS-ACCESS — tenant-scoped Menu (navigation) Settings write. Backend forces the caller's
            // tenant_id, so this platform.* key is self-service, not escalation: tenant Admin holds it, Viewer does not.
            "platform.tenant-navigation.manage",
            // WP-INFRA-AUTH-ACCOUNT-KIND-01 (owner, 2026-09-11) — the tenant-scoped user lookup + account assertion a
            // module (PPM) asks about a user of the caller's OWN tenant. Backend forces the caller's tenant_id, so it is
            // self-service, not escalation: tenant Admin holds it (startup reconcile backfills tenants provisioned before
            // the key existed), Viewer does not. auth.users.account-kind.manage is deliberately NOT here (explicit grant only).
            "auth.users.lookup"
        };

    /// <summary>
    /// Tenant-scoped permissions intentionally excluded from the general Viewer baseline because an active module
    /// entitlement is required. Keep this list exact; adjacent permissions are not implicitly authorized.
    /// </summary>
    public static readonly IReadOnlySet<string> EntitlementOnlyViewerPermissions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "mdm.global-products.read",
            "mdm.global-products.create",
            "mdm.finished-goods.read",
            "mdm.finished-goods.create",
            "mdm.gskus.read",
            "mdm.gskus.create",
            "mdm.lskus.read",
            "mdm.lskus.create",
            "mdm.global-products.submit",
            "mdm.global-products.retire",
            "mdm.global-products.update",
            "mdm.global-products.withdraw",
            "mdm.global-products.request-correction",
            "mdm.global-products.request-retirement",
            "mdm.finished-goods.submit",
            "mdm.finished-goods.retire",
            "mdm.gskus.submit",
            "mdm.gskus.retire",
            "mdm.gskus.update",
            "mdm.gskus.withdraw",
            "mdm.gskus.request-correction",
            "mdm.gskus.request-retirement",
            "mdm.lskus.submit",
            "mdm.lskus.retire",
            "mdm.lskus.withdraw",
            "mdm.lskus.request-retirement",
            "mdm.product-abbreviations.read",
            "mdm.product-abbreviations.request",
            "mdm.product-abbreviations.cancel",
            "mdm.product-abbreviations.approve",
            "mdm.product-abbreviations.reject",
            "mdm.product-abbreviations.correct",
            "mdm.product-abbreviations.retire",
            "mdm.product-abbreviations.audit",
            "mdm.product-legal-entity-scopes.read",
            "mdm.product-legal-entity-scopes.configure",
            "mdm.product-legal-entity-scopes.replace",
            "mdm.product-legal-entity-scopes.end",
            "mdm.product-legal-entity-scope-rollout.activate",
            "mdm.product-legal-entity-scope-rollout.rollback",
            // BL-592 (WP-MDM-PERMS-01, CT decision): the Items page and the stock team's product-master read contract.
            // Viewer receives these two read keys through the product module's entitlement — never from the general
            // read baseline (a tenant without the module must not get them).
            "mdm.items.read",
            "mdm.product-master.read",
            // MOD-0018-FU31 (MOD-0178 AC-76, Q-10a): the outbound read carries the ship-to name and address (personal
            // data). A NEW default Viewer never receives it from the template; the depot roles get it through the
            // PUTAWAY-PICKING-PACKING entitlement profile. The other warehouse.*.read keys stay in the read baseline.
            "warehouse.outbound-shipments.read",
            // MOD-0018-FU32 DL-0 (K-7 (a)): the ship-to read carries the customer's ship-to name and address (personal
            // data). A NEW default Viewer never receives it from the template.
            "crm.account-ship-to.read"
        };

    /// <summary>
    /// MOD-0018-FU31 — keys NO module entitlement sync ever grants to the Viewer role (neither the general Admin/Viewer
    /// loop nor any special profile's Viewer plan), whatever module declares them. Keep this list EXACT: two keys
    /// (FU31 outbound read; MOD-0018-FU32 DL-0 ship-to read).
    /// <see cref="SelectFor"/> deliberately does not read it — the template rule stays bound to
    /// <see cref="EntitlementOnlyViewerPermissions"/> alone, so removing the key there is visible on its own.
    /// </summary>
    public static readonly IReadOnlySet<string> ViewerAutoGrantExcludedPermissions =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "warehouse.outbound-shipments.read",
            // MOD-0018-FU32 DL-0 (K-7 (a)): the ship-to address is personal data — no entitlement sync gives it to the Viewer.
            "crm.account-ship-to.read"
        };

    /// <summary>
    /// Returns the catalog permissions that <paramref name="roleName"/> should be granted.
    /// Deleted permissions are always excluded; platform permissions are excluded from tenant
    /// roles. Unknown roles get nothing.
    /// </summary>
    public static IReadOnlyList<Permission> SelectFor(string roleName, IEnumerable<Permission> catalog)
    {
        // BL-359 — explicit-grant-only permissions (e.g. ppm.portfolios.assign-owner) never enter any
        // default/startup role template, including the SuperAdmin full-catalog branch below. Only an
        // authorized person's explicit role-permission assignment may grant one. Non-human execution permissions
        // (CanBeGrantedToHumanRole) are excluded the same way.
        var available = catalog.Where(p => !p.IsDeleted
                                           && !ExplicitGrantOnlyPermissions.Keys.Contains(p.Key)
                                           && CanBeGrantedToHumanRole(p));

        return roleName switch
        {
            // SuperAdmin (default-tenant only) keeps the full catalog.
            SuperAdminRole => available.ToList(),

            // Tenant Admin: its own modules in full, plus the curated tenant self-service platform.* keys
            // (tenant-scoped, not escalation). Every other platform-admin permission stays excluded.
            // İŞ3-FAZ0 — the escalation clause is now Scope-based (`Scope == Tenant`, was `!IsPlatform`); this is
            // bit-identical because Scope is derived via ClassifyScope. The AdminModules BREADTH clause is retained
            // UNCHANGED: dropping it (i.e. granting every Tenant-scoped module) would newly add organization.* and
            // goldenslim.* to the Admin baseline — a real, non-zero delta that Faz 0 forbids. See the delta note above.
            AdminRole => available
                .Where(p => (p.Scope == PermissionScope.Tenant && AdminModules.Contains(p.Module))
                            || TenantSelfServicePermissions.Contains(p.Key))
                .ToList(),

            // FEAT-ROLEPERMS-REDESIGN (Part A) — the tenant-settings (Security/Menu Settings) keys are now a distinct
            // module (Module="tenant-settings"), so they'd otherwise fall into the Viewer read branch. They're a
            // sensitive tenant self-service capability: the Admin gets them via the whitelist clause above, but the
            // default Viewer must NOT — so exclude the curated tenant self-service keys here explicitly.
            // İŞ3-FAZ0 — `!IsPlatform` → `Scope == Tenant` (bit-identical via ClassifyScope).
            // MOD-0022 CT-D10 — plus the exact DefaultSignerPermissions (tenant-scoped only), and nothing else new.
            ViewerRole => available
                .Where(p => p.Scope == PermissionScope.Tenant
                            && ((string.Equals(p.Action, ReadAction, StringComparison.OrdinalIgnoreCase)
                                 && !TenantSelfServicePermissions.Contains(p.Key)
                                 && !EntitlementOnlyViewerPermissions.Contains(p.Key))
                                || DefaultSignerPermissions.Contains(p.Key)))
                .ToList(),

            _ => Array.Empty<Permission>()
        };
    }

    // İŞ3-FAZ0 — the escalation boundary now reads the explicit Scope signal instead of the Module name. Behaviour is
    // unchanged in Faz 0 because Scope is derived from the same PlatformAdminModules set via ClassifyScope.
    public static bool IsPlatform(Permission permission)
        => permission.Scope == PermissionScope.PlatformAdmin;

    /// <summary>
    /// FEAT-ROLEPERMS-TENANT-SCOPE — a permission a TENANT role may hold: any tenant-scoped permission, plus the
    /// curated tenant self-service platform.* keys. This is the escalation boundary for MANUAL assignment
    /// (AssignPermissionCommandHandler) and the tenant-assignable catalog endpoint, mirroring the same boundary that
    /// <see cref="SelectFor"/> enforces during default provisioning so the two cannot drift.
    /// İŞ3-FAZ0 — `!IsPlatform` → `Scope == Tenant` (bit-identical via ClassifyScope).
    /// </summary>
    public static bool IsTenantAssignable(Permission permission)
        => CanBeGrantedToHumanRole(permission)
           && (permission.Scope == PermissionScope.Tenant || TenantSelfServicePermissions.Contains(permission.Key));

    /// <summary>
    /// Canonical safety boundary for permissions that may be granted to human roles. Non-human execution
    /// permissions remain catalogued, but default-role provisioning, catalog auto-grants and manual assignment
    /// must all consult this policy before creating a new role grant. Existing grants are intentionally untouched.
    /// </summary>
    public static bool CanBeGrantedToHumanRole(Permission permission)
    {
        ArgumentNullException.ThrowIfNull(permission);
        return !NonHumanPermissionKeys.Contains(permission.Key);
    }
}
