using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Repositories;

/// <summary>
/// MOD-0012-FU01 §4 — the store of tenant secrets and their idempotency rows. The tenant is an explicit parameter and every
/// filter is EXACT equality on it AND on the owner module (no "tenant null or current"); a call for an empty tenant, from
/// the platform context or for a tenant other than the request's is refused before anything is read or written.
/// Revocation is a guarded replace — there is no delete here.
/// </summary>
public sealed class TenantSecretRepository : ITenantSecretRepository
{
    public const string LiveKeyIndexName = "ux_platform_tenant_secrets_live_key";
    public const string IdempotencyIndexName = "ux_platform_tenant_secret_command_requests_tenant_client_key";

    private readonly IPlatformDbContext _dbContext;
    private readonly IMongoCollection<TenantSecret> _secrets;
    private readonly IMongoCollection<TenantSecretCommandRequest> _requests;
    private readonly ITenantContext _tenantContext;

    public TenantSecretRepository(IPlatformDbContext dbContext, ITenantContext tenantContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _secrets = dbContext.GetCollection<TenantSecret>(PlatformCollections.TenantSecrets);
        _requests = dbContext.GetCollection<TenantSecretCommandRequest>(PlatformCollections.TenantSecretCommandRequests);
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
    }

    public Task<TenantSecret?> FindAsync(Guid tenantId, string ownerModule, string vaultRef, CancellationToken cancellationToken = default)
    {
        EnsureTenant(tenantId);
        return _secrets.Find(ByRef(tenantId, ownerModule, vaultRef)).FirstOrDefaultAsync(cancellationToken)!;
    }

    public Task<TenantSecret?> FindAsync(
        IPlatformTransactionSession session, Guid tenantId, string ownerModule, string vaultRef, CancellationToken cancellationToken = default)
    {
        EnsureTenant(tenantId);
        var handle = PlatformMongoTransactionSession.Require(session, _dbContext);
        return _secrets.Find(handle, ByRef(tenantId, ownerModule, vaultRef)).FirstOrDefaultAsync(cancellationToken)!;
    }

    public Task<TenantSecret?> FindActiveByKeyAsync(
        IPlatformTransactionSession session,
        Guid tenantId,
        string ownerModule,
        Guid? legalEntityId,
        string scopeRef,
        string name,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(tenantId);
        var handle = PlatformMongoTransactionSession.Require(session, _dbContext);
        var filter = Builders<TenantSecret>.Filter.Eq(x => x.TenantId, tenantId)
            & Builders<TenantSecret>.Filter.Eq(x => x.OwnerModule, ownerModule)
            & Builders<TenantSecret>.Filter.Eq(x => x.LegalEntityId, legalEntityId)
            & Builders<TenantSecret>.Filter.Eq(x => x.ScopeRef, scopeRef)
            & Builders<TenantSecret>.Filter.Eq(x => x.Name, name)
            & Builders<TenantSecret>.Filter.Eq(x => x.IsDeleted, false);
        return _secrets.Find(handle, filter).FirstOrDefaultAsync(cancellationToken)!;
    }

    public async Task InsertAsync(IPlatformTransactionSession session, TenantSecret secret, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(secret);
        EnsureTenant(secret.TenantId);
        var handle = PlatformMongoTransactionSession.Require(session, _dbContext);
        try
        {
            await _secrets.InsertOneAsync(handle, secret, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException exception) when (
            exception.WriteError?.Category == ServerErrorCategory.DuplicateKey
            && exception.WriteError.Message.Contains(LiveKeyIndexName, StringComparison.Ordinal))
        {
            throw new TenantSecretDuplicateKeyException(exception);
        }
    }

    public async Task<bool> ReplaceAsync(
        IPlatformTransactionSession session, TenantSecret secret, long expectedVersion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(secret);
        EnsureTenant(secret.TenantId);
        var handle = PlatformMongoTransactionSession.Require(session, _dbContext);
        var filter = ByRef(secret.TenantId, secret.OwnerModule, secret.Id)
            & Builders<TenantSecret>.Filter.Eq(x => x.Version, expectedVersion);
        secret.Version = expectedVersion + 1;
        var result = await _secrets.ReplaceOneAsync(handle, filter, secret, cancellationToken: cancellationToken);
        if (result.MatchedCount == 1)
        {
            return true;
        }

        secret.Version = expectedVersion;
        return false;
    }

    public Task<TenantSecretCommandRequest?> FindRequestAsync(
        Guid tenantId, Guid clientId, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        EnsureTenant(tenantId);
        var filter = Builders<TenantSecretCommandRequest>.Filter.Eq(x => x.TenantId, tenantId)
            & Builders<TenantSecretCommandRequest>.Filter.Eq(x => x.ClientId, clientId)
            & Builders<TenantSecretCommandRequest>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey);
        return _requests.Find(filter).FirstOrDefaultAsync(cancellationToken)!;
    }

    public async Task InsertRequestAsync(
        IPlatformTransactionSession session, TenantSecretCommandRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureTenant(request.TenantId);
        var handle = PlatformMongoTransactionSession.Require(session, _dbContext);
        try
        {
            await _requests.InsertOneAsync(handle, request, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException exception) when (
            exception.WriteError?.Category == ServerErrorCategory.DuplicateKey
            && exception.WriteError.Message.Contains(IdempotencyIndexName, StringComparison.Ordinal))
        {
            throw new TenantSecretIdempotencyRaceException(exception);
        }
    }

    /// <summary>The row by its <c>vaultRef</c> for exactly this tenant and exactly this owner module (revoked rows included).</summary>
    private static FilterDefinition<TenantSecret> ByRef(Guid tenantId, string ownerModule, string vaultRef) =>
        Builders<TenantSecret>.Filter.Eq(x => x.Id, vaultRef)
        & Builders<TenantSecret>.Filter.Eq(x => x.TenantId, tenantId)
        & Builders<TenantSecret>.Filter.Eq(x => x.OwnerModule, ownerModule);

    private void EnsureTenant(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
        {
            throw new TenantSecretTenantPredicateViolationException("The tenant secret store was called with an empty tenant.");
        }

        if (_tenantContext.IsPlatformContext)
        {
            throw new TenantSecretTenantPredicateViolationException("The tenant secret store was called from the platform context.");
        }

        if (_tenantContext.TenantId != tenantId)
        {
            throw new TenantSecretTenantPredicateViolationException("The tenant secret store was called for a tenant other than the current one.");
        }
    }
}
