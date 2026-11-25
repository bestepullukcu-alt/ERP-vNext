using Diten.BuildingBlocks.ModuleRegistration.Abstractions;

namespace Diten.ProcurementService.Api.ModuleRegistration;

/// <summary>
/// MOD-0143 Invoice Capture &amp; 3-Way Match self-registration manifest. One page per Diten.Web
/// <c>InvoiceMatchController</c> view-route (List, Create, Edit/{id}, Details/{id}), routes verbatim; one action per button
/// the screens draw — the list's row Resolve (only on an open exception) and Delete, its bulk Delete, the Details page's
/// Run Match and Resolve. Keys are the verbatim <c>[HasPermission]</c> keys of the API <c>InvoiceMatchController</c>
/// (pack §14: read, create, match, resolve-exception, delete, bulk-delete). An invoice is corrected by re-matching or
/// resolving, never edited (no update endpoint), so the Edit page gates on <c>.read</c> and carries no Save action.
/// </summary>
public sealed class InvoiceMatchManifestProvider : IModuleManifestProvider
{
    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "procurement-invoice-match",
            ModuleName: "Invoice Capture & 3-Way Match",
            DisplayName: "Invoice Match",
            Domain: "Procurement",
            Service: "Procurement",
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true,
            SortOrder: 143,
            Icon: "bx-check-double",
            Pages:
            [
                new ModuleManifestPage(
                    PageCode: "INVOICEMATCH",
                    DisplayName: "Invoice Capture & 3-Way Match",
                    RoutePath: "/InvoiceMatch",
                    RequiredPermission: "procurement.invoice-match.read",
                    ParentPageCode: null,
                    IsNavigationVisible: true,
                    PageType: "List",
                    SortOrder: 10,
                    Actions:
                    [
                        new ModuleManifestAction("BULKDELETE", "Bulk Delete", "procurement.invoice-match.bulk-delete", "Toolbar", 10, IsDangerous: true, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("RESOLVE", "Resolve Exception", "procurement.invoice-match.resolve-exception", "RowAction", 20, IsDangerous: false, IsToolbarAction: false, IsRowAction: true),
                        new ModuleManifestAction("DELETE", "Delete", "procurement.invoice-match.delete", "RowAction", 30, IsDangerous: true, IsToolbarAction: false, IsRowAction: true)
                    ]),
                new ModuleManifestPage(
                    PageCode: "INVOICEMATCHCREATE",
                    DisplayName: "Capture Invoice",
                    RoutePath: "/InvoiceMatch/Create",
                    RequiredPermission: "procurement.invoice-match.create",
                    ParentPageCode: "INVOICEMATCH",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 11,
                    Actions:
                    [
                        new ModuleManifestAction("SAVE", "Save", "procurement.invoice-match.create", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ]),
                new ModuleManifestPage(
                    PageCode: "INVOICEMATCHEDIT",
                    DisplayName: "Edit Invoice",
                    RoutePath: "/InvoiceMatch/Edit/{id}",
                    RequiredPermission: "procurement.invoice-match.read",
                    ParentPageCode: "INVOICEMATCH",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 12,
                    Actions: []),
                new ModuleManifestPage(
                    PageCode: "INVOICEMATCHDETAILS",
                    DisplayName: "Invoice Details",
                    RoutePath: "/InvoiceMatch/Details/{id}",
                    RequiredPermission: "procurement.invoice-match.read",
                    ParentPageCode: "INVOICEMATCH",
                    IsNavigationVisible: false,
                    PageType: "Detail",
                    SortOrder: 13,
                    Actions:
                    [
                        new ModuleManifestAction("MATCH", "Run 3-Way Match", "procurement.invoice-match.match", "Toolbar", 10, IsDangerous: false, IsToolbarAction: true, IsRowAction: false),
                        new ModuleManifestAction("RESOLVE", "Resolve Exception", "procurement.invoice-match.resolve-exception", "Toolbar", 20, IsDangerous: false, IsToolbarAction: true, IsRowAction: false)
                    ])
            ]);
}
