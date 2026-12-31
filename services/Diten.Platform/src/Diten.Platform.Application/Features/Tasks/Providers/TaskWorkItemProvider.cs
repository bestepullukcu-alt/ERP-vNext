using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Meetings.RecordLinks;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Features.WorkAggregation;
using Diten.Platform.Application.Features.WorkAggregation.Providers;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.Tasks.Providers;

/// <summary>
/// MOD-0024 — the SECOND Task Center provider (pack §12 K10). It plugs into the WC-1 <see cref="IWorkItemProvider"/>
/// seam alongside the MOD-0023 approval provider; WC-1's own code is untouched (only a DI line is added), which is
/// exactly what that seam exists for.
///
/// <para>READ-ONLY. The projection is derived from <see cref="ITaskLifecycleService"/> and
/// <see cref="ITaskAssignmentResolver"/> so the API and the Task Center can never disagree, and every emitted item
/// satisfies the executable contract (<c>fixture-contract.js</c> <c>validateWorkItem</c>).</para>
/// </summary>
public sealed class TaskWorkItemProvider : IWorkItemProvider
{
    // Must equal the module manifest's ModuleCode ("tasks") and the permission namespace (platform.tasks.*):
    // the Task Center resolves a work item's owning module by this code, so a provider-only alias like
    // "task-engine" leaves the item with no module the shell can name.
    private const string TaskProviderCode = WorkItemContract.ProviderCodeTasks;
    private const string NativeStatusKeyPrefix = "WorkAggregation_TaskStatus_";
    private const string ActionAcceptKey = "WorkAggregation_Action_Accept";
    private const string ActionClaimKey = "WorkAggregation_Action_Claim";
    private const string ActionStartKey = "WorkAggregation_Action_Start";
    private const string ActionCompleteKey = "WorkAggregation_Action_Complete";
    private const string ActionPlanKey = "WorkAggregation_Action_Plan";
    private const string ActionReleaseKey = "WorkAggregation_Action_Release";
    private const string ActionCancelKey = "WorkAggregation_Action_Cancel";
    /// <summary>
    /// Label for resuming a task that was parked in <see cref="TaskLifecycle.Waiting"/>. It is a LABEL only — the
    /// action code stays <c>start</c>, because the client turns the code straight into the endpoint segment
    /// (<c>POST /api/v1/tasks/{id}/{code}</c>) and no <c>resume</c> endpoint exists or is needed.
    /// </summary>
    private const string ActionResumeKey = "WorkAggregation_Action_Resume";
    /// <summary>Label for parking a task in Waiting. Code and endpoint are both <c>inquire</c>.</summary>
    private const string ActionInquireKey = "WorkAggregation_Action_Inquire";

    /// <summary>
    /// BL-439 — the one act the person a waiting task is asking can take on it: answer. Code and endpoint are both
    /// <c>answer</c>.
    /// </summary>
    private const string ActionAnswerKey = "WorkAggregation_Action_Answer";

    /// <summary>BL-439 — the question item's title, "Soru · {title}": the task's own title inside a translated frame.</summary>
    private const string InquiryTitleKey = "WorkAggregation_Title_Inquiry";

    /// <summary>Faz 3b — hand finished work to a reviewer. The code doubles as the URL segment.</summary>
    private const string ActionSubmitReviewKey = "WorkAggregation_Action_SubmitReview";

    /// <summary>Heading for values whose definition declares no section, or cannot be read at all.</summary>
    private const string SectionUnfiledKey = "WorkAggregation_BusinessContext_Unfiled";

    /// <summary>Label for a value whose definition has vanished — never its raw code.</summary>
    private const string FieldUnknownKey = "WorkAggregation_BusinessContext_UnknownField";
    /// <summary>Give assigned work back to whoever asked for it. Code and endpoint are both <c>return</c>.</summary>
    private const string ActionReturnKey = "WorkAggregation_Action_Return";
    /// <summary>Hand work to a different person. Code and endpoint are both <c>reassign</c>.</summary>
    private const string ActionReassignKey = "WorkAggregation_Action_Reassign";
    // BL-509 — the request's own acts. The sentences behind these keys arrive with the screen slice (D3).
    private const string ActionDeclineKey = "WorkAggregation_Action_Decline";
    private const string ActionWithdrawKey = "WorkAggregation_Action_Withdraw";
    private const string ActionOfferKey = "WorkAggregation_Action_Offer";
    private const string ActionScheduleReviewMeetingKey = "WorkAggregation_Action_ScheduleReviewMeeting";
    // MOD-0280-FU01 T2b (pack §19.2) — the holder's own timer on an InProgress task.
    private const string ActionStartTimerKey = "WorkAggregation_Action_StartTimer";
    private const string ActionStopTimerKey = "WorkAggregation_Action_StopTimer";
    private const string DisabledPermissionKey = "WorkAggregation_ActionDisabled_PermissionDenied";
    private const string DisabledApprovalKey = "WorkAggregation_ActionDisabled_ApprovalPending";
    private const string DisabledChecklistKey = "WorkAggregation_ActionDisabled_ChecklistIncomplete";

    /// <summary>
    /// The task itself forbids delegation (<c>DelegationAllowed = false</c>). The SAME key shape as its five
    /// siblings above — a reason a reader can act on, not a new vocabulary.
    /// </summary>
    private const string DisabledDelegationKey = "WorkAggregation_ActionDisabled_DelegationNotAllowed";
    /// <summary>An unfinished predecessor. The BLOCKER carries which task and which edge; this is the button's own reason.</summary>
    private const string DisabledDependencyKey = "WorkAggregation_ActionDisabled_DependencyBlocked";
    /// <summary>An open subtask. Same shape as above: the blocker names which child, this is the button's reason.</summary>
    private const string DisabledSubtaskKey = "WorkAggregation_ActionDisabled_SubtaskBlocked";
    /// <summary>BL-379 — scheduleReviewMeeting offered (to this task's own owner/requester) when a review
    /// meeting is already linked.</summary>
    private const string DisabledReviewMeetingAlreadyScheduledKey = "WorkAggregation_ActionDisabled_ReviewMeetingAlreadyScheduled";
    /// <summary>MOD-0357 S9 (owner, 2026-09-13) — the DECISION actions submitReview/complete offered DISABLED while
    /// the task's type requires a review meeting and no non-cancelled linked meeting has published minutes yet.
    /// Never on start/resume: holding the meeting is part of the work (CT fix-up F1).</summary>
    private const string DisabledReviewMeetingRequiredKey = "WorkAggregation_ActionDisabled_ReviewMeetingRequired";
    // `complete` needs its OWN wording: "waiting for approval, cannot be started" is wrong on a task already
    // in progress, and the server refuses Done for the same reason it refuses InProgress.
    private const string DisabledApprovalCompleteKey = "WorkAggregation_ActionDisabled_ApprovalPendingComplete";

    /// <summary>Faz 3b — the work is with a reviewer, so completion is not the holder's to press yet.</summary>
    private const string DisabledReviewCompleteKey = "WorkAggregation_ActionDisabled_ReviewPending";
    // An approval that never STARTED is a different fact from one that is running, and the user can act on it
    // (retry the save) instead of waiting for an approver who was never asked.
    private const string DisabledApprovalStartFailedKey = "WorkAggregation_ApprovalError_StartFailed";

    private const string GateNotRequired = "notRequired";
    private const string GateRequired = "required";
    private const string GatePending = "pending";
    private const string GateApproved = "approved";
    private const string GateRejected = "rejected";

    private readonly ITaskItemRepository _tasks;
    private readonly ITaskSeatDirectory _seats;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ITaskAssignmentResolver _assignmentResolver;
    private readonly IUserDisplayNameResolver _displayNames;
    private readonly IChecklistRunRepository _checklistRuns;
    private readonly ITaskApprovalService _approvals;
    private readonly ITaskDependencyRepository _dependencies;
    private readonly ITaskCommentRepository _comments;

    /// <summary>
    /// WC-1 — the lifecycle event log. REQUIRED, not optional like the team resolver: an absent team resolver can
    /// only narrow a scope, while an absent history would publish a feed that looks complete and is not.
    /// </summary>
    private readonly ITaskTransitionRepository _transitions;

    /// <summary>
    /// WC-1 — the READER'S OWN overlay (notes + snooze). Read for <c>actor.UserId</c> and nobody else: this is the
    /// one container here whose contents differ per viewer, so the user id is part of the query rather than a
    /// filter applied afterwards. There is no code path in this class that can assemble another person's overlay.
    /// </summary>
    private readonly ITaskPersonalOverlayRepository _personalOverlays;

    /// <summary>Who is watching each task. Visibility only — a watcher never earns an action (pack §12 K3).</summary>
    private readonly ITaskWatcherRepository _watchers;

    /*
     * BL-024 Phase 2 — the caller's permissions, for FIELD-level questions.
     *
     * ⚠ NOT `WorkItemActor.GrantedPermissions`, and the difference is a trap worth naming. That set is built by
     * the controller from `RequiredActionPermissions()` — a FIXED, compile-time list of the action keys the
     * providers declare. A field's permission key is DATA a tenant administrator typed onto a definition, so it
     * is never in that set, and `actor.Has(fieldKey)` would answer FALSE for somebody who genuinely holds it.
     * That failure is silent and it points the wrong way: fields would vanish for the very people entitled to
     * them, and no error would say so.
     */
    /// <summary>
    /// The task-type catalogue (DCP-005 slice 1), read once per page and never per item.
    /// </summary>
    private readonly ITaskTypeRepository _taskTypes;

    private readonly IActorPermissionContext _permissions;
    private readonly IPositionRepository _positions;
    private readonly IOrganizationUnitRepository _organizationUnits;

    /// <summary>MOD-0024 Slice ATT-1 — optional; see the constructor parameter's own doc comment.</summary>
    private readonly ITaskAttachmentRepository? _attachments;

    public TaskWorkItemProvider(
        ITaskItemRepository tasks,
        ITaskSeatDirectory seats,
        ITaskLifecycleService lifecycle,
        ITaskAssignmentResolver assignmentResolver,
        IUserDisplayNameResolver displayNames,
        IChecklistRunRepository checklistRuns,
        ITaskApprovalService approvals,
        ITaskDependencyRepository dependencies,
        ITaskCommentRepository comments,
        ITaskTransitionRepository transitions,
        ITaskPersonalOverlayRepository personalOverlays,
        ITaskWatcherRepository watchers,
        IActorPermissionContext permissions,
        IPositionRepository positions,
        IOrganizationUnitRepository organizationUnits,
        IWorkItemSlaCalculator sla,
        ITaskFieldDefinitionRepository fieldDefinitions,
        ITaskTypeRepository taskTypes,
        /*
         * BL-023 — resolves "my team" for the Ekibim scope. OPTIONAL on purpose: a caller that never asks for
         * that scope (every caller before this change, and every test that pins Self behaviour) is unaffected,
         * and an absent resolver can only ever narrow the answer to Self — it can never widen one.
         */
        ITaskTeamResolver? teamResolver = null,
        /*
         * MOD-0357 S1 — the batched read behind `relatedRecords`. OPTIONAL for the same reason `teamResolver`
         * is: every existing caller (every test in this suite predates MOD-0357) is unaffected, and an absent
         * service can only ever narrow the projection to "no related records" — it can never widen one or
         * change what any action does.
         */
        IRecordLinkService? recordLinks = null,
        IRelatedRecordResolverRegistry? relatedRecordResolvers = null,
        /*
         * MOD-0024 Slice ATT-1 — OPTIONAL for the same reason teamResolver/recordLinks are: every existing
         * caller (every test in this suite predates ATT-1) is unaffected, and an absent repository can only
         * ever narrow the projection to "no attachments, zero evidence counts" — it can never widen one.
         */
        ITaskAttachmentRepository? attachments = null,
        ILogger<TaskWorkItemProvider>? logger = null,
        IMeetingRepository? meetingRepository = null,
        /*
         * MOD-0357 S9 (owner, 2026-09-13) — the shared review-meeting gate, the SAME reader
         * TransitionTaskItemHandler re-checks against. OPTIONAL for the same reason every other MOD-0357 seam
         * on this constructor is: every existing test predates S9, and an absent reader can only ever resolve
         * every task's gate to "not unlocked" — which changes nothing for a type that is not Required.
         */
        IReviewMeetingGateReader? reviewMeetingGate = null,
        /*
         * MOD-0280-FU01 D7 / §5.1 item 2 — where a task's spent time comes from (TaskItem.SpentHours has no writer).
         * OPTIONAL for the same reason every seam above is: an absent source means "no approved time", a zero — never
         * the entity's field. The time-tracking switch (§5.1 item 3) rides with it; absent means off.
         */
        ITaskSpentTimeSource? spentTime = null,
        TaskTimeTrackingOptions? timeTracking = null,
        /*
         * MOD-0280-FU01 T2b — is the reader's timer switched on (D12, per legal entity)? OPTIONAL like every seam above:
         * absent means "off", so startTimer/stopTimer are never offered — it can only narrow the projection.
         */
        TimeEntry.ITimeEntryTimerAvailability? timerAvailability = null)
    {
        _spentTime = spentTime;
        _timerAvailability = timerAvailability;
        _timeTracking = timeTracking;
        _attachments = attachments;
        _recordLinks = recordLinks;
        _relatedRecordResolvers = relatedRecordResolvers;
        _logger = logger;
        _meetings = meetingRepository;
        _reviewMeetingGate = reviewMeetingGate;
        _teamResolver = teamResolver;
        _sla = sla;
        _fieldDefinitions = fieldDefinitions;
        _positions = positions;
        _organizationUnits = organizationUnits;
        _dependencies = dependencies;
        _comments = comments;
        _transitions = transitions;
        _personalOverlays = personalOverlays;
        _watchers = watchers;
        _taskTypes = taskTypes;
        _permissions = permissions;
        _tasks = tasks;
        _seats = seats;
        _lifecycle = lifecycle;
        _assignmentResolver = assignmentResolver;
        _displayNames = displayNames;
        _checklistRuns = checklistRuns;
        _approvals = approvals;
    }

    /// <summary>
    /// WC-2 — the SLA decision, made here rather than in the browser. Injected rather than called statically so
    /// the working-time seam behind it can be swapped, which is the entire point of the slice.
    /// </summary>
    private readonly IWorkItemSlaCalculator _sla;

    /// <summary>BL-023 — the descent that answers "whose work is my team's". Null ⇒ only the Self scope is served.</summary>
    private readonly ITaskTeamResolver? _teamResolver;

    /// <summary>MOD-0357 S1 — the one bridge's read side. Null ⇒ `relatedRecords` is never declared (see
    /// <see cref="ResolveCapabilities"/>).</summary>
    private readonly IRecordLinkService? _recordLinks;

    /// <summary>Turns a link's far-side id into a title/link, per module code. Null ⇒ same as above.</summary>
    private readonly IRelatedRecordResolverRegistry? _relatedRecordResolvers;

    /// <summary>Optional — a missing logger only means the "no resolver for this module code" warning (AC5)
    /// is not written anywhere; it never changes what is projected.</summary>
    private readonly ILogger<TaskWorkItemProvider>? _logger;

    /// <summary>MOD-0357 S4 — reads the linked meeting's <c>StartAt</c> for <c>reviewMeetingPolicy.scheduledAt</c>.
    /// Null ⇒ <c>scheduledAt</c> is simply omitted (the policy's <c>requirement</c>/<c>meetingId</c> still
    /// project from <see cref="_recordLinks"/> alone); every existing test predates this and passes neither.</summary>
    private readonly IMeetingRepository? _meetings;

    /// <summary>MOD-0280-FU01 D7 — the approved (and submitted) minutes per task. Null ⇒ no task has spent time.</summary>
    private readonly ITaskSpentTimeSource? _spentTime;

    /// <summary>MOD-0280-FU01 §5.1 item 3 — whether <c>timeTracking</c> is declared (off until T2's card ships).</summary>
    private readonly TaskTimeTrackingOptions? _timeTracking;

    private bool DeclaresTimeTracking => _spentTime is not null && _timeTracking?.DeclareTimeTracking == true;

    /// <summary>MOD-0280-FU01 T2b — the reader's timer switch. Null ⇒ off (no timer actions).</summary>
    private readonly TimeEntry.ITimeEntryTimerAvailability? _timerAvailability;

    /// <summary>MOD-0357 S9 — the shared review-meeting gate (see the constructor parameter's own doc comment).
    /// Null ⇒ every task's gate resolves to "not unlocked" (fail-closed), which only bites a Required type.</summary>
    private readonly IReviewMeetingGateReader? _reviewMeetingGate;

    /// <summary>
    /// The configurable-field catalogue (Phase 5). Read ONCE per page — a stored value carries only its code, so
    /// its section, order, label and type all come from here, and a per-item lookup would be an N+1 across every
    /// row that has any configurable value at all.
    /// </summary>
    private readonly ITaskFieldDefinitionRepository _fieldDefinitions;

    public string ProviderCode => TaskProviderCode;

    public string ProviderContractVersion => "1.0";

    /// <summary>
    /// The permissions BuildActions consults. Omitting one here makes its action unconditionally
    /// PERMISSION_DENIED, so this list and the actor.Has(...) calls must stay in step — TaskWorkItemProviderTests
    /// asserts exactly that.
    /// </summary>
    public IReadOnlyCollection<string> RequiredActionPermissions { get; } =
    [
        TaskPermissions.Update,     // accept + start + resume + inquire + return
        TaskPermissions.Claim,      // claim a pooled task
        TaskPermissions.Complete,   // complete
        TaskPermissions.Cancel,     // cancel
        TaskPermissions.Delete,     // administrative authority to cancel someone else's task
        TaskPermissions.Assign,     // reassign — moving work onto another person IS assigning it
        TaskPermissions.Read,       // answer (BL-439) — the addressee needs no key beyond reading the task
        TaskPermissions.RequestsCreate, // offer (BL-509) — addressing a request to somebody else
        TimeEntry.TimeEntryPermissions.TimesheetsUpdate  // startTimer / stopTimer (MOD-0280-FU01 T2b, §19.2)
    ];

