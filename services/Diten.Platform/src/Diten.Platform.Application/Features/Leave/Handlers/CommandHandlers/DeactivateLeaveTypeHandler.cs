using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Services;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.CommandHandlers;

/// <summary>MOD-0280-FU02 — takes a type out of use.</summary>
public sealed class DeactivateLeaveTypeHandler : IRequestHandler<DeactivateLeaveTypeCommand, Response<LeaveTypeDto>>
{
    private readonly LeaveTypeActivation _activation;

    public DeactivateLeaveTypeHandler(LeaveTypeActivation activation) => _activation = activation;

    public Task<Response<LeaveTypeDto>> Handle(DeactivateLeaveTypeCommand request, CancellationToken ct)
        => _activation.SetActiveAsync(
            request.Id, request.Request.ExpectedVersion, active: false, request.Audit, LeaveEvents.TypeDeactivated, request.CorrelationId, ct);
}
