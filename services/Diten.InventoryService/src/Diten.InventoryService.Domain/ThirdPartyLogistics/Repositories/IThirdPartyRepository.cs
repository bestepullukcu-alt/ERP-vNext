using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;

public sealed record ThirdPartyPartnerQuery(IReadOnlyCollection<ThirdPartyPartnerStatus> Statuses, string? Search, int Page, int PageSize);

public sealed record ThirdPartyPartnerPage(IReadOnlyList<ThirdPartyPartner> Items, long Total);

public sealed record ThirdPartyChannelQuery(Guid? PartnerId, IReadOnlyCollection<ThirdPartyChannelStatus> Statuses, int Page, int PageSize);

public sealed record ThirdPartyChannelPage(IReadOnlyList<ThirdPartyChannel> Items, long Total);

public sealed record ThirdPartyMappingQuery(Guid? PartnerId, IReadOnlyCollection<ThirdPartyMappingKind> Kinds, IReadOnlyCollection<ThirdPartyMappingStatus> Statuses,
    int Page, int PageSize);

public sealed record ThirdPartyMappingPage(IReadOnlyList<ThirdPartyMapping> Items, long Total);

/// <summary>What a write transaction did: how many records it changed and the entity the central record names.</summary>
public sealed record ThirdPartyWriteOutcome(int Affected, Guid? EntityId);

/// <summary>The unique indexes a MOD-0179 DL-1 write can hit (pack §4.9).</summary>
public enum ThirdPartyUniqueIndex
{
    PartnerBusinessPartner,
    PartnerWarehouse,
    ChannelName,
    ChannelInboundKey,
    MappingPartnerValue,
    MappingOurRef,
    CommandRequest
}

public sealed class ThirdPartyDuplicateException(ThirdPartyUniqueIndex index, Exception? inner = null) : Exception($"Duplicate on {index}.", inner)
{
    public ThirdPartyUniqueIndex Index { get; } = index;
}

/// <summary>The store could not be read or written: the request answers 503 and nothing is written.</summary>
public sealed class ThirdPartyStoreUnavailableException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>
/// MOD-0179 partner links, channels, mappings and the command idempotency records (pack §3, §4). Every member is bound to the caller's
/// resolved Tenant + LegalEntity — another tenant's or company's record does not exist here (404). Nothing is ever deleted: this interface
/// has no delete member (pack §2.3 rule 6, G-0179-01). Every change goes through <see cref="InTransactionAsync"/>.
/// </summary>
public interface IThirdPartyRepository
{
    // ── partners ──
    Task<ThirdPartyPartner?> FindPartnerAsync(Guid partnerId, CancellationToken cancellationToken = default);

    Task<ThirdPartyPartner?> FindPartnerByBusinessPartnerAsync(Guid businessPartnerId, CancellationToken cancellationToken = default);

    /// <summary>The first of <paramref name="warehouseIds"/> that an ACTIVE partner other than <paramref name="exceptPartnerId"/> holds; null = none.</summary>
    Task<Guid?> WarehouseOfAnotherActivePartnerAsync(IReadOnlyCollection<Guid> warehouseIds, Guid? exceptPartnerId, CancellationToken cancellationToken = default);

    Task<ThirdPartyPartnerPage> ListPartnersAsync(ThirdPartyPartnerQuery query, CancellationToken cancellationToken = default);

    // ── channels ──
    Task<ThirdPartyChannel?> FindChannelAsync(Guid channelId, CancellationToken cancellationToken = default);

    Task<ThirdPartyChannelPage> ListChannelsAsync(ThirdPartyChannelQuery query, CancellationToken cancellationToken = default);

    // ── mappings ──
    Task<ThirdPartyMapping?> FindMappingAsync(Guid mappingId, CancellationToken cancellationToken = default);

    /// <summary>The ACTIVE mapping of the partner value — an inactive mapping is never returned (pack §4.3, AC-11: it is not used).</summary>
    Task<ThirdPartyMapping?> FindActiveMappingAsync(Guid partnerId, ThirdPartyMappingKind kind, string partnerValue, CancellationToken cancellationToken = default);

    Task<ThirdPartyMappingPage> ListMappingsAsync(ThirdPartyMappingQuery query, CancellationToken cancellationToken = default);

    // ── command idempotency ──
    Task<ThirdPartyCommandRequest?> FindRequestAsync(Guid actorUserId, string requestOp, string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs <paramref name="work"/> in ONE multi-document transaction; the central-audit event is enlisted only when the work changed a record
    /// (<see cref="ThirdPartyWriteOutcome.Affected"/> &gt; 0). A unique-index refusal surfaces as <see cref="ThirdPartyDuplicateException"/>.
    /// </summary>
    Task<ThirdPartyWriteOutcome> InTransactionAsync(Func<IThirdPartyWriteSession, CancellationToken, Task<ThirdPartyWriteOutcome>> work,
        CancellationToken cancellationToken = default);
}

/// <summary>The writes of one MOD-0179 transaction. There is no delete.</summary>
public interface IThirdPartyWriteSession
{
    Task InsertPartnerAsync(ThirdPartyPartner partner, CancellationToken cancellationToken = default);

    /// <summary>Replaces the partner if the stored version is still <paramref name="expectedVersion"/>; false = 0 records.</summary>
    Task<bool> UpdatePartnerAsync(ThirdPartyPartner partner, int expectedVersion, CancellationToken cancellationToken = default);

    Task InsertChannelAsync(ThirdPartyChannel channel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the channel's OWN members (name, warehouses, state, the secret-free API settings) with its new version if the stored version is
    /// still <paramref name="expectedVersion"/>; false = 0 records. The technical signal members, the inbound key id and the secret
    /// references are never written here.
    /// </summary>
    Task<bool> UpdateChannelAsync(ThirdPartyChannel channel, int expectedVersion, CancellationToken cancellationToken = default);

    Task InsertMappingAsync(ThirdPartyMapping mapping, CancellationToken cancellationToken = default);

    Task<bool> UpdateMappingAsync(ThirdPartyMapping mapping, int expectedVersion, CancellationToken cancellationToken = default);

    Task InsertRequestAsync(ThirdPartyCommandRequest request, CancellationToken cancellationToken = default);
}
