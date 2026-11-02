using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Tasks.Providers;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-7 (BL-541, owner answer Q24 = drop) — <see cref="MeetingRelatedRecordResolver"/> answers only for a
/// meeting the caller can view (<see cref="MeetingEligibility.CanView"/>). A meeting they cannot view is not in the
/// answer: no title, no route. Two layers, both over the PRODUCTION resolver: the resolver on its own (who sees what), and
/// the Task Center projection (the real <c>TaskWorkItemProvider</c> with the real resolver in the registry) read as a task
/// assignee who is not part of the linked meeting.
/// </summary>
public sealed class MeetingRelatedRecordResolverTests
{
    private static readonly Guid MeetingId = Guid.Parse("a2807777-0000-4000-8000-000000000001");
    private static readonly Guid OtherMeetingId = Guid.Parse("a2807777-0000-4000-8000-000000000002");
    private static readonly Guid OrganizerId = Guid.Parse("a2807777-0000-4000-8000-00000000c001");
    private static readonly Guid AttendeeId = Guid.Parse("a2807777-0000-4000-8000-00000000c002");
    private static readonly Guid StrangerId = Guid.Parse("a2807777-0000-4000-8000-00000000c003");
    private static readonly Guid TaskId = Guid.Parse("a2807777-0000-4000-8000-00000000d001");

    // ── the resolver on its own ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_organizer_and_an_attendee_get_the_title_and_the_route()
    {
        foreach (var caller in new[] { OrganizerId, AttendeeId })
        {
            var (resolver, _) = Build(caller);

            var answer = await resolver.ResolveAsync([MeetingId], CancellationToken.None);

            var summary = Assert.Single(answer).Value;
            Assert.Equal("Yönetim gözden geçirme", summary.Title);
            Assert.Equal($"/Meetings/Details/{MeetingId}", summary.Link);
        }
    }

    [Fact]
    public async Task A_caller_who_is_not_part_of_the_meeting_gets_neither_its_title_nor_its_route()
    {
        var (resolver, _) = Build(StrangerId);

        var answer = await resolver.ResolveAsync([MeetingId], CancellationToken.None);

        Assert.Empty(answer);
    }

    [Fact]
    public async Task A_read_all_holder_who_is_not_part_of_the_meeting_still_gets_it_and_a_platform_actor_does_too()
    {
        var (readAll, _) = Build(StrangerId, new FakeActorPermissionContext(MeetingPermissions.ReadAll));
        var (platform, _) = Build(StrangerId, new FakeActorPermissionContext { IsPlatformActor = true });

        Assert.Single(await readAll.ResolveAsync([MeetingId], CancellationToken.None));
        Assert.Single(await platform.ResolveAsync([MeetingId], CancellationToken.None));
    }

    [Fact]
    public async Task Only_the_viewable_meetings_of_a_mixed_batch_are_answered_and_the_attendees_are_read_in_one_batch()
    {
        var (resolver, attendees) = Build(AttendeeId, extraMeetingOrganizedBy: OrganizerId, attendeeOfExtra: false);

        var answer = await resolver.ResolveAsync([MeetingId, OtherMeetingId, Guid.NewGuid()], CancellationToken.None);

        Assert.Equal([MeetingId], answer.Keys.ToArray());
        Assert.Equal(1, attendees.BatchReads);
        Assert.Equal(0, attendees.SingleMeetingReads);
    }

    [Fact]
    public async Task A_deleted_meeting_and_an_empty_request_answer_nothing()
    {
        var (resolver, _) = Build(OrganizerId, deleteTheMeeting: true);

        Assert.Empty(await resolver.ResolveAsync([MeetingId], CancellationToken.None));
        Assert.Empty(await resolver.ResolveAsync([], CancellationToken.None));
    }

    // ── the Task Center projection ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_Task_Center_row_of_a_task_assignee_who_is_not_part_of_the_linked_meeting_has_no_meeting_row()
    {
        var item = await ProjectAsync(StrangerId);

        Assert.DoesNotContain("relatedRecords", item.WorkItemCapabilities);
        Assert.Null(item.RelatedRecords);
    }

