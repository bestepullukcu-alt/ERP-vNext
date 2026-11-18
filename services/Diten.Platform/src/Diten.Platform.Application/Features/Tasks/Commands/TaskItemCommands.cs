using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Commands;

// MOD-0024 — commands are sealed records. TenantId never travels in a command payload: it is resolved from the
// server-side tenant context. Every state-changing command carries an expected version so a concurrent write
// produces a controlled 409 instead of a silent overwrite (pack §13).

/// <param name="EnforceRequiredFields">
/// Whether a REQUIRED configurable field the request never mentions refuses the create. True for a person
/// filling the form. The MACHINE-made paths — the recurrence sweep and creation from a template — pass false
/// and say why at their call sites: a sweep has nobody to ask, so refusing would not collect the value, it
/// would stop the recurrence while the period is consumed anyway.
/// Trailing and defaulted so every existing caller keeps the strict behaviour without being edited.
/// </param>
public sealed record CreateTaskItemCommand(
    CreateTaskItemRequest Request,
    string CorrelationId,
    bool EnforceRequiredFields = true,
    /// <summary>
    /// BL-054 — HOW OLD THE TEMPLATE WAS, when this create came from one. Copied onto
    /// <c>TaskItem.TemplateSnapshotAt</c> verbatim.
    ///
    /// <para>On the COMMAND rather than on <c>CreateTaskItemRequest</c>, deliberately: it is a fact the server
    /// reads off the template, never something a client may assert. A caller that could post its own value could
    /// claim a task was built from a shape the template never had.</para>
    /// </summary>
    DateTimeOffset? TemplateSnapshotAt = null,
    /// <summary>
    /// True ONLY for the recurrence sweep, which has no caller: no permissions, no scope, nobody to be "self".
    /// The ASSIGNMENT guard (BL-057 at the write) is a question about the caller and is not asked here — the rule
    /// was checked when a person saved the RULE. On the command, never on the request, for the same reason as
    /// <see cref="TemplateSnapshotAt"/>: a client must not be able to declare itself a sweep.
    /// </summary>
    bool IsScheduledGeneration = false)
    : IRequest<Response<Guid>>;

