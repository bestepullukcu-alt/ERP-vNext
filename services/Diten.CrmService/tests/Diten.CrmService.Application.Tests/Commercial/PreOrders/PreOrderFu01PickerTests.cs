using System.Net;
using System.Reflection;
using System.Text.Json;
using Diten.CrmService.Api.Controllers.Commercial;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.Fu01;
using Diten.CrmService.Application.Tests.Territory;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Infrastructure.Authorization;
using Diten.CrmService.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU01 DL-1 — the pharmacy / depot pickers on the production handlers and pipeline (the stores in memory):
/// AC-1…AC-8, AC-41.</summary>
public sealed class PreOrderFu01PickerTests : PreOrderTestBase
{
    private static readonly Guid Hospital = Guid.Parse("e5000000-0000-4000-8000-0000000000a1");
    private static readonly Guid DeletedPharmacy = Guid.Parse("e5000000-0000-4000-8000-0000000000a2");
    private readonly PickerStores _s;

    public PreOrderFu01PickerTests() : this(new PickerStores()) { }

    private PreOrderFu01PickerTests(PickerStores stores) : base(stores.Register)
    {
        _s = stores;
        _s.Accounts.Items = W.Accounts.Items;
        Add(Hospital, "Şifa Hastanesi", "hospital");
        Add(DeletedPharmacy, "Kapanan Eczane", "pharmacy", deleted: true);
    }

    // ── AC-1 / AC-2: the territory ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task P1_an_assigned_rep_gets_only_the_pharmacies_of_the_covered_territory()
    {
        _s.AssignRep(PreOrderWorld.Rep, W.Clock.Now);
        _s.Cover(PreOrderWorld.Pharmacy, W.Clock.Now);
        _s.Cover(Hospital, W.Clock.Now);                                             // covered, but not a pharmacy
                                                                                      // Pharmacy2 is a pharmacy, but not covered
        var picker = Ok(await Pharmacies());

        Assert.Equal(MyTerritoryStatuses.Assigned, picker.TerritoryStatus);
        var item = Assert.Single(picker.Items);
        Assert.Equal((PreOrderWorld.Pharmacy, "Eczane Şifa", "istanbul"), (item.AccountId, item.Name, item.CityRef));
        Assert.Equal((1L, 1, 25), (picker.TotalCount, picker.Page, picker.PageSize));
    }

    [Fact]
    public async Task P1b_the_scope_is_the_caller_s_own_and_an_assignment_outside_its_window_does_not_count()
    {
        _s.AssignRep(PreOrderWorld.OtherRep, W.Clock.Now);
        _s.AssignRep(PreOrderWorld.Rep, W.Clock.Now.AddYears(-3));                    // ended two years ago
        _s.Cover(PreOrderWorld.Pharmacy, W.Clock.Now);

        Assert.Equal(MyTerritoryStatuses.Unassigned, Ok(await Pharmacies()).TerritoryStatus);
        Assert.Equal(MyTerritoryStatuses.Assigned, Ok(await Pharmacies(user: PreOrderWorld.OtherRep)).TerritoryStatus);
    }

    [Fact]
    public async Task P2_a_rep_without_an_assignment_gets_every_live_pharmacy_of_the_tenant_marked_unassigned()
    {
        var picker = Ok(await Pharmacies());

        Assert.Equal(MyTerritoryStatuses.Unassigned, picker.TerritoryStatus);
        Assert.Equal(new[] { PreOrderWorld.Pharmacy2, PreOrderWorld.Pharmacy }, picker.Items.Select(i => i.AccountId)); // by name: Hayat, Şifa
        Assert.Equal(2, picker.TotalCount);
    }

    [Fact]
    public async Task P2b_the_search_is_trimmed_and_an_assigned_rep_with_no_covered_pharmacy_gets_an_empty_list()
    {
        Assert.Equal(PreOrderWorld.Pharmacy2, Assert.Single(Ok(await Pharmacies("  hayat ")).Items).AccountId);
        Assert.Equal(2, Ok(await Pharmacies("   ")).Items.Count);                    // blank = no filter

        _s.AssignRep(PreOrderWorld.Rep, W.Clock.Now);
        var none = Ok(await Pharmacies());
        Assert.Equal((MyTerritoryStatuses.Assigned, 0L), (none.TerritoryStatus, none.TotalCount)); // never widened to the tenant
    }

