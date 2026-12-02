using System.Text.Json;
using Diten.AuthService.Application.Common.Exceptions;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Authorization;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Microsoft.Extensions.Logging;
using Diten.AuthService.Application.Common.Entitlements;

namespace Diten.AuthService.Application.Common.Services;

/// <summary>Pure, exact-delta planner. Never calls the general entitlement reconciler.</summary>
public static class EntitlementReconciliationPlanner
{
    public static EntitlementReconciliationPlan Build(EntitlementLocalSnapshot local,
        EntitlementAuthoritySnapshot authority, Guid operationId, string provenanceSha256,
        string binarySha256, string sourceHead, DateTimeOffset now)
    {
        if (operationId == Guid.Empty || local.TenantId != EntitlementReconciliationPlan.TargetTenant
            || authority.RequestedTenantId != local.TenantId || authority.ModuleCode != EntitlementReconciliationPlan.Module
            || !authority.TenantActive || !authority.OperatorActive || !local.Operator.IsAuthorized
            || local.Operator.TenantId != EntitlementReconciliationPlan.AdminTenant
            || authority.NormalizedOperatorEmail != local.Operator.NormalizedEmail)
            throw new InvalidOperationException("RECONCILIATION_AUTHORITY_DENIED");
        ProductIdentityLifecycleEntitlementGrantProfile.ValidateExactDeclaredPermissionSet(authority.PermissionKeys);
        var declared = local.Permissions.Where(p => authority.PermissionKeys.Contains(p.Key, StringComparer.Ordinal)).ToArray();
        ProductIdentityLifecycleEntitlementGrantProfile.ValidateAndResolveDefinitions(declared, local.Permissions);
        var recoveryIds = local.Permissions.Where(p => ProductIdentityLifecycleEntitlementGrantProfile.IsNonHumanPermissionKey(p.Key))
            .Select(p => p.Id).ToHashSet();
        if (local.Grants.Any(g => !g.IsDeleted && recoveryIds.Contains(g.PermissionId)
            && local.Roles.Single(r => r.Id == g.RoleId).Name != "ProductIdentityRecoveryOperator"))
            throw new InvalidOperationException("HUMAN_RECOVERY_GRANT_FORBIDDEN");
        var expected = new (string Role, string Key)[]
        {
            ("ProductDataSteward", "mdm.gskus.request-correction"), ("ProductDataSteward", "mdm.gskus.update"),
            ("ProductDataSteward", "mdm.gskus.withdraw"), ("ProductDataSteward", "mdm.lskus.withdraw"),
            ("ProductIdentityRetirementSteward", "mdm.gskus.request-retirement"),
            ("ProductIdentityRetirementSteward", "mdm.lskus.request-retirement")
        };
        var rows = new List<EntitlementReconciliationRow>();
        foreach (var item in expected)
        {
            var role = local.Roles.Single(r => r.Name == item.Role && r.TenantId == local.TenantId && !r.IsDeleted);
            var permission = local.Permissions.Single(p => p.Key == item.Key && !p.IsDeleted);
            if (local.Grants.Any(g => g.RoleId == role.Id && g.PermissionId == permission.Id))
                throw new InvalidOperationException("EXPECTED_ADD_ALREADY_PRESENT_OR_TOMBSTONED");
            rows.Add(new("add", EntitlementReconciliationPlan.DeterministicId(operationId, "grant:" + item.Role + ":" + item.Key),
                role.Id, role.Name, permission.Id, permission.Key, permission.Module, permission.Scope,
                GrantSource.Module, EntitlementReconciliationPlan.Module));
        }
        var stale = local.Grants.Single(g => g.Id == EntitlementReconciliationPlan.RemovedGrant);
        var staleRole = local.Roles.Single(r => r.Id == stale.RoleId && !r.IsDeleted);
        var stalePermission = local.Permissions.Single(p => p.Id == stale.PermissionId && !p.IsDeleted);
        if (stale.IsDeleted || stale.TenantId != local.TenantId || stale.GrantSource != GrantSource.Module
            || stale.SourceModuleCode != EntitlementReconciliationPlan.Module
            || staleRole.Name != "ProductIdentityRetirementSteward" || stalePermission.Key != "mdm.lskus.retire")
            throw new InvalidOperationException("EXACT_REMOVAL_PRECONDITION_FAILED");
        rows.Add(new("remove", stale.Id, staleRole.Id, staleRole.Name, stalePermission.Id, stalePermission.Key,
            stalePermission.Module, stalePermission.Scope, stale.GrantSource, stale.SourceModuleCode));
        // Any additional dedicated-role drift is outside the +6/-1 authorization.
        foreach (var definition in ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles)
        {
            var role = local.Roles.Single(r => r.TenantId == local.TenantId && r.Name == definition.RoleName && !r.IsDeleted);
            foreach (var key in definition.PermissionKeys)
            {
                var permission = local.Permissions.Single(p => p.Key == key && !p.IsDeleted);
                var matches = local.Grants.Where(g => g.RoleId == role.Id && g.PermissionId == permission.Id && !g.IsDeleted).ToArray();
                var isAdd = expected.Contains((role.Name, key));
                if (matches.Length != (isAdd ? 0 : 1)) throw new InvalidOperationException("UNEXPECTED_ROLE_GRANT_DRIFT");
            }
            var extra = local.Grants.Where(g => g.RoleId == role.Id && !g.IsDeleted && g.GrantSource == GrantSource.Module
                && g.SourceModuleCode == EntitlementReconciliationPlan.Module)
                .Where(g => !definition.PermissionKeys.Contains(local.Permissions.Single(p => p.Id == g.PermissionId).Key, StringComparer.Ordinal));
            if (extra.Any(g => g.Id != stale.Id)) throw new InvalidOperationException("UNEXPECTED_MODULE_GRANT_DRIFT");
        }
        return new(1, operationId, local.TenantId, EntitlementReconciliationPlan.Module, local.Operator.UserId,
            "PlatformAdministrator", local.Operator.Fingerprint, authority.Fingerprint, local.Fingerprint,
            local.QuiescenceFingerprint, local.RoleAssignmentVersion,
            Array.AsReadOnly(local.AffectedHolderIds.Order().ToArray()), Array.AsReadOnly(local.ActiveRefreshTokenIds.Order().ToArray()),
            rows.AsReadOnly(), provenanceSha256, binarySha256, sourceHead, now);
    }
}

/// <summary>
/// Applies the locked entitlement → role-permission revoke semantics
/// (services/Diten.AuthService/docs/entitlement-permission-bridge.md, S2) over the S1 grant-source
/// fields. Pure-ish (repository-backed, no transport) so it is unit-testable and reused by the
/// eventing consumer.
/// </summary>
public sealed class EntitlementPermissionSyncService : IEntitlementPermissionSyncService
{
    // Role targeting (S2 left this to S3): the default-provisioned tenant roles receive module grants.
    // Admin gets the module's full permission set; Viewer gets the module's read permissions only —
    // mirroring the S1 baseline role semantics (administrative vs read-only), scoped to the module.
    private static readonly string[] TargetRoleNames =
        [DefaultRolePermissionTemplate.AdminRole, DefaultRolePermissionTemplate.ViewerRole];

    private static readonly string[] ReconciliationRoleNames =
    [
        DefaultRolePermissionTemplate.AdminRole,
        DefaultRolePermissionTemplate.ViewerRole,
        ProductAbbreviationEntitlementGrantProfile.RequesterRole,
        ProductAbbreviationEntitlementGrantProfile.StewardRole,
        ProductAbbreviationEntitlementGrantProfile.ApproverRole,
        ProductAbbreviationEntitlementGrantProfile.AuditorRole,
        ProductLegalEntityScopeEntitlementGrantProfile.StewardRole,
        ProductLegalEntityScopeEntitlementGrantProfile.AuditorRole,
        ProductLegalEntityScopeEntitlementGrantProfile.RolloutOperatorRole,
        ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
        ProductIdentityLifecycleEntitlementGrantProfile.ApproverRole,
        ProductIdentityLifecycleEntitlementGrantProfile.RetirementStewardRole,
        // MOD-0018-FU31: without them a lost depot entitlement would leave these roles' Module rows behind.
        PutawayPickingPackingEntitlementGrantProfile.SupervisorRole,
        PutawayPickingPackingEntitlementGrantProfile.ShippingPlannerRole,
        PutawayPickingPackingEntitlementGrantProfile.OperatorRole
    ];

    private const string SyncTrigger = "entitlement-sync";
    private const string SystemActor = "system";

