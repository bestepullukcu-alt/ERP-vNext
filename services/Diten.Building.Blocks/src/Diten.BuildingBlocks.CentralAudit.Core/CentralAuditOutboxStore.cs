using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// The service's own central-audit outbox. Append and status changes only: there is no member that deletes a row (a
/// delivery failure leaves the row where it is — AUD-001 §4.1 spirit, and the "never lost" half of BL-501).
/// </summary>
public interface ICentralAuditOutboxStore
{
    /// <summary>
    /// Writes the row inside the caller's Mongo transaction; a second call for the same id is a no-op, except that the Mongo
    /// store merges a later call's changed-field names into the row (MOD-0021-FU03 DL-3).
    /// </summary>
    Task InsertInTransactionAsync(IClientSessionHandle session, CentralAuditOutboxRecord record, CancellationToken ct);

    /// <summary>Writes the row outside any transaction (the command had none); a second call for the same id is a no-op.</summary>
    Task InsertAsync(CentralAuditOutboxRecord record, CancellationToken ct);

    Task SetEntityIdIfMissingAsync(Guid id, Guid entityId, CancellationToken ct);

    /// <summary>The command succeeded: its <see cref="CentralAuditOutboxStatus.AwaitingCommand"/> row becomes deliverable.</summary>
    Task ConfirmAsync(Guid id, CancellationToken ct);

    /// <summary>The command failed: its <see cref="CentralAuditOutboxStatus.AwaitingCommand"/> row (if its transaction committed) is never delivered.</summary>
    Task AbandonAsync(Guid id, CancellationToken ct);

    /// <summary>Rows still awaiting their command after the cut-off become deliverable (their transaction committed). Returns how many.</summary>
    Task<long> ReleaseOrphansAsync(DateTime createdBeforeUtc, CancellationToken ct);

    Task<IReadOnlyList<CentralAuditOutboxRecord>> GetDueAsync(DateTime nowUtc, int batchSize, CancellationToken ct);

    Task MarkDeliveredAsync(Guid id, DateTime nowUtc, CancellationToken ct);

    Task MarkRetryAsync(Guid id, int attempts, DateTime nextAttemptAtUtc, string error, CancellationToken ct);

    Task MarkRejectedAsync(Guid id, int attempts, string error, CancellationToken ct);

    Task<CentralAuditBacklog> GetBacklogAsync(CancellationToken ct);

    /// <summary>
    /// Creates the outbox collection explicitly, outside any transaction (an existing one is fine), then its indexes. Runs
    /// before the host serves requests (<see cref="CentralAuditOutboxInitializerHostedService"/>): a command's transaction
    /// never creates the collection implicitly, so it cannot collide with the dispatcher's index step (FU-BL501-OUTBOX-RACE).
    /// </summary>
    Task EnsureCreatedAsync(CancellationToken ct);

    Task CreateIndexesAsync(CancellationToken ct);
}

/// <summary>What is still in the outbox: waiting rows, the oldest one's age, and rows Platform refused.</summary>
public sealed record CentralAuditBacklog(long Pending, DateTime? OldestPendingCreatedAtUtc, long Rejected);

public sealed class MongoCentralAuditOutboxStore : ICentralAuditOutboxStore
{
    private static readonly object MapGate = new();
    private readonly IMongoDatabase _database;
    private readonly IMongoCollection<CentralAuditOutboxRecord> _collection;

