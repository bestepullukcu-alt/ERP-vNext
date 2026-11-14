using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyPartners.Queries;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Handlers.QueryHandlers;

/// <summary>
/// <c>getThirdPartyPartner</c> (pack §4.1, §8.14; AC-2, AC-5): one partner link of the company (another tenant's or company's → 404). The
/// business partner's display name is read from MDM for this answer only; when MDM cannot be read the code is shown and
/// <c>masterData = Unavailable</c>.
/// </summary>
public sealed class GetThirdPartyPartnerByIdHandler : IRequestHandler<GetThirdPartyPartnerByIdQuery, Response<ThirdPartyPartnerDto>>
{
    private readonly IThirdPartyRepository _repository;
    private readonly ThirdPartySupport _support;
    private readonly ThirdPartyChecks _checks;

    public GetThirdPartyPartnerByIdHandler(IThirdPartyRepository repository, ThirdPartySupport support, ThirdPartyChecks checks)
    {
        _repository = repository;
        _support = support;
        _checks = checks;
    }

    public async Task<Response<ThirdPartyPartnerDto>> Handle(GetThirdPartyPartnerByIdQuery request, CancellationToken ct)
    {
        try
        {
            var partner = await _repository.FindPartnerAsync(request.PartnerId, ct);
            if (partner is null) return _support.NotFound<ThirdPartyPartnerDto>();

            var warehouses = await _checks.WarehouseViewsAsync(partner.WarehouseIds, ct);
            var master = await _checks.MasterForDisplayAsync(partner.BusinessPartnerId, ct);
            return Response<ThirdPartyPartnerDto>.Success(ThirdPartyPartnerReads.Dto(partner, warehouses, master?.DisplayName,
                master is null ? ThirdPartyContract.MasterDataUnavailable : ThirdPartyContract.MasterDataAvailable));
        }
        catch (ThirdPartyStoreUnavailableException)
        {
            return _support.Unavailable<ThirdPartyPartnerDto>();
        }
    }
}
