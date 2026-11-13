using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>The device headers of a request (pack §8.1): <c>X-Scan-Device-Id</c> and <c>X-Scan-Device-Key</c>, as they arrived.</summary>
public sealed record DeviceCredentials(string? DeviceId, string? DeviceKey)
{
    /// <summary>The device key is never printed (CT FIX-01) — also not through a command that carries these credentials.</summary>
    public override string ToString() => $"{nameof(DeviceCredentials)} {{ DeviceId = {DeviceId}, DeviceKey = *** }}";
}

/// <summary>
/// The device IDENTITY gate (pack §8.2; AC-7, AC-4): the header names a device of the caller's tenant + company whose stored key hash matches
/// the presented key. No header, no such device in THIS company (another company's device does not exist here), no key on the device or a
/// wrong key → null, and the caller answers 403 <c>BARCODE_DEVICE_KEY_INVALID</c> with nothing written. The device's STATE is not part of
/// this gate — a Pending or Blocked device passes it and its scan is written as a rejected event.
/// </summary>
public sealed class DeviceGate
{
    private readonly IBarcodeRepository _repository;

    public DeviceGate(IBarcodeRepository repository) => _repository = repository;

    public async Task<ScanDevice?> AuthenticateAsync(DeviceCredentials credentials, CancellationToken ct)
    {
        if (!BarcodeSupport.TryParseId(credentials.DeviceId, out var deviceId)) return null;
        var device = await _repository.FindDeviceAsync(deviceId, ct);
        if (device is null) return null;
        return BarcodeSecrets.Matches(device.KeyHash, credentials.DeviceKey) ? device : null;
    }
}
