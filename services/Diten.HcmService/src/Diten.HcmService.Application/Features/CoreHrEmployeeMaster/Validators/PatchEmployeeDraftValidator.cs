using System.Text.RegularExpressions;
using Diten.HcmService.Application.Common.Serialization;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

/// <summary>
/// Form and length only: an empty field is accepted, and which fields are required or how the dates relate is checked when the
/// request is submitted. The messages are fixed texts, they never repeat what was entered.
/// </summary>
public sealed partial class PatchEmployeeDraftValidator : AbstractValidator<PatchEmployeeDraftCommand>
{
    private const int NameLength = 100;
    private const int EmailLength = 256;
    private const int PhoneLength = 32;

    public PatchEmployeeDraftValidator()
    {
        RuleFor(x => x.DraftSessionId)
            .NotEmpty();

        RuleFor(x => x.IfMatch)
            .NotEmpty()
            .WithMessage("If-Match header is required.");

        RuleFor(x => x.Request).Must(FreeText.IsPlain).WithMessage(FreeText.Message);

        RuleFor(x => x.Request.IdempotencyKey)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Request.LegalFirstName).Must(HasNameLength).WithMessage("First name must be at most 100 characters.");
        RuleFor(x => x.Request.LegalMiddleName).Must(HasNameLength).WithMessage("Middle name must be at most 100 characters.");
        RuleFor(x => x.Request.LegalLastName).Must(HasNameLength).WithMessage("Last name must be at most 100 characters.");

        RuleFor(x => x.Request.LegalFirstName).Must(HasNameCharacters).WithMessage(FreeText.NameMessage);
        RuleFor(x => x.Request.LegalMiddleName).Must(HasNameCharacters).WithMessage(FreeText.NameMessage);
        RuleFor(x => x.Request.LegalLastName).Must(HasNameCharacters).WithMessage(FreeText.NameMessage);

        RuleFor(x => x.Request.WorkEmail).Must(IsEmail).WithMessage("Work email must be a valid email address of at most 256 characters.");
        RuleFor(x => x.Request.PersonalEmail).Must(IsEmail).WithMessage("Personal email must be a valid email address of at most 256 characters.");
        RuleFor(x => x.Request.MobilePhone)
            .Must(sent => Text(sent) is not { } phone || (phone.Length <= PhoneLength && PhoneCharacters().IsMatch(phone)))
            .WithMessage("Mobile phone must be at most 32 characters: digits, spaces and + - ( ).");

        RuleFor(x => x.Request.WorkerType)
            .Must(sent => IsOneOf(sent, EmployeeDraftCodes.WorkerTypes))
            .WithMessage("Worker type is not an accepted value.");
        RuleFor(x => x.Request.ContractType)
            .Must(sent => IsOneOf(sent, EmployeeDraftCodes.ContractTypes))
            .WithMessage("Contract type is not an accepted value.");
        RuleFor(x => x.Request.WorkMode)
            .Must(sent => IsOneOf(sent, EmployeeDraftCodes.WorkModes))
            .WithMessage("Work mode is not an accepted value.");
    }

    private static bool HasNameLength(PatchField<string> sent) => Text(sent) is not { Length: > NameLength };

    private static bool HasNameCharacters(PatchField<string> sent) => FreeText.IsName(sent.Value);

    private static bool IsEmail(PatchField<string> sent)
        => Text(sent) is not { } email || (sent.Value!.Length <= EmailLength && EmailForm().IsMatch(email));

    private static bool IsOneOf(PatchField<string> sent, IReadOnlyList<string> accepted)
        => Text(sent) is not { } code || accepted.Contains(code, StringComparer.Ordinal);

    /// <summary>What was sent, trimmed; nothing when the field was not sent or is blank.</summary>
    private static string? Text(PatchField<string> sent)
        => sent.IsSet && !string.IsNullOrWhiteSpace(sent.Value) ? sent.Value.Trim() : null;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex EmailForm();

    [GeneratedRegex(@"^[0-9 +\-()]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex PhoneCharacters();
}
