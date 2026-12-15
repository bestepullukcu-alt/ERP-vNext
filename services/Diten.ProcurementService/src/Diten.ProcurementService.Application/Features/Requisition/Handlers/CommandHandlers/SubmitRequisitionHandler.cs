using Diten.ProcurementService.Application.Features.Requisition.Commands;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using RequisitionStatusEnum = Diten.ProcurementService.Domain.Entities.RequisitionStatus;

namespace Diten.ProcurementService.Application.Features.Requisition.Handlers.CommandHandlers;

/// <summary>
/// submitRequisition: Draft→Submitted. Draft dışı → 409 INVALID_STATE. MOD-0141 DL-7 (M-2): gönderim modül içi onaya
/// gider — <c>SubmittedBy</c> (çağıran kullanıcı, token <c>sub</c>) ve <c>SubmittedAt</c> (UTC) yazılır; sahte <c>WF-</c>
/// kimliği üretilmez (workflowInstanceId boş; MOD-0023 bağı takip işi). Idempotent: aynı Idempotency-Key ile replay →
/// yeniden göndermez, mevcut durumu döner (yan-etkisiz). Cross-tenant/LE → 404 NOT_FOUND.
/// </summary>
public sealed class SubmitRequisitionHandler : IRequestHandler<SubmitRequisitionCommand, Response<RequisitionDto>>
{
    private readonly IRequisitionRepository _repository;
    private readonly ICurrentUserContext _user;

    public SubmitRequisitionHandler(IRequisitionRepository repository, ICurrentUserContext user)
    {
        _repository = repository;
        _user = user;
    }

    public async Task<Response<RequisitionDto>> Handle(SubmitRequisitionCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByRequisitionIdAsync(request.RequisitionId, cancellationToken);
        if (entity is null)
        {
            return Response<RequisitionDto>.Fail("NOT_FOUND", 404);
        }

        // ── Idempotent submit (MOD-0141 §8): aynı key ile replay → mevcut durumu döner, yeniden işlemez ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(entity.SubmitIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return Response<RequisitionDto>.Success(RequisitionMapping.ToDto(entity));
        }

        // ── State gate: yalnız Draft → Submitted ──
        if (entity.Status != RequisitionStatusEnum.Draft)
        {
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        var expectedVersion = entity.Version;
        entity.Status = RequisitionStatusEnum.Submitted;
        // DL-7: the four-eyes source (pack §4, §8). An unknown caller is not written — the decision then answers 409 (R-2).
        entity.SubmittedBy = _user.UserId == Guid.Empty ? null : _user.UserId.ToString("D");
        entity.SubmittedAt = DateTimeOffset.UtcNow;
        entity.SubmitIdempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey;

        var ok = await _repository.UpdateAsync(entity, expectedVersion, cancellationToken);
        if (!ok)
        {
            // Eşzamanlı değişim (stale) → geçiş uygulanamadı.
            return Response<RequisitionDto>.Fail("INVALID_STATE", 409);
        }

        return Response<RequisitionDto>.Success(RequisitionMapping.ToDto(entity));
    }
}
