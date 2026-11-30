using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.InventoryService.Api.ModuleRegistration;
using Diten.InventoryService.Infrastructure.Authorization;

namespace Diten.InventoryService.Api.WavePlanning;

/// <summary>
/// MOD-0180 Wave Planning self-registration manifest (pack §14): module code <c>WAVE-PLANNING</c> (= the central audit records' source module,
/// <c>WaveCentralAudit.Module</c>), SortOrder 180, sub-namespace <c>warehouse.waves.*</c> ONLY — none of MOD-0178's <c>warehouse.*</c> keys.
/// <para><b>DL-4</b>: the pages <c>WAVES</c> (menu), <c>WAVEDETAIL</c> (not in the menu — opened from a wave), <c>WAVEPLANNER</c> (menu) and
/// <c>WAVEEXCEPTIONS</c> (menu) carry the keys their screens enforce — one action per real button, no delete (G-0180-01).
/// <c>warehouse.waves.settings.configure</c> is the ONLY API permission (no settings screen in v1, Q-6 = B — pack AC-48).</para>
/// <para><b>DL-5</b>: the page <c>WAVEKPIS</c> (menu — its OWN page, D-16) with <c>warehouse.waves.kpis.read</c>, and its one button — the CSV —
/// with <c>warehouse.waves.kpis.export</c>.</para>
/// </summary>
public sealed class WavePlanningManifestProvider : IModuleManifestProvider
{
    // a literal (the Web nav guard reads the manifest SOURCE and resolves literal constants only); the wave architecture tests hold it equal to
    // WaveCentralAudit.Module
    public const string ModuleCode = "WAVE-PLANNING";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: ModuleCode,
            ModuleName: "Wave Planning",
            DisplayName: "Wave Planning",
            Domain: "SUPPLYCHAINEXECUTION",
            Service: "Inventory",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 180,
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "WAVES",
                    DisplayName: "Wave dashboard",
                    RoutePath: "/Warehouse/Waves",
                    RequiredPermission: WavePermissions.Read,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("WAVE_CREATE", "New wave", WavePermissions.Create, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("WAVE_UPDATE", "Edit a draft wave and its orders", WavePermissions.Update, "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("WAVE_RELEASE", "Release wave", WavePermissions.Release, "RowAction", 30, IsDangerous: true, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("WAVE_CANCEL", "Cancel a draft wave", WavePermissions.Cancel, "RowAction", 40, IsDangerous: true, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("WAVE_RECALL", "Recall the remaining tasks", WavePermissions.Recall, "RowAction", 50, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "WAVEDETAIL",
                    DisplayName: "Wave detail",
                    RoutePath: "/Warehouse/Waves/Details/{waveId}",
                    RequiredPermission: WavePermissions.Read,
                    ParentPageCode: "WAVES",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 20,
                    Actions:
                    [
                        new ModuleManifestAction("WAVE_DETAIL_RELEASE", "Release wave", WavePermissions.Release, "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("WAVE_DETAIL_CANCEL", "Cancel a draft wave", WavePermissions.Cancel, "Toolbar", 20, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("WAVE_DETAIL_RECALL", "Recall the remaining tasks", WavePermissions.Recall, "Toolbar", 30, IsDangerous: true, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "WAVEPLANNER",
                    DisplayName: "Wave planner",
                    RoutePath: "/Warehouse/WavePlanner",
                    RequiredPermission: WavePermissions.Read,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "Workspace",
                    SortOrder: 30,
                    Actions:
                    [
                        new ModuleManifestAction("WAVE_PLANNER_ORDERS", "Add and remove orders of a draft wave", WavePermissions.Update, "RowAction", 10, IsDangerous: false, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "WAVEEXCEPTIONS",
                    DisplayName: "Wave exceptions",
                    RoutePath: "/Warehouse/WaveExceptions",
                    RequiredPermission: WavePermissions.ExceptionsRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 40,
                    Actions:
                    [
                        new ModuleManifestAction("WAVE_EXCEPTION_RESOLVE", "Resolve a wave exception", WavePermissions.ExceptionsResolve, "RowAction", 10, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "WAVEKPIS",
                    DisplayName: "Wave performance",
                    RoutePath: "/Warehouse/WaveKpis",
                    RequiredPermission: WavePermissions.KpisRead,
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "Dashboard",
                    SortOrder: 50,
                    Actions:
                    [
                        new ModuleManifestAction("WAVE_KPI_EXPORT", "Export the performance series as CSV", WavePermissions.KpisExport, "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ])
            ],
            ApiPermissions:
            [
                // no settings screen in v1 (Q-6 = B): the one key that is enforced on an endpoint and belongs to no page
                new ModuleManifestPermission(WavePermissions.SettingsConfigure, "Configure the warehouse wave setting", "Tenant")
            ]);
}