/// <summary>D2-FIX2 (item 2) — answers <see cref="TaskItemEditResultDto"/> so a refusal that comes AFTER the edit landed
/// can say at which version it landed; a successful edit is still a body-less 204.</summary>
public sealed record UpdateTaskItemCommand(Guid Id, UpdateTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<TaskItemEditResultDto>>;

public sealed record DeleteTaskItemCommand(Guid Id, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>D2-FIX5 item 4 — answers <see cref="BulkDeleteTaskItemResultDto"/> when it left tasks out (200, their ids); a bulk
/// delete that left nothing out is still a body-less 204.</summary>
public sealed record BulkDeleteTaskItemCommand(BulkDeleteTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<BulkDeleteTaskItemResultDto>>;

/// <summary>Accept a task that was assigned to me (the Inbox acceptance gate) — or, BL-509, a request that was
/// addressed to me, which becomes my task at that moment.</summary>
public sealed record AcceptTaskItemCommand(Guid Id, TaskTransitionRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>BL-509 — decline a request addressed to me, saying why. The task goes back to its sender unanswered.</summary>
public sealed record DeclineTaskOfferCommand(Guid Id, DeclineTaskOfferRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>BL-509 — the sender takes back a request that has not been answered. Refused once it was accepted.</summary>
public sealed record WithdrawTaskOfferCommand(Guid Id, WithdrawTaskOfferRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>BL-509 — the sender addresses a declined or withdrawn request to somebody else.</summary>
public sealed record OfferTaskItemCommand(Guid Id, OfferTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// Take an unclaimed pool task. Guarded by expected-version concurrency: with two simultaneous claims exactly
/// one wins and the other receives 409 TASK_ALREADY_CLAIMED (pack §13).
/// </summary>
public sealed record ClaimTaskItemCommand(Guid Id, ClaimTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>Return a claimed pool task to its pool (ownership → unowned, admission → pendingClaim).</summary>
public sealed record ReleaseTaskItemCommand(Guid Id, TaskTransitionRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// Set or move a personal plan date.
///
/// <para>Separate from <see cref="TransitionTaskItemCommand"/> for the same reason <see cref="InquireTaskItemCommand"/>
/// is: the date is REQUIRED here and the shared transition request has no field for it. It also targets
/// <c>Planned</c> from BOTH <c>Open</c> (first plan) and <c>Planned</c> itself (re-plan) — a self-loop the generic
/// transition matrix would otherwise have to special-case for every other caller of <c>Target</c>.</para>
/// </summary>
public sealed record PlanTaskItemCommand(Guid Id, PlanTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<PlanTaskItemResultDto>>;

/// <summary>
/// WP-TASK-CALENDAR-ENGINE-01 — take a task off the holder's calendar: clear the plan day and block and return the
/// lifecycle to before the plan (Planned → Open). Holder only (BL-449), and only from Planned.
/// </summary>
public sealed record UnplanTaskItemCommand(Guid Id, TaskTransitionRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// Hand finished work to a reviewer: InProgress → PendingReview.
///
/// <para>Deliberately NOT routed through <see cref="TransitionTaskItemCommand"/>, for the same reason
/// <see cref="InquireTaskItemCommand"/> is not: this transition has a SIDE EFFECT the generic one has no business
/// carrying — it opens a MOD-0023 instance. Folding it in would put "start a workflow" inside the handler that
/// serves start/complete/cancel, where the next reader would reasonably assume it fires for all of them.</para>
/// </summary>
public sealed record SubmitTaskForReviewCommand(Guid Id, TaskTransitionRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

public sealed record TransitionTaskItemCommand(
    Guid Id,
    TaskLifecycle Target,
    TaskTransitionRequest Request,
    string CorrelationId,
    /// <summary>
    /// Whether the caller holds administrative authority over any task (the DELETE permission), evaluated by the
    /// controller from the caller's claims and passed in as DATA — the same seam WorkItemsController uses.
    /// PermissionClaimEvaluator lives in the API layer precisely so enforcement and evaluation cannot drift, so
    /// the handler must not re-derive this from claims itself.
    ///
    /// <para>Defaults to FALSE so every existing caller, and any new one that forgets, is treated as an ordinary
    /// user: the cancel guard fails closed.</para>
    /// </summary>
    bool ActorMayCancelAnyTask = false) : IRequest<Response<NoContent>>;

/// <summary>
/// Park a task in <see cref="TaskLifecycle.Waiting"/> because the holder is blocked on someone else.
///
/// <para>Separate from <see cref="TransitionTaskItemCommand"/> because the REASON is mandatory here: "waiting"
/// without saying what for is not something a colleague can act on, and the shared transition request carries
/// only an optional reason code.</para>
/// </summary>
public sealed record InquireTaskItemCommand(Guid Id, InquireTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// BL-439 — the addressee of a waiting task's question answers it. The second half of "Bilgi bekle": the answer
/// lands in the task's history, the waiting story is cleared, and the task returns to the lifecycle it had before
/// it was parked.
///
/// <para>Its own command, not a <see cref="TransitionTaskItemCommand"/>, because the actor is NOT the holder and
/// must not become one: every generic transition asks a holder/requester question this person cannot pass, and
/// widening those gates to admit them would hand them start/complete/cancel along with the answer.</para>
/// </summary>
public sealed record AnswerInquiryCommand(Guid Id, AnswerInquiryRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// Give assigned work back to whoever asked for it.
///
/// <para><b>`return` is also MOD-0023's verb.</b> An approver returns an approval or a review to its submitter,
/// and that is a DIFFERENT path with a different owner: MOD-0023 decides approvals, MOD-0024 never does (charter
/// Binding A). The two share a verb because "send it back" is the same idea, not because they share an
/// implementation — they act on different work-intent types (`task` here, `approval`/`review` there) and the
/// projection is per item, so nothing routes between them. Do NOT merge these paths.</para>
/// </summary>
public sealed record ReturnTaskItemCommand(Guid Id, ReturnTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>Hand work to a different person; they receive it unaccepted, in their Inbox.</summary>
public sealed record ReassignTaskItemCommand(Guid Id, ReassignTaskItemRequest Request, string CorrelationId)
    : IRequest<Response<NoContent>>;

// ── Phase 2: checklist (pack §12 E1) ─────────────────────────────────────────

/// <summary>Tick or untick one checklist item on a task.</summary>
public sealed record SetChecklistItemStateCommand(
    Guid TaskItemId,
    SetChecklistItemStateRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>
/// Add an AD-HOC item to a task's checklist — text the user typed, so it carries display text and never a
/// resource key (a key would render as itself).
/// </summary>
public sealed record AddChecklistItemCommand(
    Guid TaskItemId,
    AddChecklistItemRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Edit one checklist item's editable face — its text, its level and its evidence flag.</summary>
public sealed record UpdateChecklistItemCommand(
    Guid TaskItemId,
    string ItemCode,
    UpdateChecklistItemRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Remove one checklist item from a task's live list.</summary>
public sealed record RemoveChecklistItemCommand(
    Guid TaskItemId,
    string ItemCode,
    RemoveChecklistItemRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Write the whole checklist order in a single conditional write.</summary>
public sealed record ReorderChecklistCommand(
    Guid TaskItemId,
    ReorderChecklistRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Create a task from a reusable template, instantiating its checklist too (pack §12 E5).</summary>
public sealed record CreateTaskItemFromTemplateCommand(
    CreateTaskFromTemplateRequest Request,
    string CorrelationId,
    /// <summary>Passed through to <see cref="CreateTaskItemCommand.IsScheduledGeneration"/>; see there.</summary>
    bool IsScheduledGeneration = false) : IRequest<Response<Guid>>;

// ── Dependencies (BL-028, pack §12 Y3) ───────────────────────────────────────

/// <summary>
/// Add a typed edge between two of MOD-0024's own tasks. The handler refuses self-edges, duplicates and anything
/// that would close a CYCLE — a cycle is not a modelling curiosity here, it is work that can never start.
/// </summary>
public sealed record AddTaskDependencyCommand(
    Guid TaskItemId,
    AddTaskDependencyRequest Request,
    string CorrelationId) : IRequest<Response<Guid>>;

/// <summary>Remove one edge. Removing an edge that is not on this task is a 404, not a silent success.</summary>
public sealed record RemoveTaskDependencyCommand(
    Guid TaskItemId,
    Guid DependencyId,
    string CorrelationId) : IRequest<Response<NoContent>>;

// ── Comments (BL-034 item 7) ─────────────────────────────────────────────────

/// <summary>
/// Add a comment. There is no Update or Delete counterpart, and that is a decision rather than an omission: a
/// comment is a record of what was said, and removing it after someone has acted on it rewrites the past.
/// </summary>
public sealed record AddTaskCommentCommand(
    Guid TaskItemId,
    AddTaskCommentRequest Request,
    string CorrelationId) : IRequest<Response<Guid>>;

/// <summary>
/// Rewrite one's OWN comment. The text changes and an <c>editedAt</c> stamp goes with it, so the feed says the
/// sentence has moved since it was first read.
/// </summary>
public sealed record UpdateTaskCommentCommand(
    Guid TaskItemId,
    Guid CommentId,
    UpdateTaskCommentRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>
/// Withdraw one's OWN comment. A TOMBSTONE, not a removal: the text is cleared and the row stays, so the feed
/// keeps a marker where somebody spoke and then took it back.
/// </summary>
public sealed record WithdrawTaskCommentCommand(
    Guid TaskItemId,
    Guid CommentId,
    string CorrelationId) : IRequest<Response<NoContent>>;

// ── The personal overlay (WC-1) ──────────────────────────────────────────────

/// <summary>
/// Add one private note. There is no update command, by decision: delete-then-write is the same act with one
/// fewer endpoint and one fewer concurrency question (see <c>TaskPersonalNote</c>).
/// </summary>
public sealed record AddTaskPersonalNoteCommand(
    Guid TaskItemId,
    AddTaskPersonalNoteRequest Request,
    string CorrelationId) : IRequest<Response<Guid>>;

/// <summary>
/// Delete one of the CALLER'S OWN notes. A note id belonging to anybody else answers 404 — the same answer a
/// nonexistent id gets, because a distinct "not yours" would confirm that somebody else's note exists.
/// </summary>
public sealed record DeleteTaskPersonalNoteCommand(
    Guid TaskItemId,
    Guid NoteId,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Set or clear the caller's own snooze. Never touches the task's lifecycle — that is the contract.</summary>
public sealed record SetTaskSnoozeCommand(
    Guid TaskItemId,
    SetTaskSnoozeRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>Pin or unpin for the caller. Same overlay row as the snooze above, same untouched task.</summary>
public sealed record SetTaskPinnedCommand(
    Guid TaskItemId,
    SetTaskPinnedRequest Request,
    string CorrelationId) : IRequest<Response<NoContent>>;

// ── Phase 5: configurable field definitions ──────────────────────────────────

public sealed record CreateTaskFieldDefinitionCommand(
    CreateTaskFieldDefinitionRequest Request, string CorrelationId) : IRequest<Response<Guid>>;

/// <summary>
/// Edit a definition. <c>Code</c> is deliberately NOT on the request — see UpdateTaskFieldDefinitionRequest.
/// </summary>
public sealed record UpdateTaskFieldDefinitionCommand(
    Guid Id, UpdateTaskFieldDefinitionRequest Request, string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>
/// Retire a definition. SOFT — see the handler for why a definition in use is never hard-deleted.
/// </summary>
public sealed record DeleteTaskFieldDefinitionCommand(Guid Id, string CorrelationId)
    : IRequest<Response<NoContent>>;

/// <summary>
/// Retire several. Deliberately a LOOP over the single command rather than a second write path — the retire
/// semantics (soft, never destructive, IsActive and DeletedAt together) must not exist twice.
/// </summary>
public sealed record BulkDeleteTaskFieldDefinitionCommand(
    BulkDeleteTaskFieldDefinitionRequest Request, string CorrelationId)
    : IRequest<Response<BulkDeactivateFieldDefinitionsResponse>>;


// ── DCP-005 slice 1: task types ─────────────────────────────────────────────

public sealed record CreateTaskTypeCommand(
    CreateTaskTypeRequest Request, string CorrelationId) : IRequest<Response<CreateTaskTypeResultDto>>;

public sealed record UpdateTaskTypeCommand(
    Guid Id, UpdateTaskTypeRequest Request, string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>
/// Retire or restore. NOT a delete: a type that has been used must stay readable, exactly as folders and
/// documents do — see the handler.
/// </summary>
public sealed record SetTaskTypeActiveCommand(
    Guid Id, SetTaskTypeActiveRequest Request, string CorrelationId) : IRequest<Response<NoContent>>;

/// <summary>
/// MOD-0040-FU02 DL-4 (§8.18 item 3) — a reasoned change of a task type's code. Not <c>IAuditableCommand</c> and not
/// <c>ITransactionOwnedAuditCommand</c>: the audit record is the record-code engine's Table F, written in the same
/// transaction as the type's new code.
/// </summary>
public sealed record ChangeTaskTypeCodeCommand(
    Guid Id, ChangeTaskTypeCodeRequest Request, string CorrelationId)
    : IRequest<Response<Diten.Platform.Application.Features.RecordCodes.RecordCodeChangeResult>>;


// WP-DM-DCP005-DEADCODE-01 — DryRunDocumentReferenceListCommand, ImportDocumentReferenceListCommand and
// WithdrawDocumentListVersionCommand (DCP-005 slice 2, the CSV document reference list) were removed here:
// their handlers, endpoints and calling screen are all gone (WP-DM-DCP005-RETIRE-CSV-01), and a repo-wide
// search found no other caller of any of the three.
