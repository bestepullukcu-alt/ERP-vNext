using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Validators;

/// <summary>Pack §12 — the activation's shape; the reason's rule (10..500) is the handler's first step.</summary>
public sealed class ActivateThirdPartyPartnerValidator : AbstractValidator<ActivateThirdPartyPartnerCommand>
{
    public ActivateThirdPartyPartnerValidator() => RuleFor(x => x.PartnerId).Custom((id, context) => ThirdPartyShape.Target(id, "partnerId", context));
}
