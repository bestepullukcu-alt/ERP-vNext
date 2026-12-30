using System.Net;
using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.TimeEntry;
using Diten.Platform.Application.Features.TimeEntry.Adapters;
using Diten.Platform.Application.Features.TimeEntry.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Enums.TimeEntry;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using TimeEntryRow = Diten.Platform.Domain.Entities.TimeEntry.TimeEntry;

namespace Diten.Platform.Application.Tests.TimeEntry;

/// <summary>
/// MOD-0280-FU01 T1b — the timer on the wire, over a real (disposable) MongoDB: the MOD-0024 hook (T-02, T-04, T-05's
/// "another person's act"), one running timer per person under a race (T-03), the legal-entity switch (T-20), timer
/// controls that never touch the task, switch + undo, and tenant isolation.
/// </summary>
[Collection(TimeEntryMongoCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TimerHttpMongoTests : TimerScenario
{
    private readonly ClockFaults _faults = new();
    private readonly CapturedLogs _logs = new();
    private readonly CallHook _segmentCalls = new();

    public TimerHttpMongoTests(TimeEntryMongoFixture fixture) : base(fixture)
    {
    }

    protected override void ConfigureHost(IServiceCollection services)
    {
        services.AddSingleton<ILoggerProvider>(_logs);
        _faults.Wire(services);
        services.AddScoped<TimerSegmentRepository>();
        services.AddScoped<ITimerSegmentRepository>(sp =>
            _segmentCalls.Wrap<ITimerSegmentRepository>(sp.GetRequiredService<TimerSegmentRepository>()));
    }

    // ── The hook: start ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Starting_a_task_on_the_wire_starts_the_holders_timer_on_it()
    {
        await EnableTimerAsync();
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Planned);

        Ok(await TaskVerbAsync(task, "start"));

        var segment = Assert.Single(await SegmentsAsync());
        Assert.True(segment.IsRunning);
        Assert.Equal(task, segment.TaskItemId);
        Assert.Equal(TimerStartSource.TaskStarted, segment.StartSource);
        Assert.Equal(Assert.Single(await TransitionsAsync(task), t => t.Kind == TaskTransitionKind.Started).Id, segment.StartTransitionId);
        Assert.Equal(Wednesday, segment.StartedAtUtc); // the server's clock, never the request's
        Assert.Equal(new DateOnly(2026, 10, 7), segment.LocalDate);

        var timer = await GetTimerAsync();
        Ok(timer);
        Assert.Equal(task, timer.Data.GetProperty("running").GetProperty("taskItemId").GetGuid());
    }

    [Fact]
    public async Task The_same_transition_observed_twice_starts_one_segment()
    {
        await EnableTimerAsync();
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Planned);
        Ok(await TaskVerbAsync(task, "start"));
        var started = Assert.Single(await TransitionsAsync(task), t => t.Kind == TaskTransitionKind.Started);

        // The replay arrives after the timer was stopped and a category was started: it must neither start the task's
        // timer again nor switch away from the category.
        Ok(await StopTimerAsync());
        Ok(await StartTimerAsync(category: Category));
        await ObserveAsync(new TaskTransitionObservation(
            Tenant, task, started.Id, TaskTransitionKind.Started, TaskLifecycle.Planned, TaskLifecycle.InProgress,
            Person, Person, Person, started.CreatedAt));

        var segments = await SegmentsAsync();
        Assert.Single(segments, s => s.StartTransitionId == started.Id);
        Assert.Equal(Category, Assert.Single(segments, s => s.IsRunning).CategoryCode);
    }

    [Fact]
    public async Task Another_persons_start_of_my_task_does_not_start_my_timer()
    {
        await EnableTimerAsync();
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Planned);

        await ChokePointAsync(task, TaskTransitionKind.Started, Manager, t => t.Lifecycle = TaskLifecycle.InProgress);

        Assert.Empty(await SegmentsAsync());
        Assert.Empty(await SegmentsAsync(Manager));
    }

    [Fact]
    public async Task Resuming_from_waiting_restarts_the_timer_as_a_resume()
    {
        await EnableTimerAsync();
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Waiting);

        await ChokePointAsync(task, TaskTransitionKind.Resumed, Person, t => t.Lifecycle = TaskLifecycle.InProgress);

        Assert.Equal(TimerStartSource.TaskResumed, Assert.Single(await SegmentsAsync()).StartSource);
    }

    // ── The hook: stop — state-based, every kind that leaves InProgress or moves the holder ─────────────────────

    public static TheoryData<TaskTransitionKind, TaskLifecycle, bool> StopKinds => new()
    {
        { TaskTransitionKind.Waiting, TaskLifecycle.Waiting, false },
        { TaskTransitionKind.SubmittedForReview, TaskLifecycle.PendingReview, false },
        { TaskTransitionKind.Completed, TaskLifecycle.Done, false },
        { TaskTransitionKind.Cancelled, TaskLifecycle.Cancelled, false },
        { TaskTransitionKind.Released, TaskLifecycle.InProgress, true },
        { TaskTransitionKind.Returned, TaskLifecycle.InProgress, true },
        { TaskTransitionKind.Reassigned, TaskLifecycle.InProgress, true },
        // An undeclared write that moved the task is still seen — the rule reads state, not the kind.
        { TaskTransitionKind.Unknown, TaskLifecycle.Waiting, false }
    };

    [Theory]
    [MemberData(nameof(StopKinds))]
    public async Task Every_write_that_ends_the_holders_run_stops_the_timer(
        TaskTransitionKind kind, TaskLifecycle to, bool holderMoves)
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(45);

        await ChokePointAsync(TaskA, kind, Person, t =>
        {
            t.Lifecycle = to;
            if (holderMoves)
            {
                t.AssigneeUserId = kind == TaskTransitionKind.Released ? null : SecondPerson;
            }
        });

        var segment = Assert.Single(await SegmentsAsync());
        Assert.False(segment.IsRunning);
        Assert.Equal(TimerStopReason.TaskTransition, segment.StopReason);
        Assert.Equal(45 * 60, segment.DurationSeconds);
        Assert.NotNull(segment.StopTransitionId);
        Assert.Equal(0, await RunningCountAsync(SecondPerson)); // reassigning never starts the new holder's timer
    }

    [Fact]
    public async Task Completing_the_task_on_the_wire_stops_the_timer_and_writes_its_draft()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(50);

        Ok(await TaskVerbAsync(TaskA, "complete"));

        var segment = Assert.Single(await SegmentsAsync());
        Assert.Equal(TimerStopReason.TaskTransition, segment.StopReason);
        var week = await GetWeekAsync();
        var row = Assert.Single(week.Data.GetProperty("entries").EnumerateArray());
        Assert.Equal("Timer", row.GetProperty("source").GetString());
        Assert.Equal(45, row.GetProperty("durationMinutes").GetInt32()); // 50 min → nearest 15
    }

    [Fact]
    public async Task A_task_edit_that_moves_nothing_touches_no_timer_and_audits_nothing()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        var audits = Host.Audit.Requests.Count;

        await ChokePointAsync(TaskA, TaskTransitionKind.Edited, Person, t => t.Title = "renamed");

        Assert.True(Assert.Single(await SegmentsAsync()).IsRunning);
        Assert.Equal(audits, Host.Audit.Requests.Count);
    }

    // ── Timer controls ──────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Timer_controls_never_write_a_task_transition_and_never_change_the_lifecycle()
    {
        await EnableTimerAsync();
        var before = await TransitionsAsync(TaskA);

        Ok(await StartTimerAsync(TaskA));
        Ok(await StopTimerAsync());

        Assert.Equal(before.Count, (await TransitionsAsync(TaskA)).Count);
        Assert.Equal(TaskLifecycle.InProgress,
            (await Collection<Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems).Find(t => t.Id == TaskA).SingleAsync()).Lifecycle);
    }

    [Fact]
    public async Task A_task_the_caller_does_not_hold_or_that_is_not_in_progress_is_refused()
    {
        await EnableTimerAsync();
        var foreign = Guid.NewGuid();
        await SeedTaskAsync(Tenant, foreign, assignee: SecondPerson);
        var planned = Guid.NewGuid();
        await SeedTaskAsync(Tenant, planned, lifecycle: TaskLifecycle.Planned);

        Assert.Equal(TimeEntryReasonCodes.TimerTaskNotHeld, (await StartTimerAsync(foreign)).ReasonCode);
        Assert.Equal(TimeEntryReasonCodes.TimerTaskNotHeld, (await StartTimerAsync(Guid.NewGuid())).ReasonCode); // same answer
        Assert.Equal(TimeEntryReasonCodes.TimerTaskNotInProgress, (await StartTimerAsync(planned)).ReasonCode);
        Assert.Equal(TimeEntryReasonCodes.TargetInvalid, (await StartTimerAsync(TaskA, Category)).ReasonCode);
        Assert.Empty(await SegmentsAsync());
    }

    [Fact]
    public async Task Starting_another_target_switches_and_the_switch_can_be_undone_from_now()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(20);

        var switched = await StartTimerAsync(TaskB);
        Ok(switched);
        var token = switched.Data.GetProperty("timer").GetProperty("running").GetProperty("switchToken").GetGuid();
        var a = Assert.Single(await SegmentsAsync(), s => s.TaskItemId == TaskA);
        Assert.Equal(TimerStopReason.Switch, a.StopReason);

        Host.Clock.UtcNow = Wednesday.AddMinutes(20).AddSeconds(40);
        var undone = await Host.PostAsync("/api/v1/time-entry/timer/undo-switch", PersonToken(), new { switchToken = token });
        Ok(undone);

        var segments = await SegmentsAsync();
        var running = Assert.Single(segments, s => s.IsRunning);
        Assert.Equal(TaskA, running.TaskItemId);
        Assert.Equal(TimerStartSource.UndoSwitch, running.StartSource);
        Assert.Equal(Wednesday.AddMinutes(20).AddSeconds(40), running.StartedAtUtc); // not backdated
        Assert.Null(running.SwitchToken);                                              // an undo cannot be undone
        Assert.Equal(40, Assert.Single(segments, s => s.TaskItemId == TaskB).DurationSeconds);
    }

    [Fact]
    public async Task An_undo_after_its_window_is_refused()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        var switched = await StartTimerAsync(TaskB);
        var token = switched.Data.GetProperty("timer").GetProperty("running").GetProperty("switchToken").GetGuid();

        Host.Clock.UtcNow = Wednesday.AddSeconds(61);
        var late = await Host.PostAsync("/api/v1/time-entry/timer/undo-switch", PersonToken(), new { switchToken = token });

        Assert.Equal(HttpStatusCode.Conflict, late.Status);
        Assert.Equal(TimeEntryReasonCodes.TimerUndoExpired, late.ReasonCode);
    }

    // ── T-03: one running timer per person under a race ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Twenty_parallel_starts_leave_exactly_one_running_segment()
    {
        await EnableTimerAsync();
        var token = PersonToken();

        var results = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(i => StartTimerAsync(i % 2 == 0 ? TaskA : TaskB, token: token)));

        Assert.All(results, r => Assert.Contains(r.Status, new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }));
        Assert.Equal(1, await RunningCountAsync());
    }

    // ── T-20 / D12: the legal-entity switch ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task With_no_switch_row_the_timer_is_off_task_start_still_works_and_manual_entry_still_works()
    {
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Planned);

        var start = await StartTimerAsync(TaskA);
        Assert.Equal(HttpStatusCode.Conflict, start.Status);
        Assert.Equal(TimeEntryReasonCodes.TimerDisabledForLegalEntity, start.ReasonCode);

        Ok(await TaskVerbAsync(task, "start"));                // the task moves…
        Assert.Empty(await SegmentsAsync());                  // …with no timer

        var timer = await GetTimerAsync();
        Assert.False(timer.Data.GetProperty("timerEnabled").GetBoolean());
        Ok(await SaveFreshAsync(CurrentWeek, Row(Monday, 60, TaskA)));
    }

    [Fact]
    public async Task Switching_the_legal_entity_off_closes_running_timers_at_the_switch_time()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(30);

        var version = (await Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .Find(s => s.TenantId == Tenant).SingleAsync()).Version;
        Ok(await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}", AdminToken(),
            new { expectedVersion = version, timerEnabled = false, reason = (string?)null }));

        var segment = Assert.Single(await SegmentsAsync());
        Assert.Equal(TimerStopReason.SwitchedOff, segment.StopReason);
        Assert.Equal(30 * 60, segment.DurationSeconds);
    }

    // ── DL-11 / CZ-3: the company's time zone is not the switch ─────────────────────────────────────────────────

    [Fact]
    public async Task Changing_the_company_time_zone_leaves_the_switch_and_the_running_timer_as_they_are()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        var settings = Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings);
        var before = await settings.Find(s => s.TenantId == Tenant).SingleAsync();
        Host.Clock.UtcNow = Wednesday.AddMinutes(20);

        Ok(await Host.PutAsync($"/api/v1/time-entry/settings/legal-entities/{LegalEntity}/time-zone", AdminToken(),
            new { expectedVersion = before.Version, timeZoneId = "Europe/Madrid" }));

        var segment = Assert.Single(await SegmentsAsync());
        Assert.True(segment.IsRunning);
        Assert.Null(segment.StoppedAtUtc);
        var timer = await GetTimerAsync();
        Ok(timer);
        Assert.Equal(TaskA, timer.Data.GetProperty("running").GetProperty("taskItemId").GetGuid());
        Assert.Equal(1, await RunningCountAsync()); // and the read after it did not close it either
        var after = await settings.Find(s => s.TenantId == Tenant).SingleAsync();
        Assert.Equal("Europe/Madrid", after.TimeZoneId);
        Assert.True(after.TimerEnabled);
        Assert.Equal(before.ChangedAtUtc, after.ChangedAtUtc);
        Assert.Equal(before.ChangedByUserId, after.ChangedByUserId);
        Assert.Equal(before.Reason, after.Reason);
    }

    // ── §13 "hook failed": the read reconciles ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_timer_whose_task_left_the_person_without_the_hook_is_closed_by_the_next_read()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(30);

        // The task moved behind the hook's back (a raw write — what a hook that threw leaves behind).
        await Collection<Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems).UpdateOneAsync(
            t => t.Id == TaskA, Builders<Domain.Entities.Tasks.TaskItem>.Update.Set(t => t.Lifecycle, TaskLifecycle.Done));

        var timer = await GetTimerAsync();
        Ok(timer);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, timer.Data.GetProperty("running").ValueKind);
        Assert.Equal(TimerStopReason.Reconcile, Assert.Single(await SegmentsAsync()).StopReason);
    }

    // ── D11 / tenant isolation ──────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Nobody_reads_anyone_elses_timer_and_another_tenant_sees_nothing()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));

        var manager = await GetTimerAsync(PersonToken(person: Manager));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, manager.Data.GetProperty("running").ValueKind);

        var sameUserOtherTenant = await GetTimerAsync(PersonToken(tenant: OtherTenant));
        Ok(sameUserOtherTenant);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, sameUserOtherTenant.Data.GetProperty("running").ValueKind);
        Assert.False(sameUserOtherTenant.Data.GetProperty("timerEnabled").GetBoolean());
        Assert.Equal(1, await RunningCountAsync()); // and the other tenant's read did not close it
    }

    [Fact]
    public async Task Every_timer_route_is_the_callers_own_no_route_takes_a_user_id()
    {
        var routes = typeof(Diten.Platform.API.Controllers.TimeEntryController).GetMethods()
            .SelectMany(m => m.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute), false)
                .Cast<Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute>()
                .Select(a => (Method: m, a.Template)))
            .Where(x => x.Template?.StartsWith("timer", StringComparison.Ordinal) == true)
            .ToList();

        Assert.Equal(4, routes.Count);
        Assert.All(routes, r => Assert.DoesNotContain(r.Method.GetParameters(), p => p.Name!.Contains("user", StringComparison.OrdinalIgnoreCase)));
        await Task.CompletedTask;
    }

    // ── DL-11 (CZ-7, CZ-8, CZ-11) — the person's local date cannot be known ─────────────────────────────────────

    private const string TenantZone = "UTC";

    /// <summary>T-51's world: the tenant on UTC, the person's company on Istanbul with its timer on. An unreadable zone
    /// answers the tenant's, as the real provider does.</summary>
    private async Task CompanyWorldAsync()
    {
        await SetTenantZoneAsync(TenantZone);
        await EnableTimerAsync();
        await Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings).UpdateOneAsync(
            s => s.TenantId == Tenant && s.LegalEntityId == LegalEntity,
            Builders<LegalEntityTimeSetting>.Update.Set(s => s.TimeZoneId, Zone));
    }

    [Fact]
    public async Task CZ7_a_start_on_an_unreadable_zone_is_503_and_the_running_timer_keeps_running()
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        var before = await ClockFaults.WrittenAsync(Fixture.Database);
        Host.Clock.UtcNow = Wednesday.AddMinutes(10);
        _faults.UnreadableAs = TenantZone;

        var refused = await StartTimerAsync(TaskA);

        ClockFaults.AssertRefused(refused);
        Assert.Equal(before, await ClockFaults.WrittenAsync(Fixture.Database));
        Assert.Equal(Category, Assert.Single(await SegmentsAsync(), s => s.IsRunning).CategoryCode);
        _faults.Heal();
        Ok(await StartTimerAsync(TaskA)); // the same request is a good one when the zone can be read
    }

    [Fact]
    public async Task CZ7_an_undo_on_an_unreadable_zone_is_503_and_the_switched_to_timer_keeps_running()
    {
        await CompanyWorldAsync();
        var token = await SwitchToTaskAsync();
        var before = await ClockFaults.WrittenAsync(Fixture.Database);
        _faults.UnreadableAs = TenantZone;

        var refused = await UndoAsync(token);

        ClockFaults.AssertRefused(refused);
        Assert.Equal(before, await ClockFaults.WrittenAsync(Fixture.Database));
        Assert.Equal(TaskA, Assert.Single(await SegmentsAsync(), s => s.IsRunning).TaskItemId);
        _faults.Heal();
        Ok(await UndoAsync(token));
    }

    [Theory]
    [InlineData("start", "seat")]
    [InlineData("start", "switch")]
    [InlineData("undo", "seat")]
    [InlineData("undo", "switch")]
    public async Task CZ7_a_start_or_undo_whose_seat_or_switch_cannot_be_read_is_503_not_timer_off(string write, string fails)
    {
        await CompanyWorldAsync();
        var token = await SwitchToTaskAsync();
        var before = await ClockFaults.WrittenAsync(Fixture.Database);
        _faults.Break(fails);

        var refused = write == "start" ? await StartTimerAsync(category: Category) : await UndoAsync(token);

        ClockFaults.AssertRefused(refused);
        Assert.Equal(before, await ClockFaults.WrittenAsync(Fixture.Database));
    }

    [Fact]
    public async Task CZ7_a_seat_read_that_fails_only_while_the_start_looks_at_the_running_timer_is_503()
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        var before = await ClockFaults.WrittenAsync(Fixture.Database);
        _faults.FailSeatReadsFrom(2); // the first is "may this person start?", the second is inside the pending-close look

        var refused = await StartTimerAsync(TaskA);

        ClockFaults.AssertRefused(refused);
        Assert.Equal(2, _faults.SeatReads);
        Assert.Equal(before, await ClockFaults.WrittenAsync(Fixture.Database));
    }

    [Fact]
    public async Task CZ7_a_start_that_has_already_closed_the_running_timer_is_409_when_the_switch_then_cannot_be_read()
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        var old = Assert.Single(await SegmentsAsync());
        Host.Clock.UtcNow = Wednesday.AddMinutes(10);
        var other = new TimerSegment
        {
            TenantId = Tenant, UserId = Person, CategoryCode = Category, StartedAtUtc = Host.Clock.UtcNow,
            LocalDate = old.LocalDate, TimeZoneId = old.TimeZoneId, WeekKey = old.WeekKey,
            StartSource = TimerStartSource.TimerControl, IsRunning = true, CreatedBy = Person.ToString()
        };
        // The first turn closes the running timer and loses its insert to a start made at the same moment; the second,
        // looking at that other segment, cannot read the switch.
        _segmentCalls.Before(nameof(ITimerSegmentRepository.TryStartAsync), _ => true, async () =>
        {
            await Collection<TimerSegment>(PlatformCollections.TimeEntryTimerSegments).InsertOneAsync(other);
            _faults.SwitchReadFails = true;
        });

        var refused = await StartTimerAsync(TaskA);

        Assert.True(refused.Status == HttpStatusCode.Conflict, refused.ToString());
        Assert.Equal(TimeEntryReasonCodes.TimerConcurrencyConflict, refused.ReasonCode);
        // Premise: the first start inserted once, this one tried once and lost.
        Assert.Equal(2, _segmentCalls.CallsTo(nameof(ITimerSegmentRepository.TryStartAsync)));
        var segments = await SegmentsAsync();
        Assert.False(segments.Single(s => s.Id == old.Id).IsRunning);
        Assert.Equal(other.Id, Assert.Single(segments, s => s.IsRunning).Id);
        Assert.DoesNotContain(segments, s => s.TaskItemId == TaskA);
        Assert.Equal(2, segments.Count);
    }

    [Fact]
    public async Task CZ7_starting_a_task_on_an_unreadable_zone_succeeds_without_a_timer_and_leaves_the_old_one_running()
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        var task = Guid.NewGuid();
        await SeedTaskAsync(Tenant, task, lifecycle: TaskLifecycle.Planned);
        _faults.UnreadableAs = TenantZone;

        Ok(await TaskVerbAsync(task, "start"));

        Assert.Equal(TaskLifecycle.InProgress, (await Collection<Domain.Entities.Tasks.TaskItem>(PlatformCollections.TaskItems)
            .Find(t => t.Id == task).SingleAsync()).Lifecycle);
        var segment = Assert.Single(await SegmentsAsync());
        Assert.True(segment.IsRunning);
        Assert.Equal(Category, segment.CategoryCode);
    }

    [Fact]
    public async Task CZ8_a_timer_stops_on_an_unreadable_zone_its_instants_are_kept_and_the_next_save_writes_its_row()
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        Host.Clock.UtcNow = Wednesday.AddMinutes(30);
        _faults.UnreadableAs = TenantZone;

        Ok(await StopTimerAsync());

        var segment = Assert.Single(await SegmentsAsync());
        Assert.False(segment.IsRunning);
        Assert.Equal((Wednesday, Wednesday.AddMinutes(30)), (segment.StartedAtUtc!.Value, segment.StoppedAtUtc!.Value));
        Assert.Null(segment.MinimisedAtUtc);
        Assert.Empty(await TimerRowsAsync());

        _faults.Heal();
        await SaveFreshAsync(CurrentWeek); // the save recomputes the week's timer drafts first
        Assert.Equal(30, Assert.Single(await TimerRowsAsync()).DurationMinutes);
    }

    [Theory]
    [InlineData("seat")]
    [InlineData("switch")]
    public async Task CZ8_a_timer_stops_when_the_seat_or_the_switch_cannot_be_read_and_the_warning_names_only_the_segment(string fails)
    {
        await CompanyWorldAsync();
        Ok(await StartTimerAsync(category: Category));
        var running = Assert.Single(await SegmentsAsync());
        Host.Clock.UtcNow = Wednesday.AddMinutes(30);
        _logs.Clear();
        _faults.Break(fails);

        var stopped = await StopTimerAsync();

        Ok(stopped);
        Assert.Equal(running.Id, stopped.Data.GetProperty("stoppedSegmentId").GetGuid());
        var timer = stopped.Data.GetProperty("timer");
        Assert.True(timer.GetProperty("timerEnabled").GetBoolean()); // never "switched off" for something unread
        Assert.Equal(JsonValueKind.Null, timer.GetProperty("running").ValueKind);
        Assert.Equal(0, timer.GetProperty("closedAtMidnightYesterday").GetArrayLength());
        Assert.False(Assert.Single(await SegmentsAsync()).IsRunning);

        var line = Assert.Single(_logs.Starting("time-entry.timer.stop.read_failed"));
        Assert.Equal(typeof(StopTimerHandler).FullName, line.Category);
        Assert.Equal(LogLevel.Warning, line.Level);
        Assert.Equal(running.Id, line.Values["SegmentId"]);
        Assert.Equal(["SegmentId"], line.Values.Keys.Where(key => key != "{OriginalFormat}"));
        Assert.DoesNotContain(Person.ToString(), line.Message, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(line.Values.Values, value => value?.ToString() == Person.ToString());
        Assert.Null(line.Exception);
    }

    [Theory]
    [InlineData("seat")]
    [InlineData("switch")]
    public async Task CZ8_the_timer_read_never_says_switched_off_when_the_seat_or_the_switch_cannot_be_read(string fails)
    {
        await CompanyWorldAsync();
        _faults.Break(fails);

        var read = await GetTimerAsync();

        // Today's answer to an unhandled read failure is the error middleware's 400; never 200 with timerEnabled: false.
        Assert.Equal(HttpStatusCode.BadRequest, read.Status);
    }

    [Fact]
    public async Task CZ11_a_running_timer_closes_at_the_midnight_of_the_zone_it_started_in_whatever_the_company_says_now()
    {
        await CompanyWorldAsync();
        var settings = Collection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings);
        Ok(await StartTimerAsync(category: Category));

        // The company's zone changes, and then the person moves to a company further west still (its timer is on).
        await settings.UpdateOneAsync(s => s.TenantId == Tenant,
            Builders<LegalEntityTimeSetting>.Update.Set(s => s.TimeZoneId, "Europe/Madrid"));
        var westEntity = Guid.NewGuid();
        var westUnit = Guid.NewGuid();
        var westSeat = Guid.NewGuid();
        await Collection<Domain.Entities.Organization.OrganizationUnit>(PlatformCollections.OrganizationUnits).InsertOneAsync(
            new Domain.Entities.Organization.OrganizationUnit
            {
                Id = westUnit, TenantId = Tenant, Code = "U" + westUnit.ToString("N")[..6], Name = "West", LegalEntityId = westEntity
            });
        await Collection<Domain.Entities.Organization.Position>(PlatformCollections.Positions).InsertOneAsync(
            new Domain.Entities.Organization.Position
            {
                Id = westSeat, TenantId = Tenant, Code = "P" + westSeat.ToString("N")[..8], Name = "West seat",
                OrganizationUnitId = westUnit
            });
        await UnseatAllAsync(PersonSeat);
        await SeatAsync(Person, westSeat);
        await EnableTimerAsync(westEntity);
        await settings.UpdateOneAsync(s => s.TenantId == Tenant && s.LegalEntityId == westEntity,
            Builders<LegalEntityTimeSetting>.Update.Set(s => s.TimeZoneId, "America/Los_Angeles"));

        // 21:30Z: past Istanbul's midnight (21:00Z), before Madrid's (22:00Z) and long before Los Angeles'.
        Host.Clock.UtcNow = new DateTimeOffset(2026, 10, 7, 21, 30, 0, TimeSpan.Zero);
        Ok(await GetTimerAsync());

        var segment = Assert.Single(await SegmentsAsync());
        Assert.False(segment.IsRunning);
        Assert.Equal(TimerStopReason.LocalMidnight, segment.StopReason);
        Assert.Equal(new DateTimeOffset(2026, 10, 7, 21, 0, 0, TimeSpan.Zero), segment.StoppedAtUtc);
        Assert.Equal((new DateOnly(2026, 10, 7), "Europe/Istanbul"), (segment.LocalDate, segment.TimeZoneId));
    }

    private async Task<Guid> SwitchToTaskAsync()
    {
        Ok(await StartTimerAsync(category: Category));
        var switched = await StartTimerAsync(TaskA);
        Ok(switched);
        return switched.Data.GetProperty("timer").GetProperty("running").GetProperty("switchToken").GetGuid();
    }

    private Task<ApiResult> UndoAsync(Guid token)
        => Host.PostAsync("/api/v1/time-entry/timer/undo-switch", PersonToken(), new { switchToken = token });

    private Task<List<TimeEntryRow>> TimerRowsAsync()
        => Collection<TimeEntryRow>(PlatformCollections.TimeEntryEntries)
            .Find(e => e.TenantId == Tenant && !e.IsDeleted && e.Source == TimeEntrySource.Timer).ToListAsync();

    // ── Audit ───────────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Timer_state_changes_are_audited_and_a_quiet_read_audits_nothing()
    {
        await EnableTimerAsync();
        Ok(await StartTimerAsync(TaskA));
        Host.Clock.UtcNow = Wednesday.AddMinutes(30);
        Ok(await StopTimerAsync());
        var afterWrites = Host.Audit.Requests.Count(r => r.EntityType == "TimerSegment");

        Ok(await GetTimerAsync());
        Ok(await GetWeekAsync());

        Assert.Equal(2, afterWrites);
        Assert.Equal(afterWrites, Host.Audit.Requests.Count(r => r.EntityType == "TimerSegment"));
        Assert.Single(await Collection<TimeEntryRow>(PlatformCollections.TimeEntryEntries)
            .Find(e => e.TenantId == Tenant && !e.IsDeleted).ToListAsync(), e => e.Source == TimeEntrySource.Timer);
    }
}

