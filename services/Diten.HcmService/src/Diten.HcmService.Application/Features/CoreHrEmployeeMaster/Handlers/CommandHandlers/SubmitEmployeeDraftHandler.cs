using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>Submitting is not open yet: every request is refused with a fixed code, and no draft is read or changed.</summary>
public sealed class SubmitEmployeeDraftHandler(ITenantContext tenantContext, IUserContext userContext)
    : IRequestHandler<SubmitEmployeeDraftCommand, Response<DraftSubmitResponse>>
{
    public Task<Response<DraftSubmitResponse>> Handle(SubmitEmployeeDraftCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out _, out _)
            ? Response<DraftSubmitResponse>.Fail(HcmResponseCodes.SubmitNotEnabled, 409)
            : EmployeeDraftHandlerHelpers.MissingCaller<DraftSubmitResponse>());
    }
}
