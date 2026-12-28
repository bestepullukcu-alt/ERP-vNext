using System.Net;
using System.Text.Json;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.TimeEntry;
using Diten.Platform.Application.Features.TimeEntry.Commands;
using Diten.Platform.Application.Features.TimeEntry.Validators;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.TimeEntry;

/// <summary>
/// MOD-0280-FU01 T1a — tenant isolation, the category catalogue, settings and the per-legal-entity timer switch
/// (pack §17 T-18, T-19, T-20; §13 "Unauthorized").
/// </summary>
[Collection(TimeEntryMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TimeEntryAdminHttpMongoTests : TimeEntryScenario
{
    public TimeEntryAdminHttpMongoTests(TimeEntryMongoFixture fixture) : base(fixture)
    {
    }

    // ── Tenant isolation (the same user id in two tenants must still see two different worlds) ──────────────────

    [Fact]
    public async Task The_same_user_id_in_another_tenant_sees_none_of_this_tenants_week()
    {
        Assert.Equal(HttpStatusCode.OK, (await SaveFreshAsync(CurrentWeek, Row(Monday, 120, TaskA))).Status);

        var other = await GetWeekAsync(CurrentWeek, PersonToken(OtherTenant));

        Assert.Equal(HttpStatusCode.OK, other.Status);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, other.Data.GetProperty("weekId").ValueKind);
        Assert.Equal(0, other.Data.GetProperty("totalMinutes").GetInt32());
        Assert.Empty(other.Data.GetProperty("entries").EnumerateArray());
        Assert.True(other.Data.GetProperty("editable").GetBoolean());
    }

    [Fact]
    public async Task Another_tenants_approver_and_time_admin_get_404_with_no_metadata()
    {
        var weekId = await SubmittedWeekAsync();

        // Same approver and admin user ids, other tenant — the tenant boundary, not the person, decides.
        var approval = await Host.GetAsync($"/api/v1/time-entry/approvals/{weekId}", ApproverToken(Manager, OtherTenant));
        // The person holds no seat in the other tenant: the reopen there cannot even name them.
        var reopen = await ReopenAsync(Person, "2026-W30", 0, "cross-tenant probe", AdminToken(OtherTenant));

        Assert.Equal(HttpStatusCode.NotFound, approval.Status);
        Assert.DoesNotContain(weekId.ToString(), approval.Body);
        Assert.Equal(HttpStatusCode.NotFound, reopen.Status);
        Assert.Empty(await StoredWeeksAsync(OtherTenant));
        Assert.Equal(0, (await Host.GetAsync("/api/v1/time-entry/approvals", ApproverToken(Manager, OtherTenant)))
            .Data.GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Without_the_permission_every_route_is_403()
    {
        var nobody = Host.Token(Person, Tenant);

        Assert.Equal(HttpStatusCode.Forbidden, (await GetWeekAsync(CurrentWeek, nobody)).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await SaveAsync(0, CurrentWeek, nobody, Row(Monday, 60, TaskA))).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await Host.GetAsync("/api/v1/time-entry/approvals", nobody)).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await Host.GetAsync("/api/v1/time-entry/settings", nobody)).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await Host.PostAsync("/api/v1/time-entry/categories/install-recommended", nobody)).Status);
        Assert.Empty(await StoredWeeksAsync());
    }

    // ── T-18 — categories ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Categories_are_created_deactivated_not_deleted_and_a_duplicate_code_is_409()
    {
        var created = await Host.PostAsync("/api/v1/time-entry/categories", AdminToken(),
            new { code = "QUALITY_REVIEW", labelText = "Kalite gözden geçirme", description = (string?)null, countsAsWork = true, sortOrder = 5 });
        Assert.Equal(HttpStatusCode.Created, created.Status);
        var id = created.Data.GetProperty("id").GetGuid();

        var duplicate = await Host.PostAsync("/api/v1/time-entry/categories", AdminToken(),
            new { code = "QUALITY_REVIEW", labelText = "again", countsAsWork = true, sortOrder = 6 });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.Status);
        Assert.Equal(TimeEntryReasonCodes.CategoryCodeDuplicate, duplicate.ReasonCode);

        var renamedCode = await Host.PutAsync($"/api/v1/time-entry/categories/{id}", AdminToken(),
            new { expectedVersion = 1, code = "OTHER_CODE", labelText = "x", countsAsWork = true, sortOrder = 5 });
        Assert.Equal(HttpStatusCode.BadRequest, renamedCode.Status);
        Assert.Equal(TimeEntryReasonCodes.CategoryCodeImmutable, renamedCode.ReasonCode);

        // A row using it, then retire it: the row keeps resolving, a NEW row is refused, nothing is deleted.
        Assert.Equal(HttpStatusCode.OK, (await SaveFreshAsync(CurrentWeek, Row(Monday, 60, category: "QUALITY_REVIEW"))).Status);
        var deactivated = await Host.PostAsync($"/api/v1/time-entry/categories/{id}/deactivate", AdminToken(), new { expectedVersion = 1 });
        Assert.Equal(HttpStatusCode.OK, deactivated.Status);
        Assert.False(deactivated.Data.GetProperty("isActive").GetBoolean());

        Assert.Equal(HttpStatusCode.OK, (await SaveFreshAsync(CurrentWeek, Row(Monday, 90, category: "QUALITY_REVIEW"))).Status);
        var newUse = await SaveFreshAsync(CurrentWeek, Row(Monday, 90, category: "QUALITY_REVIEW"), Row(Monday.AddDays(1), 30, category: "QUALITY_REVIEW"));
        Assert.Equal(HttpStatusCode.BadRequest, newUse.Status); // a retired category does not spread to a new day
        Assert.Equal(TimeEntryReasonCodes.CategoryInactive, newUse.ReasonCode);

        var stored = await Collection<WorkCategory>(PlatformCollections.TimeEntryWorkCategories)
            .Find(c => c.Id == id).SingleAsync();
        Assert.False(stored.IsDeleted);
        Assert.False(stored.IsActive);
    }

    [Fact]
    public async Task Leave_and_absence_cannot_be_categories()
    {
        var leave = await Host.PostAsync("/api/v1/time-entry/categories", AdminToken(),
            new { code = "LEAVE", labelText = "İzin", countsAsWork = false, sortOrder = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, leave.Status);
        Assert.Equal(TimeEntryReasonCodes.CategoryCodeReserved, leave.ReasonCode);
    }

    [Fact]
    public async Task The_recommended_set_installs_by_resource_key_and_a_second_install_changes_nothing()
    {
        var first = await Host.PostAsync("/api/v1/time-entry/categories/install-recommended", AdminToken());
        var second = await Host.PostAsync("/api/v1/time-entry/categories/install-recommended", AdminToken());

        Assert.Equal(HttpStatusCode.OK, first.Status);
        // Five recommended codes; ADMINISTRATION is already the tenant's own (seeded), so four are installed.
        Assert.Equal(4, first.Data.GetProperty("installed").GetArrayLength());
        Assert.Equal(["ADMINISTRATION"], first.Data.GetProperty("alreadyPresent").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(0, second.Data.GetProperty("installed").GetArrayLength());
        var list = await Host.GetAsync("/api/v1/time-entry/categories", AdminToken());
        var training = list.Data.EnumerateArray().Single(c => c.GetProperty("code").GetString() == "TRAINING");
        Assert.Equal("TimeEntry.Category.TRAINING", training.GetProperty("labelResourceKey").GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, training.GetProperty("labelText").ValueKind);
        // ADMINISTRATION was already the tenant's own (seeded): left exactly as it was.
        var administration = list.Data.EnumerateArray().Single(c => c.GetProperty("code").GetString() == "ADMINISTRATION");
        Assert.Equal("ADMINISTRATION", administration.GetProperty("labelText").GetString());
    }

    [Fact]
    public async Task People_pick_from_active_categories_only_and_the_manager_sees_the_retired_ones_too()
    {
        await SeedCategoryAsync(Tenant, "RETIRED", active: false);

        var picker = await Host.GetAsync("/api/v1/time-entry/categories", PersonToken());
        var manager = await Host.GetAsync("/api/v1/time-entry/categories/manage", AdminToken());
        var notManager = await Host.GetAsync("/api/v1/time-entry/categories/manage", PersonToken());

        Assert.DoesNotContain(picker.Data.EnumerateArray(), c => c.GetProperty("code").GetString() == "RETIRED");
        Assert.Contains(picker.Data.EnumerateArray(), c => c.GetProperty("code").GetString() == Category);
        Assert.Contains(manager.Data.EnumerateArray(), c => c.GetProperty("code").GetString() == "RETIRED");
        Assert.Equal(HttpStatusCode.Forbidden, notManager.Status);
    }

    // ── F5 — a task the person cannot read is exactly as absent as one that does not exist ─────────────────────

    [Fact]
    public async Task A_task_the_person_cannot_read_is_refused_with_the_same_answer_as_a_task_that_does_not_exist()
    {
        var hidden = Guid.NewGuid();
        await SeedTaskAsync(Tenant, hidden, assignee: Stranger, creator: Stranger);

        var unreadable = await SaveAsync(0, CurrentWeek, null, Row(Monday, 60, hidden));
        var missing = await SaveAsync(0, CurrentWeek, null, Row(Monday, 60, Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.BadRequest, unreadable.Status);
        Assert.Equal(missing.Status, unreadable.Status);
        Assert.Equal(TimeEntryReasonCodes.TargetInvalid, unreadable.ReasonCode);
        Assert.Equal(missing.ReasonCode, unreadable.ReasonCode);
        Assert.Empty(await StoredWeeksAsync());

        // Non-vacuity: the same task becomes usable the moment the person may read it through a FULL leg — here as its
        // requester (the creator is a data leg). WP-WCN-TASK-REQUEST-01 FIX3 (CT decision A, 2026-10-04): this step used
        // to make the person a WATCHER; a watcher reads the task but puts no time on it (pack §12 K3 / OD-4, the write
        // gate's observer rule), so watching no longer proves the read check — TimeEntryTaskGateHttpMongoTests pins that.
        await Collection<Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems).UpdateOneAsync(
            t => t.Id == hidden, Builders<Domain.Entities.Tasks.TaskItem>.Update.Set(t => t.CreatedByUserId, Person));
        Assert.Equal(HttpStatusCode.OK, (await SaveAsync(0, CurrentWeek, null, Row(Monday, 60, hidden))).Status);
    }

    // ── T-20 / D12 — the timer switch: no row = off, on needs a reason ──────────────────────────────────────────

    [Fact]
    public async Task No_switch_row_means_off_and_switching_on_requires_a_reason()
    {
        var none = await Host.GetAsync("/api/v1/time-entry/settings/legal-entities", AdminToken());
        Assert.Equal(0, none.Data.GetArrayLength());

        var bare = await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}", AdminToken(),
            new { expectedVersion = 0, timerEnabled = true, reason = (string?)null });
        Assert.Equal(HttpStatusCode.BadRequest, bare.Status);
        Assert.Equal(TimeEntryReasonCodes.TimerSwitchReasonRequired, bare.ReasonCode);
        Assert.Equal(0, await Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .CountDocumentsAsync(s => s.TenantId == Tenant));

        var on = await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}", AdminToken(),
            new { expectedVersion = 0, timerEnabled = true, reason = "TR entity: legal basis recorded in the DPIA" });
        Assert.Equal(HttpStatusCode.OK, on.Status);
        Assert.True(on.Data.GetProperty("timerEnabled").GetBoolean());
        var version = on.Data.GetProperty("version").GetInt32();

        // F11 — a switch written from a stale read is refused, not silently applied.
        var stale = await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}", AdminToken(),
            new { expectedVersion = 0, timerEnabled = false, reason = (string?)null });
        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
        Assert.Equal(TimeEntryReasonCodes.TimerSwitchConcurrencyConflict, stale.ReasonCode);

        var off = await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}", AdminToken(),
            new { expectedVersion = version, timerEnabled = false, reason = (string?)null });
        Assert.Equal(HttpStatusCode.OK, off.Status);
        var row = await Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .Find(s => s.TenantId == Tenant).SingleAsync();
        Assert.False(row.TimerEnabled);
        Assert.Equal(PoolAdmin, row.ChangedByUserId);

        // Manual entry works whatever the switch says.
        Assert.Equal(HttpStatusCode.OK, (await SaveFreshAsync(CurrentWeek, Row(Monday, 60, TaskA))).Status);
    }

    [Fact]
    public async Task The_time_admin_pool_must_be_a_position_of_this_tenant()
    {
        var foreign = await Host.PutAsync("/api/v1/time-entry/settings", AdminToken(),
            new { expectedVersion = 0, timeAdminPoolPositionId = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.BadRequest, foreign.Status);
        Assert.Equal(TimeEntryReasonCodes.SettingsPositionNotFound, foreign.ReasonCode);

        await SetPoolAsync(PoolSeat);
        var read = await Host.GetAsync("/api/v1/time-entry/settings", AdminToken());
        Assert.Equal(PoolSeat, read.Data.GetProperty("timeAdminPoolPositionId").GetGuid());
    }

    // ── DL-11 (pack §5.6, T-50) — the company's time zone: CZ-1…CZ-5. CZ-3 with a running timer is in
    //    TimerHttpMongoTests ────────────────────────────────────────────────────────────────────────────────────

    private const string CompanySettings = "/api/v1/time-entry/settings/legal-entities";

    private Task<ApiResult> SetZoneAsync(int expectedVersion, string? timeZoneId, string? token = null)
        => Host.PutAsync($"{CompanySettings}/{LegalEntity}/time-zone", token ?? AdminToken(), new { expectedVersion, timeZoneId });

    private Task<ApiResult> SetSwitchAsync(int expectedVersion, bool timerEnabled)
        => Host.PutAsync($"{CompanySettings}/{LegalEntity}", AdminToken(),
            new { expectedVersion, timerEnabled, reason = timerEnabled ? "test: legal basis recorded" : null });

    private async Task<JsonElement> ListedCompanyAsync()
    {
        var read = await Host.GetAsync(CompanySettings, AdminToken());
        Assert.Equal(HttpStatusCode.OK, read.Status);
        return Assert.Single(read.Data.EnumerateArray().ToList());
    }

    private Task<List<LegalEntityTimeSetting>> CompanyRowsAsync(Guid? tenant = null)
        => Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .Find(s => s.TenantId == (tenant ?? Tenant)).ToListAsync();

    private static void AssertZone(string? expected, JsonElement company)
        => Assert.Equal(expected, company.GetProperty("timeZoneId").GetString());

    // Every one of these is a string on the wire, so a value that should not be there is shown in the failure.
    private static void AssertNull(JsonElement company, string property)
        => Assert.Null(company.GetProperty(property).GetString());

    [Fact]
    public async Task A_company_time_zone_is_saved_read_back_and_removed_by_null()
    {
        var saved = await SetZoneAsync(0, "Europe/Madrid");

        Assert.Equal(HttpStatusCode.OK, saved.Status);
        AssertZone("Europe/Madrid", saved.Data);
        var listed = await ListedCompanyAsync();
        AssertZone("Europe/Madrid", listed);
        Assert.EndsWith("Z", listed.GetProperty("timeZoneChangedAtUtc").GetString());
        Assert.Equal(Wednesday.UtcDateTime, listed.GetProperty("timeZoneChangedAtUtc").GetDateTime());
        Assert.Equal(PoolAdmin, listed.GetProperty("timeZoneChangedByUserId").GetGuid());

        Host.Clock.UtcNow = Wednesday.AddHours(1);
        var removed = await SetZoneAsync(listed.GetProperty("version").GetInt32(), null);

        Assert.Equal(HttpStatusCode.OK, removed.Status);
        var after = await ListedCompanyAsync();
        AssertNull(after, "timeZoneId");
        Assert.Equal(Wednesday.AddHours(1).UtcDateTime, after.GetProperty("timeZoneChangedAtUtc").GetDateTime());
        Assert.Null(Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    [Theory]
    [InlineData("Turkey Standard Time")]
    [InlineData("UTC-11")]
    [InlineData("UTC+3")]
    [InlineData("Europe/Atlantis")]
    [InlineData("")]
    public async Task A_time_zone_the_server_does_not_know_or_that_is_not_iana_is_400_and_writes_nothing(string timeZoneId)
    {
        // Non-vacuity, measured on the machine that runs this: the server KNOWS the Windows id, so only the IANA rule
        // can refuse it.
        Assert.True(TimeZoneInfo.TryFindSystemTimeZoneById("Turkey Standard Time", out var windowsZone));
        Assert.False(windowsZone!.HasIanaId);
        // "UTC-11" is a Windows id too, and is shaped like a zone name: only the IANA rule reaches it.
        Assert.True(TimeZoneInfo.TryFindSystemTimeZoneById("UTC-11", out var shapedWindowsZone));
        Assert.False(shapedWindowsZone!.HasIanaId);

        var refused = await SetZoneAsync(0, timeZoneId);

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, refused.ReasonCode);
        Assert.Empty(await CompanyRowsAsync());
    }

    [Fact]
    public async Task A_body_that_does_not_name_timeZoneId_is_400_and_only_an_explicit_null_removes_the_zone()
    {
        var saved = await SetZoneAsync(0, "Europe/Madrid");
        Assert.Equal(HttpStatusCode.OK, saved.Status);
        var version = saved.Data.GetProperty("version").GetInt32();

        foreach (var body in new object[]
        {
            new { expectedVersion = version },
            new { expectedVersion = version, timeZone = "Asia/Tokyo" },
            new { expectedVersion = version, zoneId = (string?)null },
        })
        {
            var refused = await Host.PutAsync($"{CompanySettings}/{LegalEntity}/time-zone", AdminToken(), body);

            Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
            Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, refused.ReasonCode);
        }

        var kept = Assert.Single(await CompanyRowsAsync());
        Assert.Equal("Europe/Madrid", kept.TimeZoneId);
        Assert.Equal(version, kept.Version);

        Assert.Equal(HttpStatusCode.OK, (await SetZoneAsync(version, null)).Status);
        Assert.Null(Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    [Theory]
    [InlineData("Europe/Istanbul")]
    [InlineData("Europe/Madrid")]
    [InlineData("Europe/Warsaw")]
    [InlineData("Europe/Minsk")]
    [InlineData("Asia/Tashkent")]
    [InlineData("UTC")]
    [InlineData("Etc/GMT+3")]
    [InlineData("America/Argentina/Buenos_Aires")]
    [InlineData("America/Port-au-Prince")]
    public async Task An_iana_zone_name_is_accepted_and_stored_as_written(string timeZoneId)
    {
        var saved = await SetZoneAsync(0, timeZoneId);

        Assert.Equal(HttpStatusCode.OK, saved.Status);
        Assert.Equal(timeZoneId, Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    [Theory]
    [InlineData("localtime")]
    [InlineData("posixrules")]
    [InlineData("posix/Europe/Madrid")]
    [InlineData("right/Europe/Madrid")]
    [InlineData("Europe//Madrid")]
    [InlineData("europe/madrid")]
    [InlineData("Europe/madrid")]
    [InlineData("utc")]
    [InlineData("Factory")]
    public async Task What_the_runtime_finds_but_is_no_place_name_is_400_and_the_saved_zone_stays(string timeZoneId)
    {
        // Accepted first, on purpose: from here on the runtime also finds "europe/madrid".
        var saved = await SetZoneAsync(0, "Europe/Madrid");
        Assert.Equal(HttpStatusCode.OK, saved.Status);
        if (OperatingSystem.IsLinux())
        {
            // Non-vacuity: the runtime itself finds it and calls it IANA, so only the module's own rule can refuse it.
            Assert.True(TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var found), timeZoneId);
            Assert.True(found!.HasIanaId);
        }

        var refused = await SetZoneAsync(saved.Data.GetProperty("version").GetInt32(), timeZoneId);

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, refused.ReasonCode);
        Assert.Equal("Europe/Madrid", Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    [Theory]
    [InlineData("/etc/localtime")]
    [InlineData("Europe/../localtime")]
    [InlineData("./Europe/Madrid")]
    [InlineData("Europe/Madrid/")]
    [InlineData("Europe//Madrid")]
    public async Task A_path_shaped_time_zone_id_is_400_and_the_saved_zone_stays(string timeZoneId)
    {
        var saved = await SetZoneAsync(0, "Europe/Madrid");
        Assert.Equal(HttpStatusCode.OK, saved.Status);

        var refused = await SetZoneAsync(saved.Data.GetProperty("version").GetInt32(), timeZoneId);

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, refused.ReasonCode);
        Assert.Equal("Europe/Madrid", Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    // Most of these are refused by the lookup too (no such file name), so the answer alone cannot show that they never
    // reach it. The shape rule's own message, and it being the only failure, does: the rule that looks up did not run.
    [Theory]
    [InlineData("/etc/localtime")]
    [InlineData("Europe/../localtime")]
    [InlineData("./Europe/Madrid")]
    [InlineData("Europe/Madrid/")]
    [InlineData("Europe//Madrid")]
    public void A_path_shaped_id_is_refused_by_its_shape_before_any_lookup(string timeZoneId)
    {
        var request = new SetLegalEntityTimeZoneRequest { TimeZoneId = timeZoneId };

        var failure = Assert.Single(new SetLegalEntityTimeZoneValidator()
            .Validate(new SetLegalEntityTimeZoneCommand(LegalEntity, request, "test")).Errors);

        Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, failure.ErrorCode);
        Assert.Equal(SetLegalEntityTimeZoneValidator.MalformedMessage, failure.ErrorMessage);
    }

    // Measured on the validator: over HTTP a 65-character value is 400 with or without the limit, because no zone has
    // that name. The limit's own message is what shows that the limit is there, and where.
    [Theory]
    [InlineData(64, SetLegalEntityTimeZoneValidator.UnknownZoneMessage)]
    [InlineData(65, SetLegalEntityTimeZoneValidator.TooLongMessage)]
    public void A_time_zone_id_is_at_most_64_characters(int length, string expectedMessage)
    {
        var request = new SetLegalEntityTimeZoneRequest { TimeZoneId = "Europe/" + new string('a', length - "Europe/".Length) };

        var failure = Assert.Single(new SetLegalEntityTimeZoneValidator()
            .Validate(new SetLegalEntityTimeZoneCommand(LegalEntity, request, "test")).Errors);

        Assert.Equal(TimeEntryReasonCodes.TimeZoneInvalid, failure.ErrorCode);
        Assert.Equal(expectedMessage, failure.ErrorMessage);
    }

    [Fact]
    public async Task A_refused_stale_write_leaves_no_successful_audit_event()
    {
        Assert.Equal(HttpStatusCode.OK, (await SetZoneAsync(0, "Europe/Madrid")).Status);

        var stale = await SetZoneAsync(0, "Asia/Tokyo");

        var entries = Host.Audit.Requests.Where(r => r.RequestType == nameof(SetLegalEntityTimeZoneCommand)).ToList();
        var succeeded = Assert.Single(entries, e => e.Outcome == AuditOutcome.Succeeded);
        Assert.Equal((object)"Europe/Madrid", succeeded.Metadata["timeZoneId"]);
        Assert.Equal(AuditOutcome.Failed, Assert.Single(entries, e => e != succeeded).Outcome);
        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
    }

    [Fact]
    public async Task A_row_written_before_the_time_zone_existed_is_read_with_its_switch_unchanged()
    {
        Assert.Equal(HttpStatusCode.OK, (await SetSwitchAsync(0, true)).Status);
        var row = Assert.Single(await CompanyRowsAsync());
        var raw = Fixture.Database.GetCollection<BsonDocument>(PlatformCollections.TimeEntryLegalEntitySettings);
        var byId = Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(row.Id, GuidRepresentation.Standard));
        string[] fields = ["TimeZoneId", "TimeZoneChangedAtUtc", "TimeZoneChangedByUserId"];
        var stored = await raw.Find(byId).SingleAsync();
        Assert.All(fields, field => Assert.True(stored.Contains(field), field)); // premise: these are the stored names
        foreach (var field in fields)
        {
            await RawUnsetAsync(PlatformCollections.TimeEntryLegalEntitySettings, row.Id, field);
        }

        var listed = await ListedCompanyAsync();

        Assert.True(listed.GetProperty("timerEnabled").GetBoolean());
        Assert.Equal("test: legal basis recorded", listed.GetProperty("reason").GetString());
        Assert.Equal(row.Version, listed.GetProperty("version").GetInt32());
        Assert.Equal(row.ChangedAtUtc, listed.GetProperty("changedAtUtc").GetDateTimeOffset());
        Assert.Equal(PoolAdmin, listed.GetProperty("changedByUserId").GetGuid());
        Assert.All(fields, field => AssertNull(listed, char.ToLowerInvariant(field[0]) + field[1..]));
    }

    [Fact]
    public async Task Changing_the_timer_switch_leaves_the_company_time_zone_as_it_is()
    {
        var zone = await SetZoneAsync(0, "Europe/Madrid");
        Assert.Equal(HttpStatusCode.OK, zone.Status);
        Host.Clock.UtcNow = Wednesday.AddHours(1);

        var on = await SetSwitchAsync(zone.Data.GetProperty("version").GetInt32(), true);
        Assert.Equal(HttpStatusCode.OK, on.Status);
        var off = await SetSwitchAsync(on.Data.GetProperty("version").GetInt32(), false);
        Assert.Equal(HttpStatusCode.OK, off.Status);

        var listed = await ListedCompanyAsync();
        AssertZone("Europe/Madrid", listed);
        Assert.Equal(Wednesday.UtcDateTime, listed.GetProperty("timeZoneChangedAtUtc").GetDateTime());
        Assert.Equal(PoolAdmin, listed.GetProperty("timeZoneChangedByUserId").GetGuid());
    }

    [Fact]
    public async Task A_row_the_time_zone_created_has_the_timer_off_and_answers_changedAtUtc_null()
    {
        var saved = await SetZoneAsync(0, "Europe/Madrid");

        Assert.Equal(HttpStatusCode.OK, saved.Status);
        foreach (var answer in new[] { saved.Data, await ListedCompanyAsync() })
        {
            Assert.False(answer.GetProperty("timerEnabled").GetBoolean());
            AssertNull(answer, "changedAtUtc");
            AssertNull(answer, "reason");
        }
    }

    [Fact]
    public async Task Without_settings_manage_the_time_zone_is_403_and_nothing_is_written()
    {
        // Every other key of the module, only not this one.
        var token = Host.Token(PoolAdmin, Tenant,
            TimeEntryPermissions.TimesheetsRead, TimeEntryPermissions.TimesheetsUpdate, TimeEntryPermissions.ApprovalsRead,
            TimeEntryPermissions.CategoriesManage, TimeEntryPermissions.WeeksReopen);

        var refused = await SetZoneAsync(0, "Europe/Madrid", token);

        Assert.Equal(HttpStatusCode.Forbidden, refused.Status);
        Assert.Empty(await CompanyRowsAsync());
    }

    [Fact]
    public async Task Another_tenants_company_row_is_neither_shown_nor_changed()
    {
        Assert.Equal(HttpStatusCode.OK, (await SetZoneAsync(0, "Europe/Madrid")).Status);
        var mine = Assert.Single(await CompanyRowsAsync());

        var otherList = await Host.GetAsync(CompanySettings, AdminToken(OtherTenant));
        Assert.Equal(0, otherList.Data.GetArrayLength());
        // The same company id at this row's version: the other tenant has no such row.
        var reached = await SetZoneAsync(mine.Version, "Asia/Tokyo", AdminToken(OtherTenant));
        Assert.Equal(HttpStatusCode.Conflict, reached.Status);
        // Its own first write makes its own row.
        Assert.Equal(HttpStatusCode.OK, (await SetZoneAsync(0, "Asia/Tokyo", AdminToken(OtherTenant))).Status);

        var after = Assert.Single(await CompanyRowsAsync());
        Assert.Equal("Europe/Madrid", after.TimeZoneId);
        Assert.Equal(mine.Version, after.Version);
        AssertZone("Europe/Madrid", await ListedCompanyAsync());
    }

    [Fact]
    public async Task A_time_zone_written_from_a_stale_read_is_409_and_changes_nothing()
    {
        Assert.Equal(HttpStatusCode.OK, (await SetZoneAsync(0, "Europe/Madrid")).Status);
        var read = (await ListedCompanyAsync()).GetProperty("version").GetInt32();
        // The switch writes the same row, so it moves the same version.
        Assert.Equal(HttpStatusCode.OK, (await SetSwitchAsync(read, true)).Status);

        foreach (var staleVersion in new[] { 0, read })
        {
            var stale = await SetZoneAsync(staleVersion, "Asia/Tokyo");

            Assert.Equal(HttpStatusCode.Conflict, stale.Status);
            Assert.Equal(TimeEntryReasonCodes.TimerSwitchConcurrencyConflict, stale.ReasonCode);
        }

        Assert.Equal("Europe/Madrid", Assert.Single(await CompanyRowsAsync()).TimeZoneId);
    }

    [Fact]
    public async Task The_audit_entry_names_the_person_the_company_and_the_old_and_new_time_zone()
    {
        var version = 0;
        foreach (var zone in new[] { "Europe/Madrid", "Atlantic/Canary", null })
        {
            var written = await SetZoneAsync(version, zone);
            Assert.Equal(HttpStatusCode.OK, written.Status);
            version = written.Data.GetProperty("version").GetInt32();
        }

        var entries = Host.Audit.Requests.Where(r => r.RequestType == nameof(SetLegalEntityTimeZoneCommand)).ToList();

        Assert.Equal(3, entries.Count);
        Assert.All(entries, entry =>
        {
            Assert.Equal(AuditOutcome.Succeeded, entry.Outcome);
            Assert.Equal("LegalEntityTimeSetting", entry.EntityType);
            Assert.Equal(LegalEntity, entry.EntityId);
            Assert.Equal(TimeEntryModule.AuditSourceModule, entry.SourceModule);
            Assert.Equal((object)LegalEntity, entry.Metadata["legalEntityId"]);
            Assert.Equal((object)PoolAdmin, entry.Metadata["changedByUserId"]);
        });
        // The keys are there even when the value is "no zone": a missing old value is not the same as an empty one.
        Assert.All(entries, entry => Assert.True(entry.Metadata.ContainsKey("previousTimeZoneId"), "previousTimeZoneId"));
        Assert.Equal(
            [(null, "Europe/Madrid"), ("Europe/Madrid", "Atlantic/Canary"), ("Atlantic/Canary", null)],
            entries.Select(e => ((string?)e.Metadata["previousTimeZoneId"], (string?)e.Metadata["timeZoneId"])).ToArray());
    }
}
