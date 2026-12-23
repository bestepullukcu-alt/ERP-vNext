using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.AccountLookup;
using Diten.CrmService.Application.Tests.VisitScope;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §4.2 / §4.3 — the row filter IN the Mongo query, measured on a TEST-OWNED mongod
/// (<see cref="AccountLookupMongoFixture"/>: fresh port, temp dbpath; CI: DITEN_TEST_MONGOD) with the real
/// <see cref="AccountRepository"/> / <see cref="ContactRepository"/> (S-1, S-5, S-13, S-16, S-22, S-34, S-35, S-36).
/// Every test isolates itself with a fresh tenant id.
/// </summary>
public sealed class AccountVisibilityRepositoryTests : IClassFixture<AccountLookupMongoFixture>
{
    private readonly AccountLookupMongoFixture _mongo;
    private readonly Guid _tenant = Guid.NewGuid();

    public AccountVisibilityRepositoryTests(AccountLookupMongoFixture mongo) => _mongo = mongo;

    private IMongoCollection<Account> Accounts => _mongo.Database.GetCollection<Account>("accounts");

    private async Task<Account> Insert(string name, string? country = "TR", Guid? tenant = null, bool deleted = false)
    {
        var a = new Account
        {
            Id = Guid.NewGuid(), TenantId = tenant ?? _tenant, AccountName = name,
            AccountCode = "ACC-" + Guid.NewGuid().ToString("N")[..12], AccountType = "clinic", Status = "active",
            CountryRef = country, IsDeleted = deleted, DeletedAt = deleted ? DateTimeOffset.UtcNow : null
        };
        await _mongo.Repository.InsertAsync(a, default);
        return a;
    }

    private async Task<Account> InsertWithoutCountryField(string name)
    {
        var a = await Insert(name, country: null);
        await Accounts.UpdateOneAsync(Builders<Account>.Filter.Eq(x => x.Id, a.Id), Builders<Account>.Update.Unset(x => x.CountryRef));
        Assert.Equal(1, await Accounts.CountDocumentsAsync(
            Builders<Account>.Filter.Eq(x => x.Id, a.Id) & Builders<Account>.Filter.Exists(x => x.CountryRef, false))); // really absent
        return a;
    }

    private Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> Scoped(
        AccountRowFilter filter, int page = 1, int pageSize = 50, string? search = null)
        => _mongo.Repository.ListAsync(_tenant, search, page, pageSize, null, null, null, null, null, null, filter, default);

    private static AccountRowFilter Ids(params Guid[] ids) => new(ids, Array.Empty<string>(), false);

    private static AccountRowFilter Countries(bool unrecognized, params string[] codes)
        => new(Array.Empty<Guid>(), CountryCodes.StoredVariants(codes), unrecognized);

    // ───────────────────────────── S-1 / S-5 ─────────────────────────────

