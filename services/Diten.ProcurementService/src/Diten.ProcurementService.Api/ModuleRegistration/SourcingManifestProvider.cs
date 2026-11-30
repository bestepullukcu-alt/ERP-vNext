using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.ProcurementService.Api.ModuleRegistration;

/// <summary>
/// MOD-0145 Sourcing (RFQ/RFP) self-registration manifest. One page per Diten.Web <c>SourcingController</c> view-route
/// (List, Create, Edit/{id}, Details/{id}), routes verbatim; one action per button the screens draw — the list's
/// row/bulk Delete and the Details page's state-driven Publish, Submit Bid and Award (pack §11). Keys are the verbatim
/// <c>[HasPermission]</c> keys of the API <c>SourcingController</c> (pack §14: read, create, publish, bid, award, delete,
/// bulk-delete). An RFx has no update endpoint (managed through publish / bid / award), so the Edit page gates on
/// <c>.read</c> and carries no Save action.
/// </summary>
public sealed class SourcingManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "procurement-sourcing",
            ModuleName: "Sourcing (RFQ/RFP)",
            DisplayName: "Sourcing",
            Domain: "Procurement",
            Service: "Procurement",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 145,
            Icon: "bx-collection",
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "SOURCING",
                    DisplayName: "Sourcing",
                    RoutePath: "/Sourcing",
                    RequiredPermission: "procurement.sourcing.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.sourcing.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.sourcing.delete", "RowAction", 20, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "SOURCINGCREATE",
                    DisplayName: "Create RFx",
                    RoutePath: "/Sourcing/Create",
                    RequiredPermission: "procurement.sourcing.create",
                    ParentPageCode: "SOURCING",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 11,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.sourcing.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "SOURCINGEDIT",
                    DisplayName: "Edit RFx",
                    RoutePath: "/Sourcing/Edit/{id}",
                    RequiredPermission: "procurement.sourcing.read",
                    ParentPageCode: "SOURCING",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 12,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "SOURCINGDETAILS",
                    DisplayName: "RFx Details",
                    RoutePath: "/Sourcing/Details/{id}",
                    RequiredPermission: "procurement.sourcing.read",
                    ParentPageCode: "SOURCING",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 13,
                    Actions:
                    [
                        new ModuleManifestAction("PUBLISH", "Publish", "procurement.sourcing.publish", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("BID", "Submit Bid", "procurement.sourcing.bid", "Toolbar", 20, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("AWARD", "Award", "procurement.sourcing.award", "Toolbar", 30, IsDangerous: true, IsToolbarAction: true, IsRowAction: false)
                    ])
            ]);
}
