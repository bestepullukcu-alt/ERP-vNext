using Diten.Platform.Domain.Entities.TenantSecrets;

namespace Diten.Platform.Domain.Repositories;

/// <summary>
/// MOD-0012-FU01 — the store of <see cref="TenantSecret"/> and its idempotency rows. Every read and write names the tenant
/// AND the owner module explicitly; a row of another tenant or another consumer module is simply not found (§2.3 items 3, 4).
/// There is no physical delete.
/// </summary>
public interface ITenantSecretRepository
{
    /// <summary>The row by its <c>vaultRef</c>, revoked rows included (metadata reads them); null for any other tenant / module.</summary>
    Task<TenantSecret?> FindAsync(Guid tenantId, string ownerModule, string vaultRef, CancellationToken cancellationToken = default);

    Task<TenantSecret?> FindAsync(
        IPlatformTransactionSession session, Guid tenantId, string ownerModule, string vaultRef, CancellationToken cancellationToken = default);

    /// <summary>The one live (not revoked) row of a key, or null.</summary>
    Task<TenantSecret?> FindActiveByKeyAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string ownerModule,
        Guid? legalEntityId,
        string scopeRef,
        string name,
        CancellationToken cancellationToken = default);

    /// <exception cref="TenantSecretDuplicateKeyException">A live row with the same key already exists.</exception>
    Task InsertAsync(IPlatformTransactionSession session, TenantSecret secret, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the row only when its concurrency <c>Version</c> is still <paramref name="expectedVersion"/>; the stored
    /// version becomes <c>expectedVersion + 1</c>. False: somebody else changed it first — nothing was written.
    /// </summary>
    Task<bool> ReplaceAsync(
        IPlatformTransactionSession session, TenantSecret secret, long expectedVersion, CancellationToken cancellationToken = default);

    Task<TenantSecretCommandRequest?> FindRequestAsync(
        Guid tenantId, Guid clientId, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <exception cref="TenantSecretIdempotencyRaceException">The same (tenant, client, key) was written first by another request.</exception>
    Task InsertRequestAsync(
        IPlatformTransactionSession session, TenantSecretCommandRequest request, CancellationToken cancellationToken = default);
}

public sealed class TenantSecretDuplicateKeyException(Exception inner)
    : Exception("A live tenant secret with the same key already exists.", inner);

public sealed class TenantSecretIdempotencyRaceException(Exception inner)
    : Exception("The idempotency key was taken by a concurrent request.", inner);

public sealed class TenantSecretTenantPredicateViolationException(string message) : InvalidOperationException(message);
