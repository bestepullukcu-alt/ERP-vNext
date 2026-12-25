using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Features.VisitContentSequence;
using Diten.CrmService.Domain.Entities;
using PlannedVisitEntity = Diten.CrmService.Domain.Entities.PlannedVisit;

namespace Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;

// ---------------------------------------------------------------------------------------------------------------------
// WP-VW-W4-FIX-e — EXTRA products of a visit (§0.1): what the rep adds after the plan was approved, and every product of
// an unplanned visit (it has no plan). ONE file for the request shape, the refusal codes, the shape / change rules and the
// resolution, so the unplanned create (§NE 1) and the extra-products command (§NE 2) can never drift apart. The rule that
// an extra product never moves a journey lives where journeys move (§NE 3: report + planning engine), not here.
// ---------------------------------------------------------------------------------------------------------------------

/// <summary>One product the client asks for: the MDM Global Product id and its role (<c>promo</c> / <c>non-promo</c>;
/// null = the default of §0.6).</summary>
public sealed record PlannedVisitProductInput(Guid ProductId, string? Role);

/// <summary>The refusal codes of the visit's product list (mobile note, pack §Mobil notu).</summary>
public static class PlannedVisitProductErrorCodes
{
    // §NE 1 — the unplanned create's optional product list
    public const string UnplannedOnly = "planned_visit_products_unplanned_only";
    public const string TooMany = "planned_visit_products_too_many";
    public const string Duplicate = "planned_visit_products_duplicate";
    public const string Invalid = "planned_visit_products_invalid";

    // §NE 2 — the extra-products command
    public const string ExtraDraft = "planned_visit_extra_products_draft";
    public const string ExtraClosed = "planned_visit_extra_products_closed";
    public const string ExtraLockedInProgress = "planned_visit_extra_products_locked_in_progress";
    public const string ExtraInPlan = "planned_visit_extra_products_in_plan";
    public const string ExtraTooMany = "planned_visit_extra_products_too_many";
    public const string ExtraDuplicate = "planned_visit_extra_products_duplicate";
    public const string ExtraInvalid = "planned_visit_extra_products_invalid";
}

/// <summary>The pure rules (no I/O) of a visit's extra product list (§0.4–§0.7).</summary>
public static class PlannedVisitExtraProductRules
{
    /// <summary>§0.5 — at most 5 extra products per visit (on an unplanned visit: its whole list).</summary>
    public const int MaxProducts = 5;

    /// <summary>
    /// The list's shape: no empty id, a known role (or none), no duplicate, at most <see cref="MaxProducts"/>. Then each
    /// product gets its role — the given one, else §0.6: on an unplanned visit the first is <c>promo</c> and the rest
    /// <c>non-promo</c> (<paramref name="firstIsPromo"/>); an extra on a planned visit is <c>non-promo</c>.
    /// </summary>
    public static (IReadOnlyList<(Guid ProductId, string Role)> Products, PlannedVisitValidation.Failure? Failure) Normalize(
        IReadOnlyList<PlannedVisitProductInput>? products, bool firstIsPromo, bool extraCommand)
    {
        var list = products ?? Array.Empty<PlannedVisitProductInput>();
        var invalid = extraCommand ? PlannedVisitProductErrorCodes.ExtraInvalid : PlannedVisitProductErrorCodes.Invalid;
        if (list.Any(p => p is null || p.ProductId == Guid.Empty))
        {
            return (Array.Empty<(Guid, string)>(), new PlannedVisitValidation.Failure("Every product needs a product id.", invalid));
        }

        if (list.Any(p => !string.IsNullOrWhiteSpace(p.Role) && !StrategyProductLineRoles.IsValid(p.Role)))
        {
            return (Array.Empty<(Guid, string)>(), new PlannedVisitValidation.Failure(
                $"A product role must be one of: {string.Join(", ", StrategyProductLineRoles.All)}.", invalid));
        }

        if (list.GroupBy(p => p.ProductId).Any(g => g.Count() > 1))
        {
            return (Array.Empty<(Guid, string)>(), new PlannedVisitValidation.Failure(
                "A product can be on the visit only once.",
                extraCommand ? PlannedVisitProductErrorCodes.ExtraDuplicate : PlannedVisitProductErrorCodes.Duplicate));
        }

        if (list.Count > MaxProducts)
        {
            return (Array.Empty<(Guid, string)>(), new PlannedVisitValidation.Failure(
                $"A visit takes at most {MaxProducts} extra products.",
                extraCommand ? PlannedVisitProductErrorCodes.ExtraTooMany : PlannedVisitProductErrorCodes.TooMany));
        }

        var normalized = list
            .Select((p, i) => (p.ProductId, string.IsNullOrWhiteSpace(p.Role)
                ? (firstIsPromo && i == 0 ? StrategyProductLineRoles.Promo : StrategyProductLineRoles.NonPromo)
                : p.Role!.Trim().ToLowerInvariant()))
            .ToList();
        return (normalized, null);
    }

