using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Queries;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.QueryHandlers;

/// <summary>
/// <c>getScanDevice</c> (pack §8.2, §8.5, §8.14): one device of the caller's company (another company's or tenant's → 404), its health at
/// read time and its latest override attempts (the "PIN lock" trail, r4 F-5).
/// </summary>
public sealed class GetScanDeviceByIdHandler : IRequestHandler<GetScanDeviceByIdQuery, Response<ScanDeviceDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetScanDeviceByIdHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ScanDeviceDto>> Handle(GetScanDeviceByIdQuery request, CancellationToken ct)
    {
        try
        {
            var device = await _repository.FindDeviceAsync(request.DeviceId, ct);
            if (device is null) return _support.Fail<ScanDeviceDto>(BarcodeErrorCodes.DeviceNotFound, 404);
            var now = _support.Now();
            var settings = await _repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults();
            var locks = await _repository.LastLockSetAsync([device.Id], now - TimeSpan.FromHours(settings.SilentDeviceHours), ct);
            var attempts = await _repository.AttemptsOfDeviceAsync(device.Id, BarcodeContract.DeviceAttemptCount, ct);
            return Response<ScanDeviceDto>.Success(ScanDeviceReads.Dto(device, settings, locks.TryGetValue(device.Id, out var at) ? at : null, now, attempts));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanDeviceDto>();
        }
    }
}
