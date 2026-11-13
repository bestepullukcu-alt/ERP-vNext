using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.QueryHandlers;

public sealed class GetBusinessPartnerHistoryHandler
    : IRequestHandler<Queries.GetBusinessPartnerHistoryQuery, Response<IReadOnlyList<BusinessPartnerHistoryItemDto>>>
{
    private readonly IBusinessPartnerRepository _repository;
    private readonly IBusinessPartnerHistoryRepository _history;

    public GetBusinessPartnerHistoryHandler(IBusinessPartnerRepository repository, IBusinessPartnerHistoryRepository history)
    {
        _repository = repository;
        _history = history;
    }

    public async Task<Response<IReadOnlyList<BusinessPartnerHistoryItemDto>>> Handle(
        Queries.GetBusinessPartnerHistoryQuery request, CancellationToken cancellationToken)
    {
        // The trail is read through its partner: another tenant's partner is 404 here as everywhere (AC-9).
        if (await _repository.GetByIdAsync(request.BusinessPartnerId, cancellationToken) is null)
        {
            return BusinessPartnerRefusal.Fail<IReadOnlyList<BusinessPartnerHistoryItemDto>>(BusinessPartnerErrorCodes.NotFound);
        }

        var entries = await _history.GetByBusinessPartnerAsync(request.BusinessPartnerId, cancellationToken);
        return Response<IReadOnlyList<BusinessPartnerHistoryItemDto>>.Success(
            entries.Select(BusinessPartnerMappings.ToHistoryItem).ToList());
    }
}
