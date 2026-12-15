using System.Security.Cryptography;
using System.Text;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Contracts;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Handlers.QueryHandlers;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.MdmService.Application.Features.ProductMaster;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;

/*
 * MOD-0290-FU07 DL-1 — the identifier ledger's shared parts: the four permission keys (enforced, NOT declared in the
 * manifest in DL-1 — pack §14), the reason codes of §12 / §13, the audit event names of §15 (path b), the views, and the
 * target resolution every FG / LSKU door shares: a Finished Good or LSKU target is read through its GSKU's product and
 * the caller's legal-entity scope (ProductLegalEntityScopeConsumerGuard, K-14) — out of scope is a 404; an item (Kalem)
 * is tenant-wide (FU04 decision 6).
 */
public static class ProductIdentifierPermissions
{
    public const string Read = "mdm.product-identifiers.read";
    public const string Assign = "mdm.product-identifiers.assign";
    public const string Retire = "mdm.product-identifiers.retire";
    public const string ManageGs1CompanyPrefixes = "mdm.gs1-company-prefixes.manage";
}

public static class ProductIdentifierCodes
{
    public const string GtinInvalid = "GTIN_INVALID";
    public const string GtinConflict = "GTIN_CONFLICT";
    public const string UseFinishedGoodEndpoint = "GTIN_LEVEL_USE_FINISHED_GOOD_ENDPOINT";
    public const string TargetNotFound = "TARGET_NOT_FOUND";
    public const string LevelTargetMismatch = "GTIN_LEVEL_TARGET_MISMATCH";
    public const string TargetRetired = "TARGET_RETIRED";
    public const string TargetDraftCancelled = "TARGET_DRAFT_CANCELLED";
    public const string LevelOccupied = "GTIN_LEVEL_OCCUPIED";
    public const string PrefixMismatch = "GTIN_PREFIX_MISMATCH";
    public const string WithdrawNotDraft = "GTIN_WITHDRAW_NOT_DRAFT";
    public const string PrefixInvalid = "GS1_PREFIX_INVALID";
    public const string PrefixConflict = "GS1_PREFIX_CONFLICT";
    public const string VersionConflict = "VERSION_CONFLICT";
    public const string IdempotencyKeyConflict = "IDEMPOTENCY_KEY_CONFLICT";
    public const string StoreUnavailable = "PRODUCT_IDENTIFIER_STORE_UNAVAILABLE";
    public const string UnknownGtin = "UNKNOWN_GTIN";
    public const string Forbidden = "PRODUCT_IDENTIFIER_FORBIDDEN";
    public const string Invalid = "PRODUCT_IDENTIFIER_INVALID";
    public const string NotFound = "PRODUCT_IDENTIFIER_NOT_FOUND";
    public const string ReasonRequired = "PRODUCT_IDENTIFIER_RETIREMENT_REASON_REQUIRED";
    public const string MigrationNotNeeded = "PRODUCT_IDENTIFIER_MIGRATION_NOT_NEEDED";
    public const string MigrationTenantSkipped = "PRODUCT_IDENTIFIER_MIGRATION_TENANT_SKIPPED";

    // The withdrawal reasons a ledger row carries (never shown as text).
    public const string WithdrawnByCommand = "WITHDRAWN";
    public const string WithdrawnFinishedGoodGtinReplaced = "FINISHED_GOOD_GTIN_REPLACED";
    public const string WithdrawnFinishedGoodDraftCancelled = "FINISHED_GOOD_DRAFT_CANCELLED";
    public const string WithdrawnLskuDraftCancelled = "LSKU_DRAFT_CANCELLED";

    public const int MaximumReasonLength = 500;

    public static Response<T> Fail<T>(string code, int status) => Response<T>.Fail(code, status);

    /// <summary>The answer of a refused store write (pack §12 / §13 codes).</summary>
    public static (int Status, string Code) Of(ProductIdentifierWriteOutcome outcome) => outcome switch
    {
        ProductIdentifierWriteOutcome.StoreUnavailable => (503, StoreUnavailable),
        ProductIdentifierWriteOutcome.NotFound => (404, NotFound),
        ProductIdentifierWriteOutcome.IdempotencyConflict => (409, IdempotencyKeyConflict),
        ProductIdentifierWriteOutcome.GtinConflict => (409, GtinConflict),
        ProductIdentifierWriteOutcome.LevelOccupied => (409, LevelOccupied),
        _ => (409, VersionConflict)
    };
}

/// <summary>Pack §15 — path b, one record per write; the event name travels in the record's metadata.</summary>
public static class ProductIdentifierAudit
{
    public const string SourceModule = "product-item-sku-master";
    public const string EntityType = "ProductIdentifier";
    public const string PrefixEntityType = "Gs1CompanyPrefix";
    public const string EventKey = "event";
    public const string ActorKey = "actor";

    public const string Assigned = "product-identifier.assigned";
    public const string Retired = "product-identifier.retired";
    public const string Withdrawn = "product-identifier.withdrawn";
    public const string Migrated = "product-identifier.migrated";
    public const string PrefixAdded = "gs1-company-prefix.added";
    public const string PrefixRetired = "gs1-company-prefix.retired";

