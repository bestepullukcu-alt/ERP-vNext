using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.Web.Controllers;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.LabelPrints;
using Diten.Web.Views.Warehouse.LabelTemplates;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0182 DL-4 — the two same-origin label proxies driven on the REAL controllers with a Gateway handler (pack §11; AC-34, AC-47 … AC-52):
/// every write carries [ValidateAntiForgeryToken] and there is no delete; an action without its key is refused 403 and never reaches the
/// Gateway; the page's Accept-Language, the Idempotency-Key and the If-Match travel on; the PDF passes through untouched with its hash; the
/// preview's PNG reaches the page; a LABEL_SOURCE_INVALID answer is worded by its reason; a reprint without a reason is left to the service
/// (its own 422).
/// </summary>
public sealed class LabelProxyControllerTests
{
    private const string Gateway = "http://gateway.test";
    private static readonly Guid TenantId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    private static readonly Guid CompanyId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private const string Me = "55555555-0000-0000-0000-000000000001";
    private const string TemplateId = "c1111111-0000-0000-0000-000000000001";
    private const string JobId = "c2222222-0000-0000-0000-000000000002";
    private const string LocationId = "a2222222-0000-0000-0000-000000000002";
    private const string Key = "d5555555-0000-4000-8000-000000000005";

    private static readonly string[] AllKeys =
    [
        BarcodePermissionKeys.LabelTemplatesRead, BarcodePermissionKeys.LabelTemplatesCreate, BarcodePermissionKeys.LabelTemplatesUpdate,
        BarcodePermissionKeys.LabelTemplatesActivate, BarcodePermissionKeys.LabelTemplatesDeactivate, BarcodePermissionKeys.LabelPrintsRead,
        BarcodePermissionKeys.LabelPrintsCreate
    ];

    private static string[] Without(string key) => AllKeys.Where(k => k != key).ToArray();

    private static string Template(string status = "Active") =>
        $$"""{"templateId":"{{TemplateId}}","name":"Raf 100x50","labelType":"Location","size":"100x50","humanReadableFields":["BinCode","Role"],"isDefault":true,"status":"{{status}}","createdBy":"{{Me}}","createdByName":"Ayse Calisan","createdAt":"2026-12-01T08:00:00.000Z","version":2,"contractVersion":"v1"}""";

    private static string Job(bool reprint = false, string language = "tr", string? pdfLanguage = null) =>
        $$"""{"jobId":"{{JobId}}","number":"GMG-LBL-000001","labelType":"Location","templateId":"{{TemplateId}}","templateVersion":2,"templateName":"Raf 100x50","size":"100x50","sources":[{"locationId":"{{LocationId}}","locationCode":"A-01","scope":"Single","binCount":1}],"copies":1,"labelCount":1,"language":"{{language}}","pdfLanguage":"{{pdfLanguage ?? language}}","isReprint":{{(reprint ? "true" : "false")}},"fileSha256":"{{new string('a', 64)}}","fileSize":1234,"createdBy":"{{Me}}","createdByName":"Ayse Calisan","createdAt":"2026-12-01T08:00:00.000Z","contractVersion":"v1"}""";

    private static LabelTemplateWriteRequest TemplateBody() => new()
    {
        IdempotencyKey = Key, IfMatch = "W/\"2\"", Name = "Raf 100x50", LabelType = "Location", Size = "100x50", HumanReadableFields = ["BinCode", "Role"]
    };

    private static LabelPrintWriteRequest PrintBody() => new()
    {
        IdempotencyKey = Key, LabelType = "Location", TemplateId = TemplateId, Sources = [new LabelSourceWriteRequest { LocationId = LocationId, Scope = "Below" }], Copies = 2,
        Language = "tr"
    };

