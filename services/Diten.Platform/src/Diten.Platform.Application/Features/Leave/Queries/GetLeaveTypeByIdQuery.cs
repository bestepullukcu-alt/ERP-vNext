using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Queries;

/// <summary>MOD-0280-FU02 — one leave type.</summary>
public sealed record GetLeaveTypeByIdQuery(Guid Id, string CorrelationId) : IRequest<Response<LeaveTypeDto>>;
