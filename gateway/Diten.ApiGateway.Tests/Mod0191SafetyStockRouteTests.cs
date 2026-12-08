using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Ocelot.Configuration.File;
using Xunit;
using Xunit.Abstractions;

namespace Diten.ApiGateway.Tests;

/// <summary>
/// MOD-0191 Safety Stock Optimization — WP-MOD0191-PORT-ROUTE-01 (pack X-1; owner decision CCC-5, 2026-12-07). Diten.SafetyStockService
/// (temporary separate service, AGENTS.md §3: 5069) is reached through two gateway routes, <c>/api/v1/safety-stock</c> and
/// <c>/api/v1/safety-stock/{everything}</c>, to localhost:5069 with GET, POST and OPTIONS only (the pack narrows the method list: the
/// service serves no PUT / PATCH / DELETE). The gateway authenticates nothing on these routes and adds or rewrites no header — the
/// service's own <c>[Authorize]</c> answers 401 / 403 (Inventory / Planning / Manufacturing pattern). The service's <c>/health</c> is
/// outside the prefix and is not exposed. The endpoint list is read from the production controllers, never typed by hand.
/// </summary>
public sealed class Mod0191SafetyStockRouteTests(ITestOutputHelper output)
{
    internal const string BaseRoute = "/api/v1/safety-stock";
    internal const string EverythingRoute = "/api/v1/safety-stock/{everything}";
    internal const int SafetyStockPort = 5069;

    // RT-1
    [Fact]
    public void The_endpoints_are_read_from_the_SafetyStock_controllers_all_under_the_prefix_with_GET_or_POST_only()
    {
        var endpoints = SafetyStockEndpoints.FromSource();

        Assert.NotEmpty(endpoints);
        var summary = $"{endpoints.Count} endpoint(s) read from {string.Join(", ", endpoints.Select(e => e.Controller).Distinct().Order(StringComparer.Ordinal))}";
        Assert.All(endpoints, ep => Assert.True(ep.Path.StartsWith(BaseRoute + "/", StringComparison.Ordinal),
            $"{ep.Controller} {ep.Key} is outside {BaseRoute}/ — {summary}"));
        Assert.All(endpoints, ep => Assert.True(ep.Method is "GET" or "POST", $"{ep.Controller} {ep.Key}: method outside GET/POST — {summary}"));
        Assert.True(endpoints.Count == endpoints.Select(e => e.Key).Distinct().Count(), $"an endpoint is declared twice — {summary}");
        output.WriteLine(summary + ": " + string.Join("; ", endpoints.Select(e => e.Key)));
    }

    // RT-2
    [Fact]
    public void Every_SafetyStock_endpoint_is_served_by_exactly_the_everything_route_to_localhost_5069_with_its_method()
    {
        var endpoints = SafetyStockEndpoints.FromSource();
        Assert.NotEmpty(endpoints);
        Assert.All(endpoints, ep =>
        {
            var matching = Matching(ep.Path);
            Assert.True(matching.Count == 1, $"{ep.Key}: matched by {matching.Count} route(s) [{string.Join(", ", matching.Select(r => r.UpstreamPathTemplate))}]");
            var route = matching[0];
            Assert.Equal(EverythingRoute, route.UpstreamPathTemplate);
            Assert.Equal(EverythingRoute, route.DownstreamPathTemplate);
            Assert.Equal("http", route.DownstreamScheme);
            var target = Assert.Single(route.DownstreamHostAndPorts);
            Assert.Equal(("localhost", SafetyStockPort), (target.Host, target.Port));
            Assert.Contains(ep.Method, route.UpstreamHttpMethod);
            var everything = ep.Path[(BaseRoute.Length + 1)..];
            Assert.Equal(ep.Path, route.DownstreamPathTemplate.Replace("{everything}", everything, StringComparison.Ordinal));
        });
    }

    // RT-3
    [Theory]
    [InlineData(BaseRoute)]
    [InlineData(EverythingRoute)]
    public void The_route_goes_to_localhost_5069_with_exactly_GET_OPTIONS_POST(string template)
    {
        var route = Assert.Single(Config().Routes, r => r.UpstreamPathTemplate == template);

        Assert.Equal(template, route.DownstreamPathTemplate);
        Assert.Equal("http", route.DownstreamScheme);
        var target = Assert.Single(route.DownstreamHostAndPorts);
        Assert.Equal(("localhost", SafetyStockPort), (target.Host, target.Port));
        Assert.Equal(["GET", "OPTIONS", "POST"], route.UpstreamHttpMethod.Order(StringComparer.Ordinal));
    }