    // ── AC-3: what a picker offers, the creation accepts ─────────────────────────────────────────────────────────

    [Fact]
    public async Task P3_every_offered_pharmacy_and_depot_is_accepted_by_the_creation()
    {
        var pharmacies = Ok(await Pharmacies()).Items;
        var depots = Ok(await Depots(null)).Items;
        Assert.Equal((2, 2), (pharmacies.Count, depots.Count));

        foreach (var (pharmacy, depot) in pharmacies.SelectMany(p => depots.Select(d => (p, d))))
        {
            var created = await W.Send(new CreatePreOrderCommand(Input(depot.AccountId, pharmacy.AccountId)), PreOrderWorld.Rep);
            Assert.True(created.StatusCode == 201, $"{pharmacy.Name} / {depot.Name}: {Code(created)}");
        }

        Assert.DoesNotContain(pharmacies, p => p.AccountId == DeletedPharmacy);
    }

    // ── AC-4: the served-by link ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task D1_the_two_linked_depots_are_offered_alone_and_marked_linked()
    {
        Add(Guid.NewGuid(), "Bağsız Depo", "distributor");
        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot);
        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.DepotNoEmail, validFrom: W.Clock.Now.AddDays(-1), validTo: W.Clock.Now.AddDays(1));

        var picker = Ok(await Depots(PreOrderWorld.Pharmacy));

        Assert.Equal(PreOrderDepotPickerSources.Linked, picker.Source);
        Assert.Equal(new[] { PreOrderWorld.DepotNoEmail, PreOrderWorld.Depot }, picker.Items.Select(i => i.AccountId));
        Assert.Equal(new[] { "wholesaler", "distributor" }, picker.Items.Select(i => i.AccountType));
        // the search and the page run INSIDE the linked set; no hit is still "linked"
        var none = Ok(await Depots(PreOrderWorld.Pharmacy, search: "Bağsız"));
        Assert.Equal((PreOrderDepotPickerSources.Linked, 0L), (none.Source, none.TotalCount));
        // the other pharmacy has no link of its own
        Assert.Equal(PreOrderDepotPickerSources.Type, Ok(await Depots(PreOrderWorld.Pharmacy2)).Source);
    }

    [Theory]
    [InlineData("ended")]
    [InlineData("expired")]
    [InlineData("not-yet")]
    [InlineData("reverse")]
    [InlineData("hospital")]
    [InlineData("other-type")]
    [InlineData("deleted-target")]
    public async Task D2_a_row_that_is_not_a_link_leaves_every_depot_marked_type(string what)
    {
        var deletedDepot = Guid.NewGuid();
        Add(deletedDepot, "Kapanan Depo", "distributor", deleted: true);
        switch (what)
        {
            case "ended": _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot, status: "ended"); break;
            case "expired": _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot, validTo: W.Clock.Now); break;
            case "not-yet": _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot, validFrom: W.Clock.Now.AddMinutes(1)); break;
            case "reverse": _s.Link(PreOrderWorld.Depot, PreOrderWorld.Pharmacy); break;
            case "hospital": _s.Link(PreOrderWorld.Pharmacy, Hospital); break;
            case "other-type": _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot, type: "refers-to"); break;
            case "deleted-target": _s.Link(PreOrderWorld.Pharmacy, deletedDepot); break;
        }

        var alone = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal((PreOrderDepotPickerSources.Type, 2L), (alone.Source, alone.TotalCount));

        // beside a real link the row still adds nothing (a reverse row must not put the pharmacy itself or its source in)
        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.DepotNoEmail);
        var beside = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal((PreOrderDepotPickerSources.Linked, PreOrderWorld.DepotNoEmail), (beside.Source, Assert.Single(beside.Items).AccountId));
    }

    // ── AC-6: the tenant ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task T1_another_tenant_s_pharmacy_depot_and_link_are_never_offered()
    {
        var foreignDepot = Guid.NewGuid();
        Add(foreignDepot, "Yabancı Depo", "distributor", tenant: PreOrderWorld.OtherTenant);
        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot, tenant: PreOrderWorld.OtherTenant); // B's row on A's pharmacy
        _s.Link(PreOrderWorld.Pharmacy, foreignDepot);

        Assert.DoesNotContain(Ok(await Pharmacies()).Items, i => i.AccountId == PreOrderWorld.ForeignPharmacy);
        var depots = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal(PreOrderDepotPickerSources.Type, depots.Source);
        Assert.DoesNotContain(depots.Items, i => i.AccountId == foreignDepot);
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Depots(PreOrderWorld.ForeignPharmacy)));
    }

    [Fact]
    public async Task T2_the_depot_picker_refuses_an_id_that_is_not_a_live_pharmacy_of_the_tenant()
    {
        foreach (var id in new[] { Guid.Empty, Guid.NewGuid(), DeletedPharmacy, Hospital, PreOrderWorld.Depot })
        {
            Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Depots(id)));
        }
    }

    // ── AC-7: the page ───────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(0, 25)]
    [InlineData(int.MaxValue, 100)]
    public async Task Q1_a_page_outside_the_limits_is_refused_and_never_clamped(int page, int size)
    {
        Assert.Equal((400, PreOrderErrors.PickerQueryInvalid), Refusal(await W.Send(new GetPreOrderPharmacyPickerQuery(null, page, size), PreOrderWorld.Rep)));
        Assert.Equal((400, PreOrderErrors.PickerQueryInvalid), Refusal(await W.Send(new GetPreOrderDepotPickerQuery(null, null, page, size), PreOrderWorld.Rep)));
    }

    [Fact]
    public async Task Q2_a_page_of_one_hundred_is_answered_and_the_second_page_goes_on_where_the_first_ended()
    {
        Assert.Equal(100, Ok(await W.Send(new GetPreOrderPharmacyPickerQuery(null, 1, 100), PreOrderWorld.Rep)).PageSize);
        var second = Ok(await W.Send(new GetPreOrderPharmacyPickerQuery(null, 2, 1), PreOrderWorld.Rep));
        Assert.Equal((PreOrderWorld.Pharmacy, 2L, 2), (Assert.Single(second.Items).AccountId, second.TotalCount, second.Page));
    }

    // ── AC-8 / AC-41: fail closed ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task F1_an_unreadable_territory_is_503_and_never_the_whole_tenant()
    {
        _s.TerritoryDown = true;
        var refused = await Pharmacies();
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(refused));
        Assert.Null(refused.Data);
    }

    [Fact]
    public async Task F2_an_unreadable_relationship_store_is_503_and_never_the_type_list()
    {
        _s.Relationships.Down = true;
        var refused = await Depots(PreOrderWorld.Pharmacy);
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(refused));
        Assert.Null(refused.Data);
        Assert.Equal(PreOrderDepotPickerSources.Type, Ok(await Depots(null)).Source);  // no pharmacy → no relationship is asked
    }

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    private Task<Response<PreOrderPharmacyPickerDto>> Pharmacies(string? search = null, Guid? user = null)
        => W.Send(new GetPreOrderPharmacyPickerQuery(search), user ?? PreOrderWorld.Rep);

    private Task<Response<PreOrderDepotPickerDto>> Depots(Guid? pharmacy, string? search = null)
        => W.Send(new GetPreOrderDepotPickerQuery(pharmacy, search), PreOrderWorld.Rep);

    private void Add(Guid id, string name, string type, bool deleted = false, Guid? tenant = null)
        => W.Accounts.Items.Add(new AccountRow
        {
            Id = id, TenantId = tenant ?? PreOrderWorld.Tenant, AccountName = name, AccountCode = "ACC-" + id.ToString("N")[..6], AccountType = type,
            CountryRef = "TR", Status = "active", IsDeleted = deleted
        });
}

