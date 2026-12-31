using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Infrastructure;
using Diten.CrmService.Infrastructure.Commercial;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-2 — an order is priced from the last valid list of the distributor that sells it, when the tenant says so: AC-5…AC-10,
/// AC-15, AC-22, AC-36, AC-38, AC-43, on the production handlers with the stores in memory. The real Mongo part (AC-21, AC-23, AC-35) is
/// <see cref="PreOrderFu02PriceSourceMongoTests"/>.</summary>
public sealed class PreOrderFu02PriceSourceTests : PreOrderTestBase
{
    private const decimal OwnPrice = 412.60m;                                          // TUT in our company's list
    private int _code;

    private Guid Account(string name, Guid? parent = null, string? country = "TR") => Add(W, name, parent, country, ++_code);

    private static Guid Add(PreOrderWorld w, string name, Guid? parent, string? country, int code)
    {
        var account = new AccountRow
        {
            Id = Guid.NewGuid(), TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = $"PS-{code:D3}", AccountType = "distributor",
            ParentAccountId = parent, CountryRef = country, ResponsiblePersonEmail = "depo@fu02.test", Status = "active"
        };
        w.Accounts.Items.Add(account);
        return account.Id;
    }

    private void Link(Guid sub, Guid main) => W.Relationships.Items.Add(new AccountRelationship
    {
        TenantId = PreOrderWorld.Tenant, SourceAccountId = sub, TargetAccountId = main, RelationshipType = SellerResolver.SubDistributorRelationship, Status = "active"
    });

    /// <summary>A published list of a distributor's side; <paramref name="ended"/> = its last day was yesterday.</summary>
    private PriceList List(Guid owner, Guid distributor, decimal price, bool ended = false, string currency = "TRY", string sku = "TUT")
    {
        var list = new PriceList
        {
            TenantId = PreOrderWorld.Tenant, Name = "Liste " + price.ToString("0"), LegalEntityId = PreOrderWorld.LeTr, CountryCode = "TR", Currency = currency,
            Kind = PriceListKinds.Company, ValidFrom = W.Today.AddDays(-10), ValidTo = ended ? W.Today.AddDays(-1) : null, Status = PriceListStatuses.Published,
            SellerAccountId = owner, SellerAccountName = W.Accounts.Items.Single(a => a.Id == owner).AccountName, DistributorAccountId = distributor, ItemCount = 1
        };
        list.FamilyId = list.Id;
        W.PriceLists.Store.Add(list);
        W.PriceItems.Store.Add(new PriceListItem
        {
            TenantId = PreOrderWorld.Tenant, PriceListId = list.Id, SkuId = PricingWorld.Sku(sku), SkuCode = "LS-" + sku, DepotPrice = price - 10m,
            PharmacistPurchasePrice = price, PublicPrice = price + 10m, VatRate = 10m
        });
        return list;
    }

    private void FromSeller(bool on = true) => W.Settings.Store.Single().PriceSource = on ? PreOrderPriceSources.SellerList : null;

    private void NoListOfOurs() => W.PriceLists.Store.RemoveAll(l => l.SellerAccountId is null);

    private static PreOrderInput For(Guid? depot, params PreOrderLineInput[] lines) => Input(lines: lines) with { DepotAccountId = depot };

