using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GrnStatusEnum = Diten.ProcurementService.Domain.Entities.GrnStatus;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// reverseGrn (ASSUMPTION-GRN-02). Only a <c>Posted</c> GRN is reversed (otherwise 409 <c>INVALID_STATE</c> — a Draft in any
/// posting state and a <c>ManuallyResolved</c> one included). Cross-tenant/LE → 404.
///
/// <para>MOD-0142-FU01 DL-1 gives this command the shared rules only: the lease (a second reverse of the same GRN while one
/// runs → 409 <c>GRN_POSTING_IN_PROGRESS</c>; renewed before every INVENTORY call), the deleted-in-a-race answer (WP F-3:
/// 404 <c>NOT_FOUND</c>, this endpoint has no create key), <c>PostingState</c> staying <c>Completed</c> (WP F-4), a stable
/// <c>ReverseStartedAt</c> and the central-audit row in the final write. The REVERSAL ENVELOPE INVENTORY requires
/// (<c>MOD-0173 / REVERSAL / original transactionId</c>), the per-line <c>ReversalTransactionId</c> and the partial-reverse
/// continuation are DL-2 (AC-9) — until then the movement keeps today's GRN envelope.</para>
/// </summary>
public sealed class ReverseGrnHandler : IRequestHandler<ReverseGrnCommand, Response<GrnResponseDto>>
{
    private readonly IGrnRepository _repository;
    private readonly IInventoryPostingClient _inventoryClient;
    private readonly IUpstreamCallContext _context;
    private readonly GrnPostingOptions _options;
    private readonly TimeProvider _clock;

    /// <summary>MOD-0142 DL-6 §8 (c): the order whose status the reverse recomputes (resolved by DI; null only in FU01-era tests).</summary>
    private readonly IPurchaseOrderRepository? _purchaseOrders;

    public ReverseGrnHandler(
        IGrnRepository repository,
        IInventoryPostingClient inventoryClient,
        IUpstreamCallContext context,
        GrnPostingOptions options,
        TimeProvider clock,
        IPurchaseOrderRepository? purchaseOrders = null)
    {
        _purchaseOrders = purchaseOrders;
        _repository = repository;
        _inventoryClient = inventoryClient;
        _context = context;
        _options = options;
        _clock = clock;
    }

