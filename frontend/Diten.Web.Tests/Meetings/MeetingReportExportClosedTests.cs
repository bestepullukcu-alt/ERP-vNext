using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.Web.Tests.Meetings;

/// <summary>
/// MOD-0357 S53 P2 (DL-53) — export is closed at the web tier. R-4: over the real routing, a signed-in user gets
/// 404 from the export address while the report address still reaches the proxy. R-3: no C# or script file of the web
/// project names the export address.
/// </summary>
public sealed class MeetingReportExportClosedTests : IClassFixture<MeetingReportExportClosedTests.SharedHost>
{
    private const string SigningKey = "meeting-report-export-closed-test-key-0123456789abcdef";
    private const string Issuer = "diten-web-tests";
    private const string Audience = "meeting-report-export-closed-test";
    private const string ClosedPort = "http://127.0.0.1:9";
    private const string Query = "?from=2031-09-01T00:00:00Z&to=2031-10-01T00:00:00Z";

    private readonly SharedHost _host;

    public MeetingReportExportClosedTests(SharedHost host)
    {
        _host = host;
        _host.Gateway.Reset();
    }

    [Fact]
    public async Task The_report_address_reaches_the_proxy()
    {
        var response = await GetAsync("/Meetings/api/report" + Query);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, _host.Gateway.ReportRequests);
    }

    [Fact]
    public async Task The_export_address_is_not_served_and_the_report_address_is()
    {
        // One token and one query for both: the 404 is then about the address, not about this session or this query.
        var token = Token();
        const string query = Query + "&dataset=actions&format=csv";

        var export = await GetAsync("/Meetings/api/report/export" + query, token);

        Assert.Equal(HttpStatusCode.NotFound, export.StatusCode);
        Assert.Equal(0, _host.Gateway.ReportRequests);

        var report = await GetAsync("/Meetings/api/report" + query, token);

        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Equal(1, _host.Gateway.ReportRequests);
    }

    [Fact]
    public void No_web_source_file_names_the_export_address()
    {
        Assert.Empty(Sources(".cs", ".js")
            .Where(s => s.Text.Contains("meetings/report/export", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Path));
        Assert.Empty(Sources(".js")
            .Where(s => s.Text.Contains("/Meetings/api/report/export", StringComparison.OrdinalIgnoreCase))
            .Select(s => s.Path));
    }

    /// <summary>The positive control: the same scan finds the proxy and the screen that call the report.</summary>
    [Fact]
    public void The_scan_finds_the_proxy_and_the_screen_that_call_the_report()
    {
        Assert.Contains(
            "Controllers/MeetingsController.cs",
            Sources(".cs").Where(s => s.Text.Contains("api/v1/meetings/report", StringComparison.Ordinal)).Select(s => s.Path));
        Assert.Contains(
            "wwwroot/assets/js/Meetings/Report/index.js",
            Sources(".js").Where(s => s.Text.Contains("/Meetings/api/report", StringComparison.Ordinal)).Select(s => s.Path));
    }

    private async Task<HttpResponseMessage> GetAsync(string url, string? token = null)
    {
        using var client = _host.Factory.CreateClient(
            new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = false });
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("Cookie", $"access_token={token ?? Token()}");
        request.Headers.Add("Accept", "application/json");
        return await client.SendAsync(request);
    }

    private static string Token() => new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
        issuer: Issuer,
        audience: Audience,
        claims:
        [
            new Claim("sub", "5c0e1a52-0000-4000-8000-0000000000a1"),
            new Claim("tenant_id", "7b2c51f0-0000-4000-8000-0000000000b2"),
            new Claim("tenantId", "7b2c51f0-0000-4000-8000-0000000000b2"),
            new Claim("actor_type", "tenant_user"),
            new Claim("permission", "platform.meetings.read")
        ],
        notBefore: DateTime.UtcNow.AddMinutes(-1),
        expires: DateTime.UtcNow.AddMinutes(10),
        signingCredentials: new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256)));

    private static IEnumerable<(string Path, string Text)> Sources(params string[] extensions)
    {
        var root = WebRoot();
        return Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
            .Where(file => extensions.Contains(System.IO.Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
            .Select(file => (File: file, Relative: System.IO.Path.GetRelativePath(root, file).Replace('\\', '/')))
            .Where(f => !f.Relative.Split('/').Any(part => part is "bin" or "obj" or "node_modules" or "tests"))
            .Select(f => (f.Relative, File.ReadAllText(f.File)));
    }

    private static string WebRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = System.IO.Path.Combine(folder.FullName, "frontend", "Diten.Web");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("frontend/Diten.Web was not found above the test output directory.");
    }

    /// <summary>One host for the whole class (never one per test: its file watchers live until the class ends).</summary>
    public sealed class SharedHost : IDisposable
    {
        private readonly WebApplicationFactory<Program> _base = new();

        public SharedHost() => Factory = _base.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("JwtSettings:Secret", SigningKey);
            builder.UseSetting("JwtSettings:Issuer", Issuer);
            builder.UseSetting("JwtSettings:Audience", Audience);
            builder.UseSetting("GatewayUrl", ClosedPort);
            builder.UseSetting("PlatformServiceUrl", ClosedPort);
            // The controller takes its client from IHttpClientFactory: the fake is that client's primary handler.
            builder.ConfigureTestServices(services => services
                .AddHttpClient(Options.DefaultName)
                .ConfigurePrimaryHttpMessageHandler(() => new FakeGateway(Gateway)));
        });

        public WebApplicationFactory<Program> Factory { get; }

        public GatewayCounter Gateway { get; } = new();

        public void Dispose()
        {
            Factory.Dispose();
            _base.Dispose();
        }
    }

    public sealed class GatewayCounter
    {
        private int _reportRequests;
        public int ReportRequests => Volatile.Read(ref _reportRequests);
        public void CountReport() => Interlocked.Increment(ref _reportRequests);
        public void Reset() => Interlocked.Exchange(ref _reportRequests, 0);
    }

    /// <summary>Answers 200 to everything and counts only the requests for the report's own paths.</summary>
    private sealed class FakeGateway(GatewayCounter counter) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            if (request.RequestUri!.AbsolutePath.StartsWith("/api/v1/meetings/report", StringComparison.OrdinalIgnoreCase))
            {
                counter.CountReport();
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"success\":true,\"data\":{}}", Encoding.UTF8, "application/json")
            });
        }
    }
}
