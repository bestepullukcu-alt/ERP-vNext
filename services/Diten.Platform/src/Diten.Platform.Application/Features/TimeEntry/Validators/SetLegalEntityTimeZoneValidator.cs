using System.Text.RegularExpressions;
using Diten.Platform.Application.Features.TimeEntry.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.TimeEntry.Validators;

/// <summary>MOD-0280-FU01 DL-11 (pack §12) — the body names <c>timeZoneId</c>; null removes the zone; a value is at most
/// 64 characters, shaped like an IANA name, and a place zone name this server knows, written exactly as the IANA database
/// writes it. A Windows id such as "Turkey Standard Time" or "UTC-11" is known to the server, and is refused.</summary>
public sealed class SetLegalEntityTimeZoneValidator : AbstractValidator<SetLegalEntityTimeZoneCommand>
{
    public const string FieldMissingMessage = "The request must name timeZoneId; only an explicit null removes the zone.";
    public const string TooLongMessage = "A time zone id is at most 64 characters.";
    public const string MalformedMessage =
        "A time zone id is letters, digits, '_', '+' and '-', in parts separated by one '/', as in Europe/Madrid.";
    public const string UnknownZoneMessage = "The time zone must be an IANA zone name this server knows.";

    private static readonly Regex NameShape =
        new(@"\A[A-Za-z0-9_+\-]+(/[A-Za-z0-9_+\-]+)*\z", RegexOptions.CultureInvariant);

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
            // Before any lookup: the runtime reads files by name, so a path-shaped value never reaches it.
            .Must(HasZoneNameShape)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage(MalformedMessage)
            .Must(IsIanaZoneName)
            .WithErrorCode(TimeEntryReasonCodes.TimeZoneInvalid)
            .WithMessage(UnknownZoneMessage)
            .When(x => x.Request.TimeZoneId is not null);
    }

    private static bool HasZoneNameShape(string? id) => id is not null && NameShape.IsMatch(id);

    private static bool IsIanaZoneName(string? id)
        => id is not null
           && !IsNotAPlaceName(id)
           && TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone)
           && zone.HasIanaId
           // Once a zone has been read the runtime also "finds" it in any letter case, and keeps the id it read first.
           && string.Equals(zone.Id, id, StringComparison.Ordinal);

    /// <summary>
    /// What the runtime finds and is no place: the server's own zone, the rules template, the two parallel copies of the
    /// database, and tzdata's "Factory" placeholder. Measured on Linux: with these, the shape and the exact-id rule, what
    /// is accepted is the zone and link names tzdata declares, without Factory.
    /// </summary>
    private static bool IsNotAPlaceName(string id)
        => id is "localtime" or "posixrules" or "Factory"
           || id.StartsWith("posix/", StringComparison.Ordinal)
           || id.StartsWith("right/", StringComparison.Ordinal);
}
