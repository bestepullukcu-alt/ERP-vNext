using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Requisition.Commands;

/// <summary>
/// submitRequisition (contract POST /requisitions/{requisitionId}/submit). Yalnız Draft→Submitted; Draft dışı → 409
/// INVALID_STATE. MOD-0141 DL-7: gönderim modül içi onaya gider — <c>SubmittedBy</c> / <c>SubmittedAt</c> yazılır, sahte
/// <c>WF-</c> kimliği üretilmez (workflowInstanceId boş). Idempotency-Key ile idempotent. §21 (sahip kararı R-5):
/// <c>LifecycleTransition</c> · <c>Requisition</c> (requisition-submitted).
/// </summary>
public sealed record SubmitRequisitionCommand(
    string RequisitionId,
    string? IdempotencyKey) : IRequest<Response<RequisitionDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => RequisitionCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => RequisitionCentralAudit.EntityId(response);
}
