using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Workflow.Queries;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Enums.Workflow;
using Diten.Platform.Domain.Repositories;
using MediatR;

using Diten.Platform.Application.Features.Workflow.Handlers.CommandHandlers;

namespace Diten.Platform.Application.Features.Workflow.Handlers.QueryHandlers;

public sealed class GetMyWorkflowTasksHandler
    : IRequestHandler<GetMyWorkflowTasksQuery, Response<IReadOnlyList<WorkflowTaskDto>>>
{
    // Non-terminal, actionable task states (someone can still act). Excludes Approved/Rejected/Cancelled/
    // TimedOut/Delegated.
    private static readonly HashSet<ApprovalTaskStatus> ActionableStatuses =
    [
        ApprovalTaskStatus.WaitingApproval,
        ApprovalTaskStatus.WaitingEvidence,
        ApprovalTaskStatus.Escalated
    ];

    private readonly IApprovalTaskRepository _tasks;
    private readonly IRuntimeAssignmentSnapshotRepository _snapshots;
    private readonly ICurrentUserContext _currentUser;
    private readonly IWorkflowInstanceRepository _instances;
    private readonly IWorkflowTemplateRepository _templates;
    private readonly IWorkflowTemplateVersionRepository _versions;

    public GetMyWorkflowTasksHandler(
        IApprovalTaskRepository tasks,
        IRuntimeAssignmentSnapshotRepository snapshots,
        ICurrentUserContext currentUser,
        IWorkflowInstanceRepository instances,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions)
    {
        _tasks = tasks;
        _snapshots = snapshots;
        _currentUser = currentUser;
        _instances = instances;
        _templates = templates;
        _versions = versions;
    }

    public async Task<Response<IReadOnlyList<WorkflowTaskDto>>> Handle(GetMyWorkflowTasksQuery request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var userId = _currentUser.UserId.ToString();

        var all = await _tasks.GetAllForTenantAsync(ct);
        var mine = new List<ApprovalTask>();

        foreach (var task in all.Where(t => ActionableStatuses.Contains(t.Status)))
        {
            if (await IsCandidateAsync(task, userId, ct))
            {
                mine.Add(task);
            }
        }

        // MOD-0023-FU06 (DL-3) — the restricted-content flag and reason code list of each task's template.
        var restricted = await WorkflowRestrictedContentReads.ForTasksAsync(mine, _instances, _templates, _versions, ct);
        IReadOnlyList<WorkflowTaskDto> result = mine
            .OrderBy(t => t.DueAt ?? DateTimeOffset.MaxValue)
            .Select(t => WorkflowDefinitionMapper.ToTask(t, restricted[t.Id]))
            .ToList();

        return Response<IReadOnlyList<WorkflowTaskDto>>.Success(result, correlationId: request.CorrelationId);
    }

    // D1 — the SAME rule as the decision gate (WorkflowTaskTransitionSupport): whoever may decide the task sees it.
    // The comparison used to be a local OrdinalIgnoreCase copy; it is the engine's one helper now.
    private async Task<bool> IsCandidateAsync(ApprovalTask task, string userId, CancellationToken ct)
    {
        var snapshot = task.AssignmentSnapshotId is { } snapshotId
            ? await _snapshots.GetByIdAsync(snapshotId, ct)
            : null;
        return WorkflowTaskTransitionSupport.IsListedFor(task, snapshot, userId);
    }
}
