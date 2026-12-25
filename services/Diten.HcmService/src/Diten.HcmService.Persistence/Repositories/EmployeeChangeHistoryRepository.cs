using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Repositories;

public sealed class EmployeeChangeHistoryRepository(IMongoDatabase database, HcmSessionContext sessionContext) : IEmployeeChangeHistoryRepository
{
    private readonly IMongoCollection<EmployeeChangeHistory> _collection =
        database.GetCollection<EmployeeChangeHistory>(HcmCollections.ChangeHistory);

    public Task AppendAsync(EmployeeChangeHistory history, CancellationToken cancellationToken)
        => _collection.InsertOneAsync(sessionContext.RequireSession(), history, cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<EmployeeChangeHistory>> ListByDraftSessionAsync(
        Guid tenantId,
        Guid draftSessionId,
        CancellationToken cancellationToken)
    {
        var filter = Builders<EmployeeChangeHistory>.Filter.And(
            Builders<EmployeeChangeHistory>.Filter.Eq(history => history.TenantId, tenantId),
            Builders<EmployeeChangeHistory>.Filter.Eq(history => history.DraftSessionId, draftSessionId));

        return await _collection.Find(filter)
            .SortBy(history => history.OccurredAtUtc)
            .ToListAsync(cancellationToken);
    }
}