/// <summary>
/// MOD-0168-FU01 DL-1 on THE REAL CRM HOST (JWT, permission policies, MVC) with the REAL Mongo stores of a test-owned mongod:
/// the endpoint key (AC-9), the query-string codes, and the tenant / soft-delete filters of the production queries (AC-3, AC-6).
/// </summary>
[Collection(nameof(Fu01ApiCollection))]
public sealed class PreOrderFu01PickerApiTests : IClassFixture<PreOrderPickerApiHost>
{
    private const string Pharmacies = "/api/commercial/pre-orders/pickers/pharmacies";
    private const string Depots = "/api/commercial/pre-orders/pickers/depots";

    private readonly PreOrderPickerApiHost _factory;
    private readonly IMongoDatabase _db;
    private readonly Guid _tenant = Guid.NewGuid();

    public PreOrderFu01PickerApiTests(PreOrderPickerApiHost factory)
    {
        _factory = factory;
        _db = factory.Database;
    }

    [Theory]
    [InlineData(Pharmacies)]
    [InlineData(Depots)]
    public async Task A1_a_user_without_the_create_key_gets_403(string url)
    {
        var refused = await _factory.SendAsync(HttpMethod.Get, url, _factory.Token(_tenant, PreOrderPermissions.Read, PreOrderPermissions.Submit), _tenant);
        var allowed = await _factory.SendAsync(HttpMethod.Get, url, _factory.Token(_tenant, PreOrderPermissions.Create), _tenant);

        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.OK), (refused.StatusCode, allowed.StatusCode));
    }

    [Fact]
    public void A2_both_actions_carry_the_create_key()
    {
        foreach (var name in new[] { nameof(PreOrdersController.PharmacyPicker), nameof(PreOrdersController.DepotPicker) })
        {
            var action = typeof(PreOrdersController).GetMethod(name)!;
            Assert.Equal(PreOrderPermissions.Create, Assert.Single(action.GetCustomAttributes<HasPermissionAttribute>()).Permission);
        }
    }

    [Theory]
    [InlineData(Pharmacies + "?page=x", PreOrderErrors.PickerQueryInvalid)]
    [InlineData(Pharmacies + "?pageSize=101", PreOrderErrors.PickerQueryInvalid)]
    [InlineData(Depots + "?pageSize=-1", PreOrderErrors.PickerQueryInvalid)]
    [InlineData(Depots + "?pharmacyAccountId=x", PreOrderErrors.PharmacyInvalid)]
    public async Task A3_a_value_that_does_not_parse_answers_the_picker_s_own_code(string url, string code)
    {
        var response = await _factory.SendAsync(HttpMethod.Get, url, _factory.Token(_tenant, PreOrderPermissions.Create), _tenant);
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        Assert.Equal((HttpStatusCode.BadRequest, code), (response.StatusCode, body.GetProperty("errors")[0].GetString()));
    }

    [Fact]
    public async Task A4_the_production_queries_never_offer_a_deleted_or_another_tenant_s_account_or_link()
    {
        var other = Guid.NewGuid();
        var pharmacy = await Account(_tenant, "Eczane A", "pharmacy");
        await Account(_tenant, "Eczane Silinmiş", "pharmacy", deleted: true);
        var foreignPharmacy = await Account(other, "Eczane B", "pharmacy");
        var depot = await Account(_tenant, "Depo A", "distributor");
        var second = await Account(_tenant, "Depo A2", "wholesaler");
        await Account(_tenant, "Depo Silinmiş", "distributor", deleted: true);
        await Account(other, "Depo B", "distributor");
        await Link(other, pharmacy, depot);                                          // B's row on A's pharmacy: not A's link

        var pharmacies = await Data(Pharmacies);
        var depots = await Data(Depots + "?pharmacyAccountId=" + pharmacy);
        var foreign = await _factory.SendAsync(HttpMethod.Get, Depots + "?pharmacyAccountId=" + foreignPharmacy,
            _factory.Token(_tenant, PreOrderPermissions.Create), _tenant);

        Assert.Equal("unassigned", pharmacies.GetProperty("territoryStatus").GetString());
        Assert.Equal(new[] { "Eczane A" }, Names(pharmacies));
        Assert.Equal("type", depots.GetProperty("source").GetString());
        Assert.Equal(new[] { "Depo A", "Depo A2" }, Names(depots));
        Assert.Equal(HttpStatusCode.BadRequest, foreign.StatusCode);

        await Link(_tenant, pharmacy, second);
        var linked = await Data(Depots + "?pharmacyAccountId=" + pharmacy);
        Assert.Equal("linked", linked.GetProperty("source").GetString());
        Assert.Equal(new[] { "Depo A2" }, Names(linked));
    }

    private static string?[] Names(JsonElement picker) => picker.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("name").GetString()).ToArray();

    private async Task<JsonElement> Data(string url)
    {
        var response = await _factory.SendAsync(HttpMethod.Get, url, _factory.Token(_tenant, PreOrderPermissions.Create), _tenant);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("data").Clone();
    }

    private async Task<Guid> Account(Guid tenant, string name, string type, bool deleted = false)
    {
        var account = new AccountRow { TenantId = tenant, AccountName = name, AccountCode = "ACC-" + Guid.NewGuid().ToString("N")[..8], AccountType = type, CountryRef = "TR", Status = "active", IsDeleted = deleted };
        await new AccountRepository(_db).InsertAsync(account, default);
        return account.Id;
    }

    private Task Link(Guid tenant, Guid pharmacy, Guid depot)
        => new AccountRelationshipRepository(_db).InsertAsync(new AccountRelationship
        {
            TenantId = tenant, SourceAccountId = pharmacy, TargetAccountId = depot, RelationshipType = "served-by", Status = "active"
        }, default);
}

