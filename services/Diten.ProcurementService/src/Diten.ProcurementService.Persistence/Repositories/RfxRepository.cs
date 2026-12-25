using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Repositories;

/// <summary>
/// Sourcing (RFx + Bid) Mongo repository (MOD-0145). HER sorgu Tenant + LegalEntity + IsDeleted=false ile filtrelenir
/// (multi-tenancy.md hard rules; cross-tenant/LE → boş sonuç → handler 404). Soft-delete zorunlu; hard delete YOK.
/// State geçişleri (publish/award) optimistic concurrency: Version filtresi + increment.
/// </summary>
public sealed class RfxRepository : IRfxRepository
{
    private readonly IMongoCollection<RfxEvent> _rfx;
    private readonly IMongoCollection<Bid> _bids;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;
    private readonly IMongoClient _client;

    public RfxRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _client = database.Client;
        _rfx = database.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName);
        _bids = database.GetCollection<Bid>(SourcingIndexConfiguration.BidCollectionName);
        _tenantId = tenantContext.TenantId;
        _legalEntityId = tenantContext.LegalEntityId;
    }

    // ── RFx events ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<RfxEvent>> GetAllAsync(RfxStatus? status = null, CancellationToken cancellationToken = default)
    {
        var filter = RfxTenantFilter();
        if (status.HasValue)
        {
            filter &= Builders<RfxEvent>.Filter.Eq(x => x.Status, status.Value);
        }
        return await _rfx.Find(filter).SortBy(x => x.RfxId).ToListAsync(cancellationToken);
    }

    /// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5): server-mode page / export read over <see cref="RfxTenantFilter"/>.</summary>
    public Task<ServerListPage<RfxEvent>> ListPageAsync(RfxEventListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default)
    {
        var filter = ServerListMongo.Search<RfxEvent>(criteria.Search, nameof(RfxEvent.RfxId), nameof(RfxEvent.Title));
        if (criteria.Statuses.Count > 0)
            filter &= Builders<RfxEvent>.Filter.In(x => x.Status, criteria.Statuses);
        if (criteria.Types.Count > 0)
            filter &= Builders<RfxEvent>.Filter.In(x => x.Type, criteria.Types);

        var element = order.Key switch
        {
            "rfxId" => "RfxId",
            "type" => "Type",
            "title" => "Title",
            "status" => "Status",
            "closesAt" => "ClosesAt.0",
            _ => throw new ArgumentOutOfRangeException(nameof(order), order.Key, "Not a RfxEvent list key.")
        };
        return ServerListMongo.PageAsync(_rfx, RfxTenantFilter(), filter, ServerListMongo.Sort<RfxEvent>(element, order.Descending),
            window, cancellationToken);
    }

    public async Task<RfxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.Id, id));
        return await _rfx.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RfxEvent?> GetByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.RfxId, rfxId));
        return await _rfx.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RfxEvent?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _rfx.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<RfxEvent> CreateAsync(RfxEvent entity, CancellationToken cancellationToken = default)
    {
        // Tenant + LE server-side set edilir; asla payload'dan.
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _rfx.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateRfxAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        // Tenant + LE server-side set edilir. Cross-LE update filtre dışı kalır → ModifiedCount=0.
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.Id, entity.Id),
            Builders<RfxEvent>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;
        var result = await _rfx.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.Id, id));

        var update = Builders<RfxEvent>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _rfx.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default)
    {
        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.In(x => x.Id, ids));

        var update = Builders<RfxEvent>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _rfx.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);
        return (int)result.ModifiedCount;
    }

    // ── Bids (RFx alt kaynağı) ─────────────────────────────────────────────────

    public async Task<Bid> CreateBidAsync(Bid entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _bids.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<IReadOnlyList<Bid>> GetBidsByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Bid>.Filter.And(
            BidTenantFilter(),
            Builders<Bid>.Filter.Eq(x => x.RfxId, rfxId));
        return await _bids.Find(filter).SortBy(x => x.BidId).ToListAsync(cancellationToken);
    }

    public async Task<Bid?> GetBidByBidIdAsync(string bidId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Bid>.Filter.And(
            BidTenantFilter(),
            Builders<Bid>.Filter.Eq(x => x.BidId, bidId));
        return await _bids.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Bid?> GetBidByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Bid>.Filter.And(
            BidTenantFilter(),
            Builders<Bid>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _bids.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    // ── MOD-0145 DL-6 (pack §8, §21; BL-501 path b, RequireEnlistment) ────────────────────────────────────

    public async Task<BidEvaluationWrite> RecordBidEvaluationAsync(Bid bid, int expectedBidVersion, RfxEvent? rfxToEvaluating, int expectedRfxVersion,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        bid.TenantId = _tenantId;
        bid.LegalEntityId = _legalEntityId;
        bid.UpdatedAt = now;
        bid.Version = expectedBidVersion + 1;
        var bidFilter = Builders<Bid>.Filter.And(
            BidTenantFilter(),
            Builders<Bid>.Filter.Eq(x => x.Id, bid.Id),
            Builders<Bid>.Filter.Eq(x => x.Version, expectedBidVersion));

        FilterDefinition<RfxEvent>? rfxFilter = null;
        if (rfxToEvaluating is not null)
        {
            rfxToEvaluating.TenantId = _tenantId;
            rfxToEvaluating.LegalEntityId = _legalEntityId;
            rfxToEvaluating.UpdatedAt = now;
            rfxToEvaluating.Version = expectedRfxVersion + 1;
            rfxFilter = Builders<RfxEvent>.Filter.And(
                RfxTenantFilter(),
                Builders<RfxEvent>.Filter.Eq(x => x.Id, rfxToEvaluating.Id),
                Builders<RfxEvent>.Filter.Eq(x => x.Version, expectedRfxVersion));
        }

        // Revizyon 8 F-2: first the bid, then the RFx, then the audit row — all in the session. A write conflict
        // (TransientTransactionError) re-runs the callback with the same conditional writes; a write that changes nothing
        // aborts the transaction (the exception below) so an earlier write of the same attempt is rolled back.
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        try
        {
            await session.WithTransactionAsync(async (s, ct) =>
            {
                var bidResult = await _bids.ReplaceOneAsync(s, bidFilter, bid, cancellationToken: ct);
                if (bidResult.ModifiedCount == 0)
                {
                    throw new ConditionalWriteLost(BidEvaluationWrite.BidConflict);
                }

                if (rfxFilter is not null)
                {
                    var rfxResult = await _rfx.ReplaceOneAsync(s, rfxFilter, rfxToEvaluating!, cancellationToken: ct);
                    if (rfxResult.ModifiedCount == 0)
                    {
                        throw new ConditionalWriteLost(BidEvaluationWrite.RfxConflict);
                    }
                }

                await CentralAuditTransaction.EnlistAsync(s, bid.Id, ct);
                return true;
            }, cancellationToken: cancellationToken);
            return BidEvaluationWrite.Written;
        }
        catch (ConditionalWriteLost lost)
        {
            bid.Version = expectedBidVersion;
            if (rfxToEvaluating is not null) rfxToEvaluating.Version = expectedRfxVersion;
            return lost.Outcome;
        }
        catch (MongoException e) when (e.HasErrorLabel("TransientTransactionError"))
        {
            // Pack §8 (Revizyon 8 F-2): the driver's retries ran out — nothing is written; the caller answers CONCURRENCY_CONFLICT.
            bid.Version = expectedBidVersion;
            if (rfxToEvaluating is not null) rfxToEvaluating.Version = expectedRfxVersion;
            return BidEvaluationWrite.BidConflict;
        }
    }

    public async Task<bool> AwardAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<RfxEvent>.Filter.And(
            RfxTenantFilter(),
            Builders<RfxEvent>.Filter.Eq(x => x.Id, entity.Id),
            Builders<RfxEvent>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;

        // The award (decision + status + RfxAwarded record) and — only when it wrote — the audit row in the SAME transaction.
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        var written = await session.WithTransactionAsync(async (s, ct) =>
        {
            var result = await _rfx.ReplaceOneAsync(s, filter, entity, cancellationToken: ct);
            var wrote = result.ModifiedCount > 0;
            if (wrote)
            {
                await CentralAuditTransaction.EnlistAsync(s, entity.Id, ct);
            }

            return wrote;
        }, cancellationToken: cancellationToken);

        if (!written)
        {
            entity.Version = expectedVersion;
        }

        return written;
    }

    /// <summary>A conditional write of the score transaction changed nothing: abort the transaction, report which one.</summary>
    private sealed class ConditionalWriteLost(BidEvaluationWrite outcome) : Exception("conditional write lost")
    {
        public BidEvaluationWrite Outcome { get; } = outcome;
    }

    /// <summary>Tenant + LegalEntity + IsDeleted=false — RFx sorgularının zorunlu giriş filtresi.</summary>
    private FilterDefinition<RfxEvent> RfxTenantFilter()
        => Builders<RfxEvent>.Filter.And(
            Builders<RfxEvent>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<RfxEvent>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<RfxEvent>.Filter.Eq(x => x.IsDeleted, false));

    /// <summary>Tenant + LegalEntity + IsDeleted=false — Bid sorgularının zorunlu giriş filtresi.</summary>
    private FilterDefinition<Bid> BidTenantFilter()
        => Builders<Bid>.Filter.And(
            Builders<Bid>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<Bid>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<Bid>.Filter.Eq(x => x.IsDeleted, false));
}
