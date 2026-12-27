using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.PlannedVisit.Commands;
using Diten.CrmService.Application.Features.PlannedVisit.Contract;
using Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;
using Diten.CrmService.Application.Features.VisitReport;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.PlannedVisit.Handlers.CommandHandlers;

/// <summary>
/// WP-VW-W4-FIX-e (§NE 2) — sets a visit's EXTRA products. Order: tenant → the visit (another tenant's or another rep's
/// is 404) → its state (§0.7: draft 409, closed 409) → the list's shape (§0.5) → no plan product repeated → in progress:
/// append only → the expected version → resolve ONLY the new products (an item already on the visit keeps its frozen
/// content; a role change before the start keeps it too) → one replace.
/// </summary>
public sealed class UpdatePlannedVisitExtraProductsHandler
    : IRequestHandler<UpdatePlannedVisitExtraProductsCommand, Response<PlannedVisitExtraProductsDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IActorContext _actor;
    private readonly IPlannedVisitRepository _plans;
    private readonly IVisitExecutionRepository _executions;
    private readonly IVisitReportRepository _reports;
    private readonly ICallerScope _caller;
    private readonly PlannedVisitExtraProductResolver _resolver;
    private readonly TimeProvider _clock;

    public UpdatePlannedVisitExtraProductsHandler(
        ITenantContext tenant,
        IActorContext actor,
        IPlannedVisitRepository plans,
        IVisitExecutionRepository executions,
        IVisitReportRepository reports,
        ICallerScope caller,
        PlannedVisitExtraProductResolver resolver,
        TimeProvider? clock = null)
    {
        _tenant = tenant;
        _actor = actor;
        _plans = plans;
        _executions = executions;
        _reports = reports;
        _caller = caller;
        _resolver = resolver;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<PlannedVisitExtraProductsDto>> Handle(
        UpdatePlannedVisitExtraProductsCommand request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<PlannedVisitExtraProductsDto>.Fail("Tenant context is required.", 400);
        }

        var plan = await _plans.GetByIdAsync(tenantId, request.PlannedVisitId, cancellationToken);
        if (plan is null || plan.TenantId != tenantId || plan.IsDeleted
            || !_caller.MayAccess(PlannedVisitPermissions.ReadAll, plan.Resource?.ResourceId))
        {
            return Response<PlannedVisitExtraProductsDto>.Fail("Planned visit not found.", 404);
        }

        // §0.7 — when the extra list may change at all, and how.
        if (plan.IsArchived())
        {
            return Fail(Closed());
        }

        if (plan.IsDraft())
        {
            return Fail(new PlannedVisitValidation.Failure(
                "A visit of a draft week takes its products through \"apply products\", not as extras.",
                PlannedVisitProductErrorCodes.ExtraDraft, 409));
        }

        var execution = await _executions.GetByPlannedVisitIdAsync(tenantId, plan.Id, cancellationToken);
        var report = await _reports.GetByPlannedVisitIdAsync(tenantId, plan.Id, cancellationToken);
        var workStatus = VisitWorkStatus.Derive(plan, report, _clock.GetUtcNow(), execution);
        var inProgress = string.Equals(workStatus, VisitWorkStatus.InProgress, StringComparison.Ordinal);
        var notStarted = string.Equals(workStatus, VisitWorkStatus.Planned, StringComparison.Ordinal)
                         || string.Equals(workStatus, VisitWorkStatus.Today, StringComparison.Ordinal);
        if (!inProgress && !notStarted)
        {
            return Fail(Closed());
        }

        var unplanned = string.Equals(plan.Source, PlannedVisitSource.Unplanned, StringComparison.Ordinal);
        var (requested, shapeFailure) = PlannedVisitExtraProductRules.Normalize(
            request.Products, firstIsPromo: unplanned, extraCommand: true);
        if (shapeFailure is not null)
        {
            return Fail(shapeFailure);
        }

        var planItems = PlannedVisitExtraProductRules.PlanItemsOf(plan);
        var planProducts = planItems.Select(i => i.ProductId).ToHashSet();
        if (requested.Any(p => planProducts.Contains(p.ProductId)))
        {
            return Fail(new PlannedVisitValidation.Failure(
                "A plan product is already on the visit; it cannot be added again as an extra product.",
                PlannedVisitProductErrorCodes.ExtraInPlan));
        }

        var currentExtras = PlannedVisitExtraProductRules.ExtrasOf(plan);
        if (inProgress && PlannedVisitExtraProductRules.CheckAppendOnly(currentExtras, requested) is { } locked)
        {
            return Fail(locked);
        }

        var expectedVersion = request.ExpectedVersion ?? plan.Version;
        if (expectedVersion != plan.Version)
        {
            return ConcurrencyFail();
        }

        // Only the NEW products go through the resolver; an item already on the visit keeps its frozen content.
        var kept = currentExtras.GroupBy(i => i.ProductId).ToDictionary(g => g.Key, g => g.First());
        var resolved = (await _resolver.ResolveAsync(
                plan, requested.Where(p => !kept.ContainsKey(p.ProductId)).ToList(), 0, cancellationToken))
            .ToDictionary(i => i.ProductId);

        var order = Math.Max(planItems.Count == 0 ? 0 : planItems.Max(i => i.Order), planItems.Count);
        var extras = new List<PlannedVisitContentItem>(requested.Count);
        foreach (var (productId, role) in requested)
        {
            var item = kept.TryGetValue(productId, out var existing) ? existing : resolved[productId];
            item.Role = role;      // before the start only (in progress the append-only rule kept every role)
            item.Order = ++order;
            extras.Add(item);
        }

        plan.ContentItems = planItems.Concat(extras).ToList();
        plan.UpdatedAt = _clock.GetUtcNow();
        plan.UpdatedBy = _actor.ActorName;

        if (!await _plans.ReplaceAsync(plan, expectedVersion, cancellationToken))
        {
            return ConcurrencyFail();
        }

        return Response<PlannedVisitExtraProductsDto>.Success(
            new PlannedVisitExtraProductsDto(plan.Id, plan.Version, PlannedVisitMapper.ToContentItems(plan.ContentItems)));
    }

    private static PlannedVisitValidation.Failure Closed()
        => new("The visit is finished, reported, cancelled, not done or archived: its products can no longer change.",
            PlannedVisitProductErrorCodes.ExtraClosed, 409);

    private static Response<PlannedVisitExtraProductsDto> Fail(PlannedVisitValidation.Failure failure)
        => Response<PlannedVisitExtraProductsDto>.Fail(PlannedVisitValidation.ToErrors(failure), failure.StatusCode);

    private static Response<PlannedVisitExtraProductsDto> ConcurrencyFail()
        => Response<PlannedVisitExtraProductsDto>.Fail(
            new[] { "The plan changed since it was loaded. Reload and try again.", PlannedVisitErrorCodes.ConcurrencyConflict },
            409);
}
