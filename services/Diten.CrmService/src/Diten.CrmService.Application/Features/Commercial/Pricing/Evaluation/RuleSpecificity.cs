using Diten.CrmService.Domain.Entities.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;

/// <summary>
/// WP-VW-W6 W6-BE-b — MOD-0156 §4.6.2 (D8, §20.3 AÇIK-4): the most specific rule wins. MOD-0156-FU03 §4.2: the criteria a rule
/// carries add up — distributor 8, destination country 4, segment 2, period 1 — so a stronger criterion beats all the weaker ones
/// together. Whose rule it is comes before that sum: the seller's, then its main distributor's, then a rule without a distributor.
/// The first release is SEGMENT-LESS (§20.3 AÇIK-3): a rule with a segment is never a candidate.
/// </summary>
public static class RuleSpecificity
{
    /// <summary>§20.3 AÇIK-3 — the segment field is not yet a criterion (MOD-0149 / MOD-0048 field + set missing).</summary>
    public static readonly bool SegmentsEnabled = false;

    private const int DistributorWeight = 8;
    private const int CountryWeight = 4;
    private const int SegmentWeight = 2;
    private const int PeriodWeight = 1;

    public static int Of(PricingRule rule)
        => (rule.DistributorAccountId is not null ? DistributorWeight : 0)
           + (!string.IsNullOrWhiteSpace(rule.DestinationCountryCode) ? CountryWeight : 0)
           + (!string.IsNullOrWhiteSpace(rule.SegmentCode) ? SegmentWeight : 0)
           + (rule.ValidFrom is not null || rule.ValidTo is not null ? PeriodWeight : 0);

    public static bool CoversDay(PricingRule rule, DateOnly day)
        => (rule.ValidFrom is null || rule.ValidFrom <= day) && (rule.ValidTo is null || rule.ValidTo >= day);

    /// <summary>The winning active rule of a SKU on a day for a pharmacy segment, a destination country and a selling distributor
    /// (null = no rule: no limit). A rule whose country or distributor is not the order's — or the order does not name one — is no
    /// candidate; the rule of the seller's main distributor is one, after the seller's own.</summary>
    public static PricingRule? Pick(IEnumerable<PricingRule> activeRulesOfSku, DateOnly day, string? pharmacySegmentCode,
        string? destinationCountryCode = null, Guid? distributorAccountId = null, Guid? mainDistributorAccountId = null)
    {
        var candidates = InForce(activeRulesOfSku, day, pharmacySegmentCode)
            .Where(r => !HasCountry(r) || SameCountry(r.DestinationCountryCode, destinationCountryCode))
            .Where(r => DistributorMatch(r, distributorAccountId, mainDistributorAccountId) is not null)
            // a rule key counts once: its highest active version (a supersede that did not land never doubles a rule)
            .GroupBy(r => r.RuleKey)
            .Select(g => g.OrderByDescending(r => r.RuleVersion).First());
        return candidates
            .OrderByDescending(r => DistributorMatch(r, distributorAccountId, mainDistributorAccountId))
            .ThenByDescending(Of)
            .ThenByDescending(r => r.ValidFrom ?? DateOnly.MinValue)
            .ThenBy(r => r.RuleKey)
            .FirstOrDefault();
    }

    /// <summary>MOD-0156-FU03 §4.3 — the destination is not known: would the rule of some country have been chosen over
    /// <paramref name="applied"/> (null = no rule applied)?</summary>
    public static bool CountryRuleCouldWin(IEnumerable<PricingRule> activeRulesOfSku, DateOnly day, string? pharmacySegmentCode, Guid? distributorAccountId,
        PricingRule? applied, Guid? mainDistributorAccountId = null)
    {
        (int Match, int Specificity)? RankOf(PricingRule rule)
            => DistributorMatch(rule, distributorAccountId, mainDistributorAccountId) is { } match ? (match, Of(rule)) : null;

        var chosen = applied is null ? null : RankOf(applied);
        return InForce(activeRulesOfSku, day, pharmacySegmentCode).Any(r => HasCountry(r)
            && RankOf(r) is { } rank && (chosen is not { } c || rank.CompareTo(c) > 0));
    }

