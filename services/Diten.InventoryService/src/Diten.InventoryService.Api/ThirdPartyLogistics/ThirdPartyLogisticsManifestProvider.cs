using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.InventoryService.Api.ModuleRegistration;
using Diten.InventoryService.Infrastructure.Authorization;

namespace Diten.InventoryService.Api.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 3PL Integration self-registration manifest (pack §14): module code <c>THIRD-PARTY-LOGISTICS</c> (= the central audit records'
/// source module, <c>ThirdPartyCentralAudit.Module</c>), SortOrder 179, sub-namespace <c>warehouse.third-party-logistics.*</c> ONLY — none
/// of MOD-0178's <c>warehouse.*</c> keys.
/// <para><b>DL-1</b> has no page (the 0178 / 0181 / 0180 / 0182 "sayfasız ilk dilim" pattern): the keys are <c>ApiPermissions</c>. The
/// pages <c>TPLHEALTH</c>, <c>TPLCHANNELS</c>, <c>TPLMAPPINGS</c>, <c>TPLMESSAGES</c>, <c>TPLEXCEPTIONS</c> and <c>TPLSETTINGS</c> (DL-3)
/// and <c>TPLRECON</c> (DL-8) take their keys over with their screens.</para>
/// </summary>
public sealed class ThirdPartyLogisticsManifestProvider : IModuleManifestProvider
{
    // a literal (the Web nav guard reads the manifest SOURCE and resolves literal constants only); the 3PL architecture tests hold it equal
    // to ThirdPartyCentralAudit.Module
    public const string ModuleCode = "THIRD-PARTY-LOGISTICS";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: ModuleCode,
            ModuleName: "3PL Integration",
            DisplayName: "3PL Integration",
            Domain: "SUPPLYCHAINEXECUTION",
            Service: "Inventory",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 179,
            Pages: [],
            ApiPermissions:
            [
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.PartnersRead, "Read 3PL partners and their thresholds", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.PartnersCreate, "Link a business partner as a 3PL partner", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.PartnersUpdate, "Edit a 3PL partner link", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.PartnersActivate, "Activate a suspended 3PL partner", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.PartnersDeactivate, "Suspend a 3PL partner", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.ChannelsRead, "Read 3PL channels (without secrets)", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.ChannelsConfigure, "Create, edit, open and close a 3PL channel", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.MappingsRead, "Read 3PL mappings", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.MappingsUpdate, "Create, edit and deactivate a 3PL mapping", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.SettingsRead, "Read the 3PL threshold settings", "Tenant"),
                new ModuleManifestPermission(ThirdPartyLogisticsPermissions.SettingsConfigure, "Configure the 3PL thresholds of a partner", "Tenant")
            ]);
}
