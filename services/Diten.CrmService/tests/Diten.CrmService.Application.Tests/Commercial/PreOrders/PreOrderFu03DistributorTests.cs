using System.Reflection;
using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Queries;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>
/// MOD-0156-FU03 DL-3 — the order's distributor chooses the rule, on the production handlers and the production evaluator (the stores in
/// memory): AC-23, AC-24, AC-30, AC-31, AC-32, AC-37. The rule keys tell which rule was chosen; a rule that has to lose has the lower key.
/// </summary>
public sealed class PreOrderFu03DistributorTests : PreOrderTestBase
{
    private const int General = 1, Turkey = 2, OfMain = 3, OfSeller = 4, Unrelated = 0;
    private readonly PreOrderMailTests.DedupingPlatform _platform;
    private readonly PreOrderDocumentTests.RecordingRenderer _renderer;
    private readonly Guid _main, _sub, _depot;
    private int _code;

    private readonly VanishingAccounts.Control _vanishing;

    public PreOrderFu03DistributorTests() : this(new(), new(), new()) { }

    private PreOrderFu03DistributorTests(PreOrderMailTests.DedupingPlatform platform, PreOrderDocumentTests.RecordingRenderer renderer,
        VanishingAccounts.Control vanishing)
        : base(services =>
        {
            vanishing.Register(services);
            PreOrderMailTests.Wire(platform, null)(services);
            services.AddSingleton<IPreOrderDocumentRenderer>(renderer);
            services.AddSingleton<IPreOrderDocumentStore>(new PreOrderDocumentTests.FakeDocumentStore());
            services.AddScoped<IPreOrderDocumentProducer, PreOrderDocumentProducer>();
        })
    {
        (_platform, _renderer, _vanishing) = (platform, renderer, vanishing);
        W.Rules.Store.Clear();
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.AutoWithinLimits;
        _main = Account("Ana");
        _sub = Account("Alt");
        _depot = Account("Alt Depo", _sub);
        W.Relationships.Items.Add(new AccountRelationship
        {
            TenantId = PreOrderWorld.Tenant, SourceAccountId = _sub, TargetAccountId = _main, RelationshipType = SellerResolver.SubDistributorRelationship,
            Status = "active"
        });
    }

    // ── AC-23: the preview and the submission ────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC23_the_preview_with_a_depot_and_the_submission_choose_the_rule_of_the_same_distributor()
    {
        Seed(General, 50);
        Seed(Turkey, 45, "TR");
        Seed(OfSeller, 40, distributor: _sub, soft: 4);

        var preview = Ok(await Preview(_depot));
        var line = Assert.Single(preview.Lines);
        Assert.Equal((OfSeller, PreviewRuleStates.Final, _sub), (KeyOf(line.RuleKey), preview.RuleState, preview.Distributor!.AccountId));
        Assert.Equal(PricingReasonCodes.DiscountSoftExceeded, Assert.Single(line.Findings).Code);

        var stored = await Sent(_depot);
        Assert.Equal((OfSeller, preview.RuleSetFingerprint), (KeyOf(stored.Lines[0].RuleRef!.RuleKey), stored.Evaluation!.RuleSetFingerprint));
        Assert.Equal((preview.Outcome, preview.ApprovalRequired, true), (stored.Evaluation.Outcome, stored.ApprovalRequirement!.Required, preview.ApprovalRequired));
        Assert.Equal(line.Findings.Select(f => f.Code), stored.Lines[0].Findings.Select(f => f.Code));

        foreach (var depot in new Guid?[] { null, PreOrderWorld.Depot })              // without a depot and through another distributor
        {
            Assert.Equal(Turkey, KeyOf(Ok(await Preview(depot)).Lines[0].RuleKey));
        }

        Assert.Equal(Turkey, KeyOf((await Sent(PreOrderWorld.Depot)).Lines[0].RuleRef!.RuleKey));
    }

    [Fact]
    public async Task AC23_the_hard_limit_of_the_distributor_s_rule_is_in_the_preview_and_refuses_the_submission()
    {
        Seed(General, 50);
        Seed(OfSeller, 4, distributor: _sub);

        Assert.Equal(PricingOutcomes.Hard, Ok(await Preview(_depot)).Outcome);
        var refused = await Submit(await Signed(_depot));
        Assert.Equal((422, PreOrderErrors.HardLimit), (refused.StatusCode, Code(refused)));
    }

