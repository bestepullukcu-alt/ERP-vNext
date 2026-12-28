using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU04 DL-1 — the two go-live scripts, run as they are against the test's own mongod: the rollback (§4.5) and the
/// recomputation of the distributor after a sub-distributor link is entered late (§4.1.1).
/// </summary>
[Collection("pricing-mongo")]
public sealed class PriceListSellerScriptTests(PricingMongo mongo) : IDisposable
{
    private const string Lists = "commercial_price_lists";
    private const string Items = "commercial_price_list_items";
    private const string Imports = "commercial_price_list_imports";
    private const string Rows = "commercial_price_list_import_rows";
    private const string Aside = "_fu04_rollback";
    private readonly SellerWorld _w = new(mongo);

    public void Dispose() => _w.Dispose();

    private string Rollback(string slices, bool apply = true)
    {
        var (exit, output, error) = MongoScript.Run(mongo.Db, "mod0156-fu04-rollback.js", ("FU04_SLICES", slices), ("FU04_APPLY", apply ? "YES" : ""));
        Assert.True(exit == 0, output + error);
        return output;
    }

    private long Count(string collection, BsonDocument? filter = null) => mongo.Raw(collection).CountDocuments(filter ?? new BsonDocument());

    private static BsonDocument Has(params string[] fields) => new("$or", new BsonArray(fields.Select(f => new BsonDocument(f, new BsonDocument("$exists", true)))));

    /// <summary>What the later slice DL-3 stores: item codes, and a distributor's import with a row.</summary>
    private async Task SeedLaterSlice(Guid ownList, Guid seller)
    {
        await mongo.Raw(Items).UpdateManyAsync(new BsonDocument("PriceListId", ownList.ToString("D")),
            new BsonDocument("$set", new BsonDocument { ["DistributorSkuCode"] = "D-1", ["SkuFromRecord"] = true }));
        foreach (var owner in new Guid?[] { seller, null })
        {
            var import = new PriceListImport { TenantId = SellerWorld.Tenant, Name = "File", LegalEntityId = PricingWorld.LeTr, CountryCode = "TR", Currency = "TRY" };
            await mongo.Db.GetCollection<PriceListImport>(Imports).InsertOneAsync(import);
            await mongo.Db.GetCollection<PriceListImportRow>(Rows).InsertOneAsync(new PriceListImportRow { TenantId = import.TenantId, ImportId = import.Id, RowNo = 1 });
            if (owner is { } id)
            {
                await mongo.Raw(Imports).UpdateOneAsync(new BsonDocument("_id", import.Id.ToString("D")),
                    new BsonDocument("$set", new BsonDocument("SellerAccountId", id.ToString("D"))));
            }
        }
    }

    [Fact]
    public async Task AC33_the_rollback_of_DL1_leaves_no_new_field_and_takes_every_distributor_list_aside()
    {
        var distributor = await _w.Account();
        var own = await _w.InReview(null, _w.Today.AddDays(3));                                   // carries contributors and a digest
        var draft = await _w.Draft(distributor, _w.Today.AddDays(4));
        var sent = await _w.InReview(distributor, _w.Today.AddDays(5));
        var published = await _w.Seed(distributor, distributor, _w.Today.AddDays(-5));
        var foreign = await _w.Seed(distributor, distributor, _w.Today.AddDays(-5), tenant: PricingWorld.OtherTenant);
        var deleted = await _w.Seed(distributor, distributor, _w.Today.AddDays(-6), status: PriceListStatuses.Discarded);
        await mongo.Raw(Lists).UpdateOneAsync(new BsonDocument("_id", deleted.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("IsDeleted", true)));
        await SeedLaterSlice(own.Id, distributor);
        var (lists, items) = (Count(Lists), Count(Items));

        Rollback("DL-1", apply: false);
        Assert.Equal((lists, items, 0L), (Count(Lists), Count(Items), Count(Lists + Aside)));

        var output = Rollback("DL-1");

        string[] fields = ["SellerAccountId", "SellerAccountName", "SellerAccountCode", "DistributorAccountId", "EntryOrigin", "ContributorIds", "SubmittedItems"];
        Assert.Contains("kalan yeni alan: 0", output);
        Assert.Equal(0, Count(Lists, Has(fields)));
        Assert.Equal(0, Count(Items, Has("DistributorSkuCode", "SkuFromRecord")));
        Assert.Equal(own.Id.ToString("D"), (await mongo.Raw(Lists).Find(new BsonDocument()).SingleAsync())["_id"].AsString);
        Assert.Equal(new[] { draft.Id, sent.Id, published.Id, foreign.Id, deleted.Id }.Select(i => i.ToString("D")).Order(StringComparer.Ordinal),
            (await mongo.Raw(Lists + Aside).Find(new BsonDocument()).ToListAsync()).Select(d => d["_id"].AsString).Order(StringComparer.Ordinal));
        Assert.Equal(2, Count(Items));                                                             // our list's own
        Assert.Equal(items - 2, Count(Items + Aside));
        Assert.Equal((1L, 1L, 1L, 1L), (Count(Imports), Count(Rows), Count(Imports + Aside), Count(Rows + Aside)));

        Rollback("DL-1");                                                                          // a second run changes nothing
        Assert.Equal((1L, 5L), (Count(Lists), Count(Lists + Aside)));
    }

