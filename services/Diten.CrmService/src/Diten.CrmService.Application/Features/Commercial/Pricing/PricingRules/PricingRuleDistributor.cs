using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using AccountEntity = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;

/// <summary>MOD-0156-FU03 §4.1 — the distributor a rule (or a trial) names: an account whose seller, by the shared
/// <see cref="SellerResolver"/>, is itself. A depot is refused: an order records its distributor, so the rule would never apply.</summary>
public static class PricingRuleDistributor
{
    public static async Task<(AccountEntity? Distributor, Response<T>? Refusal)> CheckAsync<T>(SellerResolver sellers, Guid tenantId, Guid accountId,
        CancellationToken ct)
    {
        var seller = await sellers.ResolveAsync(tenantId, accountId, ct);
        if (seller.Outcome == SellerResolutionOutcome.Unavailable)
        {
            return (null, PricingCommon.AccountsUnavailable<T>());
        }

        return seller.IsFound && seller.DistributorAccountId == accountId
            ? (seller.Distributor, null)
            : (null, Invalid<T>());
    }

    public static Response<T> Invalid<T>()
        => PricingCommon.Fail<T>(PricingErrors.DistributorInvalid,
            "The distributor is not a distributor or wholesaler account that sells in its own name (a depot is not accepted).", 400);
}
