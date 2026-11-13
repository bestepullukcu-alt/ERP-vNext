using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.CommandHandlers;

public sealed class ActivateBusinessPartnerHandler : IRequestHandler<Commands.ActivateBusinessPartnerCommand, Response<NoContent>>
{
    private readonly IBusinessPartnerRepository _repository;

    public ActivateBusinessPartnerHandler(IBusinessPartnerRepository repository)
    {
        _repository = repository;
    }

    public Task<Response<NoContent>> Handle(Commands.ActivateBusinessPartnerCommand request, CancellationToken cancellationToken)
        => BusinessPartnerStatusChange.RunAsync(
            _repository, request.BusinessPartnerId, request.Request, request.Actor, request.CorrelationId, request.AuditDetails,
            from: BusinessPartnerStatus.Inactive, to: BusinessPartnerStatus.Active,
            eventType: BusinessPartnerHistoryEntry.EventActivated,
            alreadyThere: BusinessPartnerErrorCodes.AlreadyActive, cancellationToken);
}
