using System.Text.Json;
using Diten.MdmService.Application.Features.CompetitorProducts;
using Diten.MdmService.Domain.Entities;
using Xunit;
using static Diten.MdmService.Application.Tests.CompetitorProducts.CompetitorListSeed;

namespace Diten.MdmService.Application.Tests.CompetitorProducts;

/// <summary>
/// WP-MDM-COMP-UI §NE 1 — <c>GET api/mdm/competitor-products</c> learns the server-mode list contract (start / length / search /
/// orderBy / orderDir) on the REAL handler + service over the fixed seed: E2-1 (a page, the totals, every refusal, equal names
/// never drift between pages: the id is always the last key), E2-3 (a filter + the search together: filteredTotal is the
/// filtered count, total the tenant's whole list). The legacy shape is E2-2 (<see cref="CompetitorLegacyListGoldenTests"/>).
/// </summary>
public sealed class CompetitorListContractTests
{
    // the tenant's list before the status filter, proposals left out: 26 active / inactive + 3 merged + 2 rejected
    private const int TenantTotal = 31;
    private const int ActiveOrInactive = 26;

    private static async Task<CompetitorProductHandlers> SeededAsync()
    {
        var h = new CompetitorHarness();
        await SeedAsync(h.Products, CompetitorHarness.Tenant, CompetitorHarness.OtherTenant);
        return new CompetitorProductHandlers(h.Service);
    }

    // ── E2-1 ──