    /// <summary>K-17: the migration's system actor (its own audit records say so; the write fence reads its id).</summary>
    public const string MigrationActor = "system:mdm-gtin-migration";

    /// <summary>The migration actor's id as the write fence reads it (a stable UUID of <see cref="MigrationActor"/>).</summary>
    public static readonly Guid MigrationActorId = new(SHA256.HashData(Encoding.UTF8.GetBytes(MigrationActor))[..16]);

    public static AuditMetadata Metadata(AuditOperation operation, string entityType = EntityType) => new(
        Category: AuditCategory.MasterData, Operation: operation, EntityType: entityType, SourceModule: SourceModule);

    public static void Row(AuditDetails details, string eventName, ProductIdentifier row)
    {
        details.Set(EventKey, eventName);
        details.Set("productIdentifierId", row.Id);
        details.Created("gtin", row.Gtin);
        details.Created("packagingLevel", row.PackagingLevel.ToString());
        details.Created("targetKind", row.TargetKind.ToString());
        details.Created("targetId", row.TargetId);
        details.Created("origin", row.Origin.ToString());
    }
}

// ------------------------------------------------------------------------------------------- views

public sealed record ProductIdentifierView(
    Guid Id,
    string Gtin,
    string PackagingLevel,
    string TargetKind,
    Guid TargetId,
    string TargetCode,
    string Origin,
    Guid? Gs1CompanyPrefixId,
    string Status,
    string? TargetLifecycleStatus,
    DateTimeOffset AssignedAt,
    DateTimeOffset? RetiredAt,
    string? RetirementReason,
    int Version,
    bool IsReplay)
{
    public static ProductIdentifierView Of(ProductIdentifier row, string? targetStatus, bool replay = false) => new(
        row.Id, row.Gtin, row.PackagingLevel.ToString(), row.TargetKind.ToString(), row.TargetId, row.TargetCode,
        row.Origin.ToString(), row.Gs1CompanyPrefixId, row.Status.ToString(), targetStatus, row.AssignedAt, row.RetiredAt,
        row.RetirementReason, row.Version, replay);
}

public sealed record ProductIdentifierPage(IReadOnlyList<ProductIdentifierView> Items, int Page, int PageSize, int TotalCount);

/// <summary>The contract's GtinResolution (product-master-bundle v1.1 draft.17).</summary>
public sealed record GtinResolutionView(
    string Gtin,
    string PackagingLevel,
    string TargetKind,
    Guid TargetId,
    string SkuLevel,
    string CanonicalCode,
    string Status,
    string Origin,
    string TargetLifecycleStatus);

/// <summary>The request body of an assignment (the operation id is the Idempotency-Key header).</summary>
public sealed record AssignProductIdentifierRequest(
    string? Gtin, string? PackagingLevel, string? TargetKind, Guid? TargetId, string? Origin);

public sealed record RetireProductIdentifierRequest(int? ExpectedVersion, string? Reason);

public sealed record WithdrawProductIdentifierRequest(int? ExpectedVersion);

// ------------------------------------------------------------------------------------------- parsing

public static class ProductIdentifierParse
{
    /// <summary>A defined enum value by its exact name (a number or an unknown name is not accepted).</summary>
    public static bool TryEnum<T>(string? text, out T value) where T : struct, Enum
    {
        value = default;
        return text is { Length: > 0 } && !text.Any(char.IsDigit)
               && Enum.TryParse(text, ignoreCase: false, out value) && Enum.IsDefined(value);
    }

    /// <summary>The target kind a packaging level binds to (pack §4).</summary>
    public static ProductIdentifierTargetKind KindOf(ProductIdentifierPackagingLevel level) => level switch
    {
        ProductIdentifierPackagingLevel.Item => ProductIdentifierTargetKind.Item,
        ProductIdentifierPackagingLevel.Lsku => ProductIdentifierTargetKind.Lsku,
        _ => ProductIdentifierTargetKind.FinishedGood
    };

    public static string SkuLevelOf(ProductIdentifierTargetKind kind) => kind switch
    {
        ProductIdentifierTargetKind.Item => ProductMasterContract.LevelItem,
        ProductIdentifierTargetKind.Lsku => ProductMasterContract.LevelLsku,
        _ => ProductMasterContract.LevelFinishedGood
    };
}

// ------------------------------------------------------------------------------------------- targets

/// <summary>The record a ledger row is bound to, as the status matrix of pack §12 reads it.</summary>
public sealed record ProductIdentifierTarget(
    ProductIdentifierTargetKind Kind,
    Guid Id,
    string CanonicalCode,
    Guid? GskuId,
    string PublishedStatus,
    bool IsDraft,
    bool IsRetired,
    bool IsCancelledDraft);

/// <summary>The caller's resolved legal-entity scope (or why it could not be resolved).</summary>
public sealed record ProductIdentifierScope(
    ProductLegalEntityScopeConsumerGuard Guard,
    ProductLegalEntityScopeConsumerContext? Context,
    int FailureStatus,
    string? FailureCode)
{
    public bool IsResolved => Context is not null;
}

