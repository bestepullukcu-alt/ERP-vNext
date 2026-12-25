using Diten.Platform.Application.Features.TimeEntry.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TimeEntry.Validators;

/// <summary>MOD-0280-FU01 DL-11 (pack §12) — null removes the zone; a value must be at most 64 characters, known to this
/// server AND an IANA id (a Windows id such as "Turkey Standard Time" is known to it, and is refused).</summary>
public sealed class SetLegalEntityTimeZoneValidator : AbstractValidator<SetLegalEntityTimeZoneCommand>
{
    public SetLegalEntityTimeZoneValidator()
    {
        RuleFor(x => x.LegalEntityId)
            .NotEmpty()
            .WithErrorCode(TimeEntryReasonCodes.LegalEntityRequired);

        RuleFor(x => x.Request.ExpectedVersion).GreaterThanOrEqualTo(0);

        RuleFor(x => x.Request.TimeZoneId)
            .Must(IsKnownIanaZone)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage("The time zone must be an IANA zone this server knows (at most 64 characters).")
            .When(x => x.Request.TimeZoneId is not null);
    }

    private static bool IsKnownIanaZone(string? timeZoneId)
        => timeZoneId is { Length: <= TimeEntryLimits.TimeZoneIdMaxLength }
           && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var zone)
           && zone.HasIanaId;
}
