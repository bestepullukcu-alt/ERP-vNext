using System.Net;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>One replica set and one HTTP host for the whole matrix; every row seeds its own meeting.</summary>
public sealed class MeetingWriteMatrixFixture : IAsyncLifetime
{
    public DisposableMongoReplicaSet Mongo { get; private set; } = null!;

    internal MeetingAccessHttpMongoHost Host { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Mongo = await DisposableMongoReplicaSet.StartAsync();
        Host = await MeetingAccessHttpMongoHost.StartAsync(Mongo, "diten_platform_tx_meeting_write_matrix");
    }

    public async Task DisposeAsync()
    {
        if (Host is not null)
        {
            await Host.DisposeAsync();
        }

        if (Mongo is not null)
        {
            await Mongo.DisposeAsync();
        }
    }
}

/// <summary>
/// MOD-0357 S28-8 (P4) — the write matrix over HTTP (TestServer, real controller, real handlers, real Mongo): the 15 write
/// handlers of S28-1 × {organizer, attendee, <c>read-all</c> non-participant, non-participant holding the write key, platform
/// actor, other tenant}, plus the keyless caller and the deleted meeting. A row's name says the handler and the role.
/// <list type="bullet">
///   <item>Organizer, attendee, <c>read-all</c>: the handler's success, as its key allows. From S30, on the nine managed
///     commands the attendee and the <c>read-all</c> non-participant do not manage the meeting: 403
///     <c>MEETING_MANAGE_NOT_ALLOWED</c>, nothing written.</item>
///   <item>Non-participant holding the key: that handler's 404, byte for byte, and the database holds exactly what it held
///     (every collection a meeting write reaches, plus the mail double).</item>
///   <item>Platform actor: 403 from the tenant route before the controller (K-21); nothing changes. The platform actor's
///     <c>read-all</c> is measured at handler level (<c>MeetingWriteAccessTests</c>, <c>MeetingCommandHandlerTests</c>).</item>
///   <item>Other tenant: the 404 too. No key: 403, and the body names no meeting.</item>
///   <item>Deleted meeting: 404 for everyone.</item>
/// </list>
/// Then the rows of fix round 2: every handler on a cancelled and on a completed meeting (a non-viewer gets the 404, never
/// the 409 state answer), body equality (the body for an existing meeting the caller cannot view equals the body for an id
/// that does not exist), <c>SaveMinutesDraft</c> naming a non-attendee, and <c>RespondToInvitation</c>.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class MeetingWriteMatrixHttpMongoTests : IClassFixture<MeetingWriteMatrixFixture>
{
    private const string Meetings = "/api/v1/meetings";
    private static readonly DateTimeOffset Start = new(2031, 9, 1, 9, 0, 0, TimeSpan.Zero);

    private static readonly Guid Organizer = MeetingAccessHttpMongoHost.Organizer;
    private static readonly Guid Attendee = MeetingAccessHttpMongoHost.Attendee;
    private static readonly Guid Stranger = MeetingAccessHttpMongoHost.Stranger;
    private static readonly Guid ReadAllHolder = MeetingAccessHttpMongoHost.Invitee;
    private static readonly Guid Colleague = MeetingAccessHttpMongoHost.Colleague;

    private readonly MeetingAccessHttpMongoHost _host;

    public MeetingWriteMatrixHttpMongoTests(MeetingWriteMatrixFixture fixture) => _host = fixture.Host;

    // ── the 15 handlers: route, key, the data they need, and the 404 each one answers ────────────────────────

    internal sealed class Scenario
    {
        public Meeting Meeting { get; set; } = null!;
        public List<AgendaItem> Lines { get; } = [];
        public TaskItem? Task { get; set; }
        public MeetingMinutesVersion? Minutes { get; set; }
        /// <summary>How many tasks the tenant held before the request (the bridge must not make another).</summary>
        public long TasksBefore { get; set; }
    }

    internal sealed record Call(HttpMethod Method, string Path, object? Body);

    internal sealed record Spec(
        string Name,
        string[] Keys,
        Func<MeetingAccessHttpMongoHost, Scenario, Guid, Task> Seed,
        Func<MeetingAccessHttpMongoHost, Scenario, Call> Request,
        Func<MeetingAccessHttpMongoHost, Scenario, Guid?, Task> Wrote)
    {
        // Wrote (S28 P5 C1) — what a successful call leaves in the DATABASE; a 2xx alone says nothing about a write. The third
        // argument is the task id the answer carried (only CreateTaskFromMeeting uses it).

        /// <summary>Follow-up and the two bridge handlers word their 404 on their own; the others share one sentence.</summary>
        /// <summary>What the envelope's <c>data</c> holds on a 404: <c>{}</c> for the handlers whose response type is built without
        /// data, <c>null</c> for the others. Measured per handler; the bytes are pinned, so a change shows.</summary>
        public string Data => Name is "UpdateMeeting" or "CancelMeeting" or "ReassignMeetingOrganizer" or "RemoveMeetingAttendee"
            or "ReorderAgenda" or "UpdateAgendaItem" or "DeleteAgendaItem" or "LinkExistingTask" ? "{}" : "null";

        public (string Code, string Text) NotFound => Name switch
        {
            ScheduleFollowUpMeetingHandlerName => (MeetingReasonCodes.FollowUpNotFound, "This meeting could not be found."),
            "CreateTaskFromMeeting" or "LinkExistingTask" => (MeetingReasonCodes.NotFound, "This meeting could not be found."),
            _ => (MeetingReasonCodes.NotFound, "The meeting does not exist.")
        };
    }

    private const string ScheduleFollowUpMeetingHandlerName = "ScheduleFollowUpMeeting";

    private static Task NothingToSeed(MeetingAccessHttpMongoHost host, Scenario s, Guid caller) => Task.CompletedTask;

    private static string[] Key(params string[] keys) => keys;

    internal static readonly IReadOnlyList<Spec> Handlers =
    [
        new("UpdateMeeting", Key(MeetingPermissions.Update), NothingToSeed,
            (h, s) => new(HttpMethod.Put, $"{Meetings}/{s.Meeting.Id}", new
            {
                title = "Yeni başlık", meetingTypeId = h.TypeId, startAt = Start, endAt = Start.AddHours(2),
                location = (string?)null, description = (string?)null, expectedVersion = s.Meeting.Version
            }),
            async (h, s, _) =>
            {
                var stored = await MeetingOfAsync(h, s.Meeting.Id);
                Assert.Equal("Yeni başlık", stored.Title);
                Assert.True(stored.Version > s.Meeting.Version, $"version {s.Meeting.Version} -> {stored.Version}");
            }),
        new("CancelMeeting", Key(MeetingPermissions.Update), NothingToSeed,
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/cancel", new { reason = "Gerek kalmadı", expectedVersion = s.Meeting.Version }),
            async (h, s, _) => Assert.Equal(MeetingLifecycle.Cancelled, (await MeetingOfAsync(h, s.Meeting.Id)).Lifecycle)),
        new("ReassignMeetingOrganizer", Key(MeetingPermissions.Update), NothingToSeed,
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/reassign-organizer",
                new { newOrganizerUserId = Colleague, expectedVersion = s.Meeting.Version }),
            async (h, s, _) => Assert.Equal(Colleague, (await MeetingOfAsync(h, s.Meeting.Id)).OrganizerUserId)),
        new("AddMeetingAttendees", Key(MeetingPermissions.Update), NothingToSeed,
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/attendees", new { userIds = new[] { MeetingAccessHttpMongoHost.Scheduler } }),
            async (h, s, _) => Assert.Single(
                await h.AttendeesOfAsync(s.Meeting.Id), a => a.UserId == MeetingAccessHttpMongoHost.Scheduler && !a.IsDeleted)),
        new("RemoveMeetingAttendee", Key(MeetingPermissions.Update),
            async (h, s, caller) => await AddAttendeeRowAsync(h, s.Meeting.Id, Colleague),
            (h, s) => new(HttpMethod.Delete, $"{Meetings}/{s.Meeting.Id}/attendees/{Colleague}", null),
            // Removal is a soft delete: the row stays, marked deleted.
            async (h, s, _) => Assert.True(
                Assert.Single(await h.AttendeesOfAsync(s.Meeting.Id), a => a.UserId == Colleague).IsDeleted)),
        new("AddAgendaItem", Key(MeetingPermissions.Update), NothingToSeed,
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/agenda", new { text = "Yeni madde" }),
            async (h, s, _) => Assert.Single(await h.AgendaLinesOfAsync(s.Meeting.Id), l => l.Text == "Yeni madde" && !l.IsDeleted)),
        new("ReorderAgenda", Key(MeetingPermissions.Update),
            async (h, s, caller) => await AddLinesAsync(h, s, 2),
            (h, s) => new(HttpMethod.Put, $"{Meetings}/{s.Meeting.Id}/agenda/order",
                new { orderedAgendaItemIds = s.Lines.OrderByDescending(l => l.SortOrder).Select(l => l.Id).ToArray() }),
            async (h, s, _) => Assert.Equal(
                s.Lines.OrderByDescending(l => l.SortOrder).Select(l => l.Id).ToArray(),
                (await h.AgendaLinesOfAsync(s.Meeting.Id)).OrderBy(l => l.SortOrder).Select(l => l.Id).ToArray())),
        new("UpdateAgendaItem", Key(MeetingPermissions.Update),
            async (h, s, caller) => await AddLinesAsync(h, s, 1),
            (h, s) => new(HttpMethod.Put, $"{Meetings}/{s.Meeting.Id}/agenda/{s.Lines[0].Id}",
                new { text = "Değişen madde", expectedVersion = s.Lines[0].Version }),
            async (h, s, _) => Assert.Equal(
                "Değişen madde", Assert.Single(await h.AgendaLinesOfAsync(s.Meeting.Id), l => l.Id == s.Lines[0].Id).Text)),
        new("DeleteAgendaItem", Key(MeetingPermissions.Update),
            async (h, s, caller) => await AddLinesAsync(h, s, 1),
            (h, s) => new(HttpMethod.Delete, $"{Meetings}/{s.Meeting.Id}/agenda/{s.Lines[0].Id}", null),
            async (h, s, _) => Assert.True(
                Assert.Single(await h.AgendaLinesOfAsync(s.Meeting.Id), l => l.Id == s.Lines[0].Id).IsDeleted)),
        new("SaveMinutesDraft", Key(MeetingPermissions.MinutesWrite), NothingToSeed,
            (h, s) => new(HttpMethod.Put, $"{Meetings}/{s.Meeting.Id}/minutes/draft",
                new { attendance = Array.Empty<object>(), decisions = new[] { new { text = "Karar", decidedByUserId = (Guid?)null } }, expectedVersion = (int?)null }),
            async (h, s, _) =>
            {
                var draft = Assert.Single(await MinutesOfAsync(h, s.Meeting.Id));
                Assert.Equal(MinutesStatus.Draft, draft.Status);
                Assert.Equal("Karar", Assert.Single(draft.Decisions).Text);
            }),
        new("PublishMinutes", Key(MeetingPermissions.MinutesPublish),
            async (h, s, caller) => await AddMinutesAsync(h, s, MinutesStatus.Draft),
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/minutes/publish", new { expectedVersion = s.Minutes!.Version }),
            async (h, s, _) => Assert.Equal(
                MinutesStatus.Published, Assert.Single(await MinutesOfAsync(h, s.Meeting.Id), v => v.Id == s.Minutes!.Id).Status)),
        new("CorrectPublishedMinutes", Key(MeetingPermissions.MinutesPublish),
            async (h, s, caller) => await AddMinutesAsync(h, s, MinutesStatus.Published),
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/minutes/correct",
                new
                {
                    attendance = Array.Empty<object>(),
                    decisions = new[] { new { text = "Düzeltilmiş karar", decidedByUserId = (Guid?)null } },
                    correctionReason = "Yazım hatası"
                }),
            async (h, s, _) =>
            {
                var corrected = Assert.Single(await MinutesOfAsync(h, s.Meeting.Id), v => v.VersionNumber == 2);
                Assert.Equal("Yazım hatası", corrected.CorrectionReason);
                Assert.Equal("Düzeltilmiş karar", Assert.Single(corrected.Decisions).Text);
            }),
        new(ScheduleFollowUpMeetingHandlerName, Key(MeetingPermissions.Create), NothingToSeed,
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/follow-up",
                new { startAt = Start.AddDays(7), endAt = Start.AddDays(7).AddHours(1), idempotencyKey = "key-" + s.Meeting.Id.ToString("N") }),
            async (h, s, _) =>
            {
                var followUp = Assert.Single(await h.MeetingsAsync(), m => m.FollowUpOfMeetingId == s.Meeting.Id);
                var link = Assert.Single(await h.LinksBySourceAsync(s.Meeting.Id), l => l.LinkType == RecordLinkTypes.FollowUp);
                Assert.Equal(followUp.Id, link.TargetRecordId);
            }),
        // The allowed callers are measured on the bridge's own replay (K11): the request's key already resolves to a link, so the
        // handler answers 200 without entering MOD-0024's create pipeline. The first call, which does enter it, is measured by
        // CreateTaskFromMeeting_first_call_creates_one_task_and_links_it_to_the_meeting. The refusals are measured on the real
        // thing: they never reach the pipeline.
        new("CreateTaskFromMeeting", Key(MeetingPermissions.Update, TaskPermissions.Create),
            async (h, s, caller) => s.Task = await AddBridgeReplayAsync(h, s, caller),
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/tasks",
                new { title = "Toplantıdan çıkan iş", dueAt = Start.AddDays(30), idempotencyKey = BridgeKey }),
            async (h, s, answeredTaskId) =>
            {
                Assert.Equal(s.Task!.Id, answeredTaskId);                      // the existing task answers the replay
                Assert.Equal(s.TasksBefore, await TaskCountAsync(h));          // and no new one was made
                Assert.Equal(s.Task.Id, Assert.Single(await h.LinksBySourceAsync(s.Meeting.Id)).TargetRecordId);
            }),
        new("LinkExistingTask", Key(MeetingPermissions.Update, TaskPermissions.Read),
            async (h, s, caller) => s.Task = await AddTaskAsync(h, caller),
            (h, s) => new(HttpMethod.Post, $"{Meetings}/{s.Meeting.Id}/tasks/{s.Task!.Id}/link", new { }),
            async (h, s, _) => Assert.Equal(s.Task!.Id, Assert.Single(await h.LinksBySourceAsync(s.Meeting.Id)).TargetRecordId))
    ];

    private static Task<Meeting> MeetingOfAsync(MeetingAccessHttpMongoHost host, Guid id)
        => host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).Find(m => m.Id == id).FirstAsync();

    private static Task<List<MeetingMinutesVersion>> MinutesOfAsync(MeetingAccessHttpMongoHost host, Guid meetingId)
        => host.Database.GetCollection<MeetingMinutesVersion>(PlatformCollections.MeetingMinutesVersions)
            .Find(v => v.MeetingId == meetingId).ToListAsync();

    private static Task<long> TaskCountAsync(MeetingAccessHttpMongoHost host)
        => host.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).CountDocumentsAsync(t => true);

    // ── the six roles of the matrix, and the two extra callers ───────────────────────────────────────────────

    internal sealed record Role(string Name, Guid User, bool ReadAll, bool WithKeys, Guid? Tenant, string Actor, bool DeletedMeeting, string Expect);

    private const string Success = "success";
    private const string NotFound = "404";
    private const string Forbidden = "403";
    private const string ManageRefused = "403 manage";

    /// <summary>S30 — the nine commands only the organizer or a <c>manage-all</c> holder may send.</summary>
    internal static readonly IReadOnlyList<string> ManagedHandlers =
    [
        "UpdateMeeting", "CancelMeeting", "ReassignMeetingOrganizer", "AddMeetingAttendees", "RemoveMeetingAttendee",
        "AddAgendaItem", "UpdateAgendaItem", "DeleteAgendaItem", "ReorderAgenda"
    ];

    internal static readonly IReadOnlyList<Role> Roles =
    [
        new("organizer", Organizer, false, true, null, "tenant_user", false, Success),
        new("attendee", Attendee, false, true, null, "tenant_user", false, Success),
        new("read-all non-participant", ReadAllHolder, true, true, null, "tenant_user", false, Success),
        new("non-participant with the key", Stranger, false, true, null, "tenant_user", false, NotFound),
        new("platform actor", Organizer, false, true, null, "platform_admin", false, Forbidden),
        new("other tenant", Organizer, false, true, MeetingAccessHttpMongoHost.OtherTenant, "tenant_user", false, NotFound),
        new("no key", Attendee, false, false, null, "tenant_user", false, Forbidden),
        new("deleted meeting", Organizer, false, true, null, "tenant_user", true, NotFound)
    ];

    public static IEnumerable<object[]> MatrixRows()
        => Handlers.SelectMany(handler => Roles.Select(role => new object[] { handler.Name, role.Name }));

    public static IEnumerable<object[]> HandlerRows() => Handlers.Select(handler => new object[] { handler.Name });

    public static IEnumerable<object[]> StateRows()
        => Handlers.SelectMany(handler => new[] { MeetingLifecycle.Cancelled, MeetingLifecycle.Completed }
            .Select(state => new object[] { handler.Name, state.ToString() }));

    private static Spec SpecOf(string name) => Handlers.Single(h => h.Name == name);

    private static Role RoleOf(string name) => Roles.Single(r => r.Name == name);

    // ── the matrix ───────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(MatrixRows))]
    public async Task Handler_by_role(string handler, string roleName)
    {
        var spec = SpecOf(handler);
        var role = RoleOf(roleName);
        var scenario = await PrepareAsync(spec, role.User, role.DeletedMeeting);
        // S28 P5 D3 — the stranger, the other tenant and the keyless caller are refused over a meeting that carries made-up
        // personal values (title, description, place, two people's names, the caller's address): none may reach the log or
        // the answer. The keyless caller is stopped by the permission check before anything of the meeting is read, so for
        // "no key" the only value that could come out is the caller's address: that row measures the address alone.
        var noLeak = roleName is "non-participant with the key" or "other tenant" or "no key";
        if (noLeak)
        {
            await SeedPersonalValuesAsync(scenario, role);
        }

        var call = spec.Request(_host, scenario);
        var correlation = $"corr-{handler}-{roleName.Replace(' ', '-')}";
        var snapshot = await _host.SnapshotAsync();
        var mail = _host.Mail.Calls.Count;
        var logged = _host.Logs.Position;

        var answer = await SendAsync(spec, role, call, correlation, noLeak ? S28Pii.Email : null);

        if (noLeak)
        {
            S28Pii.AssertAbsent(_host.Logs, logged, answer.Body);
        }

        var expect = ManagedHandlers.Contains(handler) && roleName is "attendee" or "read-all non-participant"
            ? ManageRefused
            : role.Expect;
        switch (expect)
        {
            case ManageRefused:
                Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
                Assert.Equal(MeetingReasonCodes.ManageNotAllowed, answer.ReasonCode);
                Assert.Equal(snapshot, await _host.SnapshotAsync());
                Assert.Equal(mail, _host.Mail.Calls.Count);
                break;

            case Success:
                Assert.True((int)answer.Status is >= 200 and < 300, $"{handler} / {roleName}: {(int)answer.Status} {answer.Body}");
                await spec.Wrote(
                    _host, scenario, handler == "CreateTaskFromMeeting" ? answer.Data.GetProperty("taskId").GetGuid() : null);
                break;

            case NotFound:
                Assert.Equal(HttpStatusCode.NotFound, answer.Status);
                Assert.Equal(NotFoundBody(spec, correlation), answer.Body);
                Assert.Equal(snapshot, await _host.SnapshotAsync());
                Assert.Equal(mail, _host.Mail.Calls.Count);
                break;

            default:
                Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
                Assert.DoesNotContain(scenario.Meeting.Id.ToString(), answer.Body, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(scenario.Meeting.Title, answer.Body, StringComparison.Ordinal);
                Assert.Equal(snapshot, await _host.SnapshotAsync());
                Assert.Equal(mail, _host.Mail.Calls.Count);
                break;
        }
    }

    /// <summary>S28 P5 — the capture's own control: what a <c>Diten.*</c> logger writes, at its most verbose level, is seen
    /// (without it, the no-leak assertions above would hold over an empty sink).</summary>
    [Fact]
    public void The_log_capture_sees_what_a_Diten_logger_writes_at_its_most_verbose_level()
    {
        var position = _host.Logs.Position;

        _host.CreateLogger("Diten.S28.Marker").LogTrace("marker {Value}", S28Pii.Title);

        Assert.Contains(S28Pii.Title, _host.Logs.Since(position), StringComparison.Ordinal);
    }

    /// <summary>S28 P5 C1 — the bridge's FIRST call, through MOD-0024's own create path: one new task and one link to it.</summary>
    [Fact]
    public async Task CreateTaskFromMeeting_first_call_creates_one_task_and_links_it_to_the_meeting()
    {
        var spec = SpecOf("CreateTaskFromMeeting");
        var meeting = await _host.SeedMeetingAsync(Organizer, Start, "İş açılan toplantı " + Guid.NewGuid().ToString("N")[..6], Attendee);
        var title = "İlk çağrı işi " + Guid.NewGuid().ToString("N")[..6];
        var call = new Call(HttpMethod.Post, $"{Meetings}/{meeting.Id}/tasks",
            new { title, dueAt = DateTimeOffset.UtcNow.AddDays(30), idempotencyKey = "first-" + meeting.Id.ToString("N") });
        var before = await TaskCountAsync(_host);

        var answer = await SendAsync(spec, RoleOf("organizer"), call, "corr-bridge-first");

        Assert.True((int)answer.Status is >= 200 and < 300, $"{(int)answer.Status} {answer.Body}");
        var task = await _host.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).Find(t => t.Title == title).SingleAsync();
        Assert.Equal(task.Id, answer.Data.GetProperty("taskId").GetGuid());
        Assert.Equal(before + 1, await TaskCountAsync(_host));
        Assert.Equal(task.Id, Assert.Single(await _host.LinksBySourceAsync(meeting.Id)).TargetRecordId);
    }

    // ── a cancelled and a completed meeting: the 404, never the 409 state answer ─────────────────────────────

    [Theory]
    [MemberData(nameof(StateRows))]
    public async Task A_non_viewer_gets_the_404_on_a_cancelled_or_completed_meeting_never_the_409(string handler, string state)
    {
        var spec = SpecOf(handler);
        var lifecycle = Enum.Parse<MeetingLifecycle>(state);

        // The organizer of the same kind of meeting is past the 404: the state answer is what they get (so the setup is real).
        var organizerScenario = await PrepareAsync(spec, Organizer, deleted: false, lifecycle);
        var organizerAnswer = await SendAsync(spec, RoleOf("organizer"), spec.Request(_host, organizerScenario), "corr-state-organizer");
        Assert.NotEqual(spec.NotFound.Code, organizerAnswer.ReasonCode);

        var scenario = await PrepareAsync(spec, Stranger, deleted: false, lifecycle);
        var snapshot = await _host.SnapshotAsync();
        var mail = _host.Mail.Calls.Count;

        var answer = await SendAsync(spec, RoleOf("non-participant with the key"), spec.Request(_host, scenario), "corr-state");

        Assert.Equal(HttpStatusCode.NotFound, answer.Status);
        Assert.Equal(NotFoundBody(spec, "corr-state"), answer.Body);
        Assert.Equal(snapshot, await _host.SnapshotAsync());
        Assert.Equal(mail, _host.Mail.Calls.Count);
    }

    // ── body equality: an existing meeting the caller cannot view answers the bytes of a meeting that does not exist ─

    [Theory]
    [MemberData(nameof(HandlerRows))]
    public async Task The_body_for_a_meeting_the_caller_cannot_view_equals_the_body_for_an_id_that_does_not_exist(string handler)
    {
        var spec = SpecOf(handler);
        var scenario = await PrepareAsync(spec, Stranger);
        var hiddenCall = spec.Request(_host, scenario);
        var missingCall = hiddenCall with { Path = hiddenCall.Path.Replace(scenario.Meeting.Id.ToString(), Guid.NewGuid().ToString(), StringComparison.Ordinal) };
        var role = RoleOf("non-participant with the key");

        var hidden = await SendAsync(spec, role, hiddenCall, "corr-equal");
        var missing = await SendAsync(spec, role, missingCall, "corr-equal");

        Assert.Equal(HttpStatusCode.NotFound, hidden.Status);
        Assert.Equal(missing.Status, hidden.Status);
        Assert.Equal(missing.Body, hidden.Body);           // byte for byte, the correlation id being the one per-request value
        Assert.Equal(NotFoundBody(spec, "corr-equal"), hidden.Body);
    }

    // ── SaveMinutesDraft naming a non-attendee ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task SaveMinutesDraft_naming_a_non_attendee_is_a_404_for_a_non_viewer_and_the_400_only_for_a_viewer()
    {
        var spec = SpecOf("SaveMinutesDraft");
        var scenario = await PrepareAsync(spec, Stranger);
        var body = new
        {
            attendance = new[] { new { attendeeUserId = Guid.NewGuid(), status = AttendanceStatus.Present } },
            decisions = Array.Empty<object>(),
            expectedVersion = (int?)null
        };
        var call = new Call(HttpMethod.Put, $"{Meetings}/{scenario.Meeting.Id}/minutes/draft", body);
        var snapshot = await _host.SnapshotAsync();

        var stranger = await SendAsync(spec, RoleOf("non-participant with the key"), call, "corr-attendance");
        var organizer = await SendAsync(spec, RoleOf("organizer"), call, "corr-attendance");

        Assert.Equal(HttpStatusCode.NotFound, stranger.Status);
        Assert.Equal(NotFoundBody(spec, "corr-attendance"), stranger.Body);
        Assert.Equal(snapshot, await _host.SnapshotAsync());
        Assert.Equal(HttpStatusCode.BadRequest, organizer.Status);
        Assert.Equal(MeetingReasonCodes.AttendeeNotFound, organizer.ReasonCode);
    }

    // ── RespondToInvitation: a caller without an attendee row, a cancelled meeting, a missing meeting ────────

    private static string RespondBody(string correlation) => NotFoundBody(MeetingReasonCodes.NotFound, "The meeting does not exist.", correlation);

    private async Task<MeetingAccessHttpMongoHost.Result> RespondAsync(
        Guid meetingId, Role role, string correlation)
        => await _host.SendAsync(
            HttpMethod.Post, $"{Meetings}/{meetingId}/respond", new { response = "Accept" }, role.User,
            role.WithKeys ? [MeetingPermissions.Read] : [], role.ReadAll, correlation, role.Tenant, role.Actor);

    public static IEnumerable<object[]> RespondRoles()
        => Roles.Where(r => !r.DeletedMeeting).Select(r => new object[] { r.Name });

    [Theory]
    [MemberData(nameof(RespondRoles))]
    public async Task RespondToInvitation_by_role(string roleName)
    {
        var role = RoleOf(roleName);
        var meeting = await _host.SeedMeetingAsync(Organizer, Start, "Davet toplantısı " + Guid.NewGuid().ToString("N")[..6], Attendee);
        var snapshot = await _host.SnapshotAsync();

        var answer = await RespondAsync(meeting.Id, role, "corr-respond");

        // Only a caller with their own attendee row may answer (the organizer's row is Accepted, the attendee's is Pending).
        var expectSuccess = role.Name is "organizer" or "attendee";
        if (expectSuccess)
        {
            Assert.True((int)answer.Status is >= 200 and < 300, $"{role.Name}: {(int)answer.Status} {answer.Body}");
        }
        else if (role.Expect == Forbidden)
        {
            Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
            Assert.DoesNotContain(meeting.Id.ToString(), answer.Body, StringComparison.OrdinalIgnoreCase);
            Assert.Equal(snapshot, await _host.SnapshotAsync());
        }
        else
        {
            Assert.Equal(HttpStatusCode.NotFound, answer.Status);
            Assert.Equal(RespondBody("corr-respond"), answer.Body);
            Assert.Equal(snapshot, await _host.SnapshotAsync());
        }
    }

    [Theory]
    [InlineData(MeetingLifecycle.Cancelled)]
    [InlineData(MeetingLifecycle.Completed)]
    public async Task RespondToInvitation_without_an_attendee_row_on_a_cancelled_or_completed_meeting_is_the_missing_meeting_body_never_the_409(
        MeetingLifecycle state)
    {
        var meeting = await _host.SeedMeetingAsync(Organizer, Start, "Davet toplantısı " + Guid.NewGuid().ToString("N")[..6], Attendee);
        await _host.SetLifecycleAsync(meeting.Id, state);
        var snapshot = await _host.SnapshotAsync();

        var withoutRow = await RespondAsync(meeting.Id, RoleOf("non-participant with the key"), "corr-respond-state");
        var readAllWithoutRow = await RespondAsync(meeting.Id, RoleOf("read-all non-participant"), "corr-respond-state");
        var withRow = await RespondAsync(meeting.Id, RoleOf("attendee"), "corr-respond-state");

        Assert.Equal(HttpStatusCode.NotFound, withoutRow.Status);
        Assert.Equal(RespondBody("corr-respond-state"), withoutRow.Body);
        Assert.Equal(withoutRow.Body, readAllWithoutRow.Body);          // a read-all non-attendee has no invitation to answer
        Assert.Equal(snapshot, await _host.SnapshotAsync());
        Assert.Equal(HttpStatusCode.Conflict, withRow.Status);          // the row holder is past the 404 and meets the state rule
    }

    [Fact]
    public async Task RespondToInvitation_for_a_caller_without_a_row_equals_the_body_for_a_meeting_that_does_not_exist()
    {
        var meeting = await _host.SeedMeetingAsync(Organizer, Start, "Davet toplantısı " + Guid.NewGuid().ToString("N")[..6], Attendee);
        var role = RoleOf("non-participant with the key");

        var hidden = await RespondAsync(meeting.Id, role, "corr-respond-equal");
        var missing = await RespondAsync(Guid.NewGuid(), role, "corr-respond-equal");

        Assert.Equal(HttpStatusCode.NotFound, hidden.Status);
        Assert.Equal(missing.Body, hidden.Body);
        Assert.Equal(RespondBody("corr-respond-equal"), hidden.Body);
    }

    // ── plumbing ─────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<MeetingAccessHttpMongoHost.Result> SendAsync(
        Spec spec, Role role, Call call, string correlation, string? email = null)
        => await _host.SendAsync(
            call.Method, call.Path, call.Body, role.User, role.WithKeys ? spec.Keys : [], role.ReadAll, correlation, role.Tenant, role.Actor,
            email);

    private async Task SeedPersonalValuesAsync(Scenario scenario, Role role)
    {
        _host.SetDisplayName(Organizer, S28Pii.Person);
        _host.SetDisplayName(role.User, S28Pii.Person);
        // The other tenant's caller is answered out of its own tenant's names, so the same two names are put there too.
        if (role.Tenant is { } callersTenant)
        {
            _host.SetDisplayName(Organizer, S28Pii.Person, callersTenant);
            _host.SetDisplayName(role.User, S28Pii.Person, callersTenant);
        }

        var meetings = _host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings);
        await meetings.UpdateOneAsync(
            m => m.Id == scenario.Meeting.Id,
            Builders<Meeting>.Update.Set(m => m.Title, S28Pii.Title).Set(m => m.Description, S28Pii.Description)
                .Set(m => m.Location, S28Pii.Place));
        scenario.Meeting = await MeetingOfAsync(_host, scenario.Meeting.Id);
        Assert.Equal(S28Pii.Title, scenario.Meeting.Title);
    }

    private static string NotFoundBody(Spec spec, string correlation)
        => NotFoundBody(spec.NotFound.Code, spec.NotFound.Text, correlation, spec.Data);

    /// <summary>The 404 envelope as the controller writes it, with a fixed correlation id: pinned bytes.</summary>
    private static string NotFoundBody(string code, string text, string correlation, string data = "{}")
        => "{\"data\":" + data + ",\"statusCode\":404,\"isSuccessful\":false,\"errors\":[\"" + text + "\"],"
           + $"\"reason_code\":\"{code}\",\"correlation_id\":\"{correlation}\"}}";

    /// <summary>A fresh meeting of tenant A (organizer + attendee), the handler's own extra data, and the lifecycle asked for.</summary>
    private Task<Scenario> PrepareAsync(Spec spec, Guid caller, bool deleted = false, MeetingLifecycle? lifecycle = null)
        => PrepareOnAsync(_host, spec, caller, deleted, lifecycle);

    internal static async Task<Scenario> PrepareOnAsync(
        MeetingAccessHttpMongoHost host, Spec spec, Guid caller, bool deleted = false, MeetingLifecycle? lifecycle = null)
    {
        var meeting = await host.SeedMeetingAsync(
            Organizer, Start, "Matris toplantısı " + Guid.NewGuid().ToString("N")[..8], Attendee);
        var scenario = new Scenario
        {
            Meeting = await host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).Find(m => m.Id == meeting.Id).FirstAsync()
        };

        await spec.Seed(host, scenario, caller);
        if (spec.Name == "CorrectPublishedMinutes")
        {
            await host.SetLifecycleAsync(meeting.Id, MeetingLifecycle.Completed);
        }

        if (lifecycle is { } state)
        {
            await host.SetLifecycleAsync(meeting.Id, state);
        }

        if (deleted)
        {
            await host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings)
                .UpdateOneAsync(m => m.Id == meeting.Id, Builders<Meeting>.Update.Set(m => m.IsDeleted, true));
        }

        scenario.Meeting = await host.Database.GetCollection<Meeting>(PlatformCollections.MeetingMeetings).Find(m => m.Id == meeting.Id).FirstAsync();
        scenario.TasksBefore = await TaskCountAsync(host);
        return scenario;
    }

    private static Task AddAttendeeRowAsync(MeetingAccessHttpMongoHost host, Guid meetingId, Guid userId)
        => host.Database.GetCollection<MeetingAttendee>(PlatformCollections.MeetingAttendees).InsertOneAsync(
            new MeetingAttendee { TenantId = MeetingAccessHttpMongoHost.Tenant, MeetingId = meetingId, UserId = userId });

    private static async Task AddLinesAsync(MeetingAccessHttpMongoHost host, Scenario scenario, int count)
    {
        var lines = host.Database.GetCollection<AgendaItem>(PlatformCollections.MeetingAgendaItems);
        for (var i = 0; i < count; i++)
        {
            var line = new AgendaItem
            {
                TenantId = MeetingAccessHttpMongoHost.Tenant, MeetingId = scenario.Meeting.Id, Text = "Madde " + i, SortOrder = i
            };
            await lines.InsertOneAsync(line);
            scenario.Lines.Add(await lines.Find(l => l.Id == line.Id).FirstAsync());
        }
    }

    private static async Task AddMinutesAsync(MeetingAccessHttpMongoHost host, Scenario scenario, MinutesStatus status)
    {
        var versions = host.Database.GetCollection<MeetingMinutesVersion>(PlatformCollections.MeetingMinutesVersions);
        var version = new MeetingMinutesVersion
        {
            TenantId = MeetingAccessHttpMongoHost.Tenant, MeetingId = scenario.Meeting.Id, VersionNumber = 1, Status = status,
            Decisions = [new MinutesDecision { Code = "D-1", Text = "İlk karar" }],
            PublishedAtUtc = status == MinutesStatus.Published ? DateTimeOffset.UtcNow : null,
            PublishedByUserId = status == MinutesStatus.Published ? Organizer : null,
            CreatedBy = "test"
        };
        await versions.InsertOneAsync(version);
        scenario.Minutes = await versions.Find(v => v.Id == version.Id).FirstAsync();
    }

    private const string BridgeKey = "task-key-1";

    /// <summary>A task of <paramref name="caller"/> already linked to the meeting under the key the bridge will resolve.</summary>
    private static async Task<TaskItem> AddBridgeReplayAsync(MeetingAccessHttpMongoHost host, Scenario scenario, Guid caller)
    {
        var task = await AddTaskAsync(host, caller);
        var key = new Diten.Platform.Application.Features.Meetings.Services.MeetingIdempotencyKeyResolver()
            .ResolveForTaskBridge(scenario.Meeting.Id, caller, BridgeKey);
        await host.Database.GetCollection<RecordLink>(PlatformCollections.MeetingRecordLinks).InsertOneAsync(new RecordLink
        {
            TenantId = MeetingAccessHttpMongoHost.Tenant,
            SourceModuleCode = RecordLinkModuleCodes.Meetings, SourceRecordId = scenario.Meeting.Id,
            TargetModuleCode = RecordLinkModuleCodes.Tasks, TargetRecordId = task.Id,
            LinkType = RecordLinkTypes.Agenda, IdempotencyKey = key, CreatedByUserId = caller, CreatedBy = "test"
        });
        return task;
    }

    private static async Task<TaskItem> AddTaskAsync(MeetingAccessHttpMongoHost host, Guid holder)
    {
        var task = new TaskItem
        {
            TenantId = MeetingAccessHttpMongoHost.Tenant, Title = "Bağlanacak iş", AssignmentTarget = TaskAssignmentTarget.Person,
            AssigneeUserId = holder, CreatedByUserId = holder, OrganizationUnitId = MeetingAccessHttpMongoHost.HomeUnit,
            Lifecycle = TaskLifecycle.Open
        };
        await host.Database.GetCollection<TaskItem>(PlatformCollections.TaskItems).InsertOneAsync(task);
        return task;
    }
}
