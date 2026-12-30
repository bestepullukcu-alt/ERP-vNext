using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Domain.Entities.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders;

// MOD-0168-FU02 §4.2 — whose price list an order is priced from.

/// <summary>What a client says about the price of the order it shows (context and preview).</summary>
public static class PreOrderPriceStates
{
    public const string InForce = "in-force";
    /// <summary>The distributor's last list is used though its last day has passed. Information, never a refusal.</summary>
    public const string Expired = "expired";
    /// <summary>No list at all: quantities only.</summary>
    public const string None = "none";
    /// <summary>The tenant prices from the distributor's list and no depot is chosen yet.</summary>
    public const string DepotRequired = "depot-required";
}

/// <summary>The ONE server gate of choosing <c>seller-list</c>. It stops only a NEW choice: a tenant that has it keeps its prices, saves its
/// other settings and goes back to <c>own-list</c> whenever it wants.</summary>
public interface IPreOrderPriceSourceSettings
{
    bool SellerListSelectionEnabled { get; }
}

/// <summary>Who sells through an order's depot, read once with the lists the order may use.</summary>
/// <param name="Candidates">Null when the tenant does not price from the distributor's list: nobody asked for them.</param>
/// <param name="MainDistributorCountryCode">The country of the main distributor among the candidates, as its account carries it.</param>
public sealed record PreOrderSellingSide(PreOrderDistributor Distributor, string? DepotCountryCode, IReadOnlyList<SellerCandidate>? Candidates = null,
    string? MainDistributorCountryCode = null);

/// <summary>
/// From whose list and at which tier an order is priced. Built in ONE place for the draft, the copy, the context, the preview and the
/// submission, so that they cannot disagree. <see cref="Candidates"/> null = our company's list (the evaluation of today); empty = a
/// distributor's list is wanted and there is none to look for: quantities only, never our company's list.
/// </summary>
public sealed record PreOrderPriceBasis
{
    private PreOrderPriceBasis(string source, string tier, IReadOnlyList<SellerCandidate>? candidates, bool depotRequired, string? mainCountry)
    {
        Source = source;
        Tier = tier;
        Candidates = candidates;
        _depotRequired = depotRequired;
        _mainCountry = mainCountry;
    }

    private readonly bool _depotRequired;
    private readonly string? _mainCountry;

    public string Source { get; }
    public string Tier { get; }
    public IReadOnlyList<SellerCandidate>? Candidates { get; }

    public bool FromSeller => Source == PreOrderPriceSources.SellerList;

    /// <param name="companyCountry">Our company's country: the tier of our own list.</param>
    /// <param name="side">Who sells through the depot, read with <see cref="PreOrderPriceSources.Of"/> of the same settings; null = no depot.</param>
    public static PreOrderPriceBasis Of(PreOrderSettings settings, string companyCountry, PreOrderSellingSide? side)
        => PreOrderPriceSources.Of(settings) == PreOrderPriceSources.SellerList
            ? new PreOrderPriceBasis(PreOrderPriceSources.SellerList, PreOrderContext.TierFor(settings, side?.DepotCountryCode ?? companyCountry),
                side?.Candidates ?? Array.Empty<SellerCandidate>(), side is null, side?.MainDistributorCountryCode)
            : new PreOrderPriceBasis(PreOrderPriceSources.OwnList, PreOrderContext.TierFor(settings, companyCountry), null, false, null);

    public string StateOf(PriceListRef? list)
        => _depotRequired ? PreOrderPriceStates.DepotRequired
            : list is null ? PreOrderPriceStates.None
            : list.Expired ? PreOrderPriceStates.Expired
            : PreOrderPriceStates.InForce;

    /// <summary>The list is the main distributor's: neither the depot nor its distributor ever had one.</summary>
    public bool IsMainDistributors(PriceListRef? list)
        => FromSeller && list?.SellerAccountId is { } owner && !Candidates!.Any(c => !c.Fallback && c.AccountId == owner);

    /// <summary>The main distributor's list, and it is not known to be of one of the rep's countries: who it is stays inside (owner decision,
    /// question 26).</summary>
    private bool HidesOwner(PriceListRef? list, PreOrderRepScope? scope)
        => IsMainDistributors(list) && !PreOrderCountryRule.IsOwnCountry(scope?.Countries ?? Array.Empty<string>(), _mainCountry);

    /// <summary>The list as the rep may read it. Its name is free text and may be the owner's: hidden with it, empty and not null.</summary>
    public PriceListRef? ForRep(PriceListRef? list, PreOrderRepScope? scope)
        => HidesOwner(list, scope) ? list! with { Name = string.Empty, SellerAccountId = null, SellerAccountName = null } : list;

    /// <summary>What the submission keeps of the list; an order priced from our own list keeps what it always did.</summary>
    public PreOrderPriceSnapshot? Snapshot(PriceListRef? list, PreOrderRepScope scope)
    {
        if (list is null)
        {
            return null;
        }

        var snapshot = new PreOrderPriceSnapshot
        {
            PriceListId = list.Id, PriceListVersion = list.Version, Name = list.Name, Kind = list.Kind, ValidFrom = list.ValidFrom, Tier = Tier
        };
        if (FromSeller)
        {
            snapshot.SellerAccountId = list.SellerAccountId;
            snapshot.SellerAccountName = list.SellerAccountName;
            snapshot.ValidTo = list.ValidTo;
            snapshot.Expired = list.Expired;
            snapshot.MainDistributorList = IsMainDistributors(list) ? true : null;
            snapshot.SellerHidden = HidesOwner(list, scope) ? true : null;
        }

        return snapshot;
    }
}
