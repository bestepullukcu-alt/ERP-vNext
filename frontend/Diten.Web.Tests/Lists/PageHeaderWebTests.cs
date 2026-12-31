using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Diten.Web.Models.GoldenReferenceCompact;
using Diten.Web.Models.PageHeader;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.Web.Tests.Lists;

/// <summary>
/// MOD-0286-FU04 DL-1 — the shared page header, rendered for REAL through the Razor engine: TH1…TH7 the partial's two forms, its
/// two refusals and that it writes no text of its own; TH8 the header region of the five Golden pages, drawn from the production
/// views, equals the region those pages drew before they used the partial.
/// </summary>
public sealed class PageHeaderWebTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string PageHeader = "/Views/Shared/Components/PageHeader/_PageHeader.cshtml";
    private const string Golden = "/Views/DevEnablement/";
    private static readonly Guid DetailsId = Guid.Parse("0f040f04-0f04-4f04-8f04-0f040f040f04");
    private readonly WebApplicationFactory<Program> _factory;

    public PageHeaderWebTests(WebApplicationFactory<Program> factory) => _factory = factory;

    // ── the partial on its own ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task TH1_a_title_alone_is_form_A_without_a_paragraph()
        => Assert.Equal("<div class=\"mb-3\"><h5 class=\"mb-0\">Orders</h5></div>", await HeaderAsync(new PageHeaderViewModel { Title = "Orders" }));

    [Fact]
    public async Task TH2_a_title_and_a_description_are_form_A_with_the_muted_paragraph()
        => Assert.Equal(
            "<div class=\"mb-3\"><h5 class=\"mb-0\">Orders</h5><p class=\"mb-0 text-muted\">All orders.</p></div>",
            await HeaderAsync(new PageHeaderViewModel { Title = "Orders", Description = "All orders." }));

    [Fact]
    public async Task TH3_breadcrumb_and_buttons_are_form_B_and_a_button_text_stands_on_its_own_line()
        => Assert.Equal(
            "<div class=\"d-flex align-items-center justify-content-between mb-3\"><div><h5 class=\"mb-0\">Order 7</h5>"
            + "<nav aria-label=\"breadcrumb\"><ol class=\"breadcrumb mb-0\"><li class=\"breadcrumb-item\"><a href=\"/Orders\">Orders</a></li>"
            + "<li class=\"breadcrumb-item active text-primary\">Order 7</li></ol></nav></div>"
            + "<div class=\"d-flex align-items-center gap-2\"><a href=\"/Orders\" class=\"btn btn-label-secondary\"> Back </a>"
            + "<button type=\"submit\" form=\"orderForm\" class=\"btn btn-primary\"> Save </button></div></div>",
            await HeaderAsync(new PageHeaderViewModel
            {
                Title = "Order 7",
                Breadcrumbs = [new PageHeaderCrumb { Text = "Orders", Href = "/Orders" }, new PageHeaderCrumb { Text = "Order 7" }],
                Actions =
                [
                    new PageHeaderAction { Text = "Back", CssClass = "btn btn-label-secondary", Href = "/Orders" },
                    new PageHeaderAction { Text = "Save", CssClass = "btn btn-primary", SubmitFormId = "orderForm" }
                ]
            }));

    [Fact]
    public async Task TH4_a_button_without_a_breadcrumb_is_form_B_without_a_nav()
        => Assert.Equal(
            "<div class=\"d-flex align-items-center justify-content-between mb-3\"><div><h5 class=\"mb-0\">Orders</h5></div>"
            + "<div class=\"d-flex align-items-center gap-2\"><a href=\"/Orders/Create\" class=\"btn btn-primary\"> New </a></div></div>",
            await HeaderAsync(new PageHeaderViewModel
            {
                Title = "Orders",
                Actions = [new PageHeaderAction { Text = "New", CssClass = "btn btn-primary", Href = "/Orders/Create" }]
            }));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TH5_an_empty_title_throws_at_render(string title)
    {
        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => HeaderAsync(new PageHeaderViewModel { Title = title }));
        Assert.Contains("PageHeaderViewModel.Title", thrown.Message);
    }

    [Fact]
    public Task TH6_a_button_with_both_targets_throws_at_render() => AssertTargetRule("/Orders", "orderForm");

    [Fact]
    public Task TH6_a_button_with_no_target_throws_at_render() => AssertTargetRule(null, null);

    [Fact]
    public async Task TH7_the_header_writes_no_text_of_its_own()
    {
        var html = await HeaderAsync(new PageHeaderViewModel
        {
            Title = "S-title",
            Description = "S-description",
            Breadcrumbs = [new PageHeaderCrumb { Text = "S-linked", Href = "/x" }, new PageHeaderCrumb { Text = "S-unlinked" }, new PageHeaderCrumb { Text = "S-active" }],
            Actions = [new PageHeaderAction { Text = "S-link", CssClass = "c", Href = "/y" }, new PageHeaderAction { Text = "S-submit", CssClass = "c", SubmitFormId = "f" }]
        }, "tr");

        var texts = Regex.Matches(html, ">([^<]+)<").Select(m => m.Groups[1].Value.Trim()).Where(t => t.Length > 0);
        Assert.Equal(["S-title", "S-description", "S-linked", "S-unlinked", "S-active", "S-link", "S-submit"], texts);
        // every other attribute is a class, a target or the button's type — none of them is read out or shown
        var spoken = Regex.Matches(html, " ([a-z-]+)=\"[^\"]*\"").Where(m => m.Groups[1].Value is not ("class" or "href" or "type" or "form")).Select(m => m.Value.Trim());
        Assert.Equal(["aria-label=\"breadcrumb\""], spoken);
    }

    // ── the Golden pages look as before ──────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("GoldenReferenceCompact/Index", "en")]
    [InlineData("GoldenReferenceCompact/Index", "tr")]
    [InlineData("GoldenReferenceCompact/Details", "en")]
    [InlineData("GoldenReferenceCompact/Details", "tr")]
    [InlineData("GoldenReferenceCompact/Create", "en")]
    [InlineData("GoldenReferenceCompact/Create", "tr")]
    [InlineData("GoldenReferenceCompact/Edit", "en")]
    [InlineData("GoldenReferenceCompact/Edit", "tr")]
    [InlineData("GoldenReferenceSlim/Index", "en")]
    [InlineData("GoldenReferenceSlim/Index", "tr")]
    public async Task TH8_the_golden_header_region_equals_the_one_before_the_partial(string page, string culture)
    {
        var region = HeaderRegion(Normalize(await RenderAsync($"{Golden}{page}.cshtml", GoldenModel(page), culture)));
        var before = Before[$"{page}|{culture}"];

        if (culture == "en") Assert.Equal(before, region);
        else Assert.Equal(WebUtility.HtmlDecode(before), WebUtility.HtmlDecode(region));   // same text, written with or without entities
    }

    /// <summary>The header regions as the five pages drew them at 5d8074a49, before they used the partial: captured by the same
    /// <see cref="RenderAsync"/>, <see cref="Normalize"/> and <see cref="HeaderRegion"/>. Frozen — not to be edited to fit a render.</summary>
    private static readonly Dictionary<string, string> Before = new()
    {
        ["GoldenReferenceCompact/Index|en"] =
            """
            <div class="mb-3"><h5 class="mb-0">Golden Reference Compact</h5><p class="mb-0 text-muted">Reference list page with full-page create and edit for modules with 12 or more fields.</p></div>
            """,
        ["GoldenReferenceCompact/Index|tr"] =
            """
            <div class="mb-3"><h5 class="mb-0">Altın Referans Compact</h5><p class="mb-0 text-muted">8 alan ve altı modüller için referans liste ekranı (offcanvas oluştur/düzenle).</p></div>
            """,
        ["GoldenReferenceCompact/Details|en"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">Details</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Golden Reference Compact</a></li><li class="breadcrumb-item active text-primary">Details</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> Back </a><a href="/GoldenReferenceCompact/Edit/0f040f04-0f04-4f04-8f04-0f040f040f04" class="btn btn-primary"> Edit </a></div></div>
            """,
        ["GoldenReferenceCompact/Details|tr"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">Detaylar</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Altın Referans Compact</a></li><li class="breadcrumb-item active text-primary">Detaylar</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> Geri </a><a href="/GoldenReferenceCompact/Edit/0f040f04-0f04-4f04-8f04-0f040f040f04" class="btn btn-primary"> Düzenle </a></div></div>
            """,
        ["GoldenReferenceCompact/Create|en"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">Add New Item</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Golden Reference Compact</a></li><li class="breadcrumb-item active text-primary">Add New Item</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> Cancel </a><button type="submit" form="goldenReferenceForm" class="btn btn-primary"> Save </button></div></div>
            """,
        ["GoldenReferenceCompact/Create|tr"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">Yeni &#xD6;&#x11F;e Ekle</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Altın Referans Compact</a></li><li class="breadcrumb-item active text-primary">Yeni &#xD6;&#x11F;e Ekle</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> İptal </a><button type="submit" form="goldenReferenceForm" class="btn btn-primary"> Kaydet </button></div></div>
            """,
        ["GoldenReferenceCompact/Edit|en"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">Edit Item</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Golden Reference Compact</a></li><li class="breadcrumb-item active text-primary">Edit Item</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> Cancel </a><button type="submit" form="goldenReferenceForm" class="btn btn-primary"> Save </button></div></div>
            """,
        ["GoldenReferenceCompact/Edit|tr"] =
            """
            <div class="d-flex align-items-center justify-content-between mb-3"><div><h5 class="mb-0">&#xD6;&#x11F;eyi D&#xFC;zenle</h5><nav aria-label="breadcrumb"><ol class="breadcrumb mb-0"><li class="breadcrumb-item"><a href="/GoldenReferenceCompact">Altın Referans Compact</a></li><li class="breadcrumb-item active text-primary">&#xD6;&#x11F;eyi D&#xFC;zenle</li></ol></nav></div><div class="d-flex align-items-center gap-2"><a href="/GoldenReferenceCompact" class="btn btn-label-secondary"> İptal </a><button type="submit" form="goldenReferenceForm" class="btn btn-primary"> Kaydet </button></div></div>
            """,
        ["GoldenReferenceSlim/Index|en"] =
            """
            <div class="mb-3"><h5 class="mb-0">Golden Reference Slim</h5><p class="mb-0 text-muted">Reference list page (offcanvas create/edit) for modules with up to 8 fields.</p></div>
            """,
        ["GoldenReferenceSlim/Index|tr"] =
            """
            <div class="mb-3"><h5 class="mb-0">Altın Referans Slim</h5><p class="mb-0 text-muted">8 alan ve altı modüller için referans liste ekranı (offcanvas oluştur/düzenle).</p></div>
            """,
    };

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────

    private async Task<string> HeaderAsync(PageHeaderViewModel model, string culture = "en") => Normalize(await RenderAsync(PageHeader, model, culture));

    private async Task AssertTargetRule(string? href, string? submitFormId)
    {
        var model = new PageHeaderViewModel { Title = "Orders", Actions = [new PageHeaderAction { Text = "Go", CssClass = "c", Href = href, SubmitFormId = submitFormId }] };
        var thrown = await Assert.ThrowsAsync<InvalidOperationException>(() => HeaderAsync(model));
        Assert.Contains("exactly one of Href and SubmitFormId", thrown.Message);
    }

    private static object? GoldenModel(string page) => page switch
    {
        "GoldenReferenceCompact/Details" or "GoldenReferenceCompact/Edit" => new GoldenReferenceCompactEditViewModel { Id = DetailsId, Code = "FU04", Name = "FU04" },
        "GoldenReferenceCompact/Create" => new GoldenReferenceCompactEditViewModel(),
        _ => null
    };

    private static readonly string[] Openings =
    [
        "<div class=\"mb-3\"><h5 class=\"mb-0\">",
        "<div class=\"d-flex align-items-center justify-content-between mb-3\"><div><h5 class=\"mb-0\">"
    ];

    /// <summary>The header region of a normalised page: from the opening sequence of form A or B to its matching <c>&lt;/div&gt;</c>.
    /// The opening must occur exactly once; the rest of the page (and the layout, drawn or not) is outside the comparison.</summary>
    private static string HeaderRegion(string html)
    {
        var starts = Openings.SelectMany(o => Regex.Matches(html, Regex.Escape(o)).Select(m => m.Index)).ToList();
        var start = Assert.Single(starts);
        var depth = 0;
        foreach (Match tag in Regex.Matches(html[start..], "<div\\b|</div>"))
        {
            depth += tag.Value == "</div>" ? -1 : 1;
            if (depth == 0) return html.Substring(start, tag.Index + tag.Length);
        }

        throw new InvalidOperationException("The header region is not closed.");
    }

    /// <summary>The same as <c>ListShellRenderEqualityTests.Normalize</c>: a text node keeps its outer blank.</summary>
    private static string Normalize(string html)
    {
        var collapsed = Regex.Replace(html, "\\s+", " ");
        collapsed = Regex.Replace(collapsed, ">\\s+<", "><");
        return collapsed.Trim();
    }

    /// <summary>The <c>TraceViewRenderer</c> arrangement with the culture as a parameter (that one is pinned to <c>en</c>).</summary>
    private async Task<string> RenderAsync(string viewPath, object? model, string culture)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);

        using var scope = _factory.Services.CreateScope();
        using var http = new HttpClient(new NoGateway());
        var services = new NoNetworkProvider(scope.ServiceProvider, http);
        var claims = new[] { new Claim("tenantId", Guid.NewGuid().ToString()), new Claim("actor_type", "tenant_user") };
        var httpContext = new DefaultHttpContext { RequestServices = services, User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        httpContext.SetEndpoint(new Endpoint(null, EndpointMetadataCollection.Empty, "page-header"));   // URL helpers need endpoint routing
        services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

        var engine = services.GetRequiredService<IRazorViewEngine>();
        var found = engine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: false);
        if (!found.Success)
            throw new InvalidOperationException($"Could not load {viewPath}. Searched: {string.Join(", ", found.SearchedLocations ?? [])}");

        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), new ModelStateDictionary());
        var metadata = services.GetRequiredService<IModelMetadataProvider>();
        var viewData = new ViewDataDictionary(metadata, actionContext.ModelState) { Model = model };
        var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());

        await using var writer = new StringWriter();
        await found.View.RenderAsync(new ViewContext(actionContext, found.View, viewData, tempData, writer, new HtmlHelperOptions()));
        return writer.ToString();
    }

    /// <summary>Every service of the scope, except <see cref="HttpClient"/>: a test never reaches a real Gateway.</summary>
    private sealed class NoNetworkProvider(IServiceProvider inner, HttpClient http) : IServiceProvider
    {
        public object? GetService(Type serviceType) => serviceType == typeof(HttpClient) ? http : inner.GetService(serviceType);
    }

    private sealed class NoGateway : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
    }
}
