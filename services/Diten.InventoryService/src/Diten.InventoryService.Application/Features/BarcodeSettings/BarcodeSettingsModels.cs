using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;

namespace Diten.InventoryService.Application.Features.BarcodeSettings;

// SCAN-BUNDLE v1 draft §3.9 — the DTOs of the company setting (Golden Slim: one models file). DL-1 members only; the scan-required
// warehouses (DL-3) and the SSCC prefix (DL-5) join additively with their slices.

/// <summary>Draft §3.9 <c>BarcodeSettings</c>. A company that never wrote one gets the defaults with <c>version: 0</c>.</summary>
public sealed record BarcodeSettingsDto
{
    public required int SilentDeviceHours { get; init; }
    public required int LowBatteryPercent { get; init; }
    public required int PinMaxAttempts { get; init; }
    public required int PinLockMinutes { get; init; }
    public required int PinValidityDays { get; init; }
    public required int ScanSessionMaxMinutes { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>The whole setting as it arrived (draft §4.1 <c>updateBarcodeSettings</c>): all six members.</summary>
public sealed record BarcodeSettingsInput(int SilentDeviceHours, int LowBatteryPercent, int PinMaxAttempts, int PinLockMinutes, int PinValidityDays,
    int ScanSessionMaxMinutes);

/// <summary>Stored setting → wire.</summary>
public static class BarcodeSettingsReads
{
    public static BarcodeSettingsDto Dto(Domain.Barcode.Entities.BarcodeSettings s) => new()
    {
        SilentDeviceHours = s.SilentDeviceHours,
        LowBatteryPercent = s.LowBatteryPercent,
        PinMaxAttempts = s.PinMaxAttempts,
        PinLockMinutes = s.PinLockMinutes,
        PinValidityDays = s.PinValidityDays,
        ScanSessionMaxMinutes = s.ScanSessionMaxMinutes,
        UpdatedAt = BarcodeSupport.Wire(s.UpdatedAt),
        Version = s.Version
    };
}
