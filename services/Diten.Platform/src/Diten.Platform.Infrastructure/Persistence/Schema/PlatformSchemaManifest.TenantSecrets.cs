using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Schema;

public static partial class PlatformSchemaManifest
{
    /// <summary>
    /// MOD-0012-FU01 §4.3 — the tenant secret vault. Every index is tenant-first except the two sparse maintenance lookups
    /// (re-wrap by KEK id, grace-window clean-up; DL-3). ONE live secret per key: the unique index is partial on
    /// <c>IsDeleted: false</c>, so a revoked key can be written again as a new row. The idempotency rows are unique per
    /// (tenant, client, key) and expire after 24 hours.
    /// </summary>
    private static readonly SchemaCollection[] TenantSecretsCollections =
    {
        Collection<TenantSecret>(
            SchemaProfile.TenantSecrets,
            PlatformCollections.TenantSecrets,
            () => new[]
            {
                new CreateIndexModel<TenantSecret>(
                    Builders<TenantSecret>.IndexKeys
                        .Ascending(x => x.TenantId).Ascending(x => x.OwnerModule).Ascending(x => x.LegalEntityId)
                        .Ascending(x => x.ScopeRef).Ascending(x => x.Name),
                    new CreateIndexOptions<TenantSecret>
                    {
                        Name = TenantSecretRepository.LiveKeyIndexName,
                        Unique = true,
                        PartialFilterExpression = Builders<TenantSecret>.Filter.Eq(x => x.IsDeleted, false)
                    }),
                new CreateIndexModel<TenantSecret>(
                    Builders<TenantSecret>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.OwnerModule).Ascending(x => x.State),
                    new CreateIndexOptions { Name = "ix_platform_tenant_secrets_tenant_owner_state" }),
                new CreateIndexModel<TenantSecret>(
                    Builders<TenantSecret>.IndexKeys.Ascending("Cipher.KekId"),
                    new CreateIndexOptions { Name = "ix_platform_tenant_secrets_cipher_kek", Sparse = true }),
                new CreateIndexModel<TenantSecret>(
                    Builders<TenantSecret>.IndexKeys.Ascending(x => x.PreviousValidUntil),
                    new CreateIndexOptions { Name = "ix_platform_tenant_secrets_previous_valid_until", Sparse = true })
            }),
        Collection<TenantSecretCommandRequest>(
            SchemaProfile.TenantSecrets,
            PlatformCollections.TenantSecretCommandRequests,
            () => new[]
            {
                new CreateIndexModel<TenantSecretCommandRequest>(
                    Builders<TenantSecretCommandRequest>.IndexKeys
                        .Ascending(x => x.TenantId).Ascending(x => x.ClientId).Ascending(x => x.IdempotencyKey),
                    new CreateIndexOptions { Name = TenantSecretRepository.IdempotencyIndexName, Unique = true }),
                new CreateIndexModel<TenantSecretCommandRequest>(
                    Builders<TenantSecretCommandRequest>.IndexKeys.Ascending(x => x.CreatedAt),
                    new CreateIndexOptions { Name = "ttl_platform_tenant_secret_command_requests_created", ExpireAfter = TimeSpan.FromHours(24) })
            })
    };
}
