using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.Platform.API.Controllers;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Commands;
using Diten.Platform.Application.Features.Tasks.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Tasks.Providers;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Calendar;
using Diten.Platform.Application.Features.WorkAggregation.Dispatch;
using Diten.Platform.Application.Features.WorkAggregation.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using Diten.Platform.Application.Features.WorkingCalendar.Provider;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.TimeEntry;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Organization;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Diten.Platform.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Tasks;

/// <summary>
/// One disposable mongod for the whole class — started on a free port, dropped on the way out. Nothing here touches
/// the shared dev instance on 27017 (WP-TASK-CALENDAR-ENGINE-01: "paylaşılan dev veritabanına yazma").
/// </summary>
public sealed class PlanCalendarMongoFixture : IAsyncLifetime
{
    private DisposableStandaloneMongo? _mongo;

    public IPlatformDbContext DbContext { get; private set; } = null!;
    public IMongoDatabase Database { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        PlatformTestSerializers.Register();
        _mongo = await DisposableStandaloneMongo.StartAsync();

        // Our OWN client with the production Guid representation — the helper's client is left at the driver default,
        // and a Standard serializer against a legacy client finds nothing by id (see PlatformTestSerializers).
        var settings = MongoClientSettings.FromConnectionString($"mongodb://127.0.0.1:{_mongo.Port}/?directConnection=true");
#pragma warning disable CS0618
        settings.GuidRepresentation = GuidRepresentation.Standard;
#pragma warning restore CS0618
        var client = new MongoClient(settings);
        // A FIXED name (DB-010): the whole mongod is thrown away, and tests isolate by TenantId inside it.
        Database = client.GetDatabase("diten_platform_standalone_calendar");
        DbContext = new PlatformDbContext(client, Database);
    }

    public async Task DisposeAsync()
    {
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }
}

/// <summary>
/// WP-TASK-CALENDAR-ENGINE-01 — the personal plan block, the holder-only rule (BL-449), the conflict rule, the
/// working-hours warnings and the calendar feed, all through the REAL routes (TasksController, WorkItemsController,
/// WorkCalendarController), [HasPermission]/[LoginOnly], JWT tenant resolution and the REAL Mongo repositories on a
/// disposable mongod.
///
/// <para>The tenant is Europe/Istanbul (UTC+3, no DST) with the default 09:00–18:00 window: local 09:00 is 06:00Z,
/// 18:00 is 15:00Z. The working calendar is a stub that closes weekends and one named holiday — the calendar engine
/// has its own suite; what is under test here is how the plan rule and the feed USE the answer.</para>
/// </summary>
[Trait("Category", "Mongo")]
public sealed class TaskPlanCalendarHttpMongoTests : IClassFixture<PlanCalendarMongoFixture>, IAsyncLifetime
{
    private static readonly Guid Holder = Guid.NewGuid();
    private static readonly Guid Requester = Guid.NewGuid();
    private static readonly Guid Colleague = Guid.NewGuid();

    // Monday 2026-10-05 … a week of working days; Saturday 10th; Thursday 29th is the stub's holiday.
    private static readonly DateOnly Monday = new(2026, 10, 5);
    private static readonly DateOnly Holiday = new(2026, 10, 29);
    private const string HolidayName = "Cumhuriyet Bayramı";

    private readonly PlanCalendarMongoFixture _fixture;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _otherTenant = Guid.NewGuid();
    private Host _host = null!;

    public TaskPlanCalendarHttpMongoTests(PlanCalendarMongoFixture fixture) => _fixture = fixture;

