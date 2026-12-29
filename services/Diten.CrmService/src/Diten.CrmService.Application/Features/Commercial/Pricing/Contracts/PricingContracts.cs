using Diten.CrmService.Domain.Entities.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;

// WP-VW-W6 W6-BE-b — MOD-0156 §4.6.1: the in-process surface MOD-0168 (Order Capture) consumes. Pure reads: no write, no
// side effect, no permission check (the calling endpoint guards itself, §14). A change of these signatures is a change of
// BOTH packs (MOD-0156 §4.6.1 and MOD-0168 §4.2) — never one side alone.

/// <summary>The price mode (K-O4, K-W10 f): <c>priced</c> when a list is in force for the (legal entity, country) on the
/// day — with seller candidates, when one of them has a usable list (MOD-0156-FU04) — else
/// <c>quantity</c> (no price, no VAT, no discount; MF and quantity rules only).</summary>
public static class PricingModes
{
    public const string Priced = "priced";
    public const string Quantity = "quantity";
}

/// <summary>The outcome of a line / an order (§4.6.2): the worst finding; <c>ok</c> without one.</summary>
public static class PricingOutcomes
{
    public const string Ok = "ok";
    public const string Soft = "soft";
    public const string Hard = "hard";

    public static readonly IReadOnlyList<string> All = new[] { Ok, Soft, Hard };

    public static string Worst(string a, string b) => Rank(a) >= Rank(b) ? a : b;

    public static int Rank(string outcome) => outcome switch
    {
        Hard => 2,
        Soft => 1,
        _ => 0
    };
}

public static class PricingFindingSeverities
{
    public const string Soft = "soft";
    public const string Hard = "hard";
}

/// <param name="SellerAccountId">MOD-0156-FU04 — the distributor / depot account that owns the list; null = our company's list.</param>
/// <param name="ValidTo">The list's own last day; null = open.</param>
/// <param name="Expired">The own last day has passed; the list is used because its owner has no newer one. Information, never a
/// finding.</param>
public sealed record PriceListRef(Guid Id, int Version, string Name, string Kind, string Currency, DateOnly ValidFrom,
    Guid? SellerAccountId = null, string? SellerAccountName = null, DateOnly? ValidTo = null, bool Expired = false);

/// <summary>MOD-0156-FU04 §4.3 — an account whose price list an order may use; built by <see cref="Sellers.SellerResolver"/>.</summary>
/// <param name="DistributorAccountId">Who sells through the account TODAY: a list published for another distributor is not used.</param>
/// <param name="Fallback">The main distributor: asked only when no other candidate ever had a started list.</param>
public sealed record SellerCandidate(Guid AccountId, Guid DistributorAccountId, bool Fallback = false)
{
    /// <summary>MOD-0156-FU03 §4.2 — the main distributor whose rules come after the seller's own, as a rule names it: who sells through
    /// the linked account. Null = none. No candidates mean nothing when the accounts could not be read: the caller looks at the outcome
    /// first.</summary>
    public static Guid? MainDistributorOf(IEnumerable<SellerCandidate> candidates) => candidates.FirstOrDefault(c => c.Fallback)?.DistributorAccountId;
}

public sealed record ResolvedPriceItem(Guid SkuId, decimal? UnitPrice, decimal? VatRate, bool Found);

public sealed record PriceResolution(string Mode, PriceListRef? PriceList, IReadOnlyList<ResolvedPriceItem> Items);

/// <summary>Which list is in force for the (legal entity, country) on <c>asOf</c>, and the tier price of each SKU in it.
/// <c>sellerCandidates</c>: see <see cref="EvaluationRequest"/>.</summary>
public interface IPriceResolver
{
    Task<PriceResolution> ResolveAsync(Guid tenantId, Guid legalEntityId, string countryCode, DateOnly asOf, string tier,
        IReadOnlyCollection<Guid> skuIds, CancellationToken cancellationToken = default,
        IReadOnlyList<SellerCandidate>? sellerCandidates = null);
}

public sealed record MfInput(int Buy, int Free);

public sealed record EvaluationLine(int LineNo, Guid SkuId, int Quantity, MfInput? Mf = null, decimal? DiscountPct = null);

/// <param name="CountryCode">The country of the price list (our company's), never the destination.</param>
/// <param name="DestinationCountryCode">MOD-0156-FU03 — the country the goods go to; null = only rules without a country apply.</param>
/// <param name="DistributorAccountId">MOD-0156-FU03 — the selling distributor (not the depot); null = only rules without one apply.</param>
/// <param name="DestinationUnknown">MOD-0156-FU03 §4.3 — the pharmacy was read and its country is blank or not recognized. Never set
/// because a country is merely missing from the request (a preview without a pharmacy, a trial without a country).</param>
/// <param name="SellerCandidates">MOD-0156-FU04 — the accounts whose lists may price the order, in order. Null = our company's list;
/// empty = no distributor list (quantity mode), never our company's.</param>
/// <param name="MainDistributorAccountId">MOD-0156-FU03 §4.2 — the main distributor of a selling sub-distributor: its rules come after
/// the seller's own and before the rules without a distributor. Null = none.</param>
public sealed record EvaluationRequest(
    Guid TenantId, Guid LegalEntityId, string CountryCode, DateOnly AsOf, string Tier, string? PharmacySegmentCode,
    IReadOnlyList<EvaluationLine> Lines, string? DestinationCountryCode = null, Guid? DistributorAccountId = null,
    bool DestinationUnknown = false, IReadOnlyList<SellerCandidate>? SellerCandidates = null, Guid? MainDistributorAccountId = null);

