using System.Runtime.CompilerServices;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Repositories;

public sealed class EmployeeDraftSessionRepository : IEmployeeDraftSessionRepository
{
    private readonly IMongoCollection<EmployeeDraftSession> _collection;
    private readonly HcmSessionContext _sessionContext;

    public EmployeeDraftSessionRepository(IMongoDatabase database, HcmSessionContext sessionContext)
    {
        _sessionContext = sessionContext;
        _collection = database.GetCollection<EmployeeDraftSession>(HcmCollections.DraftSessions);
    }

    public async Task<EmployeeDraftSession?> GetByIdAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken)
    {
        var filter = Builders<EmployeeDraftSession>.Filter.And(
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.Id, draftSessionId),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.TenantId, tenantId),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.IsDeleted, false));

        return await Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EmployeeDraftSession?> GetByCreateIdempotencyKeyAsync(Guid tenantId, Guid ownerUserId, string idempotencyKeyHash, CancellationToken cancellationToken)
    {
        var filter = Builders<EmployeeDraftSession>.Filter.And(
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.TenantId, tenantId),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.OwnerUserId, ownerUserId),
            // The unique index is partial on this type; the planner does not infer it from the equality and would not use the index.
            Builders<EmployeeDraftSession>.Filter.Type(session => session.OwnerUserId, BsonType.String),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.CreateIdempotencyKeyHash, idempotencyKeyHash),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.IsDeleted, false));

        return await Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async IAsyncEnumerable<EmployeeDraftSession> FindOpenSimilarAsync(Guid tenantId, Guid exceptDraftId, SimilarPersonCriteria criteria, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var builder = Builders<EmployeeDraftSession>.Filter;
        var matches = new List<FilterDefinition<EmployeeDraftSession>>();
        if (criteria.Emails.Count > 0)
        {
            matches.Add(builder.In(session => session.WorkEmail, criteria.Emails));
        }

        if (criteria.EmailDigests.Count > 0)
        {
            matches.Add(builder.In("Protected.PersonalEmailDigest", criteria.EmailDigests));
        }

        if (criteria.BirthDigests.Count > 0)
        {
            matches.Add(builder.In("Protected.DateOfBirthDigest", criteria.BirthDigests));
        }

        if (matches.Count == 0)
        {
            yield break;
        }

        using var cursor = await Find(builder.And(Open(tenantId, exceptDraftId), builder.Or(matches))).ToCursorAsync(cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var request in cursor.Current)
            {
                yield return request;
            }
        }
    }

    public async Task<IReadOnlyList<EmployeeDraftSession>> ListOpenLinkedAsync(Guid tenantId, Guid exceptDraftId, IReadOnlyCollection<Guid> employeeIds, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
    {
        if (employeeIds.Count == 0 && personIds.Count == 0)
        {
            return [];
        }

        var builder = Builders<EmployeeDraftSession>.Filter;
        var linked = builder.Or(
            builder.In(session => session.LinkedEmployeeId, employeeIds.Select(id => (Guid?)id)),
            builder.In(session => session.LinkedPersonId, personIds.Select(id => (Guid?)id)));
        return await Find(builder.And(Open(tenantId, exceptDraftId), linked)).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EmployeeDraftSession>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> draftSessionIds, CancellationToken cancellationToken)
    {
        var builder = Builders<EmployeeDraftSession>.Filter;
        return draftSessionIds.Count == 0
            ? []
            : await Find(builder.And(
                builder.In(session => session.Id, draftSessionIds),
                builder.Eq(session => session.TenantId, tenantId),
                builder.Eq(session => session.IsDeleted, false))).ToListAsync(cancellationToken);
    }

    /// <summary>A request is open until it is approved or cancelled; an older record has no open mark, so the state says it.</summary>
    private static FilterDefinition<EmployeeDraftSession> Open(Guid tenantId, Guid exceptDraftId)
    {
        var builder = Builders<EmployeeDraftSession>.Filter;
        return builder.And(
            builder.Eq(session => session.TenantId, tenantId),
            builder.Eq(session => session.IsDeleted, false),
            builder.Ne(session => session.Id, exceptDraftId),
            builder.Nin(session => session.RequestStatus, new[] { EmployeeDraftRequestStatus.Approved, EmployeeDraftRequestStatus.Cancelled }));
    }

    public async Task AddAsync(EmployeeDraftSession draftSession, CancellationToken cancellationToken)
    {
        await _collection.InsertOneAsync(_sessionContext.RequireSession(), draftSession, cancellationToken: cancellationToken);
    }

    public async Task<bool> ReplaceAsync(EmployeeDraftSession draftSession, int expectedVersion, CancellationToken cancellationToken)
    {
        var filter = Builders<EmployeeDraftSession>.Filter.And(
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.Id, draftSession.Id),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.TenantId, draftSession.TenantId),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.Version, expectedVersion),
            // Only a stored draft is written over: a cancelled or sent request stays as it is, whatever the caller read.
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.RequestStatus, EmployeeDraftRequestStatus.Draft),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.IsDeleted, false));

        var result = await _collection.ReplaceOneAsync(_sessionContext.RequireSession(), filter, draftSession, cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    private IFindFluent<EmployeeDraftSession, EmployeeDraftSession> Find(FilterDefinition<EmployeeDraftSession> filter)
        => _sessionContext.Session is { } session ? _collection.Find(session, filter) : _collection.Find(filter);
}
