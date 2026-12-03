using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelTemplates.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Handlers.QueryHandlers;

/// <summary><c>getLabelTemplate</c> (pack §4.6): one template of the caller's company; another company's or tenant's → 404.</summary>
public sealed class GetLabelTemplateByIdHandler : IRequestHandler<GetLabelTemplateByIdQuery, Response<LabelTemplateDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetLabelTemplateByIdHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<LabelTemplateDto>> Handle(GetLabelTemplateByIdQuery request, CancellationToken ct)
    {
        try
        {
            var template = await _repository.FindLabelTemplateAsync(request.TemplateId, ct);
            return template is null
                ? _support.Fail<LabelTemplateDto>(BarcodeErrorCodes.LabelTemplateNotFound, 404)
                : Response<LabelTemplateDto>.Success(LabelTemplateReads.Dto(template));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<LabelTemplateDto>();
        }
    }
}