/// <summary>The territory, relationship and LISTING account stores the pickers read, beside <see cref="PreOrderWorld"/>'s own.</summary>
internal sealed class PickerStores
{
    private readonly Guid _model = Guid.NewGuid();
    private readonly Guid _node = Guid.NewGuid();

    public PickerAccounts Accounts { get; } = new();
    public PickerRelationships Relationships { get; } = new();
    public FakeTerritoryModelRepo Models { get; } = new();
    public FakeTerritoryNodeRepo Nodes { get; } = new();
    public FakeTerritoryResourceAssignmentRepo ResourceAssignments { get; } = new();
    public FakeAccountTerritoryAssignmentRepo AccountAssignments { get; } = new();
    public bool TerritoryDown { get; set; }

    /// <summary>MOD-0168-FU02 — the accounts of a territory cannot be read (the rep's assignment can).</summary>
    public bool CoverageDown { get; set; }

    public void Register(IServiceCollection services)
    {
        services.AddSingleton<IAccountRepository>(Accounts);
        services.AddSingleton<IAccountRelationshipRepository>(Relationships);
        services.AddSingleton<ITerritoryModelRepository>(Models);
        services.AddSingleton<ITerritoryNodeRepository>(Nodes);
        services.AddTransient<IAccountTerritoryAssignmentRepository>(_ => CoverageDown
            ? DispatchProxy.Create<IAccountTerritoryAssignmentRepository, Pricing.ThrowingProxy>() : AccountAssignments);
        services.AddTransient<ITerritoryResourceAssignmentRepository>(_ => TerritoryDown ? new DownResourceAssignments() : ResourceAssignments);
    }

