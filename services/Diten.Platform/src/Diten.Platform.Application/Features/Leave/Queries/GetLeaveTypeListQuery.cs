using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Queries;

/// <summary>MOD-0280-FU02 — one page of the tenant's leave types, by code.</summary>
public sealed record GetLeaveTypeListQuery(int Page, int PageSize, string CorrelationId) : IRequest<Response<LeaveTypeListDto>>;
