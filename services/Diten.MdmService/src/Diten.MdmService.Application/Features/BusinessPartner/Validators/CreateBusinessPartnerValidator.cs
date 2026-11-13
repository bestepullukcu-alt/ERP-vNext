using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using Diten.MdmService.Domain.Rules;
using FluentValidation;

namespace Diten.MdmService.Application.Features.BusinessPartner.Validators;

// Create = the shared field rules + the role set (AC-7): at least one role, none twice, only defined ones. The rule
// itself is the Domain's (BusinessPartnerRoleRules); this validator only names the refusal.
public sealed class CreateBusinessPartnerValidator : AbstractValidator<CreateBusinessPartnerCommand>
{
    public CreateBusinessPartnerValidator()
    {
        RuleFor(x => x.Request).NotNull()
            .WithMessage(BusinessPartnerRefusal.Rule(BusinessPartnerErrorCodes.ValidationFailed, "A request body is required."));
        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request).SetValidator(new BusinessPartnerWriteRequestValidator());
            RuleFor(x => x.Request.Roles)
                .Must(roles => BusinessPartnerRoleRules.ValidateRoleSet(roles) != RoleSetValidation.UnknownRole)
                .WithMessage(BusinessPartnerRefusal.Rule(
                    BusinessPartnerErrorCodes.RoleUnknown, BusinessPartnerErrorCodes.Describe(BusinessPartnerErrorCodes.RoleUnknown)));
            RuleFor(x => x.Request.Roles)
                .Must(roles => BusinessPartnerRoleRules.ValidateRoleSet(roles)
                    is not (RoleSetValidation.Empty or RoleSetValidation.DuplicateRole))
                .WithMessage(BusinessPartnerRefusal.Rule(
                    BusinessPartnerErrorCodes.RolesRequired, BusinessPartnerErrorCodes.Describe(BusinessPartnerErrorCodes.RolesRequired)));
        });
    }
}
