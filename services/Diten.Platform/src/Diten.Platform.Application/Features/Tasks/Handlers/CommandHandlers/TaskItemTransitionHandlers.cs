using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.DocumentManagementContract;
using Diten.Platform.Application.Features.Tasks.Commands;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Application.Features.WorkAggregation.Calendar;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.Tasks.Handlers.CommandHandlers;

// MOD-0024 — ownership/admission and lifecycle transitions. Every one is an expected-version conditional write,
// so a concurrent change yields a controlled 409 instead of clobbering (pack §13).

/// <summary>Accept a task assigned to me — the Inbox acceptance gate closes and I become the holder.</summary>
public sealed class AcceptTaskItemHandler : IRequestHandler<AcceptTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;
    // BL-509 — who a request may be accepted by, and where the task moves when it is. Null only in a test that
    // builds this handler for a plain assignment; an Offered task is then REFUSED, never accepted unchecked.
    private readonly ITaskRequestService? _requests;
    // BL-509 — the request's first question is "may you read this at all" (404 otherwise). Null only where a test
    // builds this handler for a plain assignment; an Offered task is then answered as one that does not exist.
    private readonly ITaskReadAccessPolicy? _readAccess;

    private readonly ITaskWriteGate _writeGate;

    public AcceptTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments,
        ICurrentUserContext currentUser,
        ITenantContext tenantContext,
        ITaskWriteGate writeGate,
        ITaskRequestService? requests = null,
        ITaskReadAccessPolicy? readAccess = null)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _assignments = assignments;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _requests = requests;
        _readAccess = readAccess;
    }

    public async Task<Response<NoContent>> Handle(AcceptTaskItemCommand command, CancellationToken ct)
    {
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        /*
         * FIX3 — A REQUEST IS ANSWERED THROUGH ITS OWN RULE, asked in the same order decline and withdraw ask it
         * (TaskRequestHandlers.cs): read (404) → the person it is addressed to (403) → still waiting (409) → the version
         * read (409). Accepting is one of the two answers the person asked is there to give; the write gate's "answer
         * first" (CT decision, blocker 2) would refuse the very answer it asks for, so it is asked of an ordinary
         * acceptance only.
         */
        if (task.AssignmentTarget == TaskAssignmentTarget.Offered)
        {
            return await AcceptOfferAsync(task, command, ct);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        if (task.AssignmentTarget != TaskAssignmentTarget.Person || task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the assignee can accept this task.", 403, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * BL-042 — an accept that would change nothing must NOT answer 204.
         *
         * Reporting success for a no-op is what hid this defect for a whole test round: six accepts, six 204s,
         * and the task never left the Inbox. A caller that asks twice is working from a stale view, and the only
         * useful answer is to say so — the same shape as the concurrency conflict below, which the client already
         * knows how to handle by reloading.
         */
        if (task.AcceptedByUserId is not null)
        {
            return Response<NoContent>.Fail(
                "This task has already been accepted.",
                409, TaskReasonCodes.AlreadyAccepted, command.CorrelationId);
        }

        /*
         * The acceptance mark, written explicitly rather than inferred (BL-042). Its presence IS acceptance.
         *
         * The lifecycle promotion stays a SEPARATE decision: Open work starts when it is accepted, but a task that
         * was planned first stays Planned. Accepting a task must not erase its plan — collapsing the two is
         * exactly the conflation that produced the defect.
         */
        task.CloseAcceptanceGate(_currentUser.UserId);

        if (task.Lifecycle == TaskLifecycle.Open)
        {
            task.Lifecycle = TaskLifecycle.InProgress;
        }

        task.UpdatedBy = _currentUser.ActorName;

        /*
         * WC-1 — what this write IS. Accepting a PLANNED task moves neither the lifecycle nor the holder, so
         * without this the repository's diff would see only the acceptance mark and could not name the act.
         */
        task.Declare(
            TaskTransitionKind.Accepted,
            _currentUser.UserId,
            command.Request.Note,
            command.Request.ReasonCode);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        await _assignments.CreateAsync(new TaskAssignment
        {
            TenantId = _tenantContext.TenantId,
            TaskItemId = task.Id,
            EventType = TaskAssignmentEventType.Accepted,
            UserId = _currentUser.UserId,
            ActorUserId = _currentUser.UserId,
            ReasonCode = command.Request.ReasonCode,
            Note = command.Request.Note,
            CreatedBy = _currentUser.ActorName
        }, ct);

        return Response<NoContent>.Success(204, command.CorrelationId);
    }

    /// <summary>
    /// BL-509 — accepting a REQUEST. The person it was addressed to takes the work on, and at that moment it stops
    /// being an offer: they are the assignee of an ordinary Person task, already accepted, filed under their own
    /// unit. Until this write nobody held it, which is what kept it out of their reports, calendar and reminders.
    /// </summary>
    private async Task<Response<NoContent>> AcceptOfferAsync(
        TaskItem task, AcceptTaskItemCommand command, CancellationToken ct)
    {
        var me = _currentUser.UserId;

        // Read, then who, then state — see TaskRequestHandlers.cs for why the order is part of the rule.
        if (_readAccess is null || !await _readAccess.CanReadAsync(task, me, ct))
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        if (task.OfferedToUserId != me)
        {
            return Response<NoContent>.Fail(
                "Only the person a request is addressed to can accept it.",
                403, TaskReasonCodes.RequestNotAddressee, command.CorrelationId);
        }

        if (!TaskRequestPolicy.IsOfferedTo(task, me))
        {
            return Response<NoContent>.Fail(
                "This request is no longer waiting for an answer.",
                409, TaskReasonCodes.RequestNotPending, command.CorrelationId);
        }

        // Asked again NOW: the seat that made them reachable when the request was sent may have ended since, and
        // the task needs a unit of theirs to move to.
        var recipient = _requests is null ? null : await _requests.ResolveRecipientAsync(me, ct);
        if (recipient is null)
        {
            return Response<NoContent>.Fail(
                TaskRequestService.RecipientUnavailable.Message,
                409, TaskReasonCodes.RequestRecipientUnavailable, command.CorrelationId);
        }

        // FIX2 (A5) — THE DECISION AND THE WRITE ARE ABOUT THE SAME DOCUMENT. The answer is decided on the task read
        // above; the write used to be conditioned on the CLIENT's version only, so a client one version ahead of that
        // read (an accept sent after the withdraw it raced with) replaced the newer document wholesale — the accept
        // silently gone. The read version must be the client's, and the write is conditioned on it.
        if (task.Version != command.Request.ExpectedVersion)
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        var sender = task.CreatedByUserId;

        task.AssigneeUserId = me;
        task.AssignmentTarget = TaskAssignmentTarget.Person;
        task.OfferedToUserId = null;
        task.OfferDeclineReason = null;
        task.CloseAcceptanceGate(me);
        // CT decision 4 — the sender's unit until it is accepted, the recipient's from then on, so the work is
        // counted in the company of whoever does it.
        if (recipient.OrganizationUnitId is { } homeUnit)
        {
            task.OrganizationUnitId = homeUnit;
        }

        // The same promotion an accepted assignment gets: Open work starts when it is taken on.
        if (task.Lifecycle == TaskLifecycle.Open)
        {
            task.Lifecycle = TaskLifecycle.InProgress;
        }

        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(TaskTransitionKind.Accepted, me, command.Request.Note, command.Request.ReasonCode);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        await _assignments.CreateAsync(new TaskAssignment
        {
            TenantId = _tenantContext.TenantId,
            TaskItemId = task.Id,
            EventType = TaskAssignmentEventType.Accepted,
            UserId = me,
            ActorUserId = me,
            ActorLegalEntityId = recipient.LegalEntityId,
            TargetLegalEntityId = sender is { } from && _requests is not null
                ? await _requests.LegalEntityOfAsync(from, ct)
                : null,
            ReasonCode = command.Request.ReasonCode,
            Note = command.Request.Note,
            CreatedBy = _currentUser.ActorName
        }, ct);

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// D2-FIX3 item 2 — the one rule the three hand-overs (release, return, reassign) share: the work leaves its holder
/// WITHOUT the review that holder's submission opened.
///
/// <para>Each of them rewinds the lifecycle to Open, PendingReview included, and before this the review stayed open
/// under it: the next holder accepted, submitted again, and the second submission opened a SECOND instance (its key names
/// the round it replaces) and wrote over the link — the first review was left decidable and read by nobody. So the
/// review is withdrawn first, through MOD-0023's own cancel (MOD-0024 decides nothing), and a withdraw that does not
/// happen refuses the hand-over (409 TASK_REVIEW_CANCEL_FAILED, the existing code) with the task untouched.</para>
///
/// <para>The link is KEPT, pointing at the withdrawn review: the next holder's submission reads it (closed → a new round
/// under a new key; still open → refused) rather than replaying the first round's key. The version is checked before
/// anything is withdrawn — a hand-over that is going to lose its race touches nothing in MOD-0023 (the cancel's rule).
/// The service is OPTIONAL like every other seam on these handlers' siblings: without it a held link refuses
/// (fail-closed) and a task holding none never asks.</para>
/// </summary>
internal static class TaskHandoverReviewRule
{
    public static async Task<Response<NoContent>?> RefuseUnlessReviewWithdrawnAsync(
        TaskItem task, int expectedVersion, ITaskReviewService? reviews, string correlationId, CancellationToken ct)
    {
        if (!TaskWorkflowLinkGate.MayHoldReview(task, reviews))
        {
            return null;
        }

        if (task.Version != expectedVersion)
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, correlationId);
        }

        return await TaskWorkflowLinkGate.WithdrawReviewAsync(task, reviews, ct)
            ? null
            : Response<NoContent>.Fail(
                "The task was not handed over: its running review could not be withdrawn; try again.",
                409, TaskReasonCodes.ReviewCancelFailed, correlationId);
    }
}

/// <summary>Return a claimed pool task to its pool: ownership → unowned, admission → pendingClaim.</summary>
public sealed class ReleaseTaskItemHandler : IRequestHandler<ReleaseTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;
    private readonly ITaskReviewService? _reviews;

    private readonly ITaskWriteGate _writeGate;

    public ReleaseTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments,
        ICurrentUserContext currentUser,
        ITenantContext tenantContext,
        ITaskWriteGate writeGate,
        ITaskReviewService? reviews = null)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _assignments = assignments;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _reviews = reviews;
    }

    public async Task<Response<NoContent>> Handle(ReleaseTaskItemCommand command, CancellationToken ct)
    {
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        if (task.AssignmentTarget != TaskAssignmentTarget.PositionPool || task.AssigneeUserId is null)
        {
            return Response<NoContent>.Fail(
                "Only a claimed pooled task can be released.",
                409, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        if (task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the current holder can release this task.",
                403, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        // D2-FIX3 item 2 — the pool does not inherit a review the releasing holder's submission opened.
        if (await TaskHandoverReviewRule.RefuseUnlessReviewWithdrawnAsync(
                task, command.Request.ExpectedVersion, _reviews, command.CorrelationId, ct) is { } refused)
        {
            return refused;
        }

        var previousHolder = task.AssigneeUserId;

        // Back to the pool: no holder, and the lifecycle rewinds to Open so it reads as fresh pool work.
        // The gate reopens here too. The pool branch projects from a null assignee, so a stale acceptance mark is
        // invisible TODAY — which is precisely why it must not be left behind (BL-051).
        task.AssigneeUserId = null;
        task.ReopenAcceptanceGate();
        // BL-439 — rewinding out of Waiting drops the waiting story too, as every other way out does (ClearWaiting):
        // a question left on a task nobody is waiting with any more is a read grant waiting to be revived.
        task.ClearWaiting();
        task.ClearPlan(); // the plan was the previous holder's time (CT acceptance, calendar engine)
        task.Lifecycle = TaskLifecycle.Open;
        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(
            TaskTransitionKind.Released,
            _currentUser.UserId,
            command.Request.Note,
            command.Request.ReasonCode);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        // "Released" is an activity EVENT, never an ownership state (pack boundary).
        await _assignments.CreateAsync(new TaskAssignment
        {
            TenantId = _tenantContext.TenantId,
            TaskItemId = task.Id,
            EventType = TaskAssignmentEventType.Released,
            UserId = previousHolder,
            PositionId = task.PoolPositionId,
            ActorUserId = _currentUser.UserId,
            ReasonCode = command.Request.ReasonCode,
            Note = command.Request.Note,
            CreatedBy = _currentUser.ActorName
        }, ct);

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// Plan / start / complete / cancel. The permitted set comes from <see cref="ITaskLifecycleService"/> — this
/// handler never encodes its own rules, so an approval-gated task cannot be started here (pack §12 K2).
/// </summary>
public sealed class TransitionTaskItemHandler : IRequestHandler<TransitionTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;
    private readonly IChecklistRunRepository _checklists;
    private readonly ITaskChecklistService _checklistService;
    private readonly IWorkflowTransitionGate _workflowGate;
    private readonly ITaskDependencyRepository _dependencies;

    /// <summary>The closure outcome dictionary lives on the TYPE, so closing a task has to read one.</summary>
    private readonly ITaskTypeRepository _types;

    /// <summary>WC-4 — the shared notification path; see ITaskNotificationService for the four rules it holds.</summary>
    private readonly ITaskNotificationService _notifications;

    /// <summary>Faz 2a — gates CLOSURE-stage field values; see <see cref="ITaskFieldDefinitionService.ValidateClosureFieldsAsync"/>.</summary>
    private readonly ITaskFieldDefinitionService _fieldDefinitions;
    private readonly ITaskAttachmentRepository _attachments;
    private readonly ILogger<TransitionTaskItemHandler> _logger;

    /// <summary>MOD-0357 S9 (owner, 2026-09-13) — the shared review-meeting gate re-check; see the type's own
    /// doc comment. Independent of <see cref="_workflowGate"/>: this never touches MOD-0023.
    ///
    /// <para>OPTIONAL for the same reason every other MOD-0357 seam on sibling constructors in this feature is:
    /// every test written before S9 constructs this handler directly and predates the parameter. A null reader
    /// fails CLOSED exactly like <see cref="_workflowGate"/>'s own outage case — but only a task whose TYPE says
    /// Required ever asks it anything, and no pre-S9 test's task type does, so the compatibility is real, not
    /// just compiled: nothing pre-S9 exercises the branch that would notice.</para>
    /// </summary>
    private readonly IReviewMeetingGateReader? _reviewMeetingGate;

    /// <summary>
    /// D2-FIX2 item 1 — cancelling a task withdraws the approval / review it started in MOD-0023 (through MOD-0023's own
    /// cancel command, the same withdraw an edit uses). OPTIONAL like <see cref="_reviewMeetingGate"/>, because every
    /// test written before this constructs the handler directly; production wires both (they are registered for the edit
    /// handler, which requires them). A null withdraw FAILS CLOSED: a task holding a link is not cancelled by a handler
    /// that cannot prove the withdraw — a task without a link never asks.
    /// </summary>
    private readonly ITaskApprovalService? _approvals;
    private readonly ITaskReviewService? _reviews;

    private readonly ITaskWriteGate _writeGate;

    public TransitionTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        IChecklistRunRepository checklists,
        ITaskChecklistService checklistService,
        IWorkflowTransitionGate workflowGate,
        ITaskDependencyRepository dependencies,
        ITaskTypeRepository types,
        ITaskNotificationService notifications,
        ITaskFieldDefinitionService fieldDefinitions,
        ITaskAttachmentRepository attachments,
        ILogger<TransitionTaskItemHandler> logger,
        ITaskWriteGate writeGate,
        IReviewMeetingGateReader? reviewMeetingGate = null,
        ITaskApprovalService? approvals = null,
        ITaskReviewService? reviews = null)
    {
        _writeGate = writeGate;
        _approvals = approvals;
        _reviews = reviews;
        _logger = logger;
        _notifications = notifications;
        _dependencies = dependencies;
        _types = types;
        _fieldDefinitions = fieldDefinitions;
        _attachments = attachments;
        _tasks = tasks;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
        _checklists = checklists;
        _checklistService = checklistService;
        _workflowGate = workflowGate;
        _reviewMeetingGate = reviewMeetingGate;
    }

    /// <summary>Which half of the outcome dictionary this transition is closing into, or null when it closes
    /// nothing. Declared rather than inlined so the gate and the picker cannot disagree about what "closing"
    /// means.</summary>
    internal static TaskClosureDisposition? ClosureDispositionFor(TaskLifecycle target) => target switch
    {
        TaskLifecycle.Done => TaskClosureDisposition.Completed,
        TaskLifecycle.Cancelled => TaskClosureDisposition.Cancelled,
        _ => null
    };

    public async Task<Response<NoContent>> Handle(TransitionTaskItemCommand command, CancellationToken ct)
    {
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        // FIX2 note — the cancel AUTHORITY (403) is asked before the task's STATE (409): who may not call this work off
        // learns nothing about its lifecycle from the answer.
        /*
         * Cancelling is the REQUESTER's right, and this is where it is ENFORCED — the projection stops offering
         * the button, but a caller can post straight here, and a hidden control is presentation while the refusal
         * is the rule. Same shape as the workflow gate below: the projection explains, the handler refuses.
         *
         * 403, not 409: this is a refusal of AUTHORITY (you may not cancel someone else's work), not a state
         * conflict (the task is in the wrong lifecycle). Conflating them would tell the caller to reload and
         * retry, which would never help.
         */
        // BL-509 (decision 3) — once a request was accepted the work is its holder's: the sender no longer calls
        // it off (before acceptance they withdraw, or cancel their own unanswered request). The delete key
        // (ActorMayCancelAnyTask) still cancels an accepted request — but only for a holder of that key who passed
        // the write gate above: who can read the task, is not the person an unanswered request waits on (409), and
        // does not read it merely as a watcher or as the person a waiting task asks (403) — FIX3.
        if (command.Target == TaskLifecycle.Cancelled
            && !command.ActorMayCancelAnyTask
            && TaskRequestPolicy.RefuseSenderOfAcceptedRequest(task, _currentUser.UserId) is { } senderRefused)
        {
            return Response<NoContent>.Fail(
                senderRefused.Message, senderRefused.StatusCode, senderRefused.ReasonCode, command.CorrelationId);
        }

        if (command.Target == TaskLifecycle.Cancelled
            && task.CreatedByUserId != _currentUser.UserId
            && !command.ActorMayCancelAnyTask)
        {
            return Response<NoContent>.Fail(
                "Only the requester can cancel this task.",
                403, TaskReasonCodes.CancelNotRequester, command.CorrelationId);
        }

        if (!_lifecycle.CanTransition(task, command.Target, out var reasonCode))
        {
            return Response<NoContent>.Fail(
                "This transition is not allowed in the task's current state.",
                409, reasonCode ?? TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * BL-361 — WHO may start, resume or finish this. Start/resume (→ InProgress) and complete (→ Done) are the
         * two acts that most directly mean "I am doing this" / "I am done" — every sibling verb that changes who
         * does the work or when (Accept, Release, Inquire, Return, Reassign) already asks a holder/requester
         * question of its own; these two never did. That let anybody holding the ordinary Update/Complete
         * permission execute a colleague's task end to end, most visibly through Ekibim's (?scope=team) own
         * working "Tamamla" button on a subordinate's row — measured and recorded (BL-361/BL-362).
         *
         * Cancel's own actor check (now asked before CanTransition, FIX2) is left untouched: it asks a
         * DIFFERENT question (the REQUESTER's right to call work off) and stays scoped to `Cancelled` only. This
         * is the sibling question for the two verbs that speak for the WORKER, never the requester.
         *
         * AFTER `CanTransition`, deliberately — not before it. An unclaimed pool task answers `TASK_NOT_CLAIMABLE`
         * to EVERYONE regardless of who is asking, because there is no holder yet to compare against; "you are
         * not the holder" would be a confusing lie to the very person about to claim it. BEFORE every gate below
         * (checklist/approval/review/dependency/subtask/closure) and before any write, so a wrong-actor call
         * looks, from the outside, exactly like it was never sent — no history entry, no notification.
         *
         * The SAME refusal code `[HasPermission]` and `ITaskAssignmentGuard` already answer with, not a new one:
         * this is a permission question in substance ("this is not your work to move"), and the client's existing
         * 403 fallback already covers it with no new resx key.
         */
        if (command.Target is TaskLifecycle.InProgress or TaskLifecycle.Done
            && task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the assignee may perform this action.",
                403, DocumentManagementReasonCodes.PermissionDenied, command.CorrelationId);
        }

        // Checklist gate, enforced HERE and not only in the projection: the projection disables the button, but a
        // caller can post straight to this endpoint. Hiding a control is presentation; refusing the write is the
        // rule (pack §12 E1).
        //
        // Only Blocking items gate completion — an unfinished `Required` item is an expectation, not a barrier.
        // Open SUBTASKS gate it too, further down (BL-035). That reverses what this comment used to say: the old
        // objection was that two blocking mechanisms would make "why can't I finish this?" unanswerable, and the
        // answer now exists — blockedState.blockers[] names every blocker individually, which it did not when the
        // objection was written.
        if (command.Target == TaskLifecycle.Done)
        {
            var checklist = await _checklists.GetByTaskIdAsync(task.Id, ct);
            if (_checklistService.BlocksCompletion(checklist))
            {
                return Response<NoContent>.Fail(
                    "A blocking checklist item is still open.",
                    409, TaskReasonCodes.ChecklistIncomplete, command.CorrelationId);
            }

            /*
             * WP-PSS-MOD0024-ATTACHMENTS-UX-01 — the SAME shape as the checklist evidence gate (ATT-1): a type
             * flag read once, enforced HERE (not only in the projection, which merely disables the client's
             * button — pack §12 E1) and checked by a COUNT, not a list. Absent type (no TaskTypeId, or a type
             * that no longer resolves) never gates — there is nothing configured to ask for.
             */
            var taskType = task.TaskTypeId is { } typeId ? await _types.GetByIdAsync(typeId, ct) : null;
            if (taskType is { RequiresDeliverableOnCompletion: true })
            {
                var deliverableCount = await _attachments.CountDeliverablesAsync(task.Id, ct);
                if (deliverableCount == 0)
                {
                    return Response<NoContent>.Fail(
                        "This task's type requires a deliverable file before it can be completed.",
                        409, TaskReasonCodes.DeliverableRequired, command.CorrelationId);
                }
            }
        }


        // ── Workflow gate (pack §12 K2, charter Binding A) ────────────────────
        // Asked ONLY for approval-gated tasks, and only for the two transitions that mean "this work proceeds".
        // A task with no approval requirement never pays for the gate and never depends on it.
        //
        // FAIL-CLOSED by contract: a failed evaluation counts as blocked, so a workflow outage cannot let
        // unapproved work start. The commit below is skipped entirely when the gate says no.
        //
        // D2-FIX2 item 1 — asked while the task HOLDS a link too, requirement on or off: a withdraw that failed leaves the
        // flag off and the instance open, and the task waits until the engine reports that instance closed
        // (TaskWorkflowLinkGate). A task with neither the flag nor a link still never asks.
        if (TaskWorkflowLinkGate.AsksApproval(task) &&
            command.Target is TaskLifecycle.InProgress or TaskLifecycle.Done)
        {
            var gate = await _workflowGate.EvaluateAsync(new WorkflowGateRequest(
                ObjectType: TaskApprovalService.ApprovalObjectType,
                ObjectId: task.Id.ToString(),
                ObjectRef: TaskApprovalService.BuildObjectRef(task.Id),
                RequestedTransition: command.Target == TaskLifecycle.InProgress ? "start" : "complete",
                RequestedTargetState: command.Target.ToString(),
                ActorId: _currentUser.UserId.ToString(),
                ReasonCode: command.Request.ReasonCode,
                CorrelationId: command.CorrelationId), ct);

            if (TaskWorkflowLinkGate.Holds(gate, task.ApprovalRequired))
            {
                return Response<NoContent>.Fail(
                    gate.BlockingMessage ?? "This transition is blocked pending approval.",
                    409,
                    gate.BlockingReasonCode ?? TaskReasonCodes.ApprovalPending,
                    command.CorrelationId);
            }
        }

        // ── Review-meeting gate (MOD-0357 S9, owner 2026-09-13; CT fix-up F1 2026-09-15) ────────────────
        // An INDEPENDENT check, deliberately its own `if` block rather than folded into the approval gate above:
        // the two ask different questions of different systems (MOD-0023's own decision vs. a RecordLink read
        // this module owns), and merging them would make one look like a special case of the other.
        //
        // Asked on → Done ONLY — the task's own DECISION. Never on → InProgress: scheduling and holding the review
        // meeting is part of the work, so starting (or resuming) must stay possible while the minutes are still to
        // come. The other decision path, submit-for-review, asks the same rule in SubmitTaskForReviewHandler.
        //
        // AFTER the approval gate so the reason matches the projection's precedence (approval first, then the
        // review meeting). Never calls IWorkflowTransitionGate or ITaskApprovalService: a LOCAL MOD-0024
        // precondition, not a second approval engine — see ReviewMeetingDecisionGate.
        if (command.Target == TaskLifecycle.Done
            && await ReviewMeetingDecisionGate.BlocksDecisionAsync(task, _types, _reviewMeetingGate, ct))
        {
            return ReviewMeetingDecisionGate.Refusal(command.CorrelationId);
        }

        /*
         * Review gate (Faz 3b) — the SAME engine, a SECOND decision.
         *
         * Asked only on `complete`, because that is the act a review gates: approval releases the work to START,
         * review releases it to CLOSE. Both go to MOD-0023 through the identical IWorkflowTransitionGate call and
         * differ only in WHICH object reference they name — MOD-0024 owns no review engine and reads no review
         * status of its own.
         *
         * The separate ObjectType is load-bearing rather than tidy: the gate resolves an instance with
         * GetLatestByObjectRefAsync, which returns the latest instance for one reference, so a shared reference
         * would make each gate read whichever decision started last. See TaskReviewService.
         *
         * FAIL-CLOSED like approval: an unevaluable gate counts as blocked, so a workflow outage cannot let
         * unreviewed work close.
         */
        // D2-FIX2 item 1 — the same rule as approval: a held review link is asked even after the requirement was
        // switched off, until the engine reports the review closed.
        if (TaskWorkflowLinkGate.AsksReview(task) && command.Target == TaskLifecycle.Done)
        {
            /*
             * No instance means the work was never SUBMITTED for review, and the gate cannot speak for a decision
             * nobody was asked for: with no instance it answers NotApplicable, which the gate contract treats as
             * allowed. So the requirement itself is enforced here first.
             *
             * That is not MOD-0024 deciding a review — `ReviewRequired` is MOD-0024's own flag, and all this says
             * is "this work has to go through review", never whether the review passed. The verdict is still read
             * from the instance, immediately below.
             */
            if (task.ReviewRequired && task.ReviewWorkflowInstanceId is null)
            {
                return Response<NoContent>.Fail(
                    "This task must be submitted for review before it can be completed.",
                    409, TaskReasonCodes.ReviewPending, command.CorrelationId);
            }

            var reviewGate = await _workflowGate.EvaluateAsync(new WorkflowGateRequest(
                ObjectType: TaskReviewService.ReviewObjectType,
                ObjectId: task.Id.ToString(),
                ObjectRef: TaskReviewService.BuildObjectRef(task.Id),
                RequestedTransition: "complete",
                RequestedTargetState: command.Target.ToString(),
                ActorId: _currentUser.UserId.ToString(),
                ReasonCode: command.Request.ReasonCode,
                CorrelationId: command.CorrelationId), ct);

            if (TaskWorkflowLinkGate.Holds(reviewGate, task.ReviewRequired))
            {
                /*
                 * The engine's own reason code is NOT passed through here, unlike the approval branch above.
                 * MOD-0023 answers in its own vocabulary — a blocked instance reports WORKFLOW_PENDING_APPROVAL
                 * whatever question it was asked — so forwarding it would tell a holder waiting on a REVIEWER that
                 * they are waiting for approval, and send them to the wrong person.
                 *
                 * The engine's MESSAGE is still forwarded: that is its description of its own state, and it is the
                 * useful half. Only the code, which the client routes on, is restated in MOD-0024's terms.
                 */
                return Response<NoContent>.Fail(
                    reviewGate.BlockingMessage ?? "This task cannot be completed while its review is open.",
                    409,
                    TaskReasonCodes.ReviewPending,
                    command.CorrelationId);
            }
        }

        /*
         * Dependency gate — the RULE, not the hint.
         *
         * The projection already computes this and ships `start` disabled with DEPENDENCY_BLOCKED beside it. That
         * is presentation: a caller can post straight to this endpoint, and until this check existed one did, and
         * a task with an open predecessor started anyway. Exactly the gap the cancel guard had, and the same cure.
         *
         * Placed AFTER the approval gate so the reason the caller is told matches the reason the projection shows:
         * an approval-pending task reports APPROVAL_PENDING from both sides, and the dependency reason is what
         * remains once the gates above are clear.
         *
         * Which edges apply is decided by TaskBlockingRules, the same source the projection uses — one rule, one
         * place, so the button and the refusal cannot disagree.
         */
        if (command.Target is TaskLifecycle.InProgress or TaskLifecycle.Done)
        {
            var blocker = await FindUnsatisfiedDependencyAsync(_dependencies, _tasks, task, command.Target, ct);
            if (blocker is not null)
            {
                return Response<NoContent>.Fail(
                    "A dependency has not been met yet.",
                    409, TaskReasonCodes.DependencyBlocked, command.CorrelationId);
            }
        }

        /*
         * Subtask gate (BL-035). AFTER the dependency gate, in the same order the projection resolves its
         * blockers, so the reason beside the greyed button is the reason this endpoint answers with.
         *
         * COMPLETION only. `start` is untouched — work can begin with its parts still open — and `cancel` must
         * stay possible, because cancelling a parent is what CancelOpenSubtasksAsync uses to close its children:
         * blocking it would make an unwanted task with open children impossible to call off.
         *
         * A subtask cannot itself have subtasks (one level only), so this query is always empty for a child and
         * the rule never applies to one. That needs no special case — the emptiness IS the special case.
         */
        if (command.Target == TaskLifecycle.Done)
        {
            var children = await _tasks.ListByParentAsync(task.Id, ct);
            if (TaskBlockingRules.OpenSubtasksBlockingCompletion(children).Count > 0)
            {
                return Response<NoContent>.Fail(
                    "A subtask is still open.",
                    409, TaskReasonCodes.SubtaskBlocked, command.CorrelationId);
            }
        }

        /*
         * ── CLOSURE OUTCOME GATE ─────────────────────────────────────────────────────────────────────────────
         *
         * AFTER every other gate and BEFORE any mutation, so a task refused here is byte-identical to the one
         * that arrived — the same placement the dependency and subtask gates already take.
         *
         * ⚠ ENFORCED HERE RATHER THAN IN THE DIALOG. A requirement a client can skip by not drawing a field is
         * not a requirement, and this endpoint is reachable without the dialog (the dispatch route, and every
         * future provider that closes a task through it).
         *
         * ⚠ AND SILENT FOR A TYPE WITH NO DICTIONARY. That is the backward-compatibility rule in one branch:
         * `OutcomesFor` returns empty for an unclassified task, for a type nobody has configured, and for the
         * hundred-odd tasks already open — and empty means this whole block does nothing at all.
         */
        if (ClosureDispositionFor(command.Target) is { } disposition)
        {
            var type = task.TaskTypeId is { } typeId ? await _types.GetByIdAsync(typeId, ct) : null;
            var offered = TaskTypeRules.OutcomesFor(type, disposition);

            if (offered.Count > 0)
            {
                var chosenCode = (command.Request.ReasonCode ?? string.Empty).Trim();
                if (chosenCode.Length == 0)
                {
                    return Response<NoContent>.Fail(
                        "This task's type asks what the closure was; none was chosen.",
                        400, TaskReasonCodes.ClosureOutcomeRequired, command.CorrelationId);
                }

                var chosen = offered.FirstOrDefault(outcome =>
                    string.Equals(outcome.Code, chosenCode, StringComparison.OrdinalIgnoreCase));
                if (chosen is null)
                {
                    /*
                     * Refused rather than stored. A code the type does not offer resolves to no label anywhere,
                     * so it would be printed raw on the closed task forever — and the dictionary's whole purpose
                     * is that a closure reads as words.
                     */
                    return Response<NoContent>.Fail(
                        "That closure outcome is not one this task's type offers.",
                        400, TaskReasonCodes.ClosureOutcomeUnknown, command.CorrelationId);
                }

                // ⭐ The flag is the OUTCOME's, never a global setting — see TaskClosureOutcome.RequiresReason.
                if (chosen.RequiresReason && string.IsNullOrWhiteSpace(command.Request.Note))
                {
                    return Response<NoContent>.Fail(
                        "This closure outcome requires a reason.",
                        400, TaskReasonCodes.ClosureReasonRequired, command.CorrelationId);
                }
            }
        }

        /*
         * Faz 2a — THE CLOSING NARRATIVE AND THE CLOSURE-STAGE FIELDS. Both ask only of `complete`/`cancel`;
         * every other transition leaves `ClosureNote` and `FieldValues` exactly as it found them.
         */
        string? closureNote = null;
        IReadOnlyList<TaskFieldValue>? closureFieldValues = null;
        if (ClosureDispositionFor(command.Target) is not null)
        {
            closureNote = string.IsNullOrWhiteSpace(command.Request.Note) ? null : command.Request.Note.Trim();
            if (closureNote is { Length: > TaskFieldLimits.MaxDescriptionLength })
            {
                return Response<NoContent>.Fail(
                    $"The closing note exceeds {TaskFieldLimits.MaxDescriptionLength} characters.",
                    400, TaskReasonCodes.ClosureNoteTooLong, command.CorrelationId);
            }

            var closureFields = await _fieldDefinitions.ValidateClosureFieldsAsync(
                command.Request.ClosureFieldValues, task.FieldValues, ct);
            if (!closureFields.IsValid)
            {
                return Response<NoContent>.Fail(
                    closureFields.Message!, 400, closureFields.ReasonCode!, command.CorrelationId);
            }

            closureFieldValues = closureFields.Values;
        }

        /*
         * D2-FIX2 item 1 — CANCELLING THE TASK WITHDRAWS WHAT IT STARTED IN MOD-0023, and a withdraw that did not happen
         * REFUSES the cancel (409, the codes an edit's withdraw answers with). Before, a cancelled task left its approval
         * or review running: decidable by the approver, read by nobody. Asked here, AFTER every gate and validation and
         * BEFORE any write, so a refused cancel leaves the task byte-identical — and only for a task that holds a link.
         *
         * The version is checked FIRST: a cancel that is going to lose its race anyway must not withdraw anything (the
         * edit's rule — MOD-0023 is not touched for a write that cannot land). A withdraw that succeeded and then lost a
         * race in the narrow window after this check leaves a cancelled instance under a still-open task; the retry finds
         * nothing open to withdraw and goes through.
         *
         * D2-FIX3 item 8 — asked also with NO link while a requirement is on (and a withdraw service is there): a start or
         * submission whose link write fell over left a live instance the task does not point at, found by its object
         * reference. Item 6 — the review goes first, the approval last (TaskWorkflowLinkGate.WithdrawAsync).
         */
        if (command.Target == TaskLifecycle.Cancelled
            && (TaskWorkflowLinkGate.MayHoldApproval(task, _approvals) || TaskWorkflowLinkGate.MayHoldReview(task, _reviews)))
        {
            if (task.Version != command.Request.ExpectedVersion)
            {
                return Response<NoContent>.Fail(
                    "The task changed meanwhile; reload and retry.",
                    409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
            }

            if (await RefuseUnlessWithdrawnAsync(task, command.CorrelationId, ct) is { } refused)
            {
                return refused;
            }
        }

        var previousLifecycle = task.Lifecycle;
        task.Lifecycle = command.Target;
        /*
         * ⚠ LEAVING WAITING DROPS THE WAITING STORY — and this line is a DEFECT FIX, not a new rule.
         *
         * Two comments already claimed it happened. `TaskItem.WaitingReason` said "Cleared when the task
         * resumes, so a stale reason never outlives the wait", and the inquire handler said the reason is copied
         * into history "because WaitingReason is CLEARED when the task resumes". MEASURED 2026-08-15: NOTHING in
         * the codebase ever set it back to null. A task parked in March and resumed in April still carried
         * March's sentence.
         *
         * It was invisible rather than harmless: `ResolveWaitingContext` only reads the field while the
         * lifecycle IS Waiting, so the stale value was hidden — until the task was parked a second time, when
         * the old sentence surfaced in the window before the new one was written, and nothing else could ever
         * trust the field.
         *
         * Here rather than per-branch: EVERY way out of Waiting passes through this handler (resume → InProgress,
         * complete → Done, cancel → Cancelled), and a per-branch clear is exactly the shape where the third
         * branch gets forgotten.
         */
        if (previousLifecycle == TaskLifecycle.Waiting && command.Target != TaskLifecycle.Waiting)
        {
            task.ClearWaiting();
        }

        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(
            KindFor(previousLifecycle, command.Target),
            _currentUser.UserId,
            // Faz 2a — THE COPY IN THE TRANSITION LOG. Every other act that carries a reason in the actor's own
            // words (wait, return, reassign) leaves one on its TaskTransition entry; closing a task never did —
            // MEASURED: this line read `reason: null` unconditionally, so a closing note reached the task and
            // stopped there. `closureNote` is null for every transition but complete/cancel, so nothing changes
            // for plan/start/resume/submit-for-review, which never carried a Note worth keeping anyway.
            reason: closureNote,
            reasonCode: command.Request.ReasonCode);

        if (closureFieldValues is not null)
        {
            // Faz 2a — MERGE, never replace. Entry-stage values (and any closure value from an earlier failed
            // attempt whose code is not in THIS payload) are left exactly as they were.
            var closureCodes = closureFieldValues
                .Select(value => value.DefinitionCode)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            task.FieldValues = task.FieldValues
                .Where(value => !closureCodes.Contains(value.DefinitionCode))
                .Concat(closureFieldValues)
                .ToList();
        }

        switch (command.Target)
        {
            case TaskLifecycle.Done:
                task.CompletedAt = DateTimeOffset.UtcNow;
                task.ClosureReasonCode = command.Request.ReasonCode;
                task.ClosureNote = closureNote;
                break;
            case TaskLifecycle.Cancelled:
                task.CancelledAt = DateTimeOffset.UtcNow;
                task.ClosureReasonCode = command.Request.ReasonCode;
                task.ClosureNote = closureNote;
                break;
            case TaskLifecycle.InProgress when task.StartAt is null:
                task.StartAt = DateTimeOffset.UtcNow;
                break;
        }

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        if (command.Target == TaskLifecycle.Cancelled)
        {
            await CancelOpenSubtasksAsync(task, command, ct);
        }

        /*
         * The REQUESTER is told their work is finished (WC-4). They asked for it; the holder already knows.
         *
         * The service's actor rule is what makes "I completed my own task" send nothing — a self-assigned task
         * has the same person on both ends, and telling them about their own act is the noise that teaches
         * people to ignore notifications.
         */
        if (command.Target == TaskLifecycle.Done)
        {
            var requester = task.CreatedByUserId is { } creator ? new[] { creator } : [];
            await TaskNotificationSafely.NotifyAsync(
                _notifications, _logger, task, TaskNotificationEvents.Completed,
                requester, _currentUser.UserId, ct);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }

    /// <summary>
    /// D2-FIX2 item 1 — withdraws the task's running approval and review; the refusal to answer with when one of them
    /// could not be withdrawn, or null when nothing is left open. The withdraw itself is MOD-0023's own cancel command,
    /// reached through the same services an edit uses — MOD-0024 never edits workflow state.
    ///
    /// <para>D2-FIX3 item 6 — REVIEW FIRST, approval last (see <see cref="TaskWorkflowLinkGate.WithdrawAsync"/>), and the
    /// code says how far it got: REVIEW_CANCEL_FAILED — nothing was withdrawn; APPROVAL_CANCEL_FAILED — the review was,
    /// the approval was not. The task is not written either way: the open one keeps it gated, the withdrawn review keeps its
    /// link for the next submission. Fail-closed: a held link with no withdraw service is a withdraw that did not happen.</para>
    /// </summary>
    private async Task<Response<NoContent>?> RefuseUnlessWithdrawnAsync(TaskItem task, string correlationId, CancellationToken ct) =>
        await TaskWorkflowLinkGate.WithdrawAsync(task, _approvals, _reviews, ct) switch
        {
            null => null,
            TaskReasonCodes.ReviewCancelFailed => Response<NoContent>.Fail(
                "The task was not cancelled: its running review could not be withdrawn; try again.",
                409, TaskReasonCodes.ReviewCancelFailed, correlationId),
            var code => Response<NoContent>.Fail(
                "The task was not cancelled: its running approval could not be withdrawn; try again.",
                409, code, correlationId)
        };

    /// <summary>
    /// WC-1 — which ACT this generic transition is, in the event log's vocabulary.
    ///
    /// <para>The target alone does not answer it: reaching <c>InProgress</c> from <c>Waiting</c> is resuming work
    /// somebody put down, and reaching it from <c>Planned</c> is starting it. Two different sentences for whoever
    /// reads the history later, so the previous state decides.</para>
    ///
    /// <para><c>Open</c> falls to <see cref="TaskTransitionKind.Unknown"/> because no edge in the lifecycle matrix
    /// targets it through this command — release, return and reassign rewind to Open through their own handlers,
    /// each declaring its own kind. If an edge to Open is ever added here, the coverage test fails on the Unknown
    /// rather than the history quietly filling with unnamed entries. That is the intended failure.</para>
    /// </summary>
    private static TaskTransitionKind KindFor(TaskLifecycle from, TaskLifecycle to)
        => to switch
        {
            TaskLifecycle.Done => TaskTransitionKind.Completed,
            TaskLifecycle.Cancelled => TaskTransitionKind.Cancelled,
            TaskLifecycle.InProgress => from == TaskLifecycle.Waiting
                ? TaskTransitionKind.Resumed
                : TaskTransitionKind.Started,
            TaskLifecycle.Planned => TaskTransitionKind.Planned,
            TaskLifecycle.Waiting => TaskTransitionKind.Waiting,
            TaskLifecycle.PendingReview => TaskTransitionKind.SubmittedForReview,
            _ => TaskTransitionKind.Unknown
        };

    /// <summary>
    /// Cancelling a parent cancels its still-open subtasks.
    ///
    /// <para>A subtask exists to serve its parent, so leaving it open would strand work in someone's İşlerim with
    /// no remaining reason to do it — and the person holding it has no way to discover the parent was called off.
    /// Subtasks already FINISHED (Done) or already Cancelled are left untouched: history is not rewritten.</para>
    ///
    /// <para>Best effort per child: one child losing an expected-version race must not fail the parent's
    /// cancellation, which already committed above.</para>
    /// </summary>
    private async Task CancelOpenSubtasksAsync(TaskItem parent, TransitionTaskItemCommand command, CancellationToken ct)
    {
        var children = await _tasks.ListByParentAsync(parent.Id, ct);
        foreach (var listed in children)
        {
            var child = listed;

            /*
             * D2-FIX4 item 7 — a child whose write LOSES after its approval or review was withdrawn is read again and tried
             * again (a bounded number of times). The withdraw lands before the write, so one lost race used to leave the
             * child OPEN with its approval already cancelled — its holder carrying work nobody can approve, the parent called
             * off. The re-read decides: a child somebody else closed meanwhile is left as it is; one still open is withdrawn
             * again (nothing left to cancel, or a NEW instance that started in between) and cancelled at its fresh version.
             */
            for (var attempt = 1; attempt <= MaxChildCancelAttempts; attempt++)
            {
                if (child.Lifecycle is TaskLifecycle.Done or TaskLifecycle.Cancelled)
                {
                    break;
                }

                /*
                 * D2-FIX2 item 1 — the parent's rule for its children: a child is not closed around an approval or review that
                 * is still decidable. The parent's own cancel has already committed, so a child whose withdraw fails cannot
                 * refuse it; that child stays OPEN (its holder still sees it, its approval still answers) and is named in the
                 * log, rather than closed with an orphan running under it. Same best-effort contract as the race below.
                 */
                // D2-FIX3 — the same withdraw as the parent's own (review first, approval last).
                if (await TaskWorkflowLinkGate.WithdrawAsync(child, _approvals, _reviews, ct) is not null)
                {
                    _logger.LogWarning(
                        "Subtask {ChildId} of cancelled task {ParentId} was left open: its running approval or review could "
                        + "not be withdrawn.", child.Id, parent.Id);
                    break;
                }

                // BL-439 — a cancelled child keeps no waiting story, the same rule the parent's own exit follows.
                child.ClearWaiting();
                child.Lifecycle = TaskLifecycle.Cancelled;
                child.CancelledAt = DateTimeOffset.UtcNow;
                /*
                 * ⚠ THE PARENT'S OUTCOME IS **NOT** COPIED ONTO THE CHILD — changed with the closure dictionary.
                 *
                 * This line read `child.ClosureReasonCode = command.Request.ReasonCode`. It was harmless only because
                 * the value was ALWAYS null: the browser hard-coded `reasonCode: null`, so the copy never carried
                 * anything. The moment a real outcome flows, the copy becomes a defect — the code comes from the
                 * PARENT's type dictionary, and a subtask may be a different type, or no type at all. The child would
                 * then store a code its own type does not offer, resolve to no label, and print a raw
                 * `COMPLETED_PARTIALLY` on a task nobody classified that way.
                 *
                 * It is also not what happened. The child was not called off for the parent's reason; it was called
                 * off BECAUSE ITS PARENT WAS, and that fact is already recorded — as its own Cancelled transition,
                 * below, in the child's own feed. An outcome invented for it here would be this module answering a
                 * question that belongs to the child's type.
                 */
                child.UpdatedBy = _currentUser.ActorName;
                // The child's own history records the cancellation as its own event, actored by whoever called off the
                // parent. Its holder learns from the child's feed why work they were carrying stopped.
                child.Declare(
                    TaskTransitionKind.Cancelled,
                    _currentUser.UserId,
                    reason: null,
                    // Same reasoning as the closure code above: the parent's classification is not the child's.
                    reasonCode: null);

                if (await _tasks.UpdateAsync(child, child.Version, ct))
                {
                    break;
                }

                // The write lost its race: what the store holds now is the child to decide about.
                var fresh = await _tasks.GetByIdAsync(child.Id, ct);
                if (fresh is null)
                {
                    break;
                }

                child = fresh;
                if (attempt == MaxChildCancelAttempts)
                {
                    _logger.LogWarning(
                        "Subtask {ChildId} of cancelled task {ParentId} lost its cancel write {Attempts} times and was left open; "
                        + "its approval or review was withdrawn.", child.Id, parent.Id, MaxChildCancelAttempts);
                }
            }
        }
    }

    /// <summary>D2-FIX4 item 7 — how many times a subtask's cancel is tried while its write keeps losing its race.</summary>
    internal const int MaxChildCancelAttempts = 3;

    /// <summary>
    /// The first predecessor that has not reached the state its edge waits for, or null when nothing is in the
    /// way. Reads only the edges this task WAITS ON (<c>ListByTaskIdAsync</c> returns exactly those), and only the
    /// ones whose type gates the act being attempted.
    ///
    /// <para>An edge whose far end cannot be read blocks NOTHING. That mirrors the projection, which drops such an
    /// edge rather than showing an unnamed blocker: refusing on a predecessor the caller cannot see or reach would
    /// park the task with no way to clear it.</para>
    ///
    /// <para>Static and internal so <see cref="AnswerInquiryHandler"/> asks the SAME rule when an answer returns a
    /// task to InProgress (BL-439) — a second copy is how two gates come to disagree.</para>
    /// </summary>
    internal static async Task<TaskItem?> FindUnsatisfiedDependencyAsync(
        ITaskDependencyRepository dependencies,
        ITaskItemRepository tasks,
        TaskItem task,
        TaskLifecycle target,
        CancellationToken ct)
    {
        var edges = await dependencies.ListByTaskIdAsync(task.Id, ct);
        if (edges.Count == 0)
        {
            return null;
        }

        var gatedAct = target == TaskLifecycle.InProgress
            ? TaskBlockingRules.StartActionCode
            : TaskBlockingRules.CompleteActionCode;

        var relevant = edges
            .Where(edge => TaskBlockingRules.AffectedActionCode(edge.DependencyType) == gatedAct)
            .ToList();
        if (relevant.Count == 0)
        {
            return null;
        }

        // One batched read for every predecessor involved, never one per edge.
        var predecessors = (await tasks.ListByIdsAsync(
                relevant.Select(edge => edge.DependsOnTaskItemId).Distinct().ToList(), ct))
            .ToDictionary(item => item.Id);

        foreach (var edge in relevant)
        {
            if (predecessors.TryGetValue(edge.DependsOnTaskItemId, out var predecessor)
                && !TaskBlockingRules.IsSatisfied(edge.DependencyType, predecessor))
            {
                return predecessor;
            }
        }

        return null;
    }
}

/// <summary>
/// Hand finished work to a reviewer — InProgress → PendingReview, and the MOD-0023 instance that carries the
/// decision.
///
/// <para><b>The whole point of the slice.</b> The transition is MOD-0024's (its own lifecycle moves), the DECISION
/// is MOD-0023's (an instance is opened and MOD-0023 answers it). Nothing here approves, rejects, or records a
/// verdict; there is no review status to write, because the status is the instance's.</para>
/// </summary>
public sealed class SubmitTaskForReviewHandler : IRequestHandler<SubmitTaskForReviewCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITaskReviewService _reviews;
    // Read-only access to what MOD-0023 says about an instance. The approval service owns this read because it is
    // keyed by INSTANCE id and never asks what the instance decides, so it serves both decisions unchanged.
    private readonly ITaskApprovalService _reviewStates;
    private readonly ILogger<SubmitTaskForReviewHandler> _logger;

    /// <summary>MOD-0357 S9 (CT fix-up F1, 2026-09-15) — submitting for review is a DECISION the review-meeting
    /// gate holds back, so this handler asks the same shared rule TransitionTaskItemHandler asks on → Done (see
    /// <see cref="ReviewMeetingDecisionGate"/>). OPTIONAL for the same reason as that handler's own seam: every
    /// test written before this constructs the handler directly. A null seam fails CLOSED — but only for a task
    /// that carries a type, and no pre-existing submit test's task does.</summary>
    private readonly ITaskTypeRepository? _types;
    private readonly IReviewMeetingGateReader? _reviewMeetingGate;

    private readonly ITaskWriteGate _writeGate;

    public SubmitTaskForReviewHandler(
        ITaskItemRepository tasks,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        ITaskReviewService reviews,
        ITaskApprovalService reviewStates,
        ILogger<SubmitTaskForReviewHandler> logger,
        ITaskWriteGate writeGate,
        ITaskTypeRepository? types = null,
        IReviewMeetingGateReader? reviewMeetingGate = null)
    {
        _writeGate = writeGate;
        _reviewStates = reviewStates;
        _tasks = tasks;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
        _reviews = reviews;
        _logger = logger;
        _types = types;
        _reviewMeetingGate = reviewMeetingGate;
    }

    public async Task<Response<NoContent>> Handle(SubmitTaskForReviewCommand command, CancellationToken ct)
    {
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        /*
         * BL-361 — the SAME question Start/Complete now ask, for the same reason: submitting work for review is
         * "I am done with my part," and this handler never asked whose part it was. See the sibling comment in
         * TransitionTaskItemHandler for the full rationale; it applies verbatim here.
         */
        if (task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the assignee may perform this action.",
                403, DocumentManagementReasonCodes.PermissionDenied, command.CorrelationId);
        }

        /*
         * A task that never asked for a review cannot be submitted for one. The projection simply does not offer
         * the action, but a caller can post straight to this endpoint — and a hidden control is presentation while
         * the refusal is the rule. Without this, any task could be parked in PendingReview with a workflow nobody
         * asked for, and `complete` would then be gated by it.
         */
        if (!task.ReviewRequired)
        {
            return Response<NoContent>.Fail(
                "This task does not require a review.",
                409, TaskReasonCodes.ReviewNotRequired, command.CorrelationId);
        }

        /*
         * B2 follow-up — the submitter starts the review, and MOD-0023 never lets whoever started an instance approve
         * it. A review routed back to its own submitter could therefore never be closed. Refused BEFORE anything is
         * opened in MOD-0023.
         */
        if (task.ReviewerCandidateUserId is { } reviewer && reviewer == _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "You cannot review your own submission.",
                409, TaskReasonCodes.ReviewerIsSubmitter, command.CorrelationId);
        }

        /*
         * RESUBMISSION after a refusal. A task refused by its reviewer stays in PendingReview on the record while
         * the projection reports it as InProgress — the work is back with its holder — so the lifecycle matrix,
         * which has no PendingReview → PendingReview edge, would refuse the second round and leave the work with
         * nothing to press.
         *
         * Allowed ONLY when MOD-0023 says the current review was refused. That verdict is READ from the instance,
         * never assumed from the lifecycle: a task still waiting on its reviewer is refused in the held-link block
         * below with REVIEW_PENDING, because resubmitting work someone is holding right now would silently replace
         * their review.
         */
        /*
         * D2-FIX3 item 2 — THE HELD LINK IS READ WHATEVER THE LIFECYCLE. This used to be asked only in PendingReview, so a
         * task whose review was still open but whose lifecycle had been rewound (a hand-over before D2-FIX3, or data left
         * that way) took the ordinary path: a new round started under a new key, the link was overwritten and the first
         * review stayed decidable with nobody reading it. Now a held review MOD-0023 has not closed refuses the submission
         * with REVIEW_PENDING in every lifecycle (in PendingReview too since the task-request merge — it answered the
         * lifecycle's INVALID_STATE there before). A closed one (refused, withdrawn, approved) lets a new round begin; the
         * resubmission self-loop (PendingReview → PendingReview) still exists only in PendingReview — the lifecycle matrix
         * is not touched.
         */
        var resubmitting = false;
        if (task.ReviewWorkflowInstanceId is { } heldInstance)
        {
            /*
             * D2-FIX4 item 2 — A STATE THAT CANNOT BE READ IS NOT "STILL OPEN". Read as outstanding (Resolve's fail-closed
             * answer for the projection) it refused this submission REVIEW_PENDING — a permanent 409 for what may be a moment's
             * outage. Opening a new round on a guess would be the orphan this round exists to stop (the held review might
             * still be running), so the answer is a TRANSIENT one: 503, the task untouched, the same call safe to repeat. The
             * existing REVIEW_START_FAILED code ("the review could not be started, the task is unchanged, try again") is the
             * one that says exactly that — no new sentence.
             */
            IReadOnlyDictionary<Guid, TaskApprovalState> states;
            try
            {
                states = await _reviewStates.GetStatesAsync([heldInstance], ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "The review {InstanceId} of task {TaskId} could not be read; the submission is refused as transient.",
                    heldInstance, task.Id);
                return ReviewStateUnreadable(command.CorrelationId);
            }

            if (!states.ContainsKey(heldInstance))
            {
                _logger.LogWarning("The review {InstanceId} of task {TaskId} is not listed by the engine; the submission is refused as transient.",
                    heldInstance, task.Id);
                return ReviewStateUnreadable(command.CorrelationId);
            }

            var (stillOpen, sentBack) = TaskReviewView.Resolve(task, states);
            /*
             * WP-WCN-TASK-REQUEST-01 (merge) — a held review that is still open answers REVIEW_PENDING in PendingReview
             * too. It answered the lifecycle's TASK_INVALID_STATE there ("not allowed in the current state"), which named
             * no reason, and the screen's own sentence for this case ("this task already has an open review",
             * reasonOverridesFor('submitReview')) was never reached. A review sent back is still the resubmission, and a
             * CLOSED one in PendingReview still gets the lifecycle's answer below, as before.
             */
            if (task.Lifecycle == TaskLifecycle.PendingReview && sentBack)
            {
                resubmitting = true;
            }
            else if (stillOpen)
            {
                return Response<NoContent>.Fail(
                    "This task's review is still open; it cannot be submitted again until that review is closed.",
                    409, TaskReasonCodes.ReviewPending, command.CorrelationId);
            }
        }

        if (!resubmitting && !_lifecycle.CanTransition(task, TaskLifecycle.PendingReview, out var reasonCode))
        {
            return Response<NoContent>.Fail(
                "This transition is not allowed in the task's current state.",
                409, reasonCode ?? TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * Review-meeting gate (MOD-0357 S9, CT fix-up F1 2026-09-15) — the same shared rule → Done asks in
         * TransitionTaskItemHandler: a type that requires a review meeting cannot hand its work to a reviewer until
         * a non-cancelled linked meeting has published minutes. Applies to a resubmission after a refusal too, so
         * the projection's hint and this refusal agree on every path that leads here.
         *
         * BEFORE TryStartReviewAsync, and that placement is the approval boundary: a refused submit opens no
         * MOD-0023 instance, so nothing is left behind in MOD-0023 and no review outcome is touched.
         */
        if (await ReviewMeetingDecisionGate.BlocksDecisionAsync(task, _types, _reviewMeetingGate, ct))
        {
            return ReviewMeetingDecisionGate.Refusal(command.CorrelationId);
        }

        /*
         * The instance is opened BEFORE the lifecycle moves, which is the opposite order to the approval toggle on
         * an edit — and deliberately so. There, the edit is the user's work and must survive a workflow outage, so
         * the write commits first and the handoff follows. Here the handoff IS the act: a task sitting in
         * PendingReview with no instance is a task waiting on a reviewer who was never asked, and `complete` would
         * then refuse forever with no way to clear it.
         */
        var started = await _reviews.StartReviewAsync(task, ct);
        var instanceId = started.InstanceId;
        if (instanceId is null)
        {
            _logger.LogWarning(
                "Review could not be started for task {TaskId}; it stays in progress rather than waiting on nobody.",
                task.Id);
            if (started.RefusalReasonCode == Workflow.WorkflowReasonCodes.WorkflowNoEligibleApprover)
            {
                // D2-FIX1 — not "try again": nobody but the submitter could review it, and a retry changes nothing until
                // the reviewer does. D2-FIX2 (CT item 7) — answered in MOD-0024's own code: the engine's
                // WORKFLOW_NO_ELIGIBLE_APPROVER stays the engine's answer to its own callers; a review is not an approval.
                return Response<NoContent>.Fail(
                    "Nobody other than you can review this task; choose another reviewer.",
                    409, TaskReasonCodes.ReviewNoEligibleReviewer, command.CorrelationId);
            }

            /*
             * REVIEW_START_FAILED, not REVIEW_PENDING. Nothing is waiting: the handoff was refused, so there is
             * no reviewer to wait on and the caller can simply retry. Reporting it as "pending" pointed the user
             * at a reviewer who was never asked — the same distinction approval already draws between its
             * start-failed and approver-pending texts.
             */
            return Response<NoContent>.Fail(
                "The review could not be started. The task is unchanged; try again.",
                409, TaskReasonCodes.ReviewStartFailed, command.CorrelationId);
        }

        task.ReviewWorkflowInstanceId = instanceId;
        task.Lifecycle = TaskLifecycle.PendingReview;
        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(TaskTransitionKind.SubmittedForReview, _currentUser.UserId);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            // The review IS open; only the task's move lost the race.
            _logger.LogWarning(
                "Review instance {InstanceId} started for task {TaskId} but the task lost a concurrency race.",
                instanceId, task.Id);

            /*
             * D2-FIX5 item 1 — WHO WON DECIDES WHAT HAPPENS TO THE ROUND. This used to leave it running unconditionally ("the
             * retry finds it"), which is true only while somebody retries. The writer who made this write lose may have
             * switched the review requirement off, cancelled the task or deleted it — each of them looked for a running
             * review BEFORE this start opened one, found none, and finished; nobody will look again, and the reviewer kept a
             * decision on work that no longer asks for one. So the task is read again: when it still wants a review and is
             * open, the round stays (the retry adopts it, one live review per task); otherwise the round just started is
             * withdrawn, and a withdraw that fails is logged with the link stored on the task for the next look to find.
             * Never throws: the answer below is this submission's own, whatever happens to the round.
             */
            await TaskWorkflowLinkGate.WithdrawUnwantedStartAsync(
                task, review: true, _tasks, approvals: null, _reviews, _logger, ct);

            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }

    private static Response<NoContent> ReviewStateUnreadable(string correlationId) =>
        Response<NoContent>.Fail(
            "The review could not be read right now. The task is unchanged; try again.",
            503, TaskReasonCodes.ReviewStartFailed, correlationId);
}

/// <summary>
/// Set (or move) a personal plan — a DAY, or a time BLOCK on that day. The FIRST plan (Open → Planned) and a RE-plan
/// (Planned → Planned) are the same write, so one handler covers both rather than the create/update split every
/// other transition has.
///
/// <para>Deliberately NOT routed through <see cref="TransitionTaskItemCommand"/>: the date is required here and
/// meaningless for the other nine transitions, and Planned→Planned is a self-loop no other caller of that
/// command needs (see <see cref="TaskLifecycleService.CanTransition"/>).</para>
///
/// <para><b>WP-TASK-CALENDAR-ENGINE-01 — the block.</b> A block is an absolute UTC start + a length (a whole number
/// of 15-minute steps; the estimate, else 60 minutes, when none is given). Its day is derived in the time zone of the
/// holder's company (503, nothing written, when that zone cannot be read). It is cut at the end of the day's working
/// window, and what is left of the estimate is ANSWERED (<c>remainingMinutes</c>), never stored. Two blocks of the same holder may not overlap — a hard 409; a meeting
/// or the edge of the working day only WARNS, and the plan is saved. The working window comes from
/// <see cref="IWorkingHoursProvider"/> and nowhere else.</para>
/// </summary>
public sealed class PlanTaskItemHandler : IRequestHandler<PlanTaskItemCommand, Response<PlanTaskItemResultDto>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;
    private readonly IWorkingHoursProvider _workingHours;
    private readonly ICalendarMeetingReader _meetings;

    private readonly ITaskWriteGate _writeGate;

    public PlanTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        IWorkingHoursProvider workingHours,
        ICalendarMeetingReader meetings,
        ITaskWriteGate writeGate)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
        _workingHours = workingHours;
        _meetings = meetings;
    }

    public async Task<Response<PlanTaskItemResultDto>> Handle(PlanTaskItemCommand command, CancellationToken ct)
    {
        var request = command.Request;

        // A JSON body that omits both fields leaves them null (or, from an older client, the date at its zero
        // value) — nobody types year 1, so both read as "not supplied" and get our own reason code instead of a
        // framework-shaped validation error.
        var plannedDate = request.PlannedDate is { } date && date != default ? date : (DateTimeOffset?)null;
        var plannedStartAt = request.PlannedStartAt is { } start && start != default ? start : (DateTimeOffset?)null;
        if (plannedDate is null && plannedStartAt is null)
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "A planned date is required.", 400, TaskReasonCodes.PlanDateRequired, command.CorrelationId);
        }

        // A length only means something for a block, and a block is whole 15-minute steps.
        if (request.DurationMinutes is { } asked
            && (plannedStartAt is null || !TaskPlanBlockRules.IsValidDuration(asked)))
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "A block length must be a whole number of 15-minute steps, at least 15 minutes, and needs a start.",
                400, TaskReasonCodes.PlanDurationInvalid, command.CorrelationId);
        }

        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<PlanTaskItemResultDto>(command.CorrelationId);
        }

        /*
         * BL-449 (owner, 2026-09-29) — ONLY THE HOLDER PLANS. A plan is a block of the holder's own time, so it is
         * theirs to place; the requester states their expectation with the due date. This replaces BL-361's
         * "holder or requester" rule, and TaskWorkItemProvider stops offering `plan` on the requester's row in the
         * same change so the button and the rule cannot disagree.
         */
        if (task.AssigneeUserId is null || task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "Only the person holding this task may plan it.",
                403, TaskReasonCodes.PlanNotHolder, command.CorrelationId);
        }

        if (!_lifecycle.CanTransition(task, TaskLifecycle.Planned, out var reasonCode))
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "This transition is not allowed in the task's current state.",
                409, reasonCode ?? TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * Validation stays deliberately LOOSE about WHEN: nothing compares the plan against DueAt or against today.
         * A plan after the source due date is a real situation — "I won't make it, planning for the 5th instead" —
         * and refusing it would force the user to pick an earlier date just to get the write accepted. A date in
         * the past is accepted for the same reason. The screen surfaces the mismatch (renderPlanDates /
         * wcn-date-conflict). If a future reader is tempted to add a range check here, this is the comment telling
         * them not to. What IS refused is about the holder's TIME, below: two blocks in the same hour.
         */
        var warnings = new List<TaskPlanWarningDto>();
        int? remainingMinutes = null;
        var truncated = false;

        if (plannedStartAt is null)
        {
            // A DAY plan. Moving a block back to a day-only plan clears the block: one plan, one shape.
            task.PlannedDate = plannedDate;
            task.PlannedStartAt = null;
            task.PlannedDurationMinutes = null;
        }
        else
        {
            var startUtc = plannedStartAt.Value.ToUniversalTime();
            var utcDay = DateOnly.FromDateTime(startUtc.UtcDateTime);

            // ±1 day around the UTC date covers every offset; the provider's own zone picks the local day.
            var hours = await _workingHours.GetWorkingWindowsAsync(
                _currentUser.UserId, utcDay.AddDays(-1), utcDay.AddDays(1), ct);
            if (hours.ZoneSource == CompanyTimeZoneSource.Unreadable)
            {
                // MOD-0024 §23 — the plan day would be written on a guessed zone: nothing is written, retry later.
                return Response<PlanTaskItemResultDto>.Fail(
                    "The time zone could not be read.", 503, correlationId: command.CorrelationId);
            }

            var localDay = hours.LocalDateOf(startUtc);

            var fit = TaskPlanBlockRules.Fit(
                startUtc,
                request.DurationMinutes ?? TaskPlanBlockRules.DefaultDuration(task.EstimateHours),
                hours.DayOf(localDay));
            var endUtc = startUtc.AddMinutes(fit.DurationMinutes);

            var conflict = await FindConflictAsync(task, startUtc, endUtc, ct);
            if (conflict is not null)
            {
                return Response<PlanTaskItemResultDto>.FailWithData(
                    $"This block overlaps \"{conflict.Title}\", which you have planned for the same time.",
                    409,
                    TaskReasonCodes.PlanConflict,
                    new PlanTaskItemResultDto(
                        task.Id, task.PlannedDate, task.PlannedStartAt, task.PlannedDurationMinutes,
                        RemainingMinutes: null, Truncated: false, Warnings: [], Conflict: conflict),
                    command.CorrelationId);
            }

            if (fit.OutsideWorkingHours)
            {
                warnings.Add(new TaskPlanWarningDto(TaskPlanWarningCodes.OutsideWorkingHours));
            }

            foreach (var meeting in await _meetings.ListMineAsync(_currentUser.UserId, startUtc, endUtc, ct))
            {
                warnings.Add(new TaskPlanWarningDto(
                    TaskPlanWarningCodes.OverlapsMeeting, meeting.Title, meeting.StartAt, meeting.EndAt));
            }

            task.PlannedStartAt = startUtc;
            task.PlannedDurationMinutes = fit.DurationMinutes;
            task.PlannedDate = LocalMidnight(localDay, hours.TimeZone);
            remainingMinutes = TaskPlanBlockRules.RemainingMinutes(task.EstimateHours, fit.DurationMinutes);
            truncated = fit.Truncated;
        }

        task.Lifecycle = TaskLifecycle.Planned;
        task.UpdatedBy = _currentUser.ActorName;
        /*
         * Declared even for a RE-plan, where Planned → Planned moves nothing the diff can see. Moving a date IS a
         * transition — "this slipped twice" is a fact the history has to be able to tell — so the intent is what
         * makes the entry, and the repository writes it because something was declared rather than because
         * something differed.
         */
        task.Declare(TaskTransitionKind.Planned, _currentUser.UserId);

        if (!await _tasks.UpdateAsync(task, request.ExpectedVersion, ct))
        {
            return Response<PlanTaskItemResultDto>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        return Response<PlanTaskItemResultDto>.Success(
            new PlanTaskItemResultDto(
                task.Id, task.PlannedDate, task.PlannedStartAt, task.PlannedDurationMinutes,
                remainingMinutes, truncated, warnings),
            200,
            command.CorrelationId);
    }

    /// <summary>
    /// The first of the holder's OTHER live blocks this one would overlap. Scoped by the repository to the tenant and
    /// by the query to the holder — somebody else's calendar is never consulted. Day-only plans have no hours and
    /// never conflict; closed work no longer occupies its hour.
    /// </summary>
    private async Task<TaskPlanConflictDto?> FindConflictAsync(
        TaskItem task, DateTimeOffset startUtc, DateTimeOffset endUtc, CancellationToken ct)
    {
        var other = (await _tasks.ListByAssigneeAsync(_currentUser.UserId, ct))
            .Where(t => t.Id != task.Id
                        && !_lifecycle.IsTerminal(t)
                        && t.PlannedStartAt is not null
                        && t.PlannedDurationMinutes is not null)
            .Select(t => (Task: t, Start: t.PlannedStartAt!.Value, End: t.PlannedStartAt!.Value.AddMinutes(t.PlannedDurationMinutes!.Value)))
            .Where(b => TaskPlanBlockRules.Overlaps(startUtc, endUtc, b.Start, b.End))
            .OrderBy(b => b.Start)
            .FirstOrDefault();

        return other.Task is null ? null : new TaskPlanConflictDto(other.Task.Id, other.Task.Title, other.Start, other.End);
    }

    /// <summary>The start of a local day as an instant carrying that day's offset, so its date reads as the local day.</summary>
    private static DateTimeOffset LocalMidnight(DateOnly localDay, TimeZoneInfo timeZone)
    {
        var midnight = localDay.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return new DateTimeOffset(midnight, timeZone.GetUtcOffset(midnight));
    }
}

