using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Requisition.Commands;

/// <summary>
/// updateRequisition (MOD-0141 DL-6; contract 1.3.0 PATCH /requisitions/{requisitionId}). Only a <c>Draft</c> requisition;
/// full replacement of <c>lines</c> and <c>justification</c>. <see cref="IfMatch"/> is the raw <c>If-Match</c> header (the
/// record's version, required — read in the handler so the order stays 403 → 404 → 409 → 422). No validator is registered
/// for this command (pack §10 Revizyon 3 F-1): the body rules run in the handler and answer 422. §21: <c>Update</c> ·
/// <c>Requisition</c>.
/// </summary>
public sealed record UpdateRequisitionCommand(
    string RequisitionId,
    string? IfMatch,
    List<RequisitionUpdateLineInput>? Lines,
    string? Justification) : IRequest<Response<RequisitionDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => RequisitionCentralAudit.Of("Update");

    public Guid? CentralAuditEntityId(object? response) => RequisitionCentralAudit.EntityId(response);
}
