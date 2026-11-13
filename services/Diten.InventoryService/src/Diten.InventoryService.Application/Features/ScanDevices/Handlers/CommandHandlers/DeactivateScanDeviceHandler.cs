using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>deactivateScanDevice</c> (pack §8.2; AC-3) — block an Active device with a reason (10..500; missing → 400
/// <c>BARCODE_REASON_REQUIRED</c>). The key is NOT cleared: a blocked device still identifies itself and its scans are written as rejected
/// <c>DEVICE_BLOCKED</c> events. The name is released for other devices. Any other state → 409.
/// </summary>
public sealed class DeactivateScanDeviceHandler : ScanDeviceCommandHandler, IRequestHandler<DeactivateScanDeviceCommand, Response<ScanDeviceResultDto>>
{
    public DeactivateScanDeviceHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public async Task<Response<ScanDeviceResultDto>> Handle(DeactivateScanDeviceCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpDeactivateScanDevice;
        if (ScanDeviceRules.Reason(request.Reason) is not { } reason) return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.ReasonRequired, 400);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("deviceId", request.DeviceId.ToString("D")), ("reason", reason));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await Repository.FindDeviceAsync(request.DeviceId, ct);
            if (stored is null) return NotFound();
            if (stored.Version != request.ExpectedVersion) return Support.Conflict<ScanDeviceResultDto>();
            if (!ScanDeviceRules.CanDeactivate(stored.Status)) return InvalidState(stored);

            var now = Support.Now();
            var copy = Copy(stored);
            copy.Status = ScanDeviceStatus.Blocked;
            copy.NameReserved = false;
            copy.BlockedReason = reason;
            copy.BlockedAt = now;
            copy.BlockedBy = Support.UserId;
            copy.UpdatedAt = now;
            copy.Version = stored.Version + 1;

            var dto = await DtoAsync(copy, now, ct);
            if (await SaveKeyedAsync(copy, stored.Version, Record(op, request.IdempotencyKey, fingerprint, dto, 200, false, false, now), ct))
                return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto { Device = dto });
            return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ScanDeviceResultDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<ScanDeviceResultDto>();
        }
    }
}