    [Fact]
    public async Task The_same_setup_shows_the_meeting_row_to_an_assignee_who_can_view_the_meeting()
    {
        var item = await ProjectAsync(AttendeeId);

        Assert.Contains("relatedRecords", item.WorkItemCapabilities);
        var row = Assert.Single(item.RelatedRecords!);
        Assert.Equal(MeetingId.ToString(), row.Id);
        Assert.Equal(RecordLinkModuleCodes.Meetings, row.Type);
        Assert.Equal("Yönetim gözden geçirme", row.Title);
        Assert.Equal($"/Meetings/Details/{MeetingId}", row.Link);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────

    private static (MeetingRelatedRecordResolver Resolver, FakeMeetingAttendeeRepository Attendees) Build(
        Guid caller, FakeActorPermissionContext? permissions = null, Guid? extraMeetingOrganizedBy = null,
        bool attendeeOfExtra = true, bool deleteTheMeeting = false)
    {
        var meetings = new FakeMeetingRepository { Tenant = TaskTestData.Tenant };
        var attendees = new FakeMeetingAttendeeRepository { Tenant = TaskTestData.Tenant };
        var meeting = NewMeeting(MeetingId, "Yönetim gözden geçirme", OrganizerId);
        meeting.IsDeleted = deleteTheMeeting;
        meetings.Seed(meeting);
        attendees.Seed(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = MeetingId, UserId = OrganizerId });
        attendees.Seed(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = MeetingId, UserId = AttendeeId });

        if (extraMeetingOrganizedBy is { } organizer)
        {
            meetings.Seed(NewMeeting(OtherMeetingId, "Gizli toplantı", organizer));
            attendees.Seed(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = OtherMeetingId, UserId = organizer });
            if (attendeeOfExtra)
            {
                attendees.Seed(new MeetingAttendee { TenantId = TaskTestData.Tenant, MeetingId = OtherMeetingId, UserId = caller });
            }
        }

        return (new MeetingRelatedRecordResolver(
            meetings, attendees, new FakeCurrentUserContext(caller), permissions ?? new FakeActorPermissionContext()), attendees);
    }

    private static Meeting NewMeeting(Guid id, string title, Guid organizer) => new()
    {
        Id = id, TenantId = TaskTestData.Tenant, Title = title, MeetingTypeId = Guid.NewGuid(),
        StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1), OrganizerUserId = organizer,
        IdempotencyKey = "s28-7-" + id.ToString("N"), CreatedBy = "test"
    };

    /// <summary>The Task Center row of a task assigned to <paramref name="assignee"/>, linked to the meeting, read with the
    /// REAL provider and the REAL meeting resolver.</summary>
    private static async Task<WorkItemProjectionDto> ProjectAsync(Guid assignee)
    {
        var (resolver, _) = Build(assignee);
        var task = new TaskItem
        {
            Id = TaskId, TenantId = TaskTestData.Tenant, Title = "İlişkili görev",
            AssignmentTarget = TaskAssignmentTarget.Person, AssigneeUserId = assignee, CreatedByUserId = assignee,
            OrganizationUnitId = Guid.NewGuid(), Lifecycle = TaskLifecycle.Open
        };
        var link = new RecordLink
        {
            TenantId = TaskTestData.Tenant,
            SourceModuleCode = RecordLinkModuleCodes.Meetings, SourceRecordId = MeetingId,
            TargetModuleCode = RecordLinkModuleCodes.Tasks, TargetRecordId = TaskId,
            LinkType = RecordLinkTypes.Agenda, CreatedByUserId = assignee, CreatedBy = "test"
        };

        var provider = new TaskWorkItemProvider(
            new FakeTaskItemRepository(task),
            new FakePositionAssignmentRepository(),
            new TaskLifecycleService(),
            new TaskAssignmentResolver(),
            new FakeUserDisplayNameResolver(),
            new FakeChecklistRunRepository(),
            new FakeTaskApprovalService(),
            new FakeTaskDependencyRepository(),
            new FakeTaskCommentRepository(),
            new FakeTaskTransitionRepository(),
            new FakeTaskPersonalOverlayRepository(),
            new FakeTaskWatcherRepository(),
            TaskActors.PermitAll(),
            new FakePositionRepository(),
            new FakeOrganizationUnitRepository(),
            SlaForTests.Real(),
            new FakeTaskFieldDefinitionRepository(),
            new FakeTaskTypeRepository(),
            teamResolver: null,
            recordLinks: new RecordLinkService(
                new FakeRecordLinkRepository(link),
                new FakeTenantContext(TaskTestData.Tenant),
                new FakeCurrentUserContext(assignee)),
            relatedRecordResolvers: new FakeRelatedRecordResolverRegistry(resolver));

        var items = await provider.GetWorkItemsAsync(
            new WorkItemActor(assignee, IsPlatformActor: false, new HashSet<string>()), CancellationToken.None);
        return Assert.Single(items);
    }
}
