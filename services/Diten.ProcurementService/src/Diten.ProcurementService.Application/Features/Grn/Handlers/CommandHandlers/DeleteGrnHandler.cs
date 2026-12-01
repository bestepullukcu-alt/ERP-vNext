using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GoodsReceiptEntity = Diten.ProcurementService.Domain.Entities.GoodsReceipt;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// Soft delete of one GRN (ASSUMPTION-GRN-03). MOD-0142-FU01 WP F-1: the delete is ONE conditional write — tenant filter +
/// id + the version that was read + a deletable state (<c>NotStarted</c> / <c>Compensated</c> Draft, or a pre-FU01 Draft) +
/// lease empty or expired. The handler does not decide from the state it read: when the write does not apply the record is
/// re-read ONCE (soft-deleted ones included) and the refusal is named from what is there now. Cross-tenant/LE → 404.
/// </summary>
public sealed class DeleteGrnHandler : IRequestHandler<DeleteGrnCommand, Response<bool>>
{
    private readonly IGrnRepository _repository;
    private readonly IUpstreamCallContext _context;
    private readonly TimeProvider _clock;

    public DeleteGrnHandler(IGrnRepository repository, IUpstreamCallContext context, TimeProvider clock)
    {
        _repository = repository;
        _context = context;
        _clock = clock;
    }

    public async Task<Response<bool>> Handle(DeleteGrnCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByGrnIdAsync(request.GrnId, cancellationToken);
        if (entity is null)
        {
            return Response<bool>.Fail(GrnErrorCodes.NotFound, 404);
        }

        var now = _clock.GetUtcNow();
        if (await _repository.DeleteConditionalAsync(entity.Id, entity.Version, now, cancellationToken))
        {
            return Response<bool>.Success(true);
        }

        var again = await _repository.GetByIdIncludingDeletedAsync(entity.Id, cancellationToken);
        var (code, status) = GrnDeleteRefusal.Classify(again, now);
        return GrnFailure.Of<bool>(code, status, _context.Language);
    }
}

/// <summary>
/// WP F-1 — why a conditional delete did not apply, read from the record as it is NOW, in this order: deleted → 404
/// <c>NOT_FOUND</c>; a live lease → 409 <c>GRN_POSTING_IN_PROGRESS</c>; a state that cannot be deleted → 409
/// <c>INVALID_STATE</c>; only the version moved (someone worked on the record) → 409 <c>GRN_POSTING_IN_PROGRESS</c>.
/// </summary>
internal static class GrnDeleteRefusal
{
    public static (string Code, int Status) Classify(GoodsReceiptEntity? current, DateTimeOffset now)
    {
        if (current is null || current.IsDeleted)
        {
            return (GrnErrorCodes.NotFound, 404);
        }

        if (current.HasLiveClaim(now))
        {
            return (GrnErrorCodes.PostingInProgress, 409);
        }

        return current.IsDeletableState()
            ? (GrnErrorCodes.PostingInProgress, 409)
            : (GrnErrorCodes.InvalidState, 409);
    }
}
