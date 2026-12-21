using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Contract;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Repositories;

/// <summary>
/// Contract + Clause-library Mongo repository (MOD-0144). Tek yazıcı (K15). HER sorgu Tenant + LegalEntity +
/// IsDeleted=false ile filtrelenir (multi-tenancy.md hard rules; cross-tenant/LE → boş sonuç → handler 404).
/// Soft-delete zorunlu; hard delete YOK. State geçişi (activate) optimistic concurrency: Version filtresi + increment.
/// Clause IMMUTABLE (ASSUMPTION-0144-03) — clause update/delete metodu YOK. Doküman binary saklanmaz (yalnız
/// Contract.EvidenceRefs referansları). MOD-0144 DL-6: (a) sözleşme yazımları (oluşturma ve sürüm koşullu güncelleme) bir
/// Mongo işlemindedir ve yalnız yazdıklarında çalışan işaretli komutun merkezi denetim satırını enlist eder (§21, BL-501
/// yol b, RequireEnlistment); (b) durum süzgeci görünen durumla çalışır — Active / Expired UTC günüyle türetilir (W-4).
/// </summary>
public sealed class ContractingRepository : IContractingRepository
{
    private readonly IMongoCollection<Contract> _contracts;
    private readonly IMongoCollection<Clause> _clauses;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;
    private readonly IMongoClient _client;

