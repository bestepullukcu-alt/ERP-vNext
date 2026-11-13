using Diten.MdmService.Application.Contracts.ReferenceData;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.QueryHandlers;

public sealed class GetBusinessPartnerByIdHandler
    : IRequestHandler<Queries.GetBusinessPartnerByIdQuery, Response<BusinessPartnerDetailDto>>
{
    /// <summary>Q-4 — who may see the tax number in the clear on the single read.</summary>
    public const string RevealTaxNumberPermission = "mdm.business-partners.update";

    private readonly IBusinessPartnerRepository _repository;
    private readonly IMdmPermissionContext _permissions;

    public GetBusinessPartnerByIdHandler(IBusinessPartnerRepository repository, IMdmPermissionContext permissions)
    {
        _repository = repository;
        _permissions = permissions;
    }

    public async Task<Response<BusinessPartnerDetailDto>> Handle(
        Queries.GetBusinessPartnerByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(request.BusinessPartnerId, cancellationToken);
        if (entity is null)
        {
            return BusinessPartnerRefusal.Fail<BusinessPartnerDetailDto>(BusinessPartnerErrorCodes.NotFound);
        }

        // Masked unless the caller may edit the partner (§4.6 item 5). The list never reveals it, to anyone.
        return Response<BusinessPartnerDetailDto>.Success(
            BusinessPartnerMappings.ToDetail(entity, revealTaxNumber: _permissions.Has(RevealTaxNumberPermission)));
    }
}