    private readonly IPermissionRepository _permissions;
    private readonly IRoleRepository _roles;
    private readonly IRolePermissionRepository _rolePermissions;
    private readonly IPpmEntitlementPermissionPolicy _ppmPolicy;
    private readonly IRoleAuditRecorder _roleAudit;
    private readonly IAuthAuditService _authAudit;
    private readonly ILogger<EntitlementPermissionSyncService> _logger;

    public EntitlementPermissionSyncService(
        IPermissionRepository permissions,
        IRoleRepository roles,
        IRolePermissionRepository rolePermissions,
        IPpmEntitlementPermissionPolicy ppmPolicy,
        IRoleAuditRecorder roleAudit,
        IAuthAuditService authAudit,
        ILogger<EntitlementPermissionSyncService> logger)
    {
        _permissions = permissions;
        _roles = roles;
        _rolePermissions = rolePermissions;
        _ppmPolicy = ppmPolicy;
        _roleAudit = roleAudit;
        _authAudit = authAudit;
        _logger = logger;
    }

    /// <summary>
    /// MOD-0018-FU31 TEST SEAM (the <c>Q358ShipmentGrantRetractionRunner</c> hook pattern): called at fixed points of the
    /// depot path with the subject (tenant, role or grant id). Production never sets it. A test that simulates a crash throws
    /// an <see cref="OperationCanceledException"/> from it, which every per-module catch of this service lets through, so the
    /// whole run stops (design record 01, K-E hook rule).
    /// </summary>
    public Func<WarehouseSyncPoint, Guid, Task>? WarehouseTestHook { get; set; }

    public async Task GrantModuleAsync(Guid tenantId, string moduleCode, string actor, CancellationToken ct = default)
    {
        // BL-360 — the refusal gate and the processing below read the SAME normalized code (trim + lower), so
        // " PPM " / " ppm " / "Ppm" are refused exactly like "PPM". Gating on the raw code with an ignore-case
        // compare let a padded code through and then normalize to "ppm" (Codex review of 0bf3b283, 2026-09-11).
        // PpmEntitlementPermissionPolicy.Applies (resolver-facing, exact-case) is deliberately not used here.
        var code = ModulePermissionResolver.NormalizeModuleCode(moduleCode);
        if (_ppmPolicy.IsPpmModuleCodeAnyCase(code)) return;
        if (code.Length == 0)
        {
            return; // fail-safe: blank module code is a no-op
        }

        var catalog = await _permissions.GetAllAsync(ct);
        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            // MOD-0018-FU31 depot order: the catalog first, then the safe narrowing step, before anything can refuse.
            var depotCatalog = catalog.ToList();
            await WarehouseHookAsync(WarehouseSyncPoint.CatalogRead, tenantId);
            await NarrowViewerPersonalDataReadAsync(tenantId, code, depotCatalog, ct);
            catalog = depotCatalog;
        }

