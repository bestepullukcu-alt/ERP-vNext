using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Validators;

/// <summary>
/// Pack §12 — the suspension's shape. The reason's own rule (10..500) is the handler's first step, next to the state machine it belongs to;
/// here only the target is checked.
/// </summary>
public sealed class SuspendThirdPartyPartnerValidator : AbstractValidator<SuspendThirdPartyPartnerCommand>
{
    public SuspendThirdPartyPartnerValidator() => RuleFor(x => x.PartnerId).Custom((id, context) => ThirdPartyShape.Target(id, "partnerId", context));
}
