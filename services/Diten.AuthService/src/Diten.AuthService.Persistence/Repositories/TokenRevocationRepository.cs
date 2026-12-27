using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU02 DL-1 — <c>tokenRevocations</c>. Insert and find only. The tenant is always an explicit parameter (never the
/// ambient <c>TenantFilter</c>): the issued-session guard runs on a refresh whose tenant context may not be resolved, and
/// the feed is cross-tenant by design (the Gateway's internal reader).
/// </summary>
public sealed class TokenRevocationRepository : ITokenRevocationRepository
{
    public const string CollectionName = "tokenRevocations";

    private readonly IMongoCollection<TokenRevocation> _revocations;

    public TokenRevocationRepository(IMongoDatabase database)
    {
        // Acknowledged by a majority: a record one node could lose would let a revoked token through after a failover.
        _revocations = database.GetCollection<TokenRevocation>(CollectionName).WithWriteConcern(WriteConcern.WMajority);
    }

    public Task CreateAsync(TokenRevocation revocation, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(revocation);
        return _revocations.InsertOneAsync(revocation, cancellationToken: ct);
    }

    public async Task<TokenRevocation?> FindBlockingAsync(
        Guid tenantId,
        Guid userId,
        Guid sessionId,
        DateTime notBeforeAtLeastUtc,
        IReadOnlySet<string> ignoredReasons,
        CancellationToken ct)
    {
        var f = Builders<TokenRevocation>.Filter;
        var filter = f.And(
            f.Eq(x => x.TenantId, tenantId),
            f.Eq(x => x.UserId, userId),
            f.Eq(x => x.IsDeleted, false),
            f.Gte(x => x.NotBeforeUtc, notBeforeAtLeastUtc),
            f.Or(f.Eq(x => x.SessionId, null), f.Eq(x => x.SessionId, (Guid?)sessionId)),
            f.Nin(x => x.Reason, ignoredReasons));

        return await _revocations.Find(filter)
            .Sort(Builders<TokenRevocation>.Sort.Descending(x => x.NotBeforeUtc))
            .Limit(1)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<TokenRevocation>> ReadFeedPageAsync(
        DateTime? sinceUtc,
        DateTime unexpiredAtUtc,
        TokenRevocationCursor? after,
        int limit,
        CancellationToken ct)
    {
        var f = Builders<TokenRevocation>.Filter;
        var filters = new List<FilterDefinition<TokenRevocation>> { f.Eq(x => x.IsDeleted, false) };
        filters.Add(sinceUtc is { } since
            ? f.Gte(x => x.CreatedAtUtc, since)
            : f.Gt(x => x.ExpiresAtUtc, unexpiredAtUtc));

        if (after is { } cursor)
        {
            // Strictly after the last row of the previous page; an equal CreatedAtUtc is broken by Id.
            filters.Add(f.Or(
                f.Gt(x => x.CreatedAtUtc, cursor.CreatedAtUtc),
                f.And(f.Eq(x => x.CreatedAtUtc, cursor.CreatedAtUtc), f.Gt(x => x.Id, cursor.Id))));
        }

        return await _revocations.Find(f.And(filters))
            .Sort(Builders<TokenRevocation>.Sort.Ascending(x => x.CreatedAtUtc).Ascending(x => x.Id))
            .Limit(limit)
            .ToListAsync(ct);
    }
}
