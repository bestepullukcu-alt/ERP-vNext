using Microsoft.AspNetCore.Authorization;

namespace Diten.SafetyStockService.Infrastructure.Authorization;

/// <summary>
/// Grants a <see cref="PermissionRequirement"/> only when the token carries that exact <c>permission</c> claim — the same
/// check the r1 <c>RequireClaim("permission", key)</c> policies make. No role shortcut.
/// </summary>
public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        if (context.User.Claims.Any(claim => claim.Type == "permission" &&
                string.Equals(claim.Value, requirement.Permission, StringComparison.Ordinal)))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