    // RT-4
    [Theory]
    [InlineData(BaseRoute)]
    [InlineData(EverythingRoute)]
    public void The_route_is_header_transparent_and_leaves_authentication_to_the_service(string template)
    {
        var route = Assert.Single(Config().Routes, r => r.UpstreamPathTemplate == template);
#pragma warning disable CS0618 // the single-key property is still the one a route block would set
        Assert.True(string.IsNullOrEmpty(route.AuthenticationOptions?.AuthenticationProviderKey), "authentication belongs to the service");
#pragma warning restore CS0618
        Assert.Empty(route.AuthenticationOptions?.AuthenticationProviderKeys ?? []);
        Assert.Empty(route.AddHeadersToRequest);
        Assert.Empty(route.UpstreamHeaderTransform);
        Assert.Empty(route.DownstreamHeaderTransform);

        var raw = Assert.Single(JsonNode.Parse(OcelotText())!["Routes"]!.AsArray(),
            r => (string?)r!["UpstreamPathTemplate"] == template)!.AsObject();
        Assert.False(raw.ContainsKey("AuthenticationOptions"), $"{template}: the gateway must not authenticate this route");
        foreach (var key in new[] { "AddHeadersToRequest", "UpstreamHeaderTransform", "DownstreamHeaderTransform" })
            Assert.True(!raw.ContainsKey(key) || raw[key] is JsonObject { Count: 0 }, $"{template}: {key} must be absent or empty");
    }

    [Fact]
    public void Only_the_two_routes_claim_the_prefix()
        => Assert.Equal([BaseRoute, EverythingRoute], Config().Routes.Select(r => r.UpstreamPathTemplate)
            .Where(t => t.StartsWith(BaseRoute, StringComparison.Ordinal)).Order(StringComparer.Ordinal));

    internal static string OcelotText() => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ocelot.json"));

    internal static FileConfiguration Config() => JsonSerializer.Deserialize<FileConfiguration>(
        OcelotText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

    /// <summary>Every route whose upstream template matches <paramref name="path"/> (<c>{everything}</c> = one or more segments).</summary>
    internal static List<FileRoute> Matching(string path)
        => Config().Routes.Where(r =>
        {
            var pattern = Regex.Escape(r.UpstreamPathTemplate).Replace(@"\{everything}", ".+");
            pattern = Regex.Replace(pattern, @"\\\{[^}/]+}", "[^/]+");
            return Regex.IsMatch(path, "^" + pattern + "$");
        }).ToList();
}

/// <summary>
/// MOD-0191 — the SafetyStock routes through the REAL gateway (<see cref="GatewayProgramHost"/>: its own Program.cs and the shipped
/// ocelot.json; the network is the one stand-in). Every endpoint reaches http://localhost:5069 with its path and method unchanged and
/// <c>Authorization</c>, <c>X-Legal-Entity-Id</c> and <c>Idempotency-Key</c> exactly as sent (RT-5); PUT / PATCH / DELETE and look-alike
/// prefixes never reach the service (RT-6).
/// </summary>
[Collection(GatewayProgramCollection.Name)]
public sealed class Mod0191SafetyStockForwardingTests
{
    private const string LegalEntity = "3f2b5a1e-0000-4000-8000-0000000000a1";

    // RT-5
    [Fact]
    public async Task Through_the_real_gateway_every_SafetyStock_endpoint_reaches_localhost_5069_unchanged_with_its_headers()
    {
        var endpoints = SafetyStockEndpoints.FromSource();
        Assert.NotEmpty(endpoints);
        var calls = endpoints.Select(ep => (ep.Method, ep.Path)).Append(("GET", Mod0191SafetyStockRouteTests.BaseRoute)).ToList();

        await using var gateway = await GatewayProgramHost.StartAsync();
        var client = gateway.Server.CreateClient();
        foreach (var (method, path) in calls)
        {
            var bearer = "Bearer service-validates-this-token-" + method.ToLowerInvariant();
            var idempotencyKey = "idem-" + Guid.NewGuid().ToString("N");
            using var request = new HttpRequestMessage(new HttpMethod(method), path);
            request.Headers.TryAddWithoutValidation("Authorization", bearer);
            request.Headers.TryAddWithoutValidation("X-Legal-Entity-Id", LegalEntity);
            request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
            if (method == "POST") request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            using var response = await client.SendAsync(request);

            Assert.True(response.StatusCode == System.Net.HttpStatusCode.OK, $"{method} {path}: the gateway answered {(int)response.StatusCode}");
            var sent = Assert.Single(gateway.Downstream.TakeAll());
            Assert.Equal(method, sent.Method.Method);
            Assert.Equal("http://localhost:5069" + path, sent.RequestUri!.ToString());
            Assert.Equal(bearer, Assert.Single(sent.Headers.GetValues("Authorization")));
            Assert.Equal(LegalEntity, Assert.Single(sent.Headers.GetValues("X-Legal-Entity-Id")));
            Assert.Equal(idempotencyKey, Assert.Single(sent.Headers.GetValues("Idempotency-Key")));
        }
    }

