using Diten.BuildingBlocks.CentralAudit;
using MongoDB.Driver;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>The real outbox, except that the write inside a transaction fails and, if asked, the one outside it as well.</summary>
internal sealed class FailingOutboxStore(IMongoDatabase database, bool refusalsFailToo) : ICentralAuditOutboxStore
{
    private readonly MongoCentralAuditOutboxStore _store = new(database);

    public Task InsertInTransactionAsync(IClientSessionHandle session, CentralAuditOutboxRecord record, CancellationToken ct)
        => throw new InvalidOperationException("the outbox cannot be written");

    public Task InsertAsync(CentralAuditOutboxRecord record, CancellationToken ct)
        => refusalsFailToo ? throw new InvalidOperationException("the outbox cannot be written") : _store.InsertAsync(record, ct);

    public Task SetEntityIdIfMissingAsync(Guid id, Guid entityId, CancellationToken ct) => _store.SetEntityIdIfMissingAsync(id, entityId, ct);

    public Task ConfirmAsync(Guid id, CancellationToken ct) => _store.ConfirmAsync(id, ct);

    public Task AbandonAsync(Guid id, CancellationToken ct) => _store.AbandonAsync(id, ct);

    public Task<long> ReleaseOrphansAsync(DateTime createdBeforeUtc, CancellationToken ct) => _store.ReleaseOrphansAsync(createdBeforeUtc, ct);

    public Task<IReadOnlyList<CentralAuditOutboxRecord>> GetDueAsync(DateTime nowUtc, int batchSize, CancellationToken ct) => _store.GetDueAsync(nowUtc, batchSize, ct);

    public Task MarkDeliveredAsync(Guid id, DateTime nowUtc, CancellationToken ct) => _store.MarkDeliveredAsync(id, nowUtc, ct);

    public Task MarkRetryAsync(Guid id, int attempts, DateTime nextAttemptAtUtc, string error, CancellationToken ct) => _store.MarkRetryAsync(id, attempts, nextAttemptAtUtc, error, ct);

    public Task MarkRejectedAsync(Guid id, int attempts, string error, CancellationToken ct) => _store.MarkRejectedAsync(id, attempts, error, ct);

    public Task<CentralAuditBacklog> GetBacklogAsync(CancellationToken ct) => _store.GetBacklogAsync(ct);

    public Task EnsureCreatedAsync(CancellationToken ct) => _store.EnsureCreatedAsync(ct);

    public Task CreateIndexesAsync(CancellationToken ct) => _store.CreateIndexesAsync(ct);
}
