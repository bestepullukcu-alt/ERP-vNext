using Diten.MdmService.Application.Common;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.MdmService.Persistence.Repositories;

/// <summary>
/// MOD-0049-FU01 §4.4 — the partner trail: insert and read, nothing else. An entry that belongs to a partner write is
/// inserted through <see cref="AppendAsync(IClientSessionHandle?, BusinessPartnerHistoryEntry, CancellationToken)"/>
/// inside that write's transaction (BusinessPartnerRepository).
/// </summary>
public sealed class BusinessPartnerHistoryRepository : IBusinessPartnerHistoryRepository
{
    public const string CollectionName = "mdm_business_partner_history";
    public const string TrailIndexName = "ix_mdm_business_partner_history_tenant_partner_occurred";

    private readonly IMongoCollection<BusinessPartnerHistoryEntry> _entries;
    private readonly Guid _tenantId;

    public BusinessPartnerHistoryRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _entries = database.GetCollection<BusinessPartnerHistoryEntry>(CollectionName);
        _tenantId = tenantContext.TenantId;
    }

    public Task AppendAsync(BusinessPartnerHistoryEntry entry, CancellationToken cancellationToken = default)
        => AppendAsync(null, entry, cancellationToken);

    internal Task AppendAsync(IClientSessionHandle? session, BusinessPartnerHistoryEntry entry, CancellationToken cancellationToken)
    {
        // The tenant is the request's, whatever the entry said.
        entry.TenantId = _tenantId;
        entry.IsDeleted = false;
        var occurred = new DateTimeOffset(DateTime.SpecifyKind(entry.OccurredAt, DateTimeKind.Utc));
        entry.CreatedAt = occurred;
        entry.UpdatedAt = occurred;
        entry.Version = 0;
        return session is null
            ? _entries.InsertOneAsync(entry, cancellationToken: cancellationToken)
            : _entries.InsertOneAsync(session, entry, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<BusinessPartnerHistoryEntry>> GetByBusinessPartnerAsync(
        Guid businessPartnerId, CancellationToken cancellationToken = default)
        => await _entries.Find(
                Builders<BusinessPartnerHistoryEntry>.Filter.Eq(x => x.TenantId, _tenantId)
                & Builders<BusinessPartnerHistoryEntry>.Filter.Eq(x => x.IsDeleted, false)
                & Builders<BusinessPartnerHistoryEntry>.Filter.Eq(x => x.BusinessPartnerId, businessPartnerId))
            .SortByDescending(x => x.OccurredAt)
            .ThenByDescending(x => x.ResultVersion)
            .ToListAsync(cancellationToken);

    /// <summary>§4.7 — the history tab's index. Created with the partner collection's index set.</summary>
    internal static Task CreateIndexesAsync(IMongoDatabase database, CancellationToken cancellationToken)
        => database.GetCollection<BusinessPartnerHistoryEntry>(CollectionName).Indexes.CreateOneAsync(
            new CreateIndexModel<BusinessPartnerHistoryEntry>(
                Builders<BusinessPartnerHistoryEntry>.IndexKeys
                    .Ascending(x => x.TenantId)
                    .Ascending(x => x.BusinessPartnerId)
                    .Descending(x => x.OccurredAt),
                new CreateIndexOptions { Name = TrailIndexName }),
            cancellationToken: cancellationToken);
}
