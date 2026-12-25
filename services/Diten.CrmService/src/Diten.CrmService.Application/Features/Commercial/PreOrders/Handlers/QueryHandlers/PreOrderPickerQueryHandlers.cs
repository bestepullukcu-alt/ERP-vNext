using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Territory.AccountAssignments;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders.Handlers.QueryHandlers;

/// <summary>
/// MOD-0168-FU01 (K-FC-8, K-PO-1, K-PO-2) — the order form's pharmacy and depot pickers. Reads only. They offer a subset of
/// what the creation accepts (the same type rule, the same store); they are a screen filter, never a gate. A source that
/// cannot be read answers 503: an unreadable territory is never "unassigned", an unreadable relationship never "no link".
/// </summary>
public sealed class PreOrderPickerQueryHandlers :
    IRequestHandler<GetPreOrderPharmacyPickerQuery, Response<PreOrderPharmacyPickerDto>>,
    IRequestHandler<GetPreOrderDepotPickerQuery, Response<PreOrderDepotPickerDto>>
{
    private const string ActiveStatus = "active";

    private readonly PreOrderContext _c;
    private readonly IAccountRepository _accounts;
    private readonly IAccountRelationshipRepository _relationships;
    private readonly ITerritoryResourceAssignmentRepository _resourceAssignments;
    private readonly ITerritoryModelRepository _models;
    private readonly ITerritoryNodeRepository _nodes;
    private readonly IAccountTerritoryAssignmentRepository _accountAssignments;

    public PreOrderPickerQueryHandlers(PreOrderContext context, IAccountRepository accounts, IAccountRelationshipRepository relationships,
        ITerritoryResourceAssignmentRepository resourceAssignments, ITerritoryModelRepository models, ITerritoryNodeRepository nodes,
        IAccountTerritoryAssignmentRepository accountAssignments)
    {
        _c = context;
        _accounts = accounts;
        _relationships = relationships;
        _resourceAssignments = resourceAssignments;
        _models = models;
        _nodes = nodes;
        _accountAssignments = accountAssignments;
    }

    public async Task<Response<PreOrderPharmacyPickerDto>> Handle(GetPreOrderPharmacyPickerQuery request, CancellationToken ct)
    {
        if (_c.Tenant.TenantId is not { } tenantId)
        {
            return PreOrderResults.Invalid<PreOrderPharmacyPickerDto>("Tenant context is required.");
        }

        if (PageOf(request.Page, request.PageSize) is not { } paging)
        {
            return QueryInvalid<PreOrderPharmacyPickerDto>();
        }

        if (_c.Caller.CallerResourceId is not { Length: > 0 } rep)
        {
            return PreOrderResults.ContextUnavailable<PreOrderPharmacyPickerDto>("The caller's territory (no user id)");
        }

        try
        {
            var covered = await CoveredAccountIdsAsync(tenantId, rep, ct);
            var (items, total, _) = await _accounts.ListAsync(tenantId, PreOrderResults.Clean(request.Search), paging.Page, paging.Size, null, null, null,
                new[] { PreOrderAccountTypes.Pharmacy }, covered, ct);
            return Response<PreOrderPharmacyPickerDto>.Success(new PreOrderPharmacyPickerDto(
                covered is null ? MyTerritoryStatuses.Unassigned : MyTerritoryStatuses.Assigned,
                items.Select(a => new PreOrderPharmacyPickerItemDto(a.Id, a.AccountName, a.AccountCode, a.CityRef, a.DistrictRef)).ToList(),
                total, paging.Page, paging.Size));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return PreOrderResults.ContextUnavailable<PreOrderPharmacyPickerDto>("The caller's territory");
        }
    }

    public async Task<Response<PreOrderDepotPickerDto>> Handle(GetPreOrderDepotPickerQuery request, CancellationToken ct)
    {
        if (_c.Tenant.TenantId is not { } tenantId)
        {
            return PreOrderResults.Invalid<PreOrderDepotPickerDto>("Tenant context is required.");
        }

        if (PageOf(request.Page, request.PageSize) is not { } paging)
        {
            return QueryInvalid<PreOrderDepotPickerDto>();
        }

        try
        {
            IReadOnlyCollection<Guid> linked = Array.Empty<Guid>();
            if (request.PharmacyAccountId is { } pharmacyId)
            {
                var pharmacy = pharmacyId == Guid.Empty ? null : await _accounts.GetByIdAsync(tenantId, pharmacyId, ct);
                if (pharmacy is null || pharmacy.TenantId != tenantId || pharmacy.IsDeleted || !PreOrderAccountTypes.IsPharmacy(pharmacy.AccountType))
                {
                    return PreOrderResults.Fail<PreOrderDepotPickerDto>(PreOrderErrors.PharmacyInvalid, "Pick a pharmacy of this tenant.", 400);
                }

                linked = await LinkedDepotIdsAsync(tenantId, pharmacyId, ct);
            }

            var isLinked = linked.Count > 0;
            var (items, total, _) = await _accounts.ListAsync(tenantId, PreOrderResults.Clean(request.Search), paging.Page, paging.Size, null, null, null,
                PreOrderAccountTypes.Depot, isLinked ? linked : null, ct);
            return Response<PreOrderDepotPickerDto>.Success(new PreOrderDepotPickerDto(
                isLinked ? PreOrderDepotPickerSources.Linked : PreOrderDepotPickerSources.Type,
                items.Select(a => new PreOrderDepotPickerItemDto(a.Id, a.AccountName, a.AccountCode, a.AccountType, a.CityRef)).ToList(),
                total, paging.Page, paging.Size));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return PreOrderResults.ContextUnavailable<PreOrderDepotPickerDto>("The pharmacy's depots");
        }
    }

    /// <summary>The "my accounts" coverage (WP-VP-2): null = the rep has no current assignment (K-5).</summary>
    private async Task<IReadOnlyCollection<Guid>?> CoveredAccountIdsAsync(Guid tenantId, string rep, CancellationToken ct)
    {
        var now = _c.Now;
        var current = await RepTerritoryCoverage.CurrentAssignmentsAsync(_resourceAssignments, _models, tenantId, rep, now, ct);
        if (current.Count == 0)
        {
            return null;
        }

        var nodes = await RepTerritoryCoverage.CoveredNodesAsync(_nodes, tenantId, current, now, ct);
        return await AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync(_accountAssignments, _models, tenantId, nodes, now, ct);
    }

    /// <summary>K-PO-1: pharmacy (source) → depot (target), <c>served-by</c>, active, in force now; the target is a live depot.</summary>
    private async Task<IReadOnlyCollection<Guid>> LinkedDepotIdsAsync(Guid tenantId, Guid pharmacyId, CancellationToken ct)
    {
        var now = _c.Now;
        var targets = (await _relationships.ListByAccountAsync(tenantId, pharmacyId, ct))
            .Where(r => r.TenantId == tenantId && !r.IsDeleted
                        && r.SourceAccountId == pharmacyId
                        && string.Equals(r.RelationshipType, PreOrderAccountTypes.ServedByRelationship, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(r.Status, ActiveStatus, StringComparison.OrdinalIgnoreCase)
                        && (r.ValidFrom is null || r.ValidFrom <= now)
                        && (r.ValidTo is null || r.ValidTo > now))
            .Select(r => r.TargetAccountId).Distinct().ToList();
        return targets.Count == 0
            ? targets
            : (await _accounts.ListByIdsAsync(tenantId, targets, ct))
                .Where(a => !a.IsDeleted && PreOrderAccountTypes.IsDepot(a.AccountType)).Select(a => a.Id).ToList();
    }

    /// <summary>§12: page ≥ 1, page size 1–100 (default 25); outside → null (400), never clamped.</summary>
    private static (int Page, int Size)? PageOf(int? page, int? pageSize)
    {
        var (number, size) = (page ?? 1, pageSize ?? PreOrderLimits.PickerPageSizeDefault);
        return number >= 1 && size is >= 1 and <= PreOrderLimits.PageSizeMax && (long)number * size <= int.MaxValue ? (number, size) : null;
    }

    private static Response<T> QueryInvalid<T>()
        => PreOrderResults.Fail<T>(PreOrderErrors.PickerQueryInvalid, $"page starts at 1; pageSize is 1 to {PreOrderLimits.PageSizeMax}.", 400);
}
