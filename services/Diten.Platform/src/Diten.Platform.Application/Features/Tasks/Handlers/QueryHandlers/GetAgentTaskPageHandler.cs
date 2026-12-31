using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;

/// <summary>
/// MOD-0024-FU04 — reads one page. The tasks are read in id order, chunk by chunk, and the filter is applied to the ANSWER's
/// own values, so what is filtered and what is shown cannot differ. Reading stops when one item more than asked for is found:
/// that one only says that a page follows.
/// </summary>
public sealed class GetAgentTaskPageHandler(
    IAgentTaskReader reader,
    ITaskTypeRepository taskTypes,
    ITaskTransitionRepository transitions,
    IChecklistRunRepository checklistRuns,
    ITaskAssignmentResolver assignments,
    ICurrentUserContext currentUser,
    TimeProvider clock)
    : IRequestHandler<GetAgentTaskPageQuery, Response<AgentTaskPageDto>>
{
    private const int ChunkSize = 100;

    public async Task<Response<AgentTaskPageDto>> Handle(GetAgentTaskPageQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (currentUser.UserId == Guid.Empty)
        {
            return Response<AgentTaskPageDto>.Fail("The token does not name a user.", 401);
        }

        // Before the first read: what changes while the page is read is newer than this and comes again next time.
        var asOf = clock.GetUtcNow();
        var wanted = query.PageSize + 1;
        var chunkSize = query.Filter == AgentTaskFilter.None ? wanted : ChunkSize;
        var found = new List<AgentTaskSummaryDto>();
        var afterId = query.AfterId;
        IReadOnlyList<TaskItem> chunk;
        do
        {
            chunk = await reader.ListAsync(currentUser.UserId, afterId, chunkSize, ct);
            if (chunk.Count == 0)
            {
                break;
            }

            afterId = chunk[^1].Id;
            var facts = await AgentTaskFacts.LoadAsync(chunk, reader, taskTypes, transitions, checklistRuns, ct);
            found.AddRange(chunk.Select(task => facts.ToSummary(task, assignments)).Where(query.Filter.Matches));
        }
        while (chunk.Count == chunkSize && found.Count < wanted);

        var page = found.Take(query.PageSize).ToList();
        return Response<AgentTaskPageDto>.Success(new AgentTaskPageDto(
            AgentAccessDto.CurrentContractVersion,
            asOf,
            [.. page.Select(item => new AgentTaskPageEntryDto(item, AgentTaskCursor.Write(item.Id, query.Filter)))],
            found.Count > page.Count ? AgentTaskCursor.Write(page[^1].Id, query.Filter) : null));
    }
}

/// <summary>
/// What the two agent queries read beside the task itself, for all tasks of one answer at once, and how a task becomes
/// its DTO. The DTO is an allow-list: what is not mapped here never leaves Platform.
/// </summary>
internal sealed class AgentTaskFacts
{
    private readonly IReadOnlyDictionary<Guid, string> _typeCodes;
    private readonly ILookup<Guid, TaskTransition> _transitions;
    private readonly ILookup<Guid, ChecklistRun> _checklists;
    private readonly ILookup<Guid, TaskItem> _subtasks;

    private AgentTaskFacts(
        IReadOnlyDictionary<Guid, string> typeCodes,
        ILookup<Guid, TaskTransition> transitions,
        ILookup<Guid, ChecklistRun> checklists,
        ILookup<Guid, TaskItem> subtasks)
    {
        _typeCodes = typeCodes;
        _transitions = transitions;
        _checklists = checklists;
        _subtasks = subtasks;
    }

    public static async Task<AgentTaskFacts> LoadAsync(
        IReadOnlyCollection<TaskItem> page,
        IAgentTaskReader reader,
        ITaskTypeRepository taskTypes,
        ITaskTransitionRepository transitions,
        IChecklistRunRepository checklistRuns,
        CancellationToken ct)
    {
        var ids = page.Select(task => task.Id).ToList();

        // Retired types are read too: a task keeps the type it was given.
        var types = page.Any(task => task.TaskTypeId is not null) ? await taskTypes.ListAllAsync(ct) : [];
        var history = await transitions.ListByTaskIdsAsync(ids, ct);
        var runs = await checklistRuns.ListByTaskIdsAsync(ids, ct);
        var children = await reader.ListSubtasksIncludingDeletedAsync(ids, ct);

        return new AgentTaskFacts(
            types.ToDictionary(type => type.Id, type => type.Code),
            history.ToLookup(transition => transition.TaskItemId),
            runs.ToLookup(run => run.TaskItemId),
            children.ToLookup(child => child.ParentTaskItemId!.Value));
    }

