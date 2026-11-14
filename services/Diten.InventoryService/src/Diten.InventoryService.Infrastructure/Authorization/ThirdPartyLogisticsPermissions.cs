namespace Diten.InventoryService.Infrastructure.Authorization;

/// <summary>
/// MOD-0179 permission keys — sub-namespace <c>warehouse.third-party-logistics.*</c>, owned by MOD-0179 (pack §14; owner decision Q-1;
/// PKS-001 §4 names the sub-namespace as MOD-0179's inside MOD-0178's <c>warehouse.*</c>). All Tenant scope; no new verb ("Suspend" is the
/// UI label of <c>deactivate</c>). <see cref="Implemented"/> are the keys declared so far — exactly what the manifest declares; the
/// message, raw-message and exception keys (DL-2), the instruction keys (DL-6 / DL-7) and the reconciliation keys (DL-8) come with their
/// slices. There is no <c>delete</c> key: nothing of MOD-0179 is deleted (pack §10 G-0179-01).
/// </summary>
public static class ThirdPartyLogisticsPermissions
{
    /// <summary>The sub-namespace every MOD-0179 key starts with — and no MOD-0178 key does (pack §14, AC-7).</summary>
    public const string Prefix = "warehouse.third-party-logistics.";

    /// <summary>Partner list and detail (with the thresholds).</summary>
    public const string PartnersRead = "warehouse.third-party-logistics.partners.read";

    /// <summary>Link a business partner as a 3PL partner.</summary>
    public const string PartnersCreate = "warehouse.third-party-logistics.partners.create";

    /// <summary>Edit a partner link (warehouses, responsible user, contract note).</summary>
    public const string PartnersUpdate = "warehouse.third-party-logistics.partners.update";

    /// <summary>Activate a suspended partner (Tier 2; reason required).</summary>
    public const string PartnersActivate = "warehouse.third-party-logistics.partners.activate";

    /// <summary>Suspend an active partner (Tier 2; reason required).</summary>
    public const string PartnersDeactivate = "warehouse.third-party-logistics.partners.deactivate";

    /// <summary>Channel list and detail (secret-free).</summary>
    public const string ChannelsRead = "warehouse.third-party-logistics.channels.read";

    /// <summary>Create, edit, open and close a channel (Tier 3).</summary>
    public const string ChannelsConfigure = "warehouse.third-party-logistics.channels.configure";

    /// <summary>Mapping list.</summary>
    public const string MappingsRead = "warehouse.third-party-logistics.mappings.read";

    /// <summary>Create, edit and deactivate a mapping.</summary>
    public const string MappingsUpdate = "warehouse.third-party-logistics.mappings.update";

    /// <summary>Read the threshold settings page (its screen is DL-3; DL-1 declares the key, no endpoint enforces it yet).</summary>
    public const string SettingsRead = "warehouse.third-party-logistics.settings.read";

    /// <summary>Write a partner's thresholds (Tier 3; M-2).</summary>
    public const string SettingsConfigure = "warehouse.third-party-logistics.settings.configure";

    /// <summary>The keys of DL-1 (pack §14 "Dilim" column) — exactly the manifest's.</summary>
    public static readonly IReadOnlyList<string> Dl1 =
    [
        PartnersRead, PartnersCreate, PartnersUpdate, PartnersActivate, PartnersDeactivate, ChannelsRead, ChannelsConfigure, MappingsRead, MappingsUpdate,
        SettingsRead, SettingsConfigure
    ];

    /// <summary>The DL-1 keys no endpoint enforces yet: declared for the DL-3 settings page (CT decision B-1).</summary>
    public static readonly IReadOnlyList<string> DeclaredWithoutEndpoint = [SettingsRead];

    /// <summary>Every key declared so far.</summary>
    public static IReadOnlyList<string> Implemented => Dl1;
}
