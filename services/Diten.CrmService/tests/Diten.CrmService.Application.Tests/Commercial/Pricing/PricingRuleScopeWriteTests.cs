using System.Text.Json;
using Diten.CrmService.Application.Features.Approvals;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Commands;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Queries;
using Diten.CrmService.Application.Features.ContentComposition.Claims;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Infrastructure;
using Diten.CrmService.Infrastructure.Commercial;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.RuleScopeWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 DL-1 — writing a rule with a destination country, a distributor or a cost bearer (§4.1, §4.2.1, §12) on CRM's real
/// pipeline: what is refused and with which code, the write gate after every other check, the criteria fixed for the life of the rule,
/// the overlap, the change log, the approval text and the trial.
/// </summary>
public sealed class PricingRuleScopeWriteTests : IDisposable
{
    private readonly RuleScopeWorld _w = new();

    public void Dispose() => _w.Dispose();

    // ── AC-5: the overlap ────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("AZ", false)]
    [InlineData(null, true)]
    [InlineData("AZ", true)]
    public async Task AC5_a_second_rule_of_the_same_criteria_and_a_crossing_period_is_409_when_sent_and_when_approved(string? country, bool withDistributor)
    {
        Guid? distributor = withDistributor ? _w.Account() : null;
        var first = await _w.Draft(Rule(country, distributor));
        var second = await _w.Draft(Rule(country, distributor));
        var third = await _w.Draft(Rule(country, distributor, PricingCostBearers.Distributor));      // the cost bearer is no criterion
        Ok(await _w.Submit(first.Id));
        Ok(await _w.Submit(second.Id));                                                              // both wait: neither is active yet
        Ok(await _w.Decide(first.Id));

        Assert.Equal((PricingErrors.RuleOverlap, 409), Answer(await _w.Decide(second.Id)));
        Assert.Equal((PricingErrors.RuleOverlap, 409), Answer(await _w.Submit(third.Id)));
        Assert.Equal(first.Id, Assert.Single(_w.Store, r => r.IsActive()).Id);
    }

    /// <summary>An approval given in the Work Center arrives by the event or by the reconcile: no decision command checked the overlap.</summary>
    [Theory]
    [InlineData("AZ", false)]
    [InlineData(null, true)]
    [InlineData("AZ", true)]
    public async Task AC5_an_approval_that_arrives_from_the_Work_Center_for_a_second_rule_of_the_same_criteria_returns_it_to_draft(string? country, bool withDistributor)
    {
        Guid? distributor = withDistributor ? _w.Account() : null;
        var first = await _w.Draft(Rule(country, distributor));
        var second = await _w.Draft(Rule(country, distributor));
        Ok(await _w.Submit(second.Id));
        await _w.Approve(first.Id);
        var round = _w.Store.Single(r => r.Id == second.Id).ReviewRounds.Single();

        var result = await _w.P.Get<PricingApprovalOutcomeApplier>().ApplyAsync(PricingWorld.Tenant, PricingApprovalKinds.PricingRule.ObjectType, second.Id,
            round.WorkflowInstanceId, ClaimReviewOutcomes.Approved, PricingWorld.SalesOps, null, _w.P.Clock.Now, default);

        Assert.Equal(ClaimReviewApplyResult.Applied, result);
        var after = _w.Store.Single(r => r.Id == second.Id);
        Assert.Equal((PricingRuleStatuses.Draft, PricingErrors.RuleOverlap), (after.Status, after.ReviewRounds.Single().ReasonCode));
        Assert.Equal(first.Id, Assert.Single(_w.Store, r => r.IsActive()).Id);
    }

    [Fact]
    public async Task AC5_rules_of_different_countries_or_distributors_live_side_by_side()
    {
        var (one, two) = (_w.Account(), _w.Account());
        foreach (var input in new[] { Rule(), Rule("AZ"), Rule("KZ"), Rule(distributor: one), Rule(distributor: two), Rule("AZ", one), Rule("KZ", one), Rule("AZ", two) })
        {
            await _w.Active(input);
        }

        Assert.Equal(8, _w.Store.Count(r => r.IsActive()));
    }

