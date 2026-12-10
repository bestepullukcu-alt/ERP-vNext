using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// withdrawContract (MOD-0144 DL-6, sahip kararı W-5; ad ve yol CT önerisi; POST /api/contracts/{contractId}/withdraw,
/// procurement.contracts.update). Yalnız InReview → Draft; başka durum (Draft, Active, görünen Expired, Terminated) → 409
/// INVALID_STATE. Gövde yok; Idempotency-Key zorunlu (eksik / boş → 422 VALIDATION_FAILED). Aynı anahtar + Draft → tekrar,
/// mevcut kayıt döner. Hata önceliği 403 → 404 → tekrar → 409 → 422. WorkflowInstanceId'ye dokunmaz.
/// §21: <c>LifecycleTransition</c> · <c>Contract</c> (contract-withdrawn).
/// </summary>
public sealed record WithdrawContractCommand(
    string ContractId,
    string? IdempotencyKey) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
