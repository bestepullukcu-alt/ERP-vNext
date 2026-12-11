using System.Net;
using System.Reflection;
using System.Text.Json;
using Diten.PlanningService.Api.Features.DemandPlanning;
using Diten.PlanningService.Application.Features.DemandPlanning;
using Diten.PlanningService.Infrastructure.Features.DemandPlanning;
using Diten.PlanningService.Persistence.Features.DemandPlanning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.PlanningService.Cycles.Tests;

// MOD-0188 DL-3 in-process HTTP evidence (QQ-4, CCC-28 (a)). The Gateway 5000 leg
// is a live-tour item; this host serves the same controllers and policies.
public sealed partial class PublishedRevisionMongoIntegrationTests
{
    // AC-D31: HTTP defaults 200 / 100 and limits 500 / 200; S-3.
    [ManualDraftMongoFact]
    public async Task V2ReadHttp_RowAndAuditPageDefaultsAndLimits()
    {
        var (drafts, published, context) = Open();
        var creator = Guid.NewGuid(); var reviewer = Guid.NewGuid();
        var draft = WarehouseDraft(Guid.NewGuid(), Guid.NewGuid(), creator,
            ["WH-1", "WH-2", "WH-3", "WH-4", "WH-5"]);
        await Approve(drafts, draft, creator, reviewer);
        Assert.Equal(PublishOutcome.Published,
            (await Publish(published, draft, reviewer)).Outcome);
        var actor = Guid.NewGuid();
        var path = $"/api/v2/demand/revisions/{draft.Id:D}";
        await using (var host = await ReadHttpHost.StartAsync(draft))
        {
            using (var request = host.Request(path + "/rows", draft.TenantId,
                draft.LegalEntityId, actor))
            using (var response = await host.Client.SendAsync(request))
            {
                var data = await SuccessData(response);
                Assert.Equal(200, data.GetProperty("returnedRowCount").GetInt32());
                Assert.Equal(260, data.GetProperty("expectedRowCount").GetInt32());
                Assert.False(string.IsNullOrEmpty(data.GetProperty("nextCursor").GetString()));
            }
            using (var request = host.Request(path + "/rows?pageSize=500", draft.TenantId,
                draft.LegalEntityId, actor))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(260, (await SuccessData(response))
                    .GetProperty("returnedRowCount").GetInt32());
            using (var request = host.Request(path + "/rows?pageSize=501", draft.TenantId,
                draft.LegalEntityId, actor))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        Assert.Equal(InvalidationOutcome.Invalidated, (await Invalidate(Invalidator(draft,
            drafts, published, context), draft)).Outcome);
        await using (var host = await ReadHttpHost.StartAsync(draft))
        {
            string[] audit = ["demand.audit.read"];
            using (var request = host.Request(path + "/audit-rows", draft.TenantId,
                draft.LegalEntityId, actor, audit))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(100, (await SuccessData(response)).GetProperty("page")
                    .GetProperty("returnedRowCount").GetInt32());
            using (var request = host.Request(path + "/audit-rows?pageSize=200",
                draft.TenantId, draft.LegalEntityId, actor, audit))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(200, (await SuccessData(response)).GetProperty("page")
                    .GetProperty("returnedRowCount").GetInt32());
            using (var request = host.Request(path + "/audit-rows?pageSize=201",
                draft.TenantId, draft.LegalEntityId, actor, audit))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
    }

    // AC-D38 (D-4): third consumer MOD-0190 S&OP with its own user token; AC-D30
    // (no Superseded content over HTTP with runId or any parameter); S-2, S-11.
    [ManualDraftMongoFact]
    public async Task V2ReadHttp_ThirdConsumerSop_PublishedOnlyAndNoSupersededContent()
    {
        var (draft, drafts, published, context) = await PublishedFixture(secondSeries: false);
        var planner = Guid.NewGuid();
        var path = $"/api/v2/demand/revisions/{draft.Id:D}";
        var current = "/api/v2/demand/revisions/current?planningPeriodKey=" +
            draft.PlanningPeriodKey;
        string[] viewerOnly = ["sop.plans.read"];
        await using (var host = await ReadHttpHost.StartAsync(draft,
            currentAuthority: new PeriodAuthority([draft])))
        {
            using (var request = host.Request(current, draft.TenantId, draft.LegalEntityId, planner))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal(draft.Id.ToString("D"), (await SuccessData(response))
                    .GetProperty("revisionId").GetString());
            using (var request = host.Request(path + "/status", draft.TenantId,
                draft.LegalEntityId, planner))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal("Published", (await SuccessData(response))
                    .GetProperty("state").GetString());
            using (var request = host.Request(path + "/manifest", draft.TenantId,
                draft.LegalEntityId, planner))
            using (var response = await host.Client.SendAsync(request))
                Assert.Equal("Published", (await SuccessData(response))
                    .GetProperty("state").GetString());

            // Viewer-only user (no demand.plans.consume): nothing from the producer.
            foreach (var target in new[] { current, path + "/status", path + "/manifest",
                         path + "/rows" })
            {
                using var request = host.Request(target, draft.TenantId,
                    draft.LegalEntityId, planner, viewerOnly);
                using var response = await host.Client.SendAsync(request);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            }
            // Out of scope company: empty 404.
            foreach (var target in new[] { current, path + "/status", path + "/manifest" })
            {
                using var request = host.Request(target, draft.TenantId, Guid.NewGuid(), planner);
                using var response = await host.Client.SendAsync(request);
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
                Assert.DoesNotContain(draft.Id.ToString("D"),
                    await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
            }
            // Review r4 F-1 measurement: without X-Legal-Entity-Id no content is given
        // (measured today: current 400, status / manifest empty 404; body carries no revision).
            foreach (var (target, expected) in new[] { (current, HttpStatusCode.BadRequest),
                         (path + "/status", HttpStatusCode.NotFound),
                         (path + "/manifest", HttpStatusCode.NotFound) })
            {
                using var request = host.Request(target, draft.TenantId,
                    draft.LegalEntityId, planner);
                request.Headers.Remove("X-Legal-Entity-Id");
                using var response = await host.Client.SendAsync(request);
                Assert.Equal(expected, response.StatusCode);
                Assert.DoesNotContain(draft.Id.ToString("D"),
                    await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
            }
        }

        var replacement = Draft(draft.TenantId, draft.LegalEntityId, Guid.NewGuid(), FirstWeek);
        await Approve(drafts, replacement, replacement.CreatedBy, Guid.NewGuid());
        Assert.Equal(PublishOutcome.Published,
            (await Publish(published, replacement, Guid.NewGuid())).Outcome);
        var runId = Guid.NewGuid().ToString("D");
        await using (var host = await ReadHttpHost.StartAsync(draft))
        {
            using (var request = host.Request(path + "/status", draft.TenantId,
                draft.LegalEntityId, planner))
            using (var response = await host.Client.SendAsync(request))
            {
                var status = await SuccessData(response);
                Assert.Equal("Superseded", status.GetProperty("state").GetString());
                Assert.False(status.TryGetProperty("items", out _));
                Assert.False(status.TryGetProperty("rows", out _));
            }
            foreach (var target in new[] { path + "/manifest", path + "/rows",
                         path + "/manifest?runId=" + runId, path + "/rows?runId=" + runId,
                         path + "/rows?runId=" + runId + "&pageSize=10",
                         path + "/rows?boundRunId=" + runId + "&state=Superseded" })
            {
                using var request = host.Request(target, draft.TenantId,
                    draft.LegalEntityId, planner);
                using var response = await host.Client.SendAsync(request);
                Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
                Assert.DoesNotContain("weekNumber", await response.Content.ReadAsStringAsync(),
                    StringComparison.Ordinal);
            }
        }

        Assert.Equal(InvalidationOutcome.Invalidated, (await Invalidate(Invalidator(replacement,
            drafts, published, context), replacement)).Outcome);
        var replacementPath = $"/api/v2/demand/revisions/{replacement.Id:D}";
        await using (var host = await ReadHttpHost.StartAsync(replacement))
        {
            using (var request = host.Request(replacementPath + "/status",
                replacement.TenantId, replacement.LegalEntityId, planner))
            using (var response = await host.Client.SendAsync(request))
            {
                var status = await SuccessData(response);
                Assert.Equal("Invalidated", status.GetProperty("state").GetString());
                Assert.False(status.TryGetProperty("items", out _));
            }
            foreach (var target in new[] { replacementPath + "/manifest",
                         replacementPath + "/rows", replacementPath + "/rows?runId=" + runId })
            {
                using var request = host.Request(target, replacement.TenantId,
                    replacement.LegalEntityId, planner);
                using var response = await host.Client.SendAsync(request);
                Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
                Assert.DoesNotContain("weekNumber", await response.Content.ReadAsStringAsync(),
                    StringComparison.Ordinal);
            }
        }
    }

    // AC-D30 / AC-D36: no bound-run HTTP endpoint, no runId parameter, every Demand v2
    // action requires a user permission, nothing anonymous (no service-token surface);
    // the seam is registered fail-closed (CCC-26); S-11.
    [Fact]
    public void DemandV2Http_HasNoBoundRunEndpointAndEveryActionNeedsUserPermission()
    {
        var controllers = typeof(RevisionReadController).Assembly.GetTypes()
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(type => (Type: type, Route: type.GetCustomAttribute<RouteAttribute>()?.Template))
            .Where(x => x.Route?.StartsWith("api/v2/demand", StringComparison.OrdinalIgnoreCase) == true)
            .ToArray();
        Assert.NotEmpty(controllers);
        var endpoints = new List<string>();
        foreach (var (type, route) in controllers)
        {
            Assert.Null(type.GetCustomAttribute<AllowAnonymousAttribute>());
            var classPermissions = type.GetCustomAttributes<HasPermissionAttribute>().ToArray();
            foreach (var action in type.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                         BindingFlags.DeclaredOnly))
            {
                var verbs = action.GetCustomAttributes<HttpMethodAttribute>().ToArray();
                if (verbs.Length == 0) continue;
                Assert.Null(action.GetCustomAttribute<AllowAnonymousAttribute>());
                var permissions = action.GetCustomAttributes<HasPermissionAttribute>()
                    .Concat(classPermissions).ToArray();
                Assert.True(permissions.Length > 0, $"{type.Name}.{action.Name} has no [HasPermission].");
                Assert.All(permissions, permission =>
                    Assert.StartsWith("demand.", permission.Policy, StringComparison.Ordinal));
                Assert.DoesNotContain(action.GetParameters(), parameter =>
                    parameter.Name!.Contains("run", StringComparison.OrdinalIgnoreCase) &&
                    !parameter.Name.Contains("forecast", StringComparison.OrdinalIgnoreCase));
                foreach (var verb in verbs)
                    endpoints.AddRange(verb.HttpMethods.Select(method =>
                        $"{method} {route}/{verb.Template}".TrimEnd('/')));
            }
        }
        Assert.DoesNotContain(endpoints, endpoint =>
            endpoint.Contains("bound", StringComparison.OrdinalIgnoreCase) ||
            endpoint.Contains("binding", StringComparison.OrdinalIgnoreCase) ||
            endpoint.Contains("/runs", StringComparison.OrdinalIgnoreCase));
        // The read surface is pinned: DL-3 adds no HTTP endpoint.
        string[] reads =
        [
            "GET api/v2/demand/revisions/current",
            "GET api/v2/demand/revisions/{revisionId:guid}/status",
            "GET api/v2/demand/revisions/{revisionId:guid}/manifest",
            "GET api/v2/demand/revisions/{revisionId:guid}/rows",
            "GET api/v2/demand/revisions/{revisionId:guid}/audit-snapshot",
            "GET api/v2/demand/revisions/{revisionId:guid}/audit-rows"
        ];
        var readEndpoints = typeof(RevisionReadController).GetMethods()
            .SelectMany(action => action.GetCustomAttributes<HttpMethodAttribute>()
                .SelectMany(verb => verb.HttpMethods.Select(method =>
                    $"{method} api/v2/demand/revisions/{verb.Template}"))).ToArray();
        Assert.Equal(reads.Order(StringComparer.Ordinal), readEndpoints.Order(StringComparer.Ordinal));
        Assert.Equal(27, endpoints.Count);

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["JwtSettings:Secret"] = new string('k', 64),
                ["JwtSettings:Issuer"] = "mod0188-dl3-issuer",
                ["JwtSettings:Audience"] = "mod0188-dl3-audience"
            }).Build();
        var services = new ServiceCollection();
        services.AddDemandPlanningFeature(configuration);
        Assert.Equal(typeof(UnconfiguredBoundRunBindingReader), Assert.Single(services,
            x => x.ServiceType == typeof(IBoundRunBindingReader)).ImplementationType);
        Assert.Equal(typeof(BoundRunDemandReader), Assert.Single(services,
            x => x.ServiceType == typeof(IInternalBoundRunDemandReader)).ImplementationType);
    }
}
