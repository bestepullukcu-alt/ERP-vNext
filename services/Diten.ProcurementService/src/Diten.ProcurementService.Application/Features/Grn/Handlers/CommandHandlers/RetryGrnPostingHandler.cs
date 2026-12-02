using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// MOD-0142-FU01 §8.2 step 2c (r4, F-3@bdea9ecf) — <c>POST /api/grn/{grnId}/posting/retry</c>: a half-way Draft
/// (<c>Uncertain</c>, <c>InProgress</c>, <c>CompensationPending</c>, <c>CompensationBlocked</c>) is continued with the RECORD's
/// own key, body and dates — no request body, no fingerprint check (any holder of <c>procurement.grn.create</c> in the same
/// company may retry; the upstream calls go with that caller's token and are the same requests the form would send, so
/// INVENTORY / TRACE replay). The record is found by its public id under tenant + LE + not deleted (otherwise 404); lease,
/// lease renewal, attempt limit, LOCATION check and error mapping are the service's — the same as the key path.
/// </summary>
public sealed class RetryGrnPostingHandler : IRequestHandler<RetryGrnPostingCommand, Response<GrnResponseDto>>
{
    private readonly IGrnRepository _repository;
    private readonly GrnInventoryPostingService _posting;
    private readonly IUpstreamCallContext _context;

    public RetryGrnPostingHandler(IGrnRepository repository, GrnInventoryPostingService posting, IUpstreamCallContext context)
    {
        _repository = repository;
        _posting = posting;
        _context = context;
    }

    public async Task<Response<GrnResponseDto>> Handle(RetryGrnPostingCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByGrnIdAsync(request.GrnId, cancellationToken);
        if (entity is null)
        {
            return GrnFailure.Of<GrnResponseDto>(GrnErrorCodes.NotFound, 404, _context.Language);
        }

        return await _posting.ResumeAsync(entity, GrnPostingOrigin.Retry, cancellationToken);
    }
}
