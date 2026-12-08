using MongoDB.Bson.Serialization.Attributes;

namespace Diten.SafetyStockService.Persistence;

/// <summary>
/// §23.3 completion marker of the one-time K1 migration (collection <c>safety_stock_migrations</c>, id
/// <c>K1-approved-to-active</c>). <see cref="StartedAtUtc"/> is written once and never changes on a retry.
/// </summary>
public sealed class SafetyStockMigrationDocument
{
    [BsonId] public string Id { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public long ConvertedCount { get; set; }
    public int HeldSeriesCount { get; set; }
    public int HeldRecordCount { get; set; }
}

/// <summary>
/// §23.3 per-series migration hold (collection <c>manual_quantity_migration_holds</c>). No quantity and no personal data;
/// it is never deleted — a successful retry closes it with <see cref="ClearedAtUtc"/>.
/// </summary>
public sealed class ManualQuantityMigrationHoldDocument
{
    [BsonId] public string Id { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string LegalEntityId { get; set; } = string.Empty;
    public string SkuId { get; set; } = string.Empty;
    public string WarehouseId { get; set; } = string.Empty;
    public List<HeldQuantityRange> Records { get; set; } = [];
    public string ReasonCode { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ClearedAtUtc { get; set; }
}

public sealed class HeldQuantityRange
{
    public string QuantityId { get; set; } = string.Empty;
    public DateTime EffectiveFromUtc { get; set; }
    public DateTime EffectiveUntilUtc { get; set; }
}
