using System.Text.Json;
using System.Text.RegularExpressions;
using Ocelot.Configuration.File;
using Xunit;

namespace Diten.ApiGateway.Tests;

/// <summary>
/// MOD-0012-FU01 AC-14 (§15): the tenant secret vault lives at <c>/api/internal/v1/tenant-secrets</c> on the Platform and is
/// called service to service only; the Gateway must NOT route it — no route matches, so Ocelot answers 404.
/// <c>ocelot.json</c> is not changed by this module: the test reads the real file (emsal
/// <see cref="Mod0173Pm2InternalInventoryRouteTests"/>).
/// </summary>
public sealed class Mod0012Fu01InternalSecretVaultRouteTests
{
    private static FileConfiguration Config() => JsonSerializer.Deserialize<FileConfiguration>(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ocelot.json")), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

    /// <summary>Ocelot placeholder semantics for these templates: <c>{x}</c> = one segment, a trailing <c>{everything}</c> = the rest.</summary>
    private static List<FileRoute> Matching(string path)
        => Config().Routes.Where(r =>
        {
            var pattern = Regex.Escape(r.UpstreamPathTemplate).Replace(@"\{everything}", ".+");
            pattern = Regex.Replace(pattern, @"\\\{[^}/]+}", "[^/]+");
            return Regex.IsMatch(path, "^" + pattern + "$", RegexOptions.IgnoreCase);
        }).ToList();

    [Theory]
    [InlineData("/api/internal/v1/tenant-secrets")]
    [InlineData("/API/Internal/V1/Tenant-Secrets")]
    [InlineData("/api/internal/v1/tenant-secrets/0012f001-1111-4000-8000-000000000001/metadata")]
    [InlineData("/api/internal/v1/tenant-secrets/0012f001-1111-4000-8000-000000000001/rotate")]
    [InlineData("/api/internal/v1/tenant-secrets/0012f001-1111-4000-8000-000000000001/revoke")]
    [InlineData("/api/internal/v1/tenant-secrets/0012f001-1111-4000-8000-000000000001/resolve")]
    [InlineData("/API/INTERNAL/V1/TENANT-SECRETS/0012F001-1111-4000-8000-000000000001/RESOLVE")]
    [InlineData("/api/internal/v1/tenant-secrets/anything/else/below")]
    public void No_gateway_route_reaches_the_internal_tenant_secret_paths(string path)
        => Assert.Empty(Matching(path).Select(r => r.UpstreamPathTemplate));

    [Fact]
    public void No_route_claims_the_internal_prefix_and_no_catch_all_exists()
    {
        var templates = Config().Routes.Select(r => r.UpstreamPathTemplate).ToList();
        Assert.True(templates.Count > 100, "ocelot.json parse found too few routes: " + templates.Count);
        Assert.DoesNotContain(templates, t => t.StartsWith("/api/internal", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(templates, t => t.Contains("tenant-secrets", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(templates, t => Regex.IsMatch(t, @"^/(api/)?\{[^}]+\}$"));
    }
}
