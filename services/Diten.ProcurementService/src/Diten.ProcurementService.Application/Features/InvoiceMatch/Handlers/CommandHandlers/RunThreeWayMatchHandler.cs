using System.Globalization;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;
using Diten.ProcurementService.Application.Features.InvoiceMatch.Validators;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GrnStatusEnum = Diten.ProcurementService.Domain.Entities.GrnStatus;
using InvoiceStatusEnum = Diten.ProcurementService.Domain.Entities.InvoiceStatus;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Handlers.CommandHandlers;

/// <summary>
/// runThreeWayMatch — 3-yönlü eşleştirme (PO ↔ GRN ↔ Invoice). intra-service consume: PO (0141) IPurchaseOrderRepository,
/// alınan miktarlar GRN (0142) IGrnRepository üzerinden. Karşılaştırma alanları: quantity (fatura miktarı ↔ GRN'de
/// alınan miktar), price (fatura birim fiyat ↔ PO birim fiyat), amount (fatura satır tutarı ↔ PO fiyatıyla beklenen).
///
/// ⚠ TOLERANS POLICY-DRIVEN (ASSUMPTION-P2P-01): eşikler <see cref="IMatchTolerancePolicy"/> seam'inden
/// (toleranceProfileId → qty/price/amount) çözülür; bu handler'da HİÇBİR sabit sayısal tolerans YOKTUR. result =
/// Matched (sapma yok) | MatchedWithinTolerance (sapma policy içinde) | Exception (policy dışı → kuyruğa MatchException).
/// PO yok → NoPo; GRN yok → NoReceipt; currency uyumsuz → CurrencyMismatch. Idempotent (Idempotency-Key → aynı
/// outcome, ikinci exception YOK). Zaten sonuçlanmış faturaya tekrar match → 409 INVALID_STATE. Ödeme YÜRÜTMEZ.
/// <para>MOD-0143 DL-6: (Y-2) a successful match closes EVERY earlier <c>Open</c> exception of the invoice as
/// <c>superseded</c> by the matching user — at most one <c>Open</c> exception per invoice remains (the new one, when the result
/// is again <c>Exception</c>); (D-04) a clean or within-tolerance result writes the invoice <c>ClearedForPayment</c> while
/// <c>LastMatchResult</c> keeps the match result; (R-5) the closures, the new exception, the invoice write and the central
/// audit row are ONE Mongo transaction (<see cref="IInvoiceMatchRepository.SaveMatchAsync"/>) — any of them failing writes
/// none and answers today's 409 <c>INVALID_STATE</c>. Error codes and their order do not change.</para>
/// </summary>
public sealed class RunThreeWayMatchHandler : IRequestHandler<RunThreeWayMatchCommand, Response<MatchOutcomeDto>>
{
    private readonly IInvoiceMatchRepository _repository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly IGrnRepository _grnRepository;
    private readonly IMatchTolerancePolicy _tolerancePolicy;
    private readonly ICurrentUserContext _currentUser;

    public RunThreeWayMatchHandler(
        IInvoiceMatchRepository repository,
        IPurchaseOrderRepository purchaseOrderRepository,
        IGrnRepository grnRepository,
        IMatchTolerancePolicy tolerancePolicy,
        ICurrentUserContext currentUser)
    {
        _repository = repository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _grnRepository = grnRepository;
        _tolerancePolicy = tolerancePolicy;
        _currentUser = currentUser;
    }

    public async Task<Response<MatchOutcomeDto>> Handle(RunThreeWayMatchCommand request, CancellationToken cancellationToken)
    {
        var invoice = await _repository.GetByInvoiceIdAsync(request.InvoiceId, cancellationToken);
        if (invoice is null)
        {
            return Response<MatchOutcomeDto>.Fail("NOT_FOUND", 404);
        }

        // ── Idempotent replay: aynı match key → persist edilmiş outcome döner (ikinci exception YOK) ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(invoice.MatchIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal)
            && invoice.LastMatchResult is not null)
        {
            return Response<MatchOutcomeDto>.Success(InvoiceMatchMapping.ToOutcomeDto(invoice));
        }

        // ── State guard: yalnız Captured/Exception match'e açık; zaten Matched/... faturaya tekrar match → 409 ──
        if (invoice.Status is InvoiceStatusEnum.Matched
            or InvoiceStatusEnum.MatchedWithinTolerance
            or InvoiceStatusEnum.Rejected
            or InvoiceStatusEnum.ClearedForPayment)
        {
            return Response<MatchOutcomeDto>.Fail("INVALID_STATE", 409);
        }

