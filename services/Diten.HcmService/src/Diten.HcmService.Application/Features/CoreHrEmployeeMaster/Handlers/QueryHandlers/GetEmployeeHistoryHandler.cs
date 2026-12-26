using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

/// <summary>The history of an employee, together with that of the requests the employments came from.</summary>
public sealed class GetEmployeeHistoryHandler(
    ITenantContext tenantContext,
    IEmployeeRepository employees,
    IEmployeeChangeHistoryRepository history,
    IUserNameClient userNames,
    IEmployeeFieldProtector protector) : IRequestHandler<GetEmployeeHistoryQuery, Response<EmployeeHistoryResponse>>
{
    public async Task<Response<EmployeeHistoryResponse>> Handle(GetEmployeeHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetTenantId(tenantContext, out var tenantId))
        {
            return EmployeeDraftHandlerHelpers.MissingTenant<EmployeeHistoryResponse>();
        }

        var detail = await employees.GetDetailAsync(tenantId, request.EmployeeId, cancellationToken);
        if (detail is null)
        {
            return Response<EmployeeHistoryResponse>.Fail(GetEmployeeHandler.EmployeeNotFound, 404);
        }

        var requests = detail.EmploymentRecords.Select(record => record.DraftSessionId).OfType<Guid>().Distinct().ToArray();
        var page = await history.ListPageAsync(tenantId, request.EmployeeId, requests, request.Start, request.Length, cancellationToken);
        return Response<EmployeeHistoryResponse>.Success(
            await EmployeeHistoryReader.ReadAsync(page, request.CanViewSensitive, protector, userNames, cancellationToken));
    }
}