    private async Task<PreOrderContextDto> Context(Guid? depot) => Ok(await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep));

    private Task<Response<PreOrderPreviewDto>> Preview(Guid? depot, params PreOrderLineInput[] lines)
        => W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(PreOrderWorld.Pharmacy, lines.Length == 0 ? [Line("TUT", 20, (10, 2), 5m)] : lines, depot)), PreOrderWorld.Rep);

    private static string Json(object? value) => JsonSerializer.Serialize(value);

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    // ── AC-5: the setting is born closed ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC5_with_our_own_list_the_lists_of_the_distributor_change_nothing_anywhere()
    {
        var depot = Account("Depo");
        Assert.Null(W.Settings.Store.Single().PriceSource);                            // nobody chose anything
        async Task<string[]> Answers()
        {
            var sent = await Pending(input: For(depot));
            var stored = W.Stored(sent.Id);
            Assert.Equal((null, "own-list", PreOrderPriceModes.Priced, "TRY", OwnPrice), (stored.PriceSource, sent.PriceSource, sent.PriceMode, sent.Currency, sent.Lines[0].UnitPrice));
            Assert.Equal((null, null, null, null, null, null), (stored.Price!.SellerAccountId, stored.Price.SellerAccountName, stored.Price.ValidTo, stored.Price.Expired,
                stored.Price.MainDistributorList, stored.Price.SellerHidden));
            Assert.Equal(["distributor", "outcome", "submission"],                     // the event is the one of before
                stored.Events.Single(e => e.Type == PreOrderEventTypes.Submitted).Payload.Keys.OrderBy(k => k, StringComparer.Ordinal));
            return
            [
                Json(await Context(depot)), Json(await Context(null)), Json(Ok(await Preview(depot))), Json(Ok(await Preview(null))),
                Json(new { sent.PriceMode, sent.Currency, sent.Lines, sent.Totals, sent.Fx, sent.Price, sent.Evaluation, sent.ApprovalRequirement })
            ];
        }

        var before = await Answers();
        Assert.Contains("\"PriceState\":\"in-force\"", before[0]);
        Assert.Contains("\"PriceState\":\"in-force\"", before[3]);
        List(depot, depot, 70m, currency: "USD");

        Assert.Equal(before, await Answers());
        W.Settings.Store.Clear();                                                      // no settings record at all
        Assert.Equal("own-list", Ok(await W.Send(new GetPreOrderSettingsQuery(), PreOrderWorld.Ops)).PriceSource);
        Assert.Equal((OwnPrice, "TRY"), (Ok(await Preview(depot)).Lines[0].UnitPrice, (await Context(depot)).Currency));
    }

    [Fact]
    public async Task AC5_with_our_own_list_and_no_list_the_state_is_none_with_or_without_a_depot()
    {
        NoListOfOurs();
        List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m);
        foreach (var depot in new Guid?[] { null, PreOrderWorld.Depot })
        {
            var (context, preview) = (await Context(depot), Ok(await Preview(depot, Line("TUT"))));
            Assert.Equal(("none", "quantity", "none", "quantity"), (context.PriceState, context.PriceMode, preview.PriceState, preview.Mode));
        }
    }

    [Fact]
    public async Task F4_unreadable_links_are_503_and_never_no_list_and_our_own_list_asks_for_them_only_to_choose_the_rule()
    {
        var depot = Account("Depo");
        List(depot, depot, 70m);
        var signed = await Draft(input: For(depot));
        await Sign(signed.Id);
        var rejected = await Pending(input: For(depot));
        Ok(await Decide(rejected.Id, PreOrderDecisions.Reject, "Deneme"));
        W.Relationships.Down = true;
        var unread = (503, PreOrderErrors.ContextUnavailable);
        // our own list too: whose discount rule applies depends on the main distributor (MOD-0156-FU03 DL-3), so unreadable links are not "no main"
        Assert.Equal(unread, Refusal(await Preview(depot)));
        Assert.Equal(unread, Refusal(await Submit(signed.Id)));
        Assert.Equal("in-force", (await Context(depot)).PriceState);                   // the context chooses no rule and does not ask

        FromSeller();
        var count = W.Orders.Store.Count;
        Assert.Equal(unread, Refusal(await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep)));
        Assert.Equal(unread, Refusal(await Preview(depot)));
        Assert.Equal(unread, Refusal(await Preview(depot, Line("TUT"))));              // not "quantities only" either
        Assert.Equal(unread, Refusal(await W.Send(new CreatePreOrderCommand(For(depot)))));
        Assert.Equal(unread, Refusal(await W.Send(new UpdatePreOrderCommand(signed.Id, For(depot)))));
        Assert.Equal(unread, Refusal(await Submit(signed.Id)));
        Assert.Equal(unread, Refusal(await W.Send(new CopyPreOrderCommand(rejected.Id))));
        Assert.Equal((count, PreOrderStatuses.Draft, true), (W.Orders.Store.Count, W.Stored(signed.Id).Status, W.Stored(signed.Id).Signature is not null));
    }

    // ── with MOD-0156-FU03 DL-3: the price AND the discount rule ─────────────────────────────────────────────────

    /// <summary>A sub-distributor without a list and without a rule of its own: both come from its main distributor, the preview and the submission
    /// say the same, and the links of each account are asked for once.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FU03_the_price_and_the_discount_rule_of_the_main_distributor_apply_together_and_the_links_are_read_once(bool ended)
    {
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.AutoWithinLimits;
        var main = Account("Ana Firma");
        var sub = Account("Alt Distribütör");
        Link(sub, main);
        var depot = Account("Depo", sub);
        List(main, main, 70m, ended);
        W.Rules.Store.Clear();
        PricingRule Rule(int key, decimal? soft, Guid? distributor, string? bearer = null)
        {
            var rule = RuleScopeWorld.Entity(key, 50m, null, distributor, null, null, bearer);
            (rule.SkuId, rule.SkuCode, rule.MaxDiscountPct.Soft) = (PricingWorld.Sku("TUT"), "LS-TUT", soft);
            W.Rules.Store.Add(rule);
            return rule;
        }

        Rule(1, null, null);
        Rule(2, null, PreOrderWorld.Depot);
        var ofMain = Rule(3, 4m, main, PricingCostBearers.Distributor);                // the line asks for 5 %
        var signed = await Draft(input: For(depot));
        await Sign(signed.Id);

        // priced from our own list: the rule is the main distributor's already, the price is ours
        W.Relationships.Asked.Clear();
        var own = Ok(await Preview(depot));
        Assert.Equal((OwnPrice, ofMain.RuleKey, "soft"), (own.Lines[0].UnitPrice, own.Lines[0].RuleKey, own.Outcome));
        Assert.Equal([depot, sub], W.Relationships.Asked);

        FromSeller();
        W.Relationships.Asked.Clear();
        var preview = Ok(await Preview(depot));
        Assert.Equal([depot, sub], W.Relationships.Asked);
        W.Relationships.Asked.Clear();
        var sent = Ok(await Submit(signed.Id));
        Assert.Equal([depot, sub], W.Relationships.Asked);

        var stored = W.Stored(signed.Id);
        Assert.Equal((70m, ofMain.RuleKey, "soft", true, ended ? "expired" : "in-force", PreviewRuleStates.Final, sub),
            (preview.Lines[0].UnitPrice, preview.Lines[0].RuleKey, preview.Outcome, preview.MainDistributorList, preview.PriceState, preview.RuleState,
                preview.Distributor!.AccountId));
        Assert.Equal((70m, ofMain.RuleKey, PricingCostBearers.Distributor, main, sub),
            (stored.Lines[0].UnitPrice, stored.Lines[0].RuleRef!.RuleKey, stored.Lines[0].RuleRef!.CostBearer, stored.Price!.SellerAccountId!.Value, stored.Distributor!.AccountId));
        Assert.Equal((preview.Outcome, preview.RuleSetFingerprint, Json(preview.Totals), preview.ApprovalRequired, PreOrderStatuses.PendingApproval),
            (stored.Evaluation!.Outcome, stored.Evaluation.RuleSetFingerprint, Json(sent.Totals), stored.ApprovalRequirement!.Required, sent.Status));
        Assert.Equal(preview.Lines[0].Findings.Select(f => f.Code), sent.Lines[0].Findings.Select(f => f.Code));

        // no depot yet: neither the list nor the rule is final, and the preview says both
        var early = Ok(await Preview(null, Line("TUT")));
        Assert.Equal(("depot-required", PreviewRuleStates.DepotRequired), (early.PriceState, early.RuleState));
    }

    // ── AC-6 / AC-7: whose list, everywhere the same ─────────────────────────────────────────────────────────────

    /// <param name="depot">The depot's list: none, in force or ended.</param>
    [Theory]
    [InlineData("in-force", "in-force", 70, "in-force")]
    [InlineData("in-force", "ended", 70, "in-force")]
    [InlineData("in-force", "none", 70, "in-force")]
    [InlineData("ended", "in-force", 80, "in-force")]                                  // the seller's current list before the depot's ended one
    [InlineData("ended", "ended", 70, "expired")]
    [InlineData("ended", "none", 70, "expired")]
    [InlineData("none", "in-force", 80, "in-force")]
    [InlineData("none", "ended", 80, "expired")]
    public async Task AC6_AC7_the_draft_the_context_the_preview_and_the_submission_use_the_same_list(string depot, string seller, int price, string state)
    {
        FromSeller();
        var distributor = Account("Distribütör");
        var place = Account("Depo", distributor);
        var lists = new[] { (place, depot, 70m), (distributor, seller, 80m) }.Where(x => x.Item2 != "none")
            .ToDictionary(x => x.Item3, x => List(x.Item1, distributor, x.Item3, x.Item2 == "ended", "USD"));
        var expected = lists[price];

        var context = await Context(place);
        var preview = Ok(await Preview(place));
        var draft = await Draft(input: For(place));
        Assert.Equal((PreOrderPriceModes.Priced, "USD", null), (draft.PriceMode, draft.Currency, draft.PriceSource));
        await Sign(draft.Id);
        var sent = Ok(await Submit(draft.Id));

        Assert.Equal((state, "priced", "USD", (Guid?)expected.Id, false), (context.PriceState, context.PriceMode, context.Currency, context.PriceList?.Id, context.MainDistributorList));
        Assert.Equal((state, "priced", "USD", (Guid?)expected.Id, false), (preview.PriceState, preview.Mode, preview.Currency, preview.PriceList?.Id, preview.MainDistributorList));
        Assert.Equal((PreOrderPriceModes.Priced, "USD", expected.Id, "seller-list"), (sent.PriceMode, sent.Currency, sent.Price!.PriceListId, sent.PriceSource));
        Assert.Equal((expected.SellerAccountId, expected.SellerAccountName, expected.ValidTo, state == "expired", false),
            (sent.Price.SellerAccountId, sent.Price.SellerAccountName, sent.Price.ValidTo, sent.Price.Expired, sent.Price.MainDistributorList));
        Assert.Equal((expected.SellerAccountId, expected.ValidTo, state == "expired"), (preview.PriceList!.SellerAccountId, preview.PriceList.ValidTo, preview.PriceList.Expired));

        // AC-7: the numbers and the findings of the preview are those of the submission
        Assert.Equal((decimal)price, sent.Lines[0].UnitPrice);
        Assert.Equal(Json(preview.Lines.Select(l => (object?[])[l.LineNo, l.SkuId, l.Outcome, l.UnitPrice, l.VatRate, l.NetAmount, l.VatAmount, l.FreeQuantity, l.MfRatioPct,
                l.CombinedDiscountPct, l.Findings.Select(f => new { f.Code, f.Severity, f.Params })])),
            Json(sent.Lines.Select(l => (object?[])[l.LineNo, l.SkuId, l.Outcome, l.UnitPrice, l.VatRate, l.NetAmount, l.VatAmount, l.FreeQuantity, l.MfRatioPct,
                l.CombinedDiscountPct, l.Findings.Select(f => new { f.Code, f.Severity, f.Params })])));
        Assert.Equal((preview.Totals!.Net, preview.Totals.Gross, preview.Outcome, preview.RuleSetFingerprint),
            (sent.Totals!.Net, sent.Totals.Gross, sent.Evaluation!.Outcome, sent.Evaluation.RuleSetFingerprint));
    }

    [Fact]
    public async Task AC7_a_line_beyond_a_soft_limit_and_one_that_is_not_in_the_list_have_the_same_findings_in_the_preview_and_the_submission()
    {
        FromSeller();
        List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m);
        var soft = Line("TUT", 20, null, 12m);

        // a product that is not in the depot's list (it is in ours): the preview says so, the submission refuses for the same line and reason
        var preview = Ok(await Preview(PreOrderWorld.Depot, soft, Line("ALM", 10)));
        Assert.Equal([(70m, "soft"), (null, "hard")], preview.Lines.Select(l => (l.UnitPrice, l.Outcome)));
        var draft = await Draft(input: For(PreOrderWorld.Depot, soft, Line("ALM", 10)));
        await Sign(draft.Id);
        var refused = await Submit(draft.Id);
        Assert.Equal(("pre_order_hard_limit", "L2:price.sku-not-in-list"), (Code(refused), refused.Errors!.Last()));
        Assert.Equal("price.sku-not-in-list", Assert.Single(preview.Lines[1].Findings).Code);

        preview = Ok(await Preview(PreOrderWorld.Depot, soft));
        var sent = await Pending(input: For(PreOrderWorld.Depot, soft));
        Assert.NotEmpty(preview.Lines[0].Findings);
        Assert.Equal(preview.Lines.SelectMany(l => l.Findings.Select(f => (l.LineNo, l.UnitPrice, f.Code, f.Severity))),
            sent.Lines.SelectMany(l => l.Findings.Select(f => (l.LineNo, l.UnitPrice, f.Code, f.Severity))));
    }

    [Fact]
    public async Task AC6_the_tier_is_the_one_of_the_depot_s_country_and_our_own_list_keeps_our_company_s()
    {
        RepWorksIn("AZ");
        var depot = Account("Bakı Depo", country: "AZ");
        List(depot, depot, 70m);
        W.Settings.Store.Single().PriceTierByCountry = [new() { CountryCode = "TR", Tier = PriceTiers.Depot }, new() { CountryCode = "AZ", Tier = PriceTiers.Public }];

        var own = Ok(await Preview(depot, Line("TUT")));
        Assert.Equal((PriceTiers.Depot, 356.20m, PriceTiers.Depot), (own.Tier, own.Lines[0].UnitPrice, (await Context(depot)).Tier));

        FromSeller();
        var preview = Ok(await Preview(depot, Line("TUT")));
        var sent = await Pending(input: For(depot, Line("TUT")));
        Assert.Equal((PriceTiers.Public, 80m, PriceTiers.Public), (preview.Tier, preview.Lines[0].UnitPrice, (await Context(depot)).Tier));
        Assert.Equal((PriceTiers.Public, PriceTiers.Public, 80m), (sent.Price!.Tier, sent.Evaluation!.Tier, sent.Lines[0].UnitPrice));
    }

    [Fact]
    public async Task S13_an_open_draft_is_priced_by_the_setting_of_the_day_it_is_sent_in_both_directions()
    {
        List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m, ended: true);
        var draft = await Draft();
        Assert.Equal("TRY", draft.Currency);
        await Sign(draft.Id);
        FromSeller();
        Assert.Equal(70m, Ok(await Preview(PreOrderWorld.Depot)).Lines[0].UnitPrice);
        var sent = Ok(await Submit(draft.Id));
        Assert.Equal(("seller-list", 70m, true), (sent.PriceSource, sent.Lines[0].UnitPrice, sent.Price!.Expired));

        // sent back, the tenant returned to our own list: nothing of the distributor's list stays on the order
        Ok(await Decide(draft.Id, PreOrderDecisions.RequestChanges, "Deneme"));
        FromSeller(false);
        await Sign(draft.Id);
        var again = Ok(await Submit(draft.Id));
        var stored = W.Stored(draft.Id);
        Assert.Equal(("own-list", OwnPrice, null, null), (again.PriceSource, again.Lines[0].UnitPrice, stored.PriceSource, stored.Price!.SellerAccountId));
        Assert.Equal((null, null, null), (stored.Price.ValidTo, stored.Price.Expired, stored.Price.SellerAccountName));
        Assert.Equal([6, 3], stored.Events.Where(e => e.Type == PreOrderEventTypes.Submitted).Select(e => e.Payload.Count));
    }

    // ── AC-8 / AC-9: no depot, no list ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC8_without_a_depot_the_client_is_told_to_choose_one_the_draft_is_saved_and_not_sent()
    {
        FromSeller();
        List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m);

        var context = await Context(null);
        var preview = Ok(await Preview(null, Line("TUT")));
        Assert.Equal(("depot-required", "quantity", null, null), (context.PriceState, context.PriceMode, context.Currency, context.PriceList));
        Assert.Equal(("depot-required", "quantity", null, null), (preview.PriceState, preview.Mode, preview.Currency, preview.PriceList));
        Assert.Equal((400, PreOrderErrors.DiscountNotAllowed), Refusal(await Preview(null)));
        Assert.Equal((400, PreOrderErrors.DiscountNotAllowed), Refusal(await W.Send(new CreatePreOrderCommand(For(null)))));

        var draft = await Draft(input: For(null, Line("TUT")));
        Assert.Equal((PreOrderPriceModes.Quantity, null, null), (draft.PriceMode, draft.Currency, draft.Depot));
        await Sign(draft.Id);
        Assert.Equal((400, PreOrderErrors.DepotRequired), Refusal(await Submit(draft.Id)));

        var chosen = Ok(await W.Send(new UpdatePreOrderCommand(draft.Id, For(PreOrderWorld.Depot))));
        Assert.Equal((PreOrderPriceModes.Priced, "TRY"), (chosen.PriceMode, chosen.Currency));    // the depot brings the prices
    }

    [Fact]
    public async Task AC9_without_any_list_the_order_goes_with_quantities_only_and_our_own_list_is_not_used()
    {
        FromSeller();
        var depot = Account("Listesiz Depo", Account("Listesiz Distribütör"));
        var future = List(depot, W.Accounts.Items.Single(a => a.Id == depot).ParentAccountId!.Value, 70m);
        future.ValidFrom = W.Today.AddDays(1);                                         // published, not started: no list yet

        var context = await Context(depot);
        Assert.Equal(("none", "quantity", null, null), (context.PriceState, context.PriceMode, context.Currency, context.PriceList));
        var preview = Ok(await Preview(depot, Line("TUT")));
        Assert.Equal(("none", "quantity", null), (preview.PriceState, preview.Mode, preview.PriceList));
        Assert.Equal((400, PreOrderErrors.DiscountNotAllowed), Refusal(await Preview(depot)));
        Assert.Equal((400, PreOrderErrors.DiscountNotAllowed), Refusal(await W.Send(new CreatePreOrderCommand(For(depot)))));

        var sent = await Pending(input: For(depot, Line("TUT")));
        Assert.Equal((PreOrderPriceModes.Quantity, null, null, null, "seller-list"), (sent.PriceMode, sent.Currency, sent.Price, sent.Totals, sent.PriceSource));
        Assert.Null(sent.Lines[0].UnitPrice);
        var payload = sent.Events.Single(e => e.Type == PreOrderEventTypes.Submitted).Payload;
        Assert.Equal(("seller-list", null, null), (payload["priceSource"], payload["priceList"], payload["priceListValidTo"]));

        // the discount of a draft whose list went away meanwhile
        future.ValidFrom = W.Today;
        var draft = await Draft(input: For(depot));
        await Sign(draft.Id);
        W.PriceLists.Store.Remove(future);
        Assert.Equal((400, PreOrderErrors.DiscountNotAllowed), Refusal(await Submit(draft.Id)));
    }

    // ── AC-10 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC10_two_orders_of_one_pharmacy_through_two_depots_have_the_prices_of_their_own_depot()
    {
        FromSeller();
        var (one, two) = (Account("Depo 1"), Account("Depo 2"));
        List(one, one, 70m);
        List(two, two, 90m, currency: "USD");

        var first = await Pending(input: For(one));
        var second = await Pending(input: For(two));

        Assert.Equal((one, one, 70m, "TRY"), (first.Depot!.AccountId, first.Price!.SellerAccountId, first.Lines[0].UnitPrice, first.Currency));
        Assert.Equal((two, two, 90m, "USD"), (second.Depot!.AccountId, second.Price!.SellerAccountId, second.Lines[0].UnitPrice, second.Currency));
        Assert.Equal(first.Pharmacy.AccountId, second.Pharmacy.AccountId);
    }

    // ── AC-22: an ended list is information ──────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(PreOrderApprovalModes.AutoWithinLimits, 5, PreOrderStatuses.Transmitted)]
    [InlineData(PreOrderApprovalModes.AutoWithinLimits, 12, PreOrderStatuses.PendingApproval)]
    [InlineData(PreOrderApprovalModes.Always, 5, PreOrderStatuses.PendingApproval)]
    public async Task AC22_an_ended_list_changes_neither_the_result_nor_who_approves(string mode, int discount, string status)
    {
        FromSeller();
        await SetMode(mode);
        var list = List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m);
        var input = For(PreOrderWorld.Depot, Line("TUT", 20, null, discount));
        async Task<(string Preview, string Order, string State)> Sent()
        {
            var preview = Ok(await Preview(PreOrderWorld.Depot, Line("TUT", 20, null, discount)));
            var draft = await Draft(input: input);
            await Sign(draft.Id);
            var order = Ok(await Submit(draft.Id));
            Assert.Equal(status, order.Status);
            Assert.Equal(preview.PriceState == "expired", order.Price!.Expired);
            return (Json(new { preview.Outcome, preview.Lines, preview.Totals, preview.ApprovalRequired, preview.ApprovalReasons, preview.RuleSetFingerprint }),
                Json(new { order.PriceMode, order.Currency, order.Lines, order.Totals, order.Evaluation, order.ApprovalRequirement }), preview.PriceState);
        }

        var current = await Sent();
        list.ValidTo = W.Today.AddDays(-1);
        var ended = await Sent();

        Assert.Equal(("in-force", "expired"), (current.State, ended.State));
        Assert.Equal((current.Preview, current.Order), (ended.Preview, ended.Order));
    }

    // ── AC-36: the copy ──────────────────────────────────────────────────────────────────────────────────────────

    private async Task<PreOrderDto> Rejected(PreOrderInput input)
    {
        var pending = await Pending(input: input);
        return Ok(await Decide(pending.Id, PreOrderDecisions.Reject, "Deneme"));
    }

    [Fact]
    public async Task AC36_a_copy_keeps_its_discounts_when_the_source_s_depot_has_a_list_and_loses_them_without_any()
    {
        FromSeller();
        var depot = Account("Depo", Account("Distribütör"));
        List(depot, W.Accounts.Items.Single(a => a.Id == depot).ParentAccountId!.Value, 70m, ended: true, currency: "USD");
        var source = await Rejected(For(depot));

        NoListOfOurs();                                                                // ours decides nothing here
        var copy = Ok(await W.Send(new CopyPreOrderCommand(source.Id), PreOrderWorld.Rep));
        Assert.Equal((5m, PreOrderPriceModes.Priced, "USD", depot), (copy.Lines[0].DiscountPct, copy.PriceMode, copy.Currency, copy.Depot!.AccountId));
        Assert.Equal((null, null), (copy.Price, copy.PriceSource));                    // the price itself is not copied

        // the links do not answer once and do right after: no copy that lost its discounts without a word
        var count = W.Orders.Store.Count;
        W.Relationships.DownReads = 1;
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(await W.Send(new CopyPreOrderCommand(source.Id), PreOrderWorld.Rep)));
        Assert.Equal((count, true), (W.Orders.Store.Count, W.Relationships.DownReads <= 0));
    }

    [Fact]
    public async Task AC36_with_a_list_of_ours_but_none_of_the_seller_s_the_copy_is_made_without_discounts()
    {
        var depot = Account("Depo");
        var source = await Rejected(For(depot));                                       // priced from our own list
        FromSeller();

        var copy = Ok(await W.Send(new CopyPreOrderCommand(source.Id), PreOrderWorld.Rep));

        Assert.Equal((null, PreOrderPriceModes.Quantity, null, 20), (copy.Lines[0].DiscountPct, copy.PriceMode, copy.Currency, copy.Lines[0].Quantity));
        Assert.Equal((10, 2), (copy.Lines[0].Mf!.Buy, copy.Lines[0].Mf!.Free));
    }

    [Fact]
    public async Task AC36_a_copy_whose_depot_is_gone_gets_the_answer_of_the_create_step()
    {
        FromSeller();
        var depot = Account("Depo");
        List(depot, depot, 70m);
        var source = await Rejected(For(depot));
        W.Accounts.Items.Single(a => a.Id == depot).IsDeleted = true;

        var refused = await W.Send(new CopyPreOrderCommand(source.Id), PreOrderWorld.Rep);

        Assert.Equal(Json(await W.Send(new CreatePreOrderCommand(For(Guid.NewGuid())))), Json(refused));
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(refused));
    }

    // ── AC-38: the sub-distributor ───────────────────────────────────────────────────────────────────────────────

    private (Guid Main, Guid Sub, Guid Depot) SubDistributor(string? mainCountry = "TR")
    {
        var main = Account("Ana Firma", country: mainCountry);
        var sub = Account("Alt Distribütör", main);
        Link(sub, main);
        return (main, sub, Account("Alt Distribütör Depo", sub));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC38_the_sub_distributor_sells_from_its_own_list_even_an_ended_one_before_the_main_s_current_one(bool ended)
    {
        FromSeller();
        var (main, sub, depot) = SubDistributor();
        var own = List(sub, sub, 80m, ended);
        List(main, main, 90m);

        var sent = await Pending(input: For(depot));

        Assert.Equal((sub, depot, own.Id), (sent.Distributor!.AccountId, sent.Depot!.AccountId, sent.Price!.PriceListId));
        Assert.Equal((sub, ended, false, 80m), (sent.Price.SellerAccountId, sent.Price.Expired, sent.Price.MainDistributorList, sent.Lines[0].UnitPrice));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC38_without_a_list_of_its_own_the_main_distributor_s_is_used_and_the_record_shows_whose_it_was(bool ended)
    {
        FromSeller();
        var (main, sub, depot) = SubDistributor();
        var list = List(main, main, 90m, ended);

        var context = await Context(depot);
        var preview = Ok(await Preview(depot));
        var sent = await Pending(input: For(depot));

        Assert.Equal((sub, "Alt Distribütör"), (sent.Distributor!.AccountId, sent.Distributor.Name));   // who sells does not change
        Assert.Equal((list.Id, main, "Ana Firma", ended, true), (sent.Price!.PriceListId, sent.Price.SellerAccountId, sent.Price.SellerAccountName, sent.Price.Expired,
            sent.Price.MainDistributorList));
        Assert.Equal((main, "Ana Firma"), (W.Stored(sent.Id).Price!.SellerAccountId, W.Stored(sent.Id).Price!.SellerAccountName));
        Assert.Equal((main, true, main, true), (context.PriceList!.SellerAccountId, context.MainDistributorList, preview.PriceList!.SellerAccountId, preview.MainDistributorList));
        Assert.Equal((ended ? "expired" : "in-force", 90m), (preview.PriceState, preview.Lines[0].UnitPrice));
    }

    // ── question 26: a main distributor of another country is not named ──────────────────────────────────────────

    [Theory]
    [InlineData("AZ", false, true)]
    [InlineData(null, false, true)]                                                    // no country: not known to be one of the rep's
    [InlineData("Az", false, true)]
    [InlineData("AZ", true, false)]                                                    // the rep works there too
    [InlineData("tr", false, false)]
    public async Task Q26_the_name_and_the_id_of_a_main_distributor_outside_the_rep_s_countries_are_in_no_answer(string? country, bool worksThere, bool hidden)
    {
        FromSeller();
        if (worksThere)
        {
            RepWorksIn("AZ");
        }

        var (main, _, depot) = SubDistributor(country);
        var list = List(main, main, 90m, ended: true);
        list.Name = "Ana Firma 2026 Listesi";                                          // free text: it may name the owner

        var context = await Context(depot);
        var preview = Ok(await Preview(depot));
        var sent = await Pending(input: For(depot));
        var token = W.Notifier.LastToken!;
        var read = Ok(await W.Send(new GetPreOrderByIdQuery(sent.Id), PreOrderWorld.Rep));
        var approver = Ok(await W.Send(new ResolvePreOrderApprovalLinkQuery(token), PreOrderWorld.Manager)).PreOrder!;
        var decided = Ok(await Decide(sent.Id, PreOrderDecisions.RequestChanges, "Deneme"));
        var edited = Ok(await W.Send(new UpdatePreOrderCommand(sent.Id, For(PreOrderWorld.Depot, Line("TUT"))), PreOrderWorld.Rep));

        foreach (var answer in new object[] { context, preview, sent, read, approver, decided, edited })
        {
            var json = Json(answer);
            Assert.Equal(!hidden, json.Contains(main.ToString("D"), StringComparison.OrdinalIgnoreCase));
            Assert.Equal(!hidden, json.Contains("Ana Firma", StringComparison.Ordinal));
        }

        var name = hidden ? string.Empty : list.Name;                                  // empty, not null: the field was always there
        Assert.Equal((name, name, name, name, name), (context.PriceList!.Name, preview.PriceList!.Name, sent.Price!.Name, read.Price!.Name, approver.Price!.Name));

        // what stays: that it is the main distributor's list, which list, and its last day
        Assert.Equal((true, true, true), (context.MainDistributorList, preview.MainDistributorList, sent.Price!.MainDistributorList));
        Assert.Equal((list.Id, list.ValidTo, true, list.Id), (sent.Price.PriceListId, sent.Price.ValidTo, sent.Price.Expired, context.PriceList!.Id));
        Assert.Equal(("expired", 90m), (preview.PriceState, sent.Lines[0].UnitPrice));
        var stored = W.Stored(sent.Id).Price!;                                         // the record itself is complete
        Assert.Equal((main, "Ana Firma", "Ana Firma 2026 Listesi", hidden ? true : null), (stored.SellerAccountId, stored.SellerAccountName, stored.Name, stored.SellerHidden));
    }

    // ── AC-15 / AC-43: the setting and its gate ──────────────────────────────────────────────────────────────────

    private static PreOrderWorld Server(string? gate) => new(s => s.AddSingleton<IPreOrderPriceSourceSettings>(new ConfigurationPreOrderPriceSourceSettings(
        new ConfigurationBuilder().AddInMemoryCollection(gate is null ? [] : new Dictionary<string, string?> { ["Commercial:PreOrders:SellerListSelectionEnabled"] = gate }).Build())));

    private static Task<Response<PreOrderSettingsDto>> Save(PreOrderWorld w, string? source, int? retries = null, int? version = null)
        => w.Send(new UpdatePreOrderSettingsCommand(new PreOrderSettingsInput(null, null, null, retries, null, version, source)), PreOrderWorld.Ops);

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("false", false)]
    [InlineData("yes", false)]
    [InlineData("1", false)]
    [InlineData("true;", false)]
    [InlineData("true", true)]
    [InlineData("True", true)]
    public async Task AC43_only_true_lets_a_tenant_choose_the_distributor_s_list(string? gate, bool open)
    {
        using var w = Server(gate);

        var answer = await Save(w, "seller-list", retries: 3);

        var stored = w.Settings.Store.Single();
        if (open)
        {
            Assert.Equal("seller-list", Ok(answer).PriceSource);
            Assert.Equal(("seller-list", 3, 2), (stored.PriceSource, stored.TransmissionRetryMax, stored.Version));
        }
        else
        {
            Assert.Equal((400, "pre_order_price_source_not_enabled"), Refusal(answer));
            Assert.Equal((null, 5, 1), (stored.PriceSource, stored.TransmissionRetryMax, stored.Version));      // not one field
            Assert.Empty(w.SettingsHistory.Store);
            Assert.Equal((200, 3), ((await Save(w, "own-list", retries: 3)).StatusCode, w.Settings.Store.Single().TransmissionRetryMax));
        }
    }

    [Fact]
    public async Task AC43_without_a_registered_gate_the_choice_is_refused_and_a_stale_or_wrong_request_gets_its_own_answer_first()
    {
        Assert.Equal((400, PreOrderErrors.PriceSourceNotEnabled), Refusal(await Save(W, " Seller-List ")));
        Assert.Equal((409, PreOrderErrors.Stale), Refusal(await Save(W, "seller-list", version: 7)));
        foreach (var wrong in new[] { "", " ", "seller", "depot-list" })
        {
            Assert.Equal((400, PreOrderErrors.SettingsInvalid), Refusal(await Save(W, wrong)));
        }
    }

    [Fact]
    public async Task AC43_closing_the_gate_later_stops_new_choices_only()
    {
        FromSeller();                                                                  // chosen while the gate was open; W has none
        List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m);
        Assert.Equal((70m, "in-force"), (Ok(await Preview(PreOrderWorld.Depot)).Lines[0].UnitPrice, (await Context(PreOrderWorld.Depot)).PriceState));
        Assert.Equal(("seller-list", 70m), ((await Pending()).PriceSource, W.Orders.Store[^1].Lines[0].UnitPrice));

        Assert.Equal("seller-list", Ok(await Save(W, null, retries: 3)).PriceSource);  // not in the body: kept
        Assert.Equal(("seller-list", 4), (Ok(await Save(W, "seller-list", retries: 4)).PriceSource, W.Settings.Store.Single().TransmissionRetryMax));
        Assert.Equal("own-list", Ok(await Save(W, "own-list")).PriceSource);
        Assert.Null(W.Settings.Store.Single().PriceSource);                            // the default is never written
        Assert.Equal(OwnPrice, Ok(await Preview(PreOrderWorld.Depot)).Lines[0].UnitPrice);
        Assert.Equal((400, PreOrderErrors.PriceSourceNotEnabled), Refusal(await Save(W, "seller-list")));
    }

    [Fact]
    public void AC43_the_service_ships_with_the_gate_closed_and_wired()
    {
        var api = Path.Combine(CrmSourceTree.ApplicationRoot(), "..", "Diten.CrmService.Api");
        var configuration = new ConfigurationBuilder().AddJsonFile(Path.GetFullPath(Path.Combine(api, "appsettings.json"))).Build();
        Assert.Equal("False", configuration[ConfigurationPreOrderPriceSourceSettings.Key]);
        foreach (var file in Directory.GetFiles(api, "appsettings*.json").Where(f => Path.GetFileName(f) != "appsettings.json"))
        {
            Assert.DoesNotContain("SellerListSelectionEnabled", File.ReadAllText(file));
        }

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();
        Assert.IsType<ConfigurationPreOrderPriceSourceSettings>(provider.GetRequiredService<IPreOrderPriceSourceSettings>());
        Assert.False(provider.GetRequiredService<IPreOrderPriceSourceSettings>().SellerListSelectionEnabled);
    }

    [Fact]
    public async Task AC15_the_change_of_the_source_is_in_the_settings_history_with_the_old_and_the_new_value()
    {
        using var w = Server("true");
        Ok(await Save(w, "seller-list"));
        Ok(await Save(w, "seller-list", retries: 4));                                  // the same value is no change
        Ok(await Save(w, "own-list"));

        Assert.Equal([("priceSource", "own-list", "seller-list"), ("transmissionRetryMax", "5", "4"), ("priceSource", "seller-list", "own-list")],
            w.SettingsHistory.Store.Select(h => h.Changes.Single()).Select(c => (c.Field, c.Old, c.New)));
        Assert.All(w.SettingsHistory.Store, h => Assert.Equal(PreOrderWorld.Ops.ToString("D"), h.ByUserId));
    }

    [Fact]
    public async Task S21_the_submission_records_the_source_the_list_and_its_last_day()
    {
        FromSeller();
        var list = List(PreOrderWorld.Depot, PreOrderWorld.Depot, 70m, ended: true);

        var payload = (await Pending()).Events.Single(e => e.Type == PreOrderEventTypes.Submitted).Payload;

        Assert.Equal(["distributor", "outcome", "priceList", "priceListValidTo", "priceSource", "submission"], payload.Keys.OrderBy(k => k, StringComparer.Ordinal));
        Assert.Equal(("seller-list", list.Id.ToString("D"), "2026-10-20"), (payload["priceSource"], payload["priceList"], payload["priceListValidTo"]));
    }

    private void RepWorksIn(string country)
    {
        var from = W.Clock.Now.AddYears(-1);
        var model = new TerritoryModel { TenantId = PreOrderWorld.Tenant, ModelCode = "T-" + country, CountryScope = country, Status = "active", EffectiveFrom = from };
        W.TerritoryModels.Items.Add(model);
        W.RepAssignments.Items.Add(new TerritoryResourceAssignment
        {
            TenantId = PreOrderWorld.Tenant, ModelId = model.Id, TerritoryId = Guid.NewGuid(), CoverageScope = TerritoryCoverageScopes.ExactTerritory, Status = "active",
            Resource = new TerritoryResourceRef { ResourceId = PreOrderWorld.Rep.ToString("D"), ResourceType = "user" }, ValidFrom = from
        });
        if (country != "TR")
        {
            RepWorksIn("TR");                                                          // an assignment replaces the company's country: keep it
        }
    }
}
