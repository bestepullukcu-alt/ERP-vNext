using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Features.Commercial.Pricing.PricingRules.Queries;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using Diten.CrmService.Persistence.Repositories.Commercial;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.CrmService.Application.Tests.Commercial.Pricing.RuleScopeWorld;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 DL-1 — the rules on a real, test-owned mongod: the tenant filter of the active read and of the evaluator (AC-14), the
/// list filters, the stored shape an older service can still read, and the rollback script run as it is (AC-34, §4.4).
/// </summary>
[Collection("pricing-mongo")]
public sealed class PricingRuleScopeMongoTests : IDisposable
{
    private const string Rules = "commercial_pricing_rules";
    private static readonly string[] NewFields = ["DestinationCountryCode", "DistributorAccountId", "DistributorName", "DistributorCode", "CostBearer"];

    /// <summary>The members of a rule document before FU03 — all an older service version can read (the class maps are strict).</summary>
    private static readonly string[] OldFields =
    [
        "_id", "ActivatedAt", "ActivatedBy", "ChangeKind", "CreatedAt", "CreatedBy", "Decisions", "DeletedAt", "IsDeleted", "LegalEntityId", "LegalEntityName", "MaxCombinedPct",
        "MaxDiscountPct", "MaxMf", "Quantity", "ReviewRounds", "RuleKey", "RuleVersion", "SegmentCode", "SkuCode", "SkuId", "SkuLevel", "SkuName", "Status", "TenantId",
        "UpdatedAt", "UpdatedBy", "ValidFrom", "ValidTo", "Version"
    ];

    private readonly PricingMongo _mongo;
    private readonly PricingRuleRepository _rules;
    private readonly RuleScopeWorld _w;

    public PricingRuleScopeMongoTests(PricingMongo mongo)
    {
        _mongo = mongo;
        Raw.DeleteMany(new BsonDocument());
        _rules = new PricingRuleRepository(mongo.Db);
        _w = new RuleScopeWorld(configure: s => s.AddSingleton<IPricingRuleRepository>(_rules));
        _w.SeedPrices();
    }

    private IMongoCollection<BsonDocument> Raw => _mongo.Raw(Rules);

    public void Dispose()
    {
        Raw.DeleteMany(new BsonDocument());
        _w.Dispose();
    }

    private async Task<PricingRule> Insert(PricingRule rule)
    {
        await _rules.InsertAsync(rule, default);
        return rule;
    }

    private async Task<BsonDocument> Document(Guid id) => await Raw.Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();

    // ── AC-14: another tenant ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC14_the_active_read_returns_no_scoped_rule_of_another_tenant()
    {
        var distributor = _w.Account();
        await Insert(Entity(1, 1, "AZ", distributor, tenant: PricingWorld.OtherTenant));
        var ours = await Insert(Entity(2, 50, "AZ"));

        var read = await _rules.ListActiveAsync(Tenant, PricingWorld.LeTr, [PricingWorld.Sku("TUT")], default);

        Assert.Equal(ours.Id, Assert.Single(read).Id);
    }

    [Fact]
    public async Task AC14_no_scoped_rule_of_another_tenant_reaches_the_evaluation()
    {
        var distributor = _w.Account();
        await Insert(Entity(1, 1, "AZ", distributor, tenant: PricingWorld.OtherTenant));
        Assert.Null((await _w.Evaluate("AZ", distributor)).Rule);

        await Insert(Entity(2, 50, "AZ"));
        Assert.Equal(2, await _w.Applied("AZ", distributor));
    }

    // ── the maps and the list filters ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_scoped_rule_round_trips_with_a_string_id_and_the_list_filters_by_country_and_distributor()
    {
        var (one, two) = (_w.Account(name: "Baku Pharma"), _w.Account());
        var both = await _w.Draft(Rule("AZ", one, PricingCostBearers.Distributor));
        var country = await _w.Draft(Rule("AZ"));
        var distributor = await _w.Draft(Rule(distributor: two));
        var general = await _w.Draft(Rule());
        await Insert(Entity(9, 1, "AZ", one, tenant: PricingWorld.OtherTenant));

        var document = await Document(both.Id);
        Assert.Equal(("AZ", one.ToString("D"), "Baku Pharma", "ACC-0001", "distributor"), (document["DestinationCountryCode"].AsString,
            document["DistributorAccountId"].AsString, document["DistributorName"].AsString, document["DistributorCode"].AsString, document["CostBearer"].AsString));

        async Task<IEnumerable<Guid>> List(string? destination, Guid? account)
            => Ok(await _w.P.Send(new GetPricingRuleListQuery(null, null, null, null, null, null, null, destination, account))).Items.Select(r => r.Id).Order();
        Assert.Equal(new[] { both.Id, country.Id }.Order(), await List("az", null));
        Assert.Equal(new[] { both.Id }, await List(null, one));
        Assert.Equal(new[] { distributor.Id }, await List(null, two));
        Assert.Equal(new[] { both.Id }, await List("AZ", one));
        Assert.Empty(await List("KZ", null));
        Assert.Equal(new[] { both.Id, country.Id, distributor.Id, general.Id }.Order(), await List(null, null));
        Assert.Equal((PricingErrors.Invalid, 400), Answer(await _w.P.Send(new GetPricingRuleListQuery(null, null, null, null, null, null, null, "AZE"))));
    }

