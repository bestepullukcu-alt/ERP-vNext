using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Enums.Meetings;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

// MOD-0357 S2 — handler-level unit tests over the in-memory doubles (MeetingS2TestDoubles.cs). The eligibility
// SEAM itself (GetTaskAssignmentPersonLookupQuery) is doubled by FakeEligibilityMediator here and proven for
// real by MOD-0024's own GetTaskAssignmentPersonLookupHandler test suite — these tests are isolated to
// MOD-0357's own logic, per this WP's own NE #3 ("same seam, no second resolution path").

public sealed class MeetingCommandHandlerTests
{
    private static readonly Guid Tenant = TaskTestData.Tenant;
    private static readonly Guid Organizer = Guid.NewGuid();

    private sealed class Fixture
    {
        public FakeMeetingRepository Meetings { get; } = new() { Tenant = Tenant };
        public FakeMeetingTypeRepository Types { get; } = new() { Tenant = Tenant };
        public FakeMeetingAttendeeRepository Attendees { get; } = new() { Tenant = Tenant };
        public FakeEligibilityMediator Mediator { get; } = new();
        public FakeTenantContext TenantContext { get; } = new(Tenant);
        public FakeCurrentUserContext CurrentUser { get; } = new(Organizer);
        public IMeetingIdempotencyKeyResolver Idempotency { get; } = new MeetingIdempotencyKeyResolver();
        public FakeMeetingInviteMailer InviteMailer { get; } = new();
        public FakeActorPermissionContext Permissions { get; set; } = new();
        public MeetingWriteAccess WriteAccess => TestWriteAccess.For(Meetings, Attendees, CurrentUser, Permissions);

        /// <summary>The create handler as another signed-in user, over the same stores.</summary>
        public CreateMeetingHandler CreateHandlerAs(Guid userId, FakeActorPermissionContext? permissions = null)
        {
            var user = new FakeCurrentUserContext(userId);
            return new(Meetings, TestWriteAccess.For(Meetings, Attendees, user, permissions), Types, Attendees, TenantContext, user, Idempotency, Mediator, InviteMailer);
        }

        public Fixture()
        {
            Mediator.EligibleUserIds.Add(Organizer);
        }

        public CreateMeetingHandler CreateHandler()
            => new(Meetings, WriteAccess, Types, Attendees, TenantContext, CurrentUser, Idempotency, Mediator, InviteMailer);

        public UpdateMeetingHandler UpdateHandler() => new(Meetings, WriteAccess, Types, Attendees, CurrentUser, InviteMailer);

        public CancelMeetingHandler CancelHandler() => new(Meetings, WriteAccess, Types, Attendees, CurrentUser, InviteMailer);

        public ReassignMeetingOrganizerHandler ReassignHandler() => new(Meetings, WriteAccess, Types, CurrentUser, Mediator, InviteMailer);

        public MeetingType SeedType()
        {
            var type = new MeetingType { TenantId = Tenant, Name = "MGMT-REVIEW " + Guid.NewGuid() };
            Types.Seed(type);
            return type;
        }
    }

    private static CreateMeetingRequest Request(Guid typeId, string title = "Aylık QA Toplantısı") => new(
        Title: title,
        MeetingTypeId: typeId,
        StartAt: DateTimeOffset.UtcNow,
        EndAt: DateTimeOffset.UtcNow.AddHours(1),
        Location: null,
        OrganizerUserId: Organizer,
        Description: null,
        FollowUpOfMeetingId: null,
        AttendeeUserIds: null);

    // ── AC1 — idempotent create ──────────────────────────────────────────────────────────────────────────────

    // ── S28-10 — the meeting this one follows up on must be viewable ─────────────────────────────────────────────

    [Fact]
    public async Task S28_a_FollowUpOfMeetingId_the_caller_cannot_view_is_404_MEETING_FOLLOW_UP_NOT_FOUND_and_nothing_is_written()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var hidden = new Meeting
        {
            TenantId = Tenant, Title = "Gizli", MeetingTypeId = type.Id,
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(hidden);
        var request = Request(type.Id) with { FollowUpOfMeetingId = hidden.Id };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(404, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpNotFound, response.ReasonCode);
        Assert.Equal("The meeting this follows up on does not exist.", response.Errors[0]);
        Assert.Single(await fx.Meetings.ListAsync()); // only the seeded one: the new meeting was not written
        Assert.Empty(fx.Attendees.Items);
    }

