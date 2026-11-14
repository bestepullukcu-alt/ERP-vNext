using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 records on MongoDB (the MOD-0181 / MOD-0180 / MOD-0182 repository pattern). Every query starts from the caller's Tenant +
/// LegalEntity — there is no overload without the scope (AC-5 sabotage: drop the tenant / company predicate → the isolation tests are red).
/// Every change runs in ONE transaction through <see cref="ThirdPartyTransactions"/>. Only the <c>wms_tpl_*</c> collections are touched here
/// — no other module's collection (pack §2.3 rule 2) — and nothing is ever deleted.
/// </summary>
public sealed class ThirdPartyRepository : IThirdPartyRepository
{
    private readonly IMongoClient _client;
    private readonly IMongoCollection<ThirdPartyPartner> _partners;
    private readonly IMongoCollection<ThirdPartyChannel> _channels;
    private readonly IMongoCollection<ThirdPartyMapping> _mappings;
    private readonly IMongoCollection<ThirdPartyCommandRequest> _requests;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public ThirdPartyRepository(IMongoClient client, IMongoDatabase database, ITenantContext tenant)
    {
        _client = client;
        _partners = database.GetCollection<ThirdPartyPartner>(ThirdPartyLogisticsCollections.Partners);
        _channels = database.GetCollection<ThirdPartyChannel>(ThirdPartyLogisticsCollections.Channels);
        _mappings = database.GetCollection<ThirdPartyMapping>(ThirdPartyLogisticsCollections.Mappings);
        _requests = database.GetCollection<ThirdPartyCommandRequest>(ThirdPartyLogisticsCollections.CommandRequests);
        _tenantId = tenant.TenantId;
        _legalEntityId = tenant.LegalEntityId;
    }

    private FilterDefinition<T> Company<T>() where T : EntityBase
        => Builders<T>.Filter.Eq(x => x.TenantId, _tenantId) & Builders<T>.Filter.Eq(x => x.LegalEntityId, _legalEntityId)
           & Builders<T>.Filter.Eq(x => x.IsDeleted, false);