    // ── AC-37: the main distributor ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC37_the_order_and_the_trial_of_a_sub_distributor_choose_the_same_rule()
    {
        var day = W.Today.AddDays(-2);
        var steps = new (int Key, string? Country, Guid? Distributor, int Chosen)[]
        {
            (General, null, null, General), (Unrelated, "TR", PreOrderWorld.Depot, General), (Turkey, "TR", null, Turkey), (OfMain, null, _main, OfMain),
            (OfSeller, null, _sub, OfSeller)
        };
        foreach (var (key, country, distributor, chosen) in steps)
        {
            Seed(key, 50, country, distributor, from: day);

            var preview = KeyOf(Ok(await Preview(_depot)).Lines[0].RuleKey);
            var order = KeyOf((await Sent(_depot)).Lines[0].RuleRef!.RuleKey);
            var trial = Ok(await W.Send(new EvaluatePricingTrialQuery(new PricingTrialInput(PreOrderWorld.LeTr, "TR", null, null, null,
                [new PricingTrialLineInput(PricingWorld.Sku("TUT"), 20, null, 5m)], "TR", _sub)), PreOrderWorld.Rep));
            Assert.Equal((chosen, chosen, chosen), (preview, order, KeyOf(trial.Lines[0].Rule!.RuleKey)));
        }
    }

