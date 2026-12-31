using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Workflow.Commands;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Workflow;
using Diten.Platform.Domain.Enums.Workflow;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Workflow.Handlers.CommandHandlers;

public sealed class CreateWorkflowDefinitionHandler
    : IRequestHandler<CreateWorkflowDefinitionCommand, Response<WorkflowDefinitionDetailDto>>
{
    private readonly IWorkflowTemplateRepository _repository;
    private readonly ITenantContext _tenantContext;

    public CreateWorkflowDefinitionHandler(IWorkflowTemplateRepository repository, ITenantContext tenantContext)
    {
        _repository = repository;
        _tenantContext = tenantContext;
    }

    public async Task<Response<WorkflowDefinitionDetailDto>> Handle(
        CreateWorkflowDefinitionCommand request,
        CancellationToken ct)
    {
        // MOD-0023-FU06 (DL-2) — the restricted-content flag and its reason code list are the product catalog's to write, never a
        // tenant API request's: a request that names either (even "false", even an empty list) is refused before anything
        // is read or written. The message names the field only.
        var named = RestrictedFieldsNamed(request.Request.RestrictedContent, request.Request.ReasonCodes);
        if (named.Count > 0)
        {
            return Response<WorkflowDefinitionDetailDto>.Fail(
                $"The restricted-content setting is not accepted from a request: {string.Join(", ", named)}.",
                400,
                WorkflowReasonCodes.WorkflowRestrictedFieldNotAccepted,
                request.CorrelationId);
        }

        var templateCode = request.Request.TemplateCode.Trim();
        var name = request.Request.Name.Trim();
        var description = string.IsNullOrWhiteSpace(request.Request.Description)
            ? null
            : request.Request.Description.Trim();

        // Tenant-scoped duplicate guard: the same TemplateCode is unique within a tenant, but allowed in
        // a different tenant (the repository read is filtered by the server-resolved tenant context).
        var existing = await _repository.GetByTemplateCodeAsync(templateCode, ct);
        if (existing is not null)
        {
            return Response<WorkflowDefinitionDetailDto>.Fail(
                $"A workflow definition with code '{templateCode}' already exists.",
                409,
                WorkflowReasonCodes.DuplicateTemplateCode,
                request.CorrelationId);
        }

        // TenantId is set from the server-side tenant context (never from the client payload). The
        // repository re-asserts it from context on insert.
        var template = new WorkflowTemplate
        {
            TenantId = _tenantContext.TenantId,
            TemplateCode = templateCode,
            Name = name,
            Description = description,
            Status = WorkflowTemplateStatus.Draft,
            // The only place the flag is ever written, and only from the catalog channel (init-only: never changed after).
            RestrictedContent = request.Catalog?.RestrictedContent ?? false
        };

        var created = await _repository.CreateAsync(template, ct);

        return Response<WorkflowDefinitionDetailDto>.Success(
            WorkflowDefinitionMapper.ToDetail(created),
            201,
            request.CorrelationId);
    }

    /// <summary>The restricted-content request fields a client named (JSON names), in a fixed order; none = empty.</summary>
    internal static List<string> RestrictedFieldsNamed(bool? restrictedContent, IReadOnlyList<string>? reasonCodes)
    {
        var named = new List<string>(2);
        if (restrictedContent is not null)
        {
            named.Add("restrictedContent");
        }

        if (reasonCodes is not null)
        {
            named.Add("reasonCodes");
        }

        return named;
    }
}
