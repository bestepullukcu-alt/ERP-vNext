using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Requisition.Commands;

/// <summary>
/// approveRequisition (MOD-0141 DL-7; contract 1.3.0 POST /requisitions/{requisitionId}/approve): <c>Submitted → Approved</c>,
/// module-internal approval until MOD-0023 (M-2). The submitter cannot decide their own requisition (403
/// <c>REQUISITION_SELF_APPROVAL_FORBIDDEN</c>, no exception — V-4). <c>Idempotency-Key</c> required (422);
/// <see cref="Reason"/> optional, at most 1000 characters. No validator is registered (pack §10 F-1). §21:
/// <c>LifecycleTransition</c> · <c>Requisition</c> (requisition-approved).
/// </summary>
public sealed record ApproveRequisitionCommand(
    string RequisitionId,
    string? IdempotencyKey,
    string? Reason) : IRequest<Response<RequisitionDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => RequisitionCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => RequisitionCentralAudit.EntityId(response);
}
