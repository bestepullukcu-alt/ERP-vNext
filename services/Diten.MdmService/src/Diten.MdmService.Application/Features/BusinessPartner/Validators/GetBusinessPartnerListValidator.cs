using System.Text.RegularExpressions;
using Diten.MdmService.Application.Features.BusinessPartner.Queries;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Rules;
using FluentValidation;

namespace Diten.MdmService.Application.Features.BusinessPartner.Validators;

// BUSINESS-PARTNER-READ §2.1 — the list's parameters. The export applies the same validator to its filter, so the file
// refuses exactly what the screen's list refuses.
public sealed class GetBusinessPartnerListValidator : AbstractValidator<GetBusinessPartnerListQuery>
{
    private static readonly Regex CountryShape = new("^[A-Z]{2}$", RegexOptions.CultureInvariant);

    public GetBusinessPartnerListValidator()
    {
        // An unknown role is a 400, never a silent empty list (§4.5).
        RuleFor(x => x.Role)
            .Must(role => string.IsNullOrEmpty(role) || BusinessPartnerRoleRules.IsDefined(role))
            .WithMessage(Rule(BusinessPartnerErrorCodes.RoleUnknown));
        RuleFor(x => x.Status)
            .Must(status => string.IsNullOrEmpty(status)
                            || Enum.GetNames<BusinessPartnerStatus>().Contains(status, StringComparer.Ordinal))
            .WithMessage(Rule(BusinessPartnerErrorCodes.StatusUnknown));
        RuleFor(x => x.Search)
            .Must(search => search is null || search.Length <= GetBusinessPartnerListQuery.MaxSearchLength)
            .WithMessage(Invalid($"search must be at most {GetBusinessPartnerListQuery.MaxSearchLength} characters."));
        RuleFor(x => x.CountryCode)
            .Must(country => string.IsNullOrEmpty(country) || CountryShape.IsMatch(country))
            .WithMessage(Invalid("countryCode must be two upper-case letters."));
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage(Invalid("page must be 1 or greater."));
        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, GetBusinessPartnerListQuery.MaxPageSize)
            .WithMessage(Invalid($"pageSize must be between 1 and {GetBusinessPartnerListQuery.MaxPageSize}."));
        RuleFor(x => x.OrderBy)
            .Must(orderBy => BusinessPartnerListSort.TryResolve(orderBy, out _))
            .WithMessage(Invalid("orderBy is not a sortable business partner field."));
        RuleFor(x => x.OrderDir)
            .Must(BusinessPartnerListSort.IsDirection)
            .WithMessage(Invalid("orderDir must be asc or desc."));
    }

    private static string Rule(string code) => BusinessPartnerRefusal.Rule(code, BusinessPartnerErrorCodes.Describe(code));

    private static string Invalid(string detail) => BusinessPartnerRefusal.Rule(BusinessPartnerErrorCodes.ValidationFailed, detail);
}
