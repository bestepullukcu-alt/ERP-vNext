using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

/// <summary>Checks the draft of its owner as it is saved. Nothing is written and no audit row is made.</summary>
public sealed class CheckEmployeeDraftHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IEmployeeDraftSessionRepository repository,
    IEmployeeFieldProtector protector,
    DraftChecker checker)
    : IRequestHandler<CheckEmployeeDraftQuery, Response<EmployeeDraftCheckResponse>>
{
    public async Task<Response<EmployeeDraftCheckResponse>> Handle(CheckEmployeeDraftQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftCheckResponse>();
        }

        var draft = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draft is null || draft.OwnerUserId != userId)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftCheckResponse>();
        }

        EmployeeDraftHandlerHelpers.Reveal(draft, protector);
        return Response<EmployeeDraftCheckResponse>.Success(await checker.CheckAsync(draft, request.CanViewSensitive, cancellationToken));
    }
}
