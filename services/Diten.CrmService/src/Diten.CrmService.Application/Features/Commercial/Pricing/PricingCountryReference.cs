using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.Contact;

namespace Diten.CrmService.Application.Features.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 §8, §12 — the destination country of a new rule is a code published and active in the BRD set <see cref="CountrySet"/>,
/// the set the accounts use (never <c>COUNTRY_CODES</c>). Not published → 400 <see cref="PricingErrors.DestinationInvalid"/>; the set
/// unpublished or unreadable → 503 <see cref="PricingErrors.ReferenceUnavailable"/>. Existing rules, the evaluation and the trial are not checked.
/// </summary>
public static class PricingCountryReference
{
    public const string CountrySet = ContactReferenceValidation.CountrySet;

    public const string NotPublishedMessage = "The destination country is not a published country code.";

    public const string UnavailableMessage = "The country reference data cannot be read. Nothing was changed.";

    /// <summary>The refusal of a normalized code as (code, message, status); null = published and active.</summary>
    public static async Task<(string Code, string Message, int Status)?> CheckAsync(IReferenceDataValidator references, string countryCode, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(references);
        return (await references.ValidateAsync(CountrySet, countryCode, ct)).Status switch
        {
            ReferenceValidationStatus.Valid => null,
            ReferenceValidationStatus.InvalidValue => (PricingErrors.DestinationInvalid, NotPublishedMessage, 400),
            _ => (PricingErrors.ReferenceUnavailable, UnavailableMessage, 503)
        };
    }
}
