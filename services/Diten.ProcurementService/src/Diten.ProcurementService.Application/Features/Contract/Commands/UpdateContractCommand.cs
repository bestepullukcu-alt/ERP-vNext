using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// updateContract (ASSUMPTION-0144-01 additive; pack §14 procurement.contracts.update). Yalnız Draft güncellenebilir
/// (InReview/Active/Expired/Terminated → 409 INVALID_STATE; aktive edilmiş sözleşme + approval trail dondurulur).
/// SupplierId IMMUTABLE (kimlik) — güncellenmez. rfxId verilirse MOD-0145 award CONSUME (fail-closed → 404); RFx Awarded ve
/// ödülü kayıttaki tedarikçiye gitmiş olmalı (aksi 422 CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER — DL-6, D-02). Para birimi
/// zorunlu (boş → 422 VALIDATION_FAILED — DL-6, M-4). clauseId'ler
/// clause library'de var olmalı (yoksa 422). Optimistic concurrency; cross-tenant/LE → 404. evidenceRef yalnız
/// referans (binary YOK).
/// </summary>
public sealed record UpdateContractCommand(
    string ContractId,
    string? RfxId,
    string Title,
    string EffectiveFrom,
    string? EffectiveTo,
    string? Currency,
    List<ClauseRefInput>? Clauses,
    List<string>? EvidenceRefs) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    // MOD-0144 DL-6 — §21 (sahip kararı R-5): Update · Contract (contract-updated); BL-501 yol b.
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("Update");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
