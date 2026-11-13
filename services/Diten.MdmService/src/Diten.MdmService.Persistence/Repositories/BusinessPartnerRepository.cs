using System.Text.RegularExpressions;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.MdmService.Persistence.Repositories;

/// <summary>
/// MOD-0049-FU01 — the business partner store (collection mdm_business_partners).
/// <list type="bullet">
/// <item>Every filter starts with the request's tenant (and IsDeleted = false): another tenant's partner is not there.</item>
/// <item>Every write is one transaction with its history entry (<see cref="MasterDataAtomicWrite"/>): both or neither.</item>
/// <item>Every change of a stored partner is a CONDITIONAL, field-level update (version, and the status the rule needs);
/// there is no whole-document replace and no delete. Contacts are written per contact.</item>
/// <item>A partner without a tax number has NO tax fields in its document (they are removed, never null): the unique
/// (tenant, country, tax number) index only sees documents whose normalised tax number is a string (§4.7, F-3).</item>
/// <item>The constructor does not go to Mongo: the indexes are prepared once per process (<see cref="MongoIndexReadiness"/>);
/// a write waits for them and is refused (Unavailable → 503) without them, a read only starts them.</item>
/// </list>
/// </summary>
public sealed class BusinessPartnerRepository : IBusinessPartnerRepository
{
    public const string CollectionName = "mdm_business_partners";
    public const string CodeIndexName = "ux_mdm_business_partners_tenant_code";
    public const string ShortNameIndexName = "ux_mdm_business_partners_tenant_short_name";
    public const string TaxNumberIndexName = "ux_mdm_business_partners_tenant_country_tax";
    public const string PickerIndexName = "ix_mdm_business_partners_tenant_status_role_short_name";
    public const string LegalNameIndexName = "ix_mdm_business_partners_tenant_legal_name";
    internal const string IndexSet = "business-partner-v1";

    private readonly IMongoDatabase _database;
    private readonly IMongoCollection<BusinessPartner> _partners;
    private readonly IMongoCollection<BsonDocument> _documents;
    private readonly BusinessPartnerHistoryRepository _history;
    private readonly BrandProductStoreOptions _storeOptions;
    private readonly ILogger<BusinessPartnerRepository>? _logger;
    private readonly Guid _tenantId;
    private readonly string _indexKey;

    public BusinessPartnerRepository(
        IMongoDatabase database,
        ITenantContext tenantContext,
        BrandProductStoreOptions? storeOptions = null,
        ILogger<BusinessPartnerRepository>? logger = null)
    {
        _database = database;
        _partners = database.GetCollection<BusinessPartner>(CollectionName);
        _documents = database.GetCollection<BsonDocument>(CollectionName);
        _history = new BusinessPartnerHistoryRepository(database, tenantContext);
        // No options = the production answer: refuse a write that cannot be atomic.
        _storeOptions = storeOptions ?? new BrandProductStoreOptions();
        _logger = logger;
        _tenantId = tenantContext.TenantId;
        _indexKey = MongoIndexReadiness.KeyOf(_partners, IndexSet);
    }

    // Tests set a short budget (a closed port must not hold a test for the default 10 s).
    internal TimeSpan WriteIndexBudget { get; init; } = MongoIndexReadiness.DefaultWriteBudget;

    /// <summary>The commit, replaceable only by the tests that measure a transaction that fails after its writes.</summary>
    internal Func<IClientSessionHandle, CancellationToken, Task>? CommitForTests { get; init; }

    private FilterDefinition<BusinessPartner> TenantFilter =>
        Builders<BusinessPartner>.Filter.Eq(x => x.TenantId, _tenantId)
        & Builders<BusinessPartner>.Filter.Eq(x => x.IsDeleted, false);

    private FilterDefinition<BusinessPartner> ById(Guid id) => TenantFilter & Builders<BusinessPartner>.Filter.Eq(x => x.Id, id);

