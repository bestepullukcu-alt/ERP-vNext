using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

/// <summary>
/// MOD-0179 3PL partner link (pack §3, §4.1) — the company's link to ONE MOD-0049-FU01 business partner and the external warehouses that
/// partner runs. Mutable, compare-and-set on <see cref="EntityBase.Version"/>; never deleted (suspended). The record carries the business
/// partner's id and immutable code ONLY: its display name, address, contact and tax number stay in MDM and are read for display (pack §2.3
/// rule 3, AC-2). There is no stock figure here (pack §2.3 rule 1).
/// </summary>
public sealed class ThirdPartyPartner : EntityBase
{
    /// <summary>The MOD-0049-FU01 business partner; unique in the company.</summary>
    public Guid BusinessPartnerId { get; set; }

    /// <summary>The business partner's immutable code, copied once at linking.</summary>
    public string PartnerCode { get; set; } = string.Empty;

    /// <summary>1..20 LOCATION warehouses (external-integrated, exactly one active stockable location); a warehouse belongs to one ACTIVE partner.</summary>
    public List<Guid> WarehouseIds { get; set; } = [];

    public Guid ResponsibleUserId { get; set; }

    public string? ResponsibleUserName { get; set; }

    public string? ContractNote { get; set; }

    public ThirdPartyPartnerStatus Status { get; set; }

    /// <summary>The reason of the last suspension / activation (10..500) — the central audit record carries no body, so the reason lives here.</summary>
    public string? StatusReason { get; set; }

    public DateTimeOffset? StatusChangedAt { get; set; }

    public Guid? StatusChangedBy { get; set; }

    public ThirdPartyThresholds Thresholds { get; set; } = new();

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}

/// <summary>Pack §4.1.1 (M-2; defaults Q-6) — the partner's delay thresholds.</summary>
public sealed class ThirdPartyThresholds
{
    public int ShipmentConfirmMaxMinutes { get; set; }

    public int ReceiptConfirmMaxMinutes { get; set; }

    public int StockReportMaxAgeHours { get; set; }

    /// <summary>"HH:mm" in the warehouse's time zone; information only.</summary>
    public string? StockReportExpectedLocalTime { get; set; }

    public decimal ErrorRateTargetPercent { get; set; }
}
