using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.MdmService.Persistence.Repositories;

/// <summary>
/// MOD-0220 §22.3.1 B.4 (MDM-0220-DL1) — the legacy approval backfill store. The typed collection
/// <c>IMongoCollection&lt;LegalEntity&gt;</c> on <c>mdm_legal_entities</c> (the repository's own Guid, enum and
/// DateTimeOffset representations) with an explicit tenant. Two untyped collections outside the strict Legal Entity
/// document (no class map, no index beyond <c>_id</c>): the durable receipts (insert only) and the per-tenant completion
/// markers (insert only; only the manual remedy of §22.5 step 8 deletes one). On the Legal Entity row only
/// ApprovalStatus, UpdatedAt and Version are written — never Code.
/// </summary>
public sealed class LegalEntityApprovalStatusBackfillStore : ILegalEntityApprovalStatusBackfillStore
{
    public const string LegalEntitiesCollection = "mdm_legal_entities";
    public const string ReceiptsCollection = "mdm_legal_entity_approval_backfill_receipts";
    public const string MarkersCollection = "mdm_maintenance_markers";
    public const string MarkerKey = "mdm-0220-dl1-legacy-approval-backfill";

    private readonly IMongoClient _client;
    private readonly IMongoCollection<LegalEntity> _legalEntities;
    private readonly IMongoCollection<BsonDocument> _receipts;
    private readonly IMongoCollection<BsonDocument> _markers;
    private readonly BrandProductStoreOptions _storeOptions;
    private readonly ILogger? _logger;

    public LegalEntityApprovalStatusBackfillStore(
        IMongoDatabase database,
        BrandProductStoreOptions? storeOptions = null,
        ILogger<LegalEntityApprovalStatusBackfillStore>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(database);
        _client = database.Client;
        _legalEntities = database.GetCollection<LegalEntity>(LegalEntitiesCollection);
        _receipts = database.GetCollection<BsonDocument>(ReceiptsCollection);
        _markers = database.GetCollection<BsonDocument>(MarkersCollection);
        // No options = the production answer: a transfer that cannot be atomic is refused (Unavailable).
        _storeOptions = storeOptions ?? new BrandProductStoreOptions();
        _logger = logger;
    }

    /// <summary>
    /// The ONE eligibility rule (pack §22.3.1 B.3; the count script's <c>eligible_filter()</c> is the same): not deleted AND
    /// (ApprovalStatus element absent — <c>$exists: false</c>, never only <c>Eq(Draft)</c>, which misses absent elements —
    /// OR ApprovalStatus == 1 Draft), whatever the OperationalStatus.
    /// </summary>
    internal static FilterDefinition<LegalEntity> EligibleFilter() => Builders<LegalEntity>.Filter.And(
        Builders<LegalEntity>.Filter.Eq(x => x.IsDeleted, false),
        Builders<LegalEntity>.Filter.Or(
            Builders<LegalEntity>.Filter.Exists(x => x.ApprovalStatus, false),
            Builders<LegalEntity>.Filter.Eq(x => x.ApprovalStatus, LegalEntityApprovalStatus.Draft)));