/// <summary>
/// DL-11 — what a test breaks, and only that. The person's ZONE is made "unreadable" the way the real provider says it
/// (it never throws): the answer keeps the tenant's zone and names the source Unreadable. The SEAT and the SWITCH reads
/// of the time module do throw — the provider reads the same setting, so a broken switch read also leaves the zone
/// unreadable, as it would in production. Nothing is touched while no fault is set.
/// </summary>
internal sealed class ClockFaults
{
    private int _seatReads;
    private int? _seatFailsFrom;

    /// <summary>Null: the zone is read. Otherwise the tenant zone the provider falls back to.</summary>
    public string? UnreadableAs { get; set; }

    public bool SwitchReadFails { get; set; }

    public int SeatReads => Volatile.Read(ref _seatReads);

    public void FailSeatReadsFrom(int read)
    {
        Volatile.Write(ref _seatReads, 0);
        _seatFailsFrom = read;
    }

    public void Break(string what)
    {
        if (what == "seat")
        {
            FailSeatReadsFrom(1);
        }
        else
        {
            SwitchReadFails = true;
        }
    }

    public void Heal()
    {
        UnreadableAs = null;
        SwitchReadFails = false;
        _seatFailsFrom = null;
    }

    public void Wire(IServiceCollection services)
    {
        services.AddScoped<WorkingHoursProvider>();
        services.AddScoped<IWorkingHoursProvider>(sp => new Hours(sp.GetRequiredService<WorkingHoursProvider>(), this));
        services.AddScoped<OrgGatewayAdapter>();
        services.AddScoped<ITimeEntryOrgGateway>(sp => new Org(sp.GetRequiredService<OrgGatewayAdapter>(), this));
        services.AddScoped<LegalEntityTimeSettingRepository>();
        services.AddScoped<ILegalEntityTimeSettingRepository>(sp =>
            new Settings(sp.GetRequiredService<LegalEntityTimeSettingRepository>(), this));
    }

