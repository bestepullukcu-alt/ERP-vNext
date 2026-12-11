using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.Web.Tests.Lists;

/// <summary>
/// MOD-0190 S&amp;OP (G6, 2026-10-18) — the entry page and the plan workspace through the REAL web tier: routing, the token
/// bridge, the Razor views with the tenant shell. Nothing is called beyond the web tier (gateway and Platform point at a
/// closed local port). UAS-001: without read, the denied card and nothing of the page; with read, the surfaces, and the
/// action buttons only for the permissions held. The workspace hands the page only a scope the adapter would accept.
/// </summary>
public sealed class SandopPlansPageRenderTests : IClassFixture<SandopPlansPageRenderTests.RenderHost>
{
    // Test-only signing material for a token this test makes and this test's web host checks; not a credential.
    private const string SigningKey = "sandop-render-test-signing-key-0123456789abcdef";
    private const string Issuer = "sandop-render-test";
    private const string Audience = "sandop-render-test";
    private const string ClosedPort = "http://127.0.0.1:9";
    private const string Read = "supplychain.sandop-plans.read";
    private const string PlanId = "44444444-4444-4444-8444-444444444444";
    private const string LegalEntity = "22222222-2222-4222-8222-222222222222";

    private readonly RenderHost _host;

    public SandopPlansPageRenderTests(RenderHost host) => _host = host;

    [Theory]
    [InlineData("/SupplyChain/SandopPlans")]
    [InlineData("/SupplyChain/SandopPlans/Details/" + PlanId + "?legalEntityId=" + LegalEntity)]
    public async Task Without_read_only_the_denied_card_is_drawn(string path)
    {
        var (status, html) = await GetPageAsync(path, "supplychain.sandop-plans.create", "supplychain.sandop-plans.sign-off.record");
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("diten-access-denied", html);
        Assert.DoesNotContain("sandop-plans-entry", html);
        Assert.DoesNotContain("sandop-plan-details", html);
        Assert.DoesNotContain("Skeleton", html);
        Assert.DoesNotContain("sandop-plans-l10n", html);
        Assert.DoesNotContain("SandopPlans/index.js", html);
        Assert.DoesNotContain("SandopPlans/details.js", html);
    }

    [Fact]
    public async Task A_reader_without_create_gets_open_by_id_and_no_create_surface()
    {
        var (status, html) = await GetPageAsync("/SupplyChain/SandopPlans", Read);
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains("id=\"sandop-plans-entry\"", html);
        Assert.Contains("id=\"formOpenPlan\"", html);
        Assert.Contains("id=\"scopeLegalEntity\"", html);
        Assert.DoesNotContain("btnCreatePlan", html);
        Assert.DoesNotContain("offcanvasCreateEdit", html);
        Assert.Contains("id=\"sandop-plans-l10n\"", html);
        Assert.Contains("SandopPlans/index.js", html);
    }

    [Fact]
    public async Task A_creator_gets_the_five_field_create_offcanvas()
    {
        var (_, html) = await GetPageAsync("/SupplyChain/SandopPlans", Read, "supplychain.sandop-plans.create");
        Assert.Contains("id=\"btnCreatePlan\"", html);
        Assert.Contains("id=\"offcanvasCreateEdit\"", html);
        foreach (var field in new[] { "planName", "planHorizonStart", "planHorizonEnd", "planDemandPlanId", "planDemandPlanVersion" })
            Assert.Contains($"id=\"{field}\"", html);
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Fact]
    public async Task The_workspace_carries_the_plan_and_the_scope_and_only_the_held_actions()
    {
        var (status, html) = await GetPageAsync($"/SupplyChain/SandopPlans/Details/{PlanId}?legalEntityId={LegalEntity}", Read, "supplychain.sandop-plans.snapshot.capture");
        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Contains($"data-plan-id=\"{PlanId}\"", html);
        Assert.Contains($"data-legal-entity-id=\"{LegalEntity}\"", html);
        Assert.Contains("id=\"btnCaptureSnapshot\"", html);
        Assert.Contains("id=\"offcanvasCapture\"", html);
        Assert.DoesNotContain("btnRecordSignOff", html);
        Assert.DoesNotContain("offcanvasSignOff", html);
        Assert.Contains("SandopPlans/details.js", html);
    }

