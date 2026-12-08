using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.PurchaseOrder.Commands;
using Diten.ProcurementService.Application.Features.PurchaseOrder.Validators;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using PoLineEntity = Diten.ProcurementService.Domain.Entities.PoLine;
using PoStatusEnum = Diten.ProcurementService.Domain.Entities.PoStatus;

namespace Diten.ProcurementService.Application.Features.PurchaseOrder.Handlers.CommandHandlers;

/// <summary>
/// updatePurchaseOrder (MOD-0141 DL-6; pack §8 Revizyon 2 / 3 / 8, §12). Order (CT kararı 2026-11-30): 403 [HasPermission] →
/// 404 NOT_FOUND → 409 INVALID_STATE (not <c>Draft</c>) → 409 CONCURRENCY_CONFLICT (readable, stale <c>If-Match</c>) → 422
/// VALIDATION_FAILED (<c>If-Match</c> missing / not an integer; a given <c>supplierId</c> / <c>requisitionId</c> different from
/// the record — sahip kararı V-5; empty currency — sahip kararı R-4; the create body rules; a <c>poLineId</c> not on the record
/// or given twice — F-5) → 404 UNKNOWN_REFERENCE (unknown item). Amounts are recomputed on the server; the supplier is not
/// re-validated (it cannot change — MOD-0140 DL-6 stays a create rule). Lost race → 409 CONCURRENCY_CONFLICT.
/// </summary>
public sealed class UpdatePurchaseOrderHandler : IRequestHandler<UpdatePurchaseOrderCommand, Response<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderRepository _repository;
    private readonly IProductReferenceValidator _productValidator;

    public UpdatePurchaseOrderHandler(IPurchaseOrderRepository repository, IProductReferenceValidator productValidator)
    {
        _repository = repository;
        _productValidator = productValidator;
    }

    public async Task<Response<PurchaseOrderDto>> Handle(UpdatePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByPoIdAsync(request.PoId, cancellationToken);
        if (entity is null)
        {
            return Response<PurchaseOrderDto>.Fail("NOT_FOUND", 404);
        }

        // ── 409: only a Draft is updated ──
        if (entity.Status != PoStatusEnum.Draft)
        {
            return Response<PurchaseOrderDto>.Fail("INVALID_STATE", 409);
        }

        // ── 409 before 422: a readable but stale If-Match ──
        var expectedVersion = ParseIfMatch(request.IfMatch);
        if (expectedVersion.HasValue && expectedVersion.Value != entity.Version)
        {
            return Response<PurchaseOrderDto>.Fail("CONCURRENCY_CONFLICT", 409);
        }

        // ── 422: If-Match missing or not an integer ──
        if (!expectedVersion.HasValue)
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422 (V-5): supplierId / requisitionId cannot change; not given (absent, null, blank) → kept ──
        if (!string.IsNullOrWhiteSpace(request.SupplierId)
            && !string.Equals(request.SupplierId.Trim(), entity.SupplierId, StringComparison.Ordinal))
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        if (!string.IsNullOrWhiteSpace(request.RequisitionId)
            && !string.Equals(request.RequisitionId.Trim(), entity.RequisitionId, StringComparison.Ordinal))
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422 (R-4): empty currency (absent, empty text or only spaces); the server writes no default ──
        if (string.IsNullOrWhiteSpace(request.Currency))
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422: the create rules (≥1 line, quantity Decimal > 0, unitPrice Decimal ≥ 0, itemId / uomId filled) ──
        var lines = request.Lines ?? new List<PoUpdateLineInput>();
        if (lines.Count == 0
            || lines.Any(l => l is null
                              || !PurchaseOrderValidationRules.IsPositiveDecimal(l.Quantity)
                              || !PurchaseOrderValidationRules.IsNonNegativeDecimal(l.UnitPrice)
                              || string.IsNullOrWhiteSpace(l.ItemId)
                              || string.IsNullOrWhiteSpace(l.UomId)))
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422 (F-5): a given poLineId must be on the record and appear once in the body ──
        var recordLineIds = entity.Lines.Select(l => l.PoLineId).ToHashSet(StringComparer.Ordinal);
        var givenLineIds = lines.Where(l => !string.IsNullOrWhiteSpace(l.PoLineId)).Select(l => l.PoLineId!.Trim()).ToList();
        if (givenLineIds.Any(id => !recordLineIds.Contains(id))
            || givenLineIds.Count != givenLineIds.Distinct(StringComparer.Ordinal).Count())
        {
            return Response<PurchaseOrderDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── PRODUCT-MASTER (0290) consume — fail-closed: unknown itemId → 404 UNKNOWN_REFERENCE (end of the body check) ──
        var itemIds = lines.Select(l => l.ItemId!.Trim()).Distinct(StringComparer.Ordinal).ToList();
        var unknownItems = await _productValidator.GetUnknownItemIdsAsync(itemIds, cancellationToken);
        if (unknownItems.Count > 0)
        {
            return Response<PurchaseOrderDto>.Fail("UNKNOWN_REFERENCE", 404);
        }

        // ── full replacement; line ids kept, new lines get a server id, amounts recomputed (Decimal; float YASAK) ──
        var poLines = lines.Select(l =>
        {
            var quantity = l.Quantity!.Trim();
            var unitPrice = l.UnitPrice!.Trim();
            return new PoLineEntity
            {
                PoLineId = string.IsNullOrWhiteSpace(l.PoLineId) ? GeneratePoLineId() : l.PoLineId.Trim(),
                ItemId = l.ItemId!.Trim(),
                SkuId = string.IsNullOrWhiteSpace(l.SkuId) ? null : l.SkuId.Trim(),
                Quantity = quantity,
                UomId = l.UomId!.Trim(),
                UnitPrice = unitPrice,
                LineAmount = PurchaseOrderValidationRules.ComputeLineAmount(quantity, unitPrice)
            };
        }).ToList();

        entity.Lines = poLines;
        entity.TotalAmount = PurchaseOrderValidationRules.ComputeTotal(poLines.Select(l => l.LineAmount));
        entity.Currency = request.Currency.Trim();
        entity.SourceSystem = string.IsNullOrWhiteSpace(request.SourceSystem) ? null : request.SourceSystem.Trim();
        entity.ExternalRef = string.IsNullOrWhiteSpace(request.ExternalRef) ? null : request.ExternalRef.Trim();

        var ok = await _repository.UpdateAsync(entity, expectedVersion.Value, cancellationToken);
        if (!ok)
        {
            return Response<PurchaseOrderDto>.Fail("CONCURRENCY_CONFLICT", 409);
        }

        return Response<PurchaseOrderDto>.Success(PurchaseOrderMapping.ToDto(entity));
    }

    /// <summary>The record's version from <c>If-Match</c> (quotes tolerated); null when missing or not an integer. 0 is valid.</summary>
    internal static int? ParseIfMatch(string? ifMatch)
        => int.TryParse(ifMatch?.Trim().Trim('"'), System.Globalization.NumberStyles.AllowLeadingSign,
            System.Globalization.CultureInfo.InvariantCulture, out var version)
            ? version
            : null;

    private static string GeneratePoLineId()
        => "POL-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
}
