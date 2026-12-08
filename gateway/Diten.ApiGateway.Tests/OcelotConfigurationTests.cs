using System.Text.Json;
using Ocelot.Configuration.File;
using Xunit;

namespace Diten.ApiGateway.Tests;

// FEAT-GATEWAY-OCELOT-TESTS — ocelot.json is the gateway's entire routing surface (84 routes, hand-edited) and had
// zero test coverage: a typo'd port, a missing HTTP method, or a template collision only surfaces as a live 404/405.
// These tests deserialize the SHIPPED ocelot.json into Ocelot's own FileConfiguration model and assert structural
// integrity — no service is started, no HTTP call is made.
public sealed class OcelotConfigurationTests
{
    [Theory]
    [InlineData("/api/product-abbreviations")]
    [InlineData("/api/product-abbreviations/{everything}")]
    public void Abb_routes_preserve_exact_methods_destination_and_transparent_headers(string template)
    {
        var route = Assert.Single(LoadConfiguration().Routes, r => r.UpstreamPathTemplate == template);
        Assert.Equal(template, route.DownstreamPathTemplate);
        Assert.Equal(new[] { "GET", "OPTIONS", "PATCH", "POST" }, route.UpstreamHttpMethod.Order().ToArray());
        var destination = Assert.Single(route.DownstreamHostAndPorts);
        Assert.Equal("localhost", destination.Host);
        Assert.Equal(5059, destination.Port);
        Assert.DoesNotContain("PUT", route.UpstreamHttpMethod);
        Assert.DoesNotContain("DELETE", route.UpstreamHttpMethod);
        foreach (var header in new[] { "Authorization", "X-Tenant-Id", "X-Correlation-Id", "Idempotency-Key" })
            Assert.False(route.AddHeadersToRequest?.ContainsKey(header) ?? false);
    }

    // Known downstream services: auth(5056), platform(5057), dev-enablement(5058), mdm(5059), hcm(5060), pvg(5011),
    // crm(5061), ppm(5062), human-capital(5063), tep(5064), procurement(5065), supplychain(5066), inventory(5067),
    // manufacturing(5070), esbp/delivery-execution/uploads(5004).
    // Adding a new backend is a deliberate, reviewed change to this set — an unrecognized port is far more likely a typo
    // than a new service.
    // 5063: HumanCapitalService (İnsan Sermayesi), 949dff06d; appsettings + launchSettings 5063 (measured).
    // 5064: Talent Ecosystem (TEP), f9a68a022 (TalentEcosystemService appsettings + launchSettings measured: 5064).
    // 5065: Procurement (Satın Alma) — DCP-010, moved from 5062 by OD-5 on 2026-09-17 (AGENTS.md §3, BL-470).
    // 5066: Supply Chain Execution (main, PR #134 MVP-6).
    // 5067: Inventory (Stok) — OD-P1 2026-10-12, WP-MVP1-SYNC1 (main, main sync 2026-10-13).
    // planning(5068 — MOD-0188)
    // safety-stock(5069 — MOD-0191, geçici; CCC-5 2026-12-07)
    // 5070: Manufacturing — MOD-0193 BOM & Routings, MVP-3; moved from 5067 by OD-P1 2026-10-12 (main, main sync 2026-10-13).
    private static readonly HashSet<int> KnownDownstreamPorts = new() { 5004, 5011, 5056, 5057, 5058, 5059, 5060, 5061, 5062, 5063, 5064, 5065, 5066, 5067, 5068, 5069, 5070 };

    private static readonly HashSet<string> PpmMethods = new(StringComparer.Ordinal)
    {
        "GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS"
    };