    public static void AssertRefused(ApiResult result)
    {
        Assert.True(result.Status == HttpStatusCode.ServiceUnavailable, result.ToString());
        Assert.Equal(TimeEntryReasonCodes.LocalDayUnavailable, result.ReasonCode);
    }

    /// <summary>Everything a time-entry write could leave behind, as one text: "nothing written" is equality of two.</summary>
    public static async Task<string> WrittenAsync(IMongoDatabase database)
    {
        var text = new StringBuilder();
        foreach (var name in new[]
                 {
                     PlatformCollections.TimeEntryTimesheetWeeks, PlatformCollections.TimeEntryEntries,
                     PlatformCollections.TimeEntrySuggestions, PlatformCollections.TimeEntryTimerSegments,
                     PlatformCollections.WorkflowInstances, PlatformCollections.ApprovalTasks
                 })
        {
            var documents = await database.GetCollection<BsonDocument>(name).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
            text.Append(name).Append(':').AppendJoin(';', documents.Select(d => d.ToString()).Order(StringComparer.Ordinal)).Append('\n');
        }

        return text.ToString();
    }

    private sealed class Hours(WorkingHoursProvider inner, ClockFaults faults) : IWorkingHoursProvider
    {
        public async Task<WorkingHoursResult> GetWorkingWindowsAsync(
            Guid userId, DateOnly from, DateOnly to, CancellationToken ct = default)
            => Answer(await inner.GetWorkingWindowsAsync(userId, from, to, ct));

