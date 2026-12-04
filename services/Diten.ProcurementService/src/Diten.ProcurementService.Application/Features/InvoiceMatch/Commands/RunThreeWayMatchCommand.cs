using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;

/// <summary>
/// runThreeWayMatch (contract POST /api/invoice-match/invoices/{invoiceId}/match). PO (0141) ↔ GRN (0142) ↔ Invoice
/// eşleştirmesini POLICY-DRIVEN tolerans profiline göre (ASSUMPTION-P2P-01) yürütür; sonuç Matched |
/// MatchedWithinTolerance | Exception + variances. toleranceProfileId opsiyonel — verilmezse LE/tenant default
/// profil IMatchTolerancePolicy seam'inde çözülür (match mantığına sabit sayı GÖMÜLMEZ). Idempotency-Key ile
/// idempotent (replay → aynı outcome, ikinci exception YOK). Zaten Matched faturaya tekrar match → 409 INVALID_STATE.
/// <para>MOD-0143 DL-6 (Y-2, D-04, R-5 / Q-3): the command is audited (path b) — one <c>LifecycleTransition</c> · <c>Invoice</c>
/// record per successful match, written in the same Mongo transaction as the superseded exceptions, the new exception and the
/// invoice write (the closed exceptions and the <c>ClearedForPayment</c> flag are part of that one record, no separate event).
/// A refused request (403 / 404 / 409) and an idempotent replay file none.</para>
/// </summary>
public sealed record RunThreeWayMatchCommand(
    string InvoiceId,
    string? ToleranceProfileId,
    string? IdempotencyKey) : IRequest<Response<MatchOutcomeDto>>, ICentralAuditDeclaration
{
    /// <summary>§21: <c>LifecycleTransition</c> · <c>Invoice</c>.</summary>
    public CentralAuditMetadata CentralAudit => InvoiceMatchCentralAudit.Of("LifecycleTransition", InvoiceMatchCentralAudit.InvoiceEntity);

    /// <summary>The repository gives the invoice's id when it enlists the event; the response carries only public codes.</summary>
    public Guid? CentralAuditEntityId(object? response) => null;
}
