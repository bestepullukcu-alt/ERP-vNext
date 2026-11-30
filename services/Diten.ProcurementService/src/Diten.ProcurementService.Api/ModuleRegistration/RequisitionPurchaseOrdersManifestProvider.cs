using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.ProcurementService.Api.ModuleRegistration;

/// <summary>
/// MOD-0141 Requisition &amp; Purchase Orders self-registration manifest. Mirrors the frontend (module-self-registration
/// standard §2): one page per Diten.Web view-route of <c>RequisitionsController</c> and <c>PurchaseOrdersController</c>
/// (List, Create, Edit/{id}, Details/{id}), routes verbatim, and one action per button the screens draw. Every key is a
/// verbatim <c>[HasPermission]</c> key of the API <c>RequisitionsController</c> / <c>PurchaseOrdersController</c> (pack §14).
/// The API has no update endpoint for either record (the Web Edit POST answers "not supported"), so the Edit pages gate
/// on <c>.read</c> and carry no Save action — no <c>.update</c> key is invented. Add-New / Quick View / Back navigate;
/// they are not actions (Golden Compact pattern).
/// </summary>
public sealed class RequisitionPurchaseOrdersManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "procurement-requisition-po",
            ModuleName: "Requisition & Purchase Orders",
            DisplayName: "Requisitions & Purchase Orders",
            Domain: "Procurement",
            Service: "Procurement",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 141,
            Icon: "bx-clipboard",
            Pages:
            [
                // ── Requisitions ──
                new ModuleManifestPage(
                    PageCode: "REQUISITIONS",
                    DisplayName: "Requisitions",
                    RoutePath: "/Requisitions",
                    RequiredPermission: "procurement.requisitions.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.requisitions.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.requisitions.delete", "RowAction", 20, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "REQUISITIONCREATE",
                    DisplayName: "Create Requisition",
                    RoutePath: "/Requisitions/Create",
                    RequiredPermission: "procurement.requisitions.create",
                    ParentPageCode: "REQUISITIONS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 11,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.requisitions.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "REQUISITIONEDIT",
                    DisplayName: "Edit Requisition",
                    RoutePath: "/Requisitions/Edit/{id}",
                    RequiredPermission: "procurement.requisitions.read",
                    ParentPageCode: "REQUISITIONS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 12,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "REQUISITIONDETAILS",
                    DisplayName: "Requisition Details",
                    RoutePath: "/Requisitions/Details/{id}",
                    RequiredPermission: "procurement.requisitions.read",
                    ParentPageCode: "REQUISITIONS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 13,
                    Actions:
                    [
                        new ModuleManifestAction("SUBMIT", "Submit", "procurement.requisitions.submit", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),

                // ── Purchase Orders ──
                new ModuleManifestPage(
                    PageCode: "PURCHASEORDERS",
                    DisplayName: "Purchase Orders",
                    RoutePath: "/PurchaseOrders",
                    RequiredPermission: "procurement.purchase-orders.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 20,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.purchase-orders.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.purchase-orders.delete", "RowAction", 20, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "PURCHASEORDERCREATE",
                    DisplayName: "Create Purchase Order",
                    RoutePath: "/PurchaseOrders/Create",
                    RequiredPermission: "procurement.purchase-orders.create",
                    ParentPageCode: "PURCHASEORDERS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 21,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.purchase-orders.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "PURCHASEORDEREDIT",
                    DisplayName: "Edit Purchase Order",
                    RoutePath: "/PurchaseOrders/Edit/{id}",
                    RequiredPermission: "procurement.purchase-orders.read",
                    ParentPageCode: "PURCHASEORDERS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 22,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "PURCHASEORDERDETAILS",
                    DisplayName: "Purchase Order Details",
                    RoutePath: "/PurchaseOrders/Details/{id}",
                    RequiredPermission: "procurement.purchase-orders.read",
                    ParentPageCode: "PURCHASEORDERS",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 23,
                    Actions:
                    [
                        new ModuleManifestAction("APPROVE", "Approve", "procurement.purchase-orders.approve", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ])
            ]);
}
