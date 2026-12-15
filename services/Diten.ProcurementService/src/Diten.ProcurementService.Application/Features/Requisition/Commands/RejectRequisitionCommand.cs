using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Requisition.Commands;

/// <summary>
/// rejectRequisition (MOD-0141 DL-7; contract 1.3.0 POST /requisitions/{requisitionId}/reject): <c>Submitted → Rejected</c>
/// — a final state (M-2: the requisition stays closed; a new one is opened). Same rules as approve, plus
/// <see cref="Reason"/> required (trimmed, not empty, at most 1000 characters → else 422). No validator is registered
/// (pack §10 F-1). §21: <c>LifecycleTransition</c> · <c>Requisition</c> (requisition-rejected).
/// </summary>
public sealed record RejectRequisitionCommand(
    string RequisitionId,
    string? IdempotencyKey,
    string? Reason) : IRequest<Response<RequisitionDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => RequisitionCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => RequisitionCentralAudit.EntityId(response);
}
