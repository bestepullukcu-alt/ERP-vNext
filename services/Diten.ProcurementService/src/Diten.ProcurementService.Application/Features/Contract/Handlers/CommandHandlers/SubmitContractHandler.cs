using Diten.ProcurementService.Application.Features.Contract.Commands;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using ContractStatusEnum = Diten.ProcurementService.Domain.Entities.ContractStatus;

namespace Diten.ProcurementService.Application.Features.Contract.Handlers.CommandHandlers;

/// <summary>
/// submitContract (MOD-0144 DL-6; P-4; pack §8 "incelemeye gönderme"): Draft → InReview. Sıra (CT kararı 2026-11-30):
/// 404 NOT_FOUND (yok, silinmiş, başka şirketin / kiracının) → aynı Idempotency-Key: sözleşme InReview ise tekrar (mevcut
/// kayıt, ikinci geçiş ve ikinci denetim kaydı yok), değilse 409 (geri çekilmiş sözleşmenin yeniden gönderimi yeni anahtar
/// ister) → 409 INVALID_STATE (Draft değil) → 422 VALIDATION_FAILED (Idempotency-Key eksik / boş) → sürüm koşullu yazım
/// (kaybeden 409). Gövde yok; doğrulayıcı yazılmaz (kural handler'da).
/// </summary>
public sealed class SubmitContractHandler : IRequestHandler<SubmitContractCommand, Response<ContractDto>>
{
    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public SubmitContractHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ContractDto>> Handle(SubmitContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _repository.GetByContractIdAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            return Response<ContractDto>.Fail("NOT_FOUND", 404);
        }

        // ── Tekrar: aynı anahtar + InReview → mevcut kayıt; aynı anahtar + başka durum → tekrar değildir (409) ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(contract.SubmitIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return contract.Status == ContractStatusEnum.InReview
                ? Response<ContractDto>.Success(ContractMapping.ToDto(contract, ContractEffectiveStatus.Today(_clock)))
                : Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        // ── Durum kapısı: yalnız Draft → InReview ──
        if (contract.Status != ContractStatusEnum.Draft)
        {
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        // ── Idempotency-Key zorunlu (ortak F-3): eksik ya da boş → 422, kayıt değişmez ──
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            return Response<ContractDto>.Fail("VALIDATION_FAILED", 422);
        }

        var expectedVersion = contract.Version;
        contract.Status = ContractStatusEnum.InReview;
        contract.SubmitIdempotencyKey = request.IdempotencyKey;

        var ok = await _repository.UpdateAsync(contract, expectedVersion, cancellationToken);
        if (!ok)
        {
            // Eşzamanlı ikinci gönderim / geri çekme / etkinleştirme → yalnız biri yazılır.
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        return Response<ContractDto>.Success(ContractMapping.ToDto(contract, ContractEffectiveStatus.Today(_clock)));
    }
}
