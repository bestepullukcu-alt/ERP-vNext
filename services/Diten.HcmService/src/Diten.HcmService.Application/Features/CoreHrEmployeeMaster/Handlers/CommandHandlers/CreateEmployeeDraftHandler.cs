using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>Opens a draft for the calling user. The same key from the same user always answers with the same draft.</summary>
public sealed class CreateEmployeeDraftHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IHcmUnitOfWork unitOfWork,
    IEmployeeDraftSessionRepository repository,
    IEmployeeChangeHistoryRepository historyRepository,
    IEmployeeFieldProtector protector)
    : IRequestHandler<CreateEmployeeDraftCommand, Response<EmployeeDraftCreateResponse>>
{
    public async Task<Response<EmployeeDraftCreateResponse>> Handle(CreateEmployeeDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftCreateResponse>();
        }

        var keyHash = IdempotencyKeyHash.Compute(request.Request.IdempotencyKey);
        try
        {
            return await unitOfWork.ExecuteAsync(
                (transaction, token) => CreateOnceAsync(transaction, request.Request, tenantId, userId, keyHash, token),
                cancellationToken);
        }
        catch (HcmWriteConflictException)
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftCreateResponse>();
        }
    }

    private async Task<Response<EmployeeDraftCreateResponse>> CreateOnceAsync(
        IHcmTransaction transaction,
        EmployeeDraftCreateRequest request,
        Guid tenantId,
        Guid userId,
        string keyHash,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetByCreateIdempotencyKeyAsync(tenantId, userId, keyHash, cancellationToken);
        if (existing is not null)
        {
            transaction.DeclareNoChange();
            return Response<EmployeeDraftCreateResponse>.Success(EmployeeDraftMapper.ToCreateResponse(existing), 200);
        }

        // The key is not added to the operation keys: an edit that arrives with the same key is another request.
        var draftSession = new EmployeeDraftSession
        {
            TenantId = tenantId,
            OwnerUserId = userId,
            CreatedBy = userId,
            UpdatedBy = userId,
            SourceContext = request.SourceContext,
            ClientReference = request.ClientReference,
            CreateIdempotencyKeyHash = keyHash
        };
        EmployeeFieldChange[] changes =
        [
            new() { Field = nameof(draftSession.RequestStatus), NewValue = draftSession.RequestStatus.ToString() }
        ];

        await repository.AddAsync(draftSession, cancellationToken);
        await historyRepository.AppendAsync(
            EmployeeDraftHistory.Row(draftSession, HcmAuditEventNames.DraftCreated, changes, userId, protector),
            cancellationToken);
        await transaction.RecordAuditAsync(draftSession.Id, cancellationToken);

        return Response<EmployeeDraftCreateResponse>.Success(EmployeeDraftMapper.ToCreateResponse(draftSession), 201);
    }
}
