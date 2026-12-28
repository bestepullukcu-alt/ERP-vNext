using System.Reflection;
using System.Security.Claims;
using Diten.CrmService.Api.Controllers.CRM;
using Diten.CrmService.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.CrmService.Application.Tests.VisitPlanning;

/// <summary>
/// WP-VW-W3-FIX-2 (Acceptance 5) — the "product content" read on the PRODUCTION controller: one GET route under the
/// existing <c>/api/crm/visit-plan/{everything}</c> gateway route, the single key <c>crm.visit-plan.read</c>, evaluated by
/// the production permission policy (a caller without the key is 403, an anonymous one 401).
/// </summary>
public sealed class VwW3Fix2ProductContentEndpointTests
{
    private const string Template = "api/crm/visit-plan/product-content";
    private const string ReadKey = "crm.visit-plan.read";

    [Fact]
    public void The_route_is_one_GET_under_the_visit_plan_prefix_with_the_read_key()
    {
        var action = Action();
        Assert.Equal(new[] { "GET" }, action.GetCustomAttributes<HttpMethodAttribute>().SelectMany(h => h.HttpMethods));
        Assert.Equal(new[] { ReadKey }, action.GetCustomAttributes<HasPermissionAttribute>().Select(p => p.Permission));
        Assert.StartsWith("api/crm/visit-plan/", Template, StringComparison.Ordinal); // covered by the existing gateway route
        Assert.Contains(action.GetParameters(), p => p.Name == "productIds" && p.GetCustomAttribute<FromQueryAttribute>() is not null);
    }

    [Fact]
    public async Task Without_the_read_key_it_is_403_and_with_it_the_policy_passes()
    {
        Assert.True((await Evaluate(User("crm.visit-plan.generate", "crm.planned-visit.read"))).Forbidden);
        Assert.True((await Evaluate(new ClaimsPrincipal(new ClaimsIdentity()))).Challenged);
        Assert.True((await Evaluate(User(ReadKey))).Succeeded);
    }

    private static MethodInfo Action()
        => typeof(VisitPlanningController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Single(m => m.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.Template == Template));

    private static ClaimsPrincipal User(params string[] permissions)
        => new(new ClaimsIdentity(
            permissions.Select(p => new Claim("permission", p)).Append(new Claim("sub", "rep-1")), "Bearer"));

    private static async Task<PolicyAuthorizationResult> Evaluate(ClaimsPrincipal user)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddSingleton<IPolicyEvaluator, PolicyEvaluator>();
        await using var provider = services.BuildServiceProvider();

        // class-level [Authorize] + the action's [HasPermission], combined as the endpoint combines them
        var authorizeData = typeof(VisitPlanningController).GetCustomAttributes<AuthorizeAttribute>()
            .Concat(Action().GetCustomAttributes<AuthorizeAttribute>())
            .Cast<IAuthorizeData>();
        var policy = await AuthorizationPolicy.CombineAsync(
            provider.GetRequiredService<IAuthorizationPolicyProvider>(), authorizeData);

        var httpContext = new DefaultHttpContext { User = user, RequestServices = provider };
        var authenticate = user.Identity?.IsAuthenticated == true
            ? AuthenticateResult.Success(new AuthenticationTicket(user, "Bearer"))
            : AuthenticateResult.NoResult();

        return await provider.GetRequiredService<IPolicyEvaluator>()
            .AuthorizeAsync(policy!, authenticate, httpContext, resource: null);
    }
}