/// <summary>A reason CODE with its parameters (§4.6.3) — never a sentence: the client words it in seven languages.</summary>
public sealed record PricingFinding(string Code, string Severity, IReadOnlyDictionary<string, object?> Params);

/// <param name="CostBearer">MOD-0156-FU03 §4.2.1 — information only: no amount, finding or fingerprint depends on it. Never sent to
/// the representative or to mobile (§8).</param>
public sealed record AppliedRuleRef(Guid RuleKey, int RuleVersion, int Specificity, string CostBearer = PricingCostBearers.OwnCompany);

public sealed record EvaluatedLine(
    int LineNo, Guid SkuId, string Outcome, decimal? UnitPrice, decimal? VatRate, decimal? NetAmount, decimal? VatAmount,
    int FreeQuantity, decimal? MfRatioPct, decimal? CombinedDiscountPct, IReadOnlyList<PricingFinding> Findings, AppliedRuleRef? Rule);

/// <summary><see cref="ListSubtotal"/> = Σ quantity × list unit price (VAT excluded); <see cref="DiscountAmount"/> = list
/// subtotal − net (W6-FIX-c, V-3).</summary>
public sealed record EvaluationTotals(decimal Net, decimal Vat, decimal Gross, decimal EffectiveDiscountPct, decimal ListSubtotal, decimal DiscountAmount);

/// <summary>
/// WP-VW-W6 W6-FIX-c — MOD-0156's completion of the totals of an order evaluated before the list subtotal existed: the same
/// arithmetic the evaluator uses (<see cref="Evaluation.PricingMath"/>), over the order's stored lines and net. The read side
/// of MOD-0168 asks here; it keeps no copy (AC-PRICE-2).
/// </summary>
public static class PricingTotals
{
    public static (decimal ListSubtotal, decimal DiscountAmount) ListAndDiscount(IEnumerable<(int Quantity, decimal? UnitPrice)> lines, decimal net,
        string? currency)
    {
        var subtotal = Evaluation.PricingMath.ListSubtotal(lines, currency);
        return (subtotal, Evaluation.PricingMath.DiscountAmount(subtotal, net, currency));
    }
}

public sealed record EvaluationResult(
    string Mode, string? Currency, PriceListRef? PriceList, string Outcome, IReadOnlyList<EvaluatedLine> Lines,
    EvaluationTotals? Totals, string RuleSetFingerprint);

/// <summary>MOD-0156-FU03 §4.3.1 — whether the rules a preview chose are the ones the submission will choose, or what is still to be
/// selected. A code; the client words it and reads one it does not know as "not final".</summary>
public static class PreviewRuleStates
{
    public const string Final = "final";
    public const string PharmacyRequired = "pharmacy-required";
    public const string DepotRequired = "depot-required";
}

/// <summary>Prices, VAT, free boxes, MF ratio, combined discount and the guardrail findings of an order's lines — the ONE
/// place this arithmetic lives (AC-EVAL-3). Deterministic: same input + same published data → same result and fingerprint.</summary>
public interface IPricingEvaluator
{
    Task<EvaluationResult> EvaluateAsync(EvaluationRequest request, CancellationToken cancellationToken = default);

    /// <summary>MOD-0156-FU03 §4.3.1 — an order always has a pharmacy and a depot; for a preview without one of them, does a rule in force
    /// depend on it (<see cref="PreviewRuleStates"/>)? A missing pharmacy is named before a missing depot.</summary>
    Task<string> PreviewRuleStateAsync(Guid tenantId, Guid legalEntityId, DateOnly asOf, string? pharmacySegmentCode, IReadOnlyCollection<Guid> skuIds,
        bool hasPharmacy, bool hasDepot, CancellationToken cancellationToken = default);
}

public sealed record FxRateSnapshot(decimal Rate, DateOnly RateDate, string Source);

/// <summary>The latest rate with <c>RateDate ≤ asOf</c> (with its date and source), or null — the order is still taken,
/// without a local-currency equivalent (§4.5).</summary>
public interface IFxRateReader
{
    Task<FxRateSnapshot?> GetAsync(Guid tenantId, Guid legalEntityId, string from, string to, DateOnly asOf,
        CancellationToken cancellationToken = default);
}
