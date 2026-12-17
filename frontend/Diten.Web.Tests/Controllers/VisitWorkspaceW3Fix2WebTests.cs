using System.Diagnostics;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Diten.Web.Controllers.CRM;
using Diten.Web.Views.CRM.VisitPresentation;
using Diten.Web.Views.CRM.VisitWorkspace;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W3-FIX-2 — a product without content on the REAL scripts, controller and resx: (1) the workspace rules in Node
/// (the frozen reason, the dialog's sign); (2) the detail panel says "no presentation content" with the reason as its hint;
/// (3) the "apply products" dialog reads the content ONCE and marks 0 / several journeys, a failed read shows no badge and
/// blocks nothing; (4) the proxy goes to the CRM read with exactly <c>crm.visit-plan.read</c>; (5) the new texts in seven
/// languages (the presentation card's included).
/// </summary>
public sealed class VisitWorkspaceW3Fix2WebTests
{
    private const string GatewayUrl = "http://gateway.test";
    private static readonly Guid TenantId = Guid.Parse("97c59330-dbc4-4665-b29c-0c26dbb5cc93");
    private static readonly string[] Cultures = ["", "en", "tr", "fr", "es", "zh", "ar", "ru"];

    private static readonly string[] WorkspaceKeys =
        ["NoPresentationContent", "NoPresentationContentHint", "SeveralJourneys", "ContentReason_no_approved_content", "ContentReason_ambiguous_journey"];

    private static readonly string[] PresentationKeys =
        ["ProductInfo", "NoApprovedContent", "NoContentReason_no_approved_content", "NoContentReason_ambiguous_journey"];

    [Fact]
    public void F1_the_reason_is_the_first_known_warning_and_the_sign_marks_zero_or_several_journeys()
    {
        var node = RunNode("const C = require('" + Path.Combine(ScriptDir("VisitWorkspace"), "workspace-core.js").Replace("\\", "/") + "');\n" + """
            process.stdout.write(JSON.stringify({
              reason: [C.noContentReason({ warnings: ['journey_audience_mismatch', 'ambiguous_journey'] }), C.noContentReason({ warnings: ['no_approved_content'] }),
                       C.noContentReason({ warnings: [] }), C.noContentReason({}), C.noContentReason(null)],
              badge: [C.journeyBadge(0), C.journeyBadge(1), C.journeyBadge(2), C.journeyBadge(undefined), C.journeyBadge(null)]
            }));
            """);
        Assert.NotNull(node);
        var r = JsonDocument.Parse(node!).RootElement;
        Assert.Equal(new[] { "ambiguous_journey", "no_approved_content", "no_approved_content", "no_approved_content", "no_approved_content" },
            r.GetProperty("reason").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(new[] { "none", null, "several", null, null }, r.GetProperty("badge").EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Null ? null : x.GetString()));
    }

    [Fact]
    public void F2_the_detail_panel_says_no_presentation_content_under_a_product_without_steps_with_the_reason_as_hint()
    {
        var smoke = RunNode("process.argv[2] = '" + CrmScripts() + "'; require('" + SmokeFile("visit-workspace-design-smoke.js") + "');");
        Assert.NotNull(smoke);
        var content = JsonDocument.Parse(smoke!).RootElement.GetProperty("vw-detail-content").GetProperty("html").GetString()!;
        Assert.Contains("2 içerik adımı", content);                    // the product WITH steps is unchanged
        Assert.Contains("<span class=\"vw-no-content\" title=\"Bu ürün için birden fazla içerik yolculuğu var; pazarlama birini seçmeli.\">", content);
        Assert.Contains("Sunum içeriği yok</span>", content);
        Assert.Equal(1, content.Split("vw-no-content").Length - 1);   // only under the step-less product
    }

    [Fact]
    public void F3_the_apply_products_dialog_reads_the_content_once_marks_the_products_and_a_failed_read_blocks_nothing()
    {
        var ok = Plan("ok");
        var results = ok.GetProperty("productResults").GetString()!;
        Assert.Contains("vw-content-badge vw-content-badge-none", results);
        Assert.Contains(">Sunum içeriği yok</span>", results);
        Assert.Contains("title=\"Bu ürünün yayımlanmış sunum içeriği yok; ziyarette ürün kartı olarak gelir.\"", results);
        Assert.Contains("vw-content-badge vw-content-badge-several\">Birden fazla içerik yolculuğu</span>", results);
        var calls = ok.GetProperty("calls").EnumerateArray().Select(c => c.GetString()!).ToList();
        Assert.Single(calls, c => c.StartsWith("GET /plan/product-content?productIds=", StringComparison.Ordinal));
        Assert.Contains("GET /plan/product-content?productIds=" + Uri.EscapeDataString("pA,pB"), calls);
        AssertPickedAndApplied(ok);                                    // the sign never blocks the pick

        var failed = Plan("fail");
        Assert.DoesNotContain("vw-content-badge", failed.GetProperty("productResults").GetString());
        Assert.Contains("<bdi>Tutukon</bdi>", failed.GetProperty("productResults").GetString());
        AssertPickedAndApplied(failed);
    }

