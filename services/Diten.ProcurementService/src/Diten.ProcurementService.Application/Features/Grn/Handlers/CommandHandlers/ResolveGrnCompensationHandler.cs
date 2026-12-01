using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GrnPostingStateEnum = Diten.ProcurementService.Domain.Entities.GrnPostingState;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// MOD-0142-FU01 §8.2 step 5e exit (2) / O-R3-2 decision (Beste 2026-11-27): the holder of <c>procurement.grn.reverse</c>
/// marks a <c>CompensationBlocked</c> GRN "resolved manually" with a mandatory note (1–500 characters after trim) →
/// <c>ManuallyResolved</c> (terminal). No INVENTORY / TRACE call; the lines' movement and compensation fields stay.
/// The write is conditional on version + state + no live lease (r4, F-4@bdea9ecf): a record whose compensation is being
/// retried right now cannot be marked. The handler does not decide from the state it read; a write that does not apply is
/// named from one re-read — deleted → 404 (WP F-3), live lease → 409 <c>GRN_POSTING_IN_PROGRESS</c>, otherwise 409
/// <c>INVALID_STATE</c>.
/// </summary>
public sealed class ResolveGrnCompensationHandler : IRequestHandler<ResolveGrnCompensationCommand, Response<GrnResponseDto>>
{
    public const int MaxNoteLength = 500;

    private readonly IGrnRepository _repository;
    private readonly ICurrentUserContext _user;
    private readonly IUpstreamCallContext _context;
    private readonly TimeProvider _clock;

    public ResolveGrnCompensationHandler(IGrnRepository repository, ICurrentUserContext user, IUpstreamCallContext context, TimeProvider clock)
    {
        _repository = repository;
        _user = user;
        _context = context;
        _clock = clock;
    }

    public async Task<Response<GrnResponseDto>> Handle(ResolveGrnCompensationCommand request, CancellationToken cancellationToken)
    {
        var note = (request.Note ?? string.Empty).Trim();
        if (note.Length is 0 or > MaxNoteLength)
        {
            return Fail(GrnErrorCodes.ValidationFailed, 422);
        }

        var entity = await _repository.GetByGrnIdAsync(request.GrnId, cancellationToken);
        if (entity is null)
        {
            return Fail(GrnErrorCodes.NotFound, 404);
        }

        var now = GrnClock.NowMs(_clock);
        if (await _repository.ResolveCompensationAsync(entity.Id, entity.Version, now, _user.UserId.ToString("D"), note, cancellationToken))
        {
            var resolved = await _repository.GetByIdAsync(entity.Id, cancellationToken);
            return Response<GrnResponseDto>.Success(GrnMapping.ToDto(resolved ?? entity));
        }

        var again = await _repository.GetByIdIncludingDeletedAsync(entity.Id, cancellationToken);
        if (again is null || again.IsDeleted)
        {
            return Fail(GrnErrorCodes.NotFound, 404);
        }

        if (again.HasLiveClaim(_clock.GetUtcNow()))
        {
            return Fail(GrnErrorCodes.PostingInProgress, 409);
        }

        return again.EffectivePostingState() == GrnPostingStateEnum.CompensationBlocked
            ? Fail(GrnErrorCodes.PostingInProgress, 409)
            : Fail(GrnErrorCodes.InvalidState, 409);
    }

    private Response<GrnResponseDto> Fail(string code, int status) => GrnFailure.Of<GrnResponseDto>(code, status, _context.Language);
}
