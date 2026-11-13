using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>updateScanDevice</c> (pack §4.1, §12; AC-9, AC-20, AC-27): name, warehouse and note — the whole editable form. The key answers first
/// (a successful edit's replay with its now-stale If-Match is the first answer, not a 409); then existence (404), If-Match (409), the
/// warehouse and the name; the write is a compare-and-set on the version together with the idempotency record. The heartbeat members are not
/// written here and a heartbeat never raises the version — an edit after a heartbeat with the version read before it succeeds.
/// </summary>
public sealed class UpdateScanDeviceHandler : ScanDeviceCommandHandler, IRequestHandler<UpdateScanDeviceCommand, Response<ScanDeviceResultDto>>
{
    private readonly BarcodeChecks _checks;

    public UpdateScanDeviceHandler(IBarcodeRepository repository, BarcodeSupport support, BarcodeChecks checks) : base(repository, support) => _checks = checks;

    public async Task<Response<ScanDeviceResultDto>> Handle(UpdateScanDeviceCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpUpdateScanDevice;
        var name = ScanDeviceRules.Name(request.Device.Name)!;
        ScanDeviceRules.Note(request.Device.Note, out var note);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("deviceId", request.DeviceId.ToString("D")), ("name", name),
            ("warehouseId", request.Device.WarehouseId?.ToString("D")), ("note", note));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await Repository.FindDeviceAsync(request.DeviceId, ct);
            if (stored is null) return NotFound();
            if (stored.Version != request.ExpectedVersion) return Support.Conflict<ScanDeviceResultDto>();

            string? warehouseCode = null;
            if (request.Device.WarehouseId is { } warehouseId)
            {
                var (warehouse, warehouseRefusal) = await _checks.WarehouseAsync<ScanDeviceResultDto>(warehouseId, ct);
                if (warehouseRefusal is not null) return warehouseRefusal;
                warehouseCode = warehouse!.Code;
            }

            if (stored.NameReserved && await Repository.DeviceNameTakenAsync(name, stored.Id, ct))
                return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409);

            var now = Support.Now();
            var copy = Copy(stored);
            copy.Name = name;
            copy.WarehouseId = request.Device.WarehouseId;
            copy.WarehouseCode = warehouseCode;
            copy.Note = note;
            copy.UpdatedAt = now;
            copy.Version = stored.Version + 1;

            var dto = await DtoAsync(copy, now, ct);
            bool written;
            try
            {
                written = await SaveKeyedAsync(copy, stored.Version, Record(op, request.IdempotencyKey, fingerprint, dto, 200, false, false, now), ct);
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.DeviceName)
            {
                return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409);
            }

            if (written) return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto { Device = dto });
            return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ScanDeviceResultDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<ScanDeviceResultDto>();
        }
    }
}