    // ── antiforgery, verbs, no delete ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(typeof(LabelTemplatesController), 4)]
    [InlineData(typeof(LabelPrintsController), 2)]
    public void Every_write_carries_the_antiforgery_check_and_no_screen_has_a_delete(Type controller, int writes)
    {
        var actions = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>().Any()).ToList();
        var posts = actions.Where(m => m.GetCustomAttribute<HttpPostAttribute>() is not null).ToList();
        Assert.Equal(writes, posts.Count);
        Assert.All(posts, m => Assert.True(m.GetCustomAttribute<ValidateAntiForgeryTokenAttribute>() is not null, $"{controller.Name}.{m.Name} lacks [ValidateAntiForgeryToken]"));
        Assert.All(actions, m => Assert.Single(m.GetCustomAttributes<HttpMethodAttribute>()));
        // a template is deactivated, a print job is insert-only: no delete, no put, no bulk
        Assert.DoesNotContain(actions, m => m.GetCustomAttribute<HttpDeleteAttribute>() is not null || m.GetCustomAttribute<HttpPutAttribute>() is not null);
        Assert.DoesNotContain(actions, m => m.Name.Contains("Delete", StringComparison.OrdinalIgnoreCase) || m.Name.Contains("Bulk", StringComparison.OrdinalIgnoreCase));
        Assert.NotNull(controller.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
    }

