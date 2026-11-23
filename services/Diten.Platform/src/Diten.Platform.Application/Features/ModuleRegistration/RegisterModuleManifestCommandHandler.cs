using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.ModuleCatalog;
using Diten.Platform.Application.Features.ModulePages;
using Diten.Platform.Domain.Catalog;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Diten.Platform.Application.Features.GlobalApplicability;
using MongoDB.Driver;

namespace Diten.Platform.Application.Features.ModuleRegistration;

/// <summary>
/// Idempotent, BEST-EFFORT reconcile of a pushed module manifest. Ownership model:
///   • Catalog item: HARD = ModuleCode (case-insensitive match), ModuleName, ModuleVersion. SOFT (seed-once,
///     operator-owned, NEVER overwritten on re-push) = Domain, Service, DisplayName, SortOrder, IsTenantAssignable, Status.
///   • Pages + Actions: HARD (code-owned) — upserted by natural key. AUTHORITATIVE (MC-6): module pages/actions the
///     manifest no longer declares are SOFT-DELETED (module-scoped, idempotent) so the catalog mirrors code with zero
///     drift. Permissions in AuthService are NOT deleted (additive; permission removal is separate and riskier).
///   • Resilience: a manifest page whose route is already held by a DIFFERENT page in the module is SKIPPED (logged +
///     reported), never deleting the holder. Any page/action that still hits a unique-key violation (E11000) is skipped
///     too. A partial failure returns 200 + a summary listing the skips — the whole register never 500s.
///   • Every reconciled page RequiredPermission + action PermissionKey is best-effort synced to AuthService.
///   • FU-RSV-01: every manifest ApiPermissions key (no UI) is synced the same way with its declared scope.
/// </summary>
public sealed class RegisterModuleManifestCommandHandler
    : IRequestHandler<RegisterModuleManifestCommand, Response<ModuleManifestReconcileResult>>
{
    private const string ProtectedModuleCode = "PRODUCT-ITEM-SKU-MASTER";
    private const string ProtectedModuleName = "ProductItemSkuMaster";
    private const string ProtectedDomain = "MASTERDATAMANAGEMENT";
    private const string ProtectedService = "DITENMDMSERVICE";
    private const string ProtectedOwner = "DITENMDMSERVICE";

    private readonly ITransactionalModuleCatalogRepository _catalogRepository;
    private readonly IModulePageDescriptorRepository _pageRepository;
    private readonly IModulePageActionDescriptorRepository _actionRepository;
    private readonly ICatalogPermissionSyncService _permissionSyncService;
    private readonly Features.ModuleCatalog.Services.IModuleTaxonomyResolver _taxonomyResolver;
    private readonly IModuleDomainRepository _domainRepository;
    private readonly ILogger<RegisterModuleManifestCommandHandler> _logger;
    private readonly IGlobalApplicabilityTransactionCoordinator _transaction;
    private readonly IGlobalApplicabilityStateRepository _applicabilityState;

    public RegisterModuleManifestCommandHandler(
        ITransactionalModuleCatalogRepository catalogRepository,
        IModulePageDescriptorRepository pageRepository,
        IModulePageActionDescriptorRepository actionRepository,
        ICatalogPermissionSyncService permissionSyncService,
        Features.ModuleCatalog.Services.IModuleTaxonomyResolver taxonomyResolver,
        IModuleDomainRepository domainRepository,
        ILogger<RegisterModuleManifestCommandHandler> logger,
        IGlobalApplicabilityTransactionCoordinator transaction,
        IGlobalApplicabilityStateRepository applicabilityState)
    {
        _catalogRepository = catalogRepository;
        _pageRepository = pageRepository;
        _actionRepository = actionRepository;
        _permissionSyncService = permissionSyncService;
        _taxonomyResolver = taxonomyResolver;
        _domainRepository = domainRepository;
        _logger = logger;
        _transaction = transaction;
        _applicabilityState = applicabilityState;
    }

    public async Task<Response<ModuleManifestReconcileResult>> Handle(RegisterModuleManifestCommand request, CancellationToken ct)
    {
        // INTX FIX3 — one rule for a code listed twice, for the plan AND the writes (see CollapseRepeats).
        var manifest = CollapseRepeats(request.Manifest);
        var moduleCode = ModuleCatalogCodeNormalizer.Normalize(manifest.ModuleCode);
        if (string.IsNullOrWhiteSpace(moduleCode))
        {
            return Response<ModuleManifestReconcileResult>.Fail("ModuleCode is required.", 400);
        }

        if (string.Equals(moduleCode, ProtectedModuleCode, StringComparison.Ordinal))
        {
            var ownerGuardFailure = await ValidateProtectedOwnerIdentityAsync(request, moduleCode, ct);
            if (ownerGuardFailure is not null)
            {
                return Response<ModuleManifestReconcileResult>.Fail(ownerGuardFailure, 409);
            }
        }
        else if (!string.IsNullOrWhiteSpace(request.TrustedProducerOwnerCode))
        {
            // MOD-0049-FU01 FIX-01 — a push authenticated by a service credential may create a module code nobody
            // holds, and re-push one its own service holds. A code another service already holds is refused before
            // anything is written: the manifest's Service is only what the body SAYS.
            var foreignOwnerFailure = await ValidateCatalogServiceOwnershipAsync(manifest, moduleCode, request.TrustedProducerOwnerCode, ct);
            if (foreignOwnerFailure is not null)
            {
                return Response<ModuleManifestReconcileResult>.Fail(foreignOwnerFailure, 409);
            }
        }

        // WP-PLATFORM-AUDIT-INTX-01 FIX1 — the permission surface this push will add and take away, read BEFORE anything
        // is written so it can travel in the catalogue's audit record (the page/action writes below are not in that
        // transaction: their repositories take no session — see the FIX1 report).
        var plan = await BuildReconcilePlanAsync(manifest, moduleCode, ct);
        var surface = plan.Surface;

        var catalogAction = await ReconcileCatalogItemAsync(
            manifest,
            moduleCode,
            string.Equals(moduleCode, ProtectedModuleCode, StringComparison.Ordinal) ? ProtectedOwner : null,
            request.PushedOverInternalEndpoint,
            request.TrustedProducerOwnerCode,
            surface,
            ct);

        var pagesUpserted = 0;
        var actionsUpserted = 0;
        var permissionsSynced = 0;
        var pagesPruned = 0;
        var actionsPruned = 0;
        var pagesSkipped = new List<string>();

        // INTX FIX2 — the reconcile carries out the PLAN (BuildReconcilePlanAsync): which pages are orphans, which manifest
        // page is skipped for a route another page holds, which is created and which is updated. One set of decisions
        // for the writes below and for the audit record above: two copies of the rule disagreed when a page moved.
        var existingPages = plan.KeptPages.ToList();

        // MC-6 — authoritative prune FIRST: soft-delete this module's live pages (and their actions) that the manifest
        // no longer declares, BEFORE upserting. This frees the routes/codes of moved/renamed descriptors so the new
        // page upserts cleanly in the same push (a non-manifest orphan never blocks a manifest page). Module-scoped
        // (GetByModuleAsync is filtered by moduleCode), soft-delete only, idempotent (live query excludes the pruned).
        foreach (var orphanPage in plan.OrphanPages)
        {
            foreach (var orphanAction in await _actionRepository.GetByPageAsync(orphanPage.Id, ct))
            {
                await _actionRepository.DeleteAsync(orphanAction.Id, ct);
                actionsPruned++;
            }

            await _pageRepository.DeleteAsync(orphanPage.Id, ct);
            pagesPruned++;
            _logger.LogInformation(
                "Pruned orphan module page (not in manifest). ModuleCode={ModuleCode} PageCode={PageCode}",
                moduleCode,
                orphanPage.PageCode);
        }

        foreach (var pagePlan in plan.Pages)
        {
            var manifestPage = pagePlan.Manifest;
            var pageCode = pagePlan.PageCode;
            var routePath = pagePlan.RoutePath;

            // Route collision: a DIFFERENT page in this module holds this route at this point of the push (unique index
            // on module+route) — decided by the plan.
            if (pagePlan.SkipReason is not null)
            {
                _logger.LogWarning("Skipping manifest page (route collision). ModuleCode={ModuleCode} Detail={Detail}", moduleCode, pagePlan.SkipReason);
                pagesSkipped.Add(pagePlan.SkipReason);
                continue;
            }

            ModulePageDescriptor page;
            bool created;
            try
            {
                (page, created) = await UpsertPageAsync(manifestPage, moduleCode, pageCode, routePath, existingPages, ct);
            }
            catch (MongoWriteException ex) when (IsDuplicateKey(ex))
            {
                var reason = $"{pageCode}: duplicate key (E11000)";
                _logger.LogWarning(ex, "Skipping manifest page (duplicate key). ModuleCode={ModuleCode} PageCode={PageCode}", moduleCode, pageCode);
                pagesSkipped.Add(reason);
                continue;
            }

            if (created)
            {
                existingPages.Add(page); // occupy this route for subsequent collision checks in the same push
            }
            pagesUpserted++;

            if (!string.IsNullOrWhiteSpace(page.RequiredPermission)
                && await TrySyncPermissionAsync(
                    page.RequiredPermission,
                    page.DisplayName,
                    ResolvePermissionOwnerModuleCode(
                        manifestPage.PermissionOwnerModuleCode,
                        pageOwnerModuleCode: null,
                        manifestModuleCode: moduleCode),
                    page.RoutePath,
                    ct))
            {
                permissionsSynced++;
            }

            var existingActions = await _actionRepository.GetByPageAsync(page.Id, ct);

            // MC-6 — prune actions on THIS page that the manifest no longer declares (e.g. an action moved to
            // another page). existingActions was read before the upserts, so newly-created actions are excluded.
            var manifestActionCodes = manifestPage.Actions
                .Select(a => ModulePageDescriptorNormalizer.NormalizePageCode(a.ActionCode))
                .ToHashSet(StringComparer.Ordinal);
            foreach (var orphanAction in existingActions.Where(a => !manifestActionCodes.Contains(a.ActionCode)))
            {
                await _actionRepository.DeleteAsync(orphanAction.Id, ct);
                actionsPruned++;
            }

            foreach (var manifestAction in manifestPage.Actions)
            {
                ModulePageActionDescriptor? action;
                try
                {
                    action = await UpsertActionAsync(manifestAction, moduleCode, page, existingActions, ct);
                }
                catch (MongoWriteException ex) when (IsDuplicateKey(ex))
                {
                    _logger.LogWarning(ex, "Skipping manifest action (duplicate key). ModuleCode={ModuleCode} PageCode={PageCode} ActionCode={ActionCode}",
                        moduleCode, pageCode, manifestAction.ActionCode);
                    continue;
                }

                actionsUpserted++;
                // The action's scope follows its owning PAGE's route (actions have no route of their own).
                if (!string.IsNullOrWhiteSpace(action.PermissionKey)
                    && await TrySyncPermissionAsync(
                        action.PermissionKey,
                        action.DisplayName,
                        ResolvePermissionOwnerModuleCode(
                            manifestAction.PermissionOwnerModuleCode,
                            manifestPage.PermissionOwnerModuleCode,
                            moduleCode),
                        page.RoutePath,
                        ct))
                {
                    permissionsSynced++;
                }
            }
        }

        // FU-RSV-01 — API-only permissions (a [HasPermission] key with no UI page/button): synced to AuthService with
        // the DECLARED scope, so a tenant admin can grant them. No catalog page/action is created and nothing is pruned
        // when one disappears (permissions are additive, see above). AuthService never lowers an existing key's scope,
        // so an unknown scope is skipped — never assumed PlatformAdmin, never defaulted.
        foreach (var apiPermission in manifest.ApiPermissions ?? Array.Empty<ModuleManifestPermission>())
        {
            var permissionKey = ModulePageDescriptorNormalizer.NormalizePermission(apiPermission.PermissionKey);
            var scope = apiPermission.Scope; // exact, case-sensitive: "Tenant" | "PlatformAdmin"
            if (string.IsNullOrWhiteSpace(permissionKey))
            {
                continue;
            }

            if (scope is not ("Tenant" or "PlatformAdmin"))
            {
                _logger.LogWarning(
                    "Skipping manifest API permission (unknown scope). ModuleCode={ModuleCode} PermissionKey={PermissionKey} Scope={Scope}",
                    moduleCode,
                    permissionKey,
                    scope);
                continue;
            }

            if (await TrySyncPermissionWithScopeAsync(permissionKey, apiPermission.DisplayName?.Trim() ?? permissionKey, moduleCode, scope, ct))
            {
                permissionsSynced++;
            }
        }

        if (pagesPruned > 0 || actionsPruned > 0)
        {
            _logger.LogInformation(
                "Manifest reconcile pruned orphans. ModuleCode={ModuleCode} PagesPruned={PagesPruned} ActionsPruned={ActionsPruned}",
                moduleCode,
                pagesPruned,
                actionsPruned);
        }

        return Response<ModuleManifestReconcileResult>.Success(
            new ModuleManifestReconcileResult(
                moduleCode, catalogAction, pagesUpserted, actionsUpserted, permissionsSynced, pagesSkipped, pagesPruned, actionsPruned));
    }

    /// <summary>
    /// The catalogue row of <paramref name="moduleCode"/> (live or soft-deleted), if there is one, must belong to the
    /// authenticated producer: by its recorded owner, or by its Service — the producer's own code, or the code the
    /// manifest's Service was seeded as (the lookup's canonical code, which need not spell the producer's).
    /// </summary>
    private async Task<string?> ValidateCatalogServiceOwnershipAsync(
        ModuleManifestDocument manifest,
        string moduleCode,
        string trustedProducerOwnerCode,
        CancellationToken ct)
    {
        var existing = await _catalogRepository.GetByCodeIncludingDeletedAsync(moduleCode, ct);
        if (existing is null)
        {
            return null;
        }

        var owner = ModuleTaxonomyCanonicalizer.NormalizeKey(trustedProducerOwnerCode);
        if (string.Equals(ModuleTaxonomyCanonicalizer.NormalizeKey(existing.ProducerOwnerCode), owner, StringComparison.Ordinal))
        {
            return null;
        }

        var existingService = ModuleTaxonomyCanonicalizer.NormalizeKey(existing.Service);
        var seededService = ModuleTaxonomyCanonicalizer.NormalizeKey(
            await _taxonomyResolver.ResolveServiceCodeAsync(manifest.Service, ct));
        return existingService.Length > 0
               && (string.Equals(existingService, owner, StringComparison.Ordinal)
                   || string.Equals(existingService, seededService, StringComparison.Ordinal))
            ? null
            : "Module code belongs to another service in the catalog.";
    }

    private async Task<string?> ValidateProtectedOwnerIdentityAsync(
        RegisterModuleManifestCommand request,
        string moduleCode,
        CancellationToken ct)
    {
        var manifest = request.Manifest;
        if (!string.Equals(
                ModuleTaxonomyCanonicalizer.NormalizeKey(request.TrustedProducerOwnerCode),
                ProtectedOwner,
                StringComparison.Ordinal))
        {
            return "Trusted producer owner does not match the protected module owner.";
        }

        if (!string.Equals(manifest.ModuleName?.Trim(), ProtectedModuleName, StringComparison.Ordinal)
            || !string.Equals(ModuleTaxonomyCanonicalizer.NormalizeKey(manifest.Domain), ProtectedDomain, StringComparison.Ordinal)
            || !string.Equals(ModuleTaxonomyCanonicalizer.NormalizeKey(manifest.Service), ProtectedService, StringComparison.Ordinal))
        {
            return "Manifest identity does not match the protected module identity.";
        }

        var existing = await _catalogRepository.GetByCodeIncludingDeletedAsync(moduleCode, ct);
        if (existing is null)
        {
            return null;
        }

        if (!string.Equals(ModuleCatalogCodeNormalizer.Normalize(existing.ModuleCode), ProtectedModuleCode, StringComparison.Ordinal)
            || !string.Equals(existing.ModuleName?.Trim(), ProtectedModuleName, StringComparison.Ordinal)
            || !string.Equals(existing.ProducerOwnerCode, ProtectedOwner, StringComparison.Ordinal)
            || existing.Origin != ModuleCatalogOrigin.SelfRegistered)
        {
            return "Catalog owner identity conflicts with the protected module identity.";
        }

        if (existing.IsDeleted)
        {
            await _catalogRepository.RestoreAsync(existing, ct);
        }

        return null;
    }

    /// <summary>The audit record's System actor name: Platform's own startup worker registering its modules.</summary>
    public const string ModuleSelfRegistrationActor = "module-self-registration";

    /// <summary>The audit record's System actor name: another service pushing its manifest over the internal endpoint.</summary>
    public const string ModuleManifestPushActor = "module-manifest-push";

    private async Task<string> ReconcileCatalogItemAsync(
        ModuleManifestDocument manifest,
        string moduleCode,
        string? producerOwnerCode,
        bool pushedOverInternalEndpoint,
        string? authenticatedProducer,
        ManifestSurfaceChange surface,
        CancellationToken ct)
    {
        // FIX-SELFREG-DOMAIN-REGISTER — ensure the manifest's Domain exists in the operator lookup (auto-register an
        // unknown domain), on BOTH first-register and re-push, so Domain Management surfaces self-registered domains
        // (e.g. Access Governance, Settings) that were added to the enum AFTER the one-time ModuleDomainSeed ran.
        var seededDomain = await ResolveOrRegisterDomainCodeAsync(manifest.Domain, ct);

        var seededService = await _taxonomyResolver.ResolveServiceCodeAsync(manifest.Service, ct);
        return await _transaction.ExecuteAsync(
            // No person registers a manifest, and the internal endpoint authenticates no caller IDENTITY (a shared key):
            // the actor is the System, named by which of the two unattended doors ran. The module code is what the
            // manifest DECLARES — recorded as such in the metadata, never as an actor id.
            new(nameof(RegisterModuleManifestCommand), AuditOperation.Update, "ModuleCatalogItem", DeterministicEntityId(moduleCode),
                SystemActor: pushedOverInternalEndpoint ? ModuleManifestPushActor : ModuleSelfRegistrationActor,
                AuditMetadata: AuditMetadataOf(moduleCode, authenticatedProducer, surface)),
            async (session, transactionCt) =>
            {
        var existing = await _catalogRepository.GetByCodeAsync(session, moduleCode, transactionCt);
        if (existing is null)
        {
            // First registration: HARD identity + SOFT metadata seeded once from the manifest. FIX-DOMAIN-SERVICE-
            // CANONICAL — the manifest carries enum-names (e.g. "PlatformSharedServices"); resolve them to the
            // canonical lookup Code at seed time so the catalog never stores an enum-name/DisplayName variant.
            var created = new ModuleCatalogItem
            {
                ModuleCode = moduleCode,
                ModuleName = manifest.ModuleName.Trim(),
                DisplayName = manifest.DisplayName.Trim(),
                Domain = seededDomain,
                Service = seededService,
                ProducerOwnerCode = producerOwnerCode,
                Status = ModuleCatalogStatus.Active,
                ModuleVersion = string.IsNullOrWhiteSpace(manifest.ModuleVersion) ? "1.0.0" : manifest.ModuleVersion.Trim(),
                IsTenantAssignable = manifest.IsTenantAssignable,
                SortOrder = manifest.SortOrder,
                // FIX-MODULE-ICON — SOFT: seed the module's default sidebar icon once. Re-push (below) never
                // overwrites it, so an operator's catalog edit is permanent.
                Icon = string.IsNullOrWhiteSpace(manifest.Icon) ? null : manifest.Icon.Trim(),
                // FEAT-BASELINE-MODULES — HARD (code-owned): baseline is a code decision, refreshed on every push.
                IsBaseline = manifest.IsBaseline,
                Origin = ModuleCatalogOrigin.SelfRegistered // MC-4 — code-owned
            };
            await _catalogRepository.CreateAsync(session, created, transactionCt);
            return new GlobalApplicabilityMutation<string>("created", true,
                (s, version, token) => _applicabilityState.UpsertModuleCatalogAsync(s, created, version, token));
        }

        // Re-push: refresh only HARD fields. SOFT metadata (Domain/Service/DisplayName/SortOrder/IsTenantAssignable/Status)
        // belongs to the operator and is NEVER overwritten here.
        var moduleName = manifest.ModuleName.Trim();
        var moduleVersion = string.IsNullOrWhiteSpace(manifest.ModuleVersion) ? existing.ModuleVersion : manifest.ModuleVersion.Trim();
        var changed = existing.ModuleName != moduleName || existing.ModuleVersion != moduleVersion
            || existing.IsBaseline != manifest.IsBaseline || existing.Origin != ModuleCatalogOrigin.SelfRegistered;
        if (!changed)
        {
            // The catalogue item is unchanged, but the pages or actions — the permission surface — may not be: that is
            // a change to record, not a no-op (a re-push that only moved an action used to leave no trace).
            return surface.IsEmpty
                ? new GlobalApplicabilityMutation<string>("updated", false)
                : new GlobalApplicabilityMutation<string>("updated", true,
                    (s, version, token) => _applicabilityState.UpsertModuleCatalogAsync(s, existing, version, token));
        }
        var auditBefore = GlobalApplicabilityAuditChange.StateOf(existing);
        existing.ModuleName = moduleName;
        existing.ModuleVersion = moduleVersion;
        // FEAT-BASELINE-MODULES — HARD (code-owned): refreshed on every re-push (unlike SOFT Icon/Domain/Service).
        existing.IsBaseline = manifest.IsBaseline;
        // MC-4 — a manual placeholder that later self-registers flips to code-owned (Manual → SelfRegistered).
        existing.Origin = ModuleCatalogOrigin.SelfRegistered;
        await _catalogRepository.UpdateAsync(session, existing, transactionCt);
        return new GlobalApplicabilityMutation<string>("updated", true,
            (s, version, token) => _applicabilityState.UpsertModuleCatalogAsync(s, existing, version, token),
            GlobalApplicabilityAuditChange.Between(auditBefore, GlobalApplicabilityAuditChange.StateOf(existing)));
            }, ct);
    }

    /// <summary>
    /// The audit record's metadata for a manifest push: the module code the manifest DECLARES, the producer the
    /// internal endpoint AUTHENTICATED (only when it did — a credential-checked MDM push), and the permission surface
    /// the push adds and removes, by code.
    /// </summary>
    internal static Dictionary<string, object?> AuditMetadataOf(string moduleCode, string? authenticatedProducer, ManifestSurfaceChange surface)
    {
        var metadata = new Dictionary<string, object?>
        {
            ["DeclaredModuleCode"] = moduleCode,
            ["PagesAdded"] = surface.PagesAdded.ToArray(),
            ["PagesRemoved"] = surface.PagesRemoved.ToArray(),
            ["ActionsAdded"] = surface.ActionsAdded.ToArray(),
            ["ActionsRemoved"] = surface.ActionsRemoved.ToArray(),
            ["PermissionsChanged"] = surface.PermissionsChanged.ToArray(),
            ["ScopesChanged"] = surface.ScopesChanged.ToArray()
        };
        if (!string.IsNullOrWhiteSpace(authenticatedProducer))
        {
            metadata["AuthenticatedProducer"] = authenticatedProducer.Trim();
        }

        return metadata;
    }

    /// <summary>
    /// Page and action CODES a push adds and removes (actions as <c>PAGE/ACTION</c>), and the permission keys it
    /// rewrites on pages and actions that stay (<c>PAGE[/ACTION]: old→new</c>), sorted.
    /// </summary>
    internal sealed record ManifestSurfaceChange(
        IReadOnlyList<string> PagesAdded,
        IReadOnlyList<string> PagesRemoved,
        IReadOnlyList<string> ActionsAdded,
        IReadOnlyList<string> ActionsRemoved,
        IReadOnlyList<string> PermissionsChanged,
        IReadOnlyList<string> ScopesChanged)
    {
        public bool IsEmpty => PagesAdded.Count == 0 && PagesRemoved.Count == 0 && ActionsAdded.Count == 0
                               && ActionsRemoved.Count == 0 && PermissionsChanged.Count == 0 && ScopesChanged.Count == 0;
    }

    /// <summary>
    /// INTX FIX3 — ONE rule for a code a manifest lists twice, used by the plan and by the writes alike: the LATER
    /// listing wins, at its own position. A page listed twice is one page with the later listing's values; an action
    /// listed twice on a page likewise. (The plan used to take the first listing while the writes kept the last.)
    /// </summary>
    internal static ModuleManifestDocument CollapseRepeats(ModuleManifestDocument manifest)
    {
        static List<T> LaterWins<T>(IReadOnlyList<T>? items, Func<T, string> code)
        {
            var list = items?.ToList() ?? [];
            var last = new Dictionary<string, int>(StringComparer.Ordinal);
            for (var i = 0; i < list.Count; i++) last[code(list[i])] = i;
            return list.Where((item, i) => last[code(item)] == i).ToList();
        }

        var pages = LaterWins(manifest.Pages, p => ModulePageDescriptorNormalizer.NormalizePageCode(p.PageCode))
            .Select(p => p with { Actions = LaterWins(p.Actions, a => ModulePageDescriptorNormalizer.NormalizePageCode(a.ActionCode)) })
            .ToList();
        return manifest with { Pages = pages };
    }

    /// <summary>One manifest page as the reconcile will treat it: skipped (and why), created, or updated in place.</summary>
    internal sealed record PagePlan(ModuleManifestPage Manifest, string PageCode, string RoutePath, string? SkipReason);

    /// <summary>The reconcile's decisions, taken once, before anything is written.</summary>
    internal sealed record ManifestReconcilePlan(
        IReadOnlyList<ModulePageDescriptor> OrphanPages,
        IReadOnlyList<ModulePageDescriptor> KeptPages,
        IReadOnlyList<PagePlan> Pages,
        ManifestSurfaceChange Surface);

    /// <summary>
    /// INTX FIX2 — the reconcile's decisions, taken once and used both for the writes and for the audit record:
    /// pages the manifest no longer declares are orphans (removed with their actions); manifest pages are walked IN
    /// ORDER against the routes as they stand at that point of the push — a page that moves frees its old route for a
    /// later page, a page whose route another page holds is skipped, a repeated page code is the same page; on a kept
    /// page, actions the manifest no longer declares are removed. The permission key of every page and action that
    /// stays is compared too: a push that only rewrites who may do something is a change to record.
    /// A write that later fails on a duplicate key for a reason not visible here is skipped at write time and logged.
    /// </summary>
    private async Task<ManifestReconcilePlan> BuildReconcilePlanAsync(ModuleManifestDocument manifest, string moduleCode, CancellationToken ct)
    {
        var pagesAdded = new List<string>();
        var pagesRemoved = new List<string>();
        var actionsAdded = new List<string>();
        var actionsRemoved = new List<string>();
        var permissionsChanged = new List<string>();
        var scopesChanged = new List<string>();

        var manifestPageCodes = manifest.Pages
            .Select(p => ModulePageDescriptorNormalizer.NormalizePageCode(p.PageCode))
            .ToHashSet(StringComparer.Ordinal);
        var existingPages = (await _pageRepository.GetByModuleAsync(moduleCode, ct)).ToList();
        var orphans = existingPages.Where(p => !manifestPageCodes.Contains(p.PageCode)).ToList();
        foreach (var orphan in orphans)
        {
            pagesRemoved.Add(orphan.PageCode);
            actionsRemoved.AddRange((await _actionRepository.GetByPageAsync(orphan.Id, ct)).Select(a => $"{orphan.PageCode}/{a.ActionCode}"));
        }

        var kept = existingPages.Where(p => manifestPageCodes.Contains(p.PageCode)).ToList();
        // The route each page holds at this point of the push, updated in the reconcile's own order.
        var routes = kept.ToDictionary(p => p.PageCode, p => p.RoutePath, StringComparer.Ordinal);
        var planned = new HashSet<string>(StringComparer.Ordinal);
        var pages = new List<PagePlan>();
        foreach (var manifestPage in manifest.Pages)
        {
            var pageCode = ModulePageDescriptorNormalizer.NormalizePageCode(manifestPage.PageCode);
            var routePath = ModulePageDescriptorNormalizer.NormalizeRoutePath(manifestPage.RoutePath);
            var holder = routes.FirstOrDefault(r => string.Equals(r.Value, routePath, StringComparison.Ordinal)
                                                    && !string.Equals(r.Key, pageCode, StringComparison.Ordinal));
            if (holder.Key is not null)
            {
                pages.Add(new PagePlan(manifestPage, pageCode, routePath, $"{pageCode}: route {routePath} held by {holder.Key}"));
                continue;
            }

            pages.Add(new PagePlan(manifestPage, pageCode, routePath, null));
            routes[pageCode] = routePath;
            if (!planned.Add(pageCode))
            {
                continue; // the same page again (CollapseRepeats has already merged repeats; kept as a guard)
            }

            var manifestActions = manifestPage.Actions
                .GroupBy(a => ModulePageDescriptorNormalizer.NormalizePageCode(a.ActionCode), StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.Last(), StringComparer.Ordinal);
            var existing = kept.FirstOrDefault(p => string.Equals(p.PageCode, pageCode, StringComparison.Ordinal));
            if (existing is null)
            {
                pagesAdded.Add(pageCode);
                actionsAdded.AddRange(manifestActions.Keys.Select(code => $"{pageCode}/{code}"));
                continue;
            }

            // INTX FIX3 — both sides normalized: a stored null and a pushed "" (or a key differing only in case and
            // spacing) are the same key, not a "(none)→(none)" change.
            var storedPagePermission = PermissionKeyOf(existing.RequiredPermission);
            var newPagePermission = PermissionKeyOf(manifestPage.RequiredPermission);
            if (!string.Equals(storedPagePermission, newPagePermission, StringComparison.Ordinal))
            {
                permissionsChanged.Add($"{pageCode}: {Shown(storedPagePermission)}→{Shown(newPagePermission)}");
            }

            // INTX FIX3 — a route that crosses /Platform moves the page's permissions to another scope (AuthService
            // raises an existing key to PlatformAdmin, never lowers it): that is a change of authority, recorded.
            var storedScope = ModulePageDescriptorNormalizer.ScopeFromRoute(existing.RoutePath);
            var newScope = ModulePageDescriptorNormalizer.ScopeFromRoute(routePath);
            if (!string.Equals(storedScope, newScope, StringComparison.Ordinal))
            {
                scopesChanged.Add($"{pageCode}: {storedScope}→{newScope}");
            }

            var existingActions = (await _actionRepository.GetByPageAsync(existing.Id, ct))
                .GroupBy(a => a.ActionCode, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
            actionsRemoved.AddRange(existingActions.Keys.Where(code => !manifestActions.ContainsKey(code)).Select(code => $"{pageCode}/{code}"));
            foreach (var (code, manifestAction) in manifestActions)
            {
                if (!existingActions.TryGetValue(code, out var existingAction))
                {
                    actionsAdded.Add($"{pageCode}/{code}");
                    continue;
                }

                var storedKey = PermissionKeyOf(existingAction.PermissionKey);
                var newKey = PermissionKeyOf(manifestAction.PermissionKey);
                if (!string.Equals(storedKey, newKey, StringComparison.Ordinal))
                {
                    permissionsChanged.Add($"{pageCode}/{code}: {Shown(storedKey)}→{Shown(newKey)}");
                }
            }
        }

        static string PermissionKeyOf(string? key) => ModulePageDescriptorNormalizer.NormalizeOptionalPermission(key) ?? string.Empty;
        static string Shown(string key) => key.Length == 0 ? "(none)" : key;
        static IReadOnlyList<string> Sorted(IEnumerable<string> codes) => codes.Distinct(StringComparer.Ordinal).OrderBy(c => c, StringComparer.Ordinal).ToList();
        return new ManifestReconcilePlan(orphans, kept, pages,
            new ManifestSurfaceChange(Sorted(pagesAdded), Sorted(pagesRemoved), Sorted(actionsAdded), Sorted(actionsRemoved), Sorted(permissionsChanged),
                Sorted(scopesChanged)));
    }

    private static Guid DeterministicEntityId(string moduleCode)
    {
        var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(moduleCode));
        return new Guid(hash.AsSpan(0, 16));
    }

    /// <summary>
    /// FIX-SELFREG-DOMAIN-REGISTER — resolves the manifest's raw Domain to a canonical lookup Code, AUTO-REGISTERING
    /// it in <c>platform_module_domains</c> when it is genuinely unknown. Matching is format-tolerant (normalized
    /// Code OR DisplayName) and considers ALL live domains — active AND inactive — so a domain the operator
    /// DEACTIVATED is reused, never recreated. A soft-deleted domain (excluded by the repo filter) is guarded by a
    /// duplicate-key catch on create, so "delete is permanent" holds. Idempotent: a re-push finds the existing row.
    /// </summary>
    private async Task<string> ResolveOrRegisterDomainCodeAsync(string? rawDomain, CancellationToken ct)
    {
        var trimmed = rawDomain?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return string.Empty;
        }

        var key = ModuleTaxonomyCanonicalizer.NormalizeKey(trimmed);
        if (key.Length == 0)
        {
            return trimmed;
        }

        // Match against every live domain (active + inactive) by normalized Code OR DisplayName. Domains are few,
        // so a single page (repo clamps to 200) covers them. An existing match is REUSED — never recreated.
        var (all, _) = await _domainRepository.QueryAsync(new ModuleDomainQuery(null, null, 1, 200, "code"), ct);
        var match = all.FirstOrDefault(d =>
            string.Equals(ModuleTaxonomyCanonicalizer.NormalizeKey(d.Code), key, StringComparison.Ordinal)
            || string.Equals(ModuleTaxonomyCanonicalizer.NormalizeKey(d.DisplayName), key, StringComparison.Ordinal));
        if (match is not null)
        {
            return match.Code;
        }

        // Genuinely unknown → register it (SOFT: operator may rename/deactivate/delete later; a re-push finds it
        // by the match above and never duplicates). FIX-DOMAIN-DEDUP — the Code is the SAME canonical normalized
        // key used for lookup (and by the create/seed paths), so self-registration can never mint a second row in
        // a different format (e.g. "ACCESS-GOVERNANCE") that collides with an existing "ACCESSGOVERNANCE".
        var code = key;
        try
        {
            var created = await _domainRepository.CreateAsync(new ModuleDomain
            {
                Code = code,
                DisplayName = trimmed,
                IsActive = true,
                SortOrder = 1000 // appended after the seeded defaults; operator can reorder
            }, ct);
            _logger.LogInformation(
                "Auto-registered module domain from manifest. Code={Code} DisplayName={DisplayName}", created.Code, trimmed);
            return created.Code;
        }
        catch (MongoWriteException ex) when (IsDuplicateKey(ex))
        {
            // A soft-deleted domain (or a race) already holds this Code under a full unique index → do NOT revive it.
            _logger.LogWarning(ex, "Module domain '{Code}' already exists (possibly soft-deleted); not recreating.", code);
            return code;
        }
    }

    private async Task<(ModulePageDescriptor Page, bool Created)> UpsertPageAsync(
        ModuleManifestPage manifestPage,
        string moduleCode,
        string pageCode,
        string routePath,
        IReadOnlyList<ModulePageDescriptor> existingPages,
        CancellationToken ct)
    {
        var requiredPermission = ModulePageDescriptorNormalizer.NormalizeOptionalPermission(manifestPage.RequiredPermission);
        var parentPageCode = ModulePageDescriptorNormalizer.NormalizeOptionalPageCode(manifestPage.ParentPageCode);
        var displayName = manifestPage.DisplayName.Trim();
        var pageType = ParseEnum(manifestPage.PageType, ModulePageType.List);

        var existing = existingPages.FirstOrDefault(p => string.Equals(p.PageCode, pageCode, StringComparison.Ordinal));
        if (existing is null)
        {
            var page = new ModulePageDescriptor
            {
                TenantId = Guid.Empty,
                ModuleCode = moduleCode,
                PageCode = pageCode,
                DisplayName = displayName,
                RoutePath = routePath,
                RequiredPermission = requiredPermission,
                ParentPageCode = parentPageCode,
                IsNavigationVisible = manifestPage.IsNavigationVisible,
                PageType = pageType,
                Status = ModulePageStatus.Active,
                SortOrder = manifestPage.SortOrder
            };
            await _pageRepository.CreateAsync(page, ct);
            return (page, true);
        }

        // HARD code-owned fields refreshed; Status is operator-owned (left as-is).
        existing.DisplayName = displayName;
        existing.RoutePath = routePath;
        existing.RequiredPermission = requiredPermission;
        existing.ParentPageCode = parentPageCode;
        existing.IsNavigationVisible = manifestPage.IsNavigationVisible;
        existing.PageType = pageType;
        existing.SortOrder = manifestPage.SortOrder;
        await _pageRepository.UpdateAsync(existing, ct);
        return (existing, false);
    }

    private async Task<ModulePageActionDescriptor> UpsertActionAsync(
        ModuleManifestAction manifestAction,
        string moduleCode,
        ModulePageDescriptor page,
        IReadOnlyList<ModulePageActionDescriptor> existingActions,
        CancellationToken ct)
    {
        var actionCode = ModulePageDescriptorNormalizer.NormalizePageCode(manifestAction.ActionCode);
        var permissionKey = ModulePageDescriptorNormalizer.NormalizePermission(manifestAction.PermissionKey);
        var displayName = manifestAction.DisplayName.Trim();
        var actionType = ParseEnum(manifestAction.ActionType, ModulePageActionType.Toolbar);

        var existing = existingActions.FirstOrDefault(a => string.Equals(a.ActionCode, actionCode, StringComparison.Ordinal));
        if (existing is null)
        {
            var action = new ModulePageActionDescriptor
            {
                TenantId = Guid.Empty,
                PageDescriptorId = page.Id,
                ModuleCode = moduleCode,
                PageCode = page.PageCode,
                ActionCode = actionCode,
                DisplayName = displayName,
                PermissionKey = permissionKey,
                ActionType = actionType,
                SortOrder = manifestAction.SortOrder,
                IsDangerous = manifestAction.IsDangerous,
                IsToolbarAction = manifestAction.IsToolbarAction,
                IsRowAction = manifestAction.IsRowAction,
                Status = ModulePageActionStatus.Active
            };
            await _actionRepository.CreateAsync(action, ct);
            return action;
        }

        existing.DisplayName = displayName;
        existing.PermissionKey = permissionKey;
        existing.ActionType = actionType;
        existing.SortOrder = manifestAction.SortOrder;
        existing.IsDangerous = manifestAction.IsDangerous;
        existing.IsToolbarAction = manifestAction.IsToolbarAction;
        existing.IsRowAction = manifestAction.IsRowAction;
        await _actionRepository.UpdateAsync(existing, ct);
        return existing;
    }

    // Pages / actions: the scope follows the route.
    private Task<bool> TrySyncPermissionAsync(
        string? permissionKey,
        string displayName,
        string permissionOwnerModuleCode,
        string? routePath,
        CancellationToken ct) =>
        TrySyncPermissionWithScopeAsync(
            permissionKey, displayName, permissionOwnerModuleCode, ModulePageDescriptorNormalizer.ScopeFromRoute(routePath), ct);

    // FU-RSV-01 (main) — API-only permissions carry an explicit, already-validated scope.
    private async Task<bool> TrySyncPermissionWithScopeAsync(
        string? permissionKey,
        string displayName,
        string permissionOwnerModuleCode,
        string scope,
        CancellationToken ct)
    {
        var status = await _permissionSyncService.SyncPermissionAsync(
            permissionKey,
            displayName,
            permissionOwnerModuleCode,
            scope,
            ct);
        return status == CatalogPermissionSyncStatus.Synced;
    }

    private static string ResolvePermissionOwnerModuleCode(
        string? explicitOwnerModuleCode,
        string? pageOwnerModuleCode,
        string manifestModuleCode)
    {
        var normalizedExplicitOwner = ModuleCatalogCodeNormalizer.Normalize(explicitOwnerModuleCode);
        if (!string.IsNullOrWhiteSpace(normalizedExplicitOwner))
        {
            return normalizedExplicitOwner;
        }

        var normalizedPageOwner = ModuleCatalogCodeNormalizer.Normalize(pageOwnerModuleCode);
        return string.IsNullOrWhiteSpace(normalizedPageOwner)
            ? manifestModuleCode
            : normalizedPageOwner;
    }

    private static bool IsDuplicateKey(MongoWriteException ex) =>
        ex.WriteError?.Category == ServerErrorCategory.DuplicateKey;

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, ignoreCase: false, out var parsed) ? parsed : fallback;
}
