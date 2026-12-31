using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Commands;

public sealed record CreateWorkflowDefinitionCommand(
    CreateWorkflowDefinitionRequest Request,
    string CorrelationId) : IRequest<Response<WorkflowDefinitionDetailDto>>
{
    /// <summary>Set only by the product catalog command (see <see cref="WorkflowCatalogWrite"/>); null for every tenant API call.</summary>
    internal WorkflowCatalogWrite? Catalog { get; init; }
}
