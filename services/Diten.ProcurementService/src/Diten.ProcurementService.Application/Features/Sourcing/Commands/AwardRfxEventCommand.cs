using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Commands;

/// <summary>
/// awardRfxEvent (contract POST /events/{rfxId}/award). awardedBidId RFx'e ait mevcut bid olmalı (aksi 404); RFx
/// status ∈ {Published, Evaluating} + ≥1 bid (aksi 409 INVALID_STATE). awardedSupplierId sunucu tarafından bid'den
/// çözülür. Idempotency-Key ile idempotent. MOD-0145 DL-6: yalnız kapanış tarihi geçmişse ya da yoksa (W-1, aksi 409);
/// ödülde RFx belgesine gömülü RfxAwarded kaydı yazılır; §21 (sahip kararı R-5): <c>LifecycleTransition</c> · <c>RfxEvent</c>
/// (rfx-awarded), RFx yazımıyla aynı Mongo işleminde.
/// </summary>
public sealed record AwardRfxEventCommand(
    string RfxId,
    string AwardedBidId,
    string? Rationale,
    string? IdempotencyKey) : IRequest<Response<AwardDecisionDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => SourcingCentralAudit.Of("LifecycleTransition", "RfxEvent");

    /// <summary>The RFx's Id is handed over inside the award transaction (<c>CentralAuditTransaction.EnlistAsync</c>).</summary>
    public Guid? CentralAuditEntityId(object? response) => null;
}