        public async Task<IReadOnlyDictionary<WorkingHoursRequest, WorkingHoursResult>> GetWorkingWindowsForManyAsync(
            IReadOnlyCollection<WorkingHoursRequest> requests, CancellationToken ct = default)
            => (await inner.GetWorkingWindowsForManyAsync(requests, ct)).ToDictionary(x => x.Key, x => Answer(x.Value));

        private WorkingHoursResult Answer(WorkingHoursResult result)
            => faults.UnreadableAs is { } zone
                ? result with { TimeZone = TimeZoneInfo.FindSystemTimeZoneById(zone), ZoneSource = CompanyTimeZoneSource.Unreadable }
                : result;
    }

    private sealed class Org(OrgGatewayAdapter inner, ClockFaults faults) : ITimeEntryOrgGateway
    {
        public Task<TimeEntryPrimarySeat?> PrimarySeatAsync(Guid userId, CancellationToken ct = default)
        {
            var read = Interlocked.Increment(ref faults._seatReads);
            return faults._seatFailsFrom is { } first && read >= first
                ? throw new InvalidOperationException("test: the seat could not be read")
                : inner.PrimarySeatAsync(userId, ct);
        }

        public Task<TimeEntryPosition?> PositionAsync(Guid positionId, CancellationToken ct = default)
            => inner.PositionAsync(positionId, ct);

