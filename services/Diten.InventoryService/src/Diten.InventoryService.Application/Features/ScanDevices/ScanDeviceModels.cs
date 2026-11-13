using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Rules;

namespace Diten.InventoryService.Application.Features.ScanDevices;

// SCAN-BUNDLE v1 draft §3.1, §3.2, §3.6, §3.11 — every DTO of the DL-1 device surface (Golden Slim: one models file). Empty optional members
// are not written (draft §1 rule 4; the service's serializer skips nulls). No DTO here has a member for a key hash or a pairing-code hash.

/// <summary>Draft §3.1 <c>health</c> — computed at read time, never stored.</summary>
public sealed record ScanDeviceHealthDto(bool Silent, bool LowBattery, bool PinLock);

/// <summary>Draft §3.6 <c>ScanOverrideAttempt</c> — a failed override attempt's trail row. No PIN, no attempt count, no remaining tries.</summary>
public sealed record ScanOverrideAttemptDto
{
    public required string ScanId { get; init; }
    public required string DeviceId { get; init; }
    public required string DeviceNumber { get; init; }
    public required string AttemptedBy { get; init; }
    public required string AttemptedByName { get; init; }
    public required string SupervisorUserId { get; init; }
    public required string SupervisorName { get; init; }
    public required string Result { get; init; }
    public string? LockedUntil { get; init; }
    public required string At { get; init; }
}

/// <summary>Draft §3.1 <c>ScanDevice</c>.</summary>
public sealed record ScanDeviceDto
{
    public required string DeviceId { get; init; }
    public required string Number { get; init; }
    public required string Name { get; init; }
    public required string DeviceType { get; init; }
    public required string Platform { get; init; }
    public required string InstallationId { get; init; }
    public string? WarehouseId { get; init; }
    public string? WarehouseCode { get; init; }
    public required string Status { get; init; }
    public required bool KeySet { get; init; }
    public string? PairingExpiresAt { get; init; }
    public string? PairedAt { get; init; }
    public string? LastSeenAt { get; init; }
    public string? LastUserId { get; init; }
    public string? LastUserName { get; init; }
    public string? AppVersion { get; init; }
    public int? BatteryPercent { get; init; }
    public string? BatteryReportedAt { get; init; }
    public string? BlockedReason { get; init; }
    public string? BlockedAt { get; init; }
    public string? BlockedBy { get; init; }
    public string? Note { get; init; }
    public required ScanDeviceHealthDto Health { get; init; }

    /// <summary>Only on the single-device read: the device's latest override attempts, newest first.</summary>
    public IReadOnlyList<ScanOverrideAttemptDto>? OverrideAttempts { get; init; }

