using System.Text.RegularExpressions;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.MdmService.Persistence.Repositories;

/*
 * MOD-0290-FU07 DL-1 — the identifier ledger (mdm_product_identifiers), tenant-bounded.
 *
 *  - Indexes (pack §4), built once per process and database (IndexOnce, K-15): unique (TenantId, Gtin) over EVERY live
 *    row — Active and Retired together, one row per GTIN, so a retired GTIN is never handed out again (AK-3); unique
 *    (TenantId, TargetKind, TargetId, PackagingLevel) over the Active rows (one GTIN per target and level); and the
 *    (TenantId, TargetCode) search index. Until the GTIN index exists the ledger is NOT ready: every ledger write — and
 *    every write that carries one (the Finished Good GTIN door, the Finished Good / LSKU draft cancels) — is refused
 *    before anything is written (503 PRODUCT_IDENTIFIER_STORE_UNAVAILABLE), and the migration skips the tenant.
 *  - A withdrawn row is soft-deleted (IsDeleted) and leaves both unique indexes: its GTIN is free again.
 *  - The class map (ignore extra elements, the BL-576 rollback rule) is MdmDocumentClassMaps' — a persisted root there.
 *  - The writes that must land together with a Finished Good / LSKU write run in ONE Mongo transaction (K-12, N-2):
 *    snapshot reads, majority writes; a transient transaction error re-runs the whole write, a commit whose result is
 *    unknown is committed again; a server without transactions follows BrandProductStoreOptions (503 outside
 *    Development).
 */
public sealed class ProductIdentifierRepository : IProductIdentifierRepository
{
    public const string CollectionName = "mdm_product_identifiers";
    public const string GtinIndexName = "ux_mdm_product_identifiers_tenant_gtin_v1";
    public const string TargetLevelIndexName = "ux_mdm_product_identifiers_target_level_active_v1";
    public const string TargetCodeIndexName = "ix_mdm_product_identifiers_tenant_target_code";
    internal const int MaxTransactionAttempts = 10;
    internal const int MaxCommitAttempts = 5;

    // The statuses the (TenantId, Gtin) unique index covers: every live row, Retired included (AK-3).
    private static readonly ProductIdentifierStatus[] GtinIndexStatuses =
        [ProductIdentifierStatus.Active, ProductIdentifierStatus.Retired];

    private static readonly TransactionOptions Transaction =
        new(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority);

    private static FilterDefinitionBuilder<ProductIdentifier> F => Builders<ProductIdentifier>.Filter;

    private readonly IMongoDatabase _database;
    private readonly IMongoCollection<ProductIdentifier> _rows;
    private readonly IMongoCollection<FinishedGood> _finishedGoods;
    private readonly IMongoCollection<BsonDocument> _prefixes;
    private readonly BrandProductStoreOptions _storeOptions;
    private readonly ILogger? _logger;
    private readonly Guid _tenantId;
    private readonly bool _ready;

    public ProductIdentifierRepository(
        IMongoDatabase database,
        ITenantContext tenantContext,
        BrandProductStoreOptions? storeOptions = null,
        ILogger<ProductIdentifierRepository>? logger = null)
    {
        _database = database;
        _rows = database.GetCollection<ProductIdentifier>(CollectionName);
        _finishedGoods = database.GetCollection<FinishedGood>("mdm_finished_goods");
        _prefixes = database.GetCollection<BsonDocument>(Gs1CompanyPrefixRepository.CollectionName);
        _storeOptions = storeOptions ?? new BrandProductStoreOptions();
        _logger = logger;
        _tenantId = tenantContext.TenantId;
        _ready = IndexOnce.Ensure(database, CollectionName, () => EnsureIndexes(_rows));
    }

    /// <summary>Start-up (ProductIdentifierIndexInitializer): the ledger's indexes, tenant-free, through the same IndexOnce key.</summary>
    public static Task<bool> EnsureIndexesAsync(IMongoDatabase database, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var rows = database.GetCollection<ProductIdentifier>(CollectionName);
        return Task.FromResult(IndexOnce.Ensure(database, CollectionName, () => EnsureIndexes(rows)));
    }

    /// <summary>The (TenantId, Gtin) unique index exists (K-15); every ledger write asks this first.</summary>
    public bool Ready => _ready;

