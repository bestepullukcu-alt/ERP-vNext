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
/// <c>closeThirdPartyChannel</c> (pack §8.2, M-16; AC-4) — Open → Closed with a reason (10..500; missing → 400). Any other state → 409
/// <c>TPL_INVALID_STATE</c>. A channel is never deleted.
/// </summary>
public sealed class CloseThirdPartyChannelHandler : ThirdPartyChannelCommandHandler, IRequestHandler<CloseThirdPartyChannelCommand, Response<ThirdPartyChannelDto>>
{
    public CloseThirdPartyChannelHandler(IThirdPartyRepository repository, ThirdPartySupport support, IThirdPartySecretResolver secrets)
        : base(repository, support, secrets)
    {
    }

    public Task<Response<ThirdPartyChannelDto>> Handle(CloseThirdPartyChannelCommand request, CancellationToken ct)
        => TransitionAsync(ThirdPartyContract.OpCloseChannel, request.ChannelId, request.Reason, request.IdempotencyKey, request.ExpectedVersion,
            ThirdPartyChannelRules.CanClose, ThirdPartyChannelStatus.Closed, ct);
}
