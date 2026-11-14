using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Validators;

/// <summary>Pack §12 — the open command's shape; the reason's rule (10..500, M-16) is the handler's first step.</summary>
public sealed class OpenThirdPartyChannelValidator : AbstractValidator<OpenThirdPartyChannelCommand>
{
    public OpenThirdPartyChannelValidator() => RuleFor(x => x.ChannelId).Custom((id, context) => ThirdPartyShape.Target(id, "channelId", context));
}