    /// <summary>MOD-0168-FU02 — another territory, of a model with this country (null / unrecognized as given).</summary>
    public (Guid Model, Guid Node) Territory(string? country)
    {
        var from = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var model = new TerritoryModel { TenantId = PreOrderWorld.Tenant, ModelCode = "M-" + country, CountryScope = country, Status = "active", EffectiveFrom = from };
        var node = new TerritoryNode { TenantId = PreOrderWorld.Tenant, ModelId = model.Id, TerritoryCode = "N-" + country, Name = "N", Status = "active", EffectiveFrom = from };
        Models.Items.Add(model);
        Nodes.Items.Add(node);
        return (model.Id, node.Id);
    }

    /// <summary>MOD-0168-FU02 — the rep on this territory now, and these accounts in it.</summary>
    public TerritoryResourceAssignment AssignRep(Guid rep, (Guid Model, Guid Node) territory, DateTimeOffset around, params Guid[] accounts)
    {
        var assignment = new TerritoryResourceAssignment
        {
            TenantId = PreOrderWorld.Tenant, ModelId = territory.Model, TerritoryId = territory.Node,
            Resource = new TerritoryResourceRef { ResourceId = rep.ToString("D"), ResourceType = "user" },
            CoverageScope = TerritoryCoverageScopes.ExactTerritory, Status = "active", ValidFrom = around.AddMonths(-6), ValidTo = around.AddMonths(6)
        };
        ResourceAssignments.Items.Add(assignment);
        AccountAssignments.Items.AddRange(accounts.Select(a => new AccountTerritoryAssignment
        {
            TenantId = PreOrderWorld.Tenant, AccountId = a, TerritoryModelId = territory.Model, TerritoryNodeId = territory.Node, AssignmentStatus = "active",
            EffectiveFrom = around.AddMonths(-6)
        }));
        return assignment;
    }

