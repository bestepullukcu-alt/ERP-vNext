using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.ProcurementService.Api.ModuleRegistration;

/// <summary>
/// MOD-0144 Contracting &amp; Clause Library self-registration manifest. One page per Diten.Web <c>ContractsController</c>
/// view-route (List, Create, Edit/{id}, Details/{id}), routes verbatim; one action per button the screens draw — the
/// list's row/bulk Delete and the Clause Library's "Add clause" (drawn on the list page), Create/Edit Save, and the
/// Details page's Activate and Terminate. Keys are the verbatim <c>[HasPermission]</c> keys of the API
/// <c>ContractsController</c> (pack §14: contracts read/create/update/activate/delete/bulk-delete, clauses read/create;
/// terminate is enforced with <c>contracts.update</c>). The Details "Edit" button navigates to the Edit page (no action).
/// <c>procurement.clauses.read</c> gates the Clause Library SECTION of the list page and its JSON proxy — a section of
/// one route, not a route and not a button (standard §2a) — so it reaches the permission catalogue as an API permission.
/// </summary>
public sealed class ContractingManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "procurement-contracts",
            ModuleName: "Contracting & Clause Library",
            DisplayName: "Contracts",
            Domain: "Procurement",
            Service: "Procurement",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 144,
            Icon: "bx-file",
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "CONTRACTS",
                    DisplayName: "Contracting & Clause Library",
                    RoutePath: "/Contracts",
                    RequiredPermission: "procurement.contracts.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.contracts.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("ADDCLAUSE", "Add Clause", "procurement.clauses.create", "Toolbar", 20, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.contracts.delete", "RowAction", 30, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "CONTRACTCREATE",
                    DisplayName: "Create Contract",
                    RoutePath: "/Contracts/Create",
                    RequiredPermission: "procurement.contracts.create",
                    ParentPageCode: "CONTRACTS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 11,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.contracts.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "CONTRACTEDIT",
                    DisplayName: "Edit Contract",
                    RoutePath: "/Contracts/Edit/{id}",
                    RequiredPermission: "procurement.contracts.update",
                    ParentPageCode: "CONTRACTS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 12,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.contracts.update", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "CONTRACTDETAILS",
                    DisplayName: "Contract Details",
                    RoutePath: "/Contracts/Details/{id}",
                    RequiredPermission: "procurement.contracts.read",
                    ParentPageCode: "CONTRACTS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 13,
                    Actions:
                    [
                        new ModuleManifestAction("ACTIVATE", "Activate", "procurement.contracts.activate", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("TERMINATE", "Terminate", "procurement.contracts.update", "Toolbar", 20, IsDangerous: true, IsToolbarAction: true, IsRowAction: false)
                    ])
            ],
            ApiPermissions:
            [
                new ModuleManifestPermission("procurement.clauses.read", "Clause library (read)", Scope: "Tenant")
            ]);
}
