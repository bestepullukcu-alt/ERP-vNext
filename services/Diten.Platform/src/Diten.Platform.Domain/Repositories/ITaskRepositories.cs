using Diten.Platform.Domain.Entities.Tasks;

namespace Diten.Platform.Domain.Repositories;

// MOD-0024 — repository seams for the task engine. All reads go through the live TenantRepository<T> execution
// filter (tenant + IsDeleted), so a cross-tenant read returns null/empty with no metadata leak. Mutation uses
// expected-version optimistic concurrency: that is what makes the pool CLAIM race resolve to a single owner.

public interface ITaskItemRepository
{
    Task<TaskItem> CreateAsync(TaskItem task, CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    /// <summary>
    /// ⚠ EVERY task in the tenant, unfiltered. Fine at 115 tasks (measured), ruinous at a hundred thousand —
    /// see <c>IWorkReportRepository</c> for why the report does NOT use it.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> GetAllForTenantAsync(CancellationToken ct = default);

    /// <summary>Tasks the user holds (assignee), regardless of lifecycle.</summary>
    Task<IReadOnlyList<TaskItem>> ListByAssigneeAsync(Guid userId, CancellationToken ct = default);

    /// <summary>Subtasks of a parent task (Phase 2 — pack §12 E2). One level only, so this never recurses.</summary>
    Task<IReadOnlyList<TaskItem>> ListByParentAsync(Guid parentTaskItemId, CancellationToken ct = default);

    /// <summary>
    /// Subtasks of MANY parents in one read. The projection renders a page of tasks, and fetching children per
    /// task would be an N+1 against Mongo.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListByParentsAsync(
        IReadOnlyCollection<Guid> parentTaskItemIds,
        CancellationToken ct = default);

    /// <summary>
    /// Tasks by id, in one read. Dependency edges point at tasks that need not be on the current page, so the
    /// projection has to fetch the OTHER end of every edge without an N+1.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default);

    /// <summary>Unclaimed pool tasks offered to any of the supplied positions.</summary>
    Task<IReadOnlyList<TaskItem>> ListUnclaimedByPositionsAsync(
        IReadOnlyCollection<Guid> positionIds,
        CancellationToken ct = default);

    /// <summary>
    /// BL-016 — tasks this user OPENED, whoever is carrying them now.
    ///
    /// <para>The third ownership question, and the one nothing here could answer: <see cref="ListByAssigneeAsync"/>
    /// asks what the user holds and <see cref="ListUnclaimedByPositionsAsync"/> asks what their pools are offering.
    /// Work a user created and handed to somebody else was in NEITHER, so "where is the task I gave Ahmet" had no
    /// query behind it at all.</para>
    ///
    /// <para>⚠ <c>CreatedByUserId</c>, never <c>CreatedBy</c>. <c>CreatedBy</c> is the audit stamp; the task's
    /// requester — the person the projection puts on <c>Requester</c> and whose right it is to cancel — is
    /// <c>CreatedByUserId</c>. Asking the audit field returns nothing useful and reads as "there is no data".</para>
    ///
    /// <para>TERMINAL WORK IS EXCLUDED, like the pool read above and for the same reason: this answers "what did I
    /// start that is still out there". A finished task the user never held is not their history — the History tab
    /// is what was once on their own board — and claiming it would be a second, unannounced meaning for that tab.
    /// </para>
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListByCreatorAsync(Guid creatorUserId, CancellationToken ct = default);

