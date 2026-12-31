using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0162-FU06 DL-3 — the content pages through the real web tier (routing, token bridge, antiforgery, model binding,
/// controller, Razor views); the gateway is <see cref="KnowledgeGateway"/>. A form is read from the page as a browser would
/// send it and posted back.
/// </summary>
public abstract class KnowledgeWebHost : IDisposable
{
    // Test-only signing material for a token this test makes and this test's web host checks; not a credential.
    private const string SigningKey = "knowledge-file-http-test-signing-key-0123456789abcdef";
    private const string Issuer = "knowledge-file-http-test";
    private const string ClosedPort = "http://127.0.0.1:9";
    protected const string Read = "crm.knowledge.read";
    protected const string Manage = "crm.knowledge.manage";

    private readonly WebApplicationFactory<Program> _host;
    private string? _antiforgeryCookie;

    protected KnowledgeWebHost(WebApplicationFactory<Program> factory)
    {
        _host = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("JwtSettings:Secret", SigningKey);
            builder.UseSetting("JwtSettings:Issuer", Issuer);
            builder.UseSetting("JwtSettings:Audience", Issuer);
            builder.UseSetting("GatewayUrl", ClosedPort);
            builder.UseSetting("PlatformServiceUrl", ClosedPort);
            builder.ConfigureTestServices(services =>
                services.AddTransient(_ => new HttpClient(Gateway, disposeHandler: false)));
        });
    }

    protected KnowledgeGateway Gateway { get; } = new();

    public void Dispose() => _host.Dispose();

    protected async Task<HttpResponseMessage> GetAsync(string url, params string[] permissions)
        => await SendAsync(new HttpRequestMessage(HttpMethod.Get, url), permissions.Length == 0 ? [Read, Manage] : permissions);

    protected async Task<ContentForm> OpenAsync(string url)
    {
        using var page = await GetAsync(url);
        var html = await page.Content.ReadAsStringAsync();
        Assert.True(page.StatusCode == HttpStatusCode.OK, $"{(int)page.StatusCode} {url}");
        return new ContentForm(url, html);
    }

    protected Task<ContentForm> EditAsync() => OpenAsync($"/CRM/Knowledge/Edit/{KnowledgeGateway.ContentId}");

    /// <summary>Submits the form as it stands and returns the form the server drew again (a failed save).</summary>
    protected async Task<ContentForm> FailAsync(ContentForm form)
    {
        using var response = await SubmitAsync(form);
        var html = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{(int)response.StatusCode}, not the form again");
        return new ContentForm(form.Url, html);
    }

    /// <summary>Submits the form, expects the save to succeed, and returns the body CRM received.</summary>
    protected async Task<JsonElement> SaveAsync(ContentForm form)
    {
        Gateway.Refuse = null;
        var before = Gateway.Writes.Count;
        using var response = await SubmitAsync(form);
        Assert.True(response.StatusCode == HttpStatusCode.Found,
            $"{(int)response.StatusCode}: {string.Join(" | ", Regex.Matches(await response.Content.ReadAsStringAsync(), "field-validation-error[^>]*>([^<]*)<").Select(m => m.Groups[1].Value))}");
        return Assert.Single(Gateway.Writes.Skip(before));
    }

    private Task<HttpResponseMessage> SubmitAsync(ContentForm form)
        => SendAsync(new HttpRequestMessage(HttpMethod.Post, form.Url) { Content = new FormUrlEncodedContent(form.Submitted()) }, [Read, Manage]);

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, string[] permissions)
    {
        using var client = _host.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        var cookies = $"access_token={Token(permissions)}" + (_antiforgeryCookie is null ? "" : $"; {_antiforgeryCookie}");
        request.Headers.Add("Cookie", cookies);
        request.Headers.Add("Accept", "text/html");
        var response = await client.SendAsync(request);
        if (response.Headers.TryGetValues("Set-Cookie", out var set)
            && set.Select(v => v.Split(';')[0]).FirstOrDefault(v => v.StartsWith(".AspNetCore.Antiforgery.", StringComparison.Ordinal)) is { } cookie)
        {
            _antiforgeryCookie = cookie;
        }

        return response;
    }

    private static string Token(string[] permissions)
    {
        var claims = new List<Claim>
        {
            new("sub", "7b2c51f0-0000-4000-8000-0000000000c1"),
            new("tenant_id", "7b2c51f0-0000-4000-8000-0000000000c2"),
            new("tenantId", "7b2c51f0-0000-4000-8000-0000000000c2"),
            new("actor_type", "tenant_user")
        };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer, Issuer, claims,
            DateTime.UtcNow.AddMinutes(-1), DateTime.UtcNow.AddMinutes(10),
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256)));
    }
}