    /// <summary>The rep on the one territory for a year around <paramref name="around"/>.</summary>
    public void AssignRep(Guid rep, DateTimeOffset around)
    {
        EnsureTerritory();
        ResourceAssignments.Items.Add(new TerritoryResourceAssignment
        {
            TenantId = PreOrderWorld.Tenant, ModelId = _model, TerritoryId = _node,
            Resource = new TerritoryResourceRef { ResourceId = rep.ToString("D"), ResourceType = "user" },
            CoverageScope = TerritoryCoverageScopes.ExactTerritory, Status = "active", ValidFrom = around.AddMonths(-6), ValidTo = around.AddMonths(6)
        });
    }

    public void Cover(Guid account, DateTimeOffset around)
    {
        EnsureTerritory();
        AccountAssignments.Items.Add(new AccountTerritoryAssignment
        {
            TenantId = PreOrderWorld.Tenant, AccountId = account, TerritoryModelId = _model, TerritoryNodeId = _node, AssignmentStatus = "active",
            EffectiveFrom = around.AddMonths(-6)
        });
    }

    public void Link(Guid source, Guid target, string status = "active", string type = "served-by", DateTimeOffset? validFrom = null,
        DateTimeOffset? validTo = null, Guid? tenant = null)
        => Relationships.Items.Add(new AccountRelationship
        {
            TenantId = tenant ?? PreOrderWorld.Tenant, SourceAccountId = source, TargetAccountId = target, RelationshipType = type, Status = status,
            ValidFrom = validFrom, ValidTo = validTo
        });

    private void EnsureTerritory()
    {
        if (Models.Items.Count > 0)
        {
            return;
        }

        var from = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero);
        Models.Items.Add(new TerritoryModel { Id = _model, TenantId = PreOrderWorld.Tenant, ModelCode = "TR", Status = "active", EffectiveFrom = from });
        Nodes.Items.Add(new TerritoryNode
        {
            Id = _node, TenantId = PreOrderWorld.Tenant, ModelId = _model, TerritoryCode = "IST", Name = "İstanbul", Status = "active", EffectiveFrom = from
        });
    }

    private sealed class DownResourceAssignments : ITerritoryResourceAssignmentRepository
    {
        public Task<IReadOnlyList<TerritoryResourceAssignment>> ListByResourceAsync(Guid tenantId, string resourceId, CancellationToken ct)
            => throw new TimeoutException("The territory store does not answer.");
        public Task<TerritoryResourceAssignment?> GetByIdAsync(Guid tenantId, Guid modelId, Guid id, CancellationToken ct) => throw new NotSupportedException();
        public Task<IReadOnlyList<TerritoryResourceAssignment>> ListByModelAsync(Guid tenantId, Guid modelId, CancellationToken ct) => throw new NotSupportedException();
        public Task InsertAsync(TerritoryResourceAssignment assignment, CancellationToken ct) => throw new NotSupportedException();
        public Task UpdateAsync(TerritoryResourceAssignment assignment, CancellationToken ct) => throw new NotSupportedException();
        public Task CommitLifecycleTransitionAsync(TerritoryResourceAssignment ended, TerritoryResourceAssignment created, CancellationToken ct) => throw new NotSupportedException();
    }
}

internal sealed class PickerRelationships : IAccountRelationshipRepository
{
    public List<AccountRelationship> Items { get; } = new();
    public bool Down { get; set; }

    /// <summary>So many reads do not answer, the ones after them do.</summary>
    public int DownReads { get; set; }

    /// <summary>The accounts whose links were asked for, in order.</summary>
    public List<Guid> Asked { get; } = new();

