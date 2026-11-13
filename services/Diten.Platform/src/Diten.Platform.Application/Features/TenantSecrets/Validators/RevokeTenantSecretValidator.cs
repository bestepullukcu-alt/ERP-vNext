using Diten.Platform.Application.Features.TenantSecrets.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TenantSecrets.Validators;

/// <summary>MOD-0012-FU01 §12 — field rules of a revocation.</summary>
public sealed class RevokeTenantSecretValidator : AbstractValidator<RevokeTenantSecretCommand>
{
    public RevokeTenantSecretValidator()
    {
        RuleFor(x => x.IdempotencyKey).Must(TenantSecretFieldRules.IsIdempotencyKey)
            .WithMessage(TenantSecretFieldRules.IdempotencyKeyMessage);
        RuleFor(x => x.ExpectedSecretVersion).GreaterThanOrEqualTo(1)
            .WithMessage(TenantSecretFieldRules.ExpectedSecretVersionMessage);
        RuleFor(x => x.Reason).Must(reason => reason is not null && reason.Trim().Length is >= 10 and <= 500)
            .WithMessage("reason must be 10..500 characters after trimming.");
    }
}
