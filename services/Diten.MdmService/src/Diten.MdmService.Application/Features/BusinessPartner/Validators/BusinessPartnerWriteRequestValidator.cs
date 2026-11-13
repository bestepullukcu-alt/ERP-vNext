using System.Text.RegularExpressions;
using Diten.MdmService.Domain.Enums;
using FluentValidation;

namespace Diten.MdmService.Application.Features.BusinessPartner.Validators;

// §12 field rules of the fields create and update share. Uniqueness, the inactive state and the version are business
// rules and stay in the handlers. Every rule's message is "CODE: what the rule is" (BusinessPartnerRefusal.Rule) — the
// code is what the controller sends in errorCodes; the text is technical English and never contains the rejected value.
public sealed class BusinessPartnerWriteRequestValidator : AbstractValidator<BusinessPartnerWriteRequest>
{
    public const int MaxContacts = 10;

    private static readonly Regex TaxNumberShape = new("^[A-Za-z0-9-]+$", RegexOptions.CultureInvariant);
    private static readonly Regex CountryShape = new("^[A-Z]{2}$", RegexOptions.CultureInvariant);
    private static readonly Regex PostalShape = new("^[A-Za-z0-9 -]+$", RegexOptions.CultureInvariant);
    private static readonly Regex PhoneShape = new(@"^\+?[0-9 ()-]{5,32}$", RegexOptions.CultureInvariant);
    private static readonly Regex EmailShape = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant);

    public BusinessPartnerWriteRequestValidator()
    {
        RuleFor(x => x.LegalName)
            .Must(x => Length(x) is >= 2 and <= 200).WithMessage(Invalid("LegalName must be 2 to 200 characters."));
        RuleFor(x => x.ShortName)
            .Must(x => Length(x) is >= 2 and <= 60).WithMessage(Invalid("ShortName must be 2 to 60 characters."));
        RuleFor(x => x.TaxNumber)
            .Must(x => string.IsNullOrWhiteSpace(x) || (x.Trim().Length <= 30 && TaxNumberShape.IsMatch(x.Trim())))
            .WithMessage(Invalid("TaxNumber must be 1 to 30 letters, digits or hyphens."));

        RuleFor(x => x.Address).NotNull().WithMessage(Invalid("Address is required."));
        When(x => x.Address is not null, () =>
        {
            RuleFor(x => x.Address!.CountryCode)
                .Must(x => x is not null && CountryShape.IsMatch(x))
                .WithMessage(Invalid("Address.CountryCode must be two upper-case letters."));
            RuleFor(x => x.Address!.City)
                .Must(x => Length(x) is >= 1 and <= 100).WithMessage(Invalid("Address.City must be 1 to 100 characters."));
            RuleFor(x => x.Address!.District)
                .Must(x => Length(x) <= 100).WithMessage(Invalid("Address.District must be at most 100 characters."));
            RuleFor(x => x.Address!.AddressLine)
                .Must(x => Length(x) <= 300).WithMessage(Invalid("Address.AddressLine must be at most 300 characters."));
            RuleFor(x => x.Address!.PostalCode)
                .Must(x => string.IsNullOrWhiteSpace(x) || (x.Trim().Length <= 20 && PostalShape.IsMatch(x.Trim())))
                .WithMessage(Invalid("Address.PostalCode must be at most 20 letters, digits, spaces or hyphens."));
        });

        RuleFor(x => x.Contacts)
            .Must(x => x is null || x.Count <= MaxContacts)
            .WithMessage(Contact($"Contacts must hold at most {MaxContacts} contacts."));
        RuleForEach(x => x.Contacts).ChildRules(contact =>
        {
            contact.RuleFor(x => x.Type)
                .Must(x => x is not null && Enum.GetNames<BusinessPartnerContactType>().Contains(x.Trim(), StringComparer.Ordinal))
                .WithMessage(Contact("Contact.Type is not a defined contact type."));
            contact.RuleFor(x => x.Name)
                .Must(x => Length(x) is >= 2 and <= 120).WithMessage(Contact("Contact.Name must be 2 to 120 characters."));
            contact.RuleFor(x => x.Email)
                .Must(x => string.IsNullOrWhiteSpace(x) || (x.Trim().Length <= 256 && EmailShape.IsMatch(x.Trim())))
                .WithMessage(Contact("Contact.Email must be an email address of at most 256 characters."));
            contact.RuleFor(x => x.Phone)
                .Must(x => string.IsNullOrWhiteSpace(x) || PhoneShape.IsMatch(x.Trim()))
                .WithMessage(Contact("Contact.Phone must be 5 to 32 digits, spaces, parentheses or hyphens, with an optional leading plus."));
            // §4.2 — a contact nobody can reach is not a contact.
            contact.RuleFor(x => x)
                .Must(x => !string.IsNullOrWhiteSpace(x.Email) || !string.IsNullOrWhiteSpace(x.Phone))
                .WithMessage(Contact("Contact needs an email or a phone."));
        });
    }

    private static int Length(string? value) => value?.Trim().Length ?? 0;

    private static string Invalid(string detail) => BusinessPartnerRefusal.Rule(BusinessPartnerErrorCodes.ValidationFailed, detail);

    private static string Contact(string detail) => BusinessPartnerRefusal.Rule(BusinessPartnerErrorCodes.ContactInvalid, detail);
}
