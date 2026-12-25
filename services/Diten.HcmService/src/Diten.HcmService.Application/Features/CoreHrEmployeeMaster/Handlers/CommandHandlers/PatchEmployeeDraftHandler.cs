using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>
/// Changes the fields that were sent. Checked in this order: the owner, whether this key was already applied, the version. A
/// request whose answer was lost is therefore repeated with its old version and still succeeds.
/// </summary>
public sealed class PatchEmployeeDraftHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IHcmUnitOfWork unitOfWork,
    IEmployeeDraftSessionRepository repository,
    IEmployeeChangeHistoryRepository historyRepository,
    IEmployeeFieldProtector protector)
    : IRequestHandler<PatchEmployeeDraftCommand, Response<EmployeeDraftResponse>>
{
    public async Task<Response<EmployeeDraftResponse>> Handle(PatchEmployeeDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftResponse>();
        }

        var keyHash = IdempotencyKeyHash.Compute(request.Request.IdempotencyKey);
        try
        {
            return await unitOfWork.ExecuteAsync(
                (transaction, token) => PatchOnceAsync(transaction, request, tenantId, userId, keyHash, token),
                cancellationToken);
        }
        catch (HcmWriteConflictException)
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftResponse>();
        }
    }

    private async Task<Response<EmployeeDraftResponse>> PatchOnceAsync(
        IHcmTransaction transaction,
        PatchEmployeeDraftCommand request,
        Guid tenantId,
        Guid userId,
        string keyHash,
        CancellationToken cancellationToken)
    {
        var draftSession = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draftSession is null || draftSession.OwnerUserId != userId)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftResponse>();
        }

        EmployeeDraftHandlerHelpers.Reveal(draftSession, protector);
        if (draftSession.OperationIdempotencyKeyHashes.Contains(keyHash, StringComparer.Ordinal))
        {
            transaction.DeclareNoChange();
            return Response<EmployeeDraftResponse>.Success(EmployeeDraftMapper.ToDraftResponse(draftSession));
        }

        if (EmployeeDraftHandlerHelpers.IsStale(request.IfMatch, draftSession))
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftResponse>();
        }

        var expectedVersion = draftSession.Version;
        var changes = EmployeeDraftChanges.Apply(draftSession, request.Request, protector);
        if (changes.Count == 0)
        {
            transaction.DeclareNoChange();
            return Response<EmployeeDraftResponse>.Success(EmployeeDraftMapper.ToDraftResponse(draftSession));
        }

        draftSession.Touch(keyHash, userId);
        if (!await repository.ReplaceAsync(draftSession, expectedVersion, cancellationToken))
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftResponse>();
        }

        await historyRepository.AppendAsync(
            EmployeeDraftHistory.Row(draftSession, HcmAuditEventNames.DraftUpdated, changes, userId, protector),
            cancellationToken);
        await transaction.RecordAuditAsync(draftSession.Id, cancellationToken);

        return Response<EmployeeDraftResponse>.Success(EmployeeDraftMapper.ToDraftResponse(draftSession));
    }
}