    [Fact]
    public async Task A_contract_page_is_length_rows_with_the_tenant_total_and_the_filtered_total()
    {
        var handlers = await SeededAsync();

        var page = await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 10, OrderBy: "name", OrderDir: "asc"), default);

        Assert.True(page.IsSuccessful, string.Join(";", page.Errors ?? []));
        Assert.Equal(10, page.Data!.Items.Count);
        Assert.Equal(TenantTotal, page.Data.Total);
        Assert.Equal(ActiveOrInactive, page.Data.FilteredTotal);
        Assert.Equal(1, page.Data.Page);
        Assert.Equal(10, page.Data.PageSize);
        Assert.Equal(page.Data.Items.Select(x => x.Name).OrderBy(x => x, StringComparer.CurrentCultureIgnoreCase), page.Data.Items.Select(x => x.Name));
        Assert.DoesNotContain(page.Data.Items, x => x.Id == IdOf(901)); // another tenant's row never

        var third = await handlers.Handle(new ListCompetitorProductsQuery(Start: 20, Length: 10), default);
        Assert.Equal(6, third.Data!.Items.Count);
        Assert.Equal(3, third.Data.Page);
    }

    [Fact]
    public async Task The_contract_answer_keeps_every_legacy_field_in_its_place_and_adds_filteredTotal_last()
    {
        var handlers = await SeededAsync();

        var json = JsonSerializer.Serialize(await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 5), default),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var data = JsonDocument.Parse(json).RootElement.GetProperty("data");

        Assert.Equal(new[] { "items", "total", "page", "pageSize", "filteredTotal" }, data.EnumerateObject().Select(p => p.Name));
    }

    [Theory]
    [InlineData(null, 501, null, null)]
    [InlineData(null, 0, null, null)]
    [InlineData(-1, 10, null, null)]
    [InlineData(0, 10, "x", null)]
    [InlineData(0, 10, "aliases", null)]
    [InlineData(0, 10, "Name", null)]
    [InlineData(0, 10, "name", "up")]
    [InlineData(0, 10, null, "DESC")]
    public async Task A_contract_call_the_list_cannot_honour_is_a_400_with_its_code(int? start, int? length, string? orderBy, string? orderDir)
    {
        var handlers = await SeededAsync();

        var refused = await handlers.Handle(new ListCompetitorProductsQuery(Start: start, Length: length, OrderBy: orderBy, OrderDir: orderDir), default);

        Assert.False(refused.IsSuccessful);
        Assert.Equal(400, refused.StatusCode);
        Assert.Equal(CompetitorErrors.ListQueryInvalid, refused.Errors[0]);
    }

    [Fact]
    public async Task Length_500_is_the_largest_page()
    {
        var handlers = await SeededAsync();

        var all = await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 500, Status: "active,inactive,merged,rejected"), default);

        Assert.True(all.IsSuccessful);
        Assert.Equal(TenantTotal, all.Data!.Items.Count);
        Assert.Equal(TenantTotal, all.Data.FilteredTotal);
        Assert.Equal(500, all.Data.PageSize);
    }

    [Theory]
    [InlineData("asc")]
    [InlineData("desc")]
    public async Task Six_records_with_the_same_name_never_drift_between_pages_the_id_is_the_last_key(string dir)
    {
        var handlers = await SeededAsync();
        var seen = new List<Guid>();

        for (var start = 0; start < 6; start += 2)
        {
            var page = await handlers.Handle(new ListCompetitorProductsQuery(Start: start, Length: 2, Search: "aynı ad", OrderBy: "name", OrderDir: dir), default);
            Assert.True(page.IsSuccessful);
            Assert.Equal(6, page.Data!.FilteredTotal);
            seen.AddRange(page.Data.Items.Select(x => x.Id));
        }

        // stored in DESCENDING id order: only an explicit id key puts them in ascending id order, page after page
        Assert.Equal(Enumerable.Range(101, 6).Select(IdOf), seen);
    }

    [Fact]
    public async Task The_sort_keys_are_name_company_status_and_updatedAt_both_ways()
    {
        var handlers = await SeededAsync();
        async Task<IReadOnlyList<CompetitorProductDto>> All(string by, string dir)
            => (await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 500, OrderBy: by, OrderDir: dir), default)).Data!.Items;

        var byCompany = await All("company", "desc");
        Assert.Equal(byCompany.Select(x => x.Company).OrderByDescending(x => x, StringComparer.CurrentCultureIgnoreCase), byCompany.Select(x => x.Company));
        var byStatus = await All("status", "asc");
        Assert.Equal(byStatus.Select(x => x.Status).OrderBy(x => x, StringComparer.Ordinal), byStatus.Select(x => x.Status));
        var byUpdated = await All("updatedAt", "desc");
        var stamps = byUpdated.Select(x => x.UpdatedAt ?? x.CreatedAt).ToList();
        Assert.Equal(stamps.OrderByDescending(x => x), stamps);
        var byNameDesc = await All("name", "desc");
        Assert.Equal(byNameDesc.Select(x => x.Name).OrderByDescending(x => x, StringComparer.CurrentCultureIgnoreCase), byNameDesc.Select(x => x.Name));
    }

    [Fact]
    public async Task Search_folds_like_q_over_the_name_and_the_aliases_and_wins_when_both_come()
    {
        var handlers = await SeededAsync();

        var dotted = await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 50, Search: "INDAP"), default);
        var alias = await handlers.Handle(new ListCompetitorProductsQuery(Start: 0, Length: 50, Search: "eski"), default);
        var both = await handlers.Handle(new ListCompetitorProductsQuery(Q: "vastarel", Start: 0, Length: 50, Search: "koronex"), default);
        var qOnly = await handlers.Handle(new ListCompetitorProductsQuery(Q: "vastarel", Start: 0, Length: 50), default);

        Assert.Equal("İndap SR", Assert.Single(dotted.Data!.Items).Name);
        Assert.All(alias.Data!.Items, x => Assert.Contains(x.Aliases, a => a.EndsWith(" Eski", StringComparison.Ordinal)));
        Assert.Equal(4, alias.Data.Items.Count);
        Assert.Equal("Koronex 100", Assert.Single(both.Data!.Items).Name);
        Assert.Equal("Vastarel MR", Assert.Single(qOnly.Data!.Items).Name);
    }

    // ── E2-3 ──

    [Fact]
    public async Task A_market_filter_and_the_search_together_filteredTotal_is_the_filtered_count_total_is_not()
    {
        var handlers = await SeededAsync();
        var expected = Records(CompetitorHarness.Tenant, CompetitorHarness.OtherTenant)
            .Where(r => r.TenantId == CompetitorHarness.Tenant && r.Status is CompetitorProductStatuses.Active or CompetitorProductStatuses.Inactive)
            .Where(r => r.CountryPrices.Any(p => p.MarketCode == "TR"))
            .Where(r => r.Aliases.Prepend(r.Name).Any(n => CompetitorNames.Fold(n).Contains("a", StringComparison.Ordinal)))
            .Select(r => r.Id).ToHashSet();

        var first = await handlers.Handle(new ListCompetitorProductsQuery(Market: "TR", Start: 0, Length: 5, Search: "A", OrderBy: "name", OrderDir: "asc"), default);
        var rest = await handlers.Handle(new ListCompetitorProductsQuery(Market: "TR", Start: 5, Length: 500, Search: "A", OrderBy: "name", OrderDir: "asc"), default);

        Assert.True(expected.Count > 5);
        Assert.Equal(expected.Count, first.Data!.FilteredTotal);
        Assert.Equal(expected.Count, rest.Data!.FilteredTotal);
        Assert.Equal(TenantTotal, first.Data.Total);
        Assert.Equal(5, first.Data.Items.Count);
        Assert.Equal(expected.OrderBy(x => x), first.Data.Items.Concat(rest.Data.Items).Select(x => x.Id).OrderBy(x => x));
    }

    [Fact]
    public async Task My_own_proposal_is_listed_with_includeProposed_mine_but_never_counted_in_total()
    {
        var handlers = await SeededAsync();

        var mine = await handlers.Handle(new ListCompetitorProductsQuery(IncludeProposed: "mine", Start: 0, Length: 500), default);

        Assert.Contains(mine.Data!.Items, x => x.Id == IdOf(401));             // u-manager's own proposal
        Assert.DoesNotContain(mine.Data.Items, x => x.Id == IdOf(402));        // another rep's
        Assert.Equal(ActiveOrInactive + 1, mine.Data.FilteredTotal);
        Assert.Equal(TenantTotal, mine.Data.Total);
    }
}
