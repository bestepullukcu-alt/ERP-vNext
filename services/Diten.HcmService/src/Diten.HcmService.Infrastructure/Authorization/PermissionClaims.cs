using System.Security.Claims;

namespace Diten.HcmService.Infrastructure.Authorization;

/// <summary>The one place that reads a permission from the verified token.</summary>
public static class PermissionClaims
{
    public static bool Has(ClaimsPrincipal user, string permission)
        => user.Claims.Any(claim =>
            (string.Equals(claim.Type, "permission", StringComparison.OrdinalIgnoreCase)
             || string.Equals(claim.Type, "permissions", StringComparison.OrdinalIgnoreCase))
            && string.Equals(claim.Value, permission, StringComparison.OrdinalIgnoreCase));
}
