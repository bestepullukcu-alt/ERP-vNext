using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// activateContract (contract POST /api/contracts/{contractId}/activate). Draft/InReview → Active geçişi; MOD-0023 bağı
/// gelene kadar modül içi tek adım — workflowInstanceId YAZILMAZ (DL-6, sahip kararı V-8). Idempotency-Key ile idempotent
/// (replay → ikinci geçiş YOK). Zaten Active/Expired/Terminated → 409 INVALID_STATE (sessiz overwrite YOK). Süresi geçmiş
/// EffectiveTo (UTC bugün &gt; EffectiveTo) → 422 CONTRACT_EFFECTIVE_TO_PAST (DL-6, X-2; durum kapısından sonra).
/// Bilinmeyen sözleşme / cross-tenant-LE → 404 NOT_FOUND.
/// </summary>
public sealed record ActivateContractCommand(
    string ContractId,
    string? IdempotencyKey) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    // MOD-0144 DL-6 — §21 (sahip kararı R-5): LifecycleTransition · Contract (contract-activated); BL-501 yol b.
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
