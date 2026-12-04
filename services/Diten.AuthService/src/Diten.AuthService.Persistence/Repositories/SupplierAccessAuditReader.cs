using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using MongoDB.Driver;

namespace Diten.AuthService.Persistence.Repositories;

/// <summary>
/// MOD-0360-FU01 §21 — reads the supplier access history from <c>authAuditLogs</c>. <c>Find</c> only; every filter
/// starts with the tenant.
/// </summary>
public sealed class SupplierAccessAuditReader : ISupplierAccessAuditReader
{
    private readonly IMongoCollection<SupplierAccessAuditRow> _collection;

    public SupplierAccessAuditReader(IMongoDatabase database)
    {
        // Majority: a row this reader reports is a row that survives a failover.
        _collection = database.GetCollection<SupplierAccessAuditRow>(SupplierAccessAuditWriter.CollectionName)
            .WithReadConcern(ReadConcern.Majority)
            .WithReadPreference(ReadPreference.Primary);
    }

    public async Task<IReadOnlyList<SupplierAccessAuditRecord>> GetHistoryAsync(Guid tenantId, Guid bindingId, CancellationToken ct)
    {
        var filter = Builders<SupplierAccessAuditRow>.Filter.And(
            Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.TenantId, tenantId),
            Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.BindingId, bindingId));

        var rows = await _collection.Find(filter)
            .Sort(Builders<SupplierAccessAuditRow>.Sort.Ascending(x => x.OccurredAtTicks))
            .ToListAsync(ct);

        return rows.Select(ToRecord).ToArray();
    }

    public async Task<bool> OutcomeRecordedAsync(Guid tenantId, Guid outcomeAuditId, CancellationToken ct)
    {
        var filter = Builders<SupplierAccessAuditRow>.Filter.And(
            Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.TenantId, tenantId),
            Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.Id, outcomeAuditId),
            Builders<SupplierAccessAuditRow>.Filter.Eq(x => x.Phase, SupplierAccessAuditEvents.PhaseOutcome));

        return await _collection.CountDocumentsAsync(filter, new CountOptions { Limit = 1 }, ct) == 1;
    }

    private static SupplierAccessAuditRecord ToRecord(SupplierAccessAuditRow row) => new(
        row.Id,
        row.AttemptId,
        row.EventName,
        row.Phase,
        row.TenantId,
        row.UserId,
        row.EntityType,
        row.EntityId,
        row.BindingId,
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
