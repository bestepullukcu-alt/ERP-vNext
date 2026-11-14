using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Queries;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Handlers.QueryHandlers;

/// <summary>
/// <c>listThirdPartyPartners</c> (pack §8.14 3PL Integration Health — the list part; AC-5, AC-61): the company's partner links by code, each
/// warehouse with its location rule computed NOW from LOCATION. No master data is read for a list (the code is shown).
/// </summary>
public sealed class GetThirdPartyPartnerListHandler : IRequestHandler<GetThirdPartyPartnerListQuery, Response<ThirdPartyPartnerPageDto>>
{
    private readonly IThirdPartyRepository _repository;
    private readonly ThirdPartySupport _support;
    private readonly ThirdPartyChecks _checks;

    public GetThirdPartyPartnerListHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks)
    {
        _repository = repository;
        _support = support;
        _checks = checks;
    }

    public async Task<Response<ThirdPartyPartnerPageDto>> Handle(GetThirdPartyPartnerListQuery request, CancellationToken ct)
    {
        if (ThirdPartyPaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<ThirdPartyPartnerPageDto>("page / pageSize are not valid.");
        if (ThirdPartySupport.Names<ThirdPartyPartnerStatus>(request.Status) is not { } statuses)
            return _support.Invalid<ThirdPartyPartnerPageDto>("status is not a partner status.");
        var search = ThirdPartySupport.Trimmed(request.Search);
        if (search is { Length: > ThirdPartyContract.MaxSearchLength })
            return _support.Invalid<ThirdPartyPartnerPageDto>($"q must be at most {ThirdPartyContract.MaxSearchLength} characters.");

        try
        {
            var found = await _repository.ListPartnersAsync(new ThirdPartyPartnerQuery(statuses, search, page, pageSize), ct);
            var warehouses = await _checks.WarehouseViewsAsync(found.Items.SelectMany(p => p.WarehouseIds).Distinct().ToList(), ct);
            var items = found.Items.Select(p => ThirdPartyPartnerReads.Dto(p, warehouses)).ToList();
            return Response<ThirdPartyPartnerPageDto>.Success(new ThirdPartyPartnerPageDto(items, found.Total, page, pageSize));
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return _support.Unavailable<ThirdPartyPartnerPageDto>();
        }
    }
}
