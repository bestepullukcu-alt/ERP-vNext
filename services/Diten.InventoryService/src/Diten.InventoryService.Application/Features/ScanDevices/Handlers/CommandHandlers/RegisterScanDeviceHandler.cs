using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>registerScanDevice</c> (pack §4.1, §8.2, §8.13, §12; AC-2, AC-3, AC-4, AC-24). Order (draft §4.1 "Cihaz kaydı"): the caller's key FIRST
/// (a replay answers the first status and device WITHOUT the key / code and takes no number); the warehouse; the installation and name
/// uniqueness in the company; the company prefix; THEN the number from MOD-0178's counter (not part of the transaction); then ONE
/// transaction (device + idempotency record + central record). A new device is ALWAYS Pending (Q-8). Direct: a 32-byte key, only its
/// SHA-256 stored, returned once. Pairing: no key at all — a one-time pairing code (hash + expiry stored) and its QR, returned once.
/// </summary>
public sealed class RegisterScanDeviceHandler : ScanDeviceCommandHandler, IRequestHandler<RegisterScanDeviceCommand, Response<ScanDeviceResultDto>>
{
    private readonly BarcodeChecks _checks;
    private readonly IPairingQrRenderer _qr;

    public RegisterScanDeviceHandler(IBarcodeRepository repository, BarcodeSupport support, BarcodeChecks checks, IPairingQrRenderer qr)
        : base(repository, support)
    {
        _checks = checks;
        _qr = qr;
    }

    public async Task<Response<ScanDeviceResultDto>> Handle(RegisterScanDeviceCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpRegisterScanDevice;
        var input = request.Device;
        var name = ScanDeviceRules.Name(input.Name)!;
        var type = Enum.Parse<ScanDeviceType>(input.DeviceType!);
        var platform = Enum.Parse<ScanDevicePlatform>(input.Platform!);
        var delivery = input.KeyDelivery is null ? DeviceKeyDelivery.Direct : Enum.Parse<DeviceKeyDelivery>(input.KeyDelivery);
        ScanDeviceRules.Note(input.Note, out var note);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("name", name), ("deviceType", type.ToString()), ("platform", platform.ToString()),
            ("installationId", input.InstallationId), ("warehouseId", input.WarehouseId?.ToString("D")), ("note", note), ("keyDelivery", delivery.ToString()));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            string? warehouseCode = null;
            if (input.WarehouseId is { } warehouseId)
            {
                var (warehouse, warehouseRefusal) = await _checks.WarehouseAsync<ScanDeviceResultDto>(warehouseId, ct);
                if (warehouseRefusal is not null) return warehouseRefusal;
                warehouseCode = warehouse!.Code;
            }

            if (await Repository.FindDeviceByInstallationAsync(input.InstallationId!, ct) is not null)
                return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceAlreadyRegistered, 409);
            if (await Repository.DeviceNameTakenAsync(name, null, ct)) return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409);

            var (companyCode, companyRefusal) = await _checks.CompanyCodeAsync<ScanDeviceResultDto>(ct);
            if (companyRefusal is not null) return companyRefusal;
            var (number, numberRefusal) = await _checks.DeviceNumberAsync<ScanDeviceResultDto>(companyCode!, ct);
            if (numberRefusal is not null) return numberRefusal;

            var now = Support.Now();
            var device = new ScanDevice
            {
                Id = Guid.NewGuid(),
                CreatedAt = now,
                Version = 1,
                Number = number!,
                CompanyCodePrefix = companyCode!,
                Name = name,
                Type = type,
                Platform = platform,
                InstallationId = input.InstallationId!,
                WarehouseId = input.WarehouseId,
                WarehouseCode = warehouseCode,
                Status = ScanDeviceStatus.Pending,
                NameReserved = true,
                Note = note,
                CreatedBy = Support.UserId,
                CreatedByName = Support.UserName
            };

            string? deviceKey = null;
            ScanDevicePairingDto? pairing = null;
            if (delivery == DeviceKeyDelivery.Direct)
            {
                deviceKey = BarcodeSecrets.New();
                device.KeyHash = BarcodeSecrets.Hash(deviceKey);
            }
            else
            {
                pairing = IssuePairing(device, _qr, now);
            }

            var dto = await DtoAsync(device, now, ct);
            var record = Record(op, request.IdempotencyKey, fingerprint, dto, 201, deviceKey is not null, pairing is not null, now);

            try
            {
                await Repository.InTransactionAsync(async (session, tx) =>
                {
                    await session.InsertDeviceAsync(device, tx);
                    await session.InsertRequestAsync(record, tx);
                    return new BarcodeWriteOutcome(1, device.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException ex)
            {
                // a concurrent twin of this request stored the key first → its answer (without the secret)
                if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
                return ex.Index switch
                {
                    BarcodeUniqueIndex.DeviceInstallation => Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceAlreadyRegistered, 409),
                    BarcodeUniqueIndex.DeviceName => Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNameTaken, 409),
                    _ => Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.RecordCodeUnavailable, 503)
                };
            }

            return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto { Device = dto, DeviceKey = deviceKey, Pairing = pairing }, 201);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<ScanDeviceResultDto>();
        }
    }
}
