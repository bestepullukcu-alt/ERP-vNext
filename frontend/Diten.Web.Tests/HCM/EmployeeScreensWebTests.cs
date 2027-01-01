using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.Web.Tests.HCM;

/// <summary>
/// MOD-0251 DL-2 — the employee screens on the real application (its own Program and logging): who is refused, what the
/// pages draw, and that a searched name never reaches the Web log, whatever the Gateway does. Only the Gateway is a
/// stand-in. The Gateway's own log is out of scope.
/// </summary>
public sealed class EmployeeScreensWebTests : IClassFixture<EmployeeScreensWebTests.SharedApp>
{
    private const string Search = "mod0251.employee.search";
    private const string View = "mod0251.employee.view";
    private const string Wide = "mod0251.employee.read-tenant-wide";
    private const string Sensitive = "mod0251.employee.view_sensitive";
    private const string History = "mod0251.employee.view_status_history";
    private const string Draft = "mod0251.employee.create_draft";
    private const string CancelAny = "mod0251.employee.cancel-any-draft";
    private const string LegalEntities = "mdm.legal-entities.read";
    private const string Id = "6f9619ff-8b86-d011-b42d-00c04fc964ff";
    private static readonly Guid Tenant = Guid.Parse("11111111-2222-3333-4444-555555555555");

    private readonly SharedApp _shared;

    public EmployeeScreensWebTests(SharedApp shared) => _shared = shared;

    [Theory]
    [InlineData("/HCM/Employees", "dt-employees", Search)]
    [InlineData("/HCM/Employees/Details/" + Id, "hcm-employee-detail-page", View)]
    [InlineData("/HCM/Employees/Requests/" + Id, "hcm-employee-request-page", View)]
    [InlineData("/HCM/Employees/Create", "hcm-employee-form-page", Draft)]
    [InlineData("/HCM/Employees/Edit/" + Id, "hcm-employee-form-page", Draft)]
    public async Task A_page_is_drawn_only_with_its_key_and_the_tenant_wide_one(string address, string surface, string key)
    {
        var app = App(new Gateway());

        foreach (var permissions in new[] { new[] { key }, new[] { Wide }, Array.Empty<string>() })
        {
            var refused = await Client(app, permissions).GetAsync(address);
            var body = await refused.Content.ReadAsStringAsync();
            Assert.True(refused.StatusCode == HttpStatusCode.Forbidden, $"{refused.StatusCode} {refused.Headers.Location}");
            Assert.Contains("diten-access-denied", body, StringComparison.Ordinal);
            Assert.DoesNotContain(surface, body, StringComparison.Ordinal);
            Assert.DoesNotContain("assets/js/HCM/Employees", body, StringComparison.Ordinal);
        }

        var shown = await Client(app, key, Wide).GetAsync(address);
        var page = await shown.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Contains(surface, page, StringComparison.Ordinal);
    }

    /// <summary>MOD-0251 DL-3: the ways into the form and the cancellation of the process owner follow their keys.</summary>
    [Fact]
    public async Task The_new_record_and_cancel_entries_follow_their_keys()
    {
        var app = App(new Gateway());

        Assert.Contains("data-can-create=\"false\"", await Client(app, Search, Wide).GetStringAsync("/HCM/Employees"), StringComparison.Ordinal);
        Assert.Contains("data-can-create=\"true\"", await Client(app, Search, Wide, Draft).GetStringAsync("/HCM/Employees"), StringComparison.Ordinal);

        var summary = "/HCM/Employees/Requests/" + Id;
        Assert.DoesNotContain("hcm-request-cancel", await Client(app, View, Wide, Draft).GetStringAsync(summary), StringComparison.Ordinal);
        var owner = await Client(app, View, Wide, CancelAny).GetStringAsync(summary);
        Assert.Contains("hcm-request-cancel", owner, StringComparison.Ordinal);
        Assert.Contains("__RequestVerificationToken", owner, StringComparison.Ordinal);
    }

