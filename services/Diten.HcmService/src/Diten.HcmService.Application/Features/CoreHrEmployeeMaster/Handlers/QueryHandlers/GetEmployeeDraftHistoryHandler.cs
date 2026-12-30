using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

public sealed class GetEmployeeDraftHistoryHandler(
    ITenantContext tenantContext,
    IEmployeeDraftSessionRepository drafts,
    IEmployeeChangeHistoryRepository history,
    IUserNameClient userNames,
    IEmployeeFieldProtector protector) : IRequestHandler<GetEmployeeDraftHistoryQuery, Response<EmployeeHistoryResponse>>
{
    public async Task<Response<EmployeeHistoryResponse>> Handle(GetEmployeeDraftHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetTenantId(tenantContext, out var tenantId))
        {
            return EmployeeDraftHandlerHelpers.MissingTenant<EmployeeHistoryResponse>();
        }

        var draft = await drafts.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draft is null || draft.OwnerUserId == Guid.Empty)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeHistoryResponse>();
        }

        var page = await history.ListPageAsync(tenantId, null, [draft.Id], request.Start, request.Length, cancellationToken);
        try
        {
            return Response<EmployeeHistoryResponse>.Success(
                await EmployeeHistoryReader.ReadAsync(page, request.CanViewSensitive, protector, userNames, cancellationToken));
        }
        catch (EmployeeProtectedFieldUnreadableException exception)
        {
            throw exception.ForRequest(draft);
        }
    }
}
