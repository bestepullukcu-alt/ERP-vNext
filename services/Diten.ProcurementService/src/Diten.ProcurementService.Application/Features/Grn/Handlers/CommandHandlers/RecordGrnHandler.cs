using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Diten.ProcurementService.Application.Features.Grn.Validators;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using Microsoft.Extensions.Logging;
using GoodsReceiptEntity = Diten.ProcurementService.Domain.Entities.GoodsReceipt;
using GrnLineEntity = Diten.ProcurementService.Domain.Entities.GrnLine;
using GrnPostingStateEnum = Diten.ProcurementService.Domain.Entities.GrnPostingState;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// recordGrn — MOD-0142-FU01 §8.2. The handler settles what needs no upstream call (step 1 preconditions, step 2 items
/// (i)–(v) in the order they are written — the first that holds applies) and hands the posting itself to
/// <see cref="GrnInventoryPostingService"/> (LOCATION check, lease, lots, movements, compensation).
///
/// ⚠ NO SHADOW STOCK (MOD-0142 §2/§8): GRN keeps the receipt DOCUMENT and the references INVENTORY / TRACE returned;
/// it opens no balance or ledger. A GRN is <c>Posted</c> only when every line was posted in the same attempt.
/// </summary>
public sealed class RecordGrnHandler : IRequestHandler<RecordGrnCommand, Response<GrnResponseDto>>
{
    private readonly IGrnRepository _repository;
    private readonly IPurchaseOrderRepository _purchaseOrderRepository;
    private readonly IProductReferenceValidator _productValidator;
    private readonly GrnInventoryPostingService _posting;
    private readonly ICurrentUserContext _user;
    private readonly IUpstreamCallContext _context;
    private readonly ILogger<RecordGrnHandler> _logger;

    public RecordGrnHandler(
        IGrnRepository repository,
        IPurchaseOrderRepository purchaseOrderRepository,
        IProductReferenceValidator productValidator,
        GrnInventoryPostingService posting,
        ICurrentUserContext user,
        IUpstreamCallContext context,
        ILogger<RecordGrnHandler> logger)
    {
        _repository = repository;
        _purchaseOrderRepository = purchaseOrderRepository;
        _productValidator = productValidator;
        _posting = posting;
        _user = user;
        _context = context;
        _logger = logger;
    }

