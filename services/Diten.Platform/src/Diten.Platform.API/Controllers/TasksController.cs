using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Attachments;
using Diten.Platform.Application.Features.Tasks.Commands;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Domain.Enums.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers;

/// <summary>
/// MOD-0024 — thin task engine controller. Version-explicit route under <c>api/v1/tasks</c>; gateway routing is a
/// separate integration-agent task.
///
/// <para>The route deliberately avoids <c>api/tasks</c>, which the legacy <c>TaskApiController</c> in Diten.Web
/// owned for the old /WorkCenter surface (both removed by BL-619; the prefix stays unused).</para>
///
/// <para>Every action is permission-gated with keys the module MANIFEST declares, so their Module/Scope attribution
/// is authored by the manifest sync rather than the reflection worker (which would stamp them PlatformAdmin and
/// make them unassignable to a tenant role).</para>
/// </summary>
[ApiController]
[Route("api/v1/tasks")]
[Authorize]
public sealed class TasksController : CustomBaseController
{
    private readonly IMediator _mediator;
    private readonly ICorrelationContext _correlationContext;

    public TasksController(IMediator mediator, ICorrelationContext correlationContext)
    {
        _mediator = mediator;
        _correlationContext = correlationContext;
    }

    [HttpPost]
    [HasPermission(TaskPermissions.Create)]
    public async Task<IActionResult> Create([FromBody] CreateTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskItemCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetList(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskItemListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskItemByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(TaskPermissions.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteTaskItemCommand(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("bulk-delete")]
    [HasPermission(TaskPermissions.BulkDelete)]
    public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new BulkDeleteTaskItemCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Accept a task assigned to me (the Inbox acceptance gate).</summary>
    [HttpPost("{id:guid}/accept")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Accept(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AcceptTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-509 — decline a request addressed to me, saying why. Route segment MUST match the projected action code.
    /// UPDATE, like <c>accept</c>: the rule that matters is "this was asked of you", which the handler enforces.
    /// </summary>
    [HttpPost("{id:guid}/decline")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Decline(
        Guid id, [FromBody] DeclineTaskOfferRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeclineTaskOfferCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>BL-509 — the sender takes back a request nobody has answered. Refused once it was accepted.</summary>
    [HttpPost("{id:guid}/withdraw")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Withdraw(
        Guid id, [FromBody] WithdrawTaskOfferRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new WithdrawTaskOfferCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-509 — the sender addresses a declined or withdrawn request to somebody else. Guarded by the SENDING key:
    /// this is sending a request, the same authority the first one needed.
    /// </summary>
    [HttpPost("{id:guid}/offer")]
    [HasPermission(TaskPermissions.RequestsCreate)]
    public async Task<IActionResult> Offer(Guid id, [FromBody] OfferTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new OfferTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Take an unclaimed pool task. Concurrent claims resolve to one owner; the loser gets 409.</summary>
    [HttpPost("{id:guid}/claim")]
    [HasPermission(TaskPermissions.Claim)]
    public async Task<IActionResult> Claim(Guid id, [FromBody] ClaimTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ClaimTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{id:guid}/release")]
    [HasPermission(TaskPermissions.Claim)]
    public async Task<IActionResult> Release(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ReleaseTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Set or move a personal plan date. Its own request type, not <see cref="TaskTransitionRequest"/> — the date
    /// is required here and this is the one transition that also targets its OWN current state (re-planning a
    /// task that is already Planned), so it is routed through <see cref="PlanTaskItemCommand"/> rather than
    /// <see cref="TransitionTaskItemCommand"/>.
    /// </summary>
    [HttpPost("{id:guid}/plan")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Plan(Guid id, [FromBody] PlanTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new PlanTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// WP-TASK-CALENDAR-ENGINE-01 — take the task off the holder's calendar (Planned → Open, plan day and block
    /// cleared). Holder only; the same key as <see cref="Plan"/>.
    /// </summary>
    [HttpPost("{id:guid}/unplan")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Unplan(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UnplanTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{id:guid}/start")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Start(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(
            new TransitionTaskItemCommand(id, TaskLifecycle.InProgress, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Hand finished work to a reviewer. The route segment MUST match the projected action code
    /// (<c>submitReview</c>): the client turns the code straight into the URL, and Diten.Web's proxy has to list
    /// it too — a code missing from either is a 404 on a button the user can see.
    /// </summary>
    [HttpPost("{id:guid}/submitReview")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> SubmitReview(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new SubmitTaskForReviewCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{id:guid}/complete")]
    [HasPermission(TaskPermissions.Complete)]
    public async Task<IActionResult> Complete(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(
            new TransitionTaskItemCommand(id, TaskLifecycle.Done, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Say the task is blocked on someone else, with what it is waiting for. The route segment MUST match the
    /// projected action code (<c>inquire</c>): the client turns the code straight into the URL.
    /// </summary>
    [HttpPost("{id:guid}/inquire")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Inquire(Guid id, [FromBody] InquireTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new InquireTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-439 — the person a waiting task is asking ANSWERS it. Route segment MUST match the projected action code
    /// (<c>answer</c>).
    ///
    /// <para>READ, not Update: the addressee holds nothing and must be handed nothing. The rule that decides is not
    /// a key — it is "this task is asking you", enforced by <see cref="AnswerInquiryCommand"/>'s handler.</para>
    /// </summary>
    [HttpPost("{id:guid}/answer")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> Answer(Guid id, [FromBody] AnswerInquiryRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AnswerInquiryCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Give assigned work back to whoever asked for it. Route segment MUST match the projected action code.
    ///
    /// <para>MOD-0023 has a <c>return</c> of its own — an approver sending an approval or review back to its
    /// submitter. Same verb, different owner and different work-intent type; the two are deliberately separate
    /// routes and must not be merged (charter Binding A).</para>
    /// </summary>
    [HttpPost("{id:guid}/return")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> Return(Guid id, [FromBody] ReturnTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ReturnTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Hand work to a different person. Guarded by ASSIGN, not Update: choosing who does the work is the act of
    /// assigning it, which is a different authority from editing the task.
    /// </summary>
    [HttpPost("{id:guid}/reassign")]
    [HasPermission(TaskPermissions.Assign)]
    public async Task<IActionResult> Reassign(
        Guid id, [FromBody] ReassignTaskItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ReassignTaskItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Call the task off. Holding <c>platform.tasks.cancel</c> is not enough on its own — the handler also
    /// requires the caller to be the REQUESTER, or to hold administrative authority over any task. That
    /// authority is evaluated HERE, from the caller's claims through the same seam the enforcement filter uses,
    /// and passed to the handler as data: PermissionClaimEvaluator lives in this layer so the two cannot drift.
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [HasPermission(TaskPermissions.Cancel)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] TaskTransitionRequest request, CancellationToken ct)
    {
        var mayCancelAnyTask = PermissionClaimEvaluator.Evaluate(User.Claims, TaskPermissions.Delete).IsSatisfied;
        var response = await _mediator.Send(
            new TransitionTaskItemCommand(id, TaskLifecycle.Cancelled, request, CorrelationId, mayCancelAnyTask), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Positions a task may be pooled to. Carries the organization unit code+name so the picker can render
    /// "QA Specialist — Facility A"; without that label pooled work silently reaches the wrong facility.
    /// </summary>
    /// <summary>Create a task from a reusable template; its checklist is instantiated too (pack §12 E5).</summary>
    [HttpPost("from-template")]
    [HasPermission(TaskPermissions.Create)]
    public async Task<IActionResult> CreateFromTemplate(
        [FromBody] CreateTaskFromTemplateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskItemFromTemplateCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── Phase 2: checklist (pack §12 E1) ─────────────────────────────────────

    /// <summary>
    /// Tick or untick a checklist item. Guarded by UPDATE, not COMPLETE: ticking an item is progress on the
    /// task, not the act of finishing it.
    /// </summary>
    [HttpPost("{id:guid}/checklist/items/state")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> SetChecklistItemState(
        Guid id, [FromBody] SetChecklistItemStateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new SetChecklistItemStateCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Add an ad-hoc checklist item (the user's own words — stored as text, never a resource key).</summary>
    [HttpPost("{id:guid}/checklist/items")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> AddChecklistItem(
        Guid id, [FromBody] AddChecklistItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AddChecklistItemCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Edit one checklist item's text, level and evidence flag. UPDATE for the same reason as ticking: this is
    /// progress on the work, not the act of finishing it.
    /// </summary>
    [HttpPut("{id:guid}/checklist/items/{code}")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> UpdateChecklistItem(
        Guid id, string code, [FromBody] UpdateChecklistItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateChecklistItemCommand(id, code, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Remove one checklist item.</summary>
    [HttpDelete("{id:guid}/checklist/items/{code}")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> RemoveChecklistItem(
        Guid id, string code, [FromBody] RemoveChecklistItemRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new RemoveChecklistItemCommand(id, code, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Write the whole checklist order at once. One call rather than one per item — see
    /// <see cref="ReorderChecklistRequest"/> for why per-item writes lose races that this cannot.
    /// </summary>
    [HttpPut("{id:guid}/checklist/order")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> ReorderChecklist(
        Guid id, [FromBody] ReorderChecklistRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ReorderChecklistCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── MOD-0024 Slice ATT-1: task attachments ────────────────────────────────
    //
    // Guarded by UPDATE, like checklist writes — the handler itself narrows further (holder or requester only,
    // AC3). Upload/download are multipart/stream, never JSON-with-base64 (AD-4).

    /// <summary>Uploads one file. The 400/413/415-style validation (extension, media type, size) is the
    /// repository's own (MOD-0262-FU01) — this endpoint adds no rule of its own beyond task-level authorization.</summary>
    [HttpPost("{id:guid}/attachments")]
    [HasPermission(TaskPermissions.Update)]
    [RequestSizeLimit(long.MaxValue)]
    [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
    public async Task<IActionResult> AddAttachment(
        Guid id,
        [FromForm] IFormFile? file,
        [FromForm] TaskAttachmentKind kind,
        [FromForm] string? checklistItemCode,
        [FromForm] string? note,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return CreateActionResultInstance(Response<TaskAttachmentDto>.Fail(
                "A file is required.", 400, TaskReasonCodes.ValidationFailed, CorrelationId));
        }

        await using var content = file.OpenReadStream();
        var response = await _mediator.Send(
            new AddTaskAttachmentCommand(
                id, content, file.FileName, file.ContentType, kind,
                string.IsNullOrWhiteSpace(checklistItemCode) ? null : checklistItemCode.Trim(),
                string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                CorrelationId),
            ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{id:guid}/attachments")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> ListAttachments(Guid id, CancellationToken ct) =>
        CreateActionResultInstance(await _mediator.Send(new ListTaskAttachmentsQuery(id, CorrelationId), ct));

    /// <summary>Streams the stored bytes. Addressed by attachment id only — the repository's object key is never
    /// exposed (MOD-0262-FU01 AD-4/AD-5), and another task's/tenant's attachment id resolves to 404.</summary>
    [HttpGet("{id:guid}/attachments/{attachmentId:guid}/content")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> AttachmentContent(Guid id, Guid attachmentId, CancellationToken ct)
    {
        var response = await _mediator.Send(new OpenTaskAttachmentQuery(id, attachmentId, CorrelationId), ct);
        if (!response.IsSuccessful || response.Data is null)
        {
            return CreateActionResultInstance(response);
        }

        return File(response.Data.Content, response.Data.MediaType, response.Data.FileName);
    }

    /// <summary>Soft delete only — the stored object is untouched (AD-6).</summary>
    [HttpDelete("{id:guid}/attachments/{attachmentId:guid}")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> RemoveAttachment(Guid id, Guid attachmentId, CancellationToken ct) =>
        CreateActionResultInstance(await _mediator.Send(new RemoveTaskAttachmentCommand(id, attachmentId, CorrelationId), ct));

    // ── Comments (BL-034 item 7) ─────────────────────────────────────────────

    /*
     * ══ COMMENTS: THE IMMUTABILITY DECISION, AND WHAT REPLACED IT (2026-08-14, owner) ═════════════════════════
     *
     * This block used to read: "There is deliberately no PUT and no DELETE. A comment is immutable — see
     * TaskComment." It is recorded here rather than deleted, because the reasoning behind it was never wrong:
     * changing a sentence somebody has already replied to can turn their reply into nonsense, and in an ERP that
     * is rewriting history.
     *
     * What changed is that the compromise was found — THE TRAIL. Immutability was protecting exactly one property:
     * nothing disappears or changes silently. An edit that SAYS it was edited, and a withdrawal that leaves a
     * marker where the comment stood, both leave that property standing.
     *
     * So a PUT and a DELETE exist now, and three rules hold the old decision's line:
     *   · ONLY THE AUTHOR — no manager exception and no administrator override. Nobody asked for one, and an
     *     authority over other people's words is far easier to grant than to take back.
     *   · DELETE IS A TOMBSTONE — the text is cleared, the row survives, the feed keeps saying somebody spoke
     *     here and withdrew it. There is still no hard delete of a comment anywhere in this module.
     *   · NEITHER SENDS EMAIL — only a NEW comment notifies. A typo correction does not earn anybody's inbox.
     */

    /// <summary>
    /// Post a comment. Guarded by READ, not Update: commenting is not a change to the work, and the person asking
    /// "why is this still waiting?" is usually not the one holding it.
    /// </summary>
    [HttpPost("{id:guid}/comments")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> AddComment(
        Guid id, [FromBody] AddTaskCommentRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AddTaskCommentCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Rewrite one's OWN comment. READ-guarded like posting one, for the same reason: this is not a change to the
    /// work. The AUTHOR check is the real gate and it lives in the handler, where it cannot be bypassed by a
    /// caller who happens to hold a stronger permission.
    /// </summary>
    [HttpPut("{id:guid}/comments/{commentId:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> UpdateComment(
        Guid id, Guid commentId, [FromBody] UpdateTaskCommentRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(
            new UpdateTaskCommentCommand(id, commentId, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Withdraw one's OWN comment. A TOMBSTONE — the text is cleared and the row stays, so the feed keeps a
    /// marker where somebody spoke and took it back.
    /// </summary>
    [HttpDelete("{id:guid}/comments/{commentId:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> WithdrawComment(Guid id, Guid commentId, CancellationToken ct)
    {
        var response = await _mediator.Send(new WithdrawTaskCommentCommand(id, commentId, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Who the comment box's @ picker may offer for THIS task (WP-PSS-MOD0024-TASK-MENTIONS-01 K2). READ-guarded
    /// like the comment endpoints themselves — the relationship check that actually decides candidacy is
    /// per-candidate, inside the handler, via <c>ITaskReadAccessPolicy</c>.
    /// </summary>
    [HttpGet("{id:guid}/mention-candidates")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetMentionCandidates(Guid id, [FromQuery] string? q, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskMentionCandidatesQuery(id, q, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── The personal overlay (WC-1) ──────────────────────────────────────────
    //
    // All three are guarded by READ, not Update, and the reason is the same for each: a private note or a snooze
    // changes MY VIEW of the work, never the work. Requiring Update would stop the reader who may look at a task
    // but not move it from leaving themselves a reminder about it — the very reader who most needs one.
    //
    // Whose overlay is never a parameter. The caller's identity comes from ICurrentUserContext inside the
    // handlers, so there is no request shape in which one user can read or write another's notes.

    /// <summary>Add one private note to a task. The note is visible to its author and to nobody else.</summary>
    [HttpPost("{id:guid}/personal/notes")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> AddPersonalNote(
        Guid id, [FromBody] AddTaskPersonalNoteRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AddTaskPersonalNoteCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Delete one of the caller's own notes. Anyone else's id answers 404 — see the command for why.</summary>
    [HttpDelete("{id:guid}/personal/notes/{noteId:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> DeletePersonalNote(Guid id, Guid noteId, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteTaskPersonalNoteCommand(id, noteId, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Park this task in the caller's own inbox until a date, or wake it now by sending a null date. The task
    /// itself does not move: no lifecycle, no status, no waiting context.
    /// </summary>
    [HttpPut("{id:guid}/personal/snooze")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> SetSnooze(
        Guid id, [FromBody] SetTaskSnoozeRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new SetTaskSnoozeCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Pin or unpin this task for the caller. Like the snooze above, the task itself does not move: no
    /// lifecycle, no status, no waiting context, and nothing the requester can observe.
    /// </summary>
    [HttpPut("{id:guid}/personal/pin")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> SetPinned(
        Guid id, [FromBody] SetTaskPinnedRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new SetTaskPinnedCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── Dependencies (BL-028, pack §12 Y3) ───────────────────────────────────

    /// <summary>
    /// Add a typed dependency between two of this module's own tasks. Guarded by UPDATE: an edge changes what the
    /// task may DO next, which is a change to the task, not the creation of a new record.
    /// </summary>
    [HttpPost("{id:guid}/dependencies")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> AddDependency(
        Guid id, [FromBody] AddTaskDependencyRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new AddTaskDependencyCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Remove one dependency edge from this task.</summary>
    [HttpDelete("{id:guid}/dependencies/{dependencyId:guid}")]
    [HasPermission(TaskPermissions.Update)]
    public async Task<IActionResult> RemoveDependency(Guid id, Guid dependencyId, CancellationToken ct)
    {
        var response = await _mediator.Send(new RemoveTaskDependencyCommand(id, dependencyId, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── Configurable field definitions (Phase 5) ─────────────────────────────
    //
    // Their own resource under tasks, guarded by the manage permission the pack declares — reading the catalogue
    // is an ordinary task read, but shaping it is an administrative act.
    //
    // Each route has to be listed on the Diten.Web proxy too: one that exists here and not there answers 404
    // before the request leaves the web tier, which is how `inquire` shipped unreachable.

    // ── DCP-005 slice 2's CSV screen (BL-369, retired here) ───────────────
    //
    // ⚠ WP-DM-DCP005-RETIRE-CSV-01 — document-list/dry-run, /import, /versions/{id}/withdraw, /versions and
    // /search (5 endpoints) were removed together with the /Tasks/DocumentList screen that was their only
    // caller (confirmed: a repo-wide search found no other consumer of any of the five).
    //
    // ⚠ WP-DM-DCP005-DEADCODE-01 — the command/query handlers those 5 endpoints called (DryRun/Import/Withdraw
    // in Handlers/CommandHandlers/DocumentReferenceListHandlers.cs; GetDocumentReferenceListVersionsHandler and
    // SearchDocumentReferencesHandler in Handlers/QueryHandlers/DocumentReferenceListQueryHandlers.cs), their
    // command/query records, request/DTO records and IDocumentReferenceListRepository (interface, Mongo
    // implementation, DI registration) had zero remaining callers once these endpoints were gone — measured by
    // repo-wide search, not inferred from a green build — and were deleted in that follow-up. What is left in
    // place, deliberately: the document_reference_entries / document_reference_list_versions Mongo collections
    // and the DocumentReferenceListVersion / DocumentReferenceEntry entities (a schema/data decision, outside
    // both WPs' scope — tenants may hold real imported data in them), DocumentReferenceListParser (the register
    // import under DocumentManagementMasterRegister reuses it directly), and TaskPermissions.DocumentListRead /
    // .DocumentListImport (removing either from the Auth permission catalog is a separate, Control-Tower-owned
    // step). DocumentListRead stays enforced below (SearchDocumentCitations, GetTaskTypeGoverningDocuments).

    /// <summary>
    /// MOD-0357 S4 — the "link an existing task" picker's typeahead. Guarded by <c>Read</c> alone: choosing a
    /// task to link is not managing it, the same posture the meeting-type dropdown already takes for Meetings.
    /// </summary>
    [HttpGet("lookups/link-candidates")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetLinkCandidates(
        [FromQuery] string? term, [FromQuery] int limit, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskLinkCandidatesQuery(term, limit, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// DCP-005 Step 2 — the picker's search, against the live Document Master Register
    /// (<c>IControlledDocumentCitationPort</c>) instead of the retired CSV list above.
    ///
    /// <para>⚠ Guarded by <c>DocumentListRead</c>, the SAME permission the CSV search and the governing-documents
    /// read use, and for the same reason those two give: citing a procedure is ordinary work every task author
    /// (create OR update) needs, so gating it behind <c>TaskPermissions.Create</c> would leave a caller who may
    /// only update a task's citations unable to search for one to add.</para>
    /// </summary>
    [HttpGet("lookups/document-citations")]
    [HasPermission(TaskPermissions.DocumentListRead)]
    public async Task<IActionResult> SearchDocumentCitations(
        [FromQuery] string? term, [FromQuery] int limit, CancellationToken ct)
    {
        var response = await _mediator.Send(new SearchDocumentCitationsQuery(term, limit, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// DCP-005 slice 3 — the governing documents a task type suggests, resolved against the current register.
    ///
    /// <para>⚠ Guarded by <c>DocumentListRead</c>, the SAME permission as the search, and that is a decision
    /// rather than a copy. Citing a procedure is ordinary work, so every task author needs to read the register;
    /// inventing a third permission for "read it from the task form" would mean two answers to one question and
    /// a role template that grants one and forgets the other. Importing stays separately gated.</para>
    /// </summary>
    [HttpGet("task-types/{id:guid}/governing-documents")]
    [HasPermission(TaskPermissions.DocumentListRead)]
    public async Task<IActionResult> GetTaskTypeGoverningDocuments(
        Guid id, [FromQuery] string? organizationCode, CancellationToken ct)
    {
        var response = await _mediator.Send(
            new GetTaskTypeGoverningDocumentsQuery(id, organizationCode, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── Faz 5a: the work report ──────────────────────────────────────────

    /// <summary>
    /// HOW WORK IS FLOWING over a period — for the work this caller may see.
    ///
    /// <para><b>The permission opens the door; the SCOPE furnishes the room.</b>
    /// <c>WorkReportRead</c> is required to call at all. Whose rows are counted comes from MOD-0018-FU15's
    /// <c>IDataScopeResolver</c> inside the handler, so a caller sees the flow of exactly the work they could
    /// already open one at a time. <c>WorkReportReadTenantWide</c> widens that to every row in the tenant and is
    /// checked in the handler, never taken from the request — a flag would let anyone who can reach this route
    /// set it.</para>
    ///
    /// <para><b>The period is REQUIRED</b>, and <c>to</c> is EXCLUSIVE. An unbounded report is a full-collection
    /// scan wearing a date picker; the criteria refuse one.</para>
    ///
    /// <para>A caller whose scope resolves to nothing gets an EMPTY report and a 200 — "you may see no work" is
    /// a true answer, not an error, and a 403 would make the screen build a second rendering path for it.</para>
    /// </summary>
    [HttpGet("work-report")]
    [HasPermission(TaskPermissions.WorkReportRead)]
    public async Task<IActionResult> GetWorkReport(
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        [FromQuery] WorkReportGroupBy groupBy = WorkReportGroupBy.None,
        [FromQuery] Guid? legalEntityId = null,
        [FromQuery] Guid? organizationUnitId = null,
        [FromQuery] Guid? assigneeUserId = null,
        [FromQuery] string? taskTypeCode = null,
        [FromQuery] TaskPriority? priority = null,
        /// <summary>Also measure the preceding period of the same length. The SERVER decides which days those
        /// are — see WorkReportDto.Previous for why that definition may not be duplicated in a client.</summary>
        [FromQuery] bool comparePrevious = false,
        /// <summary>
        /// Dilim 1f — a DISPLAY preference ("tenant" or "own"), never a permission. Omitted, it changes nothing:
        /// the caller gets exactly what they got before this parameter existed. See
        /// <see cref="WorkReportScopePreference"/> for the one rule it obeys.
        /// </summary>
        [FromQuery] WorkReportScopePreference? scope = null,
        CancellationToken ct = default)
    {
        /*
         * ⚠ EVERY FILTER IS OPTIONAL AND NONE IS A PERMISSION. They narrow the caller's already-resolved scope
         * and can never widen it — naming another person's id here returns an EMPTY report, not their work.
         * The handler applies the scope first; see WorkReportFilter for why that order is the whole rule.
         */
        var filter = new WorkReportFilter(
            legalEntityId, organizationUnitId, assigneeUserId, taskTypeCode, priority);

        var response = await _mediator.Send(
            new WorkReportQuery(from, to, groupBy, CorrelationId, filter, comparePrevious, scope), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// THE WORK BEHIND ONE OF THE REPORT'S NUMBERS — Dilim 1c.
    ///
    /// <para><b>Why this exists.</b> The report could say "10 late" and had no way to say WHICH ten, so a
    /// manager could read a figure and act on nothing. A number nobody can walk into is a dead end.</para>
    ///
    /// <para><b>⚠ IT IS THE SAME QUERY, NOT A SIMILAR ONE.</b> The period, the five filters and the scope are
    /// the report's own; the repository selects from the row set the numbers were computed from, through the
    /// same <c>WorkReportTally.Select</c> the counts come from. So the list's length IS the cell's number —
    /// asserted cell by cell rather than hoped for.</para>
    ///
    /// <para><b>Guarded by <c>WorkReportRead</c>, the same key as the report.</b> No new authority: a click
    /// opens work the caller could already count, and could already open one at a time in the Task Center.
    /// Whose rows those are comes from the scope, exactly as it does for the numbers — there is no argument to
    /// this route that widens anything.</para>
    ///
    /// <para>At most <c>WorkReportItemsDto.PageSize</c> rows per call, with <c>hasMore</c> stated. A silent cut
    /// would leave a reader counting fifty rows under a number that said eighty-three.</para>
    /// </summary>
    [HttpGet("work-report/items")]
    [HasPermission(TaskPermissions.WorkReportRead)]
    public async Task<IActionResult> GetWorkReportItems(
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        [FromQuery] WorkReportBucketKind bucket,
        [FromQuery] WorkReportGroupBy groupBy = WorkReportGroupBy.None,
        /// <summary>The outcome code, for the Outcome bucket only.</summary>
        [FromQuery] string? argument = null,
        /// <summary>Which row of the breakdown; absent means the totals row.</summary>
        [FromQuery] string? groupKey = null,
        [FromQuery] int skip = 0,
        [FromQuery] Guid? legalEntityId = null,
        [FromQuery] Guid? organizationUnitId = null,
        [FromQuery] Guid? assigneeUserId = null,
        [FromQuery] string? taskTypeCode = null,
        [FromQuery] TaskPriority? priority = null,
        /// <summary>
        /// ⚠ THE SAME PREFERENCE THE LOADED REPORT USED — the caller sends back whatever `scopeApplied` (or the
        /// preference they picked) it saw, so a click opens a list scoped exactly like the tile it came from.
        /// </summary>
        [FromQuery] WorkReportScopePreference? scope = null,
        CancellationToken ct = default)
    {
        // ⚠ THE SAME FILTER SHAPE AS THE REPORT, deliberately — a list asked for under a filter the numbers
        // never ran would answer about a different set than the number the reader clicked.
        var filter = new WorkReportFilter(
            legalEntityId, organizationUnitId, assigneeUserId, taskTypeCode, priority);

        var response = await _mediator.Send(
            new WorkReportItemsQuery(
                from, to, bucket, CorrelationId, groupBy, argument, groupKey, skip, filter, scope),
            ct);

        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// THE REPORT'S ROWS, AS A FILE — Dilim 1e. The audit export's shape
    /// (<c>PlatformAuditController.Export</c>): a <c>File(...)</c> on success, the envelope on failure, and the
    /// row count in a header so the screen can say how many rows it delivered.
    ///
    /// <para><b>Guarded by <c>WorkReportRead</c>, the report's own key</b>, not a new one: the rows are the ones
    /// the tiles already open, fifty at a time. Whose rows they are comes from the scope, inside the handler.</para>
    ///
    /// <para><b>The same five filters and the same scope preference as the report</b>, and no group axis — the
    /// file is the totals' rows, with every axis in it as a column.</para>
    /// </summary>
    [HttpGet("work-report/export")]
    [HasPermission(TaskPermissions.WorkReportRead)]
    public async Task<IActionResult> ExportWorkReport(
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        [FromQuery] string? format = WorkReportExportFormats.Csv,
        [FromQuery] Guid? legalEntityId = null,
        [FromQuery] Guid? organizationUnitId = null,
        [FromQuery] Guid? assigneeUserId = null,
        [FromQuery] string? taskTypeCode = null,
        [FromQuery] TaskPriority? priority = null,
        [FromQuery] WorkReportScopePreference? scope = null,
        CancellationToken ct = default)
    {
        // ⚠ THE SAME FILTER SHAPE AS THE REPORT, for the reason the items endpoint gives.
        var filter = new WorkReportFilter(
            legalEntityId, organizationUnitId, assigneeUserId, taskTypeCode, priority);

        var response = await _mediator.Send(
            new WorkReportExportQuery(from, to, format, CorrelationId, filter, scope), ct);

        if (!response.IsSuccessful || response.Data is null)
        {
            return CreateActionResultInstance(response);
        }

        Response.Headers[WorkReportExportRowCountHeader] =
            response.Data.RowCount.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return File(response.Data.Content, response.Data.ContentType, response.Data.FileName);
    }

    /// <summary>How many rows the file carries — the audit export's <c>X-Audit-Export-Row-Count</c>, renamed.</summary>
    public const string WorkReportExportRowCountHeader = "X-Work-Report-Export-Row-Count";

    // ── DCP-005 slice 1: task types ──────────────────────────────────────

    /// <summary>
    /// Every task type, retired ones included — the management screen. Guarded by the MANAGE permission because
    /// it shows retired types and the fields behind them; the task form uses <see cref="GetActiveTaskTypes"/>.
    /// </summary>
    [HttpGet("task-types")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> GetTaskTypes(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTypeListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Types a NEW task may be given.
    ///
    /// ⚠ Guarded by <c>Read</c> ON PURPOSE. Anyone who can create a task must be able to choose its type; what
    /// they cannot do is create one. That split is what QA's control statement rests on — see
    /// <c>TaskPermissions.TaskTypesManage</c>.
    /// </summary>
    [HttpGet("task-types/active")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetActiveTaskTypes(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetActiveTaskTypesQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// The SYSTEM closure outcomes a type may be built from.
    ///
    /// <para>A LITERAL segment beside <c>task-types/{id:guid}</c>, which is why the two cannot collide: the guid
    /// constraint refuses this word before routing ever reaches the parameterised action.</para>
    ///
    /// <para>Guarded by <c>TaskTypesManage</c> — the same permission as editing a type, because this list exists
    /// only to build one. It is not tenant data and holds nothing to protect; the permission keeps the surface
    /// coherent rather than the contents secret.</para>
    /// </summary>
    [HttpGet("task-types/closure-outcome-catalog")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> GetClosureOutcomeCatalog(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetClosureOutcomeCatalogQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — the system code a new type would get if none is typed: a suggestion, never reserved. A LITERAL
    /// segment beside <c>task-types/{id:guid}</c>, like the catalogue above.
    /// </summary>
    [HttpGet("task-types/code-preview")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> GetTaskTypeCodePreview(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTypeCodePreviewQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>MOD-0040-FU02 DL-4 — every code the type held, oldest first.</summary>
    [HttpGet("task-types/{id:guid}/code-history")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> GetTaskTypeCodeHistory(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTypeCodeHistoryQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — a reasoned change of the type's code. The ordinary edit below still refuses a different code;
    /// this is the only way one changes, and only while no task was ever opened with the type.
    /// </summary>
    [HttpPut("task-types/{id:guid}/code")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> ChangeTaskTypeCode(
        Guid id, [FromBody] ChangeTaskTypeCodeRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new ChangeTaskTypeCodeCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("task-types/{id:guid}")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> GetTaskType(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTypeByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("task-types")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> CreateTaskType(
        [FromBody] CreateTaskTypeRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskTypeCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Edit a type. The code is read-only and a differing one is refused, never ignored.</summary>
    [HttpPut("task-types/{id:guid}")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> UpdateTaskType(
        Guid id, [FromBody] UpdateTaskTypeRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateTaskTypeCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Retire or restore a type.
    ///
    /// ⚠ THERE IS NO DELETE ROUTE, deliberately — a used type is part of the identity of every task opened under
    /// it. See <c>SetTaskTypeActiveHandler</c>.
    /// </summary>
    [HttpPut("task-types/{id:guid}/active")]
    [HasPermission(TaskPermissions.TaskTypesManage)]
    public async Task<IActionResult> SetTaskTypeActive(
        Guid id, [FromBody] SetTaskTypeActiveRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new SetTaskTypeActiveCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("field-definitions")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetFieldDefinitions(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskFieldDefinitionListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// The option list one configurable field offers, resolved from the source ITS OWN definition names.
    ///
    /// <para>An ordinary task READ, not the manage permission: a user who may create a task has to be able to
    /// fill the fields they are asked for. Gating this behind
    /// <see cref="TaskPermissions.FieldDefinitionsManage"/> would leave every ordinary user with an empty
    /// picker — and an unfillable selector is the same class of defect as a payload nobody reads.</para>
    ///
    /// <para>The route takes a CODE, not an id, and never a lookup key or a set code: the definition is the
    /// allow-list, so this cannot be used to read a reference set no field points at.</para>
    /// </summary>
    [HttpGet("field-definitions/{code}/options")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetFieldDefinitionOptions(string code, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskFieldDefinitionOptionsQuery(code, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// The records ONE configurable field offers, searched in the module that owns them.
    ///
    /// <para>Same permission and same reasoning as the options route it sits beside: filling a field you were
    /// asked to fill is an ordinary task read. Same allow-list too — the caller names a FIELD, and the definition
    /// decides which source is reachable, so this cannot be turned into a general "search any module" endpoint.
    /// </para>
    ///
    /// <para>It answers the same <c>TaskFieldOptionDto</c> the options route does, because a picker must not have
    /// to know which kind of source filled it. <c>ids</c> is the EDIT path: the identities already on a task,
    /// resolved back into records the form can display.</para>
    /// </summary>
    [HttpGet("field-definitions/{code}/records")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> SearchFieldDefinitionRecords(
        string code,
        [FromQuery] string? term,
        [FromQuery] string? ids,
        [FromQuery] int? take,
        CancellationToken ct)
    {
        var identities = string.IsNullOrWhiteSpace(ids)
            ? null
            : ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var response = await _mediator.Send(
            new GetTaskFieldDefinitionOptionsQuery(code, CorrelationId, term, identities, take), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// The sources an administrator may point a field at, for the kind they picked — what the field-definition
    /// screen offers instead of a free-text box, so a key can no longer be mistyped into a field that silently
    /// never appears.
    ///
    /// <para>The MANAGE permission, unlike the two routes above: this is the shaping act, not the filling one.
    /// </para>
    /// </summary>
    [HttpGet("field-definitions/option-sources")]
    [HasPermission(TaskPermissions.FieldDefinitionsManage)]
    public async Task<IActionResult> GetFieldOptionSources(
        [FromQuery] TaskFieldOptionsSourceKind kind, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskFieldOptionSourcesQuery(kind, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("field-definitions/{id:guid}")]
    [HasPermission(TaskPermissions.Read)]
    public async Task<IActionResult> GetFieldDefinition(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskFieldDefinitionByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("field-definitions")]
    [HasPermission(TaskPermissions.FieldDefinitionsManage)]
    public async Task<IActionResult> CreateFieldDefinition(
        [FromBody] CreateTaskFieldDefinitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskFieldDefinitionCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Edit a definition. The request carries no <c>Code</c>: values already stored join to their definition by
    /// code, so an edited code orphans them all.
    /// </summary>
    [HttpPut("field-definitions/{id:guid}")]
    [HasPermission(TaskPermissions.FieldDefinitionsManage)]
    public async Task<IActionResult> UpdateFieldDefinition(
        Guid id, [FromBody] UpdateTaskFieldDefinitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateTaskFieldDefinitionCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Retire several definitions. POST with an envelope, matching this controller's existing
    /// <c>bulk-delete</c> rather than the bare-array DELETE the list script inherited from the golden reference:
    /// two bulk shapes in one controller costs more than adapting the client, and a body on DELETE is the shape
    /// proxies treat least predictably.
    ///
    /// <para>The SAME permission as the single retire. Doing it to several at once is not a higher authority,
    /// and a separate key would be one more thing to grant and forget.</para>
    /// </summary>
    [HttpPost("field-definitions/bulk-delete")]
    [HasPermission(TaskPermissions.FieldDefinitionsManage)]
    public async Task<IActionResult> BulkDeleteFieldDefinitions(
        [FromBody] BulkDeleteTaskFieldDefinitionRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(
            new BulkDeleteTaskFieldDefinitionCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>Retire a definition. Always a deactivation — never a destruction (see the handler).</summary>
    [HttpDelete("field-definitions/{id:guid}")]
    [HasPermission(TaskPermissions.FieldDefinitionsManage)]
    public async Task<IActionResult> DeleteFieldDefinition(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteTaskFieldDefinitionCommand(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── Recurrence rules (Phase 4) ───────────────────────────────────────────
    //
    // Their own resource under tasks, not transition codes. The Diten.Web proxy has to carry each of these
    // explicitly: a route that exists here and not there answers 404 before the request ever leaves the web
    // tier, which is exactly how `inquire` shipped unreachable.
    //
    // The SWEEP that acts on these rules is off unless BackgroundJobs:RegisterStandardJobs and
    // EnabledJobs["Diten.Platform.MOD-0024.TaskRecurrenceSweepJob"] are BOTH true. A rule created here does
    // nothing until then, and that is configuration rather than a defect.

    [HttpGet("recurrence-rules")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> GetRecurrenceRules(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskRecurrenceRuleListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("recurrence-rules/{id:guid}")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> GetRecurrenceRule(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskRecurrenceRuleByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("recurrence-rules")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> CreateRecurrenceRule(
        [FromBody] CreateTaskRecurrenceRuleRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskRecurrenceRuleCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("recurrence-rules/{id:guid}")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> UpdateRecurrenceRule(
        Guid id, [FromBody] UpdateTaskRecurrenceRuleRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateTaskRecurrenceRuleCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpDelete("recurrence-rules/{id:guid}")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> DeleteRecurrenceRule(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteTaskRecurrenceRuleCommand(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    // ── The template chain (BL-054) ──────────────────────────────────────────
    //
    // Two resources, and CHECKLIST TEMPLATES COME FIRST — in this file and in the slice. The task-template form
    // below carries a checklist picker; shipping it before its source would repeat, one level in, the defect
    // this slice exists to close: a live-looking control that can never be filled.
    //
    // ⚠ The Diten.Web proxy has to carry each of these explicitly. A route that exists here and not there
    // answers 404 before the request ever leaves the web tier, which is exactly how `inquire` shipped
    // unreachable.

    [HttpGet("checklist-templates")]
    [HasPermission(TaskPermissions.ChecklistTemplatesManage)]
    public async Task<IActionResult> GetChecklistTemplates(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetChecklistTemplateListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("checklist-templates/{id:guid}")]
    [HasPermission(TaskPermissions.ChecklistTemplatesManage)]
    public async Task<IActionResult> GetChecklistTemplate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetChecklistTemplateByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("checklist-templates")]
    [HasPermission(TaskPermissions.ChecklistTemplatesManage)]
    public async Task<IActionResult> CreateChecklistTemplate(
        [FromBody] CreateChecklistTemplateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateChecklistTemplateCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("checklist-templates/{id:guid}")]
    [HasPermission(TaskPermissions.ChecklistTemplatesManage)]
    public async Task<IActionResult> UpdateChecklistTemplate(
        Guid id, [FromBody] UpdateChecklistTemplateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateChecklistTemplateCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpDelete("checklist-templates/{id:guid}")]
    [HasPermission(TaskPermissions.ChecklistTemplatesManage)]
    public async Task<IActionResult> DeleteChecklistTemplate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteChecklistTemplateCommand(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("templates")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTemplateListQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("templates/{id:guid}")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> GetTemplate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTemplateByIdQuery(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPost("templates")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> CreateTemplate(
        [FromBody] CreateTaskTemplateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new CreateTaskTemplateCommand(request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpPut("templates/{id:guid}")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> UpdateTemplate(
        Guid id, [FromBody] UpdateTaskTemplateRequest request, CancellationToken ct)
    {
        var response = await _mediator.Send(new UpdateTaskTemplateCommand(id, request, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpDelete("templates/{id:guid}")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> DeleteTemplate(Guid id, CancellationToken ct)
    {
        var response = await _mediator.Send(new DeleteTaskTemplateCommand(id, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Checklist templates the TASK-TEMPLATE form's picker is filled from.
    ///
    /// <para>Guarded by <see cref="TaskPermissions.TemplatesManage"/> rather than by the checklist key: the
    /// caller is somebody defining a task template, and requiring the authority to REWRITE every gate in order
    /// to be allowed to CHOOSE one would make the picker unusable for exactly the people it is for.</para>
    /// </summary>
    [HttpGet("lookups/checklist-templates")]
    [HasPermission(TaskPermissions.TemplatesManage)]
    public async Task<IActionResult> GetChecklistTemplateLookup(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetChecklistTemplateLookupQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    [HttpGet("lookups/assignable-positions")]
    [HasPermission(TaskPermissions.Create)]
    public async Task<IActionResult> GetAssignablePositions(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskAssignmentPositionLookupQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// People a task may be assigned to — whoever currently holds a position (pack §12 K6.4). Carries the
    /// position and its organization unit for the same reason as above: two people holding "QA Specialist" in
    /// different facilities are otherwise indistinguishable.
    ///
    /// <para>Guarded by the ASSIGN permission, not Create: reading who can receive work is exactly the act of
    /// assigning it. AuthService's <c>auth.users.read</c> is granted to nobody for this — Platform resolves the
    /// names service-to-service.</para>
    /// </summary>
    [HttpGet("lookups/assignable-people")]
    [HasPermission(TaskPermissions.Assign)]
    public async Task<IActionResult> GetAssignablePeople(CancellationToken ct)
    {
        var response = await _mediator.Send(
            new GetTaskAssignmentPersonLookupQuery(CorrelationId, TaskPersonLookupPurpose.Assignment), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// People who may DECIDE about a task — the approver and the reviewer (BL-057).
    ///
    /// <para>Deliberately NOT the same list as <c>assignable-people</c>, and this is the endpoint that exists so
    /// the difference cannot be lost. Assignment is limited to the actor's company scope; approval authority is
    /// not, because it belongs to the PROCESS rather than to the requester. A box produced in GMG TR is
    /// legitimately approved in GMG AZ by somebody who is neither above nor below the author — every leg of the
    /// assignment rule fails for them, and the work is still entirely proper. Serving both lists from one
    /// endpoint would have meant one filter for four pickers, which silently kills intra-group approval.</para>
    ///
    /// <para>Guarded by CREATE rather than ASSIGN: choosing who approves is part of defining the task, not of
    /// handing work to anyone. The list still only contains people holding a live position in this tenant —
    /// "exempt" means exempt from the COMPANY scope, not from every boundary.</para>
    /// </summary>
    /// <summary>
    /// BL-023 — would assigning to this person be an UPWARD request rather than an order?
    ///
    /// <para>Asked by the create form so the button can read "Talep gönder" BEFORE the user presses it: a
    /// control that silently behaves differently from its own label is the defect this project keeps
    /// correcting. The answer comes from the same ManagerChain scope the server uses when it actually opens the
    /// request, so the label and the behaviour cannot disagree.</para>
    /// </summary>
    [HttpGet("lookups/assignment-direction/{userId:guid}")]
    [HasPermission(TaskPermissions.Create)]
    public async Task<IActionResult> GetAssignmentDirection(Guid userId, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskAssignmentDirectionQuery(userId, CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// BL-512 — the approver / reviewer picker, SEARCH-ONLY: <c>?search=</c> (≥ 2 characters, ≤ 20 rows) or
    /// <c>?ids=</c> (≤ 10, to turn stored ids back into names). Never the whole list; four fields per person; bounded
    /// per user by the <c>people-search</c> rate limit. See <see cref="DecisionMakerLookup"/>.
    /// </summary>
    [HttpGet("lookups/decision-makers")]
    [HasPermission(TaskPermissions.Create)]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(PeopleSearchRateLimit.PolicyName)]
    public async Task<IActionResult> GetDecisionMakers([FromQuery] string? search, [FromQuery] string? ids, CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskDecisionMakerLookupQuery(CorrelationId, search, ids), ct);
        return CreateActionResultInstance(response);
    }

    /// <summary>
    /// Templates a recurrence rule can be bound to (BL-052). Guarded by Create, because binding a template is
    /// part of defining what gets created — the same permission the rule endpoints below already require.
    /// </summary>
    [HttpGet("lookups/task-templates")]
    [HasPermission(TaskPermissions.RecurrenceManage)]
    public async Task<IActionResult> GetTaskTemplates(CancellationToken ct)
    {
        var response = await _mediator.Send(new GetTaskTemplateLookupQuery(CorrelationId), ct);
        return CreateActionResultInstance(response);
    }

    private string CorrelationId =>
        string.IsNullOrWhiteSpace(_correlationContext.CorrelationId)
            ? HttpContext.TraceIdentifier
            : _correlationContext.CorrelationId!;
}
