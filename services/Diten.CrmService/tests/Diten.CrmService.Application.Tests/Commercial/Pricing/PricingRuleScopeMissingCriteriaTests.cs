using System.Text.Json;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingHistory;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Queries;
using Diten.CrmService.Domain.Entities.Commercial;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.RuleScopeWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 DL-2 — a criterion that is missing: the evaluation of an order whose destination is unknown (AC-13) and what the rule
/// trial says about a country and a distributor it was not given (AC-35, AC-38).
/// </summary>
public sealed class PricingRuleScopeMissingCriteriaTests : IDisposable
{
    private readonly RuleScopeWorld _w = new();

    public PricingRuleScopeMissingCriteriaTests() => _w.SeedPrices();

    public void Dispose() => _w.Dispose();

    private Task<EvaluationResult> Evaluate(bool unknown, Guid? distributor = null, decimal discount = 5m)
        => _w.P.Get<IPricingEvaluator>().EvaluateAsync(Request(_w.Today, null, distributor, discount) with { DestinationUnknown = unknown });

    private async Task<string[]> Codes(Guid? distributor = null, decimal discount = 5m)
        => Assert.Single((await Evaluate(true, distributor, discount)).Lines).Findings.Select(f => f.Code).ToArray();

    // ── AC-13: only a rule that would have won is worth a question ───────────────────────────────────────────────

    [Fact]
    public async Task AC13_a_country_rule_more_specific_than_the_applied_one_is_found_and_changes_nothing_else()
    {
        _w.Seed(1, 50, from: _w.Today.AddDays(-1));                                  // the general rule with a period (1) is still weaker than a country (4)
        _w.Seed(2, 40, "AZ");

        var (known, unknown) = (await Evaluate(false), await Evaluate(true));

        var line = Assert.Single(unknown.Lines);
        Assert.Equal((Key(1), PricingOutcomes.Soft, PricingOutcomes.Soft), (line.Rule!.RuleKey, line.Outcome, unknown.Outcome));
        var finding = Assert.Single(line.Findings);
        Assert.Equal((PricingReasonCodes.DestinationUnknown, PricingFindingSeverities.Soft, 0), (finding.Code, finding.Severity, finding.Params.Count));
        Assert.Equal((known.RuleSetFingerprint, known.Totals), (unknown.RuleSetFingerprint, unknown.Totals));
        Assert.Equal((PricingOutcomes.Ok, 0), (known.Outcome, known.Lines[0].Findings.Count));
    }

    [Fact]
    public async Task AC13_a_country_rule_is_found_beside_no_rule_and_beside_a_hard_finding()
    {
        _w.Seed(2, 40, "AZ");
        Assert.Null((await Evaluate(true)).Lines[0].Rule);
        Assert.Equal([PricingReasonCodes.DestinationUnknown], await Codes());

        _w.Seed(1, 10);
        Assert.Equal([PricingReasonCodes.DiscountHardExceeded, PricingReasonCodes.DestinationUnknown], await Codes(discount: 12m));
        Assert.Equal(PricingOutcomes.Hard, (await Evaluate(true, discount: 12m)).Outcome);
    }

    [Fact]
    public async Task AC13_a_country_rule_that_could_not_have_won_is_no_finding()
    {
        var (distributor, other) = (_w.Account(), _w.Account());
        _w.Seed(1, 50);
        _w.Seed(2, 40, "AZ", from: _w.Today.AddDays(-9), to: _w.Today.AddDays(-1));  // over
        _w.Seed(3, 40, "AZ", from: _w.Today.AddDays(1));                             // not yet
        _w.Seed(4, 40, "AZ", other);                                                  // another distributor's
        _w.Store.Add(Entity(5, 40, "AZ", status: PricingRuleStatuses.Draft));
        var elsewhere = _w.Seed(6, 40, "AZ");
        elsewhere.SkuId = PricingWorld.Sku("ALM");                                    // another product's
        Assert.Empty(await Codes());
        Assert.Empty(await Codes(distributor));

        _w.Seed(7, 45, distributor: distributor);
        _w.Seed(8, 40, "AZ", from: _w.Today);                                        // country + period (5) loses to the distributor (8)
        Assert.Empty(await Codes(distributor));
        Assert.Equal([PricingReasonCodes.DestinationUnknown], await Codes());

        _w.Seed(9, 30, "KZ", distributor);                                           // distributor + country (12) does not
        Assert.Equal([PricingReasonCodes.DestinationUnknown], await Codes(distributor));
    }

