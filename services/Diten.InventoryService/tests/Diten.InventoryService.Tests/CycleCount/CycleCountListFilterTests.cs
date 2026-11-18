using System.Text.Json;
using Diten.InventoryService.Domain.CycleCounting.Entities;
using Diten.InventoryService.Persistence.CycleCounting;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.CycleCounting.CycleCountScenario;

namespace Diten.InventoryService.Tests.CycleCounting;

/// <summary>
/// MOD-0181-FU01 DL-1 (contract 1.2.0) — the <c>listCycleCounts</c> filters <c>assignedTo</c> and <c>unassigned</c> over the REAL host: ANDed to
/// the other filters with the filtered total and the same paging (AC-8), their validation (AC-9), the tenant / company isolation they never
/// replace (AC-10) and the unchanged permission — <c>cycle-count.counts.read</c> alone is enough (AC-11).
/// </summary>
public sealed class CycleCountListFilterTests(CycleCountApiFactory factory) : IClassFixture<CycleCountApiFactory>
{
    private const string List = "/api/warehouse/cycle-counts";

    private static List<JsonElement> Items(JsonElement page) => page.GetProperty("items").EnumerateArray().ToList();

    private static string? Assignee(JsonElement count) => count.TryGetProperty("assignedTo", out var a) ? a.GetString() : null;

    private Guid User(CycleCountScenario s)
    {
        var user = Guid.NewGuid();
        factory.ActiveUsers[(s.Tenant, user)] = true;
        return user;
    }

    private IMongoCollection<CycleCount> Counts => factory.Database.GetCollection<CycleCount>(CycleCountCollections.Counts);

    /// <summary>
    /// Copies of a count the API created, staged straight into the store (the read under test is the list): each with its own id, number and
    /// create key, optionally of another tenant / company or with another assignee.
    /// </summary>
    private void Stage(string templateId, int count, int numberFrom, Guid? assignedTo, Guid? tenant = null, Guid? legalEntity = null)
    {
        var template = Counts.Find(Builders<CycleCount>.Filter.Eq(x => x.Id, Guid.Parse(templateId))).Single();
        var prefix = template.Number[..(template.Number.LastIndexOf('-') + 1)];
        var copies = Enumerable.Range(0, count).Select(i =>
        {
            var copy = Counts.Find(Builders<CycleCount>.Filter.Eq(x => x.Id, template.Id)).Single();
            copy.Id = Guid.NewGuid();
            copy.TenantId = tenant ?? template.TenantId;
            copy.LegalEntityId = legalEntity ?? template.LegalEntityId;
            copy.Number = prefix + (numberFrom + i).ToString("D6");
            copy.IdempotencyKey = "staged-" + copy.Id.ToString("N");
            copy.AssignedTo = assignedTo;
            copy.CreatedAt = template.CreatedAt.AddSeconds(i + 1);
            return copy;
        }).ToList();
        Counts.InsertMany(copies);
    }

    // ── AC-8 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC8_assignedTo_returns_only_that_users_counts_ANDed_to_status_warehouse_and_q_with_the_filtered_total()
    {
        var s = new CycleCountScenario(factory);
        var (u1, u2) = (User(s), User(s));
        var secondWarehouse = s.Inventory.Warehouse2Node.Id;
        var mineDraft = await s.CreatedAsync(s.Form(assignedTo: u1));
        var mineReleased = await s.ReleasedAsync(await s.CreatedAsync(s.Form(scope: [s.BinB], assignedTo: u1)));
        var mineElsewhere = await s.CreatedAsync(s.Form(scope: [Guid.Parse(s.Inventory.LocationC)], warehouse: secondWarehouse, assignedTo: u1));
        var theirs = await s.CreatedAsync(s.Form(assignedTo: u2));
        var nobodys = await s.CreatedAsync();

        var mine = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}"), 200);
        Assert.Equal(3, mine.GetProperty("total").GetInt64());
        Assert.Equal(new[] { Id(mineDraft), Id(mineReleased), Id(mineElsewhere) }.Order(), Items(mine).Select(Id).Order());
        Assert.All(Items(mine), c => Assert.Equal(u1.ToString("D"), Assignee(c)));

