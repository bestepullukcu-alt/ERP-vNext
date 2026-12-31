using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.Meetings.RecordLinks;

/// <summary>
/// MOD-0357 S2 — resolves a <c>RecordLink</c>'s "meetings"-side id into a title/link, the twin of
/// <see cref="TaskRelatedRecordResolver"/>. The deep link is <c>/Meetings/Details/{id}</c> — S3's own route
/// (pack §9), fixed as a constant here even though S3 has not built the screen yet: the WP's own NE #5 names
/// this exact route.
///
/// <para><b>S28-7 (owner answer Q24 = drop).</b> A meeting the caller cannot view (<see cref="MeetingEligibility.CanView"/>:
/// organizer, attendee, or <c>read-all</c>) is not in the answer at all — neither its title nor its route — so a caller
/// who reads a task (the Task Center's related records) never learns the title of a meeting they are not part of.
/// The attendees of all the meetings are read in ONE batch. This class reads many meetings at once, so it does not use
/// <c>MeetingWriteAccess</c> (a single-meeting loader); it applies the same predicate, with the same
/// <c>read-all</c> rule as S28-5 (<c>IsPlatformActor || read-all</c>).</para>
/// </summary>
public sealed class MeetingRelatedRecordResolver : IRelatedRecordResolver
{
    private readonly IMeetingRepository _meetings;
    private readonly IMeetingAttendeeRepository _attendees;
    private readonly ICurrentUserContext _currentUser;
    private readonly IActorPermissionContext _permissions;

    public MeetingRelatedRecordResolver(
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

    public string ModuleCode => RecordLinkModuleCodes.Meetings;

    public async Task<IReadOnlyDictionary<Guid, RelatedRecordSummary>> ResolveAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct = default)
    {
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, RelatedRecordSummary>();
        }

        var meetings = await _meetings.ListByIdsAsync(ids, ct);
        if (meetings.Count == 0)
        {
            return new Dictionary<Guid, RelatedRecordSummary>();
        }

        var attendeesByMeeting = (await _attendees.ListByMeetingIdsAsync(meetings.Select(m => m.Id).ToList(), ct))
            .GroupBy(a => a.MeetingId)
            .ToDictionary(g => g.Key, g => g.Select(a => a.UserId).ToHashSet());

        var callerId = _currentUser.UserId;
        var hasReadAll = _permissions.IsPlatformActor || _permissions.Has(MeetingPermissions.ReadAll);

        return meetings
            .Where(meeting => MeetingEligibility.CanView(
                meeting, callerId, hasReadAll, attendeesByMeeting.GetValueOrDefault(meeting.Id, [])))
            .ToDictionary(
                meeting => meeting.Id,
                meeting => new RelatedRecordSummary(meeting.Title, $"/Meetings/Details/{meeting.Id}"));
    }
}
