using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Validators;

/// <summary>Pack §12 — the deactivation's shape: only the target.</summary>
public sealed class DeactivateThirdPartyMappingValidator : AbstractValidator<DeactivateThirdPartyMappingCommand>
{
    public DeactivateThirdPartyMappingValidator() => RuleFor(x => x.MappingId).Custom((id, context) => ThirdPartyShape.Target(id, "mappingId", context));
}
