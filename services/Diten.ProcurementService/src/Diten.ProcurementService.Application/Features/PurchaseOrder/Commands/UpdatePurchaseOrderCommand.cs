using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.PurchaseOrder.Commands;

/// <summary>
/// updatePurchaseOrder (MOD-0141 DL-6; contract 1.3.0 PATCH /purchase-orders/{poId}). Only a <c>Draft</c> order; full
/// replacement of <c>lines</c>, <c>currency</c>, <c>sourceSystem</c>, <c>externalRef</c>; <c>supplierId</c> /
/// <c>requisitionId</c> cannot change (V-5); line ids are kept (F-5); amounts recomputed. <see cref="IfMatch"/> is the raw
/// <c>If-Match</c> header. No validator is registered (pack §10 F-1). §21: <c>Update</c> · <c>PurchaseOrder</c>.
/// </summary>
public sealed record UpdatePurchaseOrderCommand(
    string PoId,
    string? IfMatch,
    string? SupplierId,
    string? RequisitionId,
    string? Currency,
    List<PoUpdateLineInput>? Lines,
    string? SourceSystem,
    string? ExternalRef) : IRequest<Response<PurchaseOrderDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => PurchaseOrderCentralAudit.Of("Update");

    public Guid? CentralAuditEntityId(object? response) => PurchaseOrderCentralAudit.EntityId(response);
}