        public Task<IReadOnlyList<Guid>> HoldersOfAsync(Guid positionId, CancellationToken ct = default)
            => inner.HoldersOfAsync(positionId, ct);
    }

    private sealed class Settings(LegalEntityTimeSettingRepository inner, ClockFaults faults) : ILegalEntityTimeSettingRepository
    {
        private T Read<T>(Func<T> read)
            => faults.SwitchReadFails ? throw new InvalidOperationException("test: the setting could not be read") : read();

        public Task<IReadOnlyList<LegalEntityTimeSetting>> ListAsync(CancellationToken ct = default) => inner.ListAsync(ct);

        public Task<LegalEntityTimeSetting?> GetByLegalEntityIdAsync(Guid legalEntityId, CancellationToken ct = default)
            => Read(() => inner.GetByLegalEntityIdAsync(legalEntityId, ct));

        public Task<IReadOnlyList<LegalEntityTimeSetting>> ListByLegalEntityIdsAsync(
            IReadOnlyCollection<Guid> legalEntityIds, CancellationToken ct = default)
            => Read(() => inner.ListByLegalEntityIdsAsync(legalEntityIds, ct));

        public Task<bool> AnyTimerEnabledAsync(CancellationToken ct = default) => inner.AnyTimerEnabledAsync(ct);

        public Task<bool> TryCreateAsync(LegalEntityTimeSetting setting, CancellationToken ct = default)
            => inner.TryCreateAsync(setting, ct);

        public Task<bool> UpdateAsync(LegalEntityTimeSetting setting, int expectedVersion, CancellationToken ct = default)
            => inner.UpdateAsync(setting, expectedVersion, ct);
    }
}
