using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Workflow.Queries;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Handlers.QueryHandlers;

public sealed class GetWorkflowTaskListHandler
    : IRequestHandler<GetWorkflowTaskListQuery, Response<IReadOnlyList<WorkflowTaskDto>>>
{
    private readonly IApprovalTaskRepository _repository;
    private readonly IWorkflowInstanceRepository _instances;
    private readonly IWorkflowTemplateRepository _templates;
    private readonly IWorkflowTemplateVersionRepository _versions;

    public GetWorkflowTaskListHandler(
        IApprovalTaskRepository repository,
        IWorkflowInstanceRepository instances,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions)
    {
        _repository = repository;
        _instances = instances;
        _templates = templates;
        _versions = versions;
    }

    public async Task<Response<IReadOnlyList<WorkflowTaskDto>>> Handle(GetWorkflowTaskListQuery request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tasks = await _repository.GetAllForTenantAsync(ct);
        // MOD-0023-FU06 (DL-3) — the restricted-content flag and reason code list of each task's template.
        var restricted = await WorkflowRestrictedContentReads.ForTasksAsync(tasks, _instances, _templates, _versions, ct);
        return Response<IReadOnlyList<WorkflowTaskDto>>.Success(
            tasks.Select(x => WorkflowDefinitionMapper.ToTask(x, restricted[x.Id])).ToList(),
            correlationId: request.CorrelationId);
    }
}