    /// <summary>
    /// §0.7 — while the visit is IN PROGRESS the extra list only grows at its end: the current extras must be the new
    /// list's prefix, in the same order and with the same roles (a removed product or a changed role would orphan the
    /// times and marks already captured for it). Null = allowed.
    /// </summary>
    public static PlannedVisitValidation.Failure? CheckAppendOnly(
        IReadOnlyList<PlannedVisitContentItem> currentExtras, IReadOnlyList<(Guid ProductId, string Role)> requested)
    {
        var prefix = currentExtras.Count <= requested.Count
                     && currentExtras.Select((item, i) => item.ProductId == requested[i].ProductId
                                                          && string.Equals(item.Role, requested[i].Role, StringComparison.Ordinal))
                         .All(same => same);
        return prefix
            ? null
            : new PlannedVisitValidation.Failure(
                "The visit is in progress: extra products can only be added at the end (none removed, no role or order change).",
                PlannedVisitProductErrorCodes.ExtraLockedInProgress, 409);
    }

    /// <summary>The visit's extra items in their place order.</summary>
    public static IReadOnlyList<PlannedVisitContentItem> ExtrasOf(PlannedVisitEntity plan)
        => (plan.ContentItems ?? new List<PlannedVisitContentItem>()).Where(i => i.IsExtra()).OrderBy(i => i.Order).ToList();

    /// <summary>The visit's plan items (every non-extra item), in their place order.</summary>
    public static IReadOnlyList<PlannedVisitContentItem> PlanItemsOf(PlannedVisitEntity plan)
        => (plan.ContentItems ?? new List<PlannedVisitContentItem>()).Where(i => !i.IsExtra()).OrderBy(i => i.Order).ToList();
}

/// <summary>
/// Resolves the NEW extra products of a visit into frozen items through the production content resolver (the same
/// product → journey → stage → path rule as a rep's pick, K-7f): an item with content keeps its steps; a product without
/// one is never dropped — it is an item without content (<c>no_approved_content</c> / <c>ambiguous_journey</c>). Each
/// product is resolved on its own, so the per-role cycle-capacity limit (a PLAN rule) never drops an extra product. The
/// item is <c>rep-extra</c>, takes the asked role and its place after <paramref name="firstOrder"/>; its MDM name is
/// snapshotted (fail-open, like the engine at approval).
/// </summary>
public sealed class PlannedVisitExtraProductResolver
{
    private readonly VisitContentSequenceResolver _content;
    private readonly IProductNameReader? _names;
    private readonly TimeProvider _clock;

    public PlannedVisitExtraProductResolver(
        VisitContentSequenceResolver content, IProductNameReader? names = null, TimeProvider? clock = null)
    {
        _content = content;
        _names = names;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<List<PlannedVisitContentItem>> ResolveAsync(
        PlannedVisitEntity plan, IReadOnlyList<(Guid ProductId, string Role)> products, int firstOrder,
        CancellationToken cancellationToken)
    {
        var items = new List<PlannedVisitContentItem>();
        if (products.Count == 0)
        {
            return items;
        }

        var (subjectType, subjectId) = plan.ContactId is { } contactId
            ? (PlannedVisitTargetType.Contact, contactId)
            : (PlannedVisitTargetType.Account, plan.AccountId ?? plan.TargetId);
        var names = _names is null
            ? new Dictionary<Guid, string>()
            : await _names.ReadNamesAsync(products.Select(p => p.ProductId).ToList(), cancellationToken);
        var at = _clock.GetUtcNow();

        var order = firstOrder;
        foreach (var (productId, role) in products)
        {
            var result = await _content.ResolveAsync(
                new VisitContentSequenceRequest(
                    SubjectType: subjectType,
                    SubjectId: subjectId,
                    SegmentId: null,
                    StrategyTemplateId: null, // an extra product is never a play line
                    CyclePeriodId: null,
                    PriorStageIndex: null,
                    EffectiveAt: at,
                    RepProducts: new[] { new VisitContentProductPick(productId, null, role) }),
                cancellationToken);
            var resolved = (result.Items ?? Array.Empty<VisitContentItem>()).FirstOrDefault(i => i.ProductId == productId)
                           ?? VisitContentItem.WithoutContent(productId, null, role, PlannedVisitContentItemSources.RepExtra,
                               VisitContentSequenceReasonCodes.NoApprovedContent);
            items.Add(ToItem(resolved, role, ++order, names.GetValueOrDefault(productId)));
        }

        return items;
    }

    private static PlannedVisitContentItem ToItem(VisitContentItem item, string role, int order, string? name) => new()
    {
        ProductId = item.ProductId,
        ProductCode = item.ProductCode,
        Role = role,
        JourneyId = item.JourneyId,
        JourneyCode = item.JourneyCode,
        StageId = item.StageId,
        StageIndex = item.StageIndex,
        StageCode = item.StageCode,
        StageName = item.StageName,
        PathId = item.PathId,
        PathCode = item.PathCode,
        PathVersion = item.PathVersion,
        Steps = item.Steps.Select(s => new PlannedVisitContentStep
        {
            StepId = s.StepId, ContentId = s.ContentId, ContentCode = s.ContentCode, Title = s.Title, Type = s.Type,
            Minutes = s.Minutes
        }).ToList(),
        Claims = item.Claims.Select(c => new PlannedVisitContentClaim { ClaimId = c.ClaimId, ClaimCode = c.ClaimCode }).ToList(),
        Warnings = item.Warnings.ToList(),
        Source = PlannedVisitContentItemSources.RepExtra,
        Order = order,
        ProductName = string.IsNullOrWhiteSpace(name) ? null : name
    };
}
