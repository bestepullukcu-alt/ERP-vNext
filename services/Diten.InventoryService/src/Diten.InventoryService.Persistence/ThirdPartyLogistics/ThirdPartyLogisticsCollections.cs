namespace Diten.InventoryService.Persistence.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 collections in the InventoryService database (pack §3, §4.9; prefix <c>wms_tpl_</c>). A class of its own — never MOD-0178's
/// <c>WarehouseCollections</c> (the MOD-0181 / MOD-0180 / MOD-0182 pattern). None is stock: no document carries an OnHand / Available /
/// Reserved total (pack §2.3 rule 1) — the stock is the MOD-0173 ledger's. DL-1 collections; the message, payload, instruction and
/// exception collections (DL-2) and the stock-report and reconciliation collections (DL-8) come with their slices.
/// </summary>
public static class ThirdPartyLogisticsCollections
{
    /// <summary>3PL partner links (mutable, Version CAS; never deleted — a partner is suspended).</summary>
    public const string Partners = "wms_tpl_partners";

    /// <summary>Channels (mutable, Version CAS; never deleted — a channel is closed). No secret value: references only.</summary>
    public const string Channels = "wms_tpl_channels";

    /// <summary>Mappings (mutable, Version CAS; never deleted — a mapping is deactivated).</summary>
    public const string Mappings = "wms_tpl_mappings";

    /// <summary>The idempotency records of the management write commands (insert-only; no secret).</summary>
    public const string CommandRequests = "wms_tpl_command_requests";

    public static readonly IReadOnlyList<string> All = [Partners, Channels, Mappings, CommandRequests];
}
