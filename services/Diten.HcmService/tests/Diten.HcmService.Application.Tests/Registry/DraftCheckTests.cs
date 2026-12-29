using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-18, AC-21, AC-68, Ek-1 and Ek-4 — what the check of a saved draft answers.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftCheckTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, Wide];
    private static readonly Guid Company = Guid.NewGuid();
    private static readonly Guid Unit = Guid.NewGuid();
    private static readonly Guid Position = Guid.NewGuid();
    private static readonly DateOnly Born = new(1971, 7, 8);

    private static void Arrange(RegistryWorld world, Guid? company = null, string zone = "Europe/Istanbul")
    {
        var id = company ?? Company;
        world.Upstream.Returns($"/api/legal-entities/{id:D}/lookup-validation", new { legalEntityId = id, referenceable = true });
        world.Upstream.Returns(FakeUpstream.TimeZoneOf(world.Tenant) + $"?legalEntityId={id:D}",
            new { tenantId = world.Tenant, legalEntityId = id, timeZoneId = zone, source = "legal-entity" });
        world.Upstream.Returns(FakeUpstream.Units, new[]
        {
            new { id = Unit, name = "Birim", legalEntityId = Company, isArchived = false, status = "Active" }
        });
        world.Upstream.Returns(FakeUpstream.Positions, new[]
        {
            new { id = Position, name = "Pozisyon", organizationUnitId = Unit, isArchived = false, status = "Active" }
        });
    }

    private static Task<EmployeeDraftSession> DraftAsync(RegistryWorld world, string first = "Yapay", string last = "Aday")
        => world.AddDraftAsync(first, last, unit: Unit, position: Position, legalEntity: Company, start: new DateOnly(2027, 3, 1));

    private static async Task<HcmResult> SaveAsync(RegistryWorld world, Guid draftId, string eTag, object body)
    {
        var saved = await world.Caller(Owner).PatchAsync(draftId, eTag, body);
        Assert.True(saved.Status == HttpStatusCode.OK, $"{saved.Status}: {saved.Body}");
        return saved;
    }

    private static async Task<HcmResult> CheckAsync(RegistryWorld world, Guid draftId)
    {
        var result = await world.Caller(Owner).SendAsync(HttpMethod.Get, $"{HcmDrafts.PathOf(draftId)}/check");
        Assert.True(result.Status == HttpStatusCode.OK, $"{result.Status}: {result.Body}");
        return result;
    }

    private static bool Ready(HcmResult result) => result.Data.GetProperty("ready").GetBoolean();

    private static JsonElement[] Items(HcmResult result, string name) => result.Data.GetProperty(name).EnumerateArray().ToArray();

    private static string[] Errors(HcmResult result)
        => Items(result, "errors").Select(e => $"{e.GetProperty("field").GetString()}:{e.GetProperty("reason").GetString()}").ToArray();

    private static string Search(HcmResult result) => result.Data.GetProperty("search").GetProperty("state").GetString()!;

    private static string Decision(HcmResult result) => result.Data.GetProperty("decision").GetProperty("state").GetString()!;

    private static string[] Dependencies(HcmResult result)
        => Items(result, "dependencies").Select(d => $"{d.GetProperty("name").GetString()}:{d.GetProperty("state").GetString()}").ToArray();

    [Fact]
    public async Task A_complete_draft_is_ready_and_checking_writes_nothing()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_ready");
        Arrange(world);
        var draft = await DraftAsync(world);
        var before = await world.RawAsync(HcmCollections.DraftSessions, draft.Id);
        var history = await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant);

        var result = await CheckAsync(world, draft.Id);

        Assert.True(Ready(result), result.Body);
        Assert.Equal("none", Decision(result));
        Assert.Equal("ok", Search(result));
        Assert.Empty(Items(result, "missing"));
        Assert.Equal(before, await world.RawAsync(HcmCollections.DraftSessions, draft.Id));
        Assert.Equal(history, await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant));
        Assert.Empty(await world.Db.AuditRowsAsync(world.Tenant));
    }

    [Fact]
    public async Task A_new_empty_draft_lists_the_ten_missing_fields_with_their_step_and_searches_nobody()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_empty");
        Arrange(world);
        var (id, _) = await world.Caller(Owner).OpenAsync();

        var result = await CheckAsync(world, id);

        Assert.False(Ready(result));
        Assert.Equal(
            ["legalEntityId:1", "plannedStartDate:1", "workerType:1", "legalFirstName:1", "legalLastName:1", "dateOfBirth:1",
                "workEmail:1", "organizationUnitId:2", "positionId:2", "contractType:2"],
            Items(result, "missing").Select(m => $"{m.GetProperty("field").GetString()}:{m.GetProperty("step").GetInt32()}"));
        Assert.Empty(world.Directory.Searches);
    }

    [Theory]
    [InlineData("Europe/Istanbul", "2026-01-31", "2027-12-31", "dateOfBirth:belowMinimumAge")]
    [InlineData("Europe/Istanbul", "2026-02-01", "2027-12-31", "dateOfBirth:notBeforeToday")]
    [InlineData("Europe/Istanbul", "1971-07-08", "2026-01-31", "contractEndDate:beforeToday")]
    [InlineData("Europe/Istanbul", "1971-07-08", "2026-02-01", "")]
    [InlineData("Europe/Madrid", "2026-01-31", "2027-12-31", "dateOfBirth:notBeforeToday")]
    [InlineData("Europe/Madrid", "2026-02-01", "2027-12-31", "dateOfBirth:notBeforeToday")]
    [InlineData("Europe/Madrid", "1971-07-08", "2026-01-31", "")]
    [InlineData("Europe/Madrid", "1971-07-08", "2026-02-01", "")]
    public async Task Today_is_the_day_of_the_company(string zone, string born, string end, string expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_day");
        world.Service.WithServices(services => services.AddSingleton<TimeProvider>(
            new FixedClock(new DateTimeOffset(2026, 1, 31, 21, 30, 0, TimeSpan.Zero))));
        Arrange(world, zone: zone);
        // The tenant's own answer is UTC: a request that leaves the company out would get the wrong day.
        world.Upstream.Returns(FakeUpstream.TimeZoneOf(world.Tenant), new { timeZoneId = "UTC", source = "tenant-setting" });
        var draft = await DraftAsync(world);
        var id = draft.Id;
        await SaveAsync(world, id, draft.ETag, new { idempotencyKey = "day", dateOfBirth = born, plannedStartDate = "2026-01-15", contractEndDate = end });

        var result = await CheckAsync(world, id);

        Assert.Equal(expected, string.Join(',', Errors(result)));
    }

    [Fact]
    public async Task Changing_the_company_changes_the_day()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_company");
        world.Service.WithServices(services => services.AddSingleton<TimeProvider>(
            new FixedClock(new DateTimeOffset(2026, 1, 31, 21, 30, 0, TimeSpan.Zero))));
        var madrid = Guid.NewGuid();
        Arrange(world);
        Arrange(world, madrid, "Europe/Madrid");
        var draft = await DraftAsync(world);
        var saved = await SaveAsync(world, draft.Id, draft.ETag, new { idempotencyKey = "born", dateOfBirth = "2026-01-31" });
        Assert.DoesNotContain("dateOfBirth:notBeforeToday", Errors(await CheckAsync(world, draft.Id)));

        await SaveAsync(world, draft.Id, saved.Data.GetProperty("eTag").GetString()!, new { idempotencyKey = "move", legalEntityId = madrid });

        Assert.Contains("dateOfBirth:notBeforeToday", Errors(await CheckAsync(world, draft.Id)));
    }

    [Theory]
    [InlineData(503, "Europe/Istanbul")]
    [InlineData(200, "Mars/Base")]
    [InlineData(200, "")]
    public async Task A_time_zone_that_cannot_be_read_is_said_and_no_day_is_made_up(int status, string zone)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_zone");
        Arrange(world, zone: zone);
        if (status != 200)
        {
            world.Upstream.Fails(FakeUpstream.TimeZoneOf(world.Tenant) + $"?legalEntityId={Company:D}", status);
        }

        var draft = await world.AddDraftAsync("Yapay", "Aday", unit: Unit, position: Position, legalEntity: Company);

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal(["timeZone:unavailable"], Dependencies(result));
    }

    [Theory]
    [InlineData(403, "legalEntity:forbidden", "")]
    [InlineData(503, "legalEntity:unavailable", "")]
    [InlineData(404, "", "legalEntityId:notReferenceable")]
    public async Task The_company_is_checked_as_the_caller_may_read_it(int status, string dependency, string error)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_le");
        Arrange(world);
        world.Upstream.Fails($"/api/legal-entities/{Company:D}/lookup-validation", status);
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal(dependency, string.Join(',', Dependencies(result)));
        Assert.Equal(error, string.Join(',', Errors(result)));
    }

    [Theory]
    [InlineData("other-company")]
    [InlineData("ended")]
    [InlineData("frozen")]
    public async Task A_unit_that_is_not_open_for_the_company_is_said(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_unit");
        Arrange(world);
        world.Upstream.Returns(FakeUpstream.Units, new[]
        {
            new
            {
                id = Unit,
                name = "Birim",
                legalEntityId = kind == "other-company" ? Guid.NewGuid() : Company,
                isArchived = false,
                status = kind == "frozen" ? "Frozen" : "Active",
                effectiveTo = kind == "ended" ? "2030-01-01T00:00:00+00:00" : null
            }
        });
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal(["organizationUnitId:notOpen"], Errors(result));
    }

    /// <summary>The second name is asked for too: the directory holds one text for a name.</summary>
    [Fact]
    public async Task A_person_of_the_directory_is_found_by_the_name_with_the_second_name()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_middle");
        Arrange(world);
        var person = Guid.NewGuid();
        world.Directory.Add("Yapay Orta Aday", "Active", person);
        var draft = await DraftAsync(world);
        await world.SetRawAsync(HcmCollections.DraftSessions, draft.Id, "LegalMiddleName", "Orta");

        var result = await CheckAsync(world, draft.Id);

        Assert.Equal([person], Items(result, "candidates").Select(candidate => candidate.GetProperty("key").GetGuid()).ToArray());
        Assert.Equal(2, world.Directory.Searches.Count);
    }

    [Fact]
    public async Task A_directory_search_that_takes_too_long_in_all_is_not_an_answer()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_slow");
        world.Service.With("PersonDirectory:TotalTimeoutSeconds", "0.3").With("PersonDirectory:PageTimeoutSeconds", "30");
        Arrange(world);
        world.Directory.Add("Yapay Aday");
        world.Directory.BeforeSearch = () => Task.Delay(TimeSpan.FromSeconds(2));
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.Equal("temporary", Search(result));
        Assert.False(Ready(result));
    }

    /// <summary>Without the e-mail addresses the one exception cannot be seen, so an assigned position is not free.</summary>
    [Fact]
    public async Task An_assigned_position_is_taken_when_the_e_mail_addresses_cannot_be_read()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_contacts");
        Arrange(world);
        var user = Guid.NewGuid();
        world.Upstream.Returns(FakeUpstream.Assignments, new[]
        {
            new { id = Guid.NewGuid(), userId = user, positionId = Position, assignmentType = "Primary", isCancelled = false }
        });
        world.Upstream.Fails(FakeUpstream.Contacts, 503);
        var draft = await DraftAsync(world);
        await world.SetRawAsync(HcmCollections.DraftSessions, draft.Id, "WorkEmail", "is.adresi@example.test");

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal(["positionId:occupied"], Errors(result));
    }

    [Fact]
    public async Task A_refused_change_names_its_fields_and_no_value()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_fields");
        var draft = await DraftAsync(world);
        var tooLong = new string('a', 101);

        var refused = await world.Caller(Owner).PatchAsync(draft.Id, draft.ETag,
            new { idempotencyKey = "bad", legalFirstName = tooLong, workEmail = "not-an-address", legalLastName = "Aday" });

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(["legalFirstName", "workEmail"],
            refused.Data.GetProperty("fields").EnumerateArray().Select(field => field.GetString()!).Order().ToArray());
        Assert.DoesNotContain(tooLong, refused.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("not-an-address", refused.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_position_that_was_taken_since_it_was_saved_is_said_and_kept()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_taken");
        Arrange(world);
        var draft = await DraftAsync(world);
        await world.AddEmployeeAsync("E-1", "Başka", "Biri", position: Position);

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal(["positionId:occupied"], Errors(result));
        Assert.Equal(Position.ToString("D"), (await world.RawAsync(HcmCollections.DraftSessions, draft.Id))["PositionId"].AsString);
    }

    [Fact]
    public async Task Candidates_are_found_by_name_and_birth_date_by_email_and_in_the_directory_and_carry_no_personal_value()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_match");
        Arrange(world);
        var (byName, _) = await world.AddEmployeeAsync("E-1", "IŞIK", "ÖZGÜR",
            values: new EmployeeSensitiveValues(Born, "baska@example.test", "+90 555 000 00 01"));
        var (byMail, _) = await world.AddEmployeeAsync("E-2", "Başka", "Ad",
            values: new EmployeeSensitiveValues(new DateOnly(1999, 1, 1), "uzak@example.test", "+90 555 000 00 02"),
            workEmail: "is.adresi@example.test");
        var passive = Guid.NewGuid();
        world.Directory.Add("Isik Ozgur", "Passive", passive);
        world.Directory.Add("Isik Ozgur Uzun");
        var draft = await DraftAsync(world, "ışık", "özgür");

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal("required", Decision(result));
        var candidates = Items(result, "candidates");
        Assert.Equal(
            new[]
            {
                $"{byName.Id}:employee:sameNameAndBirthDate:False",
                $"{byMail.Id}:employee:sameEmail:False",
                $"{passive}:directory:sameNameInDirectory:True"
            }.Order(),
            candidates.Select(c => $"{c.GetProperty("key").GetGuid()}:{c.GetProperty("type").GetString()}:"
                                   + $"{string.Join('+', c.GetProperty("reasons").EnumerateArray().Select(r => r.GetString()))}:"
                                   + $"{c.GetProperty("selectable").GetBoolean()}").Order());
        Assert.Equal(
            ["employeeNumber", "fullName", "key", "organizationUnit", "reasons", "selectable", "status", "type"],
            candidates[0].EnumerateObject().Select(p => p.Name).Order());
        Assert.DoesNotContain("example.test", result.Body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("1971", result.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_open_request_is_a_candidate_that_cannot_be_chosen_and_a_cancelled_one_is_not_a_candidate()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_request");
        Arrange(world);
        var other = await world.AddDraftAsync("Yapay", "Aday", owner: Guid.NewGuid());
        await world.AddDraftAsync("Yapay", "Aday", status: EmployeeDraftRequestStatus.Cancelled, owner: Guid.NewGuid());
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        var candidate = Assert.Single(Items(result, "candidates"));
        Assert.Equal(other.Id, candidate.GetProperty("key").GetGuid());
        Assert.Equal("request", candidate.GetProperty("type").GetString());
        Assert.False(candidate.GetProperty("selectable").GetBoolean());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public async Task A_directory_that_fails_leaves_the_draft_not_ready(int page)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_dir503");
        Arrange(world);
        for (var i = 0; i < 150; i++)
        {
            world.Directory.Add("Yapay Aday");
        }

        world.Directory.SearchStatus = 503;
        world.Directory.FailingPage = page;
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.False(Ready(result));
        Assert.Equal("temporary", Search(result));
        Assert.Equal((page - 1) * 100, Items(result, "candidates").Length);
    }

    [Theory]
    [InlineData(1000, "10", "ok", 1000)]
    [InlineData(1001, "10", "limitExceeded", 1000)]
    [InlineData(1001, "11", "ok", 1001)]
    public async Task The_directory_is_read_to_its_end_or_the_limit_is_said(int people, string pages, string state, int shown)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_limit");
        world.Service.With("PersonDirectory:MaximumPages", pages);
        Arrange(world);
        for (var i = 0; i < people; i++)
        {
            world.Directory.Add("Yapay Aday");
        }

        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.Equal(state, Search(result));
        Assert.Equal(shown, Items(result, "candidates").Length);
        Assert.False(Ready(result));
        if (state == "limitExceeded")
        {
            Assert.Equal(1000, result.Data.GetProperty("search").GetProperty("limit").GetInt32());
            Assert.Equal("directory", result.Data.GetProperty("search").GetProperty("scope").GetString());
        }
    }

    [Theory]
    [InlineData(1000, "ok")]
    [InlineData(1001, "limitExceeded")]
    public async Task More_than_a_thousand_of_the_own_records_is_a_limit_and_never_a_shorter_list(int records, string state)
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_records");
        Arrange(world);
        var other = await world.AddDraftAsync("Yapay", "Aday", owner: Guid.NewGuid());
        var stored = await world.RawAsync(HcmCollections.DraftSessions, other.Id);
        var copies = Enumerable.Range(1, records - 1).Select(i =>
        {
            var copy = (BsonDocument)stored.DeepClone();
            copy["_id"] = Guid.NewGuid().ToString("D");
            copy["CreateIdempotencyKeyHash"] = $"copy-{i}";
            return copy;
        }).ToArray();
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).InsertManyAsync(copies);
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.Equal(state, Search(result));
        Assert.Equal(records, Items(result, "candidates").Length);
        if (state == "limitExceeded")
        {
            Assert.Equal("records", result.Data.GetProperty("search").GetProperty("scope").GetString());
            Assert.False(Ready(result));
        }
    }

    [Fact]
    public async Task Another_tenant_adds_no_candidate_and_takes_no_position()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_tenant");
        Arrange(world);
        var theirs = Guid.NewGuid();
        var values = new EmployeeSensitiveValues(Born, "taslak.gizli@example.test", "+90 555 444 55 66");
        await world.AddEmployeeAsync("E-9", "Yapay", "Aday", tenant: theirs, position: Position, values: values, workEmail: "is.adresi@example.test");
        await world.AddDraftAsync("Yapay", "Aday", tenant: theirs);
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        Assert.True(Ready(result), result.Body);
        Assert.Empty(Items(result, "candidates"));

        var stranger = world.Service.Caller(theirs, world.User, Owner);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.SendAsync(HttpMethod.Get, $"{HcmDrafts.PathOf(draft.Id)}/check")).Status);
    }

    [Fact]
    public async Task An_e_mail_is_searched_in_both_fields_and_with_every_digest_version_and_no_birth_date_reaches_the_database_in_clear()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_mail");
        // The records below are written with the old key version; the service writes and searches with both.
        world.Service.With(HcmTestKeys.WithNewVersion(HcmTestKeys.OfThisRun));
        Arrange(world);
        var (personalOfTheirs, _) = await world.AddEmployeeAsync("E-1", "Bir", "Ad",
            values: new EmployeeSensitiveValues(new DateOnly(1999, 1, 1), "IS.Adresi@example.test", "+90 555 000 00 01"));
        var (workOfTheirs, _) = await world.AddEmployeeAsync("E-2", "İki", "Ad",
            values: new EmployeeSensitiveValues(new DateOnly(1999, 1, 2), "uzak@example.test", "+90 555 000 00 02"),
            workEmail: "taslak.gizli@example.test");
        var (byBirth, _) = await world.AddEmployeeAsync("E-3", "Yapay", "Aday",
            values: new EmployeeSensitiveValues(Born, "ayri@example.test", "+90 555 000 00 03"));
        var draft = await DraftAsync(world);
        await world.Db.RunCommandAsync<BsonDocument>(new BsonDocument("profile", 2));

        var result = await CheckAsync(world, draft.Id);

        Assert.Equal(
            new[] { personalOfTheirs.Id, workOfTheirs.Id, byBirth.Id }.Order(),
            Items(result, "candidates").Select(c => c.GetProperty("key").GetGuid()).Order());
        var commands = await world.Db.GetCollection<BsonDocument>("system.profile").Find(new BsonDocument()).ToListAsync();
        var sent = string.Join('\n', commands.Select(c => c.GetValue("command", new BsonDocument()).ToJson()));
        Assert.Contains("DateOfBirthDigest", sent, StringComparison.Ordinal);
        Assert.DoesNotContain("1971-07-08", sent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_person_of_the_directory_who_is_an_employee_is_one_row_and_an_employee_who_left_can_be_chosen()
    {
        await using var world = new RegistryWorld(mongo, "hcm_chk_merge");
        Arrange(world);
        var (gone, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Aday", status: EmploymentStatuses.Cancelled,
            values: new EmployeeSensitiveValues(Born, "baska@example.test", "+90 555 000 00 01"));
        var (legacy, record) = await world.AddEmployeeAsync("E-2", "Yapay", "Aday",
            values: new EmployeeSensitiveValues(Born, "diger@example.test", "+90 555 000 00 02"));
        await world.Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).UpdateOneAsync(
            new BsonDocument("_id", record.Id.ToString("D")),
            new BsonDocument { { "$set", new BsonDocument("EmploymentStatus", "active") }, { "$unset", new BsonDocument("IsOpen", "") } });
        var (linked, _) = await world.AddEmployeeAsync("E-3", "Yapay", "Aday", status: EmploymentStatuses.Cancelled,
            values: new EmployeeSensitiveValues(Born, "ucuncu@example.test", "+90 555 000 00 03"));
        var request = await world.AddDraftAsync("Bambaşka", "Ad", owner: Guid.NewGuid());
        await world.SetRawAsync(HcmCollections.DraftSessions, request.Id, "LinkedEmployeeId", linked.Id.ToString("D"));
        await world.SetRawAsync(HcmCollections.DraftSessions, request.Id, "WorkEmail", "bambaska@example.test");
        world.Directory.Add("Yapay Aday", id: gone.PersonId);
        var draft = await DraftAsync(world);

        var result = await CheckAsync(world, draft.Id);

        var rows = Items(result, "candidates").ToDictionary(c => c.GetProperty("key").GetGuid());
        Assert.Equal(new[] { gone.Id, legacy.Id, linked.Id }.Order(), rows.Keys.Order());
        Assert.True(rows[gone.Id].GetProperty("selectable").GetBoolean());
        Assert.Equal(
            ["sameNameAndBirthDate", "sameNameInDirectory"],
            rows[gone.Id].GetProperty("reasons").EnumerateArray().Select(r => r.GetString()!));
        Assert.False(rows[legacy.Id].GetProperty("selectable").GetBoolean());
        Assert.False(rows[linked.Id].GetProperty("selectable").GetBoolean());
        Assert.DoesNotContain(gone.PersonId.ToString("D"), result.Body, StringComparison.OrdinalIgnoreCase);
    }
}
