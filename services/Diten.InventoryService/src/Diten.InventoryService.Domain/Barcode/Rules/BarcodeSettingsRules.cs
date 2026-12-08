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

    /// <summary>DL-3: at most this many scan-required warehouses in one setting (a request shape bound, 400 above it).</summary>
    public const int MaxScanRequiredWarehouses = 200;

    /// <summary>The setting of a company that never wrote one (version 0).</summary>
    public static BarcodeSettings Defaults() => new()
    {
        Version = 0,
        SilentDeviceHours = DefaultSilentDeviceHours,
        LowBatteryPercent = DefaultLowBatteryPercent,
        PinMaxAttempts = DefaultPinMaxAttempts,
        PinLockMinutes = DefaultPinLockMinutes,
        PinValidityDays = DefaultPinValidityDays,
        ScanSessionMaxMinutes = DefaultScanSessionMaxMinutes,
        ScanRequiredWarehouseIds = []
    };

    /// <summary>DL-3: the stored form of the scan-required list — distinct, in a stable (ordinal "D") order, so equal lists are equal bytes.</summary>
    public static List<Guid> NormalWarehouseList(IEnumerable<Guid> ids)
        => ids.Distinct().OrderBy(id => id.ToString("D"), StringComparer.Ordinal).ToList();

    /// <summary>DL-3 (pack §4.4, §8.7): is the warehouse scan-required in this company's setting?</summary>
    public static bool IsScanRequired(BarcodeSettings? settings, Guid warehouseId)
        => settings is not null && settings.ScanRequiredWarehouseIds.Contains(warehouseId);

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
