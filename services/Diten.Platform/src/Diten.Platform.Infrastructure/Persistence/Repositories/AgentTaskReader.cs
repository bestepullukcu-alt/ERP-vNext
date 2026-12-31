using Diten.Platform.Common.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;

namespace Diten.Platform.Infrastructure.Persistence.Repositories;

/// <summary>MOD-0024-FU04 — see <see cref="IAgentTaskReader"/>. The visibility rule is <see cref="Visible"/> and nothing else.</summary>
public sealed class AgentTaskReader : TenantRepository<TaskItem>, IAgentTaskReader
{
    public AgentTaskReader(IPlatformDbContext dbContext, ITenantContext tenantContext)
        : base(dbContext.Database, tenantContext, PlatformCollections.TaskItems)
    {
    }

    public async Task<IReadOnlyList<TaskItem>> ListAsync(
        Guid callerUserId, Guid? afterId, int limit, CancellationToken ct = default)
    {
        var filter = Visible(callerUserId);
        if (afterId is { } id)
        {
            filter = Builders<TaskItem>.Filter.And(filter, Builders<TaskItem>.Filter.Gt(x => x.Id, id));
        }

        return await Collection.Find(filter).SortBy(x => x.Id).Limit(limit).ToListAsync(ct);
    }

    public async Task<TaskItem?> GetAsync(Guid callerUserId, Guid id, CancellationToken ct = default)
        => await Collection
            .Find(Builders<TaskItem>.Filter.And(Visible(callerUserId), Builders<TaskItem>.Filter.Eq(x => x.Id, id)))
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<TaskItem>> ListSubtasksIncludingDeletedAsync(
        IReadOnlyCollection<Guid> parentIds, CancellationToken ct = default)
    {
        // Not ExecutionFilter: it leaves the deleted ones out. The tenant condition is written here instead.
        var filter = Builders<TaskItem>.Filter.And(
            Builders<TaskItem>.Filter.Eq(x => x.TenantId, TenantContext.TenantId),
            Builders<TaskItem>.Filter.In(x => x.ParentTaskItemId, parentIds.Select(id => (Guid?)id)));
        return await Collection.Find(filter).ToListAsync(ct);
    }

    /// <summary>The tenant and the not-deleted condition come from <c>TenantRepository</c>.</summary>
    private FilterDefinition<TaskItem> Visible(Guid callerUserId)
        => Builders<TaskItem>.Filter.And(
            ExecutionFilter,
            Builders<TaskItem>.Filter.Eq(x => x.ParentTaskItemId, null),
            Builders<TaskItem>.Filter.Eq(x => x.CreatedByUserId, callerUserId));
}