    /// <summary>Both directions, like the production query (the direction is the handler's rule).</summary>
    public Task<IReadOnlyList<AccountRelationship>> ListByAccountAsync(Guid tenantId, Guid accountId, CancellationToken ct)
    {
        Asked.Add(accountId);
        return Down || DownReads-- > 0 ? throw new TimeoutException("The relationship store does not answer.")
            : Task.FromResult<IReadOnlyList<AccountRelationship>>(Items.Where(r => r.TenantId == tenantId && !r.IsDeleted
                && (r.SourceAccountId == accountId || r.TargetAccountId == accountId)).ToList());
    }

    public Task<AccountRelationship?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> ExistsActivePairAsync(Guid tenantId, Guid sourceAccountId, Guid targetAccountId, string relationshipType, bool includeReverse,
        Guid? excludeId, CancellationToken ct) => throw new NotSupportedException();
    public Task<IReadOnlyList<AccountRelationship>> ListAllAsync(Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
    public Task InsertAsync(AccountRelationship relationship, CancellationToken ct) => throw new NotSupportedException();
    public Task UpdateAsync(AccountRelationship relationship, CancellationToken ct) => throw new NotSupportedException();
}

/// <summary>The world's accounts with the production listing rules (tenant, live rows, type, id scope, search, by name).</summary>
internal sealed class PickerAccounts : IAccountRepository
{
    public List<AccountRow> Items { get; set; } = new();

    private IEnumerable<AccountRow> Live(Guid tenantId) => Items.Where(a => a.TenantId == tenantId && !a.IsDeleted);

    public Task<AccountRow?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken ct) => Task.FromResult(Live(tenantId).FirstOrDefault(a => a.Id == id));

    public Task<(IReadOnlyList<AccountRow> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir, IReadOnlyCollection<string>? statuses,
        IReadOnlyCollection<string>? accountTypes, IReadOnlyCollection<Guid>? accountIdScope, CancellationToken ct)
        => List(Live(tenantId), search, page, pageSize, accountTypes, accountIdScope);

    /// <summary>MOD-0168-FU02 — the row filter's branches as the Mongo query reads them (its own rules are measured on Mongo).</summary>
    public Task<(IReadOnlyList<AccountRow> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir, IReadOnlyCollection<string>? statuses,
        IReadOnlyCollection<string>? accountTypes, IReadOnlyCollection<Guid>? accountIdScope, IReadOnlyCollection<Guid>? excludedAccountIds,
        AccountRowFilter rowFilter, CancellationToken ct)
        => List(Live(tenantId).Where(a => rowFilter.Ids.Contains(a.Id) || (a.CountryRef is { } c && rowFilter.CountryVariants.Contains(c))
                                          || (rowFilter.IncludeUnrecognized && !CountryCodes.IsCanonicalStored(a.CountryRef))),
            search, page, pageSize, accountTypes, accountIdScope);

    private static Task<(IReadOnlyList<AccountRow> Items, long Total, long UnfilteredTotal)> List(IEnumerable<AccountRow> live, string? search, int page,
        int pageSize, IReadOnlyCollection<string>? accountTypes, IReadOnlyCollection<Guid>? accountIdScope)
    {
        var visible = live.ToList();
        var rows = visible.Where(a => (accountIdScope is null || accountIdScope.Contains(a.Id))
                                             && (search is null || a.AccountName.Contains(search, StringComparison.OrdinalIgnoreCase))
                                             && (accountTypes is null || accountTypes.Contains(a.AccountType)))
            .OrderBy(a => a.AccountName, StringComparer.Ordinal).ToList();
        return Task.FromResult<(IReadOnlyList<AccountRow>, long, long)>((rows.Skip((page - 1) * pageSize).Take(pageSize).ToList(), rows.Count, visible.Count));
    }

    public Task<AccountRow?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken ct) => throw new NotSupportedException();
    public Task<IReadOnlyList<AccountRow>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken ct) => throw new NotSupportedException();
    public Task InsertAsync(AccountRow account, CancellationToken ct) => throw new NotSupportedException();
    public Task UpdateAsync(AccountRow account, CancellationToken ct) => throw new NotSupportedException();
}
