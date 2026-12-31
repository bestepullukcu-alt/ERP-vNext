using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Workflow.Queries;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Handlers.QueryHandlers;

public sealed class GetWorkflowInstanceListHandler
    : IRequestHandler<GetWorkflowInstanceListQuery, Response<IReadOnlyList<WorkflowInstanceDto>>>
{
    private readonly IWorkflowInstanceRepository _repository;
    private readonly IWorkflowTemplateRepository _templates;
    private readonly IWorkflowTemplateVersionRepository _versions;

    public GetWorkflowInstanceListHandler(
        IWorkflowInstanceRepository repository,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions)
    {
        _repository = repository;
        _templates = templates;
        _versions = versions;
    }

    public async Task<Response<IReadOnlyList<WorkflowInstanceDto>>> Handle(
        GetWorkflowInstanceListQuery request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var instances = await _repository.GetAllForTenantAsync(ct);
        // MOD-0023-FU06 (DL-3) — the restricted-content flag and reason code list of each instance's template.
        var restricted = await WorkflowRestrictedContentReads.ForInstancesAsync(instances, _templates, _versions, ct);
        return Response<IReadOnlyList<WorkflowInstanceDto>>.Success(
            instances.Select(x => WorkflowDefinitionMapper.ToInstance(x, restricted[x.Id])).ToList(),
            correlationId: request.CorrelationId);
    }
}
