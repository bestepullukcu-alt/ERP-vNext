using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Audit.Services;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

using Task = System.Threading.Tasks.Task;

/// <summary>
/// MOD-0357 S28-6 (BL-541) — the report and its export mask what the reader may not read or view, on a REAL database and
/// over the PRODUCTION task read rule (<see cref="RealTaskReadRule"/>, never a stand-in). One action (a task born in
/// meeting M0 and carried to M1) is read by five different people:
/// <list type="bullet">
///   <item><c>Owner</c> — holds the task and organizes M0; not part of M1: reads the task, cannot view M1.</item>
///   <item><c>Both</c> — attendee of M0 and of M1; not the task's holder: cannot read the task, can view M1.</item>
///   <item><c>OnlyM0</c> — attendee of M0 only: cannot read the task, cannot view M1.</item>
///   <item><c>ReadAll</c> — holds <c>read-all</c>, part of nothing: views both meetings, cannot read the task.</item>
///   <item><c>M1Organizer</c> — organizes M1 and is not part of M0: sees no row at all (the row belongs to M0).</item>
/// </list>
/// </summary>
[Trait("Category", "Mongo")]
public sealed class MeetingReportMaskingMongoTests : IAsyncLifetime
{
    private readonly Guid _owner = Guid.NewGuid();
    private readonly Guid _both = Guid.NewGuid();
    private readonly Guid _onlyM0 = Guid.NewGuid();
    private readonly Guid _readAllHolder = Guid.NewGuid();
    private readonly Guid _m1Organizer = Guid.NewGuid();

    private MongoIntegrationHarness _harness = null!;
    private MeetingRepository _meetings = null!;
    private MeetingTypeRepository _types = null!;
    private MeetingAttendeeRepository _attendees = null!;
    private MeetingMinutesVersionRepository _minutesVersions = null!;
    private RecordLinkService _recordLinks = null!;
    private TaskItemRepository _tasks = null!;

    private Meeting _m0 = null!;
    private Meeting _m1 = null!;
    private TaskItem _task = null!;
    private DateTimeOffset _due;

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateAsync(
            SchemaProfile.Meetings, SchemaProfile.WorkflowWorkCenter, SchemaProfile.AccessGovernance);
        _meetings = new MeetingRepository(_harness.DbContext, _harness.TenantContext);
        _types = new MeetingTypeRepository(_harness.DbContext, _harness.TenantContext);
        _attendees = new MeetingAttendeeRepository(_harness.DbContext, _harness.TenantContext);
        _minutesVersions = new MeetingMinutesVersionRepository(_harness.DbContext, _harness.TenantContext);
        _recordLinks = new RecordLinkService(
            new RecordLinkRepository(_harness.DbContext, _harness.TenantContext),
            _harness.TenantContext,
            new FakeCurrentUserContext(_owner));
        _tasks = new TaskItemRepository(
            _harness.DbContext, _harness.TenantContext, new TaskTransitionRepository(_harness.DbContext, _harness.TenantContext));

        _m0 = await SeedMeetingAsync("Kök toplantı", organizer: _owner, DateTimeOffset.UtcNow, _both, _onlyM0);
        _m1 = await SeedMeetingAsync("Devam toplantısı", organizer: _m1Organizer, DateTimeOffset.UtcNow.AddDays(1), _both);

