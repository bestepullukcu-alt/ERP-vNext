using Diten.AuthService.Application.Features.SupplierActorBindings.Commands;
using Diten.AuthService.Domain.Entities;
using FluentValidation;

namespace Diten.AuthService.Application.Features.SupplierActorBindings.Validators;

public sealed class CorrectSupplierActorBindingCodeValidator : AbstractValidator<CorrectSupplierActorBindingCodeCommand>
{
    public CorrectSupplierActorBindingCodeValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("TenantId is required.");
        RuleFor(x => x.ActorUserId).NotEmpty().WithMessage("ActorUserId is required.");
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        RuleFor(x => x.ExpectedRevision).GreaterThan(0).WithMessage("ExpectedRevision must be a positive integer.");
        RuleFor(x => x.SupplierCode)
            .Must(code => !string.IsNullOrWhiteSpace(code)).WithMessage("SupplierCode is required.")
            .Must(code => (code ?? string.Empty).Trim().Length <= CreateSupplierActorBindingValidator.RequestSupplierCodeMaxLength)
            .WithMessage("SupplierCode is too long.");
        RuleFor(x => x.Reason)
            .Must(reason => (reason ?? string.Empty).Trim().Length is >= SupplierActorBinding.ReasonMinLength and <= SupplierActorBinding.ReasonMaxLength)
            .WithMessage("Reason is required (3-500 characters).");
    }
}