    /// <summary>
    /// BL-439 — tasks WAITING on this user: parked by their holder with <c>WaitingOnUserId</c> naming them.
    ///
    /// <para>The fourth question the Task Center asks, and the one that sends a question to the person it is
    /// for. <see cref="ListByAssigneeAsync"/> finds what a user holds; this finds what somebody else is holding
    /// and cannot move until this user answers. Waiting ONLY: the moment the question is answered or withdrawn,
    /// <c>ClearWaiting</c> drops the id and the row stops matching — there is no second "hide it" step.</para>
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListWaitingOnUserAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// BL-509 — requests waiting for THIS user's answer: offered to them, held by nobody, not closed.
    ///
    /// <para>The fifth question the Task Center asks. <see cref="ListByAssigneeAsync"/> cannot answer it and must
    /// not: a request nobody has accepted has no assignee, which is exactly what keeps it out of every surface
    /// that counts a person's work. All three conditions are in the filter rather than left to the caller — the
    /// moment the request is accepted, declined or withdrawn the row stops matching.</para>
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListOfferedToAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Optimistic-concurrency update. Returns false when the expected version no longer matches — the caller
    /// turns that into a controlled 409 rather than silently overwriting (pack §13).
    /// <para>WP-WCN-TASK-REQUEST-01 FIX3 — and false, writing nothing, when <paramref name="task"/> was not READ at
    /// <paramref name="expectedVersion"/>: the whole document is replaced, so a decision taken on an older read must
    /// never land on a newer document that happens to carry the version the client named.</para>
    /// </summary>
    Task<bool> UpdateAsync(TaskItem task, int expectedVersion, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// D2-FIX4 item 7 — the soft delete, but ONLY while the task is still at <paramref name="expectedVersion"/>: false when it
    /// moved since the caller read it (or is gone). A delete that withdraws a running approval or review first must not
    /// then delete around a NEW instance that a start opened in between. The store overrides this with one conditional
    /// write; the default (in-memory doubles) reads, compares and deletes.
    /// </summary>
    async Task<bool> DeleteAsync(Guid id, int expectedVersion, CancellationToken ct = default)
    {
        var current = await GetByIdAsync(id, ct);
        if (current is null || current.Version != expectedVersion)
        {
            return false;
        }

        await DeleteAsync(id, ct);
        return true;
    }
}

/// <summary>
/// WC-1 — the append-only lifecycle event log. Written by <see cref="ITaskItemRepository"/> as it commits, never
/// by a handler: see <see cref="Domain.Enums.Tasks.TaskTransitionKind"/> for why the decision that a transition
/// happened belongs to the write and not to the writer.
///
/// <para>There is no update and no delete, and that is the whole interface — an event log with a mutator is a
/// story someone can revise.</para>
/// </summary>
public interface ITaskTransitionRepository
{
    Task<TaskTransition> CreateAsync(TaskTransition transition, CancellationToken ct = default);

    /// <summary>One task's history, NEWEST FIRST and stably ordered — the same order and the same tie-break
    /// <see cref="ITaskCommentRepository"/> uses, because the two are merged into one feed.</summary>
    Task<IReadOnlyList<TaskTransition>> ListByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);

    /// <summary>A whole page of tasks' history in ONE read — the projection renders many tasks at once.</summary>
    Task<IReadOnlyList<TaskTransition>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        CancellationToken ct = default);
}

public interface ITaskAssignmentRepository
{
    Task<TaskAssignment> CreateAsync(TaskAssignment assignment, CancellationToken ct = default);
    Task<IReadOnlyList<TaskAssignment>> ListByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);
}

public interface ITaskDependencyRepository
{
    Task<TaskDependency> CreateAsync(TaskDependency dependency, CancellationToken ct = default);
    Task<IReadOnlyList<TaskDependency>> ListByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);

    /// <summary>
    /// Every edge touching any of these tasks, in EITHER direction, in one read. Both directions because a task's
    /// detail names what it waits on AND what waits on it, and one read because the list projection needs the
    /// edges for a whole page at once.
    /// </summary>
    Task<IReadOnlyList<TaskDependency>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        CancellationToken ct = default);

    /// <summary>Satisfied by the base repository — declared so the handler can read an edge before removing it.</summary>
    Task<TaskDependency?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface ITaskCommentRepository
{
    Task<TaskComment> CreateAsync(TaskComment comment, CancellationToken ct = default);

    /// <summary>
    /// A task's comments, NEWEST FIRST and stably ordered (ties broken by id), because the composer sits at the
    /// top of the feed and a wobbling order on equal timestamps reads as the list rearranging itself.
    /// </summary>
    Task<IReadOnlyList<TaskComment>> ListByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);

    /// <summary>Comments for a whole page of tasks in ONE read — the projection renders many tasks at once.</summary>
    Task<IReadOnlyList<TaskComment>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        CancellationToken ct = default);

    /// <summary>Satisfied by the base repository — declared so a handler can read a comment before rewriting it.</summary>
    Task<TaskComment?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Rewrite one comment in place — an edit, or the withdrawal that clears its text and stamps a tombstone.
    ///
    /// <para>There is still NO delete on this interface, and that is the half of the old immutability decision
    /// that survives intact: a withdrawn comment keeps its row so the feed keeps a marker where somebody spoke.
    /// A hard delete would renumber a conversation other people quoted.</para>
    ///
    /// <para><b>Conditional on the version that was READ</b> (WP-WCN-TASK-REQUEST-01 FIX4, item 5). A comment has one
    /// writer, its author — but one author can still race themselves (an edit in one tab, a withdrawal in another),
    /// and an unconditional rewrite then brought a withdrawn text back. False = the comment changed since it was read;
    /// nothing was written. A row stored before <c>Version</c> was written at all reads as 1 and matches 1.</para>
    /// </summary>
    Task<bool> UpdateAsync(TaskComment comment, int expectedVersion, CancellationToken ct = default);
}

