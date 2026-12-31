using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Workflow.Queries;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Handlers.QueryHandlers;

public sealed class GetWorkflowInstanceByIdHandler
    : IRequestHandler<GetWorkflowInstanceByIdQuery, Response<WorkflowInstanceDto>>
{
    private readonly IWorkflowInstanceRepository _repository;
    private readonly IWorkflowTemplateRepository _templates;
    private readonly IWorkflowTemplateVersionRepository _versions;

    public GetWorkflowInstanceByIdHandler(
        IWorkflowInstanceRepository repository,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions)
    {
        _repository = repository;
        _templates = templates;
        _versions = versions;
    }

    public async Task<Response<WorkflowInstanceDto>> Handle(GetWorkflowInstanceByIdQuery request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var instance = await _repository.GetByIdAsync(request.Id, ct);
        if (instance is null)
        {
            return Response<WorkflowInstanceDto>.Fail(
                "Workflow instance not found.",
                404,
                WorkflowReasonCodes.NotFoundNonLeakage,
                request.CorrelationId);
        }

        // MOD-0023-FU06 (DL-3) — the restricted-content flag and reason code list of the instance's template.
        var restricted = await WorkflowRestrictedContentReads.ForInstanceAsync(instance, _templates, _versions, ct);
        return Response<WorkflowInstanceDto>.Success(
            WorkflowDefinitionMapper.ToInstance(instance, restricted),
            correlationId: request.CorrelationId);
    }
}
