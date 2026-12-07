using Diten.MdmService.Application.Common;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.MdmService.Persistence.Repositories;

/*
 * MOD-0290-FU07 DL-1 — the tenant's GS1 company prefixes (mdm_gs1_company_prefixes), tenant-wide. Unique (TenantId,
 * Prefix) over the live rows (IndexOnce); a write is refused (StoreUnavailable) while that index is not ready. A prefix
 * is never deleted: it is retired (the Own GTINs issued under it stay valid; a new Own GTIN under it is refused).
 */
public sealed class Gs1CompanyPrefixRepository : IGs1CompanyPrefixRepository
{
    public const string CollectionName = "mdm_gs1_company_prefixes";
    public const string PrefixIndexName = "ux_mdm_gs1_company_prefixes_tenant_prefix_v1";

    private static FilterDefinitionBuilder<Gs1CompanyPrefix> F => Builders<Gs1CompanyPrefix>.Filter;

    private readonly IMongoCollection<Gs1CompanyPrefix> _prefixes;
    private readonly Guid _tenantId;
    private readonly bool _ready;

    public Gs1CompanyPrefixRepository(IMongoDatabase database, ITenantContext tenantContext)
    {
        _prefixes = database.GetCollection<Gs1CompanyPrefix>(CollectionName);
        _tenantId = tenantContext.TenantId;
        _ready = IndexOnce.Ensure(database, CollectionName, () => _prefixes.Indexes.CreateOne(new CreateIndexModel<Gs1CompanyPrefix>(
            Builders<Gs1CompanyPrefix>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.Prefix),
            new CreateIndexOptions<Gs1CompanyPrefix>
            {
                Name = PrefixIndexName,
                Unique = true,
                PartialFilterExpression = F.Eq(x => x.IsDeleted, false)
            })));
    }

    public bool Ready => _ready;

    private FilterDefinition<Gs1CompanyPrefix> Live => F.Eq(x => x.TenantId, _tenantId) & F.Eq(x => x.IsDeleted, false);

    public async Task<IReadOnlyList<Gs1CompanyPrefix>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _prefixes.Find(Live).SortBy(x => x.Prefix).ToListAsync(cancellationToken);

    public Task<Gs1CompanyPrefix?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _prefixes.Find(Live & F.Eq(x => x.Id, id)).FirstOrDefaultAsync(cancellationToken)!;

    public Task<Gs1CompanyPrefix?> GetByAddOperationAsync(Guid operationId, CancellationToken cancellationToken = default) =>
        _prefixes.Find(F.Eq(x => x.TenantId, _tenantId) & F.Eq("AddCommand.OperationId", operationId))
            .FirstOrDefaultAsync(cancellationToken)!;

    public async Task<Gs1CompanyPrefixWriteResult> InsertAsync(Gs1CompanyPrefix prefix, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        if (!_ready) return new(ProductIdentifierWriteOutcome.StoreUnavailable);
        var now = DateTimeOffset.UtcNow;
        prefix.TenantId = _tenantId;
        prefix.IsDeleted = false;
        prefix.DeletedAt = null;
        prefix.CreatedAt = now;
        prefix.UpdatedAt = now;
        try
        {
            await _prefixes.InsertOneAsync(prefix, cancellationToken: cancellationToken);
            return new(ProductIdentifierWriteOutcome.Written, prefix);
        }
        catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
        {
            return new(ProductIdentifierWriteOutcome.GtinConflict);
        }
    }

    public async Task<Gs1CompanyPrefixWriteResult> RetireAsync(Guid id, int expectedVersion, ProductIdentifierCommandMark mark,
        DateTimeOffset atUtc, CancellationToken cancellationToken = default)
    {
        if (!_ready) return new(ProductIdentifierWriteOutcome.StoreUnavailable);
        var updated = await _prefixes.FindOneAndUpdateAsync(
            Live & F.Eq(x => x.Id, id) & F.Eq(x => x.Version, expectedVersion) & F.Eq(x => x.Status, Gs1CompanyPrefixStatus.Active),
            Builders<Gs1CompanyPrefix>.Update
                .Set(x => x.Status, Gs1CompanyPrefixStatus.Retired)
                .Set(x => x.RetiredAt, atUtc)
                .Set(x => x.LastCommand, mark)
                .Set(x => x.UpdatedAt, atUtc)
                .Inc(x => x.Version, 1),
            new FindOneAndUpdateOptions<Gs1CompanyPrefix> { ReturnDocument = ReturnDocument.After }, cancellationToken);
        if (updated is not null) return new(ProductIdentifierWriteOutcome.Written, updated);
        var now = await GetByIdAsync(id, cancellationToken);
        if (now is null) return new(ProductIdentifierWriteOutcome.NotFound);
        if (now.LastCommand is { } last && last.OperationId == mark.OperationId)
            return string.Equals(last.Fingerprint, mark.Fingerprint, StringComparison.Ordinal)
                ? new(ProductIdentifierWriteOutcome.Replay, now)
                : new(ProductIdentifierWriteOutcome.IdempotencyConflict, now);
        return new(ProductIdentifierWriteOutcome.VersionConflict, now);
    }
}
