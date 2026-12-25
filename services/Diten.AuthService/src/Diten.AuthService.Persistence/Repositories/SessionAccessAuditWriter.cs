using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SessionRevocation;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU02 §21 — a row of the session access history as it is stored in <c>authAuditLogs</c>: the fields every Auth
/// audit row has (<c>EventName</c>, <c>UserId</c> = the actor, <c>TenantId</c>, <c>Metadata</c>, <c>OccurredAt</c>, the
/// entity-base stamps), plus <c>EntityType</c> / <c>EntityId</c>, the accounts whose history shows it, the attempt it
/// belongs to and its phase. The other readers of the collection ignore the extra elements.
/// </summary>
[BsonIgnoreExtraElements]
internal sealed class SessionAccessAuditRow
{
    [BsonId]
    public Guid Id { get; set; }

    public string EventName { get; set; } = string.Empty;
    /// <summary>The actor; <see cref="Guid.Empty"/> when the request carried none (the collection's other readers need a Guid).</summary>
    public Guid UserId { get; set; }
    public Guid TenantId { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset OccurredAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public string CreatedBy { get; set; } = SessionAccessAuditWriter.WrittenBy;
    public bool IsDeleted { get; set; }

    public string EntityType { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public List<Guid> SubjectUserIds { get; set; } = [];
    public Guid AttemptId { get; set; }
    public string Phase { get; set; } = string.Empty;

    /// <summary>UTC ticks of <see cref="OccurredAt"/> — the order the history is read in.</summary>
    public long OccurredAtTicks { get; set; }
}

/// <summary>
/// MOD-0360-FU02 §21 — writes the session access history (trail <c>auth-oturum-erisim-gecmisi</c>) into
/// <c>authAuditLogs</c>. Insert only: no update, no delete. Both rows are create-if-absent under the caller's id (the rule of
/// <c>IAuthAuditService.WriteOnceAsync</c>); a store that does not acknowledge the insert is
/// <see cref="SessionAccessAuditUnavailableException"/> and the command that asked stops.
/// </summary>
public sealed class SessionAccessAuditWriter : ISessionAccessAuditWriter
{
    public const string CollectionName = "authAuditLogs";
    public const string WrittenBy = "auth-service";

    private readonly IMongoCollection<SessionAccessAuditRow> _rows;

    public SessionAccessAuditWriter(IMongoDatabase database)
    {
        // Acknowledged by a majority: a write-ahead row that one node could lose is not a row.
        _rows = database.GetCollection<SessionAccessAuditRow>(CollectionName).WithWriteConcern(WriteConcern.WMajority);
    }

    public Task<bool> WriteAttemptOnceAsync(SessionAccessAuditEntry attempt, CancellationToken ct) =>
        InsertOnceAsync(ToRow(attempt, SessionRevocationAuditEvents.PhaseAttempt), ct);

    public Task<bool> WriteOutcomeOnceAsync(SessionAccessAuditEntry outcome, CancellationToken ct) =>
        InsertOnceAsync(ToRow(outcome, SessionRevocationAuditEvents.PhaseOutcome), ct);

    private async Task<bool> InsertOnceAsync(SessionAccessAuditRow row, CancellationToken ct)
    {
        try
        {
            // Insert only: the id is the document's _id, which MongoDB keeps unique on every collection.
            await _rows.InsertOneAsync(row, cancellationToken: ct);
            return true;
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            // "Already recorded" only if the row with THIS id is really there.
            try
            {
                var recorded = await _rows.CountDocumentsAsync(
                    Builders<SessionAccessAuditRow>.Filter.Eq(x => x.Id, row.Id), new CountOptions { Limit = 1 }, ct);
                if (recorded == 1) return false;
            }
            catch (Exception inner) when (IsStoreFailure(inner, ct))
            {
                throw new SessionAccessAuditUnavailableException("The session access audit row could not be confirmed.", inner);
            }

            throw new SessionAccessAuditUnavailableException("The session access audit row could not be written.", exception);
        }
        catch (Exception exception) when (IsStoreFailure(exception, ct))
        {
            throw new SessionAccessAuditUnavailableException("The session access audit row could not be written.", exception);
        }
    }

    private static bool IsStoreFailure(Exception exception, CancellationToken ct) =>
        exception is MongoException or TimeoutException
        || (exception is OperationCanceledException && !ct.IsCancellationRequested);

    private static SessionAccessAuditRow ToRow(SessionAccessAuditEntry entry, string phase)
    {
        if (entry.AuditId == Guid.Empty) throw new ArgumentException("An audit id is required.", nameof(entry));
        if (entry.AttemptId == Guid.Empty) throw new ArgumentException("An attempt id is required.", nameof(entry));
        if (entry.TenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(entry));

        var now = DateTimeOffset.UtcNow;
        return new SessionAccessAuditRow
        {
            Id = entry.AuditId,
            EventName = entry.EventName,
            UserId = entry.ActorUserId ?? Guid.Empty,
            TenantId = entry.TenantId,
            Metadata = JsonSerializer.Serialize(entry.Details),
            OccurredAt = now,
            CreatedAt = now,
            EntityType = entry.EntityType,
            EntityId = entry.EntityId,
            SubjectUserIds = entry.SubjectUserIds.Distinct().ToList(),
            AttemptId = entry.AttemptId,
            Phase = phase,
            OccurredAtTicks = now.UtcTicks
        };
    }
}
