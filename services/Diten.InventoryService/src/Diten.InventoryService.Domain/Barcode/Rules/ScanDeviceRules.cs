using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;

namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>What a device looks like at read time (pack §8.2): computed, never stored (AC-21).</summary>
public sealed record ScanDeviceHealth(bool Silent, bool LowBattery, bool PinLock);

/// <summary>
/// MOD-0182 device rules (pack §4.1, §8.2, §12) — pure. The state machine is Pending → Active → Blocked → Active and nothing else; a new
/// registration is always Pending (Q-8).
/// </summary>
public static partial class ScanDeviceRules
{
    public const int MinNameLength = 2;
    public const int MaxNameLength = 80;
    public const int MinInstallationIdLength = 8;
    public const int MaxInstallationIdLength = 100;
    public const int MaxNoteLength = 500;
    public const int MinReasonLength = 10;
    public const int MaxReasonLength = 500;
    public const int MinAppVersionLength = 1;
    public const int MaxAppVersionLength = 40;
    public const int MaxBatteryPercent = 100;

    [GeneratedRegex("^[A-Za-z0-9._:-]+$")]
    private static partial Regex InstallationIdShape();

    /// <summary>The trimmed name when it is 2..80 characters; null otherwise.</summary>
    public static string? Name(string? value)
    {
        var trimmed = value?.Trim();
        return trimmed is { Length: >= MinNameLength and <= MaxNameLength } ? trimmed : null;
    }

    public static bool IsInstallationId(string? value)
        => value is { Length: >= MinInstallationIdLength and <= MaxInstallationIdLength } && InstallationIdShape().IsMatch(value);

    /// <summary>The trimmed reason when it is 10..500 characters; null otherwise.</summary>
    public static string? Reason(string? value)
    {
        var trimmed = value?.Trim();
        return trimmed is { Length: >= MinReasonLength and <= MaxReasonLength } ? trimmed : null;
    }

    /// <summary>The trimmed note (empty = none); false when it is longer than 500.</summary>
    public static bool Note(string? value, out string? note)
    {
        note = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        return note is null || note.Length <= MaxNoteLength;
    }

    public static bool IsAppVersion(string? value) => value?.Trim() is { Length: >= MinAppVersionLength and <= MaxAppVersionLength };

    public static bool IsBatteryPercent(int value) => value is >= 0 and <= MaxBatteryPercent;

    /// <summary>Activate = approval (Pending → Active) or re-activation (Blocked → Active).</summary>
    public static bool CanActivate(ScanDeviceStatus status) => status is ScanDeviceStatus.Pending or ScanDeviceStatus.Blocked;

    /// <summary>Re-activation needs a reason, invalidates the old key and issues a pairing code.</summary>
    public static bool IsReactivation(ScanDeviceStatus status) => status == ScanDeviceStatus.Blocked;

    /// <summary>Deactivate = block, only from Active.</summary>
    public static bool CanDeactivate(ScanDeviceStatus status) => status == ScanDeviceStatus.Active;

    /// <summary>A pairing code can be consumed while the device is not blocked.</summary>
    public static bool CanPair(ScanDeviceStatus status) => status != ScanDeviceStatus.Blocked;

    /// <summary>
    /// Pack §8.2: Silent = last seen + threshold &lt; now (a device never seen is not silent); LowBattery = last battery below the threshold and
    /// reported within the silent window; PinLock = an override attempt from this device set a lock within the silent window.
    /// </summary>
    public static ScanDeviceHealth Health(ScanDevice device, int silentDeviceHours, int lowBatteryPercent, DateTimeOffset? lastLockSetAt, DateTimeOffset now)
    {
        var window = TimeSpan.FromHours(silentDeviceHours);
        var silent = device.LastSeenAt is { } seen && seen + window < now;
        var lowBattery = device is { BatteryPercent: { } battery, BatteryReportedAt: { } reported } && battery < lowBatteryPercent && reported + window >= now;
        var pinLock = lastLockSetAt is { } locked && locked + window >= now;
        return new ScanDeviceHealth(silent, lowBattery, pinLock);
    }
}
