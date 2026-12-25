using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.Meetings.Queries;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using MediatR;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// WP-WCN-TASK-REQUEST-01 FIX3 (items 3 and 4) — the meeting module meets MOD-0024's tasks only through MOD-0024's own
/// read rule, the PRODUCTION one (<see cref="TaskReadAccessPolicy"/>) and the PRODUCTION write gate: a task the caller
/// cannot read is not linked (and answers like no task at all), is not offered by the link picker, and lends its title
/// to no row a meeting's reader sees. Only the data legs admit here (<see cref="RealTaskReadRule"/>): Me reads what Me
/// holds or created, and nothing else unless a test gives Me a team.
/// </summary>
public sealed class MeetingTaskReadRuleTests
{
    private static readonly Guid MeetingId = Guid.Parse("71111111-0000-4000-8000-000000000001");
    private static readonly Guid TypeId = Guid.Parse("73333333-0000-4000-8000-000000000003");
    private const string Corr = "corr-fix3";

    // ── item 3 — one "not found", whatever the reason ──────────────────────────────────────────────────────────

    /// <summary>MUTATION TARGET (ScheduleReviewMeetingForTaskHandler — its two own 404s carry the gate's body). No task,
    /// a task the caller cannot read (the gate's 404) and a task the caller reads but neither holds nor asked for (the
    /// handler's own 404): one status, one code, one sentence — over the REAL gate.</summary>
    [Fact]
    public async Task Scheduling_a_review_meeting_answers_one_not_found_for_no_task_an_unreadable_task_and_a_task_that_is_not_yours()
    {
        var unreadable = NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other);
        var readableNotMine = NewTask(holder: TaskTestData.Rival, creator: TaskTestData.Other);   // Rival is on Me's team
        var tasks = new FakeTaskItemRepository(unreadable, readableNotMine);
        var me = new FakeCurrentUserContext(TaskTestData.Me);
        var gate = TaskWriteGateDoubles.Real(
            RealTaskReadRule.Over(tasks, TaskTestData.Me, team: new FakeTaskTeamResolver(TaskTestData.Rival)), me);
        var handler = new ScheduleReviewMeetingForTaskHandler(
            tasks, Links(out _), new MeetingIdempotencyKeyResolver(), me, new RefusingMediator(), writeGate: gate);

        async Task<(int, string?, string, bool)> AskAsync(Guid id)
        {
            var answer = await handler.Handle(new ScheduleReviewMeetingForTaskCommand(id,
                new ScheduleReviewMeetingForTaskRequest(TypeId, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, $"k-{id}"),
                Corr), CancellationToken.None);
            return (answer.StatusCode, answer.ReasonCode, string.Join("|", answer.Errors), answer.IsSuccessful);
        }

