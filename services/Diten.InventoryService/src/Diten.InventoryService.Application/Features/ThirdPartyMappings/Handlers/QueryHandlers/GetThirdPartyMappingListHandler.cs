using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Queries;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Handlers.QueryHandlers;

/// <summary><c>listThirdPartyMappings</c> (pack §4.3; AC-5): the company's mappings by kind and partner value, active and inactive.</summary>
public sealed class GetThirdPartyMappingListHandler : IRequestHandler<GetThirdPartyMappingListQuery, Response<ThirdPartyMappingPageDto>>
{
    private readonly IThirdPartyRepository _repository;
    private readonly ThirdPartySupport _support;

    public GetThirdPartyMappingListHandler(IThirdPartyRepository repository, ThirdPartySupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ThirdPartyMappingPageDto>> Handle(GetThirdPartyMappingListQuery request, CancellationToken ct)
    {
        if (ThirdPartyPaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<ThirdPartyMappingPageDto>("page / pageSize are not valid.");
        if (ThirdPartySupport.Names<ThirdPartyMappingKind>(request.Kind) is not { } kinds)
            return _support.Invalid<ThirdPartyMappingPageDto>("kind is not a mapping kind.");
        if (ThirdPartySupport.Names<ThirdPartyMappingStatus>(request.Status) is not { } statuses)
            return _support.Invalid<ThirdPartyMappingPageDto>("status is not a mapping status.");
        Guid? partnerId = null;
        if (request.PartnerId is not null)
        {
            if (!ThirdPartySupport.TryParseId(request.PartnerId, out var parsed)) return _support.Invalid<ThirdPartyMappingPageDto>("partnerId must be a canonical UUID.");
            partnerId = parsed;
        }

        try
        {
            var found = await _repository.ListMappingsAsync(new ThirdPartyMappingQuery(partnerId, kinds, statuses, page, pageSize), ct);
            return Response<ThirdPartyMappingPageDto>.Success(
                new ThirdPartyMappingPageDto(found.Items.Select(ThirdPartyMappingReads.Dto).ToList(), found.Total, page, pageSize));
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return _support.Unavailable<ThirdPartyMappingPageDto>();
        }
    }
}