        _due = DateTimeOffset.UtcNow.AddDays(-3);
        _task = await _tasks.CreateAsync(new TaskItem
        {
            TenantId = _harness.TenantId,
            OrganizationUnitId = Guid.NewGuid(),
            Title = "Gizli bütçe kalemi",
            AssignmentTarget = TaskAssignmentTarget.Person,
            AssigneeUserId = _owner,
            CreatedByUserId = _owner,
            Lifecycle = TaskLifecycle.Open,
            DueAt = _due
        });
        await LinkAsync(_m0.Id, RecordLinkTypes.BornFromMeeting);
        await LinkAsync(_m1.Id, RecordLinkTypes.Agenda);
    }

    public async Task DisposeAsync()
    {
        var tenants = new[] { _harness.TenantId };
        await _harness.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings)
            .DeleteManyAsync(Builders<Meeting>.Filter.In(x => x.TenantId, tenants));
        await _harness.Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees)
            .DeleteManyAsync(Builders<MeetingAttendee>.Filter.In(x => x.TenantId, tenants));
        await _harness.Database.GetCollection<MeetingType>(PlatformCollections.MeetingTypes)
            .DeleteManyAsync(Builders<MeetingType>.Filter.In(x => x.TenantId, tenants));
        await _harness.Database.GetCollection<RecordLink>(PlatformCollections.MeetingRecordLinks)
            .DeleteManyAsync(Builders<RecordLink>.Filter.In(x => x.TenantId, tenants));
        await _harness.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems)
            .DeleteManyAsync(Builders<TaskItem>.Filter.In(x => x.TenantId, tenants));
        await _harness.DisposeAsync();
    }

    // ── the screen's response ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_read_all_holder_who_cannot_read_the_task_gets_the_row_masked_with_lifecycle_and_overdue_kept()
    {
        var report = await ReportAsync(_readAllHolder, hasReadAll: true);

        var row = Assert.Single(report.Actions);
        Assert.Equal(TaskLinks.InaccessibleTitleCode, row.Title);
        Assert.Null(row.AssigneeUserId);
        Assert.Null(row.DueAt);
        Assert.Equal(nameof(TaskLifecycle.Open), row.Lifecycle);
        Assert.True(row.IsOverdue);                         // decided on the stored due date, before the mask
        Assert.Equal(1, report.Totals.OpenActionCount);
        Assert.Equal(1, report.Totals.OverdueActionCount);  // the tiles stay true
        Assert.DoesNotContain("Gizli bütçe kalemi", JsonSerializer.Serialize(report));
    }

    [Fact]
    public async Task The_holder_of_the_task_reads_its_title_assignee_and_due_date()
    {
        var report = await ReportAsync(_owner);

        var row = Assert.Single(report.Actions);
        Assert.Equal("Gizli bütçe kalemi", row.Title);
        Assert.Equal(_owner, row.AssigneeUserId);
        Assert.Equal(_due.ToUnixTimeMilliseconds(), row.DueAt!.Value.ToUnixTimeMilliseconds());
        Assert.True(row.IsOverdue);
    }

    [Fact]
    public async Task A_reader_who_cannot_view_the_current_meeting_gets_the_placeholder_and_a_null_id()
    {
        var report = await ReportAsync(_owner);

        var row = Assert.Single(report.Actions);
        Assert.Equal(MeetingReportActionRowDto.MeetingNotAccessibleCode, row.CurrentMeetingTitle);
        Assert.Null(row.CurrentMeetingId);
        Assert.Equal(_m0.Id, row.OriginMeetingId);          // the origin comes from the visible set and is unchanged
        Assert.Equal("Kök toplantı", row.OriginMeetingTitle);
        Assert.DoesNotContain("Devam toplantısı", JsonSerializer.Serialize(report));
        Assert.DoesNotContain(_m1.Id.ToString(), JsonSerializer.Serialize(report));
    }

    [Fact]
    public async Task A_reader_who_can_view_the_current_meeting_still_gets_its_id_and_title()
    {
        foreach (var (caller, readAll) in new[] { (_both, false), (_readAllHolder, true) })
        {
            var row = Assert.Single((await ReportAsync(caller, readAll)).Actions);

            Assert.Equal(_m1.Id, row.CurrentMeetingId);
            Assert.Equal("Devam toplantısı", row.CurrentMeetingTitle);
        }
    }

    [Fact]
    public async Task A_reader_who_can_neither_read_the_task_nor_view_the_current_meeting_gets_both_masks()
    {
        var row = Assert.Single((await ReportAsync(_onlyM0)).Actions);

        Assert.Equal(TaskLinks.InaccessibleTitleCode, row.Title);
        Assert.Equal(MeetingReportActionRowDto.MeetingNotAccessibleCode, row.CurrentMeetingTitle);
        Assert.Null(row.CurrentMeetingId);
        Assert.Null(row.AssigneeUserId);
        Assert.Null(row.DueAt);
    }

    [Fact]
    public async Task The_row_belongs_to_a_meeting_the_reader_can_view_so_a_reader_of_the_other_meeting_only_sees_no_row()
    {
        var report = await ReportAsync(_m1Organizer);

        Assert.Empty(report.Actions);
    }

    [Fact]
    public async Task The_task_read_rule_is_asked_once_for_all_the_tasks_of_the_report()
    {
        var second = await _tasks.CreateAsync(new TaskItem
        {
            TenantId = _harness.TenantId, OrganizationUnitId = Guid.NewGuid(), Title = "İkinci iş",
            AssignmentTarget = TaskAssignmentTarget.Person, AssigneeUserId = _owner, CreatedByUserId = _owner,
            Lifecycle = TaskLifecycle.Open
        });
        await _recordLinks.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, _m0.Id),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, second.Id),
            RecordLinkTypes.BornFromMeeting, ct: CancellationToken.None);
        var counting = new CountingReadRule(RealTaskReadRule.Over(_tasks, _owner));

        var response = await new GetMeetingReportHandler(
                _meetings, _types, _attendees, _minutesVersions, _recordLinks, _tasks, counting,
                new FakeCurrentUserContext(_owner), new FakeActorPermissionContext(), new FakeUserDisplayNameResolver())
            .Handle(new GetMeetingReportQuery(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(2), null, null, "corr"),
                CancellationToken.None);

        Assert.Equal(2, response.Data!.Actions.Count);
        Assert.Equal(1, counting.BatchReads);
    }

    // ── the export ───────────────────────────────────────────────────────────────────────────────────────────

    public static TheoryData<string, string, string> Locales => new()
    {
        { "en", "A task you do not have access to", "A meeting you do not have access to" },
        { "tr", "Erişiminiz olmayan bir görev", "Erişiminiz olmayan bir toplantı" },
        { "fr", "Une tâche à laquelle vous n'avez pas accès", "Une réunion à laquelle vous n'avez pas accès" },
        { "es", "Una tarea a la que no tiene acceso", "Una reunión a la que no tiene acceso" },
        { "zh", "您无权访问的任务", "您无权访问的会议" },
        { "ar", "مهمة ليس لديك صلاحية الوصول إليها", "اجتماع ليس لديك صلاحية الوصول إليه" },
        { "ru", "Задача, к которой у вас нет доступа", "Совещание, к которому у вас нет доступа" },
        { "RU", "Задача, к которой у вас нет доступа", "Совещание, к которому у вас нет доступа" },
        { "xx", "A task you do not have access to", "A meeting you do not have access to" },
        { "", "A task you do not have access to", "A meeting you do not have access to" }
    };

    [Theory]
    [MemberData(nameof(Locales))]
    public async Task The_csv_export_carries_the_locales_text_for_both_placeholders_an_empty_id_and_no_raw_code(
        string locale, string taskText, string meetingText)
    {
        var csv = await ExportAsync(_onlyM0, locale, "csv");

        var cells = DataRow(csv);
        Assert.Equal(taskText, cells[1]);           // Title
        Assert.Equal(string.Empty, cells[3]);       // DueAt
        Assert.Equal("Open", cells[2]);             // Lifecycle kept
        Assert.Equal("1", cells[4]);                // IsOverdue kept
        Assert.Equal(string.Empty, cells[5]);       // AssigneeUserId
        Assert.Equal(meetingText, cells[9]);        // CurrentMeetingTitle
        Assert.Equal(string.Empty, cells[8]);       // CurrentMeetingId: empty, not a code and not a guid
        AssertNoRawCode(csv);
        Assert.DoesNotContain("Gizli bütçe kalemi", csv, StringComparison.Ordinal);
        Assert.DoesNotContain(_m1.Id.ToString(), csv, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [MemberData(nameof(Locales))]
    public async Task The_json_export_carries_the_locales_text_for_both_placeholders_a_null_id_and_no_raw_code(
        string locale, string taskText, string meetingText)
    {
        var json = await ExportAsync(_onlyM0, locale, "json");

        using var document = JsonDocument.Parse(json);
        var row = document.RootElement.GetProperty("rows").EnumerateArray().Single();
        Assert.Equal(taskText, row.GetProperty("title").GetString());
        Assert.Equal(meetingText, row.GetProperty("currentMeetingTitle").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("currentMeetingId").ValueKind);
        Assert.Equal(JsonValueKind.Null, row.GetProperty("assigneeUserId").ValueKind);
        Assert.Equal(JsonValueKind.Null, row.GetProperty("dueAt").ValueKind);
        Assert.True(row.GetProperty("isOverdue").GetBoolean());
        AssertNoRawCode(json);
    }

    [Fact]
    public async Task The_export_of_a_reader_who_may_see_everything_keeps_the_real_cells()
    {
        var csv = await ExportAsync(_owner, "en", "csv");
        var owner = DataRow(csv);
        Assert.Equal("Gizli bütçe kalemi", owner[1]);
        Assert.Equal(_owner.ToString(), owner[5]);
        Assert.NotEqual(string.Empty, owner[3]);

        var bothCsv = await ExportAsync(_both, "en", "csv");
        var both = DataRow(bothCsv);
        Assert.Equal(_m1.Id.ToString(), both[8]);
        Assert.Equal("Devam toplantısı", both[9]);
    }

    [Fact]
    public async Task The_export_rows_equal_the_screen_rows_except_the_two_codes_written_as_text()
    {
        var screen = Assert.Single((await ReportAsync(_onlyM0)).Actions);
        var json = await ExportAsync(_onlyM0, "en", "json");

        using var document = JsonDocument.Parse(json);
        var row = document.RootElement.GetProperty("rows").EnumerateArray().Single();
        Assert.Equal(screen.TaskId, row.GetProperty("taskId").GetGuid());
        Assert.Equal(screen.Lifecycle, row.GetProperty("lifecycle").GetString());
        Assert.Equal(screen.IsOverdue, row.GetProperty("isOverdue").GetBoolean());
        Assert.Equal(screen.OriginMeetingId, row.GetProperty("originMeetingId").GetGuid());
        Assert.Equal(screen.OriginMeetingTitle, row.GetProperty("originMeetingTitle").GetString());
        Assert.NotEqual(screen.Title, row.GetProperty("title").GetString());
        Assert.NotEqual(screen.CurrentMeetingTitle, row.GetProperty("currentMeetingTitle").GetString());
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────

    private static void AssertNoRawCode(string content)
    {
        Assert.DoesNotContain(TaskLinks.InaccessibleTitleCode, content, StringComparison.Ordinal);
        Assert.DoesNotContain(MeetingReportActionRowDto.MeetingNotAccessibleCode, content, StringComparison.Ordinal);
    }

    /// <summary>The first data row of an action CSV: BOM, the disclaimer line, an empty line, the header, then rows.</summary>
    private static string[] DataRow(string csv)
    {
        var lines = csv.TrimStart('﻿').Split("\r\n");
        Assert.Equal(string.Empty, lines[1]);
        Assert.StartsWith("TaskId,Title,Lifecycle,DueAt,IsOverdue,AssigneeUserId,OriginMeetingId,OriginMeetingTitle,CurrentMeetingId,CurrentMeetingTitle", lines[2]);
        return SplitCsv(lines[3]);
    }

    private static string[] SplitCsv(string line)
    {
        var cells = new List<string>();
        var current = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (quoted)
            {
                if (c == '"' && i + 1 < line.Length && line[i + 1] == '"') { current.Append('"'); i++; }
                else if (c == '"') { quoted = false; }
                else { current.Append(c); }
            }
            else if (c == '"') { quoted = true; }
            else if (c == ',') { cells.Add(current.ToString()); current.Clear(); }
            else { current.Append(c); }
        }

        cells.Add(current.ToString());
        return [.. cells];
    }

    private async Task<string> ExportAsync(Guid caller, string locale, string format)
    {
        var handler = new ExportMeetingReportHandler(
            _meetings, _types, _attendees, _minutesVersions, _recordLinks, _tasks,
            RealTaskReadRule.Over(_tasks, caller),
            new FakeCurrentUserContext(caller), new FakeActorPermissionContext(), new AcceptingExportAuditWriter());

        var response = await handler.Handle(
            new ExportMeetingReportQuery(
                DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(2), null, null,
                MeetingReportDatasets.Actions, format, locale, "corr-s28-6"),
            CancellationToken.None);

        Assert.True(response.IsSuccessful, string.Join("; ", response.Errors));
        return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetString(response.Data!.Content);
    }

    private async Task<MeetingReportDto> ReportAsync(Guid caller, bool hasReadAll = false)
    {
        var response = await new GetMeetingReportHandler(
                _meetings, _types, _attendees, _minutesVersions, _recordLinks, _tasks,
                RealTaskReadRule.Over(_tasks, caller),
                new FakeCurrentUserContext(caller),
                new FakeActorPermissionContext(hasReadAll ? [MeetingPermissions.ReadAll] : []),
                new FakeUserDisplayNameResolver())
            .Handle(new GetMeetingReportQuery(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(2), null, null, "corr"),
                CancellationToken.None);
        Assert.True(response.IsSuccessful, string.Join("; ", response.Errors));
        return response.Data!;
    }

    private async Task<Meeting> SeedMeetingAsync(string title, Guid organizer, DateTimeOffset start, params Guid[] attendees)
    {
        var type = await _types.CreateAsync(new MeetingType { TenantId = _harness.TenantId, Name = "S28-6-" + Guid.NewGuid(), CreatedBy = "test" });
        var meeting = await _meetings.CreateAsync(new Meeting
        {
            TenantId = _harness.TenantId, Title = title, MeetingTypeId = type.Id, StartAt = start, EndAt = start.AddHours(1),
            OrganizerUserId = organizer, IdempotencyKey = Guid.NewGuid().ToString("N"), CreatedBy = "test"
        });
        foreach (var userId in attendees.Prepend(organizer).Distinct())
        {
            await _attendees.CreateAsync(new MeetingAttendee
            {
                TenantId = _harness.TenantId, MeetingId = meeting.Id, UserId = userId,
                InvitationResponse = InvitationResponse.Accepted, CreatedBy = "test"
            });
        }

        return meeting;
    }

    private Task<RecordLink> LinkAsync(Guid meetingId, string linkType) => _recordLinks.AddLinkAsync(
        new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, meetingId),
        new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, _task.Id),
        linkType, ct: CancellationToken.None);

    private sealed class AcceptingExportAuditWriter : IDataExportAuditWriter
    {
        public Task<DataExportAuditResult> RecordAsync(DataExportAuditEntry entry, CancellationToken ct = default)
            => Task.FromResult(new DataExportAuditResult(true, Domain.Enums.AuditActorType.TenantUser, null, null));
    }

    /// <summary>The production read rule, counting its batch reads.</summary>
    private sealed class CountingReadRule(ITaskReadAccessPolicy inner) : ITaskReadAccessPolicy
    {
        public int BatchReads { get; private set; }

        public Task<bool> CanReadAsync(TaskItem task, Guid actorUserId, CancellationToken ct) => inner.CanReadAsync(task, actorUserId, ct);

        public Task<IReadOnlySet<Guid>> ResolveDataLegCandidatesAsync(TaskItem task, CancellationToken ct) =>
            inner.ResolveDataLegCandidatesAsync(task, ct);

        public Task<IReadOnlySet<Guid>> ReadableTaskIdsAsync(IReadOnlyCollection<TaskItem> tasks, Guid actorUserId, CancellationToken ct)
        {
            BatchReads++;
            return inner.ReadableTaskIdsAsync(tasks, actorUserId, ct);
        }

        public Task<TaskReadGround> ReadGroundAsync(TaskItem task, Guid actorUserId, CancellationToken ct) =>
            inner.ReadGroundAsync(task, actorUserId, ct);

        public Task<IReadOnlyDictionary<Guid, TaskReadGround>> ReadGroundsAsync(
            IReadOnlyCollection<TaskItem> tasks, Guid actorUserId, CancellationToken ct) => inner.ReadGroundsAsync(tasks, actorUserId, ct);
    }
}
