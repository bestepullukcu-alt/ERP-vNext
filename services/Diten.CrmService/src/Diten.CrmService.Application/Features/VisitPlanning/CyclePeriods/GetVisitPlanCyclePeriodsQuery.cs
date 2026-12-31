using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.VisitPlanning.CyclePeriods;

/// <summary>
/// MOD-0155-FU10 DL-3 (K-FU10-15) — <c>GET api/crm/visit-plan/cycle-periods</c>: the periods a rep picks a week plan from,
/// readable with <c>crm.visit-plan.read</c> alone (the MOD-0165 period reads ask a territory key the rep does not carry).
/// No parameter: every not-deleted period of the caller's tenant, whatever its status, dates or scope — closed and past
/// periods name existing plans and feed the performance screen; opening a plan on them is refused by the session create.
/// </summary>
public sealed record GetVisitPlanCyclePeriodsQuery : IRequest<Response<VisitPlanCyclePeriodListDto>>;

public sealed record VisitPlanCyclePeriodListDto(IReadOnlyList<VisitPlanCyclePeriodDto> Items, int TotalCount);

/// <summary>One period: the same six names and types as the MOD-0165 <c>selector</c> row, and nothing that tells the
/// period's scope (scope type / reference, country, legal entity, business unit) or its usage.</summary>
public sealed record VisitPlanCyclePeriodDto(
    Guid CyclePeriodId,
    string CycleCode,
    string CycleName,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    string CycleStatus);

/// <summary>One read of the MOD-0165 store, nothing written. The caller's tenant only: no tenant → 400 and the store is
/// not read. The store already answers in the <c>selector</c> order (year descending, sequence ascending).</summary>
public sealed class GetVisitPlanCyclePeriodsHandler
    : IRequestHandler<GetVisitPlanCyclePeriodsQuery, Response<VisitPlanCyclePeriodListDto>>
{
    private readonly ITenantContext _tenant;
    private readonly ICyclePeriodRepository _periods;

    public GetVisitPlanCyclePeriodsHandler(ITenantContext tenant, ICyclePeriodRepository periods)
    {
        _tenant = tenant;
        _periods = periods;
    }

    public async Task<Response<VisitPlanCyclePeriodListDto>> Handle(
        GetVisitPlanCyclePeriodsQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return Response<VisitPlanCyclePeriodListDto>.Fail("Tenant context is required.", 400);
        }

        var items = (await _periods.ListAsync(tenantId, cancellationToken))
            .Select(p => new VisitPlanCyclePeriodDto(
                p.Id, p.CycleCode, p.CycleName, p.StartDate, p.EndDate, p.CycleStatus))
            .ToList();
        return Response<VisitPlanCyclePeriodListDto>.Success(new VisitPlanCyclePeriodListDto(items, items.Count));
    }
}
