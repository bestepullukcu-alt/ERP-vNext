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

        // Inside a unit of work the rows it has just written are read too.
        var found = sessionContext.Session is { } session ? _collection.Find(session, filter) : _collection.Find(filter);
        return await found
            // The time is stored as ticks and offset; the ticks are the time.
            .Sort(Builders<EmployeeChangeHistory>.Sort.Ascending(OccurredTicks))
            .ToListAsync(cancellationToken);
    }

    public async Task<EmployeeHistoryPage> ListPageAsync(
        Guid tenantId,
        Guid? employeeId,
        IReadOnlyCollection<Guid> draftSessionIds,
        int start,
        int length,
        CancellationToken cancellationToken)
    {
        var builder = Builders<EmployeeChangeHistory>.Filter;
        var owners = new List<FilterDefinition<EmployeeChangeHistory>>();
        if (employeeId is { } employee)
        {
            owners.Add(builder.Eq(history => history.EmployeeId, employee));
        }

        if (draftSessionIds.Count > 0)
        {
            owners.Add(builder.In(history => history.DraftSessionId, draftSessionIds.Select(id => (Guid?)id)));
        }

        if (owners.Count == 0)
        {
            return new EmployeeHistoryPage([], 0);
        }

        var filter = builder.And(
            builder.Eq(history => history.TenantId, tenantId),
            builder.Eq(history => history.IsDeleted, false),
            builder.Or(owners));
        var total = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var sort = Builders<EmployeeChangeHistory>.Sort;
        var items = await _collection.Find(filter)
            .Sort(sort.Combine(
                sort.Descending(OccurredTicks),
                sort.Descending(history => history.Version),
                sort.Descending(history => history.Id)))
            .Skip(start)
            .Limit(length)
            .ToListAsync(cancellationToken);
        return new EmployeeHistoryPage(items, total);
    }

    private const string OccurredTicks = "OccurredAtUtc.0";
}
