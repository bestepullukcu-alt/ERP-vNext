using System.Reflection;
using System.Text.RegularExpressions;
using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.ProcurementService.Api.Controllers;
using Diten.ProcurementService.Api.ModuleRegistration;
using Diten.ProcurementService.Api.Tests.Suppliers.Contract;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Infrastructure.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.ModuleRegistration;

/// <summary>
/// MOD-0141…0145 self-registration manifests (module-self-registration-standard §2, §3), measured against the SHIPPING code
/// in both directions — never against a list typed here:
/// <list type="number">
/// <item>every page / action key is a key the module's API controllers enforce with <c>[HasPermission]</c>, and every key
/// they enforce is reachable from the manifest (page, action or API permission) — no invented key, no unreachable key;</item>
/// <item>every Diten.Web view-route of the module's frontend controllers is a manifest page, verbatim, and nothing else is;</item>
/// <item>every button the list / details screens draw (JS row actions, the bulk bar, Razor <c>Perms.Has</c> buttons) is an
/// action on the page that draws it, and every action is such a button;</item>
/// <item>identity: six distinct module codes, unique page codes / routes, one nav entry per list, tenant routes only;</item>
/// <item>the REAL host (<c>Program.cs</c> DI) registers all six providers — remove one registration and this is red.</item>
/// </list>
/// </summary>
public sealed class ProcurementModuleManifestsTests
{
    private static readonly string WebRoot = Path.Combine(SupplierContractChecks.RepoRoot, "frontend", "Diten.Web");

    // One row per screen: the module's provider, the Web controller / view / JS folder name, the list page code, the API
    // controller that enforces the screen's keys, and the Details page code.
    private sealed record Screen(IModuleManifestProvider Provider, string Name, string ListPage, string DetailsPage, Type ApiController);

    private static readonly Screen[] Screens =
    [
        new(new RequisitionPurchaseOrdersManifestProvider(), "Requisitions", "REQUISITIONS", "REQUISITIONDETAILS", typeof(RequisitionsController)),
        new(new RequisitionPurchaseOrdersManifestProvider(), "PurchaseOrders", "PURCHASEORDERS", "PURCHASEORDERDETAILS", typeof(PurchaseOrdersController)),
        new(new ReceivingGrnManifestProvider(), "Grn", "GRN", "GRNDETAILS", typeof(GrnController)),
        new(new InvoiceMatchManifestProvider(), "InvoiceMatch", "INVOICEMATCH", "INVOICEMATCHDETAILS", typeof(InvoiceMatchController)),
        new(new ContractingManifestProvider(), "Contracts", "CONTRACTS", "CONTRACTDETAILS", typeof(ContractsController)),
        new(new SourcingManifestProvider(), "Sourcing", "SOURCING", "SOURCINGDETAILS", typeof(SourcingController))
    ];

    private static readonly IModuleManifestProvider[] NewProviders =
    [
        new RequisitionPurchaseOrdersManifestProvider(),
        new ReceivingGrnManifestProvider(),
        new InvoiceMatchManifestProvider(),
        new ContractingManifestProvider(),
        new SourcingManifestProvider()
    ];

    // JS row-action key / bulk-bar key → manifest ActionCode. quickView opens a read-only panel (navigation, no action).
    private static readonly Dictionary<string, string> ListActionOfKey = new(StringComparer.Ordinal)
    {
        ["delete"] = "DELETE",
        ["resolve"] = "RESOLVE"
    };

    public static TheoryData<string> ScreenNames => new(Screens.Select(s => s.Name));

    public static TheoryData<string> ModuleCodes => new(NewProviders.Select(p => p.GetManifest().ModuleCode));

    [Theory]
    [MemberData(nameof(ModuleCodes))]
    public void Every_manifest_key_is_enforced_and_every_enforced_key_is_declared(string moduleCode)
    {
        var manifest = NewProviders.Select(p => p.GetManifest()).Single(m => m.ModuleCode == moduleCode);
        var enforced = Screens.Where(s => s.Provider.GetManifest().ModuleCode == moduleCode)
            .SelectMany(s => EnforcedKeys(s.ApiController))
            .ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(enforced);

        var pageAndAction = manifest.Pages.Select(p => p.RequiredPermission)
            .Concat(manifest.Pages.SelectMany(p => p.Actions).Select(a => a.PermissionKey))
            .ToList();
        var api = (manifest.ApiPermissions ?? []).Select(p => p.PermissionKey).ToList();

        Assert.All(pageAndAction.Concat(api), key => Assert.True(enforced.Contains(key), $"{moduleCode}: '{key}' is declared but no [HasPermission] enforces it"));
        var reachable = pageAndAction.Concat(api).ToHashSet(StringComparer.Ordinal);
        Assert.All(enforced, key => Assert.True(reachable.Contains(key), $"{moduleCode}: [HasPermission({key})] is enforced but the manifest never declares it"));

        // API-only means no UI (standard §2d), and the scope is declared Tenant (these are tenant screens).
        Assert.All(manifest.ApiPermissions ?? [], p =>
        {
            Assert.Equal("Tenant", p.Scope);
            Assert.DoesNotContain(p.PermissionKey, pageAndAction);
        });
    }

