using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.ProcurementService.Api.ModuleRegistration;

/// <summary>
/// MOD-0142 Receiving (GRN) self-registration manifest. One page per Diten.Web <c>GrnController</c> view-route (List,
/// Create, Edit/{id}, Details/{id}), routes verbatim; one action per button the screens draw. Keys are the verbatim
/// <c>[HasPermission]</c> keys of the API <c>GrnController</c> (pack §14: read, create, delete, bulk-delete, reverse).
/// A posted GRN is corrected by reversal, never edited (no update endpoint), so the Edit page gates on <c>.read</c> and
/// carries no Save action. Reverse is dangerous (it posts a reversing INVENTORY movement).
/// </summary>
public sealed class ReceivingGrnManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "procurement-grn",
            ModuleName: "Receiving (GRN)",
            DisplayName: "Receiving (GRN)",
            Domain: "Procurement",
            Service: "Procurement",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 142,
            Icon: "bx-package",
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "GRN",
                    DisplayName: "Receiving (GRN)",
                    RoutePath: "/Grn",
                    RequiredPermission: "procurement.grn.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.grn.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.grn.delete", "RowAction", 20, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "GRNCREATE",
                    DisplayName: "Create GRN",
                    RoutePath: "/Grn/Create",
                    RequiredPermission: "procurement.grn.create",
                    ParentPageCode: "GRN",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 11,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.grn.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "GRNEDIT",
                    DisplayName: "Edit GRN",
                    RoutePath: "/Grn/Edit/{id}",
                    RequiredPermission: "procurement.grn.read",
                    ParentPageCode: "GRN",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 12,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "GRNDETAILS",
                    DisplayName: "GRN Details",
                    RoutePath: "/Grn/Details/{id}",
                    RequiredPermission: "procurement.grn.read",
                    ParentPageCode: "GRN",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 13,
                    Actions:
                    [
                        new ModuleManifestAction("REVERSE", "Reverse", "procurement.grn.reverse", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false)
                    ])
            ]);
}
