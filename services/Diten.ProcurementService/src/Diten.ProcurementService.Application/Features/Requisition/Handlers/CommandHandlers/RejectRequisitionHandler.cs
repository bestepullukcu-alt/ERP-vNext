using Diten.ProcurementService.Application.Features.Requisition.Commands;
using Diten.ProcurementService.Application.Interfaces;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using RequisitionStatusEnum = Diten.ProcurementService.Domain.Entities.RequisitionStatus;

namespace Diten.ProcurementService.Application.Features.Requisition.Handlers.CommandHandlers;

/// <summary>rejectRequisition (MOD-0141 DL-7): <c>Submitted → Rejected</c>, reason required — the rules and their order are <see cref="RequisitionDecision"/>.</summary>
public sealed class RejectRequisitionHandler : IRequestHandler<RejectRequisitionCommand, Response<RequisitionDto>>
{
    private readonly IRequisitionRepository _repository;
    private readonly ICurrentUserContext _user;

    public RejectRequisitionHandler(IRequisitionRepository repository, ICurrentUserContext user)
    {
        _repository = repository;
        _user = user;
    }

    public Task<Response<RequisitionDto>> Handle(RejectRequisitionCommand request, CancellationToken cancellationToken)
        => RequisitionDecision.DecideAsync(_repository, _user, request.RequisitionId, request.IdempotencyKey, request.Reason,
            RequisitionStatusEnum.Rejected, cancellationToken);
}