    [Fact]
    public async Task S28_a_FollowUpOfMeetingId_that_does_not_exist_answers_the_same_404()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var request = Request(type.Id) with { FollowUpOfMeetingId = Guid.NewGuid() };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(404, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpNotFound, response.ReasonCode);
        Assert.Equal("The meeting this follows up on does not exist.", response.Errors[0]);
    }

    [Fact]
    public async Task S28_a_FollowUpOfMeetingId_the_caller_attends_is_accepted()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var source = new Meeting
        {
            TenantId = Tenant, Title = "Kaynak", MeetingTypeId = type.Id,
            StartAt = DateTimeOffset.UtcNow.AddDays(-7), EndAt = DateTimeOffset.UtcNow.AddDays(-7).AddHours(1),
            OrganizerUserId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(source);
        await fx.Attendees.CreateAsync(new MeetingAttendee { TenantId = Tenant, MeetingId = source.Id, UserId = Organizer });
        var request = Request(type.Id) with { FollowUpOfMeetingId = source.Id };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(source.Id, response.Data!.FollowUpOfMeetingId);
    }

    [Fact]
    public async Task S28_under_a_system_origin_a_FollowUpOfMeetingId_is_judged_with_the_acting_identity_not_the_empty_caller()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var actingOrganizer = Guid.NewGuid();
        fx.Mediator.EligibleUserIds.Add(actingOrganizer);
        var source = new Meeting
        {
            TenantId = Tenant, Title = "Kaynak", MeetingTypeId = type.Id,
            StartAt = DateTimeOffset.UtcNow.AddDays(-7), EndAt = DateTimeOffset.UtcNow.AddDays(-7).AddHours(1),
            OrganizerUserId = actingOrganizer, IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(source);
        // The signed-in user (Organizer) has no relationship to the source: only the marker's identity does.
        var request = Request(type.Id) with { OrganizerUserId = actingOrganizer, FollowUpOfMeetingId = source.Id };

        var withMarker = await fx.CreateHandler().Handle(
            new CreateMeetingCommand(request, "corr", SystemOrigin: new MeetingSystemOrigin(actingOrganizer)), CancellationToken.None);
        var withoutMarker = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr2"), CancellationToken.None);

        Assert.True(withMarker.IsSuccessful);
        Assert.Equal(404, withoutMarker.StatusCode);
        Assert.Equal(MeetingReasonCodes.FollowUpNotFound, withoutMarker.ReasonCode);
    }


    // ── S28-10 — the creator rule ────────────────────────────────────────────────────────────────────────────────

    private static readonly Guid OtherOrganizer = Guid.Parse("0a0a0a0a-0000-0000-0000-000000000001");
    private static readonly Guid Colleague = Guid.Parse("0a0a0a0a-0000-0000-0000-000000000002");

    private static Fixture CreatorFixture()
    {
        var fx = new Fixture();
        fx.Mediator.EligibleUserIds.Add(OtherOrganizer);
        fx.Mediator.EligibleUserIds.Add(Colleague);
        return fx;
    }

    private static async Task AssertNothingWrittenAsync(Fixture fx)
    {
        Assert.Empty(await fx.Meetings.ListAsync());
        Assert.Empty(fx.Attendees.Items);
        Assert.Empty(fx.InviteMailer.Calls);
    }

    [Fact]
    public async Task S28_a_creator_who_names_another_organizer_and_is_not_an_attendee_is_400_MEETING_CREATOR_CANNOT_VIEW_and_nothing_is_written()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Colleague] };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.CreatorCannotView, response.ReasonCode);
        Assert.Equal(
            "You would not be able to see this meeting, so it was not created. Name yourself as organizer or attendee.",
            response.Errors[0]);
        await AssertNothingWrittenAsync(fx);
    }

    [Fact]
    public async Task S28_the_same_request_with_the_creator_added_as_an_attendee_is_201_and_its_retry_is_200_with_the_same_id()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Organizer] };
        var handler = fx.CreateHandler();

        var first = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);
        var retry = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(201, first.StatusCode);
        Assert.Equal(200, retry.StatusCode);
        Assert.Equal(first.Data!.Id, retry.Data!.Id);
        Assert.Single(await fx.Meetings.ListAsync());
    }

    [Fact]
    public async Task S28_a_creator_who_is_named_but_fails_the_eligibility_filter_is_not_counted_as_an_attendee()
    {
        var fx = CreatorFixture();
        fx.Mediator.EligibleUserIds.Remove(Organizer); // the caller is no longer an active tenant user
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Organizer] };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(MeetingReasonCodes.CreatorCannotView, response.ReasonCode);
        await AssertNothingWrittenAsync(fx);
    }

    [Fact]
    public async Task S28_a_read_all_creator_who_is_not_on_the_meeting_gets_201()
    {
        var fx = CreatorFixture();
        fx.Permissions = new FakeActorPermissionContext(MeetingPermissions.ReadAll);
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
    }

    [Fact]
    public async Task S28_a_platform_actor_creator_who_is_not_on_the_meeting_gets_201()
    {
        var fx = CreatorFixture();
        fx.Permissions = new FakeActorPermissionContext { IsPlatformActor = true };
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
    }

    [Fact]
    public async Task S28_a_request_without_an_organizer_always_passes_the_creator_rule()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = null };

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
        Assert.Equal(Organizer, response.Data!.OrganizerUserId);
    }

    [Fact]
    public async Task S28_with_RequireCreatorCanView_false_the_rule_is_skipped()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer };

        var response = await fx.CreateHandler().Handle(
            new CreateMeetingCommand(request, "corr", RequireCreatorCanView: false), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
    }

    [Fact]
    public async Task S28_under_a_system_origin_the_acting_identity_is_the_creator_and_read_all_is_never_asked()
    {
        var fx = CreatorFixture();
        fx.Permissions = new FakeActorPermissionContext(MeetingPermissions.ReadAll) { IsPlatformActor = true };
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Colleague] };

        var named = await fx.CreateHandler().Handle(
            new CreateMeetingCommand(request, "corr", SystemOrigin: new MeetingSystemOrigin(OtherOrganizer)), CancellationToken.None);
        var stranger = await fx.CreateHandler().Handle(
            new CreateMeetingCommand(request, "corr2", SystemOrigin: new MeetingSystemOrigin(Guid.NewGuid())), CancellationToken.None);

        Assert.Equal(201, named.StatusCode);
        Assert.Equal(400, stranger.StatusCode);
        Assert.Equal(MeetingReasonCodes.CreatorCannotView, stranger.ReasonCode);
    }

    // ── S28-10 — the replay branch ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task S28_a_replay_by_someone_who_cannot_view_the_meeting_is_409_MEETING_CREATE_CONFLICT_and_writes_and_reveals_nothing()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Colleague] };
        var original = await fx.CreateHandlerAs(OtherOrganizer).Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);
        Assert.Equal(201, original.StatusCode);
        var attendeeRows = fx.Attendees.Items.Count;
        var mailCalls = fx.InviteMailer.Calls.Count;
        var meetings = (await fx.Meetings.ListAsync()).Count;

        // The stranger names themselves as an attendee so the creator rule passes, and sends the five key values.
        fx.Mediator.EligibleUserIds.Add(Organizer);
        var replay = request with { AttendeeUserIds = [Organizer] };
        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(replay, "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.CreateConflict, response.ReasonCode);
        Assert.Equal("A meeting with these details could not be created.", Assert.Single(response.Errors));
        Assert.Null(response.Data);
        Assert.Equal(attendeeRows, fx.Attendees.Items.Count);
        Assert.Equal(mailCalls, fx.InviteMailer.Calls.Count);
        Assert.Equal(meetings, (await fx.Meetings.ListAsync()).Count);
    }

    [Fact]
    public async Task S28_a_replay_by_an_attendee_or_the_organizer_is_200_and_the_meeting_and_sends_no_second_mail()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Colleague] };
        var original = await fx.CreateHandlerAs(OtherOrganizer).Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);
        var mailCalls = fx.InviteMailer.Calls.Count;

        var byOrganizer = await fx.CreateHandlerAs(OtherOrganizer).Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);
        var byAttendee = await fx.CreateHandlerAs(Colleague).Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(200, byOrganizer.StatusCode);
        Assert.Equal(200, byAttendee.StatusCode);
        Assert.Equal(original.Data!.Id, byOrganizer.Data!.Id);
        Assert.Equal(original.Data.Id, byAttendee.Data!.Id);
        Assert.Equal(mailCalls, fx.InviteMailer.Calls.Count);
        Assert.Single(await fx.Meetings.ListAsync());
    }

    [Fact]
    public async Task S28_a_read_all_caller_replaying_the_meeting_gets_200()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { OrganizerUserId = OtherOrganizer, AttendeeUserIds = [Colleague] };
        var original = await fx.CreateHandlerAs(OtherOrganizer).Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        var response = await fx.CreateHandlerAs(Guid.NewGuid(), new FakeActorPermissionContext(MeetingPermissions.ReadAll))
            .Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.Equal(200, response.StatusCode);
        Assert.Equal(original.Data!.Id, response.Data!.Id);
    }

    [Fact]
    public async Task S28_a_new_row_is_still_201()
    {
        var fx = CreatorFixture();

        var response = await fx.CreateHandler().Handle(new CreateMeetingCommand(Request(fx.SeedType().Id), "corr"), CancellationToken.None);

        Assert.Equal(201, response.StatusCode);
    }

    // ── S28-10 (Q25) — PreAcceptedUserId: command-only, one listed user ────────────────────────────────────────────

    [Fact]
    public async Task S28_PreAcceptedUserId_writes_that_one_listed_user_Accepted_and_every_other_non_organizer_row_Pending()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { AttendeeUserIds = [Colleague, OtherOrganizer] };

        var response = await fx.CreateHandler().Handle(
            new CreateMeetingCommand(request, "corr", PreAcceptedUserId: Colleague), CancellationToken.None);

        var rows = fx.Attendees.Items.ToDictionary(a => a.UserId, a => a.InvitationResponse);
        Assert.Equal(201, response.StatusCode);
        Assert.Equal(InvitationResponse.Accepted, rows[Organizer]);          // the organizer, as ever
        Assert.Equal(InvitationResponse.Accepted, rows[Colleague]);
        Assert.Equal(InvitationResponse.Pending, rows[OtherOrganizer]);
    }

    [Fact]
    public async Task S28_without_PreAcceptedUserId_every_non_organizer_row_is_Pending_as_today()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { AttendeeUserIds = [Colleague, OtherOrganizer] };

        await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.All(
            fx.Attendees.Items.Where(a => a.UserId != Organizer),
            row => Assert.Equal(InvitationResponse.Pending, row.InvitationResponse));
    }

    [Fact]
    public async Task S28_PreAcceptedUserId_is_written_only_when_listed_and_eligible_and_never_changes_the_organizer_row()
    {
        var fx = CreatorFixture();
        var unlisted = Guid.NewGuid();
        var ineligible = Guid.NewGuid();
        fx.Mediator.EligibleUserIds.Add(unlisted);

        var type = fx.SeedType();
        foreach (var preAccepted in new[] { unlisted, ineligible, Organizer })
        {
            var request = Request(type.Id, title: "T-" + preAccepted) with { AttendeeUserIds = [Colleague, ineligible] };
            await fx.CreateHandler().Handle(new CreateMeetingCommand(request, "corr", PreAcceptedUserId: preAccepted), CancellationToken.None);
        }

        Assert.DoesNotContain(fx.Attendees.Items, a => a.UserId == unlisted);
        Assert.DoesNotContain(fx.Attendees.Items, a => a.UserId == ineligible);
        Assert.All(
            fx.Attendees.Items.Where(a => a.UserId == Colleague),
            row => Assert.Equal(InvitationResponse.Pending, row.InvitationResponse));
        Assert.All(
            fx.Attendees.Items.Where(a => a.UserId == Organizer),
            row => Assert.Equal(InvitationResponse.Accepted, row.InvitationResponse));
    }

    [Fact]
    public async Task S28_PreAcceptedUserId_is_ignored_on_a_replay()
    {
        var fx = CreatorFixture();
        var request = Request(fx.SeedType().Id) with { AttendeeUserIds = [Colleague] };
        var handler = fx.CreateHandler();
        await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        var replay = await handler.Handle(new CreateMeetingCommand(request, "corr", PreAcceptedUserId: Colleague), CancellationToken.None);

        Assert.Equal(200, replay.StatusCode);
        Assert.Equal(InvitationResponse.Pending, fx.Attendees.Items.Single(a => a.UserId == Colleague).InvitationResponse);
    }

    [Fact]
    public async Task Create_retried_with_the_SAME_request_returns_the_SAME_meeting_id_and_writes_no_second_row()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var handler = fx.CreateHandler();
        var request = Request(type.Id);

        var first = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);
        var second = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.True(first.IsSuccessful);
        Assert.True(second.IsSuccessful);
        Assert.Equal(first.Data!.Id, second.Data!.Id);
        Assert.Single(await fx.Meetings.ListAsync());
    }

    [Fact]
    public async Task Create_with_EndAt_not_after_StartAt_is_400_MEETING_END_BEFORE_START()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var handler = fx.CreateHandler();
        var request = Request(type.Id) with { EndAt = DateTimeOffset.UtcNow, StartAt = DateTimeOffset.UtcNow };

        var response = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.EndBeforeStart, response.ReasonCode);
    }

    [Fact]
    public async Task Create_against_a_type_that_does_not_exist_is_400_MEETING_TYPE_NOT_FOUND()
    {
        var fx = new Fixture();
        var handler = fx.CreateHandler();

        var response = await handler.Handle(new CreateMeetingCommand(Request(Guid.NewGuid()), "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.TypeNotFound, response.ReasonCode);
    }

    // ── AC3 — attendee eligibility, scope-EXEMPT ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_with_an_ineligible_attendee_silently_drops_that_id_and_still_creates_the_meeting()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var eligibleAttendee = Guid.NewGuid();
        fx.Mediator.EligibleUserIds.Add(eligibleAttendee);
        var ineligible = Guid.NewGuid();

        var handler = fx.CreateHandler();
        var request = Request(type.Id) with { AttendeeUserIds = [eligibleAttendee, ineligible] };

        var response = await handler.Handle(new CreateMeetingCommand(request, "corr"), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        var attendees = await fx.Attendees.ListByMeetingIdAsync(response.Data!.Id);
        // S5 — the organizer's own Accepted row (written at creation) plus the one eligible invitee; the
        // ineligible id never became a row at all.
        Assert.Equal(2, attendees.Count);
        Assert.Contains(attendees, a => a.UserId == eligibleAttendee && a.InvitationResponse == InvitationResponse.Pending);
        Assert.Contains(attendees, a => a.UserId == Organizer && a.InvitationResponse == InvitationResponse.Accepted);
    }

    [Fact]
    public async Task AddMeetingAttendees_reports_duplicate_and_ineligible_separately_and_still_adds_the_rest()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var alreadyThere = Guid.NewGuid();
        var eligibleNew = Guid.NewGuid();
        var ineligible = Guid.NewGuid();
        fx.Mediator.EligibleUserIds.Add(alreadyThere);
        fx.Mediator.EligibleUserIds.Add(eligibleNew);

        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = type.Id,
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(meeting);
        await fx.Attendees.CreateAsync(new MeetingAttendee { TenantId = Tenant, MeetingId = meeting.Id, UserId = alreadyThere });

        var handler = new AddMeetingAttendeesHandler(fx.WriteAccess, fx.Attendees, fx.TenantContext, fx.CurrentUser, fx.Mediator);
        var response = await handler.Handle(
            new AddMeetingAttendeesCommand(meeting.Id, new AddMeetingAttendeesRequest([alreadyThere, eligibleNew, ineligible]), "corr"),
            CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Single(response.Data!.Added);
        Assert.Equal(eligibleNew, response.Data.Added[0].UserId);
        Assert.Equal(2, response.Data.Skipped.Count);
        Assert.Contains(response.Data.Skipped, s => s.UserId == alreadyThere && s.ReasonCode == MeetingReasonCodes.AttendeeDuplicate);
        Assert.Contains(response.Data.Skipped, s => s.UserId == ineligible && s.ReasonCode == MeetingReasonCodes.AttendeeNotEligible);
    }

    // ── AC5 — cancelled/completed conflict, cancellation reason required ────────────────────────────────────

    [Fact]
    public async Task Cancel_without_a_reason_is_400_MEETING_CANCELLATION_REASON_REQUIRED()
    {
        var fx = new Fixture();
        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = Guid.NewGuid(),
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(meeting);

        var handler = fx.CancelHandler();
        var response = await handler.Handle(
            new CancelMeetingCommand(meeting.Id, new CancelMeetingRequest("", meeting.Version), "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.CancellationReasonRequired, response.ReasonCode);
    }

    [Fact]
    public async Task Updating_an_ALREADY_cancelled_meeting_is_409_MEETING_CANCELLED()
    {
        var fx = new Fixture();
        var type = fx.SeedType();
        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = type.Id,
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString(),
            Lifecycle = MeetingLifecycle.Cancelled
        };
        fx.Meetings.Seed(meeting);

        var handler = fx.UpdateHandler();
        var request = new UpdateMeetingRequest("Yeni", type.Id, meeting.StartAt, meeting.EndAt, null, null, meeting.Version);
        var response = await handler.Handle(new UpdateMeetingCommand(meeting.Id, request, "corr"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.Cancelled, response.ReasonCode);
    }

    // ── AC6 — reassign organizer ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ReassignOrganizer_to_an_eligible_user_keeps_the_previous_one_on_the_record()
    {
        var fx = new Fixture();
        var newOrganizer = Guid.NewGuid();
        fx.Mediator.EligibleUserIds.Add(newOrganizer);

        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = Guid.NewGuid(),
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(meeting);

        var handler = fx.ReassignHandler();
        var response = await handler.Handle(
            new ReassignMeetingOrganizerCommand(meeting.Id, new ReassignMeetingOrganizerRequest(newOrganizer, meeting.Version), "corr"),
            CancellationToken.None);

        Assert.True(response.IsSuccessful);
        var reread = await fx.Meetings.GetByIdAsync(meeting.Id);
        Assert.Equal(newOrganizer, reread!.OrganizerUserId);
        Assert.Equal(Organizer, reread.PreviousOrganizerUserId);

        // BL-387 — the new organizer's own "added to your calendar" mail, since the OLD organizer (fx.CurrentUser)
        // performed the reassignment, not the new organizer themselves.
        var call = Assert.Single(fx.InviteMailer.Calls);
        Assert.Equal("organizer-reassigned", call.Kind);
        Assert.Equal([newOrganizer], call.RecipientUserIds);
        Assert.Equal(Organizer, call.ActingUserId);
    }

    [Fact]
    public async Task ReassignOrganizer_to_the_ACTORS_OWN_user_id_still_asks_the_mailer_with_matching_recipient_and_actor()
    {
        var fx = new Fixture();
        fx.Mediator.EligibleUserIds.Add(Organizer);
        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = Guid.NewGuid(),
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Guid.NewGuid(), IdempotencyKey = Guid.NewGuid().ToString()
        };
        fx.Meetings.Seed(meeting);
        // S28 — the caller must be able to view the meeting to change it: an attendee of it, not its organizer.
        await fx.Attendees.CreateAsync(new MeetingAttendee { TenantId = Tenant, MeetingId = meeting.Id, UserId = Organizer });

        // S30 — and, not being its organizer, holds manage-all to reassign it.
        fx.Permissions = new FakeActorPermissionContext(MeetingPermissions.ManageAll);

        // fx.CurrentUser is Organizer, and Organizer reassigns the meeting to themselves.
        var response = await fx.ReassignHandler().Handle(
            new ReassignMeetingOrganizerCommand(meeting.Id, new ReassignMeetingOrganizerRequest(Organizer, meeting.Version), "corr"),
            CancellationToken.None);

        Assert.True(response.IsSuccessful);
        // The handler does not special-case self-reassignment — it always asks the mailer. What suppresses the
        // mail is the recipient equalling the actor, which is the MAILER's own actor-exclusion rule (proven
        // against the real MeetingInviteMailer by MeetingInviteMailerOrganizerVariantTests). Here we only prove
        // the handler hands over the two values that rule depends on, correctly and undisguised.
        var call = Assert.Single(fx.InviteMailer.Calls);
        Assert.Equal([Organizer], call.RecipientUserIds);
        Assert.Equal(Organizer, call.ActingUserId);
    }

    [Fact]
    public async Task ReassignOrganizer_on_a_cancelled_meeting_is_409_MEETING_CANCELLED()
    {
        var fx = new Fixture();
        var meeting = new Meeting
        {
            TenantId = Tenant, Title = "T", MeetingTypeId = Guid.NewGuid(),
            StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
            OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString(),
            Lifecycle = MeetingLifecycle.Cancelled
        };
        fx.Meetings.Seed(meeting);

        var handler = fx.ReassignHandler();
        var response = await handler.Handle(
            new ReassignMeetingOrganizerCommand(meeting.Id, new ReassignMeetingOrganizerRequest(Guid.NewGuid(), meeting.Version), "corr"),
            CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
        Assert.Equal(MeetingReasonCodes.Cancelled, response.ReasonCode);
        Assert.Empty(fx.InviteMailer.Calls);
    }
}