/// <summary>
/// WP-TASK-CALENDAR-ENGINE-01 — take a task off the holder's calendar. Clears the plan day and block and returns the
/// lifecycle to before the plan (Planned → Open, a move the lifecycle matrix already allows).
///
/// <para>Holder only, like plan (BL-449). Only from <see cref="TaskLifecycle.Planned"/>: an Open task was never
/// planned, and a started/waiting/closed task cannot go back to before its plan — both answer
/// <c>TASK_UNPLAN_NOT_ALLOWED</c> rather than silently clearing a date.</para>
/// </summary>
public sealed class UnplanTaskItemHandler : IRequestHandler<UnplanTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;

    private readonly ITaskWriteGate _writeGate;

    public UnplanTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        ITaskWriteGate writeGate)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
    }

    public async Task<Response<NoContent>> Handle(UnplanTaskItemCommand command, CancellationToken ct)
    {
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        if (task.AssigneeUserId is null || task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the person holding this task may change its plan.",
                403, TaskReasonCodes.PlanNotHolder, command.CorrelationId);
        }

        if (task.Lifecycle != TaskLifecycle.Planned || !_lifecycle.CanTransition(task, TaskLifecycle.Open, out _))
        {
            return Response<NoContent>.Fail(
                "Only a planned task that has not started can be taken off the calendar.",
                409, TaskReasonCodes.UnplanNotAllowed, command.CorrelationId);
        }

        task.Lifecycle = TaskLifecycle.Open;
        task.PlannedDate = null;
        task.PlannedStartAt = null;
        task.PlannedDurationMinutes = null;
        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(TaskTransitionKind.Unplanned, _currentUser.UserId, command.Request.Note, command.Request.ReasonCode);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// Park a task in <see cref="TaskLifecycle.Waiting"/> because the holder is blocked on someone else.