    public async Task<Response<GrnResponseDto>> Handle(ReverseGrnCommand request, CancellationToken cancellationToken)
    {
        var found = await _repository.GetByGrnIdAsync(request.GrnId, cancellationToken);
        if (found is null)
        {
            return Response<GrnResponseDto>.Fail("UNKNOWN_GRN", 404);
        }

        // Idempotent replay: the same reverse key on an already Reversed GRN → the record (no second REVERSAL).
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && found.Status == GrnStatusEnum.Reversed
            && string.Equals(found.ReverseIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return Response<GrnResponseDto>.Success(GrnMapping.ToDto(found));
        }

        if (found.Status != GrnStatusEnum.Posted)
        {
            return Fail(GrnErrorCodes.InvalidState, 409);
        }

        // The lease (§8.2 step 2b): one worker per GRN.
        var entity = await _repository.TryAcquireClaimAsync(found.Id, found.Version, _clock.GetUtcNow(), LeaseEnd(), cancellationToken);
        if (entity is null)
        {
            var again = await _repository.GetByIdIncludingDeletedAsync(found.Id, cancellationToken);
            return again is { IsDeleted: true }
                ? Fail(GrnErrorCodes.NotFound, 404)
                : Fail(GrnErrorCodes.PostingInProgress, 409);
        }

        var token = entity.ClaimToken!;
        var reverseKey = string.IsNullOrWhiteSpace(request.IdempotencyKey)
            ? entity.GrnId + ":reverse"
            : request.IdempotencyKey!;

        // Written once (UTC, whole milliseconds): the REVERSAL's dates do not change between tries.
        entity.ReverseStartedAt ??= GrnClock.NowMs(_clock);

        for (var i = 0; i < entity.Lines.Count; i++)
        {
            var line = entity.Lines[i];

            // The renewal right before the call; it also persists ReverseStartedAt on the first pass.
            entity.ClaimExpiresAt = LeaseEnd();
            if (!await _repository.SaveClaimedAsync(entity, entity.Version, token, enlistCentralAudit: false, cancellationToken))
            {
                return Fail(GrnErrorCodes.PostingUncertain, 503);
            }

            // DL-2 replaces this envelope with INVENTORY's REVERSAL envelope (AC-9).
            var movement = new InventoryMovementRequest(
                IdempotencyKey: $"{reverseKey}#{i}",
                MovementType: InventoryMovementTypes.Reversal,
                ItemId: line.ItemId,
                SkuId: line.SkuId,
                SkuLevel: line.SkuLevel.ToString(),
                Quantity: line.Quantity,
                UomId: line.UomId,
                SourceModule: GrnMovementSource.SourceModule,
                SourceType: GrnMovementSource.SourceType,
                SourceDocumentId: entity.GrnId,
                TransactionDate: entity.ReverseStartedAt.Value,
                PostingDate: entity.ReverseStartedAt.Value,
                ToWarehouseId: entity.WarehouseId,
                ToLocationId: entity.LocationId,
                ToStockStatus: line.ToStockStatus.ToString(),
                LotId: line.LotId,
                SerialIds: line.SerialIds,
                SourceLineId: line.PoLineId);

            var outcome = await _inventoryClient.PostMovementAsync(movement, cancellationToken);
            if (outcome.Kind != UpstreamOutcomeKind.Success)
            {
                // The GRN stays Posted; the lease is given back.
                entity.ClaimToken = null;
                entity.ClaimExpiresAt = null;
                await _repository.SaveClaimedAsync(entity, entity.Version, token, enlistCentralAudit: false, cancellationToken);
                return outcome.Kind switch
                {
                    UpstreamOutcomeKind.Rejected when outcome.HttpStatus == 403 => Fail(GrnErrorCodes.InventoryForbidden, 403),
                    UpstreamOutcomeKind.Rejected => Fail(outcome.ErrorCode ?? GrnErrorCodes.UpstreamRejected, 422),
                    UpstreamOutcomeKind.Unauthorized => Fail(GrnErrorCodes.Unauthorized, 401),
                    UpstreamOutcomeKind.Unavailable => Fail(outcome.ErrorCode ?? GrnErrorCodes.PostingUncertain, 503),
                    _ => Fail(GrnErrorCodes.PostingUncertain, 503)
                };
            }
        }

        // WP F-4: PostingState is not touched (it stays Completed); the reverse shows as Status + ReverseStartedAt.
        var previousReverseKey = entity.ReverseIdempotencyKey;
        entity.Status = GrnStatusEnum.Reversed;
        entity.ReverseIdempotencyKey = reverseKey;
        entity.ClaimToken = null;
        entity.ClaimExpiresAt = null;

        // MOD-0142 DL-6 §8 (c) (Revizyon 5 F-1): a GRN of a purchase order writes the order's status in the final transaction
        // (one re-read + retry inside). A second conflict: the GRN stays Posted, the lease is given back, 503; the same reverse
        // key finishes it later without a second REVERSAL ({reverseKey}#{i} replays).
        if (entity.PoId is not null && _purchaseOrders is not null)
        {
            try
            {
                return await GrnPurchaseOrderStatusWriter.SaveFinalAsync(_repository, _purchaseOrders, entity, token, cancellationToken)
                    ? Response<GrnResponseDto>.Success(GrnMapping.ToDto(entity))
                    : Fail(GrnErrorCodes.PostingUncertain, 503);
            }
            catch (GrnPurchaseOrderWriteConflictException)
            {
                entity.Status = GrnStatusEnum.Posted;
                entity.ReverseIdempotencyKey = previousReverseKey;
                await _repository.SaveClaimedAsync(entity, entity.Version, token, enlistCentralAudit: false, cancellationToken);
                return Fail(GrnErrorCodes.PostingUncertain, 503);
            }
        }

        // The final write and the central-audit row in ONE transaction (AC-24).
        return await _repository.SaveClaimedAsync(entity, entity.Version, token, enlistCentralAudit: true, cancellationToken)
            ? Response<GrnResponseDto>.Success(GrnMapping.ToDto(entity))
            : Fail(GrnErrorCodes.PostingUncertain, 503);
    }

    private DateTimeOffset LeaseEnd() => _clock.GetUtcNow().AddSeconds(_options.PostingLeaseSeconds);

    private Response<GrnResponseDto> Fail(string code, int status) => GrnFailure.Of<GrnResponseDto>(code, status, _context.Language);
}
