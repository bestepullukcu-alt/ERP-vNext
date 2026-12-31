using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Handlers.CommandHandlers;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Domain.Repositories;
using MediatR;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders.Handlers.QueryHandlers;

/// <summary>
/// MOD-0168-FU01 (K-FC-8, K-PO-1, K-PO-2) — the order form's pharmacy and depot pickers. Reads only. They offer a subset of
/// what the creation accepts (the same type rule, the same store). MOD-0168-FU02 §4.3: only accounts of the caller's
/// countries (<see cref="PreOrderCountryRule"/>, the rule the order checks too). A source that cannot be read answers 503:
/// an unreadable territory is never "unassigned", an unreadable relationship never "no link".
/// </summary>
public sealed class PreOrderPickerQueryHandlers :
    IRequestHandler<GetPreOrderPharmacyPickerQuery, Response<PreOrderPharmacyPickerDto>>,
    IRequestHandler<GetPreOrderDepotPickerQuery, Response<PreOrderDepotPickerDto>>
{
    private const string ActiveStatus = "active";

    private readonly PreOrderContext _c;
    private readonly IAccountRepository _accounts;
    private readonly IAccountRelationshipRepository _relationships;
    private readonly PreOrderParts _parts;

    public PreOrderPickerQueryHandlers(PreOrderContext context, IAccountRepository accounts, IAccountRelationshipRepository relationships, PreOrderParts parts)
    {
        _c = context;
        _accounts = accounts;
        _relationships = relationships;
        _parts = parts;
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

        var (scope, scopeError) = await _parts.Reps.ScopeAsync<PreOrderPharmacyPickerDto>(tenantId, null, ct);
        if (scopeError is not null)
        {
            return scopeError;
        }

        try
        {
            var covered = await _parts.Reps.CoveredAccountIdsAsync(tenantId, scope!, ct);
            var (items, total, _) = await _accounts.ListAsync(tenantId, PreOrderResults.Clean(request.Search), paging.Page, paging.Size, null, null, null,
                new[] { PreOrderAccountTypes.Pharmacy }, covered, null, PreOrderCountryRule.PharmacyRows(scope!.Countries, covered is not null), ct);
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

        var all = request.Scope == PreOrderDepotPickerSources.All;
        if (request.Scope is not null && !all)
        {
            return PreOrderResults.Fail<PreOrderDepotPickerDto>(PreOrderErrors.PickerQueryInvalid, "scope is all or absent.", 400);
        }

        var (scope, scopeError) = await _parts.Reps.ScopeAsync<PreOrderDepotPickerDto>(tenantId, null, ct);
        if (scopeError is not null)
        {
            return scopeError;
        }

        try
        {
            IReadOnlyCollection<Guid> linked = Array.Empty<Guid>();
            if (request.PharmacyAccountId is { } pharmacyId)
            {
                if ((await _parts.PharmacyAccountAsync<PreOrderDepotPickerDto>(tenantId, pharmacyId, scope!, ct)).Error is { } pharmacyError)
                {
                    return pharmacyError;
                }

                linked = await LinkedDepotIdsAsync(tenantId, pharmacyId, scope!.Countries, ct);
            }

            var onlyLinked = !all && linked.Count > 0;
            var (items, total, _) = await _accounts.ListAsync(tenantId, PreOrderResults.Clean(request.Search), paging.Page, paging.Size, null, null, null,
                PreOrderAccountTypes.Depot, onlyLinked ? linked : null, null, PreOrderCountryRule.DepotRows(scope!.Countries), ct);
            return Response<PreOrderDepotPickerDto>.Success(new PreOrderDepotPickerDto(
                all ? PreOrderDepotPickerSources.All : onlyLinked ? PreOrderDepotPickerSources.Linked : PreOrderDepotPickerSources.Type,
                items.Select(a => new PreOrderDepotPickerItemDto(a.Id, a.AccountName, a.AccountCode, a.AccountType, a.CityRef, linked.Contains(a.Id),
                    CountryCodes.Normalize(a.CountryRef))).ToList(),
                total, paging.Page, paging.Size, scope.Countries));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return PreOrderResults.ContextUnavailable<PreOrderDepotPickerDto>("The pharmacy's depots");
        }
    }

    /// <summary>K-PO-1: pharmacy (source) → depot (target), <c>served-by</c>, active, in force now; the target is a live depot of
    /// the caller's countries (MOD-0168-FU02: a linked depot elsewhere does not count as a link here).</summary>
    private async Task<IReadOnlyCollection<Guid>> LinkedDepotIdsAsync(Guid tenantId, Guid pharmacyId, IReadOnlyCollection<string> countries, CancellationToken ct)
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
                .Where(a => !a.IsDeleted && PreOrderAccountTypes.IsDepot(a.AccountType) && PreOrderCountryRule.IsOwnCountry(countries, a.CountryRef))
                .Select(a => a.Id).ToList();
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