        // AND with status, warehouseId and q — the total is the filtered one
        var released = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&status=Released"), 200);
        Assert.Equal(1, released.GetProperty("total").GetInt64());
        Assert.Equal(Id(mineReleased), Id(Assert.Single(Items(released))));
        var elsewhere = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&warehouseId={secondWarehouse:D}"), 200);
        Assert.Equal(Id(mineElsewhere), Id(Assert.Single(Items(elsewhere))));
        Assert.Equal(1, elsewhere.GetProperty("total").GetInt64());
        var byNumber = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&q={Uri.EscapeDataString(mineDraft.GetProperty("number").GetString()!)}"), 200);
        Assert.Equal(Id(mineDraft), Id(Assert.Single(Items(byNumber))));
        // another user's number under my filter: the AND leaves nothing
        var notMine = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&q={Uri.EscapeDataString(theirs.GetProperty("number").GetString()!)}"), 200);
        Assert.Equal(0, notMine.GetProperty("total").GetInt64());
        Assert.Empty(Items(notMine));

        // a user nobody is assigned to: an empty page (a filter — the user is not looked up)
        var unknown = await Expect(s.GetAsync($"{List}?assignedTo={Guid.NewGuid():D}"), 200);
        Assert.Equal(0, unknown.GetProperty("total").GetInt64());
        Assert.Equal(5, (await Expect(s.GetAsync(List), 200)).GetProperty("total").GetInt64());
        Assert.Equal(Id(nobodys), Id(Assert.Single(Items(await Expect(s.GetAsync($"{List}?unassigned=true"), 200)))));
    }

    [Fact]
    public async Task AC8_paging_and_order_are_unchanged_250_assigned_counts_give_200_then_50()
    {
        var s = new CycleCountScenario(factory);
        var (u1, u2) = (User(s), User(s));
        var template = await s.CreatedAsync(s.Form(assignedTo: u2));
        Stage(Id(template), 250, 700000, u1);
        Stage(Id(template), 30, 800000, null);

        var first = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&pageSize=200"), 200);
        var second = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&pageSize=200&page=2"), 200);

        Assert.Equal(250, first.GetProperty("total").GetInt64());
        Assert.Equal(250, second.GetProperty("total").GetInt64());
        Assert.Equal(200, Items(first).Count);
        Assert.Equal(50, Items(second).Count);
        Assert.Equal(2, second.GetProperty("page").GetInt32());
        var all = Items(first).Concat(Items(second)).ToList();
        Assert.Equal(250, all.Select(Id).Distinct().Count());
        Assert.All(all, c => Assert.Equal(u1.ToString("D"), Assignee(c)));
        // newest first, as without the filter
        var created = all.Select(c => c.GetProperty("createdAt").GetString()!).ToList();
        Assert.Equal(created.OrderByDescending(x => x, StringComparer.Ordinal), created);
        Assert.Equal(281, (await Expect(s.GetAsync(List), 200)).GetProperty("total").GetInt64());
    }

    // ── AC-9 ─────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC9_unassigned_true_returns_only_counts_without_an_assignee_false_is_no_filter_and_bad_values_are_400()
    {
        var s = new CycleCountScenario(factory);
        var u1 = User(s);
        var assigned = await s.CreatedAsync(s.Form(assignedTo: u1));
        var free1 = await s.CreatedAsync();
        var free2 = await s.CreatedAsync(s.Form(scope: [s.BinB]));

        var unassigned = await Expect(s.GetAsync($"{List}?unassigned=true"), 200);
        Assert.Equal(2, unassigned.GetProperty("total").GetInt64());
        Assert.Equal(new[] { Id(free1), Id(free2) }.Order(), Items(unassigned).Select(Id).Order());
        Assert.All(Items(unassigned), c => Assert.Null(Assignee(c)));

        var plain = await Expect(s.GetAsync(List), 200);
        var notFiltered = await Expect(s.GetAsync($"{List}?unassigned=false"), 200);
        Assert.Equal(3, plain.GetProperty("total").GetInt64());
        Assert.Equal(Items(plain).Select(Id), Items(notFiltered).Select(Id));
        Assert.Equal(plain.GetProperty("total").GetInt64(), notFiltered.GetProperty("total").GetInt64());
        // false is "no filter": it combines with assignedTo
        Assert.Equal(Id(assigned), Id(Assert.Single(Items(await Expect(s.GetAsync($"{List}?assignedTo={u1:D}&unassigned=false"), 200)))));

        foreach (var bad in new[]
                 {
                     "assignedTo=abc", $"assignedTo={u1:N}", $"assignedTo={u1.ToString("D").ToUpperInvariant()}", "unassigned=yes", "unassigned=True", "unassigned=1",
                     $"assignedTo={u1:D}&unassigned=true"
                 })
        {
            Assert.Equal("INVALID_REQUEST", await ErrorCode(s.GetAsync($"{List}?{bad}"), 400));
        }
    }

    // ── AC-10 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC10_a_count_of_another_company_or_tenant_assigned_to_the_same_user_is_not_listed_and_its_lines_are_404()
    {
        var s = new CycleCountScenario(factory);
        var u1 = User(s);
        var mine = await s.CreatedAsync(s.Form(assignedTo: u1));
        var otherCompany = Guid.NewGuid();
        var otherTenant = Guid.NewGuid();
        factory.TrackCountTenant(otherTenant);
        Stage(Id(mine), 2, 710000, u1, legalEntity: otherCompany);
        Stage(Id(mine), 2, 720000, u1, tenant: otherTenant);
        Stage(Id(mine), 1, 730000, null, legalEntity: otherCompany);
        var foreign = Counts.Find(Builders<CycleCount>.Filter.Eq(x => x.AssignedTo, u1)).ToList().Where(c => c.Id != Guid.Parse(Id(mine))).ToList();
        Assert.Equal(4, foreign.Count);

        var listed = await Expect(s.GetAsync($"{List}?assignedTo={u1:D}"), 200);
        Assert.Equal(1, listed.GetProperty("total").GetInt64());
        Assert.Equal(Id(mine), Id(Assert.Single(Items(listed))));
        Assert.Empty(Items(await Expect(s.GetAsync($"{List}?unassigned=true"), 200)));
        foreach (var count in foreign)
        {
            Assert.Equal("COUNT_NOT_FOUND", await ErrorCode(s.GetAsync($"{List}/{count.Id:D}/lines"), 404));
            Assert.Equal("COUNT_NOT_FOUND", await ErrorCode(s.GetAsync($"{List}/{count.Id:D}"), 404));
        }
    }

    // ── AC-11 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC11_the_filters_need_only_counts_read_and_nothing_without_it()
    {
        var s = new CycleCountScenario(factory);
        var u1 = User(s);
        var mine = await s.CreatedAsync(s.Form(assignedTo: u1));
        await s.CreatedAsync();

        var sayan = s.TokenFor(u1, Read); // the counter asking for "assigned to me"
        Assert.Equal(Id(mine), Id(Assert.Single(Items(await Expect(s.GetAsync($"{List}?assignedTo={u1:D}", sayan), 200)))));
        Assert.Single(Items(await Expect(s.GetAsync($"{List}?unassigned=true", sayan), 200)));
        Assert.Equal(403, (int)(await s.GetAsync($"{List}?assignedTo={u1:D}", s.TokenFor(u1, Create, CountsRecord, VariancesRead))).StatusCode);
    }
}
