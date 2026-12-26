using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-14, AC-16, AC-17, AC-62, Ek-2, Ek-9, Ek-10 — the profile and the request summary.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeProfileTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] SensitiveNames = ["dateOfBirth", "personalEmail", "mobilePhone"];

    [Fact]
    public async Task The_sensitive_values_and_their_names_are_only_in_the_answer_of_someone_who_may_see_them()
    {
        await using var world = new RegistryWorld(mongo, "hcm_profile_sensitive");
        var draft = await world.AddDraftAsync("Yapay", "İstek");
        var (employee, _) = await world.AddEmployeeAsync(
            "E-1", "Yapay", "Bir", fromDraft: draft.Id,
            values: new EmployeeSensitiveValues(new DateOnly(1933, 5, 6), "profil.kisisel@example.test", "+90 555 987 65 43"));
        await world.AddHistoryAsync(draft.Id, null, DateTimeOffset.UtcNow.AddHours(-1), changes:
        [
            new EmployeeFieldChange { Field = "DateOfBirth", OldValue = "1933-05-06", NewValue = "1933-05-07" },
            new EmployeeFieldChange { Field = "PersonalEmail", NewValue = "profil.kisisel@example.test" },
            new EmployeeFieldChange { Field = "MobilePhone", OldValue = "+90 555 987 65 43" },
            new EmployeeFieldChange { Field = "LegalFirstName", OldValue = "Eski", NewValue = "Yapay" },
            new EmployeeFieldChange { Field = "PositionId", NewValue = Guid.NewGuid().ToString("D") }
        ]);
        var values = new[] { "1933-05-06", "1933-05-07", "profil.kisisel@example.test", "+90 555 987 65 43" };

        var hidden = world.Caller(WithoutSensitive);
        var profile = await hidden.GetAsync($"{Employees}/{employee.Id:D}");
        var history = await hidden.GetAsync($"{Employees}/{employee.Id:D}/history");
        foreach (var answer in new[] { profile, history })
        {
            Assert.Equal(HttpStatusCode.OK, answer.Status);
            Assert.All(values, value => Assert.DoesNotContain(value, answer.Body, StringComparison.Ordinal));
        }

        Assert.All(SensitiveNames, name => Assert.DoesNotContain(name, profile.Body, StringComparison.OrdinalIgnoreCase));
        Assert.True(profile.Data.GetProperty("sensitiveHidden").GetBoolean());
        var changes = history.Data.GetProperty("items")[0].GetProperty("changes").EnumerateArray().ToArray();
        Assert.Equal(5, changes.Length);
        foreach (var change in changes.Where(change => change.GetProperty("hidden").GetBoolean()))
        {
            Assert.False(change.TryGetProperty("oldValue", out _));
            Assert.False(change.TryGetProperty("newValue", out _));
        }

        Assert.Equal(["DateOfBirth", "MobilePhone", "PersonalEmail"],
            changes.Where(change => change.GetProperty("hidden").GetBoolean()).Select(change => change.GetProperty("field").GetString()!).Order(StringComparer.Ordinal));
        var technical = changes.Single(change => change.GetProperty("field").GetString() == "PositionId");
        Assert.True(technical.GetProperty("reference").GetBoolean());
        Assert.False(technical.TryGetProperty("newValue", out _));
        Assert.Equal(0, world.Opened);

        var shown = world.Caller();
        var full = await shown.GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal("1933-05-06", full.Data.GetProperty("sensitive").GetProperty("dateOfBirth").GetString());
        Assert.Equal("profil.kisisel@example.test", full.Data.GetProperty("sensitive").GetProperty("personalEmail").GetString());
        Assert.Equal("+90 555 987 65 43", full.Data.GetProperty("sensitive").GetProperty("mobilePhone").GetString());
        var fullHistory = (await shown.GetAsync($"{Employees}/{employee.Id:D}/history")).Body;
        Assert.All(values, value => Assert.Contains(value, fullHistory, StringComparison.Ordinal));
    }

    /// <summary>AC-14, the separate run: a value that does not open.</summary>
    [Fact]
    public async Task A_broken_value_stops_only_those_who_would_see_it()
    {
        await using var world = new RegistryWorld(mongo, "hcm_profile_broken");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir");
        await world.SetRawAsync(HcmCollections.Employees, employee.Id, "Protected.PersonalEmail", "bozuk");
        var stored = await world.RawAsync(HcmCollections.Employees, employee.Id);

        var hidden = await world.Caller(WithoutSensitive).GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal(HttpStatusCode.OK, hidden.Status);
        Assert.Equal(0, world.Opened);

        var seen = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal(HttpStatusCode.InternalServerError, seen.Status);
        Assert.Equal(["HCM_PROTECTED_FIELD_UNREADABLE"], seen.Errors);
        Assert.Equal(JsonValueKind.Null, seen.Data.ValueKind);
        Assert.Equal(stored, await world.RawAsync(HcmCollections.Employees, employee.Id));
    }

    /// <summary>AC-16.</summary>
    [Fact]
    public async Task No_id_version_or_tag_is_in_the_profile_and_the_manager_is_up_the_chain()
    {
        await using var world = new RegistryWorld(mongo, "hcm_profile_manager");
        var (top, middle, own) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var (unit, company) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Units, new[] { Unit(unit, "Üretim") });
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(top, "Genel Müdür"), Position(middle, "Müdür", top), Position(own, "Uzman", middle) });
        world.Upstream.Returns($"{FakeUpstream.LegalEntities}{company:D}", new { displayName = "Deneme Şirketi" });
        var (employee, employment) = await world.AddEmployeeAsync("E-1", "Yapay", "Uzman", unit: unit, position: own, legalEntity: company);
        var (manager, _) = await world.AddEmployeeAsync("E-2", "Üstün", "Yönetici", position: top);

        var profile = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");
        var list = await world.Caller().GetAsync(Employees);

        Assert.Equal("Üstün Yönetici", profile.Data.GetProperty("manager").GetProperty("name").GetString());
        Assert.Equal("Üretim", profile.Data.GetProperty("organizationUnit").GetProperty("name").GetString());
        Assert.Equal("Uzman", profile.Data.GetProperty("position").GetProperty("name").GetString());
        Assert.Equal("Deneme Şirketi", profile.Data.GetProperty("legalEntity").GetProperty("name").GetString());
        foreach (var absent in new[]
                 {
                     employee.Id, employee.PersonId, employment.Id, company, unit, own, manager.Id
                 })
        {
            Assert.DoesNotContain(absent.ToString("D"), profile.Body, StringComparison.OrdinalIgnoreCase);
        }

        foreach (var absent in new[] { "\"personId\"", "\"version\"", "\"etag\"", "\"eTag\"", "sensitivityLevel", "nationality", "preferredName" })
        {
            Assert.DoesNotContain(absent, profile.Body, StringComparison.OrdinalIgnoreCase);
        }

        Assert.DoesNotContain("\"etag\"", list.Body, StringComparison.Ordinal);
        Assert.Contains("\"eTag\"", list.Body, StringComparison.Ordinal);

        // Nobody above: said as none. A directory that does not answer is not "none".
        var alone = await world.Caller().GetAsync($"{Employees}/{manager.Id:D}");
        Assert.Equal("none", alone.Data.GetProperty("manager").GetProperty("state").GetString());
        // A loop of empty positions ends the chain.
        var (first, second) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(own, "Uzman", first), Position(first, "Bir", second), Position(second, "İki", first) });
        var looped = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal("none", looped.Data.GetProperty("manager").GetProperty("state").GetString());
        world.Upstream.Fails(FakeUpstream.Positions, 503);
        var down = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal("unavailable", down.Data.GetProperty("manager").GetProperty("state").GetString());
    }

    /// <summary>AC-17.</summary>
    [Fact]
    public async Task Older_employees_are_listed_and_opened_and_an_older_active_employment_makes_a_manager()
    {
        await using var world = new RegistryWorld(mongo, "hcm_profile_older");
        var (boss, own) = (Guid.NewGuid(), Guid.NewGuid());
        world.Upstream.Returns(FakeUpstream.Positions, new[] { Position(boss, "Müdür"), Position(own, "Uzman", boss) });
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Uzman", position: own);
        var (with, without) = (Guid.NewGuid(), Guid.NewGuid());
        foreach (var (id, number) in new[] { (with, "E-ESKI-1"), (without, "E-ESKI-2") })
        {
            await world.InsertRawAsync(HcmCollections.Employees, new BsonDocument
            {
                { "_id", id.ToString("D") }, { "TenantId", world.Tenant.ToString("D") }, { "PersonId", Guid.NewGuid().ToString("D") },
                { "EmployeeNumber", number }, { "LegalFirstName", "Eski" }, { "LegalLastName", number }, { "EmployeeStatus", "active" },
                { "Version", 1 }, { "IsDeleted", false }
            });
        }

        // No open mark at all.
        await world.InsertRawAsync(HcmCollections.EmploymentRecords, new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") }, { "TenantId", world.Tenant.ToString("D") }, { "EmployeeId", with.ToString("D") },
            { "PositionId", boss.ToString("D") }, { "EmploymentStatus", "active" }, { "Version", 1 }, { "IsDeleted", false }
        });

        var list = await world.Caller().GetAsync(Employees);
        Assert.Equal(3, list.Data.GetProperty("total").GetInt64());
        // The older word for an active employment is the same state in the list.
        var older = list.Data.GetProperty("items").EnumerateArray().Single(row => row.GetProperty("employeeNumber").GetString() == "E-ESKI-1");
        Assert.Equal("Active", older.GetProperty("status").GetString());
        foreach (var id in new[] { with, without })
        {
            var opened = await world.Caller().GetAsync($"{Employees}/{id:D}");
            Assert.Equal(HttpStatusCode.OK, opened.Status);
            Assert.Equal(id == with ? "Active" : string.Empty, opened.Data.GetProperty("status").GetString());
            Assert.Equal(JsonValueKind.Null, opened.Data.GetProperty("contractEndDate").ValueKind);
        }

        var managed = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");
        Assert.Equal("Eski E-ESKI-1", managed.Data.GetProperty("manager").GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("active", false, true)]
    [InlineData("leave", false, true)]
    [InlineData("suspended", false, true)]
    [InlineData("draft", false, false)]
    [InlineData("terminated", false, false)]
    [InlineData("Unknown", false, false)]
    [InlineData("Pending", true, true)]
    [InlineData("Active", true, true)]
    [InlineData("Cancelled", false, false)]
    public async Task The_database_and_memory_forms_of_a_current_employment_agree(string status, bool open, bool current)
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_forms");
        var record = new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") }, { "TenantId", world.Tenant.ToString("D") }, { "EmployeeId", Guid.NewGuid().ToString("D") },
            { "EmploymentStatus", status }, { "Version", 1 }, { "IsDeleted", false }
        };
        if (open)
        {
            record.Add("IsOpen", true);
        }

        await world.InsertRawAsync(HcmCollections.EmploymentRecords, record);
        _ = world.Service.CreateClient();

        var found = await world.Db.GetCollection<EmploymentRecord>(HcmCollections.EmploymentRecords).Find(OpenEmployment.Filter()).AnyAsync();

        Assert.Equal(current, found);
        Assert.Equal(current, EmploymentStatuses.IsCurrentlyOpen(open, status));
    }

    /// <summary>AC-62.</summary>
    [Theory]
    [InlineData(EmployeeDraftRequestStatus.Draft)]
    [InlineData(EmployeeDraftRequestStatus.PendingApproval)]
    [InlineData(EmployeeDraftRequestStatus.Cancelled)]
    public async Task The_summary_and_history_of_a_request_hide_the_sensitive_values(EmployeeDraftRequestStatus status)
    {
        await using var world = new RegistryWorld(mongo, "hcm_summary");
        var owner = Guid.NewGuid();
        world.Upstream.Returns(FakeUpstream.Names, null!);
        world.Upstream.Answers[FakeUpstream.Names] = (200, $"[{{\"id\":\"{owner:D}\",\"displayName\":\"Taslak Sahibi\"}}]");
        var draft = await world.AddDraftAsync("Yapay", "İstek", status, owner: owner);
        await world.AddHistoryAsync(draft.Id, null, DateTimeOffset.UtcNow, actor: owner, changes:
            [new EmployeeFieldChange { Field = "DateOfBirth", OldValue = "1971-07-07", NewValue = "1971-07-08" }]);
        var values = new[] { "1971-07-07", "1971-07-08", "taslak.gizli@example.test", "+90 555 444 55 66" };

        var hidden = world.Caller(WithoutSensitive);
        var summary = await hidden.GetAsync($"{Employees}/drafts/{draft.Id:D}/summary");
        var history = await hidden.GetAsync($"{Employees}/drafts/{draft.Id:D}/history");
        foreach (var answer in new[] { summary, history })
        {
            Assert.Equal(HttpStatusCode.OK, answer.Status);
            Assert.All(values, value => Assert.DoesNotContain(value, answer.Body, StringComparison.Ordinal));
        }

        Assert.All(SensitiveNames, name => Assert.DoesNotContain(name, summary.Body, StringComparison.OrdinalIgnoreCase));
        var change = history.Data.GetProperty("items")[0].GetProperty("changes")[0];
        Assert.True(change.GetProperty("hidden").GetBoolean());
        Assert.False(change.TryGetProperty("oldValue", out _));
        Assert.False(change.TryGetProperty("newValue", out _));
        Assert.Equal(0, world.Opened);
        Assert.Equal("Taslak Sahibi", summary.Data.GetProperty("owner").GetProperty("name").GetString());
        Assert.Equal(status.ToString(), summary.Data.GetProperty("requestStatus").GetString());

        var shown = world.Caller();
        Assert.Contains("1971-07-08", (await shown.GetAsync($"{Employees}/drafts/{draft.Id:D}/summary")).Body, StringComparison.Ordinal);
        Assert.Contains("1971-07-07", (await shown.GetAsync($"{Employees}/drafts/{draft.Id:D}/history")).Body, StringComparison.Ordinal);

        Assert.Equal(HttpStatusCode.Forbidden, (await world.Caller(Search, View, Wide).GetAsync($"{Employees}/drafts/{draft.Id:D}/history")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await world.Caller(View, History).GetAsync($"{Employees}/drafts/{draft.Id:D}/history")).Status);
    }

    [Fact]
    public async Task A_request_without_an_owner_is_nobodys()
    {
        await using var world = new RegistryWorld(mongo, "hcm_summary_ownerless");
        var id = Guid.NewGuid();
        await world.InsertRawAsync(HcmCollections.DraftSessions, new BsonDocument
        {
            { "_id", id.ToString("D") }, { "TenantId", world.Tenant.ToString("D") }, { "Version", 1 }, { "IsDeleted", false }
        });

        Assert.Equal(HttpStatusCode.NotFound, (await world.Caller().GetAsync($"{Employees}/drafts/{id:D}/summary")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await world.Caller().GetAsync($"{Employees}/drafts/{id:D}/history")).Status);
        Assert.Equal(0, (await world.Caller().GetAsync(Employees)).Data.GetProperty("total").GetInt64());
    }

    /// <summary>Ek-10.</summary>
    [Fact]
    public async Task The_summary_carries_the_same_version_tag_as_the_owners_reading()
    {
        await using var world = new RegistryWorld(mongo, "hcm_summary_tag");
        var owner = world.Service.Caller(world.Tenant, world.User, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await owner.OpenAsync();
        var reader = world.Service.Caller(world.Tenant, Guid.NewGuid(), View, Sensitive, Wide);
        async Task<(string Owner, string Summary)> TagsAsync()
            => ((await owner.GetAsync(HcmDrafts.PathOf(id))).Data.GetProperty("eTag").GetString()!,
                (await reader.GetAsync($"{Employees}/drafts/{id:D}/summary")).Data.GetProperty("eTag").GetString()!);

        var before = await TagsAsync();
        Assert.Equal(before.Owner, before.Summary);
        var drawn = (await reader.GetAsync($"{Employees}/drafts/{id:D}/summary")).Data;
        Assert.DoesNotContain(drawn.EnumerateObject(), property => property.Name is "version" or "etag" or "personId" or "id");
        var patched = await owner.PatchAsync(id, etag, new { idempotencyKey = "p", legalFirstName = "Yapay", personalEmail = "s@example.test" });
        Assert.Equal(HttpStatusCode.OK, patched.Status);
        var after = await TagsAsync();
        Assert.Equal(after.Owner, after.Summary);
        Assert.NotEqual(before.Summary, after.Summary);

        await world.SetRawAsync(HcmCollections.DraftSessions, id, "Protected.PersonalEmail", "bozuk");
        var broken = await reader.GetAsync($"{Employees}/drafts/{id:D}/summary");
        Assert.Equal(HttpStatusCode.InternalServerError, broken.Status);
        Assert.Equal(["eTag", "requestStatus"], broken.Data.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
        Assert.Equal(after.Summary, broken.Data.GetProperty("eTag").GetString());
    }

    /// <summary>Ek-9.</summary>
    [Theory]
    [InlineData(200, "ok")]
    [InlineData(403, "forbidden")]
    [InlineData(404, "notFound")]
    [InlineData(503, "unavailable")]
    [InlineData(401, "unavailable")]
    [InlineData(500, "unavailable")]
    [InlineData(502, "unavailable")]
    [InlineData(-1, "unavailable")]
    [InlineData(0, "unavailable")]
    public async Task Only_the_name_of_the_company_is_taken_and_the_page_opens_whatever_it_answers(int status, string state)
    {
        await using var world = new RegistryWorld(mongo, "hcm_company");
        var company = Guid.NewGuid();
        var path = $"{FakeUpstream.LegalEntities}{company:D}";
        if (status == 200)
        {
            world.Upstream.Returns(path, new { legalEntityId = company, displayName = "Görünen Ad", legalName = "Yasal Ad", taxId = "VERGI-1", registrationNumber = "SICIL-1" });
        }
        else
        {
            world.Upstream.Answers[path] = (status, "{}");
        }

        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir", legalEntity: company);
        var draft = await world.AddDraftAsync("Yapay", "İstek", legalEntity: company);

        foreach (var address in new[] { $"{Employees}/{employee.Id:D}", $"{Employees}/drafts/{draft.Id:D}/summary" })
        {
            var answer = await world.Caller().GetAsync(address);
            Assert.Equal(HttpStatusCode.OK, answer.Status);
            var legalEntity = answer.Data.GetProperty("legalEntity");
            Assert.Equal(state, legalEntity.GetProperty("state").GetString());
            if (status == 200)
            {
                Assert.Equal("Görünen Ad", legalEntity.GetProperty("name").GetString());
            }

            foreach (var absent in new[] { company.ToString("D"), "VERGI-1", "SICIL-1", "taxId", "registrationNumber", "Yasal Ad" })
            {
                Assert.DoesNotContain(absent, answer.Body, StringComparison.OrdinalIgnoreCase);
            }
        }

        Assert.All(world.Upstream.Requests.Where(request => request.Path == path),
            request => Assert.StartsWith("Bearer ", request.Authorization, StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_legal_name_stands_in_for_an_empty_display_name()
    {
        await using var world = new RegistryWorld(mongo, "hcm_company_legal");
        var company = Guid.NewGuid();
        world.Upstream.Returns($"{FakeUpstream.LegalEntities}{company:D}", new { displayName = " ", legalName = "Yasal Ad" });
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir", legalEntity: company);

        var profile = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}");

        Assert.Equal("Yasal Ad", profile.Data.GetProperty("legalEntity").GetProperty("name").GetString());
    }

    /// <summary>Ek-2.</summary>
    [Theory]
    [InlineData(200)]
    [InlineData(500)]
    [InlineData(0)]
    public async Task The_searched_name_and_the_addresses_of_the_services_are_not_in_the_log(int status)
    {
        await using var world = new RegistryWorld(mongo, "hcm_log");
        await world.AddEmployeeAsync("E-1", "Yapayad", "Yapaysoyad");
        var draft = await world.AddDraftAsync("Yapayad", "Yapaysoyad");
        foreach (var path in new[] { FakeUpstream.Units, FakeUpstream.Positions, FakeUpstream.Names })
        {
            if (status == 200)
            {
                continue;
            }

            world.Upstream.Answers[path] = (status, "{}");
        }

        await world.Caller().GetAsync($"{Employees}?search=Yapayad");
        await world.Caller().GetAsync($"{Employees}/drafts/{draft.Id:D}/summary");

        foreach (var absent in new[] { "Yapayad", "Yapaysoyad", "upstream-secret-address", "auth.invalid" })
        {
            Assert.DoesNotContain(absent, world.Service.Logs.Text, StringComparison.Ordinal);
        }
    }
}
