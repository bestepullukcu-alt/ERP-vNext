using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories.Commercial;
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

    /// <summary>DL-2: what the recomputation is for — the corrected list prices an order again.</summary>
    [Fact]
    public async Task AC41_a_corrected_list_is_the_one_an_order_uses()
    {
        var main = await _w.Account();
        var sub = await _w.Account(parent: main);
        var depot = await _w.Account("wholesaler", sub);
        var ofMain = await _w.Seed(main, main, _w.Today.AddDays(-3));
        var ofSub = await _w.Seed(sub, main, _w.Today.AddDays(-9));
        var ofDepot = await _w.Seed(depot, main, _w.Today.AddDays(-9));
        await _w.Link(sub, main, _w.P.Clock.GetUtcNow().AddDays(-1));

        async Task<Guid?> Used()
        {
            var found = await _w.P.Get<SellerResolver>().ResolveCandidatesAsync(SellerWorld.Tenant, depot, default);
            Assert.Equal(SellerResolutionOutcome.Found, found.Seller.Outcome);
            return (await _w.P.Get<IPricingEvaluator>().EvaluateAsync(new EvaluationRequest(SellerWorld.Tenant, PricingWorld.LeTr, "TR", _w.Today,
                PriceTiers.PharmacistPurchase, null, [new EvaluationLine(1, PricingWorld.Sku("TUT"), 5)], SellerCandidates: found.Candidates))).PriceList?.Id;
        }

        Recompute();
        Assert.Equal(ofMain.Id, await Used());

        Recompute(ofSub.Id);
        Assert.Equal(ofSub.Id, await Used());

        Recompute(ofDepot.Id);
        Assert.Equal(ofDepot.Id, await Used());
    }

    // ── the two indexes: measured, required, reported (§4.6) ───────────────────────────────────────

    private const string ReadIndex = "ix_commercial_price_lists_tenant_le_seller_status_from";
    private const string UniqueIndex = "ux_commercial_price_lists_tenant_le_seller_distributor_from_published";
    private const string EarlierIndex = "ix_commercial_price_lists_tenant_le_country_status_from";
    private const string LaterIndex = "ux_commercial_price_list_items_tenant_list_sku";

    private string Check()
    {
        var (exit, output, error) = MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js", ("FU04_MODE", "CHECK"));
        Assert.True(exit == 0, output + error);
        return output;
    }

    private bool HasIndex(string collection, string name) => mongo.Raw(collection).Indexes.List().ToList().Any(i => i["name"] == name);

    /// <summary>An index of another shape under the name: creating the real one fails with a conflict.</summary>
    private void Occupy(string name)
    {
        mongo.Raw(Lists).Indexes.DropOne(name);
        mongo.Raw(Lists).Indexes.CreateOne(new CreateIndexModel<BsonDocument>(new BsonDocument("Occupied_" + name, 1), new CreateIndexOptions { Name = name }));
    }

    /// <summary>The start of the service; returns what it wrote to the standard error.</summary>
    private string StartService()
    {
        var before = Console.Error;
        using var captured = new StringWriter();
        Console.SetError(TextWriter.Synchronized(captured));
        try
        {
            mongo.RestoreIndexes();
        }
        finally
        {
            Console.SetError(before);
        }

        return captured.ToString();
    }

    private void WithIndexesRestored(Action test)
    {
        try
        {
            test();
        }
        finally
        {
            mongo.Clear();
            foreach (var name in new[] { ReadIndex, UniqueIndex, EarlierIndex }.Where(n => HasIndex(Lists, n)))
            {
                mongo.Raw(Lists).Indexes.DropOne(name);
            }

            mongo.RestoreIndexes();
        }
    }

    [Fact]
    public async Task F1_a_pair_that_stops_the_unique_index_is_reported_and_stops_nothing_else()
    {
        var distributor = await _w.Account();
        mongo.Raw(Lists).Indexes.DropOne(UniqueIndex);
        mongo.Raw(Lists).Indexes.DropOne(ReadIndex);
        mongo.Raw(Items).Indexes.DropOne(LaterIndex);
        await _w.Seed(distributor, distributor, _w.Today);
        await _w.Seed(distributor, distributor, _w.Today);
        WithIndexesRestored(() =>
        {
            var errors = StartService();

            Assert.Contains($"Index={UniqueIndex} Reason=11000 DuplicateKey", errors);
            Assert.DoesNotContain(ReadIndex, errors);
            Assert.DoesNotContain(SellerWorld.Tenant.ToString("D"), errors);
            Assert.DoesNotContain(distributor.ToString("D"), errors);
            Assert.Equal((false, true, true), (HasIndex(Lists, UniqueIndex), HasIndex(Lists, ReadIndex), HasIndex(Items, LaterIndex)));
        });
        Assert.DoesNotContain("commercial_price_lists", StartService());
    }

    [Fact]
    public void F1_neither_an_earlier_index_nor_the_other_one_keeps_an_index_from_being_created() => WithIndexesRestored(() =>
    {
        Occupy(EarlierIndex);
        mongo.Raw(Lists).Indexes.DropOne(UniqueIndex);
        mongo.Raw(Lists).Indexes.DropOne(ReadIndex);
        StartService();
        Assert.Equal((true, true), (HasIndex(Lists, UniqueIndex), HasIndex(Lists, ReadIndex)));

        Occupy(ReadIndex);
        mongo.Raw(Lists).Indexes.DropOne(UniqueIndex);
        Assert.Contains($"Index={ReadIndex} Reason=", StartService());
        Assert.True(HasIndex(Lists, UniqueIndex));
    });

    [Fact]
    public async Task F1_the_check_counts_the_pairs_of_every_tenant_and_names_a_missing_index_without_writing()
    {
        var output = Check();
        Assert.Contains("çift yayımlı liste: 0", output);
        Assert.Contains($"indeks {ReadIndex}: var", output);
        Assert.Contains($"indeks {UniqueIndex}: var", output);

        var distributor = await _w.Account();
        mongo.Raw(Lists).Indexes.DropOne(UniqueIndex);
        Occupy(ReadIndex);
        var first = await _w.Seed(distributor, distributor, _w.Today, tenant: PricingWorld.OtherTenant);
        var second = await _w.Seed(distributor, distributor, _w.Today, tenant: PricingWorld.OtherTenant);
        await _w.Seed(distributor, distributor, _w.Today);
        await _w.Seed(distributor, distributor, _w.Today, status: PriceListStatuses.Draft);
        await _w.Seed(null, null, _w.Today);
        await _w.Seed(null, null, _w.Today);
        var before = await mongo.Raw(Lists).Find(new BsonDocument()).ToListAsync();
        WithIndexesRestored(() =>
        {
            output = Check();

            Assert.Contains("çift yayımlı liste: 1", output);
            Assert.Contains(first.Id.ToString("D"), output);
            Assert.Contains(second.Id.ToString("D"), output);
            Assert.Contains($"indeks {UniqueIndex}: YOK", output);
            Assert.Contains($"indeks {ReadIndex}: FARKLI", output);
            Assert.Equal(before, mongo.Raw(Lists).Find(new BsonDocument()).ToList());
        });
        Assert.NotEqual(0, MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js", ("FU04_MODE", "CHEK")).Exit);
    }

    [Fact]
    public async Task F1_the_recomputation_writes_nothing_without_the_unique_index()
    {
        var main = await _w.Account();
        var sub = await _w.Account(parent: main);
        await _w.Link(sub, main);
        var list = await _w.Seed(sub, main, _w.Today);
        var before = await Distributors();
        mongo.Raw(Lists).Indexes.DropOne(UniqueIndex);
        try
        {
            var (exit, _, error) = MongoScript.Run(mongo.Db, "mod0156-fu04-distributor-recompute.js", ("FU04_TENANT_ID", SellerWorld.Tenant.ToString("D")),
                ("FU04_LIST_IDS", list.Id.ToString("D")), ("FU04_APPLY", "YES"));

            Assert.NotEqual(0, exit);
            Assert.Contains("DUR: tekil indeks yok", error);
            Assert.Equal(before, await Distributors());
        }
        finally
        {
            mongo.RestoreIndexes();
        }
    }

    // ── the change log of the recomputation ───────────────────────────────────────────────────────

    [Fact]
    public async Task F6_a_written_list_leaves_the_row_the_application_would_write_and_the_rollback_keeps_it()
    {
        var main = await _w.Account();
        var sub = await _w.Account(parent: main);
        await _w.Link(sub, main);
        var list = await _w.Seed(sub, main, _w.Today);
        var skipped = await _w.Seed(sub, main, _w.Today.AddDays(1), status: PriceListStatuses.InReview);
        Recompute();
        Assert.Equal(0, Count(Log));

        Recompute(list.Id, skipped.Id);

        var row = await mongo.Raw(Log).Find(new BsonDocument()).SingleAsync();
        var repository = new PricingChangeLogRepository(mongo.Db);
        var filter = new PricingChangeLogFilter([PricingChangeEntityTypes.PriceList], list.Id, null, null, null, null);
        var read = Assert.Single((await repository.ListAsync(SellerWorld.Tenant, filter, 0, 10, default)).Items);
        Assert.Equal((PricingChangeEntityTypes.PriceList, list.Id, list.Version + 1, (Guid?)list.FamilyId, PricingChangeActions.Updated),
            (read.EntityType, read.EntityId, read.EntityVersion, read.ParentId, read.Action));
        Assert.Equal("script:mod0156-fu04-distributor-recompute", read.ByUserId);
        Assert.InRange(read.At, DateTimeOffset.UtcNow.AddMinutes(-2), DateTimeOffset.UtcNow.AddMinutes(2));

        // the same row by the application's own writer: the same fields, types and change
        await new PricingChangeLogWriter(repository).WriteAsync(SellerWorld.Tenant, PricingChangeEntityTypes.PriceList, list.Id, list.Version + 1,
            list.FamilyId, PricingChangeActions.Updated, "someone", PricingChangeLogWriter.Diff(("distributorAccountId", main, sub)), default);
        var own = await mongo.Raw(Log).Find(new BsonDocument("ByUserId", "someone")).SingleAsync();
        Assert.Equal(own["Changes"], row["Changes"]);
        Assert.Equal(Shape(own), Shape(row));

        Rollback("DL-1");
        Assert.Equal((0L, 2L), (Count(Lists), Count(Log)));
        Assert.Equal(2, (await repository.ListAsync(SellerWorld.Tenant, filter, 0, 10, default)).Total);
    }

    private const string Log = "commercial_pricing_change_log";

    private static IEnumerable<string> Shape(BsonDocument row)
        => row.Elements.Select(e => $"{e.Name}:{e.Value.BsonType}" + (e.Value is BsonArray a ? $"[{string.Join(',', a.Select(x => x.BsonType))}]" : "")).Order(StringComparer.Ordinal);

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
