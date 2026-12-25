using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

public sealed class AuthAuditService : IAuthAuditService
{
    private readonly IMongoCollection<AuthAuditLog> _collection;

    public AuthAuditService(IMongoDatabase database)
    {
        _collection = database.GetCollection<AuthAuditLog>("authAuditLogs");
    }

    public async Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default)
    {
        var metadata = $"{{\"email\":\"{email}\",\"reason\":\"empty_role_set\"}}";
        var entry = new AuthAuditLog("auth.login.empty_roles", userId, tenantId, metadata);
        await _collection.InsertOneAsync(entry, cancellationToken: ct);
    }

    public async Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default)
    {
        var entry = new AuthAuditLog(eventName, userId ?? Guid.Empty, tenantId, metadata);
        await _collection.InsertOneAsync(entry, cancellationToken: ct);
    }

    public async Task<bool> WriteOnceAsync(
        Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default)
    {
        if (auditId == Guid.Empty) throw new ArgumentException("An audit id is required.", nameof(auditId));

        var entry = new AuthAuditLog(eventName, userId ?? Guid.Empty, tenantId, metadata) { Id = auditId };
        try
        {
            // Insert only: the id is the document's _id, which MongoDB keeps unique on every collection.
            await _collection.InsertOneAsync(entry, cancellationToken: ct);
            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            // "Already recorded" only if the row with THIS id is really there. A duplicate key from anything else
            // (a unique index added to this collection later) must not pass for a written audit row.
            var recorded = await _collection.CountDocumentsAsync(
                Builders<AuthAuditLog>.Filter.Eq(x => x.Id, auditId), new CountOptions { Limit = 1 }, ct);
            if (recorded == 1) return false;
            throw;
        }
    }

    // MOD-0018-FU31 (decision 08) — read members only; tenant-bounded, no new index, schema or registration.
    public async Task<bool> ExistsAsync(Guid auditId, Guid tenantId, CancellationToken ct = default)
    {
        var filter = Builders<AuthAuditLog>.Filter.Eq(x => x.Id, auditId)
                     & Builders<AuthAuditLog>.Filter.Eq(x => x.TenantId, tenantId);
        return await _collection.CountDocumentsAsync(filter, new CountOptions { Limit = 1 }, ct) == 1;
    }

    public async Task<IReadOnlyList<AuthAuditLog>> ListByEventAsync(string eventName, Guid tenantId, CancellationToken ct = default)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(tenantId));
        var filter = Builders<AuthAuditLog>.Filter.Eq(x => x.EventName, eventName)
                     & Builders<AuthAuditLog>.Filter.Eq(x => x.TenantId, tenantId);
        return await _collection.Find(filter).SortBy(x => x.OccurredAt).ToListAsync(ct);
    }
}
