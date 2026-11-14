namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics;

/// <summary>
/// 3PL-BUNDLE's HTTP error codes (draft §5; pack §8.15) — the DL-1 ones. <c>IDEMPOTENCY_KEY_REUSED</c> stays <c>InventoryErrorCodes</c>'.
/// </summary>
public static class ThirdPartyErrorCodes
{
    /// <summary>400 — shape; a missing If-Match; a scope, secret, reference or server member in a body; a private outbound address.</summary>
    public const string ValidationFailed = "VALIDATION_FAILED";

    /// <summary>404 — no such record, or another tenant's / company's; an unknown business partner.</summary>
    public const string NotFound = "TPL_NOT_FOUND";

    /// <summary>409 — stale If-Match.</summary>
    public const string Conflict = "TPL_CONFLICT";

    /// <summary>409 — the state machine does not allow the transition.</summary>
    public const string InvalidState = "TPL_INVALID_STATE";

    /// <summary>409 — the business partner is already linked in the company.</summary>
    public const string PartnerAlreadyLinked = "TPL_PARTNER_ALREADY_LINKED";

    /// <summary>409 — the warehouse belongs to another active partner.</summary>
    public const string WarehouseTaken = "TPL_WAREHOUSE_TAKEN";

    /// <summary>409 — the partner already has a channel of that name.</summary>
    public const string ChannelNameTaken = "TPL_CHANNEL_NAME_TAKEN";

    /// <summary>409 — an active mapping of the partner and kind already holds the partner value or our reference.</summary>
    public const string MappingTaken = "TPL_MAPPING_TAKEN";

    /// <summary>422 — the business partner is not active or has no ThirdPartyLogistics role.</summary>
    public const string PartnerNot3Pl = "TPL_PARTNER_NOT_3PL";

    /// <summary>422 — the warehouse is not an external-integrated warehouse of the company.</summary>
    public const string WarehouseNotExternal = "TPL_WAREHOUSE_NOT_EXTERNAL";

    /// <summary>422 — the warehouse has no, or more than one, active stockable location.</summary>
    public const string WarehouseStockLocation = "TPL_WAREHOUSE_STOCK_LOCATION";

    /// <summary>422 — a File / Edi channel in v1.0.</summary>
    public const string ChannelTypeNotEnabled = "TPL_CHANNEL_TYPE_NOT_ENABLED";

    /// <summary>422 — the mapping's own reference is unknown (no such SKU, not a warehouse of the partner, not a stock status).</summary>
    public const string MappingRefUnknown = "TPL_MAPPING_REF_UNKNOWN";

    /// <summary>503 — the business-partner master data could not be read. Nothing is written.</summary>
    public const string MdmUnavailable = "TPL_MDM_UNAVAILABLE";

    /// <summary>503 — the store, LOCATION or PRODUCT-MASTER could not be read or written. Nothing is written.</summary>
    public const string InventoryUnavailable = "TPL_INVENTORY_UNAVAILABLE";

    /// <summary>Every code MOD-0179 answers in DL-1 (each has a text in the seven languages).</summary>
    public static readonly IReadOnlyList<string> Dl1 =
    [
        ValidationFailed, Common.InventoryErrorCodes.IdempotencyKeyReused, NotFound, Conflict, InvalidState, PartnerAlreadyLinked, WarehouseTaken,
        ChannelNameTaken, MappingTaken, PartnerNot3Pl, WarehouseNotExternal, WarehouseStockLocation, ChannelTypeNotEnabled, MappingRefUnknown,
        MdmUnavailable, InventoryUnavailable
    ];
}
