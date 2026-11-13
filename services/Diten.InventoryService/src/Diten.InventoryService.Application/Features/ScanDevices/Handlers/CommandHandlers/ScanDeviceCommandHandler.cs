using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;

namespace Diten.InventoryService.Application.Features.ScanDevices.Handlers.CommandHandlers;

/// <summary>
/// The shared skeleton of the device commands (draft §1 rules 6–7, 9; pack §8.1, §8.2): the caller's idempotency record of the operation
/// answers first — the FIRST answer's status and device, WITHOUT its secret and with the notice — before existence, If-Match, state and
/// uniqueness; a keyed write that loses its compare-and-set or hits the request index re-reads the key before answering 409. A replay
/// produces no key and no code.
/// </summary>
public abstract class ScanDeviceCommandHandler
{
    protected ScanDeviceCommandHandler(IBarcodeRepository repository, BarcodeSupport support)
    {
        Repository = repository;
        Support = support;
    }

    protected IBarcodeRepository Repository { get; }

    protected BarcodeSupport Support { get; }

    /// <summary>The company's setting, or the defaults when none was written.</summary>
    protected async Task<Domain.Barcode.Entities.BarcodeSettings> SettingsAsync(CancellationToken ct) => await Repository.FindSettingsAsync(ct) ?? BarcodeSettingsRules.Defaults();

    protected async Task<ScanDeviceDto> DtoAsync(ScanDevice device, DateTimeOffset now, CancellationToken ct)
    {
        var settings = await SettingsAsync(ct);
        var locks = await Repository.LastLockSetAsync([device.Id], now - TimeSpan.FromHours(settings.SilentDeviceHours), ct);
        return ScanDeviceReads.Dto(device, settings, locks.TryGetValue(device.Id, out var at) ? at : null, now);
    }

    /// <summary>null = not a replay; otherwise the first answer without its secret (+ the notice), or 400 for a reused key.</summary>
    protected async Task<Response<ScanDeviceResultDto>?> ReplayAsync(string op, string key, string fingerprint, CancellationToken ct)
    {
        var (earlier, reused) = await Support.EarlierAsync<ScanDeviceResultDto>(Repository, op, key, fingerprint, ct);
        if (reused is not null) return reused;
        if (earlier is null) return null;

        var stored = BarcodeSupport.FromStored<ScanDeviceStoredResult>(earlier.ResponseBody);
        var notice = stored.KeyIssued ? BarcodeContract.DeviceKeyNotReplayed : stored.PairingIssued ? BarcodeContract.PairingCodeNotReplayed : null;
        return Response<ScanDeviceResultDto>.Success(new ScanDeviceResultDto
        {
            Device = stored.Device,
            DeviceKeyNotice = stored.KeyIssued ? notice : null,
            PairingCodeNotice = stored.PairingIssued ? notice : null,
            NoticeMessage = notice is null ? null : Support.Text(BarcodeText.NoticeKey(notice))
        }, earlier.ResponseStatus);
    }

    /// <summary>The idempotency record of a device answer: the device and which secret it carried — never the secret.</summary>
    protected BarcodeCommandRequest Record(string op, string key, string fingerprint, ScanDeviceDto device, int status, bool keyIssued, bool pairingIssued,
        DateTimeOffset at)
        => Support.Request(op, key, fingerprint, Guid.Parse(device.DeviceId), status, new ScanDeviceStoredResult(device, keyIssued, pairingIssued), at);

    /// <summary>A new one-time pairing code on <paramref name="device"/> (its hash, expiry and issuer) and the wire object carrying the code once.</summary>
    protected ScanDevicePairingDto IssuePairing(ScanDevice device, IPairingQrRenderer qr, DateTimeOffset now)
    {
        var code = BarcodeSecrets.New();
        device.PairingCodeHash = BarcodeSecrets.Hash(code);
        device.PairingExpiresAt = now.AddMinutes(BarcodeContract.PairingCodeLifetimeMinutes);
        device.PairingIssuedBy = Support.UserId;
        return new ScanDevicePairingDto(code, Convert.ToBase64String(qr.Png(BarcodeContract.PairingQrPrefix + code)), BarcodeSupport.Wire(device.PairingExpiresAt.Value));
    }

    /// <summary>
    /// A device command's own keyed write: the device's members with a compare-and-set on <paramref name="expectedVersion"/> and the
    /// idempotency record, in ONE transaction. True = written; false = lost (the version moved, or a concurrent twin stored the key first).
    /// </summary>
    protected async Task<bool> SaveKeyedAsync(ScanDevice copy, int expectedVersion, BarcodeCommandRequest record, CancellationToken ct)
    {
        try
        {
            var outcome = await Repository.InTransactionAsync(async (session, tx) =>
            {
                if (!await session.UpdateDeviceAsync(copy, expectedVersion, tx)) return new BarcodeWriteOutcome(0, copy.Id);
                await session.InsertRequestAsync(record, tx);
                return new BarcodeWriteOutcome(1, copy.Id);
            }, ct);
            return outcome.Affected == 1;
        }
        catch (BarcodeDuplicateException ex) when (ex.Index == BarcodeUniqueIndex.CommandRequest)
        {
            return false;
        }
    }

    /// <summary>A working copy of the stored device (the stored instance stays as read for the compare-and-set).</summary>
    protected static ScanDevice Copy(ScanDevice d) => new()
    {
        Id = d.Id, TenantId = d.TenantId, LegalEntityId = d.LegalEntityId, CreatedAt = d.CreatedAt, UpdatedAt = d.UpdatedAt, Version = d.Version,
        IsDeleted = d.IsDeleted, DeletedAt = d.DeletedAt, Number = d.Number, CompanyCodePrefix = d.CompanyCodePrefix, Name = d.Name, Type = d.Type,
        Platform = d.Platform, InstallationId = d.InstallationId, WarehouseId = d.WarehouseId, WarehouseCode = d.WarehouseCode, Status = d.Status,
        NameReserved = d.NameReserved, KeyHash = d.KeyHash, PairingCodeHash = d.PairingCodeHash, PairingExpiresAt = d.PairingExpiresAt,
        PairingIssuedBy = d.PairingIssuedBy, PairedAt = d.PairedAt, LastSeenAt = d.LastSeenAt, LastUserId = d.LastUserId, LastUserName = d.LastUserName,
        AppVersion = d.AppVersion, BatteryPercent = d.BatteryPercent, BatteryReportedAt = d.BatteryReportedAt, BlockedReason = d.BlockedReason,
        BlockedAt = d.BlockedAt, BlockedBy = d.BlockedBy, ActivatedAt = d.ActivatedAt, ActivatedBy = d.ActivatedBy, ActivationReason = d.ActivationReason,
        Note = d.Note, CreatedBy = d.CreatedBy, CreatedByName = d.CreatedByName
    };

    protected Response<ScanDeviceResultDto> NotFound() => Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.DeviceNotFound, 404);

    protected Response<ScanDeviceResultDto> InvalidState(ScanDevice device)
        => Support.Fail<ScanDeviceResultDto>(BarcodeErrorCodes.InvalidState, 409, new Dictionary<string, object?> { ["status"] = device.Status.ToString() });
}
