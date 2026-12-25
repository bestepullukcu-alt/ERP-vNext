using Diten.Platform.Application.Features.TimeEntry.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TimeEntry.Validators;

/// <summary>MOD-0280-FU01 DL-11 (pack §12) — the body names <c>timeZoneId</c>; null removes the zone; a value is at most
/// 64 characters and an IANA zone name this server knows, written exactly as the IANA database writes it. A Windows id
/// such as "Turkey Standard Time" is known to the server, and is refused.</summary>
public sealed class SetLegalEntityTimeZoneValidator : AbstractValidator<SetLegalEntityTimeZoneCommand>
{
    public const string FieldMissingMessage = "The request must name timeZoneId; only an explicit null removes the zone.";
    public const string TooLongMessage = "A time zone id is at most 64 characters.";
    public const string UnknownZoneMessage = "The time zone must be an IANA zone name this server knows.";

    public SetLegalEntityTimeZoneValidator()
    {
        RuleFor(x => x.LegalEntityId)
            .NotEmpty()
            .WithErrorCode(TimeEntryReasonCodes.LegalEntityRequired);

        RuleFor(x => x.Request.ExpectedVersion).GreaterThanOrEqualTo(0);

        RuleFor(x => x.Request.NamesTimeZoneId)
            .Equal(true)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage(FieldMissingMessage);

        RuleFor(x => x.Request.TimeZoneId)
            .Cascade(CascadeMode.Stop)
            .MaximumLength(TimeEntryLimits.TimeZoneIdMaxLength)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage(TooLongMessage)
            .Must(IsIanaZoneName)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage(UnknownZoneMessage)
            .When(x => x.Request.TimeZoneId is not null);
    }

    private static bool IsIanaZoneName(string? id)
        => id is not null
           && !IsServerOnlyEntry(id)
           && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone)
           && zone.HasIanaId
           // Once a zone has been read the runtime also "finds" it in any letter case, and keeps the id it read first.
           && string.Equals(zone.Id, id, StringComparison.Ordinal);

    /// <summary>
    /// What the runtime finds because it is a file in the zoneinfo directory, not a zone name: the server's own zone,
    /// the rules template, the two parallel copies of the database, and a doubled slash. A stored value of this kind
    /// would follow the server, not the company. Measured on Linux: without these, and with the exact-id rule, what is
    /// left is exactly the zone and link names tzdata declares.
    /// </summary>
    private static bool IsServerOnlyEntry(string id)
        => id is "localtime" or "posixrules"
           || id.StartsWith("posix/", StringComparison.Ordinal)
           || id.StartsWith("right/", StringComparison.Ordinal)
           || id.Contains("//", StringComparison.Ordinal);
}
