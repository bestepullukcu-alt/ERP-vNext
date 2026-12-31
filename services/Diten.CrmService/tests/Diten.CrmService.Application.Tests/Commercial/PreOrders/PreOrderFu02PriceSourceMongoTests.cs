using System.Globalization;
using System.Text.Json;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Infrastructure.Commercial;
using Diten.CrmService.Persistence.Repositories;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-2 with the production account, relationship, price list, order and settings stores on the test's own mongod: AC-21 (what the
/// order keeps of an ended list), AC-23 (what the documents and the external mails do not say), AC-35 (what is stored, and the rollback script), and
/// the narrow relationship read (F-1, XMC-001).</summary>
[Collection("pricing-mongo")]
public sealed class PreOrderFu02PriceSourceMongoTests : PreOrderTestBase
{
    private static readonly string[] PriceFieldsOfBefore = ["Kind", "Name", "PriceListId", "PriceListVersion", "Tier", "ValidFrom"];

    private static readonly PreOrderMailTests.DedupingPlatform Platform = new();
    private readonly PricingMongo _mongo;
    private int _code;

    public PreOrderFu02PriceSourceMongoTests(PricingMongo mongo) : base(services =>
    {
        PreOrderMailTests.Wire(Platform, new PreOrderMailTests.FakeDocuments())(services);
        services.AddSingleton<IAccountRepository>(new AccountRepository(mongo.Db));
        services.AddSingleton<IAccountRelationshipRepository>(new AccountRelationshipRepository(mongo.Db));
        services.AddSingleton<IPriceListRepository>(new PriceListRepository(mongo.Db));
        services.AddSingleton<IPriceListItemRepository>(new PriceListItemRepository(mongo.Db));
        services.AddSingleton<IPreOrderRepository>(new PreOrderRepository(mongo.Db));
        services.AddSingleton<IPreOrderSettingsRepository>(new PreOrderSettingsRepository(mongo.Db));
        services.AddSingleton<IPreOrderPriceSourceSettings>(new OpenGate());
    })
    {
        _mongo = mongo;
        Platform.Reset();
        mongo.Clear();
        Orders.DeleteMany(new BsonDocument());
        Settings.DeleteMany(new BsonDocument());
        W.Accounts.Items.ForEach(a => a.AccountCode = $"PSW-{++_code:D3}");                    // unique in the store
        mongo.Db.GetCollection<AccountRow>("accounts").InsertMany(W.Accounts.Items);
        mongo.Db.GetCollection<PriceList>(PriceListRepository.CollectionName).InsertMany(W.PriceLists.Store);
        mongo.Db.GetCollection<PriceListItem>(PriceListItemRepository.CollectionName).InsertMany(W.PriceItems.Store);
        mongo.Db.GetCollection<PreOrderSettings>(PreOrderSettingsRepository.CollectionName).InsertMany(W.Settings.Store);
    }

    private sealed class OpenGate : IPreOrderPriceSourceSettings
    {
        public bool SellerListSelectionEnabled => true;
    }

    private IMongoCollection<BsonDocument> Orders => _mongo.Raw(PreOrderRepository.CollectionName);
    private IMongoCollection<BsonDocument> Settings => _mongo.Raw(PreOrderSettingsRepository.CollectionName);

    private async Task<Guid> Account(string name, Guid? parent = null, string? country = "TR")
    {
        var account = new AccountRow
        {
            TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = $"PSM-{++_code:D3}", AccountType = "distributor", ParentAccountId = parent,
            CountryRef = country, ResponsiblePersonEmail = "depo@fu02.test", Status = "active"
        };
        await _mongo.Db.GetCollection<AccountRow>("accounts").InsertOneAsync(account);
        return account.Id;
    }

    private Task Link(Guid source, Guid target, string type = SellerResolver.SubDistributorRelationship, Guid? tenant = null, bool deleted = false)
        => _mongo.Db.GetCollection<AccountRelationship>("account_relationships").InsertOneAsync(new AccountRelationship
        {
            TenantId = tenant ?? PreOrderWorld.Tenant, SourceAccountId = source, TargetAccountId = target, RelationshipType = type, Status = "active", IsDeleted = deleted
        });

