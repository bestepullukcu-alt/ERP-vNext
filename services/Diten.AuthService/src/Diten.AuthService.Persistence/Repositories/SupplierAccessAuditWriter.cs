using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU01 §21 — a row of the supplier access history as it is stored in <c>authAuditLogs</c>: the fields every
/// Auth audit row has (<c>EventName</c>, <c>UserId</c> = the actor, <c>TenantId</c>, <c>Metadata</c>,
/// <c>OccurredAt</c>, the entity-base stamps), plus what makes the history readable per record — <c>EntityType</c>,
/// <c>EntityId</c>, the binding it is shown under, the attempt it belongs to and its phase. The other readers of the
/// collection ignore the extra elements (the service's IgnoreExtraElements convention).
/// </summary>
[BsonIgnoreExtraElements]
internal sealed class SupplierAccessAuditRow
{
    [BsonId]
    public Guid Id { get; set; }

    public string EventName { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset OccurredAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = SupplierAccessAuditWriter.WrittenBy;
    public bool IsDeleted { get; set; }

    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public Guid BindingId { get; set; }
    public Guid AttemptId { get; set; }
    public string Phase { get; set; } = string.Empty;

    /// <summary>UTC ticks of <see cref="OccurredAt"/> — the order the history is read in.</summary>
    public long OccurredAtTicks { get; set; }
}

/// <summary>
/// MOD-0360-FU01 §21 — writes the supplier access history (trail <c>auth-tedarikci-erisim-gecmisi</c>) into
/// <c>authAuditLogs</c>. Insert only: no update, no delete.
///
/// <para>The attempt row is write-ahead and create-if-absent under the caller's id — the rule of
/// <c>IAuthAuditService.WriteOnceAsync</c>, restated here because that member cannot carry the entity fields the
/// history is read by. A store that does not acknowledge the insert is <see cref="SupplierAccessAuditUnavailableException"/>:
/// the command that asked stops.</para>
///
/// <para><see cref="InsertOutcomeAsync"/> is the binding repository's: it writes the outcome row in the caller's Mongo
/// session, i.e. in the SAME transaction as the business write.</para>
/// </summary>
public sealed class SupplierAccessAuditWriter : ISupplierAccessAuditWriter
{
    public const string CollectionName = "authAuditLogs";
    public const string WrittenBy = "auth-service";

    private readonly IMongoCollection<SupplierAccessAuditRow> _collection;

    public SupplierAccessAuditWriter(IMongoDatabase database)
    {
        // Acknowledged by a majority: a write-ahead row that one node could lose is not a row.
        _collection = database.GetCollection<SupplierAccessAuditRow>(CollectionName).WithWriteConcern(WriteConcern.WMajority);
    }

    public Task<bool> WriteAttemptOnceAsync(SupplierAccessAuditEntry attempt, CancellationToken ct) =>
        InsertOnceAsync(ToRow(attempt, SupplierAccessAuditEvents.PhaseAttempt), ct);

    public Task<bool> WriteRefusalAsync(SupplierAccessAuditEntry refusal, CancellationToken ct) =>
        InsertOnceAsync(ToRow(refusal, SupplierAccessAuditEvents.PhaseRefusal), ct);

    /// <summary>The outcome row, inside the caller's transaction. Any failure propagates: the transaction must not commit.</summary>
    internal Task InsertOutcomeAsync(IClientSessionHandle session, SupplierAccessAuditEntry outcome, CancellationToken ct) =>
        _collection.InsertOneAsync(session, ToRow(outcome, SupplierAccessAuditEvents.PhaseOutcome), cancellationToken: ct);

    private async Task<bool> InsertOnceAsync(SupplierAccessAuditRow row, CancellationToken ct)
    {
        try
        {
            // Insert only: the id is the document's _id, which MongoDB keeps unique on every collection.
            await _collection.InsertOneAsync(row, cancellationToken: ct);
            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            // "Already recorded" only if the row with THIS id is really there.
            try
            {
                var recorded = await _collection.CountDocumentsAsync(
                    Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.Id, row.Id), new CountOptions { Limit = 1 }, ct);
                if (recorded == 1) return false;
            }
            catch (Exception inner) when (IsStoreFailure(inner, ct))
            {
                throw new SupplierAccessAuditUnavailableException("The supplier access audit row could not be confirmed.", inner);
            }

            throw new SupplierAccessAuditUnavailableException("The supplier access audit row could not be written.", exception);
        }
        catch (Exception exception) when (IsStoreFailure(exception, ct))
        {
            throw new SupplierAccessAuditUnavailableException("The supplier access audit row could not be written.", exception);
        }
    }

    private static bool IsStoreFailure(Exception exception, CancellationToken ct) =>
        exception is MongoException or TimeoutException
        || (exception is OperationCanceledException && !ct.IsCancellationRequested);

    private static SupplierAccessAuditRow ToRow(SupplierAccessAuditEntry entry, string phase)
    {
        if (entry.AuditId == Guid.Empty) throw new ArgumentException("An audit id is required.", nameof(entry));
        if (entry.TenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(entry));
        if (entry.ActorUserId == Guid.Empty) throw new ArgumentException("An actor is required.", nameof(entry));

        var now = DateTimeOffset.UtcNow;
        return new SupplierAccessAuditRow
        {
            Id = entry.AuditId,
            EventName = entry.EventName,
            UserId = entry.ActorUserId,
            TenantId = entry.TenantId,
            Metadata = JsonSerializer.Serialize(entry.Details),
            OccurredAt = now,
            CreatedAt = now,
            EntityType = entry.EntityType,
            EntityId = entry.EntityId,
            BindingId = entry.BindingId,
            AttemptId = entry.AttemptId,
            Phase = phase,
            OccurredAtTicks = now.UtcTicks
        };
    }
}