    public MongoCentralAuditOutboxStore(IMongoDatabase database)
    {
        EnsureClassMap();
        _database = database;
        _collection = database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName);
    }

    public async Task EnsureCreatedAsync(CancellationToken ct)
    {
        try
        {
            await _database.CreateCollectionAsync(CentralAuditOutboxRecord.CollectionName, cancellationToken: ct);
        }
        catch (MongoCommandException ex) when (string.Equals(ex.CodeName, "NamespaceExists", StringComparison.Ordinal))
        {
            // Already there (every start after the first, or another instance of the service started at the same moment).
        }

        await CreateIndexesAsync(ct);
    }

    public async Task InsertInTransactionAsync(IClientSessionHandle session, CentralAuditOutboxRecord record, CancellationToken ct)
    {
        // Read-then-insert, not insert-and-catch: a duplicate-key error inside a transaction aborts the whole transaction,
        // and a command that enlists twice (two postings under one command) must not abort its own business write.
        var existing = await _collection.Find(session, x => x.Id == record.Id).FirstOrDefaultAsync(ct);
        if (existing is null)
        {
            await _collection.InsertOneAsync(session, record, cancellationToken: ct);
            return;
        }

        // A later transaction of the same command without names writes nothing (as before).
        if (record.ChangedFields is not { Count: > 0 } added)
        {
            return;
        }

        await MergeChangedFieldsAsync(session, existing, added, ct);
    }

    /// <summary>
    /// MOD-0021-FU03 DL-3 (§8 "multi-transaction command", AC-34) — a later transaction of the same command adds its names to
    /// the row: old ∪ new, unique, ordinal-sorted, ONE <c>$set</c> in the same session (no <c>$addToSet</c>: it does not sort),
    /// so an aborted transaction takes its merge with it. A V1 row becomes <see cref="CentralAuditOutboxStatus.AwaitingCommandV2"/>.
    /// Only a row still awaiting its command is merged into: a released, delivered, refused or abandoned row is never reopened —
    /// the exception fails this transaction (and the command), as does a merged list over the limit. Messages carry no name.
    /// </summary>
    private async Task MergeChangedFieldsAsync(IClientSessionHandle session, CentralAuditOutboxRecord existing, List<string> added, CancellationToken ct)
    {
        var merged = (existing.ChangedFields ?? [])
            .Concat(added)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        if (merged.Count > CentralAuditChangedFields.MaxNames)
        {
            throw new InvalidOperationException(
                $"CentralAuditChangedFieldsTooMany: the command's transactions name more than {CentralAuditChangedFields.MaxNames} changed fields; this transaction is not committed.");
        }

        var result = await _collection.UpdateOneAsync(
            session,
            x => x.Id == existing.Id
                 && (x.Status == CentralAuditOutboxStatus.AwaitingCommand || x.Status == CentralAuditOutboxStatus.AwaitingCommandV2),
            Builders<CentralAuditOutboxRecord>.Update
                .Set(x => x.ChangedFields, merged)
                .Set(x => x.Status, CentralAuditOutboxStatus.AwaitingCommandV2),
            cancellationToken: ct);
        if (result.MatchedCount != 1)
        {
            throw new InvalidOperationException(
                "CentralAuditChangedFieldsMergeRefused: the command's event row is no longer awaiting its command (released, delivered, refused or abandoned); it is never reopened and this transaction is not committed.");
        }
    }

    public async Task InsertAsync(CentralAuditOutboxRecord record, CancellationToken ct)
    {
        try
        {
            await _collection.InsertOneAsync(record, cancellationToken: ct);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            // Already there (written in the command's transaction, or a retried write) — the event exists once.
        }
    }

    public Task SetEntityIdIfMissingAsync(Guid id, Guid entityId, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id && x.EntityId == null,
            Builders<CentralAuditOutboxRecord>.Update.Set(x => x.EntityId, entityId),
            cancellationToken: ct);

    // MOD-0021-FU03 DL-2 (§8): every transition stays inside its version — V1 AwaitingCommand → Pending, V2
    // AwaitingCommandV2 → PendingV2. Exact status filters: no path moves a V2 row to a V1 status.
    public async Task ConfirmAsync(Guid id, CancellationToken ct)
    {
        await MoveAsync(id, CentralAuditOutboxStatus.AwaitingCommand, CentralAuditOutboxStatus.Pending, ct);
        await MoveAsync(id, CentralAuditOutboxStatus.AwaitingCommandV2, CentralAuditOutboxStatus.PendingV2, ct);
    }

    public Task AbandonAsync(Guid id, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id && (x.Status == CentralAuditOutboxStatus.AwaitingCommand || x.Status == CentralAuditOutboxStatus.AwaitingCommandV2),
            Builders<CentralAuditOutboxRecord>.Update.Set(x => x.Status, CentralAuditOutboxStatus.Abandoned),
            cancellationToken: ct);

    private Task MoveAsync(Guid id, CentralAuditOutboxStatus from, CentralAuditOutboxStatus to, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id && x.Status == from,
            Builders<CentralAuditOutboxRecord>.Update.Set(x => x.Status, to),
            cancellationToken: ct);

    public async Task<long> ReleaseOrphansAsync(DateTime createdBeforeUtc, CancellationToken ct) =>
        await ReleaseAsync(CentralAuditOutboxStatus.AwaitingCommand, CentralAuditOutboxStatus.Pending, createdBeforeUtc, ct)
        + await ReleaseAsync(CentralAuditOutboxStatus.AwaitingCommandV2, CentralAuditOutboxStatus.PendingV2, createdBeforeUtc, ct);

    private async Task<long> ReleaseAsync(CentralAuditOutboxStatus from, CentralAuditOutboxStatus to, DateTime createdBeforeUtc, CancellationToken ct)
    {
        var result = await _collection.UpdateManyAsync(
            x => x.Status == from && x.CreatedAtUtc < createdBeforeUtc,
            Builders<CentralAuditOutboxRecord>.Update
                .Set(x => x.Status, to)
                .Set(x => x.ConfirmedByCommand, false)
                .Set(x => x.LastError, "Released by the dispatcher: the command never confirmed this row (its transaction committed)."),
            cancellationToken: ct);
        return result.ModifiedCount;
    }

    /// <summary>The deliverable statuses of this version (V1 <c>Pending</c> and V2 <c>PendingV2</c>).</summary>
    private static readonly CentralAuditOutboxStatus[] Deliverable = [CentralAuditOutboxStatus.Pending, CentralAuditOutboxStatus.PendingV2];

    // Same index as before (ix_central_audit_outbox_status_next_attempt): Status IN {Pending, PendingV2} + NextAttemptAtUtc.
    public async Task<IReadOnlyList<CentralAuditOutboxRecord>> GetDueAsync(DateTime nowUtc, int batchSize, CancellationToken ct) =>
        await _collection
            .Find(Builders<CentralAuditOutboxRecord>.Filter.In(x => x.Status, Deliverable)
                  & Builders<CentralAuditOutboxRecord>.Filter.Lte(x => x.NextAttemptAtUtc, nowUtc))
            .SortBy(x => x.NextAttemptAtUtc)
            .Limit(batchSize)
            .ToListAsync(ct);

    public Task MarkDeliveredAsync(Guid id, DateTime nowUtc, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id,
            Builders<CentralAuditOutboxRecord>.Update
                .Set(x => x.Status, CentralAuditOutboxStatus.Delivered)
                .Set(x => x.DeliveredAtUtc, nowUtc)
                .Inc(x => x.Attempts, 1)
                .Set(x => x.LastError, null),
            cancellationToken: ct);

    public Task MarkRetryAsync(Guid id, int attempts, DateTime nextAttemptAtUtc, string error, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id,
            Builders<CentralAuditOutboxRecord>.Update
                .Set(x => x.Attempts, attempts)
                .Set(x => x.NextAttemptAtUtc, nextAttemptAtUtc)
                .Set(x => x.LastError, error),
            cancellationToken: ct);

    public Task MarkRejectedAsync(Guid id, int attempts, string error, CancellationToken ct) =>
        _collection.UpdateOneAsync(
            x => x.Id == id,
            Builders<CentralAuditOutboxRecord>.Update
                .Set(x => x.Status, CentralAuditOutboxStatus.Rejected)
                .Set(x => x.Attempts, attempts)
                .Set(x => x.LastError, error),
            cancellationToken: ct);

    public async Task<CentralAuditBacklog> GetBacklogAsync(CancellationToken ct)
    {
        // MOD-0021-FU03 DL-2 (AC-27): waiting = Pending + PendingV2, the oldest of both — a waiting V2 row degrades health
        // with today's threshold (CentralAuditHealthCheck unchanged, its input changes).
        var waiting = Builders<CentralAuditOutboxRecord>.Filter.In(x => x.Status, Deliverable);
        var pending = await _collection.CountDocumentsAsync(waiting, cancellationToken: ct);
        var rejected = await _collection.CountDocumentsAsync(x => x.Status == CentralAuditOutboxStatus.Rejected, cancellationToken: ct);
        var oldest = pending == 0
            ? null
            : await _collection.Find(waiting)
                .SortBy(x => x.CreatedAtUtc)
                .Project(x => (DateTime?)x.CreatedAtUtc)
                .FirstOrDefaultAsync(ct);
        return new CentralAuditBacklog(pending, oldest, rejected);
    }

    public Task CreateIndexesAsync(CancellationToken ct) =>
        _collection.Indexes.CreateManyAsync(
            [
                // The dispatcher's queue read — cross-tenant by nature (one queue per service), like Platform's
                // ix_audit_outbox_status_next_attempt.
                new CreateIndexModel<CentralAuditOutboxRecord>(
                    Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.Status).Ascending(x => x.NextAttemptAtUtc),
                    new CreateIndexOptions { Name = "ix_central_audit_outbox_status_next_attempt" }),
                // Tenant-first (mongo-indexing.md): "what did this tenant's commands queue", like ix_audit_outbox_tenant_created.
                new CreateIndexModel<CentralAuditOutboxRecord>(
                    Builders<CentralAuditOutboxRecord>.IndexKeys.Ascending(x => x.TenantId).Descending(x => x.CreatedAtUtc),
                    new CreateIndexOptions { Name = "ix_central_audit_outbox_tenant_created" })
            ],
            ct);

    /// <summary>
    /// The row's BSON shape belongs to this package, not to the host service: services register different global Guid
    /// serializers, and a row one service writes must read the same everywhere. Guids are strings, enums their names.
    /// </summary>
    internal static void EnsureClassMap()
    {
        lock (MapGate)
        {
            if (BsonClassMap.IsClassMapRegistered(typeof(CentralAuditOutboxRecord)))
            {
                return;
            }

            // Strings, not BSON UUIDs: driver 2.x in its default V2 GUID mode writes a UUID with the writer's legacy
            // representation (CSUUID) whatever the member serializer says, and filters rendered with the member serializer then
            // match nothing (measured 2026-10-14 in Inventory: confirmation updates found no row). A string is the same everywhere.
            var guid = new GuidSerializer(BsonType.String);
            var nullableGuid = new NullableSerializer<Guid>(guid);
            var utc = new DateTimeSerializer(DateTimeKind.Utc);
            BsonClassMap.RegisterClassMap<CentralAuditOutboxRecord>(map =>
            {
                map.AutoMap();
                map.SetIgnoreExtraElements(true);
                map.MapIdMember(x => x.Id).SetSerializer(guid);
                map.MapMember(x => x.TenantId).SetSerializer(guid);
                map.MapMember(x => x.CorrelationId).SetSerializer(guid);
                map.MapMember(x => x.CompanyId).SetSerializer(nullableGuid);
                map.MapMember(x => x.ActorId).SetSerializer(nullableGuid);
                map.MapMember(x => x.EntityId).SetSerializer(nullableGuid);
                map.MapMember(x => x.OccurredAtUtc).SetSerializer(utc);
                map.MapMember(x => x.NextAttemptAtUtc).SetSerializer(utc);
                map.MapMember(x => x.CreatedAtUtc).SetSerializer(utc);
                map.MapMember(x => x.DeliveredAtUtc).SetSerializer(new NullableSerializer<DateTime>(utc));
                map.MapMember(x => x.Status).SetSerializer(new EnumSerializer<CentralAuditOutboxStatus>(BsonType.String));
            });
        }
    }
}