    private static FileConfiguration LoadConfiguration()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "ocelot.json");
        Assert.True(File.Exists(path), $"ocelot.json not found at {path} — check the CopyToOutputDirectory link in Diten.ApiGateway.Tests.csproj.");

        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var config = JsonSerializer.Deserialize<FileConfiguration>(json, options);

        Assert.NotNull(config);
        return config!;
    }

    [Fact]
    public void OcelotJson_DeserializesIntoNonEmptyRouteList()
    {
        var config = LoadConfiguration();

        Assert.NotNull(config.Routes);
        // 84 routes at authoring time; a lower bound catches wholesale config loss without being brittle
        // against legitimate route additions.
        Assert.True(
            config.Routes.Count >= 80,
            $"Expected roughly 84 routes, found {config.Routes.Count}. ocelot.json may have failed to load or lost routes.");
    }

    [Fact]
    public void EveryRoute_HasRequiredFieldsPopulated()
    {
        var config = LoadConfiguration();
        var violations = new List<string>();

        foreach (var route in config.Routes)
        {
            var routeLabel = string.IsNullOrWhiteSpace(route.UpstreamPathTemplate)
                ? $"(downstream: {route.DownstreamPathTemplate})"
                : route.UpstreamPathTemplate;

            if (string.IsNullOrWhiteSpace(route.UpstreamPathTemplate))
            {
                violations.Add($"{routeLabel}: UpstreamPathTemplate is empty");
            }

            if (string.IsNullOrWhiteSpace(route.DownstreamPathTemplate))
            {
                violations.Add($"{routeLabel}: DownstreamPathTemplate is empty");
            }

            if (route.DownstreamHostAndPorts is null || route.DownstreamHostAndPorts.Count == 0)
            {
                violations.Add($"{routeLabel}: DownstreamHostAndPorts has no entries");
            }
            else
            {
                foreach (var hostAndPort in route.DownstreamHostAndPorts)
                {
                    if (string.IsNullOrWhiteSpace(hostAndPort.Host))
                    {
                        violations.Add($"{routeLabel}: a DownstreamHostAndPorts entry has an empty Host");
                    }

                    if (hostAndPort.Port <= 0)
                    {
                        violations.Add($"{routeLabel}: a DownstreamHostAndPorts entry has Port={hostAndPort.Port}");
                    }
                }
            }

            if (route.UpstreamHttpMethod is null || route.UpstreamHttpMethod.Count == 0)
            {
                violations.Add($"{routeLabel}: UpstreamHttpMethod has no entries");
            }
        }

        Assert.True(violations.Count == 0, "Route field violations:\n" + string.Join("\n", violations));
    }

    [Fact]
    public void EveryRoute_DownstreamPortIsInKnownServiceSet()
    {
        var config = LoadConfiguration();
        var violations = new List<string>();

        foreach (var route in config.Routes)
        {
            foreach (var hostAndPort in route.DownstreamHostAndPorts)
            {
                if (!KnownDownstreamPorts.Contains(hostAndPort.Port))
                {
                    violations.Add($"{route.UpstreamPathTemplate}: unrecognized downstream port {hostAndPort.Port} (host {hostAndPort.Host})");
                }
            }
        }

        Assert.True(
            violations.Count == 0,
            "Unrecognized downstream port(s) — likely a typo, unless a new service was deliberately added " +
            "(update KnownDownstreamPorts if so):\n" + string.Join("\n", violations));
    }

    [Fact]
    public void NoTwoRoutes_ShareTheSameUpstreamTemplateAndHttpMethod()
    {
        var config = LoadConfiguration();

        // Ocelot cannot disambiguate two routes that both match the same UpstreamPathTemplate + HTTP method —
        // this exact class of bug happened this session (a GET-only template needed a PUT added).
        var claimants = new Dictionary<(string Template, string Method), List<string>>();

        foreach (var route in config.Routes)
        {
            foreach (var method in route.UpstreamHttpMethod)
            {
                var key = (route.UpstreamPathTemplate, method);
                if (!claimants.TryGetValue(key, out var owners))
                {
                    owners = new List<string>();
                    claimants[key] = owners;
                }

                owners.Add(route.DownstreamPathTemplate);
            }
        }

        var conflicts = claimants
            .Where(kv => kv.Value.Count > 1)
            .Select(kv => $"{kv.Key.Template} [{kv.Key.Method}] claimed by: {string.Join(", ", kv.Value)}")
            .ToList();

        Assert.True(conflicts.Count == 0, "Ambiguous route method claims:\n" + string.Join("\n", conflicts));
    }

    [Fact]
    public void PpmRoutes_HaveExactBaseAndCatchAllContractOnCanonicalPort()
    {
        var config = LoadConfiguration();
        var ppmRoutes = config.Routes
            .Where(route => route.UpstreamPathTemplate.StartsWith("/api/v1/ppm", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        Assert.Equal(2, ppmRoutes.Length);
        AssertPpmRoute(ppmRoutes, "/api/v1/ppm");
        AssertPpmRoute(ppmRoutes, "/api/v1/ppm/{everything}");
    }

    [Fact]
    public void PpmRouteMutation_WrongPortOrMissingMethodIsRejected()
    {
        var config = LoadConfiguration();
        var ppmRoutes = config.Routes
            .Where(route => route.UpstreamPathTemplate.StartsWith("/api/v1/ppm", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        ppmRoutes[0].DownstreamHostAndPorts[0].Port = 5061;
        Assert.ThrowsAny<Exception>(() => AssertPpmRoute(ppmRoutes, "/api/v1/ppm"));

        ppmRoutes[0].DownstreamHostAndPorts[0].Port = 5062;
        ppmRoutes[0].UpstreamHttpMethod.Remove("OPTIONS");
        Assert.ThrowsAny<Exception>(() => AssertPpmRoute(ppmRoutes, "/api/v1/ppm"));
    }

    [Fact]
    public void GlobalProducts_routes_allow_put_only_on_nested_template()
    {
        var config = LoadConfiguration();
        var rootRoute = Assert.Single(config.Routes, candidate =>
            string.Equals(candidate.UpstreamPathTemplate, "/api/global-products", StringComparison.Ordinal));
        var nestedRoute = Assert.Single(config.Routes, candidate =>
            string.Equals(candidate.UpstreamPathTemplate, "/api/global-products/{everything}", StringComparison.Ordinal));

        Assert.Equal("/api/global-products/{everything}", nestedRoute.DownstreamPathTemplate);
        Assert.Single(nestedRoute.DownstreamHostAndPorts);
        Assert.Equal("localhost", nestedRoute.DownstreamHostAndPorts[0].Host);
        Assert.Equal(5059, nestedRoute.DownstreamHostAndPorts[0].Port);
        Assert.True(
            new HashSet<string>(StringComparer.Ordinal) { "GET", "POST", "PUT", "OPTIONS" }.SetEquals(nestedRoute.UpstreamHttpMethod),
            $"Unexpected Global Product catch-all methods: {string.Join(",", nestedRoute.UpstreamHttpMethod)}");
        Assert.DoesNotContain("PUT", rootRoute.UpstreamHttpMethod);
    }

    // MOD-0290-FU04 S5 (CT decision) / S5-FIX1: the LSKU and Finished Good stock-behaviour edits are PUTs on their OWN
    // narrow routes (PUT only, to 5059, path kept); the {everything} routes carry no PUT, as before S5 — no other sub-path
    // of /api/lskus or /api/finished-goods is reachable with PUT. The sabotage target "the narrow PUT back on {everything}".
    [Theory]
    [InlineData("/api/lskus/{id}/stock-behaviour")]
    [InlineData("/api/finished-goods/{id}/stock-behaviour")]
    [InlineData("/api/finished-goods/{id}/gtin")]
    public void Stock_behaviour_edits_reach_mdm_as_put(string template)
    {
        var route = Assert.Single(LoadConfiguration().Routes, r => r.UpstreamPathTemplate == template);
        Assert.Equal(["PUT"], route.UpstreamHttpMethod);
        Assert.Equal(template, route.DownstreamPathTemplate);
        var host = Assert.Single(route.DownstreamHostAndPorts);
        Assert.Equal(("localhost", 5059, "http"), (host.Host, host.Port, route.DownstreamScheme));
    }

    [Fact]
    public void No_other_lsku_or_finished_good_sub_path_is_routed_for_put()
    {
        var put = LoadConfiguration().Routes
            .Where(r => r.UpstreamPathTemplate.StartsWith("/api/lskus", StringComparison.Ordinal)
                        || r.UpstreamPathTemplate.StartsWith("/api/finished-goods", StringComparison.Ordinal))
            .Where(r => r.UpstreamHttpMethod.Contains("PUT", StringComparer.OrdinalIgnoreCase))
            .Select(r => r.UpstreamPathTemplate).Order(StringComparer.Ordinal);
        Assert.Equal(["/api/finished-goods/{id}/gtin", "/api/finished-goods/{id}/stock-behaviour", "/api/lskus/{id}/stock-behaviour"], put);
    }

    // MOD-0290-FU04 S5 (CT decision 2): the Items screen's MDM surface — every ItemsController route reaches 5059 with its
    // method and path; nothing under /api/internal is opened by it.
    [Theory]
    [InlineData("GET", "")]
    [InlineData("POST", "")]
    [InlineData("GET", "00000000-0000-0000-0000-000000000001")]
    [InlineData("PUT", "00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/submit")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/reactivation-requests")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/deactivate")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/retire")]
    public void Item_routes_preserve_path_methods_and_destination(string method, string suffix)
    {
        var config = LoadConfiguration();
        var route = suffix.Length == 0
            ? Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/mdm/items")
            : Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/mdm/items/{everything}");
        Assert.Contains(method, route.UpstreamHttpMethod);
        var downstream = suffix.Length == 0 ? route.DownstreamPathTemplate : route.DownstreamPathTemplate.Replace("{everything}", suffix);
        Assert.Equal(suffix.Length == 0 ? "/api/mdm/items" : "/api/mdm/items/" + suffix, downstream);
        var host = Assert.Single(route.DownstreamHostAndPorts);
        Assert.Equal(("localhost", 5059, "http"), (host.Host, host.Port, route.DownstreamScheme));
        Assert.DoesNotContain(config.Routes, r => r.UpstreamPathTemplate.StartsWith("/api/mdm/items", StringComparison.Ordinal)
                                                  && r.DownstreamPathTemplate.Contains("/internal", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("GET", "00000000-0000-0000-0000-000000000001")]
    [InlineData("GET", "00000000-0000-0000-0000-000000000001/edit-options")]
    [InlineData("GET", "00000000-0000-0000-0000-000000000001/correction-options")]
    [InlineData("PUT", "00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/submit")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/identity-approval/withdraw")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/correction-requests")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/retirement-requests")]
    public void Gsku_nested_contract_preserves_path_methods_and_destination(string method, string suffix)
    {
        var config = LoadConfiguration();
        var root = Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/gskus");
        var nested = Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/gskus/{everything}");
        Assert.DoesNotContain("PUT", root.UpstreamHttpMethod);
        Assert.True(new HashSet<string>(["GET", "POST", "PUT", "OPTIONS"], StringComparer.Ordinal)
            .SetEquals(nested.UpstreamHttpMethod));
        Assert.Contains(method, nested.UpstreamHttpMethod);
        Assert.Equal("/api/gskus/" + suffix, nested.DownstreamPathTemplate.Replace("{everything}", suffix));
        var host = Assert.Single(nested.DownstreamHostAndPorts);
        Assert.Equal("localhost", host.Host);
        Assert.Equal(5059, host.Port);
        Assert.Equal("http", nested.DownstreamScheme);
    }

    [Theory]
    [InlineData("GET", "")]
    [InlineData("GET", "create-options")]
    [InlineData("GET", "00000000-0000-0000-0000-000000000001")]
    [InlineData("POST", "drafts")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/submit")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/identity-approval/withdraw")]
    [InlineData("POST", "00000000-0000-0000-0000-000000000001/retirement-requests")]
    public void Lsku_existing_routes_cover_lifecycle_without_broadening_methods(string method, string suffix)
    {
        var config = LoadConfiguration();
        var root = Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/lskus");
        var nested = Assert.Single(config.Routes, r => r.UpstreamPathTemplate == "/api/lskus/{everything}");
        foreach (var route in new[] { root, nested })
        {
            Assert.True(new HashSet<string>(["GET", "POST", "OPTIONS"], StringComparer.Ordinal)
                .SetEquals(route.UpstreamHttpMethod));
            var host = Assert.Single(route.DownstreamHostAndPorts);
            Assert.Equal("localhost", host.Host);
            Assert.Equal(5059, host.Port);
            Assert.Equal("http", route.DownstreamScheme);
        }
        var selected = suffix.Length == 0 ? root : nested;
        Assert.Contains(method, selected.UpstreamHttpMethod);
        Assert.Equal("/api/lskus" + (suffix.Length == 0 ? "" : "/" + suffix),
            selected.DownstreamPathTemplate.Replace("{everything}", suffix));
    }

    private static void AssertPpmRoute(IReadOnlyCollection<FileRoute> ppmRoutes, string template)
    {
        var route = Assert.Single(ppmRoutes, candidate =>
            string.Equals(candidate.UpstreamPathTemplate, template, StringComparison.Ordinal));

        Assert.Equal(template, route.DownstreamPathTemplate);
        Assert.Equal("http", route.DownstreamScheme);
        Assert.Single(route.DownstreamHostAndPorts);
        Assert.Equal("localhost", route.DownstreamHostAndPorts[0].Host);
        Assert.Equal(5062, route.DownstreamHostAndPorts[0].Port);
        Assert.True(PpmMethods.SetEquals(route.UpstreamHttpMethod),
            $"Unexpected PPM methods for {template}: {string.Join(",", route.UpstreamHttpMethod)}");
    }

    public static IEnumerable<object[]> CriticalRoutes()
    {
        // Live-verified flows from this session. Method presence only — downstream wiring is out of scope.
        yield return new object[] { "/api/platform/navigation/{everything}", "PUT" };
        yield return new object[] { "/api/platform/navigation/{everything}", "GET" };
        yield return new object[] { "/api/admin/tenants", "GET" };
        yield return new object[] { "/api/admin/tenants/{everything}", "GET" };
        yield return new object[] { "/api/tenant-auth/{everything}", "POST" }; // covers tenant-auth login
        yield return new object[] { "/api/roles/{everything}", "GET" };
        yield return new object[] { "/api/permissions/{everything}", "GET" }; // internal permission sync surface
        yield return new object[] { "/api/pv-case-intake-triage", "GET" };
        yield return new object[] { "/api/pv-case-intake-triage", "POST" };
        yield return new object[] { "/api/pv-case-intake-triage/{intakeDraftId}", "GET" };
        yield return new object[] { "/api/pv-case-intake-triage/{intakeDraftId}", "PUT" };
        yield return new object[] { "/api/pv-case-intake-triage/{intakeDraftId}/triage", "POST" };
        yield return new object[] { "/api/pv-case-intake-triage/{intakeDraftId}/route", "POST" };
        yield return new object[] { "/api/v1/work/calendar", "GET" }; // WP-TASK-CALENDAR-ENGINE-01: Task Center calendar feed (Platform 5057)
        yield return new object[] { "/api/v1/time-entry", "GET" }; // MOD-0280-FU01 (pack §15): timesheet (Platform 5057, ADR-004)
        yield return new object[] { "/api/v1/time-entry/{everything}", "POST" }; // MOD-0280-FU01: weeks, timer, approvals, categories
    }

    [Theory]
    [MemberData(nameof(CriticalRoutes))]
    public void CriticalRoute_ExistsWithExpectedMethod(string upstreamTemplate, string requiredMethod)
    {
        var config = LoadConfiguration();

        var route = config.Routes.FirstOrDefault(r => r.UpstreamPathTemplate == upstreamTemplate);
        Assert.True(route is not null, $"Expected route '{upstreamTemplate}' not found in ocelot.json.");
        Assert.Contains(requiredMethod, route!.UpstreamHttpMethod);
    }

    [Fact]
    public void PvgCaseIntakeTriage_RouteFamilyMapsOnlyApprovedTemplates()
    {
        var config = LoadConfiguration();

        var pvgRoutes = config.Routes
            .Where(route => route.UpstreamPathTemplate.StartsWith("/api/pv-case-intake-triage", StringComparison.Ordinal))
            .ToArray();

        var expectedRoutes = new Dictionary<string, (string DownstreamTemplate, string[] Methods)>
        {
            ["/api/pv-case-intake-triage"] = ("/api/v1/pv-case-intake-triage", new[] { "GET", "POST" }),
            ["/api/pv-case-intake-triage/{intakeDraftId}"] = ("/api/v1/pv-case-intake-triage/{intakeDraftId}", new[] { "GET", "PUT" }),
            ["/api/pv-case-intake-triage/{intakeDraftId}/triage"] = ("/api/v1/pv-case-intake-triage/{intakeDraftId}/triage", new[] { "POST" }),
            ["/api/pv-case-intake-triage/{intakeDraftId}/route"] = ("/api/v1/pv-case-intake-triage/{intakeDraftId}/route", new[] { "POST" })
        };

        Assert.Equal(expectedRoutes.Count, pvgRoutes.Length);

        foreach (var route in pvgRoutes)
        {
            Assert.True(
                expectedRoutes.TryGetValue(route.UpstreamPathTemplate, out var expectedRoute),
                $"Unexpected PVG route template: {route.UpstreamPathTemplate}");
            Assert.Equal(expectedRoute.DownstreamTemplate, route.DownstreamPathTemplate);
            Assert.Equal(
                expectedRoute.Methods.OrderBy(method => method, StringComparer.Ordinal),
                route.UpstreamHttpMethod.OrderBy(method => method, StringComparer.Ordinal));
            Assert.Single(route.DownstreamHostAndPorts);
            Assert.Equal("localhost", route.DownstreamHostAndPorts[0].Host);
            Assert.Equal(5011, route.DownstreamHostAndPorts[0].Port);
            Assert.DoesNotContain("PATCH", route.UpstreamHttpMethod);
            Assert.DoesNotContain("DELETE", route.UpstreamHttpMethod);
            Assert.DoesNotContain("OPTIONS", route.UpstreamHttpMethod);
            Assert.DoesNotContain("{everything}", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("{everything}", route.DownstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("delete", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("bulk-delete", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("archive", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("void", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("export", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("meddra", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("ai", route.UpstreamPathTemplate, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void PvgCaseIntakeTriage_ForbiddenRoutesAreAbsent()
    {
        var config = LoadConfiguration();

        var pvgRoutes = config.Routes
            .Where(route => route.UpstreamPathTemplate.StartsWith("/api/pv-case-intake-triage", StringComparison.Ordinal))
            .ToArray();

        var forbiddenMethods = new[] { "PATCH", "DELETE", "OPTIONS" };
        var forbiddenPathSegments = new[] { "{everything}", "export", "archive", "void", "bulk", "bulk-delete", "meddra", "ai" };

        var violations = new List<string>();
        foreach (var route in pvgRoutes)
        {
            foreach (var method in forbiddenMethods)
            {
                if (route.UpstreamHttpMethod.Contains(method))
                {
                    violations.Add($"{route.UpstreamPathTemplate}: forbidden method {method}");
                }
            }

            foreach (var segment in forbiddenPathSegments)
            {
                if (route.UpstreamPathTemplate.Contains(segment, StringComparison.OrdinalIgnoreCase) ||
                    route.DownstreamPathTemplate.Contains(segment, StringComparison.OrdinalIgnoreCase))
                {
                    violations.Add($"{route.UpstreamPathTemplate}: forbidden path segment {segment}");
                }
            }
        }

        Assert.True(violations.Count == 0, "Forbidden PVG Gateway routes:\n" + string.Join("\n", violations));
    }
}
