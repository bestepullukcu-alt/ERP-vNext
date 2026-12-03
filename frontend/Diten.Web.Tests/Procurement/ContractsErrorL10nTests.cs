using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers;
using Diten.Web.Models.Procurement.Contracts;
using Diten.Web.Tests.Security;
using Diten.Web.Views.Procurement.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Procurement;

/// <summary>
/// WP-PROC-COMMON-01 DL-1 (MOD-0144 DL-2, AC-B1…AC-B4): Contracts never shows a Procurement error code raw. The form
/// maps it server-side to a page resource; the Details actions (details.js) and the list delete / bulk delete paths
/// (index.js) map it from the page's L10n payload. An unmapped code, a free-text validator message, a non-JSON body
/// and a transport failure all fall back to the shared GatewayError text; a 403 is AccessDenied. Every key exists in
/// all 7 tenant languages and differs from English outside English. Measured on the production controller, scripts,
/// views and RESX files.
/// </summary>
public sealed class ContractsErrorL10nTests
{
    private const string Gateway = "http://gateway.test";

    private static readonly string[] Codes =
        ["INVALID_STATE", "NOT_FOUND", "UNKNOWN_REFERENCE", "VALIDATION_FAILED", "DUPLICATE_CLAUSE", "SUPPLIER_NOT_TRANSACTABLE"];

    private static readonly string[] Keys =
        ["ErrorInvalidState", "ErrorNotFound", "ErrorUnknownReference", "ErrorValidationFailed", "ErrorDuplicateClause", "ErrorSupplierNotTransactable"];

    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    public static TheoryData<string, string> MappedCodes()
    {
        var data = new TheoryData<string, string>();
        foreach (var (code, key) in Codes.Zip(Keys))
            data.Add(code, $"page:{key}");
        return data;
    }

