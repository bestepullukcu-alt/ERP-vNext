using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Configurations;

/// <summary>
/// WP-0018-FIX-01 (F-3) — says, when the host starts, which UNIQUE indexes of <c>userRoles</c> the code does not define
/// (<see cref="MongoDbIndexConfigurations.FindUnexpectedUniqueUserRoleIndexesAsync"/>): one error log per index, by name.
/// Such an index silently refuses grants the code expects to succeed (measured on dev:
/// <c>PrincipalType_1_PrincipalId_1_RoleId_1_TenantId_1</c> let only one new assignment per tenant and role). It is NOT
/// dropped here — the data's structure is not changed without an owner (WP option D, rejected). The check never stops
/// the start: a failure to list is itself only logged.
/// </summary>
public sealed class UserRoleIndexStartupCheck(IMongoDatabase database, ILogger<UserRoleIndexStartupCheck> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<string> unexpected;
        try
        {
            unexpected = await MongoDbIndexConfigurations.FindUnexpectedUniqueUserRoleIndexesAsync(database, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning("auth.index.check_failed Collection={Collection} Error={Error}", UserRoleCollection, ex.GetType().Name);
            return;
        }

        foreach (var name in unexpected)
        {
            logger.LogError(
                "auth.index.unexpected_unique Collection={Collection} Index={Index}. The code does not define this unique index; it can refuse role grants. It is not dropped.",
                UserRoleCollection, name);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private const string UserRoleCollection = "userRoles";
}
