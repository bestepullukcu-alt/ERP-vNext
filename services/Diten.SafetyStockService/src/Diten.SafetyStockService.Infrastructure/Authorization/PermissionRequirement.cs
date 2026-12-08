using Microsoft.AspNetCore.Authorization;

namespace Diten.SafetyStockService.Infrastructure.Authorization;

public sealed class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}
