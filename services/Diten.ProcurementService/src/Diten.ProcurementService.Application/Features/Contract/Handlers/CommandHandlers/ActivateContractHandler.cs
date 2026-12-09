using Diten.ProcurementService.Application.Features.Contract.Commands;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using ContractStatusEnum = Diten.ProcurementService.Domain.Entities.ContractStatus;

namespace Diten.ProcurementService.Application.Features.Contract.Handlers.CommandHandlers;

/// <summary>
/// activateContract. Draft/InReview → Active geçişi. MOD-0144 DL-6: (sahip kararı V-8) MOD-0023 bağı gelene kadar modül
/// içi tek adımdır — <c>WorkflowInstanceId</c> YAZILMAZ, sahte iş akışı kimliği üretilmez; (sahip kararı X-2 / Q-5)
/// <c>EffectiveTo</c> dolu ve UTC bugün &gt; <c>EffectiveTo</c> ise 422 CONTRACT_EFFECTIVE_TO_PAST — hiçbir şey yazılmaz
/// (gün karşılaştırması <see cref="ContractEffectiveStatus.IsPast"/>; <c>EffectiveTo</c> günü geçerlidir). Sıra (pack §8):
/// 404 NOT_FOUND → aynı Idempotency-Key + zaten Active → mevcut sözleşme (tarih kuralı tekrara uygulanmaz) → 409
/// INVALID_STATE durum kapısı → 422 tarih kuralı → yazım (sürüm çakışması 409). Kural handler'dadır, doğrulayıcıda değil.
/// </summary>
public sealed class ActivateContractHandler : IRequestHandler<ActivateContractCommand, Response<ContractDto>>
{
    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public ActivateContractHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ContractDto>> Handle(ActivateContractCommand request, CancellationToken cancellationToken)
    {
        var today = ContractEffectiveStatus.Today(_clock);
        var contract = await _repository.GetByContractIdAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            return Response<ContractDto>.Fail("NOT_FOUND", 404);
        }

        // ── Idempotent activate: aynı key + zaten Active → mevcut sözleşme döner (ikinci geçiş YOK) ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && contract.Status == ContractStatusEnum.Active
            && string.Equals(contract.ActivateIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return Response<ContractDto>.Success(ContractMapping.ToDto(contract, today));
        }

        // ── State gate: activate yalnız Draft/InReview'den (aksi 409 INVALID_STATE) ──
        if (contract.Status is not (ContractStatusEnum.Draft or ContractStatusEnum.InReview))
        {
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        // ── DL-6 (X-2): süresi geçmiş EffectiveTo ile etkinleştirme yok → 422; durum, anahtar ve denetim kaydı yazılmaz ──
        if (ContractEffectiveStatus.IsPast(contract.EffectiveTo, today))
        {
            return Response<ContractDto>.Fail(ContractingContract.EffectiveToPast, 422);
        }

        var expectedVersion = contract.Version;

        // ── DL-6 (V-8): modül içi tek adım — WorkflowInstanceId'ye dokunulmaz (boş kalır) ──
        contract.Status = ContractStatusEnum.Active;
        contract.ActivateIdempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey;

        var ok = await _repository.UpdateAsync(contract, expectedVersion, cancellationToken);
        if (!ok)
        {
            // Eşzamanlı değişim (stale) → geçiş uygulanamadı.
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        return Response<ContractDto>.Success(ContractMapping.ToDto(contract, today));
    }
}