    public async Task InitializeAsync()
    {
        var tenants = _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants);
        await tenants.InsertOneAsync(NewTenant(_tenant, "Europe/Istanbul"));
        await tenants.InsertOneAsync(NewTenant(_otherTenant, "Europe/Istanbul"));
        _host = new Host(_fixture.DbContext);
    }

    public Task DisposeAsync()
    {
        _host.Dispose();
        return Task.CompletedTask;
    }

    // ── A — day plan and block plan ──────────────────────────────────────────

    [Fact]
    public async Task A_DAY_plan_stores_the_day_only_and_moves_the_task_to_Planned()
    {
        var task = await SeedAsync(Holder);
        var day = new DateTimeOffset(2026, 10, 6, 0, 0, 0, TimeSpan.Zero);

        var (status, body) = await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan", HolderToken(),
            new { expectedVersion = task.Version, plannedDate = day });

        Assert.Equal(HttpStatusCode.OK, status);
        var stored = await StoredAsync(task.Id);
        Assert.Equal(TaskLifecycle.Planned, stored.Lifecycle);
        Assert.Equal(day, stored.PlannedDate);
        Assert.Null(stored.PlannedStartAt);
        Assert.Null(stored.PlannedDurationMinutes);
        Assert.Empty(Data(body).GetProperty("warnings").EnumerateArray());
    }

    [Fact]
    public async Task A_BLOCK_plan_stores_start_and_length_and_sets_the_plan_day_to_the_TENANT_LOCAL_day()
    {
        /*
         * 22:00Z on Monday is 01:00 on TUESDAY in Istanbul. A plan day taken from the UTC date would put this block on
         * Monday — one day off for every evening plan in a UTC+ tenant. The day must be the local one.
         */
        var task = await SeedAsync(Holder);
        var start = new DateTimeOffset(2026, 10, 5, 22, 0, 0, TimeSpan.Zero);

        var (status, _) = await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan", HolderToken(),
            new { expectedVersion = task.Version, plannedStartAt = start, durationMinutes = 30 });

        Assert.Equal(HttpStatusCode.OK, status);
        var stored = await StoredAsync(task.Id);
        Assert.Equal(start, stored.PlannedStartAt);
        Assert.Equal(TimeSpan.Zero, stored.PlannedStartAt!.Value.Offset);
        Assert.Equal(30, stored.PlannedDurationMinutes);
        Assert.Equal(new DateOnly(2026, 10, 6), DateOnly.FromDateTime(stored.PlannedDate!.Value.DateTime));
        Assert.Equal(TaskLifecycle.Planned, stored.Lifecycle);
    }

    [Fact]
    public async Task No_duration_takes_the_ESTIMATE_rounded_up_to_a_15_minute_step()
    {
        var task = await SeedAsync(Holder, estimateHours: 1.4m); // 84 min → 90

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 9, 0));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(90, (await StoredAsync(task.Id)).PlannedDurationMinutes);
        Assert.Equal(90, Data(body).GetProperty("plannedDurationMinutes").GetInt32());
    }

    [Fact]
    public async Task No_duration_and_no_estimate_takes_60_minutes()
    {
        var task = await SeedAsync(Holder);

        var (status, _) = await PlanBlockAsync(task, Local(Monday, 9, 0));

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(TaskPlanBlockRules.FallbackDurationMinutes, (await StoredAsync(task.Id)).PlannedDurationMinutes);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(0)]
    public async Task A_length_that_is_not_whole_15_minute_steps_is_400_TASK_PLAN_DURATION_INVALID(int minutes)
    {
        var task = await SeedAsync(Holder);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 9, 0), minutes);

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(TaskReasonCodes.PlanDurationInvalid, ReasonCode(body));
        Assert.Equal(TaskLifecycle.Open, (await StoredAsync(task.Id)).Lifecycle);
    }

    [Fact]
    public async Task A_block_past_the_end_of_the_working_day_is_CUT_there_and_the_rest_is_ANSWERED_not_stored()
    {
        // 4 h estimate starting 16:00 local → only 2 h fit before 18:00. 120 stored, 120 answered as remaining.
        var task = await SeedAsync(Holder, estimateHours: 4m);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 16, 0));

        Assert.Equal(HttpStatusCode.OK, status);
        var data = Data(body);
        Assert.Equal(120, data.GetProperty("plannedDurationMinutes").GetInt32());
        Assert.Equal(120, data.GetProperty("remainingMinutes").GetInt32());
        Assert.True(data.GetProperty("truncated").GetBoolean());
        Assert.Equal(120, (await StoredAsync(task.Id)).PlannedDurationMinutes);

        // NOT STORED: the raw document carries no remaining-minutes field of any spelling.
        var raw = await RawAsync(task.Id);
        Assert.DoesNotContain(raw.Names, name => name.Contains("Remaining", StringComparison.OrdinalIgnoreCase));

        // …and the Task Center projection derives the same number from what IS stored.
        var item = await MyItemAsync(HolderToken(), task.Id);
        Assert.Equal(120, item.GetProperty("remainingMinutes").GetInt32());
        Assert.Equal(120, item.GetProperty("plannedDurationMinutes").GetInt32());
    }

    // ── unplan ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Unplan_clears_the_day_and_the_block_returns_the_task_to_Open_and_records_it()
    {
        var task = await SeedAsync(Holder);
        Assert.Equal(HttpStatusCode.OK, (await PlanBlockAsync(task, Local(Monday, 10, 0), 60)).Status);
        var planned = await StoredAsync(task.Id);

        var (status, _) = await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/unplan", HolderToken(),
            new { expectedVersion = planned.Version });

        Assert.Equal(HttpStatusCode.NoContent, status);
        var stored = await StoredAsync(task.Id);
        Assert.Equal(TaskLifecycle.Open, stored.Lifecycle);
        Assert.Null(stored.PlannedDate);
        Assert.Null(stored.PlannedStartAt);
        Assert.Null(stored.PlannedDurationMinutes);

        var kinds = await _fixture.Database.GetCollection<TaskTransition>(PlatformCollections.TaskTransitions)
            .Find(t => t.TaskItemId == task.Id).ToListAsync();
        Assert.Contains(kinds, t => t.Kind == TaskTransitionKind.Unplanned);
    }

    [Fact]
    public async Task Unplan_of_a_task_that_was_never_planned_is_409_TASK_UNPLAN_NOT_ALLOWED()
    {
        var task = await SeedAsync(Holder);

        var (status, body) = await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/unplan", HolderToken(),
            new { expectedVersion = task.Version });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal(TaskReasonCodes.UnplanNotAllowed, ReasonCode(body));
    }

    [Fact]
    public async Task Unplan_through_the_Task_Center_action_endpoint_reaches_the_same_handler()
    {
        var task = await SeedAsync(Holder);
        await PlanBlockAsync(task, Local(Monday, 10, 0), 60);

        var (status, _) = await _host.PostActionAsync(task.Id, "unplan", HolderToken(),
            new { expectedVersion = (await StoredAsync(task.Id)).Version });

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Null((await StoredAsync(task.Id)).PlannedStartAt);
    }

    // ── B — only the holder plans (BL-449) ──────────────────────────────────

    [Fact]
    public async Task The_REQUESTER_planning_is_403_TASK_PLAN_NOT_HOLDER_and_their_row_offers_no_plan()
    {
        var task = await SeedAsync(Holder, creator: Requester);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 9, 0), 60, RequesterToken());

        Assert.Equal(HttpStatusCode.Forbidden, status);
        Assert.Equal(TaskReasonCodes.PlanNotHolder, ReasonCode(body));
        var stored = await StoredAsync(task.Id);
        Assert.Equal(TaskLifecycle.Open, stored.Lifecycle);
        Assert.Null(stored.PlannedStartAt);

        // The projection says the same thing the handler does: the requester's (outbox) row has no `plan`…
        var requesterRow = await MyItemAsync(RequesterToken(), task.Id);
        Assert.DoesNotContain(Actions(requesterRow), code => code == "plan");
        // …and the holder's row still does (non-vacuity: the action exists, it just is not the requester's).
        Assert.Contains(Actions(await MyItemAsync(HolderToken(), task.Id)), code => code == "plan");
    }

    [Fact]
    public async Task The_REQUESTER_unplanning_is_403_TASK_PLAN_NOT_HOLDER()
    {
        var task = await SeedAsync(Holder, creator: Requester);
        await PlanBlockAsync(task, Local(Monday, 9, 0), 60);

        var (status, body) = await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/unplan", RequesterToken(),
            new { expectedVersion = (await StoredAsync(task.Id)).Version });

        Assert.Equal(HttpStatusCode.Forbidden, status);
        Assert.Equal(TaskReasonCodes.PlanNotHolder, ReasonCode(body));
        Assert.NotNull((await StoredAsync(task.Id)).PlannedStartAt);
    }

    // ── C — conflicts and warnings ──────────────────────────────────────────

    [Fact]
    public async Task Two_blocks_of_the_same_holder_overlapping_is_a_HARD_409_naming_the_other_block()
    {
        var first = await SeedAsync(Holder, title: "Rapor taslağı");
        var second = await SeedAsync(Holder, title: "Tedarikçi denetimi");
        Assert.Equal(HttpStatusCode.OK, (await PlanBlockAsync(first, Local(Monday, 10, 0), 60)).Status);

        var (status, body) = await PlanBlockAsync(second, Local(Monday, 10, 30), 60);

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal(TaskReasonCodes.PlanConflict, ReasonCode(body));
        var conflict = Data(body).GetProperty("conflict");
        Assert.Equal("Rapor taslağı", conflict.GetProperty("title").GetString());
        Assert.Equal(Local(Monday, 10, 0), conflict.GetProperty("startAt").GetDateTimeOffset());
        Assert.Equal(Local(Monday, 11, 0), conflict.GetProperty("endAt").GetDateTimeOffset());
        Assert.Null((await StoredAsync(second.Id)).PlannedStartAt);
        Assert.Equal(TaskLifecycle.Open, (await StoredAsync(second.Id)).Lifecycle);
    }

    [Fact]
    public async Task Back_to_back_blocks_do_not_conflict()
    {
        var first = await SeedAsync(Holder);
        var second = await SeedAsync(Holder);
        await PlanBlockAsync(first, Local(Monday, 10, 0), 60);

        var (status, _) = await PlanBlockAsync(second, Local(Monday, 11, 0), 60);

        Assert.Equal(HttpStatusCode.OK, status);
    }

    // ── CT acceptance (2026-09-29): the two conflict rules no test pinned — both sabotages stayed green ──────────

    [Fact]
    public async Task Moving_a_block_over_its_OWN_previous_hour_is_not_a_conflict()
    {
        // Drag-to-move on the calendar (2b) re-plans the same task; its old block must never be the "other" block.
        var task = await SeedAsync(Holder);
        Assert.Equal(HttpStatusCode.OK, (await PlanBlockAsync(task, Local(Monday, 10, 0), 60)).Status);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 10, 30), 60);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Null(ReasonCode(body));
        var stored = await StoredAsync(task.Id);
        Assert.Equal(Local(Monday, 10, 30).ToUniversalTime(), stored.PlannedStartAt!.Value.ToUniversalTime());
    }

    [Theory]
    [InlineData(TaskLifecycle.Done)]
    [InlineData(TaskLifecycle.Cancelled)]
    public async Task A_CLOSED_tasks_old_block_does_not_conflict(TaskLifecycle closed)
    {
        // Finished or cancelled work keeps its plan fields as history; it no longer occupies the hour.
        var old = new TaskItem
        {
            TenantId = _tenant,
            Title = "Closed with a block",
            AssignmentTarget = TaskAssignmentTarget.SelfAssigned,
            AssigneeUserId = Holder,
            CreatedByUserId = Holder,
            OrganizationUnitId = Guid.NewGuid(),
            Lifecycle = closed,
            PlannedDate = Local(Monday, 0, 0),
            PlannedStartAt = Local(Monday, 10, 0).ToUniversalTime(),
            PlannedDurationMinutes = 60,
            DueAt = DateTimeOffset.UtcNow.AddDays(30),
            Version = 1
        };
        await _fixture.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(old);
        var next = await SeedAsync(Holder);

        var (status, body) = await PlanBlockAsync(next, Local(Monday, 10, 0), 60);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Null(ReasonCode(body));
    }

    [Fact]
    public async Task The_Task_Center_action_endpoint_says_when_the_block_was_CUT_at_the_day_end()
    {
        var task = await SeedAsync(Holder);

        var (status, body) = await _host.PostActionAsync(task.Id, "plan", HolderToken(),
            new { expectedVersion = task.Version, plannedStartAt = Local(Monday, 17, 30), plannedDurationMinutes = 90 });

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(30, (await StoredAsync(task.Id)).PlannedDurationMinutes);
        Assert.True(Data(body).GetProperty("truncated").GetBoolean());
    }

    [Fact]
    public async Task The_edge_of_the_calendar_is_a_400_not_a_500()
    {
        var (status, body) = await _host.GetAsync("/api/v1/work/calendar?from=9999-12-20&to=9999-12-31", HolderToken());

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(WorkCalendarReasonCodes.RangeInvalid, ReasonCode(body));
    }

    [Fact]
    public async Task Day_only_plans_never_conflict_with_each_other_or_with_a_block()
    {
        var block = await SeedAsync(Holder);
        var dayOne = await SeedAsync(Holder);
        var dayTwo = await SeedAsync(Holder);
        await PlanBlockAsync(block, Local(Monday, 10, 0), 60);
        var day = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.FromHours(3));

        Assert.Equal(HttpStatusCode.OK, (await PlanDayAsync(dayOne, day)).Status);
        Assert.Equal(HttpStatusCode.OK, (await PlanDayAsync(dayTwo, day)).Status);
    }

    [Fact]
    public async Task Another_PERSONs_block_at_the_same_hour_is_not_a_conflict()
    {
        var mine = await SeedAsync(Holder);
        var theirs = await SeedAsync(Colleague);
        Assert.Equal(HttpStatusCode.OK,
            (await PlanBlockAsync(theirs, Local(Monday, 10, 0), 60, ColleagueToken())).Status);

        var (status, _) = await PlanBlockAsync(mine, Local(Monday, 10, 0), 60);

        Assert.Equal(HttpStatusCode.OK, status);
    }

    [Fact]
    public async Task Overlapping_an_ACCEPTED_or_PENDING_meeting_saves_the_plan_and_WARNS_naming_the_meeting()
    {
        await SeedMeetingAsync("Haftalık kalite", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Accepted);
        await SeedMeetingAsync("Tedarik gözden geçirme", Local(Monday, 10, 30), Local(Monday, 11, 30), Holder, InvitationResponse.Pending);
        var task = await SeedAsync(Holder);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 10, 15), 30);

        Assert.Equal(HttpStatusCode.OK, status);
        var warnings = Warnings(body);
        Assert.Contains(warnings, w => w.Code == TaskPlanWarningCodes.OverlapsMeeting && w.Title == "Haftalık kalite");
        Assert.Contains(warnings, w => w.Code == TaskPlanWarningCodes.OverlapsMeeting && w.Title == "Tedarik gözden geçirme");
        Assert.NotNull((await StoredAsync(task.Id)).PlannedStartAt);
    }

    [Fact]
    public async Task A_DECLINED_meeting_does_not_warn()
    {
        await SeedMeetingAsync("Reddedilen", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Declined);
        var task = await SeedAsync(Holder);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 10, 0), 30);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Empty(Warnings(body));
    }

    [Fact]
    public async Task A_block_outside_the_working_window_saves_and_WARNS()
    {
        var evening = await SeedAsync(Holder);
        var saturday = await SeedAsync(Holder);

        var (eveningStatus, eveningBody) = await PlanBlockAsync(evening, Local(Monday, 20, 0), 60);
        var (saturdayStatus, saturdayBody) = await PlanBlockAsync(saturday, Local(Monday.AddDays(5), 10, 0), 60);

        Assert.Equal(HttpStatusCode.OK, eveningStatus);
        Assert.Contains(Warnings(eveningBody), w => w.Code == TaskPlanWarningCodes.OutsideWorkingHours);
        Assert.Equal(60, (await StoredAsync(evening.Id)).PlannedDurationMinutes); // not cut — kept as asked
        Assert.Equal(HttpStatusCode.OK, saturdayStatus);
        Assert.Contains(Warnings(saturdayBody), w => w.Code == TaskPlanWarningCodes.OutsideWorkingHours);
    }

    [Fact]
    public async Task A_block_inside_the_working_window_carries_no_warning()
    {
        var task = await SeedAsync(Holder);

        var (status, body) = await PlanBlockAsync(task, Local(Monday, 9, 0), 60);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Empty(Warnings(body));
    }

    [Fact]
    public async Task The_Task_Center_action_endpoint_carries_the_block_and_passes_the_warnings_back()
    {
        var task = await SeedAsync(Holder);

        var (status, body) = await _host.PostActionAsync(task.Id, "plan", HolderToken(),
            new { expectedVersion = task.Version, plannedStartAt = Local(Monday, 20, 0), plannedDurationMinutes = 45 });

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(45, (await StoredAsync(task.Id)).PlannedDurationMinutes);
        Assert.Contains(Data(body).GetProperty("warnings").EnumerateArray(),
            w => w.GetProperty("code").GetString() == TaskPlanWarningCodes.OutsideWorkingHours);
    }

    [Fact]
    public async Task A_conflict_through_the_Task_Center_action_endpoint_still_names_the_other_block()
    {
        var first = await SeedAsync(Holder, title: "Rapor taslağı");
        var second = await SeedAsync(Holder);
        await PlanBlockAsync(first, Local(Monday, 10, 0), 60);

        var (status, body) = await _host.PostActionAsync(second.Id, "plan", HolderToken(),
            new { expectedVersion = second.Version, plannedStartAt = Local(Monday, 10, 30), plannedDurationMinutes = 30 });

        Assert.Equal(HttpStatusCode.Conflict, status);
        Assert.Equal(TaskReasonCodes.PlanConflict, ReasonCode(body));
        Assert.Equal("Rapor taslağı", Data(body).GetProperty("conflict").GetProperty("title").GetString());
    }

    // ── E — the calendar feed ───────────────────────────────────────────────

    [Fact]
    public async Task The_feed_returns_my_planned_work_my_meetings_the_windows_and_the_zone()
    {
        var block = await SeedAsync(Holder, title: "Blok iş", estimateHours: 3m);
        var dayPlan = await SeedAsync(Holder, title: "Gün işi");
        await SeedAsync(Holder, title: "Plansız iş");
        await PlanBlockAsync(block, Local(Monday, 9, 0), 60);
        await PlanDayAsync(dayPlan, new DateTimeOffset(2026, 10, 7, 0, 0, 0, TimeSpan.FromHours(3)));
        await SeedMeetingAsync("Kabul", Local(Monday, 14, 0), Local(Monday, 15, 0), Holder, InvitationResponse.Accepted);
        await SeedMeetingAsync("Bekleyen", Local(Monday, 15, 0), Local(Monday, 16, 0), Holder, InvitationResponse.Pending);

        var (status, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-11", HolderToken());

        Assert.Equal(HttpStatusCode.OK, status);
        var data = Data(body);
        Assert.Equal("Europe/Istanbul", data.GetProperty("timeZoneId").GetString());

        var tasks = data.GetProperty("tasks").EnumerateArray().ToList();
        Assert.Equal(["Blok iş", "Gün işi"], tasks.Select(t => t.GetProperty("title").GetString()).ToArray());
        var blockRow = tasks[0];
        Assert.Equal("2026-10-05", blockRow.GetProperty("plannedDate").GetString());
        Assert.Equal(Local(Monday, 9, 0), blockRow.GetProperty("plannedStartAt").GetDateTimeOffset());
        Assert.Equal(Local(Monday, 10, 0), blockRow.GetProperty("plannedEndAt").GetDateTimeOffset());
        Assert.Equal(120, blockRow.GetProperty("remainingMinutes").GetInt32());
        Assert.False(blockRow.GetProperty("conflict").GetBoolean());
        Assert.Equal("2026-10-07", tasks[1].GetProperty("plannedDate").GetString());
        Assert.Equal(JsonValueKind.Null, tasks[1].GetProperty("plannedStartAt").ValueKind);

        var meetings = data.GetProperty("meetings").EnumerateArray()
            .Select(m => (m.GetProperty("title").GetString(), m.GetProperty("response").GetString())).ToList();
        Assert.Contains(("Kabul", "accepted"), meetings);
        Assert.Contains(("Bekleyen", "pending"), meetings);

        var days = data.GetProperty("days").EnumerateArray().ToList();
        Assert.Equal(7, days.Count);
        var monday = days[0];
        Assert.Equal(WorkingDayKinds.WorkingDay, monday.GetProperty("dayKind").GetString());
        Assert.Equal(WorkingHoursSources.TenantDefault, monday.GetProperty("resolvedFrom").GetString());
        var window = Assert.Single(monday.GetProperty("windows").EnumerateArray());
        Assert.Equal(Local(Monday, 9, 0), window.GetProperty("startAt").GetDateTimeOffset());
        Assert.Equal(Local(Monday, 18, 0), window.GetProperty("endAt").GetDateTimeOffset());
        Assert.Equal(WorkingDayKinds.Weekend, days[5].GetProperty("dayKind").GetString());
        Assert.Empty(days[5].GetProperty("windows").EnumerateArray());

        Assert.Equal(1, data.GetProperty("unplannedCount").GetInt32());
        Assert.True(data.GetProperty("pendingInviteCount").GetInt32() >= 0);
    }

    [Fact]
    public async Task A_holiday_is_named_and_has_no_window()
    {
        var (status, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-29&to=2026-10-29", HolderToken());

        Assert.Equal(HttpStatusCode.OK, status);
        var day = Assert.Single(Data(body).GetProperty("days").EnumerateArray());
        Assert.Equal(WorkingDayKinds.Holiday, day.GetProperty("dayKind").GetString());
        Assert.Equal(HolidayName, day.GetProperty("holidayName").GetString());
        Assert.Empty(day.GetProperty("windows").EnumerateArray());
    }

    [Fact]
    public async Task A_DECLINED_meeting_is_not_in_the_feed()
    {
        await SeedMeetingAsync("Kabul edilen", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Accepted);
        await SeedMeetingAsync("Reddedilen", Local(Monday, 12, 0), Local(Monday, 13, 0), Holder, InvitationResponse.Declined);

        var (_, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken());

        var titles = Data(body).GetProperty("meetings").EnumerateArray().Select(m => m.GetProperty("title").GetString()).ToList();
        Assert.Contains("Kabul edilen", titles);
        Assert.DoesNotContain("Reddedilen", titles);
    }

    [Fact]
    public async Task Another_persons_planned_work_and_meetings_are_not_in_my_feed()
    {
        var theirs = await SeedAsync(Colleague, title: "Başkasının işi");
        await PlanBlockAsync(theirs, Local(Monday, 9, 0), 60, ColleagueToken());
        await SeedMeetingAsync("Başkasının toplantısı", Local(Monday, 10, 0), Local(Monday, 11, 0), Colleague, InvitationResponse.Accepted);

        var (_, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken());

        Assert.Empty(Data(body).GetProperty("tasks").EnumerateArray());
        Assert.Empty(Data(body).GetProperty("meetings").EnumerateArray());
    }

    [Fact]
    public async Task ANOTHER_TENANTs_token_sees_zero_records_for_the_same_user_id()
    {
        var task = await SeedAsync(Holder, title: "Kiracı A işi");
        await PlanBlockAsync(task, Local(Monday, 9, 0), 60);
        await SeedMeetingAsync("Kiracı A toplantısı", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Accepted);

        // Non-vacuity: the owning tenant sees both.
        var (_, own) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken());
        Assert.Single(Data(own).GetProperty("tasks").EnumerateArray());
        Assert.Single(Data(own).GetProperty("meetings").EnumerateArray());

        var foreign = _host.Token(Holder, _otherTenant);
        var (status, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", foreign);

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Empty(Data(body).GetProperty("tasks").EnumerateArray());
        Assert.Empty(Data(body).GetProperty("meetings").EnumerateArray());
        Assert.Equal(0, Data(body).GetProperty("unplannedCount").GetInt32());
        Assert.Equal(0, Data(body).GetProperty("pendingInviteCount").GetInt32());
    }

    [Theory]
    [InlineData("from=2026-10-01&to=2026-11-12")] // 43 days
    [InlineData("from=2026-10-10&to=2026-10-01")] // inverted
    [InlineData("from=2026-10-01")]               // missing end
    public async Task A_range_over_42_days_inverted_or_incomplete_is_400_WORK_CALENDAR_RANGE_INVALID(string query)
    {
        var (status, body) = await _host.GetAsync($"/api/v1/work/calendar?{query}", HolderToken());

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(WorkCalendarReasonCodes.RangeInvalid, ReasonCode(body));
    }

    [Fact]
    public async Task Exactly_42_days_is_accepted()
    {
        var (status, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-01&to=2026-11-11", HolderToken());

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(42, Data(body).GetProperty("days").GetArrayLength());
    }

    [Fact]
    public async Task The_feed_counts_plans_whose_day_has_passed()
    {
        var passed = await SeedAsync(Holder);
        var today = DateTimeOffset.UtcNow;
        await PlanDayAsync(passed, new DateTimeOffset(today.Year, today.Month, today.Day, 0, 0, 0, TimeSpan.Zero).AddDays(-3));

        var (_, body) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken());

        Assert.Equal(1, Data(body).GetProperty("planPassedCount").GetInt32());
    }

    // ── WP-UI-MEETINGS-CALENDAR-01 (C) — read-time fields on the feed ─────────────────────────────────────────

    [Fact]
    public async Task A_meeting_over_my_own_block_is_overlapsPlan_and_names_the_block()
    {
        var block = await SeedAsync(Holder, title: "Rapor taslağı");
        await PlanBlockAsync(block, Local(Monday, 10, 0), 60);
        await SeedMeetingAsync("Kalite", Local(Monday, 10, 30), Local(Monday, 11, 30), Holder, InvitationResponse.Pending);

        var meeting = await FeedMeetingAsync("Kalite");

        Assert.True(meeting.GetProperty("overlapsPlan").GetBoolean());
        var overlap = meeting.GetProperty("planOverlap");
        Assert.Equal(block.Id.ToString(), overlap.GetProperty("taskId").GetString());
        Assert.Equal("Rapor taslağı", overlap.GetProperty("title").GetString());
        Assert.Equal(Local(Monday, 10, 0), overlap.GetProperty("startAt").GetDateTimeOffset());
        Assert.Equal(Local(Monday, 11, 0), overlap.GetProperty("endAt").GetDateTimeOffset());
    }

    [Fact]
    public async Task A_block_that_ENDS_when_the_meeting_starts_is_not_an_overlap_half_open()
    {
        var before = await SeedAsync(Holder, title: "Önce");
        var after = await SeedAsync(Holder, title: "Sonra");
        await PlanBlockAsync(before, Local(Monday, 9, 0), 60);   // 09:00–10:00
        await PlanBlockAsync(after, Local(Monday, 11, 0), 60);   // 11:00–12:00
        await SeedMeetingAsync("Bitişik", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Accepted);

        var meeting = await FeedMeetingAsync("Bitişik");

        Assert.False(meeting.GetProperty("overlapsPlan").GetBoolean());
        Assert.Equal(JsonValueKind.Null, meeting.GetProperty("planOverlap").ValueKind);
        var tasks = Data((await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken())).Body)
            .GetProperty("tasks").EnumerateArray().ToList();
        Assert.All(tasks, t => Assert.Empty(t.GetProperty("warnings").EnumerateArray()));
    }

    [Fact]
    public async Task ANOTHER_PERSONs_block_at_the_meetings_hour_is_not_my_overlap()
    {
        var theirs = await SeedAsync(Colleague, title: "Başkasının bloğu");
        await PlanBlockAsync(theirs, Local(Monday, 10, 0), 60, ColleagueToken());
        await SeedMeetingAsync("Ortak saat", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Pending);

        var meeting = await FeedMeetingAsync("Ortak saat");

        Assert.False(meeting.GetProperty("overlapsPlan").GetBoolean());
    }

    [Fact]
    public async Task My_block_in_ANOTHER_TENANT_is_not_an_overlap_here()
    {
        // The same person id holds a block in the other tenant at the same hour; the repository's tenant filter must
        // keep it out of this tenant's answer.
        await _fixture.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(new TaskItem
        {
            TenantId = _otherTenant,
            Title = "Öbür kiracının bloğu",
            AssignmentTarget = TaskAssignmentTarget.SelfAssigned,
            AssigneeUserId = Holder,
            CreatedByUserId = Holder,
            OrganizationUnitId = Guid.NewGuid(),
            Lifecycle = TaskLifecycle.Planned,
            PlannedDate = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.FromHours(3)),
            PlannedStartAt = Local(Monday, 10, 0),
            PlannedDurationMinutes = 60,
            Version = 1
        });
        await SeedMeetingAsync("Kiracı sınırı", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Pending);

        var meeting = await FeedMeetingAsync("Kiracı sınırı");

        Assert.False(meeting.GetProperty("overlapsPlan").GetBoolean());
        Assert.Empty(Data((await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken())).Body)
            .GetProperty("tasks").EnumerateArray());
    }

    [Fact]
    public async Task BL471_a_block_over_my_meeting_carries_the_OVERLAPS_MEETING_code_on_every_read()
    {
        var task = await SeedAsync(Holder, title: "Blok");
        await PlanBlockAsync(task, Local(Monday, 14, 0), 60);
        // The meeting arrives AFTER the plan was written: only a read-time rule can know about it.
        await SeedMeetingAsync("Sonradan gelen", Local(Monday, 14, 30), Local(Monday, 15, 30), Holder, InvitationResponse.Accepted);

        foreach (var _ in Enumerable.Range(0, 2))
        {
            var warning = Assert.Single(await FeedWarningsAsync(task.Id));
            Assert.Equal(TaskPlanWarningCodes.OverlapsMeeting, warning.GetProperty("code").GetString());
            Assert.Equal("Sonradan gelen", warning.GetProperty("title").GetString());
            Assert.Equal(Local(Monday, 14, 30), warning.GetProperty("startAt").GetDateTimeOffset());
        }
    }

    [Fact]
    public async Task BL471_a_block_outside_the_working_window_carries_the_OUTSIDE_code()
    {
        var task = await SeedAsync(Holder);
        await PlanBlockAsync(task, Local(Monday, 19, 0), 60);

        var warning = Assert.Single(await FeedWarningsAsync(task.Id));
        Assert.Equal(TaskPlanWarningCodes.OutsideWorkingHours, warning.GetProperty("code").GetString());
    }

    [Fact]
    public async Task BL471_a_block_that_no_longer_fits_after_the_hours_changed_is_flagged_not_moved()
    {
        var task = await SeedAsync(Holder);
        await PlanBlockAsync(task, Local(Monday, 16, 0), 120);   // 16:00–18:00 fits today
        Assert.Empty(await FeedWarningsAsync(task.Id));

        await _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants).UpdateOneAsync(t => t.Id == _tenant,
            Builders<Tenant>.Update.Set(t => t.DefaultWorkdayEnd, new TimeOnly(17, 0)));

        var warning = Assert.Single(await FeedWarningsAsync(task.Id));
        Assert.Equal(TaskPlanWarningCodes.OutsideWorkingHours, warning.GetProperty("code").GetString());
        Assert.Equal(120, (await StoredAsync(task.Id)).PlannedDurationMinutes);
    }

    [Fact]
    public async Task BL471_another_persons_or_a_declined_meeting_never_warns_my_block()
    {
        var task = await SeedAsync(Holder);
        await PlanBlockAsync(task, Local(Monday, 10, 0), 60);
        await SeedMeetingAsync("Başkasının", Local(Monday, 10, 0), Local(Monday, 11, 0), Colleague, InvitationResponse.Accepted);
        await SeedMeetingAsync("Reddettiğim", Local(Monday, 10, 0), Local(Monday, 11, 0), Holder, InvitationResponse.Declined);

        Assert.Empty(await FeedWarningsAsync(task.Id));
    }

    [Fact]
    public async Task BL471_a_DAY_plan_never_warns()
    {
        var task = await SeedAsync(Holder);
        await PlanDayAsync(task, new DateTimeOffset(2026, 10, 10, 0, 0, 0, TimeSpan.FromHours(3))); // a Saturday

        Assert.Empty(await FeedWarningsAsync(task.Id, "2026-10-10"));
    }

    // ── D — the tenant default hours persist (TimeOnly round trip) ──────────

    [Fact]
    public async Task The_tenant_default_hours_round_trip_through_Mongo_and_an_OLD_record_reads_the_defaults()
    {
        var tenants = _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants);
        var custom = NewTenant(Guid.NewGuid(), "UTC");
        custom.DefaultWorkdayStart = new TimeOnly(8, 30);
        custom.DefaultWorkdayEnd = new TimeOnly(17, 15);
        await tenants.InsertOneAsync(custom);

        var read = await tenants.Find(t => t.Id == custom.Id).SingleAsync();
        Assert.Equal(new TimeOnly(8, 30), read.DefaultWorkdayStart);
        Assert.Equal(new TimeOnly(17, 15), read.DefaultWorkdayEnd);

        // A record written before the fields existed: strip them and read it back.
        var raw = _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.Tenants);
        await raw.UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(custom.Id, GuidRepresentation.Standard)),
            Builders<BsonDocument>.Update.Unset(nameof(Tenant.DefaultWorkdayStart)).Unset(nameof(Tenant.DefaultWorkdayEnd)));
        var old = await tenants.Find(t => t.Id == custom.Id).SingleAsync();
        Assert.Equal(new Tenant { Code = "x", Slug = "x", Name = "x", DisplayName = "x", Domain = "x" }.DefaultWorkdayStart,
            old.DefaultWorkdayStart);
        Assert.Equal(new Tenant { Code = "x", Slug = "x", Name = "x", DisplayName = "x", Domain = "x" }.DefaultWorkdayEnd,
            old.DefaultWorkdayEnd);
    }

    [Fact]
    public async Task Changing_the_tenant_window_moves_the_feed_and_the_plan_rule_together()
    {
        // The seam is real: a later start makes 09:00 OUTSIDE, with no other code change.
        var tenants = _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants);
        await tenants.UpdateOneAsync(t => t.Id == _tenant,
            Builders<Tenant>.Update.Set(t => t.DefaultWorkdayStart, new TimeOnly(10, 0)));
        var task = await SeedAsync(Holder);

        var (_, planBody) = await PlanBlockAsync(task, Local(Monday, 9, 0), 30);
        var (_, feedBody) = await _host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", HolderToken());

        Assert.Contains(Warnings(planBody), w => w.Code == TaskPlanWarningCodes.OutsideWorkingHours);
        var window = Assert.Single(Data(feedBody).GetProperty("days")[0].GetProperty("windows").EnumerateArray());
        Assert.Equal(Local(Monday, 10, 0), window.GetProperty("startAt").GetDateTimeOffset());
    }

    // ── MOD-0024 §23 (D2) — the person's company decides the zone ───────────────────────────────────────────────

    private const string Madrid = "Europe/Madrid";

    /// <summary>The five things the zone is read from. "tenant" is a REAL read failure (a value the row cannot be read
    /// with); the other four are stores that throw.</summary>
    public enum FailingRead
    {
        Tenant,
        Seats,
        Positions,
        Units,
        Settings
    }

    /// <summary>
    /// The holder has the whole chain (seat → position → unit → legal entity); the requester has a seat whose position is
    /// gone; the colleague has no seat; <see cref="Guid.Empty"/> is the question about the tenant itself.
    /// </summary>
    private sealed class Org
    {
        public Guid LegalEntity { get; } = Guid.NewGuid();
        public Guid Unit { get; } = Guid.NewGuid();
        private Guid PositionId { get; } = Guid.NewGuid();

        public FakePositionAssignmentRepository Seats => new(Seat(Holder, PositionId), Seat(Requester, Guid.NewGuid()));

        public FakePositionRepository Positions => new(new Position
        {
            Id = PositionId, TenantId = TaskTestData.Tenant, Code = "P-D2", Name = "Seat", OrganizationUnitId = Unit
        });

        public FakeOrganizationUnitRepository Units => new(new OrganizationUnit
        {
            Id = Unit, TenantId = TaskTestData.Tenant, Code = "U-D2", Name = "Madrid office", LegalEntityId = LegalEntity
        });

        private static PositionAssignment Seat(Guid user, Guid position) => new()
        {
            TenantId = TaskTestData.Tenant,
            UserId = user,
            PositionId = position,
            EffectiveFrom = new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero),
            AssignmentType = AssignmentType.Primary
        };
    }

    private Task SeedCompanyZoneAsync(Guid legalEntity, string? zone, Guid? tenant = null)
        => _fixture.Database.GetCollection<LegalEntityTimeSetting>(PlatformCollections.TimeEntryLegalEntitySettings)
            .InsertOneAsync(new LegalEntityTimeSetting
            {
                TenantId = tenant ?? _tenant, LegalEntityId = legalEntity, TimeZoneId = zone
            });

    private Host CompanyHost(Org org, CapturedLogs? logs = null)
        => new(_fixture.DbContext, org.Seats, org.Positions, org.Units, logs: logs);

    private async Task<T> InTenantAsync<T>(Host host, Guid tenant, Func<IWorkingHoursProvider, Task<T>> ask)
    {
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ITenantContext>().SetTenant(tenant);
        return await ask(scope.ServiceProvider.GetRequiredService<IWorkingHoursProvider>());
    }

    /// <summary>One path's answers, and the distinct calendar scopes THAT path asked about, in first-asked order.</summary>
    private sealed record Path(Dictionary<Guid, WorkingHoursResult> Answers, List<WorkingCalendarScope> Scopes);

    /// <summary>Monday's answer for each person, one question each; then the same people asked in ONE question.</summary>
    private async Task<(Path Single, Path Batched)> AskBothWaysAsync(Host host, params Guid[] people)
    {
        host.Calendar.Asked.Clear();
        var single = new Dictionary<Guid, WorkingHoursResult>();
        foreach (var person in people)
        {
            single[person] = await InTenantAsync(host, _tenant, p => p.GetWorkingWindowsAsync(person, Monday, Monday));
        }

        var singleScopes = host.Calendar.Asked.Distinct().ToList();
        host.Calendar.Asked.Clear();
        var many = await InTenantAsync(host, _tenant, p => p.GetWorkingWindowsForManyAsync(
            people.Select(person => new WorkingHoursRequest(person, Monday, Monday)).ToList()));
        var batched = people.ToDictionary(person => person, person => many[new WorkingHoursRequest(person, Monday, Monday)]);
        return (new Path(single, singleScopes), new Path(batched, host.Calendar.Asked.Distinct().ToList()));
    }

    private static void AssertZone(WorkingHoursResult result, string zone, CompanyTimeZoneSource source)
    {
        Assert.Equal(source, result.ZoneSource);
        Assert.Equal(zone, result.TimeZoneId);
    }

    [Theory]
    [InlineData(FailingRead.Tenant)]
    [InlineData(FailingRead.Seats)]
    [InlineData(FailingRead.Positions)]
    [InlineData(FailingRead.Units)]
    [InlineData(FailingRead.Settings)]
    public async Task D2_6_a_failed_read_is_unreadable_for_exactly_the_people_that_read_is_for(FailingRead read)
    {
        var org = new Org();
        await SeedCompanyZoneAsync(org.LegalEntity, Madrid);
        var logs = new CapturedLogs();
        using var host = new Host(
            _fixture.DbContext,
            read == FailingRead.Seats ? new ThrowingSeats() : org.Seats,
            read == FailingRead.Positions ? new ThrowingPositions() : org.Positions,
            read == FailingRead.Units ? new ThrowingUnits() : org.Units,
            read == FailingRead.Settings ? new ThrowingSettings() : null,
            logs);
        if (read == FailingRead.Tenant)
        {
            // A number where the row holds a text: the next read of this tenant throws in the driver.
            await _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.Tenants).UpdateOneAsync(
                Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(_tenant, GuidRepresentation.Standard)),
                Builders<BsonDocument>.Update.Set(nameof(Tenant.DefaultTimezone), 5));
        }

        // No exception reaches the caller, on either path.
        var (single, batched) = await AskBothWaysAsync(host, Holder, Requester, Colleague, Guid.Empty);

        // Who the failed read is asked for (pack §23): the tenant is everybody's; the seats everybody's but the tenant
        // question's; the position a seated person's; the unit a positioned person's; the setting a company's.
        var unreadable = read switch
        {
            FailingRead.Tenant => new[] { Holder, Requester, Colleague, Guid.Empty },
            FailingRead.Seats => [Holder, Requester, Colleague],
            FailingRead.Positions => [Holder, Requester],
            _ => [Holder]
        };

        foreach (var path in new[] { single, batched })
        {
            foreach (var (person, result) in path.Answers)
            {
                if (unreadable.Contains(person))
                {
                    // The zone is still filled — the tenant's, or UTC when the tenant itself could not be read.
                    AssertZone(result, read == FailingRead.Tenant ? "UTC" : "Europe/Istanbul", CompanyTimeZoneSource.Unreadable);
                }
                else
                {
                    AssertZone(result, "Europe/Istanbul", CompanyTimeZoneSource.TenantSetting);
                }

                Assert.Single(result.Days);
            }
        }

        // The calendar's scope: unchanged by the new rule. A failed org-chart read leaves the country only; a failed
        // setting read keeps the person's unit and company; an unreadable tenant has no country, so no scope at all.
        // Measured for each path on its own, so one path cannot cover for the other.
        WorkingCalendarScope[] expectedScopes = read switch
        {
            FailingRead.Tenant => [],
            FailingRead.Settings => [new("TR", org.Unit, org.LegalEntity), new("TR")],
            _ => [new("TR")]
        };
        Assert.Equal(expectedScopes, single.Scopes);
        Assert.Equal(expectedScopes, batched.Scopes);
        if (read == FailingRead.Tenant)
        {
            Assert.All(single.Answers.Values.Concat(batched.Answers.Values),
                result => Assert.True(Assert.Single(result.Days).CalendarUnresolved));
        }

        if (read == FailingRead.Settings)
        {
            var line = logs.Starting("Working hours: the time setting of legal entity").First();
            Assert.Equal(LogLevel.Error, line.Level);
            Assert.Equal(org.LegalEntity, line.Values["LegalEntityId"]);
            Assert.Equal(_tenant, line.Values["TenantId"]);
        }
    }

    [Theory]
    [InlineData("Mars/Olympus")]
    [InlineData("Turkey Standard Time")]
    [InlineData("europe/madrid")]
    [InlineData(" Europe/Madrid")]
    public async Task D2_6_a_written_company_zone_the_server_does_not_know_is_unreadable(string written)
    {
        var org = new Org();
        await SeedCompanyZoneAsync(org.LegalEntity, written);
        var logs = new CapturedLogs();
        using var host = CompanyHost(org, logs);

        var (single, batched) = await AskBothWaysAsync(host, Holder, Colleague);

        foreach (var path in new[] { single, batched })
        {
            AssertZone(path.Answers[Holder], "Europe/Istanbul", CompanyTimeZoneSource.Unreadable);
            AssertZone(path.Answers[Colleague], "Europe/Istanbul", CompanyTimeZoneSource.TenantSetting);
            Assert.Single(path.Answers[Holder].Days);
            Assert.Equal([new WorkingCalendarScope("TR", org.Unit, org.LegalEntity), new WorkingCalendarScope("TR")], path.Scopes);
        }

        var line = logs.Starting("Working hours: legal entity").First();
        Assert.Equal(LogLevel.Error, line.Level);
        Assert.Equal(org.LegalEntity, line.Values["LegalEntityId"]);
        Assert.Equal(_tenant, line.Values["TenantId"]);
    }

    [Fact]
    public async Task D2_4_a_tenant_with_no_country_still_takes_the_company_zone()
    {
        var org = new Org();
        await SeedCompanyZoneAsync(org.LegalEntity, Madrid);
        await _fixture.Database.GetCollection<Tenant>(PlatformCollections.Tenants)
            .UpdateOneAsync(t => t.Id == _tenant, Builders<Tenant>.Update.Set(t => t.Country, ""));
        using var host = CompanyHost(org);

        var (single, batched) = await AskBothWaysAsync(host, Holder);

        foreach (var result in new[] { single.Answers[Holder], batched.Answers[Holder] })
        {
            AssertZone(result, Madrid, CompanyTimeZoneSource.LegalEntity);
            Assert.True(Assert.Single(result.Days).CalendarUnresolved);       // the calendar's scope is as before: none
        }

        Assert.Empty(single.Scopes);
        Assert.Empty(batched.Scopes);
    }

    [Fact]
    public async Task D2_4_a_tenant_row_that_is_simply_absent_still_asks_the_company()
    {
        var org = new Org();
        var unknownTenant = Guid.NewGuid();
        await SeedCompanyZoneAsync(org.LegalEntity, Madrid, unknownTenant);
        using var host = CompanyHost(org);

        var result = await InTenantAsync(host, unknownTenant, p => p.GetWorkingWindowsAsync(Holder, Monday, Monday));
        var nobody = await InTenantAsync(host, unknownTenant, p => p.GetWorkingWindowsAsync(Colleague, Monday, Monday));

        // The same absent row, asked in one question for both.
        var many = await InTenantAsync(host, unknownTenant, p => p.GetWorkingWindowsForManyAsync(
            [new WorkingHoursRequest(Holder, Monday, Monday), new WorkingHoursRequest(Colleague, Monday, Monday)]));

        foreach (var (holder, colleague) in new[]
                 {
                     (result, nobody),
                     (many[new WorkingHoursRequest(Holder, Monday, Monday)], many[new WorkingHoursRequest(Colleague, Monday, Monday)])
                 })
        {
            AssertZone(holder, Madrid, CompanyTimeZoneSource.LegalEntity);
            AssertZone(colleague, "UTC", CompanyTimeZoneSource.UtcFallback);
            var day = Assert.Single(holder.Days);
            Assert.Empty(day.Windows);
            Assert.Equal(0, day.TargetMinutes);
        }
    }

    [Fact]
    public async Task D2_7_an_unreadable_company_zone_is_503_on_the_calendar_feed()
    {
        var org = new Org();
        await SeedCompanyZoneAsync(org.LegalEntity, "Mars/Olympus");
        using var host = CompanyHost(org);

        var (status, body) = await host.GetAsync(
            "/api/v1/work/calendar?from=2026-10-05&to=2026-10-05", host.Token(Holder, _tenant, TaskPermissions.Read));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Null(ReasonCode(body));
    }

    [Fact]
    public async Task D2_7_a_block_plan_on_an_unreadable_company_zone_is_503_and_writes_nothing()
    {
        var org = new Org();
        await SeedCompanyZoneAsync(org.LegalEntity, "Mars/Olympus");
        using var host = CompanyHost(org);
        var token = host.Token(Holder, _tenant, TaskPermissions.Update, TaskPermissions.Read);
        var task = await SeedAsync(Holder);
        var before = await RawAsync(task.Id);

        var (status, body) = await host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan", token,
            new { expectedVersion = task.Version, plannedStartAt = Local(Monday, 9, 0), durationMinutes = 30 });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Null(ReasonCode(body));
        Assert.Equal(before, await RawAsync(task.Id));

        // The refusals before it keep their place: who does not hold the task is told 403, not 503 …
        var (other, _) = await host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan",
            host.Token(Requester, _tenant, TaskPermissions.Update, TaskPermissions.Read),
            new { expectedVersion = task.Version, plannedStartAt = Local(Monday, 9, 0) });
        Assert.Equal(HttpStatusCode.Forbidden, other);

        // … and a DAY plan reads no zone at all.
        var (day, _) = await host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan", token,
            new { expectedVersion = task.Version, plannedDate = new DateTimeOffset(2026, 10, 6, 0, 0, 0, TimeSpan.Zero) });
        Assert.Equal(HttpStatusCode.OK, day);
    }

    [Fact]
    public async Task D2_8_a_Madrid_holders_window_and_plan_day_are_Madrids_and_an_old_plan_is_not_rewritten()
    {
        var org = new Org();
        // An OLD block, written while the tenant's zone (Istanbul) decided: 00:30 on Tuesday there.
        var old = await SeedAsync(Holder, title: "Eski plan");
        var (seeded, _) = await PlanBlockAsync(old, new DateTimeOffset(2026, 10, 5, 21, 30, 0, TimeSpan.Zero), 30);
        Assert.Equal(HttpStatusCode.OK, seeded);
        var oldBefore = await RawAsync(old.Id);

        await SeedCompanyZoneAsync(org.LegalEntity, Madrid);
        using var host = CompanyHost(org);
        var token = host.Token(Holder, _tenant, TaskPermissions.Update, TaskPermissions.Read);

        // 06:30Z is 08:30 in Madrid (outside 09:00–18:00) and 09:30 in Istanbul (inside).
        var early = await SeedAsync(Holder, title: "Erken");
        var (status, body) = await host.PostJsonAsync($"/api/v1/tasks/{early.Id}/plan", token,
            new { expectedVersion = early.Version, plannedStartAt = new DateTimeOffset(2026, 10, 7, 6, 30, 0, TimeSpan.Zero), durationMinutes = 30 });
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains(Warnings(body), w => w.Code == TaskPlanWarningCodes.OutsideWorkingHours);

        // 21:30Z on Thursday is 23:30 THURSDAY in Madrid and already Friday in Istanbul.
        var late = await SeedAsync(Holder, title: "Geç");
        var (lateStatus, _) = await host.PostJsonAsync($"/api/v1/tasks/{late.Id}/plan", token,
            new { expectedVersion = late.Version, plannedStartAt = new DateTimeOffset(2026, 10, 8, 21, 30, 0, TimeSpan.Zero), durationMinutes = 30 });
        Assert.Equal(HttpStatusCode.OK, lateStatus);
        var planned = (await StoredAsync(late.Id)).PlannedDate!.Value;
        Assert.Equal(new DateOnly(2026, 10, 8), DateOnly.FromDateTime(planned.DateTime));
        Assert.Equal(TimeSpan.FromHours(2), planned.Offset);

        var (feedStatus, feed) = await host.GetAsync("/api/v1/work/calendar?from=2026-10-05&to=2026-10-09", token);
        Assert.Equal(HttpStatusCode.OK, feedStatus);
        var data = Data(feed);
        Assert.Equal(Madrid, data.GetProperty("timeZoneId").GetString());
        var window = Assert.Single(data.GetProperty("days")[0].GetProperty("windows").EnumerateArray());
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 7, 0, 0, TimeSpan.Zero), window.GetProperty("startAt").GetDateTimeOffset());
        Assert.Equal(new DateTimeOffset(2026, 10, 5, 16, 0, 0, TimeSpan.Zero), window.GetProperty("endAt").GetDateTimeOffset());

        // The old plan: read, listed on the day it was written for, and not rewritten.
        var listed = data.GetProperty("tasks").EnumerateArray().Single(t => t.GetProperty("taskId").GetString() == old.Id.ToString());
        Assert.Equal("2026-10-06", listed.GetProperty("plannedDate").GetString());
        Assert.Equal(oldBefore, await RawAsync(old.Id));
    }

    // ── helpers ──────────────────────────────────────────────────────────────

    /// <summary>A local Istanbul wall-clock time on <paramref name="day"/>, as a UTC instant.</summary>
    private static DateTimeOffset Local(DateOnly day, int hour, int minute)
        => new DateTimeOffset(day.ToDateTime(new TimeOnly(hour, minute)), TimeSpan.FromHours(3)).ToUniversalTime();

    private static Tenant NewTenant(Guid id, string zone) => new()
    {
        Id = id,
        Code = "T" + id.ToString("N")[..8],
        Slug = "t-" + id.ToString("N")[..8],
        Name = "Plan tenant",
        DisplayName = "Plan tenant",
        Domain = id.ToString("N")[..8] + ".example",
        Country = "TR",
        DefaultTimezone = zone,
        Settings = new TenantSettings { Timezone = zone }
    };

    private string HolderToken() => _host.Token(Holder, _tenant, TaskPermissions.Update, TaskPermissions.Read);
    private string RequesterToken() => _host.Token(Requester, _tenant, TaskPermissions.Update, TaskPermissions.Read);
    private string ColleagueToken() => _host.Token(Colleague, _tenant, TaskPermissions.Update, TaskPermissions.Read);

    private async Task<TaskItem> SeedAsync(
        Guid assignee, Guid? creator = null, string title = "Plan probe", decimal? estimateHours = null)
    {
        var task = new TaskItem
        {
            TenantId = _tenant,
            Title = title,
            AssignmentTarget = creator is null || creator == assignee
                ? TaskAssignmentTarget.SelfAssigned
                : TaskAssignmentTarget.Person,
            AssigneeUserId = assignee,
            CreatedByUserId = creator ?? assignee,
            OrganizationUnitId = Guid.NewGuid(),
            Lifecycle = TaskLifecycle.Open,
            EstimateHours = estimateHours,
            DueAt = DateTimeOffset.UtcNow.AddDays(30),
            Version = 1
        };
        await _fixture.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(task);
        return task;
    }

    private async Task SeedMeetingAsync(
        string title, DateTimeOffset start, DateTimeOffset end, Guid attendee, InvitationResponse response)
    {
        var meeting = new Meeting
        {
            TenantId = _tenant,
            Title = title,
            MeetingTypeId = Guid.NewGuid(),
            StartAt = start,
            EndAt = end,
            OrganizerUserId = Guid.NewGuid(),
            IdempotencyKey = Guid.NewGuid().ToString("N")
        };
        await _fixture.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).InsertOneAsync(meeting);
        await _fixture.Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees).InsertOneAsync(
            new MeetingAttendee { TenantId = _tenant, MeetingId = meeting.Id, UserId = attendee, InvitationResponse = response });
    }

    private Task<(HttpStatusCode Status, string Body)> PlanBlockAsync(
        TaskItem task, DateTimeOffset start, int? minutes = null, string? token = null)
        => PlanWithFreshVersionAsync(task, token ?? HolderToken(), version => minutes is null
            ? new { expectedVersion = version, plannedStartAt = start }
            : (object)new { expectedVersion = version, plannedStartAt = start, durationMinutes = minutes });

    private Task<(HttpStatusCode Status, string Body)> PlanDayAsync(TaskItem task, DateTimeOffset day)
        => PlanWithFreshVersionAsync(task, HolderToken(), version => new { expectedVersion = version, plannedDate = day });

    private async Task<(HttpStatusCode Status, string Body)> PlanWithFreshVersionAsync(
        TaskItem task, string token, Func<int, object> body)
    {
        var version = (await StoredAsync(task.Id)).Version;
        return await _host.PostJsonAsync($"/api/v1/tasks/{task.Id}/plan", token, body(version));
    }

    private Task<TaskItem> StoredAsync(Guid id)
        => _fixture.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).Find(t => t.Id == id).SingleAsync();

    private Task<BsonDocument> RawAsync(Guid id)
        => _fixture.Database.GetCollection<BsonDocument>(PlatformCollections.TaskItems)
            .Find(Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard)))
            .SingleAsync();

    private async Task<JsonElement> MyItemAsync(string token, Guid taskId)
    {
        var (status, body) = await _host.GetAsync("/api/v1/work-items/mine", token);
        Assert.Equal(HttpStatusCode.OK, status);
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("data").GetProperty("items").EnumerateArray()
            .Single(item => item.GetProperty("id").GetString() == taskId.ToString())
            .Clone();
    }

    private async Task<JsonElement> FeedMeetingAsync(string title, string day = "2026-10-05")
    {
        var (status, body) = await _host.GetAsync($"/api/v1/work/calendar?from={day}&to={day}", HolderToken());
        Assert.Equal(HttpStatusCode.OK, status);
        return Data(body).GetProperty("meetings").EnumerateArray().Single(m => m.GetProperty("title").GetString() == title);
    }

    private async Task<IReadOnlyList<JsonElement>> FeedWarningsAsync(Guid taskId, string day = "2026-10-05")
    {
        var (status, body) = await _host.GetAsync($"/api/v1/work/calendar?from={day}&to={day}", HolderToken());
        Assert.Equal(HttpStatusCode.OK, status);
        return Data(body).GetProperty("tasks").EnumerateArray()
            .Single(t => t.GetProperty("taskId").GetString() == taskId.ToString())
            .GetProperty("warnings").EnumerateArray().ToList();
    }

    private static IReadOnlyList<string?> Actions(JsonElement item)
        => item.GetProperty("actions").EnumerateArray().Select(a => a.GetProperty("code").GetString()).ToList();

    private static JsonElement Data(string body)
    {
        using var document = JsonDocument.Parse(body);
        return document.RootElement.GetProperty("data").Clone();
    }

    private static IReadOnlyList<(string? Code, string? Title)> Warnings(string body)
        => Data(body).GetProperty("warnings").EnumerateArray()
            .Select(w => (Code: w.GetProperty("code").GetString(),
                Title: w.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String
                    ? title.GetString()
                    : null))
            .ToList();

    private static string? ReasonCode(string body)
    {
        using var document = JsonDocument.Parse(body);
        return document.RootElement.TryGetProperty("reason_code", out var code) ? code.GetString() : null;
    }

    /// <summary>Closes weekends and one named holiday; every other day is a working day. Resolved throughout.</summary>
    private sealed class StubWorkingCalendar : IWorkingCalendarProvider
    {
        /// <summary>Every scope the working calendar was asked about, in order.</summary>
        public List<WorkingCalendarScope> Asked { get; } = [];

        public Task<WorkingDayResult> IsWorkingDayAsync(DateOnly date, WorkingCalendarScope scope, CancellationToken ct = default)
        {
            Asked.Add(scope);
            var holiday = date == Holiday
                ? new HolidayInfo(Guid.NewGuid(), "CUMHURIYET", HolidayName, date, date, "PublicHoliday", false, false)
                : null;
            var working = holiday is null && date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
            return Task.FromResult(new WorkingDayResult(
                WorkingCalendarResolution.Resolved, working, date, scope.CountryCode, Guid.NewGuid(), null, holiday,
                "stub", Array.Empty<string>()));
        }

        public Task<HolidayLookupResult> GetHolidayAsync(DateOnly date, WorkingCalendarScope scope, CancellationToken ct = default)
            => throw new NotSupportedException();

        public Task<WorkingDateResult> NextWorkingDayAsync(DateOnly date, WorkingCalendarScope scope, CancellationToken ct = default)
            => throw new NotSupportedException();

        public Task<WorkingDateResult> AddWorkingDaysAsync(DateOnly start, int days, WorkingCalendarScope scope, CancellationToken ct = default)
            => throw new NotSupportedException();

        public Task<WorkingDayCountResult> WorkingDaysBetweenAsync(DateOnly from, DateOnly to, WorkingCalendarScope scope, CancellationToken ct = default)
            => throw new NotSupportedException();
    }

    private sealed class Host : IDisposable
    {
        private const string Issuer = "diten-auth-calendar-engine";
        private const string Audience = "diten-platform-calendar-engine";
        private const string Secret = "WP-TASK-CALENDAR-ENGINE-01 signing key, test only, 0123456789abcdef0123";

        private readonly TestServer _server;

        public StubWorkingCalendar Calendar { get; } = new();

        public IServiceProvider Services => _server.Services;

        /// <param name="seats">§23 — the org chart and the company settings a test hands in; with none, nobody has a
        /// seat and everybody is in the tenant's zone, as before.</param>
        public Host(
            IPlatformDbContext db,
            ITaskSeatDirectory? seats = null,
            IPositionRepository? positions = null,
            IOrganizationUnitRepository? units = null,
            ILegalEntityTimeSettingRepository? settings = null,
            ILoggerProvider? logs = null)
        {
            var builder = new WebHostBuilder()
                .UseEnvironment("Test")
                .ConfigureServices(services =>
                {
                    services.AddRouting();
                    services.AddLogging(logging =>
                    {
                        if (logs is not null)
                        {
                            logging.AddProvider(logs);
                        }
                    });
                    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                        .AddJwtBearer(options =>
                        {
                            options.MapInboundClaims = false;
                            options.TokenValidationParameters = new TokenValidationParameters
                            {
                                ValidateIssuer = true,
                                ValidateAudience = true,
                                ValidateLifetime = true,
                                ValidateIssuerSigningKey = true,
                                ValidIssuer = Issuer,
                                ValidAudience = Audience,
                                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)),
                                ClockSkew = TimeSpan.Zero
                            };
                        });
                    services.AddAuthorization();
                    services.AddHttpContextAccessor();

                    services.AddScoped<ITenantContext, TenantContext>();
                    services.AddScoped<ICurrentUserContext, CurrentUserContext>();
                    services.AddScoped<ICorrelationContext>(_ =>
                    {
                        var correlation = new CorrelationContext();
                        correlation.SetCorrelationId("corr-calendar");
                        return correlation;
                    });
                    services.AddScoped<IActorPermissionContext>(sp =>
                        new ClaimsActorPermissionContext(sp.GetRequiredService<IHttpContextAccessor>()));

                    // The REAL stores, on the disposable database, in the request's tenant.
                    services.AddScoped<ITaskTransitionRepository>(sp =>
                        new TaskTransitionRepository(db, sp.GetRequiredService<ITenantContext>()));
                    services.AddScoped<ITaskItemRepository>(sp => new TaskItemRepository(
                        db, sp.GetRequiredService<ITenantContext>(), sp.GetRequiredService<ITaskTransitionRepository>()));
                    services.AddScoped<IMeetingRepository>(sp => new MeetingRepository(db, sp.GetRequiredService<ITenantContext>()));
                    services.AddScoped<IMeetingAttendeeRepository>(sp =>
                        new MeetingAttendeeRepository(db, sp.GetRequiredService<ITenantContext>()));
                    services.AddScoped<ITenantRegistryRepository>(sp =>
                        new TenantRegistryRepository(db, sp.GetRequiredService<ITenantContext>()));

                    // The REAL seam and the REAL meeting reader; only the org chart and the calendar are stubs.
                    services.AddScoped<ICalendarMeetingReader>(sp => new CalendarMeetingReader(
                        sp.GetRequiredService<IMeetingAttendeeRepository>(), sp.GetRequiredService<IMeetingRepository>()));
                    services.AddScoped<IWorkingHoursProvider>(sp => new WorkingHoursProvider(
                        sp.GetRequiredService<ITenantRegistryRepository>(),
                        sp.GetRequiredService<ITenantContext>(),
                        seats ?? new FakePositionAssignmentRepository(),
                        positions ?? new FakePositionRepository(),
                        units ?? new FakeOrganizationUnitRepository(),
                        Calendar,
                        Array.Empty<IWorkingHoursRing>(),
                        settings ?? new LegalEntityTimeSettingRepository(db, sp.GetRequiredService<ITenantContext>()),
                        sp.GetRequiredService<ILogger<WorkingHoursProvider>>(),
                        // As production registers it, one repository answers both; a fake that is only the first
                        // keeps the unit-by-unit read.
                        units as IOrganizationReportingGraphRepository));

                    services.AddScoped<IEnumerable<IWorkItemProvider>>(sp => new IWorkItemProvider[]
                    {
                        new TaskWorkItemProvider(
                            sp.GetRequiredService<ITaskItemRepository>(),
                            new FakePositionAssignmentRepository(),
                            new TaskLifecycleService(),
                            new TaskAssignmentResolver(),
                            new FakeUserDisplayNameResolver(),
                            new FakeChecklistRunRepository(),
                            new FakeTaskApprovalService(),
                            new FakeTaskDependencyRepository(),
                            new FakeTaskCommentRepository(),
                            sp.GetRequiredService<ITaskTransitionRepository>(),
                            new FakeTaskPersonalOverlayRepository(),
                            new FakeTaskWatcherRepository(),
                            sp.GetRequiredService<IActorPermissionContext>(),
                            new FakePositionRepository(),
                            new FakeOrganizationUnitRepository(),
                            SlaForTests.Real(),
                            new FakeTaskFieldDefinitionRepository(),
                            new FakeTaskTypeRepository())
                    });
                    services.AddScoped<IMediator>(sp => new Router(sp));
                    services.AddScoped<IEnumerable<IWorkItemActionDispatcher>>(sp =>
                        new IWorkItemActionDispatcher[] { new TaskWorkItemActionDispatcher(sp.GetRequiredService<IMediator>()) });
                    services.AddControllers().AddApplicationPart(typeof(WorkCalendarController).Assembly);
                })
                .Configure(app =>
                {
                    app.UseRouting();
                    app.UseAuthentication();
                    app.UseTenantResolution();
                    app.UseAuthorization();
                    app.UseEndpoints(endpoints => endpoints.MapControllers());
                });

            _server = new TestServer(builder);
        }

        public string Token(Guid user, Guid tenant, params string[] keys)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.ToString()),
                new(JwtRegisteredClaimNames.Email, $"{user:N}@tenant.example"),
                new("tenant_id", tenant.ToString()),
                new("actor_type", "tenant_user")
            };
            claims.AddRange(keys.Select(key => new Claim("permission", key)));

            var token = new JwtSecurityToken(
                issuer: Issuer,
                audience: Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<(HttpStatusCode Status, string Body)> GetAsync(string path, string bearer)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
            var response = await _server.CreateClient().SendAsync(request);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        public async Task<(HttpStatusCode Status, string Body)> PostJsonAsync(string path, string bearer, object body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
            var response = await _server.CreateClient().SendAsync(request);
            return (response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        public Task<(HttpStatusCode Status, string Body)> PostActionAsync(
            Guid itemId, string actionCode, string bearer, object payload)
            => PostJsonAsync($"/api/v1/work-items/{itemId}/actions/{actionCode}", bearer, new { providerCode = "tasks", payload });

        public void Dispose() => _server.Dispose();
    }

    // ── §23 (D2-6) — stores that fail, on every member either path calls ────────────────────────────────────────

    private static InvalidOperationException Down() => new("test: the store is down");

    private sealed class ThrowingSeats : ITaskSeatDirectory
    {
        public Task<IReadOnlyList<PositionAssignment>> ActiveAsync(CancellationToken ct) => throw Down();
        public Task<IReadOnlyList<PositionAssignment>> ActiveForUserAsync(Guid userId, CancellationToken ct) => throw Down();
        public Task<IReadOnlyList<Guid>> PositionIdsForUserAsync(Guid userId, CancellationToken ct) => throw Down();
        public Task<bool> HoldsAnyAsync(Guid userId, IReadOnlySet<Guid> positionIds, CancellationToken ct) => throw Down();
        public Task<IReadOnlyList<Guid>> HoldersOfAsync(IReadOnlySet<Guid> positionIds, CancellationToken ct) => throw Down();
        public Task<IReadOnlySet<Guid>> EverAssignedUserIdsAsync(CancellationToken ct) => throw Down();
        public Task<IReadOnlyDictionary<Guid, PrimarySeat>> PrimarySeatsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct)
            => throw Down();
    }

    private sealed class ThrowingPositions : IPositionRepository
    {
        public Task<Position?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw Down();
        public Task<IReadOnlyList<Position>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default) => throw Down();
        public Task<IReadOnlyList<Position>> GetAllAsync(CancellationToken ct = default) => throw Down();
        public Task<Position> CreateAsync(Position position, CancellationToken ct = default) => throw Down();
        public Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken ct = default) => throw Down();
        public Task UpdateAsync(Position position, CancellationToken ct = default) => throw Down();
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => throw Down();
    }

    private sealed class ThrowingUnits : IOrganizationUnitRepository, IOrganizationReportingGraphRepository
    {
        public Task<OrganizationUnit?> GetByIdAsync(Guid id, CancellationToken ct = default) => throw Down();
        public Task<IReadOnlyList<OrganizationUnit>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default)
            => throw Down();
        public Task<IReadOnlyList<OrganizationUnit>> GetAllAsync(CancellationToken ct = default) => throw Down();
        public Task<OrganizationUnit> CreateAsync(OrganizationUnit organizationUnit, CancellationToken ct = default) => throw Down();
        public Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null, CancellationToken ct = default) => throw Down();
        public Task UpdateAsync(OrganizationUnit organizationUnit, CancellationToken ct = default) => throw Down();
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => throw Down();
        public Task<long> ReadStructureTokenAsync(CancellationToken ct = default) => throw Down();
        public Task<bool> TryAdvanceStructureTokenAndUpdateAsync(
            long expectedToken, OrganizationUnit unit, CancellationToken ct = default) => throw Down();
    }

    private sealed class ThrowingSettings : ILegalEntityTimeSettingRepository
    {
        public Task<LegalEntityTimeSetting?> GetByLegalEntityIdAsync(Guid legalEntityId, CancellationToken ct = default) => throw Down();
        public Task<IReadOnlyList<LegalEntityTimeSetting>> ListByLegalEntityIdsAsync(
            IReadOnlyCollection<Guid> legalEntityIds, CancellationToken ct = default) => throw Down();
        public Task<IReadOnlyList<LegalEntityTimeSetting>> ListAsync(CancellationToken ct = default) => throw Down();
        public Task<bool> AnyTimerEnabledAsync(CancellationToken ct = default) => throw Down();
        public Task<bool> TryCreateAsync(LegalEntityTimeSetting setting, CancellationToken ct = default) => throw Down();
        public Task<bool> UpdateAsync(LegalEntityTimeSetting setting, int expectedVersion, CancellationToken ct = default) => throw Down();
    }

    /// <summary>Routes each request this flow sends to its REAL handler, built over the request's own services.</summary>
    private sealed class Router(IServiceProvider services) : IMediator
    {
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        {
            var tasks = services.GetRequiredService<ITaskItemRepository>();
            var currentUser = services.GetRequiredService<ICurrentUserContext>();
            object response = request switch
            {
                PlanTaskItemCommand command => await new PlanTaskItemHandler(
                    tasks, new TaskLifecycleService(), currentUser,
                    services.GetRequiredService<IWorkingHoursProvider>(),
                    services.GetRequiredService<ICalendarMeetingReader>(), writeGate: TaskWriteGateDoubles.Open).Handle(command, ct),
                UnplanTaskItemCommand command => await new UnplanTaskItemHandler(
                    tasks, new TaskLifecycleService(), currentUser, writeGate: TaskWriteGateDoubles.Open).Handle(command, ct),
                GetMyWorkCalendarQuery query => await new GetMyWorkCalendarHandler(
                    tasks, new TaskLifecycleService(),
                    services.GetRequiredService<IWorkingHoursProvider>(),
                    services.GetRequiredService<ICalendarMeetingReader>(),
                    services.GetRequiredService<IMeetingAttendeeRepository>(),
                    services.GetRequiredService<IMeetingRepository>(),
                    currentUser).Handle(query, ct),
                GetMyWorkItemsQuery query => await new GetMyWorkItemsHandler(
                    services.GetRequiredService<IEnumerable<IWorkItemProvider>>(),
                    currentUser,
                    Options.Create(new WorkAggregationResilienceOptions()),
                    NullLogger<GetMyWorkItemsHandler>.Instance).Handle(query, ct),
                _ => throw new InvalidOperationException($"Unexpected request {request.GetType().Name}.")
            };
            return (TResponse)response;
        }

        public Task<object?> Send(object request, CancellationToken ct = default) => throw new NotSupportedException();

        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest
            => throw new NotSupportedException();

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
            IStreamRequest<TResponse> request, CancellationToken ct = default) => throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default)
            => throw new NotSupportedException();

        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();

        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default)
            where TNotification : INotification => throw new NotSupportedException();
    }
}