/// <summary>The content form of one page: its fields with the values a browser would hold.</summary>
public sealed class ContentForm
{
    private const RegexOptions Flags = RegexOptions.Singleline | RegexOptions.IgnoreCase;
    private readonly List<Field> _fields = [];

    public ContentForm(string url, string html)
    {
        Url = url;
        Page = html;
        var form = Regex.Match(html, "<form[^>]*id=\"knowledgeForm\"[^>]*>(.*?)</form>", Flags);
        Assert.True(form.Success, "the page drew no content form");
        Html = form.Groups[1].Value;
        foreach (Match m in Regex.Matches(Html, "<select\\b([^>]*)>(.*?)</select>|<textarea\\b([^>]*)>(.*?)</textarea>|<input\\b([^>]*?)/?>", Flags))
        {
            if (m.Groups[1].Success)
            {
                var options = Regex.Matches(m.Groups[2].Value, "<option\\b([^>]*)>(.*?)</option>", Flags)
                    .Select(o => (Value: Attribute(o.Groups[1].Value, "value") ?? "", Label: WebUtility.HtmlDecode(o.Groups[2].Value).Trim(),
                        Selected: Regex.IsMatch(o.Groups[1].Value, "\\bselected\\b", Flags))).ToList();
                var chosen = options.Where(o => o.Selected).Select(o => o.Value).FirstOrDefault() ?? options.FirstOrDefault().Value ?? "";
                Add(m.Groups[1].Value, "select", chosen, options.Select(o => (o.Value, o.Label)).ToList());
            }
            else if (m.Groups[3].Success)
            {
                Add(m.Groups[3].Value, "textarea", WebUtility.HtmlDecode(m.Groups[4].Value).Trim(), []);
            }
            else
            {
                Add(m.Groups[5].Value, Attribute(m.Groups[5].Value, "type") ?? "text", Attribute(m.Groups[5].Value, "value") ?? "", []);
            }
        }
    }

    public string Url { get; }
    public string Page { get; }
    public string Html { get; }

    /// <summary>What a visible control shows (a checkbox: "true" / "false").</summary>
    public string this[string name]
    {
        get => Visible(name) is { Type: "checkbox" } box ? (box.Checked ? "true" : "false") : Visible(name).Value;
        set
        {
            var field = Visible(name);
            if (field.Type == "checkbox")
            {
                field.Checked = value == "true";
                return;
            }

            // A select can hold only one of its options.
            Assert.True(field.Type != "select" || field.Options.Any(o => o.Value == value), $"{name} has no option '{value}'");
            field.Value = value;
        }
    }

    public bool Has(string name) => _fields.Any(f => f.Name == name);

    public IReadOnlyList<(string Value, string Label)> Options(string name) => Visible(name).Options;

    public bool Shows(string id) => Regex.Match(Html, $"<[a-z]+[^>]*\\bid=\"{id}\"[^>]*>", Flags) is { Success: true } m && !m.Value.Contains("d-none");

    /// <summary>Text of the element with this id, up to its closing tag.</summary>
    public string Text(string id)
    {
        var m = Regex.Match(Html, $"<([a-z]+)[^>]*\\bid=\"{id}\"[^>]*>(.*?)</\\1>", Flags);
        return WebUtility.HtmlDecode(Regex.Replace(Regex.Replace(m.Groups[2].Value, "<[^>]+>", " "), "\\s+", " ")).Trim();
    }

    /// <summary>form.js: the author picks a value.</summary>
    public ContentForm Choose(string setting)
    {
        this["HcpFacingSetting"] = setting;
        this["HcpFacingState"] = "chosen";
        return this;
    }

