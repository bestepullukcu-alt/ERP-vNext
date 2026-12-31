using Diten.HcmService.Application.Common.Models;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;

public sealed record GetEmployeeHistoryQuery(Guid EmployeeId, int Start, int Length, bool CanViewSensitive)
    : IRequest<Response<EmployeeHistoryResponse>>;