    // MOD-0190 DL-4 (pack §27.10 r8, AC-SG09): the role choice lists only the roles the user may sign for — all five with
    // .sign-off.record, only the held roles otherwise; with none of the six keys there is no sign-off button at all.
    [Theory]
    [InlineData(new[] { "supplychain.sandop-plans.sign-off.record" }, new[] { "DemandPlanning", "SupplyPlanning", "Finance", "Operations", "Executive" })]
    [InlineData(new[] { "supplychain.sandop-plans.sign-off.finance.record" }, new[] { "Finance" })]
    [InlineData(new[] { "supplychain.sandop-plans.sign-off.demand-planning.record", "supplychain.sandop-plans.sign-off.executive.record" }, new[] { "DemandPlanning", "Executive" })]
    public async Task The_sign_off_panel_lists_only_the_roles_the_user_may_sign_for(string[] keys, string[] roles)
    {
        var (_, html) = await GetPageAsync($"/SupplyChain/SandopPlans/Details/{PlanId}?legalEntityId={LegalEntity}", keys.Prepend(Read).ToArray());
        Assert.Contains("id=\"btnRecordSignOff\"", html);
        Assert.Contains("id=\"offcanvasSignOff\"", html);
        var select = System.Text.RegularExpressions.Regex.Match(html, @"<select id=""signOffRole""[\s\S]*?</select>").Value;
        var listed = System.Text.RegularExpressions.Regex.Matches(select, "<option value=\"([A-Za-z]+)\"").Select(m => m.Groups[1].Value).ToArray();
        Assert.Equal(roles, listed);
        Assert.Contains("\"signOffRoles\":[" + string.Join(",", roles.Select(r => $"\"{r}\"")) + "]", html);
    }

    [Fact]
    public async Task Without_any_of_the_six_sign_off_keys_there_is_no_sign_off_button()
    {
        var (_, html) = await GetPageAsync($"/SupplyChain/SandopPlans/Details/{PlanId}?legalEntityId={LegalEntity}", Read, "supplychain.sandop-plans.snapshot.capture");
        Assert.DoesNotContain("btnRecordSignOff", html);
        Assert.DoesNotContain("offcanvasSignOff", html);
        Assert.Contains("\"canSignOff\":false", html);
    }

    [Fact]
    public async Task A_malformed_scope_reaches_the_workspace_as_empty_so_the_script_fails_closed()
    {
        var (_, html) = await GetPageAsync($"/SupplyChain/SandopPlans/Details/{PlanId}?legalEntityId=not-a-uuid", Read);
        Assert.Contains("data-legal-entity-id=\"\"", html);
        Assert.DoesNotContain("not-a-uuid", html);
    }

    private async Task<(HttpStatusCode Status, string Html)> GetPageAsync(string path, params string[] permissions)
    {
        using var client = _host.Factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var claims = new List<Claim>
        {
            new("sub", Guid.NewGuid().ToString("D")),
            new("tenant_id", Guid.NewGuid().ToString("D")),
            new("actor_type", "tenant_user")
        };
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)), SecurityAlgorithms.HmacSha256)));

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("Cookie", $"access_token={token}");
        request.Headers.Add("Accept", "text/html");
        using var response = await client.SendAsync(request);
        return (response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    /// One Development host for every case of the class, disposed by xUnit when the class ends. Deriving a new host
    /// per request (<c>WithWebHostBuilder</c> on every call) kept each host and its <c>reloadOnChange</c> file watchers
    /// alive until the class ended; on Linux CI that exhausted the inotify instance limit (128) and failed unrelated
    /// Web tests.
    /// </summary>
    public sealed class RenderHost : IDisposable
    {
        private readonly WebApplicationFactory<Program> _base = new();

        public RenderHost() => Factory = _base.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("JwtSettings:Secret", SigningKey);
            builder.UseSetting("JwtSettings:Issuer", Issuer);
            builder.UseSetting("JwtSettings:Audience", Audience);
            builder.UseSetting("GatewayUrl", ClosedPort);
            builder.UseSetting("PlatformServiceUrl", ClosedPort);
        });

        public WebApplicationFactory<Program> Factory { get; }

        public void Dispose()
        {
            Factory.Dispose();
            _base.Dispose();
        }
    }
}
