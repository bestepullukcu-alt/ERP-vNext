using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Leave.Queries;
using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.QueryHandlers;

/// <summary>MOD-0280-FU02 — one leave type. Unknown, another tenant's and (for a caller who does not manage the catalogue)
/// inactive are the same 404.</summary>
public sealed class GetLeaveTypeByIdHandler : IRequestHandler<GetLeaveTypeByIdQuery, Response<LeaveTypeDto>>
{
    private readonly ILeaveTypeRepository _types;
    private readonly IActorPermissionContext _permissions;

    public GetLeaveTypeByIdHandler(ILeaveTypeRepository types, IActorPermissionContext permissions)
    {
        _types = types;
        _permissions = permissions;
    }

    public async Task<Response<LeaveTypeDto>> Handle(GetLeaveTypeByIdQuery request, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(request.Id, ct);
        return type is null || (!type.IsActive && !_permissions.Has(LeavePermissions.TypesManage))
            ? LeaveTypeResponses.NotFound(request.CorrelationId)
            : Response<LeaveTypeDto>.Success(LeaveTypeRules.ToDto(type), correlationId: request.CorrelationId);
    }
}
