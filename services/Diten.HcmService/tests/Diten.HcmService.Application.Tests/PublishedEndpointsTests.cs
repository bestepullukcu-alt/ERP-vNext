using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-9 — what the running service publishes: every endpoint asks for a permission, and the removed ones are gone.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class PublishedEndpointsTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private static readonly string[] AllPermissions =
    [
        HcmDrafts.DraftPermission, HcmDrafts.WidePermission, HcmDrafts.SubmitPermission, "mod0251.employee.search", "mod0251.employee.view",
        "mod0251.employee.view_status_history"
    ];

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, "hcm_published_endpoints");

    [Fact]
    public async Task Every_endpoint_asks_for_a_permission_except_the_two_health_checks()
    {
        using var client = _service.CreateClient();
        var endpoints = _service.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints).OfType<RouteEndpoint>().Distinct().ToArray();

        var open = endpoints.Where(endpoint => !endpoint.Metadata.OfType<IAuthorizeData>().Any(data => !string.IsNullOrEmpty(data.Policy)));
        Assert.Equal(["/health", "/health/central-audit"], open.Select(Route).Order(StringComparer.Ordinal));

        var guarded = endpoints.Except(open).ToArray();
        Assert.Equal(
            [
                "GET /api/v1/hcm/employees",
                "GET /api/v1/hcm/employees/drafts/{draftSessionId:guid}",
                "GET /api/v1/hcm/employees/drafts/{draftSessionId:guid}/check",
                "GET /api/v1/hcm/employees/drafts/{draftSessionId:guid}/history",
                "GET /api/v1/hcm/employees/drafts/{draftSessionId:guid}/options",
                "GET /api/v1/hcm/employees/drafts/{draftSessionId:guid}/summary",
                "GET /api/v1/hcm/employees/{employeeId:guid}",
                "GET /api/v1/hcm/employees/{employeeId:guid}/history",
                "PATCH /api/v1/hcm/employees/drafts/{draftSessionId:guid}",
                "POST /api/v1/hcm/employees/drafts",
                "POST /api/v1/hcm/employees/drafts/{draftSessionId:guid}/cancel",
                "POST /api/v1/hcm/employees/drafts/{draftSessionId:guid}/cancel-any",
                "POST /api/v1/hcm/employees/drafts/{draftSessionId:guid}/similar-person-decision",
                "POST /api/v1/hcm/employees/drafts/{draftSessionId:guid}/submit"
            ],
            guarded.Select(endpoint => $"{endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single()} {Route(endpoint)}").Order(StringComparer.Ordinal));

        // Asked for real: without the permission every one of them refuses.
        var nobody = _service.Caller(Guid.NewGuid());
        foreach (var endpoint in guarded)
        {
            var method = new HttpMethod(endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single());
            var path = Route(endpoint).Replace("{draftSessionId:guid}", Guid.NewGuid().ToString("D"), StringComparison.Ordinal)
                .Replace("{employeeId:guid}", Guid.NewGuid().ToString("D"), StringComparison.Ordinal);
            Assert.Equal(HttpStatusCode.Forbidden, (await nobody.SendAsync(method, path, method == HttpMethod.Get ? null : "{}")).Status);
        }
    }

    [Fact]
    public async Task The_removed_endpoints_are_not_served()
    {
        var caller = _service.Caller(Guid.NewGuid(), null, AllPermissions);
        var (id, _) = await caller.OpenAsync();

        foreach (var (method, path) in new[]
                 {
                     (HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/validate-references"),
                     (HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/review"),
                     (HttpMethod.Post, "/api/v1/hcm/employees/smoke-fixtures/minimal"),
                     (HttpMethod.Delete, "/api/v1/hcm/employees/smoke-fixtures/minimal")
                 })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await caller.SendAsync(method, path, "{}")).Status);
        }
    }

    /// <summary>
    /// This address has the shape of the draft address, which takes no POST, so the framework answers 405 before it looks at the
    /// id. The 405 is that other endpoint's: it names its methods, any other word gets the same, and with its methods it is 404.
    /// </summary>
    [Fact]
    public async Task The_405_of_workflow_decisions_comes_from_the_draft_address_only()
    {
        var caller = _service.Caller(Guid.NewGuid(), null, AllPermissions);
        var endpoints = _service.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints).OfType<RouteEndpoint>().Distinct().ToArray();

        Assert.DoesNotContain(endpoints, endpoint => Route(endpoint).Contains("workflow-decisions", StringComparison.OrdinalIgnoreCase));
        var ofTheDraft = endpoints.Where(endpoint => Route(endpoint) == $"{HcmDrafts.Path}/{{draftSessionId:guid}}")
            .SelectMany(endpoint => endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["GET", "PATCH"], ofTheDraft);

        foreach (var word in new[] { "workflow-decisions", "no-such-word" })
        {
            var refused = await caller.SendAsync(HttpMethod.Post, $"{HcmDrafts.Path}/{word}", "{}");
            Assert.Equal(HttpStatusCode.MethodNotAllowed, refused.Status);
            Assert.Equal(ofTheDraft, refused.Allow);
            Assert.Equal(HttpStatusCode.NotFound, (await caller.GetAsync($"{HcmDrafts.Path}/{word}")).Status);
            Assert.Equal(HttpStatusCode.NotFound, (await caller.SendAsync(HttpMethod.Patch, $"{HcmDrafts.Path}/{word}", "{}")).Status);
        }
    }

    [Fact]
    public async Task The_described_partial_change_has_plain_values()
    {
        using var client = _service.CreateClient();
        using var document = JsonDocument.Parse(await client.GetStringAsync(new Uri("/swagger/v1/swagger.json", UriKind.Relative)));

        var fields = document.RootElement.GetProperty("components").GetProperty("schemas").GetProperty("EmployeeDraftPatchRequest").GetProperty("properties");
        foreach (var field in fields.EnumerateObject())
        {
            Assert.Equal("string", field.Value.GetProperty("type").GetString());
        }
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private static string Route(RouteEndpoint endpoint) => "/" + endpoint.RoutePattern.RawText!.TrimStart('/');
}
