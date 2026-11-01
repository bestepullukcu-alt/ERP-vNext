using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings.Commands;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Meetings.Services;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Meetings.Handlers.CommandHandlers;

// MOD-0357 S7 (K6) — continuation scheduling. Delegates meeting CREATION to the SAME CreateMeetingCommand path
// a Create-page meeting uses (no second creation path); this handler's own job is entirely the carry-forward of
// the source meeting's still-open, agenda-anchored linked tasks, plus the cross-meeting idempotency and
// cycle guards CreateMeetingCommand itself has no reason to know about.

public sealed class ScheduleFollowUpMeetingHandler
    : IRequestHandler<ScheduleFollowUpMeetingCommand, Response<ScheduleFollowUpMeetingResultDto>>
{
    private readonly IMeetingRepository _meetings;
    private readonly MeetingWriteAccess _writeAccess;
    private readonly IAgendaItemRepository _agendaItems;
    private readonly ITaskItemRepository _tasks;
    private readonly IRecordLinkService _links;
    private readonly ITenantContext _tenantContext;
    private readonly IMeetingIdempotencyKeyResolver _idempotency;
    private readonly ICurrentUserContext _currentUser;
    private readonly IMediator _mediator;

    public ScheduleFollowUpMeetingHandler(
        IMeetingRepository meetings,
        MeetingWriteAccess writeAccess,
        IAgendaItemRepository agendaItems,
        ITaskItemRepository tasks,
        IRecordLinkService links,
        ITenantContext tenantContext,
        IMeetingIdempotencyKeyResolver idempotency,
        ICurrentUserContext currentUser,
        IMediator mediator)
    {
        _meetings = meetings;
        _writeAccess = writeAccess;
        _agendaItems = agendaItems;
        _tasks = tasks;
        _links = links;
        _tenantContext = tenantContext;
        _idempotency = idempotency;
        _currentUser = currentUser;
        _mediator = mediator;
    }

    public async Task<Response<ScheduleFollowUpMeetingResultDto>> Handle(
        ScheduleFollowUpMeetingCommand command, CancellationToken ct)
    {
        var request = command.Request;
        var access = await _writeAccess.LoadAsync(command.SourceMeetingId, command.SystemOrigin, ct);
        var source = access.Meeting;
        if (source is null)
        {
            return Response<ScheduleFollowUpMeetingResultDto>.Fail(
                "This meeting could not be found.", 404, MeetingReasonCodes.FollowUpNotFound, command.CorrelationId);
        }

        // K11 — a resubmitted schedule-follow-up request (double-click, client retry) resolves to the SAME new
        // meeting it already made, never a second one. Anchored on a dedicated RecordLink the same way the S4
        // bridge anchors its own idempotency (AddLinkAsync's IdempotencyKey parameter) — the user-facing
        // cross-link display never reads this row, only Meeting.FollowUpOfMeetingId (GetMeetingByIdHandler).
        var idempotencyKey = _idempotency.ResolveForFollowUp(source.Id, _currentUser.UserId, request.IdempotencyKey);
        var existingLink = await _links.FindByIdempotencyKeyAsync(idempotencyKey, ct);
        if (existingLink is not null)
        {
            // S28-10 (review 06 F-35) — the link's target is loaded through the same view rule and acting identity as the
            // source. One the caller cannot view (or that no longer exists) answers with the fixed create-conflict body, and
            // nothing is read from its agenda. Visible: 200 with the id and count, whatever its lifecycle.
            var linkTarget = await _writeAccess.LoadAsync(existingLink.TargetRecordId, command.SystemOrigin, ct);
            if (!linkTarget.IsVisible)
            {
                return CreateConflict(command.CorrelationId);
            }

            var alreadyCarried = (await _agendaItems.ListByMeetingIdAsync(existingLink.TargetRecordId, ct))
                .Count(a => a.CarriedFromMeetingId == source.Id);
            return Response<ScheduleFollowUpMeetingResultDto>.Success(
                new ScheduleFollowUpMeetingResultDto(existingLink.TargetRecordId, alreadyCarried),
                200, command.CorrelationId);
        }

        var title = string.IsNullOrWhiteSpace(request.Title) ? $"{source.Title} (devam)" : request.Title!.Trim();

        // S28-10 — a party of the source (its organizer, or anyone with an attendee row, whatever their response) or the
        // sweep may schedule a follow-up they will not be on: the creator rule is switched off for them. A caller who is
        // no party keeps it (true), so the follow-up path cannot be used to create a meeting they could not view.
        var callerId = _currentUser.UserId;
        var callerIsSourceParty = source.OrganizerUserId == callerId || access.AttendeeUserIds.Contains(callerId);
        var requireCreatorCanView = command.SystemOrigin is null && !callerIsSourceParty;

        // S28-10 (owner answer Q25) — a party of the source who is not the new meeting's organizer is added to the new
        // meeting, `Accepted` (command-only PreAcceptedUserId). Nobody is added under the system-origin marker, and a
        // caller who reached the source only through read-all is no party and is not added. A caller who names themself
        // in the list gets exactly one row; `Accepted` only when they are a party.
        var newOrganizerId = request.OrganizerUserId ?? source.OrganizerUserId;
        var attendeeUserIds = request.AttendeeUserIds;
        Guid? preAcceptedUserId = null;
        if (command.SystemOrigin is null && callerIsSourceParty && callerId != Guid.Empty && callerId != newOrganizerId)
        {
            attendeeUserIds = (request.AttendeeUserIds ?? []).Append(callerId).Distinct().ToList();
            preAcceptedUserId = callerId;
        }

        var meetingRequest = new CreateMeetingRequest(
            Title: title,
            MeetingTypeId: request.MeetingTypeId ?? source.MeetingTypeId,
            StartAt: request.StartAt,
            EndAt: request.EndAt,
            Location: request.Location,
            OrganizerUserId: newOrganizerId,
            Description: request.Description,
            FollowUpOfMeetingId: source.Id,
            AttendeeUserIds: attendeeUserIds);

        var meetingResult = await _mediator.Send(
            new CreateMeetingCommand(
                meetingRequest, command.CorrelationId,
                SystemOrigin: command.SystemOrigin,
                RequireCreatorCanView: requireCreatorCanView,
                PreAcceptedUserId: preAcceptedUserId), ct);
        if (!meetingResult.IsSuccessful || meetingResult.Data is null)
        {
            return Response<ScheduleFollowUpMeetingResultDto>.Fail(
                meetingResult.Errors.Count > 0 ? meetingResult.Errors[0] : "The follow-up meeting could not be scheduled.",
                meetingResult.StatusCode, meetingResult.ReasonCode, command.CorrelationId);
        }

        var newMeetingId = meetingResult.Data.Id;

        // FollowUpOfMeetingId is otherwise write-once (set only at CreateMeetingRequest time, never via
        // UpdateMeetingRequest — measured, not assumed), so the only way a "cycle" can reach this handler is a
        // collision inside CreateMeetingCommand's OWN business-key idempotency (organizer+type+start+end+title
        // all matching an EXISTING meeting), which can hand back a meeting that already existed — including,
        // in a contrived case, the source meeting itself or one already in its own ancestry. Refused
        // defensively (K6: "no cycles"); nothing needs to be undone, since FindOrCreateAsync's replay path
        // never mutates the row it returns. It runs before the replay decision below (K-13).
        if (await CreatesCycleAsync(source.Id, newMeetingId, ct))
        {
            return Response<ScheduleFollowUpMeetingResultDto>.Fail(
                "A meeting cannot be scheduled as its own follow-up.", 400, MeetingReasonCodes.SelfFollowUp, command.CorrelationId);
        }

        // A meeting CreateMeetingCommand has newly written (201): carry first, write the follow-up link last.
        if (meetingResult.StatusCode == 201)
        {
            return await CarryAndLinkAsync(source, newMeetingId, idempotencyKey, 201, command.CorrelationId, ct);
        }

        // S28-10 (review 03 F-24) — a replay (200): CreateMeetingCommand returns it only to a caller who can view the
        // existing meeting. It is decided here, before anything is written, in this order.
        var existing = await _meetings.GetByIdAsync(newMeetingId, ct);

        // a. Not a follow-up of this source: the informative conflict, carrying only that meeting's id.
        if (existing is null || existing.FollowUpOfMeetingId != source.Id)
        {
            return Response<ScheduleFollowUpMeetingResultDto>.FailWithData(
                "A meeting with these details already exists and is not a follow-up of this meeting.",
                409, MeetingReasonCodes.FollowUpConflict,
                new ScheduleFollowUpMeetingResultDto(newMeetingId, null), command.CorrelationId);
        }

        // b. Its follow-up link already exists (another call wrote it, and the link is written last): complete, 200,
        //    whatever the lifecycle. Nothing is written.
        var sourceEndpoint = new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, source.Id);
        var targetEndpoint = new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, newMeetingId);
        if (await _links.FindLinkAsync(sourceEndpoint, targetEndpoint, RecordLinkTypes.FollowUp, ct) is not null)
        {
            var carriedLines = (await _agendaItems.ListByMeetingIdAsync(newMeetingId, ct))
                .Count(a => a.CarriedFromMeetingId == source.Id);
            return Response<ScheduleFollowUpMeetingResultDto>.Success(
                new ScheduleFollowUpMeetingResultDto(newMeetingId, carriedLines), 200, command.CorrelationId);
        }

        // c. Cancelled or completed: the lifecycle conflict every agenda write gives. Nothing is written.
        if (UpdateMeetingHandler.CheckEditable(existing, command.CorrelationId) is { } lifecycle)
        {
            return Response<ScheduleFollowUpMeetingResultDto>.Fail(
                lifecycle.Errors[0], lifecycle.StatusCode, lifecycle.ReasonCode, command.CorrelationId);
        }

        // d. Scheduled, no link yet: the completion — carry what is missing, then write the link.
        return await CarryAndLinkAsync(source, newMeetingId, idempotencyKey, 200, command.CorrelationId, ct);
    }

    private static Response<ScheduleFollowUpMeetingResultDto> CreateConflict(string correlationId)
        => Response<ScheduleFollowUpMeetingResultDto>.Fail(
            "A meeting with these details could not be created.", 409, MeetingReasonCodes.CreateConflict, correlationId);

    /// <summary>
    /// S28-10 (review 09 F-56) — carry first, link last. The follow-up link is the completion marker: a call cut off anywhere
    /// before it leaves no link, so its retry reaches the completion through the create replay and finishes the carry; a call
    /// that finds the link knows the carry is complete. A refused carried line (a simultaneous completion won the
    /// unique index) ends the call with 409 and no link, so a later retry completes it.
    /// </summary>
    private async Task<Response<ScheduleFollowUpMeetingResultDto>> CarryAndLinkAsync(
        Meeting source, Guid newMeetingId, string idempotencyKey, int successStatus, string correlationId, CancellationToken ct)
    {
        var carried = await CarryForwardOpenAgendaTasksAsync(source, newMeetingId, ct);
        if (carried is null)
        {
            return Response<ScheduleFollowUpMeetingResultDto>.Fail(
                "The meeting changed meanwhile; reload and retry.", 409, MeetingReasonCodes.ConcurrencyConflict, correlationId);
        }

        await _links.AddLinkAsync(
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, source.Id),
            new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, newMeetingId),
            RecordLinkTypes.FollowUp,
            idempotencyKey,
            ct: ct);

        return Response<ScheduleFollowUpMeetingResultDto>.Success(
            new ScheduleFollowUpMeetingResultDto(newMeetingId, carried.Value), successStatus, correlationId);
    }

    /// <summary>
    /// LIVE-MEASURED BUG, FIXED HERE: the first version of this check flagged EVERY ordinary fresh follow-up as
    /// a cycle, because <paramref name="resolvedMeetingId"/> always has <c>FollowUpOfMeetingId == sourceMeetingId</c>
    /// by construction (CreateMeetingCommand just wrote it) — reaching the source ONCE, as the immediate parent,
    /// is the expected shape, not a cycle. A genuine cycle is a REVISIT: some node reappears in the walk, which
    /// can only happen when <paramref name="resolvedMeetingId"/> is a pre-existing row (the business-key
    /// collision case — see this method's own caller) whose ancestry already loops.
    /// </summary>
    private async Task<bool> CreatesCycleAsync(Guid sourceMeetingId, Guid resolvedMeetingId, CancellationToken ct)
    {
        if (resolvedMeetingId == sourceMeetingId)
        {
            return true; // the collision landed exactly on the source meeting's own row.
        }

        var visited = new HashSet<Guid> { resolvedMeetingId };
        var currentId = resolvedMeetingId;
        while (true)
        {
            var current = await _meetings.GetByIdAsync(currentId, ct);
            if (current?.FollowUpOfMeetingId is not { } nextId)
            {
                return false;
            }

            if (!visited.Add(nextId))
            {
                return true; // this id was already seen earlier in the SAME walk — a genuine cycle.
            }

            currentId = nextId;
        }
    }

    /// <summary>
    /// K6 — "the previous meeting's still-open linked-task agenda lines", in original order, at the front of the
    /// new meeting's agenda. Two kinds carry: the agenda-ANCHORED links, in the order the previous meeting
    /// listed them, and then the tasks that meeting PRODUCED (bornFromMeeting — an action captured on the spot
    /// or born from a published decision), which have no agenda line of their own and get one created here.
    /// CT 2026-09-12: counting only the anchored ones dropped exactly the carry-forward a management review
    /// exists for — its own open actions. PREPARATION links stay out on purpose: that work fed INTO the
    /// meeting, it is not an action the meeting owes. A closed
    /// (Done/Cancelled) task is dropped; a dangling link (task deleted/cross-tenant) is silently dropped too,
    /// the same rule <c>GetLinkedTasksHandler</c> already applies for a far end that cannot be read.
    /// </summary>
    /// <returns>The number of lines carried from the source that the target now holds, or null when a line was
    /// refused by the carried-line unique index (another call carried it first).</returns>
    private async Task<int?> CarryForwardOpenAgendaTasksAsync(
        Meeting source, Guid newMeetingId, CancellationToken ct)
    {
        var sourceAgenda = (await _agendaItems.ListByMeetingIdAsync(source.Id, ct))
            .Where(a => a.RecordLinkId is not null)
            .OrderBy(a => a.SortOrder)
            .ToList();

        var sourceTaskLinks = (await _links.ListBySourceAsync([source.Id], ct))
            .Where(l => l.TargetModuleCode == RecordLinkModuleCodes.Tasks)
            .ToList();
        var sourceLinksById = sourceTaskLinks.ToDictionary(l => l.Id);

        var candidates = new List<(RecordLink Link, Guid TaskId)>();
        var taken = new HashSet<Guid>();
        foreach (var agenda in sourceAgenda)
        {
            if (sourceLinksById.TryGetValue(agenda.RecordLinkId!.Value, out var anchored)
                && taken.Add(anchored.TargetRecordId))
            {
                candidates.Add((anchored, anchored.TargetRecordId));
            }
        }

        foreach (var produced in sourceTaskLinks
                     .Where(l => l.LinkType == RecordLinkTypes.BornFromMeeting)
                     .OrderBy(l => l.CreatedAt))
        {
            if (taken.Add(produced.TargetRecordId))
            {
                candidates.Add((produced, produced.TargetRecordId));
            }
        }

        if (candidates.Count == 0)
        {
            return await CountCarriedLinesAsync(source.Id, newMeetingId, ct);
        }

        var tasksById = (await _tasks.ListByIdsAsync(candidates.Select(c => c.TaskId).Distinct().ToList(), ct))
            .ToDictionary(t => t.Id);

        var openTaskIds = candidates
            .Where(c => tasksById.TryGetValue(c.TaskId, out var task)
                        && task.Lifecycle != TaskLifecycle.Done
                        && task.Lifecycle != TaskLifecycle.Cancelled)
            .Select(c => c.TaskId)
            .ToList();

        // S28-10 — the line-level skip. A task that already has a carried line on the target (a cut-off first call wrote
        // it) is not written again. The agenda link per task is find-or-create, so its id is the key of that line.
        var targetLines = await _agendaItems.ListByMeetingIdAsync(newMeetingId, ct);
        var carriedLinkIds = targetLines
            .Where(a => a.CarriedFromMeetingId == source.Id && a.RecordLinkId is not null)
            .Select(a => a.RecordLinkId!.Value)
            .ToHashSet();

        /*
         * FIX4 (item 1) — THE CARRIED LINE NEVER HOLDS THE TITLE. An agenda line is stored ONCE and read by every reader
         * of the new meeting, so any title written here would reach people the task's read rule refuses (FIX3 copied it
         * when the SCHEDULER could read the task — and then showed it to everybody else). The line holds a neutral code
         * (MeetingAgendaCodes.CarriedOpenAction) and its RecordLink; the screen names the task from the linked-task list,
         * which the server answers per READER through the read rule (a placeholder where the rule says no).
         */
        // SortOrder: a new follow-up starts at 0 as before; a carry that resumes appends after the highest line the meeting
        // already holds, so a resumed carry never reorders or collides with the lines the first call wrote.
        var sortOrder = targetLines.Count == 0 ? 0 : targetLines.Max(a => a.SortOrder) + 1;
        foreach (var taskId in openTaskIds)
        {
            var newLink = await _links.AddLinkAsync(
                new RecordLinkEndpoint(RecordLinkModuleCodes.Meetings, newMeetingId),
                new RecordLinkEndpoint(RecordLinkModuleCodes.Tasks, taskId),
                RecordLinkTypes.Agenda,
                ct: ct);

            if (carriedLinkIds.Contains(newLink.Id))
            {
                continue;
            }

            var line = await _agendaItems.TryCreateAsync(new AgendaItem
            {
                TenantId = _tenantContext.TenantId,
                MeetingId = newMeetingId,
                Text = MeetingAgendaCodes.CarriedOpenAction,
                SortOrder = sortOrder++,
                RecordLinkId = newLink.Id,
                CarriedFromMeetingId = source.Id,
                CreatedBy = _currentUser.ActorName
            }, ct);

            if (line is null)
            {
                return null;
            }
        }

        return await CountCarriedLinesAsync(source.Id, newMeetingId, ct);
    }

    private async Task<int> CountCarriedLinesAsync(Guid sourceMeetingId, Guid targetMeetingId, CancellationToken ct)
        => (await _agendaItems.ListByMeetingIdAsync(targetMeetingId, ct)).Count(a => a.CarriedFromMeetingId == sourceMeetingId);
}
