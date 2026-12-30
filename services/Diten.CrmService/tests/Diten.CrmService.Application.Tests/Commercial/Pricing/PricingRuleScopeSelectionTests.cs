using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;
using Diten.CrmService.Domain.Entities.Commercial;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 DL-1 — which rule applies (§4.2): distributor and country (12 / 13), distributor (8 / 9), country (4 / 5), general
/// (0 / 1); a rule whose criterion does not match is no candidate; without the new criteria nothing changes. Every rival rule has the
/// lower key, so a missing weight shows as the wrong rule.
/// </summary>
public sealed class PricingRuleScopeSelectionTests : IDisposable
{
    private readonly RuleScopeWorld _w = new();

    public PricingRuleScopeSelectionTests() => _w.SeedPrices();

    public void Dispose() => _w.Dispose();

    // ── AC-1: nothing changes without the new criteria ───────────────────────────────────────────────────────────

    /// <summary>The digest was measured with the selection code from before the change and is never recomputed.</summary>
    [Theory]
    [InlineData(null, false)]
    [InlineData("AZ", true)]
    public async Task AC1_without_a_scoped_rule_the_result_the_chosen_rule_and_the_fingerprint_are_the_ones_before_the_change(string? destination, bool withDistributor)
    {
        using var w = new RuleScopeWorld();
        w.P.SeedDemoRules(PricingWorld.LeTr);
        w.P.SeedActiveRule(PricingWorld.LeTr, "TUT", [5, 8], [(10, 2), (10, 3)], [20, 25], [10, 200, 300], from: w.Today.AddDays(-1), to: w.Today.AddDays(5));
        w.P.SeedActiveRule(PricingWorld.LeTr, "ALM", [1, 2], [(10, 1), (10, 2)], [15, 20], [5, 100, 150], from: w.Today.AddDays(3));
        for (var i = 0; i < w.Store.Count; i++)
        {
            w.Store[i].RuleKey = RuleScopeWorld.Key(100 + i);
        }

        var list = w.P.SeedPublishedList(PricingWorld.LeTr, "TR", "TRY", w.Today.AddDays(-30), PricingWorld.TrPrices, 10m);
        foreach (var item in w.P.Items.Store)
        {
            item.PriceListId = RuleScopeWorld.Key(1);
        }

        list.Id = list.FamilyId = RuleScopeWorld.Key(1);
        var result = await w.P.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(PricingWorld.Tenant, PricingWorld.LeTr, "TR", w.Today,
            PriceTiers.PharmacistPurchase, null,
            [
                new EvaluationLine(1, PricingWorld.Sku("TUT"), 25, new MfInput(10, 2), 6m), new EvaluationLine(2, PricingWorld.Sku("ALM"), 120, new MfInput(10, 3), 14m),
                new EvaluationLine(3, PricingWorld.Sku("GLU"), 5), new EvaluationLine(4, PricingWorld.Sku("AL5"), 5)
            ], destination, withDistributor ? w.Account() : null));