    public IEnumerable<KeyValuePair<string, string>> Submitted() => _fields
        .Where(f => f.Name.Length > 0 && !f.Disabled && (f.Type is not ("checkbox" or "radio") || f.Checked))
        .Select(f => new KeyValuePair<string, string>(f.Name, f.Value));

    private Field Visible(string name) => _fields.First(f => f.Name == name);

    private void Add(string attributes, string type, string value, List<(string, string)> options) => _fields.Add(new Field
    {
        Name = Attribute(attributes, "name") ?? "", Type = type.ToLowerInvariant(), Value = value, Options = options,
        Checked = Regex.IsMatch(attributes, "\\bchecked\\b", Flags), Disabled = Regex.IsMatch(attributes, "\\sdisabled\\b", Flags)
    });

    private static string? Attribute(string attributes, string name) =>
        Regex.Match(attributes, $"(?:^|\\s){name}=\"([^\"]*)\"", Flags) is { Success: true } m ? WebUtility.HtmlDecode(m.Groups[1].Value) : null;

    private sealed class Field
    {
        public string Name { get; init; } = "";
        public string Type { get; init; } = "";
        public string Value { get; set; } = "";
        public bool Checked { get; set; }
        public bool Disabled { get; init; }
        public IReadOnlyList<(string Value, string Label)> Options { get; init; } = [];
    }
}

/// <summary>The gateway as the content pages see it: CRM's contract, one stored content, the option lists and one document
/// with two versions.</summary>
public sealed class KnowledgeGateway : HttpMessageHandler
{
    public static readonly Guid ContentId = Guid.Parse("d1000000-0000-4000-8000-000000000001");
    public static readonly Guid SubjectId = Guid.Parse("d1000000-0000-4000-8000-000000000002");
    public static readonly Guid TopicId = Guid.Parse("d1000000-0000-4000-8000-000000000003");
    public static readonly Guid AudienceProfileId = Guid.Parse("d1000000-0000-4000-8000-000000000004");
    public static readonly Guid ConceptNodeId = Guid.Parse("d1000000-0000-4000-8000-000000000005");
    public static readonly Guid ProductId = Guid.Parse("d1000000-0000-4000-8000-000000000006");
    public static readonly Guid CampaignId = Guid.Parse("d1000000-0000-4000-8000-000000000007");
    public static readonly Guid DocumentId = Guid.Parse("d1000000-0000-4000-8000-000000000008");
    public static readonly Guid PinnedVersionId = Guid.Parse("d1000000-0000-4000-8000-000000000009");
    public static readonly Guid CurrentVersionId = Guid.Parse("d1000000-0000-4000-8000-00000000000a");
    private const string Api = "/api/crm/knowledge";
    private const string Documents = "/api/v1/document-management/controlled-documents";

    public List<string> Requests { get; } = [];

    /// <summary>The bodies CRM received on create / update, refused ones included.</summary>
    public List<JsonElement> Writes { get; } = [];

    /// <summary>The next writes are refused with this; status 0 = no answer at all.</summary>
    public (int Status, string[] Errors)? Refuse { get; set; }

    public bool ContractDown { get; set; }
    public bool ContentDown { get; set; }
    public bool DocumentsDown { get; set; }
    public string[] HcpFacingSettings { get; set; } = ["auto", "yes", "no"];

    /// <summary>The stored content's changeable parts.</summary>
    public string Setting { get; set; } = "auto";
    public string? FileRef { get; set; } = DocumentId.ToString();
    public string? Url { get; set; }
    public bool Pinned { get; set; } = true;
    public (bool Facing, string Source) HcpFacing { get; set; } = (false, "none");

    /// <summary>The document's current version: 2 is the pinned one.</summary>
    public int CurrentVersionNumber { get; set; } = 2;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var path = request.RequestUri!.AbsolutePath;
        lock (Requests)
        {
            Requests.Add($"{request.Method} {path}");
        }