    public AgentTaskSummaryDto ToSummary(TaskItem task, ITaskAssignmentResolver assignments)
    {
        var assignment = assignments.Resolve(task);
        var state = AgentTaskStateResolver.Resolve(task, assignment);
        var titleIsTheirs = LastChangedBySomebodyElse(task, TaskFieldChangeCodes.Title);
        var descriptionIsTheirs = LastChangedBySomebodyElse(task, TaskFieldChangeCodes.Description);
        var checklist = _checklists[task.Id].SelectMany(run => run.Items).ToList();
        var subtasks = _subtasks[task.Id].Where(child => !child.IsDeleted).ToList();

        return new AgentTaskSummaryDto
        {
            Id = task.Id,
            State = state,
            TaskType = task.TaskTypeId is { } typeId ? _typeCodes.GetValueOrDefault(typeId) : null,
            Priority = AgentTaskStateResolver.Resolve(task.Priority),
            Title = titleIsTheirs ? null : task.Title,
            EditedByPerson = titleIsTheirs || descriptionIsTheirs,
            CreatedAt = task.CreatedAt.ToUniversalTime(),
            UpdatedAt = LastChange(task),
            DueAt = task.DueAt?.ToUniversalTime(),
            StartAt = task.StartAt?.ToUniversalTime(),
            PlannedAt = (task.PlannedStartAt ?? task.PlannedDate)?.ToUniversalTime(),
            OwnerKey = IsTakenOn(task) ? task.AssigneeUserId : null,
            ProposedAssigneeKey = state == AgentTaskStateResolver.PendingAcceptance
                ? task.OfferedToUserId ?? task.AssigneeUserId
                : null,
            PoolKey = task.PoolPositionId,
            ReviewerKey = task.ReviewerCandidateUserId,
            Checklist = new AgentTaskChecklistDto(
                checklist.Count(item => !item.Completed),
                checklist.Count(item => item.Completed),
                checklist.Count(item => !item.Completed && item.Requirement == ChecklistItemRequirement.Blocking)),
            Subtasks = new AgentTaskSubtasksDto(
                // Cancelled work is neither open nor done: the rule the task screen uses for the completion gate.
                TaskBlockingRules.OpenSubtasksBlockingCompletion(subtasks).Count,
                subtasks.Count(child => child.Lifecycle == TaskLifecycle.Done))
        };
    }

    public AgentTaskDetailDto ToDetail(TaskItem task, ITaskAssignmentResolver assignments)
        => new(ToSummary(task, assignments))
        {
            Description = LastChangedBySomebodyElse(task, TaskFieldChangeCodes.Description) ? null : task.Description,
            EstimateHours = task.EstimateHours,
            ReviewRequired = task.ReviewRequired,
            CompletedAt = task.CompletedAt?.ToUniversalTime(),
            CancelledAt = task.CancelledAt?.ToUniversalTime(),
            Version = task.Version
        };

    /// <summary>
    /// The newest change of the task, its checklist and its subtasks. A record nobody changed yet has no change time: its
    /// opening counts, otherwise a first checklist step or a new subtask would go unseen (neither moves the task's own
    /// time). A subtask that was deleted counts too: deleting it wrote its time.
    /// </summary>
    private DateTimeOffset LastChange(TaskItem task)
        => _checklists[task.Id].Select(run => run.UpdatedAt ?? run.CreatedAt)
            .Concat(_subtasks[task.Id].Select(child => child.UpdatedAt ?? child.CreatedAt))
            .Append(task.UpdatedAt ?? task.CreatedAt)
            .Max()
            .ToUniversalTime();

    /// <summary>
    /// Decided per FIELD: who changed THIS field last. Somebody other than the creator, or nobody known, means the text
    /// is no longer the creator's own and is not returned. The transitions arrive newest first.
    /// </summary>
    private bool LastChangedBySomebodyElse(TaskItem task, string field)
    {
        var last = _transitions[task.Id]
            .FirstOrDefault(transition => transition.FieldChanges.Any(change => change.Field == field));
        return last is not null && last.ActorUserId != task.CreatedByUserId;
    }

    /// <summary>
    /// A person's task is theirs once they accepted it — also after it is finished, which the assignment projection does
    /// not say. Every other target has a holder only when somebody took it.
    /// </summary>
    private static bool IsTakenOn(TaskItem task)
        => task.AssignmentTarget != TaskAssignmentTarget.Person || task.AcceptedByUserId is not null;
}