public interface ITaskWatcherRepository
{
    Task<TaskWatcher> CreateAsync(TaskWatcher watcher, CancellationToken ct = default);
    Task<IReadOnlyList<TaskWatcher>> ListByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);
    Task<IReadOnlyList<TaskWatcher>> ListByUserIdAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Watchers for a whole page of tasks in ONE read — the projection renders many tasks at once, and a
    /// per-task read here would be an N+1 across the surface.
    /// </summary>
    Task<IReadOnlyList<TaskWatcher>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

/// <summary>
/// WC-1 — the personal overlay (note list + snooze) for ONE reader over ONE task.
///
/// <para>Every method takes the user id explicitly and every implementation ANDs it into the filter. That is the
/// authorization: "only the author sees their notes" is a READ rule enforced here, not a rendering rule the
/// client is trusted to apply. A repository that returned another user's overlay would make the projection leak
/// it regardless of what the screen chose to draw.</para>
/// </summary>
public interface ITaskPersonalOverlayRepository
{
    Task<TaskPersonalOverlay?> GetAsync(Guid taskItemId, Guid userId, CancellationToken ct = default);

    /// <summary>
    /// One reader's overlays for a whole page of tasks, in ONE read — the same N+1 rule every other container in
    /// the projection follows.
    /// </summary>
    Task<IReadOnlyList<TaskPersonalOverlay>> ListForUserAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        Guid userId,
        CancellationToken ct = default);

    /// <summary>
    /// Create-or-replace for (task, user). Not an expected-version write, and deliberately so: this document has
    /// exactly one writer, so there is no race to lose — and making a private note refuse on a stale token would
    /// invent a conflict nobody else could have caused.
    /// </summary>
    Task UpsertAsync(TaskPersonalOverlay overlay, CancellationToken ct = default);
}

public interface ITaskFieldDefinitionRepository
{
    Task<TaskFieldDefinition> CreateAsync(TaskFieldDefinition definition, CancellationToken ct = default);
    Task<TaskFieldDefinition?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TaskFieldDefinition?> GetByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>Definitions the value validator offers — active and not retired.</summary>
    Task<IReadOnlyList<TaskFieldDefinition>> ListActiveAsync(CancellationToken ct = default);

    /// <summary>
    /// Every definition, retired ones included. The management surface needs them: a definition that vanished
    /// when it was switched off could not be switched back on, and the section cap has to be counted against
    /// what actually exists.
    /// </summary>
    Task<IReadOnlyList<TaskFieldDefinition>> ListAllAsync(CancellationToken ct = default);

    Task<bool> UpdateAsync(TaskFieldDefinition definition, int expectedVersion, CancellationToken ct = default);
}

// ── Phase 2+ seams. Declared now so the schema and repository surface are stable; no Phase-1 caller. ──

public interface IChecklistTemplateRepository
{
    Task<ChecklistTemplate> CreateAsync(ChecklistTemplate template, CancellationToken ct = default);
    Task<ChecklistTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Templates a task or a task template may be built from — active and not retired.</summary>
    Task<IReadOnlyList<ChecklistTemplate>> ListActiveAsync(CancellationToken ct = default);

