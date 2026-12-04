using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Api.Controllers;
using Diten.AuthService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-5 — authorization over HTTP. Without <c>auth.supplier-bindings.manage</c> the three commands are
/// 403 and write nothing; without <c>auth.supplier-bindings.read</c> the four queries are 403; a token that is not a
/// tenant user's (<c>supplier_user</c>, a platform administrator) is 403 on all seven even when it carries both keys;
/// no token is 401.
/// Sabotage: remove a <c>[HasPermission]</c> attribute from the controller → that action's case goes red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierBindingPermissionHttpTests(SupplierBindingTestHost host)
{
    private static readonly Guid AnyId = Guid.NewGuid();

    private static readonly (string Name, HttpMethod Method, string Path, object? Body)[] Commands =
    [
        ("create", HttpMethod.Post, "api/users/supplier-bindings",
            new { email = "nobody@supplier.test", firstName = "No", lastName = "Body", legalEntityId = Guid.NewGuid(), supplierCode = "SUP-30000001" }),
        ("revoke", HttpMethod.Post, $"api/users/supplier-bindings/{AnyId}/revoke", new { expectedRevision = 1, reason = "no permission" }),
        ("correct-code", HttpMethod.Post, $"api/users/supplier-bindings/{AnyId}/correct-code",
            new { expectedRevision = 1, supplierCode = "SUP-30000002", reason = "no permission" })
    ];

    private static readonly (string Name, HttpMethod Method, string Path, object? Body)[] Queries =
    [
        ("list", HttpMethod.Get, "api/users/supplier-bindings", null),
        ("single", HttpMethod.Get, $"api/users/supplier-bindings/{AnyId}", null),
        ("history", HttpMethod.Get, $"api/users/supplier-bindings/{AnyId}/history", null),
        ("drift", HttpMethod.Get, "api/users/supplier-bindings/drift", null)
    ];

    [Fact]
    public async Task Without_the_manage_key_the_three_commands_are_403_and_nothing_is_written()
    {
        var tenantId = Guid.NewGuid();
        var (_, readOnly) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Read); // read is not manage
        using var client = host.Client(readOnly, tenantId);

        foreach (var command in Commands)
        {
            var response = await SendAsync(client, command);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{command.Name} answered {(int)response.StatusCode}");
        }

        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(1, await host.AccountCountAsync(tenantId));
        Assert.Empty(await host.AuditRowsOfAsync(tenantId));
    }

    [Fact]
    public async Task Without_the_read_key_the_four_queries_are_403()
    {
        var tenantId = Guid.NewGuid();
        var (_, manageOnly) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage); // manage is not read
        using var client = host.Client(manageOnly, tenantId);

        foreach (var query in Queries)
        {
            var response = await SendAsync(client, query);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{query.Name} answered {(int)response.StatusCode}");
        }
    }

    [Fact]
    public async Task With_each_key_its_own_endpoints_answer()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read);
        using var client = host.Client(token, tenantId);

        // The route resolves (a literal "supplier-bindings" under api/users does not collide with {id:guid} routes).
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("api/users/supplier-bindings")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("api/users/supplier-bindings/drift")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/users/supplier-bindings/{AnyId}")).StatusCode);
    }

    [Theory]
    [InlineData("supplier_user")]
    [InlineData("platform_admin")]
    public async Task A_token_that_is_not_a_tenant_users_is_403_on_all_seven_even_with_both_keys(string actorType)
    {
        var tenantId = Guid.NewGuid();
        var token = host.TokenOfActorType(tenantId, actorType, SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read);
        using var client = host.Client(token, tenantId);

        foreach (var request in Commands.Concat(Queries))
        {
            var response = await SendAsync(client, request);
            Assert.True(response.StatusCode == HttpStatusCode.Forbidden, $"{request.Name} answered {(int)response.StatusCode} to a {actorType} token");
        }

        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(0, await host.AccountCountAsync(tenantId));
    }

    [Fact]
    public async Task Without_a_token_all_seven_are_401()
    {
        using var client = host.Client(null, Guid.NewGuid());

        foreach (var request in Commands.Concat(Queries))
        {
            var response = await SendAsync(client, request);
            Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, $"{request.Name} answered {(int)response.StatusCode} without a token");
        }
    }

    [Fact]
    public void Every_action_of_the_controller_carries_Authorize_and_its_permission_key()
    {
        // The seven actions and the key each one names — read from the production controller, so a new action without
        // a key (or a key moved to the wrong side) is red here as well as in the HTTP cases above.
        Assert.NotNull(typeof(SupplierActorBindingsController).GetCustomAttribute<AuthorizeAttribute>());

        var actions = typeof(SupplierActorBindingsController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any())
            .ToDictionary(
                method => method.Name,
                method => (
                    Verb: method.GetCustomAttributes<HttpMethodAttribute>().Single().HttpMethods.Single(),
                    Policy: method.GetCustomAttribute<HasPermissionAttribute>()?.Policy));

        Assert.Equal(7, actions.Count);
        foreach (var (name, action) in actions)
        {
            var expected = action.Verb == "GET" ? SupplierActorBindingsController.ReadPermission : SupplierActorBindingsController.ManagePermission;
            Assert.True(action.Policy == "Permission:" + expected, $"{name} ({action.Verb}) must require {expected}; it carries '{action.Policy}'");
        }

        Assert.Equal("auth.supplier-bindings.manage", SupplierActorBindingsController.ManagePermission);
        Assert.Equal("auth.supplier-bindings.read", SupplierActorBindingsController.ReadPermission);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, (string Name, HttpMethod Method, string Path, object? Body) request) =>
        request.Method == HttpMethod.Get ? client.GetAsync(request.Path) : client.PostAsJsonAsync(request.Path, request.Body);
}
