using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Leave.Queries;
using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.QueryHandlers;

/// <summary>MOD-0280-FU02 — the tenant's leave types by code. Inactive ones only for a caller who also manages the
/// catalogue.</summary>
public sealed class GetLeaveTypeListHandler : IRequestHandler<GetLeaveTypeListQuery, Response<LeaveTypeListDto>>
{
    private readonly ILeaveTypeRepository _types;
    private readonly IActorPermissionContext _permissions;

    public GetLeaveTypeListHandler(ILeaveTypeRepository types, IActorPermissionContext permissions)
    {
        _types = types;
        _permissions = permissions;
    }

    public async Task<Response<LeaveTypeListDto>> Handle(GetLeaveTypeListQuery request, CancellationToken ct)
    {
        // The upper bound keeps the number of skipped rows inside an int.
        var page = Math.Clamp(request.Page, 1, int.MaxValue / LeaveLimits.MaxPageSize);
        var pageSize = request.PageSize <= 0
            ? LeaveLimits.DefaultPageSize
            : Math.Min(request.PageSize, LeaveLimits.MaxPageSize);
        var includeInactive = _permissions.Has(LeavePermissions.TypesManage);

        var types = await _types.ListAsync(includeInactive, page, pageSize, ct);
        var total = await _types.CountAsync(includeInactive, ct);
        return Response<LeaveTypeListDto>.Success(
            new LeaveTypeListDto(types.Select(LeaveTypeRules.ToDto).ToList(), page, pageSize, total),
            correlationId: request.CorrelationId);
    }
}
