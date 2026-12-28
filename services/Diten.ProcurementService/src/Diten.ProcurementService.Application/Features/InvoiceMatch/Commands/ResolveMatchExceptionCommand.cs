using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;

/// <summary>
/// resolveMatchException (contract POST /api/invoice-match/exceptions/{exceptionId}/resolve). decision =
/// approve | reject | tolerance-override; approval trail (MOD-0023 seam) + audit ile exception'ı Resolved yapar ve
/// invoice durumunu günceller: approve → ClearedForPayment (ÖDEME YÜRÜTMEZ — yalnız işaret; AP/payment=Finance),
/// tolerance-override → MatchedWithinTolerance, reject → Rejected. Idempotency-Key ile idempotent. Kapalı exception
/// resolve → 409 INVALID_STATE. Cross-tenant/LE → 404.
/// <para>MOD-0143 DL-7 (D-03, R-5, pack §21): the user who captured the invoice cannot resolve its exception (403
/// <c>INVOICE_SELF_RESOLUTION_FORBIDDEN</c>). The command is audited (path b) — one <c>LifecycleTransition</c> ·
/// <c>MatchException</c> record per successful resolution, written in the same Mongo transaction as the exception and the invoice.
/// A refusal and an idempotent replay file none; the record never carries the note or the <c>Idempotency-Key</c> value.</para>
/// </summary>
public sealed record ResolveMatchExceptionCommand(
    string ExceptionId,
    string Decision,
    string? Note,
    string? IdempotencyKey) : IRequest<Response<MatchOutcomeDto>>, ICentralAuditDeclaration
{
    /// <summary>§21: <c>LifecycleTransition</c> · <c>MatchException</c>.</summary>
    public CentralAuditMetadata CentralAudit =>
        InvoiceMatchCentralAudit.Of("LifecycleTransition", InvoiceMatchCentralAudit.MatchExceptionEntity);

    /// <summary>The repository gives the exception's id when it enlists the event; the response is not read.</summary>
    public Guid? CentralAuditEntityId(object? response) => null;
}