    /// <summary>MOD-0251 DL-10: contact is a card of the personal tab now, no longer a tab; its permission is the same.</summary>
    [Fact]
    public async Task The_contact_card_and_the_history_tab_are_drawn_only_with_their_keys_and_the_old_address_is_gone()
    {
        var app = App(new Gateway());

        var plain = await Client(app, View, Wide).GetStringAsync("/HCM/Employees/Details/" + Id);
        var full = await Client(app, View, Wide, Sensitive, History).GetStringAsync("/HCM/Employees/Details/" + Id);

        foreach (var contact in new[] { "hcm-detail-personalEmail", "hcm-detail-mobilePhone" })
        {
            Assert.DoesNotContain(contact, plain, StringComparison.Ordinal);
            Assert.Contains(contact, full, StringComparison.Ordinal);
        }

        Assert.DoesNotContain("hcm-tab-history", plain, StringComparison.Ordinal);
        Assert.Contains("hcm-tab-history", full, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, (await Client(app, View, Wide).GetAsync("/HCM/Employees/" + Id)).StatusCode);
    }

    [Theory]
    [InlineData("/HCM/Employees/api", Search)]
    [InlineData("/HCM/Employees/api/organization-units", Search)]
    [InlineData("/HCM/Employees/api/" + Id, View)]
    [InlineData("/HCM/Employees/api/" + Id + "/history", History)]
    [InlineData("/HCM/Employees/requests/api/" + Id + "/summary", View)]
    [InlineData("/HCM/Employees/requests/api/" + Id + "/history", History)]
    [InlineData("/HCM/Employees/drafts/api/" + Id + "/options", Draft)]
    [InlineData("/HCM/Employees/drafts/api/" + Id + "/check", Draft)]
    [InlineData("/HCM/Employees/drafts/api/" + Id, Draft)]
    public async Task A_read_is_passed_on_only_with_its_key_and_the_tenant_wide_one(string address, string key)
    {
        var gateway = new Gateway();
        var app = App(gateway);

        Assert.Equal(HttpStatusCode.Forbidden, (await Client(app, key).GetAsync(address)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await Client(app, Wide).GetAsync(address)).StatusCode);
        Assert.Empty(gateway.Asked);

        var answer = await Client(app, key, Wide).GetAsync(address);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        Assert.Single(gateway.Asked);
        Assert.Equal("no-store", answer.Headers.CacheControl?.ToString());
    }

