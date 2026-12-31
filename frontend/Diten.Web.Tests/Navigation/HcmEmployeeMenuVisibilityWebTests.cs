using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Diten.Web.ViewComponents;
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

namespace Diten.Web.Tests.Navigation;

/// <summary>
/// AC-100 — who sees the employee link in the sidebar. The real view of the dynamic menu is rendered for the user, with its real
/// permission snapshot; the rule that hides a link is the view's and is not repeated here. The employee item carries the
/// fields the menu query answers for the module's registration, which the Platform tests measure.
/// </summary>
public sealed class HcmEmployeeMenuVisibilityWebTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Menu = "/Views/Shared/Components/DynamicModuleMenu/Default.cshtml";

    private static readonly DynamicModuleMenuViewModel Model = new(
    [
        new NavDomainGroupView("Human Capital",
        [
            new NavModuleEntryView("Employee Master",
                [new NavNodeView("Employee Master", "/HCM/Employees", "mod0251.employee.read-tenant-wide", null, [])], "bx-id-card")
        ]),
        new NavDomainGroupView("Second Domain",
        [
            new NavModuleEntryView("Second Module", [new NavNodeView("Second Page", "/SecondModule", null, null, [])])
        ])
    ]);

    [Theory]
    [InlineData(1, "mod0251.employee.read-tenant-wide", "mod0251.employee.search", "mod0251.employee.create_draft")]
    [InlineData(0, "mod0251.employee.search")]
    [InlineData(0, "mod0251.employee.create_draft")]
    [InlineData(0, "mod0251.employee.view")]
    public async Task T5b_Only_the_holder_of_the_tenant_wide_key_sees_the_employee_link_and_sees_it_once(int links, params string[] permissions)
    {
        var html = await RenderAsync(permissions);

        // The menu was drawn: the link of the second module needs no key.
        Assert.Equal(1, Links(html, "/SecondModule"));
        Assert.Equal(links, Links(html, "/HCM/Employees"));
        Assert.Equal(links, Regex.Matches(html, "/HCM/", RegexOptions.IgnoreCase).Count);
    }

    private static int Links(string html, string address)
        => Regex.Matches(html, $"<a\\b[^>]*\\bhref=\"{Regex.Escape(address)}\"", RegexOptions.IgnoreCase).Count;

    /// <summary>Renders the menu view with a model, as the given user, the way a request does.</summary>
    private async Task<string> RenderAsync(string[] permissions)
    {
        var (culture, uiCulture) = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        try
        {
            using var scope = factory.Services.CreateScope();
            var services = scope.ServiceProvider;
            var httpContext = new DefaultHttpContext
            {
                RequestServices = services,
                User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim("tenant_id", Guid.NewGuid().ToString("D")),
                    new Claim("sub", Guid.NewGuid().ToString("D")),
                    .. permissions.Select(permission => new Claim("permission", permission))
                ], "fixture"))
            };
            httpContext.Request.Path = "/";
            services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

            var found = services.GetRequiredService<IRazorViewEngine>().GetView(executingFilePath: null, viewPath: Menu, isMainPage: false);
            var view = found.View ?? throw new InvalidOperationException($"Could not load {Menu}.");
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), new ModelStateDictionary());
            var viewData = new ViewDataDictionary<DynamicModuleMenuViewModel>(
                services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState) { Model = Model };
            var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
            await using var writer = new StringWriter();
            await view.RenderAsync(new ViewContext(actionContext, view, viewData, tempData, writer, new HtmlHelperOptions()));
            return writer.ToString();
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = (culture, uiCulture);
        }
    }
}
