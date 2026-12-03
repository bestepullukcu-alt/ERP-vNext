using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.QueryHandlers;

/// <summary><c>listLabelTemplates</c> (pack §4.6, §8.14): the company's templates by kind and name; filters kind, status, name search.</summary>
public sealed class GetLabelTemplateListHandler : IRequestHandler<GetLabelTemplateListQuery, Response<LabelTemplatePageDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetLabelTemplateListHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<LabelTemplatePageDto>> Handle(GetLabelTemplateListQuery request, CancellationToken ct)
    {
        if (BarcodePaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<LabelTemplatePageDto>("page / pageSize are not valid.");

        var types = new List<LabelType>();
        foreach (var raw in request.LabelType)
        {
            if (!Enum.TryParse<LabelType>(raw, false, out var type) || raw != type.ToString())
                return _support.Invalid<LabelTemplatePageDto>("labelType is not a label type.");
            types.Add(type);
        }

        var statuses = new List<LabelTemplateStatus>();
        foreach (var raw in request.Status)
        {
            if (!Enum.TryParse<LabelTemplateStatus>(raw, false, out var status) || raw != status.ToString())
                return _support.Invalid<LabelTemplatePageDto>("status is not a template status.");
            statuses.Add(status);
        }

        try
        {
            var query = new LabelTemplateQuery(types, statuses, BarcodeSupport.Trimmed(request.Search), page, pageSize);
            var found = await _repository.ListLabelTemplatesAsync(query, ct);
            var items = found.Items.Select(LabelTemplateReads.Dto).ToList();
            return Response<LabelTemplatePageDto>.Success(new LabelTemplatePageDto(items, found.Total, page, pageSize));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelTemplatePageDto>();
        }
    }
}