        // ── Tolerans POLICY-DRIVEN çözülür (seam; sabit sayı GÖMÜLMEZ) ──
        var tolerance = await _tolerancePolicy.ResolveAsync(request.ToleranceProfileId, cancellationToken);

        var po = await _purchaseOrderRepository.GetByPoIdAsync(invoice.PoId, cancellationToken);

        // ── MOD-0143 DL-7 (H-5, J-2): the order exists but is Draft / Closed / Cancelled → 422 PO_NOT_INVOICEABLE before any
        //    match or write — no exception is opened, an earlier Open one stays Open, the invoice is not written, no audit row.
        //    A missing order keeps today's NoPo exception ──
        if (po is not null && !PurchaseOrderInvoiceability.IsInvoiceable(po))
        {
            return Response<MatchOutcomeDto>.Fail(PurchaseOrderInvoiceability.NotInvoiceableCode, 422);
        }

        var grns = (await _grnRepository.GetAllAsync(invoice.PoId, null, cancellationToken))
            .Where(g => g.Status == GrnStatusEnum.Posted)
            .ToList();
        var grnIds = grns.Select(g => g.GrnId).ToList();

        var variances = new List<MatchVariance>();
        MatchExceptionReason? reason = null;

        if (po is null)
        {
            // Consumed PO artık çözülemiyor → NoPo (fail-closed; kimlik uydurulmaz).
            reason = MatchExceptionReason.NoPo;
        }
        else if (!string.Equals(invoice.Currency.Trim(), po.Currency?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            reason = MatchExceptionReason.CurrencyMismatch;
        }
        else if (grns.Count == 0)
        {
            reason = MatchExceptionReason.NoReceipt;
        }
        else
        {
            reason = EvaluateLineVariances(invoice, po, grns, tolerance, variances);
        }

        // ── Sonuç kararı ──
        InvoiceMatchResult result;
        if (reason is not null)
        {
            result = InvoiceMatchResult.Exception;
        }
        else if (variances.Count == 0)
        {
            result = InvoiceMatchResult.Matched;
        }
        else
        {
            // Sapmalar var ama hepsi policy toleransı içinde (aksi reason set edilirdi).
            result = InvoiceMatchResult.MatchedWithinTolerance;
        }

        var matchKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey;

        // ── Exception ise kuyruğa MatchException düşer (yazım aşağıdaki tek işlemde) ──
        MatchException? newException = null;
        if (result == InvoiceMatchResult.Exception)
        {
            newException = new MatchException
            {
                ExceptionId = GenerateExceptionId(),
                InvoiceId = invoice.InvoiceId,
                PoId = po?.PoId ?? invoice.PoId,
                ReasonCode = reason!.Value,
                Status = MatchExceptionStatus.Open
            };
        }

        // ── Invoice'a match outcome (optimistic concurrency) ──
        invoice.LastMatchResult = result;
        invoice.Variances = variances;
        invoice.GrnIds = grnIds;
        invoice.ToleranceProfileId = tolerance.ProfileId;
        invoice.ExceptionId = newException?.ExceptionId;
        invoice.MatchIdempotencyKey = matchKey;
        invoice.Status = result switch
        {
            // D-04: a clean or within-tolerance match is ready for payment (a status flag only — no payment is executed);
            // LastMatchResult / MatchOutcome.result keep the match result.
            InvoiceMatchResult.Matched or InvoiceMatchResult.MatchedWithinTolerance => InvoiceStatusEnum.ClearedForPayment,
            _ => InvoiceStatusEnum.Exception
        };

        // Y-2 + R-5: earlier Open exceptions closed, the new one inserted, the invoice written, the audit row enlisted — one transaction.
        var ok = await _repository.SaveMatchAsync(invoice, invoice.Version, newException, _currentUser.UserName, DateTimeOffset.UtcNow,
            cancellationToken);
        if (!ok)
        {
            return Response<MatchOutcomeDto>.Fail("INVALID_STATE", 409);
        }

        return Response<MatchOutcomeDto>.Success(InvoiceMatchMapping.ToOutcomeDto(invoice));
    }