    public required string CreatedBy { get; init; }
    public required string CreatedByName { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.2 <c>pairing</c> — the one-time code, its QR (PNG, base64) and its expiry. Exists in ONE answer only.</summary>
public sealed record ScanDevicePairingDto(string Code, string QrPng, string ExpiresAt)
{
    /// <summary>The code and its QR are never printed (CT FIX-01).</summary>
    public override string ToString() => $"{nameof(ScanDevicePairingDto)} {{ Code = ***, QrPng = ***, ExpiresAt = {ExpiresAt} }}";
}

/// <summary>
/// Draft §3.2 <c>ScanDeviceResult</c> — the answer of every device write. <see cref="DeviceKey"/> and <see cref="Pairing"/> are set only in
/// the answer that created them; a replay carries the notice instead.
/// </summary>
public sealed record ScanDeviceResultDto
{
    public required ScanDeviceDto Device { get; init; }
    public string? DeviceKey { get; init; }
    public string? DeviceKeyNotice { get; init; }
    public ScanDevicePairingDto? Pairing { get; init; }
    public string? PairingCodeNotice { get; init; }
    public string? NoticeMessage { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;

    /// <summary>The key and the pairing code are never printed (CT FIX-01).</summary>
    public override string ToString()
        => $"{nameof(ScanDeviceResultDto)} {{ DeviceId = {Device.DeviceId}, DeviceKey = {(DeviceKey is null ? "-" : "***")}, Pairing = {(Pairing is null ? "-" : "***")} }}";
}

/// <summary>
/// What the idempotency record keeps of a device answer (pack §8.1, r4 F-3): the device and WHICH secret the first answer carried — never the
/// secret. This type has no member for a key, a code or a QR, so a secret cannot be stored through it.
/// </summary>
public sealed record ScanDeviceStoredResult(ScanDeviceDto Device, bool KeyIssued, bool PairingIssued);

/// <summary>Draft §3.11 <c>DeviceHeartbeat</c>.</summary>
public sealed record DeviceHeartbeatDto
{
    public required string DeviceId { get; init; }
    public required string Status { get; init; }
    public required string LastSeenAt { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>Draft §3.12 page of devices.</summary>
public sealed record ScanDevicePageDto(IReadOnlyList<ScanDeviceDto> Items, long Total, int Page, int PageSize)
{
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>The registration form as it arrived (draft §4.1 <c>registerScanDevice</c>).</summary>
public sealed record ScanDeviceRegistrationInput(string? Name, string? DeviceType, string? Platform, string? InstallationId, Guid? WarehouseId, string? Note,
    string? KeyDelivery);

/// <summary>The editable members as they arrived (draft §4.1 <c>updateScanDevice</c>).</summary>
public sealed record ScanDeviceUpdateInput(string? Name, Guid? WarehouseId, string? Note);

/// <summary>Stored device → wire.</summary>
public static class ScanDeviceReads
{
    public static ScanDeviceDto Dto(ScanDevice d, Domain.Barcode.Entities.BarcodeSettings settings, DateTimeOffset? lastLockSetAt, DateTimeOffset now,
        IReadOnlyList<ScanOverrideAttempt>? attempts = null)
    {
        var health = ScanDeviceRules.Health(d, settings.SilentDeviceHours, settings.LowBatteryPercent, lastLockSetAt, now);
        return new ScanDeviceDto
        {
            DeviceId = d.Id.ToString("D"),
            Number = d.Number,
            Name = d.Name,
            DeviceType = d.Type.ToString(),
            Platform = d.Platform.ToString(),
            InstallationId = d.InstallationId,
            WarehouseId = d.WarehouseId?.ToString("D"),
            WarehouseCode = d.WarehouseCode,
            Status = d.Status.ToString(),
            KeySet = !string.IsNullOrEmpty(d.KeyHash),
            PairingExpiresAt = string.IsNullOrEmpty(d.PairingCodeHash) ? null : BarcodeSupport.Wire(d.PairingExpiresAt),
            PairedAt = BarcodeSupport.Wire(d.PairedAt),
            LastSeenAt = BarcodeSupport.Wire(d.LastSeenAt),
            LastUserId = d.LastUserId?.ToString("D"),
            LastUserName = d.LastUserName,
            AppVersion = d.AppVersion,
            BatteryPercent = d.BatteryPercent,
            BatteryReportedAt = BarcodeSupport.Wire(d.BatteryReportedAt),
            BlockedReason = d.BlockedReason,
            BlockedAt = BarcodeSupport.Wire(d.BlockedAt),
            BlockedBy = d.BlockedBy?.ToString("D"),
            Note = d.Note,
            Health = new ScanDeviceHealthDto(health.Silent, health.LowBattery, health.PinLock),
            OverrideAttempts = attempts?.Select(Attempt).ToList(),
            CreatedBy = d.CreatedBy.ToString("D"),
            CreatedByName = d.CreatedByName,
            CreatedAt = BarcodeSupport.Wire(d.CreatedAt),
            UpdatedAt = BarcodeSupport.Wire(d.UpdatedAt),
            Version = d.Version
        };
    }

    public static ScanOverrideAttemptDto Attempt(ScanOverrideAttempt a) => new()
    {
        ScanId = a.ScanId.ToString("D"),
        DeviceId = a.DeviceId.ToString("D"),
        DeviceNumber = a.DeviceNumber,
        AttemptedBy = a.AttemptedBy.ToString("D"),
        AttemptedByName = a.AttemptedByName,
        SupervisorUserId = a.SupervisorUserId.ToString("D"),
        SupervisorName = a.SupervisorName,
        Result = a.Result.ToString(),
        LockedUntil = BarcodeSupport.Wire(a.LockedUntil),
        At = BarcodeSupport.Wire(a.At)
    };
}
