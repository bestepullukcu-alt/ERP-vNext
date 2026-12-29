using System.Reflection;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.Evaluation;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Queries;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.RuleScopeWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>The world's accounts, one of which is no longer there after a number of bulk reads that asked for it.</summary>
public class VanishingAccounts : DispatchProxy
{
    private Control _control = null!;

    internal sealed class Control
    {
        public IAccountRepository Inner { get; private set; } = null!;
        public Guid Account { get; private set; }
        public int Left { get; set; } = int.MaxValue;

        public void VanishAfter(Guid account, int reads) => (Account, Left) = (account, reads);

        /// <summary>In front of the account store the world has registered.</summary>
        public void Register(IServiceCollection services)
        {
            Inner = (IAccountRepository)services.Last(d => d.ServiceType == typeof(IAccountRepository)).ImplementationInstance!;
            var proxy = Create<IAccountRepository, VanishingAccounts>();
            ((VanishingAccounts)(object)proxy)._control = this;
            services.AddSingleton(proxy);
        }
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name == nameof(IAccountRepository.ListByIdsAsync) && args![1] is IReadOnlyCollection<Guid> ids && ids.Contains(_control.Account)
            && _control.Left-- <= 0)
        {
            args = [args[0], ids.Where(id => id != _control.Account).ToList(), args[2]];
        }

        return targetMethod.Invoke(_control.Inner, args);
    }
}

/// <summary>
/// MOD-0156-FU03 DL-3 — the rules of a sub-distributor's main distributor (§4.2, S-X): the seller's rule, then the main's, then the
/// country's, then the general one (AC-37), in the evaluation, in the unknown-country finding and in the rule trial. Every rule that has
/// to lose has the lower key and starts no later, so a lost order of preference shows as the wrong rule.
/// </summary>
public sealed class PricingRuleScopeMainDistributorTests : IDisposable
{
    private const int General = 1, Country = 2, Main = 3, MainCountry = 4, Seller = 5, Unrelated = 0;
    private readonly RuleScopeWorld _w = new();
    private readonly Guid _main, _sub, _other;

    public PricingRuleScopeMainDistributorTests()
    {
        _w.SeedPrices();
        (_main, _sub, _other) = (_w.Account(), _w.Account(), _w.Account());
        _w.Link(_sub, _main);
    }

    public void Dispose() => _w.Dispose();

    private static int? KeyOf(Guid? key) => key is { } k ? BitConverter.ToInt32(k.ToByteArray(), 0) : null;

    private async Task<EvaluatedLine> Evaluate(string? country, Guid? seller, Guid? main, bool unknown = false)
        => Assert.Single((await _w.P.Get<IPricingEvaluator>().EvaluateAsync(
            Request(_w.Today, country, seller, 5m) with { MainDistributorAccountId = main, DestinationUnknown = unknown })).Lines);

    private Task<Response<PricingTrialDto>> Trial(string? country, Guid? distributor)
        => _w.P.Send(new EvaluatePricingTrialQuery(new PricingTrialInput(PricingWorld.LeTr, null, null, null, null,
            [new PricingTrialLineInput(PricingWorld.Sku("TUT"), 20, null, 5m)], country, distributor)));

    /// <summary>The rule the evaluation and the trial choose — the same one.</summary>
    private async Task<int?> Chosen(string? country = "AZ")
    {
        var evaluated = KeyOf((await Evaluate(country, _sub, _main)).Rule?.RuleKey);
        Assert.Equal(evaluated, KeyOf(Ok(await Trial(country, _sub)).Lines[0].Rule?.RuleKey));
        return evaluated;
    }

    // ── AC-37: whose rule ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_the_seller_s_rule_then_the_main_s_then_the_country_s_then_the_general_one()
    {
        _w.Seed(Unrelated, 50, "AZ", _other);
        Assert.Null(await Chosen());

        _w.Seed(General, 50);
        Assert.Equal(General, await Chosen());

        _w.Seed(Country, 45, "AZ", from: _w.Today.AddDays(-1));
        Assert.Equal(Country, await Chosen());

        _w.Seed(Main, 40, distributor: _main);
        Assert.Equal(Main, await Chosen());

        _w.Seed(MainCountry, 35, "AZ", _main, from: _w.Today.AddDays(-1));           // within one match the sum of the criteria decides
        Assert.Equal((MainCountry, Main), (await Chosen(), await Chosen("KZ")));

        _w.Seed(Seller, 30, distributor: _sub);                                      // 8 against the main's 13: whose rule comes first
        Assert.Equal((Seller, Seller), (await Chosen(), await Chosen("KZ")));
    }

    [Fact]
    public async Task AC37_the_seller_s_rule_beats_the_same_rule_of_the_main_that_started_the_same_day()
    {
        var day = _w.Today.AddDays(-3);
        _w.Seed(Main, 40, "AZ", _main, day);
        _w.Seed(Seller, 30, "AZ", _sub, day);

        Assert.Equal(Seller, await Chosen());
        Assert.Equal(Main, KeyOf((await Evaluate("AZ", _main, null)).Rule!.RuleKey));  // the main itself never gets its sub-distributor's
    }

    [Fact]
    public async Task AC37_without_a_main_or_of_a_main_s_own_main_no_other_distributor_s_rule_is_a_candidate()
    {
        var top = _w.Account();
        _w.Link(_main, top);                                                         // one step only: the main of the main is nobody to the seller
        _w.Seed(Unrelated, 50, distributor: top);
        Assert.Null(await Chosen());
        Assert.Null((await Evaluate("AZ", _sub, null)).Rule);
        Assert.Null((await Evaluate("AZ", null, null)).Rule);
        Assert.Equal(Unrelated, KeyOf(Ok(await Trial("AZ", _main)).Lines[0].Rule!.RuleKey));
    }

