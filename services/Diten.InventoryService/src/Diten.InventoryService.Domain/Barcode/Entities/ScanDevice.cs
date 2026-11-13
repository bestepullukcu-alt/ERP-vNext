using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Entities;

namespace Diten.InventoryService.Domain.Barcode.Entities;

/// <summary>
/// MOD-0182 device registration (pack §3, §4.1, §8.2) — a phone camera, a handheld scanner or an RFID reader of ONE company. Mutable, with a
/// compare-and-set on <see cref="EntityBase.Version"/>; the heartbeat members and the pairing never raise the version. Never deleted: a device
/// is blocked. The key and the pairing code are stored as SHA-256 hashes only — the values exist in one answer, once.
/// </summary>
public sealed class ScanDevice : EntityBase
{
    /// <summary><c>{COMPANY}-DVC-{000001}</c> (RCS-001; MOD-0178 temporary counter, type DVC). Written once.</summary>
    public string Number { get; set; } = string.Empty;

    public string CompanyCodePrefix { get; set; } = string.Empty;

    /// <summary>Trimmed, 2..80; unique among the company's devices that are not blocked.</summary>
    public string Name { get; set; } = string.Empty;

    public ScanDeviceType Type { get; set; }

    public ScanDevicePlatform Platform { get; set; }

    /// <summary>The client's permanent installation id, 8..100; unique in the company (the same phone registers once per company).</summary>
    public string InstallationId { get; set; } = string.Empty;

    /// <summary>Set: scans only in that warehouse. Null: every warehouse of the company.</summary>
    public Guid? WarehouseId { get; set; }

    public string? WarehouseCode { get; set; }

    public ScanDeviceStatus Status { get; set; }

    /// <summary>true while <see cref="Status"/> is not Blocked — the partial unique name index's filter (pack §4.10).</summary>
    public bool NameReserved { get; set; }

    /// <summary>SHA-256 (hex) of the device key; null = no key (every key is refused with 403).</summary>
    public string? KeyHash { get; set; }

    /// <summary>SHA-256 (hex) of the unused one-time pairing code; null once used or replaced.</summary>
    public string? PairingCodeHash { get; set; }

    public DateTimeOffset? PairingExpiresAt { get; set; }

    public Guid? PairingIssuedBy { get; set; }

    public DateTimeOffset? PairedAt { get; set; }

    // ── heartbeat members: written by the heartbeat and by every scan; they never raise Version ──
    public DateTimeOffset? LastSeenAt { get; set; }

    public Guid? LastUserId { get; set; }

    public string? LastUserName { get; set; }

    public string? AppVersion { get; set; }

    public int? BatteryPercent { get; set; }

    public DateTimeOffset? BatteryReportedAt { get; set; }

    public string? BlockedReason { get; set; }

    public DateTimeOffset? BlockedAt { get; set; }

    public Guid? BlockedBy { get; set; }

    /// <summary>The last approval / re-activation (pack §21: the central record carries no body — the reason lives here).</summary>
    public DateTimeOffset? ActivatedAt { get; set; }

    public Guid? ActivatedBy { get; set; }

    /// <summary>The re-activation reason (required when Blocked → Active); null for a first approval without one.</summary>
    public string? ActivationReason { get; set; }

    public string? Note { get; set; }

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}
