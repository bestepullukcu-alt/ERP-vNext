using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Workflow.Queries;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Handlers.QueryHandlers;

/// <summary>
/// WP-CL-BE-3 — the reconciliation read a consumer (CRM) runs when it may have missed a completion event. Tenant
/// isolation comes from the tenant-scoped repository; an object with no instance in this tenant answers with an empty
/// list (never another tenant's data). Ordering is done here, in memory: DateTimeOffset is persisted as a BSON array,
/// so a server-side sort on it is not safe.
/// </summary>
public sealed class GetWorkflowInstancesByObjectsHandler
    : IRequestHandler<GetWorkflowInstancesByObjectsQuery, Response<IReadOnlyList<WorkflowObjectInstancesDto>>>
{
    private readonly IWorkflowInstanceRepository _instances;
    private readonly IWorkflowTemplateRepository _templates;
    private readonly IWorkflowTemplateVersionRepository _versions;

    public GetWorkflowInstancesByObjectsHandler(
        IWorkflowInstanceRepository instances,
        IWorkflowTemplateRepository templates,
        IWorkflowTemplateVersionRepository versions)
    {
        _instances = instances;
        _templates = templates;
        _versions = versions;
    }

    public async Task<Response<IReadOnlyList<WorkflowObjectInstancesDto>>> Handle(
        GetWorkflowInstancesByObjectsQuery request,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);

        var objectType = request.ObjectType?.Trim();
        if (string.IsNullOrWhiteSpace(objectType))
        {
            return Response<IReadOnlyList<WorkflowObjectInstancesDto>>.Fail(
                "objectType is required.", 400, WorkflowReasonCodes.ValidationFailed, request.CorrelationId);
        }

        var objectIds = (request.ObjectIds ?? [])
            .SelectMany(x => (x ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (objectIds.Count == 0)
        {
            return Response<IReadOnlyList<WorkflowObjectInstancesDto>>.Fail(
                "At least one objectId is required.", 400, WorkflowReasonCodes.ValidationFailed, request.CorrelationId);
        }

        if (objectIds.Count > GetWorkflowInstancesByObjectsQuery.MaxObjectIds)
        {
            return Response<IReadOnlyList<WorkflowObjectInstancesDto>>.Fail(
                $"At most {GetWorkflowInstancesByObjectsQuery.MaxObjectIds} objectIds can be read at once.",
                400, WorkflowReasonCodes.WorkflowBatchLimitExceeded, request.CorrelationId);
        }

        // MOD-0023 §17.9/1 — the default hide comes from the repository's IsDeleted filter. includeDeleted reads every row of
        // this tenant, whatever its DeletedAt says, and flags it from IsDeleted (one deletion marker, D32/2).
        IReadOnlyList<WorkflowInstance> instances = request.IncludeDeleted
            ? await _instances.ListByObjectIdsAllRowsAsync(objectType, objectIds, ct)
            : (await _instances.ListByObjectIdsAsync(objectType, objectIds, ct)).Where(x => x.DeletedAt is null).ToList();

        // MOD-0023-FU06 (DL-3) — the restricted-content flag and reason code list of each instance's template.
        var restricted = await WorkflowRestrictedContentReads.ForInstancesAsync(instances, _templates, _versions, ct);

        var byObject = instances
            .GroupBy(x => x.ObjectId, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);

        var result = objectIds.Select(id => new WorkflowObjectInstancesDto(
                id,
                (byObject.TryGetValue(id, out var rows) ? rows : [])
                    .OrderByDescending(x => x.StartedAt.HasValue)
                    .ThenByDescending(x => x.StartedAt ?? DateTimeOffset.MinValue)
                    .ThenByDescending(x => x.CreatedAt)
                    .Select(x => new WorkflowInstanceStatusDto(
                        x.Id,
                        x.Status.ToString(),
                        WorkflowOutcomes.For(x.Status),
                        x.CurrentStage,
                        x.CurrentStep,
                        x.StartedAt,
                        x.CompletedAt,
                        x.IdempotencyKey,
                        x.IsDeleted,
                        restricted[x.Id].RestrictedContent,
                        restricted[x.Id].ReasonCodes))
                    .ToList()))
            .ToList();

        return Response<IReadOnlyList<WorkflowObjectInstancesDto>>.Success(result, correlationId: request.CorrelationId);
    }
}
