using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU02 §21 — reads the session access history from <c>authAuditLogs</c>. <c>Find</c> only; every filter starts
/// with the tenant.
/// </summary>
public sealed class SessionAccessAuditReader : ISessionAccessAuditReader
{
    private readonly IMongoCollection<SessionAccessAuditRow> _rows;

    public SessionAccessAuditReader(IMongoDatabase database)
    {
        // Majority: a row this reader reports is a row that survives a failover.
        _rows = database.GetCollection<SessionAccessAuditRow>(SessionAccessAuditWriter.CollectionName)
            .WithReadConcern(ReadConcern.Majority)
            .WithReadPreference(ReadPreference.Primary);
    }

    public async Task<IReadOnlyList<SessionAccessAuditRecord>> GetUserHistoryAsync(Guid tenantId, Guid userId, CancellationToken ct)
    {
        var f = Builders<SessionAccessAuditRow>.Filter;
        var filter = f.And(
            f.Eq(x => x.TenantId, tenantId),
            f.AnyEq(x => x.SubjectUserIds, userId));

        var rows = await _rows.Find(filter)
            .Sort(Builders<SessionAccessAuditRow>.Sort.Ascending(x => x.OccurredAtTicks))
            .ToListAsync(ct);

        return rows.Select(ToRecord).ToArray();
    }

    private static SessionAccessAuditRecord ToRecord(SessionAccessAuditRow row) => new(
        row.Id,
        row.AttemptId,
        row.EventName,
        row.Phase,
        row.TenantId,
        row.UserId == Guid.Empty ? null : row.UserId,
        row.EntityType,
        row.EntityId,
        row.OccurredAt,
        ReadDetails(row.Metadata));

    private static IReadOnlyDictionary<string, object?> ReadDetails(string metadata)
    {
        var details = new Dictionary<string, object?>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(metadata)) return details;

        using var document = JsonDocument.Parse(metadata);
        if (document.RootElement.ValueKind != JsonValueKind.Object) return details;

        foreach (var property in document.RootElement.EnumerateObject())
        {
            details[property.Name] = property.Value.ValueKind switch
            {
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null or JsonValueKind.Undefined => null,
                JsonValueKind.Number => property.Value.TryGetInt64(out var whole) ? whole : property.Value.GetDouble(),
                _ => property.Value.GetRawText()
            };
        }

        return details;
    }
}