///
/// <para>This is the ENTRY to Waiting. The lifecycle and its transition matrix have always allowed the state, and
/// the projection gained a way OUT of it (resume), but no endpoint ever targeted it — so Waiting was reachable
/// only on paper and the Task Center's "Bekleyen" segment could fill from approval alone. A user with no way to
/// say "I am blocked" either leaves the task looking active or cancels it, and neither is true.</para>
///
/// <para>Deliberately NOT routed through <see cref="TransitionTaskItemCommand"/>: the reason is mandatory here,
/// and waiting is not "progress", so it never consults the workflow approval gate. Leaving Waiting DOES —
/// resuming targets InProgress, which the gate covers (TaskApprovalHttpContractTests).</para>
/// </summary>
public sealed class InquireTaskItemHandler : IRequestHandler<InquireTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITaskSeatDirectory _seats;
    private readonly IPositionRepository _positions;
    private readonly IOrganizationUnitRepository _organizationUnits;
    private readonly ITaskNotificationService _notifications;
    private readonly ILogger<InquireTaskItemHandler> _logger;

    private readonly ITaskWriteGate _writeGate;

    public InquireTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        ITaskSeatDirectory seats,
        IPositionRepository positions,
        IOrganizationUnitRepository organizationUnits,
        ITaskNotificationService notifications,
        ILogger<InquireTaskItemHandler> logger,
        ITaskWriteGate writeGate)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
        _seats = seats;
        _positions = positions;
        _organizationUnits = organizationUnits;
        _notifications = notifications;
        _logger = logger;
    }

    public async Task<Response<NoContent>> Handle(InquireTaskItemCommand command, CancellationToken ct)
    {
        var reason = command.Request.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason))
        {
            // "Waiting" with no stated cause is not information anyone can act on — least of all the person who
            // reads the task next week.
            return Response<NoContent>.Fail(
                "Say what the task is waiting for.",
                400, TaskReasonCodes.WaitingReasonRequired, command.CorrelationId);
        }

        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        // Only the holder can declare a wait: it is a statement about their own work.
        if (task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the current holder can park this task in waiting.",
                403, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        if (!_lifecycle.CanTransition(task, TaskLifecycle.Waiting, out var reasonCode))
        {
            return Response<NoContent>.Fail(
                "This transition is not allowed in the task's current state.",
                409, reasonCode ?? TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * WHO, when there is a who — validated before it is stored.
         *
         * The person must be somebody this tenant can actually assign work to. That is not pedantry: an
         * unvalidated id would let a caller park a task "waiting on" an identity from another tenant, and the
         * projection would then resolve and PRINT that person's name to everyone who can read the task.
         *
         * The SAME resolver the assignment picker uses, so "who may be named" has one answer. An id nobody can
         * assign to is refused with the assignment code rather than silently dropped — a dropped selection is a
         * screen that shows nobody after the user chose somebody.
         */
        if (command.Request.WaitingOnUserId is { } waitingOn)
        {
            // BL-439 — nor the holder themselves. Waiting on yourself is not a wait anyone can end but you, and
            // naming yourself would make you the addressee of your own question — the one person who may answer
            // it — which turns `answer` into a way round every gate `resume` asks.
            if (waitingOn == Guid.Empty || waitingOn == _currentUser.UserId)
            {
                return Response<NoContent>.Fail(
                    "The person being waited on is not valid.",
                    400, TaskReasonCodes.AssigneeInvalid, command.CorrelationId);
            }

            var assignable = TaskAssigneeEligibility.ResolveAssignableUserIds(
                await _seats.ActiveAsync(ct),
                await _positions.GetAllAsync(ct),
                await _organizationUnits.GetAllAsync(ct));

            if (!assignable.Contains(waitingOn))
            {
                return Response<NoContent>.Fail(
                    "That person cannot be named here.",
                    400, TaskReasonCodes.AssigneeNotAssignable, command.CorrelationId);
            }
        }

        task.Lifecycle = TaskLifecycle.Waiting;
        task.WaitingReason = reason;
        // Null when nobody was named — and that ASSIGNMENT matters, not just the store: parking a task a second
        // time without naming anybody must not inherit the person from the first wait.
        task.WaitingOnUserId = command.Request.WaitingOnUserId;
        task.UpdatedBy = _currentUser.ActorName;
        // The reason travels into the history because the waiting story is CLEARED when the task leaves Waiting:
        // without a copy here, "what was this blocked on in March" would have no answer anywhere.
        task.Declare(TaskTransitionKind.Waiting, _currentUser.UserId, reason);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        /*
         * BL-439 — THE PERSON BEING ASKED IS TOLD. Until this line the question was stored ("who" and "why") and
         * shown only on the ASKER's own card; nothing reached the one person who could unblock the work. Their
         * Task Center inbox now carries the question as its own item (TaskWorkItemProvider), and this is what
         * tells them it is there — through the module's one notification road, after the write committed, and
         * never able to fail it.
         *
         * Nobody named, nobody told: a wait on a supplier has no addressee here.
         */
        if (task.WaitingOnUserId is { } asked)
        {
            await TaskNotificationSafely.NotifyAsync(
                _notifications, _logger, task, TaskNotificationEvents.InquiryAsked,
                [asked], _currentUser.UserId, ct);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// BL-439 — the ANSWER: the second half of "Bilgi bekle" (Oracle BPM "Request Information → Submit Information",
/// SAP Inbox "Clarification").
///
/// <para>The person a waiting task names in <see cref="TaskItem.WaitingOnUserId"/> answers it. The answer goes into
/// the task's history as <see cref="TaskTransitionKind.InquiryAnswered"/>, in their own words; the waiting story
/// is cleared; the task returns to the lifecycle it had BEFORE it was parked; and the holder is told.</para>
///
/// <para><b>The addressee gains nothing else.</b> This handler and a comment are the ONLY writes they can reach: the
/// write gate refuses every change and every administrative verb to a reader by being asked (FIX3, item 8), and
/// start, complete, cancel, reassign and return keep asking their own holder/requester questions besides. The answer
/// is not an act on the work — it is information handed back to the person doing it.</para>
/// </summary>
public sealed class AnswerInquiryHandler : IRequestHandler<AnswerInquiryCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskTransitionRepository _transitions;
    private readonly ITaskLifecycleService _lifecycle;
    private readonly ICurrentUserContext _currentUser;
    private readonly IWorkflowTransitionGate _workflowGate;
    private readonly ITaskDependencyRepository _dependencies;
    private readonly ITaskNotificationService _notifications;
    private readonly ILogger<AnswerInquiryHandler> _logger;

    private readonly ITaskWriteGate _writeGate;

    public AnswerInquiryHandler(
        ITaskItemRepository tasks,
        ITaskTransitionRepository transitions,
        ITaskLifecycleService lifecycle,
        ICurrentUserContext currentUser,
        IWorkflowTransitionGate workflowGate,
        ITaskDependencyRepository dependencies,
        ITaskNotificationService notifications,
        ILogger<AnswerInquiryHandler> logger,
        ITaskWriteGate writeGate)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _transitions = transitions;
        _lifecycle = lifecycle;
        _currentUser = currentUser;
        _workflowGate = workflowGate;
        _dependencies = dependencies;
        _notifications = notifications;
        _logger = logger;
    }

    public async Task<Response<NoContent>> Handle(AnswerInquiryCommand command, CancellationToken ct)
    {
        var answer = command.Request.Answer?.Trim();
        if (string.IsNullOrWhiteSpace(answer))
        {
            // An empty answer unblocks nothing — the holder would be told "answered" and learn nothing.
            return Response<NoContent>.Fail(
                "Write the answer.", 400, TaskReasonCodes.InquiryAnswerRequired, command.CorrelationId);
        }

        if (answer.Length > TaskFieldLimits.MaxDescriptionLength)
        {
            return Response<NoContent>.Fail(
                $"The answer exceeds {TaskFieldLimits.MaxDescriptionLength} characters.",
                400, TaskReasonCodes.InquiryAnswerTooLong, command.CorrelationId);
        }

        // Tenant-bound read: another tenant's task is simply not found here, whoever is asking.
        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        // FIX3 (item 8) — a COMMENT-kind write: the answer is information handed back, and the person asked usually
        // reads the task only because it is asking them (an observer leg the gate refuses every change to). The person
        // an unanswered request waits on still answers that request first (409).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Comment, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        /*
         * FAIL-CLOSED: only the person the task is asking, and only while it is still asking. The same predicate
         * the read rule and the projection ask (TaskInquiryRules.IsAskedOf), so the person who sees the question,
         * the person who may open the task and the person who may answer are one person.
         *
         * Before any write, so a refused answer leaves the task byte-identical — no history entry, no notice.
         */
        if (!TaskInquiryRules.IsAskedOf(task, _currentUser.UserId))
        {
            return Response<NoContent>.Fail(
                "Only the person this task is waiting on can answer it.",
                403, TaskReasonCodes.InquiryNotAddressee, command.CorrelationId);
        }

        /*
         * WHERE THE TASK GOES BACK TO — read from the log entry that parked it. Entering Waiting is recorded as a
         * TaskTransitionKind.Waiting entry carrying the lifecycle it left, so the way out is read from the same
         * place rather than stored a second time on the task.
         */
        var history = await _transitions.ListByTaskIdAsync(task.Id, ct);
        var parkedFrom = history
            .Where(transition => transition.Kind == TaskTransitionKind.Waiting)
            .OrderByDescending(transition => transition.CreatedAt)
            .Select(transition => (TaskLifecycle?)transition.FromLifecycle)
            .FirstOrDefault();

        var returnTo = _lifecycle.ResolveInquiryReturn(parkedFrom);

        /*
         * ⚠ BACK INTO RUNNING WORK ASKS THE SAME GATES `resume` ASKS — the approval gate (MOD-0023, fail-closed)
         * and the dependency rule. The task was InProgress when it was parked, but the world may have moved while
         * it waited: approval switched on, a blocking predecessor added. Without this, an answer would walk the task
         * past a gate the holder's own resume is refused by — the answer must never be a way round `resume`.
         *
         * A blocked return lands in OPEN rather than refusing the answer: the answer is information and it arrived;
         * what the gate refuses is RUNNING, and Open is the state from which the holder starts again through every
         * gate, with the reason shown beside the button.
         */
        if (returnTo == TaskLifecycle.InProgress && await ResumeIsBlockedAsync(task, command.CorrelationId, ct))
        {
            returnTo = TaskLifecycle.Open;
        }

        task.Lifecycle = returnTo;
        task.ClearWaiting();
        task.UpdatedBy = _currentUser.ActorName;
        // The answer travels into the history for the reason the question did: the waiting story is cleared
        // right here, and "what did they tell us" must still have an answer next month.
        task.Declare(TaskTransitionKind.InquiryAnswered, _currentUser.UserId, answer);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        /*
         * The HOLDER is told — the person whose work was blocked, and (since only the holder may park a task) the
         * one who asked. Through the module's existing road, never able to fail the answer that already landed.
         */
        if (task.AssigneeUserId is { } holder)
        {
            await TaskNotificationSafely.NotifyAsync(
                _notifications, _logger, task, TaskNotificationEvents.InquiryAnswered,
                [holder], _currentUser.UserId, ct);
        }

        return Response<NoContent>.Success(204, command.CorrelationId);
    }

    /// <summary>The two gates <see cref="TransitionTaskItemHandler"/> asks before → InProgress, asked the same way.</summary>
    private async Task<bool> ResumeIsBlockedAsync(TaskItem task, string correlationId, CancellationToken ct)
    {
        // D2-FIX2 item 1 — asked the way TransitionTaskItemHandler asks it: a held link counts, requirement on or off.
        if (TaskWorkflowLinkGate.AsksApproval(task))
        {
            var gate = await _workflowGate.EvaluateAsync(new WorkflowGateRequest(
                ObjectType: TaskApprovalService.ApprovalObjectType,
                ObjectId: task.Id.ToString(),
                ObjectRef: TaskApprovalService.BuildObjectRef(task.Id),
                RequestedTransition: "start",
                RequestedTargetState: TaskLifecycle.InProgress.ToString(),
                ActorId: _currentUser.UserId.ToString(),
                ReasonCode: null,
                CorrelationId: correlationId), ct);

            if (TaskWorkflowLinkGate.Holds(gate, task.ApprovalRequired))
            {
                return true;
            }
        }

        return await TransitionTaskItemHandler.FindUnsatisfiedDependencyAsync(
            _dependencies, _tasks, task, TaskLifecycle.InProgress, ct) is not null;
    }
}

/// <summary>
/// Give assigned work BACK to whoever asked for it — the refusal that was missing.
///
/// <para>Until now the only way out of unwanted work was <c>cancel</c>, which means something opposite: the work
/// is called off entirely. So an assignee either did somebody else's job or destroyed their request.</para>
///
/// <para>No new state is invented. The task returns to the creator exactly as a fresh assignment does — they
/// become the assignee, the acceptance gate reopens, and it appears in their Inbox as pendingAcceptance. The
/// lifecycle is untouched: returning says nothing about how far the work got.</para>
///
/// <para><b>The verb is shared with MOD-0023, the path is not.</b> An approver returning an approval/review to its
/// submitter is MOD-0023's decision and lives entirely in that module (charter Binding A). Both are called
/// `return` because "send it back" is one idea; they operate on different work-intent types and must not be
/// merged into one route because they answer to different owners.</para>
/// </summary>
public sealed class ReturnTaskItemHandler : IRequestHandler<ReturnTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;
    private readonly ITaskReviewService? _reviews;

    // BL-509 — the sender's home seat, asked only for a request sent before its origin unit was recorded.
    private readonly ITaskRequestService? _requests;

    private readonly ITaskWriteGate _writeGate;

    public ReturnTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments,
        ICurrentUserContext currentUser,
        ITenantContext tenantContext,
        ITaskWriteGate writeGate,
        ITaskRequestService? requests = null,
        ITaskReviewService? reviews = null)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _assignments = assignments;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _reviews = reviews;
        _requests = requests;
    }

    public async Task<Response<NoContent>> Handle(ReturnTaskItemCommand command, CancellationToken ct)
    {
        var reason = command.Request.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason))
        {
            return Response<NoContent>.Fail(
                "Say why the task is being returned.",
                400, TaskReasonCodes.HandoverReasonRequired, command.CorrelationId);
        }

        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        if (task.AssigneeUserId != _currentUser.UserId)
        {
            return Response<NoContent>.Fail(
                "Only the current assignee can return this task.",
                403, TaskReasonCodes.ReturnNotAssignee, command.CorrelationId);
        }

        // Nowhere to send it back TO. Returning a task to yourself is a no-op dressed as an action, and the
        // projection does not offer it — this refuses the direct call for the same reason.
        if (task.CreatedByUserId is null || task.CreatedByUserId == task.AssigneeUserId)
        {
            return Response<NoContent>.Fail(
                "This task has no separate requester to return it to.",
                409, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        // D2-FIX3 item 2 — the requester does not inherit the review the returning holder's submission opened.
        if (await TaskHandoverReviewRule.RefuseUnlessReviewWithdrawnAsync(
                task, command.Request.ExpectedVersion, _reviews, command.CorrelationId, ct) is { } refused)
        {
            return refused;
        }

        var returnedBy = task.AssigneeUserId;

        // Back to the requester as an ordinary assignment: they hold it, and the acceptance gate reopens so it
        // lands in their Inbox rather than silently in their active work. (BL-051: the reopen is the call below —
        // the lifecycle rewind alone stopped meaning "unaccepted" when BL-042 gave acceptance its own field.)
        task.AssigneeUserId = task.CreatedByUserId;
        task.AssignmentTarget = TaskAssignmentTarget.Person;
        // BL-509 — handed back, a request is over: the task is its sender's own again, and whatever they do with
        // it next is an ordinary assignment. Left set, the mark would stop them directing work they now own.
        // It also goes back to the unit it was SENT from: left in the recipient's unit, the sender's own work would
        // stay filed — and counted, and readable through the unit scope — in another company.
        if (task.IsRequest)
        {
            // FIX2 note — the unit it was sent from, while that unit still takes work; a unit archived since then
            // would file the sender's own task where nobody can reach it: their current unit instead.
            var recorded = task.RequestOriginUnitId is { } sentFrom
                           && (_requests is null || await _requests.IsLiveUnitAsync(sentFrom, ct))
                ? sentFrom
                : (Guid?)null;
            var origin = recorded
                         ?? (_requests is not null && task.CreatedByUserId is { } sender
                             ? (await _requests.HomeOfAsync(sender, ct))?.OrganizationUnitId
                             : null);
            if (origin is { } originUnit)
            {
                task.OrganizationUnitId = originUnit;
            }
        }

        task.IsRequest = false;
        task.ReopenAcceptanceGate();
        // BL-439 — the lifecycle rewinds to Open, so any waiting story goes with it (see ReleaseTaskItemHandler).
        task.ClearWaiting();
        task.ClearPlan(); // the plan was the previous holder's time (CT acceptance, calendar engine)
        task.Lifecycle = TaskLifecycle.Open;
        task.UpdatedBy = _currentUser.ActorName;
        /*
         * Returned, NOT reassigned — and this is precisely why the kind is declared instead of inferred. A return
         * and a reassignment back to the requester leave byte-identical documents behind: same new holder, same
         * reopened gate, same rewound lifecycle. Only the writer knows which sentence it meant.
         *
         * (The TaskAssignment row below still says Reassigned, because that enum is persisted and has no Returned
         * value; the distinction lives here, where it can be added without rewriting existing history.)
         */
        task.Declare(TaskTransitionKind.Returned, _currentUser.UserId, reason);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        // There is no `Returned` event type, and adding one changes the shape of already-persisted history for a
        // distinction the note already records. A return IS a reassignment — back to the requester.
        await _assignments.CreateAsync(new TaskAssignment
        {
            TenantId = _tenantContext.TenantId,
            TaskItemId = task.Id,
            EventType = TaskAssignmentEventType.Reassigned,
            UserId = task.AssigneeUserId,
            ActorUserId = returnedBy,
            // ReasonCode is for machine-readable classification and there is no code for "returned"; the note is
            // the reason, and it is the user's own words.
            ReasonCode = null,
            Note = reason,
            CreatedBy = _currentUser.ActorName
        }, ct);

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}

/// <summary>
/// Hand work to somebody else.
///
/// <para>Two people may do it, for two different reasons: the current HOLDER delegating work they cannot do, and
/// the REQUESTER correcting an assignment they got wrong. Nobody else — being able to see a task is not authority
/// to move it onto a colleague.</para>
///
/// <para>The new holder receives it UNACCEPTED: the acceptance gate reopens so the task appears in their Inbox to
/// be taken on, rather than silently joining their active work. Pool tasks are excluded entirely; a pool already
/// has claim/release for exactly this, and reassigning one would name a holder the pool does not have.</para>
/// </summary>
public sealed class ReassignTaskItemHandler : IRequestHandler<ReassignTaskItemCommand, Response<NoContent>>
{
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly ITaskAssignmentGuard _assignmentGuard;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;
    private readonly ITaskReviewService? _reviews;

    private readonly ITaskWriteGate _writeGate;

    public ReassignTaskItemHandler(
        ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments,
        ITaskAssignmentGuard assignmentGuard,
        ICurrentUserContext currentUser,
        ITenantContext tenantContext,
        ITaskWriteGate writeGate,
        ITaskReviewService? reviews = null)
    {
        _writeGate = writeGate;
        _tasks = tasks;
        _assignments = assignments;
        _assignmentGuard = assignmentGuard;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
        _reviews = reviews;
    }

    public async Task<Response<NoContent>> Handle(ReassignTaskItemCommand command, CancellationToken ct)
    {
        var reason = command.Request.Reason?.Trim();
        if (string.IsNullOrWhiteSpace(reason))
        {
            return Response<NoContent>.Fail(
                "Say why the task is being reassigned.",
                400, TaskReasonCodes.HandoverReasonRequired, command.CorrelationId);
        }

        var task = await _tasks.GetByIdAsync(command.Id, ct);
        if (task is null)
        {
            return Response<NoContent>.Fail("Task not found.", 404, TaskReasonCodes.NotFound, command.CorrelationId);
        }

        // FIX2 — the read base of every write on a task: who cannot read it gets the 404 above, never this
        // verb's own 403 / 409 (which would confirm the task exists).
        if (await _writeGate.CheckAsync(task, TaskWriteKind.Administer, ct) is { } unreadable)
        {
            return unreadable.ToResponse<NoContent>(command.CorrelationId);
        }

        if (task.AssignmentTarget == TaskAssignmentTarget.PositionPool)
        {
            return Response<NoContent>.Fail(
                "Pooled work is claimed and released, not reassigned.",
                409, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        var isHolder = task.AssigneeUserId == _currentUser.UserId;
        var isRequester = task.CreatedByUserId is not null && task.CreatedByUserId == _currentUser.UserId;
        if (!isHolder && !isRequester)
        {
            return Response<NoContent>.Fail(
                "Only the current assignee or the requester can reassign this task.",
                403, TaskReasonCodes.ReassignNotPermitted, command.CorrelationId);
        }

        /*
         * BL-509 — a REQUEST and this verb.
         *
         * Still waiting for an answer: refused. Assigning it to somebody else would pull it out from under the
         * person who was asked without telling them; the sender withdraws first, which is an act with its own
         * record.
         *
         * Accepted: the sender no longer directs the work (owner decision 3, TaskRequestPolicy). The holder's own
         * delegation is untouched — it is their task now, and DelegationAllowed speaks for it below.
         */
        if (TaskRequestPolicy.IsPendingOffer(task))
        {
            return Response<NoContent>.Fail(
                "This request is still waiting for an answer. Withdraw it first.",
                409, TaskReasonCodes.RequestPending, command.CorrelationId);
        }

        if (!TaskRequestPolicy.SenderMayReassignAfterAcceptance
            && TaskRequestPolicy.IsSenderOfAcceptedRequest(task, _currentUser.UserId))
        {
            return Response<NoContent>.Fail(
                "This task was accepted as a request; it is its holder's to hand on.",
                403, TaskReasonCodes.RequestSenderCannotDirect, command.CorrelationId);
        }

        /*
         * BL-357 — THE FLAG LIMITS THE HOLDER'S FURTHER DELEGATION, NOT THE REQUESTER'S OWN CORRECTION.
         *
         * `DelegationAllowed` has been collected by the create form since Phase 1 and was asked NOWHERE: a task
         * explicitly marked "may not be delegated" could be handed to anybody, and nothing said otherwise. The
         * first fix for that (2026-08-23) asked the flag for EVERY caller, which closed that gap but opened this
         * one: the person who OPENED the request — who is not "delegating" anything, they are correcting their
         * own instruction — was refused their own task by a flag meant to stop a THIRD leg of hand-off. SAP routes
         * this the same way (the initiator always re-routes; a recipient's forward is what gets policed) and so
         * does Oracle (task ownership always carries a reassign right).
         *
         * So the who-are-you check now comes FIRST: a bystander is told "not you" (403), which is the true
         * reason and the one that sends them looking for the right authority — Assign, held by someone who
         * actually has a hand in the task. Only once that passes does the flag speak, and only for the shape it
         * was always meant to name: HOLDER, not requester. A holder who is also the requester (self-assigned)
         * never asked anyone else to do it, so there is nothing here to police either.
         *
         * <para>Policy only — see <c>TaskItem.DelegationAllowed</c>. Whether a particular PERSON may receive
         * work stays MOD-0018's decision, checked further down against the assignable set.</para>
         */
        if (isHolder && !isRequester && !task.DelegationAllowed)
        {
            return Response<NoContent>.Fail(
                "This task is marked as not delegable.",
                409, TaskReasonCodes.DelegationNotAllowed, command.CorrelationId);
        }

        if (command.Request.AssigneeUserId == Guid.Empty)
        {
            return Response<NoContent>.Fail(
                "A new assignee is required.",
                400, TaskReasonCodes.AssigneeInvalid, command.CorrelationId);
        }

        if (command.Request.AssigneeUserId == task.AssigneeUserId)
        {
            return Response<NoContent>.Fail(
                "The task is already assigned to that person.",
                409, TaskReasonCodes.InvalidState, command.CorrelationId);
        }

        /*
         * The same rule the people picker uses — eligibility AND scope, through the shared guard. It used to ask
         * only the position and the unit, so a holder could hand work to anybody in another company whose seat
         * was live. No self exemption here, unlike create: taking a task over is still an assignment, and the
         * picker that offers the new holder is the scoped one.
         */
        if (await _assignmentGuard.CheckPersonAsync(command.Request.AssigneeUserId, ct) is { } refused)
        {
            return Response<NoContent>.Fail(
                refused.Message, refused.StatusCode, refused.ReasonCode, command.CorrelationId);
        }

        // D2-FIX3 item 2 — the new holder does not inherit the review the previous holder's submission opened.
        if (await TaskHandoverReviewRule.RefuseUnlessReviewWithdrawnAsync(
                task, command.Request.ExpectedVersion, _reviews, command.CorrelationId, ct) is { } reviewStillOpen)
        {
            return reviewStillOpen;
        }

        /*
         * Unaccepted on arrival: the acceptance gate reopens so it lands in the new holder's Inbox.
         *
         * BL-051 — this comment used to be a lie. `Lifecycle = Open` reopened the gate under the OLD rule
         * (accepted = lifecycle past Open/Planned); once BL-042 moved the fact to its own field, the same line
         * did nothing and reassigned work went straight into the new holder's My Work, unaccepted.
         */
        // BL-509 — an unanswered request the sender now ASSIGNS inside their own scope (the guard above has just
        // said yes) is an order from here on, not a request: the mark and the decline note go with the offer.
        if (task.AssignmentTarget == TaskAssignmentTarget.Offered)
        {
            task.IsRequest = false;
            task.OfferDeclineReason = null;
        }

        task.AssigneeUserId = command.Request.AssigneeUserId;
        task.AssignmentTarget = TaskAssignmentTarget.Person;
        task.ReopenAcceptanceGate();
        // BL-439 — the lifecycle rewinds to Open, so any waiting story goes with it (see ReleaseTaskItemHandler).
        task.ClearWaiting();
        task.ClearPlan(); // the plan was the previous holder's time (CT acceptance, calendar engine)
        task.Lifecycle = TaskLifecycle.Open;
        task.UpdatedBy = _currentUser.ActorName;
        task.Declare(TaskTransitionKind.Reassigned, _currentUser.UserId, reason);

        if (!await _tasks.UpdateAsync(task, command.Request.ExpectedVersion, ct))
        {
            return Response<NoContent>.Fail(
                "The task changed meanwhile; reload and retry.",
                409, TaskReasonCodes.ConcurrencyConflict, command.CorrelationId);
        }

        await _assignments.CreateAsync(new TaskAssignment
        {
            TenantId = _tenantContext.TenantId,
            TaskItemId = task.Id,
            EventType = TaskAssignmentEventType.Reassigned,
            UserId = command.Request.AssigneeUserId,
            ActorUserId = _currentUser.UserId,
            ReasonCode = null,
            Note = reason,
            CreatedBy = _currentUser.ActorName
        }, ct);

        return Response<NoContent>.Success(204, command.CorrelationId);
    }
}
