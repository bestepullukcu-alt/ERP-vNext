using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Repositories;

/// <summary>
/// Goods Receipt (GRN) Mongo repository (MOD-0142). HER sorgu Tenant + LegalEntity + IsDeleted=false ile filtrelenir
/// (multi-tenancy.md hard rules; cross-tenant/LE → boş sonuç → handler 404). Soft-delete zorunlu; hard delete YOK.
/// State geçişi (reverse) optimistic concurrency: Version filtresi + increment. GRN hiçbir stok balance PERSIST
/// ETMEZ — yalnız mal-kabul dokümanı + INVENTORY transaction referansı (no-shadow-stock; envanter SoR MOD-0173).
/// </summary>
public sealed class GrnRepository : IGrnRepository
{
    private readonly IMongoCollection<GoodsReceipt> _goodsReceipts;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;
    private readonly IMongoClient _client;

    public GrnRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _client = database.Client;
        _goodsReceipts = database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);
        _tenantId = tenantContext.TenantId;
        _legalEntityId = tenantContext.LegalEntityId;
    }

    public async Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(string? poId = null, GrnStatus? status = null, CancellationToken cancellationToken = default)
    {
        var filter = TenantFilter();
        if (!string.IsNullOrWhiteSpace(poId))
        {
            filter &= Builders<GoodsReceipt>.Filter.Eq(x => x.PoId, poId);
        }
        if (status.HasValue)
        {
            filter &= Builders<GoodsReceipt>.Filter.Eq(x => x.Status, status.Value);
        }
        return await _goodsReceipts.Find(filter).SortBy(x => x.GrnId).ToListAsync(cancellationToken);
    }

    /// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5): server-mode page / export read over <see cref="TenantFilter"/>.</summary>
    public Task<ServerListPage<GoodsReceipt>> ListPageAsync(GrnListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default)
    {
        var filter = ServerListMongo.Search<GoodsReceipt>(criteria.Search, nameof(GoodsReceipt.GrnId), nameof(GoodsReceipt.PoId));
        if (!string.IsNullOrWhiteSpace(criteria.PoId))
            filter &= Builders<GoodsReceipt>.Filter.Eq(x => x.PoId, criteria.PoId);
        if (criteria.Statuses.Count > 0)
            filter &= Builders<GoodsReceipt>.Filter.In(x => x.Status, criteria.Statuses);

        var element = order.Key switch
        {
            "grnId" => "GrnId",
            "poId" => "PoId",
            "receivedAt" => "ReceivedAt.0",
            "status" => "Status",
            _ => throw new ArgumentOutOfRangeException(nameof(order), order.Key, "Not a Grn list key.")
        };
        return ServerListMongo.PageAsync(_goodsReceipts, TenantFilter(), filter, ServerListMongo.Sort<GoodsReceipt>(element, order.Descending),
            window, cancellationToken);
    }

    public async Task<GoodsReceipt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, id));
        return await _goodsReceipts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GoodsReceipt?> GetByGrnIdAsync(string grnId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.GrnId, grnId));
        return await _goodsReceipts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GoodsReceipt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _goodsReceipts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GoodsReceipt> CreateAsync(GoodsReceipt entity, CancellationToken cancellationToken = default)
    {
        // Tenant + LE server-side set edilir; asla payload'dan.
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _goodsReceipts.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(GoodsReceipt entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        // Tenant + LE server-side set edilir. Cross-LE update filtre dışı kalır → ModifiedCount=0.
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, entity.Id),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;
        var result = await _goodsReceipts.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    // ── MOD-0142-FU01 (DL-1) ────────────────────────────────────────────────────────────────────────────────────────

    public async Task<GoodsReceipt?> GetByIdempotencyKeyIncludingDeletedAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            ScopeFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _goodsReceipts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GoodsReceipt?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            ScopeFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, id));
        return await _goodsReceipts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<GoodsReceipt> CreateDraftAsync(GoodsReceipt entity, CancellationToken cancellationToken = default)
    {
        try
        {
            return await CreateAsync(entity, cancellationToken);
        }
        catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey
                                             && ex.Message.Contains("ux_tenant_le_idempotencykey", StringComparison.Ordinal))
        {
            throw new GrnIdempotencyKeyConflictException(ex);
        }
    }

    public async Task<GoodsReceipt?> TryAcquireClaimAsync(
        Guid id, int expectedVersion, DateTimeOffset now, DateTimeOffset claimExpiresAt, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, id),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Version, expectedVersion),
            ClaimFree(now));

        var update = Builders<GoodsReceipt>.Update
            .Set(x => x.ClaimToken, Guid.NewGuid().ToString("D"))
            .Set(x => x.ClaimExpiresAt, claimExpiresAt)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow)
            .Inc(x => x.Version, 1);

        return await _goodsReceipts.FindOneAndUpdateAsync(
            filter,
            update,
            new FindOneAndUpdateOptions<GoodsReceipt> { ReturnDocument = ReturnDocument.After },
            cancellationToken);
    }

    public async Task<bool> SaveClaimedAsync(
        GoodsReceipt entity, int expectedVersion, string claimToken, bool enlistCentralAudit, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, entity.Id),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Version, expectedVersion),
            Builders<GoodsReceipt>.Filter.Eq(x => x.ClaimToken, claimToken));

        entity.Version = expectedVersion + 1;
        try
        {
            bool written;
            if (enlistCentralAudit)
            {
                // The final state write and the command's central-audit row commit together or not at all (AC-24).
                written = await InTransactionAsync(entity.Id, async (s, ct) =>
                    (await _goodsReceipts.ReplaceOneAsync(s, filter, entity, cancellationToken: ct)).ModifiedCount > 0, cancellationToken);
            }
            else
            {
                written = (await _goodsReceipts.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken)).ModifiedCount > 0;
            }

            if (!written)
            {
                entity.Version = expectedVersion;
            }

            return written;
        }
        catch
        {
            entity.Version = expectedVersion;
            throw;
        }
    }

    public Task<bool> DeleteConditionalAsync(Guid id, int expectedVersion, DateTimeOffset now, CancellationToken cancellationToken = default)
        => InTransactionAsync(id, async (s, ct) =>
            (await _goodsReceipts.UpdateOneAsync(s, DeletableFilter(id, expectedVersion, now), SoftDelete(), cancellationToken: ct)).ModifiedCount > 0,
            cancellationToken);

    public async Task<bool> BulkDeleteConditionalAsync(
        IReadOnlyList<(Guid Id, int ExpectedVersion)> targets, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        if (targets.Count == 0)
        {
            return false;
        }

        try
        {
            return await InTransactionAsync(null, async (s, ct) =>
            {
                long modified = 0;
                foreach (var (id, expectedVersion) in targets)
                {
                    modified += (await _goodsReceipts.UpdateOneAsync(s, DeletableFilter(id, expectedVersion, now), SoftDelete(), cancellationToken: ct)).ModifiedCount;
                }

                // WP F-5: one target that did not take the write undoes them all.
                if (modified < targets.Count)
                {
                    throw new BulkDeleteIncompleteException();
                }

                return true;
            }, cancellationToken);
        }
        catch (BulkDeleteIncompleteException)
        {
            return false;
        }
    }

    public Task<bool> ResolveCompensationAsync(
        Guid id, int expectedVersion, DateTimeOffset now, string resolvedBy, string note, CancellationToken cancellationToken = default)
    {
        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, id),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Version, expectedVersion),
            Builders<GoodsReceipt>.Filter.Eq(x => x.PostingState, (GrnPostingState?)GrnPostingState.CompensationBlocked),
            ClaimFree(now));

        var update = Builders<GoodsReceipt>.Update
            .Set(x => x.PostingState, (GrnPostingState?)GrnPostingState.ManuallyResolved)
            .Set(x => x.ResolvedBy, resolvedBy)
            .Set(x => x.ResolvedAt, (DateTimeOffset?)now)
            .Set(x => x.ResolutionNote, note)
            .Set(x => x.ClaimToken, null)
            .Set(x => x.ClaimExpiresAt, null)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow)
            .Inc(x => x.Version, 1);

        return InTransactionAsync(id, async (s, ct) =>
            (await _goodsReceipts.UpdateOneAsync(s, filter, update, cancellationToken: ct)).ModifiedCount > 0, cancellationToken);
    }

    /// <summary>
    /// The one transaction of this repository: the write, then — only when it wrote — the running marked command's
    /// central-audit row in the SAME transaction (BL-501; no marked command → no-op). An outbox failure aborts the write.
    /// </summary>
    private async Task<bool> InTransactionAsync(Guid? entityId, Func<IClientSessionHandle, CancellationToken, Task<bool>> write, CancellationToken cancellationToken)
    {
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        return await session.WithTransactionAsync(async (s, ct) =>
        {
            var written = await write(s, ct);
            if (written)
            {
                await CentralAuditTransaction.EnlistAsync(s, entityId, ct);
            }

            return written;
        }, cancellationToken: cancellationToken);
    }

    /// <summary>WP F-1: tenant filter + id + version + deletable state + lease empty or expired.</summary>
    private FilterDefinition<GoodsReceipt> DeletableFilter(Guid id, int expectedVersion, DateTimeOffset now)
    {
        var f = Builders<GoodsReceipt>.Filter;
        var deletableState = f.Or(
            f.In(x => x.PostingState, new GrnPostingState?[] { GrnPostingState.NotStarted, GrnPostingState.Compensated }),
            f.Eq(x => x.PostingState, (GrnPostingState?)null));

        return f.And(
            TenantFilter(),
            f.Eq(x => x.Id, id),
            f.Eq(x => x.Version, expectedVersion),
            f.Eq(x => x.Status, GrnStatus.Draft),
            deletableState,
            ClaimFree(now));
    }

    private static UpdateDefinition<GoodsReceipt> SoftDelete()
        => Builders<GoodsReceipt>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow)
            .Inc(x => x.Version, 1);

    /// <summary>§8.2 step 2b: no lease, or one whose time has passed.</summary>
    private static FilterDefinition<GoodsReceipt> ClaimFree(DateTimeOffset now)
        => Builders<GoodsReceipt>.Filter.Or(
            Builders<GoodsReceipt>.Filter.Eq(x => x.ClaimExpiresAt, (DateTimeOffset?)null),
            Builders<GoodsReceipt>.Filter.Lte(x => x.ClaimExpiresAt, (DateTimeOffset?)now));

    /// <summary>Tenant + LegalEntity WITHOUT the soft-delete filter — only for the two "including deleted" reads.</summary>
    private FilterDefinition<GoodsReceipt> ScopeFilter()
        => Builders<GoodsReceipt>.Filter.And(
            Builders<GoodsReceipt>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<GoodsReceipt>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId));

    private sealed class BulkDeleteIncompleteException : Exception
    {
    }

    /// <summary>Tenant + LegalEntity + IsDeleted=false — her sorgunun zorunlu giriş filtresi.</summary>
    private FilterDefinition<GoodsReceipt> TenantFilter()
        => Builders<GoodsReceipt>.Filter.And(
            Builders<GoodsReceipt>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<GoodsReceipt>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<GoodsReceipt>.Filter.Eq(x => x.IsDeleted, false));
}
