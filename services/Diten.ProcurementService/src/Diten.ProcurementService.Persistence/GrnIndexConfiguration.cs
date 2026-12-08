using Diten.ProcurementService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence;

/// <summary>
/// Goods Receipt (goods_receipts) collection index tanımları (MOD-0142 §4). Tenant-first indexing
/// (mongo-indexing.md DB-001): her index TenantId (+ LegalEntityId) ile başlar. GrnId ve IdempotencyKey tenant+LE
/// bazında unique (replay-safe create).
/// </summary>
public static class GrnIndexConfiguration
{
    public const string GrnCollectionName = "goods_receipts";

    public static IReadOnlyList<CreateIndexModel<GoodsReceipt>> BuildGrn()
    {
        var b = Builders<GoodsReceipt>.IndexKeys;

        return new List<CreateIndexModel<GoodsReceipt>>
        {
            // Compound tenant+LE — her sorgunun giriş filtresi (COLLSCAN önleme).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId),
                new CreateIndexOptions { Name = "ix_tenant_le" }),

            // GrnId public code — tenant+LE bazında unique.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.GrnId),
                new CreateIndexOptions { Name = "ux_tenant_le_grnid", Unique = true }),

            // Idempotency-Key — tenant+LE bazında unique (replay-safe; mükerrer INVENTORY post önlenir). Sparse:
            // yalnız key taşıyan dokümanlar unique kısıtına girer (null'lar çakışmaz).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.IdempotencyKey),
                new CreateIndexOptions { Name = "ux_tenant_le_idempotencykey", Unique = true, Sparse = true }),

            // poId filtresi (GetGrnList poId).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PoId),
                new CreateIndexOptions { Name = "ix_tenant_le_poid" }),

            // Status filtresi (GetGrnList status).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_tenant_le_status" })
        };
    }

    public static async Task EnsureIndexesAsync(IMongoDatabase database, CancellationToken ct = default)
    {
        var goodsReceipts = database.GetCollection<GoodsReceipt>(GrnCollectionName);
        await goodsReceipts.Indexes.CreateManyAsync(BuildGrn(), ct);

        // MOD-0142 DL-6 §8 (e): the receipt guard — one document per tenant + company + purchase order.
        await database.GetCollection<GrnPoReceiptGuard>(ReceiptGuardCollectionName).Indexes.CreateManyAsync(BuildReceiptGuard(), ct);
    }

    // ── MOD-0142 DL-6 (sipariş bağı; §8 (e), X-1) ────────────────────────────────────────────────────────────────────

    /// <summary>The GRN's own receipt guard collection (§5: <c>grn_po_receipt_guards</c>); no order data is kept here.</summary>
    public const string ReceiptGuardCollectionName = "grn_po_receipt_guards";

    public const string ReceiptGuardUniqueIndexName = "ux_tenant_le_poid";

    public static IReadOnlyList<CreateIndexModel<GrnPoReceiptGuard>> BuildReceiptGuard()
    {
        var b = Builders<GrnPoReceiptGuard>.IndexKeys;
        return new List<CreateIndexModel<GrnPoReceiptGuard>>
        {
            // Tenant-first, unique: a second concurrent FIRST receipt of the same order is refused (duplicate key → 409).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PoId),
                new CreateIndexOptions { Name = ReceiptGuardUniqueIndexName, Unique = true })
        };
    }
}

/// <summary>
/// MOD-0142 DL-6 §8 (e) — the receipt guard of one purchase order: only a <see cref="Version"/> that every receipt against the
/// order writes, version-conditional, in the transaction of its Draft. It carries no quantity (no shadow stock) and is read
/// by the GRN repository only. The id is the scope itself (tenant | company | poId), so two guards of one order cannot exist.
/// </summary>
public sealed class GrnPoReceiptGuard
{
    [MongoDB.Bson.Serialization.Attributes.BsonId]
    public string Id { get; set; } = string.Empty;

    [MongoDB.Bson.Serialization.Attributes.BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public Guid TenantId { get; set; }

    [MongoDB.Bson.Serialization.Attributes.BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public Guid LegalEntityId { get; set; }

    public string PoId { get; set; } = string.Empty;

    public int Version { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public static string IdOf(Guid tenantId, Guid legalEntityId, string poId) => $"{tenantId:D}|{legalEntityId:D}|{poId}";
}
