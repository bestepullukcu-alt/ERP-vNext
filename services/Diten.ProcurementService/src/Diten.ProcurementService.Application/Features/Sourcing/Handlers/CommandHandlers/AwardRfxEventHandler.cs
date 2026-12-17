using Diten.ProcurementService.Application.Features.Sourcing.Commands;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Handlers.CommandHandlers;

/// <summary>
/// awardRfxEvent: kazanan bid seçilir. awardedBidId RFx'e ait mevcut bir bid olmalı (yabancı/olmayan → 404 NOT_FOUND,
/// sessiz overwrite YOK). RFx status ∈ {Published, Evaluating} (aksi 409 INVALID_STATE). awardedSupplierId sunucu
/// tarafından bid'den çözülür (payload'dan alınmaz). Idempotent (Idempotency-Key). Cross-tenant/LE → 404 NOT_FOUND.
/// MOD-0145 DL-6: (W-1) the closing gate — <c>closesAt</c> set and now ≤ closesAt → 409 INVALID_STATE, nothing written —
/// after the state gate, before "no bid" and the foreign-bid 404 (Revizyon 5 F-1); a replay is answered before it. The
/// successful award appends one embedded RfxAwarded record (with the winning bid's score when it has one) and is written
/// with its central-audit row in one transaction (<see cref="IRfxRepository.AwardAsync"/>). The clock is injectable.
/// </summary>
public sealed class AwardRfxEventHandler : IRequestHandler<AwardRfxEventCommand, Response<AwardDecisionDto>>
{
    private readonly IRfxRepository _repository;
    private readonly TimeProvider _clock;

    public AwardRfxEventHandler(IRfxRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<AwardDecisionDto>> Handle(AwardRfxEventCommand request, CancellationToken cancellationToken)
    {
        var rfx = await _repository.GetByRfxIdAsync(request.RfxId, cancellationToken);
        if (rfx is null)
        {
            return Response<AwardDecisionDto>.Fail("NOT_FOUND", 404);
        }

        // ── Idempotent award (MOD-0145 §8): aynı key ile replay → mevcut award'ı döner, yeniden işlemez ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(rfx.AwardIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal)
            && rfx.Award is not null)
        {
            return Response<AwardDecisionDto>.Success(SourcingMapping.ToAwardDto(rfx.RfxId, rfx.Award));
        }

        // ── State gate: award yalnız Published/Evaluating'den (aksi 409) ──
        if (rfx.Status is not (RfxStatus.Published or RfxStatus.Evaluating))
        {
            return Response<AwardDecisionDto>.Fail("INVALID_STATE", 409);
        }

        // ── W-1 closing gate: an award only after the closing date, or when there is none (aksi 409, hiçbir şey yazılmaz) ──
        var now = _clock.GetUtcNow();
        if (rfx.ClosesAt.HasValue && now <= rfx.ClosesAt.Value)
        {
            return Response<AwardDecisionDto>.Fail("INVALID_STATE", 409);
        }

        // ── ≥1 bid zorunlu: hiç teklif yoksa award edilemez → 409 INVALID_STATE ──
        var bids = await _repository.GetBidsByRfxIdAsync(rfx.RfxId, cancellationToken);
        if (bids.Count == 0)
        {
            return Response<AwardDecisionDto>.Fail("INVALID_STATE", 409);
        }

        // ── Bid ownership gate: awardedBidId bu RFx'in mevcut bid'i olmalı (yabancı/olmayan → 404 NOT_FOUND) ──
        var bid = bids.FirstOrDefault(b => string.Equals(b.BidId, request.AwardedBidId, StringComparison.Ordinal));
        if (bid is null)
        {
            return Response<AwardDecisionDto>.Fail("NOT_FOUND", 404);
        }

        var expectedVersion = rfx.Version;
        var award = new AwardDecision
        {
            AwardedBidId = bid.BidId,
            AwardedSupplierId = bid.SupplierId, // server-resolved from bid
            Rationale = string.IsNullOrWhiteSpace(request.Rationale) ? null : request.Rationale!.Trim(),
            DecidedAt = now
        };
        rfx.Award = award;
        rfx.Status = RfxStatus.Awarded;
        rfx.AwardIdempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey;
        rfx.EmittedEvents.Add(new RfxAwardedEventRecord
        {
            RfxId = rfx.RfxId,
            AwardedBidId = award.AwardedBidId,
            AwardedSupplierId = award.AwardedSupplierId,
            Rationale = award.Rationale,
            DecidedAt = award.DecidedAt,
            EvaluationScore = bid.EvaluationScore
        });

        var ok = await _repository.AwardAsync(rfx, expectedVersion, cancellationToken);
        if (!ok)
        {
            // Eşzamanlı değişim (stale) → award uygulanamadı.
            return Response<AwardDecisionDto>.Fail("INVALID_STATE", 409);
        }

        return Response<AwardDecisionDto>.Success(SourcingMapping.ToAwardDto(rfx.RfxId, award));
    }
}
