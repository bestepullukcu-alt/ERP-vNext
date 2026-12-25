using Diten.HcmService.Application.Common.Models;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;

public sealed record GetEmployeeDraftSummaryQuery(Guid DraftSessionId, bool CanViewSensitive)
    : IRequest<Response<EmployeeDraftSummaryResponse>>;
