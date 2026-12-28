using Diten.Platform.Application.Features.Meetings;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Domain.Entities.Meetings;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-1, S28-4, S28-5 — <see cref="MeetingWriteAccess"/>: the write-side view rule over the in-memory
/// doubles. It answers "visible" (with the loaded meeting and its attendee ids) or "not visible"; it builds no
/// response. Under a <see cref="MeetingSystemOrigin"/> the acting identity decides and <c>read-all</c> is never asked.
/// </summary>
public sealed class MeetingWriteAccessTests
{
    private static readonly Guid Tenant = TaskTestData.Tenant;
    private static readonly Guid Organizer = Guid.Parse("a0000000-0000-0000-0000-000000000001");
    private static readonly Guid Attendee = Guid.Parse("a0000000-0000-0000-0000-000000000002");
    private static readonly Guid Stranger = Guid.Parse("a0000000-0000-0000-0000-000000000003");

    private sealed class Fixture
    {
        public FakeMeetingRepository Meetings { get; } = new() { Tenant = Tenant };
        public FakeMeetingAttendeeRepository Attendees { get; } = new() { Tenant = Tenant };
        public Meeting Meeting { get; }

        public Fixture()
        {
            Meeting = new Meeting
            {
                TenantId = Tenant, Title = "T", MeetingTypeId = Guid.NewGuid(),
                StartAt = DateTimeOffset.UtcNow, EndAt = DateTimeOffset.UtcNow.AddHours(1),
                OrganizerUserId = Organizer, IdempotencyKey = Guid.NewGuid().ToString()
            };
            Meetings.Seed(Meeting);
            Attendees.CreateAsync(new MeetingAttendee { TenantId = Tenant, MeetingId = Meeting.Id, UserId = Attendee })
                .GetAwaiter().GetResult();
        }

        public MeetingWriteAccess For(Guid caller, FakeActorPermissionContext? permissions = null)
            => TestWriteAccess.For(Meetings, Attendees, new FakeCurrentUserContext(caller), permissions);
    }

    [Fact]
    public async Task The_organizer_can_view()
    {
        var fx = new Fixture();

        var access = await fx.For(Organizer).LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.True(access.IsVisible);
        Assert.Equal(fx.Meeting.Id, access.Meeting!.Id);
        Assert.Contains(Attendee, access.AttendeeUserIds);
    }

    [Fact]
    public async Task An_attendee_can_view()
    {
        var fx = new Fixture();

        var access = await fx.For(Attendee).LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.True(access.IsVisible);
    }

    [Fact]
    public async Task A_read_all_holder_can_view_without_being_a_party()
    {
        var fx = new Fixture();

        var access = await fx.For(Stranger, new FakeActorPermissionContext(MeetingPermissions.ReadAll))
            .LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.True(access.IsVisible);
    }

    [Fact]
    public async Task A_platform_actor_can_view_without_being_a_party()
    {
        var fx = new Fixture();

        var access = await fx.For(Stranger, new FakeActorPermissionContext { IsPlatformActor = true })
            .LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.True(access.IsVisible);
    }

    [Fact]
    public async Task An_unrelated_caller_who_only_holds_a_write_key_cannot_view()
    {
        var fx = new Fixture();

        var access = await fx.For(Stranger, new FakeActorPermissionContext(MeetingPermissions.Update))
            .LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.False(access.IsVisible);
        Assert.Null(access.Meeting);
        Assert.Empty(access.AttendeeUserIds);
    }

    [Fact]
    public async Task An_id_that_does_not_exist_is_not_visible()
    {
        var fx = new Fixture();

        var access = await fx.For(Organizer).LoadAsync(Guid.NewGuid(), null, CancellationToken.None);

        Assert.False(access.IsVisible);
    }

    [Fact]
    public async Task Under_a_system_origin_the_acting_identity_decides_when_it_is_the_organizer()
    {
        var fx = new Fixture();

        // The signed-in user is empty (a job); the marker names the organizer.
        var access = await fx.For(Guid.Empty)
            .LoadAsync(fx.Meeting.Id, new MeetingSystemOrigin(Organizer), CancellationToken.None);

        Assert.True(access.IsVisible);
    }

    [Fact]
    public async Task Under_a_system_origin_the_acting_identity_decides_when_it_is_an_attendee()
    {
        var fx = new Fixture();

        var access = await fx.For(Guid.Empty)
            .LoadAsync(fx.Meeting.Id, new MeetingSystemOrigin(Attendee), CancellationToken.None);

        Assert.True(access.IsVisible);
    }

    [Fact]
    public async Task Under_a_system_origin_read_all_is_never_asked_so_an_unrelated_acting_identity_is_not_visible()
    {
        var fx = new Fixture();
        var everything = new FakeActorPermissionContext(MeetingPermissions.ReadAll) { IsPlatformActor = true };

        var access = await fx.For(Organizer, everything)
            .LoadAsync(fx.Meeting.Id, new MeetingSystemOrigin(Stranger), CancellationToken.None);

        // Neither the signed-in organizer, nor read-all, nor the platform-actor flag counts under the marker.
        Assert.False(access.IsVisible);
    }

    [Fact]
    public async Task An_empty_user_id_without_a_marker_is_just_a_caller_with_no_relationship()
    {
        var fx = new Fixture();

        var access = await fx.For(Guid.Empty).LoadAsync(fx.Meeting.Id, null, CancellationToken.None);

        Assert.False(access.IsVisible);
    }
}
