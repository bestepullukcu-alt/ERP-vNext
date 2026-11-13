using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.InventoryService.Api.ModuleRegistration;
using Diten.InventoryService.Infrastructure.Authorization;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// MOD-0182 Barcode/RFID self-registration manifest (pack §14): module code <c>BARCODE-RFID</c> (= the central audit records' source module,
/// <c>BarcodeCentralAudit.Module</c>), SortOrder 182, sub-namespace <c>warehouse.barcode.*</c> ONLY — none of MOD-0178's <c>warehouse.*</c>
/// keys.
/// <para><b>DL-1</b> has no page (the 0178 DL-1 / 0181 DL-1 / 0180 DL-1 "sayfasız ilk dilim" pattern): the enforced keys are
/// <c>ApiPermissions</c>. The pages <c>SCANEVENTS</c>, <c>SCANDEVICES</c>, <c>BARCODESETTINGS</c> and <c>SUPERVISORPIN</c> (DL-2) take their
/// keys over with their screens; <c>warehouse.barcode.scans.create</c> stays an API permission (its screen is the mobile app).</para>
/// </summary>
public sealed class BarcodeRfidManifestProvider : IModuleManifestProvider
{
    // a literal (the Web nav guard reads the manifest SOURCE and resolves literal constants only); the barcode architecture tests hold it equal
    // to BarcodeCentralAudit.Module
    public const string ModuleCode = "BARCODE-RFID";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: ModuleCode,
            ModuleName: "Barcode/RFID",
            DisplayName: "Barcode/RFID",
            Domain: "SUPPLYCHAINEXECUTION",
            Service: "Inventory",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 182,
            Pages: [],
            ApiPermissions:
            [
                new ModuleManifestPermission(BarcodePermissions.ScansCreate, "Send scans, the device heartbeat and a supervisor override", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.ScanEventsRead, "Read scan events", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.ScanOverridesApprove, "Be a supervisor: set the own override PIN", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.DevicesRead, "Read scan devices and their health", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.DevicesCreate, "Register and pair a scan device", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.DevicesUpdate, "Edit a scan device", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.DevicesActivate, "Approve or re-activate a scan device", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.DevicesDeactivate, "Block a scan device", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.SettingsRead, "Read the barcode settings", "Tenant"),
                new ModuleManifestPermission(BarcodePermissions.SettingsConfigure, "Configure the barcode settings", "Tenant")
            ]);
}
