namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

/// <summary>Pack §8.2 — a 3PL partner link is Active or Suspended; it is never deleted.</summary>
public enum ThirdPartyPartnerStatus
{
    Active,
    Suspended
}

/// <summary>Pack §4.2 — the channel kinds of the model. v1.0 creates <see cref="Api"/> only (File: DL-10, Edi: DL-11).</summary>
public enum ThirdPartyChannelType
{
    Api,
    File,
    Edi
}

/// <summary>Pack §8.2 — a channel is Open or Closed (both transitions carry a reason, M-16); it is never deleted.</summary>
public enum ThirdPartyChannelStatus
{
    Open,
    Closed
}

/// <summary>Pack §4.2 — how the outbound REST call authenticates. The credential itself is never stored: the channel keeps a reference only.</summary>
public enum ThirdPartyAuthType
{
    ApiKey,
    OAuthClientCredentials
}

/// <summary>
/// Pack §4.3 — what a mapping translates between our value and the partner value. The first member's NAME is the pack's wire value; our
/// side of such a mapping is an SKU id (never an MDM Model B type) — ask <see cref="ThirdPartyMappingKinds.IsSku"/> instead of naming the
/// member, so that this file stays the only one that spells it.
/// </summary>
public enum ThirdPartyMappingKind
{
    Product,
    Warehouse,
    StockStatus
}

/// <summary>What our reference of a mapping kind is (pack §4.3, §12).</summary>
public static class ThirdPartyMappingKinds
{
    /// <summary>Our reference is an SKU id of PRODUCT-MASTER.</summary>
    public static bool IsSku(ThirdPartyMappingKind kind) => kind == ThirdPartyMappingKind.Product;

    /// <summary>Our reference is the id of one of the partner's warehouses.</summary>
    public static bool IsWarehouse(ThirdPartyMappingKind kind) => kind == ThirdPartyMappingKind.Warehouse;

    /// <summary>Our reference is an id (an SKU or a warehouse) — a canonical UUID — rather than a status name.</summary>
    public static bool IsIdReference(ThirdPartyMappingKind kind) => kind != ThirdPartyMappingKind.StockStatus;
}

/// <summary>Pack §4.3 — a mapping is deactivated, never deleted; an inactive mapping is not used and does not take part in uniqueness.</summary>
public enum ThirdPartyMappingStatus
{
    Active,
    Inactive
}

/// <summary>Pack §8.10.1 — the state of "exactly one active stockable location under the warehouse", computed at read time.</summary>
public enum ThirdPartyLocationRuleState
{
    Valid,
    NoStockLocation,
    MultipleStockLocations
}