    [Fact] // S-1 · AC-1
    public async Task Row_filter_is_in_the_query()
    {
        var inScope = new List<Guid>();
        for (var i = 0; i < 3; i++) inScope.Add((await Insert($"In {i}")).Id);
        for (var i = 0; i < 4; i++) await Insert($"Out {i}");

        var (items, total, unfiltered) = await Scoped(Ids(inScope.ToArray()));
        Assert.Equal(inScope.OrderBy(x => x), items.Select(a => a.Id).OrderBy(x => x));
        Assert.Equal(3, total);
        Assert.Equal(3, unfiltered);

        // The whole branch set (ids ∪ variants ∪ unrecognized) is served by indexes: no COLLSCAN in the plan.
        var filter = Builders<Account>.Filter.Eq(a => a.TenantId, _tenant) & Builders<Account>.Filter.Eq(a => a.IsDeleted, false)
                     & AccountRepository.RowFilter(new AccountRowFilter(inScope, CountryCodes.StoredVariants(new[] { "AZ" }), true))!;
        var explain = await _mongo.Database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "explain", new BsonDocument { { "find", "accounts" }, { "filter", Render(filter) } } },
            { "verbosity", "queryPlanner" }
        });
        var plan = explain["queryPlanner"]["winningPlan"].ToJson();
        Assert.DoesNotContain("COLLSCAN", plan);
        Assert.Contains("IXSCAN", plan);
    }

    [Fact] // §4.3 · DL-2 — the country branch has its own index (the plan above is also met by any other tenant index).
    public async Task The_company_country_index_exists_on_tenant_and_country()
    {
        var indexes = await (await _mongo.Database.GetCollection<BsonDocument>("accounts").Indexes.ListAsync()).ToListAsync();
        var country = Assert.Single(indexes, i => i["name"] == "ix_accounts_tenant_country");
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "CountryRef", 1 } }, country["key"].AsBsonDocument);
    }

    [Fact] // S-5 · AC-1, AC-10
    public async Task Totals_and_paging_are_scoped()
    {
        var inScope = new List<Guid>();
        for (var i = 0; i < 25; i++) inScope.Add((await Insert($"Kapsam {i:D2}")).Id);
        for (var i = 0; i < 20; i++) await Insert($"Dışarı {i:D2}");

        var page3 = await Scoped(Ids(inScope.ToArray()), page: 3, pageSize: 10);
        Assert.Equal(5, page3.Items.Count);           // post-filtering a tenant page would leave holes here
        Assert.Equal(25, page3.Total);
        Assert.Equal(25, page3.UnfilteredTotal);      // never the tenant's 45

        var searched = await Scoped(Ids(inScope.ToArray()), search: "Kapsam 1");
        Assert.Equal(10, searched.Total);             // "Kapsam 10".."Kapsam 19"
        Assert.Equal(25, searched.UnfilteredTotal);   // search is not part of the unfiltered base

        var noBranch = await Scoped(Ids());
        Assert.Empty(noBranch.Items);
        Assert.Equal(0, noBranch.Total);
        Assert.Equal(0, noBranch.UnfilteredTotal);

        // the territory chip resolving to nothing keeps the SCOPED base too.
        var emptyChip = await _mongo.Repository.ListAsync(_tenant, null, 1, 10, null, null, null, null,
            Array.Empty<Guid>(), null, Ids(inScope.ToArray()), default);
        Assert.Empty(emptyChip.Items);
        Assert.Equal(25, emptyChip.UnfilteredTotal);
    }

    // ───────────────────────────── S-13 ─────────────────────────────

    [Fact] // S-13 · AC-9
    public async Task Other_tenant_rows_never_match()
    {
        var other = Guid.NewGuid();
        var foreignId = await Insert("Foreign id", "TR", tenant: other);
        await Insert("Foreign AZ", "AZ", tenant: other);
        await Insert("Foreign unrecognized", "other", tenant: other);
        await Insert("Foreign null", null, tenant: other);
        var own = await Insert("Own AZ", "AZ");

        var filter = new AccountRowFilter(new[] { foreignId.Id }, CountryCodes.StoredVariants(new[] { "AZ" }), true);
        var (items, total, unfiltered) = await Scoped(filter);
        Assert.Equal(new[] { own.Id }, items.Select(a => a.Id));
        Assert.Equal(1, total);
        Assert.Equal(1, unfiltered);

        var ids = await _mongo.Repository.ListIdsByCountryVariantsAsync(_tenant, CountryCodes.StoredVariants(new[] { "AZ", "TR" }), true, default);
        Assert.Equal(new[] { own.Id }, ids);
    }

    // ───────────────────────────── S-16 ─────────────────────────────

    [Fact] // S-16 · AC-13 — the existing signatures, ListByIdsAsync and the my-accounts K-5 path stay tenant-wide.
    public async Task Existing_ListAsync_signatures_stay_tenant_wide()
    {
        var a = await Insert("Alfa", "TR");
        var b = await Insert("Beta", "AZ");
        var c = await Insert("Gama", null);
        var all = new[] { a.Id, b.Id, c.Id }.OrderBy(x => x).ToList();

        var first = await _mongo.Repository.ListAsync(_tenant, null, 1, 50, null, null, null, null, null, default);
        Assert.Equal(all, first.Items.Select(x => x.Id).OrderBy(x => x));
        Assert.Equal(3, first.UnfilteredTotal);

        var second = await _mongo.Repository.ListAsync(_tenant, null, 1, 50, null, null, null, null, null, null, default);
        Assert.Equal(all, second.Items.Select(x => x.Id).OrderBy(x => x));
        Assert.Equal(3, second.UnfilteredTotal);

        // the old empty-scope short circuit still reports the tenant-wide unfiltered total.
        var emptyScope = await _mongo.Repository.ListAsync(_tenant, null, 1, 50, null, null, null, null, Array.Empty<Guid>(), default);
        Assert.Equal(3, emptyScope.UnfilteredTotal);

        Assert.Equal(all, (await ((IAccountRepository)_mongo.Repository).ListByIdsAsync(_tenant, all, default)).Select(x => x.Id).OrderBy(x => x));

        // my-accounts (K-5): an unassigned caller (my-accounts needs an identity) still gets the whole tenant on the real repository.
        var w = new VisibilityWorld();
        var my = (await new GetMyAccountsQueryHandler(Territory.TenantFactory.Tenant(_tenant), new TestCallerScope("unassigned-rep"),
                w.ResourceAssignments, w.Nodes, w.Models, w.AccountAssignments, _mongo.Repository, w.Links, w.Contacts)
            .Handle(new GetMyAccountsQuery(), default)).Data!;
        Assert.Equal(3, my.TotalCount);
    }

    // ───────────────────────────── S-22 / S-36 ─────────────────────────────

    [Fact] // S-22 · AC-19
    public async Task Both_stored_cases_match()
    {
        var upper = await Insert("Upper", "AZ");
        var lower = await Insert("Lower", "az");
        await Insert("Spaced", " az ");
        await Insert("Other canonical", "UZ");

        var (items, _, _) = await Scoped(Countries(false, "az"));
        Assert.Equal(new[] { upper.Id, lower.Id }.OrderBy(x => x), items.Select(a => a.Id).OrderBy(x => x));
    }

    [Fact] // S-22 · AC-19 (OD-2)
    public async Task Unrecognized_country_visible_to_every_read_all()
    {
        var tr = await Insert("TR", "TR");
        var nul = await Insert("Null", null);
        var empty = await Insert("Empty", "");
        var other = await Insert("Other", "other");
        var spaced = await Insert("Spaced", " tr ");
        var absent = await InsertWithoutCountryField("Absent");
        await Insert("UZ canonical", "UZ");
        await Insert("XX canonical", "XX");

        var (items, total, _) = await Scoped(Countries(true, "TR"));
        Assert.Equal(new[] { tr.Id, nul.Id, empty.Id, other.Id, spaced.Id, absent.Id }.OrderBy(x => x),
            items.Select(a => a.Id).OrderBy(x => x));
        Assert.Equal(6, total);
    }

    [Fact] // S-36 · AC-19 — the ONE shared sample set, Mongo branch == !IsCanonicalStored.
    public async Task Unrecognized_branch_agrees_with_IsCanonicalStored()
    {
        var expected = new Dictionary<Guid, bool>();
        var i = 0;
        foreach (var (value, canonical) in CountryCodesTests.StoredSamples)
        {
            var a = await Insert($"Sample {i++}", value);
            Assert.Equal(canonical, CountryCodes.IsCanonicalStored(value));
            expected[a.Id] = !canonical;
        }

        var absent = await InsertWithoutCountryField("Sample absent");
        expected[absent.Id] = true;

        var matched = (await Scoped(new AccountRowFilter(Array.Empty<Guid>(), Array.Empty<string>(), true))).Items
            .Select(a => a.Id).ToHashSet();
        foreach (var (id, unrecognized) in expected)
        {
            Assert.True(unrecognized == matched.Contains(id), $"{id}: unrecognized={unrecognized}");
        }
    }

    // ───────────────────────────── S-34 ─────────────────────────────

    [Fact] // S-34 · AC-23
    public async Task Contact_read_all_projection_includes_unrecognized_accounts()
    {
        var az = await Insert("AZ", "AZ");
        var azLower = await Insert("az", "az");
        var unrecognized = await Insert("Unrecognized", "Azerbaijan");
        var nul = await Insert("Null", null);
        await Insert("UZ", "UZ");
        await Insert("Deleted AZ", "AZ", deleted: true);

        var withUnrecognized = await _mongo.Repository.ListIdsByCountryVariantsAsync(
            _tenant, CountryCodes.StoredVariants(new[] { "AZ" }), true, default);
        Assert.Equal(new[] { az.Id, azLower.Id, unrecognized.Id, nul.Id }.OrderBy(x => x), withUnrecognized.OrderBy(x => x));

        var withoutUnrecognized = await _mongo.Repository.ListIdsByCountryVariantsAsync(
            _tenant, CountryCodes.StoredVariants(new[] { "AZ" }), false, default);
        Assert.Equal(new[] { az.Id, azLower.Id }.OrderBy(x => x), withoutUnrecognized.OrderBy(x => x));
    }

    // ───────────────────────────── S-35 ─────────────────────────────

    [Fact] // S-35 · AC-21 — tenant-wide contact read: no row filter (orphans included); a scope is an $in AND.
    public async Task Tenant_wide_contact_query_has_no_row_filter()
    {
        var contacts = new ContactRepository(_mongo.Database);
        var linked = new Contact { Id = Guid.NewGuid(), TenantId = _tenant, DisplayName = "Dr Linked", Status = "active" };
        var orphan = new Contact { Id = Guid.NewGuid(), TenantId = _tenant, DisplayName = "Dr Orphan", Status = "active" };
        var foreign = new Contact { Id = Guid.NewGuid(), TenantId = Guid.NewGuid(), DisplayName = "Dr Foreign", Status = "active" };
        foreach (var c in new[] { linked, orphan, foreign }) await contacts.InsertAsync(c, default);

        var tenantWide = await contacts.ListAsync(_tenant, null, 1, 50, null, null, null, null, (IReadOnlyCollection<Guid>?)null, default);
        Assert.Equal(new[] { linked.Id, orphan.Id }.OrderBy(x => x), tenantWide.Items.Select(c => c.Id).OrderBy(x => x));
        Assert.Equal(2, tenantWide.UnfilteredTotal);

        var scoped = await contacts.ListAsync(_tenant, null, 1, 50, null, null, null, null, new[] { linked.Id, foreign.Id }, default);
        Assert.Equal(new[] { linked.Id }, scoped.Items.Select(c => c.Id));
        Assert.Equal(1, scoped.UnfilteredTotal);

        var empty = await contacts.ListAsync(_tenant, null, 1, 50, null, null, null, null, Array.Empty<Guid>(), default);
        Assert.Empty(empty.Items);
        Assert.Equal(0, empty.UnfilteredTotal);
    }

    private static BsonDocument Render(FilterDefinition<Account> filter)
        => filter.Render(BsonSerializer.SerializerRegistry.GetSerializer<Account>(), BsonSerializer.SerializerRegistry);
}