    private static void EnsureIndexes(IMongoCollection<ProductIdentifier> rows) => rows.Indexes.CreateMany([
        new CreateIndexModel<ProductIdentifier>(
            Builders<ProductIdentifier>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.Gtin),
            new CreateIndexOptions<ProductIdentifier>
            {
                Name = GtinIndexName,
                Unique = true,
                PartialFilterExpression = F.Eq(x => x.IsDeleted, false) & F.In(x => x.Status, GtinIndexStatuses)
            }),
        new CreateIndexModel<ProductIdentifier>(
            Builders<ProductIdentifier>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.TargetKind)
                .Ascending(x => x.TargetId).Ascending(x => x.PackagingLevel),
            new CreateIndexOptions<ProductIdentifier>
            {
                Name = TargetLevelIndexName,
                Unique = true,
                PartialFilterExpression = F.Eq(x => x.IsDeleted, false) & F.Eq(x => x.Status, ProductIdentifierStatus.Active)
            }),
        new CreateIndexModel<ProductIdentifier>(
            Builders<ProductIdentifier>.IndexKeys.Ascending(x => x.TenantId).Ascending(x => x.TargetCode),
            new CreateIndexOptions { Name = TargetCodeIndexName })
    ]);

    private FilterDefinition<ProductIdentifier> Live =>
        F.Eq(x => x.TenantId, _tenantId) & F.Eq(x => x.IsDeleted, false);

    // ------------------------------------------------------------------------------------------- reads

    public Task<ProductIdentifier?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _rows.Find(Live & F.Eq(x => x.Id, id)).FirstOrDefaultAsync(cancellationToken)!;

    public Task<ProductIdentifier?> GetByIdIncludingWithdrawnAsync(Guid id, CancellationToken cancellationToken = default) =>
        _rows.Find(F.Eq(x => x.TenantId, _tenantId) & F.Eq(x => x.Id, id)).FirstOrDefaultAsync(cancellationToken)!;

    public Task<ProductIdentifier?> GetByGtinAsync(string gtin14, CancellationToken cancellationToken = default) =>
        HolderAsync(null, gtin14, cancellationToken);

    public Task<ProductIdentifier?> GetByAssignOperationAsync(Guid operationId, CancellationToken cancellationToken = default) =>
        _rows.Find(F.Eq(x => x.TenantId, _tenantId) & F.Eq("AssignCommand.OperationId", operationId))
            .FirstOrDefaultAsync(cancellationToken)!;

    public async Task<IReadOnlyList<ProductIdentifier>> GetOfTargetAsync(
        ProductIdentifierTargetKind kind, Guid targetId, CancellationToken cancellationToken = default) =>
        await _rows.Find(Live & F.Eq(x => x.TargetKind, kind) & F.Eq(x => x.TargetId, targetId))
            .SortBy(x => x.PackagingLevel).ThenBy(x => x.Gtin).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProductIdentifier>> ListAsync(
        ProductIdentifierListFilter filter, CancellationToken cancellationToken = default)
    {
        var query = Live;
        if (filter.PackagingLevel is { } level) query &= F.Eq(x => x.PackagingLevel, level);
        if (filter.Status is { } status) query &= F.Eq(x => x.Status, status);
        if (filter.Origin is { } origin) query &= F.Eq(x => x.Origin, origin);
        if (!string.IsNullOrWhiteSpace(filter.GtinOrCodePrefix))
        {
            var prefix = new BsonRegularExpression("^" + Regex.Escape(filter.GtinOrCodePrefix.Trim()));
            query &= F.Regex(x => x.Gtin, prefix) | F.Regex(x => x.TargetCode, prefix);
        }
        return await _rows.Find(query).SortBy(x => x.Gtin).ToListAsync(cancellationToken);
    }

    /// <summary>The live row (Active or Retired) that holds the GTIN in this tenant.</summary>
    internal Task<ProductIdentifier?> HolderAsync(IClientSessionHandle? session, string gtin14, CancellationToken cancellationToken) =>
        Find(session, F.Eq(x => x.TenantId, _tenantId) & F.Eq(x => x.IsDeleted, false) & F.Eq(x => x.Gtin, gtin14))
            .FirstOrDefaultAsync(cancellationToken)!;

    /// <summary>The Active rows of one target (every level), inside the caller's transaction.</summary>
    internal async Task<List<ProductIdentifier>> ActiveRowsOfTargetAsync(
        IClientSessionHandle? session, ProductIdentifierTargetKind kind, Guid targetId, CancellationToken cancellationToken) =>
        await Find(session, Live & F.Eq(x => x.TargetKind, kind) & F.Eq(x => x.TargetId, targetId)
                & F.Eq(x => x.Status, ProductIdentifierStatus.Active))
            .ToListAsync(cancellationToken);

    /// <summary>Own when the GTIN falls under an ACTIVE prefix of the tenant (the Finished Good door carries no origin).</summary>
    internal async Task<(ProductIdentifierOrigin Origin, Guid? PrefixId)> OriginOfAsync(
        IClientSessionHandle? session, string gtin14, CancellationToken cancellationToken)
    {
        var filter = new BsonDocument
        {
            { nameof(Gs1CompanyPrefix.TenantId), new BsonBinaryData(_tenantId, GuidRepresentation.Standard) },
            { nameof(Gs1CompanyPrefix.IsDeleted), false },
            { nameof(Gs1CompanyPrefix.Status), (int)Gs1CompanyPrefixStatus.Active }
        };
        var active = await (session is null ? _prefixes.Find(filter) : _prefixes.Find(session, filter))
            .ToListAsync(cancellationToken);
        var match = active
            .Where(document => Gs1Rules.StartsWithPrefix(gtin14, document[nameof(Gs1CompanyPrefix.Prefix)].AsString))
            .OrderByDescending(document => document[nameof(Gs1CompanyPrefix.Prefix)].AsString.Length)
            .FirstOrDefault();
        return match is null
            ? (ProductIdentifierOrigin.External, null)
            : (ProductIdentifierOrigin.Own, match["_id"].AsGuid);
    }

    // ------------------------------------------------------------------------------------------- writes

    public async Task<ProductIdentifierWriteResult> InsertAsync(ProductIdentifier row, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!Ready) return new(ProductIdentifierWriteOutcome.StoreUnavailable);
        try
        {
            await InsertCoreAsync(null, row, cancellationToken);
            return new(ProductIdentifierWriteOutcome.Written, row);
        }
        catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
        {
            return new(exception.Message.Contains(TargetLevelIndexName, StringComparison.Ordinal)
                ? ProductIdentifierWriteOutcome.LevelOccupied
                : ProductIdentifierWriteOutcome.GtinConflict);
        }
    }

    /// <summary>Inside the caller's transaction: false when the unique GTIN index refuses the row (the transaction is then
    /// gone server-side — the caller ends it).</summary>
    internal async Task<bool> TryInsertAsync(IClientSessionHandle? session, ProductIdentifier row, CancellationToken cancellationToken)
    {
        try
        {
            await InsertCoreAsync(session, row, cancellationToken);
            return true;
        }
        catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
        {
            return false;
        }
    }

    private Task InsertCoreAsync(IClientSessionHandle? session, ProductIdentifier row, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        row.TenantId = _tenantId;
        row.IsDeleted = false;
        row.DeletedAt = null;
        row.CreatedAt = now;
        row.UpdatedAt = now;
        return session is null
            ? _rows.InsertOneAsync(row, cancellationToken: cancellationToken)
            : _rows.InsertOneAsync(session, row, cancellationToken: cancellationToken);
    }

    public async Task<ProductIdentifierWriteResult> RetireAsync(Guid id, int expectedVersion, string reason,
        ProductIdentifierCommandMark mark, DateTimeOffset atUtc, CancellationToken cancellationToken = default)
    {
        if (!Ready) return new(ProductIdentifierWriteOutcome.StoreUnavailable);
        var updated = await _rows.FindOneAndUpdateAsync(
            Live & F.Eq(x => x.Id, id) & F.Eq(x => x.Version, expectedVersion)
            & F.Eq(x => x.Status, ProductIdentifierStatus.Active),
            Builders<ProductIdentifier>.Update
                .Set(x => x.Status, ProductIdentifierStatus.Retired)
                .Set(x => x.RetiredAt, atUtc)
                .Set(x => x.RetirementReason, reason)
                .Set(x => x.LastCommand, mark)
                .Set(x => x.UpdatedAt, atUtc)
                .Inc(x => x.Version, 1),
            new FindOneAndUpdateOptions<ProductIdentifier> { ReturnDocument = ReturnDocument.After }, cancellationToken);
        return updated is not null
            ? new(ProductIdentifierWriteOutcome.Written, updated)
            : await WhyNotAsync(id, mark, cancellationToken);
    }

    public async Task<ProductIdentifierWriteResult> WithdrawAsync(Guid id, int expectedVersion, string reasonCode,
        ProductIdentifierCommandMark mark, DateTimeOffset atUtc, CancellationToken cancellationToken = default)
    {
        if (!Ready) return new(ProductIdentifierWriteOutcome.StoreUnavailable);
        var updated = await _rows.FindOneAndUpdateAsync(
            Live & F.Eq(x => x.Id, id) & F.Eq(x => x.Version, expectedVersion),
            Withdrawal(reasonCode, mark.OperationId, atUtc).Set(x => x.LastCommand, mark),
            new FindOneAndUpdateOptions<ProductIdentifier> { ReturnDocument = ReturnDocument.After }, cancellationToken);
        return updated is not null
            ? new(ProductIdentifierWriteOutcome.Written, updated)
            : await WhyNotAsync(id, mark, cancellationToken);
    }

    /// <summary>Inside the caller's transaction: the row is withdrawn with its target's draft cancel / GTIN change.</summary>
    internal Task WithdrawInAsync(IClientSessionHandle? session, ProductIdentifier row, string reasonCode, Guid operationId,
        DateTimeOffset atUtc, CancellationToken cancellationToken)
    {
        var filter = Live & F.Eq(x => x.Id, row.Id) & F.Eq(x => x.Version, row.Version);
        var update = Withdrawal(reasonCode, operationId, atUtc);
        return session is null
            ? _rows.UpdateOneAsync(filter, update, cancellationToken: cancellationToken)
            : _rows.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
    }

    private static UpdateDefinition<ProductIdentifier> Withdrawal(string reasonCode, Guid operationId, DateTimeOffset atUtc) =>
        Builders<ProductIdentifier>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, atUtc)
            .Set(x => x.WithdrawnAt, atUtc)
            .Set(x => x.WithdrawalReasonCode, reasonCode)
            .Set(x => x.WithdrawalOperationId, operationId)
            .Set(x => x.UpdatedAt, atUtc)
            .Inc(x => x.Version, 1);

    // Says why a conditional write matched nothing, from the row as it is now.
    private async Task<ProductIdentifierWriteResult> WhyNotAsync(Guid id, ProductIdentifierCommandMark mark,
        CancellationToken cancellationToken)
    {
        var now = await GetByIdIncludingWithdrawnAsync(id, cancellationToken);
        if (now is null) return new(ProductIdentifierWriteOutcome.NotFound);
        if (now.LastCommand is { } last && last.OperationId == mark.OperationId)
            return string.Equals(last.Fingerprint, mark.Fingerprint, StringComparison.Ordinal)
                ? new(ProductIdentifierWriteOutcome.Replay, now)
                : new(ProductIdentifierWriteOutcome.IdempotencyConflict, now);
        return now.IsDeleted
            ? new(ProductIdentifierWriteOutcome.NotFound)
            : new(ProductIdentifierWriteOutcome.VersionConflict, now);
    }

    // ------------------------------------------------------------------------------------------- migration reads

    public async Task<IReadOnlyList<string>> GetUnmigratedFinishedGoodGtinsAsync(CancellationToken cancellationToken = default)
    {
        var gtins = await (await _finishedGoods.DistinctAsync(x => x.Gtin, LiveFinishedGoodsWithGtin(),
                cancellationToken: cancellationToken)).ToListAsync(cancellationToken);
        var values = gtins.Where(gtin => !string.IsNullOrEmpty(gtin)).Select(gtin => gtin!).Distinct(StringComparer.Ordinal).ToList();
        if (values.Count == 0) return [];
        var held = await (await _rows.DistinctAsync(x => x.Gtin, Live & F.In(x => x.Gtin, values),
                cancellationToken: cancellationToken)).ToListAsync(cancellationToken);
        return values.Except(held, StringComparer.Ordinal).OrderBy(gtin => gtin, StringComparer.Ordinal).ToList();
    }

    public async Task<IReadOnlyList<FinishedGood>> GetFinishedGoodHoldersAsync(string gtin14,
        CancellationToken cancellationToken = default) =>
        await _finishedGoods.Find(LiveFinishedGoodsWithGtin() & Builders<FinishedGood>.Filter.Eq(x => x.Gtin, gtin14))
            .ToListAsync(cancellationToken);

    // Ne(true): a Finished Good written before IsDeleted existed is live (the FG FIX1 legacy rule).
    private FilterDefinition<FinishedGood> LiveFinishedGoodsWithGtin() =>
        Builders<FinishedGood>.Filter.Eq(x => x.TenantId, _tenantId)
        & Builders<FinishedGood>.Filter.Ne(x => x.IsDeleted, true)
        & Builders<FinishedGood>.Filter.Type(x => x.Gtin, BsonType.String);

    /// <summary>The tenants whose Finished Goods carry a sales-box GTIN — tenant-free, read-only (the migration runner).</summary>
    public static async Task<IReadOnlyList<Guid>> DiscoverTenantsWithFinishedGoodGtinsAsync(
        IMongoDatabase database, CancellationToken cancellationToken = default)
    {
        var tenants = await (await database.GetCollection<FinishedGood>("mdm_finished_goods").DistinctAsync(
                x => x.TenantId,
                Builders<FinishedGood>.Filter.Ne(x => x.IsDeleted, true)
                & Builders<FinishedGood>.Filter.Type(x => x.Gtin, BsonType.String),
                cancellationToken: cancellationToken))
            .ToListAsync(cancellationToken);
        return tenants.Where(tenant => tenant != Guid.Empty).Distinct().OrderBy(tenant => tenant).ToList();
    }

    // ------------------------------------------------------------------------------------------- the transaction

    /// <summary>
    /// ONE Mongo transaction for a ledger write and its target's write (K-12, N-2). <paramref name="write"/> answers
    /// (commit?, result); a refused write is aborted and its result returned. A transient transaction error re-runs the
    /// whole write; a commit whose result is unknown is committed again; running out of attempts — or a server without
    /// transactions outside Development — is <paramref name="unavailable"/> (503), never a partial write.
    /// </summary>
    internal async Task<T> TransactAsync<T>(Func<IClientSessionHandle?, Task<(bool Commit, T Result)>> write, T unavailable,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            using var session = await _database.Client.StartSessionAsync(cancellationToken: cancellationToken);
            try
            {
                session.StartTransaction(Transaction);
            }
            catch (NotSupportedException)
            {
                return await WithoutTransactionAsync(write, unavailable);
            }

            try
            {
                var (commit, result) = await write(session);
                if (!commit)
                {
                    await AbortQuietlyAsync(session);
                    return result;
                }
                return await CommitAsync(session, cancellationToken) ? result : unavailable;
            }
            catch (MongoCommandException exception) when (exception.Code == 20)
            {
                // "Transaction numbers are only allowed on a replica set member" — a standalone mongod.
                await AbortQuietlyAsync(session);
                return await WithoutTransactionAsync(write, unavailable);
            }
            catch (MongoException exception) when (exception.HasErrorLabel("TransientTransactionError"))
            {
                await AbortQuietlyAsync(session);
                if (attempt >= MaxTransactionAttempts)
                {
                    _logger?.LogWarning(exception, "Product identifier write gave up after {Attempts} transient transaction errors.", attempt);
                    return unavailable;
                }
                await Task.Delay(TimeSpan.FromMilliseconds(15 * attempt), cancellationToken);
            }
            catch
            {
                await AbortQuietlyAsync(session);
                throw;
            }
        }
    }

    private async Task<T> WithoutTransactionAsync<T>(Func<IClientSessionHandle?, Task<(bool Commit, T Result)>> write, T unavailable)
    {
        if (!_storeOptions.AllowNonTransactionalWrites)
        {
            _logger?.LogError("Product identifier write refused: the database cannot run a transaction, so the ledger row and its record could not be written together.");
            return unavailable;
        }
        _logger?.LogWarning("Product identifier write without a transaction (Development, standalone mongod): ledger first, then its record.");
        return (await write(null)).Result;
    }

    private async Task<bool> CommitAsync(IClientSessionHandle session, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await session.CommitTransactionAsync(cancellationToken);
                return true;
            }
            catch (MongoException exception) when (exception.HasErrorLabel("UnknownTransactionCommitResult"))
            {
                if (attempt >= MaxCommitAttempts)
                {
                    _logger?.LogWarning(exception, "Product identifier commit result still unknown after {Attempts} attempts.", attempt);
                    return false;
                }
                await Task.Delay(TimeSpan.FromMilliseconds(10 * attempt), cancellationToken);
            }
        }
    }

    private static async Task AbortQuietlyAsync(IClientSessionHandle session)
    {
        if (!session.IsInTransaction) return;
        try
        {
            await session.AbortTransactionAsync(CancellationToken.None);
        }
        catch (MongoException)
        {
            // Already gone server-side (a write error aborts it); nothing was committed.
        }
    }

    private IFindFluent<ProductIdentifier, ProductIdentifier> Find(IClientSessionHandle? session,
        FilterDefinition<ProductIdentifier> filter) =>
        session is null ? _rows.Find(filter) : _rows.Find(session, filter);
}