    public async Task<IReadOnlyList<WorkItemProjectionDto>> GetWorkItemsAsync(
        WorkItemActor actor,
        CancellationToken ct = default)
    {
        /*
         * BL-023 — WHOSE work. Two scopes, and Team is deliberately NOT a superset of Self: merging them would
         * double every row and answer neither question ("what must I do" vs "what is my team carrying").
         *
         * Team never includes POOL work: an unclaimed pooled task belongs to nobody yet, so it is not any
         * subordinate's load. Showing it under a manager's team view would count work that may never land there.
         */
        List<TaskItem> tasks;
        /*
         * BL-016 — the ids that reached this page ONLY because the actor OPENED the work, and holds no other
         * relationship to it. Empty for a Team read and for every task the actor holds or may claim.
         *
         * It has to be a set computed HERE rather than a per-task test later, because the question is not "did
         * this person create it" (that is on the task) but "is creating it the ONLY reason this row is on the
         * board" — and only the code that ran the three reads knows which one produced the row.
         */
        var initiatorOnly = new HashSet<Guid>();
        if (actor.Scope == WorkItemScope.Team)
        {
            var team = _teamResolver is null
                ? TaskTeamScope.None
                : await _teamResolver.ResolveTeamAsync(ct);

            var theirs = new List<TaskItem>();
            foreach (var member in team.UserIds)
            {
                theirs.AddRange(await _tasks.ListByAssigneeAsync(member, ct));

                // BL-509 (owner decision 4) — a request a subordinate has not answered is not their work yet, so
                // it is not on the manager's list. One switch, the same one the read rule asks.
                if (TaskRequestPolicy.RecipientManagerSeesPendingOffer)
                {
                    theirs.AddRange(await _tasks.ListOfferedToAsync(member, ct));
                }
            }

            // BL-417 (a) — the list keeps exactly what TaskTeamScope.Covers admits. The task read rule asks the SAME
            // predicate over the SAME resolver, so a row on this list is a task its reader may open by id
            // (TaskTeamReadParityTests); there is no second definition of "my subordinate's task".
            tasks = theirs
                .Where(t => team.Covers(t) || TaskRequestPolicy.TeamSeesPendingOffer(t, team))
                .DistinctBy(t => t.Id)
                .ToList();
        }
        else
        {
            var mine = await _tasks.ListByAssigneeAsync(actor.UserId, ct);

            // Pool work is offered to positions, so the actor's active positions decide what they may see/claim.
            var positionIds = await ResolveActivePositionIdsAsync(actor.UserId, ct);
            var pooled = await _tasks.ListUnclaimedByPositionsAsync(positionIds, ct);

            /*
             * BL-016 — THE THIRD OWNERSHIP QUESTION: what did I start that somebody else is carrying.
             *
             * Neither read above can answer it. `mine` asks what the actor HOLDS and `pooled` asks what their
             * positions are OFFERING; a task the actor opened and handed to a colleague appears in no query at
             * all, which is why "where is the task I gave Ahmet" had, literally, no answer on this surface.
             *
             * ⚠ PRECEDENCE, MEASURED AND DELIBERATE. A task can satisfy two of these at once, and it must still
             * belong to exactly ONE ownership tab — that is the surface's axis law. The order is:
             *
             *     hold it        → İşlerim / Gelen Kutusu   (mine)
             *     may claim it   → Havuz                    (pooled)
             *     opened it      → Başlattıklarım           (this read, and only what the first two did not take)
             *
             * Holding outranks having opened it: a task you assigned to yourself is YOUR WORK, not something you
             * are watching somebody else do — put it in the Outbox and the reader would have to look in two
             * places for work that is on their own desk. Claimable outranks it for the same reason in the other
             * direction: `claim` is an action the reader can actually press, and the tab where the action lives
             * is the tab the row belongs in.
             *
             * `Except` on the id set is what enforces that, so the DistinctBy below never has to choose.
             */
            /*
             * BL-509 — THE FIFTH QUESTION: what is somebody ASKING me to take on.
             *
             * A request nobody has accepted has no assignee, so `mine` cannot return it — which is the point: it
             * is in nobody's work until they say yes. It is read on its own, lands beside pooled work (an offer
             * the reader can press), and outranks "opened it" for the same reason claimable work does.
             */
            var offered = (await _tasks.ListOfferedToAsync(actor.UserId, ct))
                .Where(t => TaskRequestPolicy.IsOfferedTo(t, actor.UserId))
                .ToList();

            var alreadyOnTheBoard = mine.Concat(pooled).Concat(offered).Select(t => t.Id).ToHashSet();

            /*
             * BL-439 — THE FOURTH QUESTION: what is somebody else holding, waiting for MY answer.
             *
             * Its own item on the board, in the asked person's inbox — not the task. The task stays the holder's:
             * the addressee gets the question, one action (answer) and nothing else.
             *
             * ⚠ PRECEDENCE, the same law as above, one rung further down:
             *
             *     hold it        → İşlerim / Gelen Kutusu   (mine)
             *     may claim it   → Havuz                    (pooled)
             *     are asked      → Gelen Kutusu, as a Soru  (this read)
             *     opened it      → Başlattıklarım           (initiated)
             *
             * Asked outranks opened, and the common case is exactly the collision: a holder who needs information
             * most often needs it from whoever asked for the work. With opened first, the requester would see the
             * task sitting in their Outbox reading "waiting" and no question to answer — the defect this closes.
             * One row per task, still: the Outbox row returns the moment the question is answered.
             */
            var asked = (await _tasks.ListWaitingOnUserAsync(actor.UserId, ct))
                .Where(t => !alreadyOnTheBoard.Contains(t.Id) && TaskInquiryRules.IsAskedOf(t, actor.UserId))
                .DistinctBy(t => t.Id)
                .ToList();
            alreadyOnTheBoard.UnionWith(asked.Select(t => t.Id));

            var initiated = (await _tasks.ListByCreatorAsync(actor.UserId, ct))
                .Where(t => !alreadyOnTheBoard.Contains(t.Id))
                .ToList();
            initiatorOnly = initiated.Select(t => t.Id).ToHashSet();

            tasks = mine
                .Concat(pooled)
                .Concat(offered)
                .Concat(initiated)
                .DistinctBy(t => t.Id)
                .ToList();

            return [.. await ProjectAsync(tasks, initiatorOnly, actor, ct), .. await ProjectInquiriesAsync(asked, actor, ct)];
        }

        return await ProjectAsync(tasks, initiatorOnly, actor, ct);
    }

    /// <summary>
    /// BL-414 — ONE task by id, projected by the very batch <see cref="GetWorkItemsAsync"/> runs, over a page of
    /// one. Called only for a task the caller has ALREADY been admitted to by <see cref="ITaskReadAccessPolicy"/>
    /// (<c>GetTaskWorkItemByIdHandler</c>); this method decides nothing about visibility.
    ///
    /// <para><b>No second projection.</b> The list and this read differ only in how the task was FOUND — by id
    /// here, by the three ownership reads there. The one fact those reads decide, BL-016's "initiator only", is
    /// decided here from the same three conditions (<c>IsInitiatorOnlyAsync</c>); <c>TaskWorkItemSingleReadTests</c>
    /// pins that the two answers are identical for every task on the list.</para>
    ///
    /// <para><b>The actions are the caller's.</b> BuildActions reads who the actor is to THIS task, so a watcher, a
    /// scope reader or a read-all holder — holder of nothing, requester of nothing — gets what any non-holder gets
    /// on the Ekibim list: no holder act. Being able to read a task never adds a button.</para>
    ///
    /// <para><see cref="WorkItemActor.Scope"/> is not read: a scope chooses WHICH tasks a list holds, and this read
    /// is handed its task.</para>
    /// </summary>
    public async Task<WorkItemProjectionDto> GetWorkItemAsync(
        TaskItem task,
        WorkItemActor actor,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentNullException.ThrowIfNull(actor);

        // BL-439 — the addressee of a waiting task's question reads it as the QUESTION, exactly as their list
        // shows it; decided from the same precedence the list applies (IsInquiryForAsync).
        if (await IsInquiryForAsync(task, actor, ct))
        {
            return (await ProjectInquiriesAsync([task], actor, ct))[0];
        }

        var initiatorOnly = await IsInitiatorOnlyAsync(task, actor, ct)
            ? new HashSet<Guid> { task.Id }
            : new HashSet<Guid>();

        var projected = await ProjectAsync([task], initiatorOnly, actor, ct);
        return projected[0];
    }

    /// <summary>
    /// BL-016's "initiator only" for ONE task — the answer the Self list reaches with its three reads
    /// (<c>TaskItemRepository</c>), restated as the conditions those reads filter on:
    /// <list type="bullet">
    /// <item>OPENED it — <c>ListByCreatorAsync</c>: the creator, and not Done/Cancelled;</item>
    /// <item>does not HOLD it — <c>ListByAssigneeAsync</c>: the assignee, any lifecycle;</item>
    /// <item>is not OFFERED it — <c>ListUnclaimedByPositionsAsync</c>: an unclaimed pool task on a position the
    /// actor holds (its not-Done/Cancelled filter is already implied by the first condition).</item>
    /// </list>
    /// </summary>
    private async Task<bool> IsInitiatorOnlyAsync(TaskItem task, WorkItemActor actor, CancellationToken ct)
    {
        if (task.CreatedByUserId != actor.UserId
            || task.Lifecycle is TaskLifecycle.Done or TaskLifecycle.Cancelled
            || task.AssigneeUserId == actor.UserId)
        {
            return false;
        }

        if (task.AssignmentTarget == TaskAssignmentTarget.PositionPool
            && task.AssigneeUserId is null
            && task.PoolPositionId is { } poolPositionId)
        {
            var positionIds = await ResolveActivePositionIdsAsync(actor.UserId, ct);
            return !positionIds.Contains(poolPositionId);
        }

        return true;
    }

    /// <summary>
    /// BL-439 — the list's "are asked" rung for ONE task, restated as the conditions its reads filter on:
    /// <list type="bullet">
    /// <item>is ASKED — <c>ListWaitingOnUserAsync</c>, through <see cref="TaskInquiryRules.IsAskedOf"/>;</item>
    /// <item>does not HOLD it — <c>ListByAssigneeAsync</c> outranks it;</item>
    /// <item>is not OFFERED it — <c>ListUnclaimedByPositionsAsync</c> outranks it.</item>
    /// </list>
    /// </summary>
    private async Task<bool> IsInquiryForAsync(TaskItem task, WorkItemActor actor, CancellationToken ct)
    {
        if (!TaskInquiryRules.IsAskedOf(task, actor.UserId) || task.AssigneeUserId == actor.UserId)
        {
            return false;
        }

        if (task.AssignmentTarget == TaskAssignmentTarget.PositionPool
            && task.AssigneeUserId is null
            && task.PoolPositionId is { } poolPositionId)
        {
            var positionIds = await ResolveActivePositionIdsAsync(actor.UserId, ct);
            return !positionIds.Contains(poolPositionId);
        }

        return true;
    }

    /// <summary>
    /// BL-439 — the QUESTION a waiting task is asking the reader, as its own inbox item (Oracle BPM "Request
    /// Information", SAP Inbox "Clarification").
    ///
    /// <para><b>What it carries is the whole of what the addressee is given:</b> the task's title in a "Soru ·"
    /// frame, the question in the holder's own words as the summary, who asked (the holder, as requester), the
    /// deadline, and ONE action — <c>answer</c>. No checklist, no subtasks, no activity, no gates, no
    /// business fields: being asked a question about a task is not being handed the task.</para>
    ///
    /// <para><b>Same id as the task</b>, on purpose: the answer is written through the one dispatch address, which
    /// is keyed by the item id and resolves the task by it. The precedence in <see cref="GetWorkItemsAsync"/> is
    /// what keeps that id to one row per board.</para>
    ///
    /// <para>Names resolved in ONE batched read, like every other projection here.</para>
    /// </summary>
    private async Task<IReadOnlyList<WorkItemProjectionDto>> ProjectInquiriesAsync(
        IReadOnlyList<TaskItem> tasks,
        WorkItemActor actor,
        CancellationToken ct)
    {
        if (tasks.Count == 0)
        {
            return [];
        }

        var holders = tasks
            .Select(t => t.AssigneeUserId)
            .Where(id => id is not null && id != Guid.Empty)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
        var displayNames = await _displayNames.ResolveAsync(holders, ct);
        var now = DateTimeOffset.UtcNow;

        return tasks.Select(task => ProjectInquiry(task, actor, displayNames, now)).ToList();
    }

    private WorkItemProjectionDto ProjectInquiry(
        TaskItem task,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames,
        DateTimeOffset now)
    {
        /*
         * Gated on READ, deliberately — no new permission key (the prompt's boundary, and the right one). The real
         * rule is not a key at all: it is "this task is asking YOU", which AnswerInquiryHandler enforces on the
         * write. A key here would be a second, weaker statement of that rule.
         *
         * requiresReason, because the answer IS text: the shell's reason dialog is the one input it already has
         * for "say something before this goes through", and the server refuses an empty answer anyway.
         */
        var answer = Build("answer", ActionAnswerKey, actor.Has(TaskPermissions.Read), requiresReason: true);

        return new WorkItemProjectionDto(
            FixtureKind: WorkItemContract.FixtureKindWorkItem,
            Id: task.Id.ToString(),
            WorkIntent: WorkItemContract.IntentInquiry,
            // Addressed to one named person, never offered to a pool.
            AssignmentMode: "direct",
            // Not owned and not admitted: nobody accepts a question, and the TASK's ownership is the holder's.
            OwnershipState: WorkItemContract.NotApplicable,
            AdmissionState: WorkItemContract.NotApplicable,
            // A decision waiting on the reader — which is what puts it in the Inbox (tabFor, act-directly intents).
            NormalizedStatus: WorkItemContract.StatusPending,
            // Not the task, so it has no task lifecycle of its own (the contract's non-task rule).
            TaskLifecycle: WorkItemContract.NotApplicable,
            ExecutionState: WorkItemContract.NotApplicable,
            TimerState: WorkItemContract.NotApplicable,
            SystemState: WorkItemContract.SystemFresh,
            ActionDepth: WorkItemContract.DepthInline,
            // The task's own title inside a translated "Soru · {title}" frame — named token, never concatenated
            // here, because the frame is a sentence and the sentence belongs to the reader's language.
            Title: WorkItemLabelDto.Resource(
                InquiryTitleKey, new Dictionary<string, string> { ["title"] = task.Title }),
            NativeStatus: new WorkItemNativeStatusDto(
                task.Lifecycle.ToString(),
                WorkItemLabelDto.Resource(NativeStatusKeyPrefix + task.Lifecycle)),
            Source: new WorkItemSourceDto(
                ProviderCode: TaskProviderCode,
                ProviderContractVersion: ProviderContractVersion,
                ObjectType: "task",
                ObjectId: task.Id.ToString(),
                // The record page opens for the addressee while the question stands (TaskReadAccessPolicy's
                // BL-439 leg), and closes to them the moment it is answered or withdrawn.
                DeepLink: TaskLinks.Record(task.Id)),
            LifecycleOwner: TaskProviderCode,
            WorkItemCapabilities: [],
            Actions: [answer],
            Concurrency: new WorkItemConcurrencyDto("version", task.Version.ToString()),
            // The QUESTION is not waiting — the task is. For the reader this is work to do now (Pending), and the
            // contract forbids a waitingContext on anything that does not read as Waiting.
            WaitingContext: null,
            Escalation: null,
            DueAt: task.DueAt,
            PrimaryActionCode: "answer",
            OverflowActionCodes: [],
            // The reader is the one this decision belongs to …
            Assignee: new WorkItemPersonDto(actor.UserId.ToString(), IsCurrentUser: true),
            // … and the HOLDER asked it: only the holder can park a task (InquireTaskItemHandler).
            Requester: Person(task.AssigneeUserId, actor, displayNames),
            Priority: task.Priority.ToString(),
            SlaState: _sla.Resolve(task.DueAt, now),
            // The question, in the asker's own words — DISPLAY, never a resource key. Required to enter Waiting,
            // so blank only for a task parked before that rule; omitted rather than sent empty.
            Summary: string.IsNullOrWhiteSpace(task.WaitingReason)
                ? null
                : WorkItemLabelDto.Display(task.WaitingReason),
            UpdatedAt: LastWrittenAt(task));
    }