    // ── AC-34: the stored shape and the rollback ─────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(null)]
    [InlineData(PricingCostBearers.OwnCompany)]
    public async Task AC34_a_rule_without_the_new_choices_is_stored_as_before_and_an_old_rule_is_read(string? bearer)
    {
        var rule = await _w.Draft(Rule(bearer: bearer));

        var document = await Document(rule.Id);
        Assert.Equal(OldFields.Order(StringComparer.Ordinal), document.Names.Order(StringComparer.Ordinal));      // an old rule = this document
        var read = Ok(await _w.P.Send(new GetPricingRuleByIdQuery(rule.Id))).Rule;
        Assert.Equal((null, null, PricingCostBearers.OwnCompany), (read.DestinationCountryCode, read.DistributorAccountId, read.CostBearer));
        await _w.Approve(rule.Id);
        Assert.Equal((0, PricingCostBearers.OwnCompany), ((await _w.Evaluate("AZ", null)).Rule!.Specificity, (await _w.Evaluate("AZ", null)).Rule!.CostBearer));
    }

    private (int Exit, string Output, string Error) Rollback(bool apply) => MongoScript.Run(_mongo.Db, "mod0156-fu03-rollback.js", ("FU03_APPLY", apply ? "YES" : ""));

    private static PricingRule Full(int key, string status, Guid? tenant = null)
    {
        var rule = Entity(key, 10, "AZ", Guid.NewGuid(), bearer: PricingCostBearers.Distributor, tenant: tenant, status: status);
        (rule.DistributorName, rule.DistributorCode) = ("Baku Pharma", "ACC-0001");
        return rule;
    }

    [Fact]
    public async Task AC34_the_rollback_leaves_no_new_field_and_the_rules_stay_readable()
    {
        await Insert(Full(10, PricingRuleStatuses.Superseded));
        await Insert(Full(11, PricingRuleStatuses.Retired, PricingWorld.OtherTenant));
        await Insert(Full(12, PricingRuleStatuses.Discarded));

        var active = await Insert(Entity(4, 50, bearer: PricingCostBearers.Distributor));             // no criterion: only the cost choice is lost
        var before = await Raw.Find(new BsonDocument()).ToListAsync();

        var dry = Rollback(apply: false);
        Assert.True(dry.Exit == 0, dry.Output + dry.Error);
        Assert.Equal(before, await Raw.Find(new BsonDocument()).ToListAsync());

        for (var run = 0; run < 2; run++)                                                              // a second run changes nothing
        {
            var (exit, output, error) = Rollback(apply: true);
            Assert.True(exit == 0, output + error);
            Assert.Contains("kalan yeni alan: 0", output);
            var documents = await Raw.Find(new BsonDocument()).ToListAsync();
            Assert.Equal(4, documents.Count);
            Assert.All(documents, d => Assert.Equal(OldFields.Order(StringComparer.Ordinal), d.Names.Order(StringComparer.Ordinal)));
        }

        Assert.Equal((PricingRuleStatuses.Active, null), ((await _rules.GetByIdAsync(Tenant, active.Id, default))!.Status, (await _rules.GetByIdAsync(Tenant, active.Id, default))!.CostBearer));
        Assert.Equal(4, await _w.Applied("AZ", null));
    }

    [Fact]
    public async Task AC34_the_dry_run_names_the_active_rules_that_only_lose_their_cost_choice_and_is_not_stopped_by_them()
    {
        var ours = await Insert(Entity(1, 50, bearer: PricingCostBearers.Distributor));
        var theirs = await Insert(Entity(2, 50, bearer: PricingCostBearers.Distributor, tenant: PricingWorld.OtherTenant));
        var others = new[]
        {
            await Insert(Entity(3, 50)), await Insert(Entity(4, 50, bearer: PricingCostBearers.Distributor, status: PricingRuleStatuses.Draft)),
            await Insert(Full(5, PricingRuleStatuses.Retired))
        };
        var before = await Raw.Find(new BsonDocument()).ToListAsync();

        var (exit, output, error) = Rollback(apply: false);

        Assert.True(exit == 0, output + error);
        Assert.Contains("maliyeti distribütörde olan ölçütsüz etkin kural: 2", output);
        Assert.All(new[] { ours, theirs }, r => Assert.Contains("MALİYET BİLGİSİ SİLİNECEK " + r.Id.ToString("D"), output));
        Assert.All(others, r => Assert.DoesNotContain(r.Id.ToString("D"), output));
        Assert.Equal(before, await Raw.Find(new BsonDocument()).ToListAsync());
    }

    [Theory]
    [InlineData(PricingRuleStatuses.Draft, "AZ", false, false)]
    [InlineData(PricingRuleStatuses.InReview, "AZ", false, false)]
    [InlineData(PricingRuleStatuses.Active, "AZ", false, false)]
    [InlineData(PricingRuleStatuses.Draft, null, true, false)]
    [InlineData(PricingRuleStatuses.InReview, null, true, false)]
    [InlineData(PricingRuleStatuses.Active, null, true, true)]
    public async Task AC34_a_scoped_draft_a_waiting_or_an_active_rule_stops_the_rollback_before_any_write(string status, string? country, bool withDistributor, bool foreign)
    {
        await Insert(Full(10, PricingRuleStatuses.Superseded));
        var blocking = await Insert(Entity(11, 10, country, withDistributor ? Guid.NewGuid() : null, status: status, tenant: foreign ? PricingWorld.OtherTenant : null));
        var before = await Raw.Find(new BsonDocument()).ToListAsync();

        var (exit, output, error) = Rollback(apply: true);

        Assert.NotEqual(0, exit);
        Assert.Contains(blocking.Id.ToString("D"), output);
        Assert.Contains("DUR", error);
        Assert.Equal(before, await Raw.Find(new BsonDocument()).ToListAsync());
    }
}
