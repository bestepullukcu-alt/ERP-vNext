using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Requisition.Commands;
using Diten.ProcurementService.Application.Features.Requisition.Validators;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using RequisitionLineEntity = Diten.ProcurementService.Domain.Entities.RequisitionLine;
using RequisitionStatusEnum = Diten.ProcurementService.Domain.Entities.RequisitionStatus;

namespace Diten.ProcurementService.Application.Features.Requisition.Handlers.CommandHandlers;

/// <summary>
/// updateRequisition (MOD-0141 DL-6; pack §8 Revizyon 2 / 3 / 8, §12). Order (CT kararı 2026-11-30): 403 (the endpoint's
/// [HasPermission]) → 404 NOT_FOUND (missing, deleted, another company / tenant — the repository's scope) → 409
/// INVALID_STATE (not <c>Draft</c>) → 409 CONCURRENCY_CONFLICT (<c>If-Match</c> readable and not the record's version) → 422
/// VALIDATION_FAILED (<c>If-Match</c> missing / not an integer; body invalid) → 404 UNKNOWN_REFERENCE (unknown item, the end
/// of the body check). <c>0</c> is a valid version (a new draft is born with 0 — Revizyon 8 F-3). The write carries the
/// version condition: a lost race is 409 CONCURRENCY_CONFLICT, never a silent overwrite.
/// </summary>
public sealed class UpdateRequisitionHandler : IRequestHandler<UpdateRequisitionCommand, Response<RequisitionDto>>
{
    private readonly IRequisitionRepository _repository;
    private readonly IProductReferenceValidator _productValidator;

    public UpdateRequisitionHandler(IRequisitionRepository repository, IProductReferenceValidator productValidator)
    {
        _repository = repository;
        _productValidator = productValidator;
    }

    public async Task<Response<RequisitionDto>> Handle(UpdateRequisitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByRequisitionIdAsync(request.RequisitionId, cancellationToken);
        if (entity is null)
        {
            return Response<RequisitionDto>.Fail("NOT_FOUND", 404);
        }

        // ── 409: only a Draft is updated (Submitted / Approved / Rejected / … stay as they are) ──
        if (entity.Status != RequisitionStatusEnum.Draft)
        {
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        // ── 409 before 422: a readable but stale If-Match ──
        var expectedVersion = ParseIfMatch(request.IfMatch);
        if (expectedVersion.HasValue && expectedVersion.Value != entity.Version)
        {
            return Response<RequisitionDto>.Fail("CONCURRENCY_CONFLICT", 409);
        }

        // ── 422: If-Match missing or not an integer ──
        if (!expectedVersion.HasValue)
        {
            return Response<RequisitionDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422: the create rules (≥1 line, quantity Decimal > 0, itemId / uomId filled) ──
        var lines = request.Lines ?? new List<RequisitionUpdateLineInput>();
        if (lines.Count == 0
            || lines.Any(l => l is null
                              || !RequisitionValidationRules.IsPositiveDecimal(l.Quantity)
                              || string.IsNullOrWhiteSpace(l.ItemId)
                              || string.IsNullOrWhiteSpace(l.UomId)))
        {
            return Response<RequisitionDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── PRODUCT-MASTER (0290) consume — fail-closed: unknown itemId → 404 UNKNOWN_REFERENCE (end of the body check) ──
        var itemIds = lines.Select(l => l.ItemId!.Trim()).Distinct(StringComparer.Ordinal).ToList();
        var unknownItems = await _productValidator.GetUnknownItemIdsAsync(itemIds, cancellationToken);
        if (unknownItems.Count > 0)
        {
            return Response<RequisitionDto>.Fail("UNKNOWN_REFERENCE", 404);
        }

        entity.Lines = lines.Select(l => new RequisitionLineEntity
        {
            ItemId = l.ItemId!.Trim(),
            SkuId = string.IsNullOrWhiteSpace(l.SkuId) ? null : l.SkuId.Trim(),
            Quantity = l.Quantity!.Trim(),
            UomId = l.UomId!.Trim(),
            NeedBy = string.IsNullOrWhiteSpace(l.NeedBy) ? null : l.NeedBy.Trim()
        }).ToList();
        entity.Justification = string.IsNullOrWhiteSpace(request.Justification) ? null : request.Justification.Trim();

        var ok = await _repository.UpdateAsync(entity, expectedVersion.Value, cancellationToken);
        if (!ok)
        {
            // another write won between the read and this write (version condition) → no silent overwrite
            return Response<RequisitionDto>.Fail("CONCURRENCY_CONFLICT", 409);
        }

        return Response<RequisitionDto>.Success(RequisitionMapping.ToDto(entity));
    }

    /// <summary>The record's version from <c>If-Match</c> (quotes tolerated); null when missing or not an integer. 0 is valid.</summary>
    internal static int? ParseIfMatch(string? ifMatch)
        => int.TryParse(ifMatch?.Trim().Trim('"'), System.Globalization.NumberStyles.AllowLeadingSign,
            System.Globalization.CultureInfo.InvariantCulture, out var version)
            ? version
            : null;
}
