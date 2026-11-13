using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using FluentValidation;

namespace Diten.MdmService.Application.Features.BusinessPartner.Validators;

public sealed class ActivateBusinessPartnerValidator : AbstractValidator<ActivateBusinessPartnerCommand>
{
    public ActivateBusinessPartnerValidator()
    {
        RuleFor(x => x.Request).NotNull().WithMessage(VersionedRequestRules.BodyRequiredMessage);
        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.Reason).Must(VersionedRequestRules.IsReason).WithMessage(VersionedRequestRules.ReasonMessage);
            RuleFor(x => x.Request.ExpectedVersion)
                .Must(VersionedRequestRules.IsExpectedVersion)
                .WithMessage(VersionedRequestRules.ExpectedVersionMessage);
        });
    }
}
