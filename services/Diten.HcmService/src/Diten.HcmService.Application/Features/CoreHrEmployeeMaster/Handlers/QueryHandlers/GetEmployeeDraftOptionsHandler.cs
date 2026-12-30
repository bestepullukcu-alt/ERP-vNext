using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

/// <summary>The units and free positions the owner of a draft may choose from. Nothing is written.</summary>
public sealed class GetEmployeeDraftOptionsHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IEmployeeDraftSessionRepository repository,
    DraftPlacementReader placement)
    : IRequestHandler<GetEmployeeDraftOptionsQuery, Response<EmployeeDraftOptionsResponse>>
{
    public async Task<Response<EmployeeDraftOptionsResponse>> Handle(GetEmployeeDraftOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftOptionsResponse>();
        }

        var draft = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draft is null || draft.OwnerUserId != userId)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftOptionsResponse>();
        }

        return Response<EmployeeDraftOptionsResponse>.Success(await placement.OptionsAsync(draft, cancellationToken));
    }
}