        if (request.Method != HttpMethod.Get)
        {
            if (!path.StartsWith(Api + "/contents", StringComparison.Ordinal))
            {
                return Status(HttpStatusCode.ServiceUnavailable);
            }

            Writes.Add(JsonDocument.Parse(await request.Content!.ReadAsStringAsync(ct)).RootElement.Clone());
            if (Refuse is not { } refuse)
            {
                return Ok(ContentId);
            }

            return refuse.Status == 0
                ? throw new HttpRequestException("no answer")
                : Json(refuse.Status, new { errors = refuse.Errors, isSuccessful = false, statusCode = refuse.Status });
        }

        if (path.StartsWith(Documents + "/", StringComparison.Ordinal) && path.EndsWith("/download", StringComparison.Ordinal))
        {
            var bytes = new ByteArrayContent(Encoding.ASCII.GetBytes(path.Contains(PinnedVersionId.ToString()) ? "pinned" : "current"));
            bytes.Headers.ContentType = new("application/pdf");
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = bytes };
        }

        return path switch
        {
            Api + "/contract" => ContractDown ? Status(HttpStatusCode.ServiceUnavailable) : Ok(Contract()),
            _ when path == $"{Api}/contents/{ContentId}" => ContentDown ? Status(HttpStatusCode.ServiceUnavailable) : Ok(Content()),
            Api + "/subjects" => Ok(new[] { new { subjectId = SubjectId, subjectName = "Subject" } }),
            Api + "/topics" => Ok(new[] { new { topicId = TopicId, subjectId = SubjectId, topicName = "Topic" } }),
            Api + "/audience-profiles" => Ok(new[] { new { audienceProfileId = AudienceProfileId, profileName = "Profile" } }),
            Api + "/concept-nodes" => Ok(new[] { new { conceptNodeId = ConceptNodeId, conceptNodeName = "Node" } }),
            "/api/crm/campaigns" => Ok(new[] { new { campaignId = CampaignId, campaignName = "Campaign" } }),
            _ when path == $"/api/global-products/{ProductId}" => Ok(new { globalProductName = "Product" }),
            Documents => DocumentsDown ? Status(HttpStatusCode.ServiceUnavailable) : Ok(new[] { new { id = DocumentId, title = "Document" } }),
            _ when path == $"{Documents}/{DocumentId}" => DocumentsDown ? Status(HttpStatusCode.ServiceUnavailable) : Ok(new
            {
                id = DocumentId, title = "Document", currentVersionId = CurrentVersionNumber == 2 ? PinnedVersionId : CurrentVersionId,
                currentVersionNumber = CurrentVersionNumber
            }),
            _ => Status(HttpStatusCode.ServiceUnavailable)
        };
    }

    private object Contract() => new
    {
        isReady = true,
        features = new { supportsKnowledgeContentManagement = true },
        vocabularies = new
        {
            contentTypes = new[] { "brochure", "video" }, contentStatuses = new[] { "draft", "published" }, contentSources = new[] { "manual", "campaign" },
            hcpFacingSettings = HcpFacingSettings
        }
    };

    private object Content() => new
    {
        contentId = ContentId, contentCode = "KC-1", contentTitle = "Title", contentType = "brochure", contentStatus = "published",
        subjectId = SubjectId, topicId = TopicId, audienceProfileId = AudienceProfileId, conceptNodeId = ConceptNodeId, productId = ProductId,
        campaignId = CampaignId, languageCode = "en", contentVersion = "1.0", effectiveFrom = "2026-01-01T00:00:00+00:00", source = "manual",
        fileRef = FileRef, url = Url, hcpFacing = HcpFacing.Facing, hcpFacingSource = HcpFacing.Source, hcpFacingSetting = Setting,
        file = Pinned
            ? new
            {
                documentId = DocumentId, versionId = PinnedVersionId, versionNumber = 2, fileName = "brochure.pdf", byteSize = 1572864,
                checksum = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef"
            }
            : null
    };

    private static HttpResponseMessage Ok(object data) => Json(200, new { data, isSuccessful = true, statusCode = 200 });

    private static HttpResponseMessage Json(int status, object body) => new((HttpStatusCode)status)
    {
        Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
    };

    private static HttpResponseMessage Status(HttpStatusCode status) => new(status) { Content = new StringContent("") };
}
