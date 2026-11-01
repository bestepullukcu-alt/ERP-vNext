using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using MediatR;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S7 (K6) — <see cref="ScheduleFollowUpMeetingHandler"/>. <see cref="CreateMeetingCommand"/> is answered
/// by a test-controlled fake mediator, isolated to THIS handler's own carry-forward/idempotency/cycle logic —
/// the SAME division of labour <c>MeetingTaskBridgeCommandHandlerTests</c> already draws for the S4 bridge's own
/// delegation to <c>CreateMeetingCommand</c>/<c>CreateTaskItemCommand</c>.
/// </summary>
public sealed class MeetingFollowUpCommandHandlerTests
{
    private static readonly Guid SourceMeetingId = Guid.Parse("55555555-0000-0000-0000-000000000001");
    private static readonly Guid TypeId = Guid.Parse("33333333-0000-0000-0000-000000000003");
    private const string CorrelationId = "corr-1";

    [Fact]
    public async Task Open_agenda_anchored_tasks_are_carried_forward_in_original_order_closed_ones_are_not()
    {
        var openTaskA = Guid.NewGuid();
        var closedTask = Guid.NewGuid();
        var openTaskB = Guid.NewGuid();
        var newMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(
            MakeTask(openTaskA, "Açık A", TaskLifecycle.Open),
            MakeTask(closedTask, "Kapalı", TaskLifecycle.Done),
            MakeTask(openTaskB, "Açık B", TaskLifecycle.InProgress));

        var (handler, meetings, agendaItems, links, _) = Build(newMeetingId, tasks);
        SeedSourceMeeting(meetings);
        var linkA = await SeedAgendaLink(links, openTaskA);
        var linkClosed = await SeedAgendaLink(links, closedTask);
        var linkB = await SeedAgendaLink(links, openTaskB);
        await SeedAgendaItem(agendaItems, linkA.Id, sortOrder: 0);
        await SeedAgendaItem(agendaItems, linkClosed.Id, sortOrder: 1);
        await SeedAgendaItem(agendaItems, linkB.Id, sortOrder: 2);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-1"),
                CorrelationId),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(2, result.Data!.CarriedAgendaItemCount);

