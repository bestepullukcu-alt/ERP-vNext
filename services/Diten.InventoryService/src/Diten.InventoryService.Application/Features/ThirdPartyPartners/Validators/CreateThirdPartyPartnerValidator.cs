using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Validators;

/// <summary>Pack §12 — the link form's shape: the business partner id, 1..20 warehouses, the responsible user, the note.</summary>
public sealed class CreateThirdPartyPartnerValidator : AbstractValidator<CreateThirdPartyPartnerCommand>
{
    public CreateThirdPartyPartnerValidator() => RuleFor(x => x.Form).Custom((form, context) =>
    {
        if (form.BusinessPartnerId is null || form.BusinessPartnerId == Guid.Empty)
            ThirdPartyShape.Fail(context, "businessPartnerId is required and must be a non-empty UUID.");
        ThirdPartyShape.PartnerForm(form, context);
    });
}
