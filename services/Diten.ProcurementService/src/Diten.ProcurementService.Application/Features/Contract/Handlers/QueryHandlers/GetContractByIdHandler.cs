using Diten.ProcurementService.Application.Features.Contract.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Handlers.QueryHandlers;

/// <summary>getContract (contract GET /api/contracts/{contractId}). Cross-tenant/LE → repository null → 404 NOT_FOUND
/// (sızıntı yok). MOD-0144 DL-6 (W-4): status görünen durumdur (Expired okuma anında türetilir).</summary>
public sealed class GetContractByIdHandler : IRequestHandler<GetContractByIdQuery, Response<ContractDto>>
{
    private readonly IContractingRepository _repository;
    private readonly TimeProvider _clock;

    public GetContractByIdHandler(IContractingRepository repository, TimeProvider? clock = null)
    {
        _repository = repository;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<ContractDto>> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByContractIdAsync(request.ContractId, cancellationToken);
        if (entity is null)
        {
            return Response<ContractDto>.Fail("NOT_FOUND", 404);
        }

        return Response<ContractDto>.Success(ContractMapping.ToDto(entity, ContractEffectiveStatus.Today(_clock)));
    }
}
