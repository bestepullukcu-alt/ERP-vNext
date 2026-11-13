using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeSettings.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Handlers.QueryHandlers;

/// <summary><c>getBarcodeSettings</c> (pack §4.4): the caller's company's setting; none written yet → the defaults with <c>version: 0</c>.</summary>
public sealed class GetBarcodeSettingsHandler : IRequestHandler<GetBarcodeSettingsQuery, Response<BarcodeSettingsDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetBarcodeSettingsHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<BarcodeSettingsDto>> Handle(GetBarcodeSettingsQuery request, CancellationToken ct)
    {
        try
        {
            return Response<BarcodeSettingsDto>.Success(BarcodeSettingsReads.Dto(await _repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults()));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<BarcodeSettingsDto>();
        }
    }
}
