using Diten.ProcurementService.Application.Features.Sourcing.Commands;
using Diten.ProcurementService.Application.Features.Sourcing.Validators;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Handlers.CommandHandlers;

/// <summary>
/// recordBidEvaluation (MOD-0145 DL-6; pack §8, §12, §13). Order (CT kararı 2026-11-30; Revizyon 3, 7, 8):
/// 404 NOT_FOUND (RFx or bid missing / deleted / another company's or tenant's, or the bid belongs to another RFx) →
/// replay (the key equals the bid's last score key: the bid is returned as stored, the body is not looked at, nothing is
/// written) → 409 INVALID_STATE (RFx not Published / Evaluating; or <c>closesAt</c> set and now ≤ closesAt — V-3) →
/// 409 CONCURRENCY_CONFLICT (a readable <c>If-Match</c> ≠ the bid's version — H-7) → 422 VALIDATION_FAILED (key missing /
/// blank; <c>If-Match</c> missing / not an integer; score empty, negative or not a plain decimal) → the conditional write
/// (bid first, then on the first score the RFx Published → Evaluating; one transaction with the audit row): a lost bid write
/// → 409 CONCURRENCY_CONFLICT, a lost RFx write → 409 INVALID_STATE. The clock is injectable (<see cref="TimeProvider"/>).
/// </summary>
public sealed class RecordBidEvaluationHandler : IRequestHandler<RecordBidEvaluationCommand, Response<BidDto>>
{
    private readonly IRfxRepository _repository;
    private readonly TimeProvider _clock;

    public RecordBidEvaluationHandler(IRfxRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<BidDto>> Handle(RecordBidEvaluationCommand request, CancellationToken cancellationToken)
    {
        // ── 404: the RFx and its own bid ──
        var rfx = await _repository.GetByRfxIdAsync(request.RfxId, cancellationToken);
        if (rfx is null)
        {
            return Response<BidDto>.Fail("NOT_FOUND", 404);
        }

        var bid = await _repository.GetBidByBidIdAsync(request.BidId, cancellationToken);
        if (bid is null || !string.Equals(bid.RfxId, rfx.RfxId, StringComparison.Ordinal))
        {
            return Response<BidDto>.Fail("NOT_FOUND", 404);
        }

        // ── Replay (Revizyon 3 F-3): the last score key → the bid as stored; the body is not compared ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(bid.EvaluationIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return Response<BidDto>.Success(SourcingMapping.ToBidDto(bid));
        }

        // ── 409 INVALID_STATE: only a Published / Evaluating RFx is scored ──
        if (rfx.Status is not (RfxStatus.Published or RfxStatus.Evaluating))
        {
            return Response<BidDto>.Fail("INVALID_STATE", 409);
        }

        // ── 409 INVALID_STATE (V-3): only after the closing date, or when there is none ──
        if (rfx.ClosesAt.HasValue && _clock.GetUtcNow() <= rfx.ClosesAt.Value)
        {
            return Response<BidDto>.Fail("INVALID_STATE", 409);
        }

        // ── 409 CONCURRENCY_CONFLICT (H-7): a readable If-Match that is not the bid's version ──
        var expectedVersion = ParseIfMatch(request.IfMatch);
        if (expectedVersion.HasValue && expectedVersion.Value != bid.Version)
        {
            return Response<BidDto>.Fail("CONCURRENCY_CONFLICT", 409);
        }

        // ── 422: key, If-Match, score ──
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey)
            || !expectedVersion.HasValue
            || !SourcingValidationRules.IsNonNegativeDecimal(request.EvaluationScore))
        {
            return Response<BidDto>.Fail("VALIDATION_FAILED", 422);
        }

        var firstScore = rfx.Status == RfxStatus.Published;
        var expectedRfxVersion = rfx.Version;
        bid.EvaluationScore = request.EvaluationScore!.Trim();
        bid.EvaluationIdempotencyKey = request.IdempotencyKey;
        if (firstScore)
        {
            rfx.Status = RfxStatus.Evaluating;
        }

        var outcome = await _repository.RecordBidEvaluationAsync(bid, expectedVersion.Value, firstScore ? rfx : null, expectedRfxVersion, cancellationToken);
        return outcome switch
        {
            BidEvaluationWrite.Written => Response<BidDto>.Success(SourcingMapping.ToBidDto(bid)),
            BidEvaluationWrite.RfxConflict => Response<BidDto>.Fail("INVALID_STATE", 409),
            _ => Response<BidDto>.Fail("CONCURRENCY_CONFLICT", 409)
        };
    }

    /// <summary>The bid's version from <c>If-Match</c> (quotes tolerated); null when missing or not an integer. 0 is valid.</summary>
    internal static int? ParseIfMatch(string? ifMatch)
        => int.TryParse(ifMatch?.Trim().Trim('"'), System.Globalization.NumberStyles.AllowLeadingSign,
            System.Globalization.CultureInfo.InvariantCulture, out var version)
            ? version
            : null;
}
