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

    // ── MOD-0142 DL-6 (sipariş bağı; §8 (c), (e)) ───────────────────────────────────────────────────────────────────
    // The order collection is written ONLY here and ONLY Status / Version / UpdatedAt, tenant + company + live + version
    // conditional (§6: MOD-0141's files are not changed). The guard collection belongs to the GRN.

    private IMongoCollection<GrnPoReceiptGuard> Guards
        => _goodsReceipts.Database.GetCollection<GrnPoReceiptGuard>(GrnIndexConfiguration.ReceiptGuardCollectionName);

    private IMongoCollection<PurchaseOrder> PurchaseOrders
        => _goodsReceipts.Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    public async Task<int?> GetReceiptGuardVersionAsync(string poId, CancellationToken cancellationToken = default)
    {
        var guard = await Guards.Find(GuardFilter(poId)).FirstOrDefaultAsync(cancellationToken);
        return guard?.Version;
    }

    public async Task<GoodsReceipt> CreateDraftWithReceiptGuardAsync(GoodsReceipt entity, GrnReceiptGuardWrite guard, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;

        try
        {
            // §8 (e): the versions were read ONCE, outside; a driver retry of this callback (WriteConflict) re-runs only the
            // conditional writes — the expected versions no longer hold and the answer is the conflict, never a recount.
            // NO central-audit enlistment here: the command's one row is filed by the completion (FU01 CompleteAsync).
            using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
            await session.WithTransactionAsync(async (s, ct) =>
            {
                var now = DateTimeOffset.UtcNow;
                if (guard.ExpectedGuardVersion is null)
                {
                    try
                    {
                        await Guards.InsertOneAsync(s, new GrnPoReceiptGuard
                        {
                            Id = GrnPoReceiptGuard.IdOf(_tenantId, _legalEntityId, guard.PoId),
                            TenantId = _tenantId,
                            LegalEntityId = _legalEntityId,
                            PoId = guard.PoId,
                            Version = 1,
                            UpdatedAt = now
                        }, cancellationToken: ct);
                    }
                    catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
                    {
                        throw new ReceiptGuardNotTakenException();
                    }
                }
                else
                {
                    var taken = await Guards.UpdateOneAsync(s,
                        Builders<GrnPoReceiptGuard>.Filter.And(GuardFilter(guard.PoId),
                            Builders<GrnPoReceiptGuard>.Filter.Eq(x => x.Version, guard.ExpectedGuardVersion.Value)),
                        Builders<GrnPoReceiptGuard>.Update.Inc(x => x.Version, 1).Set(x => x.UpdatedAt, now),
                        cancellationToken: ct);
                    if (taken.ModifiedCount == 0)
                    {
                        throw new ReceiptGuardNotTakenException();
                    }
                }

                // H-6: the order's version + 1 at the version rule (a) read — a cancel / close written in between makes this 0.
                var order = await PurchaseOrders.UpdateOneAsync(s,
                    PurchaseOrderFilter(guard.PurchaseOrderId, guard.ExpectedPurchaseOrderVersion),
                    Builders<PurchaseOrder>.Update.Inc(x => x.Version, 1).Set(x => x.UpdatedAt, (DateTimeOffset?)now),
                    cancellationToken: ct);
                if (order.ModifiedCount == 0)
                {
                    throw new ReceiptGuardNotTakenException();
                }

                try
                {
                    await _goodsReceipts.InsertOneAsync(s, entity, cancellationToken: ct);
                }
                catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey
                                                     && ex.Message.Contains("ux_tenant_le_idempotencykey", StringComparison.Ordinal))
                {
                    // FU01's path, unchanged: the key index refused the Draft.
                    throw new GrnIdempotencyKeyConflictException(ex);
                }

                return true;
            }, cancellationToken: cancellationToken);

            return entity;
        }
        catch (ReceiptGuardNotTakenException)
        {
            throw new GrnReceiptGuardConflictException();
        }
        catch (MongoException ex) when (IsTransientConflict(ex) || IsDuplicateKeyOf(ex, GrnIndexConfiguration.ReceiptGuardUniqueIndexName))
        {
            throw new GrnReceiptGuardConflictException(ex);
        }
    }

    public async Task<bool> SaveClaimedWithPurchaseOrderAsync(
        GoodsReceipt entity, int expectedVersion, string claimToken, GrnPurchaseOrderStatusWrite purchaseOrder, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<GoodsReceipt>.Filter.And(
            TenantFilter(),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Id, entity.Id),
            Builders<GoodsReceipt>.Filter.Eq(x => x.Version, expectedVersion),
            Builders<GoodsReceipt>.Filter.Eq(x => x.ClaimToken, claimToken));

        var orderFilter = Builders<PurchaseOrder>.Filter.And(
            PurchaseOrderFilter(purchaseOrder.PurchaseOrderId, purchaseOrder.ExpectedVersion),
            Builders<PurchaseOrder>.Filter.In(x => x.Status, new[] { PoStatus.Approved, PoStatus.PartiallyReceived, PoStatus.Received }));
        var orderUpdate = Builders<PurchaseOrder>.Update
            .Set(x => x.Status, purchaseOrder.Status)
            .Inc(x => x.Version, 1)
            .Set(x => x.UpdatedAt, (DateTimeOffset?)DateTimeOffset.UtcNow);

        entity.Version = expectedVersion + 1;
        try
        {
            // The GRN's final state, the order's status / version and the command's central-audit row: one transaction.
            var written = await InTransactionAsync(entity.Id, async (s, ct) =>
            {
                if ((await _goodsReceipts.ReplaceOneAsync(s, filter, entity, cancellationToken: ct)).ModifiedCount == 0)
                {
                    return false;
                }

                if ((await PurchaseOrders.UpdateOneAsync(s, orderFilter, orderUpdate, cancellationToken: ct)).ModifiedCount == 0)
                {
                    throw new PurchaseOrderNotTakenException();
                }

                return true;
            }, cancellationToken);

            if (!written)
            {
                entity.Version = expectedVersion;
            }

            return written;
        }
        catch (PurchaseOrderNotTakenException)
        {
            entity.Version = expectedVersion;
            throw new GrnPurchaseOrderWriteConflictException();
        }
        catch (MongoException ex) when (IsTransientConflict(ex))
        {
            entity.Version = expectedVersion;
            throw new GrnPurchaseOrderWriteConflictException(ex);
        }
        catch
        {
            entity.Version = expectedVersion;
            throw;
        }
    }

    private FilterDefinition<GrnPoReceiptGuard> GuardFilter(string poId)
        => Builders<GrnPoReceiptGuard>.Filter.And(
            Builders<GrnPoReceiptGuard>.Filter.Eq(x => x.TenantId, _tenantId),
            Builders<GrnPoReceiptGuard>.Filter.Eq(x => x.LegalEntityId, _legalEntityId),
            Builders<GrnPoReceiptGuard>.Filter.Eq(x => x.PoId, poId));

    /// <summary>The order as it was read: tenant + company + live + id + version.</summary>
    private FilterDefinition<PurchaseOrder> PurchaseOrderFilter(Guid id, int expectedVersion)
        => Builders<PurchaseOrder>.Filter.And(
            Builders<PurchaseOrder>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<PurchaseOrder>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<PurchaseOrder>.Filter.Eq(x => x.IsDeleted, false),
            Builders<PurchaseOrder>.Filter.Eq(x => x.Id, id),
            Builders<PurchaseOrder>.Filter.Eq(x => x.Version, expectedVersion));

    /// <summary>A WriteConflict (112) / TransientTransactionError left after the driver's own retries of the transaction.</summary>
    private static bool IsTransientConflict(MongoException ex)
        => ex.HasErrorLabel("TransientTransactionError") || ex is MongoCommandException { Code: 112 };

    private static bool IsDuplicateKeyOf(MongoException ex, string indexName) => ex switch
    {
        MongoWriteException w => w.WriteError?.Category == ServerErrorCategory.DuplicateKey && w.Message.Contains(indexName, StringComparison.Ordinal),
        MongoBulkWriteException b => b.WriteErrors.Any(e => e.Category == ServerErrorCategory.DuplicateKey) && b.Message.Contains(indexName, StringComparison.Ordinal),
        MongoCommandException c => c.Code == 11000 && c.Message.Contains(indexName, StringComparison.Ordinal),
        _ => false
    };

    private sealed class ReceiptGuardNotTakenException : Exception
    {
    }

    private sealed class PurchaseOrderNotTakenException : Exception
    {
    }
}
