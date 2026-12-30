using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

public sealed class GetEmployeeDraftHandler : IRequestHandler<GetEmployeeDraftQuery, Response<EmployeeDraftResponse>>
{
    private readonly ITenantContext _tenantContext;
    private readonly IUserContext _userContext;
    private readonly IEmployeeDraftSessionRepository _repository;
    private readonly IEmployeeFieldProtector _protector;
    private readonly DraftResponseReader _responses;

    public GetEmployeeDraftHandler(
        ITenantContext tenantContext,
        IUserContext userContext,
        IEmployeeDraftSessionRepository repository,
        IEmployeeFieldProtector protector,
        DraftResponseReader responses)
    {
        _tenantContext = tenantContext;
        _userContext = userContext;
        _repository = repository;
        _protector = protector;
        _responses = responses;
    }

    public async Task<Response<EmployeeDraftResponse>> Handle(GetEmployeeDraftQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(_tenantContext, _userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftResponse>();
        }

        var draftSession = await _repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draftSession is null || draftSession.OwnerUserId != userId)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftResponse>();
        }

        EmployeeDraftHandlerHelpers.Reveal(draftSession, _protector);
        return Response<EmployeeDraftResponse>.Success(
            await _responses.ReadAsync(draftSession, request.CanViewSensitive, cancellationToken));
    }
}