    [Fact]
    public async Task AC13_the_contract_lists_the_finding_without_parameters()
    {
        var contract = Ok(await _w.P.Send(new GetPricingContractQuery()));

        var code = JsonSerializer.SerializeToElement(contract).GetProperty("ReasonCodes").EnumerateArray().Single(c => c.GetProperty("Code").GetString() == PricingReasonCodes.DestinationUnknown);
        Assert.Equal((PricingFindingSeverities.Soft, 0), (code.GetProperty("Severity").GetString(), code.GetProperty("Params").GetArrayLength()));
        Assert.Contains(PricingReasonCodes.DestinationUnknown, PricingReasonCodes.All);
    }

    // ── AC-35, AC-38: the trial ──────────────────────────────────────────────────────────────────────────────────

    private async Task<PricingTrialDto> Trial(string? country = null, Guid? distributor = null, params string[] skus)
        => Ok(await _w.P.Send(new EvaluatePricingTrialQuery(new PricingTrialInput(PricingWorld.LeTr, null, null, null, null,
            (skus.Length == 0 ? ["TUT"] : skus).Select(s => new PricingTrialLineInput(PricingWorld.Sku(s), 20, null, 5m)).ToList(), country, distributor))));

    [Fact]
    public async Task AC35_a_trial_without_a_country_says_so_and_gets_no_finding_about_it()
    {
        _w.Seed(1, 50);
        _w.Seed(2, 40, "AZ");

        foreach (var country in new[] { null, "", " " })
        {
            var trial = await Trial(country);
            Assert.Equal((PricingTrialStates.NotSelected, Key(1), 0, PricingOutcomes.Ok), (trial.DestinationState, trial.Lines[0].Rule!.RuleKey, trial.Lines[0].Findings.Count, trial.Outcome));
        }

        var chosen = await Trial("az");
        Assert.Equal((PricingTrialStates.Selected, Key(2)), (chosen.DestinationState, chosen.Lines[0].Rule!.RuleKey));
        Assert.Equal(PricingTrialStates.Selected, (await Trial("KZ")).DestinationState);
    }

    [Fact]
    public async Task AC38_a_trial_without_a_distributor_says_when_a_distributor_s_rule_could_apply()
    {
        var distributor = _w.Account();
        _w.Seed(1, 50);
        _w.Seed(2, 40, "AZ");
        _w.Seed(3, 40, distributor: distributor, to: _w.Today.AddDays(-1));          // over
        _w.Store.Add(Entity(4, 40, null, distributor, status: PricingRuleStatuses.InReview));
        _w.Store.Add(Entity(5, 40, null, distributor, tenant: PricingWorld.OtherTenant));
        Assert.Equal(PricingTrialStates.NotSelected, (await Trial()).DistributorState);
        Assert.Equal(PricingTrialStates.NotSelected, (await Trial("AZ")).DistributorState);

        _w.Seed(6, 40, "AZ", distributor);
        Assert.Equal(PricingTrialStates.Required, (await Trial()).DistributorState);  // the order's country may be that one
        Assert.Equal(PricingTrialStates.Required, (await Trial("AZ")).DistributorState);
        Assert.Equal(PricingTrialStates.NotSelected, (await Trial("KZ")).DistributorState); // another country's rule can never apply here

        _w.Seed(7, 40, distributor: distributor);
        Assert.Equal(PricingTrialStates.Required, (await Trial("KZ")).DistributorState);
        Assert.Equal(PricingTrialStates.NotSelected, (await Trial(null, null, "ALM")).DistributorState); // another product
        Assert.Equal(PricingTrialStates.Required, (await Trial(null, null, "ALM", "TUT")).DistributorState);
        Assert.Equal(PricingTrialStates.Selected, (await Trial(null, distributor)).DistributorState);
        Assert.Equal(PricingTrialStates.Selected, (await Trial(null, _w.Account())).DistributorState);
    }

    /// <summary>The answer of the evaluation, member by member, and the two states: a screen that reads today's answer reads this one.</summary>
    [Fact]
    public async Task AC38_the_trial_s_answer_only_gains_the_two_states()
    {
        _w.Seed(1, 50);
        var trial = JsonSerializer.SerializeToElement(await Trial());
        var evaluation = JsonSerializer.SerializeToElement(await _w.P.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(Tenant, PricingWorld.LeTr, "TR", _w.Today,
            PriceTiers.PharmacistPurchase, null, [new EvaluationLine(1, PricingWorld.Sku("TUT"), 20, null, 5m)])));

        Assert.Equal(evaluation.EnumerateObject().Select(p => p.Name).Concat(["DestinationState", "DistributorState"]), trial.EnumerateObject().Select(p => p.Name));
        Assert.All(evaluation.EnumerateObject(), p => Assert.Equal(p.Value.GetRawText(), trial.GetProperty(p.Name).GetRawText()));
    }
}