    // RT-6
    [Theory]
    [InlineData("PUT", "/api/v1/safety-stock/policies/3f2b5a1e-0000-4000-8000-000000000001")]
    [InlineData("PATCH", "/api/v1/safety-stock/policies/3f2b5a1e-0000-4000-8000-000000000001")]
    [InlineData("DELETE", "/api/v1/safety-stock/policies/3f2b5a1e-0000-4000-8000-000000000001")]
    [InlineData("GET", "/api/v1/safety-stocks/policies")]
    [InlineData("POST", "/api/v1/safety-stocks/policies")]
    [InlineData("GET", "/api/v1/safety-stock-x")]
    [InlineData("GET", "/api/v1/safety-stock-x/policies")]
    public async Task Through_the_real_gateway_an_unrouted_method_or_lookalike_prefix_never_reaches_the_service(string method, string path)
    {
        await using var gateway = await GatewayProgramHost.StartAsync();
        var client = gateway.Server.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer service-validates-this-token");
        if (method is "POST" or "PUT" or "PATCH") request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request);

        Assert.Empty(gateway.Downstream.TakeAll());
        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}

/// <summary>One SafetyStock endpoint: its controller, method, path with sample ids, and the id-free key (<c>POST /api/v1/safety-stock/policies/{}</c>).</summary>
internal sealed record SafetyStockEndpoint(string Controller, string Method, string Path, string Key);

/// <summary>Reads the SafetyStock endpoints from the production controllers (class <c>[Route]</c> + each action's <c>[HttpX("…")]</c>).</summary>
internal static class SafetyStockEndpoints
{
    private static readonly Regex Parameter = new(@"\{[^}]+}", RegexOptions.CultureInvariant);

    public static List<SafetyStockEndpoint> FromSource()
    {
        var controllers = Path.Combine(RepoRoot().FullName, "services", "Diten.SafetyStockService", "src", "Diten.SafetyStockService.Api", "Controllers");
        Assert.True(Directory.Exists(controllers), $"SafetyStock controllers not found at {controllers}");
        var endpoints = new List<SafetyStockEndpoint>();
        foreach (var file in Directory.EnumerateFiles(controllers, "*.cs", SearchOption.AllDirectories))
        {
            var text = File.ReadAllText(file);
            var actions = Regex.Matches(text, @"\[Http(Get|Post|Put|Delete|Patch)(?:\(\s*""([^""]*)""[^)]*\))?\]");
            if (actions.Count == 0) continue;
            var head = Regex.Match(text, @"\[Route\(""([^""]+)""\)\]\s*(?:\[[^\]]*\]\s*)*public\s+(?:sealed\s+)?class\s+(\w+)");
            Assert.True(head.Success, $"{Path.GetFileName(file)}: a SafetyStock controller with actions but without a class [Route]");
            var classRoute = head.Groups[1].Value.Trim('/');
            foreach (Match action in actions)
            {
                var template = action.Groups[2].Success ? action.Groups[2].Value : "";
                var path = template.StartsWith('/') || template.StartsWith("~/", StringComparison.Ordinal)
                    ? "/" + template.TrimStart('~', '/')                                  // absolute: the class route does not apply
                    : "/" + classRoute + (template.Length > 0 ? "/" + template : "");
                endpoints.Add(Endpoint(head.Groups[2].Value, action.Groups[1].Value.ToUpperInvariant(), path));
            }
        }

        return endpoints;
    }

    private static SafetyStockEndpoint Endpoint(string controller, string method, string template)
    {
        var sample = 0;
        var path = Parameter.Replace(template, _ => $"3f2b5a1e-0000-4000-8000-{++sample:D12}");
        return new SafetyStockEndpoint(controller, method, path, method + " " + Parameter.Replace(template, "{}"));
    }

    private static DirectoryInfo RepoRoot()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "AGENTS.md"))) root = root.Parent;
        Assert.NotNull(root);
        return root!;
    }
}
