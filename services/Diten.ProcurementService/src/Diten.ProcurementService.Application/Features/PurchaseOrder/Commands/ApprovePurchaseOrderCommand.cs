using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.PurchaseOrder.Commands;

/// <summary>
/// approvePurchaseOrder (contract POST /purchase-orders/{poId}/approve). Yalnız Draft→Approved; Draft dışı → 409
/// INVALID_STATE. MOD-0141 DL-7 (sahip kararı R-3): sahte <c>WF-</c> kimliği üretilmez — workflowInstanceId boş kalır.
/// Idempotency-Key ile idempotent. Approved PO, G2A golden flow'un upstream belgesidir (GRN 0142 / Invoice-Match 0143 okur).
/// §21 (sahip kararı R-5): <c>LifecycleTransition</c> · <c>PurchaseOrder</c> (purchase-order-approved).
/// </summary>
public sealed record ApprovePurchaseOrderCommand(
    string PoId,
    string? IdempotencyKey) : IRequest<Response<PurchaseOrderDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => PurchaseOrderCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => PurchaseOrderCentralAudit.EntityId(response);
}