    [Theory]
    [MemberData(nameof(MappedCodes))]
    public async Task Form_refusal_shows_the_localized_text_not_the_code(string code, string expected)
    {
        var errors = await FormErrors(422, $"{{\"success\":false,\"errors\":[\"{code}\"]}}");

        Assert.Equal([expected], errors);
        Assert.DoesNotContain(errors, e => e.Contains(code, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Form_unmapped_code_and_validator_free_text_fall_back_to_the_general_text()
    {
        Assert.Equal(["shared:GatewayError"], await FormErrors(409, "{\"success\":false,\"errors\":[\"SOMETHING_NEW\"]}"));
        Assert.Equal(["shared:GatewayError"],
            await FormErrors(400, "{\"success\":false,\"errors\":[\"'Lines' must not be empty.\",\"Quantity must be greater than 0.\"]}"));
    }

    [Fact]
    public async Task Form_non_json_body_and_403_never_reach_the_user_raw()
    {
        Assert.Equal(["shared:GatewayError"], await FormErrors(500, "upstream exploded at line 42"));
        Assert.Equal(["shared:AccessDenied"], await FormErrors(403, "{\"errors\":[\"FORBIDDEN\"]}"));
    }

    [Fact]
    public async Task Form_transport_failure_hides_the_exception_message()
    {
        var errors = await FormErrors(handler: new Throwing());
        Assert.Equal(["shared:GatewayError"], errors);
        Assert.DoesNotContain(errors, e => e.Contains(Throwing.Secret, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Lifecycle_proxy_failure_hides_the_exception_message()
    {
        var controller = Controller(new Throwing());
        var result = Assert.IsType<ObjectResult>(await controller.Activate("CON-1"));
        Assert.Equal(502, result.StatusCode);
        var body = System.Text.Json.JsonSerializer.Serialize(result.Value);
        Assert.Contains("shared:GatewayError", body, StringComparison.Ordinal);
        Assert.DoesNotContain(Throwing.Secret, body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Draft_edit_refusal_is_mapped_like_the_create_form()
    {
        var controller = Controller(new Fixed(HttpStatusCode.UnprocessableEntity, "{\"success\":false,\"errors\":[\"VALIDATION_FAILED\",\"Unexpected raw text\"]}"));
        Assert.IsType<ViewResult>(await controller.Edit("CON-1", new ContractEditViewModel { Status = "Draft" }));
        var errors = controller.ModelState[string.Empty]!.Errors.Select(e => e.ErrorMessage).ToList();
        Assert.Equal(["page:ErrorValidationFailed", "shared:GatewayError"], errors);

        var failing = Controller(new Throwing());
        Assert.IsType<ViewResult>(await failing.Edit("CON-1", new ContractEditViewModel { Status = "Draft" }));
        Assert.Equal(["shared:GatewayError"], failing.ModelState[string.Empty]!.Errors.Select(e => e.ErrorMessage).ToList());
    }

    [Fact]
    public void Clause_library_add_shows_the_mapped_text_not_the_first_raw_error()
    {
        var index = File.ReadAllText(Path.Combine(Web(), "wwwroot", "assets", "js", "Procurement", "Contracts", "index.js"));
        Assert.DoesNotContain("err?.error?.code || L.ErrorOccurred", index, StringComparison.Ordinal);
        Assert.DoesNotContain("(err?.errors || err?.Errors || [])[0]", index, StringComparison.Ordinal);
    }

    [Fact]
    public void Every_mapped_key_exists_in_all_seven_languages_and_is_translated()
    {
        var dir = Path.Combine(Web(), "Resources", "Views", "Procurement", "Contracts");
        var english = Values(Path.Combine(dir, "ContractsIndex.en.resx"));
        foreach (var lang in Languages)
        {
            var values = Values(Path.Combine(dir, $"ContractsIndex.{lang}.resx"));
            foreach (var key in Keys)
            {
                Assert.True(values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{lang}: {key} missing");
                if (lang != "en")
                    Assert.NotEqual(english[key], value);
            }
        }
    }

    [Fact]
    public void Controller_details_js_and_index_js_map_the_same_codes_to_the_same_keys_and_the_views_ship_the_texts()
    {
        var web = Web();
        var controller = File.ReadAllText(Path.Combine(web, "Controllers", "ContractsController.cs"));
        var details = File.ReadAllText(Path.Combine(web, "wwwroot", "assets", "js", "Procurement", "Contracts", "details.js"));
        var index = File.ReadAllText(Path.Combine(web, "wwwroot", "assets", "js", "Procurement", "Contracts", "index.js"));
        var detailsView = File.ReadAllText(Path.Combine(web, "Views", "Procurement", "Contracts", "Details.cshtml"));
        var indexL10n = File.ReadAllText(Path.Combine(web, "Views", "Procurement", "Contracts", "_IndexL10n.cshtml"));

        var expected = Codes.Zip(Keys).ToList();
        Assert.Equal(expected, Regex.Matches(controller, "\\[\"([A-Z_]+)\"\\] = \"(Error[A-Za-z]+)\"").Select(m => (m.Groups[1].Value, m.Groups[2].Value)).ToList());
        Assert.Equal(expected, Regex.Matches(details, "([A-Z_]+): '(Error[A-Za-z]+)'").Select(m => (m.Groups[1].Value, m.Groups[2].Value)).ToList());
        Assert.Equal(expected, Regex.Matches(index, "([A-Z_]+): '(Error[A-Za-z]+)'").Select(m => (m.Groups[1].Value, m.Groups[2].Value)).ToList());
        foreach (var view in new[] { detailsView, indexL10n })
        {
            foreach (var key in Keys)
                Assert.Contains($"{key} = Localizer[\"{key}\"].Value", view, StringComparison.Ordinal);
            foreach (var shared in new[] { "GatewayError", "AccessDenied", "Unauthorized" })
                Assert.Contains($"{shared} = SharedLocalizer[\"{shared}\"].Value", view, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Scripts_never_join_raw_errors_and_list_deletes_explain_the_refusal()
    {
        var js = Path.Combine(Web(), "wwwroot", "assets", "js", "Procurement", "Contracts");
        var details = File.ReadAllText(Path.Combine(js, "details.js"));
        var index = File.ReadAllText(Path.Combine(js, "index.js"));

        foreach (var script in new[] { details, index })
        {
            Assert.DoesNotContain("errs.join(", script, StringComparison.Ordinal);
            Assert.DoesNotContain("return code;", script, StringComparison.Ordinal);
            Assert.Contains("errs.map(errorText)", script, StringComparison.Ordinal);
        }

        // delete + bulk delete: the refusal is read and shown, not swallowed into a thrown Error
        Assert.DoesNotContain("throw new Error('Delete failed.')", index, StringComparison.Ordinal);
        Assert.DoesNotContain("throw new Error('Bulk delete failed.')", index, StringComparison.Ordinal);
        Assert.True(Regex.Matches(index, @"if \(!res\.ok\) \{ window\.showToast\?\.\(await readErrors\(res\), 'error'\); return; \}").Count >= 2,
            "index.js delete / bulk delete paths must show readErrors(res)");
    }

    private static string Web() => Path.Combine(ProxyHarness.RepoRoot(), "frontend", "Diten.Web");

    private static Dictionary<string, string> Values(string path) =>
        XDocument.Load(path).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);

    private static async Task<List<string>> FormErrors(int status = 200, string body = "", HttpMessageHandler? handler = null)
    {
        var controller = Controller(handler ?? new Fixed((HttpStatusCode)status, body));
        Assert.IsType<ViewResult>(await controller.Create(new ContractEditViewModel()));
        return controller.ModelState[string.Empty]!.Errors.Select(e => e.ErrorMessage).ToList();
    }

    private static ContractsController Controller(HttpMessageHandler handler)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();
        var controller = new ContractsController(new HttpClient(handler), configuration,
            new KeyLocalizer<SharedResource>("shared"), new KeyLocalizer<ContractsIndex>("page"), NullLogger<ContractsController>.Instance);
        var claims = new List<Claim> { new("tenantId", "66666666-6666-6666-6666-666666666666") };
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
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