    /// <summary>
    /// The batched projection — every container read ONCE for the whole set, then <c>Project</c> per task. Shared
    /// by the list (<see cref="GetWorkItemsAsync"/>) and the single read (<see cref="GetWorkItemAsync"/>), which is
    /// what keeps a task fetched by id and the same task on the list the same item (BL-414).
    /// </summary>
    private async Task<IReadOnlyList<WorkItemProjectionDto>> ProjectAsync(
        List<TaskItem> tasks,
        HashSet<Guid> initiatorOnly,
        WorkItemActor actor,
        CancellationToken ct)
    {
        // Phase 2 containers, both batched: one read for every task's checklist and one for every task's
        // children. Per-task reads here would be an N+1 over the whole page.
        var taskIds = tasks.Select(t => t.Id).ToList();
        var checklistByTask = (await _checklistRuns.ListByTaskIdsAsync(taskIds, ct))
            .GroupBy(run => run.TaskItemId)
            .ToDictionary(group => group.Key, group => group.First());

        // MOD-0024 Slice ATT-1 — same batched-read reason as checklist/children above. Optional: an absent
        // repository (compat-only DI paths, existing tests) projects every task with zero attachments.
        var attachmentsByTask = _attachments is null
            ? new Dictionary<Guid, IReadOnlyList<TaskAttachment>>()
            : (await _attachments.ListByTaskIdsAsync(taskIds, ct))
                .GroupBy(a => a.TaskId)
                .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskAttachment>)group.ToList());

        // Only TOP-LEVEL tasks can have children (one level only), so nothing else needs asking about.
        var parentIds = tasks.Where(t => t.ParentTaskItemId is null).Select(t => t.Id).ToList();
        var childrenByParent = (await _tasks.ListByParentsAsync(parentIds, ct))
            .Where(child => child.ParentTaskItemId is not null)
            .GroupBy(child => child.ParentTaskItemId!.Value)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskItem>)group.ToList());

        /*
         * WC-1 — every task's history for the whole page in ONE read, like every other container here.
         *
         * Read BEFORE the display names on purpose: an event's actor is resolved live rather than snapshotted
         * (see TaskTransition), so those ids have to join the SAME batch. Resolving them afterwards would be a
         * second directory round-trip per page, and resolving them per row an N+1 across every history on screen.
         */
        var transitionsByTask = (await _transitions.ListByTaskIdsAsync(taskIds, ct))
            .GroupBy(transition => transition.TaskItemId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskTransition>)group.ToList());

        /*
         * Watchers for the whole page, in one read — and read HERE, before the display-name batch, for the same
         * reason the transitions are: a watcher the screen cannot name is a row that says somebody is watching
         * without saying who. Resolving those ids afterwards would be a second directory round-trip per page.
         */
        var watchersByTask = (await _watchers.ListByTaskIdsAsync(taskIds, ct))
            .GroupBy(watcher => watcher.TaskItemId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskWatcher>)group.ToList());

        // One read for the whole page's conversation, like every other container here — read BEFORE the display
        // names for the same reason transitions/watchers are: a comment's @MENTIONS join the SAME batch, so
        // resolving them afterwards would be a second directory round-trip per page (WP-PSS-MOD0024-FOLLOWUPS-02).
        var commentsByTask = (await _comments.ListByTaskIdsAsync(taskIds, ct))
            .GroupBy(comment => comment.TaskItemId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskComment>)group.ToList());

        // ONE batched resolve for the whole page — never one call per task, and cached between requests. It runs
        // after the children are known so subtask holders ride the SAME batch; resolving them per row would be an
        // N+1 across the page. Best effort: if AuthService is down this comes back empty and names are omitted.
        var userIds = tasks
            // The approval manager joins the batch so the gates card can name a person instead of an id.
            .SelectMany(t => new[] { t.AssigneeUserId, t.CreatedByUserId, t.ApprovalManagerUserId, t.OfferedToUserId })
            .Concat(childrenByParent.SelectMany(pair => pair.Value).Select(child => child.AssigneeUserId))
            // Whoever performed each recorded act. A history that says "the task was released" without saying by
            // whom answers half the question it was asked.
            .Concat(transitionsByTask.SelectMany(pair => pair.Value).Select(transition => transition.ActorUserId))
            // Whoever is watching. Same batch, same reason — a named watcher or none at all.
            .Concat(watchersByTask.SelectMany(pair => pair.Value).Select(watcher => (Guid?)watcher.UserId))
            // Whoever a parked task is waiting on. In the SAME batch for the same reason: a wait that says
            // "waiting on somebody" without saying who answers half the question it was asked.
            .Concat(tasks.Select(t => t.WaitingOnUserId))
            // Whoever a comment @mentions — the edit dialog's "already tagged" chips need a name, not a GUID.
            .Concat(commentsByTask.SelectMany(pair => pair.Value)
                .SelectMany(comment => comment.MentionedUserIds).Select(id => (Guid?)id))
            .Where(id => id is not null && id != Guid.Empty)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
        var displayNames = await _displayNames.ResolveAsync(userIds, ct);

        // Approval state comes from MOD-0023, in ONE read for the whole page. It must be READ, never inferred:
        // ApprovalRequired records that approval was asked for, not whether it has been given, so deriving from
        // the flag left an APPROVED task still showing Waiting with `start` disabled.
        //
        // Review joins the SAME read rather than getting one of its own: GetStatesAsync keys off the INSTANCE id
        // and never asks what the instance decides, so it serves both decisions unchanged. Two calls would be two
        // round-trips for one page, and a per-item read would be an N+1 across every gated row on the surface.
        //
        // D2-FIX3 item 3 — every HELD link is read, requirement on or off: the gates ask a held link (TaskWorkflowLinkGate),
        // so the projection must know its state too, or a task whose withdraw failed shows `start` enabled and 409s.
        var instanceIds = tasks
            .Where(t => t.WorkflowInstanceId is not null)
            .Select(t => t.WorkflowInstanceId!.Value)
            .Concat(tasks
                .Where(t => t.ReviewWorkflowInstanceId is not null)
                .Select(t => t.ReviewWorkflowInstanceId!.Value))
            .Distinct()
            .ToList();
        var approvalStates = await _approvals.GetStatesAsync(instanceIds, ct);

        /*
         * Dependency edges for the whole page in ONE read, plus a second read for the tasks at the FAR end of
         * those edges. The far end is fetched because a blocker has to name a real task and report its real
         * state: "something is blocking this" with nothing behind it is the invented-data failure in banner form.
         * An edge whose far end cannot be read (another tenant's task, a deleted one) is dropped rather than
         * rendered as an unnamed blocker.
         */
        // commentsByTask now read earlier (above, before the display-name batch) so its @mentions can ride the
        // SAME resolve — see that comment for why.

        /*
         * Pool queue names, resolved in TWO reads for the whole page rather than one per task — the same batching
         * rule the display names and the checklist runs follow. A per-item lookup here would be an N+1 across
         * every pooled row on the surface.
         */
        var poolLabels = await ResolvePoolLabelsAsync(tasks, ct);

        /*
         * DCP-005 slice 1 — the task types for the whole page in ONE read, batched exactly like the pool labels
         * above and for the same reason: a per-item lookup would be an N+1 across every typed row.
         *
         * ⚠ `ListAllAsync`, not `ListActiveAsync`: a task keeps showing the type it was opened under even after
         * that type is retired. Reading only the active ones would blank the type on historical work — which is
         * the whole thing retiring-instead-of-deleting exists to prevent.
         */
        var taskTypes = (await _taskTypes.ListAllAsync(ct)).ToDictionary(type => type.Id);

        /*
         * WC-1 — THIS reader's overlays for the whole page, in one read. The actor's user id is the second half of
         * the query, not a filter applied to the result: a batch read that fetched every overlay and then kept the
         * matching ones would put other people's private notes in this process's memory, one refactor away from
         * the wire.
         */
        var personalByTask = (await _personalOverlays.ListForUserAsync(taskIds, actor.UserId, ct))
            .GroupBy(overlay => overlay.TaskItemId)
            .ToDictionary(group => group.Key, group => group.First());


        /*
         * The field catalogue, ONE read for the page — including retired definitions.
         *
         * Retired ones are needed precisely because they are retired: a value written before a definition was
         * withdrawn still has to render with the label it was written under. Dropping it would delete data from
         * the screen that the API still returns, and printing its raw code would put `regulatory.phase` where a
         * heading belongs — the two exits this codebase has already ruled out.
         */
        var fieldDefinitions = tasks.Any(t => t.FieldValues.Count > 0)
            ? (await _fieldDefinitions.ListAllAsync(ct)).ToDictionary(d => d.Code, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, TaskFieldDefinition>(StringComparer.OrdinalIgnoreCase);

        /*
         * MOD-0357 S1 — `relatedRecords`, batched for the whole page: ONE query per direction (never per task),
         * exactly like the dependency edges above. Optional service: a caller that predates MOD-0357 (every
         * test in this suite) gets an empty map and the capability is simply never declared.
         */
        var relatedRecordsByTask = await ResolveRelatedRecordsAsync(taskIds, ct);

        // MOD-0357 S4 — the review-meeting policy's own data, batched the same way.
        var reviewMeetingByTask = await ResolveReviewMeetingLinksAsync(taskIds, ct);

        /*
         * MOD-0357 S9 (owner, 2026-09-13) — whether EACH task's review-meeting gate is already unlocked (any
         * non-cancelled linked meeting has published minutes), batched for the whole page — never one read per
         * row. Optional service: an absent reader (every caller/test that predates S9) resolves every task to
         * "not unlocked", which only matters for a type whose requirement is Required — Optional/NotAllowed never
         * consult this map at all (see BuildActions' own gate).
         */
        var reviewMeetingUnlockedByTask = _reviewMeetingGate is null
            ? new Dictionary<Guid, bool>()
            : await _reviewMeetingGate.ResolveUnlockedReviewMeetingsAsync(taskIds, ct);

        /*
         * MOD-0280-FU01 D7 — spent time for the whole page in ONE read, like every other container here. With time
         * tracking declared (T2), the submitted totals and THIS reader's own timer and drafts ride the same batch.
         */
        IReadOnlyDictionary<Guid, TaskSpentTime> spentByTask = new Dictionary<Guid, TaskSpentTime>();
        var readerTime = TaskReaderTime.None;
        // T2b — one switch read per page, for the reader only (D12); absent seam or time tracking off ⇒ off.
        var timerEnabled = DeclaresTimeTracking && _timerAvailability is not null
                           && await _timerAvailability.IsTimerEnabledForAsync(actor.UserId, ct);
        if (_spentTime is not null)
        {
            if (DeclaresTimeTracking)
            {
                spentByTask = await _spentTime.SpentTimeAsync(taskIds, ct);
                readerTime = await _spentTime.ReaderTimeAsync(actor.UserId, taskIds, ct);
            }
            else
            {
                spentByTask = (await _spentTime.ApprovedMinutesAsync(taskIds, ct))
                    .ToDictionary(pair => pair.Key, pair => new TaskSpentTime(pair.Value, 0));
            }
        }

        var edges = await _dependencies.ListByTaskIdsAsync(taskIds, ct);
        var edgeTaskIds = edges
            .SelectMany(edge => new[] { edge.TaskItemId, edge.DependsOnTaskItemId })
            .Distinct()
            .Where(id => !taskIds.Contains(id))
            .ToList();
        var edgeTasks = tasks
            .Concat(await _tasks.ListByIdsAsync(edgeTaskIds, ct))
            .DistinctBy(t => t.Id)
            .ToDictionary(t => t.Id);
        var edgesByTask = edges
            .SelectMany(edge => new[] { (Key: edge.TaskItemId, Edge: edge), (Key: edge.DependsOnTaskItemId, Edge: edge) })
            .GroupBy(pair => pair.Key)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<TaskDependency>)group.Select(p => p.Edge).Distinct().ToList());

        return tasks
            .Select(t =>
            {
                var (outstanding, rejected) = ApprovalView(t, approvalStates);
                var (reviewOutstanding, reviewRejected) = TaskReviewView.Resolve(t, approvalStates);
                return Project(
                    t,
                    actor,
                    displayNames,
                    checklistByTask.GetValueOrDefault(t.Id),
                    childrenByParent.GetValueOrDefault(t.Id, []),
                    outstanding,
                    rejected,
                    reviewOutstanding,
                    reviewRejected,
                    edgesByTask.GetValueOrDefault(t.Id, []),
                    edgeTasks,
                    commentsByTask.GetValueOrDefault(t.Id, []),
                    transitionsByTask.GetValueOrDefault(t.Id, []),
                    poolLabels,
                    taskTypes,
                    fieldDefinitions,
                    personalByTask.GetValueOrDefault(t.Id),
                    watchersByTask.GetValueOrDefault(t.Id, []),
                    initiatorOnly.Contains(t.Id),
                    relatedRecordsByTask.GetValueOrDefault(t.Id),
                    attachmentsByTask.GetValueOrDefault(t.Id, []),
                    reviewMeetingByTask.TryGetValue(t.Id, out var reviewMeetingLink)
                        ? reviewMeetingLink
                        : ((RecordLink Link, Meeting? Meeting)?)null,
                    reviewMeetingUnlockedByTask.GetValueOrDefault(t.Id),
                    spentByTask.GetValueOrDefault(t.Id, TaskSpentTime.None),
                    readerTime,
                    timerEnabled,
                    TaskReviewView.Withdrawn(t, approvalStates));
            })
            .ToList();
    }

    /// <summary>
    /// Both flags come from ONE shared rule (TaskApprovalView) so the Task Center, the task list and the detail
    /// view can never disagree about whether an approval is still outstanding.
    /// </summary>
    private static (bool Outstanding, bool Rejected) ApprovalView(
        TaskItem task,
        IReadOnlyDictionary<Guid, TaskApprovalState> states)
        => TaskApprovalView.Resolve(task, states);

    private WorkItemProjectionDto Project(
        TaskItem task,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames,
        ChecklistRun? checklist,
        IReadOnlyList<TaskItem> children,
        bool approvalOutstanding,
        bool approvalRejected,
        bool reviewOutstanding,
        bool reviewRejected,
        IReadOnlyList<TaskDependency>? edges = null,
        IReadOnlyDictionary<Guid, TaskItem>? edgeTasks = null,
        IReadOnlyList<TaskComment>? comments = null,
        IReadOnlyList<TaskTransition>? transitions = null,
        IReadOnlyDictionary<Guid, string>? poolLabels = null,
        IReadOnlyDictionary<Guid, TaskType>? taskTypes = null,
        IReadOnlyDictionary<string, TaskFieldDefinition>? fieldDefinitions = null,
        TaskPersonalOverlay? personal = null,
        IReadOnlyList<TaskWatcher>? watchers = null,
        // BL-016 — the actor OPENED this and holds no other relationship to it. Decided by GetWorkItemsAsync,
        // the only code that knows which read produced the row; see the precedence note there.
        bool initiatorOnly = false,
        // MOD-0357 S1 — this task's resolved related records, already capped at the contract's own limit.
        // Null (not merely empty) means "no capability" — see ResolveCapabilities.
        IReadOnlyList<WorkItemRelatedRecordDto>? relatedRecords = null,
        // MOD-0024 Slice ATT-1 — this task's live (non-deleted) attachments, batched above.
        IReadOnlyList<TaskAttachment>? attachments = null,
        // MOD-0357 S4 — this task's live "reviewMeeting" link, if any, plus the linked meeting (when the
        // repository seam is wired). Null means none is scheduled yet — the condition that keeps
        // scheduleReviewMeeting offered.
        (RecordLink Link, Meeting? Meeting)? reviewMeetingLink = null,
        // MOD-0357 S9 (owner, 2026-09-13) — whether this task's review-meeting gate is already unlocked (see
        // IReviewMeetingGateReader). Defaults to false (fail-closed): only consulted at all when the task's own
        // TYPE says Required, so a caller/test that predates S9 sees no change for Optional/NotAllowed types.
        bool reviewMeetingUnlocked = false,
        // MOD-0280-FU01 D7 — this task's approved (and, with time tracking, submitted) minutes.
        TaskSpentTime? spent = null,
        // MOD-0280-FU01 §19.2 — THIS reader's running timer and own draft minutes (only read with time tracking on).
        TaskReaderTime? readerTime = null,
        // MOD-0280-FU01 T2b — the reader's timer is switched on for their legal entity (read once per page).
        bool timerEnabled = false,
        // D2-FIX3 — the linked review was WITHDRAWN (reviewRejected is true for it too): its chip reads "required".
        bool reviewWithdrawn = false)
    {
        spent ??= TaskSpentTime.None;
        var spentHours = spent.ApprovedHours;
        var assignment = _assignmentResolver.Resolve(task);
        var normalized = _lifecycle.ToNormalizedStatus(
            task, approvalOutstanding, approvalRejected, reviewOutstanding, reviewRejected);
        var waiting = _lifecycle.ResolveWaitingContext(
            task, approvalOutstanding, approvalRejected, reviewOutstanding, reviewRejected);
        // A rejected approval is terminal too: refused work must not keep offering start/complete.
        var terminal = _lifecycle.IsTerminal(task) || approvalRejected;

        // A terminal task exposes NO state-changing action (contract rule), so placement is empty too.
        // A blocking checklist item makes completion unavailable. Shown DISABLED with the reason rather than
        // hidden — and the server refuses the write too, so this is a hint, never the enforcement.
        var checklistBlocks = ChecklistBlocksCompletion(checklist);

        // Dependencies are resolved BEFORE the actions are built, because an unfinished predecessor changes which
        // actions may be offered — and the contract requires every blocked action to be present and disabled,
        // never hidden. A hidden button teaches the reader nothing about why the work will not move.
        var dependencies = ToDependencies(task, edges ?? [], edgeTasks);
        /*
         * The task's TYPE, resolved ONCE. Three things below need it — the outcome dictionary the picker offers,
         * the label on the closure record, and the label on each closing transition in the feed — and resolving
         * it three times is how the three come to disagree about a type that was retired mid-page.
         */
        var resolvedType = task.TaskTypeId is { } resolvedTypeId
            && taskTypes?.TryGetValue(resolvedTypeId, out var found) == true
                ? found
                : null;

        var activity = ToActivity(
            comments ?? [],
            // BL-509 — WHO declined a request, and their words, are the sender's alone — before and after somebody
            // else accepts. Every other reader's feed has no such entry (not an anonymised one: the person who
            // declined is in another company, and "somebody declined" is already more than BL-057 allows).
            // FIX2 (A3) — and so are the offered and withdrawn rows: from those two an outsider could infer the decline.
            (transitions ?? [])
                .Where(t => TaskRequestPolicy.MaySeeRequestRow(task, t.Kind, actor.UserId))
                .ToList(),
            displayNames, actor.UserId, fieldDefinitions, _permissions,
            resolvedType);

        /*
         * MOD-0357 S9 (owner, 2026-09-13) — the review-meeting gate, computed ONCE from the type's own
         * requirement and the batched unlock read, through the SAME rule the decision handlers re-check
         * (ReviewMeetingDecisionGate). Optional/NotAllowed types are never blocked. It holds back only the
         * DECISION actions (submitReview/complete) — never start/resume (CT fix-up F1).
         */
        var reviewMeetingBlocked = ReviewMeetingDecisionGate.Blocks(
            resolvedType?.ReviewMeetingRequirement, reviewMeetingUnlocked);

        /*
         * THE FOUR CONDITIONAL CONTAINERS, DECIDED ONCE.
         *
         * The contract's CAPABILITY_REQUIRED_FOR_DATA / CAPABILITY_CONTAINER_REQUIRED pair rejects a HALF: a
         * container without its capability, or a capability without its container. validateItems does not repair
         * a half — it DROPS the whole item, so the task vanishes from the surface with its title, its actions and
         * everything else.
         *
         * `dependencies` shipped as exactly that half. The field has been emitted since BL-028 and the capability
         * was never added, so from the day dependencies existed, every task that had one was invisible in the Task
         * Center. Two were being dropped in production when this was measured.
         *
         * The cure is structural rather than careful: each container is built here, ONCE, and the capability list
         * below is derived from these very objects. A capability is declared exactly when its container is
         * non-null, because it is the same reference — there is no second condition left to drift. Previously
         * checklist, subtasks and businessContext each had their condition written twice; they agreed today, and
         * the day they stopped agreeing an item would disappear.
         */
        var dependencyList = dependencies.Count == 0 ? null : dependencies;
        /*
         * The checklist container is emitted for EVERY task, run or no run — the same rule subtasks follow
         * below, and now for the same reason.
         *
         * It used to be `checklist is null ? null : …`, which was correct while the only way to get a checklist
         * was to ask for a template at creation: a task with no run could never grow one, so declaring an empty
         * container would have been an offer the product could not keep. The shell now has an add row, and the
         * old condition became a trap — a task with no run declared no capability, the card was never drawn, and
         * the only way to add the first item was on a task that already had one. Discoverable only if you
         * already had it.
         *
         * Declared-and-empty is a state the contract models (CAPABILITY_CONTAINER_REQUIRED); a half is not.
         */
        var taskAttachments = attachments ?? [];
        var checklistBlock = checklist is null
            ? EmptyChecklist
            : ToChecklist(checklist, actor, taskAttachments);
        // A subtask cannot have subtasks. A parent always gets the container, even empty, because the shell
        // offers "add a subtask" there — declared-and-empty is a state the contract models; a half is not.
        var subtasks = task.ParentTaskItemId is null ? ToSubtasks(children, actor, displayNames) : null;
        // MOD-0024 Slice ATT-1 — same declared-and-empty rule as checklist/subtasks: the shell's "add file"
        // affordance needs the container even on a task with zero attachments today.
        var attachmentsBlock = ToAttachments(taskAttachments, actor, displayNames);
        var businessContext = ToBusinessContext(task, fieldDefinitions, _permissions);
        var blockers = ResolveBlockers(task, edges ?? [], edgeTasks, children);

        var (built, primaryActionCode, overflowActionCodes) = terminal
            ? ([], null, (IReadOnlyList<string>)[])
            : BuildActions(
                task, actor, checklistBlocks, approvalOutstanding, reviewOutstanding, reviewRejected,
                initiatorOnly, reviewMeetingBlocked);

        /*
         * Apply the blocks LAST, as a rewrite over whatever was offered. Done here rather than inside BuildActions
         * because it is one rule — "an unsatisfied predecessor disables the act it gates" — and threading it
         * through five branches would let a new branch forget it.
         *
         * A blocker whose action is not on offer is DROPPED: a FinishToFinish edge does not stop a task that has
         * not started, because `complete` is not being offered anyway. Keeping it would also break the contract,
         * which requires every affected code to name an action the reader can actually see disabled.
         */
        var offered = built.Select(action => action.Code).ToHashSet();
        var effectiveBlockers = blockers.Where(b => offered.Contains(b.AffectedActionCode!)).ToList();
        /*
         * The button's reason follows the FIRST blocker on that action, in the order they were resolved
         * (dependencies, then subtasks). Same order the handler checks in, so the sentence beside the greyed
         * button is the one the server would answer with — two different orders would have the screen blame an
         * open subtask while the 409 blamed a predecessor.
         */
        var reasonByAction = effectiveBlockers
            .GroupBy(b => b.AffectedActionCode!)
            .ToDictionary(group => group.Key, group => group.First().Code);
        var actions = reasonByAction.Count == 0
            ? built
            : built
                .Select(action => reasonByAction.TryGetValue(action.Code, out var reasonCode) && action.Enabled
                    ? AsDisabled(
                        action,
                        reasonCode,
                        reasonCode == WorkAggregationReasonCodes.SubtaskBlocked
                            ? DisabledSubtaskKey
                            : DisabledDependencyKey)
                    : action)
                .ToList();

        /*
         * MOD-0357 S4, corrected by BL-379 + CT decision 2026-09-13 — the receiving side of
         * scheduleReviewMeeting (pack §7, K3). The policy and its action are published TOGETHER, and only for
         * the task's own owner/requester on a task that is not yet closed.
         *
         * An earlier reading of fixture-contract.js's REVIEW_MEETING_ACTION_REQUIRED rule ("policy present and
         * not notAllowed ⇒ action MUST be present") tried to satisfy it by publishing the policy on EVERY task
         * unconditionally and then deciding separately whether to show the action — which collided head-on with
         * two deliberate, already-tested product rules: a closed task offers no actions at all, and a task that
         * is not yours offers none either (TaskWorkItemProviderTests.A_terminal_task_exposes_no_enabled_action,
         * TaskApprovalProjectionTests's rejected-approval case, TaskTeamScopeTests's Ekibim-scope case,
         * TaskActionRoundTripTests's cancel case — all four UNCHANGED by this fix, all four green). The contract
         * rule is satisfied instead by never emitting the POLICY at all outside this gate — the same
         * declared-and-populated-or-entirely-absent posture every other capability container on this DTO
         * already takes (see the checklist/subtasks comment above: "a half is not [a state the contract
         * models]"). Read-gated: the server's own decisive gate is MeetingPermissions.Create on the receiving
         * endpoint, checked there, never here (this is a hint).
         *
         * S9 (owner, 2026-09-13) — the requirement now reads the task's own TYPE instead of the "optional"
         * constant this DTO emitted before any type carried the field. NotAllowed/Optional/Required map to their
         * own lowercase literal, the same three the contract already names (fixture-contract.js).
         */
        WorkItemReviewMeetingPolicyDto? reviewMeetingPolicy = null;
        if (!terminal)
        {
            var isRequesterForReview = task.CreatedByUserId is not null && task.CreatedByUserId == actor.UserId;
            var isHolderForReview = task.AssigneeUserId == actor.UserId;
            // BL-509 — an unanswered request is nobody's work yet; there is nothing to hold a review meeting about.
            var unansweredRequest = task.AssignmentTarget == TaskAssignmentTarget.Offered && task.AssigneeUserId is null;
            if ((isHolderForReview || isRequesterForReview) && !unansweredRequest)
            {
                var requirement = resolvedType?.ReviewMeetingRequirement ?? TaskReviewMeetingRequirement.Optional;
                reviewMeetingPolicy = new WorkItemReviewMeetingPolicyDto(
                    Requirement: requirement switch
                    {
                        TaskReviewMeetingRequirement.NotAllowed => "notAllowed",
                        TaskReviewMeetingRequirement.Required => "required",
                        _ => "optional"
                    },
                    MeetingId: reviewMeetingLink?.Link.SourceRecordId.ToString(),
                    ScheduledAt: reviewMeetingLink?.Meeting?.StartAt,
                    // MOD-0357 S9 (CT fix-up F1) — the unlock signal the executable contract reads; without it the
                    // board drops a Required task whose minutes have published (see the DTO's doc comment).
                    MinutesPublished: reviewMeetingUnlocked);

                var reviewMeetingAction = reviewMeetingLink is not null
                    ? Disabled(
                        "scheduleReviewMeeting", ActionScheduleReviewMeetingKey,
                        WorkAggregationReasonCodes.ReviewMeetingAlreadyScheduled, DisabledReviewMeetingAlreadyScheduledKey)
                    : Build("scheduleReviewMeeting", ActionScheduleReviewMeetingKey, actor.Has(TaskPermissions.Update));

                actions = actions.Append(reviewMeetingAction).ToList();
                overflowActionCodes = overflowActionCodes.Append("scheduleReviewMeeting").ToList();
            }
        }

        /*
         * MOD-0280-FU01 T2b (pack §19.2, U1) — the holder's own timer. Offered ONLY on the reader's own InProgress task,
         * with time tracking declared and the timer switched on for the reader's legal entity (D12); never on another
         * person's item (D11). startTimer while it is not this task's timer that runs, stopTimer while it is. Whether the
         * timer may run is still decided by the TimeEntry handlers the dispatcher calls; this only decides what to offer.
         */
        if (timerEnabled && DeclaresTimeTracking && !terminal
            && task.AssigneeUserId == actor.UserId && task.Lifecycle == TaskLifecycle.InProgress)
        {
            var running = readerTime?.RunningTaskItemId == task.Id;
            var timerCode = running ? "stopTimer" : "startTimer";
            actions = actions
                .Append(Build(timerCode, running ? ActionStopTimerKey : ActionStartTimerKey,
                    actor.Has(TimeEntry.TimeEntryPermissions.TimesheetsUpdate)))
                .ToList();
            // BL-486 — the PLACEMENT stays what it was. A surface that draws a time card leaves the timer to the card
            // (the Task Center does, in its own action filter); a consumer that renders by placement and has no card
            // would otherwise lose the timer altogether.
            overflowActionCodes = overflowActionCodes.Append(timerCode).ToList();
        }

        return new WorkItemProjectionDto(
            FixtureKind: WorkItemContract.FixtureKindWorkItem,
            Id: task.Id.ToString(),
            // A real operational task — unlike the approval provider, this one HAS a task lifecycle.
            WorkIntent: "task",
            AssignmentMode: assignment.AssignmentMode,
            OwnershipState: assignment.OwnershipState,
            AdmissionState: assignment.AdmissionState,
            NormalizedStatus: normalized,
            TaskLifecycle: task.Lifecycle.ToString(),
            ExecutionState: ResolveExecutionState(task),
            TimerState: ResolveTimerState(task, actor, readerTime),
            SystemState: WorkItemContract.SystemFresh,
            ActionDepth: WorkItemContract.DepthInline,
            // A DISPLAY label, not a resource one: unlike MOD-0023's ApprovalTask, a TaskItem carries a real
            // Title the user typed. Text a person wrote needs no translation, and routing it through a resource
            // key made the Task Center render the raw key "WorkAggregation_Title_Task" when no resx entry
            // existed. Locale is "und" because the language the title was typed in is not recorded.
            Title: WorkItemLabelDto.Display(task.Title),
            NativeStatus: new WorkItemNativeStatusDto(
                task.Lifecycle.ToString(),
                WorkItemLabelDto.Resource(NativeStatusKeyPrefix + task.Lifecycle)),
            Source: new WorkItemSourceDto(
                ProviderCode: TaskProviderCode,
                ProviderContractVersion: ProviderContractVersion,
                ObjectType: "task",
                ObjectId: task.Id.ToString(),
                // MOD-0024 owns its own record page, so it can supply a real deep link. It is the way OUT of the
                // Task Center to that record ("open in source", the row's Edit) — the Record link, never Detail,
                // which would point the door back at the page it sits on (BL-414).
                DeepLink: TaskLinks.Record(task.Id)),
            // MOD-0024 IS the lifecycle owner here (unlike a workflow-gated business object).
            LifecycleOwner: TaskProviderCode,
            WorkItemCapabilities: ResolveCapabilities(
                dependencyList, checklistBlock, subtasks, businessContext,
                task.EstimateHours, spentHours, relatedRecords, attachmentsBlock, DeclaresTimeTracking),
            Actions: actions,
            Concurrency: new WorkItemConcurrencyDto("version", task.Version.ToString()),
            WaitingContext: waiting is null
                ? null
                /*
                 * The reason is the user's own sentence, so it crosses as a DISPLAY label.
                 *
                 * ⚠ `waitingOn` USED TO BE HARD-NULL, and the comment here said why: "stays null until something
                 * can resolve a real identity to put there." That something now exists — the holder names the
                 * person when they park the task, and `Person(...)` resolves the name from the SAME batched
                 * directory read the assignee and the requester use.
                 *
                 * `Person` is reused rather than reimplemented, which is what keeps the module's rule intact: a
                 * name that cannot be resolved comes back as a person with a null displayName, NEVER as a GUID.
                 * An id is not a person, and printing one is the failure this projection has refused twice
                 * before (the fabricated pool label, the raw resource key).
                 */
                : new WorkItemWaitingContextDto(
                    waiting.Type,
                    WaitingOn: Person(waiting.WaitingOnUserId, actor, displayNames),
                    Reason: waiting.Reason is null ? null : WorkItemLabelDto.Display(waiting.Reason),
                    waiting.Since,
                    waiting.ExpectedUntil),
            Escalation: null,
            DueAt: task.DueAt,
            PrimaryActionCode: primaryActionCode,
            OverflowActionCodes: overflowActionCodes,
            // An unclaimed pool task genuinely has no assignee — omit rather than invent one.
            Assignee: Person(task.AssigneeUserId, actor, displayNames),
            Requester: Person(task.CreatedByUserId, actor, displayNames),
            // All four conditional containers are the SAME objects the capability list was derived from —
            // see the block that builds them. No condition is restated here, so none can drift.
            Checklist: checklistBlock,
            Subtasks: subtasks,
            Attachments: attachmentsBlock,
            ParentTaskItemId: task.ParentTaskItemId?.ToString(),
            Gates: BuildGates(
                task, actor, displayNames, approvalOutstanding, approvalRejected, reviewOutstanding, reviewRejected,
                reviewWithdrawn),
            // The engine's own spelling, straight through — the contract's PRIORITIES are that enum (BL-032).
            Priority: task.Priority.ToString(),
            Dependencies: dependencyList,
            RelatedRecords: relatedRecords,
            // Absent when nothing blocks. A terminal task offers no actions at all, so a blocker pointing at one
            // would break the contract's "every affected code is a disabled action" rule.
            BlockedState: effectiveBlockers.Count == 0
                ? null
                : new WorkItemBlockedStateDto(
                    Blocked: true,
                    AffectedActionCodes: reasonByAction.Keys.ToList(),
                    Blockers: effectiveBlockers),
            // Always emitted, because the capability is always declared: MOD-0024 owns the conversation, so the
            // feed exists even before anyone has said anything. Declared-and-empty is the valid state the
            // contract models; a HALF (one without the other) is what it rejects.
            Activity: activity,
            // Straight through — never DueAt. A plan write that stored the date but never showed it back would
            // be real on the server and invisible on the screen.
            PlannedDate: task.PlannedDate,
            /*
             * ⚠ ABSENT WHEN THE TYPE CANNOT BE RESOLVED, not fabricated. A task carrying an id whose type was
             * hard-deleted out from under it (which this module refuses to do, but another tenant tool might)
             * projects no type rather than an id with an empty name — a half-identity on screen is worse than
             * none, and this repository has paid for that shape before.
             */
            TaskType: resolvedType is { } taskType
                ? new WorkItemTaskTypeDto(
                    taskType.Id.ToString(),
                    taskType.Code,
                    taskType.Name,
                    /*
                     * The two halves of the outcome dictionary, already split by disposition so the dialog does
                     * not re-derive the filter. Null rather than an empty list when this type asks nothing —
                     * that absence IS the backward-compatible path, and the client reads it as "close the way
                     * you always did".
                     */
                    ToClosureOutcomes(taskType, TaskClosureDisposition.Completed),
                    ToClosureOutcomes(taskType, TaskClosureDisposition.Cancelled),
                    taskType.RequiresDeliverableOnCompletion)
                : null,
            Pool: ToPool(task, poolLabels),
            BusinessContext: businessContext,
            /*
             * Measured against the wall clock at PROJECTION time, and stated as a state rather than a countdown.
             * The reader's tab may outlive this answer; the absolute DueAt travels with it so the words on screen
             * can be re-derived, and no frozen day count is sent (see the DTO's own note, and the `ago` ban).
             *
             * BL-046 — EXCEPT once the work is closed. A finished task was still measured against today, so the
             * History list read "Completed · 11 days late" and would read "12 days late" tomorrow. Finished work
             * does not keep getting later. For a terminal task the clock stops at the moment it closed, which
             * makes the badge a fact about that task rather than a fact about today.
             *
             * The badge is NOT dropped: closing late is exactly what reporting wants to see. Freezing it keeps
             * the information and removes the lie.
             */
            SlaState: _sla.Resolve(task.DueAt, SlaReferenceInstant(task, terminal)),
            /*
             * The other half of BL-046, and it does not work alone. Freezing the STATE here while the client
             * still counted the days against today produced "-2 days LEFT" on a live screen — the count needs
             * the instant to measure from, so the instant travels.
             *
             * Only the REAL timestamp, never SlaReferenceInstant's now-fallback: a fabricated closing time would
             * freeze a lie instead of a fact. When it is genuinely absent the client says "closed late" without
             * a number rather than quoting one.
             */
            ClosedAt: terminal ? task.CompletedAt ?? task.CancelledAt : null,
            /*
             * WHAT WAS DECIDED, beside WHEN it ended. Resolved against the type's CURRENT dictionary, so an
             * outcome that has since been retired yields the bare code rather than a blank — see WorkItemClosureDto.
             */
            Closure: terminal ? ToClosure(task, resolvedType, fieldDefinitions, taskAttachments, _permissions) : null,
            /*
             * WHERE THIS CAME FROM — and it travels for a CLOSED task too, deliberately.
             *
             * The chip is a triage signal and the shell hides it on finished work; there is nothing to triage on
             * a task nobody has to pick up. But the DETAIL page of a closed task answers a different question —
             * what happened to this work — and "it came back twice before it was finished" is a real part of
             * that answer. Withholding the fact here would decide the second question with the first one's
             * reasoning, and the projection has no business doing that: it states what is true, the surface
             * decides what is worth showing. (Same split `closedAt` gets: emitted as fact, drawn selectively.)
             */
            Returned: ToReturned(transitions),
            /*
             * BL-439 — THE QUESTION WAS ANSWERED: who, when, and what they said. Derived from the log, like
             * `returned`, and only while it is still the latest word — a task parked again reads as waiting, not
             * as answered. Not on finished work: it is a triage signal for the holder, and the activity feed keeps
             * the answer for the record.
             */
            InquiryAnswer: terminal ? null : ToInquiryAnswer(task, transitions, actor, displayNames),
            // WP-TASK-CALENDAR-ENGINE-01 — the plan block, straight through, and the estimate left after it
            // (derived by the same rule the plan write answers with; never stored).
            PlannedStartAt: task.PlannedStartAt,
            PlannedDurationMinutes: task.PlannedDurationMinutes,
            RemainingMinutes: TaskPlanBlockRules.RemainingMinutes(task.EstimateHours, task.PlannedDurationMinutes),
            // MOD-0280-FU01 §19.2 — the container ⇔ the capability, both ways (null ⇒ omitted from the wire).
            TimeEntries: DeclaresTimeTracking
                ? new WorkItemTimeEntriesDto(
                    readerTime?.DraftMinutes.GetValueOrDefault(task.Id) ?? 0, spent.SubmittedMinutes, spent.ApprovedMinutes)
                : null,
            // The effort container, under the SAME condition ResolveCapabilities declares `taskContext` — the contract
            // requires the one with the other, and a task without its container is dropped from the board.
            Effort: task.EstimateHours is not null || spentHours != 0
                ? new WorkItemEffortDto(task.EstimateHours ?? 0m, spentHours)
                : null,
            /*
             * WHAT THE WORK IS. The form has collected these four since Phase 1 and none of them reached the
             * Task Center, so the detail page could say a task was fifteen days overdue without saying what it
             * asked for or when it was due. Each is omitted when absent rather than emitted empty — the screen
             * prints a row only for a fact that exists.
             */
            Summary: string.IsNullOrWhiteSpace(task.Description)
                ? null
                : WorkItemLabelDto.Display(task.Description),
            StartAt: task.StartAt,
            EstimateHours: task.EstimateHours,
            /*
             * ⚠ ONLY WHEN THERE IS SOMETHING TO SAY (2026-08-24, Tur B). The effort card compares spent against
             * estimate; a task with neither would otherwise get a card reading "0 / 0", which is the confident
             * zero this projection avoids everywhere else — it reads as "nobody has worked on this" rather than
             * "this is not being tracked".
             */
            // MOD-0280-FU01 D7 — the APPROVED time, never TaskItem.SpentHours (no writer, always 0).
            SpentHours: task.EstimateHours is null && spentHours == 0 ? null : spentHours,
            Tags: task.Tags is { Count: > 0 } ? task.Tags.ToList() : null,
            /*
             * WC-1 — the reader's own layer, or nothing at all.
             *
             * `ToPersonal` returns null when this reader has neither snoozed the task nor written a note, which is
             * most rows: an empty container on every item would put a personal layer on the wire for work nobody
             * has laid one over, and the screen would have to tell "no notes" apart from "no overlay" for no gain.
             */
            Personal: ToPersonal(personal),
            /*
             * ── The four settings the create form collected and no surface ever showed ──────────────────────
             *
             * Measured 2026-08-14: watchers, delegation policy, notification preferences and the reminder lead
             * were all written at creation and none of them reached the Task Center. `delegationAllowed` did not
             * appear anywhere in the client at all. They are projected here and NOT placed on any screen in the
             * same change — where each belongs is a design decision, and this round has already paid for the
             * habit of inventing a card for a field that arrived without one.
             */
            Watchers: watchers is { Count: > 0 }
                ? watchers
                    .Select(w => new WorkItemWatcherDto(
                        // Person(...) can return null only for a null id; a watcher always has one.
                        Person(w.UserId, actor, displayNames)!,
                        w.Role.ToString()))
                    .ToList()
                : null,
            // Straight through as a real bool: this task DOES express a delegation policy, so it says which one.
            // The DTO's nullable is for providers that have no such concept — not for this one.
            DelegationAllowed: task.DelegationAllowed,
            Notifications: new WorkItemNotificationsDto(
                task.EmailNotificationsEnabled,
                // NULL and EMPTY are different answers here — "nobody chose, so everything is sent" versus "the
                // owner chose nothing". Normalising either into the other would silence a task or invent a choice.
                task.NotifyOnEvents is null ? null : task.NotifyOnEvents.ToList()),
            ReminderLeadDays: task.ReminderLeadDays,
            // BL-016 — stated ONLY when the shell cannot work it out for itself; see the DTO for why the holder
            // and pool cases are deliberately silent.
            ViewerRelation: initiatorOnly ? WorkItemContract.ViewerRelationInitiator : null,
            ReviewMeetingPolicy: reviewMeetingPolicy,
            Offer: ToOffer(task, actor, displayNames),
            UpdatedAt: LastWrittenAt(task));
    }

    /// <summary>
    /// MOD-0024-FU01 §4.5 — when the task RECORD was last written, or created if nobody has written it since. Comments,
    /// watchers and links have their own records and do not move it.
    /// </summary>
    private static DateTimeOffset LastWrittenAt(TaskItem task) => task.UpdatedAt ?? task.CreatedAt;

    /// <summary>
    /// BL-509 — where an unaccepted request stands, for whoever is reading it: the sender ("waiting for an answer",
    /// "declined: …") and the person asked. Null for everything that is not an open request.
    /// </summary>
    private static WorkItemOfferDto? ToOffer(
        TaskItem task, WorkItemActor actor, IReadOnlyDictionary<Guid, string> displayNames)
    {
        if (task.AssignmentTarget != TaskAssignmentTarget.Offered
            || task.AssigneeUserId is not null
            || task.Lifecycle is TaskLifecycle.Done or TaskLifecycle.Cancelled)
        {
            return null;
        }

        if (task.OfferedToUserId is { } offeredTo)
        {
            // WHO was asked is for the sender and the person asked. Anybody else who may read the task (the
            // sender's own company, through the unit scope) learns that it waits for an answer, not whose —
            // naming a person across the company boundary is exactly what the sending key is granted for.
            return new WorkItemOfferDto("pending",
                TaskRequestPolicy.MaySeeAddressee(task, actor.UserId) ? Person(offeredTo, actor, displayNames) : null);
        }

        // Declined or withdrawn — and which one, and why, is the sender's to know: anybody else reading learns only
        // that the request is waiting for its sender.
        if (!TaskRequestPolicy.MaySeeDecline(task, actor.UserId))
        {
            return new WorkItemOfferDto("unaddressed");
        }

        return string.IsNullOrWhiteSpace(task.OfferDeclineReason)
            ? new WorkItemOfferDto("withdrawn")
            : new WorkItemOfferDto("declined", DeclineReason: WorkItemLabelDto.Display(task.OfferDeclineReason));
    }

    /// <summary>
    /// The reader's own overlay, or null when they have laid none over this task.
    ///
    /// <para>A PAST snooze is projected as no snooze at all: an expired park is over, and sending the stale date
    /// would have every client re-derive "is this still snoozed?" — the kind of decision the server is here to
    /// make. The notes still travel, so an overlay whose only content was an expired snooze collapses to null and
    /// the task carries no personal layer, which is exactly true.</para>
    /// </summary>
    /// <summary>
    /// MOD-0280-FU01 §16 D2 / §19.2 — the timer state, PER READER: <c>running</c> only on the reader's own running item,
    /// <c>inactive</c> on the reader's other own InProgress items, <c>notApplicable</c> on everything else — above all on
    /// another person's item, whoever that person is to the reader (no "who is running a timer" view, D11). <c>paused</c>
    /// is never emitted: there is no pause state (BL-237). Without time tracking declared, <c>notApplicable</c> throughout
    /// — the WC-1 contract refuses a running timer on an item that does not declare <c>timeTracking</c>.
    /// </summary>
    private string ResolveTimerState(TaskItem task, WorkItemActor actor, TaskReaderTime? readerTime)
    {
        if (!DeclaresTimeTracking || task.AssigneeUserId != actor.UserId || task.Lifecycle != TaskLifecycle.InProgress)
        {
            return WorkItemContract.NotApplicable;
        }

        return readerTime?.RunningTaskItemId == task.Id ? WorkItemContract.TimerRunning : WorkItemContract.TimerInactive;
    }

    private static WorkItemPersonalDto? ToPersonal(TaskPersonalOverlay? overlay)
    {
        if (overlay is null)
        {
            return null;
        }

        var snoozedUntil = overlay.SnoozedUntil > DateTimeOffset.UtcNow ? overlay.SnoozedUntil : null;
        var notes = overlay.Notes
            // Oldest first — the order they were written, which is the order they read in.
            .OrderBy(note => note.CreatedAt)
            .ThenBy(note => note.Id)
            .Select(note => new WorkItemPersonalNoteDto(note.Id.ToString(), note.Text, note.CreatedAt))
            .ToList();

        /*
         * ⚠ `Pinned` JOINS THE "IS THERE ANYTHING TO SAY" TEST. Without it a task whose ONLY personal state is
         * a pin would project `personal: null`, and the mark would vanish on the next read — which is the very
         * defect this column was added to fix.
         */
        return snoozedUntil is null && notes.Count == 0 && !overlay.Pinned
            ? null
            : new WorkItemPersonalDto(snoozedUntil, overlay.Pinned, notes);
    }

    /// <summary>
    /// When to measure the SLA from. For live work that is now; for closed work it is the moment it closed
    /// (BL-046), so a finished task cannot go on getting later every day it sits in History.
    ///
    /// <para>Cancelled falls back to CompletedAt and vice versa, and both fall back to now: a terminal task with
    /// no closing timestamp is old data, and measuring it from today is no worse than the state it was already
    /// in — whereas throwing would take the whole item off the surface.</para>
    /// </summary>
    private static DateTimeOffset SlaReferenceInstant(TaskItem task, bool terminal)
        => terminal
            ? task.CompletedAt ?? task.CancelledAt ?? DateTimeOffset.UtcNow
            : DateTimeOffset.UtcNow;

    /// <summary>
    /// A person reference for the projection. The id is always real; the display NAME is left null because Platform
    /// has no user-directory seam to resolve an AuthService user (the task's AssigneeUserId/CreatedByUserId are
    /// AuthService identities — MOD-0288's PersonReference has no UserId, so it cannot supply the name either).
    /// <c>IsCurrentUser</c> is the one thing the server can state for certain, letting the client render "Me"
    /// without any localized text crossing the wire.
    /// </summary>
    private static WorkItemPersonDto? Person(
        Guid? userId,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames)
    {
        if (userId is null || userId == Guid.Empty)
        {
            return null;
        }

        // An unresolved name stays NULL (and is omitted on the wire) rather than falling back to the id: a GUID
        // is not a person's name. The client shows "Me" for the caller and a name-unavailable label otherwise.
        var resolved = displayNames.TryGetValue(userId.Value, out var name) && !string.IsNullOrWhiteSpace(name)
            ? name
            : null;

        return new WorkItemPersonDto(
            userId.Value.ToString(),
            DisplayName: resolved,
            IsCurrentUser: userId == actor.UserId);
    }

    /// <summary>
    /// The declared capability list, derived from the containers that will actually be emitted.
    ///
    /// <para><b>Every parameter is the emitted object itself, not a condition that reproduces it.</b> That is the
    /// whole design: the contract drops an item that declares a capability without its container or carries a
    /// container without its capability, and the only durable way to keep the two in step is to stop writing the
    /// condition twice. <c>dependencies</c> is why — its container shipped in BL-028, its capability was never
    /// added, and every task with a dependency has been invisible on the surface ever since.</para>
    /// </summary>
    private static IReadOnlyList<string> ResolveCapabilities(
        IReadOnlyList<WorkItemDependencyDto>? dependencies,
        WorkItemChecklistDto? checklist,
        WorkItemSubtasksDto? subtasks,
        WorkItemBusinessContextDto? businessContext,
        decimal? estimateHours,
        decimal spentHours,
        IReadOnlyList<WorkItemRelatedRecordDto>? relatedRecords,
        WorkItemAttachmentsDto? attachments,
        bool timeTracking = false)
    {
        // Unconditional: MOD-0024 owns planning and execution for every task it projects.
        var capabilities = new List<string> { "planning", "execution" };

        if (businessContext is not null)
        {
            capabilities.Add("businessContext");
        }

        if (checklist is not null)
        {
            capabilities.Add("checklist");
        }

        if (subtasks is not null)
        {
            capabilities.Add("subtasks");
        }

        // MOD-0024 Slice ATT-1 — same "declared for every task, run or no run" rule checklist follows: the
        // container is never null on MOD-0024's own projection (ToAttachments never returns null), so this is
        // effectively unconditional for this provider, exactly like checklist above.
        if (attachments is not null)
        {
            capabilities.Add("attachments");
        }

        if (dependencies is not null)
        {
            capabilities.Add("dependencies");
        }

        /*
         * MOD-0357 S1 — DATA-DRIVEN like `checklist`/`businessContext`, not unconditional like `subtasks`: a
         * task with no linked records gets no capability and no container, ever (AC4). Declared only when at
         * least one link resolved to a real record — the same "a capability is a promise the card has
         * something to show" rule every conditional capability here already follows.
         */
        if (relatedRecords is not null)
        {
            capabilities.Add("relatedRecords");
        }

        /*
         * ⚠ `taskContext` — THE EFFORT CARD'S GATE (2026-08-24, Tur B).
         *
         * Declared only when the task actually carries effort figures, for the same reason `businessContext`
         * and `checklist` are conditional: a capability is a promise that the card has something to show. A
         * task nobody estimated and nobody logged against gets no card rather than a card of zeroes.
         */
        if (estimateHours is not null || spentHours != 0)
        {
            capabilities.Add("taskContext");
        }

        /*
         * Activity is declared UNCONDITIONALLY, and its container is emitted unconditionally to match. MOD-0024 is
         * the source of its own comments, so the feed exists for every task whether or not anyone has written in
         * it yet. Declaring it only when comments exist would hide the composer on exactly the tasks nobody has
         * commented on, which is where it is needed most.
         *
         * What the feed does NOT contain is a lifecycle event log: none exists, and deriving one from the
         * timestamps a task happens to carry would omit accept/plan/claim/release/inquire silently.
         */
        capabilities.Add("activity");

        /*
         * MOD-0280-FU01 §5.1 item 3 — `timeTracking`, with its `timeEntries` container, only when the switch is on (T2).
         * Declared for every task then: the card shows the task's approved and submitted totals whoever reads it.
         */
        if (timeTracking)
        {
            capabilities.Add("timeTracking");
        }

        return capabilities;
    }

    /// <summary>
    /// Checklist items keep the label FORM they were authored with: a template item stays a resource key so it
    /// localizes, an ad-hoc item the user typed becomes display text. Emitting a resource label for typed text is
    /// what puts a raw key on screen.
    /// </summary>
    /// <summary>
    /// A task that has no run yet — an empty list at version 0.
    ///
    /// <para><b>Version 0 is load-bearing, not a placeholder.</b> The add endpoint reads it as "no run exists,
    /// create one", which is exactly the branch <c>AddChecklistItemHandler</c> already takes when it finds none.
    /// Sending version 1 would claim a document that is not there, and the first add would then look like a lost
    /// expected-version race to a user who is the only person on the page.</para>
    /// </summary>
    private static readonly WorkItemChecklistDto EmptyChecklist = new([], Version: 0);

    private static WorkItemChecklistDto ToChecklist(
        ChecklistRun run, WorkItemActor actor, IReadOnlyList<TaskAttachment> attachments)
        => new(run.Items
            .OrderBy(item => item.SortOrder)
            .Select(item => new WorkItemChecklistItemDto(
                Id: item.Code,
                Label: item.LabelResourceKey is { Length: > 0 } key
                    ? WorkItemLabelDto.Resource(key)
                    : WorkItemLabelDto.Display(item.LabelText ?? string.Empty),
                Completed: item.Completed,
                Required: item.Requirement != ChecklistItemRequirement.Optional,
                Blocking: item.Requirement == ChecklistItemRequirement.Blocking,
                EvidenceRequired: item.EvidenceRequired,
                /*
                 * The SAME test the write handlers apply, evaluated once here so the screen can be honest about
                 * what it offers. A null author — a row older than the field, or one instantiated from a template
                 * — is somebody else's, and reads as not editable.
                 *
                 * This is a courtesy, not the guard. The endpoints refuse independently and would refuse just as
                 * firmly if this line said true for everything; drawing a control that the server will reject is
                 * simply a worse way to tell someone the answer.
                 */
                Editable: item.AddedByUserId is not null && item.AddedByUserId == actor.UserId,
                // MOD-0024 Slice ATT-1 — computed from the same batched attachments read, never a per-item query.
                EvidenceCount: attachments.Count(a =>
                    a.Kind == TaskAttachmentKind.Evidence
                    && string.Equals(a.ChecklistRunItemCode, item.Code, StringComparison.Ordinal))))
            .ToList(),
            Version: run.Version);

    /// <summary>MOD-0024 Slice ATT-1 — never null; an empty <see cref="TaskAttachment"/> list still projects a
    /// container with zero items (the same "declared-and-empty" rule <c>ToChecklist</c>'s caller follows).</summary>
    private static WorkItemAttachmentsDto ToAttachments(
        IReadOnlyList<TaskAttachment> attachments, WorkItemActor actor, IReadOnlyDictionary<Guid, string> displayNames)
        => new(attachments
            .OrderByDescending(a => a.UploadedAt)
            .Select(a => new WorkItemAttachmentDto(
                Id: a.Id.ToString(),
                FileName: a.FileName,
                MediaType: a.MediaType,
                ByteSize: a.ByteSize,
                Kind: a.Kind.ToString(),
                Note: a.Note,
                UploadedBy: Person(a.UploadedByUserId, actor, displayNames),
                UploadedAt: a.UploadedAt,
                ChecklistItemId: a.ChecklistRunItemCode))
            .ToList());

    /// <summary>
    /// Subtasks in the contract's own vocabulary. MOD-0024 is their source, so the mode is `full`: they are
    /// created and completed here rather than deep-linked elsewhere.
    /// </summary>

    /// <summary>
    /// What must happen before this work may proceed, and where that stands — REPORTED, never decided here.
    ///
    /// <para>Approval status is read from what MOD-0023 says about the instance, not from
    /// <c>ApprovalRequired</c>: that flag records only that approval was ASKED FOR. Deriving status from it is
    /// exactly the mistake that once left an approved task still showing as waiting.</para>
    ///
    /// <para>Review status is read the SAME way, from the review instance (Faz 3b). It used to be derived from
    /// <c>task.Lifecycle == PendingReview</c>, which is the same mistake in the same shape: the lifecycle records
    /// that the work was HANDED OVER, never what came back, so a released review and a refused one were both
    /// reported as "pending" and neither could ever be told from the other.</para>
    ///
    /// <para>Review's decider is a CANDIDATE hint, exactly like approval's manager: it is who the requester
    /// suggested, and MOD-0023/MOD-0018 decide who may actually act. It is never who DID review — that answer
    /// belongs to the instance.</para>
    /// </summary>
    private static WorkItemGatesDto BuildGates(
        TaskItem task,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames,
        bool approvalOutstanding,
        bool approvalRejected,
        bool reviewOutstanding,
        bool reviewRejected,
        bool reviewWithdrawn = false)
    {
        var approvalStatus = !task.ApprovalRequired ? GateNotRequired
            : approvalRejected ? GateRejected
            : approvalOutstanding ? GatePending
            // Required, not outstanding and not refused: MOD-0023 released it.
            : GateApproved;

        var reviewStatus = !task.ReviewRequired ? GateNotRequired
            // D2-FIX3 — a WITHDRAWN review (a hand-over took it back) sends the work back like a refusal does, but nobody
            // refused anything: it is required again, never "rejected".
            : reviewWithdrawn ? GateRequired
            : reviewRejected ? GateRejected
            // Sitting with a reviewer right now — an instance exists and MOD-0023 has not answered it.
            : reviewOutstanding && task.ReviewWorkflowInstanceId is not null ? GatePending
            // Declared, but the work has not been submitted yet: no instance, so nobody is holding it.
            : task.ReviewWorkflowInstanceId is null ? GateRequired
            // Required, not outstanding and not refused: MOD-0023 released it.
            : GateApproved;

        return new WorkItemGatesDto(
            Approval: new WorkItemGateDto(
                task.ApprovalRequired,
                approvalStatus,
                // A CANDIDATE approver hint (MOD-0018/MOD-0023 resolve real authority) — a typed identity, so the
                // client can render a person instead of a raw id, and null when there is none.
                Person(task.ApprovalManagerUserId, actor, displayNames)),
            Review: new WorkItemGateDto(
                task.ReviewRequired,
                reviewStatus,
                Person(task.ReviewerCandidateUserId, actor, displayNames)));
    }

    /// <summary>
    /// The configurable values, grouped into the sections their definitions declare.
    ///
    /// <para><b>The label source split is carried straight through.</b> A SYSTEM definition names a resource key
    /// and becomes a <c>resource</c> label; a TENANT definition carries the administrator's own words and becomes
    /// a <c>display</c> one. Collapsing them is how a raw key reaches the screen, which this codebase has done
    /// once already — the contract models both forms precisely so it never has to happen again.</para>
    ///
    /// <para><b>Nothing is invented for a value whose definition cannot be read.</b> It keeps its value and is
    /// grouped under an "unfiled" section with no title, rather than being dropped (the data exists and the API
    /// returns it) or labelled with its own code (a raw code where a heading belongs).</para>
    /// </summary>
    private static WorkItemBusinessContextDto? ToBusinessContext(
        TaskItem task,
        IReadOnlyDictionary<string, TaskFieldDefinition>? definitions,
        // BL-024 Phase 2 — who is asking. Threaded rather than resolved here: the provider already receives the
        // actor for action enablement, and a second source of "who" would be a second answer.
        IActorPermissionContext actor)
    {
        if (task.FieldValues.Count == 0)
        {
            return null;
        }

        var catalogue = definitions ?? new Dictionary<string, TaskFieldDefinition>(StringComparer.OrdinalIgnoreCase);

        var grouped = task.FieldValues
            .Select(value => (Value: value, Definition: catalogue.GetValueOrDefault(value.DefinitionCode)))
            // A definition with no section, and a value with no definition at all, both land in one unnamed
            // group rather than inventing a heading nobody wrote.
            .GroupBy(pair => pair.Definition?.Section?.Trim() is { Length: > 0 } section ? section : null)
            .OrderBy(group => group.Key is null)             // the unfiled group goes last
            .ThenBy(group => group.Min(pair => pair.Definition?.SortOrder ?? int.MaxValue))
            .ThenBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
            /*
             * The contract caps sections at six and the catalogue enforces that at the WRITE — but older data
             * predates the rule, so the projection defends itself too. Taking the first six is the one exit that
             * keeps the item on the surface: exceeding the cap makes validateItems drop the WHOLE task, values
             * and title and actions with it.
             */
            .Take(TaskFieldDefinitionRules.MaxSections)
            .Select(group => new WorkItemBusinessSectionDto(
                group.Key is { } title
                    // A section name is something a tenant administrator typed. It is content, not a key we own.
                    ? WorkItemLabelDto.Display(title)
                    : WorkItemLabelDto.Resource(SectionUnfiledKey),
                group
                    .OrderBy(pair => pair.Definition?.SortOrder ?? int.MaxValue)
                    .ThenBy(pair => pair.Value.DefinitionCode, StringComparer.OrdinalIgnoreCase)
                    .Select(pair => ToBusinessField(pair.Value, pair.Definition, actor))
                    .ToList())
            )
            .ToList();

        return new WorkItemBusinessContextDto(grouped);
    }

    private static WorkItemBusinessFieldDto ToBusinessField(
        TaskFieldValue value,
        TaskFieldDefinition? definition,
        IActorPermissionContext actor)
    {
        /*
         * BL-024 Phase 2 — the SECOND read path, and the reason the decision is a shared rule rather than a line
         * of code in the mapper.
         *
         * The Tasks detail response and this projection are two different DTOs built by two different files, and
         * a field hidden in one and shown in the other is not half-fixed — it is not fixed. Both ask
         * TaskFieldAccessRules the same question.
         *
         * The contract enforces the outcome too: REDACTED_VALUE_MUST_BE_OMITTED fails any fixture that ships
         * `redacted: true` alongside a value, so a regression here is caught by the browser's own validator and
         * not only by a server test.
         */
        var visible = TaskFieldAccessRules.CanView(value, definition, actor);

        return new WorkItemBusinessFieldDto(
            ResolveFieldLabel(definition),
            // The CONTRACT's spelling, not the enum's. The two vocabularies were declared to match value-for-value
            // on purpose; shipping PascalCase here is the shape that has cost this module twice.
            value.ValueType.ToString().ToLowerInvariant(),
            // OMITTED, never sent-and-hidden: the contract rejects a redacted field that still carries its value.
            visible ? value.Value : null,
            definition?.Importance == TaskFieldImportance.Primary ? "primary" : "secondary",
            Redacted: !visible);
    }

    /// <summary>
    /// The label, from whichever source the definition has — and NEITHER is a fallback for the other.
    ///
    /// <para>A value whose definition cannot be read (retired and since purged, or written before the catalogue
    /// existed) gets a stated "unknown field" label rather than its own code. The code is an identifier, not a
    /// name, and printing one where a heading belongs is the defect this split exists to prevent.</para>
    /// </summary>
    private static WorkItemLabelDto ResolveFieldLabel(TaskFieldDefinition? definition)
    {
        if (definition?.LabelText is { Length: > 0 } text)
        {
            return WorkItemLabelDto.Display(text);
        }

        return definition?.LabelResourceKey is { Length: > 0 } key
            ? WorkItemLabelDto.Resource(key)
            : WorkItemLabelDto.Resource(FieldUnknownKey);
    }

    /// <summary>
    /// MOD-0357 S1 — `relatedRecords`, resolved for the WHOLE page in a fixed number of calls: one
    /// <c>RecordLink</c> read per direction, then one resolver call per distinct far-side module code —
    /// never one call per task and never one per link. Contract limit (20, `fixture-contract.js`
    /// <c>maxRelatedRecords</c>) is applied per task, last.
    /// </summary>
    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<WorkItemRelatedRecordDto>>> ResolveRelatedRecordsAsync(
        IReadOnlyList<Guid> taskIds, CancellationToken ct)
    {
        if (_recordLinks is null || _relatedRecordResolvers is null || taskIds.Count == 0)
        {
            return new Dictionary<Guid, IReadOnlyList<WorkItemRelatedRecordDto>>();
        }

        var bySource = await _recordLinks.ListBySourceAsync(taskIds, ct);
        var byTarget = await _recordLinks.ListByTargetAsync(taskIds, ct);
        // A link could — in principle — name the same task on both ends; DistinctBy(Id) is what keeps that
        // case from being counted twice rather than assuming it cannot happen.
        var links = bySource.Concat(byTarget).DistinctBy(link => link.Id).ToList();
        if (links.Count == 0)
        {
            return new Dictionary<Guid, IReadOnlyList<WorkItemRelatedRecordDto>>();
        }

        // Every (thisTaskId, farModuleCode, farRecordId, linkType) triple this page needs, from EITHER side of
        // EITHER direction. A task can be the source of one link and the target of another.
        var perTask = new List<(Guid TaskId, string FarModuleCode, Guid FarRecordId, string LinkType)>();
        var taskIdSet = taskIds.ToHashSet();
        foreach (var link in links)
        {
            if (taskIdSet.Contains(link.SourceRecordId))
            {
                perTask.Add((link.SourceRecordId, link.TargetModuleCode, link.TargetRecordId, link.LinkType));
            }

            if (taskIdSet.Contains(link.TargetRecordId))
            {
                perTask.Add((link.TargetRecordId, link.SourceModuleCode, link.SourceRecordId, link.LinkType));
            }
        }

        // ONE resolver call per distinct far-side module code, batched with every id that module needs across
        // the WHOLE page — the N+1 this method exists to avoid.
        var resolvedByModule = new Dictionary<string, IReadOnlyDictionary<Guid, RelatedRecordSummary>>(StringComparer.Ordinal);
        var missingResolverModules = new HashSet<string>(StringComparer.Ordinal);
        foreach (var moduleCode in perTask.Select(x => x.FarModuleCode).Distinct(StringComparer.Ordinal))
        {
            if (!_relatedRecordResolvers.TryGet(moduleCode, out var resolver))
            {
                missingResolverModules.Add(moduleCode);
                continue;
            }

            var idsForModule = perTask
                .Where(x => x.FarModuleCode == moduleCode)
                .Select(x => x.FarRecordId)
                .Distinct()
                .ToList();
            resolvedByModule[moduleCode] = await resolver.ResolveAsync(idsForModule, ct);
        }

        if (missingResolverModules.Count > 0 && _logger is not null)
        {
            /*
             * Reportable, not fatal (pack §, "çözücüsü olmayan modül kodu... uydurma başlık yok"): every link
             * naming an unresolvable module code is dropped below, and this is the one line that says so —
             * once per module code per page read, not once per link, so a busy page cannot flood the log.
             */
            _logger.LogWarning(
                "relatedRecords: no IRelatedRecordResolver registered for module code(s) {ModuleCodes}; "
                + "{LinkCount} link(s) referencing them were dropped rather than shown with an invented title.",
                string.Join(", ", missingResolverModules), perTask.Count(x => missingResolverModules.Contains(x.FarModuleCode)));
        }

        var byTask = new Dictionary<Guid, IReadOnlyList<WorkItemRelatedRecordDto>>();
        foreach (var group in perTask.GroupBy(x => x.TaskId))
        {
            var rows = new List<WorkItemRelatedRecordDto>();
            foreach (var (_, farModuleCode, farRecordId, _) in group)
            {
                if (rows.Count >= WorkItemContract.MaxRelatedRecords)
                {
                    break;
                }

                // Dangling (deleted, cross-tenant, retired) or an unregistered module code: DROPPED, never
                // rendered as "a task" with no name behind it — the same rule this file already applies to a
                // dependency edge whose far end cannot be read.
                if (!resolvedByModule.TryGetValue(farModuleCode, out var resolved)
                    || !resolved.TryGetValue(farRecordId, out var summary))
                {
                    continue;
                }

                rows.Add(new WorkItemRelatedRecordDto(
                    Id: farRecordId.ToString(), Type: farModuleCode, Title: summary.Title, Link: summary.Link));
            }

            // Data-driven (AC4): a task whose every link dropped gets NO container, same as a task with none.
            if (rows.Count > 0)
            {
                byTask[group.Key] = rows;
            }
        }

        return byTask;
    }

    /// <summary>
    /// MOD-0357 S4 — the "reviewMeeting"-type link, per task, plus the linked meeting's own <c>StartAt</c> for
    /// <c>scheduledAt</c>. A SEPARATE target-side read from <see cref="ResolveRelatedRecordsAsync"/>'s own
    /// (that method's <c>byTarget</c> is local to it and already resolved into titles, not raw links) — one
    /// extra indexed query for the whole page, not one per task.
    /// </summary>
    private async Task<IReadOnlyDictionary<Guid, (RecordLink Link, Meeting? Meeting)>> ResolveReviewMeetingLinksAsync(
        IReadOnlyList<Guid> taskIds, CancellationToken ct)
    {
        if (_recordLinks is null || taskIds.Count == 0)
        {
            return new Dictionary<Guid, (RecordLink Link, Meeting? Meeting)>();
        }

        var links = await _recordLinks.ListByTargetAsync(taskIds, ct);
        var reviewLinks = links
            .Where(link => link.LinkType == RecordLinkTypes.ReviewMeeting
                            && link.SourceModuleCode == RecordLinkModuleCodes.Meetings)
            // A task may in principle collect more than one over time if a prior one was soft-deleted; K3 keeps
            // exactly one LIVE link per task, so the live set here is at most one per task already — first is
            // fine, and there is no created-at field to prefer a "latest" by.
            .ToList();
        if (reviewLinks.Count == 0)
        {
            return new Dictionary<Guid, (RecordLink Link, Meeting? Meeting)>();
        }

        var meetingsById = new Dictionary<Guid, Meeting>();
        if (_meetings is not null)
        {
            var meetingIds = reviewLinks.Select(link => link.SourceRecordId).Distinct().ToList();
            meetingsById = (await _meetings.ListByIdsAsync(meetingIds, ct)).ToDictionary(m => m.Id);
        }

        return reviewLinks.ToDictionary(
            link => link.TargetRecordId,
            link => (link, meetingsById.TryGetValue(link.SourceRecordId, out var meeting) ? meeting : null));
    }

    private static WorkItemSubtasksDto ToSubtasks(
        IReadOnlyList<TaskItem> children,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames)
        => new("full", children
            .Select(child => new WorkItemSubtaskDto(
                Id: child.Id.ToString(),
                Title: child.Title,
                /*
                 * The SHARED vocabulary, not a second copy of it. TaskBlockingRules.StateOf is where
                 * lifecycle → contract-state is decided (cancelled is its own value and never folded into
                 * not-started, because called-off work is not waiting to begin). This switch was written out
                 * again here, character-for-character; the browser now reads `in-progress` to say "already
                 * running", so a drift between the two spellings would make that sentence count the wrong
                 * children.
                 */
                Status: TaskBlockingRules.StateOf(child),
                // A subtask carries its OWN holder and date; without them the row can only repeat its title,
                // and "who is doing this and by when" is the reason to look at the list at all.
                Assignee: Person(child.AssigneeUserId, actor, displayNames),
                DueAt: child.DueAt,
                // Same rule as the parent's own cancel action, applied to the SUBTASK's requester. Terminal work
                // cannot be called off again — it has already stopped.
                CanCancel: child.Lifecycle is not (TaskLifecycle.Done or TaskLifecycle.Cancelled)
                    && ((child.CreatedByUserId is not null && child.CreatedByUserId == actor.UserId)
                        || actor.Has(TaskPermissions.Delete))))
            .ToList());

    /// <summary>
    /// Every edge touching this task, in BOTH directions: what it waits on (<c>pred</c>) and what waits on it
    /// (<c>succ</c>). Both, because "who am I holding up" is as much a part of the picture as "who is holding me
    /// up", and only the shell knows which of the two the reader is looking for.
    ///
    /// <para>An edge whose far end cannot be read is DROPPED. A row that can only say "a task" is worse than no
    /// row: it asserts a dependency exists without letting anyone check it.</para>
    /// </summary>
    private static IReadOnlyList<WorkItemDependencyDto> ToDependencies(
        TaskItem task,
        IReadOnlyList<TaskDependency> edges,
        IReadOnlyDictionary<Guid, TaskItem>? edgeTasks)
    {
        if (edges.Count == 0 || edgeTasks is null)
        {
            return [];
        }

        var result = new List<WorkItemDependencyDto>();
        foreach (var edge in edges)
        {
            var isPredecessorEdge = edge.TaskItemId == task.Id;
            var otherId = isPredecessorEdge ? edge.DependsOnTaskItemId : edge.TaskItemId;
            if (!edgeTasks.TryGetValue(otherId, out var other))
            {
                continue;
            }

            result.Add(new WorkItemDependencyDto(
                Id: edge.Id.ToString(),
                // The other task's title is text a person typed, so it crosses as a DISPLAY label.
                Title: WorkItemLabelDto.Display(other.Title),
                Type: edge.DependencyType.ToString(),
                State: TaskBlockingRules.StateOf(other),
                Direction: isPredecessorEdge ? "pred" : "succ",
                // Only an edge this task WAITS on can block it, and only while its predecessor is unsatisfied.
                Blocking: isPredecessorEdge && !TaskBlockingRules.IsSatisfied(edge.DependencyType, other)));
        }

        return result;
    }

    /// <summary>
    /// The blockers this task actually has right now: unsatisfied PREDECESSOR edges only. Each one names the task
    /// in the way, the edge type, and which action it stops, so the client can build a typed sentence without any
    /// localized text crossing the wire.
    /// </summary>
    private static IReadOnlyList<WorkItemBlockerDto> ResolveBlockers(
        TaskItem task,
        IReadOnlyList<TaskDependency> edges,
        IReadOnlyDictionary<Guid, TaskItem>? edgeTasks,
        IReadOnlyList<TaskItem> children)
    {
        /*
         * ORDER MATTERS: dependencies first, then open subtasks. The handler checks the two gates in the same
         * order, and the button's reason is taken from the first blocker on that action — so the reason on screen
         * and the reason in the 409 are the same fact.
         *
         * One blocker PER open subtask, never one summarising them. A blocker names the thing in the way; a
         * bundled "3 subtasks are open" would lose which three, and the client already derives the count from
         * blockers.length.
         */
        return [.. DependencyBlockers(task, edges, edgeTasks), .. SubtaskBlockers(children)];
    }

    /// <summary>
    /// BL-035 — every subtask that is neither done nor cancelled. <c>DependencyType</c> stays null: this is not an
    /// edge, and the DTO left those three fields optional for exactly this case.
    /// </summary>
    private static IReadOnlyList<WorkItemBlockerDto> SubtaskBlockers(IReadOnlyList<TaskItem> children)
        => TaskBlockingRules.OpenSubtasksBlockingCompletion(children)
            .Select(child => new WorkItemBlockerDto(
                Code: WorkAggregationReasonCodes.SubtaskBlocked,
                // The child's own title, so the parent's banner names it — text a person typed, hence display.
                Label: WorkItemLabelDto.Display(child.Title),
                TaskItemId: child.Id.ToString(),
                DependencyType: null,
                AffectedActionCode: TaskBlockingRules.CompleteActionCode))
            .ToList();

    private static IReadOnlyList<WorkItemBlockerDto> DependencyBlockers(
        TaskItem task,
        IReadOnlyList<TaskDependency> edges,
        IReadOnlyDictionary<Guid, TaskItem>? edgeTasks)
    {
        if (edges.Count == 0 || edgeTasks is null)
        {
            return [];
        }

        return edges
            .Where(edge => edge.TaskItemId == task.Id)
            .Select(edge => (Edge: edge, Other: edgeTasks.GetValueOrDefault(edge.DependsOnTaskItemId)))
            .Where(pair => pair.Other is not null
                           && !TaskBlockingRules.IsSatisfied(pair.Edge.DependencyType, pair.Other))
            .Select(pair => new WorkItemBlockerDto(
                Code: WorkAggregationReasonCodes.DependencyBlocked,
                Label: WorkItemLabelDto.Display(pair.Other!.Title),
                TaskItemId: pair.Other.Id.ToString(),
                DependencyType: pair.Edge.DependencyType.ToString(),
                AffectedActionCode: TaskBlockingRules.AffectedActionCode(pair.Edge.DependencyType)))
            .ToList();
    }

    /// <summary>
    /// ONE feed, two kinds, newest first — what happened and what people said about it, read together.
    ///
    /// <para><b>Merged here rather than by the client</b>, because "newest first" has to be decided once. Both
    /// repositories already order their own half by <c>CreatedAt</c> with the same <c>Id</c> tie-break, so this
    /// re-sorts the union by the identical key and the two halves interleave exactly where their timestamps say
    /// they should. A client stitching two pre-sorted lists would have to re-derive that rule, and the day the two
    /// rules disagreed the feed would silently reorder itself.</para>
    ///
    /// <para>An event carries NO text: its sentence is built in the reader's language from the codes in
    /// <see cref="WorkItemActivityEventDto"/>. A comment carries no event. Neither half fakes the other's shape.</para>
    /// </summary>
    /// <summary>
    /// The recorded field changes, FILTERED FOR THIS READER.
    ///
    /// <para>⚠ THE BACK DOOR THIS CLOSES. BL-024 hides a configurable field's VALUE from a caller without its
    /// view permission — and a history that reported "changed X from 45.000 to 52.000" would hand the same value
    /// back through a different door. The rule is asked HERE, on the server, through the same
    /// <c>TaskFieldAccessRules</c> the value goes through, so the two answers cannot drift.</para>
    ///
    /// <para>A field the reader may not see keeps its ROW and loses everything else — including its NAME, which
    /// leaks on its own ("Salary band" tells you the task carries salary data). What remains is that somebody
    /// edited something at that moment, which the entry's actor and timestamp already say. Dropping the row
    /// instead would make a person with fewer permissions see a DIFFERENT history rather than a shorter one, and
    /// the count on screen would disagree between two readers of the same task.</para>
    /// </summary>
    private static IReadOnlyList<WorkItemFieldChangeDto>? ToFieldChanges(
        IReadOnlyList<TaskFieldChange>? changes,
        IReadOnlyDictionary<string, TaskFieldDefinition>? definitions,
        IActorPermissionContext actor)
    {
        if (changes is null || changes.Count == 0)
        {
            return null;
        }

        var catalogue = definitions ?? new Dictionary<string, TaskFieldDefinition>(StringComparer.OrdinalIgnoreCase);

        return changes.Select(change =>
        {
            /*
             * Only a CONFIGURABLE field can be restricted — the built-in ones (a due date, a priority) are part
             * of every task and carry no per-field permission. Treating them as unrestricted here is not a
             * shortcut: there is no rule to consult, and inventing one would hide facts nobody classified.
             */
            if (change.Field != TaskFieldChangeCodes.CustomField)
            {
                return new WorkItemFieldChangeDto(
                    change.Field, Label: null, change.From, change.To, change.ValuesOmitted);
            }

            var definition = change.DefinitionCode is null
                ? null
                : catalogue.GetValueOrDefault(change.DefinitionCode);

            /*
             * The value the rule is asked about is a RECONSTRUCTED one, carrying the definition code and the
             * classification the definition declares. The stored history row is not a TaskFieldValue and never
             * was; what matters is that the same rule sees the same two inputs it sees on the read path.
             *
             * When the definition is gone (retired and purged), CanView falls back to the value's own
             * classification — and a history row has none, so it is treated as the classification the definition
             * WOULD have carried is unknown. Fail closed: unknown means redacted.
             */
            if (definition is null)
            {
                return new WorkItemFieldChangeDto(
                    Field: null, Label: null, From: null, To: null,
                    ValuesOmitted: change.ValuesOmitted, Redacted: true);
            }

            var probe = new TaskFieldValue
            {
                DefinitionCode = definition.Code,
                ValueType = definition.ValueType,
                Classification = definition.Classification
            };

            return TaskFieldAccessRules.CanView(probe, definition, actor)
                ? new WorkItemFieldChangeDto(
                    change.Field, ResolveFieldLabel(definition), change.From, change.To, change.ValuesOmitted)
                : new WorkItemFieldChangeDto(
                    Field: null, Label: null, From: null, To: null,
                    ValuesOmitted: change.ValuesOmitted, Redacted: true);
        }).ToList();
    }

    /// <summary>
    /// The RETURN signal, derived from the history this page has ALREADY read.
    ///
    /// <para>⚠ NO REPOSITORY CALL. <c>transitions</c> is the list <c>GetWorkItemsAsync</c> batched for the whole
    /// page in one read (see the comment on that read), and it is already a parameter here because the activity
    /// feed needs it. Asking a repository for the same rows again would put an N+1 back across every row on
    /// screen — the exact cost that batch exists to avoid — for a fact already in memory.</para>
    ///
    /// <para>The LAST return, not the first: a task returned twice is telling the story of the most recent one,
    /// and the count beside it says the earlier ones happened.</para>
    /// </summary>
    private static WorkItemReturnedDto? ToReturned(IReadOnlyList<TaskTransition>? transitions)
    {
        if (transitions is not { Count: > 0 })
        {
            return null;
        }

        var returns = transitions
            .Where(transition => transition.Kind == TaskTransitionKind.Returned)
            .ToList();

        if (returns.Count == 0)
        {
            // The overwhelming majority. Null rather than a zero-count object: "never returned" is an absence,
            // and an object saying `count: 0` is a signal that has to be inspected before it can be ignored.
            return null;
        }

        var latest = returns.MaxBy(transition => transition.CreatedAt)!;

        return new WorkItemReturnedDto(
            latest.CreatedAt,
            /*
             * DISPLAY, never a resource key: this is the returner's own sentence. Omitted when blank rather than
             * sent as an empty label — the handler requires a reason, so a blank one means a row written before
             * that rule or by something else, and an empty quotation reads as though nobody said anything.
             */
            string.IsNullOrWhiteSpace(latest.Reason) ? null : WorkItemLabelDto.Display(latest.Reason),
            returns.Count);
    }

    /// <summary>
    /// BL-439 — the latest ANSWER to a question this task was parked on, while it is still the latest word.
    ///
    /// <para>Null when the task is waiting right now (a new question is open, and the old answer is history), when
    /// it was never answered, or when it was parked again after the last answer.</para>
    /// </summary>
    private static WorkItemInquiryAnswerDto? ToInquiryAnswer(
        TaskItem task,
        IReadOnlyList<TaskTransition>? transitions,
        WorkItemActor actor,
        IReadOnlyDictionary<Guid, string> displayNames)
    {
        if (task.Lifecycle == TaskLifecycle.Waiting || transitions is not { Count: > 0 })
        {
            return null;
        }

        var latestAnswer = transitions
            .Where(transition => transition.Kind == TaskTransitionKind.InquiryAnswered)
            .MaxBy(transition => transition.CreatedAt);
        if (latestAnswer is null)
        {
            return null;
        }

        var latestWait = transitions
            .Where(transition => transition.Kind == TaskTransitionKind.Waiting)
            .MaxBy(transition => transition.CreatedAt);
        if (latestWait is not null && latestWait.CreatedAt > latestAnswer.CreatedAt)
        {
            return null;
        }

        return new WorkItemInquiryAnswerDto(
            latestAnswer.CreatedAt,
            Person(latestAnswer.ActorUserId, actor, displayNames),
            string.IsNullOrWhiteSpace(latestAnswer.Reason) ? null : WorkItemLabelDto.Display(latestAnswer.Reason));
    }

    /// <summary>
    /// The outcomes a type offers for ONE closure, as the picker's rows — or NULL when it offers none.
    ///
    /// <para>Null rather than an empty list, and the difference is load-bearing: the client reads absence as "this
    /// type asks nothing, close it the way you always did", which is the state every task type written before the
    /// dictionary existed is in. An empty array would promise a picker and then draw no rows.</para>
    /// </summary>
    private static IReadOnlyList<WorkItemClosureOutcomeDto>? ToClosureOutcomes(
        TaskType type, TaskClosureDisposition disposition)
    {
        var offered = TaskTypeRules.OutcomesFor(type, disposition);
        return offered.Count == 0
            ? null
            : offered
                .Select(outcome => new WorkItemClosureOutcomeDto(
                    outcome.Code, OutcomeLabel(outcome), outcome.RequiresReason))
                .ToList();
    }

    /// <summary>
    /// One outcome's label, in the contract's own discriminated shape — a SYSTEM outcome as a resource key the
    /// reader's language resolves, a TENANT outcome as the words its administrator typed.
    ///
    /// <para>No third branch and no fallback to the code: <c>TaskTypeRules.NormalizeClosureOutcomes</c> refuses an
    /// outcome carrying neither label, so an entry reaching here without one cannot have been stored by this
    /// engine. If one ever does, the display half prints the code, which is the honest answer.</para>
    /// </summary>
    private static WorkItemLabelDto OutcomeLabel(TaskClosureOutcome outcome) =>
        string.IsNullOrWhiteSpace(outcome.LabelResourceKey)
            ? WorkItemLabelDto.Display(
                string.IsNullOrWhiteSpace(outcome.LabelText) ? outcome.Code : outcome.LabelText)
            : WorkItemLabelDto.Resource(outcome.LabelResourceKey);

    /// <summary>
    /// The closure record: the stored code, plus its words when the type still offers that outcome.
    ///
    /// <para>A code with no matching outcome keeps the code and loses only the label — see
    /// <see cref="WorkItemClosureDto"/> for why that beats blanking the record of a retired outcome.</para>
    /// </summary>
    private static WorkItemClosureDto? ToClosure(
        TaskItem task,
        TaskType? type,
        IReadOnlyDictionary<string, TaskFieldDefinition>? definitions,
        IReadOnlyList<TaskAttachment> attachments,
        IActorPermissionContext actor)
    {
        if (string.IsNullOrWhiteSpace(task.ClosureReasonCode))
        {
            return null;
        }

        var catalogue = definitions ?? new Dictionary<string, TaskFieldDefinition>(StringComparer.OrdinalIgnoreCase);

        // Faz 2a — CLOSURE-stage values only. An entry-stage value under the same FieldValues list stays out of
        // this block; it already has its own home in businessContext.
        var fields = task.FieldValues
            .Select(value => (Value: value, Definition: catalogue.GetValueOrDefault(value.DefinitionCode)))
            .Where(pair => pair.Definition?.Stage == TaskFieldStage.Closure)
            .OrderBy(pair => pair.Definition!.SortOrder)
            .ThenBy(pair => pair.Value.DefinitionCode, StringComparer.OrdinalIgnoreCase)
            .Select(pair => ToBusinessField(pair.Value, pair.Definition, actor))
            .ToList();

        // Faz 2a — a count and a reference, never a second copy of the attachment. `attachments.items[]` already
        // carries the full record; this says how many of each closure-relevant KIND exist and which ones.
        var deliverables = attachments
            .Where(a => a.Kind is TaskAttachmentKind.Deliverable or TaskAttachmentKind.Evidence)
            .GroupBy(a => a.Kind)
            .Select(group => new WorkItemClosureAttachmentRefDto(
                group.Key.ToString(), group.Count(), group.Select(a => a.Id.ToString()).ToList()))
            .ToList();

        return new WorkItemClosureDto(
            task.ClosureReasonCode,
            ResolveOutcomeLabel(type, task.ClosureReasonCode),
            task.ClosureNote,
            fields.Count == 0 ? null : fields,
            deliverables.Count == 0 ? null : deliverables);
    }

    /// <summary>The label for a stored code, or null when the type does not (or no longer) offers it.</summary>
    private static WorkItemLabelDto? ResolveOutcomeLabel(TaskType? type, string? reasonCode)
    {
        var code = (reasonCode ?? string.Empty).Trim();
        if (code.Length == 0 || type?.ClosureOutcomes is not { Count: > 0 } outcomes)
        {
            return null;
        }

        var match = outcomes.FirstOrDefault(outcome =>
            string.Equals(outcome.Code, code, StringComparison.OrdinalIgnoreCase));
        return match is null ? null : OutcomeLabel(match);
    }

    /// <summary>
    /// WP-PSS-MOD0024-FOLLOWUPS-02 — a comment's @mentions, as named people. Absent (not empty) when the comment
    /// names nobody, matching every other optional list on this contract. An id whose name never resolved is
    /// omitted rather than shown as a raw GUID — the same rule the mention-candidates endpoint follows.
    /// </summary>
    private static IReadOnlyList<WorkItemPersonDto>? ToMentioned(
        IReadOnlyList<Guid> mentionedUserIds, IReadOnlyDictionary<Guid, string> displayNames)
    {
        if (mentionedUserIds.Count == 0)
        {
            return null;
        }

        var people = mentionedUserIds
            .Where(displayNames.ContainsKey)
            .Select(id => new WorkItemPersonDto(id.ToString(), displayNames[id]))
            .ToList();
        return people.Count == 0 ? null : people;
    }

    private static IReadOnlyList<WorkItemActivityEntryDto> ToActivity(
        IReadOnlyList<TaskComment> comments,
        IReadOnlyList<TaskTransition> transitions,
        IReadOnlyDictionary<Guid, string> displayNames,
        Guid actorUserId,
        IReadOnlyDictionary<string, TaskFieldDefinition>? fieldDefinitions,
        IActorPermissionContext permissions,
        TaskType? taskType)
        => comments
            .Select(comment => new WorkItemActivityEntryDto(
                Id: comment.Id.ToString(),
                Kind: "comment",
                // A WITHDRAWN comment carries no text, and the entity carries none either — the words were
                // cleared at rest, not merely withheld here. What survives is the row, so the feed keeps a
                // marker where somebody spoke and took it back.
                Text: comment.Text,
                // Null rather than a GUID when the name was never resolved: the client has a label for "name
                // unavailable" and an id is not a person.
                Actor: string.IsNullOrWhiteSpace(comment.AuthorDisplayName) ? null : comment.AuthorDisplayName,
                At: comment.CreatedAt,
                Event: null,
                EditedAt: comment.EditedAt,
                WithdrawnAt: comment.WithdrawnAt,
                // The AUTHORITY, decided here and only here. The client has the author's NAME and nothing else,
                // so two people sharing a name would otherwise be handed each other's controls — and the handler
                // would then refuse a button the screen had offered.
                Editable: comment.AuthorUserId == actorUserId && comment.WithdrawnAt is null,
                Mentioned: ToMentioned(comment.MentionedUserIds, displayNames)))
            .Concat(transitions.Select(transition => new WorkItemActivityEntryDto(
                Id: transition.Id.ToString(),
                Kind: "event",
                Text: null,
                // Resolved LIVE from the page's batched directory read, unlike a comment's snapshotted author —
                // see TaskTransition for why the two differ. Absent from the batch means the person could not be
                // resolved, and the row then names nobody rather than printing an id.
                Actor: transition.ActorUserId is { } actorId
                    ? displayNames.GetValueOrDefault(actorId)
                    : null,
                At: transition.CreatedAt,
                Event: new WorkItemActivityEventDto(
                    Code: TaskTransitionCodes.For(transition.Kind),
                    From: transition.FromLifecycle.ToString(),
                    To: transition.ToLifecycle.ToString(),
                    Reason: string.IsNullOrWhiteSpace(transition.Reason) ? null : transition.Reason,
                    FieldChanges: ToFieldChanges(transition.FieldChanges, fieldDefinitions, permissions),
                    /*
                     * Recorded since WC-1 and never projected: the feed carried the actor's words and dropped the
                     * classification beside them. Both travel now — the code is what a report groups by, the
                     * label is what the row reads as.
                     */
                    ReasonCode: string.IsNullOrWhiteSpace(transition.ReasonCode) ? null : transition.ReasonCode,
                    Outcome: ResolveOutcomeLabel(taskType, transition.ReasonCode)))))
            .OrderByDescending(entry => entry.At)
            .ThenByDescending(entry => entry.Id)
            .ToList();

    /// <summary>
    /// Queue names for every pool position on the page, in TWO reads total (positions, then organization units)
    /// rather than one per task.
    ///
    /// <para>The label is "{position} — {unit}", the same composition the assignable-position lookup uses, and for
    /// the same reason: "QA Specialist" alone cannot be told apart across facilities, and pooling is exactly where
    /// that ambiguity routes work to the wrong place.</para>
    ///
    /// <para>Unlike that lookup, this does NOT skip archived or draft positions. That lookup answers "where may
    /// this be pooled", where an unusable position must not be offered; this answers "where is this already
    /// pooled", and work sitting in a queue that has since been archived still needs its queue named. A position
    /// whose unit cannot be resolved simply gets no entry here, and the caller emits an unnamed queue.</para>
    /// </summary>
    private async Task<IReadOnlyDictionary<Guid, string>> ResolvePoolLabelsAsync(
        IReadOnlyList<TaskItem> tasks,
        CancellationToken ct)
    {
        var poolPositionIds = tasks
            .Where(task => task.PoolPositionId is not null)
            .Select(task => task.PoolPositionId!.Value)
            .Distinct()
            .ToHashSet();

        if (poolPositionIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var positions = (await _positions.GetAllAsync(ct)).Where(p => poolPositionIds.Contains(p.Id)).ToList();
        if (positions.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var unitById = (await _organizationUnits.GetAllAsync(ct)).ToDictionary(unit => unit.Id);

        var labels = new Dictionary<Guid, string>();
        foreach (var position in positions)
        {
            if (!unitById.TryGetValue(position.OrganizationUnitId, out var unit))
            {
                // Left out deliberately: an unresolvable unit means the queue stays UNNAMED, never half-named.
                continue;
            }

            labels[position.Id] = $"{position.Name} — {unit.Name}";
        }

        return labels;
    }

    /// <summary>
    /// The queue a pooled task waits in. Emitted for pool work only — a directly-assigned task has no queue, and
    /// saying it belongs to one would be inventing a fact.
    ///
    /// <para>An unresolvable position still yields a pool WITH its id and WITHOUT a label. The two tempting
    /// alternatives are both defects this codebase has already paid for: putting the GUID in the label renders a
    /// raw id where a team name belongs, and omitting the field entirely makes the contract reject the item so
    /// the task disappears from the Pool tab (BL-038's lesson — validateItems drops what it cannot validate).</para>
    /// </summary>
    private static WorkItemPoolDto? ToPool(TaskItem task, IReadOnlyDictionary<Guid, string>? poolLabels)
    {
        if (task.AssignmentTarget != TaskAssignmentTarget.PositionPool || task.PoolPositionId is null)
        {
            return null;
        }

        var positionId = task.PoolPositionId.Value;
        var label = poolLabels is not null && poolLabels.TryGetValue(positionId, out var name)
            ? WorkItemLabelDto.Display(name)
            : null;

        return new WorkItemPoolDto(positionId.ToString(), label);
    }

    private static string ResolveExecutionState(TaskItem task) => task.Lifecycle switch
    {
        TaskLifecycle.InProgress => "active",
        TaskLifecycle.Waiting or TaskLifecycle.PendingReview => "paused",
        _ => "notStarted"
    };

    /// <summary>
    /// The single authoritative actions[] for this task. Eligibility is resolved HERE (server-side): the browser
    /// renders what it is given and invents nothing.
    /// </summary>
    /// <remarks>
    /// Covers every Phase-1 command the API exposes (accept · claim · release · plan · start · complete · cancel)
    /// so the row's overflow menu is not empty. Each entry is gated on BOTH the lifecycle/ownership rule the server
    /// enforces (TaskLifecycleService.CanTransition) and the permission its endpoint requires, so a projected
    /// action cannot be one the server would refuse.
    ///
    /// <para>Phase 2+ commands (pause/resume/logTime) and Phase 3 (requestInfo/signoff/return) are deliberately
    /// absent: projecting an action with no endpoint behind it is how the mock era misled users.</para>
    /// </remarks>
    /// <summary>
    /// Mirrors <c>ITaskChecklistService.BlocksCompletion</c>. Only <c>Blocking</c> items gate completion; a
    /// <c>Required</c> item is an expectation.
    /// </summary>
    private static bool ChecklistBlocksCompletion(ChecklistRun? checklist)
        => checklist is not null
           && checklist.Items.Any(i => i.Requirement == ChecklistItemRequirement.Blocking && !i.Completed);

    private static (IReadOnlyList<WorkItemActionDto> Actions, string? Primary, IReadOnlyList<string> Overflow)
        BuildActions(
            TaskItem task,
            WorkItemActor actor,
            bool checklistBlocks,
            bool approvalOutstanding,
            bool reviewOutstanding,
            bool reviewRejected,
            bool initiatorOnly = false,
            // MOD-0357 S9 (owner, 2026-09-13) — true when the task's TYPE requires a review meeting and no
            // non-cancelled linked meeting has published minutes yet. See IReviewMeetingGateReader.
            bool reviewMeetingBlocked = false)
    {
        var actions = new List<WorkItemActionDto>();
        string? primary = null;

        var isPool = task.AssignmentTarget == TaskAssignmentTarget.PositionPool;
        var unclaimed = isPool && task.AssigneeUserId is null;
        // WHO THE ACTOR IS TO THIS TASK. Read up here rather than beside their first use because the outbox
        // branch below turns on exactly these, and two places deciding "am I the requester" is one place too many.
        var isRequester = task.CreatedByUserId is not null && task.CreatedByUserId == actor.UserId;
        var isHolder = task.AssigneeUserId == actor.UserId;
        var hasSeparateRequester = task.CreatedByUserId is not null && task.CreatedByUserId != task.AssigneeUserId;
        var openOrPlanned = task.Lifecycle is TaskLifecycle.Open or TaskLifecycle.Planned;
        // An approval-gated task is visible but not startable — MOD-0023 must release it first (pack §12 K2).
        // Read from MOD-0023, not from the flag: once approved this is false and `start` becomes enabled.
        var approvalPending = approvalOutstanding && openOrPlanned;

        /*
         * ── BL-016 · THE OUTBOX IS AN OBSERVATIONAL SURFACE ──────────────────────────────────────────────
         *
         * The actor OPENED this work and does not hold it — somebody else does. What may be offered here is
         * decided by ONE question: is this act the requester's, or the holder's?
         *
         * OFFERED (the requester's own levers, both already enforced on the server):
         *   cancel   — TransitionTaskItemHandler answers a non-requester's /cancel with 403 CANCEL_NOT_REQUESTER,
         *              so this is the one act whose authority the engine already ties to whoever asked for the work.
         *   reassign — "this is with the wrong person" is the requester's correction, and the gate below already
         *              reads `isHolder || isRequester`. It leads the row: cancel is destructive and a destructive
         *              act must never be the primary button.
         *
         * WITHHELD, and this is the point of the branch — accept · start · resume · complete · submitReview ·
         * plan · inquire · claim · release · return. Every one of them is a HOLDER's act, and BuildActions gates
         * them on lifecycle and permission ONLY. Measured before this branch existed: an Open task the actor
         * created and assigned to a colleague came back offering `accept` as its primary button. The server
         * refuses the write, so nothing would have broken — but a button that exists to be pressed and answers
         * 403 is worse than no button, and "the server will catch it" is not a reason to draw it.
         *
         * ⚠ WITHHELD, NOT DISABLED, and the difference is deliberate. This card's usual rule is to grey an action
         * and state the reason, because a blocked act is still the reader's act. These are not: they are somebody
         * else's work. A greyed `Tamamla` on every outbox row would say "you could finish this if only…", and the
         * honest sentence — "this is not yours" — is the ROW, not a tooltip on ten dead buttons.
         *
         * ⚠ RECALL (geri çağırma) IS NOT HERE. Taking work back from its holder is a real verb with a real
         * transition and no endpoint behind it today; the spec puts it at v1.5. Projecting it would be the
         * mock-era failure this provider's own remarks refuse — an action with nothing behind it.
         */
        /*
         * ── BL-509 · A REQUEST NOBODY HAS TAKEN ON ───────────────────────────────────────────────────────
         *
         * Two people have an act here and nobody else has any.
         *
         *   the person asked — accept (it becomes their task) or decline (a reason is required);
         *   the sender       — withdraw while it waits; once it is declined or withdrawn, address it to somebody
         *                      else, assign it inside their own scope, or call it off.
         *
         * WITHHELD from both: start · plan · inquire · complete — nobody holds the work, and the server refuses
         * each of them for an unaccepted request (TaskLifecycleService.CanTransition), so this is the hint and
         * that is the rule.
         */
        if (task.AssignmentTarget == TaskAssignmentTarget.Offered && task.AssigneeUserId is null)
        {
            var request = new List<WorkItemActionDto>();
            string? requestPrimary = null;

            if (TaskRequestPolicy.IsOfferedTo(task, actor.UserId))
            {
                request.Add(Build("accept", ActionAcceptKey, actor.Has(TaskPermissions.Update),
                    targetStatus: task.Lifecycle == TaskLifecycle.Open ? TaskLifecycleService.InProgress : null));
                request.Add(Build("decline", ActionDeclineKey, actor.Has(TaskPermissions.Update),
                    requiresReason: true));
                requestPrimary = "accept";
            }
            else if (isRequester)
            {
                if (task.OfferedToUserId is not null)
                {
                    request.Add(Build("withdraw", ActionWithdrawKey, actor.Has(TaskPermissions.Update),
                        requiresConfirmation: true));
                    requestPrimary = "withdraw";
                }
                else
                {
                    request.Add(Build("offer", ActionOfferKey, actor.Has(TaskPermissions.RequestsCreate)));
                    request.Add(ReassignAction(task, actor, isRequester));
                    requestPrimary = "offer";
                }

                request.Add(CancelAction(actor));
            }

            return (request, requestPrimary, request.Select(a => a.Code).Where(c => c != requestPrimary).ToList());
        }

        if (initiatorOnly)
        {
            var outbox = new List<WorkItemActionDto>();
            string? outboxPrimary = null;

            // A pooled task has no holder to correct, so reassign is not offered on one — the same rule the
            // holder's path applies, read from the same condition.
            if (!isPool)
            {
                // This branch IS the requester reading their own outbox (see the comment above `initiatorOnly`) —
                // BL-357: the flag never gates the requester's own correction, only a holder's further delegation.
                outbox.Add(ReassignAction(task, actor, isRequester));
                outboxPrimary = "reassign";
            }

            /*
             * BL-449 (owner, 2026-09-29) — `plan` is NOT offered here any more. BL-361 put it on this row ("a plan
             * date is the requester's note as much as the holder's"); the calendar decision made a plan a block of
             * the HOLDER's own time, and the requester's lever is the due date. PlanTaskItemHandler refuses a
             * non-holder with TASK_PLAN_NOT_HOLDER, so offering the button here would be a control that exists to
             * be refused.
             */

            outbox.Add(CancelAction(actor));
            return (outbox, outboxPrimary, outbox.Select(a => a.Code).Where(c => c != outboxPrimary).ToList());
        }

        if (unclaimed)
        {
            // Nobody holds it yet, so claiming is the only way to move it forward.
            actions.Add(Build("claim", ActionClaimKey, actor.Has(TaskPermissions.Claim)));
            primary = "claim";
        }
        else if (!isHolder)
        {
            /*
             * BL-361/BL-362 — none of accept/start/resume/submitReview/complete is the actor's act to offer, and
             * "offer" is the whole bug: the handlers behind all five already refuse a non-holder correctly, so
             * this branch is not closing a write-side hole, it is removing a control that lied about being
             * pressable. Measured live via `?scope=team` (BL-023 Ekibim) — a manager viewing a SUBORDINATE's own
             * task saw a fully enabled, working "Tamamla"/"Başlat" button, because this method never asked
             * `isHolder` for any of the four.
             *
             * WITHHELD, not disabled — the same call BL-016's outbox branch above already made for the opposite
             * direction (the requester's view of a holder's work): a greyed "Tamamla" here would say "you could
             * finish this if only…", and the honest sentence is the ROW itself, not a tooltip on a dead button.
             * `inquire` and `release` get the identical gate further down, where they are built independently of
             * this chain; `plan` gets a WIDER one (holder OR requester) at its own site, because a plan date is a
             * personal note either of them may legitimately set.
             *
             * `claim`/`cancel`/`reassign`/`return` are UNTOUCHED: each already asks its own, narrower question
             * (pool-seat-holding, requester-hood) that has nothing to do with lifecycle holdership.
             */
        }
        else if (task.AssignmentTarget == TaskAssignmentTarget.Person && openOrPlanned)
        {
            // The acceptance gate: an assignee decides whether to take the work on.
            // TargetStatus mirrors AcceptTaskItemHandler exactly (WP-WCN-KANBAN-01, CT decision 2026-09-17):
            // Open promotes to InProgress; Planned is left untouched by the handler, so accepting a Planned task
            // does not move its Kanban card — null, not a guess, since BuildActions already knows task.Lifecycle.
            actions.Add(Build("accept", ActionAcceptKey, actor.Has(TaskPermissions.Update),
                targetStatus: task.Lifecycle == TaskLifecycle.Open ? TaskLifecycleService.InProgress : null));
            primary = "accept";
        }
        else if (approvalPending)
        {
            // Shown DISABLED rather than hidden, so the reason is visible instead of the button vanishing.
            // No instance id means the handoff never reached MOD-0023 (it was down, or the link failed to store):
            // telling the user "waiting for approval" would point at an approver who was never asked.
            var approvalNeverStarted = task.WorkflowInstanceId is null;
            actions.Add(Disabled("start", ActionStartKey, TaskReasonCodes.ApprovalPending,
                approvalNeverStarted ? DisabledApprovalStartFailedKey : DisabledApprovalKey,
                targetStatus: TaskLifecycleService.InProgress));
            primary = "start";
        }
        else if (task.Lifecycle is TaskLifecycle.Waiting)
        {
            /*
             * Waiting is a real state the holder can be in — blocked on someone else — and nothing was projected
             * for it, which is why the lifecycle was legal in the transition matrix yet dead in the product: a
             * task that reached Waiting had no way back out.
             *
             * The action is the EXISTING start endpoint wearing a resume label. Waiting → InProgress is already
             * allowed by TaskLifecycleService, start already targets InProgress, and the code doubles as the URL
             * segment on the client — so emitting "resume" here would POST to an endpoint that does not exist.
             *
             * The approval gate still applies, and that is NOT a coincidence to rely on: TransitionTaskItemHandler
             * keys its gate on the TARGET lifecycle (InProgress), never on the source, so resuming is gated by the
             * same condition that gates a first start. Disabling it here keeps the reason visible instead of
             * letting the user press a button that will 409.
             */
            // MOD-0357 S9 (CT fix-up F1) — resume is NEVER held back by the review-meeting gate: holding the meeting
            // is part of the work. Only the decision actions below (submitReview/complete) wait for the minutes.
            actions.Add(approvalOutstanding
                ? Disabled("start", ActionResumeKey, TaskReasonCodes.ApprovalPending, DisabledApprovalKey,
                    targetStatus: TaskLifecycleService.InProgress)
                : Build("start", ActionResumeKey, actor.Has(TaskPermissions.Update),
                    targetStatus: TaskLifecycleService.InProgress));
            primary = "start";
        }
        else
        {
            if (openOrPlanned)
            {
                // MOD-0357 S9 (CT fix-up F1) — start is NEVER held back by the review-meeting gate (see resume above);
                // the server's → InProgress path asks no such question either.
                actions.Add(Build("start", ActionStartKey, actor.Has(TaskPermissions.Update),
                    targetStatus: TaskLifecycleService.InProgress));
                primary = "start";
            }

            if (task.Lifecycle is TaskLifecycle.InProgress)
            {
                /*
                 * Review-gated work does not offer `complete` from here at all — the next step is `submitReview`,
                 * and offering both would put two "I am finished" buttons side by side where only one can work.
                 * `complete` reappears once MOD-0023 has released the review, below.
                 *
                 * Approval is still checked FIRST: it is the gate the user cannot clear themselves.
                 */
                // D2-FIX3 item 2 — also when the linked review came back without passing (refused, or withdrawn by a
                // hand-over): the work has to be submitted again, and `complete` would only be refused by the review gate.
                if (task.ReviewRequired && (task.ReviewWorkflowInstanceId is null || reviewRejected))
                {
                    // Precedence, same rule everywhere in this method: approval first, then the review-meeting
                    // gate, then the checklist — each is its own reason, and only the first unmet one is shown.
                    actions.Add(approvalOutstanding
                        ? Disabled("submitReview", ActionSubmitReviewKey,
                            TaskReasonCodes.ApprovalPending, DisabledApprovalCompleteKey,
                            targetStatus: TaskLifecycleService.Waiting)
                        : reviewMeetingBlocked
                            ? Disabled("submitReview", ActionSubmitReviewKey,
                                TaskReasonCodes.ReviewMeetingRequired, DisabledReviewMeetingRequiredKey,
                                targetStatus: TaskLifecycleService.Waiting)
                            : checklistBlocks
                                ? Disabled("submitReview", ActionSubmitReviewKey,
                                    TaskReasonCodes.ChecklistIncomplete, DisabledChecklistKey,
                                    targetStatus: TaskLifecycleService.Waiting)
                                : Build("submitReview", ActionSubmitReviewKey, actor.Has(TaskPermissions.Update),
                                    requiresConfirmation: true, targetStatus: TaskLifecycleService.Waiting));
                    primary = "submitReview";
                }
                else
                {
                    // Approval is checked BEFORE the review-meeting gate and the checklist: it is the gate the user
                    // cannot clear themselves, so pointing them at something else they COULD clear without
                    // unblocking anything would be a lie. The server refuses Done in every case (409), so this is
                    // a hint about a real refusal, never the enforcement.
                    //
                    // D2-FIX3 item 3 — then a review still holding the work: a held link the gate asks whatever the
                    // requirement says (TaskWorkflowLinkGate), so `complete` here would be refused with REVIEW_PENDING.
                    actions.Add(approvalOutstanding
                        ? Disabled("complete", ActionCompleteKey,
                            TaskReasonCodes.ApprovalPending, DisabledApprovalCompleteKey,
                            targetStatus: TaskLifecycleService.Done)
                        : reviewOutstanding
                            ? Disabled("complete", ActionCompleteKey,
                                TaskReasonCodes.ReviewPending, DisabledReviewCompleteKey,
                                targetStatus: TaskLifecycleService.Done)
                        : reviewMeetingBlocked
                            ? Disabled("complete", ActionCompleteKey,
                                TaskReasonCodes.ReviewMeetingRequired, DisabledReviewMeetingRequiredKey,
                                targetStatus: TaskLifecycleService.Done)
                            : checklistBlocks
                                ? Disabled("complete", ActionCompleteKey,
                                    TaskReasonCodes.ChecklistIncomplete, DisabledChecklistKey,
                                    targetStatus: TaskLifecycleService.Done)
                                : Build("complete", ActionCompleteKey, actor.Has(TaskPermissions.Complete),
                                    requiresConfirmation: true, targetStatus: TaskLifecycleService.Done));
                    primary = "complete";
                }
            }

            /*
             * Sitting with a reviewer, or back from one (Faz 3b).
             *
             * VISIBLE BUT DISABLED while the review is open, never hidden: the whole point of the state is that
             * someone else is holding the work, and a vanished button teaches the reader nothing about who. The
             * server refuses the same write with REVIEW_PENDING, so this is the hint and that is the rule.
             *
             * A REFUSED review offers `submitReview` again rather than a dead end. Unlike a refused approval —
             * which kills the request — a refused review hands the WORK back to the person holding it, and work
             * that came back with nothing to press would be a trap.
             */
            /*
             * MOD-0357 S9 (CT fix-up F1) — the two decisions offered from here (a resubmission, a released
             * completion) carry the review-meeting gate too. The server asks the same rule on EVERY → Done and
             * EVERY submit-for-review, so without it a task whose type became Required while it sat with a reviewer
             * would show an enabled button that answers 409 — and the executable contract would drop the row.
             * An open review keeps REVIEW_PENDING first: the reviewer holds the work, whatever the meeting says.
             */
            if (task.Lifecycle is TaskLifecycle.PendingReview)
            {
                if (reviewRejected)
                {
                    actions.Add(reviewMeetingBlocked
                        ? Disabled("submitReview", ActionSubmitReviewKey,
                            TaskReasonCodes.ReviewMeetingRequired, DisabledReviewMeetingRequiredKey,
                            targetStatus: TaskLifecycleService.Waiting)
                        : Build("submitReview", ActionSubmitReviewKey, actor.Has(TaskPermissions.Update),
                            requiresConfirmation: true, targetStatus: TaskLifecycleService.Waiting));
                    primary = "submitReview";
                }
                else if (reviewOutstanding)
                {
                    actions.Add(Disabled("complete", ActionCompleteKey,
                        TaskReasonCodes.ReviewPending, DisabledReviewCompleteKey,
                        targetStatus: TaskLifecycleService.Done));
                    primary = "complete";
                }
                else
                {
                    // Released: the reviewer is done, so completion is the holder's again — review meeting first,
                    // then the checklist, the same order the InProgress branch above uses.
                    actions.Add(reviewMeetingBlocked
                        ? Disabled("complete", ActionCompleteKey,
                            TaskReasonCodes.ReviewMeetingRequired, DisabledReviewMeetingRequiredKey,
                            targetStatus: TaskLifecycleService.Done)
                        : checklistBlocks
                            ? Disabled("complete", ActionCompleteKey,
                                TaskReasonCodes.ChecklistIncomplete, DisabledChecklistKey,
                                targetStatus: TaskLifecycleService.Done)
                            : Build("complete", ActionCompleteKey, actor.Has(TaskPermissions.Complete),
                                requiresConfirmation: true, targetStatus: TaskLifecycleService.Done));
                    primary = "complete";
                }
            }
        }

        /*
         * Planning is available while the work has not started (Open ⇄ Planned on the server).
         *
         * BL-449 (owner, 2026-09-29) — HOLDER ONLY, like start/complete. BL-361 had made this wider ("holder or
         * requester"); a plan is now a block of the holder's own time on their calendar, so nobody else places it
         * — not the requester (whose lever is the due date), not a manager viewing Ekibim. Same rule as
         * PlanTaskItemHandler, and the outbox branch above no longer offers it either.
         */
        if (openOrPlanned && !unclaimed && isHolder)
        {
            actions.Add(Build("plan", ActionPlanKey, actor.Has(TaskPermissions.Update)));
        }

        /*
         * Saying "I am blocked" — the ENTRY to Waiting, offered on work the actor actually holds and has not
         * finished. Without it a blocked task either keeps looking active or gets cancelled, and neither is true.
         *
         * The code is `inquire` and the endpoint is POST {id}/inquire: the client turns an action code straight
         * into the URL segment, so the two names are one name. `requestInfo` is MOD-0023's verb for an approver
         * asking a submitter for more information and is deliberately untouched.
         */
        // BL-361/BL-362 — holder-only, like the handler already refuses: "I am blocked" is a statement only the
        // person actually doing the work can make. Same withhold-not-disable reasoning as the branch above.
        if (!unclaimed && isHolder
            && task.Lifecycle is TaskLifecycle.Open or TaskLifecycle.Planned or TaskLifecycle.InProgress)
        {
            actions.Add(Build("inquire", ActionInquireKey, actor.Has(TaskPermissions.Update), requiresReason: true,
                targetStatus: TaskLifecycleService.Waiting));
        }

        /*
         * Handing work back, and handing it on. Until these existed the only way out of unwanted work was
         * `cancel`, which means the opposite — the request is destroyed rather than declined.
         *
         * `return` goes to the REQUESTER, so it is offered only when there is a separate requester to return it
         * to: returning your own self-assigned task to yourself is a no-op dressed as an action. Only the holder
         * may do it, which is why it is not offered on unclaimed pool work either.
         *
         * `reassign` is the holder's (delegating) or the requester's (correcting). It is never offered on pooled
         * work: a pool is claimed and released, and naming a holder it does not have would contradict that.
         */
        if (!isPool && isHolder && hasSeparateRequester)
        {
            actions.Add(Build("return", ActionReturnKey, actor.Has(TaskPermissions.Update), requiresReason: true));
        }

        if (!isPool && (isHolder || isRequester))
        {
            // Drawn-and-greyed rather than hidden when the task forbids delegation AND the actor is only the
            // holder — see ReassignAction. A requester (self-assigned, or a Team-scope read of their own opened
            // work) is never greyed by this flag.
            actions.Add(ReassignAction(task, actor, isRequester));
        }

        // Only a pooled task that someone has taken can be handed back to the pool — and only BY that someone
        // (BL-361/BL-362): the handler already refuses anybody else, and releasing a colleague's claimed pool
        // work out from under them is not a lesser version of the same act, it is a different one.
        if (isPool && !unclaimed && isHolder)
        {
            actions.Add(Build("release", ActionReleaseKey, actor.Has(TaskPermissions.Claim),
                requiresConfirmation: true));
        }

        /*
         * Cancelling is the REQUESTER's right, not the assignee's.
         *
         * This used to be projected unconditionally, so being handed a task was enough to call the whole thing
         * off — the recipient could cancel the requester's work. That is the wrong half of the SAP/ServiceNow
         * split: an assignee who does not want the work RETURNS it; only the person who asked for it (or someone
         * with administrative authority over the record) cancels it.
         *
         * "Administrative authority" is bound to the DELETE permission because it is the only declared key that
         * already means power over any task record, and cancelling is strictly weaker than deleting. A dedicated
         * platform.tasks.cancel-any would say it more precisely, but adding a permission is a manifest + role-sync
         * change, not a projection one — recorded rather than smuggled in here.
         *
         * The refusal is ENFORCED, not merely projected: TransitionTaskItemHandler answers a /cancel POST from a
         * non-requester with 403 CANCEL_NOT_REQUESTER (TaskWaitingAndCancelAuthorityTests). This note used to say
         * enforcement was a follow-up and stayed behind after it shipped — a hidden control is presentation, the
         * refusal is the rule, and both are in place here.
         */
        if (isRequester || actor.Has(TaskPermissions.Delete))
        {
            actions.Add(CancelAction(actor));
        }

        // Everything that is not the primary belongs in the overflow menu, in the order built above.
        var overflow = actions
            .Select(action => action.Code)
            .Where(code => code != primary)
            .ToList();

        return (actions, primary, overflow);
    }

    /// <summary>
    /// Handing work on — the holder's (delegating) or the requester's (correcting).
    ///
    /// <para>⚠ DISABLED WITH A REASON, never withheld. This card's rule is that an action whose reason cannot be
    /// stated is not drawn at all — and here the reason is plain ("this task may not be delegated"), so the button
    /// is drawn, greyed, and explains itself. Hiding it would leave the holder wondering why a task they hold
    /// cannot be handed on.</para>
    ///
    /// <para><b>BL-357 — the flag names the HOLDER, not the requester.</b> `DelegationAllowed` stops a holder from
    /// passing work along a THIRD leg the requester never asked for; it was never meant to stop the requester from
    /// correcting their own instruction. <paramref name="isRequester"/> — the same fact <c>BuildActions</c> already
    /// derived once and passes in here, never a second read — bypasses the flag entirely. The task's own policy is
    /// still checked BEFORE the permission for a holder-only actor: "nobody may delegate this" outranks "you may
    /// not delegate", and reporting the permission first would send a reader after an authority that would never
    /// help.</para>
    ///
    /// <para>One factory rather than one construction per caller: the holder's path and BL-016's outbox path both
    /// offer this act, and two copies would be free to drift on the policy-before-permission order.</para>
    /// </summary>
    private static WorkItemActionDto ReassignAction(TaskItem task, WorkItemActor actor, bool isRequester)
        => !isRequester && !task.DelegationAllowed
            ? Disabled("reassign", ActionReassignKey,
                TaskReasonCodes.DelegationNotAllowed, DisabledDelegationKey)
            : Build("reassign", ActionReassignKey, actor.Has(TaskPermissions.Assign), requiresReason: true);

    /// <summary>
    /// Calling the work off — the REQUESTER's right, not the assignee's (see the caller for the authority rule and
    /// for why administrative cancellation is bound to the delete permission). Shared with BL-016's outbox path for
    /// the same reason <see cref="ReassignAction"/> is.
    /// </summary>
    private static WorkItemActionDto CancelAction(WorkItemActor actor)
        => Build("cancel", ActionCancelKey, actor.Has(TaskPermissions.Cancel),
            requiresConfirmation: true, riskLevel: "destructive", targetStatus: TaskLifecycleService.Cancelled);

    private static WorkItemActionDto Build(
        string code,
        string labelKey,
        bool permitted,
        bool requiresConfirmation = false,
        string riskLevel = "normal",
        bool requiresReason = false,
        string? targetStatus = null)
        => permitted
            ? new WorkItemActionDto(
                Code: code,
                Label: WorkItemLabelDto.Resource(labelKey),
                SemanticType: code,
                Enabled: true,
                Source: WorkItemContract.ActionSourceProvider,
                DisabledReasonCode: null,
                DisabledReason: null,
                RequiresConfirmation: requiresConfirmation,
                RequiresReason: requiresReason,
                RequiresEvidence: false,
                SupportsBulk: false,
                RiskLevel: riskLevel,
                TargetStatus: targetStatus)
            : Disabled(code, labelKey, WorkAggregationReasonCodes.PermissionDenied, DisabledPermissionKey, targetStatus);

    /// <summary>
    /// Turn an offered action into a disabled one, KEEPING its own label. The resume button says "Resume", not
    /// "Start", and rebuilding the label from a code would rename the button at the moment it is blocked.
    /// </summary>
    private static WorkItemActionDto AsDisabled(WorkItemActionDto action, string reasonCode, string reasonKey)
        => action with
        {
            Enabled = false,
            DisabledReasonCode = reasonCode,
            DisabledReason = WorkItemLabelDto.Resource(reasonKey)
        };

    // WP-WCN-KANBAN-01 Dilim 3a — targetStatus travels even when the action is disabled: a disabled action is
    // never a drop TARGET (the Kanban board only offers columns an ENABLED action reaches), but the board still
    // needs to know which column WOULD have received it, to grey that column and show this disabledReason as
    // its hint. Defaults to null so every other Disabled(...) call in this file (claim/release/plan/return/
    // reassign never carry one) is unaffected.
    private static WorkItemActionDto Disabled(
        string code, string labelKey, string reasonCode, string reasonKey, string? targetStatus = null)
        => new(
            Code: code,
            Label: WorkItemLabelDto.Resource(labelKey),
            SemanticType: code,
            Enabled: false,
            Source: WorkItemContract.ActionSourceProvider,
            DisabledReasonCode: reasonCode,
            DisabledReason: WorkItemLabelDto.Resource(reasonKey),
            RequiresConfirmation: false,
            RequiresReason: false,
            RequiresEvidence: false,
            SupportsBulk: false,
            RiskLevel: "normal",
            TargetStatus: targetStatus);

    private async Task<IReadOnlyList<Guid>> ResolveActivePositionIdsAsync(Guid userId, CancellationToken ct)
    {
        return await _seats.PositionIdsForUserAsync(userId, ct);
    }
}
