using Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;
using Diten.ProcurementService.Application.Features.InvoiceMatch.Validators;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using InvoiceMatchResultEnum = Diten.ProcurementService.Domain.Entities.InvoiceMatchResult;
using InvoiceStatusEnum = Diten.ProcurementService.Domain.Entities.InvoiceStatus;
using MatchExceptionStatusEnum = Diten.ProcurementService.Domain.Entities.MatchExceptionStatus;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Handlers.CommandHandlers;

/// <summary>
/// resolveMatchException — approve/reject/tolerance-override. Exception'ı Resolved yapar (approval trail: decision +
/// note + resolvedBy [ICurrentUserContext] + resolvedAt) ve ilgili faturanın durumunu günceller:
/// approve → ClearedForPayment (ÖDEME YÜRÜTMEZ — yalnız eşleşme-durumu işareti; AP/payment=Finance/Treasury),
/// tolerance-override → MatchedWithinTolerance, reject → Rejected. Idempotent (Idempotency-Key → replay ikinci geçiş
/// YOK). Kapalı (Resolved) exception resolve → 409 INVALID_STATE. Cross-tenant/LE → 404.
/// <para>MOD-0143 DL-7 — order of the checks: 403 permission → 404 exception / invoice → 403 segregation of duties (D-03) →
/// replay → 409 closed → 422 decision → 422 PO_NOT_INVOICEABLE (J-2) → one transaction: exception + invoice + central-audit
/// row (R-5, <see cref="IInvoiceMatchRepository.SaveResolutionAsync"/>); a write that does not take → 409 INVALID_STATE.</para>
/// </summary>
public sealed class ResolveMatchExceptionHandler : IRequestHandler<ResolveMatchExceptionCommand, Response<MatchOutcomeDto>>
{
    private readonly IInvoiceMatchRepository _repository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly ICurrentUserContext _currentUser;

    public ResolveMatchExceptionHandler(IInvoiceMatchRepository repository, IPurchaseOrderRepository purchaseOrderRepository,
        ICurrentUserContext currentUser)
    {
        _repository = repository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _currentUser = currentUser;
    }

    public async Task<Response<MatchOutcomeDto>> Handle(ResolveMatchExceptionCommand request, CancellationToken cancellationToken)
    {
        var exception = await _repository.GetExceptionByExceptionIdAsync(request.ExceptionId, cancellationToken);
        if (exception is null)
        {
            return Response<MatchOutcomeDto>.Fail("NOT_FOUND", 404);
        }

        var invoice = await _repository.GetByInvoiceIdAsync(exception.InvoiceId, cancellationToken);
        if (invoice is null)
        {
            return Response<MatchOutcomeDto>.Fail("NOT_FOUND", 404);
        }

        // ── MOD-0143 DL-7 (D-03): the user who captured the invoice cannot resolve its exception — every decision, every
        //    caller (a tenant administrator too), before the replay and the closed-exception check. Exception and invoice stay
        //    as they are, no audit row. An invoice without CapturedBy (captured before DL-7) is free to resolve (H-3) ──
        if (!string.IsNullOrEmpty(invoice.CapturedBy)
            && string.Equals(invoice.CapturedBy, _currentUser.UserId.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return Response<MatchOutcomeDto>.Fail(InvoiceSegregationOfDuties.SelfResolutionForbiddenCode, 403);
        }

        // ── Idempotent replay: aynı resolve key + zaten Resolved → mevcut outcome döner (ikinci geçiş YOK) ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && exception.Status == MatchExceptionStatusEnum.Resolved
            && string.Equals(exception.ResolveIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return Response<MatchOutcomeDto>.Success(InvoiceMatchMapping.ToOutcomeDto(invoice));
        }

        // ── Kapalı exception resolve edilemez → 409 INVALID_STATE (sessiz overwrite YOK) ──
        if (exception.Status != MatchExceptionStatusEnum.Open)
        {
            return Response<MatchOutcomeDto>.Fail("INVALID_STATE", 409);
        }

        var decision = request.Decision?.Trim().ToLowerInvariant();
        if (!InvoiceMatchValidationRules.IsValidDecision(decision))
        {
            return Response<MatchOutcomeDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── MOD-0143 DL-7 (J-2): approve / tolerance-override of an invoice whose order exists but is Draft / Closed / Cancelled
        //    → 422 PO_NOT_INVOICEABLE, nothing written. reject stays open (the exception's only way out); a missing order
        //    (deleted, or another company's / tenant's code — the read is scoped) does not trigger the rule ──
        if (decision != InvoiceMatchValidationRules.DecisionReject
            && await _purchaseOrderRepository.GetByPoIdAsync(invoice.PoId, cancellationToken) is { } order
            && !PurchaseOrderInvoiceability.IsInvoiceable(order))
        {
            return Response<MatchOutcomeDto>.Fail(PurchaseOrderInvoiceability.NotInvoiceableCode, 422);
        }

        // ── Karara göre invoice durumu + outcome result (ÖDEME YÜRÜTÜLMEZ) ──
        InvoiceMatchResultEnum outcomeResult;
        switch (decision)
        {
            case InvoiceMatchValidationRules.DecisionApprove:
                invoice.Status = InvoiceStatusEnum.ClearedForPayment; // yalnız işaret; ödeme Finance/Treasury
                outcomeResult = InvoiceMatchResultEnum.MatchedWithinTolerance;
                break;
            case InvoiceMatchValidationRules.DecisionToleranceOverride:
                invoice.Status = InvoiceStatusEnum.MatchedWithinTolerance;
                outcomeResult = InvoiceMatchResultEnum.MatchedWithinTolerance;
                break;
            default: // reject
                invoice.Status = InvoiceStatusEnum.Rejected;
                outcomeResult = InvoiceMatchResultEnum.Exception;
                break;
        }

        var resolveKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey;

        // ── Approval trail (MOD-0023 seam) ──
        exception.Status = MatchExceptionStatusEnum.Resolved;
        exception.ResolutionDecision = decision;
        exception.ResolutionNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note!.Trim();
        exception.ResolvedBy = _currentUser.UserName;
        exception.ResolvedAt = DateTimeOffset.UtcNow;
        exception.ResolveIdempotencyKey = resolveKey;

        invoice.LastMatchResult = outcomeResult;
        // reject → exception kaydı bilgi olarak açık kalmaz ama invoice.ExceptionId referansı çözüldü işaretlenir.
        invoice.ExceptionId = decision == InvoiceMatchValidationRules.DecisionReject ? invoice.ExceptionId : null;

        // R-5: exception + invoice + central-audit row in one transaction — either write failing writes none of them.
        var saved = await _repository.SaveResolutionAsync(exception, exception.Version, invoice, invoice.Version, cancellationToken);
        if (!saved)
        {
            return Response<MatchOutcomeDto>.Fail("INVALID_STATE", 409);
        }

        return Response<MatchOutcomeDto>.Success(InvoiceMatchMapping.ToOutcomeDto(invoice));
    }
}
