using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-1 with the production account, relationship and order stores on the test's own mongod: AC-4 (an order
/// from before the change), AC-16 (another tenant's depot), AC-35 (what is stored, and the rollback script).</summary>
[Collection("pricing-mongo")]
public sealed class PreOrderFu02DistributorMongoTests : PreOrderTestBase
{
    private static readonly PreOrderMailTests.DedupingPlatform Platform = new();
    private readonly PricingMongo _mongo;
    private int _code;

    public PreOrderFu02DistributorMongoTests(PricingMongo mongo) : base(services =>
    {
        PreOrderMailTests.Wire(Platform, new PreOrderMailTests.FakeDocuments())(services);
        services.AddSingleton<IAccountRepository>(new AccountRepository(mongo.Db));
        services.AddSingleton<IAccountRelationshipRepository>(new AccountRelationshipRepository(mongo.Db));
        services.AddSingleton<IPreOrderRepository>(new PreOrderRepository(mongo.Db));
    })
    {
        _mongo = mongo;
        Platform.Reset();
        mongo.Clear();
        Raw.DeleteMany(new BsonDocument());
        foreach (var account in W.Accounts.Items)
        {
            account.AccountCode = Code();
            mongo.Db.GetCollection<AccountRow>("accounts").InsertOne(account);
        }
    }

    private IMongoCollection<BsonDocument> Raw => _mongo.Raw(PreOrderRepository.CollectionName);

    private string Code() => $"FU02-{++_code:D3}";

    private async Task<Guid> Account(string name, Guid? parent = null, Guid? tenant = null, string? country = "TR")
    {
        var account = new AccountRow
        {
            TenantId = tenant ?? PreOrderWorld.Tenant, AccountName = name, AccountCode = Code(), AccountType = "distributor", ParentAccountId = parent,
            CountryRef = country, ResponsiblePersonEmail = "depo@fu02.test", Status = "active"
        };
        await _mongo.Db.GetCollection<AccountRow>("accounts").InsertOneAsync(account);
        return account.Id;
    }

    private Task<BsonDocument> Document(Guid id) => Raw.Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();

    private async Task<PreOrder> Stored(Guid id) => (await new PreOrderRepository(_mongo.Db).GetByIdAsync(PreOrderWorld.Tenant, id, default))!;

