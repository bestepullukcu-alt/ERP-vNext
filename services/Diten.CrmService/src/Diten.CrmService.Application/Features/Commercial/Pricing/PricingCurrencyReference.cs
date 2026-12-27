using Diten.CrmService.Application.Common.ReferenceValidation;

namespace Diten.CrmService.Application.Features.Commercial.Pricing;

/// <summary>
/// PL-CUR (sahip isteği 2026-12-18) — the currency of a price list head, a price list upload head and an FX rate pair is a
/// code PUBLISHED and active in the global Business Reference Data set <see cref="CurrencySet"/> (ISO 4217 with minor units;
/// MOD-0048), checked AFTER the static shape check (<see cref="PricingCommon.IsCurrency"/>) and before anything is written.
/// <para>InvalidValue → 400 <see cref="PricingErrors.Invalid"/>; the set unpublished or unreadable (SetMissing) → 503
/// <see cref="PricingErrors.ReferenceUnavailable"/>: fail-closed, nothing is written. The set is never seeded or copied here;
/// <c>base-currency</c> is NOT this set (it lacks UZS / KZT). Existing records, the evaluation and the read endpoints are not
/// re-checked.</para>
/// </summary>
public static class PricingCurrencyReference
{
    /// <summary>The BRD set of the currencies (on the Platform consumable-sets list — the CRM drift guard holds it there).</summary>
    public const string CurrencySet = "currency-minor-units";

    public const string NotPublishedMessage = "The currency is not a published ISO 4217 code.";

    public const string UnavailableMessage = "The currency reference data cannot be read. Nothing was changed.";

    /// <summary>
    /// The first refusal of <paramref name="currencies"/> (each normalized; blanks skipped — the static check has already
    /// required them where they are required), as (code, message, status, the refused value); null = every code is published and active.
    /// Each distinct code is asked once.
    /// </summary>
    public static async Task<(string Code, string Message, int Status, string Value)?> CheckAsync(IReferenceDataValidator references,
        IEnumerable<string?> currencies, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(references);
        foreach (var code in currencies.Select(PricingCommon.NormalizeCurrency).Where(c => c.Length > 0).Distinct(StringComparer.Ordinal))
        {
            var result = await references.ValidateAsync(CurrencySet, code, ct);
            switch (result.Status)
            {
                case ReferenceValidationStatus.Valid:
                    continue;
                case ReferenceValidationStatus.InvalidValue:
                    return (PricingErrors.Invalid, NotPublishedMessage, 400, code);
                default:
                    return (PricingErrors.ReferenceUnavailable, UnavailableMessage, 503, code);
            }
        }

        return null;
    }
}