    // ── AC-37: the trial ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_the_trial_reads_the_main_as_a_rule_names_it_and_nothing_is_guessed_without_one()
    {
        var (seller, branch) = (_w.Account(), _w.Account());
        var depot = _w.Account("wholesaler", _main);
        _w.Seed(General, 50);
        _w.Seed(Main, 40, distributor: _main);
        Assert.Equal(General, KeyOf(Ok(await Trial(null, seller)).Lines[0].Rule!.RuleKey));

        _w.Link(branch, depot);                                                      // the link names a depot: a rule can only name who sells through it
        Assert.Equal(Main, KeyOf(Ok(await Trial(null, branch)).Lines[0].Rule!.RuleKey));

        _w.Link(branch, _other);                                                     // two mains: neither
        Assert.Equal(General, KeyOf(Ok(await Trial(null, branch)).Lines[0].Rule!.RuleKey));
    }

    [Fact]
    public async Task AC37_unreadable_relationships_refuse_the_trial_and_never_mean_no_main_distributor()
    {
        _w.Seed(General, 50);
        _w.Seed(Main, 40, distributor: _main);
        _w.P.Relationships.Down = true;

        Assert.Equal((PricingErrors.AccountDataUnavailable, 503), Answer(await Trial(null, _sub)));
        Assert.Equal(General, KeyOf(Ok(await Trial(null, null)).Lines[0].Rule!.RuleKey));  // no distributor asked: nobody is read
    }

    /// <summary>The account is gone after any number of reads: the trial is the one before that or the refusal, never "no main".</summary>
    [Fact]
    public async Task AC37_a_distributor_that_vanishes_while_the_trial_reads_is_refused_and_never_without_its_main()
    {
        var accounts = new VanishingAccounts.Control();
        using var w = new RuleScopeWorld(configure: accounts.Register);
        w.SeedPrices();
        var (main, sub) = (w.Account(), w.Account());
        w.Link(sub, main);
        w.Seed(General, 50);
        w.Seed(Main, 40, distributor: main);

        var answers = new List<string>();
        for (var reads = 0; answers.Count == 0 || answers[^1] != "3"; reads++)
        {
            Assert.InRange(reads, 0, 20);
            accounts.VanishAfter(sub, reads);
            var trial = await w.P.Send(new EvaluatePricingTrialQuery(new PricingTrialInput(PricingWorld.LeTr, "TR", null, null, null,
                [new PricingTrialLineInput(PricingWorld.Sku("TUT"), 20, null, 5m)], null, sub)));
            answers.Add(trial.IsSuccessful ? $"{KeyOf(trial.Data!.Lines[0].Rule?.RuleKey)}" : $"{trial.StatusCode} {trial.Errors![0]}");
        }

        Assert.True(answers.Count >= 3, string.Join(", ", answers));                  // the check's read and the main's read are both passed
        Assert.All(answers.SkipLast(1), a => Assert.Equal($"400 {PricingErrors.DistributorInvalid}", a));
    }

    // ── the unknown country (§4.3) with a main distributor ───────────────────────────────────────────────────────

    /// <summary>For every set of rules: the finding is written exactly when the order of some country would have got a country's rule.</summary>
    [Fact]
    public void The_unknown_country_finding_is_written_exactly_when_a_country_s_rule_would_have_been_chosen()
    {
        PricingRule[] kinds =
        [
            Entity(1, 1), Entity(2, 1, "AZ"), Entity(3, 1, distributor: _main), Entity(4, 1, "AZ", _main), Entity(5, 1, distributor: _sub),
            Entity(6, 1, "AZ", _sub), Entity(7, 1, "AZ", _other), Entity(8, 1, distributor: _main, from: _w.Today)
        ];
        var found = 0;
        for (var set = 0; set < 1 << kinds.Length; set++)
        {
            var rules = kinds.Where((_, i) => (set & (1 << i)) != 0).ToList();
            var applied = RuleSpecificity.Pick(rules, _w.Today, null, null, _sub, _main);
            Assert.True(applied is null or { DestinationCountryCode: null });

            var expected = RuleSpecificity.Pick(rules, _w.Today, null, "AZ", _sub, _main)?.DestinationCountryCode is not null;
            Assert.True(expected == RuleSpecificity.CountryRuleCouldWin(rules, _w.Today, null, _sub, applied, _main), string.Join(' ', rules.Select(r => KeyOf(r.RuleKey))));
            found += expected ? 1 : 0;
        }

        Assert.InRange(found, 1, (1 << kinds.Length) - 1);
    }

    [Fact]
    public async Task The_seller_s_rule_leaves_no_question_about_a_country_rule_of_the_main_and_the_main_s_own_does()
    {
        _w.Seed(Main, 40, distributor: _main);
        _w.Seed(MainCountry, 35, "AZ", _main);
        var line = await Evaluate(null, _sub, _main, unknown: true);
        Assert.Equal((Main, PricingReasonCodes.DestinationUnknown), (KeyOf(line.Rule!.RuleKey), Assert.Single(line.Findings).Code));

        _w.Seed(Seller, 30, distributor: _sub);
        line = await Evaluate(null, _sub, _main, unknown: true);
        Assert.Equal((Seller, 0), (KeyOf(line.Rule!.RuleKey), line.Findings.Count));
    }
}