    // ── AC-16 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC16_another_tenant_s_depot_gets_the_answer_of_a_missing_one_in_context_preview_and_order()
    {
        var foreign = await Account("Yabancı Depo", tenant: PreOrderWorld.OtherTenant);
        var draft = await Draft();
        var asked = new Func<Guid, Task<object>>[]
        {
            async depot => await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep),
            async depot => await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(PreOrderWorld.Pharmacy, [Line("TUT")], depot))),
            async depot => await W.Send(new CreatePreOrderCommand(Input(depot))),
            async depot => await W.Send(new UpdatePreOrderCommand(draft.Id, Input(depot)))
        };
        foreach (var ask in asked)
        {
            var (theirs, missing) = (JsonSerializer.Serialize(await ask(foreign)), JsonSerializer.Serialize(await ask(Guid.NewGuid())));
            Assert.Contains(PreOrderErrors.DepotInvalid, theirs);
            Assert.Contains("\"StatusCode\":400", theirs);
            Assert.Equal(missing, theirs);
        }

        Assert.Equal(1, await Raw.CountDocumentsAsync(new BsonDocument()));

        // a parent in another tenant is no parent
        var own = await Account("Depo", foreign);
        Assert.Equal(own, (await Draft(input: Input(own))).Distributor!.AccountId);
    }

    // ── AC-4 ─────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC4_an_order_from_before_the_change_is_read_decided_printed_and_mailed_as_today()
    {
        var pending = await Pending(input: Input(await Account("Kadıköy Depo", await Account("Ana Distribütör", country: "AZ"))));
        await Raw.UpdateOneAsync(new BsonDocument("_id", pending.Id.ToString("D")),
            new BsonDocument("$unset", new BsonDocument { ["Distributor"] = "", ["Pharmacy.CountryCode"] = "", ["Depot.CountryCode"] = "" }));
        Platform.Reset();

        var read = Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep));
        Assert.Equal((null, "Kadıköy Depo", null), (read.Distributor, read.Depot!.Name, read.Depot.CountryCode));
        Assert.Equal(PreOrderStatuses.Transmitted, Ok(await Decide(pending.Id, PreOrderDecisions.Approve)).Status);

        var order = await Stored(pending.Id);
        Assert.False((await Document(pending.Id)).Contains("Distributor"));           // a decision does not fill it in later
        foreach (var copy in PreOrderDocumentCopies.All)
        {
            Assert.Equal("tr", PreOrderDocumentRules.LanguageOf(order, copy, "en"));
            var model = PreOrderDocumentRules.Build(order, copy, "tr", null);
            Assert.Equal(("Grand Medical TR", "Kadıköy Depo", "depo@fu02.test", copy == PreOrderDocumentCopies.Depot ? "Ayşe Temsilci" : null, "Eczane Şifa"), // AC-14: the one difference
                (model.SellerName, model.DepotName, model.DepotEmail, model.RepName, model.PharmacyName));
            Assert.Equal(pending.Code + "-" + copy + ".pdf", PreOrderDocumentRules.FileName(order, copy));
        }

        foreach (var (mailed, to) in new[] { (PreOrderNotificationEvents.TransmittedDepot, "depo@fu02.test"), (PreOrderNotificationEvents.PharmacyCopy, "info@sifa.test") })
        {
            var mail = Platform.Requests.Single(r => r.EventCode == mailed);
            Assert.Equal((to, "tr"), (mail.To.Single().Email, mail.To.Single().Locale));
            Assert.Equal((pending.Code, "Eczane Şifa", "Kadıköy Depo"), (mail.Variables["orderCode"], mail.Variables["pharmacyName"], mail.Variables["depotName"]));
            Assert.DoesNotContain(mail.Variables.Values, v => v.Contains("Ana Distribütör", StringComparison.Ordinal));
        }
    }

    // ── AC-35 ────────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_an_empty_new_field_is_not_written_and_a_full_one_is_read_back_as_it_was()
    {
        var bare = await Document((await Draft(input: Input() with { DepotAccountId = null })).Id);
        Assert.False(bare.Contains("Distributor"));

        var saved = await Stored((await Draft(input: Input(await Account("Depo", await Account("Ülkesiz Distribütör", country: null))))).Id);
        saved.Pharmacy.CountryCode = null;                                              // a party without a country, as the store writes it
        saved.Depot!.CountryCode = null;
        Assert.True(await new PreOrderRepository(_mongo.Db).ReplaceAsync(saved, saved.Version, default));
        var noCountry = await Document(saved.Id);
        Assert.False(noCountry["Pharmacy"].AsBsonDocument.Contains("CountryCode"));
        Assert.False(noCountry["Depot"].AsBsonDocument.Contains("CountryCode"));
        Assert.False(noCountry["Distributor"].AsBsonDocument.Contains("CountryCode"));

        var distributor = await Account("Ana Distribütör", country: "AZ");
        var order = await Draft(input: Input(await Account("Depo", distributor)));
        var raw = await Document(order.Id);
        Assert.Equal((BsonType.String, distributor.ToString("D")), (raw["Distributor"]["AccountId"].BsonType, raw["Distributor"]["AccountId"].AsString));
        Assert.Equal(("Ana Distribütör", "AZ", "TR"), (raw["Distributor"]["Name"].AsString, raw["Distributor"]["CountryCode"].AsString, raw["Depot"]["CountryCode"].AsString));
        Assert.False(raw["Distributor"].AsBsonDocument.Contains("Address"));           // the account has none
        var back = await Stored(order.Id);
        Assert.Equal(JsonSerializer.Serialize(order.Distributor), JsonSerializer.Serialize(back.Distributor));
        Assert.Equal(JsonSerializer.Serialize(order.Depot), JsonSerializer.Serialize(back.Depot));
    }

    [Fact]
    public async Task AC35_the_pharmacy_copy_s_format_is_written_with_the_copy_only_and_read_back()
    {
        var sent = await Approved();
        Assert.Equal(PreOrderPharmacyCopyFormats.WithoutRepName, (await Document(sent.Id))["Transmission"]["PharmacyCopyFormat"].AsString);
        Assert.Equal(PreOrderPharmacyCopyFormats.WithoutRepName, (await Stored(sent.Id)).Transmission!.PharmacyCopyFormat);

        var failed = await Stored((await Draft()).Id);                                  // an attempt that wrote no document
        failed.Transmission = new PreOrderTransmission { LastStatus = PreOrderTransmissionStatuses.Failed };
        Assert.True(await new PreOrderRepository(_mongo.Db).ReplaceAsync(failed, failed.Version, default));
        Assert.False((await Document(failed.Id))["Transmission"].AsBsonDocument.Contains("PharmacyCopyFormat"));
    }

    private string Rollback(bool apply)
    {
        var (exit, output, error) = MongoScript.Run(_mongo.Db, "mod0168-fu02-rollback.js", ("FU02_APPLY", apply ? "YES" : ""));
        Assert.True(exit == 0, output + error);
        return output;
    }

    [Fact]
    public async Task AC35_after_the_rollback_script_no_order_of_any_tenant_has_a_new_field_and_the_rest_is_untouched()
    {
        await _mongo.Raw("accounts").UpdateOneAsync(new BsonDocument("_id", PreOrderWorld.Pharmacy.ToString("D")), new BsonDocument("$set", new BsonDocument("CountryRef", "TR")));
        var depot = await Account("Depo", await Account("Ana Distribütör"));
        var pending = await Pending(input: Input(depot));
        var sent = await Approved();                                                   // DL-4: its pharmacy copy has a format
        var foreign = await Draft(input: Input(depot));
        var deleted = await Draft(input: Input() with { DepotAccountId = null });      // only its pharmacy has a country
        await Raw.UpdateOneAsync(new BsonDocument("_id", foreign.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("TenantId", PreOrderWorld.OtherTenant.ToString("D"))));
        await Raw.UpdateOneAsync(new BsonDocument("_id", deleted.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("IsDeleted", true)));
        var before = await Raw.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync();
        Assert.True(before.Single(d => d["_id"] == pending.Id.ToString("D")).Contains("Distributor"));
        Assert.True(before.Single(d => d["_id"] == sent.Id.ToString("D"))["Transmission"].AsBsonDocument.Contains("PharmacyCopyFormat"));

        var dry = Rollback(apply: false);
        Assert.Contains("KURU", dry);
        Assert.Contains($"veritabanı: {_mongo.Db.DatabaseNamespace.DatabaseName} · toplam ön sipariş: 4", dry);
        foreach (var wrong in new[] { "yes", "1", "YES " })
        {
            var (exit, _, error) = MongoScript.Run(_mongo.Db, "mod0168-fu02-rollback.js", ("FU02_APPLY", wrong));
            Assert.True(exit != 0, wrong);
            Assert.Contains("FU02_APPLY", error);
        }

        Assert.Equal(before, await Raw.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync());

        var output = Rollback(apply: true);

        Assert.Contains("kalan yeni alan: 0", output);
        foreach (var document in before)
        {
            document.Remove("Distributor");
            document["Pharmacy"].AsBsonDocument.Remove("CountryCode");
            if (document["Depot"].IsBsonDocument)
            {
                document["Depot"].AsBsonDocument.Remove("CountryCode");
            }

            if (document["Transmission"].IsBsonDocument)
            {
                document["Transmission"].AsBsonDocument.Remove("PharmacyCopyFormat");
            }
        }

        var after = await Raw.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync();
        Assert.Equal(before, after);
        Assert.Contains("kalan yeni alan: 0", Rollback(apply: true));                 // a second run changes nothing
        Assert.Equal(PreOrderStatuses.PendingApproval, (await Stored(pending.Id)).Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("YES")]
    public void AC35_the_rollback_script_stops_in_a_database_without_orders_and_names_it(string apply)
    {
        var (exit, output, error) = MongoScript.Run(_mongo.Db, "mod0168-fu02-rollback.js", ("FU02_APPLY", apply));

        Assert.True(exit != 0, output);
        Assert.Contains($"veritabanı: {_mongo.Db.DatabaseNamespace.DatabaseName} · toplam ön sipariş: 0", output);
        Assert.Contains("DUR", error);
        Assert.DoesNotContain("kalan yeni alan", output);
    }
}
