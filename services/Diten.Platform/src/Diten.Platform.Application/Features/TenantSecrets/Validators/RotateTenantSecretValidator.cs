using Diten.Platform.Application.Features.TenantSecrets.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TenantSecrets.Validators;

/// <summary>MOD-0012-FU01 §12 — field rules of a rotation; messages never carry the value.</summary>
public sealed class RotateTenantSecretValidator : AbstractValidator<RotateTenantSecretCommand>
{
    public RotateTenantSecretValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.IdempotencyKey).Must(TenantSecretFieldRules.IsIdempotencyKey)
            .WithMessage(TenantSecretFieldRules.IdempotencyKeyMessage);
        RuleFor(x => x.Value).Must(TenantSecretFieldRules.IsValue)
            .WithMessage(TenantSecretFieldRules.ValueMessage);
        RuleFor(x => x.ExpectedSecretVersion).GreaterThanOrEqualTo(1)
            .WithMessage(TenantSecretFieldRules.ExpectedSecretVersionMessage);
        RuleFor(x => x.ExpiresAt).Must(expiresAt => TenantSecretFieldRules.IsExpiresAt(expiresAt, timeProvider))
            .WithMessage(TenantSecretFieldRules.ExpiresAtMessage);
        RuleFor(x => x.PreviousValidForHours).InclusiveBetween(0, TenantSecretFieldRules.MaxGraceHours)
            .WithMessage("previousValidForHours must be between 0 and 72.");
    }
}
