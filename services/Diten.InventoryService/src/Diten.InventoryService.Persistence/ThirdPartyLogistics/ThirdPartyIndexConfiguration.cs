using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.ThirdPartyLogistics;

/// <summary>
/// MOD-0179 indexes of DL-1 (pack §4.9 — tenant + company first, except the inbound key). The unique ones are load-bearing: a business
/// partner is linked once per company; a warehouse belongs to one ACTIVE partner (multikey, partial); a channel name is unique within its
/// partner; the inbound key id is unique GLOBALLY (the inbound endpoint finds tenant, company and channel by it — DL-5); among the ACTIVE
/// mappings of a partner and kind both the partner value and our reference are unique; and the command request key. The message,
/// exception, instruction and reconciliation indexes of §4.9 come with their slices. Other modules' collections get no index from here.
/// </summary>
public static class ThirdPartyIndexConfiguration
{
    public const string PartnerBusinessPartnerIndex = "ux_wms_tpl_partner_business_partner";
    public const string PartnerWarehouseIndex = "ux_wms_tpl_partner_active_warehouse";
    public const string ChannelNameIndex = "ux_wms_tpl_channel_partner_name";
    public const string ChannelInboundKeyIndex = "ux_wms_tpl_channel_inbound_key";
    public const string MappingPartnerValueIndex = "ux_wms_tpl_mapping_active_partner_value";
    public const string MappingOurRefIndex = "ux_wms_tpl_mapping_active_our_ref";
    public const string CommandRequestIndex = "ux_wms_tpl_command_request";

    public static readonly IReadOnlyList<string> UniqueIndexes =
    [
        PartnerBusinessPartnerIndex, PartnerWarehouseIndex, ChannelNameIndex, ChannelInboundKeyIndex, MappingPartnerValueIndex, MappingOurRefIndex,
        CommandRequestIndex
    ];

    public static async Task ApplyAsync(IMongoDatabase database, CancellationToken ct = default)
    {
        var partners = Builders<ThirdPartyPartner>.IndexKeys;
        await database.GetCollection<ThirdPartyPartner>(ThirdPartyLogisticsCollections.Partners).Indexes.CreateManyAsync(
        [
            new(partners.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.BusinessPartnerId),
                new CreateIndexOptions { Name = PartnerBusinessPartnerIndex, Unique = true }),
            // multikey over WarehouseIds, only the ACTIVE partners: a warehouse belongs to one active partner (a suspended partner frees it)
            new(partners.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.WarehouseIds),
                new CreateIndexOptions<ThirdPartyPartner>
                {
                    Name = PartnerWarehouseIndex, Unique = true,
                    PartialFilterExpression = Builders<ThirdPartyPartner>.Filter.Eq(x => x.Status, ThirdPartyPartnerStatus.Active)
                }),
            new(partners.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.Status).Ascending(x => x.PartnerCode),
                new CreateIndexOptions { Name = "ix_wms_tpl_partner_status_code" })
        ], ct);

        var channels = Builders<ThirdPartyChannel>.IndexKeys;
        await database.GetCollection<ThirdPartyChannel>(ThirdPartyLogisticsCollections.Channels).Indexes.CreateManyAsync(
        [
            new(channels.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PartnerId).Ascending(x => x.Name),
                new CreateIndexOptions { Name = ChannelNameIndex, Unique = true }),
            // GLOBAL (no tenant / company prefix): the inbound endpoint has nothing but the key
            new(channels.Ascending(x => x.Api!.InboundKeyId),
                new CreateIndexOptions<ThirdPartyChannel>
                {
                    Name = ChannelInboundKeyIndex, Unique = true,
                    PartialFilterExpression = new BsonDocument("Api.InboundKeyId", new BsonDocument("$type", "string"))
                })
        ], ct);

        var mappings = Builders<ThirdPartyMapping>.IndexKeys;
        var activeMapping = Builders<ThirdPartyMapping>.Filter.Eq(x => x.Status, ThirdPartyMappingStatus.Active);
        await database.GetCollection<ThirdPartyMapping>(ThirdPartyLogisticsCollections.Mappings).Indexes.CreateManyAsync(
        [
            new(mappings.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PartnerId).Ascending(x => x.Kind)
                    .Ascending(x => x.PartnerValue),
                new CreateIndexOptions<ThirdPartyMapping> { Name = MappingPartnerValueIndex, Unique = true, PartialFilterExpression = activeMapping }),
            new(mappings.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.PartnerId).Ascending(x => x.Kind)
                    .Ascending(x => x.OurRef),
                new CreateIndexOptions<ThirdPartyMapping> { Name = MappingOurRefIndex, Unique = true, PartialFilterExpression = activeMapping })
        ], ct);

        var requests = Builders<ThirdPartyCommandRequest>.IndexKeys;
        await database.GetCollection<ThirdPartyCommandRequest>(ThirdPartyLogisticsCollections.CommandRequests).Indexes.CreateManyAsync(
        [
            new(requests.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.ActorUserId).Ascending(x => x.RequestOp)
                    .Ascending(x => x.IdempotencyKey),
                new CreateIndexOptions { Name = CommandRequestIndex, Unique = true })
        ], ct);
    }
}

/// <summary>
/// Startup gate of the MOD-0179 indexes (fail-closed, the MOD-0178 / MOD-0181 / MOD-0180 / MOD-0182 rule): the unique indexes carry "one
/// active partner per warehouse", the mapping uniqueness and the request keys, so the host refuses to start without them. Its own hosted
/// service; the shared index files stay untouched.
/// </summary>
public sealed class ThirdPartyIndexInitializerHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ThirdPartyIndexInitializerHostedService> _logger;

    public ThirdPartyIndexInitializerHostedService(IServiceScopeFactory scopeFactory, ILogger<ThirdPartyIndexInitializerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        try
        {
            await ThirdPartyIndexConfiguration.ApplyAsync(database, cancellationToken);
            _logger.LogInformation("MOD-0179 Mongo indexes ensured on database {Database}.", database.DatabaseNamespace.DatabaseName);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogCritical(ex, "MOD-0179 index gate failed; refusing to start.");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
