using Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Validators;

/// <summary>Pack §12 — the edit form's shape: name, warehouses and the secret-free API settings (the type and the partner never change).</summary>
public sealed class UpdateThirdPartyChannelValidator : AbstractValidator<UpdateThirdPartyChannelCommand>
{
    public UpdateThirdPartyChannelValidator() => RuleFor(x => x).Custom((command, context) =>
    {
        ThirdPartyShape.Target(command.ChannelId, "channelId", context);
        ThirdPartyChannelShape.NameAndWarehouses(command.Form, context);
        ThirdPartyChannelShape.Api(command.Form.Api, context);
    });
}