    public async Task<BusinessPartner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        StartIndexes();
        return await _partners.Find(ById(id)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByShortNameAsync(
        string shortNameNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        StartIndexes();
        var filter = TenantFilter & Builders<BusinessPartner>.Filter.Eq(x => x.ShortNameNormalized, shortNameNormalized);
        if (excludeId is { } id) filter &= Builders<BusinessPartner>.Filter.Ne(x => x.Id, id);
        return await _partners.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsByTaxNumberAsync(
        string countryCode, string taxNumberNormalized, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        StartIndexes();
        var filter = TenantFilter
                     & Builders<BusinessPartner>.Filter.Eq(x => x.Address.CountryCode, countryCode)
                     & Builders<BusinessPartner>.Filter.Eq(x => x.TaxNumberNormalized, taxNumberNormalized);
        if (excludeId is { } id) filter &= Builders<BusinessPartner>.Filter.Ne(x => x.Id, id);
        return await _partners.Find(filter).AnyAsync(cancellationToken);
    }

    public async Task<BusinessPartnerPage> ListAsync(
        BusinessPartnerListCriteria criteria, int skip, int take, CancellationToken cancellationToken = default)
    {
        StartIndexes();
        var filter = TenantFilter;
        if (criteria.Status is { } status)
            filter &= Builders<BusinessPartner>.Filter.Eq(x => x.Status, status);
        if (criteria.Role is { } role)
            filter &= Builders<BusinessPartner>.Filter.ElemMatch(x => x.Roles, x => x.Role == role);
        if (criteria.CountryCode is { } country)
            filter &= Builders<BusinessPartner>.Filter.Eq(x => x.Address.CountryCode, country);
        if (criteria.SearchNormalized is { Length: > 0 } search)
        {
            // The term is matched as text (escaped), never run as a pattern.
            var contains = new BsonRegularExpression(Regex.Escape(search));
            filter &= Builders<BusinessPartner>.Filter.Or(
                Builders<BusinessPartner>.Filter.Regex(x => x.Code, contains),
                Builders<BusinessPartner>.Filter.Regex(x => x.ShortNameNormalized, contains),
                Builders<BusinessPartner>.Filter.Regex(x => x.LegalNameNormalized, contains));
        }

        var total = await _partners.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var sort = Builders<BusinessPartner>.Sort;
        // A stable tiebreak, so the same request always returns the same page.
        var order = (criteria.SortField, criteria.Descending) switch
        {
            (BusinessPartnerSortField.Code, false) => sort.Ascending(x => x.Code),
            (BusinessPartnerSortField.Code, true) => sort.Descending(x => x.Code),
            (BusinessPartnerSortField.LegalName, false) => sort.Ascending(x => x.LegalNameNormalized),
            (BusinessPartnerSortField.LegalName, true) => sort.Descending(x => x.LegalNameNormalized),
            (BusinessPartnerSortField.Status, false) => sort.Ascending(x => x.Status),
            (BusinessPartnerSortField.Status, true) => sort.Descending(x => x.Status),
            (BusinessPartnerSortField.UpdatedAt, false) => sort.Ascending(x => x.UpdatedAtTicks),
            (BusinessPartnerSortField.UpdatedAt, true) => sort.Descending(x => x.UpdatedAtTicks),
            (_, true) => sort.Descending(x => x.ShortNameNormalized),
            _ => sort.Ascending(x => x.ShortNameNormalized)
        };
        var items = await _partners.Find(filter).Sort(order.Ascending(x => x.Id)).Skip(skip).Limit(take).ToListAsync(cancellationToken);
        return new BusinessPartnerPage(items, total);
    }

    public async Task<BusinessPartnerWriteOutcome> CreateWithHistoryAsync(
        BusinessPartner partner, BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        // The tenant is the request's — whatever the caller built into the entity is overwritten.
        partner.TenantId = _tenantId;
        partner.CreatedAt = now;
        partner.UpdatedAt = now;
        partner.UpdatedAtTicks = now.UtcTicks;
        partner.IsDeleted = false;
        partner.Version = 0;

        var document = partner.ToBsonDocument();
        if (partner.TaxNumberNormalized is null)
        {
            // F-3 — no tax number = no tax fields (never null): such partners never meet in the unique index.
            document.Remove(nameof(BusinessPartner.TaxNumber));
            document.Remove(nameof(BusinessPartner.TaxNumberNormalized));
        }

        if (!await IndexesReadyAsync(cancellationToken)) return BusinessPartnerWriteOutcome.Unavailable;
        return await AtomicallyAsync(async session =>
        {
            try
            {
                if (session is null)
                    await _documents.InsertOneAsync(document, cancellationToken: cancellationToken);
                else
                    await _documents.InsertOneAsync(session, document, cancellationToken: cancellationToken);
            }
            catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
            {
                return Duplicate(exception);
            }

            await _history.AppendAsync(session, Stamp(history, partner.Id, partner.Version), cancellationToken);
            return BusinessPartnerWriteOutcome.Written;
        }, cancellationToken);
    }

    public async Task<BusinessPartnerWriteOutcome> UpdateWithHistoryAsync(
        BusinessPartner proposed, int expectedVersion, BusinessPartnerContactChanges contacts,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        // Only the editable fields. Code, Roles, Status, the status fields, the creator and the tenant are never part of
        // an edit; an inactive partner does not match the filter at all (Q-6).
        var filter = ById(proposed.Id)
                     & Builders<BusinessPartner>.Filter.Eq(x => x.Status, nameof(BusinessPartnerStatus.Active))
                     & StoredFilters.AtVersion<BusinessPartner>(expectedVersion);
        var update = Builders<BusinessPartner>.Update
            .Set(x => x.LegalName, proposed.LegalName)
            .Set(x => x.ShortName, proposed.ShortName)
            .Set(x => x.LegalNameNormalized, proposed.LegalNameNormalized)
            .Set(x => x.ShortNameNormalized, proposed.ShortNameNormalized)
            .Set(x => x.Address.CountryCode, proposed.Address.CountryCode)
            .Set(x => x.Address.City, proposed.Address.City)
            .Set(x => x.Address.District, proposed.Address.District)
            .Set(x => x.Address.AddressLine, proposed.Address.AddressLine)
            .Set(x => x.Address.PostalCode, proposed.Address.PostalCode)
            .Set(x => x.UpdatedBy, proposed.UpdatedBy)
            .Set(x => x.UpdatedAt, now)
            .Set(x => x.UpdatedAtTicks, now.UtcTicks)
            .Inc(x => x.Version, 1);
        // F-2 — a cleared tax number REMOVES the two fields ($unset): not null, not an empty string.
        update = proposed.TaxNumberNormalized is null
            ? update.Unset(x => x.TaxNumber).Unset(x => x.TaxNumberNormalized)
            : update.Set(x => x.TaxNumber, proposed.TaxNumber).Set(x => x.TaxNumberNormalized, proposed.TaxNumberNormalized);
        if (contacts.Removed.Count > 0)
            update = update.PullFilter(x => x.Contacts, x => contacts.Removed.Contains(x.ContactId));

        if (!await IndexesReadyAsync(cancellationToken)) return BusinessPartnerWriteOutcome.Unavailable;
        return await AtomicallyAsync(async session =>
        {
            try
            {
                if (await UpdateOneAsync(session, filter, update, cancellationToken) != 1)
                    return BusinessPartnerWriteOutcome.Stale;
            }
            catch (Exception exception) when (MasterDataAtomicWrite.IsDuplicateKey(exception))
            {
                return Duplicate(exception);
            }

            // Contacts, contact by contact: an edited contact gets its fields set, a new one is pushed. The list is never
            // replaced whole, so a field a later version adds to a stored contact survives this version's edit.
            foreach (var contact in contacts.Changed)
            {
                await UpdateOneAsync(session,
                    ById(proposed.Id) & Builders<BusinessPartner>.Filter.ElemMatch(x => x.Contacts, x => x.ContactId == contact.ContactId),
                    Builders<BusinessPartner>.Update
                        .Set("Contacts.$.Type", contact.Type)
                        .Set("Contacts.$.Name", contact.Name)
                        .Set("Contacts.$.Email", contact.Email)
                        .Set("Contacts.$.Phone", contact.Phone),
                    cancellationToken);
            }

            if (contacts.Added.Count > 0)
            {
                await UpdateOneAsync(session, ById(proposed.Id),
                    Builders<BusinessPartner>.Update.PushEach(x => x.Contacts, contacts.Added), cancellationToken);
            }

            await _history.AppendAsync(session, Stamp(history, proposed.Id, expectedVersion + 1), cancellationToken);
            return BusinessPartnerWriteOutcome.Written;
        }, cancellationToken);
    }

    public async Task<BusinessPartnerWriteOutcome> ChangeStatusWithHistoryAsync(
        Guid id, int expectedVersion, string fromStatus, string toStatus, string reason, string? actor,
        BusinessPartnerHistoryEntry history, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var filter = ById(id)
                     & Builders<BusinessPartner>.Filter.Eq(x => x.Status, fromStatus)
                     & StoredFilters.AtVersion<BusinessPartner>(expectedVersion);
        var update = Builders<BusinessPartner>.Update
            .Set(x => x.Status, toStatus)
            .Set(x => x.StatusReason, reason)
            .Set(x => x.StatusChangedAt, now)
            .Set(x => x.StatusChangedBy, actor)
            .Set(x => x.UpdatedBy, actor)
            .Set(x => x.UpdatedAt, now)
            .Set(x => x.UpdatedAtTicks, now.UtcTicks)
            .Inc(x => x.Version, 1);

        if (!await IndexesReadyAsync(cancellationToken)) return BusinessPartnerWriteOutcome.Unavailable;
        return await AtomicallyAsync(async session =>
        {
            if (await UpdateOneAsync(session, filter, update, cancellationToken) != 1)
                return BusinessPartnerWriteOutcome.Stale;
            await _history.AppendAsync(session, Stamp(history, id, expectedVersion + 1), cancellationToken);
            return BusinessPartnerWriteOutcome.Written;
        }, cancellationToken);
    }

    private async Task<long> UpdateOneAsync(
        IClientSessionHandle? session, FilterDefinition<BusinessPartner> filter, UpdateDefinition<BusinessPartner> update,
        CancellationToken cancellationToken)
    {
        var result = session is null
            ? await _partners.UpdateOneAsync(filter, update, cancellationToken: cancellationToken)
            : await _partners.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
        return result.MatchedCount;
    }

    private static BusinessPartnerHistoryEntry Stamp(BusinessPartnerHistoryEntry history, Guid partnerId, int resultVersion)
    {
        history.BusinessPartnerId = partnerId;
        history.ResultVersion = resultVersion;
        return history;
    }

    /// <summary>Which unique index refused the write — the index's name is in the server's message.</summary>
    private static BusinessPartnerWriteOutcome Duplicate(Exception exception)
    {
        var message = exception.Message + " " + exception.InnerException?.Message;
        if (message.Contains(ShortNameIndexName, StringComparison.Ordinal)) return BusinessPartnerWriteOutcome.DuplicateShortName;
        if (message.Contains(TaxNumberIndexName, StringComparison.Ordinal)) return BusinessPartnerWriteOutcome.DuplicateTaxNumber;
        return BusinessPartnerWriteOutcome.DuplicateCode;
    }

    /// <summary>
    /// The partner write and its history entry as ONE transaction (<see cref="MasterDataAtomicWrite"/>): a failed history
    /// insert, or a commit that fails, leaves the partner exactly as it was.
    /// </summary>
    private async Task<BusinessPartnerWriteOutcome> AtomicallyAsync(
        Func<IClientSessionHandle?, Task<BusinessPartnerWriteOutcome>> write, CancellationToken cancellationToken)
    {
        var detail = BusinessPartnerWriteOutcome.Written;
        var outcome = await MasterDataAtomicWrite.RunAsync(_database.Client, _storeOptions, _logger, async session =>
        {
            detail = await write(session);
            return detail == BusinessPartnerWriteOutcome.Written ? BrandWriteOutcome.Written : BrandWriteOutcome.Stale;
        }, cancellationToken, CommitForTests);
        return outcome switch
        {
            BrandWriteOutcome.Written => BusinessPartnerWriteOutcome.Written,
            BrandWriteOutcome.Unavailable => BusinessPartnerWriteOutcome.Unavailable,
            BrandWriteOutcome.Ambiguous => BusinessPartnerWriteOutcome.Ambiguous,
            _ => detail
        };
    }

    // ── indexes (§4.7) ─────────────────────────────────────────────────────────────────────────────────────────

    private void StartIndexes() => MongoIndexReadiness.Start(_indexKey, CreateIndexesAsync, _logger);

    /// <summary>The write gate: the unique indexes are in place, or the write is refused with nothing written.</summary>
    private async Task<bool> IndexesReadyAsync(CancellationToken cancellationToken)
    {
        try
        {
            await MongoIndexReadiness.EnsureForWriteAsync(_indexKey, CreateIndexesAsync, WriteIndexBudget, cancellationToken, logger: _logger);
            return true;
        }
        catch (MongoIndexNotReadyException)
        {
            return false;
        }
    }

    // Tests: a fresh preparation (the test databases are dropped and reused under one name in one process).
    internal Task WhenIndexesReadyAsync(CancellationToken cancellationToken = default) =>
        MongoIndexReadiness.EnsureForWriteAsync(_indexKey, CreateIndexesAsync, WriteIndexBudget, cancellationToken, refresh: true);

    private async Task CreateIndexesAsync(CancellationToken cancellationToken)
    {
        var keys = Builders<BusinessPartner>.IndexKeys;
        var notDeleted = Builders<BusinessPartner>.Filter.Eq(x => x.IsDeleted, false);
        await _partners.Indexes.CreateManyAsync(
        [
            // Code uniqueness covers inactive and soft-deleted partners too: a code is never given twice (RCS-001 §6).
            new CreateIndexModel<BusinessPartner>(
                keys.Ascending(x => x.TenantId).Ascending(x => x.Code),
                new CreateIndexOptions { Unique = true, Name = CodeIndexName }),
            // The database has the last word on the short name when two creates pass the pre-check together.
            new CreateIndexModel<BusinessPartner>(
                keys.Ascending(x => x.TenantId).Ascending(x => x.ShortNameNormalized),
                new CreateIndexOptions<BusinessPartner> { Unique = true, Name = ShortNameIndexName, PartialFilterExpression = notDeleted }),
            // Q-4 — one partner per (tenant, country, tax number). Only documents whose normalised tax number is a
            // STRING are in the index: a partner without a tax number has no such field, so two of them never collide.
            new CreateIndexModel<BusinessPartner>(
                keys.Ascending(x => x.TenantId).Ascending(x => x.Address.CountryCode).Ascending(x => x.TaxNumberNormalized),
                new CreateIndexOptions<BusinessPartner>
                {
                    Unique = true,
                    Name = TaxNumberIndexName,
                    PartialFilterExpression =
                        Builders<BusinessPartner>.Filter.Type(x => x.TaxNumberNormalized, BsonType.String) & notDeleted
                }),
            // The picker (MOD-0179: role + status) and the default order.
            new CreateIndexModel<BusinessPartner>(
                keys.Ascending(x => x.TenantId).Ascending(x => x.Status).Ascending("Roles.Role").Ascending(x => x.ShortNameNormalized),
                new CreateIndexOptions { Name = PickerIndexName }),
            new CreateIndexModel<BusinessPartner>(
                keys.Ascending(x => x.TenantId).Ascending(x => x.LegalNameNormalized),
                new CreateIndexOptions { Name = LegalNameIndexName })
        ], cancellationToken);
        await BusinessPartnerHistoryRepository.CreateIndexesAsync(_database, cancellationToken);
    }
}