    /// <summary>
    /// Satır bazlı sapma değerlendirmesi (quantity/price/amount). Sapma bulunan her alan için bir
    /// <see cref="MatchVariance"/> üretilir; <c>withinTolerance</c> policy eşiğine (seam) göre işaretlenir. Policy
    /// DIŞINDA bir sapma varsa ilk ihlal alanının sebep kodunu döner (aksi null → tüm sapmalar tolerans içinde).
    /// </summary>
    private static MatchExceptionReason? EvaluateLineVariances(
        Domain.Entities.Invoice invoice,
        Domain.Entities.PurchaseOrder po,
        IReadOnlyList<GoodsReceipt> grns,
        MatchToleranceProfile tolerance,
        List<MatchVariance> variances)
    {
        MatchExceptionReason? reason = null;

        foreach (var invLine in invoice.Lines)
        {
            var poLine = FindPoLine(po, invLine);
            var receivedQty = ReceivedQuantity(grns, invLine);

            InvoiceMatchValidationRules.TryParseDecimal(invLine.Quantity, out var invQty);
            InvoiceMatchValidationRules.TryParseDecimal(invLine.UnitPrice, out var invPrice);
            InvoiceMatchValidationRules.TryParseDecimal(invLine.LineAmount, out var invAmount);

            var poPrice = 0m;
            if (poLine is not null)
            {
                InvoiceMatchValidationRules.TryParseDecimal(poLine.UnitPrice, out poPrice);
            }

            // quantity: fatura miktarı ↔ GRN'de alınan miktar.
            var qtyDelta = Math.Abs(invQty - receivedQty);
            if (qtyDelta != 0m)
            {
                var within = qtyDelta <= tolerance.QuantityTolerance;
                variances.Add(new MatchVariance
                {
                    PoLineId = invLine.PoLineId,
                    Field = VarianceFields.Quantity,
                    Expected = Fmt(receivedQty),
                    Actual = Fmt(invQty),
                    WithinTolerance = within
                });
                if (!within)
                {
                    reason ??= MatchExceptionReason.QtyMismatch;
                }
            }

            // price: fatura birim fiyat ↔ PO birim fiyat.
            var priceDelta = Math.Abs(invPrice - poPrice);
            if (priceDelta != 0m)
            {
                var within = priceDelta <= tolerance.PriceTolerance;
                variances.Add(new MatchVariance
                {
                    PoLineId = invLine.PoLineId,
                    Field = VarianceFields.Price,
                    Expected = Fmt(poPrice),
                    Actual = Fmt(invPrice),
                    WithinTolerance = within
                });
                if (!within)
                {
                    reason ??= MatchExceptionReason.PriceMismatch;
                }
            }

            // amount: fatura satır tutarı ↔ PO fiyatıyla beklenen tutar (fatura miktarı × PO birim fiyat).
            var expectedAmount = invQty * poPrice;
            var amountDelta = Math.Abs(invAmount - expectedAmount);
            if (amountDelta != 0m)
            {
                var within = amountDelta <= tolerance.AmountTolerance;
                variances.Add(new MatchVariance
                {
                    PoLineId = invLine.PoLineId,
                    Field = VarianceFields.Amount,
                    Expected = Fmt(expectedAmount),
                    Actual = Fmt(invAmount),
                    WithinTolerance = within
                });
                if (!within)
                {
                    reason ??= MatchExceptionReason.AmountMismatch;
                }
            }
        }

        return reason;
    }

    private static PoLine? FindPoLine(Domain.Entities.PurchaseOrder po, InvoiceLine invLine)
    {
        if (!string.IsNullOrWhiteSpace(invLine.PoLineId))
        {
            var byId = po.Lines.FirstOrDefault(p => string.Equals(p.PoLineId, invLine.PoLineId, StringComparison.Ordinal));
            if (byId is not null)
            {
                return byId;
            }
        }
        return po.Lines.FirstOrDefault(p => string.Equals(p.ItemId, invLine.ItemId, StringComparison.Ordinal));
    }

    /// <summary>GRN'lerde bu fatura satırı için alınan toplam miktar (poLineId eşleşmesi, yoksa itemId).</summary>
    private static decimal ReceivedQuantity(IReadOnlyList<GoodsReceipt> grns, InvoiceLine invLine)
    {
        var total = 0m;
        foreach (var grn in grns)
        {
            foreach (var gl in grn.Lines)
            {
                var matches = !string.IsNullOrWhiteSpace(invLine.PoLineId)
                    ? string.Equals(gl.PoLineId, invLine.PoLineId, StringComparison.Ordinal)
                    : string.Equals(gl.ItemId, invLine.ItemId, StringComparison.Ordinal);
                if (matches)
                {
                    InvoiceMatchValidationRules.TryParseDecimal(gl.Quantity, out var q);
                    total += q;
                }
            }
        }
        return total;
    }

    private static string Fmt(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    private static string GenerateExceptionId()
        => "EXC-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
}
