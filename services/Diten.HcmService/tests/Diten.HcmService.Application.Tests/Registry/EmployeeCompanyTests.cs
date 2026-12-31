using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-108 — the company of each row of the list, the filter by it and its choices.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeCompanyTests(HcmReplicaSetFixture mongo)
{
    private const string AllCompanies = "/api/legal-entities";
    private static readonly string[] WithCompanies = [Search, View, Wide, DecisionDesk.LegalEntities];
    private static readonly Guid A = Guid.NewGuid();
    private static readonly Guid B = Guid.NewGuid();
    private static readonly Guid Cancelled = Guid.NewGuid();
    private static readonly Guid Approved = Guid.NewGuid();
    private static readonly Guid Nameless = Guid.NewGuid();
    private static readonly Guid Unused = Guid.NewGuid();
    private static readonly Guid Theirs = Guid.NewGuid();
    private static readonly Guid UnitA = Guid.NewGuid();

    /// <summary>Four rows of A, three of B, one without a company, one of a company whose name is gone, and a cancelled request.</summary>
    private static async Task FillAsync(RegistryWorld world)
    {
        world.Upstream.Returns(AllCompanies, new object[]
        {
            new { legalEntityId = B, displayName = "Beta", legalName = "Beta Resmi", taxId = "gizli-vergi-no" },
            new { legalEntityId = A, displayName = (string?)null, legalName = "Alfa Resmi", taxId = "gizli-vergi-no" },
            new { legalEntityId = Cancelled, displayName = "Gama", legalName = "Gama Resmi", taxId = "gizli-vergi-no" },
            new { legalEntityId = Approved, displayName = "Delta", legalName = "Delta Resmi", taxId = "gizli-vergi-no" },
            new { legalEntityId = Unused, displayName = "Kullanılmayan", legalName = "Kullanılmayan", taxId = "gizli-vergi-no" },
            new { legalEntityId = Theirs, displayName = "Yabancı", legalName = "Yabancı", taxId = "gizli-vergi-no" }
        });
        for (var i = 0; i < 3; i++)
        {
            await world.AddEmployeeAsync($"A-{i}", $"Alfalı{i}", "Kişi", legalEntity: A, unit: i == 0 ? UnitA : null,
                status: i == 1 ? EmploymentStatuses.Pending : EmploymentStatuses.Active);
        }

        await world.AddEmployeeAsync("B-0", "Betalı0", "Kişi", legalEntity: B);
        await world.AddEmployeeAsync("B-1", "Betalı1", "Kişi", legalEntity: B);
        await world.AddDraftAsync("Alfalı", "İstek", legalEntity: A);
        await world.AddDraftAsync("Betalı", "İstek", legalEntity: B, owner: Guid.NewGuid());
        await world.AddDraftAsync("Şirketsiz", "İstek");
        await world.AddEmployeeAsync("N-0", "Adsız", "Şirketli", legalEntity: Nameless);
        await world.AddDraftAsync("İptal", "İstek", EmployeeDraftRequestStatus.Cancelled, legalEntity: Cancelled);
        await world.AddDraftAsync("Onaylı", "İstek", EmployeeDraftRequestStatus.Approved, legalEntity: Approved);
        // The other tenant has a record of a company with the same id, and one of its own.
        var other = Guid.NewGuid();
        await world.AddEmployeeAsync("Y-0", "Yabancı", "Kişi", tenant: other, legalEntity: A);
        await world.AddEmployeeAsync("Y-1", "Yabancı", "Kişi", tenant: other, legalEntity: Theirs);
    }

    private static async Task<HcmResult> ListAsync(RegistryWorld world, string query, string[]? permissions = null)
    {
        var answer = await world.Caller(permissions ?? WithCompanies).GetAsync($"{Employees}?{query}");
        Assert.True(answer.Status == HttpStatusCode.OK, $"{answer.Status}: {answer.Body}");
        return answer;
    }

    private static JsonElement[] Rows(HcmResult answer) => answer.Data.GetProperty("items").EnumerateArray().ToArray();

    private static string Company(JsonElement row)
        => $"{row.GetProperty("legalEntity").GetProperty("state").GetString()}:"
           + (row.GetProperty("legalEntity").TryGetProperty("name", out var name) ? name.GetString() : null);

    private static string[]? Options(HcmResult answer)
        => answer.Data.GetProperty("legalEntityOptions") is { ValueKind: JsonValueKind.Array } options
            ? options.EnumerateArray().Select(option => $"{option.GetProperty("id").GetGuid():D}={option.GetProperty("name").GetString()}").ToArray()
            : null;

    private static (long Total, long Filtered) Counts(HcmResult answer)
        => (answer.Data.GetProperty("total").GetInt64(), answer.Data.GetProperty("filteredTotal").GetInt64());

    [Fact]
    public async Task Every_row_says_its_company_and_the_filter_the_pages_and_the_counts_agree()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_list");
        await FillAsync(world);

        var all = await ListAsync(world, "length=100");
        Assert.Equal((9, 9), Counts(all));
        Assert.Equal(4, Rows(all).Count(row => Company(row) == "ok:Alfa Resmi"));
        Assert.Equal(3, Rows(all).Count(row => Company(row) == "ok:Beta"));
        Assert.Equal("none:", Company(Rows(all).Single(row => row.GetProperty("fullName").GetString() == "Şirketsiz İstek")));
        Assert.Equal("removed:", Company(Rows(all).Single(row => row.GetProperty("fullName").GetString() == "Adsız Şirketli")));

        var one = await ListAsync(world, $"legalEntityId={A:D}&length=100");
        Assert.Equal((9, 4), Counts(one));
        Assert.Equal(4, Rows(one).Length);
        Assert.All(Rows(one), row => Assert.Equal("ok:Alfa Resmi", Company(row)));
        Assert.DoesNotContain("Yabancı", one.Body, StringComparison.Ordinal);

        var both = await ListAsync(world, $"legalEntityId={A:D}&legalEntityId={B:D}&length=100");
        Assert.Equal((9, 7), Counts(both));

        // The filter comes before the page: every page is full and says the same count.
        var paged = new List<string>();
        for (var start = 0; start < 4; start += 2)
        {
            var page = await ListAsync(world, $"legalEntityId={A:D}&start={start}&length=2");
            Assert.Equal((9, 4), Counts(page));
            Assert.Equal(2, Rows(page).Length);
            paged.AddRange(Rows(page).Select(row => row.GetProperty("id").GetString()!));
        }

        Assert.Equal(4, paged.Distinct().Count());
        Assert.Equal((9, 1), Counts(await ListAsync(world, $"legalEntityId={A:D}&organizationUnitId={UnitA:D}&search=Alfal")));
        // The total is that of the view, before the filter: the caller's own two drafts, one of them of this company.
        Assert.Equal((2, 1), Counts(await ListAsync(world, $"legalEntityId={A:D}&view=drafts")));

        // A company of another tenant, and one nobody has, bring no row.
        foreach (var stranger in new[] { Theirs, Guid.NewGuid() })
        {
            Assert.Equal((9, 0), Counts(await ListAsync(world, $"legalEntityId={stranger:D}")));
        }
    }

    [Fact]
    public async Task The_choices_are_the_companies_of_the_whole_list_whatever_is_asked()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_choices");
        await FillAsync(world);
        // Also of the cancelled request, which the list shows when its state is asked for; never of an approved one, of a
        // company without a row or name, or of another tenant.
        string[] expected = [$"{A:D}=Alfa Resmi", $"{B:D}=Beta", $"{Cancelled:D}=Gama"];

        foreach (var query in new[]
                 {
                     "length=100", $"legalEntityId={A:D}", "search=yok-boyle-biri", "status=Active", "status=Cancelled", "view=drafts",
                     "view=approval", "view=startingSoon", $"organizationUnitId={UnitA:D}", "start=8&length=1", $"legalEntityId={Guid.NewGuid():D}"
                 })
        {
            Assert.Equal(expected, Options(await ListAsync(world, query)));
        }
    }

    [Fact]
    public async Task The_names_are_read_once_for_a_request_with_the_callers_token_and_nothing_else_is_taken()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_calls");
        await FillAsync(world);

        var answer = await ListAsync(world, "length=100");

        var asked = Assert.Single(world.Upstream.Requests, request => request.Path.StartsWith(AllCompanies, StringComparison.Ordinal));
        Assert.Equal((AllCompanies, string.Empty), (asked.Path, asked.Query));
        Assert.StartsWith("Bearer ", asked.Authorization, StringComparison.Ordinal);
        Assert.DoesNotContain("gizli-vergi-no", answer.Body, StringComparison.Ordinal);
        Assert.DoesNotContain(Nameless.ToString("D"), answer.Body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("no-permission")]
    [InlineData("refused-there")]
    public async Task Who_may_not_read_the_companies_gets_the_list_without_an_id_and_the_filter_is_refused(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_forbidden");
        await FillAsync(world);
        var permissions = kind == "no-permission" ? [Search, View, Wide] : WithCompanies;
        if (kind == "refused-there")
        {
            world.Upstream.Fails(AllCompanies, 403);
        }

        var answer = await ListAsync(world, "length=100", permissions);

        Assert.Equal((9, 9), Counts(answer));
        Assert.All(Rows(answer), row => Assert.Equal("forbidden:", Company(row)));
        Assert.Null(Options(answer));
        Assert.All(new[] { A, B, Cancelled, Nameless }, id => Assert.DoesNotContain(id.ToString("D"), answer.Body, StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain("mdm.legal-entities", answer.Body, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(kind == "no-permission" ? 0 : 1, world.Upstream.CallsTo(AllCompanies));

        var refused = await world.Caller(permissions).GetAsync($"{Employees}?legalEntityId={A:D}");
        Assert.Equal(HttpStatusCode.Forbidden, refused.Status);
        Assert.DoesNotContain("Alfalı", refused.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("mdm.legal-entities", refused.Body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(503)]
    [InlineData(500)]
    [InlineData(-1)]
    [InlineData(0)]
    public async Task Without_an_answer_the_list_opens_and_there_is_nothing_to_choose(int status)
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_down");
        await FillAsync(world);
        world.Upstream.Fails(AllCompanies, status);

        var answer = await ListAsync(world, "length=100");

        Assert.Equal((9, 9), Counts(answer));
        Assert.All(Rows(answer), row => Assert.Equal("unavailable:", Company(row)));
        Assert.Null(Options(answer));
        // A filter that was set before still filters.
        Assert.Equal((9, 4), Counts(await ListAsync(world, $"legalEntityId={A:D}")));
    }

    [Fact]
    public async Task Without_the_tenant_wide_permission_the_list_is_empty_and_has_no_choices()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_narrow");
        await FillAsync(world);

        var answer = await ListAsync(world, $"legalEntityId={A:D}", [Search, View, DecisionDesk.LegalEntities]);

        Assert.Equal((0, 0), Counts(answer));
        Assert.Null(Options(answer));
        Assert.Equal(0, world.Upstream.CallsTo(AllCompanies));
    }

    [Fact]
    public async Task An_id_that_is_none_is_refused_and_not_left_out()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_bad");

        var refused = await world.Caller(WithCompanies).GetAsync($"{Employees}?legalEntityId=not-an-id");

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
    }

    /// <summary>The profile said the company before; it still does.</summary>
    [Fact]
    public async Task The_profile_names_the_company()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_profile");
        world.Upstream.Returns($"{AllCompanies}/{A:D}", new { legalEntityId = A, displayName = "Alfa" });
        var (employee, _) = await world.AddEmployeeAsync("A-1", "Alfalı", "Kişi", legalEntity: A);

        var profile = await world.Caller(WithCompanies).GetAsync($"{Employees}/{employee.Id:D}");

        Assert.Contains("\"Alfa\"", profile.Body, StringComparison.Ordinal);
    }
}
