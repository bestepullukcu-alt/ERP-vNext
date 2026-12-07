using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;

namespace Diten.InventoryService.Application.Features.BarcodeSettings;

// SCAN-BUNDLE v1 draft §3.9 — the DTOs of the company setting (Golden Slim: one models file). DL-1 members + DL-3's scan-required
// warehouses (always in the answer, optional in the request); the SSCC prefix (DL-5) joins additively with its slice.

/// <summary>Draft §3.9 <c>BarcodeSettings</c>. A company that never wrote one gets the defaults with <c>version: 0</c>.</summary>
public sealed record BarcodeSettingsDto
{
    public required int SilentDeviceHours { get; init; }
    public required int LowBatteryPercent { get; init; }
    public required int PinMaxAttempts { get; init; }
    public required int PinLockMinutes { get; init; }
    public required int PinValidityDays { get; init; }
    public required int ScanSessionMaxMinutes { get; init; }
    /// <summary>DL-3: the scan-required warehouses (canonical ids, sorted); <c>[]</c> when none.</summary>
    public required IReadOnlyList<string> ScanRequiredWarehouseIds { get; init; }
    public string? UpdatedAt { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = BarcodeContract.ContractVersion;
}

/// <summary>
/// The whole setting as it arrived (draft §4.1 <c>updateBarcodeSettings</c>): all six DL-1 members; DL-3's
/// <see cref="ScanRequiredWarehouseIds"/> is optional — null = not sent, the stored list is kept.
/// </summary>
public sealed record BarcodeSettingsInput(int SilentDeviceHours, int LowBatteryPercent, int PinMaxAttempts, int PinLockMinutes, int PinValidityDays,
    int ScanSessionMaxMinutes, IReadOnlyList<Guid>? ScanRequiredWarehouseIds = null);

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
        ScanRequiredWarehouseIds = Domain.Barcode.Rules.BarcodeSettingsRules.NormalWarehouseList(s.ScanRequiredWarehouseIds ?? []).Select(id => id.ToString("D")).ToList(),
        UpdatedAt = BarcodeSupport.Wire(s.UpdatedAt),
        Version = s.Version
    };
}
