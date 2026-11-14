using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Validators;

/// <summary>Pack §12 — the edit form's shape (the business partner of a link never changes).</summary>
public sealed class UpdateThirdPartyPartnerValidator : AbstractValidator<UpdateThirdPartyPartnerCommand>
{
    public UpdateThirdPartyPartnerValidator() => RuleFor(x => x).Custom((command, context) =>
    {
        ThirdPartyShape.Target(command.PartnerId, "partnerId", context);
        ThirdPartyShape.PartnerForm(command.Form, context);
    });
}
