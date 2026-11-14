using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Validators;

/// <summary>Pack §12 — the edit's shape: the target and the partner value (1..64).</summary>
public sealed class UpdateThirdPartyMappingValidator : AbstractValidator<UpdateThirdPartyMappingCommand>
{
    public UpdateThirdPartyMappingValidator() => RuleFor(x => x).Custom((command, context) =>
    {
        ThirdPartyShape.Target(command.MappingId, "mappingId", context);
        if (ThirdPartyMappingRules.PartnerValue(command.PartnerValue) is null)
            ThirdPartyShape.Fail(context, $"partnerValue must be {ThirdPartyMappingRules.MinPartnerValueLength}-{ThirdPartyMappingRules.MaxPartnerValueLength} characters.");
    });
}