    // ── AC-6, AC-7, AC-29: the life of a rule ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC6_an_edit_and_a_revision_keep_the_criteria_and_refuse_other_ones(bool revision)
    {
        var (distributor, other) = (_w.Account(name: "Baku Pharma"), _w.Account());
        var scoped = revision ? await _w.Active(Rule("AZ", distributor)) : await _w.Draft(Rule("AZ", distributor));
        var general = revision ? await _w.Active(Rule()) : await _w.Draft(Rule());
        var before = JsonSerializer.Serialize(_w.Store);

        foreach (var (id, input) in new[] { (scoped.Id, Edit("KZ")), (scoped.Id, Edit("AZE")), (scoped.Id, Edit(distributor: other)), (scoped.Id, Edit(distributor: Guid.Empty)),
                     (general.Id, Edit("AZ")), (general.Id, Edit(distributor: distributor)) })
        {
            Assert.Equal((PricingErrors.Invalid, 400), Answer(await _w.Update(id, input, revision)));
        }

        Assert.Equal(before, JsonSerializer.Serialize(_w.Store));

        var saved = Ok(await _w.Update(scoped.Id, Edit(), revision));
        Assert.Equal(("AZ", (Guid?)distributor, "Baku Pharma", (decimal?)20m),
            (saved.DestinationCountryCode, saved.DistributorAccountId, saved.DistributorName, saved.MaxDiscountPct.Hard));
        var stored = _w.Store.Single(r => r.Id == saved.Id);
        Assert.Equal(("AZ", (Guid?)distributor), (stored.DestinationCountryCode, stored.DistributorAccountId));
        if (!revision)
        {
            Assert.Equal("AZ", Ok(await _w.Update(scoped.Id, Edit(" az ", distributor))).DestinationCountryCode);      // the stored values may be sent
        }
    }

    [Fact]
    public async Task AC7_the_revision_and_the_retirement_carry_the_criteria_and_the_cost_bearer()
    {
        var distributor = _w.Account(name: "Baku Pharma");
        var code = _w.P.Accounts.Items.Single(a => a.Id == distributor).AccountCode;
        var expected = ("AZ", (Guid?)distributor, "Baku Pharma", code, PricingCostBearers.Distributor);
        static (string?, Guid?, string?, string?, string) Scope(PricingRuleDto r)
            => (r.DestinationCountryCode, r.DistributorAccountId, r.DistributorName, r.DistributorCode, r.CostBearer);
        var v1 = await _w.Active(Rule("AZ", distributor, PricingCostBearers.Distributor));
        Assert.Equal(expected, Scope(v1));

        var revision = Ok(await _w.Update(v1.Id, Edit(), revision: true));
        Assert.Equal(expected, Scope(revision));
        await _w.Approve(revision.Id);
        Assert.Equal(12, (await _w.Evaluate("AZ", distributor)).Rule!.Specificity);

        var retirement = Ok(await _w.P.Send(new RequestPricingRuleRetirementCommand(revision.Id), PricingWorld.Marketing));
        Assert.Equal(expected, Scope(retirement));
        await _w.Approve(retirement.Id);
        Assert.Null((await _w.Evaluate("AZ", distributor)).Rule);
    }

    [Fact]
    public async Task AC29_an_absent_cost_bearer_is_kept_and_a_change_goes_through_the_approval_the_log_and_the_approval_text()
    {
        var v1 = await _w.Active(Rule("AZ", bearer: PricingCostBearers.Distributor));

        Assert.Equal(PricingCostBearers.Distributor, Ok(await _w.Update(v1.Id, Edit(), revision: true)).CostBearer);
        var draft = _w.Store.Single(r => r.IsDraft());
        var changed = Ok(await _w.Update(draft.Id, Edit(bearer: PricingCostBearers.OwnCompany)));

        Assert.Equal(PricingCostBearers.OwnCompany, changed.CostBearer);
        Assert.Equal(PricingCostBearers.Distributor, (await _w.Evaluate("AZ", null)).Rule!.CostBearer);           // in force until the approval
        var change = _w.Changes(draft.Id, PricingChangeActions.Updated).Single(c => c.Field == "costBearer");
        Assert.Equal((PricingCostBearers.Distributor, PricingCostBearers.OwnCompany), (change.Old, change.New));

        await _w.Approve(draft.Id);
        Assert.EndsWith(PricingCostBearers.OwnCompany, _w.P.Workflow.Starts.Last().DisplayContext.Subtitle);
        Assert.Equal(PricingCostBearers.OwnCompany, (await _w.Evaluate("AZ", null)).Rule!.CostBearer);

        var back = Ok(await _w.Update(draft.Id, Edit(bearer: PricingCostBearers.Distributor), revision: true));
        var again = _w.Changes(back.Id, PricingChangeActions.VersionCreated).Single(c => c.Field == "costBearer");
        Assert.Equal((PricingCostBearers.OwnCompany, PricingCostBearers.Distributor), (again.Old, again.New));
        await _w.Approve(back.Id);
        Assert.EndsWith(" · " + PricingCostBearers.Distributor, _w.P.Workflow.Starts.Last().DisplayContext.Subtitle);
    }