        var modulePermissions = ModulePermissionResolver.ResolvePermissions(moduleCode, catalog);
        // unmatched / platform module → no-op (resolver already excludes platform)
        await GrantPermissionsToRolesAsync(tenantId, code, modulePermissions, catalog.ToList(), actor, ct);
    }

    public async Task GrantModuleWithKeysAsync(
        Guid tenantId,
        string moduleCode,
        IReadOnlyCollection<string> permissionKeys,
        string actor,
        CancellationToken ct = default)
    {
        // BL-360 — same gate as GrantModuleAsync: normalized code first, then the refusal.
        var code = ModulePermissionResolver.NormalizeModuleCode(moduleCode);
        if (_ppmPolicy.IsPpmModuleCodeAnyCase(code)) return;
        if (code.Length == 0)
        {
            return; // fail-safe: blank module code is a no-op
        }

        var suppliedKeys = permissionKeys ?? Array.Empty<string>();
        var normalizedKeys = suppliedKeys
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Select(k => k.Trim())
            .ToList();
        var keySet = normalizedKeys.ToHashSet(StringComparer.OrdinalIgnoreCase);

        // MOD-0018-FU31 — the depot profile is recognised by the MODULE CODE (never by the warehouse. prefix alone).
        // Order (pack Runtime Constraints "Depo eşitlemesinin sırası"): 1. catalog read, 2. the safe narrowing step —
        // both BEFORE any descriptor or catalog validation, so a refused declaration still narrows the Viewer.
        var isWarehouseProfile = PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code);
        IReadOnlyList<Permission>? depotCatalog = null;
        if (isWarehouseProfile)
        {
            depotCatalog = (await _permissions.GetAllAsync(ct)).ToList();
            await WarehouseHookAsync(WarehouseSyncPoint.CatalogRead, tenantId);
            await NarrowViewerPersonalDataReadAsync(tenantId, code, depotCatalog, ct);
        }

        var isProductAbbreviationProfile =
            ProductAbbreviationEntitlementGrantProfile.AppliesTo(code, keySet);
        var isProductLegalEntityScopeProfile =
            ProductLegalEntityScopeEntitlementGrantProfile.AppliesTo(code, keySet);
        var isProductIdentityLifecycleProfile =
            ProductIdentityLifecycleEntitlementGrantProfile.AppliesTo(code, keySet);
        if ((isProductAbbreviationProfile || isProductLegalEntityScopeProfile || isProductIdentityLifecycleProfile
             || isWarehouseProfile)
            && (normalizedKeys.Count != suppliedKeys.Count || keySet.Count != normalizedKeys.Count))
        {
            throw new InvalidOperationException(
                "Special entitlement reconciliation rejects blank or duplicate permission descriptors.");
        }
        if (isProductAbbreviationProfile)
        {
            ProductAbbreviationEntitlementGrantProfile.ValidateExactPermissionSet(keySet);
            ValidateExactProductAbbreviationDescriptorKeys(keySet);
        }
        if (isProductLegalEntityScopeProfile)
        {
            ProductLegalEntityScopeEntitlementGrantProfile.ValidateExactPermissionSet(keySet);
        }
        if (isProductIdentityLifecycleProfile)
        {
            ProductIdentityLifecycleEntitlementGrantProfile.ValidateExactDeclaredPermissionSet(keySet);
        }
        if (isWarehouseProfile && normalizedKeys.Count > 0)
        {
            // K-3 on the declaration as sent (Ordinal): an upper-case or wildcard spelling is an unknown key.
            PutawayPickingPackingEntitlementGrantProfile.ValidateDeclaredPermissionSet(normalizedKeys);
        }

        var catalog = depotCatalog ?? await _permissions.GetAllAsync(ct);
        var activeModuleCatalog = catalog
            .Where(permission => !permission.IsDeleted
                                 && string.Equals(
                                     ModulePermissionResolver.NormalizeModuleCode(permission.Module),
                                     code,
                                     StringComparison.OrdinalIgnoreCase))
            .ToList();
        var catalogContainsProductProfile = activeModuleCatalog.Any(permission =>
            ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey(permission.Key)
            || ProductLegalEntityScopeEntitlementGrantProfile.IsProductLegalEntityScopeKey(permission.Key)
            || ProductIdentityLifecycleEntitlementGrantProfile.IsOwnedPermissionKey(permission.Key));
        var catalogContainsSpecialProfile = catalogContainsProductProfile
            // MOD-0018-FU31: the depot module's own catalog carries warehouse keys (module code first, then the prefix).
            || (isWarehouseProfile
                && activeModuleCatalog.Any(permission => PutawayPickingPackingEntitlementGrantProfile.IsWarehouseKey(permission.Key)));
        var lifecycleDeactivationSnapshot = !isProductIdentityLifecycleProfile
            && activeModuleCatalog.Any(permission =>
                ProductIdentityLifecycleEntitlementGrantProfile.IsOwnedPermissionKey(permission.Key))
            && ProductIdentityLifecycleEntitlementGrantProfile.BasePermissionKeys.All(keySet.Contains)
            // BL-573: a deactivation snapshot carries neither the owned lifecycle keys nor the stock-behaviour keys.
            && !keySet.Any(ProductIdentityLifecycleEntitlementGrantProfile.IsDedicatedOnlyPermissionKey);

        // No declared keys normally fall back to the convention resolver. A module whose active catalog contains a
        // special least-privilege profile must never take that path: an authoritative empty descriptor snapshot is
        // malformed, not permission to reconstruct a broader grant set from the Auth catalog.
        if (keySet.Count == 0)
        {
            if (catalogContainsSpecialProfile)
            {
                throw new InvalidOperationException(
                    "Special entitlement reconciliation rejects an empty active module descriptor set.");
            }

            await GrantModuleAsync(tenantId, moduleCode, actor, ct);
            return;
        }

        // Catalog is authoritative: grant exactly the permissions the module DECLARES, by Key — namespace-agnostic,
        // so organization's platform.organization-units.* / platform.positions.* keys resolve where the convention
        // (Module==ModuleCode) could not. Per-role selection (Admin=full, Viewer=read) is preserved.
        if (isProductAbbreviationProfile || isProductLegalEntityScopeProfile
            || isProductIdentityLifecycleProfile || catalogContainsProductProfile
            || isWarehouseProfile)
        {
            var authoritativeKeys = activeModuleCatalog
                .Select(permission => permission.Key)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (isProductIdentityLifecycleProfile || lifecycleDeactivationSnapshot)
            {
                authoritativeKeys.UnionWith(
                    ProductIdentityLifecycleEntitlementGrantProfile.DeclaredCrossModuleDependencyKeys);
            }
            if (lifecycleDeactivationSnapshot)
            {
                authoritativeKeys.RemoveWhere(key =>
                    ProductIdentityLifecycleEntitlementGrantProfile.IsDedicatedOnlyPermissionKey(key));
            }
            if (!keySet.SetEquals(authoritativeKeys))
            {
                throw new InvalidOperationException(
                    "Special entitlement reconciliation requires the complete active module descriptor set.");
            }
        }

        var modulePermissions = catalog
            .Where(p => !p.IsDeleted && keySet.Contains(p.Key))
            .ToList();

        if (isProductAbbreviationProfile)
        {
            ProductAbbreviationEntitlementGrantProfile.ValidateExactPermissionSet(
                modulePermissions.Select(permission => permission.Key));
        }
        if (isProductLegalEntityScopeProfile)
        {
            ProductLegalEntityScopeEntitlementGrantProfile.ValidateExactPermissionDefinitions(modulePermissions);
        }
        if (isProductIdentityLifecycleProfile)
        {
            ProductIdentityLifecycleEntitlementGrantProfile.ValidateAndResolveDefinitions(modulePermissions, catalog);
        }

        await GrantPermissionsToRolesAsync(tenantId, code, modulePermissions, catalog.ToList(), actor, ct);
    }

    // Shared role-grant body: assigns the resolved module permissions to the target roles as Module-grants
    // (Admin = full set, Viewer = read-only), idempotently. Empty set → no-op.
    private async Task GrantPermissionsToRolesAsync(
        Guid tenantId,
        string code,
        IReadOnlyList<Permission> modulePermissions,
        IReadOnlyList<Permission> globalCatalog,
        string actor,
        CancellationToken ct)
    {
        // BL-359 — defense in depth: module-entitlement sync never grants an explicit-grant-only key, even
        // if a future module code or key set were to reach this shared path. PPM itself is already fully
        // blocked above by IsPpmModuleCodeAnyCase, so this is currently a no-op filter for PPM specifically.
        modulePermissions = modulePermissions
            .Where(permission => !ExplicitGrantOnlyPermissions.Keys.Contains(permission.Key))
            .ToList();

        if (modulePermissions.Count == 0)
        {
            return;
        }

        // MOD-0018-FU31 — the PUTAWAY-PICKING-PACKING profile (module code only): Admin all, Viewer reads minus the
        // personal-data read, three dedicated system roles; audited, write-ahead on every removal.
        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            await ReconcileWarehouseProfileAsync(tenantId, code, modulePermissions, globalCatalog, actor, ct);
            return;
        }

        var permissionKeys = modulePermissions.Select(permission => permission.Key).ToArray();
        var hasProductAbbreviationProfile =
            ProductAbbreviationEntitlementGrantProfile.AppliesTo(code, permissionKeys);
        var hasProductLegalEntityScopeProfile =
            ProductLegalEntityScopeEntitlementGrantProfile.AppliesTo(code, permissionKeys);
        var hasProductIdentityLifecycleProfile =
            ProductIdentityLifecycleEntitlementGrantProfile.AppliesTo(code, permissionKeys);
        if (hasProductAbbreviationProfile || hasProductLegalEntityScopeProfile
            || hasProductIdentityLifecycleProfile)
        {
            if (hasProductAbbreviationProfile)
            {
                ProductAbbreviationEntitlementGrantProfile.ValidateExactPermissionSet(permissionKeys);
            }
            if (hasProductLegalEntityScopeProfile)
            {
                ProductLegalEntityScopeEntitlementGrantProfile.ValidateExactPermissionSet(permissionKeys);
            }
            if (hasProductIdentityLifecycleProfile)
            {
                ProductIdentityLifecycleEntitlementGrantProfile.ValidateExactDeclaredPermissionSet(permissionKeys);
            }

            await ReconcileSpecialProfilesAsync(
                tenantId,
                code,
                modulePermissions,
                globalCatalog,
                hasProductAbbreviationProfile,
                hasProductLegalEntityScopeProfile,
                hasProductIdentityLifecycleProfile,
                actor,
                ct);
            return;
        }

        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is null)
            {
                continue; // role not provisioned yet → skip (idempotent / fail-safe)
            }

            var rolePermissions = SelectForRole(roleName, modulePermissions);
            if (rolePermissions.Count == 0)
            {
                continue;
            }

            var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);

            foreach (var permission in rolePermissions)
            {
                // Align with the unique index (RoleId, PermissionId, TenantId): if this permission is ALREADY
                // granted to the role by ANY source (System baseline / Manual operator / another Module), do NOT
                // insert — that would hit E11000 and abort the whole sync. Safe-skip keeps baseline/manual intact
                // (we never downgrade or duplicate); the permission is already effective for the role.
                var alreadyGranted = existing.Any(rp => rp.PermissionId == permission.Id);
                if (alreadyGranted)
                {
                    continue; // idempotent
                }

                await _rolePermissions.AssignAsync(
                    RolePermission.ModuleGrant(role.Id, permission.Id, tenantId, actor, code),
                    ct);
            }
        }
    }

    public async Task RevokeModuleAsync(Guid tenantId, string moduleCode, string actor, CancellationToken ct = default)
    {
        // BL-360 — revoke reads the same normalized code as grant, so no spelling of PPM can bulk-revoke it.
        var code = ModulePermissionResolver.NormalizeModuleCode(moduleCode);
        if (_ppmPolicy.IsPpmModuleCodeAnyCase(code)) return;
        if (code.Length == 0)
        {
            return;
        }

        if (PutawayPickingPackingEntitlementGrantProfile.AppliesTo(code))
        {
            await RevokeWarehouseModuleAsync(tenantId, code, ct);
            return;
        }

        IReadOnlyList<Role> dedicatedRoles = Array.Empty<Role>();
        if (string.Equals(
                code,
                ProductAbbreviationEntitlementGrantProfile.ModuleCode,
                StringComparison.OrdinalIgnoreCase))
        {
            dedicatedRoles = await ResolveDedicatedRolesAsync(
                tenantId,
                includeProductAbbreviation: true,
                includeProductLegalEntityScope: true,
                includeProductIdentityLifecycle: true,
                createMissing: false,
                ct);
        }

        var roles = new List<Role>();
        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is not null)
            {
                roles.Add(role);
            }
        }
        roles.AddRange(dedicatedRoles);

        foreach (var role in roles.DistinctBy(item => item.Id))
        {
            var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);

            // Drop ONLY this module's grants. System (baseline) and Manual (operator) grants — and
            // Module grants from other source modules (shared permissions) — are left untouched, so a
            // shared permission survives until its last contributing entitlement is removed.
            var toRemove = existing
                .Where(rp => rp.GrantSource == GrantSource.Module
                             && string.Equals(rp.SourceModuleCode, code, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var rp in toRemove)
            {
                await _rolePermissions.RemoveByIdAsync(rp.Id, tenantId, ct);
            }
        }
    }

    public async Task SyncTenantModulesAsync(
        Guid tenantId,
        IReadOnlyCollection<string> entitledModuleCodes,
        string actor,
        CancellationToken ct = default)
    {
        // Normalize + dedupe the authoritative entitled set (blank codes dropped).
        var entitled = (entitledModuleCodes ?? Array.Empty<string>())
            .Select(ModulePermissionResolver.NormalizeModuleCode)
            .Where(c => c.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 1) Grant every currently-entitled module (idempotent; no-op for already-granted). Best-effort PER
        //    module: one module's failure (e.g. a transient repo error) must not abort the rest — workflow must
        //    still be granted even if goldenslim hiccuped.
        //    MOD-0018-FU31 (F-3): a special profile's failure (product legal-entity scope, depot) is RETAINED, not thrown at
        //    once — the loop and the stale revoke pass finish first, then the failure is thrown (the WithKeys pattern).
        var failures = new List<Exception>();
        foreach (var code in entitled)
        {
            try
            {
                await GrantModuleAsync(tenantId, code, actor, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "entitlement.sync.grant_failed TenantId={TenantId} ModuleCode={ModuleCode}", tenantId, code);
                if (IsCompositeSpecialModule(code))
                {
                    failures.Add(new InvalidOperationException(
                        $"Entitlement grant reconciliation failed for module '{code}'.",
                        ex));
                }
            }
        }

        // 2) Revoke Module-grants whose source module is no longer entitled (plan downgrade / removal). System
        //    (baseline) and Manual (operator) grants are never considered. Other modules' grants are preserved.
        //    MOD-0018-FU31 (CT round 1, item 6): the depot's revoke failure (its certain local audit) is retained like its
        //    grant failure above and thrown after the pass; every other module's stays logged-only, as before.
        await RevokeStaleModulesAsync(tenantId, entitled, actor, ct, failures, PutawayPickingPackingEntitlementGrantProfile.AppliesTo);

        if (failures.Count == 1)
        {
            throw failures[0];
        }

        if (failures.Count > 1)
        {
            throw new AggregateException("One or more entitlement module reconciliations failed.", failures);
        }
    }

    public async Task SyncTenantModulesWithKeysAsync(
        Guid tenantId,
        IReadOnlyCollection<EntitledModulePermissionKeys> modules,
        string actor,
        CancellationToken ct = default)
    {
        var list = (modules ?? Array.Empty<EntitledModulePermissionKeys>())
            .Where(m => m is not null && !string.IsNullOrWhiteSpace(m.ModuleCode))
            .ToList();

        // The authoritative entitled set (normalized + deduped) for the revoke pass.
        var entitled = list
            .Select(m => ModulePermissionResolver.NormalizeModuleCode(m.ModuleCode))
            .Where(c => c.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // 1) Grant every entitled module from its DECLARED catalog key set. Continue the pass so independent modules
        //    can converge, but retain every failure: the caller must not mark the integration event complete.
        var failures = new List<Exception>();
        foreach (var module in list)
        {
            try
            {
                await GrantModuleWithKeysAsync(tenantId, module.ModuleCode, module.PermissionKeys, actor, ct);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "entitlement.sync.grant_failed TenantId={TenantId} ModuleCode={ModuleCode}", tenantId, module.ModuleCode);
                failures.Add(new InvalidOperationException(
                    $"Entitlement grant reconciliation failed for module '{module.ModuleCode}'.",
                    ex));
            }
        }

        // 2) Revoke Module-grants whose source module is no longer entitled. Identical semantics to the
        //    convention-based sync — System/Manual grants are never touched.
        await RevokeStaleModulesAsync(tenantId, entitled, actor, ct, failures);

        if (failures.Count > 0)
        {
            // Preserve the established single-module failure contract. A multi-module pass uses an
            // aggregate so independent modules can converge without hiding any reconciliation error.
            if (list.Count == 1 && failures.Count == 1)
            {
                throw failures[0];
            }

            throw new AggregateException("One or more entitlement module reconciliations failed.", failures);
        }
    }

    // Drops Module-grants whose source module is no longer in the entitled set. System (baseline) and Manual
    // (operator) grants are never considered; other modules' grants are preserved (shared-permission safe).
    private async Task RevokeStaleModulesAsync(
        Guid tenantId,
        IReadOnlySet<string> entitled,
        string actor,
        CancellationToken ct,
        ICollection<Exception>? failures = null,
        Func<string, bool>? retainFailure = null)
    {
        foreach (var roleName in ReconciliationRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is null)
            {
                continue;
            }

            var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
            var staleSourceCodes = existing
                .Where(rp => rp.GrantSource == GrantSource.Module && !string.IsNullOrWhiteSpace(rp.SourceModuleCode))
                .Select(rp => ModulePermissionResolver.NormalizeModuleCode(rp.SourceModuleCode))
                .Where(c => c.Length > 0 && !entitled.Contains(c))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var stale in staleSourceCodes)
            {
                try
                {
                    await RevokeModuleAsync(tenantId, stale, actor, ct);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "entitlement.sync.revoke_failed TenantId={TenantId} ModuleCode={ModuleCode}", tenantId, stale);
                    if (retainFailure?.Invoke(stale) ?? true)
                    {
                        failures?.Add(new InvalidOperationException(
                            $"Entitlement revoke reconciliation failed for module '{stale}'.",
                            ex));
                    }
                }
            }
        }
    }

    private static IReadOnlyList<Permission> SelectForRole(string roleName, IReadOnlyList<Permission> modulePermissions)
        => roleName switch
        {
            DefaultRolePermissionTemplate.AdminRole => modulePermissions,
            DefaultRolePermissionTemplate.ViewerRole => modulePermissions
                .Where(p => string.Equals(p.Action, DefaultRolePermissionTemplate.ReadAction, StringComparison.OrdinalIgnoreCase)
                            // MOD-0018-FU31 (F-5 (i)): never auto-granted to the Viewer, whatever module declares it.
                            && !DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.Contains(p.Key))
                .ToList(),
            _ => Array.Empty<Permission>()
        };

    private async Task ReconcileSpecialProfilesAsync(
        Guid tenantId,
        string code,
        IReadOnlyList<Permission> modulePermissions,
        IReadOnlyList<Permission> globalCatalog,
        bool includeProductAbbreviation,
        bool includeProductLegalEntityScope,
        bool includeProductIdentityLifecycle,
        string actor,
        CancellationToken ct)
    {
        var abbreviationPermissions = modulePermissions
            .Where(permission => ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey(permission.Key))
            .ToDictionary(permission => permission.Key, StringComparer.OrdinalIgnoreCase);
        var legalEntityScopePermissions = modulePermissions
            .Where(permission => ProductLegalEntityScopeEntitlementGrantProfile.IsProductLegalEntityScopeKey(permission.Key))
            .ToDictionary(permission => permission.Key, StringComparer.OrdinalIgnoreCase);
        var productIdentityPermissions = modulePermissions
            .Where(permission => ProductIdentityLifecycleEntitlementGrantProfile.IsBasePermissionKey(permission.Key)
                                 || ProductIdentityLifecycleEntitlementGrantProfile.IsDedicatedOnlyPermissionKey(permission.Key))
            .ToDictionary(permission => permission.Key, StringComparer.Ordinal);
        // Recovery is deliberately catalogued for a non-human execution path. This reconciliation must neither
        // create a human-role grant for it nor silently turn the new-grant guard into historical-grant cleanup.
        // Existing recovery grants remain an independently reviewed/remediated finding.
        var protectedNonHumanPermissionIds = modulePermissions
            .Where(permission => ProductIdentityLifecycleEntitlementGrantProfile.IsNonHumanPermissionKey(permission.Key))
            .Select(permission => permission.Id)
            .ToHashSet();
        var genericPermissions = modulePermissions
            .Where(permission => !ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey(permission.Key)
                                 && !ProductLegalEntityScopeEntitlementGrantProfile.IsProductLegalEntityScopeKey(permission.Key)
                                 // BL-573: the stock-behaviour edit keys follow the owned lifecycle keys — dedicated roles only.
                                 && !ProductIdentityLifecycleEntitlementGrantProfile.IsDedicatedOnlyPermissionKey(permission.Key)
                                 && !ProductIdentityLifecycleEntitlementGrantProfile.IsNonHumanPermissionKey(permission.Key)
                                 && !ProductIdentityLifecycleEntitlementGrantProfile.IsDeclaredCrossModuleDependencyKey(permission.Key))
            .ToList();

        if (includeProductAbbreviation)
        {
            ValidateProductAbbreviationPermissionDefinitions(abbreviationPermissions.Values);
        }
        if (includeProductLegalEntityScope)
        {
            ProductLegalEntityScopeEntitlementGrantProfile.ValidateExactPermissionDefinitions(
                legalEntityScopePermissions.Values);
        }
        IReadOnlyDictionary<string, Permission> workflowDependencies =
            new Dictionary<string, Permission>(StringComparer.Ordinal);
        if (includeProductIdentityLifecycle)
        {
            workflowDependencies = ProductIdentityLifecycleEntitlementGrantProfile.ValidateAndResolveDefinitions(
                modulePermissions,
                globalCatalog);
        }

        // All applicable dedicated role names are preflighted before the first role or grant mutation. A collision in
        // either special profile therefore cannot leave the other profile partially provisioned.
        var dedicatedRoles = await ResolveDedicatedRolesAsync(
            tenantId,
            includeProductAbbreviation,
            includeProductLegalEntityScope,
            includeProductIdentityLifecycle,
            createMissing: true,
            ct);
        var plans = new List<(Role Role, IReadOnlyList<Permission> Permissions)>();

        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is null)
            {
                continue;
            }

            IReadOnlyList<Permission> permissions = roleName switch
            {
                DefaultRolePermissionTemplate.AdminRole => genericPermissions
                    .Concat(includeProductAbbreviation
                        ? [abbreviationPermissions[ProductAbbreviationEntitlementGrantProfile.Read]]
                        : Array.Empty<Permission>())
                    .Concat(includeProductLegalEntityScope
                        ? [legalEntityScopePermissions[ProductLegalEntityScopeEntitlementGrantProfile.Read]]
                        : Array.Empty<Permission>())
                    .ToList(),
                DefaultRolePermissionTemplate.ViewerRole => genericPermissions
                    .Where(permission => string.Equals(
                        permission.Action,
                        DefaultRolePermissionTemplate.ReadAction,
                        StringComparison.OrdinalIgnoreCase))
                    .Concat(includeProductAbbreviation
                        ? [abbreviationPermissions[ProductAbbreviationEntitlementGrantProfile.Read]]
                        : Array.Empty<Permission>())
                    // MOD-0018-FU31 (F-5 (i)): the Viewer plan of every special profile excludes it too.
                    .Where(permission => !DefaultRolePermissionTemplate.ViewerAutoGrantExcludedPermissions.Contains(permission.Key))
                    .ToList(),
                _ => Array.Empty<Permission>()
            };
            plans.Add((role, permissions));
        }

        foreach (var role in dedicatedRoles)
        {
            var abbreviationTemplate = ProductAbbreviationEntitlementGrantProfile.DedicatedRoles
                .SingleOrDefault(item => string.Equals(item.RoleName, role.Name, StringComparison.Ordinal));
            if (abbreviationTemplate is not null)
            {
                plans.Add((
                    role,
                    abbreviationTemplate.PermissionKeys.Select(key => abbreviationPermissions[key]).ToList()));
                continue;
            }

            var scopeTemplate = ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles
                .SingleOrDefault(item => string.Equals(item.RoleName, role.Name, StringComparison.Ordinal));
            if (scopeTemplate is not null)
            {
                plans.Add((
                    role,
                    includeProductLegalEntityScope
                        ? scopeTemplate.PermissionKeys.Select(key => legalEntityScopePermissions[key]).ToList()
                        : Array.Empty<Permission>()));
                continue;
            }

            var lifecycleTemplate = ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles
                .Single(item => string.Equals(item.RoleName, role.Name, StringComparison.Ordinal));
            plans.Add((
                role,
                includeProductIdentityLifecycle
                    ? lifecycleTemplate.PermissionKeys
                        // BL-573 (CT decision A): the Steward's stock-behaviour keys only when the module declares all
                        // three — otherwise none (no KeyNotFound on a catalog that does not carry them yet).
                        .Concat(string.Equals(role.Name, ProductIdentityLifecycleEntitlementGrantProfile.StewardRole,
                                StringComparison.Ordinal)
                            ? ProductIdentityLifecycleEntitlementGrantProfile.DeclaredStockBehaviourKeys(productIdentityPermissions.Keys)
                            : [])
                        .Select(key =>
                            workflowDependencies.TryGetValue(key, out var dependency)
                                ? dependency
                                : productIdentityPermissions[key])
                        .ToList()
                    : Array.Empty<Permission>()));
        }

        foreach (var (role, desiredPermissions) in plans)
        {
            var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
            var desiredIds = desiredPermissions.Select(permission => permission.Id).ToHashSet();
            var existingSourceOwnedCount = existing.Count(grant =>
                grant.GrantSource == GrantSource.Module
                && string.Equals(grant.SourceModuleCode, code, StringComparison.OrdinalIgnoreCase));
            var inserted = 0;
            var removed = 0;

            var staleModuleGrants = existing
                .Where(grant => grant.GrantSource == GrantSource.Module
                                && string.Equals(
                                    grant.SourceModuleCode,
                                    code,
                                    StringComparison.OrdinalIgnoreCase)
                                 && !desiredIds.Contains(grant.PermissionId)
                                 && !protectedNonHumanPermissionIds.Contains(grant.PermissionId))
                .ToList();

            foreach (var stale in staleModuleGrants)
            {
                await _rolePermissions.RemoveByIdAsync(stale.Id, tenantId, ct);
                removed++;
            }

            foreach (var permission in desiredPermissions)
            {
                if (existing.Any(grant => grant.PermissionId == permission.Id))
                {
                    continue;
                }

                await _rolePermissions.AssignAsync(
                    RolePermission.ModuleGrant(role.Id, permission.Id, tenantId, actor, code),
                    ct);
                inserted++;
            }

            var isLifecycleRole = includeProductIdentityLifecycle
                && ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles.Any(template =>
                    string.Equals(template.RoleName, role.Name, StringComparison.Ordinal));
            if (!isLifecycleRole)
            {
                continue;
            }

            var effective = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
            var effectiveIds = effective.Select(grant => grant.PermissionId).ToHashSet();
            var sourceOwnedIds = effective
                .Where(grant => grant.GrantSource == GrantSource.Module
                                && string.Equals(
                                    grant.SourceModuleCode,
                                    code,
                                    StringComparison.OrdinalIgnoreCase)
                                // Historical non-human grants are deliberately preserved for separate review.
                                // They are outside both the desired human-role set and this convergence equation.
                                && !protectedNonHumanPermissionIds.Contains(grant.PermissionId))
                .Select(grant => grant.PermissionId)
                .ToHashSet();

            _logger.LogInformation(
                "Product identity lifecycle role reconciled. RoleName={RoleName} Desired={Desired} Existing={Existing} Inserted={Inserted} Removed={Removed}",
                role.Name, desiredIds.Count, existingSourceOwnedCount, inserted, removed);

            if (!desiredIds.IsSubsetOf(effectiveIds) || !sourceOwnedIds.IsSubsetOf(desiredIds))
            {
                throw new InvalidOperationException($"Product identity grant reconciliation did not converge for role '{role.Name}'.");
            }
        }
    }

    private async Task<IReadOnlyList<Role>> ResolveDedicatedRolesAsync(
        Guid tenantId,
        bool includeProductAbbreviation,
        bool includeProductLegalEntityScope,
        bool includeProductIdentityLifecycle,
        bool createMissing,
        CancellationToken ct)
    {
        var templates = ProductAbbreviationEntitlementGrantProfile.DedicatedRoles.Select(template =>
                new DedicatedRoleTemplate(
                    template.RoleName,
                    template.DisplayName,
                    template.Description,
                    includeProductAbbreviation))
            .Concat(ProductLegalEntityScopeEntitlementGrantProfile.DedicatedRoles.Select(template =>
                new DedicatedRoleTemplate(
                    template.RoleName,
                    template.DisplayName,
                    template.Description,
                    includeProductLegalEntityScope)))
            .Concat(ProductIdentityLifecycleEntitlementGrantProfile.DedicatedRoles.Select(template =>
                new DedicatedRoleTemplate(
                    template.RoleName,
                    template.DisplayName,
                    template.Description,
                    includeProductIdentityLifecycle)))
            .ToList();

        var existing = new Dictionary<string, Role?>(StringComparer.Ordinal);
        foreach (var template in templates)
        {
            var role = await _roles.GetByNameAndTenantAsync(template.RoleName, tenantId, ct);
            if (role is not null && !role.IsSystem)
            {
                throw new InvalidOperationException(
                    $"Entitlement profile system role name collision: '{template.RoleName}'.");
            }

            existing[template.RoleName] = role;
        }

        if (!createMissing)
        {
            return existing.Values.Where(role => role is not null).Cast<Role>().ToList();
        }

        var resolved = new List<Role>();
        foreach (var template in templates)
        {
            var role = existing[template.RoleName];
            if (role is null && !template.IsEnabled)
            {
                continue;
            }

            role ??= await _roles.UpsertSystemRoleAsync(
                           template.RoleName,
                           template.DisplayName,
                           template.Description,
                           tenantId,
                           ct);
            if (!role.IsSystem)
            {
                throw new InvalidOperationException(
                    $"Entitlement profile system role name collision: '{template.RoleName}'.");
            }

            resolved.Add(role);
        }

        return resolved;
    }

    private static void ValidateProductAbbreviationPermissionDefinitions(IEnumerable<Permission> permissions)
    {
        var supplied = permissions.ToList();
        ProductAbbreviationEntitlementGrantProfile.ValidateExactPermissionSet(
            supplied.Select(permission => permission.Key));
        ValidateExactProductAbbreviationDescriptorKeys(supplied.Select(permission => permission.Key));
        foreach (var permission in supplied)
        {
            var expectedAction = permission.Key[(permission.Key.LastIndexOf('.') + 1)..];
            if (permission.IsDeleted
                || permission.Scope != PermissionScope.Tenant
                || !string.Equals(
                    permission.Module,
                    ProductAbbreviationEntitlementGrantProfile.ModuleCode,
                    StringComparison.Ordinal)
                || !string.Equals(permission.Resource, "product-abbreviations", StringComparison.Ordinal)
                || !string.Equals(permission.Action, expectedAction, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Product Abbreviation permission catalog definitions do not match the exact approved contract.");
            }
        }
    }

    private static void ValidateExactProductAbbreviationDescriptorKeys(IEnumerable<string> permissionKeys)
    {
        var supplied = permissionKeys
            .Where(ProductAbbreviationEntitlementGrantProfile.IsProductAbbreviationKey)
            .ToHashSet(StringComparer.Ordinal);
        var expected = new HashSet<string>(StringComparer.Ordinal)
        {
            ProductAbbreviationEntitlementGrantProfile.Read,
            ProductAbbreviationEntitlementGrantProfile.Request,
            ProductAbbreviationEntitlementGrantProfile.Cancel,
            ProductAbbreviationEntitlementGrantProfile.Approve,
            ProductAbbreviationEntitlementGrantProfile.Reject,
            ProductAbbreviationEntitlementGrantProfile.Correct,
            ProductAbbreviationEntitlementGrantProfile.Retire,
            ProductAbbreviationEntitlementGrantProfile.Audit
        };
        if (!supplied.SetEquals(expected))
        {
            throw new InvalidOperationException(
                "Product Abbreviation entitlement reconciliation requires exact canonical permission keys.");
        }
    }

    private sealed record DedicatedRoleTemplate(
        string RoleName,
        string DisplayName,
        string Description,
        bool IsEnabled);

    private static bool IsCompositeSpecialModule(string? moduleCode)
        => string.Equals(
               ModulePermissionResolver.NormalizeModuleCode(moduleCode),
               ProductLegalEntityScopeEntitlementGrantProfile.ModuleCode,
               StringComparison.OrdinalIgnoreCase)
           || PutawayPickingPackingEntitlementGrantProfile.AppliesTo(moduleCode);

    // ────────────────────────────────────────────────────────────────────────────────────────────────────────────────
    // MOD-0018-FU31 — the PUTAWAY-PICKING-PACKING depot path (pack Runtime Constraints; design record 01 K-A…K-D).
    // Every change of this path is recorded in the local authAuditLogs with a deterministic id (certain) and forwarded to
    // Platform (best effort): a removal is recorded BEFORE it happens, an insert or a role creation right AFTER it and, if
    // that record was lost, by the completion pass at the end of every run. A row's ids carry its lifetime (Id, AssignedAt).
    // ────────────────────────────────────────────────────────────────────────────────────────────────────────────────

    private Task WarehouseHookAsync(WarehouseSyncPoint point, Guid subject)
        => WarehouseTestHook?.Invoke(point, subject) ?? Task.CompletedTask;

    /// <summary>Step 2 — the safe narrowing step: the Viewer's Module (putaway-picking-packing) personal-data read goes,
    /// recorded first. Only narrows: no insert, Manual and System rows untouched.</summary>
    private async Task NarrowViewerPersonalDataReadAsync(
        Guid tenantId, string code, IReadOnlyList<Permission> catalog, CancellationToken ct)
    {
        var personalDataIds = catalog
            .Where(permission => string.Equals(permission.Key, PutawayPickingPackingEntitlementGrantProfile.PersonalDataReadKey, StringComparison.Ordinal))
            .Select(permission => permission.Id)
            .ToHashSet();
        if (personalDataIds.Count == 0)
        {
            return;
        }

        var viewer = await _roles.GetByNameAndTenantAsync(DefaultRolePermissionTemplate.ViewerRole, tenantId, ct);
        if (viewer is null)
        {
            return;
        }

        var grants = await _rolePermissions.GetByRoleAsync(viewer.Id, tenantId, ct);
        foreach (var grant in grants.Where(grant => IsSourceGrant(grant, code) && personalDataIds.Contains(grant.PermissionId)))
        {
            await RevokeWithAuditAsync(tenantId, viewer, grant, PutawayPickingPackingEntitlementGrantProfile.PersonalDataReadKey, code, ct);
        }
    }

    /// <summary>Steps 3–7 after the narrowing: K-3 and catalog definitions, Admin / Viewer plan (independent of any name
    /// conflict), then the dedicated roles (a same-named NON-system role is skipped and recorded, never adopted).</summary>
    private async Task ReconcileWarehouseProfileAsync(
        Guid tenantId,
        string code,
        IReadOnlyList<Permission> modulePermissions,
        IReadOnlyList<Permission> globalCatalog,
        string actor,
        CancellationToken ct)
    {
        var declared = modulePermissions.Select(permission => permission.Key).ToList();
        PutawayPickingPackingEntitlementGrantProfile.ValidateDeclaredPermissionSet(declared);
        PutawayPickingPackingEntitlementGrantProfile.ValidatePermissionDefinitions(modulePermissions);

        var byKey = modulePermissions
            .GroupBy(permission => permission.Key, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);
        var keyOf = KeyIndex(globalCatalog);

        // Step 5 — Admin / Viewer, before and independent of the dedicated-role resolution.
        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is null)
            {
                continue;
            }

            var keys = roleName == DefaultRolePermissionTemplate.AdminRole
                ? PutawayPickingPackingEntitlementGrantProfile.AdminKeys(declared)
                : PutawayPickingPackingEntitlementGrantProfile.ViewerKeys(declared);
            await ApplyWarehousePlanAsync(tenantId, code, role, keys.Select(key => byKey[key]).ToList(), keyOf, actor, ct);
        }

        // Steps 6–7 — the dedicated roles: template ∩ declaration.
        foreach (var (role, template) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: true, ct))
        {
            var keys = PutawayPickingPackingEntitlementGrantProfile.RoleKeys(template, declared);
            await ApplyWarehousePlanAsync(tenantId, code, role, keys.Select(key => byKey[key]).ToList(), keyOf, actor, ct);
        }

        await CompleteWarehouseAuditAsync(tenantId, code, ct);
    }

    /// <summary>The entitlement went: Admin and Viewer first, then the dedicated SYSTEM roles, collected without creating
    /// anything and without throwing on a same-named custom role (which is left alone and not recorded).</summary>
    private async Task RevokeWarehouseModuleAsync(Guid tenantId, string code, CancellationToken ct)
    {
        var keyOf = KeyIndex((await _permissions.GetAllAsync(ct)).ToList());
        var roles = new List<Role>();
        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is not null)
            {
                roles.Add(role);
            }
        }

        foreach (var role in roles)
        {
            await RevokeSourceGrantsAsync(tenantId, code, role, keyOf, ct);
        }

        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: false, ct))
        {
            await RevokeSourceGrantsAsync(tenantId, code, role, keyOf, ct);
        }

        await CompleteWarehouseAuditAsync(tenantId, code, ct);
    }

    private async Task RevokeSourceGrantsAsync(
        Guid tenantId, string code, Role role, IReadOnlyDictionary<Guid, string> keyOf, CancellationToken ct)
    {
        var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
        foreach (var grant in existing.Where(grant => IsSourceGrant(grant, code)))
        {
            await RevokeWithAuditAsync(tenantId, role, grant, keyOf.GetValueOrDefault(grant.PermissionId), code, ct);
        }
    }

    /// <summary>The dedicated depot roles of the tenant, by the depot templates ONLY (product templates are not looked at).
    /// <c>Role.IsSystem</c> decides: a same-named NON-system role is skipped — nothing is written to it — and, on the grant
    /// path, recorded once as <c>role_provisioning_skipped</c>. Never throws on a name conflict.</summary>
    private async Task<IReadOnlyList<(Role Role, PutawayPickingPackingRoleGrantTemplate Template)>> ResolveWarehouseRolesAsync(
        Guid tenantId, string code, bool createMissing, CancellationToken ct)
    {
        var resolved = new List<(Role, PutawayPickingPackingRoleGrantTemplate)>();
        foreach (var template in PutawayPickingPackingEntitlementGrantProfile.DedicatedRoles)
        {
            var role = await _roles.GetByNameAndTenantAsync(template.RoleName, tenantId, ct);
            if (role is null)
            {
                if (!createMissing)
                {
                    continue;
                }

                var provisioning = await _roles.CreateSystemRoleIfMissingAsync(
                    template.RoleName, template.DisplayName, template.Description, tenantId, ct);
                role = provisioning.Role;
                if (role.IsSystem && provisioning.Created)
                {
                    await RecordRoleCreatedAsync(tenantId, code, role, recordedLate: false, ct);
                }
            }

            if (!role.IsSystem)
            {
                if (createMissing)
                {
                    await RecordSkippedAsync(tenantId, code, role, ct);
                }

                continue;
            }

            resolved.Add((role, template));
        }

        return resolved;
    }

    /// <summary>One role's plan: this source's surplus rows go (recorded first), the missing desired rows are inserted
    /// (recorded right after). A row the role already holds from any source is left as it is.</summary>
    private async Task ApplyWarehousePlanAsync(
        Guid tenantId,
        string code,
        Role role,
        IReadOnlyList<Permission> desired,
        IReadOnlyDictionary<Guid, string> keyOf,
        string actor,
        CancellationToken ct)
    {
        var existing = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
        await WarehouseHookAsync(WarehouseSyncPoint.PlanRead, role.Id);
        var desiredIds = desired.Select(permission => permission.Id).ToHashSet();

        foreach (var stale in existing.Where(grant => IsSourceGrant(grant, code) && !desiredIds.Contains(grant.PermissionId)).ToList())
        {
            await RevokeWithAuditAsync(tenantId, role, stale, keyOf.GetValueOrDefault(stale.PermissionId), code, ct);
        }

        var inserted = new HashSet<Guid>();
        foreach (var permission in desired)
        {
            if (existing.Any(grant => grant.PermissionId == permission.Id))
            {
                continue;
            }

            try
            {
                await _rolePermissions.AssignAsync(
                    RolePermission.ModuleGrant(role.Id, permission.Id, tenantId, actor, code),
                    ct);
                inserted.Add(permission.Id);
            }
            catch (DuplicateRolePermissionException)
            {
                // A concurrent run inserted it first (unique (role, permission, tenant) index): already there.
            }
        }

        if (inserted.Count == 0)
        {
            return;
        }

        await WarehouseHookAsync(WarehouseSyncPoint.GrantInserted, role.Id);

        // The record is derived from the row as stored (a revived soft-deleted row keeps its old id).
        var stored = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
        foreach (var grant in stored.Where(grant => IsSourceGrant(grant, code) && inserted.Contains(grant.PermissionId)))
        {
            await RecordGrantedAsync(tenantId, code, role, grant, keyOf.GetValueOrDefault(grant.PermissionId), recordedLate: false, ct);
        }
    }

    /// <summary>
    /// Design record 01, K-B — every removal of a depot row: (1) the missing "granted" record (late), (2) the "revoked"
    /// record of the lowest generation k that is absent or not withdrawn, (3) the hard delete, (4) a quick check that the
    /// record was not withdrawn meanwhile, (5) when nothing was deleted, F-3: a "not applied" row only for a record THIS call
    /// wrote and only when the permission left the catalog. A local write failure in (1) or (2) stops before the delete.
    /// </summary>
    private async Task RevokeWithAuditAsync(
        Guid tenantId, Role role, RolePermission grant, string? permissionKey, string code, CancellationToken ct)
    {
        await RecordGrantedAsync(tenantId, code, role, grant, permissionKey, recordedLate: true, ct);

        var generation = await SelectRevocationGenerationAsync(tenantId, grant, ct);
        var revokedId = PutawayPickingPackingAuditIds.Revoked(grant.Id, grant.AssignedAt, generation);
        var ownRow = await _roleAudit.RecordOnceAsync(
            revokedId,
            RoleAuditEvents.PermissionRevoked,
            tenantId,
            role.Id,
            GrantMetadata(role, grant, permissionKey, code, recordedLate: false, generation),
            ct);
        await WarehouseHookAsync(WarehouseSyncPoint.RevocationRecorded, grant.Id);

        if (await _rolePermissions.TryRemoveByIdAsync(grant.Id, tenantId, grant.AssignedAt, ct))
        {
            await WarehouseHookAsync(WarehouseSyncPoint.GrantRemoved, grant.Id);
            if (await _authAudit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), tenantId, ct))
            {
                await _roleAudit.RecordOnceAsync(
                    PutawayPickingPackingAuditIds.Revoked(grant.Id, grant.AssignedAt, generation + 1),
                    RoleAuditEvents.PermissionRevoked,
                    tenantId,
                    role.Id,
                    GrantMetadata(role, grant, permissionKey, code, recordedLate: true, generation + 1),
                    ct);
            }

            return;
        }

        // Nothing deleted: the row was already gone. Another depot run that deleted it holds a true record — no withdrawal.
        // Only the catalog removal (it deletes every grant row of the permission and records permission_catalog_removed,
        // not role_permission_revoked) leaves THIS call's record without its change.
        if (ownRow && await IsPermissionRemovedFromCatalogAsync(grant.PermissionId, ct))
        {
            await WriteNotAppliedAsync(tenantId, role, grant, permissionKey, revokedId, generation, recordedLate: false, ct);
        }
    }

    private async Task<int> SelectRevocationGenerationAsync(Guid tenantId, RolePermission grant, CancellationToken ct)
    {
        for (var generation = 0; generation < MaxRevocationGenerations; generation++)
        {
            var revokedId = PutawayPickingPackingAuditIds.Revoked(grant.Id, grant.AssignedAt, generation);
            if (!await _authAudit.ExistsAsync(revokedId, tenantId, ct)
                || !await _authAudit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), tenantId, ct))
            {
                return generation;
            }
        }

        throw new InvalidOperationException("Depot revocation generations exhausted for one grant lifetime.");
    }

    private async Task<int> LatestRevocationGenerationAsync(Guid tenantId, RolePermission grant, CancellationToken ct)
    {
        var generation = 0;
        while (generation < MaxRevocationGenerations
               && await _authAudit.ExistsAsync(PutawayPickingPackingAuditIds.Revoked(grant.Id, grant.AssignedAt, generation), tenantId, ct))
        {
            generation++;
        }

        return generation - 1;
    }

    private const int MaxRevocationGenerations = 1024;

    /// <summary>
    /// End of every depot run, in this fixed order: the completion pass + K-C over the live depot rows of the target roles
    /// (a missing "granted" / "role_created" record is written late; a live row's latest not-withdrawn "revoked" record of
    /// THIS lifetime is withdrawn), then K-D (a withdrawn "revoked" record whose row's lifetime ended is repaired by the
    /// next generation, unless the permission left the catalog).
    /// </summary>
    private async Task CompleteWarehouseAuditAsync(Guid tenantId, string code, CancellationToken ct)
    {
        var catalog = (await _permissions.GetAllAsync(ct)).ToList();
        var keyOf = KeyIndex(catalog);
        var roles = new List<Role>();
        foreach (var roleName in TargetRoleNames)
        {
            var role = await _roles.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is not null)
            {
                roles.Add(role);
            }
        }

        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: false, ct))
        {
            await RecordRoleCreatedAsync(tenantId, code, role, recordedLate: true, ct);
            roles.Add(role);
        }

        foreach (var role in roles)
        {
            var grants = await _rolePermissions.GetByRoleAsync(role.Id, tenantId, ct);
            foreach (var grant in grants.Where(grant => IsSourceGrant(grant, code)))
            {
                var permissionKey = keyOf.GetValueOrDefault(grant.PermissionId);
                await RecordGrantedAsync(tenantId, code, role, grant, permissionKey, recordedLate: true, ct);

                var latest = await LatestRevocationGenerationAsync(tenantId, grant, ct);
                if (latest < 0)
                {
                    continue;
                }

                var revokedId = PutawayPickingPackingAuditIds.Revoked(grant.Id, grant.AssignedAt, latest);
                if (!await _authAudit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), tenantId, ct))
                {
                    await WriteNotAppliedAsync(tenantId, role, grant, permissionKey, revokedId, latest, recordedLate: true, ct);
                }
            }
        }

        await RepairWithdrawnRevocationsAsync(tenantId, ct);
    }

    /// <summary>Design record 01, K-D — repair from the audit log, not from the rows (a hard-deleted row is in no plan).</summary>
    private async Task RepairWithdrawnRevocationsAsync(Guid tenantId, CancellationToken ct)
    {
        var withdrawals = await _authAudit.ListByEventAsync(PutawayPickingPackingAuditIds.NotAppliedEventName, tenantId, ct);
        foreach (var withdrawal in withdrawals)
        {
            if (!TryReadWithdrawal(withdrawal.Metadata, out var body))
            {
                continue; // not a depot row (Q358 / G7 write the same event name with their own source)
            }

            if (body.Withdraws != PutawayPickingPackingAuditIds.Revoked(body.GrantId, body.AssignedAt, body.Generation))
            {
                continue;
            }

            var nextId = PutawayPickingPackingAuditIds.Revoked(body.GrantId, body.AssignedAt, body.Generation + 1);
            if (await _authAudit.ExistsAsync(nextId, tenantId, ct))
            {
                continue;
            }

            var live = (await _rolePermissions.GetByRoleAsync(body.RoleId, tenantId, ct))
                .FirstOrDefault(grant => grant.Id == body.GrantId);
            var lifetimeEnded = live is null
                || PutawayPickingPackingAuditIds.Lifetime(live.AssignedAt) != PutawayPickingPackingAuditIds.Lifetime(body.AssignedAt);
            if (!lifetimeEnded || await IsPermissionRemovedFromCatalogAsync(body.PermissionId, ct))
            {
                continue;
            }

            await _roleAudit.RecordOnceAsync(
                nextId,
                RoleAuditEvents.PermissionRevoked,
                tenantId,
                body.RoleId,
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["roleName"] = body.RoleName,
                    ["permissionId"] = body.PermissionId,
                    ["permissionKey"] = body.PermissionKey,
                    ["grantId"] = body.GrantId,
                    ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(body.AssignedAt),
                    ["grantSource"] = GrantSource.Module.ToString(),
                    ["sourceModuleCode"] = body.SourceModuleCode,
                    ["generation"] = body.Generation + 1,
                    ["trigger"] = SyncTrigger,
                    ["source"] = PutawayPickingPackingAuditIds.Source,
                    ["recordedLate"] = true,
                    ["occurredAt"] = null,
                    ["recordedAt"] = DateTimeOffset.UtcNow.ToString("O"),
                    ["actor"] = SystemActor
                },
                ct);
        }
    }

    private async Task<bool> IsPermissionRemovedFromCatalogAsync(Guid permissionId, CancellationToken ct)
    {
        var permission = await _permissions.GetByIdAsync(permissionId, ct);
        return permission is null || permission.IsDeleted;
    }

    private Task<bool> RecordGrantedAsync(
        Guid tenantId, string code, Role role, RolePermission grant, string? permissionKey, bool recordedLate, CancellationToken ct)
        => _roleAudit.RecordOnceAsync(
            PutawayPickingPackingAuditIds.Granted(grant.Id, grant.AssignedAt),
            RoleAuditEvents.PermissionGranted,
            tenantId,
            role.Id,
            GrantMetadata(role, grant, permissionKey, code, recordedLate, generation: null),
            ct);

    private Task<bool> RecordRoleCreatedAsync(Guid tenantId, string code, Role role, bool recordedLate, CancellationToken ct)
        => _roleAudit.RecordOnceAsync(
            PutawayPickingPackingAuditIds.RoleCreated(role.Id),
            RoleAuditEvents.Created,
            tenantId,
            role.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["roleName"] = role.Name,
                ["displayName"] = role.DisplayName,
                ["isSystem"] = true,
                ["sourceModuleCode"] = code,
                ["trigger"] = SyncTrigger,
                ["source"] = PutawayPickingPackingAuditIds.Source,
                ["recordedLate"] = recordedLate,
                ["occurredAt"] = recordedLate ? null : DateTimeOffset.UtcNow.ToString("O"),
                ["recordedAt"] = DateTimeOffset.UtcNow.ToString("O"),
                ["actor"] = SystemActor
            },
            ct);

    private Task<bool> RecordSkippedAsync(Guid tenantId, string code, Role customRole, CancellationToken ct)
        => _roleAudit.RecordOnceAsync(
            PutawayPickingPackingAuditIds.Skipped(tenantId, customRole.Name, customRole.Id),
            RoleAuditEvents.ProvisioningSkipped,
            tenantId,
            customRole.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["roleName"] = customRole.Name,
                ["reason"] = PutawayPickingPackingAuditIds.SkipReason,
                ["sourceModuleCode"] = code,
                ["trigger"] = SyncTrigger
            },
            ct);

    private Task<bool> WriteNotAppliedAsync(
        Guid tenantId,
        Role role,
        RolePermission grant,
        string? permissionKey,
        Guid revokedId,
        int generation,
        bool recordedLate,
        CancellationToken ct)
        // Local only (F-3): straight to authAuditLogs through WriteOnceAsync — not through the role recorder, not in
        // RoleAuditEvents.Operations, so it is never forwarded to Platform.
        => _authAudit.WriteOnceAsync(
            PutawayPickingPackingAuditIds.NotApplied(revokedId),
            PutawayPickingPackingAuditIds.NotAppliedEventName,
            null,
            tenantId,
            JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["roleId"] = role.Id,
                ["roleName"] = role.Name,
                ["permissionId"] = grant.PermissionId,
                ["permissionKey"] = permissionKey,
                ["grantId"] = grant.Id,
                ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(grant.AssignedAt),
                ["sourceModuleCode"] = grant.SourceModuleCode,
                ["generation"] = generation,
                ["withdraws"] = revokedId,
                ["source"] = PutawayPickingPackingAuditIds.Source,
                ["recordedLate"] = recordedLate,
                ["actor"] = SystemActor,
                ["actorId"] = null
            }),
            ct);

    private static Dictionary<string, object?> GrantMetadata(
        Role role, RolePermission grant, string? permissionKey, string code, bool recordedLate, int? generation)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["roleName"] = role.Name,
            ["permissionId"] = grant.PermissionId,
            ["permissionKey"] = permissionKey,
            ["grantId"] = grant.Id,
            ["assignedAt"] = PutawayPickingPackingAuditIds.LifetimeText(grant.AssignedAt),
            ["grantSource"] = GrantSource.Module.ToString(),
            ["sourceModuleCode"] = code,
            ["trigger"] = SyncTrigger,
            ["source"] = PutawayPickingPackingAuditIds.Source,
            // F-4: a late record carries its own record time; the change time is unknown, so occurredAt is null.
            ["recordedLate"] = recordedLate,
            ["occurredAt"] = recordedLate ? null : DateTimeOffset.UtcNow.ToString("O"),
            ["recordedAt"] = DateTimeOffset.UtcNow.ToString("O"),
            ["actor"] = SystemActor
        };
        if (generation is { } value)
        {
            metadata["generation"] = value;
        }

        return metadata;
    }

    private static bool IsSourceGrant(RolePermission grant, string code)
        => grant.GrantSource == GrantSource.Module
           && string.Equals(grant.SourceModuleCode, code, StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyDictionary<Guid, string> KeyIndex(IEnumerable<Permission> catalog)
        => catalog.GroupBy(permission => permission.Id).ToDictionary(group => group.Key, group => group.First().Key);

    private sealed record WithdrawalBody(
        Guid RoleId,
        string? RoleName,
        Guid PermissionId,
        string? PermissionKey,
        Guid GrantId,
        DateTime AssignedAt,
        string? SourceModuleCode,
        int Generation,
        Guid Withdraws);

    private static bool TryReadWithdrawal(string metadata, out WithdrawalBody body)
    {
        body = null!;
        try
        {
            using var document = JsonDocument.Parse(metadata);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("source", out var source)
                || source.ValueKind != JsonValueKind.String
                || source.GetString() != PutawayPickingPackingAuditIds.Source)
            {
                return false;
            }

            body = new WithdrawalBody(
                root.GetProperty("roleId").GetGuid(),
                root.TryGetProperty("roleName", out var roleName) ? roleName.GetString() : null,
                root.GetProperty("permissionId").GetGuid(),
                root.TryGetProperty("permissionKey", out var key) && key.ValueKind == JsonValueKind.String ? key.GetString() : null,
                root.GetProperty("grantId").GetGuid(),
                DateTime.Parse(root.GetProperty("assignedAt").GetString()!, null, System.Globalization.DateTimeStyles.RoundtripKind),
                root.TryGetProperty("sourceModuleCode", out var module) && module.ValueKind == JsonValueKind.String ? module.GetString() : null,
                root.GetProperty("generation").GetInt32(),
                root.GetProperty("withdraws").GetGuid());
            return true;
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidOperationException or KeyNotFoundException)
        {
            return false;
        }
    }
}

/// <summary>MOD-0018-FU31 — the fixed points of the depot path at which <see cref="EntitlementPermissionSyncService.WarehouseTestHook"/> is called.</summary>
public enum WarehouseSyncPoint
{
    /// <summary>The catalog was read; nothing narrowed, resolved or validated yet (subject: tenant).</summary>
    CatalogRead,

    /// <summary>A role's current grants were read for its plan (subject: role).</summary>
    PlanRead,

    /// <summary>Rows were inserted into a role; their "granted" records are not written yet (subject: role).</summary>
    GrantInserted,

    /// <summary>A removal's "revoked" record is written; the row is not deleted yet (subject: grant).</summary>
    RevocationRecorded,

    /// <summary>The row is deleted; the quick check has not run yet (subject: grant).</summary>
    GrantRemoved
}
