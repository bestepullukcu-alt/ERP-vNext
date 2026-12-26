using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.Meetings.Services;

/// <summary>
/// MOD-0357 S28-1 — the one write-side visibility check. A write handler calls <see cref="LoadAsync"/> right after
/// it would have loaded the meeting; a meeting the caller cannot view (or that does not exist, is deleted, or
/// belongs to another tenant) answers "not visible", and the handler returns its OWN not-found body. This type
/// builds no response, so no shared body can tell "hidden" from "missing".
/// <see cref="MeetingEligibility.CanView"/> stays the only copy of the rule.
/// </summary>
public sealed class MeetingWriteAccess
{
    private readonly IMeetingRepository _meetings;
    private readonly IMeetingAttendeeRepository _attendees;
    private readonly ICurrentUserContext _currentUser;
    private readonly IActorPermissionContext _permissions;

    public MeetingWriteAccess(
        IMeetingRepository meetings,
        IMeetingAttendeeRepository attendees,
        ICurrentUserContext currentUser,
        IActorPermissionContext permissions)
    {
        _meetings = meetings;
        _attendees = attendees;
        _currentUser = currentUser;
        _permissions = permissions;
    }

    /// <summary>The answer: either "visible" (the loaded meeting and its attendee user ids, read once so a later
    /// party rule needs no second query) or "not visible".</summary>
    public sealed class Access
    {
        private Access(Meeting? meeting, IReadOnlySet<Guid> attendeeUserIds)
        {
            Meeting = meeting;
            AttendeeUserIds = attendeeUserIds;
        }

        public Meeting? Meeting { get; }

        public IReadOnlySet<Guid> AttendeeUserIds { get; }

        [System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Meeting))]
        public bool IsVisible => Meeting is not null;

        internal static Access Hidden { get; } = new(null, new HashSet<Guid>());

        internal static Access Visible(Meeting meeting, IReadOnlySet<Guid> attendeeUserIds) => new(meeting, attendeeUserIds);
    }

    /// <summary>The one sentence of the manage refusal (403 <see cref="MeetingReasonCodes.ManageNotAllowed"/>).</summary>
    public const string ManageRefusedText = "Only the organizer or an authorized manager can change this meeting.";

    /// <summary>
    /// MOD-0357 S30 — "manages this meeting": its organizer, a platform actor (counted here as it is counted a
    /// <c>read-all</c> holder) or a holder of <c>manage-all</c>. The only copy of the rule. It grants no visibility: a
    /// write handler asks it only after <see cref="LoadAsync"/>, and the <c>update</c> key stays on the endpoint's
    /// <c>[HasPermission]</c>.
    /// </summary>
    public static bool Manages(Meeting meeting, Guid callerUserId, IActorPermissionContext permissions)
        => meeting.OrganizerUserId == callerUserId
           || permissions.IsPlatformActor
           || permissions.Has(MeetingPermissions.ManageAll);

    /// <summary>What <c>GET /{id}</c> answers as <c>canManage</c>: manages AND holds <c>update</c>. The meeting's state is
    /// not part of it.</summary>
    public static bool CanManage(Meeting meeting, Guid callerUserId, IActorPermissionContext permissions)
        => Manages(meeting, callerUserId, permissions)
           && (permissions.IsPlatformActor || permissions.Has(MeetingPermissions.Update));

    /// <summary><see cref="Manages"/> asked about the current caller.</summary>
    public bool CallerManages(Meeting meeting) => Manages(meeting, _currentUser.UserId, _permissions);

    /// <summary>
    /// S28-10 creator rule — the same view rule, asked of a meeting that is about to be created. The caller is the
    /// marker's acting identity when a marker is given (and <c>read-all</c> is then never asked), otherwise the
    /// current user with <c>IsPlatformActor || read-all</c>.
    /// </summary>
    public bool CanViewCandidate(Meeting candidate, IReadOnlySet<Guid> attendeeUserIds, MeetingSystemOrigin? systemOrigin)
    {
        var callerUserId = systemOrigin is null ? _currentUser.UserId : systemOrigin.ActingUserId;
        var hasReadAll = systemOrigin is null
            && (_permissions.IsPlatformActor || _permissions.Has(MeetingPermissions.ReadAll));
        return MeetingEligibility.CanView(candidate, callerUserId, hasReadAll, attendeeUserIds);
    }

    /// <summary>
    /// Loads the meeting and applies the view rule. Under a <see cref="MeetingSystemOrigin"/> the rule uses the
    /// marker's acting identity and <c>read-all</c> is never asked (S28-4); otherwise the caller's identity, with
    /// <c>IsPlatformActor || read-all</c> as in the read handlers (S28-5).
    /// </summary>
    public async Task<Access> LoadAsync(Guid meetingId, MeetingSystemOrigin? systemOrigin, CancellationToken ct)
    {
        var meeting = await _meetings.GetByIdAsync(meetingId, ct);
        if (meeting is null)
        {
            return Access.Hidden;
        }

        var attendeeUserIds = (await _attendees.ListByMeetingIdAsync(meetingId, ct))
            .Select(a => a.UserId)
            .ToHashSet();

        var callerUserId = systemOrigin is null ? _currentUser.UserId : systemOrigin.ActingUserId;
        var hasReadAll = systemOrigin is null
            && (_permissions.IsPlatformActor || _permissions.Has(MeetingPermissions.ReadAll));

        return MeetingEligibility.CanView(meeting, callerUserId, hasReadAll, attendeeUserIds)
            ? Access.Visible(meeting, attendeeUserIds)
            : Access.Hidden;
    }
}
