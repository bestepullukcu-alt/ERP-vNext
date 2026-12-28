using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Commands;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Queries;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingHistory;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.SellerWorld;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU04 DL-1 — a price list can belong to a distributor or a depot: the owner and its rules, who sells through an account,
/// the country and the proposed currency, the phases, the filter. The real pipeline on the real Mongo stores.
/// </summary>
[Collection("pricing-mongo")]
public sealed class PriceListSellerTests(PricingMongo mongo) : IDisposable
{
    private readonly SellerWorld _w = new(mongo);

    public void Dispose() => _w.Dispose();

    // ── our company's lists are untouched ────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_a_published_distributor_list_changes_neither_the_company_evaluation_nor_its_phase()
    {
        var own = await _w.Seed(null, null, _w.Today.AddDays(-20), price: 100m);
        var distributor = await _w.Account();
        await _w.Seed(distributor, distributor, _w.Today.AddDays(-2), price: 77m);

        var result = await _w.P.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(Tenant, PricingWorld.LeTr, "TR", _w.Today,
            PriceTiers.PharmacistPurchase, null, [new EvaluationLine(1, PricingWorld.Sku("TUT"), 5, null, null)]));
        var shown = Ok(await _w.Read(own.Id));
        var row = Ok(await _w.Page()).Items.Single(l => l.Id == own.Id);