    // ── AC-8, AC-22, AC-27: what is refused, whatever the gate says ──────────────────────────────────────────────

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC8_an_unpublished_country_is_400_an_unreadable_set_503_and_nothing_is_written(bool writes)
    {
        _w.Gate.ScopedRuleWritesEnabled = writes;

        Assert.Equal((PricingErrors.DestinationInvalid, 400), Answer(await _w.Create(Rule("XX"))));
        foreach (var malformed in new[] { "AZE", "A", "1Z", "Azerbaijan" })
        {
            Assert.Equal((PricingErrors.Invalid, 400), Answer(await _w.Create(Rule(malformed))));
        }

        _w.Countries.Missing = true;
        Assert.Equal((PricingErrors.ReferenceUnavailable, 503), Answer(await _w.Create(Rule("AZ"))));
        _w.NothingWritten();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC22_only_an_account_that_sells_in_its_own_name_is_a_rules_distributor(bool writes)
    {
        var top = _w.Account(name: "Top");
        var middle = _w.Account(parent: top);
        var refused = new Dictionary<string, Guid>
        {
            ["pharmacy"] = _w.Account("pharmacy"), ["another tenant"] = _w.Account(tenant: PricingWorld.OtherTenant), ["deleted"] = _w.Account(deleted: true),
            ["unknown"] = Guid.NewGuid(), ["empty"] = Guid.Empty, ["depot"] = _w.Account("wholesaler", top), ["middle"] = middle,
            ["depot of the middle"] = _w.Account("wholesaler", middle)
        };
        _w.Gate.ScopedRuleWritesEnabled = writes;

        foreach (var (what, id) in refused)
        {
            Assert.Equal((what, (PricingErrors.DistributorInvalid, 400)), (what, Answer(await _w.Create(Rule(distributor: id)))));
        }

        _w.NothingWritten();

        var orphan = _w.Account(parent: _w.Account(deleted: true));                    // its parent is gone: it sells itself
        var linked = _w.Account(parent: top);                                          // a sub-distributor sells in its own name
        _w.Link(linked, top);
        foreach (var id in new[] { top, orphan, linked })
        {
            var answer = await _w.Create(Rule(distributor: id));
            Assert.Equal(writes ? (string.Empty, 201) : (PricingErrors.DistributorNotEnabled, 400), Answer(answer));
        }

        Assert.Equal(writes ? 3 : 0, _w.Store.Count);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC22_when_the_accounts_cannot_be_read_the_create_and_the_trial_are_503_and_nothing_is_written(bool writes)
    {
        var depot = _w.Account("wholesaler", _w.Account());
        _w.Gate.ScopedRuleWritesEnabled = writes;
        _w.P.Relationships.Down = true;

        Assert.Equal((PricingErrors.AccountDataUnavailable, 503), Answer(await _w.Create(Rule(distributor: depot))));
        Assert.Equal((PricingErrors.AccountDataUnavailable, 503), Answer(await Trial(null, depot)));
        _w.NothingWritten();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC27_the_cost_bearer_is_a_closed_list_and_no_choice_is_our_company(bool writes)
    {
        _w.Gate.ScopedRuleWritesEnabled = writes;
        foreach (var unknown in new[] { "both", "Şirketimiz", "own company" })
        {
            Assert.Equal((PricingErrors.CostBearerInvalid, 400), Answer(await _w.Create(Rule(bearer: unknown))));
        }

        _w.NothingWritten();

        var absent = await _w.Draft(Rule());
        Assert.Equal((PricingErrors.CostBearerInvalid, 400), Answer(await _w.Update(absent.Id, Edit(bearer: "both"))));
        Assert.Equal(PricingCostBearers.OwnCompany, absent.CostBearer);
        Assert.Equal(PricingCostBearers.OwnCompany, (await _w.Draft(Rule(bearer: PricingCostBearers.OwnCompany))).CostBearer);
        Assert.All(_w.Store, r => Assert.Null(r.CostBearer));                          // our company is never stored

        _w.Seed(1, 50);                                                                // a rule from before the field
        Assert.Equal(PricingCostBearers.OwnCompany, (await _w.Evaluate(null, null)).Rule!.CostBearer);
        Assert.Equal(PricingCostBearers.OwnCompany, Ok(await _w.P.Send(new GetPricingRuleByIdQuery(_w.Store[^1].Id))).Rule.CostBearer);
    }

    // ── AC-9: the write gate ─────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("false", false)]
    [InlineData("yes", false)]
    [InlineData("1", false)]
    [InlineData("true;", false)]
    [InlineData("true", true)]
    [InlineData("True", true)]
    public async Task AC9_only_true_opens_the_gate_for_the_three_new_choices(string? value, bool open)
    {
        var settings = new Dictionary<string, string?>();
        if (value is not null)
        {
            settings["Commercial:Pricing:ScopedRuleWritesEnabled"] = value;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        using var w = new RuleScopeWorld(configure: s => s.AddSingleton<IPricingScopedRuleSettings>(new ConfigurationPricingScopedRuleSettings(configuration)));
        var distributor = w.Account();

        foreach (var (input, code) in new[] { (Rule("AZ"), PricingErrors.DestinationNotEnabled), (Rule(distributor: distributor), PricingErrors.DistributorNotEnabled),
                     (Rule(bearer: PricingCostBearers.Distributor), PricingErrors.CostBearerNotEnabled) })
        {
            Assert.Equal(open ? (string.Empty, 201) : (code, 400), Answer(await w.Create(input)));
        }

        Assert.Equal(open ? 3 : 0, w.Store.Count);
        Assert.Equal((string.Empty, 201), Answer(await w.Create(Rule())));              // a rule without them never meets the gate
    }

    [Fact]
    public void AC9_the_service_ships_with_the_gate_closed_and_wired()
    {
        var api = Path.Combine(CrmSourceTree.ApplicationRoot(), "..", "Diten.CrmService.Api");
        var configuration = new ConfigurationBuilder().AddJsonFile(Path.GetFullPath(Path.Combine(api, "appsettings.json"))).Build();
        Assert.Equal("False", configuration[ConfigurationPricingScopedRuleSettings.Key]);
        foreach (var file in Directory.GetFiles(api, "appsettings*.json").Where(f => Path.GetFileName(f) != "appsettings.json"))
        {
            Assert.DoesNotContain("ScopedRuleWritesEnabled", File.ReadAllText(file));
        }

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        Assert.IsType<ConfigurationPricingScopedRuleSettings>(provider.GetRequiredService<IPricingScopedRuleSettings>());
        Assert.False(provider.GetRequiredService<IPricingScopedRuleSettings>().ScopedRuleWritesEnabled);
    }

    [Fact]
    public async Task AC9_behind_a_closed_gate_an_existing_scoped_rule_is_evaluated_revised_approved_and_retired()
    {
        var distributor = _w.Account();
        var v1 = await _w.Active(Rule("AZ", distributor, PricingCostBearers.Distributor));
        var waiting = await _w.Draft(Rule("KZ", distributor));
        _w.Gate.ScopedRuleWritesEnabled = false;

        Assert.Equal(v1.RuleKey, (await _w.Evaluate("AZ", distributor)).Rule!.RuleKey);
        Ok(await _w.Update(waiting.Id, Edit("KZ", distributor)));
        await _w.Approve(waiting.Id);
        var v2 = Ok(await _w.Update(v1.Id, Edit("AZ", distributor, PricingCostBearers.Distributor), revision: true));
        Assert.Equal((PricingCostBearers.Distributor, 2), (v2.CostBearer, v2.RuleVersion));
        await _w.Approve(v2.Id);
        Assert.Equal((2, 12), ((await _w.Evaluate("AZ", distributor)).Rule!.RuleVersion, (await _w.Evaluate("AZ", distributor)).Rule!.Specificity));
        var retirement = Ok(await _w.P.Send(new RequestPricingRuleRetirementCommand(v2.Id), PricingWorld.Marketing));
        await _w.Approve(retirement.Id);
        Assert.Null((await _w.Evaluate("AZ", distributor)).Rule);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC9_a_closed_gate_stops_a_new_distributor_cost_choice_on_an_edit_and_changes_nothing(bool revision)
    {
        var own = revision ? await _w.Active(Rule()) : await _w.Draft(Rule());
        var theirs = revision ? await _w.Active(Rule("AZ", bearer: PricingCostBearers.Distributor)) : await _w.Draft(Rule("AZ", bearer: PricingCostBearers.Distributor));
        _w.Gate.ScopedRuleWritesEnabled = false;
        var before = JsonSerializer.Serialize(_w.Store);

        Assert.Equal((PricingErrors.CostBearerNotEnabled, 400), Answer(await _w.Update(own.Id, Edit(bearer: PricingCostBearers.Distributor), revision)));
        Assert.Equal(before, JsonSerializer.Serialize(_w.Store));

        Assert.Equal(PricingCostBearers.OwnCompany, Ok(await _w.Update(theirs.Id, Edit(bearer: PricingCostBearers.OwnCompany), revision)).CostBearer);
    }

    // ── AC-10: the trial ─────────────────────────────────────────────────────────────────────────────────────────

    private Task<Diten.CrmService.Application.Common.Models.Response<EvaluationResult>> Trial(string? country, Guid? distributor)
        => _w.P.Send(new EvaluatePricingTrialQuery(new PricingTrialInput(PricingWorld.LeTr, null, null, null, null,
            [new PricingTrialLineInput(PricingWorld.Sku("TUT"), 20, null, 5m)], country, distributor)));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC10_the_trial_chooses_the_rule_an_order_would_and_saves_nothing(bool writes)
    {
        var (distributor, other) = (_w.Account(), _w.Account());
        var depot = _w.Account("wholesaler", distributor);
        _w.Seed(1, 50);
        _w.Seed(2, 45, "AZ");
        _w.Seed(3, 40, distributor: distributor);
        _w.Seed(4, 35, "AZ", distributor, bearer: PricingCostBearers.Distributor);
        _w.Gate.ScopedRuleWritesEnabled = writes;
        var before = JsonSerializer.Serialize(_w.Store);

        foreach (var (country, seller, key) in new (string?, Guid?, int)[] { (null, null, 1), ("AZ", null, 2), (" az ", other, 2), ("KZ", distributor, 3), ("AZ", distributor, 4) })
        {
            var rule = Ok(await Trial(country, seller)).Lines[0].Rule!;
            Assert.Equal((RuleScopeWorld.Key(key), key == 4 ? PricingCostBearers.Distributor : PricingCostBearers.OwnCompany), (rule.RuleKey, rule.CostBearer));
            Assert.Equal(key, await _w.Applied(country?.Trim(), seller));
        }

        Assert.Equal((PricingErrors.DistributorInvalid, 400), Answer(await Trial("AZ", depot)));
        Assert.Equal((PricingErrors.DistributorInvalid, 400), Answer(await Trial("AZ", _w.Account("pharmacy"))));
        Assert.Equal((PricingErrors.Invalid, 400), Answer(await Trial("AZE", null)));
        Assert.Equal(before, JsonSerializer.Serialize(_w.Store));
        Assert.Empty(_w.P.Log.Store);
        Assert.Empty(_w.P.Audit.Bodies);
    }

    // ── AC-15, AC-26: what the people read ───────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC15_the_change_log_of_a_new_rule_shows_its_country_its_distributor_and_its_cost_bearer()
    {
        var distributor = _w.Account(name: "Baku Pharma");
        var code = _w.P.Accounts.Items.Single(a => a.Id == distributor).AccountCode;
        var scoped = await _w.Draft(Rule(" az ", distributor, PricingCostBearers.Distributor));
        var general = await _w.Draft(Rule());

        string? Of(Guid id, string field) => _w.Changes(id, PricingChangeActions.Created).SingleOrDefault(c => c.Field == field)?.New;
        Assert.Equal(("AZ", code, PricingCostBearers.Distributor), (Of(scoped.Id, "destinationCountry"), Of(scoped.Id, "distributor"), Of(scoped.Id, "costBearer")));
        Assert.Equal((null, null, PricingCostBearers.OwnCompany), (Of(general.Id, "destinationCountry"), Of(general.Id, "distributor"), Of(general.Id, "costBearer")));
    }

    [Fact]
    public async Task AC26_the_approval_text_shows_the_country_and_the_distributor_of_the_rule()
    {
        async Task<string> Text(PricingRuleInput input)
        {
            Ok(await _w.Submit((await _w.Draft(input)).Id));
            return _w.P.Workflow.Starts.Last().DisplayContext.Subtitle!;
        }

        var distributor = _w.Account(name: "Baku Pharma");
        Assert.Equal("create · v1 · AZ · Baku Pharma · own-company", await Text(Rule("AZ", distributor)));
        Assert.Equal("create · v1 · AZ · distributor", await Text(Rule("AZ", bearer: PricingCostBearers.Distributor)));
        Assert.Equal("create · v1 · Baku Pharma · own-company", await Text(Rule(distributor: distributor)));
        Assert.Equal("create · v1 · own-company", await Text(Rule()));
        Assert.All(_w.P.Workflow.Starts, s => Assert.True(s.DisplayContext.Subtitle!.Length <= 300));
    }
}