    /// <summary>The depot sells itself and has no parent, so only the question about its main distributor reads the links.</summary>
    [Fact]
    public async Task AC37_unreadable_relationships_refuse_the_preview_and_the_submission_and_change_nothing()
    {
        Seed(General, 50);
        var draft = await Signed(PreOrderWorld.Depot);
        var before = JsonSerializer.Serialize(W.Stored(draft));
        W.Relationships.Down = true;

        var preview = await Preview(PreOrderWorld.Depot);
        var submitted = await Submit(draft);

        Assert.Equal((503, PreOrderErrors.ContextUnavailable), (preview.StatusCode, Code(preview)));
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), (submitted.StatusCode, Code(submitted)));
        Assert.Equal(before, JsonSerializer.Serialize(W.Stored(draft)));
        Assert.True((await Preview(null)).IsSuccessful);

        W.Relationships.Down = false;
        Ok(await Submit(draft));
    }

    /// <summary>The distributor is gone after any number of reads: the main's rule or the depot's refusal, never the general rule.</summary>
    [Fact]
    public async Task AC37_a_distributor_that_vanishes_while_the_order_reads_is_refused_and_never_without_its_main()
    {
        Seed(General, 50);
        Seed(OfMain, 40, distributor: _main);
        foreach (var submission in new[] { false, true })
        {
            var draft = submission ? await Signed(_sub) : Guid.Empty;
            var before = submission ? JsonSerializer.Serialize(W.Stored(draft)) : null;
            var answers = new List<string>();
            for (var reads = 0; answers.Count == 0 || answers[^1] != "3"; reads++)
            {
                Assert.InRange(reads, 0, 20);
                _vanishing.VanishAfter(_sub, reads);
                if (submission)
                {
                    var sent = await Submit(draft);
                    answers.Add(sent.IsSuccessful ? $"{KeyOf(W.Stored(draft).Lines[0].RuleRef?.RuleKey)}" : $"{sent.StatusCode} {Code(sent)}");
                    Assert.True(sent.IsSuccessful || before == JsonSerializer.Serialize(W.Stored(draft)));
                }
                else
                {
                    var preview = await Preview(_sub);
                    answers.Add(preview.IsSuccessful ? $"{KeyOf(preview.Data!.Lines[0].RuleKey)}" : $"{preview.StatusCode} {Code(preview)}");
                }
            }

            _vanishing.VanishAfter(Guid.Empty, int.MaxValue);
            Assert.True(answers.Count >= 3, string.Join(", ", answers));              // the depot's read and the main's read are both passed
            Assert.All(answers.SkipLast(1), a => Assert.Equal($"400 {PreOrderErrors.DepotInvalid}", a));
        }
    }

    // ── AC-24: what the preview still needs ──────────────────────────────────────────────────────────────────────

    /// <summary>§4.3.1, every row: pharmacy given, depot given, a country's rule, a distributor's rule.</summary>
    [Theory]
    [InlineData(false, false, false, false, "final")]
    [InlineData(false, false, false, true, "depot-required")]
    [InlineData(false, false, true, false, "pharmacy-required")]
    [InlineData(false, false, true, true, "pharmacy-required")]
    [InlineData(false, true, false, false, "final")]
    [InlineData(false, true, false, true, "final")]
    [InlineData(false, true, true, false, "pharmacy-required")]
    [InlineData(false, true, true, true, "pharmacy-required")]
    [InlineData(true, false, false, false, "final")]
    [InlineData(true, false, false, true, "depot-required")]
    [InlineData(true, false, true, false, "final")]
    [InlineData(true, false, true, true, "depot-required")]
    [InlineData(true, true, false, false, "final")]
    [InlineData(true, true, false, true, "final")]
    [InlineData(true, true, true, false, "final")]
    [InlineData(true, true, true, true, "final")]
    public async Task AC24_the_preview_says_whether_its_rules_are_final_or_what_is_missing(bool pharmacy, bool depot, bool country, bool distributor, string expected)
    {
        Seed(General, 50);
        if (country)
        {
            Seed(Turkey, 45, "TR");
        }

        if (distributor)
        {
            Seed(OfSeller, 40, distributor: _sub);
        }

        var preview = Ok(await Preview(depot ? _depot : null, pharmacy ? PreOrderWorld.Pharmacy : null));

        Assert.Equal(expected, preview.RuleState);
        Assert.Equal(expected, JsonSerializer.SerializeToElement(preview, Web).GetProperty("ruleState").GetString());
    }

    [Fact]
    public async Task AC24_only_a_rule_in_force_for_our_company_and_a_previewed_product_counts_and_one_rule_with_both_criteria_counts_twice()
    {
        foreach (var (country, distributor) in new[] { ("TR", (Guid?)null), (null, _sub), ("TR", _sub) })
        {
            Seed(5, 40, country, distributor, from: W.Today.AddDays(1));
            Seed(6, 40, country, distributor, to: W.Today.AddDays(-1));
            Seed(7, 40, country, distributor).Status = PricingRuleStatuses.InReview;
            Seed(8, 40, country, distributor).SkuId = PricingWorld.Sku("ALM");
            Seed(9, 40, country, distributor).LegalEntityId = PreOrderWorld.LeAe;
            Seed(10, 40, country, distributor).TenantId = PreOrderWorld.OtherTenant;
        }

        Assert.Equal(PreviewRuleStates.Final, Ok(await Preview(null, null)).RuleState);
        Assert.Equal(PreviewRuleStates.PharmacyRequired, Ok(await Preview(null, null, "TUT", "ALM")).RuleState);
        Assert.Equal(PreviewRuleStates.Final, Ok(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(null, [])), PreOrderWorld.Rep)).RuleState);

        Seed(11, 40, "TR", _sub, from: W.Today, to: W.Today);
        Assert.Equal(PreviewRuleStates.PharmacyRequired, Ok(await Preview(null, null)).RuleState);
        Assert.Equal(PreviewRuleStates.DepotRequired, Ok(await Preview(null)).RuleState);
    }

    // ── AC-30, AC-31: who bears the cost ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC30_every_line_keeps_the_choice_of_its_own_rule_whatever_happens_to_the_rule_later()
    {
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.Always;
        Seed(General, 50);                                                            // no choice stored = our company
        var chosen = Seed(OfSeller, 40, distributor: _sub, bearer: PricingCostBearers.Distributor);
        var general = Seed(6, 50, sku: "ALM", bearer: PricingCostBearers.Distributor);
        Seed(7, 40, "TR", sku: "ALM");
        Seed(8, 50, sku: "GLU");

        var id = await Signed(_depot, Line("TUT", 20, (10, 2), 5m), Line("ALM", 20), Line("GLU", 20), Line("URO", 20));
        Assert.All(W.Stored(id).Lines, l => Assert.Null(l.RuleRef));                 // a draft has no rule
        Ok(await Submit(id));
        string?[] expected = [PricingCostBearers.Distributor, PricingCostBearers.OwnCompany, PricingCostBearers.OwnCompany, null];
        Assert.Equal(expected, Bearers(id));

        chosen.CostBearer = general.CostBearer = null;
        chosen.RuleVersion = 2;
        W.Rules.Store.RemoveAll(r => r.SkuId == PricingWorld.Sku("GLU"));
        Ok(await W.Send(new GetPreOrderByIdQuery(id), PreOrderWorld.Rep));
        Assert.Equal(expected, Bearers(id));
        Ok(await Decide(id, PreOrderDecisions.Approve));
        Assert.Equal(expected, Bearers(id));
    }

    [Fact]
    public async Task AC31_an_order_without_a_distributor_is_our_company_s_cost_and_a_line_without_a_rule_has_none()
    {
        Seed(General, 50, bearer: PricingCostBearers.Distributor);
        var result = await W.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(PreOrderWorld.Tenant, PreOrderWorld.LeTr, "TR", W.Today,
            PriceTiers.PharmacistPurchase, null, [new EvaluationLine(1, PricingWorld.Sku("TUT"), 20), new EvaluationLine(2, PricingWorld.Sku("ALM"), 20)]));
        Assert.Equal(PricingCostBearers.Distributor, result.Lines[0].Rule!.CostBearer);

        foreach (var (distributor, expected) in new[]
                 {
                     (null, PricingCostBearers.OwnCompany), (new PreOrderDistributor { AccountId = _sub }, PricingCostBearers.Distributor)
                 })
        {
            var order = new PreOrder { Distributor = distributor, Lines = [new PreOrderLine { LineNo = 1 }, new PreOrderLine { LineNo = 2 }] };
            PreOrderPricing.Apply(order, result);
            Assert.Equal((expected, null), (order.Lines[0].RuleRef!.CostBearer, order.Lines[1].RuleRef));
        }
    }

    // ── AC-32: who never sees it ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC32_no_response_document_or_mail_carries_who_bears_the_cost()
    {
        const string marker = "zz-cost-marker";
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.Always;
        Seed(OfSeller, 40, distributor: _sub, bearer: PricingCostBearers.Distributor);
        var seen = new List<string>();
        void See(object response) => seen.Add(JsonSerializer.Serialize(response, Web));

        See(Ok(await Preview(_depot)));
        See(Ok(await W.Send(new GetPreOrderContextQuery(_depot), PreOrderWorld.Rep)));
        var id = await Signed(_depot);
        See(Ok(await Submit(id)));
        Assert.Equal(PricingCostBearers.Distributor, Assert.Single(Bearers(id)));
        W.Orders.Store.Single(o => o.Id == id).Lines[0].RuleRef!.CostBearer = marker;   // a value no text has by chance
        See(Ok(await W.Send(new GetPreOrderByIdQuery(id), PreOrderWorld.Rep)));
        See(Ok(await W.Send(new GetPreOrderListQuery(null, null, null, null, null, null, null, null, null, false, null, null, null), PreOrderWorld.Rep)));
        See(Ok(await W.Send(new GetPharmacyOrderHistoryQuery(id), PreOrderWorld.Rep)));
        See(Ok(await Decide(id, PreOrderDecisions.Approve)));
        Assert.Equal(PreOrderStatuses.Transmitted, W.Stored(id).Status);
        Assert.Equal(marker, Assert.Single(Bearers(id)));

        Assert.Equal(PreOrderDocumentCopies.All.OrderBy(c => c), _renderer.Calls.Select(c => c.Copy).Distinct().OrderBy(c => c));
        seen.AddRange(_renderer.Calls.Select(c => JsonSerializer.Serialize(c)));
        seen.AddRange(PreOrderDocumentCopies.All.Select(c => string.Join('\n', _renderer.Text(c))));
        Assert.Contains(_platform.Requests, r => r.To.Any(t => t.Email is not null));
        seen.AddRange(_platform.Requests.Select(r => JsonSerializer.Serialize(r)));
        Assert.All(seen, text =>
        {
            Assert.DoesNotContain("costBearer", text, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(marker, text, StringComparison.Ordinal);
        });
    }

    /// <summary>Every answer of MOD-0168 and the document's model, by their types: the stored line is in none of them.</summary>
    [Fact]
    public void AC32_no_response_type_of_the_pre_orders_and_no_document_model_can_carry_it()
    {
        var answers = typeof(PreOrderDto).Assembly.GetTypes()
            .Where(t => t.Namespace?.StartsWith("Diten.CrmService.Application.Features.Commercial.PreOrders", StringComparison.Ordinal) == true)
            .SelectMany(t => t.GetInterfaces()).Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
            .Select(i => i.GetGenericArguments()[0]).Append(typeof(PreOrderDocumentModel)).ToHashSet();
        Assert.Contains(typeof(Response<PreOrderDto>), answers);
        Assert.Contains(typeof(Response<PreOrderPreviewDto>), answers);

        var reached = new HashSet<Type>();
        foreach (var answer in answers)
        {
            Walk(answer, reached);
        }

        Assert.Contains(typeof(PreOrderFinding), reached);                            // the walk does go down to the lines
        Assert.Empty(reached.SelectMany(t => t.GetProperties().Where(p => p.Name.Contains("Bearer", StringComparison.OrdinalIgnoreCase)).Select(p => t.Name + "." + p.Name)));
    }

    /// <summary>The stored line and the one that is sent out have the same members, the cost bearer apart — nothing else was lost.</summary>
    [Fact]
    public async Task AC32_the_line_of_the_response_is_the_stored_line_without_it()
    {
        Seed(OfSeller, 40, distributor: _sub, soft: 4, bearer: PricingCostBearers.Distributor);
        var id = await Signed(_depot);
        var answer = Ok(await Submit(id));

        var stored = JsonSerializer.Serialize(W.Stored(id).Lines, Web);
        Assert.Contains(",\"costBearer\":\"distributor\"", stored);
        Assert.Equal(stored.Replace(",\"costBearer\":\"distributor\"", string.Empty), JsonSerializer.Serialize(answer.Lines, Web));
    }

    private static void Walk(Type type, HashSet<Type> reached)
    {
        foreach (var inner in type.IsArray ? [type.GetElementType()!] : type.GetGenericArguments())
        {
            Walk(inner, reached);
        }

        if (type.Namespace?.StartsWith("Diten.", StringComparison.Ordinal) != true || !reached.Add(type))
        {
            return;
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            Walk(property.PropertyType, reached);
        }
    }

    // ── the steps ────────────────────────────────────────────────────────────────────────────────────────────────

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private static int? KeyOf(Guid? key) => key is { } k ? BitConverter.ToInt32(k.ToByteArray(), 0) : null;

    private string?[] Bearers(Guid id) => W.Stored(id).Lines.OrderBy(l => l.LineNo).Select(l => l.RuleRef?.CostBearer).ToArray();

    private PricingRule Seed(int key, decimal hard, string? country = null, Guid? distributor = null, decimal? soft = null, DateOnly? from = null,
        DateOnly? to = null, string? bearer = null, string sku = "TUT")
    {
        var rule = RuleScopeWorld.Entity(key, hard, country, distributor, from, to, bearer);
        (rule.SkuId, rule.SkuCode, rule.MaxDiscountPct.Soft) = (PricingWorld.Sku(sku), "LS-" + sku, soft);
        W.Rules.Store.Add(rule);
        return rule;
    }

    private Task<Response<PreOrderPreviewDto>> Preview(Guid? depot) => Preview(depot, PreOrderWorld.Pharmacy);

    private Task<Response<PreOrderPreviewDto>> Preview(Guid? depot, Guid? pharmacy, params string[] skus)
        => W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(pharmacy,
            skus.Length == 0 ? [Line("TUT", 20, (10, 2), 5m)] : skus.Select(s => Line(s)).ToList(), depot)), PreOrderWorld.Rep);

    private async Task<Guid> Signed(Guid depot, params PreOrderLineInput[] lines)
    {
        var draft = (await Draft(input: Input(depot, null, lines))).Id;
        await Sign(draft);
        return draft;
    }

    private async Task<PreOrder> Sent(Guid depot) => W.Stored(Ok(await Submit(await Signed(depot))).Id);

    private Guid Account(string name, Guid? parent = null)
    {
        var account = new AccountRow
        {
            Id = Guid.NewGuid(), TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = $"DL3-{++_code:D3}", AccountType = "distributor",
            ParentAccountId = parent, CountryRef = "TR", AddressLine = "Cad. 5", ResponsiblePersonEmail = "depo@fu03.test", Status = "active"
        };
        W.Accounts.Items.Add(account);
        return account.Id;
    }
}