        var none = await AskAsync(Guid.NewGuid());
        Assert.Equal((404, (string?)TaskReasonCodes.NotFound, "Task not found.", false), none);
        Assert.Equal(none, await AskAsync(unreadable.Id));
        Assert.Equal(none, await AskAsync(readableNotMine.Id));
    }

    // ── item 4 — linking, listing, picking ─────────────────────────────────────────────────────────────────────

    /// <summary>MUTATION TARGET (LinkExistingTaskHandler — the read rule). A task the caller cannot read answers like a
    /// task that does not exist — the same status, code and sentence — and nothing is linked; a task they can read is
    /// linked.</summary>
    [Fact]
    public async Task Linking_a_task_the_caller_cannot_read_answers_like_linking_no_task_and_links_nothing()
    {
        var mine = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me);
        var hidden = NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other);
        var tasks = new FakeTaskItemRepository(mine, hidden);
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        meetings.Seed(NewMeeting());
        var linkService = Links(out var links);
        var handler = new LinkExistingTaskHandler(
            TestWriteAccess.For(meetings, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, new FakeCurrentUserContext(TaskTestData.Me)),
            new FakeAgendaItemRepository { Tenant = TaskTestData.Tenant }, tasks, linkService,
            RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me));

        async Task<(int, string?, string)> LinkAsync(Guid id)
        {
            var answer = await handler.Handle(
                new LinkExistingTaskCommand(MeetingId, new LinkExistingTaskRequest(id, null), Corr), CancellationToken.None);
            return (answer.StatusCode, answer.ReasonCode, string.Join("|", answer.Errors));
        }

        var none = await LinkAsync(Guid.NewGuid());
        Assert.Equal((404, (string?)TaskReasonCodes.NotFound, "Task not found."), none);
        Assert.Equal(none, await LinkAsync(hidden.Id));
        Assert.Empty(links.Items);

        Assert.Equal(200, (await LinkAsync(mine.Id)).Item1);
        Assert.Equal(mine.Id, Assert.Single(links.Items).TargetRecordId);
    }

    /// <summary>MUTATION TARGET (TaskRelatedRecordResolver — the read rule). A meeting's linked-task list keeps every row,
    /// and shows the title only of a task the reader may read; the other row carries the code in its place.</summary>
    [Fact]
    public async Task A_meetings_linked_task_list_shows_the_title_only_of_a_task_the_reader_can_read()
    {
        var mine = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "Benim işim");
        var hidden = NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: "Gizli iş");
        var tasks = new FakeTaskItemRepository(mine, hidden);
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        meetings.Seed(NewMeeting());
        var linkService = Links(out _);
        foreach (var task in new[] { mine, hidden })
        {
            await linkService.AddLinkAsync(
                new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, MeetingId),
                new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, task.Id),
                RecordLinkTypes.Agenda, ct: CancellationToken.None);
        }

        var me = new FakeCurrentUserContext(TaskTestData.Me);
        var resolver = new TaskRelatedRecordResolver(tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), me);
        var handler = new GetLinkedTasksHandler(
            meetings, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, linkService,
            new RelatedRecordResolverRegistry([resolver]), me, TaskActors.None());

        var listed = await handler.Handle(new GetLinkedTasksQuery(MeetingId, Corr), CancellationToken.None);

        Assert.True(listed.IsSuccessful);
        var titles = listed.Data!.ToDictionary(row => Guid.Parse(row.TaskId), row => row.Title);
        Assert.Equal("Benim işim", titles[mine.Id]);
        Assert.Equal(TaskLinks.InaccessibleTitleCode, titles[hidden.Id]);
        Assert.DoesNotContain(listed.Data!, row => row.Title == "Gizli iş");
    }

    /// <summary>MUTATION TARGET (GetTaskLinkCandidatesHandler — the read rule, asked before the limit). The picker offers
    /// only tasks the caller can read; a page of unreadable matches does not crowd them out.</summary>
    [Fact]
    public async Task The_link_picker_offers_only_tasks_the_caller_can_read()
    {
        var hidden = Enumerable.Range(0, 25)
            .Select(i => NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: $"A gizli {i:00}"))
            .ToArray();
        var mine = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "Z benim");
        var tasks = new FakeTaskItemRepository([.. hidden, mine]);
        var handler = new GetTaskLinkCandidatesHandler(
            tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me));

        var offered = await handler.Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None);

        Assert.Equal(mine.Id, Assert.Single(offered.Data!.Items).Id);
    }

    // ── FIX4 ───────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>FIX4 (item 4, G2) — MUTATION TARGET (LinkExistingTaskHandler — WHOSE read). The meeting's organizer reads
    /// the task; the caller, who is not the organizer, does not: the caller's read decides, so nothing is linked.</summary>
    [Fact]
    public async Task Linking_is_decided_by_the_callers_read_not_the_organizers()
    {
        var organizersTask = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me);     // Me organizes the meeting
        var tasks = new FakeTaskItemRepository(organizersTask);
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        meetings.Seed(NewMeeting());
        var linkService = Links(out var links);
        // S28 — this test measures the TASK read rule, so the caller must be able to view the meeting: an attendee of it.
        var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
        await attendees.CreateAsync(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = MeetingId, UserId = TaskTestData.Other });
        var handler = new LinkExistingTaskHandler(
            TestWriteAccess.For(meetings, attendees, new FakeCurrentUserContext(TaskTestData.Other)),
            new FakeAgendaItemRepository { Tenant = TaskTestData.Tenant }, tasks, linkService,
            RealTaskReadRule.Over(tasks, TaskTestData.Other), new FakeCurrentUserContext(TaskTestData.Other));

        var answer = await handler.Handle(
            new LinkExistingTaskCommand(MeetingId, new LinkExistingTaskRequest(organizersTask.Id, null), Corr),
            CancellationToken.None);

        Assert.Equal(404, answer.StatusCode);
        Assert.Equal(TaskReasonCodes.NotFound, answer.ReasonCode);
        Assert.Empty(links.Items);
    }

    /// <summary>FIX5 (item 2) — MUTATION TARGET (GetTaskLinkCandidatesHandler — the chunks). A full chunk of newer tasks the
    /// caller cannot read does not hide older ones they can: the second chunk finds them, and nothing is truncated.</summary>
    [Fact]
    public async Task The_link_picker_finds_readable_tasks_behind_a_full_chunk_of_unreadable_ones()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-30);
        var olderReadable = Enumerable.Range(0, 10)
            .Select(i => NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: $"B okunur {i:00}", createdAt: start.AddMinutes(i)))
            .ToArray();
        var newerHidden = Enumerable.Range(0, GetTaskLinkCandidatesHandler.ChunkSize)
            .Select(i => NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: $"A gizli {i:000}",
                createdAt: start.AddDays(1).AddMinutes(i)))
            .ToArray();
        var tasks = new FakeTaskItemRepository([.. olderReadable, .. newerHidden]);
        var handler = new GetTaskLinkCandidatesHandler(
            tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me));

        var answer = (await handler.Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None)).Data!;

        Assert.Equal(olderReadable.Select(t => t.Id).ToHashSet(), answer.Items.Select(c => c.Id).ToHashSet());
        Assert.False(answer.Truncated);
    }

    /// <summary>FIX5 (item 2) — MUTATION TARGET (the ceiling). Past <see cref="GetTaskLinkCandidatesHandler.MaxChunks"/>
    /// chunks with matches left unjudged, the answer says so instead of reading as "no task to link".</summary>
    [Fact]
    public async Task The_link_picker_says_when_it_stopped_at_its_ceiling()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-30);
        var behindTheCeiling = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "Çok eski okunur", createdAt: start);
        var hidden = Enumerable.Range(0, GetTaskLinkCandidatesHandler.ChunkSize * GetTaskLinkCandidatesHandler.MaxChunks)
            .Select(i => NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: $"Gizli {i:0000}",
                createdAt: start.AddDays(1).AddSeconds(i)))
            .ToArray();
        var tasks = new FakeTaskItemRepository([behindTheCeiling, .. hidden]);
        var handler = new GetTaskLinkCandidatesHandler(
            tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me));

        var answer = (await handler.Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None)).Data!;

        Assert.Empty(answer.Items);
        Assert.True(answer.Truncated);
    }

    /// <summary>FIX5 (item 5) — MUTATION TARGET (the tie-break by id). Tasks written in the same instant fall into chunks by
    /// id, never by the order the store returned them: the readable task with the lowest id, returned LAST, is in the
    /// first chunk and is found before the ceiling.</summary>
    [Fact]
    public async Task Tasks_written_in_the_same_instant_are_chunked_by_id_not_by_store_order()
    {
        var instant = DateTimeOffset.UtcNow.AddDays(-1);
        var hidden = Enumerable.Range(0, GetTaskLinkCandidatesHandler.ChunkSize * GetTaskLinkCandidatesHandler.MaxChunks)
            .Select(i =>
            {
                var task = NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: $"Gizli {i:0000}", createdAt: instant);
                return task;
            })
            .ToArray();
        var lowest = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "En küçük kimlik", createdAt: instant,
            id: Guid.Parse("00000000-0000-4000-8000-000000000001"));
        var tasks = new FakeTaskItemRepository([.. hidden, lowest]);
        var handler = new GetTaskLinkCandidatesHandler(
            tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me));

        var answer = (await handler.Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None)).Data!;

        Assert.Equal(lowest.Id, Assert.Single(answer.Items).Id);
    }

    // ── FIX6 (item 4 + CT's NOT RED cases) — the edges of the chunked search ───────────────────────────────────

    /// <summary>FIX6 (item 4). Exactly the ceiling's worth of matches, none readable: every match was judged, so the
    /// search was complete — not truncated.</summary>
    [Fact]
    public async Task Exactly_the_ceilings_worth_of_unreadable_matches_is_not_truncated()
    {
        var hidden = Hidden(GetTaskLinkCandidatesHandler.ChunkSize * GetTaskLinkCandidatesHandler.MaxChunks, DateTimeOffset.UtcNow.AddDays(-1));
        var answer = await PickAsync(new FakeTaskItemRepository(hidden));

        Assert.Empty(answer.Items);
        Assert.False(answer.Truncated);
    }

    /// <summary>FIX6 (item 4) — CT's T1 (truncated computed without asking whether the limit was reached). The LAST
    /// allowed chunk yields exactly <c>limit</c> readable tasks with matches still unjudged behind it: the answer is full,
    /// not truncated.</summary>
    [Fact]
    public async Task A_full_answer_found_in_the_last_allowed_chunk_is_not_truncated()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-30);
        var chunk = GetTaskLinkCandidatesHandler.ChunkSize;
        var newestHidden = Hidden(chunk * (GetTaskLinkCandidatesHandler.MaxChunks - 1), start.AddDays(10));
        var lastChunkReadable = Enumerable.Range(0, 20)
            .Select(i => NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: $"Okunur {i:00}", createdAt: start.AddDays(5).AddSeconds(i)))
            .ToArray();
        var lastChunkHidden = Hidden(chunk - 20, start.AddDays(4));
        var beyond = Hidden(50, start);                                   // unjudged, behind the ceiling
        var answer = await PickAsync(new FakeTaskItemRepository([.. newestHidden, .. lastChunkReadable, .. lastChunkHidden, .. beyond]));

        Assert.Equal(20, answer.Items.Count);
        Assert.False(answer.Truncated);
    }

    /// <summary>FIX6 (item 4). At the ceiling with matches left and FEWER than <c>limit</c> readable: truncated.</summary>
    [Fact]
    public async Task Fewer_than_the_limit_at_the_ceiling_with_matches_left_is_truncated()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-30);
        var some = Enumerable.Range(0, 3)
            .Select(i => NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: $"Az okunur {i}", createdAt: start.AddDays(20).AddSeconds(i)))
            .ToArray();
        var hidden = Hidden(GetTaskLinkCandidatesHandler.ChunkSize * GetTaskLinkCandidatesHandler.MaxChunks, start.AddDays(10));
        var beyond = Hidden(1, start);
        var answer = await PickAsync(new FakeTaskItemRepository([.. some, .. hidden, .. beyond]));

        Assert.Equal(3, answer.Items.Count);
        Assert.True(answer.Truncated);
    }

    /// <summary>FIX6 — CT's T2 (the chunk loop not stopping once <c>limit</c> readable tasks are found). The first chunk
    /// holds the limit: the read rule is asked ONCE.</summary>
    [Fact]
    public async Task A_first_chunk_that_fills_the_limit_asks_the_read_rule_once()
    {
        var start = DateTimeOffset.UtcNow.AddDays(-30);
        var readable = Enumerable.Range(0, GetTaskLinkCandidatesHandler.ChunkSize)
            .Select(i => NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: $"Okunur {i:000}", createdAt: start.AddDays(5).AddSeconds(i)))
            .ToArray();
        var tasks = new FakeTaskItemRepository([.. readable, .. Hidden(GetTaskLinkCandidatesHandler.ChunkSize * 3, start)]);
        var counting = new CountingReadRule(RealTaskReadRule.Over(tasks, TaskTestData.Me));

        var answer = (await new GetTaskLinkCandidatesHandler(tasks, counting, new FakeCurrentUserContext(TaskTestData.Me))
            .Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None)).Data!;

        Assert.Equal(20, answer.Items.Count);
        Assert.Equal(1, counting.BatchReads);
    }

    /// <summary>FIX6 — CT's T5 (the cancelled filter removed). A cancelled task the caller CAN read is not offered.</summary>
    [Fact]
    public async Task A_cancelled_task_is_never_offered_even_when_readable()
    {
        var cancelled = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "İptal edilmiş iş");
        cancelled.Lifecycle = TaskLifecycle.Cancelled;
        var open = NewTask(holder: TaskTestData.Me, creator: TaskTestData.Me, title: "Açık iş");
        var answer = await PickAsync(new FakeTaskItemRepository(cancelled, open));

        Assert.Equal(open.Id, Assert.Single(answer.Items).Id);
    }

    /// <summary>FIX6 (item 3) / FIX7 (item 4) — every AgendaItemDto is built through MeetingAgendaCodes.TextFor, in
    /// production source: a second construction that took the stored text would bring a carried line's stored title
    /// back. The scanner (<see cref="AgendaDtoTextScan"/>) is measured on its own below.</summary>
    [Fact]
    public void Every_agenda_item_dto_is_built_through_TextFor()
    {
        var root = Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "src");
        var found = 0;
        var violations = new List<string>();
        foreach (var path in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
                     .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)))
        {
            var (constructions, bad) = AgendaDtoTextScan.Scan(File.ReadAllText(path));
            found += constructions;
            violations.AddRange(bad.Select(b => $"{Path.GetFileName(path)}: {b}"));
        }

        Assert.True(found >= 2, "the AgendaItemDto constructions were not found — the guard would pass empty");
        Assert.Empty(violations);
    }

    /// <summary>FIX7 (item 4) — the scanner sees every shape a construction can take, and passes the one rule.</summary>
    [Theory]
    [InlineData("var d = new AgendaItemDto(a.Id, a.Text, a.SortOrder, a.Version, a.RecordLinkId);")]
    [InlineData("var d = new AgendaItemDto (a.Id, a.Text, a.SortOrder, a.Version, a.RecordLinkId);")]
    [InlineData("var d = new Diten.Platform.Application.Features.Meetings.AgendaItemDto(a.Id, a.Text, a.SortOrder, a.Version, null);")]
    [InlineData("AgendaItemDto d = new(a.Id, a.Text, a.SortOrder, a.Version, a.RecordLinkId);")]
    [InlineData("return Response<AgendaItemDto>.Success(\n    new(item.Id, item.Text, item.SortOrder, item.Version, null), 201, c);")]
    [InlineData("var e = d with { Text = line.Text };")]
    [InlineData("var d = new AgendaItemDto(Guid.NewGuid(), a.Text, Map(a), a.Version, null);")]
    public void The_scanner_flags_a_construction_that_skips_TextFor(string source)
    {
        var (constructions, bad) = AgendaDtoTextScan.Scan("using X; // AgendaItemDto\n" + source);
        Assert.Equal(1, constructions);
        Assert.Single(bad);
    }

    [Theory]
    [InlineData("var d = new AgendaItemDto(a.Id, MeetingAgendaCodes.TextFor(a), a.SortOrder, a.Version, a.RecordLinkId);")]
    [InlineData("AgendaItemDto d = new(Guid.NewGuid(), MeetingAgendaCodes.TextFor(a), a.SortOrder, a.Version, null);")]
    [InlineData("var e = d with { Text = MeetingAgendaCodes.TextFor(line) };")]
    public void The_scanner_passes_a_construction_through_TextFor(string source)
    {
        var (constructions, bad) = AgendaDtoTextScan.Scan("// AgendaItemDto\n" + source);
        Assert.Equal(1, constructions);
        Assert.Empty(bad);
    }

    private static async Task<TaskLinkCandidatesDto> PickAsync(FakeTaskItemRepository tasks) =>
        (await new GetTaskLinkCandidatesHandler(tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), new FakeCurrentUserContext(TaskTestData.Me))
            .Handle(new GetTaskLinkCandidatesQuery(null, 20, Corr), CancellationToken.None)).Data!;

    private static TaskItem[] Hidden(int count, DateTimeOffset newestAt) => Enumerable.Range(0, count)
        .Select(i => NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: $"Gizli {i:0000}", createdAt: newestAt.AddSeconds(-i)))
        .ToArray();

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

    /// <summary>FIX5 (item 1) — MUTATION TARGET (MeetingAgendaCodes.TextFor). A line carried forward BEFORE FIX4 stored the
    /// task's title (origin/main) or TASK_NOT_ACCESSIBLE (FIX3); the meeting read sends the code instead, whatever is
    /// stored, and the title is in no field of the answer. The line's link is the one the SAME reader's linked-task list
    /// carries, so the screen can name the task — or not — by that reader's read.</summary>
    [Fact]
    public async Task A_line_carried_before_FIX4_reads_as_the_code_and_matches_the_readers_linked_task_row()
    {
        var hidden = NewTask(holder: TaskTestData.Other, creator: TaskTestData.Other, title: "Gizli bütçe kalemi");
        var tasks = new FakeTaskItemRepository(hidden);
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        meetings.Seed(NewMeeting());
        var agenda = new FakeAgendaItemRepository { Tenant = TaskTestData.Tenant };
        var linkService = Links(out _);
        var link = await linkService.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, MeetingId),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, hidden.Id),
            RecordLinkTypes.Agenda, ct: CancellationToken.None);
        var previous = Guid.NewGuid();
        await agenda.CreateAsync(NewLine(hidden.Title, 0, link.Id, previous));                       // origin/main shape
        await agenda.CreateAsync(NewLine(TaskLinks.InaccessibleTitleCode, 1, link.Id, previous));    // FIX3 shape
        await agenda.CreateAsync(NewLine("Elle yazılan satır", 2, null, null));                       // not carried

        var me = new FakeCurrentUserContext(TaskTestData.Me);
        var read = await new GetMeetingByIdHandler(
                meetings, new FakeMeetingTypeRepository { Tenant = TaskTestData.Tenant }, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant },
                agenda, me, new FakeActorPermissionContext(),
                // Merge WP-CT-LANE-TKO-MERGE-01 — the handler gained the display-name resolver on the other branch.
                new Diten.Platform.Application.Tests.Tasks.FakeUserDisplayNameResolver())
            .Handle(new GetMeetingByIdQuery(MeetingId, Corr), CancellationToken.None);

        Assert.True(read.IsSuccessful, read.ReasonCode);
        var lines = read.Data!.AgendaItems.OrderBy(a => a.SortOrder).ToList();
        Assert.Equal(MeetingAgendaCodes.CarriedOpenAction, lines[0].Text);
        Assert.Equal(MeetingAgendaCodes.CarriedOpenAction, lines[1].Text);
        Assert.Equal("Elle yazılan satır", lines[2].Text);
        Assert.DoesNotContain("Gizli bütçe kalemi", System.Text.Json.JsonSerializer.Serialize(read.Data));

        var resolver = new TaskRelatedRecordResolver(tasks, RealTaskReadRule.Over(tasks, TaskTestData.Me), me);
        var linked = await new GetLinkedTasksHandler(
                meetings, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, linkService,
                new RelatedRecordResolverRegistry([resolver]), me, TaskActors.None())
            .Handle(new GetLinkedTasksQuery(MeetingId, Corr), CancellationToken.None);
        var row = Assert.Single(linked.Data!);
        Assert.Equal(lines[0].RecordLinkId, row.RecordLinkId);
        Assert.Equal(TaskLinks.InaccessibleTitleCode, row.Title);
    }

    private static AgendaItem NewLine(string text, int sortOrder, Guid? recordLinkId, Guid? carriedFrom) => new()
    {
        TenantId = TaskTestData.Tenant, MeetingId = MeetingId, Text = text, SortOrder = sortOrder,
        RecordLinkId = recordLinkId, CarriedFromMeetingId = carriedFrom, CreatedBy = "fix5"
    };

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────────

    private static TaskItem NewTask(Guid holder, Guid creator, string title = "Bir görev", DateTimeOffset? createdAt = null,
        Guid? id = null) => new()
    {
        CreatedAt = createdAt ?? DateTimeOffset.UtcNow,
        Id = id ?? Guid.NewGuid(),
        TenantId = TaskTestData.Tenant,
        Title = title,
        AssignmentTarget = TaskAssignmentTarget.Person,
        AssigneeUserId = holder,
        CreatedByUserId = creator,
        OrganizationUnitId = Guid.NewGuid(),
        Lifecycle = TaskLifecycle.Open,
        CreatedBy = "fix3"
    };

    private static Meeting NewMeeting() => new()
    {
        Id = MeetingId, TenantId = TaskTestData.Tenant, Title = "Toplantı", MeetingTypeId = TypeId,
        StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1), OrganizerUserId = TaskTestData.Me,
        IdempotencyKey = "meeting-fix3", CreatedBy = "test"
    };

    private static RecordLinkService Links(out FakeRecordLinkRepository links)
    {
        links = new FakeRecordLinkRepository();
        return new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
    }

    /// <summary>Every path these tests take refuses before a meeting would be created.</summary>
    private sealed class RefusingMediator : IMediator
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
            => throw new InvalidOperationException($"No request was expected: {request.GetType().Name}");

        public Task<object?> Send(object request, CancellationToken ct = default) => throw new NotSupportedException();

        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest
            => throw new NotSupportedException();

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken ct = default)
            => throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default)
            => throw new NotSupportedException();

        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();

        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default)
            where TNotification : INotification => throw new NotSupportedException();
    }
}