public sealed class ProductIdentifierTargets(
    ITenantContext tenantContext,
    IProductIdentityLifecycleActorContext actorContext,
    IItemRepository items,
    ILskuRepository lskus,
    IFinishedGoodRepository finishedGoods,
    IGskuRepository gskus,
    IProductDefinitionRevisionRepository revisions,
    IGlobalProductRepository products,
    IProductLegalEntityScopeRolloutStateRepository rolloutStates,
    IProductLegalEntityScopePolicyRepository scopePolicies,
    ProductLegalEntityScopeCandidateFacade scopeCandidates)
{
    public Guid TenantId => tenantContext.TenantId;

    public bool Permitted(string permission) =>
        actorContext.TryResolveCanonicalHumanSubject(out _) && actorContext.HasPermission(permission);

    public async Task<ProductIdentifierTarget?> LoadAsync(
        ProductIdentifierTargetKind kind, Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty) return null;
        switch (kind)
        {
            case ProductIdentifierTargetKind.Item:
            {
                var item = await items.GetByIdAsync(id, cancellationToken);
                return item is null || item.TenantId != tenantContext.TenantId || item.IsDeleted
                    ? null
                    : new(kind, item.Id, item.CanonicalCode, null, ProductMasterContract.Status(item),
                        item.LifecycleStatus == ItemLifecycleStatus.Draft,
                        item.LifecycleStatus == ItemLifecycleStatus.Retired, false);
            }
            case ProductIdentifierTargetKind.Lsku:
            {
                // A cancelled LSKU draft is soft-deleted: it is not found (pack §12 matrix).
                var lsku = await lskus.GetByIdAsync(id, cancellationToken);
                return lsku is null || lsku.TenantId != tenantContext.TenantId || lsku.IsDeleted
                    ? null
                    : new(kind, lsku.Id, lsku.CanonicalCode, lsku.GskuId, ProductMasterContract.Status(lsku.LifecycleStatus),
                        lsku.LifecycleStatus == ProductIdentityLifecycleStatus.Draft,
                        lsku.LifecycleStatus == ProductIdentityLifecycleStatus.Retired, false);
            }
            default:
            {
                // A cancelled Finished Good draft is kept (DraftCancellation): found, and refused by its own code.
                var finishedGood = await finishedGoods.GetByIdAsync(id, cancellationToken);
                return finishedGood is null || finishedGood.TenantId != tenantContext.TenantId || finishedGood.IsDeleted
                    ? null
                    : new(ProductIdentifierTargetKind.FinishedGood, finishedGood.Id, finishedGood.CanonicalCode,
                        finishedGood.GskuId, ProductMasterContract.Status(finishedGood.LifecycleStatus),
                        finishedGood.LifecycleStatus == ProductIdentityLifecycleStatus.Draft
                        && finishedGood.DraftCancellation is null,
                        finishedGood.LifecycleStatus == ProductIdentityLifecycleStatus.Retired,
                        finishedGood.DraftCancellation is not null);
            }
        }
    }

    public async Task<ProductIdentifierScope> ScopeAsync(string permission, CancellationToken cancellationToken)
    {
        var guard = new ProductLegalEntityScopeConsumerGuard(rolloutStates, scopePolicies, scopeCandidates, tenantContext);
        var resolved = await guard.ResolveContextAsync(permission, cancellationToken);
        return resolved.IsSuccessful
            ? new(guard, resolved.Context, 200, null)
            : new(guard, null, resolved.StatusCode, resolved.FailureCode);
    }

    /// <summary>
    /// K-14: the caller's scope for a Finished Good / LSKU target; null for an item — an item is tenant-wide (FU04 decision
    /// 6), so its doors never depend on the legal-entity scope provider.
    /// </summary>
    public async Task<ProductIdentifierScope?> ScopeForAsync(string permission, ProductIdentifierTarget target,
        CancellationToken cancellationToken) =>
        target.Kind == ProductIdentifierTargetKind.Item ? null : await ScopeAsync(permission, cancellationToken);

    /// <summary>K-14: an item is tenant-wide; a Finished Good / LSKU is in scope when its GSKU's product is.</summary>
    public async Task<bool> InScopeAsync(ProductIdentifierScope? scope, ProductIdentifierTarget target, CancellationToken cancellationToken)
    {
        if (target.Kind == ProductIdentifierTargetKind.Item) return true;
        if (scope?.Context is null || target.GskuId is not { } gskuId) return false;
        var gsku = await gskus.GetByIdAsync(gskuId, cancellationToken);
        var revision = gsku is null || gsku.TenantId != tenantContext.TenantId
            ? null
            : await revisions.GetByIdAsync(gsku.ProductDefinitionRevisionId, cancellationToken);
        var product = revision is null ? null : await products.GetByIdAsync(revision.GlobalProductId, cancellationToken);
        if (product is null) return false;
        return (await scope.Guard.EvaluateAsync(scope.Context, product.Id, cancellationToken)).Allowed;
    }
}
