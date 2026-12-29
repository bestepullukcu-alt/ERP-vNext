using System.Globalization;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Repositories.Commercial;
using AccountCountryCodes = Diten.CrmService.Application.Features.Account.Visibility.CountryCodes;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;

/// <summary>
/// MOD-0156-FU04 §4.2 — the currency a new list of an account opens with: the owner's last valid list, its distributor's, the
/// currency of the owner's country, else none. Only lists published for today's distributor count; a currency that is not active
/// in the reference set is skipped. A proposal only: the list stores what the person chooses.
/// </summary>
public sealed class PriceListCurrencyDefault
{
    private readonly IPriceListRepository _lists;
    private readonly SellerResolver _sellers;
    private readonly IReferenceDataValidator _references;
    private readonly TimeProvider _clock;

    public PriceListCurrencyDefault(IPriceListRepository lists, SellerResolver sellers, IReferenceDataValidator references, TimeProvider? clock = null)
    {
        _lists = lists;
        _sellers = sellers;
        _references = references;
        _clock = clock ?? TimeProvider.System;
    }

    /// <summary>The proposed currency (null = none). Without a legal entity no list can be looked up: only the country is asked.</summary>
    public async Task<Response<string?>> FindAsync(Guid tenantId, Guid? legalEntityId, Guid sellerAccountId, CancellationToken ct)
    {
        var seller = await _sellers.ResolveAsync(tenantId, sellerAccountId, ct);
        if (seller.Outcome == SellerResolutionOutcome.Unavailable)
        {
            return PricingCommon.AccountsUnavailable<string?>();
        }

        if (seller.DistributorAccountId is not { } distributorId)
        {
            return PricingCommon.Fail<string?>(PricingErrors.PriceListSellerInvalid, "The owner of the list is not a usable distributor or depot account.", 400);
        }

        var today = PricingCommon.Today(_clock);
        var candidates = new List<string?>();
        if (legalEntityId is { } company && company != Guid.Empty)
        {
            foreach (var owner in new[] { sellerAccountId, distributorId }.Distinct())
            {
                var published = await _lists.ListPublishedAsync(tenantId, company, string.Empty, owner, ct);
                candidates.Add(PricingCommon.LastValidOn(published.Where(l => l.DistributorAccountId == distributorId), today)?.Currency);
            }
        }

        candidates.Add(CurrencyOfCountry(AccountCountryCodes.Normalize(seller.Account!.CountryRef)));
        foreach (var candidate in candidates.Where(c => !string.IsNullOrEmpty(c)).Distinct(StringComparer.Ordinal))
        {
            var refusal = await PricingCurrencyReference.CheckAsync(_references, [candidate], ct);
            if (refusal is null)
            {
                return Response<string?>.Success(candidate);
            }

            if (refusal.Value.Code == PricingErrors.ReferenceUnavailable)
            {
                return PricingCommon.Fail<string?>(refusal.Value.Code, refusal.Value.Message, refusal.Value.Status);
            }
        }

        return Response<string?>.Success(null);
    }

    private static string? CurrencyOfCountry(string? countryCode)
    {
        if (countryCode is null)
        {
            return null;
        }

        try
        {
            return new RegionInfo(countryCode).ISOCurrencySymbol;
        }
        catch (ArgumentException)
        {
            return null; // two letters that name no country
        }
    }
}