    [Theory]
    [MemberData(nameof(ScreenNames))]
    public void Every_frontend_view_route_is_a_manifest_page_and_nothing_else_is(string name)
    {
        var screen = Screens.Single(s => s.Name == name);
        var source = File.ReadAllText(Path.Combine(WebRoot, "Controllers", $"{name}Controller.cs"));
        var prefix = Regex.Match(source, @"\[Route\(""(?<prefix>[^""]+)""\)\]").Groups["prefix"].Value;
        Assert.Equal(name, prefix);

        // A GET action is a view-route when its body (up to the next [Http…] attribute) renders a View(.
        var routes = new HashSet<string>(StringComparer.Ordinal);
        var gets = Regex.Matches(source, @"\[HttpGet\(""(?<segment>[^""]*)""\)\]");
        foreach (Match get in gets)
        {
            var next = source.IndexOf("[Http", get.Index + get.Length, StringComparison.Ordinal);
            var body = source[get.Index..(next < 0 ? source.Length : next)];
            if (body.Contains("View($\"{ViewRoot}", StringComparison.Ordinal))
            {
                var segment = get.Groups["segment"].Value;
                routes.Add("/" + prefix + (segment.Length == 0 ? string.Empty : "/" + segment));
            }
        }

        Assert.Equal(4, routes.Count); // List, Create, Edit/{id}, Details/{id} — the compact set (packs §11)
        var pages = screen.Provider.GetManifest().Pages
            .Where(p => p.PageCode == screen.ListPage || p.ParentPageCode == screen.ListPage)
            .Select(p => p.RoutePath);
        Assert.Equal(routes.OrderBy(r => r, StringComparer.Ordinal), pages.OrderBy(r => r, StringComparer.Ordinal));
    }

    [Theory]
    [MemberData(nameof(ScreenNames))]
    public void Every_drawn_button_is_an_action_on_its_page_and_every_action_is_a_drawn_button(string name)
    {
        var screen = Screens.Single(s => s.Name == name);
        var manifest = screen.Provider.GetManifest();
        var views = Path.Combine(WebRoot, "Views", "Procurement", name);

        // List page: JS row actions (minus quickView) + the bulk bar's Key (always "delete" → BULKDELETE) + Razor buttons
        // on the list view (the Contracts clause library's "Add clause").
        var script = File.ReadAllText(Path.Combine(WebRoot, "wwwroot", "assets", "js", "Procurement", name, "index.js"));
        // Server-mode filter specs ({ id: 'filterX', key: '<query parameter>', kind: … }, WP-PROC-COMMON-01 DL-4) are not row actions.
        var rowKeys = Regex.Matches(script, @"(?<!id:\s*'filter\w*',\s*)key:\s*'(?<key>\w+)'").Select(m => m.Groups["key"].Value)
            .Where(k => k != "quickView").Distinct().ToList();
        Assert.All(rowKeys, k => Assert.True(ListActionOfKey.ContainsKey(k), $"{name} renders row action '{k}' with no manifest mapping"));
        var listExpected = rowKeys.Select(k => ListActionOfKey[k]).ToHashSet(StringComparer.Ordinal);
        var index = File.ReadAllText(Path.Combine(views, "Index.cshtml"));
        // X-4 (owner decision, WP-PROC-COMMON-01 DL-4 / MOD-0143 DL-5): the invoice-match exception queue draws no selection
        // and no bulk bar, while the bulk-delete endpoint and its permission stay unchanged - so InvoiceMatch is the one list
        // whose BULKDELETE manifest action has no drawn button. Every other list must still draw the bulk bar's delete.
        // X-4 / Q-1 also removes the queue's row Delete, while the delete endpoint and its permission stay - so the
        // manifest's row DELETE is the second action of this list with no drawn button, and the script must not draw it.
        if (name == "InvoiceMatch")
        {
            Assert.DoesNotContain("Key = \"delete\"", index);
            Assert.Contains("No bulk action bar", index);
            Assert.DoesNotContain("delete", rowKeys);
            listExpected.Add("DELETE");
        }
        else
        {
            Assert.Contains("Key = \"delete\"", index);
        }
        listExpected.Add("BULKDELETE");
        if (File.Exists(Path.Combine(views, "_ClauseLibrary.cshtml"))
            && File.ReadAllText(Path.Combine(views, "_ClauseLibrary.cshtml")).Contains("Perms.Has(\"procurement.clauses.create\")", StringComparison.Ordinal))
        {
            listExpected.Add("ADDCLAUSE");
        }

        var list = manifest.Pages.Single(p => p.PageCode == screen.ListPage);
        Assert.Equal(listExpected.OrderBy(c => c), list.Actions.Select(a => a.ActionCode).OrderBy(c => c));
        Assert.All(list.Actions, a => Assert.Equal(a.ActionType == "Toolbar", a.IsToolbarAction));
        Assert.All(list.Actions, a => Assert.Equal(a.ActionType == "RowAction", a.IsRowAction));

        // Details page: every Perms.Has key the view gates a button on is exactly the set of the page's action keys.
        var details = File.ReadAllText(Path.Combine(views, "Details.cshtml"));
        var drawnKeys = Regex.Matches(details, @"Perms\.Has\(""(?<key>[^""]+)""\)").Select(m => m.Groups["key"].Value).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(drawnKeys);
        var detailsPage = manifest.Pages.Single(p => p.PageCode == screen.DetailsPage);
        Assert.Equal(drawnKeys.OrderBy(k => k), detailsPage.Actions.Select(a => a.PermissionKey).Distinct().OrderBy(k => k));

        // Destructive operations are flagged dangerous (delete, bulk delete, GRN reverse, contract terminate, RFx award).
        string[] dangerous = ["DELETE", "BULKDELETE", "REVERSE", "TERMINATE", "AWARD"];
        Assert.All(manifest.Pages.SelectMany(p => p.Actions), a => Assert.Equal(dangerous.Contains(a.ActionCode), a.IsDangerous));
    }

