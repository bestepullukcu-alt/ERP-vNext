using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;

/// <summary>
/// WP-VW-W6 W6-BE-b — MOD-0156 §4.1.2 / §4.6.1: the list in force for (legal entity, country) on a day — one list read
/// and one item read for the whole SKU set (§8). No list in force → <c>quantity</c> mode; a SKU that is not in the list (or
/// has no price in the tier) comes back <c>Found = false</c>.
/// <para>MOD-0156-FU04 §4.3 — with seller candidates the ONE list of a distributor or depot instead (<see cref="SelectSellerList"/>);
/// our company's list is not read then.</para>
/// </summary>
public sealed class PriceResolver : IPriceResolver
{
    private readonly IPriceListRepository _lists;
    private readonly IPriceListItemRepository _items;

    public PriceResolver(IPriceListRepository lists, IPriceListItemRepository items)
    {
        _lists = lists;
        _items = items;
    }

    public async Task<PriceResolution> ResolveAsync(Guid tenantId, Guid legalEntityId, string countryCode, DateOnly asOf, string tier,
        IReadOnlyCollection<Guid> skuIds, CancellationToken cancellationToken = default,
        IReadOnlyList<SellerCandidate>? sellerCandidates = null)
    {
        var (list, items) = await ReadAsync(tenantId, legalEntityId, countryCode, asOf, skuIds, sellerCandidates, cancellationToken);
        var effectiveTier = PriceTiers.All.Contains(tier, StringComparer.Ordinal) ? tier : PriceTiers.PharmacistPurchase;
        if (list is null)
        {
            return new PriceResolution(PricingModes.Quantity, null,
                skuIds.Distinct().Select(id => new ResolvedPriceItem(id, null, null, false)).ToList());
        }

        var bySku = items.GroupBy(i => i.SkuId).ToDictionary(g => g.Key, g => g.First());
        return new PriceResolution(PricingModes.Priced, Ref(list, asOf),
            skuIds.Distinct().Select(id => bySku.TryGetValue(id, out var item) && item.PriceOf(effectiveTier) is { } price
                ? new ResolvedPriceItem(id, price, item.VatRate, true)
                : new ResolvedPriceItem(id, null, null, false)).ToList());
    }

    /// <summary>The list to use and its items of these SKUs (the evaluator shares the read).</summary>
    internal async Task<(PriceList? List, IReadOnlyList<PriceListItem> Items)> ReadAsync(Guid tenantId, Guid legalEntityId,
        string countryCode, DateOnly asOf, IReadOnlyCollection<Guid> skuIds, IReadOnlyList<SellerCandidate>? sellerCandidates,
        CancellationToken cancellationToken)
    {
        var country = (countryCode ?? string.Empty).Trim().ToUpperInvariant();
        var published = (sellerCandidates is null
                ? await _lists.ListPublishedAsync(tenantId, legalEntityId, country, sellerAccountId: null, cancellationToken)
                : await _lists.ListPublishedForAsync(tenantId,
                    sellerCandidates.Select(c => (legalEntityId, country, (Guid?)c.AccountId)).Distinct().ToList(), cancellationToken))
            .Where(l => l.TenantId == tenantId).ToList();
        var list = sellerCandidates is null
            ? PricingCommon.InForceOn(published, asOf)
            : SelectSellerList(published, sellerCandidates, asOf);
        if (list is null)
        {
            return (null, Array.Empty<PriceListItem>());
        }

        var items = skuIds.Count == 0
            ? Array.Empty<PriceListItem>()
            : await _items.ListBySkusAsync(tenantId, list.Id, skuIds.Distinct().ToList(), cancellationToken);
        return (list, items.Where(i => i.TenantId == tenantId && !i.IsDeleted).ToList());
    }

    /// <summary>
    /// The ONE list of an order that a distributor sells (§4.3): the first candidate whose last list has not expired; else the first
    /// one with an expired last list; else — no candidate ever had a started list — the main distributor's last list, expired or not.
    /// A list published for another distributor than today's is dropped BEFORE the choice: afterwards it would hide the list of the
    /// new distributor of a depot that moved.
    /// </summary>
    private static PriceList? SelectSellerList(IReadOnlyCollection<PriceList> published, IReadOnlyList<SellerCandidate> candidates, DateOnly day)
    {
        PriceList? LastOf(SellerCandidate candidate) => PricingCommon.LastValidOn(
            published.Where(l => l.SellerAccountId == candidate.AccountId && l.DistributorAccountId == candidate.DistributorAccountId), day);

        var own = candidates.Where(c => !c.Fallback).Select(LastOf).OfType<PriceList>().ToList();
        return own.FirstOrDefault(l => !IsExpired(l, day))
               ?? own.FirstOrDefault()
               ?? candidates.Where(c => c.Fallback).Select(LastOf).OfType<PriceList>().FirstOrDefault();
    }

    private static bool IsExpired(PriceList list, DateOnly day) => list.ValidTo is { } end && end < day;

    public static PriceListRef Ref(PriceList list, DateOnly asOf) => new(list.Id, list.ListVersion, list.Name, list.Kind, list.Currency,
        list.ValidFrom, list.SellerAccountId, list.SellerAccountName, list.ValidTo, IsExpired(list, asOf));
}
