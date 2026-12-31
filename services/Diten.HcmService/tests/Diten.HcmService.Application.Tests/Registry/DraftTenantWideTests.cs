using System.Net;
using System.Security.Claims;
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

    /// <summary>Every permission of the module and an e-mail; the callers of the two tenants differ in the tenant only.</summary>
    private static HcmCaller AllowedEverything(RegistryWorld world, Guid tenantId)
    {
        var claims = new List<Claim>
        {
            new("sub", world.User.ToString("D")),
            new("tenant_id", tenantId.ToString("D")),
            new("email", "islem.sahibi@example.test")
        };
        claims.AddRange(AllButWide.Append(Wide).Select(permission => new Claim("permission", permission)));
        return new HcmCaller(world.Service.CreateClient(), HcmTestToken.Create(world.Service.SigningKey, claims));
    }

    /// <summary>
    /// The addresses that name one record, apart from the three that are measured elsewhere. Submitting is not open yet: it
    /// answers every caller with the same refusal and reads no record, so it has no "not found" to give.
    /// </summary>
    [Theory]
    [InlineData("GET", "{employee}/history", HttpStatusCode.NotFound)]
    [InlineData("GET", "drafts/{draft}/options", HttpStatusCode.NotFound)]
    [InlineData("GET", "drafts/{draft}/check", HttpStatusCode.NotFound)]
    [InlineData("POST", "drafts/{draft}/similar-person-decision", HttpStatusCode.NotFound)]
    [InlineData("POST", "drafts/{draft}/cancel", HttpStatusCode.NotFound)]
    [InlineData("POST", "drafts/{draft}/cancel-any", HttpStatusCode.NotFound)]
    // When DL-4 opens submitting, this address reads the record and the expectation becomes 404 like the others.
    [InlineData("POST", "drafts/{draft}/submit", HttpStatusCode.Conflict)]
    [InlineData("GET", "drafts/{draft}/summary", HttpStatusCode.NotFound)]
    [InlineData("GET", "drafts/{draft}/history", HttpStatusCode.NotFound)]
    public async Task Another_tenant_is_answered_as_if_the_record_did_not_exist(string verb, string address, HttpStatusCode expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_other_tenant");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "Bir");
        var draft = await world.AddDraftAsync("Yapay", "Taslak");
        var before = await world.RawAsync(HcmCollections.DraftSessions, draft.Id);
        var employeeBefore = await world.RawAsync(HcmCollections.Employees, employee.Id);
        var rows = await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant);
        var method = new HttpMethod(verb);
        object? body = address.Split('/')[^1] switch
        {
            "similar-person-decision" => new { idempotencyKey = "other", decision = "DifferentPerson", seenCandidateKeys = Array.Empty<Guid>() },
            "cancel" or "cancel-any" => new { idempotencyKey = "other", reason = "Yanlış kişi için açıldı" },
            "submit" => new { idempotencyKey = "other", eTag = draft.ETag },
            _ => null
        };
        string PathTo(Guid employeeId, Guid draftId) => $"{Employees}/" + address
            .Replace("{employee}", employeeId.ToString("D"), StringComparison.Ordinal)
            .Replace("{draft}", draftId.ToString("D"), StringComparison.Ordinal);
        var other = Guid.NewGuid();
        var stranger = AllowedEverything(world, other);

        var answered = await stranger.SendAsync(method, PathTo(employee.Id, draft.Id), body, draft.ETag);
        var unknown = await stranger.SendAsync(method, PathTo(Guid.NewGuid(), Guid.NewGuid()), body, draft.ETag);

        Assert.True(answered.Status == expected, $"{answered.Status}: {answered.Body}");
        Assert.Equal((unknown.Status, unknown.Body), (answered.Status, answered.Body));
        Assert.Equal(before, await world.RawAsync(HcmCollections.DraftSessions, draft.Id));
        Assert.Equal(employeeBefore, await world.RawAsync(HcmCollections.Employees, employee.Id));
        Assert.Equal(rows, await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant));
        Assert.Equal(0, await world.Db.CountAsync(HcmCollections.ChangeHistory, other));
        Assert.Empty(world.Upstream.Requests);
        Assert.Empty(world.Directory.Tokens);
        Assert.Empty(world.Directory.Searches);

        // The same request in the tenant of the record finds it.
        var own = await AllowedEverything(world, world.Tenant).SendAsync(method, PathTo(employee.Id, draft.Id), body, draft.ETag);
        Assert.True(own.Status != HttpStatusCode.NotFound, $"{own.Status}: {own.Body}");
    }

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
