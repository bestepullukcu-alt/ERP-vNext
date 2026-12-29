using System.Text.Json;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.SellerWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU04 DL-2 — an order is priced from the distributor's last valid list: which account's list is used (depot, its
/// distributor, the main distributor as a fallback), what the result says about it, and which lists are never used. The candidates
/// come from the production resolver, the lists from the real Mongo stores.
/// </summary>
[Collection("pricing-mongo")]
public sealed class PriceListSellerEvaluationTests(PricingMongo mongo) : IDisposable
{
    private readonly SellerWorld _w = new(mongo);

    public void Dispose() => _w.Dispose();

    private static EvaluationLine Line(string sku = "TUT", int quantity = 5, (int, int)? mf = null, decimal? discount = null, int no = 1)
        => new(no, PricingWorld.Sku(sku), quantity, mf is { } m ? new MfInput(m.Item1, m.Item2) : null, discount);

    private async Task<IReadOnlyList<SellerCandidate>> Candidates(Guid depot)
    {
        var found = await _w.P.Get<SellerResolver>().ResolveCandidatesAsync(Tenant, depot, default);
        Assert.Equal(SellerResolutionOutcome.Found, found.Seller.Outcome);
        return found.Candidates;
    }

    /// <summary>The evaluation with these accounts; the price resolver must name the same list.</summary>
    private async Task<EvaluationResult> Evaluate(IReadOnlyList<SellerCandidate>? candidates, DateOnly? asOf = null, params EvaluationLine[] lines)
    {
        var day = asOf ?? _w.Today;
        lines = lines.Length == 0 ? [Line()] : lines;
        var result = await _w.P.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(Tenant, PricingWorld.LeTr, "TR", day,
            PriceTiers.PharmacistPurchase, null, lines, SellerCandidates: candidates));
        var resolved = await _w.P.Get<IPriceResolver>().ResolveAsync(Tenant, PricingWorld.LeTr, "TR", day, PriceTiers.PharmacistPurchase,
            lines.Select(l => l.SkuId).ToList(), default, candidates);
        Assert.Equal((result.Mode, result.PriceList), (resolved.Mode, resolved.PriceList));
        return result;
    }

    private async Task<EvaluationResult> Order(Guid depot, DateOnly? asOf = null, params EvaluationLine[] lines)
        => await Evaluate(await Candidates(depot), asOf, lines);

    private static void AssertPriced(PriceList expected, EvaluationResult result, bool expired = false)
    {
        Assert.Equal((PricingModes.Priced, (Guid?)expected.Id, (bool?)expired), (result.Mode, result.PriceList?.Id, result.PriceList?.Expired));
        Assert.NotNull(result.Lines[0].UnitPrice);
    }

    private static void AssertNoList(EvaluationResult result)
    {
        Assert.Equal((PricingModes.Quantity, (PriceListRef?)null, (string?)null), (result.Mode, result.PriceList, result.Currency));
        Assert.All(result.Lines, l => Assert.Null(l.UnitPrice));
    }

    private async Task<(Guid Distributor, Guid Depot)> Pair()
    {
        var distributor = await _w.Account();
        return (distributor, await _w.Account("wholesaler", distributor));
    }

    // ── which account's list (§4.3) ──────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC4_every_line_is_priced_from_the_depot_list_when_both_are_in_force()
    {
        var (distributor, depot) = await Pair();
        var ofDepot = await _w.Seed(depot, distributor, _w.Today.AddDays(-9), price: 70m);
        var ofDistributor = await _w.Seed(distributor, distributor, _w.Today.AddDays(-2), price: 80m);
        await _w.Items.InsertAsync(new PriceListItem
        {
            TenantId = Tenant, PriceListId = ofDistributor.Id, SkuId = PricingWorld.Sku("ALM"), SkuCode = "LS-ALM", PharmacistPurchasePrice = 50m, VatRate = 10m
        }, default);

        Assert.Equal([new SellerCandidate(depot, distributor), new SellerCandidate(distributor, distributor)], await Candidates(depot));
        var result = await Order(depot, null, Line(), Line("ALM", no: 2));

        AssertPriced(ofDepot, result);
        Assert.Equal([70m, null], result.Lines.Select(l => l.UnitPrice));      // never one line from another list
        Assert.Equal(PricingReasonCodes.PriceSkuNotInList, Assert.Single(result.Lines[1].Findings).Code);
        AssertPriced(ofDistributor, await Order(distributor));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC5_the_current_list_of_the_distributor_is_used_when_the_depot_has_none_or_an_expired_one(bool depotHasExpired)
    {
        var (distributor, depot) = await Pair();
        if (depotHasExpired)
        {
            await _w.Seed(depot, distributor, _w.Today.AddDays(-9), _w.Today.AddDays(-1), price: 70m);
        }

        var ofDistributor = await _w.Seed(distributor, distributor, _w.Today.AddDays(-30), price: 80m);

        AssertPriced(ofDistributor, await Order(depot));
    }

    [Fact]
    public async Task AC6_without_a_started_list_the_order_has_quantities_only_and_never_our_companys_prices()
    {
        var (distributor, depot) = await Pair();
        var own = await _w.Seed(null, null, _w.Today.AddDays(-20));
        await _w.Seed(depot, distributor, _w.Today.AddDays(3));
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-3), status: PriceListStatuses.Draft);

        AssertNoList(await Order(depot));
        AssertNoList(await Evaluate([]));
        AssertPriced(own, await Evaluate(null));
    }

    [Fact]
    public async Task AC19_without_a_current_list_the_last_expired_one_is_used_and_the_result_says_so()
    {
        var (distributor, depot) = await Pair();
        await _w.Seed(depot, distributor, _w.Today.AddDays(-60), _w.Today.AddDays(-40), price: 60m);
        var end = _w.Today.AddDays(-5);
        var last = await _w.Seed(depot, distributor, _w.Today.AddDays(-30), end, price: 70m);
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-10), _w.Today.AddDays(-1), price: 80m);
        await mongo.Raw("commercial_price_lists").UpdateOneAsync(new BsonDocument("_id", last.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument("SellerAccountName", "Example Depot")));

        var result = await Order(depot);

        AssertPriced(last, result, expired: true);
        Assert.Equal(70m, result.Lines[0].UnitPrice);
        Assert.Equal((depot, "Example Depot", (DateOnly?)end), (result.PriceList!.SellerAccountId, result.PriceList.SellerAccountName, result.PriceList.ValidTo));

        AssertPriced(last, await Order(depot, end));                           // its last day is still inside
    }

    [Fact]
    public async Task AC20_our_companys_expired_list_is_not_used()
    {
        await _w.Seed(null, null, _w.Today.AddDays(-60), null);
        var expired = await _w.Seed(null, null, _w.Today.AddDays(-30), _w.Today.AddDays(-1));

        AssertNoList(await Evaluate(null));
        AssertPriced(expired, await Evaluate(null, _w.Today.AddDays(-1)));
    }

    [Fact]
    public async Task AC21_a_planned_list_takes_over_on_its_first_day()
    {
        var (distributor, depot) = await Pair();
        var current = await _w.Seed(distributor, distributor, _w.Today.AddDays(-30), _w.Today.AddDays(-2));
        var next = await _w.Seed(distributor, distributor, _w.Today.AddDays(4));

        AssertPriced(current, await Order(depot), expired: true);
        AssertPriced(current, await Order(depot, _w.Today.AddDays(3)), expired: true);
        AssertPriced(next, await Order(depot, _w.Today.AddDays(4)));
    }

    // ── the same rules and the same findings (§4.4) ────────────────────────────────────────────────────────

    [Fact]
    public async Task AC14_our_rules_limit_an_order_from_a_distributor_list_the_same_way()
    {
        var (distributor, _) = await Pair();
        await _w.Seed(null, null, _w.Today.AddDays(-20), price: 100m);
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-20), price: 100m, currency: "USD");
        _w.P.SeedDemoRules(PricingWorld.LeTr);
        EvaluationLine[] lines = [Line(quantity: 25, discount: 12m), Line(quantity: 25, discount: 16m, no: 2), Line(quantity: 250, mf: (10, 4), no: 3), Line(quantity: 5, no: 4)];

        var own = await Evaluate(null, null, lines);
        var result = await Order(distributor, null, lines);

        Assert.Equal([PricingOutcomes.Soft, PricingOutcomes.Hard, PricingOutcomes.Hard, PricingOutcomes.Hard], result.Lines.Select(l => l.Outcome));
        Assert.Equal(JsonSerializer.Serialize(own.Lines), JsonSerializer.Serialize(result.Lines));
        Assert.Equal(("TRY", "USD"), (own.Currency, result.Currency));
    }

    [Fact]
    public async Task AC22_an_expired_list_adds_no_finding_and_changes_no_result()
    {
        var (distributor, depot) = await Pair();
        var list = await _w.Seed(distributor, distributor, _w.Today.AddDays(-20));
        _w.P.SeedDemoRules(PricingWorld.LeTr);
        EvaluationLine[] lines = [Line(quantity: 25, discount: 4m), Line(quantity: 25, discount: 12m, no: 2)];
        var valid = await Order(depot, null, lines);

        await mongo.Raw("commercial_price_lists").UpdateOneAsync(new BsonDocument("_id", list.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument("ValidTo", _w.Today.AddDays(-1).ToString("yyyy-MM-dd"))));
        var expired = await Order(depot, null, lines);

        AssertPriced(list, valid);
        AssertPriced(list, expired, expired: true);
        Assert.Empty(expired.Lines[0].Findings);
        Assert.Equal(PricingOutcomes.Soft, expired.Outcome);
        Assert.Equal(JsonSerializer.Serialize(valid with { PriceList = null }), JsonSerializer.Serialize(expired with { PriceList = null }));
    }

    // ── what is never read, and what is (§4.3, §8) ────────────────────────────────────────────────────────

    [Fact]
    public async Task AC15_the_store_does_not_return_another_tenants_distributor_list()
    {
        var (distributor, _) = await Pair();
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), tenant: PricingWorld.OtherTenant);

        Assert.Empty(await _w.Lists.Inner.ListPublishedAsync(Tenant, PricingWorld.LeTr, "TR", distributor, default));
        Assert.Empty(await _w.Lists.Inner.ListPublishedForAsync(Tenant, [(PricingWorld.LeTr, "TR", distributor)], default));
    }

    [Fact]
    public async Task AC15_another_tenants_distributor_list_does_not_price_an_order()
    {
        var (distributor, depot) = await Pair();
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), tenant: PricingWorld.OtherTenant);

        AssertNoList(await Order(depot));
    }

    /// <summary>Every key reads its own owner of its own legal entity only: our company's list (in its country) and the accounts'
    /// lists of two of our companies, in one call.</summary>
    [Fact]
    public async Task The_store_returns_exactly_the_lists_of_the_asked_owners_of_two_companies()
    {
        var (first, second) = (await _w.Account(), await _w.Account());
        var from = _w.Today.AddDays(-5);
        var ours = await _w.Seed(null, null, from);
        var ofFirst = await _w.Seed(first, first, from, country: "AE");
        var ofSecond = await _w.Seed(second, second, from, legalEntity: PricingWorld.LeAe);
        await _w.Seed(null, null, from, country: "AE");
        await _w.Seed(null, null, from, legalEntity: PricingWorld.LeAe);
        await _w.Seed(second, second, from);
        await _w.Seed(first, first, from, legalEntity: PricingWorld.LeAe);
        await _w.Seed(await _w.Account(), first, from);
        await _w.Seed(first, first, _w.Today.AddDays(-9), status: PriceListStatuses.Draft);

        var read = await _w.Lists.Inner.ListPublishedForAsync(Tenant,
            [(PricingWorld.LeTr, "TR", null), (PricingWorld.LeTr, "TR", first), (PricingWorld.LeAe, "TR", second)], default);

        Assert.Equal(new[] { ours.Id, ofFirst.Id, ofSecond.Id }.Order(), read.Select(l => l.Id).Order());
    }

    /// <summary>MongoDB may reuse the plan of an earlier read. Measured on 7.0.2: without the deletion condition the reused plan kept
    /// the accounts of the EARLIER read, and the list of the next distributor was not found. Every round asks for new accounts.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public async Task The_store_finds_the_list_of_new_accounts_in_every_repeated_read(int accounts)
    {
        await mongo.Db.RunCommandAsync<BsonDocument>(new BsonDocument("planCacheClear", "commercial_price_lists"));
        for (var round = 1; round <= 12; round++)
        {
            mongo.Clear();
            var keys = new List<(Guid, string, Guid?)>();
            for (var i = 0; i < accounts; i++)
            {
                keys.Add((PricingWorld.LeTr, "TR", await _w.Account()));
            }

            var seller = keys[1].Item3;
            var list = await _w.Seed(seller, seller, _w.Today.AddDays(-5));

            for (var repeat = 0; repeat < 2; repeat++)
            {
                var read = await _w.Lists.Inner.ListPublishedForAsync(Tenant, keys, default);
                Assert.Equal((round, repeat, list.Id.ToString()), (round, repeat, string.Join(",", read.Select(l => l.Id))));
            }
        }
    }

    /// <summary>The distributor's list for another legal entity of ours starts later, so it would win if it were read.</summary>
    [Fact]
    public async Task AC15_the_distributors_list_for_another_of_our_companies_does_not_price_an_order()
    {
        var (distributor, depot) = await Pair();
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), legalEntity: PricingWorld.LeAe, price: 60m);
        AssertNoList(await Order(depot));

        var ours = await _w.Seed(distributor, distributor, _w.Today.AddDays(-20), price: 80m);
        AssertPriced(ours, await Order(depot));
    }

    [Fact]
    public async Task AC15_a_deleted_distributor_list_does_not_price_an_order()
    {
        var (distributor, depot) = await Pair();
        var deleted = await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), price: 60m);
        await mongo.Raw("commercial_price_lists").UpdateOneAsync(new BsonDocument("_id", deleted.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument("IsDeleted", true)));
        AssertNoList(await Order(depot));

        var live = await _w.Seed(distributor, distributor, _w.Today.AddDays(-20), price: 80m);
        AssertPriced(live, await Order(depot));
    }

    [Fact]
    public async Task AC29_a_distributor_in_another_country_prices_the_order()
    {
        var distributor = await _w.Account(country: "AE");
        var list = await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), country: "AE", currency: "USD", price: 12m);

        var result = await Order(distributor);

        AssertPriced(list, result);
        Assert.Equal(("USD", (decimal?)12m), (result.Currency, result.Lines[0].UnitPrice));
    }

    // ── the main distributor (S-X) ─────────────────────────────────────────────────────────────────────

    private async Task<(Guid Main, Guid Sub, Guid Depot)> Linked()
    {
        var main = await _w.Account();
        var sub = await _w.Account(parent: main);
        await _w.Link(sub, main);
        return (main, sub, await _w.Account("wholesaler", sub));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC35_the_main_distributors_list_is_used_when_neither_account_ever_had_one(bool expired)
    {
        var (main, sub, depot) = await Linked();
        var ofMain = await _w.Seed(main, main, _w.Today.AddDays(-30), expired ? _w.Today.AddDays(-1) : null);
        await _w.Seed(sub, sub, _w.Today.AddDays(5));                           // not started

        Assert.Equal([new SellerCandidate(depot, sub), new SellerCandidate(sub, sub), new SellerCandidate(main, main, Fallback: true)], await Candidates(depot));
        AssertPriced(ofMain, await Order(depot), expired);
        AssertPriced(ofMain, await Order(sub), expired);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC35_an_expired_own_list_comes_before_the_current_list_of_the_main_distributor(bool ofDepot)
    {
        var (main, sub, depot) = await Linked();
        await _w.Seed(main, main, _w.Today.AddDays(-3));
        var own = await _w.Seed(ofDepot ? depot : sub, sub, _w.Today.AddDays(-30), _w.Today.AddDays(-10));

        AssertPriced(own, await Order(depot), expired: true);
    }

    [Theory]
    [InlineData("two-mains")]
    [InlineData("deleted-main")]
    [InlineData("other-type")]
    [InlineData("expired-link")]
    [InlineData("future-link")]
    [InlineData("inactive-link")]
    [InlineData("main-of-main")]
    public async Task AC35_without_exactly_one_usable_main_distributor_there_is_no_fallback(string scenario)
    {
        var now = _w.P.Clock.GetUtcNow();
        var main = await _w.Account(scenario == "other-type" ? "corporate-group" : "distributor");
        var sub = await _w.Account();
        await _w.Link(sub, main, scenario == "future-link" ? now.AddDays(5) : null, scenario == "expired-link" ? now.AddDays(-1) : null,
            scenario == "inactive-link" ? "inactive" : "active");
        var listed = main;
        switch (scenario)
        {
            case "two-mains":
                var second = await _w.Account();
                await _w.Link(sub, second);
                await _w.Seed(second, second, _w.Today.AddDays(-3));
                break;
            case "deleted-main":
                await _w.DeleteAccount(main);
                break;
            case "main-of-main":
                listed = await _w.Account();
                await _w.Link(main, listed);
                break;
        }

        await _w.Seed(listed, listed, _w.Today.AddDays(-3));

        Assert.Equal(scenario == "main-of-main" ? [main] : Array.Empty<Guid>(), (await Candidates(sub)).Where(c => c.Fallback).Select(c => c.AccountId));
        AssertNoList(await Order(sub));
    }

    /// <summary>A deleted target is no main distributor (§4.1.1): of two active links the live one is the only main.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC35_of_two_links_the_live_main_distributor_is_used_when_the_other_one_is_deleted(bool deletedFirst)
    {
        var sub = await _w.Account();
        var mains = new[] { await _w.Account(), await _w.Account() };
        foreach (var main in mains)
        {
            await _w.Link(sub, main);
        }

        var (gone, live) = deletedFirst ? (mains[0], mains[1]) : (mains[1], mains[0]);
        await _w.Seed(gone, gone, _w.Today.AddDays(-3), price: 60m);
        var ofLive = await _w.Seed(live, live, _w.Today.AddDays(-9), price: 80m);
        await _w.DeleteAccount(gone);

        Assert.Equal([new SellerCandidate(sub, sub), new SellerCandidate(live, live, Fallback: true)], await Candidates(sub));
        AssertPriced(ofLive, await Order(sub));
    }

    /// <summary>A link names a main distributor; the links of others TO this account do not make them its main.</summary>
    [Fact]
    public async Task AC35_the_main_distributor_itself_has_no_fallback()
    {
        var (main, sub, _) = await Linked();

        Assert.Equal([new SellerCandidate(main, main)], await Candidates(main));
        Assert.Equal([new SellerCandidate(sub, sub), new SellerCandidate(main, main, Fallback: true)], await Candidates(sub));
    }

    [Fact]
    public async Task AC35_the_list_of_a_main_distributor_is_used_only_for_the_distributor_it_sells_for_today()
    {
        var (main, sub, _) = await Linked();
        var top = await _w.Account();
        await _w.MoveTo(main, top);
        await _w.Seed(main, main, _w.Today.AddDays(-3));
        AssertNoList(await Order(sub));

        var current = await _w.Seed(main, top, _w.Today.AddDays(-9));
        AssertPriced(current, await Order(sub));
    }

    // ── a depot that moved (S-V) ───────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC36_the_list_of_the_former_distributor_is_not_used_and_does_not_hide_the_new_one()
    {
        var (former, depot) = await Pair();
        var current = await _w.Account();
        await _w.Seed(depot, former, _w.Today.AddDays(-2), price: 60m);          // starts later than the list of the new distributor
        await _w.MoveTo(depot, current);
        AssertNoList(await Order(depot));

        var ofCurrent = await _w.Seed(current, current, _w.Today.AddDays(-40), price: 80m);
        AssertPriced(ofCurrent, await Order(depot));

        var ofDepot = await _w.Seed(depot, current, _w.Today.AddDays(-20), price: 70m);
        AssertPriced(ofDepot, await Order(depot));
    }

    // ── what cannot be answered (§4.1.1) ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task An_account_without_a_seller_or_that_cannot_be_read_has_no_candidates()
    {
        var pharmacy = await _w.Account("pharmacy");
        var (distributor, _) = await Pair();
        var resolver = _w.P.Get<SellerResolver>();

        var none = await resolver.ResolveCandidatesAsync(Tenant, pharmacy, default);
        _w.Accounts.Down = true;
        var down = await resolver.ResolveCandidatesAsync(Tenant, distributor, default);

        Assert.Equal((SellerResolutionOutcome.NotFound, 0), (none.Seller.Outcome, none.Candidates.Count));
        Assert.Equal((SellerResolutionOutcome.Unavailable, 0), (down.Seller.Outcome, down.Candidates.Count));
    }

    /// <summary>The distributor has no parent, so only the read of its main distributor needs the relationships.</summary>
    [Fact]
    public async Task Relationships_that_cannot_be_read_are_never_no_main_distributor()
    {
        using var w = new SellerWorld(mongo) { RelationshipsDown = true };
        var distributor = await w.Account();

        var answer = await w.P.Get<SellerResolver>().ResolveCandidatesAsync(Tenant, distributor, default);

        Assert.Equal((SellerResolutionOutcome.Unavailable, 0), (answer.Seller.Outcome, answer.Candidates.Count));
    }
}
