using System.Security.Cryptography;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Handlers.CommandHandlers;

/// <summary>
/// <c>openThirdPartyChannel</c> (pack §8.2, M-16; AC-4) — Closed → Open with a reason (10..500; missing → 400). Any other state → 409
/// <c>TPL_INVALID_STATE</c>.
/// </summary>
public sealed class OpenThirdPartyChannelHandler : ThirdPartyChannelCommandHandler, IRequestHandler<OpenThirdPartyChannelCommand, Response<ThirdPartyChannelDto>>
{
    public OpenThirdPartyChannelHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
        : base(repository, support, secrets)
    {
    }

    public Task<Response<ThirdPartyChannelDto>> Handle(OpenThirdPartyChannelCommand request, CancellationToken ct)
        => TransitionAsync(ThirdPartyContract.OpOpenChannel, request.ChannelId, request.Reason, request.IdempotencyKey, request.ExpectedVersion,
            ThirdPartyChannelRules.CanOpen, ThirdPartyChannelStatus.Open, ct);
}