    public async Task<IReadOnlyList<Guid>> GetCandidateTenantsAsync(CancellationToken cancellationToken)
    {
        // A row with no TenantId element is not returned by Distinct; an explicit null fails the typed read
        // (the attempt fails; the gate stays closed); the empty Guid is refused by the runner (§22.3.1 B.2).
        using var cursor = await _legalEntities.DistinctAsync(x => x.TenantId, EligibleFilter(), cancellationToken: cancellationToken);
        return await cursor.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> GetEligibleIdsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var filter = Builders<LegalEntity>.Filter.And(Builders<LegalEntity>.Filter.Eq(x => x.TenantId, tenantId), EligibleFilter());
        return await _legalEntities.Find(filter)
            .Sort(Builders<LegalEntity>.Sort.Ascending(x => x.Id))
            .Project(x => x.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<LegalEntityApprovalBackfillTransfer> TransferAsync(
        Guid tenantId, Guid legalEntityId, CancellationToken cancellationToken)
    {
        var writeFilter = Builders<LegalEntity>.Filter.And(Builders<LegalEntity>.Filter.Eq(x => x.TenantId, tenantId), Builders<LegalEntity>.Filter.Eq(x => x.Id, legalEntityId), EligibleFilter());
        // One receipt per TRANSFER, not per row (review F-17): a row transferred again after the remedy gets a second one.
        var receiptId = $"{tenantId:D}:{legalEntityId:D}:{Guid.NewGuid():D}";
        LegalEntityApprovalStatus? before = null;
        try
        {
            var outcome = await MasterDataAtomicWrite.RunAsync(_client, _storeOptions, _logger, async session =>
            {
                var now = DateTimeOffset.UtcNow;
                BsonDocument receipt;
                if (session is not null)
                {
                    // The server re-evaluates the eligible filter atomically: of two concurrent transfers only one matches.
                    var previous = await _legalEntities.FindOneAndUpdateAsync(session, writeFilter, Transfer(now),
                        new FindOneAndUpdateOptions<LegalEntity, BsonDocument>
                        {
                            ReturnDocument = ReturnDocument.Before,
                            Projection = BeforeProjection
                        }, cancellationToken);
                    if (previous is null) return BrandWriteOutcome.Stale;
                    receipt = Receipt(receiptId, tenantId, legalEntityId, previous, now);
                    before = BeforeOf(previous);
                    // In the same transaction: a receipt that cannot be written aborts the row's write too (Karar 3).
                    await InsertReceiptAsync(session, receipt, cancellationToken);
                    return BrandWriteOutcome.Written;
                }

                // Development's ordered mode on a standalone mongod (MasterDataAtomicWrite): read the row, write the receipt
                // FIRST, then the row at the read Version — a receipt is never missing; an orphan receipt is possible here.
                var current = await _legalEntities.Find(writeFilter).Project(BeforeProjection).FirstOrDefaultAsync(cancellationToken);
                if (current is null) return BrandWriteOutcome.Stale;
                receipt = Receipt(receiptId, tenantId, legalEntityId, current, now);
                before = BeforeOf(current);
                await InsertReceiptAsync(null, receipt, cancellationToken);
                var atVersion = writeFilter & StoredFilters.AtVersion<LegalEntity>(VersionOf(current));
                var result = await _legalEntities.UpdateOneAsync(atVersion, Transfer(now), cancellationToken: cancellationToken);
                return result.ModifiedCount == 1 ? BrandWriteOutcome.Written : BrandWriteOutcome.Stale;
            }, cancellationToken);
            return new LegalEntityApprovalBackfillTransfer(outcome, outcome == BrandWriteOutcome.Written ? before : null);
        }
        catch (MongoException exception) when (!cancellationToken.IsCancellationRequested)
        {
            // A receipt the server refused (duplicate key, validation) or a store fault: nothing committed — refused.
            // No exception object and no exception text in the log (§22.3.1 G.4): driver messages carry host names.
            _logger?.LogWarning("mdm.legal_entity.approval_backfill.transfer_failed: the row and its receipt were not written ({ErrorType}).", exception.GetType().Name);
            return new LegalEntityApprovalBackfillTransfer(BrandWriteOutcome.Unavailable, null);
        }
    }

    public async Task<bool> MarkerExistsAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await _markers.Find(Builders<BsonDocument>.Filter.Eq("_id", MarkerId(tenantId))).Limit(1).AnyAsync(cancellationToken);

    public async Task<bool> MarkAsync(Guid tenantId, int transferredCount, CancellationToken cancellationToken)
    {
        try
        {
            await _markers.InsertOneAsync(new BsonDocument
            {
                { "_id", MarkerId(tenantId) },
                { "Key", MarkerKey },
                { "TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard) },
                { "CompletedAtUtc", new BsonDateTime(DateTime.UtcNow) },
                { "TransferredCount", new BsonInt32(transferredCount) }
            }, cancellationToken: cancellationToken);
            return true;
        }
        catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
        {
            return false; // another replica marked the tenant first: marked
        }
    }

    internal static string MarkerId(Guid tenantId) => $"{MarkerKey}:{tenantId:D}";

    private static readonly ProjectionDefinition<LegalEntity, BsonDocument> BeforeProjection =
        new BsonDocumentProjectionDefinition<LegalEntity, BsonDocument>(new BsonDocument
        {
            { "Version", 1 },
            { "ApprovalStatus", 1 },
            { "OperationalStatus", 1 }
        });

    private static UpdateDefinition<LegalEntity> Transfer(DateTimeOffset now) => Builders<LegalEntity>.Update
        .Set(x => x.ApprovalStatus, LegalEntityApprovalStatus.Approved)
        .Set(x => x.UpdatedAt, now)
        .Inc(x => x.Version, 1);

    private static int VersionOf(BsonDocument row) =>
        row.TryGetValue("Version", out var version) && version.IsInt32 ? version.AsInt32 : 0;

    private static LegalEntityApprovalStatus? BeforeOf(BsonDocument row) =>
        row.Contains("ApprovalStatus") ? LegalEntityApprovalStatus.Draft : null;

    private static BsonDocument Receipt(string receiptId, Guid tenantId, Guid legalEntityId, BsonDocument previous, DateTimeOffset now)
    {
        var absent = !previous.Contains("ApprovalStatus");
        return new BsonDocument
        {
            { "_id", receiptId },
            { "TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard) },
            { "LegalEntityId", new BsonBinaryData(legalEntityId, GuidRepresentation.Standard) },
            { "BeforeVersion", new BsonInt32(VersionOf(previous)) },
            { "BeforeApprovalStatus", absent ? BsonNull.Value : new BsonInt32((int)LegalEntityApprovalStatus.Draft) },
            { "BeforeApprovalStatusName", absent ? "ABSENT" : "DRAFT" },
            { "AfterApprovalStatus", new BsonInt32((int)LegalEntityApprovalStatus.Approved) },
            { "AfterApprovalStatusName", "APPROVED" },
            { "OperationalStatus", previous.TryGetValue("OperationalStatus", out var operational) ? operational : BsonNull.Value },
            { "OccurredAtUtc", new BsonDateTime(now.UtcDateTime) },
            { "ActorType", "system" },
            { "Reason", "LEGACY_RECORD_BACKFILL" },
            { "Source", "MDM-0220-DL1" }
        };
    }

    private Task InsertReceiptAsync(IClientSessionHandle? session, BsonDocument receipt, CancellationToken cancellationToken) =>
        session is null
            ? _receipts.InsertOneAsync(receipt, cancellationToken: cancellationToken)
            : _receipts.InsertOneAsync(session, receipt, cancellationToken: cancellationToken);
}
