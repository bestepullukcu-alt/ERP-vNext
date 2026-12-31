using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;

/// <summary>MOD-0024-FU04 — reads one page. One more task than asked for is read, only to know whether a page follows.</summary>
public sealed class GetAgentTaskPageHandler(
    IAgentTaskReader reader,
    ITaskItemRepository tasks,
    ITaskTypeRepository taskTypes,
    ITaskTransitionRepository transitions,
    IChecklistRunRepository checklistRuns,
    ITaskAssignmentResolver assignments,
    ICurrentUserContext currentUser)
    : IRequestHandler<GetAgentTaskPageQuery, Response<AgentTaskPageDto>>
{
    public async Task<Response<AgentTaskPageDto>> Handle(GetAgentTaskPageQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (currentUser.UserId == Guid.Empty)
        {
            return Response<AgentTaskPageDto>.Fail("The token does not name a user.", 401);
        }

        var found = await reader.ListAsync(currentUser.UserId, query.AfterId, query.PageSize + 1, ct);
        var page = found.Take(query.PageSize).ToList();
        var facts = await AgentTaskFacts.LoadAsync(page, tasks, taskTypes, transitions, checklistRuns, ct);

        return Response<AgentTaskPageDto>.Success(new AgentTaskPageDto(
            AgentAccessDto.CurrentContractVersion,
            [.. page.Select(task => new AgentTaskPageEntryDto(facts.ToSummary(task, assignments), AgentTaskCursor.Write(task.Id)))],
            found.Count > page.Count ? AgentTaskCursor.Write(page[^1].Id) : null));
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
    private readonly ILookup<Guid, ChecklistRunItem> _checklist;
    private readonly ILookup<Guid, TaskItem> _subtasks;

    private AgentTaskFacts(
        IReadOnlyDictionary<Guid, string> typeCodes,
        ILookup<Guid, TaskTransition> transitions,
        ILookup<Guid, ChecklistRunItem> checklist,
        ILookup<Guid, TaskItem> subtasks)
    {
        _typeCodes = typeCodes;
        _transitions = transitions;
        _checklist = checklist;
        _subtasks = subtasks;
    }

    public static async Task<AgentTaskFacts> LoadAsync(
        IReadOnlyCollection<TaskItem> page,
        ITaskItemRepository tasks,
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
        var children = await tasks.ListByParentsAsync(ids, ct);

        return new AgentTaskFacts(
            types.ToDictionary(type => type.Id, type => type.Code),
            history.ToLookup(transition => transition.TaskItemId),
            runs.SelectMany(run => run.Items, (run, item) => (run.TaskItemId, Item: item))
                .ToLookup(pair => pair.TaskItemId, pair => pair.Item),
            children.ToLookup(child => child.ParentTaskItemId!.Value));
    }

    public AgentTaskSummaryDto ToSummary(TaskItem task, ITaskAssignmentResolver assignments)
    {
        var assignment = assignments.Resolve(task);
        var state = AgentTaskStateResolver.Resolve(task, assignment);
        var titleIsTheirs = LastChangedBySomebodyElse(task, TaskFieldChangeCodes.Title);
        var descriptionIsTheirs = LastChangedBySomebodyElse(task, TaskFieldChangeCodes.Description);
        var checklist = _checklist[task.Id].ToList();
        var subtasks = _subtasks[task.Id].ToList();

        return new AgentTaskSummaryDto
        {
            Id = task.Id,
            State = state,
            TaskType = task.TaskTypeId is { } typeId ? _typeCodes.GetValueOrDefault(typeId) : null,
            Priority = AgentTaskStateResolver.Resolve(task.Priority),
            Title = titleIsTheirs ? null : task.Title,
            EditedByPerson = titleIsTheirs || descriptionIsTheirs,
            CreatedAt = task.CreatedAt.ToUniversalTime(),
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
