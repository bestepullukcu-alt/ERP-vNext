using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.QueryHandlers;

public sealed class GetBusinessPartnerListHandler
    : IRequestHandler<Queries.GetBusinessPartnerListQuery, Response<BusinessPartnerListResultDto>>
{
    private readonly IBusinessPartnerRepository _repository;

    public GetBusinessPartnerListHandler(IBusinessPartnerRepository repository)
    {
        _repository = repository;
    }

    public async Task<Response<BusinessPartnerListResultDto>> Handle(
        Queries.GetBusinessPartnerListQuery request, CancellationToken cancellationToken)
    {
        // The repository is tenant-scoped, so another tenant's rows can never enter this pipeline. Filter, order and
        // page are the store's work (§4.7 indexes), never this handler's over a whole collection.
        var page = await _repository.ListAsync(
            Criteria(request), (request.Page - 1) * request.PageSize, request.PageSize, cancellationToken);
        return Response<BusinessPartnerListResultDto>.Success(new BusinessPartnerListResultDto(
            page.Items.Select(BusinessPartnerMappings.ToListItem).ToList(), page.TotalCount, request.Page, request.PageSize));
    }

    /// <summary>The list's filters and order as the store reads them — one place, shared by the page and the export.</summary>
    internal static BusinessPartnerListCriteria Criteria(Queries.GetBusinessPartnerListQuery request)
    {
        Queries.BusinessPartnerListSort.TryResolve(request.OrderBy, out var field);
        var search = Domain.Entities.BusinessPartner.Normalize(request.Search);
        return new BusinessPartnerListCriteria(
            Role: string.IsNullOrEmpty(request.Role) ? null : request.Role,
            Status: string.IsNullOrEmpty(request.Status) ? null : request.Status,
            SearchNormalized: search.Length == 0 ? null : search,
            CountryCode: string.IsNullOrEmpty(request.CountryCode) ? null : request.CountryCode,
            SortField: field,
            Descending: request.OrderDir == Queries.BusinessPartnerListSort.Descending);
    }
}
