using Diten.MdmService.Application.Features.BusinessPartner.Validators;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Handlers.QueryHandlers;

public sealed class GetBusinessPartnerExportHandler
    : IRequestHandler<Queries.GetBusinessPartnerExportQuery, Response<BusinessPartnerListResultDto>>
{
    private static readonly GetBusinessPartnerListValidator FilterRules = new();

    private readonly IBusinessPartnerRepository _repository;

    public GetBusinessPartnerExportHandler(IBusinessPartnerRepository repository)
    {
        _repository = repository;
    }

    /// <summary>
    /// Every matching row in the reader's order, cut at cap + 1. TotalCount is the full match count, so the caller
    /// refuses an export larger than the cap without writing a partial file. The rows are LIST items: the export can
    /// only ever carry what the list carries (no contact, no address line, no clear tax number — WP F-3).
    /// </summary>
    public async Task<Response<BusinessPartnerListResultDto>> Handle(
        Queries.GetBusinessPartnerExportQuery request, CancellationToken cancellationToken)
    {
        // The same rules as the list (the export has no page of its own).
        var filter = request.Filter with { Page = 1, PageSize = Queries.GetBusinessPartnerListQuery.DefaultPageSize };
        var failures = FilterRules.Validate(filter).Errors.Select(x => x.ErrorMessage).ToList();
        if (failures.Count > 0)
        {
            return Response<BusinessPartnerListResultDto>.Fail(failures, 400);
        }

        var page = await _repository.ListAsync(
            GetBusinessPartnerListHandler.Criteria(filter), 0, request.RowCap + 1, cancellationToken);
        return Response<BusinessPartnerListResultDto>.Success(new BusinessPartnerListResultDto(
            page.Items.Select(BusinessPartnerMappings.ToListItem).ToList(), page.TotalCount, 1, request.RowCap));
    }
}