    /// <summary>The template carrying this code, or null. Backs the tenant-uniqueness check on create/edit.</summary>
    Task<ChecklistTemplate?> GetByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>
    /// Every template, retired ones included — the management screen. Same reason its three siblings state:
    /// a template that vanished when it was switched off could never be switched back on.
    /// </summary>
    Task<IReadOnlyList<ChecklistTemplate>> ListAllAsync(CancellationToken ct = default);

    /// <summary>Expected-version write, like every other MOD-0024 edit.</summary>
    Task<bool> UpdateAsync(ChecklistTemplate template, int expectedVersion, CancellationToken ct = default);
}

public interface IChecklistRunRepository
{
    Task<ChecklistRun> CreateAsync(ChecklistRun run, CancellationToken ct = default);
    Task<ChecklistRun?> GetByTaskIdAsync(Guid taskItemId, CancellationToken ct = default);

    /// <summary>Runs for MANY tasks in one read — same N+1 reason as ListByParentsAsync.</summary>
    Task<IReadOnlyList<ChecklistRun>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskItemIds,
        CancellationToken ct = default);
    Task<bool> UpdateAsync(ChecklistRun run, int expectedVersion, CancellationToken ct = default);
}

public interface ITaskTemplateRepository
{
    Task<TaskTemplate> CreateAsync(TaskTemplate template, CancellationToken ct = default);
    Task<TaskTemplate?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Templates a recurrence rule or a manual create may be built from — active and not retired.</summary>
    Task<IReadOnlyList<TaskTemplate>> ListActiveAsync(CancellationToken ct = default);

    /// <summary>The template carrying this code, or null. Backs the tenant-uniqueness check on create/edit.</summary>
    Task<TaskTemplate?> GetByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>Every template, retired ones included — the management screen and the uniqueness check.</summary>
    Task<IReadOnlyList<TaskTemplate>> ListAllAsync(CancellationToken ct = default);

    /// <summary>Expected-version write, like every other MOD-0024 edit.</summary>
    Task<bool> UpdateAsync(TaskTemplate template, int expectedVersion, CancellationToken ct = default);
}

public interface ITaskRecurrenceRuleRepository
{
    Task<TaskRecurrenceRule> CreateAsync(TaskRecurrenceRule rule, CancellationToken ct = default);
    Task<TaskRecurrenceRule?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<TaskRecurrenceRule>> ListActiveAsync(CancellationToken ct = default);

    /// <summary>
    /// Every rule the tenant can see, active or not. The management surface has to show a paused rule — a rule
    /// that vanishes when it is switched off cannot be switched back on.
    /// </summary>
    Task<IReadOnlyList<TaskRecurrenceRule>> ListAllAsync(CancellationToken ct = default);

    Task<bool> UpdateAsync(TaskRecurrenceRule rule, int expectedVersion, CancellationToken ct = default);
}

/// <summary>
/// Task types (DCP-005 slice 1). Shaped like <see cref="ITaskFieldDefinitionRepository"/> for the same reasons
/// its comments give — including the important one: the management surface must be able to see a RETIRED type,
/// or a type switched off could never be switched back on.
/// </summary>
public interface ITaskTypeRepository
{
    Task<TaskType> CreateAsync(TaskType type, CancellationToken ct = default);
    Task<TaskType?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TaskType?> GetByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>Types a NEW task may be given — active and not retired.</summary>
    Task<IReadOnlyList<TaskType>> ListActiveAsync(CancellationToken ct = default);

    /// <summary>Every type, retired ones included — the management screen and the uniqueness check.</summary>
    Task<IReadOnlyList<TaskType>> ListAllAsync(CancellationToken ct = default);

    /// <summary>
    /// WP-PSS-MOD0024-TASK-TYPE-CONCURRENCY-01 (BL-375) — expected-version write, like every other MOD-0024 edit
    /// (see <see cref="ITaskFieldDefinitionRepository.UpdateAsync"/>, the sibling this was modelled on). Used by
    /// BOTH the full edit and the activate/deactivate toggle — they share this one write path, so both get the
    /// same protection.
    /// </summary>
    Task<bool> UpdateAsync(TaskType type, int expectedVersion, CancellationToken ct = default);
}

