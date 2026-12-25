using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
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
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.CreateIdempotencyKeyHash, idempotencyKeyHash),
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.IsDeleted, false));

        return await Find(filter).FirstOrDefaultAsync(cancellationToken);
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
            Builders<EmployeeDraftSession>.Filter.Eq(session => session.IsDeleted, false));

        var result = await _collection.ReplaceOneAsync(_sessionContext.RequireSession(), filter, draftSession, cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    private IFindFluent<EmployeeDraftSession, EmployeeDraftSession> Find(FilterDefinition<EmployeeDraftSession> filter)
        => _sessionContext.Session is { } session ? _collection.Find(session, filter) : _collection.Find(filter);
}
