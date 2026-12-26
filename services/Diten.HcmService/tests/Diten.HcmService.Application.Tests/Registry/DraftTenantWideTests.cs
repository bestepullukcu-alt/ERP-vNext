using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-67 and AC-69 — the draft addresses ask for tenant-wide access like every other one.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftTenantWideTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] AllButWide =
    [
        Search, View, Sensitive, History, HcmDrafts.DraftPermission, HcmDrafts.SubmitPermission, "mod0251.employee.cancel-any-draft"
    ];

    [Fact]
    public async Task Opening_a_draft_without_tenant_wide_access_is_forbidden_and_writes_nothing()
    {
        await using var world = new RegistryWorld(mongo, "hcm_wide_open");

        var refused = await world.Caller(AllButWide).SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "open" });
        Assert.Equal(HttpStatusCode.Forbidden, refused.Status);

        Assert.Equal(0, await world.Db.CountAsync(HcmCollections.DraftSessions, world.Tenant));
        Assert.Equal(0, await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant));
        Assert.Empty(await world.Db.AuditRowsAsync(world.Tenant));

        var allowed = await world.Caller([.. AllButWide, Wide]).SendAsync(HttpMethod.Post, HcmDrafts.Path, new { idempotencyKey = "open" });
        Assert.Equal(HttpStatusCode.Created, allowed.Status);
    }

    [Fact]
    public async Task Every_user_address_says_there_is_nothing_to_a_caller_without_tenant_wide_access()
    {
        await using var world = new RegistryWorld(mongo, "hcm_wide_scan");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir");
        var draft = await world.AddDraftAsync("Yapay", "Taslak");
        var before = await world.RawAsync(HcmCollections.DraftSessions, draft.Id);
        _ = world.Service.CreateClient();

        var endpoints = world.Service.Services.GetServices<EndpointDataSource>()
            .SelectMany(source => source.Endpoints).OfType<RouteEndpoint>().Distinct()
            .Where(endpoint => endpoint.Metadata.OfType<IAuthorizeData>().Any(data => !string.IsNullOrEmpty(data.Policy)))
            .ToArray();
        Assert.NotEmpty(endpoints);

        var narrow = world.Caller(AllButWide);
        var asked = 0;
        foreach (var endpoint in endpoints)
        {
            var method = new HttpMethod(endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods.Single());
            var route = "/" + endpoint.RoutePattern.RawText!.TrimStart('/');
            var path = route.Replace("{draftSessionId:guid}", draft.Id.ToString("D"), StringComparison.Ordinal)
                .Replace("{employeeId:guid}", employee.Id.ToString("D"), StringComparison.Ordinal);
            var answer = await narrow.SendAsync(method, path, method == HttpMethod.Get ? null : new { idempotencyKey = "scan", eTag = draft.ETag }, draft.ETag);

            if (path == Employees)
            {
                // The list says that there is nothing.
                Assert.Equal(HttpStatusCode.OK, answer.Status);
                Assert.Equal(0, answer.Data.GetProperty("total").GetInt64());
            }
            else if (method == HttpMethod.Post && path == HcmDrafts.Path)
            {
                Assert.Equal(HttpStatusCode.Forbidden, answer.Status);
            }
            else
            {
                Assert.True(answer.Status == HttpStatusCode.NotFound, $"{method} {path}: {answer.Status} {answer.Body}");
            }

            asked++;
        }

        Assert.True(asked >= 9, $"Only {asked} addresses were asked.");
        Assert.Equal(before, await world.RawAsync(HcmCollections.DraftSessions, draft.Id));
        Assert.Equal(1, await world.Db.CountAsync(HcmCollections.DraftSessions, world.Tenant));
        Assert.Empty(world.Upstream.Requests);
    }
}
