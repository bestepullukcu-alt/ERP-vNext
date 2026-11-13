using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.QueryHandlers;

/// <summary>
/// <c>listScanDevices</c> (pack §8.2, §8.14 Device Health; AC-2, AC-21): the company's devices by number, each with its health computed NOW
/// from the company's thresholds — nothing of the health is stored. No key hash and no pairing-code hash is on the wire.
/// </summary>
public sealed class GetScanDeviceListHandler : IRequestHandler<GetScanDeviceListQuery, Response<ScanDevicePageDto>>
{
    private readonly IBarcodeRepository _repository;
    private readonly BarcodeSupport _support;

    public GetScanDeviceListHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        _repository = repository;
        _support = support;
    }

    public async Task<Response<ScanDevicePageDto>> Handle(GetScanDeviceListQuery request, CancellationToken ct)
    {
        if (BarcodePaging.Parse(request.Page, request.PageSize) is not var (page, pageSize))
            return _support.Invalid<ScanDevicePageDto>("page / pageSize are not valid.");

        var statuses = new List<ScanDeviceStatus>();
        foreach (var raw in request.Status)
        {
            if (!Enum.TryParse<ScanDeviceStatus>(raw, false, out var status) || raw != status.ToString())
                return _support.Invalid<ScanDevicePageDto>("status is not a device status.");
            statuses.Add(status);
        }

        var types = new List<ScanDeviceType>();
        foreach (var raw in request.DeviceType)
        {
            if (!Enum.TryParse<ScanDeviceType>(raw, false, out var type) || raw != type.ToString())
                return _support.Invalid<ScanDevicePageDto>("deviceType is not a device type.");
            types.Add(type);
        }

        Guid? warehouseId = null;
        if (request.WarehouseId is not null)
        {
            if (!BarcodeSupport.TryParseId(request.WarehouseId, out var parsed)) return _support.Invalid<ScanDevicePageDto>("warehouseId must be a canonical UUID.");
            warehouseId = parsed;
        }

        try
        {
            var now = _support.Now();
            var settings = await _repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults();
            var found = await _repository.ListDevicesAsync(new ScanDeviceQuery(statuses, types, warehouseId, BarcodeSupport.Trimmed(request.Search), page, pageSize), ct);
            var locks = await _repository.LastLockSetAsync(found.Items.Select(d => d.Id).ToList(), now - TimeSpan.FromHours(settings.SilentDeviceHours), ct);
            var items = found.Items.Select(d => ScanDeviceReads.Dto(d, settings, locks.TryGetValue(d.Id, out var at) ? at : null, now)).ToList();
            return Response<ScanDevicePageDto>.Success(new ScanDevicePageDto(items, found.Total, page, pageSize));
        }
        catch (BarcodeStoreUnavailableException)
        {
            return _support.Unavailable<ScanDevicePageDto>();
        }
    }
}