/// <summary>
/// MOD-0040-FU02 DL-4 (Q-20 A; XMC-001 Q-26) — the two task-type writes that join the record-code engine's transaction: the
/// type and its ownership row commit together or not at all. A separate narrow interface — <see cref="ITaskTypeRepository"/>
/// is unchanged.
/// </summary>
public interface ITaskTypeTransactionalWriter
{
    /// <summary>Inserts the type inside <paramref name="session"/>'s transaction; the tenant comes from the context.</summary>
    Task CreateAsync(IPlatformTransactionSession session, TaskType type, CancellationToken ct = default);

    /// <summary>
    /// Writes the new code inside <paramref name="session"/>'s transaction, only on the document the caller read
    /// (<paramref name="expectedVersion"/>); the version moves on by one. <c>false</c> = another edit landed meanwhile.
    /// </summary>
    Task<bool> UpdateCodeAsync(
        IPlatformTransactionSession session, Guid id, string code, int expectedVersion, CancellationToken ct = default);
}

/// <summary>MOD-0040-FU02 DL-4 (Q-21 C) — whether any task was ever opened with a type; the code change's usage lock reads it.</summary>
public interface ITaskTypeUsageReader
{
    /// <summary>True when the tenant holds at least one task of this type — soft-deleted tasks included.</summary>
    Task<bool> HasTasksAsync(Guid typeId, CancellationToken ct = default);
}

// WP-DM-DCP005-DEADCODE-01 — IDocumentReferenceListRepository (DCP-005 slice 2, the CSV document reference
// list) was removed here: its one implementation's every method had zero live callers (measured — including
// GetEntriesByUidsAsync, whose own doc comment claimed it was "used to freeze a citation and to resolve a task
// type's governing documents", which was stale prose from before DCP-005 Step 2 repointed both of those onto
// the Document Master Register). The underlying document_reference_entries / document_reference_list_versions
// collections and the DocumentReferenceListVersion / DocumentReferenceEntry entities are UNTOUCHED — a schema
// or data decision is out of this WP's scope.

/// <summary>
/// MOD-0024 Slice ATT-1 — task attachment metadata (the binary itself lives in MOD-0262-FU01's repository,
/// addressed here only by <see cref="TaskAttachment.ContentId"/>). Soft delete only; the stored object is never
/// removed by this repository (AD-6 — no purge path).
/// </summary>
public interface ITaskAttachmentRepository
{
    Task<TaskAttachment> CreateAsync(TaskAttachment attachment, CancellationToken ct = default);

    /// <summary>Null for another tenant's row, a hard-deleted row (never happens) or a missing id.</summary>
    Task<TaskAttachment?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Live (not soft-deleted) attachments for one task, newest first.</summary>
    Task<IReadOnlyList<TaskAttachment>> ListByTaskIdAsync(Guid taskId, CancellationToken ct = default);

    /// <summary>Attachments for MANY tasks in one read — the same N+1 reason every other Tasks batch read gives.</summary>
    Task<IReadOnlyList<TaskAttachment>> ListByTaskIdsAsync(
        IReadOnlyCollection<Guid> taskIds, CancellationToken ct = default);

    /// <summary>
    /// The checklist evidence gate's own question: does this item have at least one LIVE Evidence-kind
    /// attachment? A count, not a list — the gate only ever needs to know "zero or more".
    /// </summary>
    Task<int> CountEvidenceForChecklistItemAsync(
        Guid taskId, string checklistItemCode, CancellationToken ct = default);

    /// <summary>
    /// WP-PSS-MOD0024-ATTACHMENTS-UX-01 — the <c>TaskType.RequiresDeliverableOnCompletion</c> gate's own question:
    /// does this task have at least one LIVE Deliverable-kind attachment? A count, not a list, for the same reason
    /// <see cref="CountEvidenceForChecklistItemAsync"/> is — the gate only ever needs "zero or more".
    /// </summary>
    Task<int> CountDeliverablesAsync(Guid taskId, CancellationToken ct = default);

    /// <summary>Marks the row deleted. The physical object is untouched — this repository never calls the
    /// storage gateway's delete; that decision belongs to the caller (it does not, per the pack: AD-6).</summary>
    Task<bool> SoftDeleteAsync(Guid id, string deletedBy, CancellationToken ct = default);
}
