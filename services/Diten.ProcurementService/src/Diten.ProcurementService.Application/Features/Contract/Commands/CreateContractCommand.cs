using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Commands;

/// <summary>
/// createContract (contract POST /api/contracts). Tenant/LE server-resolved — payload'da YOK. Idempotency-Key ile
/// idempotent (replay → aynı sözleşme, yeni kayıt YOK). supplierId MOD-0140 CONSUME (fail-closed → 404
/// UNKNOWN_REFERENCE); rfxId verilirse MOD-0145 award CONSUME (fail-closed → 404). effectiveFrom zorunlu; effectiveTo
/// verilirse ≥ effectiveFrom (aksi 422). currency zorunlu — boşsa 422 VALIDATION_FAILED (MOD-0144 DL-6, M-4). rfxId
/// verilirse RFx Awarded ve ödülü bu tedarikçiye gitmiş olmalı (aksi 422 CONTRACT_RFX_NOT_AWARDED_TO_SUPPLIER; D-02, J-4). clauses[].clauseId
/// clause library'de var olmalı (yoksa 422). evidenceRefs yalnız REFERANS (MOD-0029/0031); binary saklanmaz.
/// Sözleşme Draft doğar.
/// </summary>
public sealed record CreateContractCommand(
    string SupplierId,
    string? RfxId,
    string Title,
    string EffectiveFrom,
    string? EffectiveTo,
    string? Currency,
    List<ClauseRefInput>? Clauses,
    List<string>? EvidenceRefs,
    string? IdempotencyKey) : IRequest<Response<ContractDto>>, ICentralAuditDeclaration
{
    // MOD-0144 DL-6 — §21 (sahip kararı R-5): Create · Contract (contract-created); BL-501 yol b.
    public CentralAuditMetadata CentralAudit => ContractCentralAudit.Of("Create");

    public Guid? CentralAuditEntityId(object? response) => ContractCentralAudit.EntityId(response);
}
