using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Commands;

/// <summary>
/// captureInvoice (contract POST /api/invoice-match/invoices). Tenant/LE server-resolved — payload'da YOK.
/// Idempotency-Key ile idempotent (replay → aynı fatura, yeni kayıt YOK). supplierId MOD-0140 + poId MOD-0141 +
/// line.itemId MOD-0290 CONSUME edilir (fail-closed → 404 UNKNOWN_REFERENCE). Currency PO currency ile eşleşmeli
/// (uyumsuz → 422 CURRENCY_MISMATCH). (SupplierId+InvoiceNumber) duplicate → 409 DUPLICATE_INVOICE. ≥1 satır +
/// Decimal/float → 422. Ödeme YÜRÜTMEZ — yalnız fatura yakalar (status=Captured).
/// <para>MOD-0143 DL-7 (R-5, pack §21): the command is audited (path b) — one <c>Create</c> · <c>Invoice</c> record per successful
/// capture, written in the same Mongo transaction as the invoice. A refusal (403 / 404 / 409 / 422) and an idempotent replay file
/// none. The record names the invoice, never its amounts, prices or the <c>Idempotency-Key</c> value.</para>
/// </summary>
public sealed record CaptureInvoiceCommand(
    string SupplierId,
    string PoId,
    string InvoiceNumber,
    string Currency,
    List<InvoiceLineInput>? Lines,
    string? SourceSystem,
    string? ExternalRef,
    string? IdempotencyKey) : IRequest<Response<InvoiceDto>>, ICentralAuditDeclaration
{
    /// <summary>§21: <c>Create</c> · <c>Invoice</c>.</summary>
    public CentralAuditMetadata CentralAudit => InvoiceMatchCentralAudit.Of("Create", InvoiceMatchCentralAudit.InvoiceEntity);

    /// <summary>The repository gives the invoice's id when it enlists the event; the response is not read.</summary>
    public Guid? CentralAuditEntityId(object? response) => null;
}