    [Fact]
    public async Task AC33_the_rollback_of_DL3_alone_leaves_the_distributor_lists_in_place()
    {
        var distributor = await _w.Account();
        var own = await _w.Draft(null, _w.Today.AddDays(3));
        var published = await _w.Seed(distributor, distributor, _w.Today.AddDays(-5));
        await SeedLaterSlice(own.Id, distributor);

        Rollback("DL-3");

        var stored = await _w.Stored(published.Id);
        Assert.Equal((PriceListStatuses.Published, (Guid?)distributor, (Guid?)distributor), (stored.Status, stored.SellerAccountId, stored.DistributorAccountId));
        Assert.Single(await _w.StoredItems(published.Id));
        Assert.Equal(0, Count(Items, Has("DistributorSkuCode", "SkuFromRecord")));
        Assert.Equal((1L, 1L, 0L), (Count(Imports), Count(Imports + Aside), Count(Lists + Aside)));
    }

    [Fact]
    public void AC33_the_rollback_refuses_to_run_without_known_slices()
    {
        foreach (var slices in new[] { "", "DL-9" })
        {
            Assert.NotEqual(0, MongoScript.Run(mongo.Db, "mod0156-fu04-rollback.js", ("FU04_SLICES", slices), ("FU04_APPLY", "YES")).Exit);
        }
    }

    // ── the recomputation ─────────────────────────────────────────────────────────────────────────