        Assert.Equal(new int?[] { 1, 0, 0, null }, result.Lines.Select(l => l.Rule?.Specificity));
        Assert.Equal("fb579d986a7f8044", result.RuleSetFingerprint[..16]);
        Assert.Equal("067F7892EB9F16F9", Digest(result));
    }

    /// <summary>The result as it was serialized before the cost bearer joined the applied rule and (MOD-0156-FU04 DL-2) the owner and
    /// the end joined the list; only their "our company, open, not expired" values are taken out.</summary>
    private static string Digest(EvaluationResult result)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(result).Replace(",\"CostBearer\":\"own-company\"", string.Empty)
            .Replace(",\"SellerAccountId\":null,\"SellerAccountName\":null,\"ValidTo\":null,\"Expired\":false", string.Empty))))[..16];

    // ── AC-2 … AC-4, AC-19 … AC-21: the winner ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_in_the_matching_country_only_the_limits_of_the_country_rule_apply()
    {
        var general = _w.Seed(1, 50);
        general.MaxDiscountPct.Soft = 1;
        general.Quantity = new PricingQuantityLimit { HardMax = 5 };
        _w.Seed(2, 11, "AZ");

        var line = await _w.Evaluate("AZ", null);

        Assert.Equal((RuleScopeWorld.Key(2), 4), (line.Rule!.RuleKey, line.Rule.Specificity));
        var finding = Assert.Single(line.Findings);
        Assert.Equal((PricingReasonCodes.DiscountHardExceeded, (object?)11m), (finding.Code, finding.Params["limit"]));
    }

    [Fact]
    public async Task AC3_the_rule_of_another_country_never_applies_the_general_one_or_no_rule_does()
    {
        _w.Seed(1, 1, "AZ");
        foreach (var destination in new[] { "KZ", null, "" })
        {
            var line = await _w.Evaluate(destination, null);
            Assert.Equal((null, PricingOutcomes.Ok), (line.Rule, line.Outcome));
        }

        _w.Seed(2, 50);
        Assert.Equal(2, await _w.Applied("KZ", null));
        Assert.Equal(2, await _w.Applied(null, null));
        Assert.Equal(1, await _w.Applied("AZ", null));
    }

    [Fact]
    public async Task AC4_a_country_rule_beats_a_general_period_rule_and_country_with_period_beats_country()
    {
        _w.Seed(1, 50, from: _w.Today.AddDays(-1), to: _w.Today.AddDays(1));
        _w.Seed(2, 40, "AZ");
        Assert.Equal(2, await _w.Applied("AZ", null));

        _w.Seed(3, 30, "AZ", from: _w.Today.AddDays(-1));
        Assert.Equal(3, await _w.Applied("AZ", null));
    }

    [Fact]
    public async Task AC19_a_distributor_rule_beats_a_country_rule_with_or_without_a_period()
    {
        var distributor = _w.Account();
        _w.Seed(1, 50, "AZ");
        _w.Seed(3, 40, distributor: distributor);
        Assert.Equal(3, await _w.Applied("AZ", distributor));

        _w.Seed(2, 45, "AZ", from: _w.Today.AddDays(-1), to: _w.Today.AddDays(1));
        Assert.Equal(3, await _w.Applied("AZ", distributor));
    }

    [Fact]
    public async Task AC20_the_rule_with_both_criteria_beats_the_other_three_and_is_no_candidate_when_one_does_not_match()
    {
        var (distributor, other) = (_w.Account(), _w.Account());
        _w.Seed(1, 50);
        _w.Seed(2, 45, "AZ", from: _w.Today.AddDays(-1));
        _w.Seed(3, 40, distributor: distributor, from: _w.Today.AddDays(-1));
        _w.Seed(4, 35, "AZ", distributor);

        Assert.Equal(4, await _w.Applied("AZ", distributor));
        Assert.Equal(3, await _w.Applied("KZ", distributor));
        Assert.Equal(2, await _w.Applied("AZ", other));
        Assert.Equal(1, await _w.Applied("KZ", other));
    }

    [Fact]
    public async Task AC21_the_rule_of_another_distributor_never_applies()
    {
        var (distributor, other) = (_w.Account(), _w.Account());
        _w.Seed(1, 1, distributor: distributor);
        Assert.Null(await _w.Applied("AZ", other));
        Assert.Null(await _w.Applied("AZ", null));

        _w.Seed(2, 50);
        Assert.Equal(2, await _w.Applied("AZ", other));
        Assert.Equal(2, await _w.Applied("AZ", null));
        Assert.Equal(1, await _w.Applied("AZ", distributor));
    }

    [Fact]
    public void The_specificity_of_every_combination_is_the_table_of_section_4_2()
    {
        var distributor = Guid.NewGuid();
        var day = _w.Today;
        int Of(string? country, Guid? account, DateOnly? from, DateOnly? to = null) => RuleSpecificity.Of(RuleScopeWorld.Entity(1, 1, country, account, from, to));

        Assert.Equal(new[] { 0, 1, 4, 5, 8, 9, 12, 13 }, new[]
        {
            Of(null, null, null), Of(null, null, day), Of("AZ", null, null), Of("AZ", null, day),
            Of(null, distributor, null), Of(null, distributor, day), Of("AZ", distributor, null), Of("AZ", distributor, day)
        });

        // a rule with an end date only has a period too
        Assert.Equal(new[] { 1, 5, 9, 13 }, new[] { Of(null, null, null, day), Of("AZ", null, null, day), Of(null, distributor, null, day), Of("AZ", distributor, null, day) });
    }

    // ── AC-25: a tie never depends on the read order ─────────────────────────────────────────────────────────────

    [Fact]
    public void AC25_two_active_rules_of_one_value_are_chosen_the_same_way_in_any_read_order()
    {
        var distributor = Guid.NewGuid();
        PricingRule Of(int key, int daysAgo) => RuleScopeWorld.Entity(key, 10, "AZ", distributor, _w.Today.AddDays(-daysAgo));
        PricingRule[] laterStartWins = [Of(1, 9), Of(2, 3), Of(3, 5)];
        PricingRule[] lowerKeyWins = [Of(6, 3), Of(5, 3), Of(7, 3)];

        foreach (var (rules, winner) in new[] { (laterStartWins, 2), (lowerKeyWins, 5) })
        {
            foreach (var order in new[] { rules, rules.Reverse().ToArray(), [rules[1], rules[2], rules[0]] })
            {
                Assert.Equal(RuleScopeWorld.Key(winner), RuleSpecificity.Pick(order, _w.Today, null, "AZ", distributor)!.RuleKey);
            }
        }
    }

    // ── AC-28: who bears the cost changes nothing else ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(30)]
    public async Task AC28_the_cost_bearer_changes_no_amount_no_finding_no_approval_need_and_no_fingerprint(int discount)
    {
        var distributor = _w.Account();
        var rule = _w.Seed(1, 20, distributor: distributor);
        rule.MaxDiscountPct.Soft = 10;
        var request = RuleScopeWorld.Request(_w.Today, "AZ", distributor, discount);
        var own = await _w.P.Get<IPricingEvaluator>().EvaluateAsync(request);
        rule.CostBearer = PricingCostBearers.Distributor;
        var theirs = await _w.P.Get<IPricingEvaluator>().EvaluateAsync(request);

        Assert.Equal((PricingCostBearers.OwnCompany, PricingCostBearers.Distributor), (own.Lines[0].Rule!.CostBearer, theirs.Lines[0].Rule!.CostBearer));
        Assert.Equal(discount switch { 6 => PricingOutcomes.Ok, 12 => PricingOutcomes.Soft, _ => PricingOutcomes.Hard }, theirs.Outcome);
        Assert.Equal((4, own.RuleSetFingerprint), (theirs.Lines[0].FreeQuantity, theirs.RuleSetFingerprint));
        Assert.Equal(Without(own, PricingCostBearers.OwnCompany), Without(theirs, PricingCostBearers.Distributor));
    }

    private static string Without(EvaluationResult result, string bearer) => JsonSerializer.Serialize(result).Replace($",\"CostBearer\":\"{bearer}\"", string.Empty);
}