/// <summary>
/// FIX7 (item 4) — finds every AgendaItemDto construction in one source file: <c>new AgendaItemDto(…)</c> with any
/// spacing or a namespace-qualified name, a target-typed <c>new(…)</c> whose target names AgendaItemDto just before
/// it, and a <c>with { Text = … }</c> in a file that mentions AgendaItemDto. Arguments are read up to the BALANCED
/// closing parenthesis (a nested call no longer cuts the list short).
/// </summary>
internal static class AgendaDtoTextScan
{
    private const string Rule = "MeetingAgendaCodes.TextFor(";

    public static (int Constructions, IReadOnlyList<string> Violations) Scan(string source)
    {
        var bad = new List<string>();
        var count = 0;
        if (!source.Contains("AgendaItemDto", StringComparison.Ordinal))
        {
            return (0, bad);
        }

        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
                     source, @"\bnew\s+(?:[A-Za-z_][\w]*\s*\.\s*)*AgendaItemDto\s*\("))
        {
            count++;
            Check(Arguments(source, m.Index + m.Length - 1), m.Value);
        }

        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(source, @"\bnew\s*\("))
        {
            var before = source[Math.Max(0, m.Index - 80)..m.Index];
            if (!System.Text.RegularExpressions.Regex.IsMatch(before, @"AgendaItemDto\b[^;{}]*$"))
            {
                continue;
            }

            count++;
            Check(Arguments(source, m.Index + m.Length - 1), "new(");
        }

        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
                     source, @"\bwith\s*\{([^}]*\bText\s*=[^}]*)\}"))
        {
            count++;
            Check(m.Groups[1].Value, "with { Text = … }");
        }

        return (count, bad);

        void Check(string arguments, string shape)
        {
            if (!arguments.Contains(Rule, StringComparison.Ordinal))
            {
                bad.Add($"{shape} without {Rule}…)");
            }
        }
    }

    /// <summary>The text between the parenthesis at <paramref name="open"/> and its balanced closing one.</summary>
    private static string Arguments(string source, int open)
    {
        var depth = 0;
        for (var i = open; i < source.Length; i++)
        {
            if (source[i] == '(') { depth++; }
            else if (source[i] == ')' && --depth == 0) { return source[(open + 1)..i]; }
        }

        return source[(open + 1)..];
    }
}