        var carried = (await agendaItems.ListByMeetingIdAsync(newMeetingId, CancellationToken.None))
            .Where(a => a.CarriedFromMeetingId == SourceMeetingId)
            .OrderBy(a => a.SortOrder)
            .ToList();
        Assert.Equal(2, carried.Count);
        // FIX4 (item 1) — the line holds the neutral code; WHICH task it is travels on its RecordLink.
        Assert.All(carried, a => Assert.Equal(MeetingAgendaCodes.CarriedOpenAction, a.Text));
        Assert.Equal([openTaskA, openTaskB], carried.Select(a => TargetOf(links, a)).ToList());
        Assert.Equal(0, carried[0].SortOrder);
        Assert.Equal(1, carried[1].SortOrder);
    }

    [Fact]
    public async Task No_agenda_anchored_open_tasks_still_creates_the_meeting_with_zero_carried()
    {
        var newMeetingId = Guid.NewGuid();
        var (handler, meetings, agendaItems, _, _) = Build(newMeetingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-2"),
                CorrelationId),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(newMeetingId, result.Data!.MeetingId);
        Assert.Equal(0, result.Data.CarriedAgendaItemCount);
        Assert.Empty(await agendaItems.ListByMeetingIdAsync(newMeetingId, CancellationToken.None));
    }

    [Fact]
    public async Task A_task_only_linked_as_preparation_with_no_agenda_line_is_not_carried()
    {
        var prepTask = Guid.NewGuid();
        var newMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(MakeTask(prepTask, "Hazırlık", TaskLifecycle.Open));
        var (handler, meetings, _, links, _) = Build(newMeetingId, tasks);
        SeedSourceMeeting(meetings);
        // Linked, but NEVER via an AgendaItem — "preparation", not an agenda line.
        var linkService = new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
        await linkService.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, SourceMeetingId),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, prepTask),
            RecordLinkTypes.Preparation,
            ct: CancellationToken.None);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-3"),
                CorrelationId),
            CancellationToken.None);

        Assert.Equal(0, result.Data!.CarriedAgendaItemCount);
    }

    [Fact]
    public async Task A_dangling_agenda_link_whose_task_no_longer_resolves_is_silently_dropped()
    {
        var newMeetingId = Guid.NewGuid();
        var (handler, meetings, agendaItems, links, _) = Build(newMeetingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);
        var danglingTaskId = Guid.NewGuid();
        var link = await SeedAgendaLink(links, danglingTaskId);
        await SeedAgendaItem(agendaItems, link.Id, sortOrder: 0);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-4"),
                CorrelationId),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(0, result.Data!.CarriedAgendaItemCount);
    }

    [Fact]
    public async Task S28_a_source_meeting_the_caller_cannot_view_is_404_FollowUpNotFound_with_the_same_body_and_nothing_is_written()
    {
        var (handler, meetings, agendaItems, links, mediator) = Build(Guid.NewGuid(), new FakeTaskItemRepository(), TaskTestData.Other);
        SeedSourceMeeting(meetings); // organized by Me; Other is neither organizer nor attendee

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-hidden"),
                CorrelationId),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpNotFound, result.ReasonCode);
        Assert.Equal("This meeting could not be found.", result.Errors[0]);
        Assert.Equal(0, mediator.CreateMeetingCallCount);
        Assert.Empty(links.Items);
    }

    [Fact]
    public async Task The_source_meeting_that_does_not_exist_is_404_FollowUpNotFound()
    {
        var (handler, _, _, _, _) = Build(Guid.NewGuid(), new FakeTaskItemRepository());

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                Guid.NewGuid(),
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-5"),
                CorrelationId),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpNotFound, result.ReasonCode);
    }

    [Fact]
    public async Task A_business_key_collision_resolving_back_to_the_source_meeting_itself_is_400_SelfFollowUp()
    {
        // CreateMeetingCommand's OWN idempotency can hand back an EXISTING meeting (organizer+type+start+end+
        // title all matching) — including, in the worst case, the source meeting itself. Refused defensively.
        var (handler, meetings, _, links, _) = Build(SourceMeetingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-6"),
                CorrelationId),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(400, result.StatusCode);
        Assert.Equal(MeetingReasonCodes.SelfFollowUp, result.ReasonCode);
        Assert.Empty(links.Items); // nothing written — no follow-up link, no carried agenda
    }

    [Fact]
    public async Task A_business_key_collision_resolving_into_an_already_cyclic_ancestry_is_400_SelfFollowUp()
    {
        // A pre-existing corrupt 2-cycle (only reachable via seeded/fake data, never a live endpoint — see the
        // handler's own doc comment on why FollowUpOfMeetingId is otherwise write-once). Scheduling a follow-up
        // of A that collides onto B — which already points back at A — must not be allowed to "succeed" silently.
        var meetingA = SourceMeetingId;
        var meetingB = Guid.NewGuid();
        var (handler, meetings, _, links, _) = Build(meetingB, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings, id: meetingA, followUpOf: meetingB);
        meetings.Seed(new Meeting
        {
            Id = meetingB, TenantId = TaskTestData.Tenant, Title = "B", MeetingTypeId = TypeId,
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = TaskTestData.Me, FollowUpOfMeetingId = meetingA,
            IdempotencyKey = "meeting-b", CreatedBy = "test"
        });

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                meetingA,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-7"),
                CorrelationId),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(400, result.StatusCode);
        Assert.Equal(MeetingReasonCodes.SelfFollowUp, result.ReasonCode);
        Assert.Empty(links.Items);
    }

    [Fact]
    public async Task K11_the_SAME_idempotency_key_resubmitted_returns_the_SAME_meeting_and_carries_no_second_time()
    {
        var openTask = Guid.NewGuid();
        var firstMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(MakeTask(openTask, "Açık", TaskLifecycle.Open));
        var (handler, meetings, agendaItems, links, mediator) = Build(firstMeetingId, tasks);
        SeedSourceMeeting(meetings);
        var link = await SeedAgendaLink(links, openTask);
        await SeedAgendaItem(agendaItems, link.Id, sortOrder: 0);

        var request = new ScheduleFollowUpMeetingRequest(
            DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "same-key");

        var first = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(SourceMeetingId, request, CorrelationId), CancellationToken.None);
        mediator.CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(Guid.NewGuid()), 201, CorrelationId);
        var second = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(SourceMeetingId, request, CorrelationId), CancellationToken.None);

        Assert.Equal(first.Data!.MeetingId, second.Data!.MeetingId);
        Assert.Equal(1, second.Data.CarriedAgendaItemCount);
        Assert.Equal(1, mediator.CreateMeetingCallCount); // the SECOND call never even reaches CreateMeetingCommand
        Assert.Single(links.Items.Where(l => l.LinkType == RecordLinkTypes.FollowUp));
        Assert.Single(links.Items.Where(l => l.LinkType == RecordLinkTypes.Agenda && l.SourceRecordId == firstMeetingId));
    }

    [Fact]
    public async Task No_title_defaults_to_source_title_devam_and_type_organizer_inherit_from_source()
    {
        var newMeetingId = Guid.NewGuid();
        var (handler, meetings, _, _, mediator) = Build(newMeetingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);

        await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-8"),
                CorrelationId),
            CancellationToken.None);

        Assert.Equal("Kaynak Toplantı (devam)", mediator.LastCreateMeetingRequest!.Title);
        Assert.Equal(TypeId, mediator.LastCreateMeetingRequest.MeetingTypeId);
        Assert.Equal(TaskTestData.Me, mediator.LastCreateMeetingRequest.OrganizerUserId);
        Assert.Equal(SourceMeetingId, mediator.LastCreateMeetingRequest.FollowUpOfMeetingId);
    }

    // ── builders ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// WP-WCN-TASK-REQUEST-01 FIX3 (item 4) — MUTATION TARGET (the follow-up's title copy asks the read rule). Both open
    /// actions carry forward — they are the source meeting's — but only the one the person scheduling it may READ lends
    /// its title to the new agenda; the other line carries the code in its place. The production read rule decides.
    /// </summary>
    [Fact]
    public async Task A_carried_line_never_holds_a_title_whoever_schedules_the_follow_up()
    {
        // FIX4 (item 1) — FIX3 copied the title when the SCHEDULER could read the task, and every reader of the new
        // meeting then saw it. Now no title is written at all: a scheduler who reads both tasks (the organizer here),
        // one who is not the source meeting's organizer, and the series sweep (no person) leave the same lines.
        var mine = Guid.NewGuid();
        var notMine = Guid.NewGuid();
        var hidden = MakeTask(notMine, "Başkasının gizli işi", TaskLifecycle.Open);
        hidden.AssigneeUserId = TaskTestData.Rival;
        hidden.CreatedByUserId = TaskTestData.Other;
        foreach (var scheduler in new[] { TaskTestData.Me, TaskTestData.Other, Guid.Empty })
        {
            var newMeetingId = Guid.NewGuid();
            var tasks = new FakeTaskItemRepository(MakeTask(mine, "Benim işim", TaskLifecycle.Open), hidden);
            var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
            var (handler, meetings, agendaItems, links, _) = Build(newMeetingId, tasks, scheduler, attendees);
            SeedSourceMeeting(meetings);
            if (scheduler == TaskTestData.Other)
            {
                // S28 — a scheduler who is not the source organizer must be a party of the source: an attendee row.
                await attendees.CreateAsync(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = SourceMeetingId, UserId = scheduler });
            }

            await SeedAgendaItem(agendaItems, (await SeedAgendaLink(links, mine)).Id, sortOrder: 0);
            await SeedAgendaItem(agendaItems, (await SeedAgendaLink(links, notMine)).Id, sortOrder: 1);

            var result = await handler.Handle(
                new ScheduleFollowUpMeetingCommand(
                    SourceMeetingId,
                    new ScheduleFollowUpMeetingRequest(
                        DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null,
                        "key-read-" + scheduler),
                    CorrelationId,
                    // The series sweep has no person: it acts as a system-origin marker naming the series organizer.
                    SystemOrigin: scheduler == Guid.Empty ? new MeetingSystemOrigin(TaskTestData.Me) : null),
                CancellationToken.None);

            Assert.True(result.IsSuccessful);
            var carried = (await agendaItems.ListByMeetingIdAsync(newMeetingId, CancellationToken.None))
                .Where(a => a.CarriedFromMeetingId == SourceMeetingId)
                .OrderBy(a => a.SortOrder)
                .ToList();
            Assert.Equal(2, carried.Count);
            Assert.All(carried, a => Assert.Equal(MeetingAgendaCodes.CarriedOpenAction, a.Text));
            Assert.DoesNotContain(carried, a => a.Text.Contains("işi", StringComparison.Ordinal) || a.Text.Contains("işim", StringComparison.Ordinal));
            Assert.Equal([mine, notMine], carried.Select(a => TargetOf(links, a)).ToList());
        }
    }


    // ── S28-10 (K-5, review 05 F-29) — the creator rule on the follow-up path ──────────────────────────────────

    private static async Task<CreateMeetingCommand> SentCreateCommandAsync(
        Guid scheduler, Action<FakeMeetingAttendeeRepository>? seedAttendees = null,
        FakeActorPermissionContext? permissions = null, MeetingSystemOrigin? systemOrigin = null)
    {
        var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
        var (handler, meetings, _, _, mediator) = Build(Guid.NewGuid(), new FakeTaskItemRepository(), scheduler, attendees, permissions);
        SeedSourceMeeting(meetings); // organized by Me
        seedAttendees?.Invoke(attendees);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-rule-" + Guid.NewGuid()),
                CorrelationId,
                SystemOrigin: systemOrigin),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        return Assert.IsType<CreateMeetingCommand>(mediator.LastCreateMeetingCommand);
    }

    [Fact]
    public async Task S28_a_scheduler_who_is_no_party_of_the_source_keeps_the_creator_rule()
    {
        // Reaches the source only through read-all; not the organizer, no attendee row.
        var sent = await SentCreateCommandAsync(
            TaskTestData.Other, permissions: new FakeActorPermissionContext(MeetingPermissions.ReadAll));

        Assert.True(sent.RequireCreatorCanView);
        Assert.Null(sent.SystemOrigin);
        Assert.Null(sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task S28_the_source_organizer_does_not_get_the_creator_rule()
    {
        var sent = await SentCreateCommandAsync(TaskTestData.Me);

        Assert.False(sent.RequireCreatorCanView);
    }

    [Theory]
    [InlineData(InvitationResponse.Pending)]
    [InlineData(InvitationResponse.Accepted)]
    [InlineData(InvitationResponse.Declined)]
    public async Task S28_a_source_attendee_does_not_get_the_creator_rule_whatever_their_answer(InvitationResponse answer)
    {
        var sent = await SentCreateCommandAsync(TaskTestData.Other, attendees => attendees.CreateAsync(new MeetingAttendee
        {
            TenantId = TaskTestData.Tenant, MeetingId = SourceMeetingId, UserId = TaskTestData.Other, InvitationResponse = answer
        }).GetAwaiter().GetResult());

        Assert.False(sent.RequireCreatorCanView);
    }

    [Fact]
    public async Task S28_under_the_system_origin_marker_the_creator_rule_is_off_and_the_marker_is_forwarded()
    {
        var origin = new MeetingSystemOrigin(TaskTestData.Me);

        var sent = await SentCreateCommandAsync(Guid.Empty, systemOrigin: origin);

        Assert.False(sent.RequireCreatorCanView);
        Assert.Same(origin, sent.SystemOrigin);
    }

    // ── S28-10 (Q25) — the scheduler as attendee, handler level over a recording mediator ─────────────────────────────

    private static ScheduleFollowUpMeetingRequest RequestWith(
        Guid? organizer = null, IReadOnlyList<Guid>? attendees = null, string key = "key-q25")
        => new(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, organizer, null, attendees, key);

    private static async Task<CreateMeetingCommand> SentAsync(
        Guid scheduler, ScheduleFollowUpMeetingRequest request, bool asAttendee = false,
        FakeActorPermissionContext? permissions = null, MeetingSystemOrigin? systemOrigin = null)
    {
        var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
        var (handler, meetings, _, _, mediator) = Build(Guid.NewGuid(), new FakeTaskItemRepository(), scheduler, attendees, permissions);
        SeedSourceMeeting(meetings); // organized by Me
        if (asAttendee)
        {
            await attendees.CreateAsync(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = SourceMeetingId, UserId = scheduler });
        }

        var result = await handler.Handle(new ScheduleFollowUpMeetingCommand(SourceMeetingId, request, CorrelationId, SystemOrigin: systemOrigin), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        return Assert.IsType<CreateMeetingCommand>(mediator.LastCreateMeetingCommand);
    }

    [Fact]
    public async Task Q25_a_source_attendee_who_is_not_the_new_organizer_is_added_and_pre_accepted()
    {
        var sent = await SentAsync(TaskTestData.Other, RequestWith(), asAttendee: true);

        Assert.Equal([TaskTestData.Other], sent.Request.AttendeeUserIds);
        Assert.Equal(TaskTestData.Other, sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task Q25_a_request_that_already_names_the_scheduler_gets_exactly_one_scheduler_entry()
    {
        var colleague = Guid.NewGuid();
        var sent = await SentAsync(TaskTestData.Other, RequestWith(attendees: [colleague, TaskTestData.Other]), asAttendee: true);

        Assert.Equal([colleague, TaskTestData.Other], sent.Request.AttendeeUserIds);
        Assert.Equal(TaskTestData.Other, sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task Q25_the_source_organizer_naming_another_organizer_is_added_and_pre_accepted()
    {
        var sent = await SentAsync(TaskTestData.Me, RequestWith(organizer: Guid.NewGuid()));

        Assert.Equal([TaskTestData.Me], sent.Request.AttendeeUserIds);
        Assert.Equal(TaskTestData.Me, sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task Q25_the_source_organizer_who_stays_the_organizer_is_not_added()
    {
        var sent = await SentAsync(TaskTestData.Me, RequestWith());

        Assert.Null(sent.Request.AttendeeUserIds);
        Assert.Null(sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task Q25_a_read_all_caller_who_is_no_party_is_not_added()
    {
        var sent = await SentAsync(
            TaskTestData.Other, RequestWith(), permissions: new FakeActorPermissionContext(MeetingPermissions.ReadAll));

        Assert.Null(sent.Request.AttendeeUserIds);
        Assert.Null(sent.PreAcceptedUserId);
        Assert.True(sent.RequireCreatorCanView);
    }

    [Fact]
    public async Task Q25_a_non_party_who_lists_themself_is_not_pre_accepted()
    {
        var sent = await SentAsync(
            TaskTestData.Other, RequestWith(attendees: [TaskTestData.Other]),
            permissions: new FakeActorPermissionContext(MeetingPermissions.ReadAll));

        Assert.Equal([TaskTestData.Other], sent.Request.AttendeeUserIds);
        Assert.Null(sent.PreAcceptedUserId);
    }

    [Fact]
    public async Task Q25_under_the_marker_the_request_list_is_forwarded_as_it_is_with_no_caller_id_and_no_pre_accept()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var named = await SentAsync(Guid.Empty, RequestWith(attendees: [a, b]), systemOrigin: new MeetingSystemOrigin(TaskTestData.Me));
        var none = await SentAsync(Guid.Empty, RequestWith(), systemOrigin: new MeetingSystemOrigin(TaskTestData.Me));

        Assert.Equal([a, b], named.Request.AttendeeUserIds);
        Assert.Null(named.PreAcceptedUserId);
        Assert.DoesNotContain(Guid.Empty, named.Request.AttendeeUserIds!);
        Assert.Null(none.Request.AttendeeUserIds);
        Assert.Null(none.PreAcceptedUserId);
    }

    // ── S28-10 (review 06 F-35) — the follow-up's own idempotency link checks its target ────────────────────────────

    private static async Task<(ScheduleFollowUpMeetingHandler Handler, FollowUpMediator Mediator, FakeRecordLinkRepository Links, FakeAgendaItemRepository Agenda, Guid TargetId)>
        WithExistingLinkAsync(Guid caller, bool targetExists, Guid? targetOrganizer, string key)
    {
        var targetId = Guid.NewGuid();
        var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
        var (handler, meetings, agenda, links, mediator) = Build(Guid.NewGuid(), new FakeTaskItemRepository(), caller, attendees);
        SeedSourceMeeting(meetings);
        if (caller != TaskTestData.Me)
        {
            await attendees.CreateAsync(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = SourceMeetingId, UserId = caller });
        }

        if (targetExists)
        {
            meetings.Seed(new Meeting
            {
                Id = targetId, TenantId = TaskTestData.Tenant, Title = "Hedef", MeetingTypeId = TypeId,
                StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
                OrganizerUserId = targetOrganizer ?? TaskTestData.Me, FollowUpOfMeetingId = SourceMeetingId,
                IdempotencyKey = "target-" + targetId.ToString("N")
            });
        }

        var linkService = new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
        await linkService.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, SourceMeetingId),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, targetId),
            RecordLinkTypes.FollowUp,
            new MeetingIdempotencyKeyResolver().ResolveForFollowUp(SourceMeetingId, caller, key));
        await agenda.CreateAsync(new AgendaItem
        {
            TenantId = TaskTestData.Tenant, MeetingId = targetId, Text = MeetingAgendaCodes.CarriedOpenAction, SortOrder = 0,
            RecordLinkId = Guid.NewGuid(), CarriedFromMeetingId = SourceMeetingId
        });
        return (handler, mediator, links, agenda, targetId);
    }

    private static ScheduleFollowUpMeetingCommand RetryOf(string key)
        => new(SourceMeetingId, RequestWith(key: key), CorrelationId);

    [Fact]
    public async Task S28_the_link_target_the_caller_can_view_answers_200_with_the_id_and_count_whatever_its_lifecycle()
    {
        var (handler, mediator, _, _, targetId) = await WithExistingLinkAsync(TaskTestData.Me, true, TaskTestData.Me, "key-link-ok");

        var response = await handler.Handle(RetryOf("key-link-ok"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(targetId, response.Data!.MeetingId);
        Assert.Equal(1, response.Data.CarriedAgendaItemCount);
        Assert.Equal(0, mediator.CreateMeetingCallCount);
    }

    [Theory]
    [InlineData(true)]   // the target exists but the caller is neither its organizer nor an attendee
    [InlineData(false)]  // the target no longer exists
    public async Task S28_a_link_target_the_caller_cannot_view_or_that_is_gone_answers_the_fixed_409_and_reads_no_agenda(bool targetExists)
    {
        var (handler, mediator, links, agenda, _) = await WithExistingLinkAsync(
            TaskTestData.Other, targetExists, Guid.NewGuid(), "key-link-hidden");
        var linkRows = links.Items.Count;
        var agendaRows = (await agenda.ListByMeetingIdAsync(Guid.Empty)).Count;

        var response = await handler.Handle(RetryOf("key-link-hidden") with { }, CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.CreateConflict, response.ReasonCode);
        Assert.Equal("A meeting with these details could not be created.", Assert.Single(response.Errors));
        Assert.Null(response.Data);
        Assert.Equal(0, mediator.CreateMeetingCallCount);
        Assert.Equal(linkRows, links.Items.Count);
        Assert.Equal(agendaRows, (await agenda.ListByMeetingIdAsync(Guid.Empty)).Count);
    }

    // ── S28-10 (review 03 F-24, 04 F-26, 05 F-32) — the 200 decision tree ───────────────────────────────────────────

    private static async Task<(ScheduleFollowUpMeetingHandler Handler, FakeMeetingRepository Meetings, FakeAgendaItemRepository Agenda, FakeRecordLinkRepository Links, Meeting Existing)>
        ReplayAsync(Guid? followUpOf, Domain.Enums.Meetings.MeetingLifecycle lifecycle, bool linked)
    {
        var existingId = Guid.NewGuid();
        var (handler, meetings, agenda, links, mediator) = Build(existingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);
        var existing = new Meeting
        {
            Id = existingId, TenantId = TaskTestData.Tenant, Title = "Var olan", MeetingTypeId = TypeId,
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1), OrganizerUserId = TaskTestData.Me,
            FollowUpOfMeetingId = followUpOf, Lifecycle = lifecycle, IdempotencyKey = "existing-" + existingId.ToString("N")
        };
        meetings.Seed(existing);
        mediator.CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(existingId), 200, CorrelationId);
        if (linked)
        {
            var linkService = new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
            await linkService.AddLinkAsync(
                new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, SourceMeetingId),
                new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, existingId),
                RecordLinkTypes.FollowUp,
                "written-by-another-call");
        }

        return (handler, meetings, agenda, links, existing);
    }

    private static ScheduleFollowUpMeetingCommand Replay(string key = "key-replay") => new(SourceMeetingId, RequestWith(key: key), CorrelationId);

    [Theory]
    [InlineData(false)] // FollowUpOfMeetingId is null
    [InlineData(true)]  // FollowUpOfMeetingId is another meeting
    public async Task S28_a_replay_that_is_not_a_follow_up_of_the_source_is_409_FOLLOW_UP_CONFLICT_with_only_its_id(bool another)
    {
        var (handler, _, agenda, links, existing) = await ReplayAsync(
            another ? Guid.NewGuid() : null, Domain.Enums.Meetings.MeetingLifecycle.Scheduled, linked: false);
        var linkRows = links.Items.Count;

        var response = await handler.Handle(Replay(), CancellationToken.None);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpConflict, response.ReasonCode);
        Assert.Equal("A meeting with these details already exists and is not a follow-up of this meeting.", Assert.Single(response.Errors));
        Assert.Equal(existing.Id, response.Data!.MeetingId);
        Assert.Null(response.Data.CarriedAgendaItemCount);
        Assert.Equal(linkRows, links.Items.Count);
        Assert.Empty(await agenda.ListByMeetingIdAsync(existing.Id));
    }

    [Theory]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Cancelled)]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Completed)]
    public async Task S28_a_cancelled_meeting_that_is_not_a_follow_up_of_the_source_is_FOLLOW_UP_CONFLICT_never_the_lifecycle_409(
        Domain.Enums.Meetings.MeetingLifecycle lifecycle)
    {
        var (handler, _, _, _, _) = await ReplayAsync(null, lifecycle, linked: false);

        var response = await handler.Handle(Replay(), CancellationToken.None);

        Assert.Equal(MeetingReasonCodes.FollowUpConflict, response.ReasonCode);
    }

    [Theory]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Scheduled)]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Cancelled)]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Completed)]
    public async Task S28_a_replay_whose_follow_up_link_already_exists_is_200_with_the_id_and_count_and_writes_nothing(
        Domain.Enums.Meetings.MeetingLifecycle lifecycle)
    {
        var (handler, _, agenda, links, existing) = await ReplayAsync(SourceMeetingId, lifecycle, linked: true);
        var linkRows = links.Items.Count;

        var response = await handler.Handle(Replay(), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(existing.Id, response.Data!.MeetingId);
        Assert.Equal(0, response.Data.CarriedAgendaItemCount);
        Assert.Equal(linkRows, links.Items.Count);
        Assert.Empty(await agenda.ListByMeetingIdAsync(existing.Id));
    }

    [Theory]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Cancelled, "MEETING_CANCELLED")]
    [InlineData(Domain.Enums.Meetings.MeetingLifecycle.Completed, "MEETING_COMPLETED")]
    public async Task S28_a_completion_on_a_cancelled_or_completed_meeting_is_the_lifecycle_409_and_writes_nothing(
        Domain.Enums.Meetings.MeetingLifecycle lifecycle, string reasonCode)
    {
        var (handler, _, agenda, links, existing) = await ReplayAsync(SourceMeetingId, lifecycle, linked: false);
        var linkRows = links.Items.Count;

        var response = await handler.Handle(Replay(), CancellationToken.None);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(reasonCode, response.ReasonCode);
        Assert.Equal(linkRows, links.Items.Count);
        Assert.Empty(await agenda.ListByMeetingIdAsync(existing.Id));
    }

    [Fact]
    public async Task S28_a_completion_on_a_scheduled_meeting_writes_the_follow_up_link_with_this_calls_key_and_answers_200()
    {
        var (handler, _, _, links, existing) = await ReplayAsync(SourceMeetingId, Domain.Enums.Meetings.MeetingLifecycle.Scheduled, linked: false);

        var response = await handler.Handle(Replay("key-completion"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(existing.Id, response.Data!.MeetingId);
        var link = Assert.Single(links.Items, l => l.LinkType == RecordLinkTypes.FollowUp);
        Assert.Equal(existing.Id, link.TargetRecordId);
        Assert.Equal(new MeetingIdempotencyKeyResolver().ResolveForFollowUp(SourceMeetingId, TaskTestData.Me, "key-completion"), link.IdempotencyKey);
    }

    /// <summary>K-13 — the cycle check still runs before the replay decision: a replay that lands on the source itself is 400.</summary>
    [Fact]
    public async Task S28_the_cycle_check_runs_before_the_replay_decision()
    {
        var (handler, meetings, _, _, mediator) = Build(SourceMeetingId, new FakeTaskItemRepository());
        SeedSourceMeeting(meetings);
        mediator.CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(SourceMeetingId), 200, CorrelationId);

        var response = await handler.Handle(Replay(), CancellationToken.None);

        Assert.Equal(MeetingReasonCodes.SelfFollowUp, response.ReasonCode);
    }

    /// <summary>The link is written LAST: when the carry throws, no follow-up link exists.</summary>
    [Fact]
    public async Task S28_the_follow_up_link_is_written_after_the_carry_not_before()
    {
        var openTask = Guid.NewGuid();
        var newMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(MakeTask(openTask, "Açık", TaskLifecycle.Open));
        var (handler, meetings, agenda, links, _) = Build(newMeetingId, tasks);
        SeedSourceMeeting(meetings);
        await SeedAgendaItem(agenda, (await SeedAgendaLink(links, openTask)).Id, sortOrder: 0);
        var failing = new ThrowingTryCreate(agenda);
        var failingHandler = new ScheduleFollowUpMeetingHandler(
            meetings, TestWriteAccess.For(meetings, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, new FakeCurrentUserContext(TaskTestData.Me)),
            failing, tasks, new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me)),
            new FakeTenantContext(TaskTestData.Tenant), new MeetingIdempotencyKeyResolver(), new FakeCurrentUserContext(TaskTestData.Me),
            new FollowUpMediator { Meetings = meetings, CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(newMeetingId), 201, CorrelationId) });

        await Assert.ThrowsAsync<InvalidOperationException>(() => failingHandler.Handle(
            new ScheduleFollowUpMeetingCommand(SourceMeetingId, RequestWith(key: "key-order"), CorrelationId), CancellationToken.None));

        Assert.DoesNotContain(links.Items, l => l.LinkType == RecordLinkTypes.FollowUp);
        Assert.NotNull(handler); // the plain handler is unused: only the failing one carries
    }

    /// <summary>A refused carried line (the unique index answered null) ends the call with 409 and no link.</summary>
    [Fact]
    public async Task S28_a_refused_carried_line_is_409_MEETING_CONCURRENCY_CONFLICT_and_writes_no_link()
    {
        var openTask = Guid.NewGuid();
        var newMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(MakeTask(openTask, "Açık", TaskLifecycle.Open));
        var (_, meetings, agenda, links, _) = Build(newMeetingId, tasks);
        SeedSourceMeeting(meetings);
        await SeedAgendaItem(agenda, (await SeedAgendaLink(links, openTask)).Id, sortOrder: 0);
        var refusing = new ThrowingTryCreate(agenda) { ReturnNull = true };
        var handler = new ScheduleFollowUpMeetingHandler(
            meetings, TestWriteAccess.For(meetings, new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, new FakeCurrentUserContext(TaskTestData.Me)),
            refusing, tasks, new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me)),
            new FakeTenantContext(TaskTestData.Tenant), new MeetingIdempotencyKeyResolver(), new FakeCurrentUserContext(TaskTestData.Me),
            new FollowUpMediator { Meetings = meetings, CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(newMeetingId), 201, CorrelationId) });

        var response = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(SourceMeetingId, RequestWith(key: "key-refused"), CorrelationId), CancellationToken.None);

        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.ConcurrencyConflict, response.ReasonCode);
        Assert.Equal("The meeting changed meanwhile; reload and retry.", Assert.Single(response.Errors));
        Assert.DoesNotContain(links.Items, l => l.LinkType == RecordLinkTypes.FollowUp);
    }

    private sealed class ThrowingTryCreate(FakeAgendaItemRepository inner) : Diten.Platform.Domain.Repositories.IAgendaItemRepository
    {
        public bool ReturnNull { get; init; }

        public Task<AgendaItem> CreateAsync(AgendaItem item, CancellationToken ct = default) => inner.CreateAsync(item, ct);

        public Task<AgendaItem?> TryCreateAsync(AgendaItem item, CancellationToken ct = default)
            => ReturnNull ? Task.FromResult<AgendaItem?>(null) : throw new InvalidOperationException("cut off");

        public Task<AgendaItem?> GetByIdAsync(Guid id, CancellationToken ct = default) => inner.GetByIdAsync(id, ct);
        public Task<IReadOnlyList<AgendaItem>> ListByMeetingIdAsync(Guid meetingId, CancellationToken ct = default) => inner.ListByMeetingIdAsync(meetingId, ct);
        public Task<bool> UpdateAsync(AgendaItem item, int expectedVersion, CancellationToken ct = default) => inner.UpdateAsync(item, expectedVersion, ct);
        public Task DeleteAsync(Guid id, CancellationToken ct = default) => inner.DeleteAsync(id, ct);
    }

    private static Guid TargetOf(FakeRecordLinkRepository links, AgendaItem line) =>
        links.Items.Single(l => l.Id == line.RecordLinkId).TargetRecordId;

    private static void SeedSourceMeeting(FakeMeetingRepository meetings, Guid? id = null, Guid? followUpOf = null)
        => meetings.Seed(new Meeting
        {
            Id = id ?? SourceMeetingId, TenantId = TaskTestData.Tenant, Title = "Kaynak Toplantı", MeetingTypeId = TypeId,
            StartAt = DateTimeOffset.UtcNow.AddDays(-7), EndAt = DateTimeOffset.UtcNow.AddDays(-7).AddHours(1),
            OrganizerUserId = TaskTestData.Me, FollowUpOfMeetingId = followUpOf,
            IdempotencyKey = "source-key", CreatedBy = "test"
        });

    /// <summary>
    /// CT 2026-09-12 — the carry-forward a management review exists for: an action the meeting itself produced
    /// (bornFromMeeting) has NO agenda line of its own, and the first reading of K6 dropped it. It gets a line in
    /// the follow-up, after the anchored ones; a closed one still does not.
    /// </summary>
    [Fact]
    public async Task An_open_task_the_meeting_PRODUCED_is_carried_even_though_it_has_no_agenda_line()
    {
        var anchored = Guid.NewGuid();
        var decisionBorn = Guid.NewGuid();
        var closedDecisionBorn = Guid.NewGuid();
        var newMeetingId = Guid.NewGuid();
        var tasks = new FakeTaskItemRepository(
            MakeTask(anchored, "Gundemdeki acik is", TaskLifecycle.Open),
            MakeTask(decisionBorn, "Karardan dogan acik is", TaskLifecycle.InProgress),
            MakeTask(closedDecisionBorn, "Karardan dogan kapali is", TaskLifecycle.Done));
        var (handler, meetings, agendaItems, links, _) = Build(newMeetingId, tasks);
        SeedSourceMeeting(meetings);

        var anchoredLink = await SeedAgendaLink(links, anchored);
        await SeedAgendaItem(agendaItems, anchoredLink.Id, sortOrder: 0);
        await SeedProducedLink(links, decisionBorn);
        await SeedProducedLink(links, closedDecisionBorn);

        var result = await handler.Handle(
            new ScheduleFollowUpMeetingCommand(
                SourceMeetingId,
                new ScheduleFollowUpMeetingRequest(
                    DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddHours(1), null, null, null, null, null, null, "key-produced"),
                CorrelationId),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(2, result.Data!.CarriedAgendaItemCount);
        var carried = (await agendaItems.ListByMeetingIdAsync(newMeetingId))
            .OrderBy(a => a.SortOrder)
            .ToList();
        Assert.All(carried, a => Assert.Equal(MeetingAgendaCodes.CarriedOpenAction, a.Text));
        Assert.Equal([anchored, decisionBorn], carried.Select(a => TargetOf(links, a)).ToList());
    }

    private static Task<RecordLink> SeedAgendaLink(FakeRecordLinkRepository links, Guid taskId)
    {
        var linkService = new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
        return linkService.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, SourceMeetingId),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, taskId),
            RecordLinkTypes.Agenda,
            ct: CancellationToken.None);
    }

    /// <summary>A task the meeting PRODUCED: linked, but with no agenda line of its own.</summary>
    private static Task<RecordLink> SeedProducedLink(FakeRecordLinkRepository links, Guid taskId)
    {
        var linkService = new RecordLinkService(links, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
        return linkService.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, SourceMeetingId),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, taskId),
            RecordLinkTypes.BornFromMeeting,
            ct: CancellationToken.None);
    }

    private static Task<AgendaItem> SeedAgendaItem(FakeAgendaItemRepository agendaItems, Guid recordLinkId, int sortOrder)
        => agendaItems.CreateAsync(new AgendaItem
        {
            TenantId = TaskTestData.Tenant, MeetingId = SourceMeetingId, Text = "eski metin",
            SortOrder = sortOrder, RecordLinkId = recordLinkId, CreatedBy = "test"
        }, CancellationToken.None);

    private static TaskItem MakeTask(Guid id, string title, TaskLifecycle lifecycle) => new()
    {
        Id = id,
        TenantId = TaskTestData.Tenant,
        Title = title,
        AssignmentTarget = TaskAssignmentTarget.Person,
        AssigneeUserId = TaskTestData.Me,
        CreatedByUserId = TaskTestData.Me,
        OrganizationUnitId = Guid.NewGuid(),
        Lifecycle = lifecycle
    };

    private static MeetingDto MakeMeetingDto(Guid id) => new(
        Id: id, Title: "t", MeetingTypeId: TypeId, MeetingTypeName: "Tür",
        StartAt: DateTimeOffset.UtcNow, EndAt: DateTimeOffset.UtcNow.AddHours(1), Location: null,
        OrganizerUserId: TaskTestData.Me, Description: null, FollowUpOfMeetingId: null,
        Lifecycle: Domain.Enums.Meetings.MeetingLifecycle.Scheduled, CancellationReason: null, Version: 1,
        Attendees: [], AgendaItems: []);

    private static (ScheduleFollowUpMeetingHandler Handler, FakeMeetingRepository Meetings, FakeAgendaItemRepository AgendaItems, FakeRecordLinkRepository Links, FollowUpMediator Mediator)
        Build(Guid newMeetingId, FakeTaskItemRepository tasks)
        => Build(newMeetingId, tasks, TaskTestData.Me);

    private static (ScheduleFollowUpMeetingHandler Handler, FakeMeetingRepository Meetings, FakeAgendaItemRepository AgendaItems, FakeRecordLinkRepository Links, FollowUpMediator Mediator)
        Build(Guid newMeetingId, FakeTaskItemRepository tasks, Guid caller, FakeMeetingAttendeeRepository? attendees = null,
            FakeActorPermissionContext? permissions = null)
    {
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        var agendaItems = new FakeAgendaItemRepository { Tenant = TaskTestData.Tenant };
        var linksRepo = new FakeRecordLinkRepository();
        var linkService = new RecordLinkService(linksRepo, new FakeTenantContext(TaskTestData.Tenant), new FakeCurrentUserContext(TaskTestData.Me));
        var mediator = new FollowUpMediator
        {
            Meetings = meetings,
            CreateMeetingResult = Response<MeetingDto>.Success(MakeMeetingDto(newMeetingId), 201, CorrelationId)
        };
        var writeAccess = TestWriteAccess.For(
            meetings, attendees ?? new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant }, new FakeCurrentUserContext(caller), permissions);
        var handler = new ScheduleFollowUpMeetingHandler(
            meetings, writeAccess, agendaItems, tasks, linkService, new FakeTenantContext(TaskTestData.Tenant),
            new MeetingIdempotencyKeyResolver(), new FakeCurrentUserContext(caller), mediator);
        return (handler, meetings, agendaItems, linksRepo, mediator);
    }

    /// <summary>Answers ONLY <see cref="CreateMeetingCommand"/>, test-controlled — same isolation the S4 bridge's
    /// own <c>BridgeMediator</c> already establishes.</summary>
    private sealed class FollowUpMediator : IMediator
    {
        public required FakeMeetingRepository Meetings { get; init; }
        public Response<MeetingDto>? CreateMeetingResult { get; set; }
        public CreateMeetingRequest? LastCreateMeetingRequest { get; private set; }
        public CreateMeetingCommand? LastCreateMeetingCommand { get; private set; }
        public int CreateMeetingCallCount { get; private set; }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
        {
            if (request is CreateMeetingCommand createMeeting)
            {
                CreateMeetingCallCount++;
                LastCreateMeetingRequest = createMeeting.Request;
                LastCreateMeetingCommand = createMeeting;

                // LIVE-MEASURED BUG (fixed in ScheduleFollowUpMeetingHandler.CreatesCycleAsync): the real
                // CreateMeetingHandler PERSISTS the new row with FollowUpOfMeetingId already set — a fake that
                // only returns a DTO without also writing that row left this exact false-positive invisible to
                // every unit test, since CreatesCycleAsync's own `_meetings.GetByIdAsync` found nothing at all.
                // Mirroring the real write here is what makes these tests able to catch it.
                var dto = CreateMeetingResult?.Data;
                if (dto is not null && Meetings.GetByIdAsync(dto.Id, ct).GetAwaiter().GetResult() is null)
                {
                    Meetings.Seed(new Meeting
                    {
                        Id = dto.Id, TenantId = TaskTestData.Tenant, Title = createMeeting.Request.Title,
                        MeetingTypeId = createMeeting.Request.MeetingTypeId,
                        StartAt = createMeeting.Request.StartAt, EndAt = createMeeting.Request.EndAt,
                        OrganizerUserId = createMeeting.Request.OrganizerUserId ?? TaskTestData.Me,
                        FollowUpOfMeetingId = createMeeting.Request.FollowUpOfMeetingId,
                        IdempotencyKey = $"seeded-{dto.Id:N}", CreatedBy = "test"
                    });
                }

                return (Task<TResponse>)(object)Task.FromResult(CreateMeetingResult!);
            }

            throw new NotSupportedException($"FollowUpMediator does not support {request.GetType().Name}.");
        }

        public Task<object?> Send(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Send<TRequest>(TRequest request, CancellationToken ct = default) where TRequest : IRequest => throw new NotSupportedException();
        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken ct = default) => throw new NotSupportedException();
        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish(object notification, CancellationToken ct = default) => throw new NotSupportedException();
        public Task Publish<TNotification>(TNotification notification, CancellationToken ct = default) where TNotification : INotification => throw new NotSupportedException();
    }
}
