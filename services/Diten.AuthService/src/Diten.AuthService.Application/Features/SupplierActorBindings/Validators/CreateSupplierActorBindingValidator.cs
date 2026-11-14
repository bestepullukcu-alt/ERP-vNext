using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Application.Features.Users.Services;
using FluentValidation;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Validators;

/// <summary>MOD-0360-FU01 §12 — shape only. Whether a name is needed (a new account) is the handler's question.</summary>
public sealed class CreateSupplierActorBindingValidator : AbstractValidator<CreateSupplierActorBindingCommand>
{
    public const int RequestSupplierCodeMaxLength = 64;

    public CreateSupplierActorBindingValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("TenantId is required.");
        RuleFor(x => x.ActorUserId).NotEmpty().WithMessage("ActorUserId is required.");
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(UserFieldLimits.EmailMaxLength).WithMessage("Email is too long.")
            .EmailAddress().WithMessage("Email is not a valid e-mail address.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email), ApplyConditionTo.CurrentValidator);
        RuleFor(x => x.FirstName).MaximumLength(UserFieldLimits.NameMaxLength).WithMessage("FirstName is too long.");
        RuleFor(x => x.LastName).MaximumLength(UserFieldLimits.NameMaxLength).WithMessage("LastName is too long.");
        RuleFor(x => x.LegalEntityId).NotEmpty().WithMessage("LegalEntityId is required.");
        RuleFor(x => x.SupplierCode)
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("SupplierCode is required.")
            .Must(code => (code ?? string.Empty).Trim().Length <= RequestSupplierCodeMaxLength).WithMessage("SupplierCode is too long.");
    }
}