    /// <summary>MOD-0251 AC-113: the two company addresses belong to the hiring form, so its key is asked for too.</summary>
    [Theory]
    [InlineData("/HCM/Employees/reference-api/legal-entities?query=a", "/api/legal-entities?")]
    [InlineData("/HCM/Employees/reference-api/legal-entities/" + Id + "/lookup-validation", "/api/legal-entities/" + Id + "/lookup-validation")]
    public async Task A_company_is_looked_up_only_with_the_forms_key_and_the_company_key(string address, string forwarded)
    {
        var gateway = new Gateway();
        var app = App(gateway);

        foreach (var permissions in new[] { new[] { LegalEntities, Search, View, Wide }, new[] { Draft, Wide }, new[] { Search, Wide } })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await Client(app, permissions).GetAsync(address)).StatusCode);
        }

        Assert.Empty(gateway.Companies);
        // The list and the profile do not need these addresses: they open for the reader who was refused.
        Assert.Equal(HttpStatusCode.OK, (await Client(app, LegalEntities, Search, View, Wide).GetAsync("/HCM/Employees/api")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Client(app, LegalEntities, Search, View, Wide).GetAsync("/HCM/Employees/api/" + Id)).StatusCode);
        Assert.Empty(gateway.Companies);

        var answer = await Client(app, Draft, LegalEntities, Wide).GetAsync(address);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        Assert.Equal("no-store", answer.Headers.CacheControl?.ToString());
        Assert.StartsWith(forwarded, Assert.Single(gateway.Companies), StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_list_passes_every_filter_on_as_it_was_sent()
    {
        var gateway = new Gateway();
        var app = App(gateway);

        await Client(app, Search, Wide).GetAsync(
            "/HCM/Employees/api?search=A%27%26B&status=Draft&status=Active&organizationUnitId=u1&legalEntityId=c1&legalEntityId=c2&view=drafts&start=10&length=25&orderBy=status&orderDir=desc&draw=3");

        Assert.Equal(
            "/api/v1/hcm/employees?search=A%27%26B&view=drafts&start=10&length=25&orderBy=status&orderDir=desc&status=Draft&status=Active&organizationUnitId=u1&legalEntityId=c1&legalEntityId=c2",
            Assert.Single(gateway.Asked));
    }

    /// <summary>AC-93.</summary>
    [Theory]
    [InlineData("answers-500", 500, 500)]
    [InlineData("no-connection", 503, 0)]
    [InlineData("timeout", 503, 0)]
    [InlineData("answers-500", 500, 500, "Gizliad%40Gizlisoyad.example.test")]
    [InlineData("no-connection", 503, 0, "Gizliad%40Gizlisoyad.example.test")]
    [InlineData("timeout", 503, 0, "Gizliad%40Gizlisoyad.example.test")]
    public async Task A_searched_name_never_reaches_the_log(string fault, int expected, int upstream, string search = "Gizliad%27Gizlisoyad")
    {
        var capture = new CaptureProvider();
        var gateway = new Gateway { Fault = fault };
        var app = App(gateway, capture);

        var answer = await Client(app, Search, Wide).GetAsync($"/HCM/Employees/api?search={search}&start=0&length=10");

        Assert.Equal(expected, (int)answer.StatusCode);
        Assert.Equal("no-store", answer.Headers.CacheControl?.ToString());
        var lines = capture.Lines;
        Assert.All(lines, line =>
        {
            Assert.DoesNotContain("Gizliad", line, StringComparison.Ordinal);
            Assert.DoesNotContain("Gizlisoyad", line, StringComparison.Ordinal);
        });
        var own = lines.Where(line => line.StartsWith("Diten.Web.Controllers.HCM.EmployeesController", StringComparison.Ordinal)).ToList();
        var written = Assert.Single(own);
        Assert.Contains("GET", written, StringComparison.Ordinal);
        Assert.Contains("/api/v1/hcm/employees", written, StringComparison.Ordinal);
        if (upstream > 0)
        {
            Assert.Contains("500", written, StringComparison.Ordinal);
        }
        else
        {
            Assert.Contains(fault == "timeout" ? "TaskCanceledException" : "HttpRequestException", written, StringComparison.Ordinal);
        }
    }

    /// <summary>MOD-0251 DL-3: every change from a screen carries the forgery token, its keys and the version read.</summary>
    [Theory]
    [InlineData("create", Draft)]
    [InlineData("edit", Draft, "PATCH")]
    [InlineData("similar-person-decision", Draft)]
    [InlineData("cancel", Draft)]
    [InlineData("cancel-any", CancelAny)]
    public async Task A_change_is_passed_on_only_with_the_token_and_both_keys(string action, string key, string method = "POST")
    {
        var gateway = new Gateway();
        var app = App(gateway);
        var (path, forwarded) = action switch
        {
            "create" => ("", ""),
            "edit" => ($"/{Id}", $"/{Id}"),
            _ => ($"/{Id}/{action}", $"/{Id}/{action}")
        };
        var address = $"/HCM/Employees/drafts/api{path}";
        var verb = new HttpMethod(method);

        var (client, cookie, token) = await FormAsync(app, Draft, Wide, key);
        var forged = await client.SendAsync(Change(address, cookie, token: null, verb));
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Empty(gateway.Asked);

        foreach (var permissions in new[] { new[] { Draft, key }.Distinct().Where(p => p != key).Append(Wide).ToArray(), new[] { key } })
        {
            // The token of a form drawn for this very caller, so only the keys are what is missing.
            var (other, otherCookie, otherToken) = await FormAsync(app, permissions.Append(Draft).Distinct().ToArray(), permissions);
            Assert.Equal(HttpStatusCode.Forbidden, (await other.SendAsync(Change(address, otherCookie, otherToken, verb))).StatusCode);
        }

        Assert.Empty(gateway.Changes);
        var sent = await client.SendAsync(Change(address, cookie, token, verb));
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        Assert.Equal("no-store", sent.Headers.CacheControl?.ToString());
        Assert.Equal($"{method} /api/v1/hcm/employees/drafts{forwarded} \"7\"", Assert.Single(gateway.Changes));
    }

    private static HttpRequestMessage Change(string address, string cookie, string? token, HttpMethod method)
    {
        var request = new HttpRequestMessage(method, address) { Content = new ByteArrayContent(Encoding.UTF8.GetBytes("{}")) };
        // The header exactly as the screen script sends it.
        request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");
        request.Headers.TryAddWithoutValidation("Cookie", cookie);
        request.Headers.TryAddWithoutValidation("If-Match", "\"7\"");
        if (token is not null)
        {
            request.Headers.TryAddWithoutValidation("RequestVerificationToken", token);
        }

        return request;
    }

    /// <summary>The token and the cookie a drawn form carries. The form is drawn for <paramref name="drawn"/>.</summary>
    private static Task<(HttpClient, string, string)> FormAsync(WebApplicationFactory<Program> app, params string[] drawn)
        => FormAsync(app, drawn, drawn);

    private static async Task<(HttpClient, string, string)> FormAsync(WebApplicationFactory<Program> app, string[] drawn, string[] used)
    {
        var subject = Guid.NewGuid().ToString("D");
        var drawing = Client(app, subject, drawn.Append(Wide).Distinct().ToArray());
        var page = await drawing.GetAsync("/HCM/Employees/Create");
        var html = await page.Content.ReadAsStringAsync();
        var token = System.Text.RegularExpressions.Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;
        Assert.NotEmpty(token);
        var antiforgery = page.Headers.GetValues("Set-Cookie").First(value => value.Contains("Antiforgery", StringComparison.Ordinal)).Split(';')[0];
        var sending = Client(app, subject, used);
        var session = sending.DefaultRequestHeaders.GetValues("Cookie").Single();
        sending.DefaultRequestHeaders.Remove("Cookie");
        return (sending, $"{session}; {antiforgery}", token);
    }

    private WebApplicationFactory<Program> App(Gateway gateway, CaptureProvider? capture = null) => _shared.For(gateway, capture);

    private static HttpClient Client(WebApplicationFactory<Program> app, params string[] permissions)
        => Client(app, Guid.NewGuid().ToString("D"), permissions);

    private static HttpClient Client(WebApplicationFactory<Program> app, string subject, string[] permissions)
    {
        var client = app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        // The application checks the token itself (TokenBridge), so it is signed with what the application is set up with.
        var settings = app.Services.GetRequiredService<IConfiguration>();
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: settings["JwtSettings:Issuer"],
            audience: settings["JwtSettings:Audience"],
            claims: permissions.Select(permission => new Claim("permission", permission))
                .Append(new Claim("tenant_id", Tenant.ToString("D")))
                .Append(new Claim("actor_type", "tenant_user"))
                .Append(new Claim("sub", subject)),
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings["JwtSettings:Secret"]!)), SecurityAlgorithms.HmacSha256)));
        client.DefaultRequestHeaders.Add("Cookie", $"access_token={token}");
        return client;
    }

    /// <summary>
    /// The application of the class: opened once, with the Gateway of the test that is running behind it (the tests of a
    /// class run one after another). Every open application holds file watchers of the machine, and one for each test
    /// runs the machine out of them. A test that reads the log gets an application that writes into its own collector.
    /// </summary>
    public sealed class SharedApp : IDisposable
    {
        private readonly WebApplicationFactory<Program> _root = new();
        private WebApplicationFactory<Program>? _app;
        private Gateway _current = new();

        internal WebApplicationFactory<Program> For(Gateway gateway, CaptureProvider? capture)
        {
            _current = gateway;
            return capture is null ? _app ??= Open(null) : Open(capture);
        }

        private WebApplicationFactory<Program> Open(CaptureProvider? capture)
            => _root.WithWebHostBuilder(builder =>
            {
                // As for the drawn pages: no settings file changes while a test runs, so none is watched.
                builder.UseSetting("hostBuilder:reloadConfigOnChange", "false");
                if (capture is not null)
                {
                    builder.ConfigureLogging(logging => logging.AddProvider(capture).AddFilter<CaptureProvider>(null, LogLevel.Information));
                }

                builder.ConfigureTestServices(services =>
                {
                    services.AddHttpClient(Options.DefaultName)
                        .ConfigureHttpClient(client => client.Timeout = TimeSpan.FromSeconds(1))
                        .ConfigurePrimaryHttpMessageHandler(() => new Handler(() => _current));
                });
            });

        /// <summary>Closes the applications too: they were opened from this one.</summary>
        public void Dispose() => _root.Dispose();
    }

    internal sealed class Gateway
    {
        public string Fault { get; init; } = string.Empty;

        public ConcurrentQueue<string> Asked { get; } = new();

        public ConcurrentQueue<string> Changes { get; } = new();

        /// <summary>What was asked of the company addresses.</summary>
        public ConcurrentQueue<string> Companies { get; } = new();
    }

    private sealed class Handler(Func<Gateway> current) : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var gateway = current();
            var path = request.RequestUri!.PathAndQuery;
            if (path.StartsWith("/api/legal-entities", StringComparison.Ordinal))
            {
                gateway.Companies.Enqueue(path);
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"data\":[],\"errors\":[]}", Encoding.UTF8, "application/json") };
            }

            var screenRead = path.StartsWith("/api/v1/hcm/", StringComparison.Ordinal) || path == "/api/platform/organization-units";
            if (!screenRead)
            {
                // What the shell around the page asks for is not part of this screen; it is told the service is down.
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
            }

            gateway.Asked.Enqueue(path);
            if (request.Method != HttpMethod.Get)
            {
                var version = request.Headers.TryGetValues("If-Match", out var values) ? string.Join(",", values) : "-";
                gateway.Changes.Enqueue($"{request.Method} {path} {version}");
            }
            switch (gateway.Fault)
            {
                case "no-connection":
                    // The text of such an exception can carry the whole address.
                    throw new HttpRequestException($"Connection refused {request.RequestUri}");
                case "timeout":
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                    break;
            }

            var status = gateway.Fault == "answers-500" ? HttpStatusCode.InternalServerError : HttpStatusCode.OK;
            return new HttpResponseMessage(status) { Content = new StringContent("{\"data\":{},\"errors\":[]}", Encoding.UTF8, "application/json") };
        }
    }

    internal sealed class CaptureProvider : ILoggerProvider, ISupportExternalScope
    {
        private readonly ConcurrentQueue<string> _lines = new();
        private IExternalScopeProvider _scopes = new LoggerExternalScopeProvider();

        public IReadOnlyList<string> Lines => _lines.ToList();

        public ILogger CreateLogger(string categoryName) => new Capture(categoryName, this);

        public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopes = scopeProvider;

        public void Dispose() { }

        private static string Values(object? state) => state is IEnumerable<KeyValuePair<string, object?>> pairs
            ? string.Join(" | ", pairs.Select(pair => $"{pair.Key}={pair.Value}"))
            : string.Empty;

        private sealed class Capture(string category, CaptureProvider owner) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => owner._scopes.Push(state);

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                var scopes = new StringBuilder();
                owner._scopes.ForEachScope((scope, text) => text.Append(" || ").Append(scope).Append(' ').Append(Values(scope)), scopes);
                owner._lines.Enqueue($"{category} | {formatter(state, exception)} | {Values(state)} | {exception}{scopes}");
            }
        }
    }
}
