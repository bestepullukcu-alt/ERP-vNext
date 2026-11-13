using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// <c>pairScanDevice</c> (pack §8.2; AC-3; owner decision Q-18) — the phone hands in the one-time pairing code it read from the QR and gets
/// the device key, ONCE. The code is looked up by its hash inside the caller's tenant + company (the QR carries neither: another company's
/// code is 404) and consumed by ONE atomic find-and-update in the command's transaction — the filter is the single-use rule (code hash, not
/// expired, same installation, not blocked): a used code no longer exists (404), of two concurrent uses exactly one succeeds, an expired code
/// is 422 <c>BARCODE_PAIRING_EXPIRED</c>, another installation or a blocked device 422 <c>BARCODE_PAIRING_INVALID</c> (the code stays valid).
/// Pairing changes neither the device's state nor its version. The code enters the fingerprint only as its hash; neither the code nor the key
/// is stored anywhere.
/// </summary>
public sealed class PairScanDeviceHandler : ScanDeviceCommandHandler, IRequestHandler<PairScanDeviceCommand, Response<ScanDeviceResultDto>>
{
    public PairScanDeviceHandler(IBarcodeRepository repository, BarcodeSupport support) : base(repository, support)
    {
    }

    public async Task<Response<ScanDeviceResultDto>> Handle(PairScanDeviceCommand request, CancellationToken ct)
    {
        const string op = BarcodeContract.OpPairScanDevice;
        var codeHash = BarcodeSecrets.Hash(request.PairingCode!);
        var fingerprint = BarcodeSupport.Fingerprint(("op", op), ("pairingCodeHash", codeHash), ("installationId", request.InstallationId));

        try
        {
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

            var now = Support.Now();
            var deviceKey = BarcodeSecrets.New();
            var settings = await SettingsAsync(ct);
            ScanDevice? paired = null;
            ScanDeviceDto? dto = null;
            try
            {
                await Repository.InTransactionAsync(async (session, tx) =>
                {
                    paired = await session.ConsumePairingAsync(codeHash, request.InstallationId!, BarcodeSecrets.Hash(deviceKey), now, tx);
                    if (paired is null) return new BarcodeWriteOutcome(0, null);
                    dto = ScanDeviceReads.Dto(paired, settings, null, now);
                    await session.InsertRequestAsync(Record(op, request.IdempotencyKey, fingerprint, dto, 200, true, false, now), tx);
                    return new BarcodeWriteOutcome(1, paired.Id);
                }, ct);
            }
            catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.CommandRequest)
            {
                paired = null;
            }

            if (paired is not null) return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto { Device = dto!, DeviceKey = deviceKey });

            // nothing was consumed: a twin of this request, or the code is used / unknown / expired / not this installation's
            if (await ReplayAsync(op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
            var holder = await Repository.FindDeviceByPairingHashAsync(codeHash, ct);
            if (holder is null) return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.PairingNotFound, 404);
            if (holder.PairingExpiresAt is not { } expires || expires <= now) return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.PairingExpired, 422);
            return Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.PairingInvalid, 422);
        }
        catch (BarcodeStoreUnavailableException)
        {
            return Support.Unavailable<ScanDeviceResultDto>();
        }
    }
}
