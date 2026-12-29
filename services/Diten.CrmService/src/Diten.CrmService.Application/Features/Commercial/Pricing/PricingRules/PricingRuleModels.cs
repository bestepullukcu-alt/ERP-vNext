using Diten.CrmService.Application.Features.Approvals;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;
using Diten.CrmService.Domain.Entities.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;

// WP-VW-W6 W6-BE-b — MOD-0156 §4.3 pricing rules on the wire.

public sealed record PricingPctLimitInput(decimal? Soft, decimal? Hard);

/// <summary>"10+2" as buy 10 / free 2.</summary>
public sealed record PricingMfTermInput(int Buy, int Free);

public sealed record PricingMfLimitInput(PricingMfTermInput? Soft, PricingMfTermInput? Hard);

public sealed record PricingQuantityLimitInput(int? Min, int? SoftMax, int? HardMax);

/// <summary>A rule draft. The legal entity, the SKU and (MOD-0156-FU03) the destination country and the distributor are set when the
/// rule is created and stay with its key: on an edit or a revision they are absent or the stored ones. An absent
/// <paramref name="CostBearer"/> = our company on a new rule, the stored one on an edit.</summary>
public sealed record PricingRuleInput(
    Guid? LegalEntityId, Guid? SkuId, string? SegmentCode, DateOnly? ValidFrom, DateOnly? ValidTo,
    PricingPctLimitInput? MaxDiscountPct, PricingMfLimitInput? MaxMf, PricingPctLimitInput? MaxCombinedPct, PricingQuantityLimitInput? Quantity,
    int? ExpectedVersion = null, string? DestinationCountryCode = null, Guid? DistributorAccountId = null, string? CostBearer = null);

/// <summary><c>POST …/{id}/revisions</c>: <c>revise</c> (a new version with the given limits) | <c>retire</c>.</summary>
public sealed record PricingRuleRevisionInput(string? ChangeKind, PricingRuleInput? Rule);

public sealed record PricingRuleDecisionInput(string? Decision, string? Reason, int? ExpectedVersion = null);

public sealed record PricingMfTermDto(int Buy, int Free, string Text, decimal RatioPct);

public sealed record PricingPctLimitDto(decimal? Soft, decimal? Hard);

public sealed record PricingMfLimitDto(PricingMfTermDto? Soft, PricingMfTermDto? Hard);

public sealed record PricingQuantityLimitDto(int? Min, int? SoftMax, int? HardMax);

public sealed record PricingRuleDto(
    Guid Id, Guid RuleKey, int RuleVersion, Guid LegalEntityId, string? LegalEntityName, Guid SkuId, string? SkuLevel, string? SkuCode,
    string? SkuName, string? SegmentCode, DateOnly? ValidFrom, DateOnly? ValidTo, PricingPctLimitDto MaxDiscountPct, PricingMfLimitDto MaxMf,
    PricingPctLimitDto MaxCombinedPct, PricingQuantityLimitDto Quantity, string Status, string ChangeKind, int Specificity,
    string? CreatedBy, DateTimeOffset CreatedAt, string? UpdatedBy, DateTimeOffset? UpdatedAt, string? ActivatedBy, DateTimeOffset? ActivatedAt,
    int Version, IReadOnlyList<ApprovalRoundDto> Rounds, IReadOnlyList<ApprovalDecisionDto> Decisions,
    string? DestinationCountryCode, Guid? DistributorAccountId, string? DistributorName, string? DistributorCode, string CostBearer);

public sealed record PricingRulePageDto(IReadOnlyList<PricingRuleDto> Items, long Total, int Page, int PageSize);

public sealed record PricingRuleDetailDto(PricingRuleDto Rule, IReadOnlyList<PricingRuleDto> Versions);

/// <summary>Kural deneme (§1.1 #5): the product + quantity + MF + discount (+ company, segment, day) → the evaluation, saved nowhere.</summary>
public sealed record PricingTrialLineInput(Guid? SkuId, int? Quantity, PricingMfTermInput? Mf, decimal? DiscountPct);

public sealed record PricingTrialInput(
    Guid? LegalEntityId, string? CountryCode, DateOnly? AsOf, string? Tier, string? PharmacySegmentCode, IReadOnlyList<PricingTrialLineInput>? Lines,
    string? DestinationCountryCode = null, Guid? DistributorAccountId = null);

/// <summary>MOD-0156-FU03 §4.2, §4.3 — whether the trial was given a criterion. <see cref="Required"/> (distributor only): it was not,
/// and a distributor's rule could apply — an order always has a distributor, so its result may differ.</summary>
public static class PricingTrialStates
{
    public const string Selected = "selected";
    public const string NotSelected = "not-selected";
    public const string Required = "required";
}

/// <summary>The evaluation of a trial, member by member, and the two states beside it.</summary>
public sealed record PricingTrialDto(
    string Mode, string? Currency, PriceListRef? PriceList, string Outcome, IReadOnlyList<EvaluatedLine> Lines, EvaluationTotals? Totals,
    string RuleSetFingerprint, string DestinationState, string DistributorState)
{
    public static PricingTrialDto Of(EvaluationResult r, string destinationState, string distributorState)
        => new(r.Mode, r.Currency, r.PriceList, r.Outcome, r.Lines, r.Totals, r.RuleSetFingerprint, destinationState, distributorState);
}

public static class PricingRuleMapping
{
    public static PricingRuleDto ToDto(PricingRule r)
        => new(r.Id, r.RuleKey, r.RuleVersion, r.LegalEntityId, r.LegalEntityName, r.SkuId, r.SkuLevel, r.SkuCode, r.SkuName, r.SegmentCode,
            r.ValidFrom, r.ValidTo, new PricingPctLimitDto(r.MaxDiscountPct.Soft, r.MaxDiscountPct.Hard),
            new PricingMfLimitDto(Term(r.MaxMf.Soft), Term(r.MaxMf.Hard)), new PricingPctLimitDto(r.MaxCombinedPct.Soft, r.MaxCombinedPct.Hard),
            new PricingQuantityLimitDto(r.Quantity.Min, r.Quantity.SoftMax, r.Quantity.HardMax), r.Status, r.ChangeKind, RuleSpecificity.Of(r),
            r.CreatedBy, r.CreatedAt, r.UpdatedBy, r.UpdatedAt, r.ActivatedBy, r.ActivatedAt, r.Version, ApprovalRoundDto.From(r),
            ApprovalDecisionDto.From(r), r.DestinationCountryCode, r.DistributorAccountId, r.DistributorName, r.DistributorCode, r.CostBearerOrDefault());

    private static PricingMfTermDto? Term(PricingMfTerm? term)
        => term is null ? null : new PricingMfTermDto(term.Buy, term.Free, PricingMath.MfText(term.Buy, term.Free), PricingMath.Pct(PricingMath.MfRatio(term)!.Value));
}
