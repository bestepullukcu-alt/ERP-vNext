using Diten.Platform.Application.Features.TenantSecrets.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TenantSecrets.Validators;

/// <summary>
/// MOD-0012-FU01 §12 — field rules of a write. Every message names the field and the rule and NEVER the value: the
/// FluentValidation value placeholder is not used anywhere in this feature (AC-11).
/// </summary>
public sealed class WriteTenantSecretValidator : AbstractValidator<WriteTenantSecretCommand>
{
    public WriteTenantSecretValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.IdempotencyKey).Must(TenantSecretFieldRules.IsIdempotencyKey)
            .WithMessage(TenantSecretFieldRules.IdempotencyKeyMessage);
        RuleFor(x => x.ScopeRef).Must(TenantSecretFieldRules.IsScopeRef)
            .WithMessage("scopeRef must be 1..128 characters of [A-Za-z0-9._:-].");
        RuleFor(x => x.Name).Must(name => name is { Length: >= 1 and <= 64 })
            .WithMessage("name is required (1..64 characters).");
        RuleFor(x => x.Value).Must(TenantSecretFieldRules.IsValue)
            .WithMessage(TenantSecretFieldRules.ValueMessage);
        RuleFor(x => x.ExpiresAt).Must(expiresAt => TenantSecretFieldRules.IsExpiresAt(expiresAt, timeProvider))
            .WithMessage(TenantSecretFieldRules.ExpiresAtMessage);
    }
}

/// <summary>The §12 rules shared by the three validators.</summary>
internal static class TenantSecretFieldRules
{
    public const int MaxValueBytes = 16384;
    public const int MaxGraceHours = 72;
    public const string IdempotencyKeyMessage = "Idempotency-Key must be 8..128 characters of [A-Za-z0-9-_].";
    public const string ValueMessage = "value must be 1..16384 bytes (UTF-8).";
    public const string ExpiresAtMessage = "expiresAt must be later than now + 1 minute and not later than now + 5 years (UTC).";
    public const string ExpectedSecretVersionMessage = "expectedSecretVersion must be an integer of at least 1.";

    public static bool IsIdempotencyKey(string? key) =>
        key is { Length: >= 8 and <= 128 } && key.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');

    public static bool IsScopeRef(string? scopeRef) =>
        scopeRef is { Length: >= 1 and <= 128 } && scopeRef.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or ':' or '-');

    public static bool IsValue(SensitiveSecretValue? value) => value is { Length: >= 1 and <= MaxValueBytes };

    public static bool IsExpiresAt(DateTime? expiresAt, TimeProvider timeProvider)
    {
        if (expiresAt is not { } value)
        {
            return true;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        return value.Kind == DateTimeKind.Utc && value > now.AddMinutes(1) && value <= now.AddYears(5);
    }
}
