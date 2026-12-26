using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-12, Ek-1, Ek-4, Ek-5, Ek-8 — the one list of employees and open requests.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeListTests(HcmReplicaSetFixture mongo)
{
    private static readonly Guid UnitA = Guid.NewGuid();
    private static readonly Guid UnitB = Guid.NewGuid();

    [Fact]
    public async Task Views_filters_search_sorting_and_pages_cover_both_sources_without_a_gap_or_a_repeat()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list");
        var other = Guid.NewGuid();
        var statuses = new[] { EmploymentStatuses.Active, EmploymentStatuses.Pending, EmploymentStatuses.Cancelled };
        for (var index = 0; index < 18; index++)
        {
            await world.AddEmployeeAsync(
                $"E-{index:D2}",
                index % 3 == 0 ? "Aynı" : $"Ad{index:D2}",
                "Soyad",
                unit: index % 2 == 0 ? UnitA : UnitB,
                start: new DateOnly(2026, 1 + index % 4, 1),
                status: statuses[index % 3]);
        }

        var returning = await world.AddEmployeeAsync("E-90", "Dönen", "Kişi", status: EmploymentStatuses.Cancelled);
        for (var index = 0; index < 4; index++)
        {
            await world.AddDraftAsync($"Taslak{index}", "Soyad", unit: UnitA);
        }

        var again = await world.AddDraftAsync("Dönen", "Kişi");
        await world.AddDraftAsync("Başkası", "Taslağı", owner: other);
        await world.AddDraftAsync("Bekleyen", "Bana", EmployeeDraftRequestStatus.PendingApproval, owner: other, candidates: [world.User]);
        await world.AddDraftAsync("Bekleyen", "Kendi", EmployeeDraftRequestStatus.PendingApproval, candidates: [world.User]);
        await world.AddDraftAsync("Gönderiliyor", "Soyad", EmployeeDraftRequestStatus.Submitting, owner: other, candidates: [world.User]);
        await world.AddDraftAsync("İptal", "Edilmiş", EmployeeDraftRequestStatus.Cancelled, owner: other);
        await world.AddDraftAsync("Onaylanmış", "Soyad", EmployeeDraftRequestStatus.Approved, owner: other);
        var caller = world.Caller();

        // 19 employees, 9 requests that are neither approved nor cancelled.
        var all = await RowsAsync(caller, "length=100");
        Assert.Equal(28, all.Rows.Count);
        Assert.Equal(28, all.Total);
        Assert.Equal(28, all.Filtered);
        Assert.DoesNotContain(all.Rows, row => row.Name is "Onaylanmış Soyad" or "İptal Edilmiş");
        Assert.Equal(2, all.Rows.Count(row => row.Name == "Dönen Kişi"));

        var mine = await RowsAsync(caller, "view=drafts&length=100");
        Assert.Equal(5, mine.Rows.Count);
        Assert.All(mine.Rows, row => Assert.Equal("Draft", row.Status));

        // MOD-0251 DL-3: a row says only whether it is the caller's own draft, never whose it is.
        var body = (await caller.GetAsync($"{Employees}?length=100")).Data.GetProperty("items").EnumerateArray().ToArray();
        var own = body.Where(row => row.GetProperty("isOwnDraft").GetBoolean()).Select(row => row.GetProperty("id").GetGuid().ToString("D"));
        Assert.Equal(mine.Rows.Select(row => row.Id.ToString()).Order(), own.Order());
        Assert.Contains(body, row => row.GetProperty("fullName").GetString() == "Başkası Taslağı" && !row.GetProperty("isOwnDraft").GetBoolean());
        Assert.DoesNotContain(other.ToString("D"), (await caller.GetAsync($"{Employees}?length=100")).Body, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(["Bekleyen Bana"], (await RowsAsync(caller, "view=approval&length=100")).Rows.Select(row => row.Name));
        var soon = await RowsAsync(caller, "view=startingSoon&length=100");
        Assert.Equal(6, soon.Rows.Count);
        Assert.All(soon.Rows, row => Assert.Equal("PendingStart", row.Status));

        var unit = await RowsAsync(caller, $"organizationUnitId={UnitB:D}&length=100");
        Assert.Equal(9, unit.Rows.Count);
        Assert.Equal(28, unit.Total);
        Assert.Equal(9, unit.Filtered);

        var cancelled = await RowsAsync(caller, "status=Cancelled&length=100");
        Assert.Equal(8, cancelled.Rows.Count);
        Assert.Contains(cancelled.Rows, row => row.Name == "İptal Edilmiş" && row.Kind == "request");
        Assert.Equal(29, cancelled.Total);
        Assert.True(cancelled.Filtered <= cancelled.Total);
        var both = await RowsAsync(caller, "status=Draft&status=PendingApproval&length=100");
        Assert.Equal(9, both.Rows.Count);

        var search = await RowsAsync(caller, "search=E-0&length=100");
        Assert.Equal(10, search.Rows.Count);
        Assert.Equal(28, search.Total);
        Assert.Equal(10, search.Filtered);

        foreach (var key in new[] { "fullName", "employeeNumber", "startDate", "status" })
        {
            foreach (var direction in new[] { "asc", "desc" })
            {
                var paged = new List<Row>();
                for (var start = 0; start < 28; start += 7)
                {
                    paged.AddRange((await RowsAsync(caller, $"orderBy={key}&orderDir={direction}&start={start}&length=7")).Rows);
                }

                Assert.Equal(28, paged.Count);
                Assert.Equal(28, paged.Select(row => row.Id).Distinct().Count());
                var second = await RowsAsync(caller, $"orderBy={key}&orderDir={direction}&start=7&length=7");
                Assert.Equal(paged.Skip(7).Take(7).Select(row => row.Id), second.Rows.Select(row => row.Id));
                Assert.Equal(28, second.Total);
            }
        }

        var numbers = (await RowsAsync(caller, "orderBy=employeeNumber&orderDir=desc&length=3")).Rows.Select(row => row.Number);
        Assert.Equal(["E-90", "E-17", "E-16"], numbers);
    }

    [Theory]
    [InlineData(EmployeeRegistryOrder.FullName)]
    [InlineData(EmployeeRegistryOrder.EmployeeNumber)]
    [InlineData(EmployeeRegistryOrder.StartDate)]
    [InlineData(EmployeeRegistryOrder.Status)]
    public void Every_sort_ends_with_the_id(EmployeeRegistryOrder order)
    {
        foreach (var descending in new[] { false, true })
        {
            var sort = EmployeeRegistryPipeline.Sort(order, descending);
            Assert.Equal("_id", sort.GetElement(sort.ElementCount - 1).Name);
            Assert.Equal(descending ? -1 : 1, sort.GetElement(sort.ElementCount - 1).Value.AsInt32);
        }
    }

    [Theory]
    [InlineData("length=0")]
    [InlineData("length=101")]
    [InlineData("start=-1")]
    [InlineData("orderBy=dateOfBirth")]
    [InlineData("orderBy=personalEmail")]
    [InlineData("orderBy=mobilePhone")]
    [InlineData("orderBy=organizationUnit")]
    [InlineData("orderDir=up")]
    [InlineData("status=active")]
    [InlineData("view=mine")]
    public async Task A_request_outside_the_closed_lists_is_400(string query)
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_refused");

        Assert.Equal(HttpStatusCode.BadRequest, (await world.Caller().GetAsync($"{Employees}?{query}")).Status);
    }

    [Fact]
    public async Task A_search_longer_than_100_characters_is_400()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_long");

        Assert.Equal(HttpStatusCode.BadRequest, (await world.Caller().GetAsync($"{Employees}?search={new string('a', 101)}")).Status);
        Assert.Equal(HttpStatusCode.OK, (await world.Caller().GetAsync($"{Employees}?search={new string('a', 100)}")).Status);
    }

    /// <summary>Ek-4.</summary>
    [Fact]
    public async Task The_four_forms_of_i_are_one_letter_and_a_pattern_is_searched_as_text()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_search");
        await world.AddEmployeeAsync("E-1", "Deniz", "Işık");
        await world.AddEmployeeAsync("E-2", "Başka", "Kişi");
        var caller = world.Caller();

        foreach (var word in new[] { "ışık", "IŞIK", "Işık", "işik", "deniz IŞ" })
        {
            var found = await RowsAsync(caller, $"search={Uri.EscapeDataString(word)}");
            Assert.True(found.Rows.Count == 1 && found.Rows[0].Number == "E-1", $"{word}: {found.Rows.Count}");
        }

        Assert.Empty((await RowsAsync(caller, $"search={Uri.EscapeDataString(".*")}")).Rows);
        Assert.Empty((await RowsAsync(caller, $"search={Uri.EscapeDataString("(")}")).Rows);
    }

    /// <summary>Ek-1.</summary>
    [Fact]
    public async Task Records_of_another_tenant_never_show_count_or_manage()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_tenant");
        var stranger = Guid.NewGuid();
        var (boss, own, bossSeat) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(bossSeat, "Müdür"), Position(own, "Uzman", bossSeat) });

        // A's employee without an employment in A, and an empty position above A's employee.
        await world.InsertRawAsync(HcmCollections.Employees, new BsonDocument
        {
            { "_id", boss.ToString("D") }, { "TenantId", world.Tenant.ToString("D") }, { "PersonId", Guid.NewGuid().ToString("D") },
            { "EmployeeNumber", "E-BOS" }, { "LegalFirstName", "Boş" }, { "LegalLastName", "İstihdam" }, { "Version", 1 }, { "IsDeleted", false }
        });
        var (mine, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bizim", position: own);
        var (helper, _) = await world.AddEmployeeAsync("E-2", "Yapay", "Yardımcı");

        // B: the same number, unit and owner; its employments carry A's ids.
        await world.AddEmployeeAsync("E-1", "Yabancı", "Bir", tenant: stranger);
        await world.AddDraftAsync("Yabancı", "Taslak", tenant: stranger);
        await RawEmploymentAsync(world, stranger, boss, Guid.NewGuid());
        await RawEmploymentAsync(world, stranger, helper.Id, bossSeat);
        var caller = world.Caller();

        var list = await RowsAsync(caller, "length=100");
        Assert.Equal(3, list.Total);
        Assert.DoesNotContain(list.Rows, row => row.Name.StartsWith("Yabancı", StringComparison.Ordinal));
        Assert.Equal(string.Empty, list.Rows.Single(row => row.Number == "E-BOS").Status);
        Assert.Equal("none", list.Rows.Single(row => row.Id == mine.Id.ToString("D")).Manager.State);
        var profile = await caller.GetAsync($"{Employees}/{mine.Id:D}");
        Assert.Equal("none", profile.Data.GetProperty("manager").GetProperty("state").GetString());

        var foreign = await world.Caller().GetAsync(Employees);
        Assert.DoesNotContain("Yabancı", foreign.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_records_of_another_tenant_cannot_be_opened()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_tenant_open");
        var stranger = Guid.NewGuid();
        var (foreign, _) = await world.AddEmployeeAsync("E-1", "Yabancı", "Bir", tenant: stranger);
        var draft = await world.AddDraftAsync("Yabancı", "Taslak", tenant: stranger);
        await world.AddHistoryAsync(draft.Id, foreign.Id, DateTimeOffset.UtcNow, tenant: stranger);
        var caller = world.Caller();

        foreach (var address in new[]
                 {
                     $"{Employees}/{foreign.Id:D}", $"{Employees}/{foreign.Id:D}/history",
                     $"{Employees}/drafts/{draft.Id:D}/summary", $"{Employees}/drafts/{draft.Id:D}/history"
                 })
        {
            var answer = await caller.GetAsync(address);
            Assert.True(answer.Status == HttpStatusCode.NotFound, $"{address}: {answer.Status}");
        }
    }

    /// <summary>Ek-5.</summary>
    [Fact]
    public async Task One_read_of_each_directory_serves_a_page_and_a_refusal_is_told_apart_from_an_outage()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_directory");
        var (unit, seat) = (Guid.NewGuid(), Guid.NewGuid());
        for (var index = 0; index < 5; index++)
        {
            await world.AddEmployeeAsync($"E-{index}", "Yapay", $"{index}", unit: unit, position: index == 0 ? seat : null);
        }

        world.Upstream.Returns(FakeUpstream.Units, new[] { Unit(unit, "Üretim") });
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(seat, "Silinmiş", archived: true) });
        var caller = world.Caller();

        var named = await caller.GetAsync(Employees);
        Assert.Equal("Üretim", named.Data.GetProperty("items")[0].GetProperty("organizationUnit").GetProperty("name").GetString());
        Assert.Equal(1, world.Upstream.CallsTo(FakeUpstream.Units));
        Assert.Equal(1, world.Upstream.CallsTo(FakeUpstream.Positions));
        Assert.StartsWith("Bearer ", world.Upstream.Requests.First().Authorization, StringComparison.Ordinal);
        var rows = named.Data.GetProperty("items").EnumerateArray().ToArray();
        Assert.All(rows, row => Assert.Equal("removed", row.GetProperty("position").GetProperty("state").GetString()));

        world.Upstream.Fails(FakeUpstream.Units, 403);
        world.Upstream.Fails(FakeUpstream.Positions, 503);
        var refused = await caller.GetAsync(Employees);
        Assert.Equal("forbidden", refused.Data.GetProperty("directory").GetProperty("organizationUnits").GetString());
        Assert.Equal("unavailable", refused.Data.GetProperty("directory").GetProperty("positions").GetString());
        Assert.Equal(5, refused.Data.GetProperty("items").GetArrayLength());
        Assert.Equal("forbidden", refused.Data.GetProperty("items")[0].GetProperty("organizationUnit").GetProperty("state").GetString());
        Assert.Equal("unavailable", refused.Data.GetProperty("items")[0].GetProperty("manager").GetProperty("state").GetString());

        world.Upstream.TimesOut(FakeUpstream.Units);
        world.Upstream.Answers[FakeUpstream.Positions] = (200, "not json");
        var down = await caller.GetAsync(Employees);
        Assert.Equal("unavailable", down.Data.GetProperty("directory").GetProperty("organizationUnits").GetString());
        Assert.Equal("unavailable", down.Data.GetProperty("directory").GetProperty("positions").GetString());
    }

    /// <summary>Ek-8 — the list never opens a sensitive value, for anyone.</summary>
    [Fact]
    public async Task The_list_neither_opens_nor_names_nor_searches_the_sensitive_fields()
    {
        await using var world = new RegistryWorld(mongo, "hcm_list_sensitive");
        var values = new EmployeeSensitiveValues(new DateOnly(1933, 5, 6), "arama.kisisel@example.test", "+90 555 987 65 43");
        await world.AddEmployeeAsync("E-1", "Yapay", "Bir", values: values);
        var (broken, _) = await world.AddEmployeeAsync("E-2", "Yapay", "İki");
        await world.SetRawAsync(HcmCollections.Employees, broken.Id, "Protected.DateOfBirth", "bozuk");
        var draft = await world.AddDraftAsync("Yapay", "Taslak");

        foreach (var permissions in new[] { Everything, WithoutSensitive })
        {
            var answer = await world.Caller(permissions).GetAsync(Employees);
            Assert.Equal(HttpStatusCode.OK, answer.Status);
            Assert.Equal(3, answer.Data.GetProperty("items").GetArrayLength());
            foreach (var absent in new[]
                     {
                         "1933-05-06", "arama.kisisel@example.test", "+90 555 987 65 43", "taslak.gizli@example.test", "1971-07-08",
                         "dateOfBirth", "personalEmail", "mobilePhone", "phone", "sensitive"
                     })
            {
                Assert.DoesNotContain(absent, answer.Body, StringComparison.OrdinalIgnoreCase);
            }
        }

        foreach (var word in new[] { "arama.kisisel@example.test", "+90 555 987 65 43", "1933-05-06" })
        {
            Assert.Empty((await RowsAsync(world.Caller(), $"search={Uri.EscapeDataString(word)}")).Rows);
        }

        Assert.Equal(0, world.Opened);
    }

    private static Task RawEmploymentAsync(RegistryWorld world, Guid tenant, Guid employee, Guid position)
        => world.InsertRawAsync(HcmCollections.EmploymentRecords, new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") }, { "TenantId", tenant.ToString("D") }, { "EmployeeId", employee.ToString("D") },
            { "PositionId", position.ToString("D") }, { "OrganizationUnitId", Guid.NewGuid().ToString("D") },
            { "EmploymentStatus", "Active" }, { "IsOpen", true }, { "Version", 1 }, { "IsDeleted", false }
        });

    private static async Task<(List<Row> Rows, long Total, long Filtered)> RowsAsync(HcmCaller caller, string query)
    {
        var answer = await caller.GetAsync($"{Employees}?{query}");
        Assert.True(answer.Status == HttpStatusCode.OK, answer.Body);
        var rows = answer.Data.GetProperty("items").EnumerateArray()
            .Select(item => new Row(
                item.GetProperty("id").GetString()!,
                item.GetProperty("kind").GetString()!,
                item.GetProperty("employeeNumber").GetString()!,
                item.GetProperty("fullName").GetString()!,
                item.GetProperty("status").GetString()!,
                (item.GetProperty("manager").GetProperty("state").GetString()!, item.GetProperty("manager").TryGetProperty("name", out var name) ? name.GetString() : null)))
            .ToList();
        return (rows, answer.Data.GetProperty("total").GetInt64(), answer.Data.GetProperty("filteredTotal").GetInt64());
    }

    private sealed record Row(string Id, string Kind, string Number, string Name, string Status, (string State, string? Name) Manager);
}