        Assert.Equal((own.Id, (decimal?)100m), (result.PriceList!.Id, Assert.Single(result.Lines).UnitPrice));
        Assert.Equal((PriceListPhases.InForce, (DateOnly?)null), (shown.Phase, shown.EffectiveValidTo));
        Assert.Equal(PriceListPhases.InForce, row.Phase);
    }

    [Fact]
    public async Task AC3_an_older_document_without_the_owner_field_is_our_companys_list()
    {
        var own = await _w.Seed(null, null, _w.Today.AddDays(-20));
        var raw = await mongo.Raw("commercial_price_lists").Find(new BsonDocument()).SingleAsync();
        Assert.False(raw.Contains("SellerAccountId"));

        Assert.Equal(own.Id, Assert.Single(await _w.Lists.ListPublishedAsync(Tenant, PricingWorld.LeTr, "TR", null, default)).Id);
        Assert.Equal(own.Id, Assert.Single(await _w.Lists.ListPublishedForAsync(Tenant, [(PricingWorld.LeTr, "TR", null)], default)).Id);
        Assert.Equal(own.Id, Assert.Single(Ok(await _w.Page(seller: "own")).Items).Id);
    }

    [Fact]
    public async Task AC33_a_company_list_is_stored_without_any_owner_field()
    {
        var draft = await _w.Draft(null, _w.Today.AddDays(5));

        var raw = await mongo.Raw("commercial_price_lists").Find(new BsonDocument("_id", draft.Id.ToString("D"))).SingleAsync();

        Assert.Empty(raw.Names.Intersect(["SellerAccountId", "SellerAccountName", "SellerAccountCode", "DistributorAccountId", "SubmittedItems"]));
        Assert.Equal(PriceListEntryOrigins.OwnTeam, raw["EntryOrigin"].AsString);
    }

    // ── the owner ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC9_the_owner_and_its_distributor_are_stored_as_text_and_the_filter_finds_them()
    {
        var distributor = await _w.Account(name: "Beta Dağıtım");
        var depot = await _w.Account("wholesaler", distributor);
        var draft = await _w.Draft(depot, _w.Today.AddDays(5));

        var raw = await mongo.Raw("commercial_price_lists").Find(new BsonDocument("_id", draft.Id.ToString("D"))).SingleAsync();
        Assert.Equal((BsonType.String, depot.ToString("D")), (raw["SellerAccountId"].BsonType, raw["SellerAccountId"].ToString()));
        Assert.Equal((BsonType.String, distributor.ToString("D")), (raw["DistributorAccountId"].BsonType, raw["DistributorAccountId"].ToString()));

        Assert.Equal(draft.Id, Assert.Single(Ok(await _w.Page(seller: depot.ToString())).Items).Id);
        var published = await _w.Seed(depot, distributor, _w.Today);
        Assert.Equal(published.Id, Assert.Single(await _w.Lists.ListPublishedAsync(Tenant, PricingWorld.LeTr, "TR", depot, default)).Id);
    }

    [Fact]
    public async Task AC10_only_a_live_distributor_or_wholesaler_of_the_tenant_can_own_a_list()
    {
        var pharmacy = await _w.Account("pharmacy");
        var foreign = await _w.Account(tenant: PricingWorld.OtherTenant);
        var deleted = await _w.Account();
        await _w.DeleteAccount(deleted);

        foreach (var account in new[] { pharmacy, foreign, deleted, Guid.NewGuid(), Guid.Empty })
        {
            var response = await _w.P.Send(new CreatePriceListCommand(Input(account, _w.Today)), PricingWorld.Marketing);
            Assert.Equal((PricingErrors.PriceListSellerInvalid, 400), Answer(response));
        }

        Assert.Equal(0, Ok(await _w.Page()).Total);
    }

    [Fact]
    public async Task AC11_the_owner_is_fixed_and_a_new_version_carries_it()
    {
        var distributor = await _w.Account();
        var other = await _w.Account();
        var draft = await _w.Draft(distributor, _w.Today.AddDays(5));

        var changed = await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "X", seller: other)), PricingWorld.Marketing);
        var same = await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Y", seller: distributor)), PricingWorld.Marketing);

        Assert.Equal((PricingErrors.Invalid, 400), Answer(changed));
        Assert.Equal(("Y", (Guid?)distributor), (Ok(same).Name, (await _w.Stored(draft.Id)).SellerAccountId));

        var own = await _w.Draft(null, _w.Today.AddDays(5));
        Assert.Equal(400, (await _w.P.Send(new UpdatePriceListCommand(own.Id, Edit(name: "X", seller: other)), PricingWorld.Marketing)).StatusCode);

        var source = await _w.Seed(distributor, distributor, _w.Today.AddDays(-10));
        var version = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing));
        Assert.Equal((distributor, source.FamilyId), (version.SellerAccountId, version.FamilyId));
    }

    [Fact]
    public async Task AC8_the_country_is_the_owners_whatever_the_request_says_and_an_owner_without_a_country_is_refused()
    {
        var kazakh = await _w.Account(country: "KZ");
        var body = FromBody("""{"countryCode":"DE"}""", kazakh);
        var created = Ok(await _w.P.Send(new CreatePriceListCommand(body), PricingWorld.Marketing));
        Assert.Equal("KZ", created.CountryCode);

        foreach (var country in new[] { null, "", "nowhere" })
        {
            var account = await _w.Account(country: country);
            var refused = await _w.P.Send(new CreatePriceListCommand(Input(account, _w.Today)), PricingWorld.Marketing);
            Assert.Equal((PricingErrors.PriceListSellerCountryMissing, 400), Answer(refused));
        }
    }

    [Fact]
    public async Task AC25_the_entry_origin_and_the_distributor_are_the_servers_not_the_bodys()
    {
        var distributor = await _w.Account();
        var depot = await _w.Account("wholesaler", distributor);
        var stranger = await _w.Account();
        var body = FromBody($$"""{"entryOrigin":"seller","distributorAccountId":"{{stranger}}","contributorIds":["x"]}""", depot);

        var created = Ok(await _w.P.Send(new CreatePriceListCommand(body), PricingWorld.Marketing));
        var source = await _w.Seed(depot, distributor, _w.Today.AddDays(-10), origin: PriceListEntryOrigins.Seller);
        var version = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing));

        var stored = await _w.Stored(created.Id);
        Assert.Equal((PriceListEntryOrigins.OwnTeam, (Guid?)distributor), (stored.EntryOrigin, stored.DistributorAccountId));
        Assert.Equal([PricingWorld.Marketing], stored.ContributorIds);
        Assert.Equal(PriceListEntryOrigins.OwnTeam, (await _w.Stored(version.Id)).EntryOrigin);
    }

    private PriceListInput FromBody(string extra, Guid seller)
    {
        var fields = $$"""
            "name":"From the body","legalEntityId":"{{PricingWorld.LeTr}}","currency":"TRY","kind":"company","validFrom":"{{_w.Today.AddDays(3):yyyy-MM-dd}}",
            "sellerAccountId":"{{seller}}","items":[{"skuId":"{{PricingWorld.Sku("TUT")}}","pharmacistPurchasePrice":10,"vatRate":10}],
            """;
        return JsonSerializer.Deserialize<PriceListInput>("{" + fields + extra.Trim()[1..], new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }

    // ── the items ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC24_the_items_of_a_distributor_list_pass_the_same_checks()
    {
        var distributor = await _w.Account();
        var draft = await _w.Draft(distributor, _w.Today.AddDays(5));

        async Task<(string, int)> Try(params PriceListItemInput[] items)
            => Answer(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(items)), PricingWorld.Marketing));

        Assert.Equal((PricingErrors.SkuRetired, 400), await Try(Item("AL5")));
        Assert.Equal((PricingErrors.SkuInvalid, 400), await Try(new PriceListItemInput(null, Guid.NewGuid(), null, 5m, null, 10m)));
        Assert.Equal((PricingErrors.PriceListItemDuplicate, 409), await Try(Item("TUT")));
        Assert.Equal((PricingErrors.PriceListItemInvalid, 400), await Try(Item("URO", -1m)));
        Assert.Equal((PricingErrors.PriceListItemInvalid, 400), await Try(new PriceListItemInput(null, PricingWorld.Sku("URO"), null, 5m, null, 101m)));

        var tut = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-TUT");
        var alm = (await _w.StoredItems(draft.Id)).Single(i => i.SkuCode == "LS-ALM");
        Ok(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("URO", 7m), Item("TUT", 9m, tut.Id)], [alm.Id])), PricingWorld.Marketing));
        Assert.Equal([("LS-TUT", 9m), ("LS-URO", 7m)],
            (await _w.StoredItems(draft.Id)).Select(i => (i.SkuCode!, i.PharmacistPurchasePrice!.Value)).OrderBy(x => x.Item1));
    }

    [Fact]
    public async Task AC30_a_zero_price_is_refused_on_a_distributor_list_and_still_allowed_on_ours()
    {
        var distributor = await _w.Account();
        var zero = new[] { Item("TUT", 0m) };

        Assert.Equal((PricingErrors.PriceListItemInvalid, 400), Answer(await _w.P.Send(new CreatePriceListCommand(Input(distributor, _w.Today, zero)), PricingWorld.Marketing)));
        var draft = await _w.Draft(distributor, _w.Today.AddDays(5));
        Assert.Equal((PricingErrors.PriceListItemInvalid, 400),
            Answer(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit([Item("URO", 5m, depot: 0m)])), PricingWorld.Marketing)));
        Ok(await _w.P.Send(new CreatePriceListCommand(Input(null, _w.Today, zero)), PricingWorld.Marketing));

        var source = await _w.Seed(distributor, distributor, _w.Today.AddDays(-10), price: 0m);
        var before = Ok(await _w.Page()).Total;
        Assert.Equal((PricingErrors.PriceListItemInvalid, 400), Answer(await _w.P.Send(
            new CreatePriceListVersionCommand(source.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing)));
        Assert.Equal(before, Ok(await _w.Page()).Total);
        var ownSource = await _w.Seed(null, null, _w.Today.AddDays(-10), price: 0m);
        Ok(await _w.P.Send(new CreatePriceListVersionCommand(ownSource.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing));
    }

    // ── who sells through an account (§4.1.1) ─────────────────────────────────────────────────────────────

    private async Task<Guid?> Seller(Guid account)
    {
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        var resolver = _w.P.Get<SellerResolver>();
        var one = await resolver.ResolveAsync(Tenant, account, limit.Token);
        var many = (await resolver.ResolveManyAsync(Tenant, [account], limit.Token))![account];
        Assert.Equal((one.Outcome, one.DistributorAccountId), (many.Outcome, many.DistributorAccountId));
        Assert.Equal(one.IsFound, one.DistributorAccountId is not null);
        return one.DistributorAccountId;
    }

    /// <summary>One question for many accounts of every kind answers what each account is answered alone.</summary>
    [Fact]
    public async Task F5_many_accounts_at_once_are_answered_like_one_by_one()
    {
        var top = await _w.Account();
        var depot = await _w.Account("wholesaler", top);
        var deep = await _w.Account(parent: depot);
        var linked = await _w.Account(parent: top);
        await _w.Link(linked, top);
        var ofLinked = await _w.Account("wholesaler", linked);
        var cycle = await _w.Account();
        var inCycle = await _w.Account(parent: cycle);
        await _w.MoveTo(cycle, inCycle);
        var gone = await _w.Account(parent: top);
        await _w.DeleteAccount(gone);
        Guid[] asked = [deep, cycle, ofLinked, top, inCycle, gone, linked, depot, deep];
        var resolver = _w.P.Get<SellerResolver>();
        using var limit = new CancellationTokenSource(TimeSpan.FromSeconds(20));

        var many = (await resolver.ResolveManyAsync(Tenant, asked, limit.Token))!;

        Assert.Equal(asked.Distinct().Order(), many.Keys.Order());
        foreach (var account in asked)
        {
            var one = await resolver.ResolveAsync(Tenant, account, limit.Token);
            Assert.Equal((one.Outcome, one.Account?.Id, one.DistributorAccountId), (many[account].Outcome, many[account].Account?.Id, many[account].DistributorAccountId));
        }

        Assert.Equal([top, null, linked, top, null, null, linked, top, top], asked.Select(a => many[a].DistributorAccountId));
    }

    [Fact]
    public async Task AC32_the_seller_is_found_through_the_parents()
    {
        var top = await _w.Account();
        var middle = await _w.Account("wholesaler", top);
        var bottom = await _w.Account("Distributor ", middle);
        Assert.Equal([top, top, top], new[] { await Seller(top), await Seller(middle), await Seller(bottom) });

        var group = await _w.Account("corporate-group");
        var underGroup = await _w.Account(parent: group);
        Assert.Equal(underGroup, await Seller(underGroup));

        var gone = await _w.Account();
        var orphan = await _w.Account(parent: gone);
        await _w.DeleteAccount(gone);
        Assert.Equal(orphan, await Seller(orphan));
        Assert.Null(await Seller(gone));
        Assert.Null(await Seller(group));

        var foreign = await _w.Account(tenant: PricingWorld.OtherTenant);
        var crossed = await _w.Account(parent: foreign);
        Assert.Equal(crossed, await Seller(crossed));
    }

    [Fact]
    public async Task AC32_a_cycle_ends_and_has_no_seller()
    {
        var a = await _w.Account();
        var b = await _w.Account(parent: a);
        await _w.MoveTo(a, b);

        Assert.Null(await Seller(a));
        Assert.Equal((PricingErrors.PriceListSellerInvalid, 400), Answer(await _w.P.Send(new CreatePriceListCommand(Input(b, _w.Today)), PricingWorld.Marketing)));

        // ten parents are still climbed, eleven are not
        var chain = new List<Guid> { await _w.Account() };
        for (var i = 0; i < 11; i++)
        {
            chain.Add(await _w.Account(parent: chain[^1]));
        }

        Assert.Equal(chain[0], await Seller(chain[10]));
        Assert.Null(await Seller(chain[11]));
    }

    [Fact]
    public async Task AC32_an_active_sub_distributor_link_stops_the_climb()
    {
        var main = await _w.Account();
        var now = _w.P.Clock.GetUtcNow();

        async Task<Guid> Sub(DateTimeOffset? from, DateTimeOffset? to, string status = "active")
        {
            var sub = await _w.Account(parent: main);
            await _w.Link(sub, main, from, to, status);
            return sub;
        }

        var active = await Sub(now.AddDays(-5), now.AddDays(5));
        var open = await Sub(null, null);
        var depotOfActive = await _w.Account("wholesaler", active);
        Assert.Equal([active, open, active], new[] { await Seller(active), await Seller(open), await Seller(depotOfActive) });

        var expired = await Sub(now.AddDays(-50), now.AddDays(-5));
        var future = await Sub(now.AddDays(5), null);
        var ended = await Sub(null, null, "inactive");
        Assert.Equal([main, main, main, main], new[] { await Seller(expired), await Seller(future), await Seller(ended), await Seller(main) });
    }

    /// <summary>The link stops the climb of the sub-distributor only: the main distributor it names goes on to its own parent.</summary>
    [Fact]
    public async Task AC32_the_main_distributor_of_a_link_still_climbs_to_its_own_parent()
    {
        var top = await _w.Account();
        var main = await _w.Account(parent: top);
        var sub = await _w.Account(parent: main);
        await _w.Link(sub, main);
        var depotOfMain = await _w.Account("wholesaler", main);
        var depotOfSub = await _w.Account("wholesaler", sub);
        Guid[] asked = [main, sub, depotOfMain, depotOfSub];
        Guid?[] expected = [top, sub, top, sub];

        foreach (var (account, seller) in asked.Zip(expected))
        {
            Assert.Equal(seller, await Seller(account));
        }

        var many = (await _w.P.Get<SellerResolver>().ResolveManyAsync(Tenant, asked, default))!;
        Assert.Equal(expected, asked.Select(a => many[a].DistributorAccountId));
        Assert.Equal((top, sub), ((await _w.Draft(main, _w.Today.AddDays(5))).DistributorAccountId, (await _w.Draft(sub, _w.Today.AddDays(5))).DistributorAccountId));
    }

    [Fact]
    public async Task AC32_accounts_that_cannot_be_read_are_503_and_nothing_is_written()
    {
        var distributor = await _w.Account();
        var depot = await _w.Account(parent: distributor);
        var published = await _w.Seed(depot, distributor, _w.Today.AddDays(-3));
        var draft = await _w.Draft(depot, _w.Today.AddDays(5));
        _w.Accounts.Down = true;

        var expected = (PricingErrors.AccountDataUnavailable, 503);
        Assert.Equal(expected, Answer(await _w.P.Send(new CreatePriceListCommand(Input(depot, _w.Today)), PricingWorld.Marketing)));
        Assert.Equal(expected, Answer(await _w.P.Send(new UpdatePriceListCommand(draft.Id, Edit(name: "Z")), PricingWorld.Marketing)));
        Assert.Equal(expected, Answer(await _w.P.Send(new CreatePriceListVersionCommand(published.Id, new PriceListVersionInput(null, _w.Today.AddDays(9), null)), PricingWorld.Marketing)));
        Assert.Equal(expected, Answer(await _w.Submit(draft.Id)));
        Assert.Equal(expected, Answer(await _w.Read(published.Id)));
        Assert.Equal(expected, Answer(await _w.Page()));
        Assert.Equal(expected, Answer(await _w.P.Send(new GetPricingContractQuery(PricingWorld.LeTr, depot))));

        Assert.Equal((PriceListStatuses.Draft, draft.Name), ((await _w.Stored(draft.Id)).Status, (await _w.Stored(draft.Id)).Name));
        _w.Accounts.Down = false;
        Assert.Equal(2, Ok(await _w.Page()).Total);
    }

    [Fact]
    public async Task AC32_relationships_that_cannot_be_read_are_503_never_no_link()
    {
        using var w = new SellerWorld(mongo) { RelationshipsDown = true };
        var main = await w.Account();
        var sub = await w.Account(parent: main);

        Assert.Equal((PricingErrors.AccountDataUnavailable, 503), Answer(await w.P.Send(new CreatePriceListCommand(Input(sub, w.Today)), PricingWorld.Marketing)));
        Assert.Equal(SellerResolutionOutcome.Unavailable, (await w.P.Get<SellerResolver>().ResolveAsync(Tenant, sub, default)).Outcome);
    }

    // ── the country and the family of a new version (§4.2) ────────────────────────────────────────────────

    [Fact]
    public async Task AC34_a_new_version_reads_the_country_again_and_its_number_is_never_repeated()
    {
        var distributor = await _w.Account(country: "TR");
        var source = await _w.Seed(distributor, distributor, _w.Today.AddDays(-10));
        PriceListVersionInput Next(int days) => new(null, _w.Today.AddDays(days), null);

        var second = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, Next(5)), PricingWorld.Marketing));
        await _w.SetAccount(distributor, Builders<AccountRow>.Update.Set(a => a.CountryRef, "KZ"));
        var third = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, Next(6)), PricingWorld.Marketing));
        var fourth = Ok(await _w.P.Send(new CreatePriceListVersionCommand(source.Id, Next(7)), PricingWorld.Marketing));

        Assert.Equal([("TR", 2), ("KZ", 3), ("KZ", 4)], new[] { second, third, fourth }.Select(v => (v.CountryCode, v.ListVersion)));
    }

    [Fact]
    public async Task AC34_the_owner_filter_tells_every_list_our_companys_and_one_accounts_apart()
    {
        var a = await _w.Account();
        var b = await _w.Account();
        var own = await _w.Seed(null, null, _w.Today);
        var ofA = await _w.Seed(a, a, _w.Today);
        await _w.Seed(b, b, _w.Today);

        Assert.Equal(3, Ok(await _w.Page()).Total);
        Assert.Equal([own.Id], Ok(await _w.Page(seller: "own")).Items.Select(l => l.Id));
        Assert.Equal([ofA.Id], Ok(await _w.Page(seller: a.ToString())).Items.Select(l => l.Id));
        foreach (var broken in new[] { "abc", Guid.Empty.ToString() })
        {
            Assert.Equal((PricingErrors.Invalid, 400), Answer(await _w.Page(seller: broken)));
            Assert.Equal(400, (await _w.P.Send(new GetPriceListExportQuery(null, null, null, null, null, null, broken))).StatusCode);
        }

        var export = Ok(await _w.P.Send(new GetPriceListExportQuery(null, null, null, null, null, null, "own")));
        using var workbook = new ClosedXML.Excel.XLWorkbook(new MemoryStream(export.Content));
        Assert.Equal(2, workbook.Worksheet(1).RangeUsed()!.RowCount());          // header + our own list
    }

    // ── the proposed currency (§4.2) ────────────────────────────────────────────────────────────────

    private async Task<string?> Currency(Guid account, Guid? legalEntity = null)
        => Ok(await _w.P.Send(new GetPricingContractQuery(legalEntity ?? PricingWorld.LeTr, account))).DefaultCurrency;

    [Fact]
    public async Task AC38_the_proposed_currency_is_the_owners_then_its_distributors_then_the_countrys()
    {
        var distributor = await _w.Account(country: "TR");
        var depot = await _w.Account("wholesaler", distributor, country: "KZ");
        Assert.Equal("KZT", await Currency(depot));

        await _w.Seed(distributor, distributor, _w.Today.AddDays(-30), _w.Today.AddDays(-5), currency: "EUR");   // its own end passed: still the last one
        await _w.Seed(distributor, distributor, _w.Today.AddDays(5), currency: "JPY");                            // not started
        Assert.Equal("EUR", await Currency(depot));

        await _w.Seed(depot, distributor, _w.Today.AddDays(-40), currency: "USD");
        Assert.Equal("USD", await Currency(depot));
        Assert.Equal("EUR", await Currency(distributor));

        Assert.Null(Ok(await _w.P.Send(new GetPricingContractQuery())).DefaultCurrency);
        Assert.Equal("KZT", Ok(await _w.P.Send(new GetPricingContractQuery(null, depot))).DefaultCurrency);
        Assert.Equal((PricingErrors.PriceListSellerInvalid, 400), Answer(await _w.P.Send(new GetPricingContractQuery(PricingWorld.LeTr, Guid.NewGuid()))));
    }

    [Fact]
    public async Task AC38_an_inactive_currency_the_main_distributor_and_the_earlier_distributor_do_not_count()
    {
        var main = await _w.Account(country: "TR");
        var sub = await _w.Account(parent: main, country: "KZ");
        await _w.Link(sub, main);
        await _w.Seed(main, main, _w.Today.AddDays(-30), currency: "EUR");
        Assert.Equal("KZT", await Currency(sub));

        var depot = await _w.Account("wholesaler", sub, country: "KZ");
        await _w.Seed(depot, main, _w.Today.AddDays(-3), currency: "USD");        // from the time it belonged to the main distributor
        Assert.Equal("KZT", await Currency(depot));

        await _w.Seed(sub, sub, _w.Today.AddDays(-3), currency: "XXX");           // not in the reference set: the next candidate
        Assert.Equal("KZT", await Currency(depot));
        _w.P.Currencies.Published.Remove("KZT");
        Assert.Null(await Currency(depot));
        _w.P.Currencies.Missing = true;
        Assert.Equal(503, (await _w.P.Send(new GetPricingContractQuery(PricingWorld.LeTr, depot))).StatusCode);
    }

    // ── the phases (§4.3) ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC23_only_the_last_started_list_of_an_account_is_expired_in_use()
    {
        var distributor = await _w.Account();
        var older = await _w.Seed(distributor, distributor, _w.Today.AddDays(-60), _w.Today.AddDays(-40));
        var last = await _w.Seed(distributor, distributor, _w.Today.AddDays(-30), _w.Today.AddDays(-5));
        var next = await _w.Seed(distributor, distributor, _w.Today.AddDays(4));
        var own = await _w.Seed(null, null, _w.Today.AddDays(-30), _w.Today.AddDays(-5));

        var phases = Ok(await _w.Page()).Items.ToDictionary(l => l.Id, l => l.Phase);

        Assert.Equal((PriceListPhases.Past, PriceListPhases.ExpiredInUse, PriceListPhases.Planned, PriceListPhases.Past),
            (phases[older.Id], phases[last.Id], phases[next.Id], phases[own.Id]));
        Assert.Equal(PriceListPhases.ExpiredInUse, Ok(await _w.Read(last.Id)).Phase);
        Assert.Equal([last.Id], Ok(await _w.Page(PriceListPhases.ExpiredInUse)).Items.Select(l => l.Id));

        // the first day of the next list ends it
        _w.P.Clock.Now = _w.P.Clock.Now.AddDays(4);
        Assert.Equal((PriceListPhases.Past, PriceListPhases.InForce), (Ok(await _w.Read(last.Id)).Phase, Ok(await _w.Read(next.Id)).Phase));
    }

    [Fact]
    public async Task AC23_a_moved_depots_earlier_list_is_seller_changed_and_leaves_the_new_distributors_list_alone()
    {
        var before = await _w.Account();
        var now = await _w.Account();
        var depot = await _w.Account("wholesaler", now);
        var current = await _w.Seed(depot, now, _w.Today.AddDays(-20));
        var earlier = await _w.Seed(depot, before, _w.Today.AddDays(-10));                  // it even started later
        var planned = await _w.Seed(depot, before, _w.Today.AddDays(10));
        var past = await _w.Seed(depot, before, _w.Today.AddDays(-50), _w.Today.AddDays(-45));

        var rows = Ok(await _w.Page()).Items.ToDictionary(l => l.Id);

        Assert.Equal((PriceListPhases.InForce, (DateOnly?)null), (rows[current.Id].Phase, rows[current.Id].EffectiveValidTo));
        Assert.Equal((PriceListPhases.SellerChanged, PriceListPhases.SellerChanged, PriceListPhases.Past),
            (rows[earlier.Id].Phase, rows[planned.Id].Phase, rows[past.Id].Phase));
        Assert.Equal(PriceListPhases.SellerChanged, Ok(await _w.Read(earlier.Id)).Phase);
    }

    [Fact]
    public async Task AC23_a_phase_filter_counts_every_page()
    {
        var before = await _w.Account();
        var now = await _w.Account();
        var inForce = new List<Guid>();
        var changed = new List<Guid>();
        for (var i = 0; i < 3; i++)
        {
            var depot = await _w.Account("wholesaler", now);
            inForce.Add((await _w.Seed(depot, now, _w.Today.AddDays(-20 - i))).Id);
            changed.Add((await _w.Seed(depot, before, _w.Today.AddDays(-10 - i))).Id);
        }

        foreach (var (phase, ids) in new[] { (PriceListPhases.InForce, inForce), (PriceListPhases.SellerChanged, changed) })
        {
            var first = Ok(await _w.Page(phase, page: 1, size: 2));
            var second = Ok(await _w.Page(phase, page: 2, size: 2));
            Assert.Equal((3L, 3L, 2, 1), (first.Total, second.Total, first.Items.Count, second.Items.Count));
            Assert.Equal(ids.Order(), first.Items.Concat(second.Items).Select(l => l.Id).Order());
        }
    }

    [Fact]
    public async Task AC40_two_lists_of_one_day_are_told_apart_by_the_publication_not_by_the_read_order()
    {
        var distributor = await _w.Account();
        mongo.Db.GetCollection<PriceList>("commercial_price_lists").Indexes.DropOne("ux_commercial_price_lists_tenant_le_seller_distributor_from_published");
        try
        {
            var day = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero);
            var early = await _w.Seed(distributor, distributor, _w.Today.AddDays(-3), publishedAt: day);
            var late = await _w.Seed(distributor, distributor, _w.Today.AddDays(-3), publishedAt: day.AddHours(5));
            var middle = await _w.Seed(distributor, distributor, _w.Today.AddDays(-3), publishedAt: day.AddHours(2));

            foreach (var reversed in new[] { false, true })
            {
                _w.Lists.ReverseReads = reversed;
                Assert.Equal([late.Id], Ok(await _w.Page(PriceListPhases.InForce)).Items.Select(l => l.Id));
                var read = (await _w.Lists.ListPublishedAsync(Tenant, PricingWorld.LeTr, "TR", distributor, default)).ToList();
                Assert.Equal(late.Id, PricingCommon.LastValidOn(read, _w.Today)!.Id);
            }

            Assert.Equal(PriceListPhases.Past, Ok(await _w.Read(early.Id)).Phase);
            Assert.Equal(PriceListPhases.Past, Ok(await _w.Read(middle.Id)).Phase);
        }
        finally
        {
            mongo.Clear();
            mongo.RestoreIndexes();
        }
    }
}
