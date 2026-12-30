using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0156-FU03 DL-2 with the production order store on the test's own mongod: AC-12 (what is stored) and AC-34 (an order
/// without a known destination is stored as before, an order from before the change is read, the rollback script).</summary>
[Collection("pricing-mongo")]
public sealed class PreOrderFu03DestinationMongoTests : PreOrderTestBase
{
    private const string Field = "DestinationCountryCode";
    private readonly PricingMongo _mongo;

    public PreOrderFu03DestinationMongoTests(PricingMongo mongo)
        : base(services => services.AddSingleton<IPreOrderRepository>(new PreOrderRepository(mongo.Db)))
    {
        _mongo = mongo;
        Orders.DeleteMany(new BsonDocument());
        Rules.DeleteMany(new BsonDocument());
    }

    private IMongoCollection<BsonDocument> Orders => _mongo.Raw(PreOrderRepository.CollectionName);

    private IMongoCollection<BsonDocument> Rules => _mongo.Raw("commercial_pricing_rules");

    private Task<BsonDocument> Document(Guid id) => Orders.Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();

    private Task<List<BsonDocument>> All(IMongoCollection<BsonDocument> collection) => collection.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync();

    private (int Exit, string Output, string Error) Rollback(bool apply) => MongoScript.Run(_mongo.Db, "mod0156-fu03-rollback.js", ("FU03_APPLY", apply ? "YES" : ""));

    [Fact]
    public async Task AC12_AC34_the_destination_is_written_with_the_submission_only_and_an_unknown_one_is_not_written()
    {
        var draft = await Draft();
        Assert.False((await Document(draft.Id)).Contains(Field));
        await Sign(draft.Id);
        Ok(await Submit(draft.Id));
        Assert.Equal(("TR", "TR"), ((await Document(draft.Id))[Field].AsString, (await Document(draft.Id))["CountryCode"].AsString));

        var order = (await new PreOrderRepository(_mongo.Db).GetByIdAsync(PreOrderWorld.Tenant, draft.Id, default))!;
        order.DestinationCountryCode = null;                                          // the pharmacy's country is not known, as the store writes it
        Assert.True(await new PreOrderRepository(_mongo.Db).ReplaceAsync(order, order.Version, default));
        Assert.False((await Document(draft.Id)).Contains(Field));
    }

    [Fact]
    public async Task AC34_an_order_from_before_the_change_is_read_and_decided_and_gets_no_destination_later()
    {
        var pending = await Pending();
        await Orders.UpdateOneAsync(new BsonDocument("_id", pending.Id.ToString("D")), new BsonDocument("$unset", new BsonDocument(Field, "")));

        Assert.Null(Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep)).DestinationCountryCode);
        Assert.Equal(PreOrderStatuses.Transmitted, Ok(await Decide(pending.Id, PreOrderDecisions.Approve)).Status);
        Assert.False((await Document(pending.Id)).Contains(Field));
    }

    [Fact]
    public async Task AC34_after_the_rollback_no_order_of_any_tenant_has_the_field_and_the_rest_is_untouched()
    {
        var (ours, foreign, deleted) = (await Pending(), await Pending(), await Pending());
        await Orders.UpdateOneAsync(new BsonDocument("_id", foreign.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("TenantId", PreOrderWorld.OtherTenant.ToString("D"))));
        await Orders.UpdateOneAsync(new BsonDocument("_id", deleted.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("IsDeleted", true)));
        var before = await All(Orders);
        Assert.All(before, d => Assert.True(d.Contains(Field)));

        var dry = Rollback(apply: false);
        Assert.True(dry.Exit == 0, dry.Output + dry.Error);
        Assert.Contains("commercial_pre_orders = 3", dry.Output);
        Assert.Equal(before, await All(Orders));

        for (var run = 0; run < 2; run++)                                             // a second run changes nothing
        {
            var (exit, output, error) = Rollback(apply: true);
            Assert.True(exit == 0, output + error);
            Assert.Contains("kalan yeni alan: 0", output);
            before.ForEach(d => d.Remove(Field));
            Assert.Equal(before, await All(Orders));
        }

        Assert.Equal(PreOrderStatuses.PendingApproval, Ok(await W.Send(new GetPreOrderByIdQuery(ours.Id), PreOrderWorld.Rep)).Status);
    }

    [Theory]
    [InlineData(PricingRuleStatuses.Draft)]
    [InlineData(PricingRuleStatuses.InReview)]
    [InlineData(PricingRuleStatuses.Active)]
    public async Task AC34_an_open_country_rule_stops_the_rollback_before_any_order_is_written(string status)
    {
        await Pending();
        await new PricingRuleRepository(_mongo.Db).InsertAsync(RuleScopeWorld.Entity(1, 10, "AZ", status: status), default);
        var before = (await All(Orders), await All(Rules));

        var (exit, _, error) = Rollback(apply: true);

        Assert.NotEqual(0, exit);
        Assert.Contains("DUR", error);
        Assert.Equal(before.Item1, await All(Orders));
        Assert.Equal(before.Item2, await All(Rules));
        Rules.DeleteMany(new BsonDocument());
    }
}
