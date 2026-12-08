using Microsoft.AspNetCore.Authorization;

namespace Diten.SafetyStockService.Infrastructure.Authorization;

/// <summary>
/// MOD-0191 §10 G-0191-03 / §14 (O-R5-2): the action-level permission attribute. The key is exposed read-only through
/// <see cref="Permissions"/> so the architecture test reads it without parsing text. Policy names carry the
/// <c>Permission:</c> prefix; the r1 <c>[Authorize(Policy = …)]</c> names have no prefix and stay with the default provider.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class HasPermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permission:";

    public HasPermissionAttribute(string permission)
    {
        Permissions = [permission];
        Policy = PolicyPrefix + permission;
    }

    public IReadOnlyList<string> Permissions { get; }
}
