using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Contracts;

namespace Diten.Platform.Application.Features.Leave.SelfRegistration;

/// <summary>
/// MOD-0280-FU02 — the leave module's self-registration: an entitlement-gated catalog module in the "Human Capital" domain.
/// A page enters with the slice that brings its first key and stays out of the menu until its screen exists. Shared tests
/// read this file's TEXT: the module code stays a literal, and every row names its permission constant directly.
/// </summary>
public sealed class LeaveManifestProvider : IModuleManifestProvider
{
    public const string PageTypes = "LEAVETYPES";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "leave",
            ModuleName: "Leave",
            DisplayName: "İzin / Leave",
            Domain: "Human Capital",
            Service: "DitenPlatform",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 65,
            Icon: "bx-calendar-minus",
            IsBaseline: false,
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: PageTypes,
                    DisplayName: "Leave Types",
                    RoutePath: "/Leave/Types",
                    RequiredPermission: LeavePermissions.TypesManage,
                    ParentPageCode: null,
                    IsNavigationVisible: false,
                    PageType: "List",
                    SortOrder: 40,
                    Actions:
                    [
                        new ModuleManifestAction("CREATE", "Create Leave Type", LeavePermissions.TypesManage,
                            "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("UPDATE", "Edit Leave Type", LeavePermissions.TypesManage,
                            "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("ACTIVATE", "Activate Leave Type", LeavePermissions.TypesManage,
                            "RowAction", 30, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("DEACTIVATE", "Deactivate Leave Type", LeavePermissions.TypesManage,
                            "RowAction", 40, IsDangerous: false, IsToolbarAction: false, IsRowAction: true)
                    ])
            ],
            ApiPermissions:
            [
                // No page asks for it: the request form reads the active types with it.
                new ModuleManifestPermission(LeavePermissions.TypesRead, "Read active leave types", "Tenant")
            ]);
}
