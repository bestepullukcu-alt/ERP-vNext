using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Handlers.QueryHandlers;

/// <summary>
/// <c>getScanEvent</c> (pack §8.5, §8.14; AC-18): one event of the caller's company (another company's or tenant's → 404) with its override
/// and every failed override attempt — wrong PIN, lock set, try while locked — oldest first. No PIN, no count of tries.
/// </summary>
public sealed class GetScanEventByIdHandler : IRequestHandler<GetScanEventByIdQuery, Response<ScanEventDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetScanEventByIdHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ScanEventDto>> Handle(GetScanEventByIdQuery request, CancellationToken ct)
    {
        try
        {
            var scan = await _repository.FindScanAsync(request.ScanId, ct);
            if (scan is null) return _support.Fail<ScanEventDto>(BarcodeErrorCodes.ScanNotFound, 404);
            var scanOverride = await _repository.FindOverrideAsync(scan.Id, ct);
            var attempts = await _repository.AttemptsOfScanAsync(scan.Id, ct);
            return Response<ScanEventDto>.Success(BarcodeScanReads.Event(scan, scanOverride, attempts, single: true));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanEventDto>();
        }
    }
}
