using Diten.Platform.Application.Features.SubscriptionPlans.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.SubscriptionPlans.Validators;

public sealed class UpdateSubscriptionPlanCommandValidator : AbstractValidator<UpdateSubscriptionPlanCommand>
{
    public UpdateSubscriptionPlanCommandValidator()
    {
        // MOD-0040-FU02 DL-4 (F-2) — the code rule that used to sit in the shared validator, moved here unchanged: an update
        // with a blank code is still 400 "Code is required.".
        RuleFor(x => x.Request.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Code is required.")
            .Must(value => SubscriptionPlanCodeNormalizer.Normalize(value).Length is >= 2 and <= 50)
            .WithMessage("Code must be between 2 and 50 characters after canonical normalization.");

        Include(new SubscriptionPlanRequestValidator<UpdateSubscriptionPlanCommand>(
            x => x.Request.Code,
            x => x.Request.Name,
            x => x.Request.SortOrder,
            x => x.Request.PriceMonthly,
            x => x.Request.PriceYearly,
            x => x.Request.Currency,
            x => x.Request.IsTrialPlan,
            x => x.Request.TrialDurationDays,
            x => x.Request.IsDefault,
            x => x.Request.IsActive));
    }
}

