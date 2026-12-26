using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>
/// Cancels a draft; the record stays. Checked in this order: the draft is there for this caller, the caller is not the person
/// being hired, whether this key was already applied, the status, the version. No value is decrypted, so a draft that cannot
/// be read can still be cancelled. The reason is written to the history and not to the audit record.
/// </summary>
public sealed class CancelEmployeeDraftHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IHcmUnitOfWork unitOfWork,
    IEmployeeDraftSessionRepository repository,
    IEmployeeChangeHistoryRepository historyRepository,
    IEmployeeFieldProtector protector)
    : IRequestHandler<CancelEmployeeDraftCommand, Response<EmployeeDraftCancelResponse>>
{
    public async Task<Response<EmployeeDraftCancelResponse>> Handle(CancelEmployeeDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftCancelResponse>();
        }

        var keyHash = IdempotencyKeyHash.Compute(request.Request.IdempotencyKey!);
        try
        {
            return await unitOfWork.ExecuteAsync(
                (transaction, token) => CancelOnceAsync(transaction, request, tenantId, userId, keyHash, token),
                cancellationToken);
        }
        catch (HcmWriteConflictException)
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftCancelResponse>();
        }
    }

    private async Task<Response<EmployeeDraftCancelResponse>> CancelOnceAsync(
        IHcmTransaction transaction,
        CancelEmployeeDraftCommand request,
        Guid tenantId,
        Guid userId,
        string keyHash,
        CancellationToken cancellationToken)
    {
        var draft = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        // A request written before requests had an owner is nobody's, also for who may cancel any request.
        if (draft is null || draft.OwnerUserId == Guid.Empty || (!request.AnyOwner && draft.OwnerUserId != userId))
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftCancelResponse>();
        }

        // Nobody cancels the request that hires themselves. Without an e-mail in the token that cannot be ruled out.
        var email = userContext.Email?.Trim();
        if (string.IsNullOrEmpty(email) || string.Equals(email, draft.WorkEmail?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Response<EmployeeDraftCancelResponse>.Fail("The request of the person being hired cannot be cancelled by that person.", 403);
        }

        if (draft.OperationIdempotencyKeyHashes.Contains(keyHash, StringComparer.Ordinal))
        {
            transaction.DeclareNoChange();
            return Done(draft);
        }

        if (draft.RequestStatus != EmployeeDraftRequestStatus.Draft || EmployeeDraftHandlerHelpers.IsStale(request.IfMatch, draft))
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftCancelResponse>();
        }

        var expectedVersion = draft.Version;
        var before = draft.RequestStatus;
        draft.RequestStatus = EmployeeDraftRequestStatus.Cancelled;
        draft.IsOpen = false;
        draft.Touch(keyHash, userId);
        if (!await repository.ReplaceAsync(draft, expectedVersion, cancellationToken))
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftCancelResponse>();
        }

        var row = EmployeeDraftHistory.Row(
            draft,
            HcmAuditEventNames.DraftCancelled,
            [new EmployeeFieldChange { Field = nameof(draft.RequestStatus), OldValue = before.ToString(), NewValue = draft.RequestStatus.ToString() }],
            userId,
            protector);
        row.ReasonText = request.Request.Reason!.Trim();
        await historyRepository.AppendAsync(row, cancellationToken);
        await transaction.RecordAuditAsync(draft.Id, cancellationToken);

        return Done(draft);
    }

    private static Response<EmployeeDraftCancelResponse> Done(EmployeeDraftSession draft)
        => Response<EmployeeDraftCancelResponse>.Success(
            new EmployeeDraftCancelResponse(draft.Id, draft.RequestStatus.ToString(), draft.Version, draft.ETag));
}
