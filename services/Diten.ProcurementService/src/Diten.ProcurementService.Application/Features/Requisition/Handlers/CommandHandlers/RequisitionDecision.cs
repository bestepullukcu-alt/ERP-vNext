using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using RequisitionStatusEnum = Diten.ProcurementService.Domain.Entities.RequisitionStatus;

namespace Diten.ProcurementService.Application.Features.Requisition.Handlers.CommandHandlers;

/// <summary>
/// The one decision flow of <see cref="ApproveRequisitionHandler"/> and <see cref="RejectRequisitionHandler"/> (MOD-0141 DL-7;
/// pack §8 Revizyon 2 / 3, §12, sahip kararları M-2, V-4, R-2). Order: 403 [HasPermission] → 404 NOT_FOUND → 403
/// REQUISITION_SELF_APPROVAL_FORBIDDEN (caller = <c>SubmittedBy</c>; needs the record) → same key + same action → the record as
/// it is → 409 INVALID_STATE (not <c>Submitted</c>, or <c>SubmittedBy</c> empty — R-2) → 422 VALIDATION_FAILED
/// (<c>Idempotency-Key</c> missing / blank; reason over 1000 characters; reject without reason) → write with the version
/// condition (a concurrent decision that lost → 409 INVALID_STATE). Every refusal leaves the record unchanged.
/// </summary>
internal static class RequisitionDecision
{
    public const int MaxReasonLength = 1000;

    public static async Task<Response<RequisitionDto>> DecideAsync(
        IRequisitionRepository repository,
        ICurrentUserContext user,
        string requisitionId,
        string? idempotencyKey,
        string? reason,
        RequisitionStatusEnum outcome,
        CancellationToken cancellationToken)
    {
        var entity = await repository.GetByRequisitionIdAsync(requisitionId, cancellationToken);
        if (entity is null)
        {
            return Response<RequisitionDto>.Fail("NOT_FOUND", 404);
        }

        // ── 403 four eyes (V-4: no exception, tenant admin included); checked on every call, a replay too ──
        var caller = user.UserId.ToString("D");
        if (!string.IsNullOrWhiteSpace(entity.SubmittedBy) && string.Equals(entity.SubmittedBy, caller, StringComparison.OrdinalIgnoreCase))
        {
            return Response<RequisitionDto>.Fail("REQUISITION_SELF_APPROVAL_FORBIDDEN", 403);
        }

        // ── same key + same action → the record as it is (no second transition, no second audit record) ──
        if (!string.IsNullOrWhiteSpace(idempotencyKey)
            && string.Equals(entity.DecisionIdempotencyKey, idempotencyKey, StringComparison.Ordinal)
            && entity.Status == outcome)
        {
            return Response<RequisitionDto>.Success(RequisitionMapping.ToDto(entity));
        }

        // ── 409: only a Submitted requisition is decided ──
        if (entity.Status != RequisitionStatusEnum.Submitted)
        {
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        // ── 409 (sahip kararı R-2): submitted before DL-7 — four eyes cannot be measured ──
        if (string.IsNullOrWhiteSpace(entity.SubmittedBy))
        {
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        // ── 422: Idempotency-Key required ──
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return Response<RequisitionDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422: reason at most 1000 characters (approve and reject) ──
        var trimmed = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        if (trimmed is not null && trimmed.Length > MaxReasonLength)
        {
            return Response<RequisitionDto>.Fail("VALIDATION_FAILED", 422);
        }

        // ── 422: a rejection needs a reason ──
        if (outcome == RequisitionStatusEnum.Rejected && trimmed is null)
        {
            return Response<RequisitionDto>.Fail("VALIDATION_FAILED", 422);
        }

        var expectedVersion = entity.Version;
        entity.Status = outcome;
        entity.DecidedBy = caller;
        entity.DecidedAt = DateTimeOffset.UtcNow;
        entity.DecisionReason = trimmed;
        entity.DecisionIdempotencyKey = idempotencyKey;

        var ok = await repository.UpdateAsync(entity, expectedVersion, cancellationToken);
        if (!ok)
        {
            // two concurrent decisions: only one is written (version condition); the loser is refused
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        return Response<RequisitionDto>.Success(RequisitionMapping.ToDto(entity));
    }
}
