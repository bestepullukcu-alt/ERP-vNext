using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Queries;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Handlers.QueryHandlers;

/// <summary>
/// <c>listThirdPartyChannels</c> (pack §8.14; AC-5, AC-9): the company's channels by name. A secret appears only as name + "is it set" +
/// the date its reference was set.
/// </summary>
public sealed class GetThirdPartyChannelListHandler : IRequestHandler<GetThirdPartyChannelListQuery, Response<ThirdPartyChannelPageDto>>
{
    private readonly IThirdPartyRepository _repository;
    private readonly ThirdPartySupport _support;
    private readonly IThirdPartySecretResolver _secrets;

    public GetThirdPartyChannelListHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
    {
        _repository = repository;
        _support = support;
        _secrets = secrets;
    }

    public async Task<Response<ThirdPartyChannelPageDto>> Handle(GetThirdPartyChannelListQuery request, CancellationToken ct)
    {
        if (ThirdPartyPaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<ThirdPartyChannelPageDto>("page / pageSize are not valid.");
        if (ThirdPartySupport.Names<ThirdPartyChannelStatus>(request.Status) is not { } statuses)
            return _support.Invalid<ThirdPartyChannelPageDto>("status is not a channel status.");
        Guid? partnerId = null;
        if (request.PartnerId is not null)
        {
            if (!ThirdPartySupport.TryParseId(request.PartnerId, out var parsed)) return _support.Invalid<ThirdPartyChannelPageDto>("partnerId must be a canonical UUID.");
            partnerId = parsed;
        }

        try
        {
            var found = await _repository.ListChannelsAsync(new ThirdPartyChannelQuery(partnerId, statuses, page, pageSize), ct);
            var items = new List<ThirdPartyChannelDto>(found.Items.Count);
            foreach (var channel in found.Items) items.Add(await ThirdPartyChannelReads.DtoAsync(channel, _secrets, ct));
            return Response<ThirdPartyChannelPageDto>.Success(new ThirdPartyChannelPageDto(items, found.Total, page, pageSize));
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return _support.Unavailable<ThirdPartyChannelPageDto>();
        }
    }
}
