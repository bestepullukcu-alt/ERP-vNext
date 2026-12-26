using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Services;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.CommandHandlers;

/// <summary>MOD-0280-FU02 — makes a type selectable again.</summary>
public sealed class ActivateLeaveTypeHandler : IRequestHandler<ActivateLeaveTypeCommand, Response<LeaveTypeDto>>
{
    private readonly LeaveTypeActivation _activation;

    public ActivateLeaveTypeHandler(LeaveTypeActivation activation) => _activation = activation;

    public Task<Response<LeaveTypeDto>> Handle(ActivateLeaveTypeCommand request, CancellationToken ct)
        => _activation.SetActiveAsync(
            request.Id, request.Request.ExpectedVersion, active: true, request.Audit, LeaveEvents.TypeActivated, request.CorrelationId, ct);
}
