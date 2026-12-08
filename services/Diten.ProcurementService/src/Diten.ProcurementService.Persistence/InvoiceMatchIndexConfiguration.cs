using Diten.ProcurementService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence;

/// <summary>
/// Invoice (invoices) + MatchException (match_exceptions) collection index tanımları (MOD-0143 §4). Tenant-first
/// indexing (mongo-indexing.md DB-001): her index TenantId (+ LegalEntityId) ile başlar. InvoiceId/IdempotencyKey ve
/// (SupplierId+InvoiceNumber) duplicate anahtarı tenant+LE bazında unique.
/// </summary>
public static class InvoiceMatchIndexConfiguration
{
    public const string InvoiceCollectionName = "invoices";
    public const string MatchExceptionCollectionName = "match_exceptions";
    public const string IdempotencyKeyIndexName = "ux_tenant_le_idempotencykey";
    public const string ResolveKeyIndexName = "ux_tenant_le_resolvekey";

    public static IReadOnlyList<CreateIndexModel<Invoice>> BuildInvoice()
    {
        var b = Builders<Invoice>.IndexKeys;

        return new List<CreateIndexModel<Invoice>>
        {
            // Compound tenant+LE — her sorgunun giriş filtresi (COLLSCAN önleme).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId),
                new CreateIndexOptions { Name = "ix_tenant_le" }),

            // InvoiceId public code — tenant+LE bazında unique.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.InvoiceId),
                new CreateIndexOptions { Name = "ux_tenant_le_invoiceid", Unique = true }),

            // Duplicate anahtarı: (SupplierId+InvoiceNumber) tenant+LE bazında unique → 409 DUPLICATE_INVOICE.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.SupplierId).Ascending(x => x.InvoiceNumber),
                new CreateIndexOptions { Name = "ux_tenant_le_supplier_invoicenumber", Unique = true }),

            // Idempotency-Key — tenant+LE bazında unique (replay-safe capture). F-1 (MOD-0143 DL-6): bileşik indekste Sparse
            // açık null değerleri de dizinler (TenantId var) → şirket başına anahtarsız tek fatura kalırdı. Yalnız dolu
            // (string) anahtarlar benzersizdir; partial indekste $ne yasak, `$type: string` kullanılır.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.IdempotencyKey),
                new CreateIndexOptions<Invoice>
                {
                    Name = IdempotencyKeyIndexName,
                    Unique = true,
                    PartialFilterExpression = Builders<Invoice>.Filter.Type(x => x.IdempotencyKey, BsonType.String)
                }),

            // supplierId filtresi (liste).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.SupplierId),
                new CreateIndexOptions { Name = "ix_tenant_le_supplierid" }),

            // Status filtresi (liste).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_tenant_le_status" })
        };
    }

    public static IReadOnlyList<CreateIndexModel<MatchException>> BuildMatchException()
    {
        var b = Builders<MatchException>.IndexKeys;

        return new List<CreateIndexModel<MatchException>>
        {
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId),
                new CreateIndexOptions { Name = "ix_tenant_le" }),

            // ExceptionId public code — tenant+LE bazında unique.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ExceptionId),
                new CreateIndexOptions { Name = "ux_tenant_le_exceptionid", Unique = true }),

            // reasonCode filtresi (listMatchExceptions reasonCode).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ReasonCode),
                new CreateIndexOptions { Name = "ix_tenant_le_reasoncode" }),

            // Status filtresi (Open kuyruğu).
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Status),
                new CreateIndexOptions { Name = "ix_tenant_le_status" }),

            // Resolve Idempotency-Key — tenant+LE bazında unique (replay-safe). F-1: Sparse yerine partial (yalnız string
            // iken) — anahtarsız istisnalar (eşleşmeden doğanlar) benzersizliğe girmez; bir şirkette çok sayıda olabilir.
            new(
                b.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ResolveIdempotencyKey),
                new CreateIndexOptions<MatchException>
                {
                    Name = ResolveKeyIndexName,
                    Unique = true,
                    PartialFilterExpression = Builders<MatchException>.Filter.Type(x => x.ResolveIdempotencyKey, BsonType.String)
                })
        };
    }

    public static async Task EnsureIndexesAsync(IMongoDatabase database, CancellationToken ct = default)
    {
        var invoices = database.GetCollection<Invoice>(InvoiceCollectionName);
        await DropLegacySparseIndexAsync(invoices, IdempotencyKeyIndexName, ct);
        await invoices.Indexes.CreateManyAsync(BuildInvoice(), ct);

        var exceptions = database.GetCollection<MatchException>(MatchExceptionCollectionName);
        await DropLegacySparseIndexAsync(exceptions, ResolveKeyIndexName, ct);
        await exceptions.Indexes.CreateManyAsync(BuildMatchException(), ct);
    }

    /// <summary>
    /// F-1 göçü: eski tanım (<c>sparse</c>, partialFilterExpression yok) aynı adla duruyorsa düşürülür; ardından yeni tanım
    /// kurulur (aksi halde IndexOptionsConflict). Yalnız indeks düşer, belge silinmez; yeni tanım eskisinden gevşektir,
    /// mevcut veri yeni indekse her zaman uyar. Yeni tanımlı indekse dokunulmaz (idempotent).
    /// </summary>
    private static async Task DropLegacySparseIndexAsync<T>(IMongoCollection<T> collection, string indexName, CancellationToken ct)
    {
        List<BsonDocument> existing;
        try
        {
            existing = await (await collection.Indexes.ListAsync(ct)).ToListAsync(ct);
        }
        catch (MongoCommandException e) when (e.CodeName == "NamespaceNotFound")
        {
            return;   // koleksiyon henüz yok — yeni tanımla kurulacak
        }

        var legacy = existing.Any(i => i["name"].AsString == indexName && !i.Contains("partialFilterExpression"));
        if (legacy)
        {
            try
            {
                await collection.Indexes.DropOneAsync(indexName, ct);
            }
            catch (MongoCommandException e) when (e.CodeName == "IndexNotFound")
            {
                // başka bir örnek aynı göçü yaptı — sorun yok
            }
        }
    }
}