    [Fact]
    public async Task F4_the_proxy_goes_to_the_crm_read_with_exactly_the_read_key()
    {
        var (denied, deniedController) = Arrange("crm.visit-plan.generate", "crm.visit-plan.apply");
        Assert.Equal(403, Status(await deniedController.ProductContent(CancellationToken.None)));
        Assert.Empty(denied.Requests);

        var (gateway, controller) = Arrange("crm.visit-plan.read");
        controller.HttpContext.Request.QueryString = new QueryString("?productIds=a,b");
        Assert.Equal(200, Status(await controller.ProductContent(CancellationToken.None)));
        var request = Assert.Single(gateway.Requests);
        Assert.Equal(("GET", GatewayUrl + "/api/crm/visit-plan/product-content?productIds=a,b", TenantId.ToString()), request);

        var attribute = typeof(VisitPlanningController).GetMethod(nameof(VisitPlanningController.ProductContent))!
            .GetCustomAttributes(typeof(HttpGetAttribute), false).Cast<HttpGetAttribute>().Single();
        Assert.Equal("api/product-content", attribute.Template);
    }

    [Fact]
    public void F5_the_new_texts_are_in_seven_languages_without_an_english_echo()
    {
        foreach (var key in WorkspaceKeys) { Assert.Contains(key, VisitWorkspaceIndex.ScriptKeys); }
        foreach (var key in PresentationKeys) { Assert.Contains(key, VisitPresentationIndex.ScriptKeys); }

        foreach (var (folder, family, keys) in new[] { ("VisitWorkspace", "VisitWorkspaceIndex", WorkspaceKeys), ("VisitPresentation", "VisitPresentationIndex", PresentationKeys) })
        {
            var en = Resx(folder, family, "en");
            foreach (var culture in Cultures)
            {
                var texts = Resx(folder, family, culture);
                foreach (var key in keys)
                {
                    Assert.True(texts.TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{family}.{culture}: {key}");
                    if (culture is not ("" or "en")) { Assert.NotEqual(en[key], text); }
                }
            }
        }

        // TR with its diacritics (decision 0.2 / 0.5 wording)
        Assert.Equal("Bu ürün için yayımlanmış içerik yok.", Resx("VisitPresentation", "VisitPresentationIndex", "tr")["NoContentReason_no_approved_content"]);
        Assert.Equal("Bu ürün için birden fazla içerik yolculuğu var; pazarlama birini seçmeli.", Resx("VisitPresentation", "VisitPresentationIndex", "tr")["NoContentReason_ambiguous_journey"]);
        Assert.Equal("Onaylı sunum içeriği yok · sözlü anlatım", Resx("VisitPresentation", "VisitPresentationIndex", "tr")["NoApprovedContent"]);
        Assert.Equal("Bu ürünün yayımlanmış sunum içeriği yok; ziyarette ürün kartı olarak gelir.", Resx("VisitWorkspace", "VisitWorkspaceIndex", "tr")["NoPresentationContentHint"]);
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────

    private static void AssertPickedAndApplied(JsonElement smoke)
    {
        Assert.Contains("<bdi>Tutukon</bdi>", smoke.GetProperty("picked").GetString());
        var put = smoke.GetProperty("productsPut")[1];
        var p1 = put.GetProperty("selectedContacts").EnumerateArray().Single(c => c.GetProperty("contactId").GetString() == "p1");
        Assert.Contains(p1.GetProperty("products").EnumerateArray(), p => p.GetProperty("productId").GetString() == "pA");
    }

    private static JsonElement Plan(string contentMode)
    {
        var node = RunNode("process.argv[2] = '" + CrmScripts() + "'; process.argv[3] = 'draft'; process.argv[4] = '" + contentMode + "'; require('"
                           + SmokeFile("visit-workspace-plan-smoke.js") + "');");
        Assert.NotNull(node);
        return JsonDocument.Parse(node!).RootElement.Clone();
    }

    private static (Gateway, VisitPlanningController) Arrange(params string[] permissions)
    {
        var gateway = new Gateway();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = GatewayUrl }).Build();
        var controller = new VisitPlanningController(new HttpClient(gateway), configuration, NullLogger<VisitPlanningController>.Instance);
        var claims = new List<Claim> { new("tenantId", TenantId.ToString()) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
        };
        return (gateway, controller);
    }

    private static int Status(IActionResult result) => result switch
    {
        ObjectResult o => o.StatusCode ?? 200,
        ContentResult c => c.StatusCode ?? 200,
        StatusCodeResult s => s.StatusCode,
        _ => 200
    };

    private static string? RunNode(string code)
    {
        var temp = Path.Combine(Path.GetTempPath(), "vwfix2-" + Guid.NewGuid().ToString("N") + ".js");
        File.WriteAllText(temp, code, new UTF8Encoding(false));
        try
        {
            using var process = Process.Start(new ProcessStartInfo("node", "\"" + temp + "\"")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
            });
            if (process is null) return null;
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000);
            Assert.True(process.ExitCode == 0, error);
            return output;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // no Node on the machine: the callers assert NotNull (these rules need the Node run)
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static string CrmScripts() => Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM").Replace("\\", "/");

    private static string ScriptDir(string module) => Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", module);

    private static string SmokeFile(string file)
        => Path.Combine(Path.GetDirectoryName(WebRoot())!, "Diten.Web.Tests", "Js", file).Replace("\\", "/");

    private static Dictionary<string, string> Resx(string folder, string family, string culture)
    {
        var file = family + (culture.Length == 0 ? "" : "." + culture) + ".resx";
        return XDocument.Load(Path.Combine(WebRoot(), "Resources", "Views", "CRM", folder, file)).Root!
            .Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);
    }

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }

    private sealed class Gateway : HttpMessageHandler
    {
        public List<(string Method, string Uri, string? Tenant)> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add((request.Method.Method, request.RequestUri!.ToString(),
                request.Headers.TryGetValues("X-Tenant-Id", out var t) ? t.Single() : null));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"data\":[]}", Encoding.UTF8, "application/json")
            });
        }
    }
}