    [Fact]
    public void Identity_is_unique_and_only_the_list_pages_are_nav_entries()
    {
        var all = NewProviders.Select(p => p.GetManifest()).Append(new SupplierOnboardingManifestProvider().GetManifest()).ToList();
        Assert.Equal(
            ["procurement-contracts", "procurement-grn", "procurement-invoice-match", "procurement-requisition-po", "procurement-sourcing", "procurement-suppliers"],
            all.Select(m => m.ModuleCode).OrderBy(c => c, StringComparer.Ordinal));
        Assert.All(all, m =>
        {
            Assert.Equal("Procurement", m.Domain);
            Assert.Equal("Procurement", m.Service);
            Assert.True(m.IsTenantAssignable);
        });

        var pages = all.SelectMany(m => m.Pages).ToList();
        Assert.Equal(pages.Count, pages.Select(p => p.PageCode).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(pages.Count, pages.Select(p => p.RoutePath).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(pages, p => Assert.Equal(p.Actions.Count, p.Actions.Select(a => a.ActionCode).Distinct(StringComparer.Ordinal).Count()));
        // Tenant routes, never /Platform/… — the permission scope is derived from the route (standard §2c).
        Assert.All(pages, p => Assert.False(p.RoutePath.StartsWith("/Platform", StringComparison.OrdinalIgnoreCase)));

        var newPages = NewProviders.SelectMany(p => p.GetManifest().Pages).ToList();
        Assert.Equal(Screens.Select(s => s.ListPage).OrderBy(c => c), newPages.Where(p => p.IsNavigationVisible).Select(p => p.PageCode).OrderBy(c => c));
        Assert.All(newPages.Where(p => p.IsNavigationVisible), p => Assert.Null(p.ParentPageCode));
        Assert.All(newPages.Where(p => !p.IsNavigationVisible), p => Assert.Contains(p.ParentPageCode, Screens.Select(s => s.ListPage)));
    }

    private static HashSet<string> EnforcedKeys(Type controller) =>
        controller.GetCustomAttributes<HasPermissionAttribute>(inherit: true)
            .Concat(controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .SelectMany(m => m.GetCustomAttributes<HasPermissionAttribute>(inherit: true)))
            .Select(a => a.Policy!["Permission:".Length..])
            .ToHashSet(StringComparer.Ordinal);
}

/// <summary>
/// The REAL host's DI (<c>Program.cs</c>) — the set the startup self-registration pushes. A provider that is written but not
/// registered never reaches the Platform catalogue, and its screens never reach the menu (the defect this slice fixes).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class ProcurementManifestRegistrationTests(ProcurementMongoReplicaSet mongo)
{
    [Fact]
    public void The_host_registers_a_provider_for_each_of_MOD_0140_to_0145()
    {
        using var factory = new ProcurementApiFactory(mongo, "PerLegalEntity");
        var codes = factory.Services.GetServices<IModuleManifestProvider>().Select(p => p.GetManifest().ModuleCode).ToList();

        Assert.Equal(
            ["procurement-contracts", "procurement-grn", "procurement-invoice-match", "procurement-requisition-po", "procurement-sourcing", "procurement-suppliers"],
            codes.OrderBy(c => c, StringComparer.Ordinal));
    }
}