    [Fact]
    public async Task Every_action_without_its_key_is_refused_and_never_reaches_the_gateway()
    {
        var gateway = new FakeGateway();
        var results = new[]
        {
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesRead), ("start", "0"), ("length", "25")).List(CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesRead)).Export(CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesRead)).Template(TemplateId, CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesCreate)).Create(TemplateBody(), CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesUpdate)).Edit(TemplateId, TemplateBody(), CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesActivate)).Activate(TemplateId, TemplateBody(), CancellationToken.None),
            await Templates(gateway, Without(BarcodePermissionKeys.LabelTemplatesDeactivate)).Deactivate(TemplateId, TemplateBody(), CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsRead), ("start", "0"), ("length", "25")).List(CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsRead)).Export(CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsRead)).Job(JobId, CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsRead)).Download(JobId, CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsCreate)).TemplateOptions("Location", CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsCreate)).Locations(null, CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsCreate)).Preview(PrintBody(), CancellationToken.None),
            await Prints(gateway, Without(BarcodePermissionKeys.LabelPrintsCreate)).Create(PrintBody(), CancellationToken.None)
        };

        Assert.All(results, r => Assert.Equal(403, Status(r)));
        Assert.All(results, r => Assert.Equal(BarcodeErrorMessages.NoPermission, Message(r))); // never "403" / "Forbidden" as text
        Assert.Empty(gateway.Requests);
    }

    // ── templates ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task A_template_write_carries_its_key_its_if_match_and_the_pages_language_and_the_fields_of_its_kind_only()
    {
        var gateway = new FakeGateway();
        gateway.On($"/api/warehouse/barcode/label-templates/{TemplateId}", 200, Template());
        gateway.On($"/api/warehouse/barcode/label-templates/{TemplateId}/update", 200, Template());
        var edit = TemplateBody();
        edit.LabelType = null;
        var result = await Templates(gateway, AllKeys, language: "tr-TR").Edit(TemplateId, edit, CancellationToken.None);
        Assert.Equal(200, Status(result));
        var write = Assert.Single(gateway.Requests, r => r.Method == "POST");
        Assert.Equal($"/api/warehouse/barcode/label-templates/{TemplateId}/update", write.PathAndQuery);
        Assert.Equal(Key, write.IdempotencyKey);
        Assert.Equal("W/\"2\"", write.IfMatch);
        Assert.Contains("tr", write.Language ?? string.Empty, StringComparison.Ordinal);
        using (var body = JsonDocument.Parse(write.Body))
        {
            Assert.False(body.RootElement.TryGetProperty("labelType", out _)); // the kind is set once
            Assert.Equal(["BinCode", "Role"], body.RootElement.GetProperty("humanReadableFields").EnumerateArray().Select(f => f.GetString()));
        }

        // a field of ANOTHER kind (a lot line on a shelf template) never reaches the service; neither does a kind on the edit
        var foreign = TemplateBody();
        foreign.LabelType = null;
        foreign.HumanReadableFields = ["BinCode", "Lot"];
        var before = gateway.Requests.Count(r => r.Method == "POST");
        Assert.Equal(400, Status(await Templates(gateway, AllKeys).Edit(TemplateId, foreign, CancellationToken.None)));
        Assert.Equal(400, Status(await Templates(gateway, AllKeys).Edit(TemplateId, TemplateBody(), CancellationToken.None)));
        Assert.Equal(before, gateway.Requests.Count(r => r.Method == "POST"));
    }

    [Fact]
    public async Task The_template_row_carries_names_and_an_etag_and_a_name_clash_reads_as_its_own_sentence()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/label-templates", 409,
            """{"error":{"code":"LABEL_TEMPLATE_NAME_TAKEN","message":"taken","correlationId":"9f0c0a5e-0000-0000-0000-000000000001"},"contractVersion":"v1"}""");
        var clash = await Templates(gateway, AllKeys).Create(TemplateBody(), CancellationToken.None);
        Assert.Equal(409, Status(clash));
        Assert.Equal("Barcode.Error.LABEL_TEMPLATE_NAME_TAKEN", Message(clash));

        var row = LabelTemplatesController.Row(System.Text.Json.Nodes.JsonNode.Parse(Template())!.AsObject());
        Assert.Equal("W/\"2\"", row["etag"]!.GetValue<string>());
        Assert.Null(row["createdBy"]); // the creator by name only
    }

    // ── prints ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task The_pdf_passes_through_untouched_with_its_hash_and_is_never_cached()
    {
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.7\nfake label pdf\n%%EOF");
        var sha = Convert.ToHexString(SHA256.HashData(pdf)).ToLowerInvariant();
        var gateway = new FakeGateway();
        gateway.OnBytes($"/api/warehouse/barcode/label-prints/{JobId}/file", pdf, "application/pdf", sha);
        var controller = Prints(gateway, [BarcodePermissionKeys.LabelPrintsRead]);
        var result = Assert.IsType<FileContentResult>(await controller.Download(JobId, CancellationToken.None));
        Assert.Equal(pdf, result.FileContents);
        Assert.Equal("application/pdf", result.ContentType);
        Assert.True(string.IsNullOrEmpty(result.FileDownloadName)); // inline: the browser's viewer opens and prints it
        Assert.Equal(sha, controller.Response.Headers["X-Content-SHA256"].ToString());
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
        // WP-0182-DL4-FIX-01 (KK-12 (2)): the browser is told not to sniff the bytes as anything but the declared PDF
        Assert.Equal("nosniff", controller.Response.Headers["X-Content-Type-Options"].ToString());

        // another company's job: the service's 404 stays a 404 — no PDF bytes, no hash
        var foreign = new FakeGateway();
        foreign.On($"/api/warehouse/barcode/label-prints/{JobId}/file", 404,
            """{"error":{"code":"LABEL_PRINT_NOT_FOUND","message":"x","correlationId":"9f0c0a5e-0000-0000-0000-000000000002"},"contractVersion":"v1"}""");
        var refusedController = Prints(foreign, [BarcodePermissionKeys.LabelPrintsRead]);
        var refused = await refusedController.Download(JobId, CancellationToken.None);
        Assert.IsNotType<FileContentResult>(refused);
        Assert.Equal(404, Status(refused));
        Assert.DoesNotContain("%PDF", Body(refused), StringComparison.Ordinal);
        Assert.False(refusedController.Response.Headers.ContainsKey("X-Content-SHA256"));
    }

    [Fact]
    public async Task FIX01_the_preview_and_the_job_hand_the_pdf_language_on_beside_the_chosen_one()
    {
        // WP-0182-DL4-FIX-01 (RR-1 = B): pdfLanguage passes the two closed member lists (preview answer, job row)
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/label-previews", 200,
            $$"""{"labelType":"Location","templateId":"{{TemplateId}}","templateVersion":2,"size":"100x50","labelCount":1,"barcodeContent":"A-01","imagePng":"iVBORw0KGgoAAAA","fields":[{"field":"Role","label":"Role","value":"Receiving"}],"language":"zh","pdfLanguage":"en","contractVersion":"v1"}""");
        var preview = await Prints(gateway, [BarcodePermissionKeys.LabelPrintsCreate], language: "zh").Preview(PrintBody(), CancellationToken.None);
        Assert.Equal(200, Status(preview));
        using (var answer = JsonDocument.Parse(Body(preview)))
        {
            Assert.Equal("zh", answer.RootElement.GetProperty("language").GetString());
            Assert.Equal("en", answer.RootElement.GetProperty("pdfLanguage").GetString());
        }

        var row = LabelPrintsController.Row(System.Text.Json.Nodes.JsonNode.Parse(Job(pdfLanguage: "en", language: "ar"))!.AsObject());
        Assert.Equal("ar", row["language"]!.GetValue<string>());
        Assert.Equal("en", row["pdfLanguage"]!.GetValue<string>());

        var printed = new FakeGateway();
        printed.On("/api/warehouse/barcode/label-prints", 201, Job(pdfLanguage: "en", language: "ar"));
        var created = await Prints(printed, [BarcodePermissionKeys.LabelPrintsCreate]).Create(PrintBody(), CancellationToken.None);
        using var job = JsonDocument.Parse(Body(created));
        Assert.Equal("en", job.RootElement.GetProperty("job").GetProperty("pdfLanguage").GetString());
    }

    [Fact]
    public async Task The_preview_hands_the_png_and_the_lines_on_and_writes_nothing()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/label-previews", 200,
            $$"""{"labelType":"Location","templateId":"{{TemplateId}}","templateVersion":2,"size":"100x50","labelCount":3,"barcodeContent":"A-01","imagePng":"iVBORw0KGgoAAAA","fields":[{"field":"BinCode","label":"Raf kodu","value":"A-01"}],"language":"tr","contractVersion":"v1"}""");
        var result = await Prints(gateway, [BarcodePermissionKeys.LabelPrintsCreate], language: "tr").Preview(PrintBody(), CancellationToken.None);
        Assert.Equal(200, Status(result));
        using var answer = JsonDocument.Parse(Body(result));
        Assert.StartsWith("iVBORw0KGgo", answer.RootElement.GetProperty("imagePng").GetString(), StringComparison.Ordinal);
        Assert.Equal(3, answer.RootElement.GetProperty("labelCount").GetInt32());
        var call = Assert.Single(gateway.Requests);
        Assert.Null(call.IdempotencyKey); // a read: no idempotency key, nothing stored
        using var sent = JsonDocument.Parse(call.Body);
        Assert.Equal("Below", sent.RootElement.GetProperty("sources")[0].GetProperty("scope").GetString());
        Assert.False(sent.RootElement.TryGetProperty("idempotencyKey", out _));
    }

    [Fact]
    public async Task A_refused_source_is_worded_by_its_reason_and_an_unknown_reason_by_its_code()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/label-previews", 422,
            """{"error":{"code":"LABEL_SOURCE_INVALID","message":"x","details":{"reason":"TooManyLabels"},"correlationId":"9f0c0a5e-0000-0000-0000-000000000002"},"contractVersion":"v1"}""");
        var refused = await Prints(gateway, [BarcodePermissionKeys.LabelPrintsCreate]).Preview(PrintBody(), CancellationToken.None);
        Assert.Equal(422, Status(refused));
        Assert.Equal("Label.SourceReason.TooManyLabels", Message(refused));

        var other = new FakeGateway();
        other.On("/api/warehouse/barcode/label-previews", 422,
            """{"error":{"code":"LABEL_SOURCE_INVALID","message":"x","details":{"reason":"SomethingNew"}},"contractVersion":"v1"}""");
        Assert.Equal("Barcode.Error.LABEL_SOURCE_INVALID", Message(await Prints(other, [BarcodePermissionKeys.LabelPrintsCreate]).Preview(PrintBody(), CancellationToken.None)));
    }

    [Fact]
    public async Task A_reprint_names_the_earlier_job_and_a_reprint_without_a_reason_is_left_to_the_services_422()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/barcode/label-prints", 201, Job(reprint: true));
        var reprint = PrintBody();
        reprint.ReprintOfJobId = JobId;
        reprint.ReprintReasonCode = "Damaged";
        var result = await Prints(gateway, [BarcodePermissionKeys.LabelPrintsCreate]).Create(reprint, CancellationToken.None);
        Assert.Equal(200, Status(result));
        Assert.Equal("Label.Saved.Reprinted", JsonDocument.Parse(Body(result)).RootElement.GetProperty("message").GetString());
        using (var sent = JsonDocument.Parse(Assert.Single(gateway.Requests).Body))
        {
            Assert.True(sent.RootElement.GetProperty("isReprint").GetBoolean());
            Assert.Equal(JobId, sent.RootElement.GetProperty("reprintOfJobId").GetString());
            Assert.Equal("Damaged", sent.RootElement.GetProperty("reprintReasonCode").GetString());
        }

        // no reason: the proxy does not invent one and does not refuse — the service answers 422 LABEL_REPRINT_REASON_REQUIRED (AC-50)
        var service = new FakeGateway();
        service.On("/api/warehouse/barcode/label-prints", 422,
            """{"error":{"code":"LABEL_REPRINT_REASON_REQUIRED","message":"x"},"contractVersion":"v1"}""");
        var noReason = PrintBody();
        noReason.ReprintOfJobId = JobId;
        var refused = await Prints(service, [BarcodePermissionKeys.LabelPrintsCreate]).Create(noReason, CancellationToken.None);
        Assert.Equal(422, Status(refused));
        Assert.Equal("Barcode.Error.LABEL_REPRINT_REASON_REQUIRED", Message(refused));
        using var forwarded = JsonDocument.Parse(Assert.Single(service.Requests).Body);
        Assert.False(forwarded.RootElement.TryGetProperty("reprintReasonCode", out _));

        // "Other" without a note of 10..500 never leaves the page's server
        var bare = new FakeGateway();
        var other = PrintBody();
        other.ReprintOfJobId = JobId;
        other.ReprintReasonCode = "Other";
        other.ReprintNote = "kisa";
        Assert.Equal(400, Status(await Prints(bare, [BarcodePermissionKeys.LabelPrintsCreate]).Create(other, CancellationToken.None)));
        Assert.Empty(bare.Requests);
    }

    [Fact]
    public void The_list_filters_are_the_contracts_and_nothing_else()
    {
        static IQueryCollection Q(params (string Key, string Value)[] pairs) =>
            new QueryCollection(pairs.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => new StringValues(g.Select(p => p.Value).ToArray())));
        Assert.Equal("&labelType=Location&status=Inactive&q=raf", LabelTemplatesController.ListQuery(Q(("labelType", "Location"), ("status", "Inactive"), ("q", "raf"))));
        Assert.Null(LabelTemplatesController.ListQuery(Q(("status", "Deleted"))));
        Assert.Equal("&labelType=Location&reprint=true", LabelPrintsController.ListQuery(Q(("labelType", "Location"), ("reprint", "true"))));
        Assert.Null(LabelPrintsController.ListQuery(Q(("reprint", "maybe"))));
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────

    private static int Status(IActionResult result) => result switch
    {
        JsonResult json => json.StatusCode ?? 200,
        ContentResult content => content.StatusCode ?? 200,
        FileContentResult => 200,
        _ => throw new InvalidOperationException(result.GetType().Name)
    };

    private static string Body(IActionResult result) => result switch
    {
        ContentResult content => content.Content!,
        JsonResult json => JsonSerializer.Serialize(json.Value),
        _ => throw new InvalidOperationException(result.GetType().Name)
    };

    private static string? Message(IActionResult result) =>
        JsonDocument.Parse(Body(result)).RootElement.GetProperty("error").GetProperty("message").GetString();

    private static LabelTemplatesController Templates(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query) =>
        Templates(gateway, permissions, null, query);

    private static LabelTemplatesController Templates(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
    {
        var controller = new LabelTemplatesController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<LabelTemplatesIndex>(),
            NullLogger<LabelTemplatesController>.Instance);
        controller.ControllerContext = Context(query, language);
        return controller;
    }

    private static LabelPrintsController Prints(FakeGateway gateway, string[] permissions, params (string Key, string Value)[] query) =>
        Prints(gateway, permissions, null, query);

    private static LabelPrintsController Prints(FakeGateway gateway, string[] permissions, string? language, params (string Key, string Value)[] query)
    {
        var controller = new LabelPrintsController(new HttpClient(gateway), Configuration(), new Permissions(permissions), new KeyLocalizer<LabelPrintsIndex>(),
            NullLogger<LabelPrintsController>.Instance);
        controller.ControllerContext = Context(query, language);
        return controller;
    }

    private static IConfiguration Configuration() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build();

    private static ControllerContext Context((string Key, string Value)[] query, string? language)
    {
        var claims = new List<Claim> { new("tenantId", TenantId.ToString()), new("sub", Me), new("legal_entity_id", CompanyId.ToString()) };
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        if (language is not null) http.Request.Headers.AcceptLanguage = language;
        http.Request.Query = new QueryCollection(query.GroupBy(p => p.Key).ToDictionary(g => g.Key, g => new StringValues(g.Select(p => p.Value).ToArray())));
        return new ControllerContext { HttpContext = http };
    }

    private sealed class Permissions(string[] keys) : IPermissionSnapshot
    {
        public bool Has(string permissionKey) => keys.Contains(permissionKey, StringComparer.OrdinalIgnoreCase);
        public IReadOnlyCollection<string> Keys => keys;
    }

    /// <summary>Answers with the KEY, so a test can assert which resx sentence was chosen.</summary>
    private sealed class KeyLocalizer<T> : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, name);
        public LocalizedString this[string name, params object[] arguments] => new(name, name);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }

    private sealed class FakeGateway : HttpMessageHandler
    {
        private List<(string Path, int Status, byte[] Body, string ContentType, string? Sha)> Routes { get; } = [];

        public List<(string Method, string PathAndQuery, string? IdempotencyKey, string? IfMatch, string Body, string? Language)> Requests { get; } = [];

        public void On(string path, int status, string body) => Routes.Add((path, status, Encoding.UTF8.GetBytes(body), "application/json", null));

        public void OnBytes(string path, byte[] body, string contentType, string sha) => Routes.Add((path, 200, body, contentType, sha));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var pathAndQuery = request.RequestUri!.PathAndQuery;
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            if (pathAndQuery.StartsWith("/api/warehouse", StringComparison.Ordinal))
            {
                lock (Requests)
                {
                    Requests.Add((request.Method.Method, pathAndQuery,
                        request.Headers.TryGetValues("Idempotency-Key", out var key) ? key.Single() : null,
                        request.Headers.TryGetValues("If-Match", out var ifMatch) ? ifMatch.Single() : null,
                        body,
                        request.Headers.TryGetValues("Accept-Language", out var lang) ? string.Join(",", lang) : null));
                }
            }

            // exact path (the query aside): a GET of the template and a POST of its update are different routes
            var path = pathAndQuery.Split('?')[0];
            var route = Routes.LastOrDefault(r => r.Path == path);
            if (route.Path is null) return new HttpResponseMessage(HttpStatusCode.NotFound);
            var content = new ByteArrayContent(route.Body);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(route.ContentType);
            var response = new HttpResponseMessage((HttpStatusCode)route.Status) { Content = content };
            if (route.Sha is not null) response.Headers.Add("X-Content-SHA256", route.Sha);
            return response;
        }
    }
}
