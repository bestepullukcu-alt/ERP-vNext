using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;

/// <summary>
/// MOD-0179 mapping (pack §3, §4.3) — our value ⇄ the partner's value for a product, a warehouse or a stock status. Mutable, compare-and-set
/// on <see cref="EntityBase.Version"/>; deactivated, never deleted. Among the ACTIVE mappings of a partner and kind, both the partner value
/// and our reference are unique.
/// </summary>
public sealed class ThirdPartyMapping : EntityBase
{
    public Guid PartnerId { get; set; }

    public ThirdPartyMappingKind Kind { get; set; }

    /// <summary>The SKU id, the warehouse id or the stock status name — by <see cref="Kind"/>.</summary>
    public string OurRef { get; set; } = string.Empty;

    /// <summary>What a screen shows for <see cref="OurRef"/> (a code), captured when the mapping was written.</summary>
    public string? OurDisplay { get; set; }

    /// <summary>Trimmed, 1..64.</summary>
    public string PartnerValue { get; set; } = string.Empty;

    public ThirdPartyMappingStatus Status { get; set; }

    public Guid CreatedBy { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}