    private async Task<PriceList> List(Guid owner, Guid distributor, string ownerName, DateOnly? to = null, decimal price = 70m, int startedDaysAgo = 10)
    {
        var list = new PriceList
        {
            TenantId = PreOrderWorld.Tenant, Name = "Deneme Listesi " + ++_code, LegalEntityId = PreOrderWorld.LeTr, CountryCode = "TR", Currency = "TRY", Kind = PriceListKinds.Company,
            ValidFrom = W.Today.AddDays(-startedDaysAgo), ValidTo = to, Status = PriceListStatuses.Published, SellerAccountId = owner, SellerAccountName = ownerName,
            DistributorAccountId = distributor, ItemCount = 1, ListVersion = 3
        };
        list.FamilyId = list.Id;
        await new PriceListRepository(_mongo.Db).InsertAsync(list, default);
        await new PriceListItemRepository(_mongo.Db).InsertAsync(new PriceListItem
        {
            TenantId = PreOrderWorld.Tenant, PriceListId = list.Id, SkuId = PricingWorld.Sku("TUT"), SkuCode = "LS-TUT", PharmacistPurchasePrice = price, VatRate = 10m
        }, default);
        return list;
    }

    private async Task Choose(string source) => Assert.Equal(source,
        Ok(await W.Send(new UpdatePreOrderSettingsCommand(new PreOrderSettingsInput(null, null, null, null, null, null, source)), PreOrderWorld.Ops)).PriceSource);

    private Task<BsonDocument> Document(Guid id) => Orders.Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();

    private async Task<PreOrder> Stored(Guid id) => (await new PreOrderRepository(_mongo.Db).GetByIdAsync(PreOrderWorld.Tenant, id, default))!;