    public ContractingRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _client = database.Client;
        _contracts = database.GetCollection<Contract>(ContractingIndexConfiguration.ContractCollectionName);
        _clauses = database.GetCollection<Clause>(ContractingIndexConfiguration.ClauseCollectionName);
        _tenantId = tenantContext.TenantId;
        _legalEntityId = tenantContext.LegalEntityId;
    }

    // ── Contract ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<Contract>> GetAllAsync(DateOnly today, string? supplierId = null, ContractStatus? status = null, CancellationToken cancellationToken = default)
    {
        var filter = ContractTenantFilter();
        if (!string.IsNullOrWhiteSpace(supplierId))
        {
            filter &= Builders<Contract>.Filter.Eq(x => x.SupplierId, supplierId);
        }
        if (status.HasValue)
        {
            filter &= SeenStatusFilter([status.Value], today);
        }
        return await _contracts.Find(filter).SortBy(x => x.ContractId).ToListAsync(cancellationToken);
    }

    /// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5): server-mode page / export read over <see cref="ContractTenantFilter"/>.</summary>
    public Task<ServerListPage<Contract>> ListPageAsync(ContractListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default)
    {
        var filter = ServerListMongo.Search<Contract>(criteria.Search, nameof(Contract.ContractId), nameof(Contract.SupplierId), nameof(Contract.Title));
        if (!string.IsNullOrWhiteSpace(criteria.SupplierId))
            filter &= Builders<Contract>.Filter.Eq(x => x.SupplierId, criteria.SupplierId);
        if (criteria.Statuses.Count > 0)
            filter &= SeenStatusFilter(criteria.Statuses, criteria.Today);

        var element = order.Key switch
        {
            "contractId" => "ContractId",
            "supplierId" => "SupplierId",
            "title" => "Title",
            "status" => "Status",
            "effectiveFrom" => "EffectiveFrom",
            _ => throw new ArgumentOutOfRangeException(nameof(order), order.Key, "Not a Contract list key.")
        };
        return ServerListMongo.PageAsync(_contracts, ContractTenantFilter(), filter, ServerListMongo.Sort<Contract>(element, order.Descending),
            window, cancellationToken);
    }

    public async Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.Eq(x => x.Id, id));
        return await _contracts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Contract?> GetByContractIdAsync(string contractId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.Eq(x => x.ContractId, contractId));
        return await _contracts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Contract?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _contracts.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Contract> CreateAsync(Contract entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;

        // MOD-0144 DL-6 (§21, BL-501 path b; RequireEnlistment): the insert and the running marked command's central-audit
        // row in the SAME transaction (no marked command → no-op). An outbox failure aborts the insert.
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        await session.WithTransactionAsync(async (s, ct) =>
        {
            await _contracts.InsertOneAsync(s, entity, cancellationToken: ct);
            await CentralAuditTransaction.EnlistAsync(s, entity.Id, ct);
            return true;
        }, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<bool> UpdateAsync(Contract entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.Eq(x => x.Id, entity.Id),
            Builders<Contract>.Filter.Eq(x => x.Version, expectedVersion));

        entity.Version = expectedVersion + 1;

        // MOD-0144 DL-6 (§21, BL-501 path b; RequireEnlistment): the write and — only when it wrote — the running marked
        // command's central-audit row in the SAME transaction. A version mismatch writes nothing and files nothing.
        using var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        return await session.WithTransactionAsync(async (s, ct) =>
        {
            var result = await _contracts.ReplaceOneAsync(s, filter, entity, cancellationToken: ct);
            var written = result.ModifiedCount > 0;
            if (written)
            {
                await CentralAuditTransaction.EnlistAsync(s, entity.Id, ct);
            }

            return written;
        }, cancellationToken: cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.Eq(x => x.Id, id));

        var update = Builders<Contract>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _contracts.UpdateOneAsync(filter, update, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Contract>.Filter.And(
            ContractTenantFilter(),
            Builders<Contract>.Filter.In(x => x.Id, ids));

        var update = Builders<Contract>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTimeOffset.UtcNow)
            .Set(x => x.UpdatedAt, DateTimeOffset.UtcNow);

        var result = await _contracts.UpdateManyAsync(filter, update, cancellationToken: cancellationToken);
        return (int)result.ModifiedCount;
    }

    // ── Clause library ────────────────────────────────────────────────────────

    public async Task<Clause> CreateClauseAsync(Clause entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.IsDeleted = false;
        await _clauses.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity;
    }

    public async Task<Clause?> GetClauseByClauseIdAsync(string clauseId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Clause>.Filter.And(
            ClauseTenantFilter(),
            Builders<Clause>.Filter.Eq(x => x.ClauseId, clauseId));
        return await _clauses.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Clause?> GetClauseByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Clause>.Filter.And(
            ClauseTenantFilter(),
            Builders<Clause>.Filter.Eq(x => x.IdempotencyKey, idempotencyKey));
        return await _clauses.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsClauseByCategoryTitleAsync(string category, string title, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Clause>.Filter.And(
            ClauseTenantFilter(),
            Builders<Clause>.Filter.Eq(x => x.Category, category),
            Builders<Clause>.Filter.Eq(x => x.Title, title));
        return await _clauses.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsClauseAsync(string clauseId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Clause>.Filter.And(
            ClauseTenantFilter(),
            Builders<Clause>.Filter.Eq(x => x.ClauseId, clauseId));
        return await _clauses.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Clause>> ListClausesAsync(string? category = null, CancellationToken cancellationToken = default)
    {
        var filter = ClauseTenantFilter();
        if (!string.IsNullOrWhiteSpace(category))
        {
            filter &= Builders<Clause>.Filter.Eq(x => x.Category, category);
        }
        return await _clauses.Find(filter).SortBy(x => x.ClauseId).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// MOD-0144 DL-6 (W-4; pack §8, AC-4) — the statuses a reader SEES, as one Mongo filter (any of). <c>Active</c> = stored
    /// Active whose EffectiveTo is empty or not before <paramref name="today"/>; <c>Expired</c> = stored Active whose
    /// EffectiveTo is before <paramref name="today"/> (the stored yyyy-MM-dd text orders like the calendar —
    /// <see cref="ContractEffectiveStatus.DayText"/>); any other status as stored. The same contract is never in both.
    /// </summary>
    private static FilterDefinition<Contract> SeenStatusFilter(IReadOnlyCollection<ContractStatus> statuses, DateOnly today)
    {
        var f = Builders<Contract>.Filter;
        var day = ContractEffectiveStatus.DayText(today);
        var any = statuses.Distinct().Select(status => status switch
        {
            ContractStatus.Active => f.And(f.Eq(x => x.Status, ContractStatus.Active),
                f.Or(f.Eq(x => x.EffectiveTo, null), f.Eq(x => x.EffectiveTo, string.Empty), f.Gte(x => x.EffectiveTo, day))),
            ContractStatus.Expired => f.And(f.Eq(x => x.Status, ContractStatus.Active),
                f.Gt(x => x.EffectiveTo, string.Empty), f.Lt(x => x.EffectiveTo, day)),
            _ => f.Eq(x => x.Status, status)
        }).ToList();
        return f.Or(any);
    }

    /// <summary>Tenant + LegalEntity + IsDeleted=false — her Contract sorgusunun zorunlu giriş filtresi.</summary>
    private FilterDefinition<Contract> ContractTenantFilter()
        => Builders<Contract>.Filter.And(
            Builders<Contract>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<Contract>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<Contract>.Filter.Eq(x => x.IsDeleted, false));

    /// <summary>Tenant + LegalEntity + IsDeleted=false — her Clause sorgusunun zorunlu giriş filtresi.</summary>
    private FilterDefinition<Clause> ClauseTenantFilter()
        => Builders<Clause>.Filter.And(
            Builders<Clause>.Filter.Eq(x => x.TenantId, (Guid?)_tenantId),
            Builders<Clause>.Filter.Eq(x => x.LegalEntityId, (Guid?)_legalEntityId),
            Builders<Clause>.Filter.Eq(x => x.IsDeleted, false));
}
