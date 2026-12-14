using Diten.ProcurementService.Application.Features.Contract.Commands;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using ContractStatusEnum = Diten.ProcurementService.Domain.Entities.ContractStatus;

namespace Diten.ProcurementService.Application.Features.Contract.Handlers.CommandHandlers;

/// <summary>
/// withdrawContract (MOD-0144 DL-6; sahip kararı W-5; pack §8 "taslağa geri çekme"): InReview → Draft. Sıra (CT kararı;
/// <c>submit</c> ile aynı): 404 NOT_FOUND → aynı Idempotency-Key: sözleşme Draft ise tekrar (mevcut kayıt, ikinci geçiş ve
/// ikinci denetim kaydı yok), değilse 409 (yeniden gönderilmiş) → 409 INVALID_STATE (InReview değil: Draft, Active,
/// görünen Expired, Terminated) → 422 VALIDATION_FAILED (Idempotency-Key eksik / boş) → sürüm koşullu yazım (eşzamanlı
/// geri çekme / etkinleştirme / ikinci geri çekmeden yalnız biri; kaybeden 409). WorkflowInstanceId'ye dokunmaz.
/// </summary>
public sealed class WithdrawContractHandler : IRequestHandler<WithdrawContractCommand, Response<ContractDto>>
{
    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public WithdrawContractHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ContractDto>> Handle(WithdrawContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await _repository.GetByContractIdAsync(request.ContractId, cancellationToken);
        if (contract is null)
        {
            return Response<ContractDto>.Fail("NOT_FOUND", 404);
        }

        // ── Tekrar: aynı anahtar + Draft → mevcut kayıt; aynı anahtar + başka durum → tekrar değildir (409) ──
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey)
            && string.Equals(contract.WithdrawIdempotencyKey, request.IdempotencyKey, StringComparison.Ordinal))
        {
            return contract.Status == ContractStatusEnum.Draft
                ? Response<ContractDto>.Success(ContractMapping.ToDto(contract, ContractEffectiveStatus.Today(_clock)))
                : Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        // ── Durum kapısı: yalnız InReview → Draft ──
        if (contract.Status != ContractStatusEnum.InReview)
        {
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        // ── Idempotency-Key zorunlu: eksik ya da boş → 422, kayıt değişmez ──
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            return Response<ContractDto>.Fail("VALIDATION_FAILED", 422);
        }

        var expectedVersion = contract.Version;
        contract.Status = ContractStatusEnum.Draft;
        contract.WithdrawIdempotencyKey = request.IdempotencyKey;

        var ok = await _repository.UpdateAsync(contract, expectedVersion, cancellationToken);
        if (!ok)
        {
            return Response<ContractDto>.Fail("INVALID_STATE", 409);
        }

        return Response<ContractDto>.Success(ContractMapping.ToDto(contract, ContractEffectiveStatus.Today(_clock)));
    }
}
