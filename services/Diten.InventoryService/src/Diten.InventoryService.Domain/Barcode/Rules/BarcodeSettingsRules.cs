using Diten.InventoryService.Domain.Barcode.Entities;

namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>MOD-0182 company setting defaults and ranges (pack §4.4; S-11, Q-4 = A) — pure.</summary>
public static class BarcodeSettingsRules
{
    public const int DefaultSilentDeviceHours = 24;
    public const int DefaultLowBatteryPercent = 20;
    public const int DefaultPinMaxAttempts = 3;
    public const int DefaultPinLockMinutes = 5;
    public const int DefaultPinValidityDays = 90;
    public const int DefaultScanSessionMaxMinutes = 30;

    public const int MaxSilentDeviceHours = 720;
    public const int MaxLowBatteryPercent = 90;
    public const int MaxPinMaxAttempts = 10;
    public const int MaxPinLockMinutes = 1440;
    public const int MaxPinValidityDays = 365;
    public const int MaxScanSessionMaxMinutes = 480;

    /// <summary>The setting of a company that never wrote one (version 0).</summary>
    public static BarcodeSettings Defaults() => new()
    {
        Version = 0,
        SilentDeviceHours = DefaultSilentDeviceHours,
        LowBatteryPercent = DefaultLowBatteryPercent,
        PinMaxAttempts = DefaultPinMaxAttempts,
        PinLockMinutes = DefaultPinLockMinutes,
        PinValidityDays = DefaultPinValidityDays,
        ScanSessionMaxMinutes = DefaultScanSessionMaxMinutes
    };

    /// <summary>The first member out of its range (camelCase wire name + its range), or null when every member is in range.</summary>
    public static string? RangeError(int silentDeviceHours, int lowBatteryPercent, int pinMaxAttempts, int pinLockMinutes, int pinValidityDays,
        int scanSessionMaxMinutes)
    {
        if (silentDeviceHours is < 1 or > MaxSilentDeviceHours) return $"silentDeviceHours must be 1-{MaxSilentDeviceHours}.";
        if (lowBatteryPercent is < 1 or > MaxLowBatteryPercent) return $"lowBatteryPercent must be 1-{MaxLowBatteryPercent}.";
        if (pinMaxAttempts is < 1 or > MaxPinMaxAttempts) return $"pinMaxAttempts must be 1-{MaxPinMaxAttempts}.";
        if (pinLockMinutes is < 1 or > MaxPinLockMinutes) return $"pinLockMinutes must be 1-{MaxPinLockMinutes}.";
        if (pinValidityDays is < 1 or > MaxPinValidityDays) return $"pinValidityDays must be 1-{MaxPinValidityDays}.";
        return scanSessionMaxMinutes is < 1 or > MaxScanSessionMaxMinutes ? $"scanSessionMaxMinutes must be 1-{MaxScanSessionMaxMinutes}." : null;
    }
}