    // ── AC-21 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC21_an_order_goes_with_an_ended_list_and_keeps_which_list_it_was_whose_and_when_it_ended()
    {
        await Choose("seller-list");
        var distributor = await Account("Distribütör");
        var depot = await Account("Depo", distributor);
        var list = await List(distributor, distributor, "Distribütör", W.Today.AddDays(-1));

        Assert.Equal("expired", Ok(await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep)).PriceState);
        Assert.Equal("expired", Ok(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(null, [Line("TUT")], depot)))).PriceState);
        var sent = await Pending(input: Input(depot));

        var price = (await Document(sent.Id))["Price"].AsBsonDocument;
        Assert.Equal((BsonType.String, distributor.ToString("D")), (price["SellerAccountId"].BsonType, price["SellerAccountId"].AsString));
        Assert.Equal((BsonType.String, "2026-10-20", true), (price["ValidTo"].BsonType, price["ValidTo"].AsString, price["Expired"].AsBoolean));
        Assert.Equal((list.Id.ToString("D"), 3, "Distribütör"), (price["PriceListId"].AsString, price["PriceListVersion"].AsInt32, price["SellerAccountName"].AsString));
        Assert.Equal("seller-list", (await Document(sent.Id))["PriceSource"].AsString);
        Assert.Equal([.. PriceFieldsOfBefore, "Expired", "SellerAccountId", "SellerAccountName", "ValidTo"], price.Names.OrderBy(n => PriceFieldsOfBefore.Contains(n) ? 0 : 1)
            .ThenBy(n => n, StringComparer.Ordinal));                                   // the two flags that do not hold are not written

        // it never changes afterwards: a new list, another owner name
        var stored = JsonSerializer.Serialize((await Stored(sent.Id)).Price);
        await List(distributor, distributor, "Yeni Unvan", price: 99m, startedDaysAgo: 1);
        Ok(await Decide(sent.Id, PreOrderDecisions.Approve));
        var read = Ok(await W.Send(new GetPreOrderByIdQuery(sent.Id), PreOrderWorld.Rep));
        Assert.Equal(stored, JsonSerializer.Serialize((await Stored(sent.Id)).Price));
        Assert.Equal((70m, (DateOnly?)W.Today.AddDays(-1), true, "Distribütör"), (read.Lines[0].UnitPrice, read.Price!.ValidTo, read.Price.Expired, read.Price.SellerAccountName));
    }

    // ── AC-23 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC23_neither_copy_nor_an_external_mail_says_that_the_list_ended_or_whose_it_was()
    {
        await Choose("seller-list");
        var main = await Account("Ana Firma", country: "AZ");
        var sub = await Account("Alt Distribütör", main);
        await Link(sub, main);
        var depot = await Account("Depo", sub);
        var list = await List(main, main, "Ana Firma");

        async Task<(PreOrder Order, List<string> Said)> Send()
        {
            Platform.Reset();
            var pending = await Pending(input: Input(depot));
            Assert.Equal(PreOrderStatuses.Transmitted, Ok(await Decide(pending.Id, PreOrderDecisions.Approve)).Status);
            var order = await Stored(pending.Id);
            var said = PreOrderDocumentCopies.All.SelectMany(copy => PreOrderDocumentRules.Languages.SelectMany(language =>
                new PreOrderDocumentRenderer().Render(PreOrderDocumentRules.Build(order, copy, language, null)).Text)).ToList();
            said.AddRange(PreOrderDocumentCopies.All.Select(copy => JsonSerializer.Serialize(PreOrderDocumentRules.Build(order, copy, "tr", null))));
            var mails = Platform.Requests.Where(r => r.To.Any(t => t.Email is not null)).ToList();
            Assert.Equal(2, mails.Count);
            said.AddRange(mails.SelectMany(m => m.Variables.OrderBy(v => v.Key, StringComparer.Ordinal).Select(v => m.EventCode + "." + v.Key + "=" + v.Value)));
            return (order, said.Select(s => s.Replace(order.Code, "KOD").Replace(order.Id.ToString("D"), "ID")).ToList());
        }

        var current = await Send();
        await _mongo.Raw(PriceListRepository.CollectionName).UpdateOneAsync(new BsonDocument("_id", list.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("ValidTo", "2026-10-20")));
        var ended = await Send();

        Assert.Equal((false, true), (current.Order.Price!.Expired, ended.Order.Price!.Expired));
        Assert.Equal(current.Said, ended.Said);                                        // word for word the same
        foreach (var secret in new[] { "Ana Firma", main.ToString("D"), list.Name, list.Id.ToString("D"), "2026-10-20", "20.10.2026", "20/10/2026", "2026/10/20", "seller-list" })
        {
            Assert.DoesNotContain(ended.Said, s => s.Contains(secret, StringComparison.OrdinalIgnoreCase));
        }

        Assert.Contains(ended.Said, s => s.Contains("Alt Distribütör", StringComparison.Ordinal));       // who sells is there
        Assert.Contains(ended.Said, s => s.Contains("70,00", StringComparison.Ordinal));                 // and so is the price
    }

    // ── AC-35 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_the_default_source_and_an_empty_field_are_not_written()
    {
        await Choose("own-list");
        Assert.False((await Settings.Find(new BsonDocument()).SingleAsync()).Contains("PriceSource"));
        await List(PreOrderWorld.Depot, PreOrderWorld.Depot, "Selçuk Ecza Deposu", W.Today.AddDays(30));

        var draft = await Draft();
        Assert.False((await Document(draft.Id)).Contains("PriceSource"));
        var own = await Document((await Pending()).Id);
        Assert.False(own.Contains("PriceSource"));
        Assert.Equal(PriceFieldsOfBefore, own["Price"].AsBsonDocument.Names.OrderBy(n => n, StringComparer.Ordinal));

        await Choose("seller-list");
        Assert.Equal("seller-list", (await Settings.Find(new BsonDocument()).SingleAsync())["PriceSource"].AsString);
        await Choose("own-list");
        Assert.False((await Settings.Find(new BsonDocument()).SingleAsync()).Contains("PriceSource"));
    }

    [Fact]
    public async Task AC35_every_new_field_is_written_and_read_back_as_it_was()
    {
        await Choose("seller-list");
        var main = await Account("Ana Firma", country: "AZ");
        var sub = await Account("Alt Distribütör", main);
        await Link(sub, main, " Sub-Distributor-Of ");                                 // as an import may have written it
        await List(main, main, "Ana Firma", W.Today);                                  // its last day is today: not ended

        var sent = await Pending(input: Input(await Account("Depo", sub)));

        var price = (await Document(sent.Id))["Price"].AsBsonDocument;
        Assert.Equal((main.ToString("D"), "Ana Firma", "2026-10-21", false, true, true), (price["SellerAccountId"].AsString, price["SellerAccountName"].AsString,
            price["ValidTo"].AsString, price["Expired"].AsBoolean, price["MainDistributorList"].AsBoolean, price["SellerHidden"].AsBoolean));
        var back = (await Stored(sent.Id)).Price!;
        Assert.Equal((main, "Ana Firma", W.Today, false, true, true), (back.SellerAccountId!.Value, back.SellerAccountName!, back.ValidTo!.Value, back.Expired!.Value,
            back.MainDistributorList!.Value, back.SellerHidden!.Value));
        var read = Ok(await W.Send(new GetPreOrderByIdQuery(sent.Id), PreOrderWorld.Rep)).Price!;
        Assert.Equal((null, null, true), (read.SellerAccountId, read.SellerAccountName, read.MainDistributorList));
    }

    private string Rollback(bool apply)
    {
        var (exit, output, error) = MongoScript.Run(_mongo.Db, "mod0168-fu02-rollback.js", ("FU02_APPLY", apply ? "YES" : ""));
        Assert.True(exit == 0, output + error);
        return output;
    }

    [Fact]
    public async Task AC35_the_rollback_script_removes_the_new_fields_from_the_orders_and_the_settings_of_every_tenant_and_nothing_else()
    {
        await Choose("seller-list");
        var main = await Account("Ana Firma", country: "AZ");
        var sub = await Account("Alt Distribütör", main);
        await Link(sub, main);
        await List(main, main, "Ana Firma", W.Today.AddDays(-1));
        var full = await Pending(input: Input(await Account("Depo", sub)));
        await Draft(input: Input(lines: Line("TUT")));                                  // no list for that depot: quantities only
        await Settings.InsertOneAsync(new PreOrderSettings { TenantId = PreOrderWorld.OtherTenant, PriceSource = "seller-list", Version = 1 }.ToBsonDocument());

        async Task<List<BsonDocument>> All() => [.. await Orders.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync(), .. await Settings.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync()];
        var before = await All();
        Assert.Equal(3, before.Count(d => d.Contains("PriceSource")));
        Assert.Contains("commercial_pre_order_settings = 2", Rollback(apply: false));
        Assert.Equal(before, await All());

        Assert.Contains("kalan yeni alan: 0", Rollback(apply: true));

        foreach (var document in before)
        {
            document.Remove("Distributor");
            document.Remove("PriceSource");
            foreach (var (part, names) in new[] { ("Pharmacy", new[] { "CountryCode" }), ("Depot", ["CountryCode"]),
                         ("Price", ["SellerAccountId", "SellerAccountName", "ValidTo", "Expired", "MainDistributorList", "SellerHidden"]) })
            {
                if (document.TryGetValue(part, out var value) && value.IsBsonDocument)
                {
                    foreach (var name in names)
                    {
                        value.AsBsonDocument.Remove(name);
                    }
                }
            }
        }

        var after = await All();
        Assert.Equal(before, after);
        Assert.Equal(PriceFieldsOfBefore, after.Single(d => d["_id"] == full.Id.ToString("D"))["Price"].AsBsonDocument.Names.OrderBy(n => n, StringComparer.Ordinal));

        // this version still reads them: our own list again
        var read = Ok(await W.Send(new GetPreOrderByIdQuery(full.Id), PreOrderWorld.Rep));
        Assert.Equal((70m, null, null), (read.Lines[0].UnitPrice, read.Price!.ValidTo, read.Price.Expired));
        Assert.Equal("own-list", Ok(await W.Send(new GetPreOrderSettingsQuery(), PreOrderWorld.Ops)).PriceSource);
    }

    // ── F-1: the narrow relationship read ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_the_read_returns_the_links_of_one_type_that_start_at_the_asked_accounts_the_same_in_every_round()
    {
        var relationships = new AccountRelationshipRepository(_mongo.Db);
        var asked = Enumerable.Range(0, 3).Select(_ => Guid.NewGuid()).ToArray();
        var other = Guid.NewGuid();
        await Link(asked[0], other);
        await Link(asked[1], other, " SUB-Distributor-of ");
        await Link(asked[1], other, "served-by");
        await Link(asked[1], other, "sub-distributor-of-old");
        await Link(asked[1], other, "not-sub-distributor-of");
        await Link(other, asked[0]);                                                   // ends at an asked account
        await Link(asked[0], other, tenant: PreOrderWorld.OtherTenant);
        await Link(asked[2], other, deleted: true);

        for (var round = 0; round < 16; round++)
        {
            // another shape and other ids each time: a cached plan must not carry the ids of the round before
            var ids = round % 4 == 3 ? asked : [asked[round % 4 % 3]];
            var expected = ids.Where(id => id != asked[2]).OrderBy(id => id).ToList();
            var links = await relationships.ListBySourceAccountIdsAsync(PreOrderWorld.Tenant, ids, SellerResolver.SubDistributorRelationship, default);
            Assert.True(expected.SequenceEqual(links.Select(l => l.SourceAccountId).OrderBy(id => id)), $"round {round}: {links.Count} links");
            Assert.All(links, l => Assert.Equal((PreOrderWorld.Tenant, false), (l.TenantId, l.IsDeleted)));
        }

        Assert.Empty(await relationships.ListBySourceAccountIdsAsync(PreOrderWorld.Tenant, [], SellerResolver.SubDistributorRelationship, default));
        Assert.Single(await relationships.ListBySourceAccountIdsAsync(PreOrderWorld.OtherTenant, asked, SellerResolver.SubDistributorRelationship, default));

        // the default of the interface (every other implementation) gives the same answer
        IAccountRelationshipRepository fallback = new PickerRelationships();
        ((PickerRelationships)fallback).Items.AddRange(await _mongo.Db.GetCollection<AccountRelationship>("account_relationships").Find(_ => true).ToListAsync());
        Assert.Equal((await relationships.ListBySourceAccountIdsAsync(PreOrderWorld.Tenant, asked, SellerResolver.SubDistributorRelationship, default)).Select(l => l.Id).OrderBy(id => id),
            (await fallback.ListBySourceAccountIdsAsync(PreOrderWorld.Tenant, asked, SellerResolver.SubDistributorRelationship, default)).Select(l => l.Id).OrderBy(id => id));
    }

    [Fact]
    public async Task F1_pricing_an_order_reads_the_seller_s_own_links_only_however_many_depots_and_pharmacies_are_linked_to_it()
    {
        _mongo.RestoreIndexes();
        var distributor = await Account("Distribütör");
        var depot = await Account("Depo", distributor);
        for (var i = 0; i < 60; i++)
        {
            await Link(Guid.NewGuid(), distributor, "served-by");
            await Link(Guid.NewGuid(), distributor);
        }

        await List(depot, distributor, "Depo");
        await Choose("seller-list");
        await _mongo.Db.RunCommandAsync<BsonDocument>(new BsonDocument("profile", 2));
        try
        {
            Assert.Equal("in-force", Ok(await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep)).PriceState);
        }
        finally
        {
            await _mongo.Db.RunCommandAsync<BsonDocument>(new BsonDocument("profile", 0));
        }

        var reads = await _mongo.Raw("system.profile").Find(new BsonDocument("command.find", "account_relationships")).ToListAsync();
        await _mongo.Db.DropCollectionAsync("system.profile");
        Assert.NotEmpty(reads);
        Assert.All(reads, r =>
        {
            Assert.Contains("SourceAccountId: 1, IsDeleted: 1", r["planSummary"].AsString);
            Assert.Equal((0, 0), (r["docsExamined"].ToInt32(), r["nreturned"].ToInt32()));
        });
    }
}