    private string Recompute(params Guid[] chosen)
    {
        var (exit, output, error) = MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js", ("FU04_TENANT_ID", SellerWorld.Tenant.ToString("D")),
            ("FU04_LIST_IDS", string.Join(',', chosen)), ("FU04_APPLY", chosen.Length > 0 ? "YES" : ""));
        Assert.True(exit == 0, output + error);
        return output;
    }

    [Fact]
    public async Task AC41_the_dry_run_lists_what_does_not_match_and_writes_nothing_and_a_write_touches_only_the_chosen_lists()
    {
        var main = await _w.Account();
        var stranger = await _w.Account();
        var sub = await _w.Account(parent: main);
        var depot = await _w.Account("wholesaler", sub);
        var unlinked = await _w.Account("wholesaler", stranger);
        var from = _w.Today.AddDays(-5);
        var ofSub = await _w.Seed(sub, main, from);
        var ofDepot = await _w.Seed(depot, main, from);
        var notChosen = await _w.Seed(depot, main, from.AddDays(-20));
        var movedIn = await _w.Seed(depot, stranger, from.AddDays(-9));           // its day is free: only the recorded distributor keeps it out; it belonged to another distributor before
        var sent = await _w.Seed(sub, main, from.AddDays(1), status: PriceListStatuses.InReview);
        var draft = await _w.Seed(sub, main, from.AddDays(2), status: PriceListStatuses.Draft);
        var noLink = await _w.Seed(unlinked, main, from);
        var right = await _w.Seed(sub, sub, from.AddDays(-30));
        var theirs = await _w.Seed(sub, main, from.AddDays(3), origin: PriceListEntryOrigins.Seller);
        await _w.Link(sub, main, _w.P.Clock.GetUtcNow().AddDays(-1));

        var before = await Distributors();
        var dry = Recompute();

        foreach (var id in new[] { ofSub, ofDepot, notChosen, movedIn, sent, draft })
        {
            Assert.Contains($"LİSTE {id.Id:D}", dry);
        }

        Assert.Contains($"başlangıç {from:yyyy-MM-dd}", dry);
        Assert.Contains("yayım 2026-10-01", dry);
        foreach (var id in new[] { noLink, right, theirs })
        {
            Assert.DoesNotContain(id.Id.ToString("D"), dry);
        }

        Assert.Equal(before, await Distributors());

        var output = Recompute(ofSub.Id, ofDepot.Id, movedIn.Id, sent.Id, draft.Id, noLink.Id);

        var after = await Distributors();
        foreach (var written in new[] { ofSub, ofDepot, draft })
        {
            Assert.Equal((sub, 1), after[written.Id]);
        }

        foreach (var kept in new[] { notChosen, movedIn, sent, noLink, right, theirs })
        {
            Assert.Equal(before[kept.Id], after[kept.Id]);
        }

        Assert.Contains("yazılan liste: 3", output);
        Assert.Equal(PriceListPhases.InForce, SellerWorld.Ok(await _w.Read(ofSub.Id)).Phase);
    }

    [Fact]
    public async Task AC41_a_main_distributor_above_the_link_counts_an_ended_link_does_not_and_a_taken_day_is_skipped()
    {
        var top = await _w.Account();
        var main = await _w.Account(parent: top);
        var sub = await _w.Account(parent: main);
        var ended = await _w.Account(parent: main);
        await _w.Link(sub, main);
        await _w.Link(ended, main, null, DateTimeOffset.UtcNow.AddDays(-1));
        var day = _w.Today.AddDays(-5);
        var ofTop = await _w.Seed(sub, top, day);
        var taken = await _w.Seed(sub, top, day.AddDays(1));
        await _w.Seed(sub, sub, day.AddDays(1));
        var ofEnded = await _w.Seed(ended, main, day);

        var output = Recompute(taken.Id, ofTop.Id, ofEnded.Id);

        var after = await Distributors();
        Assert.Equal((sub, top, main), (after[ofTop.Id].Distributor, after[taken.Id].Distributor, after[ofEnded.Id].Distributor));
        Assert.Contains($"ATLANDI {taken.Id:D}: aynı satıcı ve günde", output);
    }

    /// <summary>The script repeats the rule of <see cref="SellerResolver"/>; the two answers are compared account by account.</summary>
    [Fact]
    public async Task AC41_the_script_and_the_resolver_name_the_same_distributor()
    {
        var top = await _w.Account();
        var main = await _w.Account(parent: top);
        var sub = await _w.Account("wholesaler", main);
        await _w.Link(sub, main);
        var depot = await _w.Account(parent: sub);
        var deep = await _w.Account(parent: depot);
        var lists = new Dictionary<Guid, PriceList>();
        foreach (var account in new[] { sub, depot, deep })
        {
            lists[account] = await _w.Seed(account, main, _w.Today);
        }

        Recompute(lists.Values.Select(l => l.Id).ToArray());

        var resolver = _w.P.Get<SellerResolver>();
        var after = await Distributors();
        foreach (var (account, list) in lists)
        {
            Assert.Equal((await resolver.ResolveAsync(SellerWorld.Tenant, account, default)).DistributorAccountId, after[list.Id].Distributor);
        }
    }

    [Fact]
    public void AC41_the_recomputation_needs_a_tenant_and_the_chosen_lists_to_write()
    {
        Assert.NotEqual(0, MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js").Exit);
        Assert.NotEqual(0, MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js",
            ("FU04_TENANT_ID", SellerWorld.Tenant.ToString("D")), ("FU04_APPLY", "YES")).Exit);
    }

    private async Task<Dictionary<Guid, (Guid Distributor, int Version)>> Distributors()
        => (await mongo.Db.GetCollection<PriceList>(Lists).Find(FilterDefinition<PriceList>.Empty).ToListAsync())
            .ToDictionary(l => l.Id, l => (l.DistributorAccountId ?? Guid.Empty, l.Version));
}
