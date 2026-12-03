using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.InventoryService.Api.ModuleRegistration;
using Diten.InventoryService.Infrastructure.Authorization;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// MOD-0182 Barcode/RFID self-registration manifest (pack §14): module code <c>BARCODE-RFID</c> (= the central audit records' source module,
/// <c>BarcodeCentralAudit.Module</c>), SortOrder 182, sub-namespace <c>warehouse.barcode.*</c> ONLY — none of MOD-0178's <c>warehouse.*</c>
/// keys.
/// <para><b>DL-2</b> (pack §14): the four Web pages <c>SCANEVENTS</c>, <c>SCANDEVICES</c>, <c>BARCODESETTINGS</c> and <c>SUPERVISORPIN</c>
/// carry their keys; <c>warehouse.barcode.scans.create</c> stays an API permission (its screen is the mobile app). No new key.</para>
/// <para><b>DL-4</b> (pack §14): <c>LABELTEMPLATES</c> (templates; create / update / activate / deactivate actions) and <c>LABELPRINTS</c>
/// (print jobs; the new-print action — the preview needs the same key). Seven keys, no new verb.</para>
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
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "SCANEVENTS",
                    DisplayName: "Scan events",
                    RoutePath: "/Warehouse/ScanEvents",
                    RequiredPermission: BarcodePermissions.ScanEventsRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "SCANDEVICES",
                    DisplayName: "Scan devices",
                    RoutePath: "/Warehouse/ScanDevices",
                    RequiredPermission: BarcodePermissions.DevicesRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 20,
                    Actions:
                    [
                        new ModuleManifestAction("SCAN_DEVICE_CREATE", "Register scan device", BarcodePermissions.DevicesCreate, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("SCAN_DEVICE_UPDATE", "Edit scan device", BarcodePermissions.DevicesUpdate, "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("SCAN_DEVICE_ACTIVATE", "Approve or re-activate scan device", BarcodePermissions.DevicesActivate, "RowAction", 30, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("SCAN_DEVICE_DEACTIVATE", "Block scan device", BarcodePermissions.DevicesDeactivate, "RowAction", 40, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "BARCODESETTINGS",
                    DisplayName: "Barcode settings",
                    RoutePath: "/Warehouse/BarcodeSettings",
                    RequiredPermission: BarcodePermissions.SettingsRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "Form",
                    SortOrder: 30,
                    Actions:
                    [
                        new ModuleManifestAction("BARCODE_SETTINGS_CONFIGURE", "Configure barcode settings", BarcodePermissions.SettingsConfigure, "Form", 10, IsDangerous: false, IsToolbarAction: false, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "SUPERVISORPIN",
                    DisplayName: "Supervisor PIN",
                    RoutePath: "/Warehouse/SupervisorPin",
                    RequiredPermission: BarcodePermissions.ScanOverridesApprove,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "Form",
                    SortOrder: 40,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "LABELTEMPLATES",
                    DisplayName: "Label templates",
                    RoutePath: "/Warehouse/LabelTemplates",
                    RequiredPermission: BarcodePermissions.LabelTemplatesRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 50,
                    Actions:
                    [
                        new ModuleManifestAction("LABEL_TEMPLATE_CREATE", "Create label template", BarcodePermissions.LabelTemplatesCreate, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("LABEL_TEMPLATE_UPDATE", "Edit label template", BarcodePermissions.LabelTemplatesUpdate, "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("LABEL_TEMPLATE_ACTIVATE", "Activate label template", BarcodePermissions.LabelTemplatesActivate, "RowAction", 30, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("LABEL_TEMPLATE_DEACTIVATE", "Deactivate label template", BarcodePermissions.LabelTemplatesDeactivate, "RowAction", 40, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "LABELPRINTS",
                    DisplayName: "Label prints",
                    RoutePath: "/Warehouse/LabelPrints",
                    RequiredPermission: BarcodePermissions.LabelPrintsRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 60,
                    Actions:
                    [
                        new ModuleManifestAction("LABEL_PRINT_CREATE", "Print or reprint labels", BarcodePermissions.LabelPrintsCreate, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ])
            ],
            ApiPermissions:
            [
                new ModuleManifestPermission(BarcodePermissions.ScansCreate, "Send scans, the device heartbeat and a supervisor override", "Tenant")
            ]);
}
