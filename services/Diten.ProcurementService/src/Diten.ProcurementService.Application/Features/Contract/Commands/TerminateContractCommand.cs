using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// terminateContract (ASSUMPTION-0144-02 additive; procurement.contracts.update altında). SAKLANAN Active → Terminated
/// geçişi — görünen durumu Expired olan sözleşme de sonlandırılır (DL-6, sahip kararı W-5). Saklanan durumu Active olmayan
/// (Draft/InReview/Terminated) → 409 INVALID_STATE. Bilinmeyen sözleşme / cross-tenant-LE → 404.
/// </summary>
public sealed record TerminateContractCommand(string ContractId) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    // MOD-0144 DL-6 — §21 (sahip kararı R-5): LifecycleTransition · Contract (contract-terminated); BL-501 yol b.
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
