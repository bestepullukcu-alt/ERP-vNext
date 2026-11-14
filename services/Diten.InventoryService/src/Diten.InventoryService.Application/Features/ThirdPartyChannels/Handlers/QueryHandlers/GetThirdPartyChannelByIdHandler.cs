using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Queries;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Handlers.QueryHandlers;

/// <summary><c>getThirdPartyChannel</c> (pack §4.2; AC-5, AC-9): one channel of the company (another tenant's or company's → 404), secret-free.</summary>
public sealed class GetThirdPartyChannelByIdHandler : IRequestHandler<GetThirdPartyChannelByIdQuery, Response<ThirdPartyChannelDto>>
{
    private readonly IThirdPartyRepository _repository;
    private readonly ThirdPartySupport _support;
    private readonly IThirdPartySecretResolver _secrets;

    public GetThirdPartyChannelByIdHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
    {
        _repository = repository;
        _support = support;
        _secrets = secrets;
    }

    public async Task<Response<ThirdPartyChannelDto>> Handle(GetThirdPartyChannelByIdQuery request, CancellationToken ct)
    {
        try
        {
            var channel = await _repository.FindChannelAsync(request.ChannelId, ct);
            return channel is null
                ? _support.NotFound<ThirdPartyChannelDto>()
                : Response<ThirdPartyChannelDto>.Success(await ThirdPartyChannelReads.DtoAsync(channel, _secrets, ct));
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return _support.Unavailable<ThirdPartyChannelDto>();
        }
    }
}
