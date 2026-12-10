using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers;
using Diten.Web.Models.Procurement.Grn;
using Diten.Web.Tests.Security;
using Diten.Web.Views.Procurement.Grn;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Procurement;

/// <summary>
/// MOD-0142 DL-6 (sipariş bağı) on the Web side, measured on the production controller, view, script and RESX files:
/// AC-P6 / AC-P12 (the Create form shows PO_NOT_RECEIVABLE, PO_LINE_MISMATCH, PO_QUANTITY_EXCEEDED and CONFLICT as page texts,
/// never raw), AC-P11 (the order-line picker: the proxy reads /api/grn/po-lines/{poId} and localizes its refusals; the
/// Create form carries the picker, not a free-text order-line field — the Y-1 gate) and the 7-language parity of every
/// new key (non-English values differ from English).
/// </summary>
public sealed class GrnPoLinkWebTests
{
    private const string Gateway = "http://gateway.test";

    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private static readonly string[] NewKeys =
    [
        "ErrorPoNotReceivable", "ErrorPoLineMismatch", "ErrorPoQuantityExceeded",
        "PoLinePickerPlaceholder", "PoLinePickerOrdered", "PoLinePickerRemaining", "PoLinePickerCompleted",
        "PoLinePickerNotFound", "PoLinePickerNotReceivable", "PoLinePickerLoadFailed"
    ];

    [Theory]
    [InlineData("PO_NOT_RECEIVABLE", "page:ErrorPoNotReceivable")]
    [InlineData("PO_LINE_MISMATCH", "page:ErrorPoLineMismatch")]
    [InlineData("PO_QUANTITY_EXCEEDED", "page:ErrorPoQuantityExceeded")]
    [InlineData("CONFLICT", "page:ErrorConflict")]
    public async Task Create_form_shows_the_purchase_order_codes_as_page_texts_not_raw(string code, string expected)
    {
        var status = code == "CONFLICT" ? 409 : 422;
        var controller = Controller(new Fixed((HttpStatusCode)status, $"{{\"success\":false,\"errors\":[\"{code}\"]}}"));

        Assert.IsType<ViewResult>(await controller.Create(new GrnEditViewModel()));

        var errors = controller.ModelState[string.Empty]!.Errors.Select(e => e.ErrorMessage).ToList();
        Assert.Equal([expected], errors);
        Assert.DoesNotContain(errors, e => e.Contains(code, StringComparison.Ordinal));
    }