    private void Stamp(EntityBase entity)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
    }

    /// <summary>A store that cannot be reached is one failure for the caller (503, nothing written) — never a half answer.</summary>
    private static async Task<T> ReadAsync<T>(Func<Task<T>> read)
    {
        try
        {
            return await read();
        }
        catch (Exception ex) when (ThirdPartyStoreFailure.IsUnavailable(ex))
        {
            throw new ThirdPartyStoreUnavailableException("The 3PL store could not be reached.", ex);
        }
    }

    // ── partners ──────────────────────────────────────────────────────────────────────────────────────────

    public Task<ThirdPartyPartner?> FindPartnerAsync(Guid partnerId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ThirdPartyPartner?)await _partners.Find(Company<ThirdPartyPartner>() & Builders<ThirdPartyPartner>.Filter.Eq(x => x.Id, partnerId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<ThirdPartyPartner?> FindPartnerByBusinessPartnerAsync(Guid businessPartnerId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ThirdPartyPartner?)await _partners
            .Find(Company<ThirdPartyPartner>() & Builders<ThirdPartyPartner>.Filter.Eq(x => x.BusinessPartnerId, businessPartnerId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<Guid?> WarehouseOfAnotherActivePartnerAsync(IReadOnlyCollection<Guid> warehouseIds, Guid? exceptPartnerId,
        CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyPartner>.Filter;
        var filter = Company<ThirdPartyPartner>() & f.Eq(x => x.Status, ThirdPartyPartnerStatus.Active) & f.AnyIn(x => x.WarehouseIds, warehouseIds);
        if (exceptPartnerId is { } except) filter &= f.Ne(x => x.Id, except);
        return ReadAsync(async () =>
        {
            var holder = await _partners.Find(filter).FirstOrDefaultAsync(cancellationToken);
            return holder is null ? (Guid?)null : holder.WarehouseIds.First(warehouseIds.Contains);
        });
    }

    public Task<ThirdPartyPartnerPage> ListPartnersAsync(ThirdPartyPartnerQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyPartner>.Filter;
        var filter = Company<ThirdPartyPartner>();
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);
        if (query.Search is not null) filter &= f.Regex(x => x.PartnerCode, new BsonRegularExpression(Regex.Escape(query.Search), "i"));

        return ReadAsync(async () =>
        {
            var total = await _partners.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _partners.Find(filter).Sort(Builders<ThirdPartyPartner>.Sort.Ascending(x => x.PartnerCode).Ascending(x => x.Id))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new ThirdPartyPartnerPage(items, total);
        });
    }

    // ── channels ──────────────────────────────────────────────────────────────────────────────────────────

    public Task<ThirdPartyChannel?> FindChannelAsync(Guid channelId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ThirdPartyChannel?)await _channels.Find(Company<ThirdPartyChannel>() & Builders<ThirdPartyChannel>.Filter.Eq(x => x.Id, channelId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<ThirdPartyChannelPage> ListChannelsAsync(ThirdPartyChannelQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyChannel>.Filter;
        var filter = Company<ThirdPartyChannel>();
        if (query.PartnerId is { } partnerId) filter &= f.Eq(x => x.PartnerId, partnerId);
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);

        return ReadAsync(async () =>
        {
            var total = await _channels.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _channels.Find(filter).Sort(Builders<ThirdPartyChannel>.Sort.Ascending(x => x.Name).Ascending(x => x.Id))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new ThirdPartyChannelPage(items, total);
        });
    }

    // ── mappings ──────────────────────────────────────────────────────────────────────────────────────────

    public Task<ThirdPartyMapping?> FindMappingAsync(Guid mappingId, CancellationToken cancellationToken = default)
        => ReadAsync(async () => (ThirdPartyMapping?)await _mappings.Find(Company<ThirdPartyMapping>() & Builders<ThirdPartyMapping>.Filter.Eq(x => x.Id, mappingId))
            .FirstOrDefaultAsync(cancellationToken));

    public Task<ThirdPartyMapping?> FindActiveMappingAsync(Guid partnerId, ThirdPartyMappingKind kind, string partnerValue,
        CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyMapping>.Filter;
        return ReadAsync(async () => (ThirdPartyMapping?)await _mappings
            .Find(Company<ThirdPartyMapping>() & f.Eq(x => x.PartnerId, partnerId) & f.Eq(x => x.Kind, kind) & f.Eq(x => x.PartnerValue, partnerValue)
                  & f.Eq(x => x.Status, ThirdPartyMappingStatus.Active)).FirstOrDefaultAsync(cancellationToken));
    }

    public Task<ThirdPartyMappingPage> ListMappingsAsync(ThirdPartyMappingQuery query, CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyMapping>.Filter;
        var filter = Company<ThirdPartyMapping>();
        if (query.PartnerId is { } partnerId) filter &= f.Eq(x => x.PartnerId, partnerId);
        if (query.Kinds.Count > 0) filter &= f.In(x => x.Kind, query.Kinds);
        if (query.Statuses.Count > 0) filter &= f.In(x => x.Status, query.Statuses);

        return ReadAsync(async () =>
        {
            var total = await _mappings.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            var items = await _mappings.Find(filter)
                .Sort(Builders<ThirdPartyMapping>.Sort.Ascending(x => x.Kind).Ascending(x => x.PartnerValue).Ascending(x => x.Id))
                .Skip((query.Page - 1) * query.PageSize).Limit(query.PageSize).ToListAsync(cancellationToken);
            return new ThirdPartyMappingPage(items, total);
        });
    }

    // ── command idempotency ───────────────────────────────────────────────────────────────────────────────

    public Task<ThirdPartyCommandRequest?> FindRequestAsync(Guid actorUserId, string requestOp, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var f = Builders<ThirdPartyCommandRequest>.Filter;
        return ReadAsync(async () => (ThirdPartyCommandRequest?)await _requests
            .Find(Company<ThirdPartyCommandRequest>() & f.Eq(x => x.ActorUserId, actorUserId) & f.Eq(x => x.RequestOp, requestOp)
                  & f.Eq(x => x.IdempotencyKey, idempotencyKey)).FirstOrDefaultAsync(cancellationToken));
    }

    // ── writes ────────────────────────────────────────────────────────────────────────────────────────────

    public async Task<ThirdPartyWriteOutcome> InTransactionAsync(Func<IThirdPartyWriteSession, CancellationToken, Task<ThirdPartyWriteOutcome>> work,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await ThirdPartyTransactions.InTransactionAsync(_client, (session, ct) => work(new WriteSession(this, session), ct), cancellationToken);
        }
        catch (MongoWriteException ex) when (UniqueIndexOf(ex.WriteError?.Category, ex.WriteError?.Message) is { } index)
        {
            throw new ThirdPartyDuplicateException(index, ex);
        }
        catch (MongoCommandException ex) when (ex.Code == 11000 && UniqueIndexOf(ServerErrorCategory.DuplicateKey, ex.Message) is { } index)
        {
            throw new ThirdPartyDuplicateException(index, ex);
        }
        catch (MongoBulkWriteException ex) when (ex.WriteErrors.Select(e => UniqueIndexOf(e.Category, e.Message)).FirstOrDefault(i => i is not null) is { } index)
        {
            throw new ThirdPartyDuplicateException(index, ex);
        }
        catch (Exception ex) when (ThirdPartyStoreFailure.IsUnavailable(ex))
        {
            throw new ThirdPartyStoreUnavailableException("The 3PL store could not be written.", ex);
        }
    }

    internal static ThirdPartyUniqueIndex? UniqueIndexOf(ServerErrorCategory? category, string? message)
    {
        if (category != ServerErrorCategory.DuplicateKey || message is null) return null;
        if (message.Contains(ThirdPartyIndexConfiguration.PartnerBusinessPartnerIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.PartnerBusinessPartner;
        if (message.Contains(ThirdPartyIndexConfiguration.PartnerWarehouseIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.PartnerWarehouse;
        if (message.Contains(ThirdPartyIndexConfiguration.ChannelNameIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.ChannelName;
        if (message.Contains(ThirdPartyIndexConfiguration.ChannelInboundKeyIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.ChannelInboundKey;
        if (message.Contains(ThirdPartyIndexConfiguration.MappingPartnerValueIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.MappingPartnerValue;
        if (message.Contains(ThirdPartyIndexConfiguration.MappingOurRefIndex, StringComparison.Ordinal)) return ThirdPartyUniqueIndex.MappingOurRef;
        return message.Contains(ThirdPartyIndexConfiguration.CommandRequestIndex, StringComparison.Ordinal) ? ThirdPartyUniqueIndex.CommandRequest : null;
    }

    private sealed class WriteSession(ThirdPartyRepository owner, IClientSessionHandle session) : IThirdPartyWriteSession
    {
        public Task InsertPartnerAsync(ThirdPartyPartner partner, CancellationToken cancellationToken = default)
        {
            owner.Stamp(partner);
            return owner._partners.InsertOneAsync(session, partner, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdatePartnerAsync(ThirdPartyPartner partner, int expectedVersion, CancellationToken cancellationToken = default)
        {
            owner.Stamp(partner);
            var f = Builders<ThirdPartyPartner>.Filter;
            var filter = owner.Company<ThirdPartyPartner>() & f.Eq(x => x.Id, partner.Id) & f.Eq(x => x.Version, expectedVersion);
            var result = await owner._partners.ReplaceOneAsync(session, filter, partner, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertChannelAsync(ThirdPartyChannel channel, CancellationToken cancellationToken = default)
        {
            owner.Stamp(channel);
            return owner._channels.InsertOneAsync(session, channel, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateChannelAsync(ThirdPartyChannel channel, int expectedVersion, CancellationToken cancellationToken = default)
        {
            var f = Builders<ThirdPartyChannel>.Filter;
            var filter = owner.Company<ThirdPartyChannel>() & f.Eq(x => x.Id, channel.Id) & f.Eq(x => x.Version, expectedVersion);
            // the channel's OWN members only — the technical signal members, the inbound key id and the secret references are not written here
            var update = Builders<ThirdPartyChannel>.Update.Set(x => x.Name, channel.Name).Set(x => x.WarehouseIds, channel.WarehouseIds)
                .Set(x => x.Status, channel.Status).Set(x => x.StatusReason, channel.StatusReason).Set(x => x.StatusChangedAt, channel.StatusChangedAt)
                .Set(x => x.StatusChangedBy, channel.StatusChangedBy).Set(x => x.UpdatedAt, channel.UpdatedAt).Set(x => x.Version, channel.Version);
            if (channel.Api is { } api)
            {
                update = update.Set(x => x.Api!.OutboundBaseUrl, api.OutboundBaseUrl).Set(x => x.Api!.AuthType, api.AuthType)
                    .Set(x => x.Api!.TimeoutSeconds, api.TimeoutSeconds);
            }

            var result = await owner._channels.UpdateOneAsync(session, filter, update, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertMappingAsync(ThirdPartyMapping mapping, CancellationToken cancellationToken = default)
        {
            owner.Stamp(mapping);
            return owner._mappings.InsertOneAsync(session, mapping, cancellationToken: cancellationToken);
        }

        public async Task<bool> UpdateMappingAsync(ThirdPartyMapping mapping, int expectedVersion, CancellationToken cancellationToken = default)
        {
            owner.Stamp(mapping);
            var f = Builders<ThirdPartyMapping>.Filter;
            var filter = owner.Company<ThirdPartyMapping>() & f.Eq(x => x.Id, mapping.Id) & f.Eq(x => x.Version, expectedVersion);
            var result = await owner._mappings.ReplaceOneAsync(session, filter, mapping, cancellationToken: cancellationToken);
            return result.MatchedCount == 1;
        }

        public Task InsertRequestAsync(ThirdPartyCommandRequest request, CancellationToken cancellationToken = default)
        {
            owner.Stamp(request);
            return owner._requests.InsertOneAsync(session, request, cancellationToken: cancellationToken);
        }
    }
}

/// <summary>Which exceptions mean "the store did not answer" (503) rather than a rule or a duplicate.</summary>
internal static class ThirdPartyStoreFailure
{
    public static bool IsUnavailable(Exception ex)
        => ex is TimeoutException or MongoConnectionException or MongoNotPrimaryException or MongoNodeIsRecoveringException
            or MongoExecutionTimeoutException or MongoClientException { InnerException: TimeoutException };
}
