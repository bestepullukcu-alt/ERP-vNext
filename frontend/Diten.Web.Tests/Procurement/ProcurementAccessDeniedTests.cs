using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers;
using Diten.Web.Models.Procurement.Contracts;
using Diten.Web.Models.Procurement.Grn;
using Diten.Web.Models.Procurement.InvoiceMatch;
using Diten.Web.Models.Procurement.PurchaseOrders;
using Diten.Web.Models.Procurement.Requisitions;
using Diten.Web.Models.Procurement.Sourcing;
using Diten.Web.Tests.Security;
using Diten.Web.Views.Procurement.Contracts;
using Diten.Web.Views.Procurement.Grn;
using Diten.Web.Views.Procurement.InvoiceMatch;
using Diten.Web.Views.Procurement.PurchaseOrders;
using Diten.Web.Views.Procurement.Requisitions;
using Diten.Web.Views.Procurement.Sourcing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Procurement;

/// <summary>
/// WP-PROC-COMMON-01 DL-2 — Parça A, UAS-001 (MOD-0141…MOD-0145 DL-3; AC-A1, AC-A2, AC-A3, AC-A5). On the six Procurement
/// screens (Requisitions, PurchaseOrders, Grn, InvoiceMatch, Contracts, Sourcing):
/// <list type="bullet">
/// <item>Create / Edit / Details draw ONLY the access-denied face for a signed-in user without the page permission — no
/// form, card, button, page script or L10n block; no redirect (AC-A1).</item>
/// <item>An unreadable record is answered at the same address: "record not found" only for a service 404 (HTTP 404), the
/// access-denied face for a service 403, the general error text for 5xx / non-JSON / transport failure; never a redirect to
/// the list; the page gate stands in front, so the record's existence does not leak (AC-A2).</item>
/// <item>The list draws "+ New", Delete and the selection / bulk delete only with their own permissions; no "Edit" row
/// action exists on any list (AC-A3, M-3 guard); Details action buttons follow their own permissions.</item>
/// <item>The texts come from the screen's RESX in all seven tenant languages; no technical text (AC-A5).</item>
/// </list>
/// Measured on the production controllers (real HTTP answers from a fixed handler) and the production views rendered WITH
/// the tenant shell layout, so what the page writes into its Scripts section is measured too (LskuAccessDeniedTests pattern).
/// </summary>
public sealed class ProcurementAccessDeniedTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Gateway = "http://gateway.procurement.test";
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly string[] SurfaceKeys = ["RecordNotFoundTitle", "RecordNotFoundMessage", "RecordLoadFailedTitle", "RecordLoadFailedMessage"];

    private sealed record Screen(
        string Name,
        string Slug,
        string Prefix,
        string EditKey,
        Type ModelType,
        string DataJson,
        Func<HttpMessageHandler, Controller> Make,
        Func<Controller, string, Task<IActionResult>> Edit,
        Func<Controller, string, Task<IActionResult>> Details)
    {
        public string Read => Prefix + ".read";
        public string Create => Prefix + ".create";
        public string View(string page) => $"~/Views/Procurement/{Name}/{page}.cshtml";
        public string ViewPath(string page) => $"/Views/Procurement/{Name}/{page}.cshtml";
        public object NewModel() => Activator.CreateInstance(ModelType)!;
    }

    private static readonly Dictionary<string, Screen> Screens = new[]
    {
        new Screen("Requisitions", "requisitions", "procurement.requisitions", "procurement.requisitions.read", typeof(RequisitionsEditViewModel),
            "{\"requisitionId\":\"REQ-1\"}",
            h => Wire(new RequisitionsController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<RequisitionsIndex>("page"), NullLogger<RequisitionsController>.Instance)),
            (c, id) => ((RequisitionsController)c).Edit(id), (c, id) => ((RequisitionsController)c).Details(id)),
        new Screen("PurchaseOrders", "purchase-orders", "procurement.purchase-orders", "procurement.purchase-orders.read", typeof(PurchaseOrdersEditViewModel),
            "{\"poId\":\"PO-1\"}",
            h => Wire(new PurchaseOrdersController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<PurchaseOrdersIndex>("page"), NullLogger<PurchaseOrdersController>.Instance)),
            (c, id) => ((PurchaseOrdersController)c).Edit(id), (c, id) => ((PurchaseOrdersController)c).Details(id)),
        new Screen("Grn", "grn", "procurement.grn", "procurement.grn.read", typeof(GrnEditViewModel),
            "{\"grnId\":\"GRN-1\"}",
            h => Wire(new GrnController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<GrnIndex>("page"), NullLogger<GrnController>.Instance)),
            (c, id) => ((GrnController)c).Edit(id), (c, id) => ((GrnController)c).Details(id)),
        new Screen("InvoiceMatch", "invoice-match", "procurement.invoice-match", "procurement.invoice-match.read", typeof(InvoiceMatchEditViewModel),
            "{\"invoiceId\":\"INV-1\"}",
            h => Wire(new InvoiceMatchController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<InvoiceMatchIndex>("page"), NullLogger<InvoiceMatchController>.Instance)),
            (c, id) => ((InvoiceMatchController)c).Edit(id), (c, id) => ((InvoiceMatchController)c).Details(id)),
        new Screen("Contracts", "contracts", "procurement.contracts", "procurement.contracts.update", typeof(ContractEditViewModel),
            "{\"contractId\":\"CON-1\"}",
            h => Wire(new ContractsController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<ContractsIndex>("page"), NullLogger<ContractsController>.Instance)),
            (c, id) => ((ContractsController)c).Edit(id), (c, id) => ((ContractsController)c).Details(id)),
        new Screen("Sourcing", "sourcing", "procurement.sourcing", "procurement.sourcing.read", typeof(SourcingEditViewModel),
            "{\"rfxId\":\"RFX-1\"}",
            h => Wire(new SourcingController(new HttpClient(h), Config(), Shared(), new KeyLocalizer<SourcingIndex>("page"), NullLogger<SourcingController>.Instance)),
            (c, id) => ((SourcingController)c).Edit(id), (c, id) => ((SourcingController)c).Details(id))
    }.ToDictionary(s => s.Name);

    // The five lists that still carry Delete / bulk delete (InvoiceMatch's queue has none since DL-4 — X-4).
    private static readonly string[] DeleteLists = ["Requisitions", "PurchaseOrders", "Grn", "Contracts", "Sourcing"];

    public static TheoryData<string> AllScreens() => new(Screens.Keys);

    public static TheoryData<string> ListsWithDelete() => new(DeleteLists);

    public static TheoryData<string, string> ScreenPages()
    {
        var data = new TheoryData<string, string>();
        foreach (var screen in Screens.Keys)
            foreach (var page in new[] { "Create", "Edit", "Details" })
                data.Add(screen, page);
        return data;
    }

    public static TheoryData<string, string> RecordPages()
    {
        var data = new TheoryData<string, string>();
        foreach (var screen in Screens.Keys)
            foreach (var page in new[] { "Edit", "Details" })
                data.Add(screen, page);
        return data;
    }

    // ── AC-A1 — the page gate ──────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(ScreenPages))]
    public async Task Without_the_page_permission_only_the_access_denied_face_is_drawn(string name, string page)
    {
        var screen = Screens[name];
        var key = PageKey(screen, page);
        // the user holds the screen's OTHER keys — just not this page's
        var others = new[] { screen.Read, screen.Create, screen.EditKey, screen.Prefix + ".delete" }.Where(k => k != key).Distinct().ToArray();

        var html = await RenderAsync(screen, page, screen.NewModel(), others);

        Assert.Contains("diten-access-denied", html);
        Assert.DoesNotContain(FormOf(name), html);
        Assert.DoesNotContain($"Procurement/{name}/form.js", html);
        Assert.DoesNotContain($"Procurement/{name}/details.js", html);
        Assert.DoesNotContain("details-l10n", html);
        Assert.DoesNotContain("procurement-record-unavailable", html);
        AssertNoTechnicalText(Card(html, "diten-access-denied"));
    }

    [Theory]
    [MemberData(nameof(ScreenPages))]
    public async Task With_the_page_permission_the_page_is_drawn(string name, string page)
    {
        var screen = Screens[name];

        var html = await RenderAsync(screen, page, screen.NewModel(), PageKey(screen, page));

        Assert.DoesNotContain("diten-access-denied", html);
        Assert.Contains(page == "Details" ? $"Procurement/{name}/details.js" : $"Procurement/{name}/form.js", html);
        if (page != "Details")
            Assert.Contains(FormOf(name), html);
    }

    [Fact]
    public async Task Contracts_edit_needs_update_read_alone_is_refused()
    {
        var screen = Screens["Contracts"];
        var html = await RenderAsync(screen, "Edit", screen.NewModel(), screen.Read, screen.Create);
        Assert.Contains("diten-access-denied", html);
        Assert.DoesNotContain(FormOf("Contracts"), html);
    }

    // ── AC-A2 — the unreadable record, at the same address ─────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task A_service_404_is_record_not_found_in_place_never_a_redirect(string name, string page)
    {
        var (result, controller) = await Open(name, page, new Fixed(HttpStatusCode.NotFound, "{\"success\":false,\"errors\":[\"NOT_FOUND\"]}"));

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(Screens[name].View(page), view.ViewName);
        Assert.Equal("NotFound", controller.ViewData["RecordState"]);
        Assert.Equal(StatusCodes.Status404NotFound, controller.Response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task A_service_500_is_the_general_error_not_record_not_found(string name, string page)
    {
        var (result, controller) = await Open(name, page, new Fixed(HttpStatusCode.InternalServerError, "{\"success\":false,\"errors\":[\"BOOM\"]}"));

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(Screens[name].View(page), view.ViewName);
        Assert.Equal("Failed", controller.ViewData["RecordState"]);
        Assert.NotEqual(StatusCodes.Status404NotFound, controller.Response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task A_non_json_body_and_a_transport_failure_are_the_general_error_never_an_exception(string name, string page)
    {
        foreach (var handler in new HttpMessageHandler[] { new Fixed(HttpStatusCode.OK, "<html>proxy error</html>"), new Throwing() })
        {
            var (result, controller) = await Open(name, page, handler);
            Assert.IsType<ViewResult>(result);
            Assert.Equal("Failed", controller.ViewData["RecordState"]);
            Assert.NotEqual(StatusCodes.Status404NotFound, controller.Response.StatusCode);
        }
    }

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task A_service_403_is_the_access_denied_face_not_record_not_found(string name, string page)
    {
        var (result, controller) = await Open(name, page, new Fixed(HttpStatusCode.Forbidden, "{\"errors\":[\"FORBIDDEN\"]}"));

        Assert.IsType<ViewResult>(result);
        Assert.Equal("Forbidden", controller.ViewData["RecordState"]);
        Assert.NotEqual(StatusCodes.Status404NotFound, controller.Response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task A_readable_record_opens_its_page(string name, string page)
    {
        var screen = Screens[name];
        var (result, controller) = await Open(name, page, new Fixed(HttpStatusCode.OK, $"{{\"isSuccessful\":true,\"data\":{screen.DataJson}}}"));

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal(screen.View(page), view.ViewName);
        Assert.IsType(screen.ModelType, view.Model);
        Assert.False(controller.ViewData.ContainsKey("RecordState"));
    }

    [Theory]
    [MemberData(nameof(RecordPages))]
    public async Task The_page_draws_not_found_and_load_failed_differently_and_the_gate_stands_in_front(string name, string page)
    {
        var screen = Screens[name];
        var key = PageKey(screen, page);

        var notFound = await RenderStateAsync(screen, page, screen.NewModel(), "NotFound", key);
        Assert.Contains("data-record-state=\"not-found\"", notFound);
        Assert.Contains(En(name, "RecordNotFoundTitle"), notFound);
        Assert.DoesNotContain(FormOf(name), notFound);
        Assert.DoesNotContain($"assets/js/Procurement/{name}/", notFound);
        Assert.DoesNotContain("diten-access-denied", notFound);
        Assert.Contains($"href=\"/{name}\"", notFound);
        AssertNoTechnicalText(Card(notFound, "procurement-record-unavailable"));

        var failed = await RenderStateAsync(screen, page, screen.NewModel(), "Failed", key);
        Assert.Contains("data-record-state=\"load-failed\"", failed);
        Assert.Contains(En(name, "RecordLoadFailedTitle"), failed);
        Assert.DoesNotContain(En(name, "RecordNotFoundTitle"), failed);

        var forbidden = await RenderStateAsync(screen, page, screen.NewModel(), "Forbidden", key);
        Assert.Contains("diten-access-denied", forbidden);
        Assert.DoesNotContain("procurement-record-unavailable", forbidden);

        // no page permission: the access-denied face, never "not found" — the record's existence does not leak
        var stranger = await RenderStateAsync(screen, page, screen.NewModel(), "NotFound", screen.Prefix + ".delete");
        Assert.Contains("diten-access-denied", stranger);
        Assert.DoesNotContain("procurement-record-unavailable", stranger);
    }

    // ── AC-A3 — list buttons by permission; no "Edit" row action ───────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(ListsWithDelete))]
    public async Task A_reader_gets_no_new_no_delete_and_no_bulk_delete(string name)
    {
        var screen = Screens[name];

        var reader = await RenderAsync(screen, "Index", null, screen.Read);
        Assert.Contains($"<script id=\"{screen.Slug}-page-flags\" type=\"application/json\">{{\"create\":false,\"delete\":false,\"bulkDelete\":false}}</script>", reader);
        Assert.DoesNotContain("data-bulk-action", reader);

        var all = await RenderAsync(screen, "Index", null, screen.Read, screen.Create, screen.Prefix + ".delete", screen.Prefix + ".bulk-delete");
        Assert.Contains($"<script id=\"{screen.Slug}-page-flags\" type=\"application/json\">{{\"create\":true,\"delete\":true,\"bulkDelete\":true}}</script>", all);
        Assert.Contains("data-bulk-action", all);
    }

    [Fact]
    public async Task The_invoice_queue_gives_new_and_resolve_only_with_their_permissions()
    {
        var screen = Screens["InvoiceMatch"];

        var reader = await RenderAsync(screen, "Index", null, screen.Read);
        Assert.Contains("<script id=\"invoice-match-page-flags\" type=\"application/json\">{\"create\":false,\"resolve\":false}</script>", reader);

        var all = await RenderAsync(screen, "Index", null, screen.Read, screen.Create, "procurement.invoice-match.resolve-exception");
        Assert.Contains("<script id=\"invoice-match-page-flags\" type=\"application/json\">{\"create\":true,\"resolve\":true}</script>", all);
    }

    [Theory]
    [MemberData(nameof(ListsWithDelete))]
    public void The_list_script_draws_new_delete_and_selection_only_from_the_page_flags(string name)
    {
        var js = IndexJs(name);
        var slug = Screens[name].Slug;

        Assert.Contains($"JSON.parse(document.getElementById('{slug}-page-flags')?.textContent || '{{}}')", js);
        Assert.Contains("const can = (flag) => pageFlags[flag] === true;", js);
        Assert.Contains("addNewText: can('create') ? L().AddNew : '',", js);
        Assert.Contains("{ targets: 1, visible: can('bulkDelete'),", js);
        Assert.Matches(new Regex(@"if \(can\('delete'\)\) \{\s*actions\.push\(\{\s*key: 'delete',"), js);
        Assert.Single(Regex.Matches(js, "key: 'delete'"));
    }

    [Fact]
    public void The_invoice_queue_script_draws_new_and_resolve_only_from_the_page_flags()
    {
        var js = IndexJs("InvoiceMatch");
        Assert.Contains("JSON.parse(document.getElementById('invoice-match-page-flags')?.textContent || '{}')", js);
        Assert.Contains("addNewText: can('create') ? L().AddNew : '',", js);
        Assert.Contains("return window.DitenDataTable.renderActions(can('resolve') ? actions : actions.filter((a) => a.key !== 'resolve'));", js);
    }

    // M-3 guard (paket Revizyon 3): no list offers an "Edit" row action — the Edit pages do not save (Contracts: the
    // button lives on Details, Draft + update only). Adding one turns this red.
    [Theory]
    [MemberData(nameof(AllScreens))]
    public void No_list_offers_an_edit_row_action(string name)
    {
        var js = IndexJs(name);
        Assert.DoesNotMatch(new Regex(@"key:\s*'edit'", RegexOptions.IgnoreCase), js);
        Assert.DoesNotContain($"/{name}/Edit", js);
    }

    [Theory]
    [MemberData(nameof(AllScreens))]
    public async Task A_reader_gets_no_details_action_button(string name)
    {
        var screen = Screens[name];
        foreach (var status in new[] { "Draft", "Posted", "Published", "Active" })
        {
            var html = await RenderAsync(screen, "Details", WithStatus(screen, status), screen.Read);
            foreach (var marker in ActionMarkers(name))
                Assert.DoesNotContain(marker, html);
        }
    }

    [Theory]
    [InlineData("Requisitions", "Draft", "procurement.requisitions.submit", "id=\"btnSubmitRequisition\"")]
    [InlineData("PurchaseOrders", "Draft", "procurement.purchase-orders.approve", "id=\"btnApprovePo\"")]
    [InlineData("Grn", "Posted", "procurement.grn.reverse", "id=\"btnReverseGrn\"")]
    [InlineData("InvoiceMatch", "Captured", "procurement.invoice-match.match", "id=\"btnRunMatch\"")]
    [InlineData("Contracts", "Draft", "procurement.contracts.activate", "id=\"btnActivateContract\"")]
    [InlineData("Contracts", "Active", "procurement.contracts.update", "id=\"btnTerminateContract\"")]
    [InlineData("Sourcing", "Draft", "procurement.sourcing.publish", "id=\"btnPublishRfx\"")]
    [InlineData("Sourcing", "Published", "procurement.sourcing.bid", "data-bs-target=\"#bidModal\"")]
    [InlineData("Sourcing", "Published", "procurement.sourcing.award", "data-bs-target=\"#awardModal\"")]
    public async Task A_details_action_button_comes_with_its_own_permission(string name, string status, string permission, string marker)
    {
        var screen = Screens[name];
        var html = await RenderAsync(screen, "Details", WithStatus(screen, status), screen.Read, permission);
        Assert.Contains(marker, html);
    }

    // MOD-0144 M-3: the Contracts "Edit" button is on Details, only for a Draft contract AND the update permission.
    [Fact]
    public async Task Contracts_details_edit_button_needs_draft_and_update()
    {
        var screen = Screens["Contracts"];
        const string edit = "href=\"/Contracts/Edit/CON-1\"";

        Assert.Contains(edit, await RenderAsync(screen, "Details", Contract("Draft"), screen.Read, "procurement.contracts.update"));
        Assert.DoesNotContain(edit, await RenderAsync(screen, "Details", Contract("Active"), screen.Read, "procurement.contracts.update"));
        Assert.DoesNotContain(edit, await RenderAsync(screen, "Details", Contract("Draft"), screen.Read));
    }

    // ── AC-A5 — seven languages ────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(AllScreens))]
    public void The_record_surface_texts_exist_in_all_seven_languages_and_are_translated(string name)
    {
        var english = Values(name, "en");
        foreach (var lang in Languages)
        {
            var values = Values(name, lang);
            foreach (var key in SurfaceKeys)
            {
                Assert.True(values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{name}.{lang}: {key} missing");
                Assert.DoesNotMatch(new Regex(@"\b40[34]\b|Forbidden|Permission denied|NOT_FOUND"), value);
                if (lang != "en")
                    Assert.NotEqual(english[key], value);
            }
        }
    }

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>The page's own form (it posts to the screen's route) — the shell's own forms (sign-out) are not the page.</summary>
    private static string FormOf(string name) => $"action=\"/{name}/";

    private static string PageKey(Screen screen, string page) => page switch
    {
        "Create" => screen.Create,
        "Edit" => screen.EditKey,
        _ => screen.Read
    };

    private static IEnumerable<string> ActionMarkers(string name) => name switch
    {
        "Requisitions" => ["id=\"btnSubmitRequisition\""],
        "PurchaseOrders" => ["id=\"btnApprovePo\""],
        "Grn" => ["id=\"btnReverseGrn\""],
        "InvoiceMatch" => ["id=\"btnRunMatch\"", "id=\"btnResolveException\""],
        "Contracts" => ["id=\"btnActivateContract\"", "id=\"btnTerminateContract\"", "href=\"/Contracts/Edit/"],
        "Sourcing" => ["id=\"btnPublishRfx\"", "data-bs-target=\"#bidModal\"", "data-bs-target=\"#awardModal\""],
        _ => throw new ArgumentOutOfRangeException(nameof(name))
    };

    private static object WithStatus(Screen screen, string status)
    {
        var model = screen.NewModel();
        screen.ModelType.GetProperty("Status")!.SetValue(model, status);
        return model;
    }

    private static ContractEditViewModel Contract(string status) => new() { ContractId = "CON-1", Status = status };

    private static async Task<(IActionResult Result, Controller Controller)> Open(string name, string page, HttpMessageHandler handler)
    {
        var screen = Screens[name];
        var controller = screen.Make(handler);
        var result = page == "Edit" ? await screen.Edit(controller, "X-1") : await screen.Details(controller, "X-1");
        Assert.IsNotType<RedirectToActionResult>(result);
        Assert.IsNotType<RedirectResult>(result);
        return (result, controller);
    }

    private Task<string> RenderAsync(Screen screen, string page, object? model, params string[] permissions)
        => RenderStateAsync(screen, page, model, null, permissions);

    private async Task<string> RenderStateAsync(Screen screen, string page, object? model, string? state, params string[] permissions)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var httpContext = new DefaultHttpContext
        {
            RequestServices = services,
            User = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("tenant_id", Guid.NewGuid().ToString("D")),
                new Claim("actor_type", "tenant_user"),
                new Claim("sub", Guid.NewGuid().ToString("D")),
                .. permissions.Select(p => new Claim("permission", p))
            ], "fixture"))
        };
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("tenant.test");
        httpContext.Request.Path = $"/{screen.Name}/{page}";
        // endpoint routing, as in a real request: the form tag helper generates its action through the LinkGenerator
        httpContext.SetEndpoint(new Endpoint(null, EndpointMetadataCollection.Empty, "procurement-uas-test"));
        services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

        var engine = services.GetRequiredService<IRazorViewEngine>();
        var found = engine.GetView(executingFilePath: null, viewPath: screen.ViewPath(page), isMainPage: true);
        var view = found.View ?? throw new InvalidOperationException($"Could not load {screen.ViewPath(page)}.");
        var actionContext = new ActionContext(httpContext,
            new RouteData { Values = { ["controller"] = screen.Name, ["action"] = page } },
            new ActionDescriptor(), new ModelStateDictionary());
        var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState) { Model = model };
        if (state is not null)
            viewData["RecordState"] = state;
        var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
        await using var writer = new StringWriter();
        var viewContext = new ViewContext(actionContext, view, viewData, tempData, writer, new HtmlHelperOptions());
        await view.RenderAsync(viewContext);
        return writer.ToString();
    }

    /// <summary>The card the user reads (from its class to its closing tag) — the layout around it is not the surface.</summary>
    private static string Card(string html, string cssClass)
    {
        var start = html.IndexOf(cssClass, StringComparison.Ordinal);
        Assert.True(start >= 0, $"{cssClass} is not drawn");
        var end = html.IndexOf("</div>", start, StringComparison.Ordinal);
        return html[start..(end > start ? end : html.Length)];
    }

    private static void AssertNoTechnicalText(string surface) =>
        Assert.DoesNotMatch(new Regex(@"\b40[34]\b|Forbidden|Permission denied|NOT_FOUND|RecordNotFound|RecordLoadFailed"), surface);

    private static string En(string name, string key) => Values(name, "en")[key];

    private static Dictionary<string, string> Values(string name, string lang) =>
        XDocument.Load(Path.Combine(Web(), "Resources", "Views", "Procurement", name, $"{name}Index.{lang}.resx")).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);

    private static string IndexJs(string name) =>
        File.ReadAllText(Path.Combine(Web(), "wwwroot", "assets", "js", "Procurement", name, "index.js"));

    private static string Web() => Path.Combine(ProxyHarness.RepoRoot(), "frontend", "Diten.Web");

    private static IConfiguration Config() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();

    private static KeyLocalizer<SharedResource> Shared() => new("shared");

    private static Controller Wire(Controller controller)
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("tenantId", "66666666-6666-6666-6666-666666666666")], "test"))
            }
        };
        return controller;
    }

    private sealed class Fixed(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
    }

    private sealed class Throwing : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new HttpRequestException("connection refused 10.0.0.7");
    }

    private sealed class KeyLocalizer<T>(string prefix) : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, $"{prefix}:{name}");
        public LocalizedString this[string name, params object[] arguments] => this[name];
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}