    [Fact]
    public void Every_new_key_exists_in_all_seven_languages_and_is_translated()
    {
        var dir = Path.Combine(Web(), "Resources", "Views", "Procurement", "Grn");
        var english = Values(Path.Combine(dir, "GrnIndex.en.resx"));
        foreach (var lang in Languages)
        {
            var values = Values(Path.Combine(dir, $"GrnIndex.{lang}.resx"));
            foreach (var key in NewKeys)
            {
                Assert.True(values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{lang}: {key} missing");
                if (lang != "en")
                    Assert.True(english[key] != value, $"{lang}: {key} is the English text");
            }
        }
    }

    // ── the picker proxy ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Picker_proxy_reads_the_order_lines_through_the_gateway_and_returns_them()
    {
        var handler = new Fixed(HttpStatusCode.OK,
            "{\"data\":{\"poId\":\"PO 1\",\"poStatus\":\"Approved\",\"lines\":[{\"poLineId\":\"1\",\"itemId\":\"I\",\"skuId\":\"S\",\"uomId\":\"BOX\",\"orderedQuantity\":\"10\",\"receivedQuantity\":\"4\",\"remainingQuantity\":\"6\",\"completed\":false}]},\"isSuccessful\":true,\"statusCode\":200,\"errors\":[]}");
        var controller = Controller(handler);

        var result = Assert.IsType<JsonResult>(await controller.PoLines("PO 1"));

        Assert.Equal($"{Gateway}/api/grn/po-lines/PO%201", handler.LastUri!.AbsoluteUri);
        Assert.Equal("Bearer", handler.LastAuthorization?.Scheme);
        var json = JsonSerializer.Serialize(result.Value);
        Assert.Contains("\"success\":true", json, StringComparison.Ordinal);
        Assert.Contains("\"RemainingQuantity\":\"6\"", json, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(404, "{\"errors\":[\"NOT_FOUND\"]}", "page:PoLinePickerNotFound")]
    [InlineData(422, "{\"errors\":[\"PO_NOT_RECEIVABLE\"]}", "page:PoLinePickerNotReceivable")]
    [InlineData(403, "{\"errors\":[\"FORBIDDEN\"]}", "shared:AccessDenied")]
    [InlineData(500, "upstream exploded at line 42", "page:PoLinePickerLoadFailed")]
    public async Task Picker_proxy_localizes_every_refusal_and_never_passes_a_code_through(int status, string body, string expected)
    {
        var result = Assert.IsType<ObjectResult>(await Controller(new Fixed((HttpStatusCode)status, body)).PoLines("PO-1"));

        Assert.Equal(status, result.StatusCode);
        var json = JsonSerializer.Serialize(result.Value);
        Assert.Contains(expected, json, StringComparison.Ordinal);
        Assert.DoesNotMatch(new Regex("\"[A-Z]+_[A-Z_]+\""), json);
    }

    [Fact]
    public async Task Picker_proxy_transport_failure_is_502_without_the_exception_text()
    {
        var result = Assert.IsType<ObjectResult>(await Controller(new Throwing()).PoLines("PO-1"));

        Assert.Equal(502, result.StatusCode);
        var json = JsonSerializer.Serialize(result.Value);
        Assert.Contains("page:PoLinePickerLoadFailed", json, StringComparison.Ordinal);
        Assert.DoesNotContain(Throwing.Secret, json, StringComparison.Ordinal);
    }

    // ── the Create form carries the picker (Y-1 gate) ─────────────────────────────────────────────────────────────

    [Fact]
    public void Create_form_has_the_order_line_picker_and_the_script_that_feeds_it()
    {
        var web = Web();
        var form = File.ReadAllText(Path.Combine(web, "Views", "Procurement", "Grn", "_Form.cshtml"));
        var create = File.ReadAllText(Path.Combine(web, "Views", "Procurement", "Grn", "Create.cshtml"));
        var script = File.ReadAllText(Path.Combine(web, "wwwroot", "assets", "js", "Procurement", "Grn", "form.js"));

        // on the Create form (picker = !isEdit) the order line is a <select> picker, hidden and disabled without an order code
        Assert.Contains("var picker = !isEdit;", form, StringComparison.Ordinal);
        Assert.Matches(new Regex("<select asp-for=\"Lines\\[i\\]\\.PoLineId\" class=\"[^\"]*grn-po-line-picker[^\"]*\" data-line-field=\"PoLineId\"\\s+disabled=\"@\\(!hasPo\\)\""), form);
        Assert.Contains("data-po-picker=\"@(picker ? \"true\" : \"false\")\"", form, StringComparison.Ordinal);
        Assert.Contains("data-po-lines-url=\"/Grn/po-lines/\"", form, StringComparison.Ordinal);
        Assert.Contains("id=\"grnPoLinesMessage\"", form, StringComparison.Ordinal);
        foreach (var key in new[] { "PoLinePickerOrdered", "PoLinePickerRemaining", "PoLinePickerCompleted", "PoLinePickerLoadFailed", "PoLinePickerPlaceholder" })
            Assert.Contains($"Localizer[\"{key}\"]", form, StringComparison.Ordinal);

        Assert.Contains("form.js", create, StringComparison.Ordinal);
        Assert.Contains("option.disabled = !!line.completed;", script, StringComparison.Ordinal);
        Assert.Contains("table.getAttribute('data-po-lines-url') + encodeURIComponent(poId)", script, StringComparison.Ordinal);
    }

    private static string Web() => Path.Combine(ProxyHarness.RepoRoot(), "frontend", "Diten.Web");

    private static Dictionary<string, string> Values(string path) =>
        XDocument.Load(path).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);

    private static GrnController Controller(HttpMessageHandler handler)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();
        var controller = new GrnController(new HttpClient(handler), configuration,
            new KeyLocalizer<SharedResource>("shared"), new KeyLocalizer<GrnIndex>("page"), NullLogger<GrnController>.Instance);
        var claims = new List<Claim> { new("tenantId", "66666666-6666-6666-6666-666666666666") };
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        http.Request.Headers.Cookie = "access_token=test-token";
        controller.ControllerContext = new ControllerContext { HttpContext = http };
        return controller;
    }

    private sealed class Fixed(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public Uri? LastUri { get; private set; }

        public System.Net.Http.Headers.AuthenticationHeaderValue? LastAuthorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastUri = request.RequestUri;
            LastAuthorization = request.Headers.Authorization;
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
        }
    }

    private sealed class Throwing : HttpMessageHandler
    {
        public const string Secret = "connection refused 10.0.0.7";

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new HttpRequestException(Secret);
    }

    private sealed class KeyLocalizer<T>(string prefix) : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, $"{prefix}:{name}");
        public LocalizedString this[string name, params object[] arguments] => this[name];
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}
