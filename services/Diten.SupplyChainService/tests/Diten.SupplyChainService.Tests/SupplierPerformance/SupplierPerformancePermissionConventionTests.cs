using System.Net;
using System.Reflection;
using Diten.SupplyChainService.Api.Features.SupplierPerformance;
using Diten.SupplyChainService.Infrastructure.Authorization;
using Diten.SupplyChainService.Infrastructure.Features.SupplierPerformance;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;
using static Diten.SupplyChainService.Tests.SupplierPerformance.SupplierPerformanceHost;
namespace Diten.SupplyChainService.Tests.SupplierPerformance;

/// <summary>
/// MOD-0147 §14 on the house permission pattern (security review, two medium findings): every action of
/// <see cref="SupplierPerformanceController"/> carries its own [HasPermission] with the §14 key, and the context middleware fails
/// closed — an endpoint on the path without [HasPermission] is refused, it never falls through to the action.
/// </summary>
public sealed class SupplierPerformancePermissionConventionTests
{
    // §14 v1 mapping; a new routed action must be added here, so it cannot ship without a reviewed key.
    private static readonly IReadOnlyDictionary<string, string> Section14 = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [nameof(SupplierPerformanceController.ListEvaluations)] = SupplierPerformancePermissions.Read,
        [nameof(SupplierPerformanceController.CreateEvaluation)] = SupplierPerformancePermissions.Evaluate,
        [nameof(SupplierPerformanceController.GetEvaluation)] = SupplierPerformancePermissions.Read,
        [nameof(SupplierPerformanceController.SubmitEvaluation)] = SupplierPerformancePermissions.Publish,
        [nameof(SupplierPerformanceController.ListScorecards)] = SupplierPerformancePermissions.Read,
        [nameof(SupplierPerformanceController.GetScorecard)] = SupplierPerformancePermissions.Read,
    };

    [Fact]
    public void EveryAction_ShouldCarryHasPermissionWithItsSection14Key()
    {
        var actions = typeof(SupplierPerformanceController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes<HttpMethodAttribute>(inherit: true).Any()).ToArray();
        Assert.Equal(Section14.Keys.Order(StringComparer.Ordinal), actions.Select(a => a.Name).Order(StringComparer.Ordinal));
        var wrong = actions
            .Select(a => (a.Name, Keys: a.GetCustomAttributes<HasPermissionAttribute>(inherit: false).SelectMany(p => p.Permissions).ToArray()))
            .Where(a => a.Keys.Length != 1 || a.Keys[0] != Section14[a.Name])
            .Select(a => $"{a.Name}: [{string.Join(", ", a.Keys)}], §14 expects {Section14[a.Name]}")
            .ToArray();
        Assert.True(wrong.Length == 0, "Actions without their own [HasPermission] §14 key:\n" + string.Join("\n", wrong));
        // The class-level attribute must not stand in for the per-action key.
        Assert.Empty(typeof(SupplierPerformanceController).GetCustomAttributes<HasPermissionAttribute>(inherit: true));
    }

    [Fact]
    public async Task Gate_WhenTheEndpointHasNoPermission_ShouldRefuseInsteadOfFallingThrough()
    {
        await using var h = new SupplierPerformanceHost();
        string[] all = [Read, Evaluate, Publish];

        // The framework's 405 endpoint carries no [HasPermission]: 401 without a token, 403 with every key — never reached past the gate.
        var anonymous = await h.Send(HttpMethod.Delete, Base + "/evaluations", edit: r => r.Headers.Remove("Authorization"));
        Assert.Equal((HttpStatusCode.Unauthorized, "UNAUTHENTICATED"), (anonymous.Status, anonymous.Code));
        var refused = await h.Send(HttpMethod.Delete, Base + "/evaluations", permissions: all);
        Assert.Equal((HttpStatusCode.Forbidden, "FORBIDDEN"), (refused.Status, refused.Code));
        Assert.Equal(h.Correlation, refused.Header("X-Correlation-Id"));
        // No route matched: the gate answers the contract's 404, not an empty framework body.
        var unknown = await h.Send(HttpMethod.Get, Base + "/not-an-operation", permissions: all);
        Assert.Equal((HttpStatusCode.NotFound, "NOT_FOUND"), (unknown.Status, unknown.Code));
        Assert.Empty(h.LegalEntities.Calls);
        Assert.Empty(h.Procurement.Calls);
    }
}
