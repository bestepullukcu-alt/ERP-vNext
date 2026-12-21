using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// submitContract (MOD-0144 DL-6, P-4; POST /api/contracts/{contractId}/submit, procurement.contracts.update). Yalnız
/// Draft → InReview; başka durum → 409 INVALID_STATE. Gövde yok; Idempotency-Key zorunlu (eksik / boş → 422
/// VALIDATION_FAILED). Aynı anahtar + InReview → tekrar, mevcut kayıt döner. Hata önceliği 403 → 404 → tekrar → 409 → 422.
/// §21: <c>LifecycleTransition</c> · <c>Contract</c> (contract-submitted).
/// </summary>
public sealed record SubmitContractCommand(
    string ContractId,
    string? IdempotencyKey) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
