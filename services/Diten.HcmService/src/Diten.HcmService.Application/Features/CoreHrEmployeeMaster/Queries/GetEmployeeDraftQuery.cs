using Diten.HcmService.Application.Common.Models;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;

public sealed record GetEmployeeDraftQuery(Guid DraftSessionId, bool CanViewSensitive = false) : IRequest<Response<EmployeeDraftResponse>>;
