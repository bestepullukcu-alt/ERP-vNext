using System.Net;
using System.Text.Json;
using Diten.Platform.Application.Features.TimeEntry;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;
using TimeEntryRow = Diten.Platform.Domain.Entities.TimeEntry.TimeEntry;

namespace Diten.Platform.Application.Tests.TimeEntry;

/// <summary>
/// MOD-0280-FU01 T1b D8 / T-16 — meeting suggestions: only the person's ACCEPTED, ended meetings are offered, at their
/// scheduled length rounded to 15; nothing becomes time without "I attended"; the minutes' CURRENT word decides the badge
/// (confirmed / withdrawn / conflict) on every read, so a minutes correction is picked up without anything stored.
/// </summary>
[Collection(TimeEntryMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TimeSuggestionHttpMongoTests : TimerScenario
{
    private const string MeetingCategory = "INTERNAL_MEETING";

    /// <summary>After the end of a three-day meeting that started on Monday or Tuesday of the current week.</summary>
    private static readonly DateTimeOffset Friday = new(2026, 10, 9, 12, 0, 0, TimeSpan.Zero);

    public TimeSuggestionHttpMongoTests(TimeEntryMongoFixture fixture) : base(fixture)
    {
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await SeedCategoryAsync(Tenant, MeetingCategory);
    }

    /// <summary>A meeting on Tuesday 2026-10-06, 10:00–10:50 Istanbul (ended before the Wednesday clock).</summary>
    private Task<Guid> SeedMeetingAsync(
        InvitationResponse response, AttendanceStatus? attendance = null, int startHour = 10, int minutes = 50,
        MeetingLifecycle lifecycle = MeetingLifecycle.Scheduled, int day = 6, Guid? tenant = null)
    {
        var start = IstanbulLocal(2026, 10, day, startHour, 0);
        return SeedMeetingAtAsync(start, start.AddMinutes(minutes), response, attendance, lifecycle, tenant);
    }

    /// <summary>A meeting between two instants, given in UTC (Mongo keeps the offset it is given).</summary>
    private async Task<Guid> SeedMeetingAtAsync(
        DateTimeOffset start, DateTimeOffset end, InvitationResponse response = InvitationResponse.Accepted,
        AttendanceStatus? attendance = null, MeetingLifecycle lifecycle = MeetingLifecycle.Scheduled, Guid? tenant = null)
    {
        var id = Guid.NewGuid();
        await Collection<Meeting>(PlatformCollections.MeetingMeetings).InsertOneAsync(new Meeting
        {
            Id = id,
            TenantId = tenant ?? Tenant,
            Title = "Weekly sync",
            MeetingTypeId = Guid.NewGuid(),
            StartAt = start,
            EndAt = end,
            OrganizerUserId = Manager,
            IdempotencyKey = "k-" + id.ToString("N"),
            Lifecycle = lifecycle
        });
        await Collection<MeetingAttendee>(PlatformCollections.MeetingAttendees).InsertOneAsync(new MeetingAttendee
        {
            TenantId = tenant ?? Tenant, MeetingId = id, UserId = Person, InvitationResponse = response, AttendanceStatus = attendance
        });
        return id;
    }

    private Task SetAttendanceAsync(Guid meetingId, AttendanceStatus? status)
        => Collection<MeetingAttendee>(PlatformCollections.MeetingAttendees).UpdateOneAsync(
            a => a.MeetingId == meetingId && a.UserId == Person,
            Builders<MeetingAttendee>.Update.Set(a => a.AttendanceStatus, status));

    private Task SetMeetingEndAsync(Guid meetingId, DateTimeOffset end)
        => Collection<Meeting>(PlatformCollections.MeetingMeetings).UpdateOneAsync(
            m => m.Id == meetingId, Builders<Meeting>.Update.Set(m => m.EndAt, end));

    private async Task<List<JsonElement>> SuggestionsAsync(string weekKey = CurrentWeek)
    {
        var week = await GetWeekAsync(weekKey);
        Ok(week);
        return week.Data.GetProperty("suggestions").EnumerateArray().ToList();
    }

    private async Task<ApiResult> AcceptAsync(Guid suggestionId, object? body = null)
        => await Host.PostAsync($"/api/v1/time-entry/weeks/{CurrentWeek}/suggestions/{suggestionId}/accept", PersonToken(),
            body ?? new { expectedVersion = await VersionAsync() });

    private Task<ApiResult> DismissAsync(Guid suggestionId)
        => Host.PostAsync($"/api/v1/time-entry/weeks/{CurrentWeek}/suggestions/{suggestionId}/dismiss", PersonToken());

    private Task<List<TimeSuggestion>> DecisionsAsync()
        => Collection<TimeSuggestion>(PlatformCollections.TimeEntrySuggestions).Find(s => s.TenantId == Tenant).ToListAsync();

    /// <summary>The server does not know the suggestion: accept and dismiss are both 404.</summary>
    private async Task AssertSuggestionUnknownAsync(Guid suggestionId)
    {
        var accept = await AcceptAsync(suggestionId);
        Assert.Equal(HttpStatusCode.NotFound, accept.Status);
        Assert.Equal(TimeEntryReasonCodes.SuggestionNotFound, accept.ReasonCode);
        var dismiss = await DismissAsync(suggestionId);
        Assert.Equal(HttpStatusCode.NotFound, dismiss.Status);
        Assert.Equal(TimeEntryReasonCodes.SuggestionNotFound, dismiss.ReasonCode);
    }

    private async Task AssertNoRowAndNoWeekAsync()
    {
        Assert.Equal(0, await VersionAsync());
        Assert.Empty(await StoredWeeksAsync());
        Assert.Equal(0, await Collection<TimeEntryRow>(PlatformCollections.TimeEntryEntries).CountDocumentsAsync(e => e.TenantId == Tenant));
    }

    /// <summary>The same meeting is offered while it is 2 hours long, then made <paramref name="length"/> long.</summary>
    private async Task AssertNotSuggestedAndNothingWrittenAsync(TimeSpan length)
    {
        Host.Clock.UtcNow = Friday;
        var start = IstanbulLocal(2026, 10, 5, 10, 0);
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(2));
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();

        await SetMeetingEndAsync(meeting, start + length);

        Assert.Empty(await SuggestionsAsync());
        await AssertSuggestionUnknownAsync(id);
        Assert.Empty(await DecisionsAsync());
        await AssertNoRowAndNoWeekAsync();
    }

    [Fact]
    public async Task Only_accepted_ended_uncancelled_meetings_are_suggested_and_reading_writes_nothing()
    {
        var accepted = await SeedMeetingAsync(InvitationResponse.Accepted);
        await SeedMeetingAsync(InvitationResponse.Pending);
        await SeedMeetingAsync(InvitationResponse.Declined);
        await SeedMeetingAsync(InvitationResponse.Accepted, lifecycle: MeetingLifecycle.Cancelled);
        await SeedMeetingAsync(InvitationResponse.Accepted, startHour: 13, day: 7); // today 13:00 — not ended at 12:00
        await SeedMeetingAsync(InvitationResponse.Accepted, tenant: OtherTenant);

        var first = await SuggestionsAsync();
        var again = await SuggestionsAsync();

        var suggestion = Assert.Single(first);
        Assert.Equal(accepted, suggestion.GetProperty("meetingId").GetGuid());
        Assert.Equal(45, suggestion.GetProperty("proposedMinutes").GetInt32()); // 50 → nearest 15
        Assert.Equal("2026-10-06", suggestion.GetProperty("localDate").GetString());
        Assert.Equal("Open", suggestion.GetProperty("state").GetString());
        Assert.Equal(suggestion.GetProperty("id").GetGuid(), Assert.Single(again).GetProperty("id").GetGuid()); // stable id

        Assert.Equal(0, await Collection<TimeSuggestion>(PlatformCollections.TimeEntrySuggestions).CountDocumentsAsync(s => s.TenantId == Tenant));
        Assert.Empty(await StoredWeeksAsync());
    }

    [Fact]
    public async Task Accepting_writes_a_meeting_row_to_the_draft_and_a_second_decision_is_refused()
    {
        var meeting = await SeedMeetingAsync(InvitationResponse.Accepted);
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();

        var accepted = await AcceptAsync(id);
        Ok(accepted);

        var row = Assert.Single((await GetWeekAsync()).Data.GetProperty("entries").EnumerateArray());
        Assert.Equal("Meeting", row.GetProperty("source").GetString());
        Assert.Equal(MeetingCategory, row.GetProperty("categoryCode").GetString());
        Assert.Equal(45, row.GetProperty("durationMinutes").GetInt32());
        var stored = Assert.Single(await Collection<TimeSuggestion>(PlatformCollections.TimeEntrySuggestions)
            .Find(s => s.TenantId == Tenant).ToListAsync());
        Assert.Equal((id, meeting), (stored.Id, stored.MeetingId));
        Assert.Single(Host.Audit.Requests, r => r.EntityType == "TimeSuggestion");

        var twice = await AcceptAsync(id);
        Assert.Equal(HttpStatusCode.Conflict, twice.Status);
        Assert.Equal(TimeEntryReasonCodes.SuggestionAlreadyDecided, twice.ReasonCode);
    }

    /// <summary>WP-WCN-TASK-REQUEST-01 FIX2 — a suggestion booked onto a task is new time on it: the person a request
    /// waits on answers it first, the same rule as a typed row.</summary>
    [Fact]
    public async Task A_suggestion_cannot_be_booked_onto_a_request_still_waiting_for_the_persons_answer()
    {
        await SeedMeetingAsync(InvitationResponse.Accepted);
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, creator: Stranger, lifecycle: Diten.Platform.Domain.Enums.Tasks.TaskLifecycle.Open);
        await Collection<Diten.Platform.Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems).UpdateOneAsync(t => t.Id == task,
            Builders<Diten.Platform.Domain.Entities.Tasks.TaskItem>.Update
                .Set(t => t.AssignmentTarget, Diten.Platform.Domain.Enums.Tasks.TaskAssignmentTarget.Offered)
                .Set(t => t.AssigneeUserId, null)
                .Set(t => t.OfferedToUserId, Person)
                .Set(t => t.IsRequest, true)
                .Set(t => t.RequestOriginUnitId, Unit));

        var booked = await AcceptAsync(id, new { expectedVersion = await VersionAsync(), taskItemId = task, categoryCode = (string?)null });

        Assert.Equal(HttpStatusCode.BadRequest, booked.Status);
        Assert.Equal(TimeEntryReasonCodes.TargetInvalid, booked.ReasonCode);
        Assert.Empty((await GetWeekAsync()).Data.GetProperty("entries").EnumerateArray());
    }

    [Fact]
    public async Task Minutes_saying_absent_withdraw_an_unaccepted_suggestion()
    {
        var meeting = await SeedMeetingAsync(InvitationResponse.Accepted);
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();

        await SetAttendanceAsync(meeting, AttendanceStatus.Absent);

        Assert.Empty(await SuggestionsAsync());
        var accept = await AcceptAsync(id);
        Assert.Equal(HttpStatusCode.Conflict, accept.Status);
        Assert.Equal(TimeEntryReasonCodes.SuggestionWithdrawn, accept.ReasonCode);
    }

    [Fact]
    public async Task An_accepted_row_the_minutes_contradict_is_flagged_to_the_person_and_a_correction_is_picked_up()
    {
        var meeting = await SeedMeetingAsync(InvitationResponse.Accepted);
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        Ok(await AcceptAsync(id));

        await SetAttendanceAsync(meeting, AttendanceStatus.Excused);
        var flagged = (await GetWeekAsync()).Data;
        Assert.True(Assert.Single(flagged.GetProperty("entries").EnumerateArray()).GetProperty("minutesConflict").GetBoolean());
        Assert.Equal("conflict", Assert.Single(flagged.GetProperty("suggestions").EnumerateArray()).GetProperty("minutesStatus").GetString());

        // The minutes are corrected to Present (MOD-0357 re-runs its attendance sync): nothing here stored the badge.
        await SetAttendanceAsync(meeting, AttendanceStatus.Present);
        var corrected = (await GetWeekAsync()).Data;
        Assert.False(Assert.Single(corrected.GetProperty("entries").EnumerateArray()).GetProperty("minutesConflict").GetBoolean());
        Assert.Equal("confirmed", Assert.Single(corrected.GetProperty("suggestions").EnumerateArray()).GetProperty("minutesStatus").GetString());
    }

    [Fact]
    public async Task Dismissing_writes_no_time_and_the_suggestion_is_not_offered_again_as_open()
    {
        await SeedMeetingAsync(InvitationResponse.Accepted);
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();

        Ok(await Host.PostAsync($"/api/v1/time-entry/weeks/{CurrentWeek}/suggestions/{id}/dismiss", PersonToken()));

        Assert.Equal("Dismissed", Assert.Single(await SuggestionsAsync()).GetProperty("state").GetString());
        Assert.Empty(await StoredWeeksAsync());
        var accept = await AcceptAsync(id, new { expectedVersion = 0 });
        Assert.Equal(TimeEntryReasonCodes.SuggestionAlreadyDecided, accept.ReasonCode);
    }

    [Fact]
    public async Task Two_meetings_on_one_day_are_two_rows_and_a_minutes_conflict_flags_only_its_own()
    {
        var first = await SeedMeetingAsync(InvitationResponse.Accepted, startHour: 10, minutes: 30);
        var second = await SeedMeetingAsync(InvitationResponse.Accepted, startHour: 14, minutes: 60);
        var ids = (await SuggestionsAsync()).ToDictionary(s => s.GetProperty("meetingId").GetGuid(), s => s.GetProperty("id").GetGuid());

        Ok(await AcceptAsync(ids[first]));
        Ok(await AcceptAsync(ids[second]));
        await SetAttendanceAsync(second, AttendanceStatus.Absent);

        var rows = (await GetWeekAsync()).Data.GetProperty("entries").EnumerateArray()
            .ToDictionary(r => r.GetProperty("durationMinutes").GetInt32());
        Assert.Equal(2, rows.Count);
        Assert.False(rows[30].GetProperty("minutesConflict").GetBoolean());
        Assert.True(rows[60].GetProperty("minutesConflict").GetBoolean());
        Assert.Equal(first.ToString(), rows[30].GetProperty("sourceRef").GetString());
    }

    // ── DL-12 (D8-L) — a meeting that lasted more than 16 hours gives no suggestion ──────────────────────────────

    [Fact]
    public async Task A_meeting_of_exactly_16_hours_is_suggested_at_960_minutes()
    {
        var start = IstanbulLocal(2026, 10, 5, 10, 0);
        await SeedMeetingAtAsync(start, start.AddHours(16));

        var suggestion = Assert.Single(await SuggestionsAsync());

        Assert.Equal(960, suggestion.GetProperty("proposedMinutes").GetInt32());
        Assert.Equal("2026-10-05", suggestion.GetProperty("localDate").GetString());
    }

    /// <summary>D8L-1 — 28 → 29 March 2026 in Madrid, clocks forward: 16 hours elapsed, 17 on the wall.</summary>
    [Fact]
    public async Task Sixteen_elapsed_hours_are_suggested_on_the_night_the_clocks_go_forward()
    {
        await SetTenantZoneAsync("Europe/Madrid");
        Host.Clock.UtcNow = new DateTimeOffset(2026, 3, 30, 12, 0, 0, TimeSpan.Zero);
        var start = new DateTimeOffset(2026, 3, 28, 17, 0, 0, TimeSpan.Zero); // 18:00 in Madrid (UTC+1)
        await SeedMeetingAtAsync(start, start.AddHours(16));                  // 11:00 the next day (UTC+2)

        var week = await GetWeekAsync("2026-W13");
        Ok(week);

        Assert.Equal("Europe/Madrid", week.Data.GetProperty("timeZoneId").GetString());
        var suggestion = Assert.Single(week.Data.GetProperty("suggestions").EnumerateArray());
        Assert.Equal(960, suggestion.GetProperty("proposedMinutes").GetInt32());
        Assert.Equal("2026-03-28", suggestion.GetProperty("localDate").GetString());
    }

    /// <summary>D8L-1 — 24 → 25 October 2026 in Madrid, clocks back: 16 h 30 elapsed is over, although the wall shows
    /// 15 h 30.</summary>
    [Fact]
    public async Task Sixteen_and_a_half_elapsed_hours_are_not_suggested_on_the_night_the_clocks_go_back()
    {
        await SetTenantZoneAsync("Europe/Madrid");
        Host.Clock.UtcNow = new DateTimeOffset(2026, 10, 26, 12, 0, 0, TimeSpan.Zero);
        var start = new DateTimeOffset(2026, 10, 24, 16, 0, 0, TimeSpan.Zero); // 18:00 in Madrid (UTC+2)
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(16));
        var week = await GetWeekAsync("2026-W43");
        Ok(week);
        Assert.Equal("Europe/Madrid", week.Data.GetProperty("timeZoneId").GetString());
        Assert.Equal(960, Assert.Single(week.Data.GetProperty("suggestions").EnumerateArray()).GetProperty("proposedMinutes").GetInt32());

        await SetMeetingEndAsync(meeting, start.AddHours(16.5)); // 09:30 the next day (UTC+1)

        Assert.Empty(await SuggestionsAsync("2026-W43"));
    }

    [Fact]
    public Task A_meeting_of_16_hours_and_1_minute_is_not_suggested_and_its_id_is_unknown()
        => AssertNotSuggestedAndNothingWrittenAsync(TimeSpan.FromMinutes(16 * 60 + 1));

    [Fact]
    public Task A_meeting_of_three_days_is_not_suggested_and_its_id_is_unknown()
        => AssertNotSuggestedAndNothingWrittenAsync(TimeSpan.FromDays(3));

    [Fact]
    public async Task A_dismissed_suggestion_whose_meeting_grew_past_16_hours_is_unknown_not_already_decided()
    {
        var start = IstanbulLocal(2026, 10, 6, 10, 0);
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(2));
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        Ok(await DismissAsync(id));

        await SetMeetingEndAsync(meeting, start.AddMinutes(16 * 60 + 1));

        Assert.Empty(await SuggestionsAsync());
        await AssertSuggestionUnknownAsync(id);
        Assert.Single(await DecisionsAsync());
        await AssertNoRowAndNoWeekAsync();
    }

    [Fact]
    public async Task Past_16_hours_answers_unknown_before_what_the_minutes_say()
    {
        var start = IstanbulLocal(2026, 10, 6, 10, 0);
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(2));
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        await SetAttendanceAsync(meeting, AttendanceStatus.Absent);
        Assert.Equal(TimeEntryReasonCodes.SuggestionWithdrawn, (await AcceptAsync(id)).ReasonCode);

        await SetMeetingEndAsync(meeting, start.AddMinutes(16 * 60 + 1));

        await AssertSuggestionUnknownAsync(id);
        Assert.Empty(await DecisionsAsync());
        await AssertNoRowAndNoWeekAsync();
    }

    /// <summary>D8L-3 — a meeting over midnight is not split: one suggestion, on the day it started.</summary>
    [Fact]
    public async Task A_meeting_over_midnight_is_one_suggestion_on_its_start_day_and_none_in_the_next_week()
    {
        var start = IstanbulLocal(2026, 10, 4, 22, 0);      // Sunday, W40
        await SeedMeetingAtAsync(start, start.AddHours(4)); // ends Monday 02:00, W41

        var suggestion = Assert.Single(await SuggestionsAsync("2026-W40"));

        Assert.Equal(240, suggestion.GetProperty("proposedMinutes").GetInt32());
        Assert.Equal("2026-10-04", suggestion.GetProperty("localDate").GetString());
        Assert.Empty(await SuggestionsAsync(CurrentWeek));
    }

    /// <summary>D8L-4 — what the person accepted stays theirs when the meeting is later made longer than the bound.</summary>
    [Fact]
    public async Task An_accepted_meeting_made_longer_than_16_hours_keeps_its_suggestion_row_and_minutes_flag()
    {
        var start = IstanbulLocal(2026, 10, 6, 10, 0);
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(16));
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        Ok(await AcceptAsync(id));
        var before = (await GetWeekAsync()).Data;

        await SetMeetingEndAsync(meeting, start.AddDays(3));
        Host.Clock.UtcNow = Friday;
        var after = (await GetWeekAsync()).Data;

        foreach (var part in new[] { "suggestions", "entries", "version", "totalMinutes" })
        {
            Assert.Equal(before.GetProperty(part).GetRawText(), after.GetProperty(part).GetRawText());
        }

        Assert.Equal(960, after.GetProperty("totalMinutes").GetInt32());
        Assert.Equal("Accepted", Assert.Single(after.GetProperty("suggestions").EnumerateArray()).GetProperty("state").GetString());
        Assert.Equal(960, Assert.Single(after.GetProperty("entries").EnumerateArray()).GetProperty("durationMinutes").GetInt32());
        var stored = Assert.Single(await DecisionsAsync());
        Assert.Equal((id, meeting, 960), (stored.Id, stored.MeetingId, stored.ProposedMinutes));

        await SetAttendanceAsync(meeting, AttendanceStatus.Absent);
        var flagged = (await GetWeekAsync()).Data;
        Assert.True(Assert.Single(flagged.GetProperty("entries").EnumerateArray()).GetProperty("minutesConflict").GetBoolean());
        Assert.Equal("conflict", Assert.Single(flagged.GetProperty("suggestions").EnumerateArray()).GetProperty("minutesStatus").GetString());
    }

    /// <summary>D8L-5 — accepted while short, then made longer than the bound: the row keeps its minutes and the decision
    /// stands.</summary>
    [Fact]
    public async Task An_accepted_short_meeting_made_longer_than_16_hours_keeps_its_row_and_stays_decided()
    {
        var start = IstanbulLocal(2026, 10, 6, 10, 0);
        var meeting = await SeedMeetingAtAsync(start, start.AddHours(2));
        var id = Assert.Single(await SuggestionsAsync()).GetProperty("id").GetGuid();
        Ok(await AcceptAsync(id));

        await SetMeetingEndAsync(meeting, start.AddHours(20));

        var row = Assert.Single((await GetWeekAsync()).Data.GetProperty("entries").EnumerateArray());
        Assert.Equal(120, row.GetProperty("durationMinutes").GetInt32());
        var again = await AcceptAsync(id);
        Assert.Equal(HttpStatusCode.Conflict, again.Status);
        Assert.Equal(TimeEntryReasonCodes.SuggestionAlreadyDecided, again.ReasonCode);
    }
}