    public async Task<Response<GrnResponseDto>> Handle(RecordGrnCommand request, CancellationToken cancellationToken)
    {
        // ── Step 1 — preconditions, no call: the key, the location (S-5) and the body shape (contract 422). ──
        var lines = request.Lines ?? new List<GrnLineInput>();
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey)
            || string.IsNullOrWhiteSpace(request.WarehouseId)
            || string.IsNullOrWhiteSpace(request.LocationId)
            || lines.Count == 0
            || lines.Any(l => string.IsNullOrWhiteSpace(l.ItemId)
                              || string.IsNullOrWhiteSpace(l.SkuId)
                              || string.IsNullOrWhiteSpace(l.UomId)
                              || !GrnValidationRules.IsPositiveDecimal(l.Quantity)
                              || !GrnValidationRules.TryParseSkuLevel(l.SkuLevel, out _)
                              || !GrnValidationRules.TryParseStockStatus(l.ToStockStatus, out _)))
        {
            return Fail(GrnErrorCodes.ValidationFailed, 422);
        }

        var key = request.IdempotencyKey!;
        var fingerprint = GrnRequestFingerprint.Compute(request, _user.UserId);

        // ── Step 2 — is there a record with this key? Tenant + LE scoped; this ONE read also sees soft-deleted records. ──
        var existing = await _repository.GetByIdempotencyKeyIncludingDeletedAsync(key, cancellationToken);
        if (existing is not null)
        {
            return await ExistingAsync(existing, fingerprint, cancellationToken);
        }

        // ── (ix) no record: the remaining local checks, then LOCATION, the Draft and the posting. ──
        // PRODUCT-MASTER (0290) consume — fail-closed: an unknown itemId → 422 UNKNOWN_ITEM.
        var itemIds = lines.Select(l => l.ItemId).Distinct(StringComparer.Ordinal).ToList();
        var unknownItems = await _productValidator.GetUnknownItemIdsAsync(itemIds, cancellationToken);
        if (unknownItems.Count > 0)
        {
            return Response<GrnResponseDto>.Fail("UNKNOWN_ITEM", 422);
        }

        // A named PO must exist (tenant + LE scoped); otherwise 422 UNKNOWN_PO.
        var poId = string.IsNullOrWhiteSpace(request.PoId) ? null : request.PoId!.Trim();
        if (poId is not null && await _purchaseOrderRepository.GetByPoIdAsync(poId, cancellationToken) is null)
        {
            return Response<GrnResponseDto>.Fail("UNKNOWN_PO", 422);
        }

        // MOD-0142 DL-6 — the purchase-order link (§8 (a), (b), (e); order of codes: UNKNOWN_PO → PO_NOT_RECEIVABLE →
        // PO_LINE_MISMATCH → PO_QUANTITY_EXCEEDED → 409 CONFLICT at the write). Nothing is written before the guarded Draft.
        GrnReceiptGuardWrite? guard = null;
        if (poId is not null)
        {
            var order = await _purchaseOrderRepository.GetByPoIdAsync(poId, cancellationToken);
            if (order is null)
            {
                return Response<GrnResponseDto>.Fail("UNKNOWN_PO", 422);
            }

            // (a) K-090 / K-158 / K-225, X-1: only an Approved or PartiallyReceived order takes a receipt.
            if (!GrnPoLinkRules.IsReceivable(order.Status))
            {
                return await RefuseUnlessReplayAsync(GrnPoLinkErrorCodes.PoNotReceivable, key, fingerprint, cancellationToken);
            }

            // (b) K-090: every line names a line of the order with the same item / unit (and SKU when the order line has one).
            if (!GrnPoLinkRules.LinesMatch(order, lines.Select(l => (l.PoLineId, l.ItemId, l.SkuId, l.UomId))))
            {
                return Fail(GrnPoLinkErrorCodes.PoLineMismatch, 422);
            }

            // (e) X-1: the guard version first, then the count — both ONCE, outside the guarded transaction.
            var guardVersion = await _repository.GetReceiptGuardVersionAsync(poId, cancellationToken);
            var counted = GrnPoLinkRules.QuantityByLine(
                (await _repository.GetAllAsync(poId, null, cancellationToken)).Where(GrnPoLinkRules.CountsForQuantity));
            if (GrnPoLinkRules.ExceedsOrdered(order, counted, lines.Select(l => (l.PoLineId!.Trim(), l.Quantity))))
            {
                return await RefuseUnlessReplayAsync(GrnPoLinkErrorCodes.PoQuantityExceeded, key, fingerprint, cancellationToken);
            }

            guard = new GrnReceiptGuardWrite(poId, guardVersion, order.Id, order.Version);
        }

        // GrnId (and ReceivedAt, in the service) are produced ONCE, in the Draft; every continuation reuses them (B-2).
        var draft = new GoodsReceiptEntity
        {
            GrnId = GenerateGrnId(),
            PoId = poId,
            WarehouseId = request.WarehouseId.Trim(),
            LocationId = request.LocationId!.Trim(),
            Lines = lines.Select(ToLine).ToList(),
            SourceSystem = string.IsNullOrWhiteSpace(request.SourceSystem) ? null : request.SourceSystem!.Trim(),
            ExternalRef = string.IsNullOrWhiteSpace(request.ExternalRef) ? null : request.ExternalRef!.Trim(),
            IdempotencyKey = key,
            RequestFingerprint = fingerprint
        };

        try
        {
            return await _posting.StartNewAsync(draft, cancellationToken, guard);
        }
        catch (GrnReceiptGuardConflictException)
        {
            // MOD-0142 DL-6 §8 (e) (Revizyon 7 F-2): the guard (or the order) changed — first ONE re-read by key (a concurrent
            // request with the same key may be the winner → its replay result), otherwise 409 CONFLICT. No Draft, no stock call.
            var winner = await _repository.GetByIdempotencyKeyIncludingDeletedAsync(key, cancellationToken);
            return winner is not null
                ? await ExistingAsync(winner, fingerprint, cancellationToken)
                : Fail(GrnPoLinkErrorCodes.Conflict, 409);
        }
        catch (GrnIdempotencyKeyConflictException)
        {
            // The unique index refused the Draft: a concurrent request with the same key, or the key of a soft-deleted
            // record. ONE re-read (including deleted), then the same items from (i). No loop, no 500.
            var winner = await _repository.GetByIdempotencyKeyIncludingDeletedAsync(key, cancellationToken);
            if (winner is not null)
            {
                return await ExistingAsync(winner, fingerprint, cancellationToken);
            }

            _logger.LogError("GRN record: the key index refused a Draft but no record with that key was found on re-read.");
            return Fail(GrnErrorCodes.PostingUncertain, 503);
        }
    }

    /// <summary>
    /// MOD-0142 DL-6 §8 (e) (Revizyon 8 F-4): before <c>PO_NOT_RECEIVABLE</c> / <c>PO_QUANTITY_EXCEEDED</c>, the record is read by
    /// key ONCE (deleted included) — a concurrent request with the same key may have finished in between; then its replay
    /// result, otherwise the 422. Reads only.
    /// </summary>
    private async Task<Response<GrnResponseDto>> RefuseUnlessReplayAsync(string code, string key, string fingerprint, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdempotencyKeyIncludingDeletedAsync(key, cancellationToken);
        return existing is not null
            ? await ExistingAsync(existing, fingerprint, cancellationToken)
            : Fail(code, 422);
    }

    /// <summary>§8.2 step 2 items (i)–(viii), in order; the first that holds applies (r4, F-5@bdea9ecf).</summary>
    private async Task<Response<GrnResponseDto>> ExistingAsync(GoodsReceiptEntity existing, string fingerprint, CancellationToken cancellationToken)
    {
        // (i) the key of a soft-deleted receipt is never reused (r4, F-2@bdea9ecf) — only this key path answers 409 (WP F-3).
        if (existing.IsDeleted)
        {
            return Fail(GrnErrorCodes.IdempotencyKeyReused, 409);
        }

        var state = existing.EffectivePostingState();

        // (ii) a record written before FU01 has no fingerprint: Completed → the existing GRN (today's behaviour); anything
        // else cannot be verified → closed.
        if (existing.RequestFingerprint is null)
        {
            return state == GrnPostingStateEnum.Completed
                ? Response<GrnResponseDto>.Success(GrnMapping.ToDto(existing), 201)
                : Fail(GrnErrorCodes.IdempotencyKeyReused, 409);
        }

        // (iii) another body or another user under the same key — whatever the state, Completed included.
        if (!string.Equals(existing.RequestFingerprint, fingerprint, StringComparison.Ordinal))
        {
            return Fail(GrnErrorCodes.IdempotencyKeyReused, 409);
        }

        // (iv) replay of a finished receipt: no upstream call, no lease.
        if (state == GrnPostingStateEnum.Completed)
        {
            return Response<GrnResponseDto>.Success(GrnMapping.ToDto(existing), 201);
        }

        // (v) a manually resolved receipt is terminal.
        if (state == GrnPostingStateEnum.ManuallyResolved)
        {
            return Fail(GrnErrorCodes.InvalidState, 409);
        }

        // (vi)–(viii) continue: lease, then from where it stopped.
        return await _posting.ResumeAsync(existing, GrnPostingOrigin.Form, cancellationToken);
    }

    private static GrnLineEntity ToLine(GrnLineInput input)
    {
        GrnValidationRules.TryParseSkuLevel(input.SkuLevel, out var skuLevel);
        GrnValidationRules.TryParseStockStatus(input.ToStockStatus, out var toStockStatus);
        return new GrnLineEntity
        {
            PoLineId = string.IsNullOrWhiteSpace(input.PoLineId) ? null : input.PoLineId!.Trim(),
            ItemId = input.ItemId.Trim(),
            SkuId = input.SkuId.Trim(),
            SkuLevel = skuLevel,
            LotNumber = string.IsNullOrWhiteSpace(input.LotNumber) ? null : input.LotNumber!.Trim(),
            SerialIds = input.SerialIds,
            Quantity = input.Quantity.Trim(),
            UomId = input.UomId.Trim(),
            ToStockStatus = toStockStatus
        };
    }

    private Response<GrnResponseDto> Fail(string code, int status) => GrnFailure.Of<GrnResponseDto>(code, status, _context.Language);

    private static string GenerateGrnId()
        => "GRN-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
}
