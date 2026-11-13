using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>activateScanDevice</c> (pack §8.2; AC-3) — approval (Pending → Active: nothing about the key changes) or re-activation (Blocked →
/// Active: the reason is required, the OLD KEY IS INVALID FROM THIS WRITE ON — the key hash is cleared, so the old key answers 403 — and a
/// one-time pairing code is issued; the new key comes only by QR pairing). Any other state → 409 <c>BARCODE_INVALID_STATE</c>. A replay
/// returns the first answer without the code and issues no new one.
/// </summary>
public sealed class ActivateScanDeviceHandler : ScanDeviceCommandHandler, IRequestHandler<ActivateScanDeviceCommand, Response<ScanDeviceResultDto>>
{
    private readonly IPairingQrRenderer _qr;

    public ActivateScanDeviceHandler(IBarcodeRepository repository, BarcodeSupport support, IPairingQrRenderer qr) : base(repository, support) => _qr = qr;

    public async Task<Response<ScanDeviceResultDto>> Handle(ActivateScanDeviceCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpActivateScanDevice;
        var givenReason = BarcodeSupport.Trimmed(request.Reason);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("deviceId", request.DeviceId.ToString("D")), ("reason", givenReason));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var stored = await Repository.FindDeviceAsync(request.DeviceId, ct);
            if (stored is null) return NotFound();
            if (stored.Version != request.ExpectedVersion) return Support.Conflict<ScanDeviceResultDto>();
            if (!ScanDeviceRules.CanActivate(stored.Status)) return InvalidState(stored);

            var reactivation = ScanDeviceRules.IsReactivation(stored.Status);
            var reason = ScanDeviceRules.Reason(givenReason);
            if (reactivation && reason is null) return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.ReasonRequired, 400);
            if (reactivation && await Repository.DeviceNameTakenAsync(stored.Name, stored.Id, ct))
                return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409);

            var now = Support.Now();
            var copy = Copy(stored);
            copy.Status = ScanDeviceStatus.Active;
            copy.NameReserved = true;
            copy.ActivatedAt = now;
            copy.ActivatedBy = Support.UserId;
            copy.ActivationReason = reactivation ? reason : givenReason;
            copy.UpdatedAt = now;
            copy.Version = stored.Version + 1;

            ScanDevicePairingDto? pairing = null;
            if (reactivation)
            {
                // the old key stops working with this write; the new one is produced by pairing only
                copy.KeyHash = null;
                pairing = IssuePairing(copy, _qr, now);
            }

            var dto = await DtoAsync(copy, now, ct);
            bool written;
            try
            {
                written = await SaveKeyedAsync(copy, stored.Version, Record(op, request.IdempotencyKey, fingerprint, dto, 200, false, pairing is not null, now), ct);
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.DeviceName)
            {
                return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409);
            }

            if (written) return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto { Device = dto, Pairing = pairing });
            return await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) ?? Support.Conflict<ScanDeviceResultDto>();
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<ScanDeviceResultDto>();
        }
    }
}