    /// <summary>MOD-0156-FU03 §4.2 — the distributor was not given: does a distributor's rule exist that could apply once it is?
    /// Another country's rule could not; without a country any could.</summary>
    public static bool DistributorRuleCouldApply(IEnumerable<PricingRule> activeRulesOfSku, DateOnly day, string? pharmacySegmentCode,
        string? destinationCountryCode)
        => InForce(activeRulesOfSku, day, pharmacySegmentCode).Any(r => r.DistributorAccountId is not null
            && (!HasCountry(r) || destinationCountryCode is null || SameCountry(r.DestinationCountryCode, destinationCountryCode)));

    /// <summary>MOD-0156-FU03 §4.3.1 — is a rule of some destination country in force?</summary>
    public static bool AnyCountryRule(IEnumerable<PricingRule> activeRules, DateOnly day, string? pharmacySegmentCode)
        => InForce(activeRules, day, pharmacySegmentCode).Any(HasCountry);

    /// <summary>MOD-0156-FU03 §4.3.1 — is a rule of some distributor in force?</summary>
    public static bool AnyDistributorRule(IEnumerable<PricingRule> activeRules, DateOnly day, string? pharmacySegmentCode)
        => InForce(activeRules, day, pharmacySegmentCode).Any(r => r.DistributorAccountId is not null);

    /// <summary>MOD-0156-FU03 §4.2 — whose rule it is: 2 the seller's, 1 its main distributor's, 0 nobody's (for every distributor);
    /// null = another distributor's, no candidate.</summary>
    private static int? DistributorMatch(PricingRule rule, Guid? distributorAccountId, Guid? mainDistributorAccountId)
        => rule.DistributorAccountId is not { } ruleDistributor ? 0
            : ruleDistributor == distributorAccountId ? 2
            : ruleDistributor == mainDistributorAccountId ? 1
            : null;

    private static IEnumerable<PricingRule> InForce(IEnumerable<PricingRule> activeRulesOfSku, DateOnly day, string? pharmacySegmentCode)
        => activeRulesOfSku
            .Where(r => r.IsActive() && !r.IsDeleted && CoversDay(r, day))
            .Where(r => string.IsNullOrWhiteSpace(r.SegmentCode)
                        || (SegmentsEnabled && string.Equals(r.SegmentCode, pharmacySegmentCode, StringComparison.Ordinal)));

    private static bool HasCountry(PricingRule rule) => !string.IsNullOrWhiteSpace(rule.DestinationCountryCode);

    /// <summary>Two rules of the same (legal entity, SKU, segment, destination country, distributor) and the same specificity whose
    /// periods intersect (§4.3).</summary>
    public static bool Overlaps(PricingRule a, PricingRule b)
    {
        if (a.LegalEntityId != b.LegalEntityId || a.SkuId != b.SkuId
            || !string.Equals(a.SegmentCode ?? string.Empty, b.SegmentCode ?? string.Empty, StringComparison.Ordinal)
            || !SameCountry(a.DestinationCountryCode ?? string.Empty, b.DestinationCountryCode ?? string.Empty)
            || a.DistributorAccountId != b.DistributorAccountId
            || Of(a) != Of(b))
        {
            return false;
        }

        var aFrom = a.ValidFrom ?? DateOnly.MinValue;
        var aTo = a.ValidTo ?? DateOnly.MaxValue;
        var bFrom = b.ValidFrom ?? DateOnly.MinValue;
        var bTo = b.ValidTo ?? DateOnly.MaxValue;
        return aFrom <= bTo && bFrom <= aTo;
    }

    private static bool SameCountry(string? a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
