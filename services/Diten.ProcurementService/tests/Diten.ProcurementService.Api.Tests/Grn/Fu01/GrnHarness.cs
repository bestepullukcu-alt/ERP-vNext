using Diten.ProcurementService.Api.Tests.RequisitionPo;
using Diten.ProcurementService.Api.Tests.Sourcing;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Infrastructure.Clients;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using Diten.Shared.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.ProcurementService.Api.Tests.Grn.Fu01;

/// <summary>
/// The PRODUCTION <see cref="GrnRepository"/> with test hooks around it (WP §6: "test kancaları yalnız test projesinde") —
/// every write is noted in the shared journal (so a test can order writes against upstream calls) and a test can run
/// something between a handler's read and its conditional write, or make one write fail. No production code knows about it.
/// </summary>
public sealed class HookedGrnRepository(IGrnRepository inner, FakeUpstream upstream) : IGrnRepository
{
    /// <summary>Runs after the handler read the record and before the lease is taken.</summary>
    public Func<Task>? BeforeAcquire { get; set; }

    /// <summary>Runs after the delete / bulk-delete / resolve handler read the record(s) and before the conditional write.</summary>
    public Func<Task>? BeforeConditionalWrite { get; set; }

    /// <summary>Called before every lease-holder write; throwing fails that write (a crash between INVENTORY's answer and the line write).</summary>
    public Action<GoodsReceipt>? BeforeSave { get; set; }

    public int Reads { get; private set; }

    public Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(string? poId = null, GrnStatus? status = null, CancellationToken cancellationToken = default)
        => inner.GetAllAsync(poId, status, cancellationToken);

    public Task<GoodsReceipt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) { Reads++; return inner.GetByIdAsync(id, cancellationToken); }

    public Task<GoodsReceipt?> GetByGrnIdAsync(string grnId, CancellationToken cancellationToken = default) { Reads++; return inner.GetByGrnIdAsync(grnId, cancellationToken); }

    public Task<GoodsReceipt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    { Reads++; return inner.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken); }

    public Task<GoodsReceipt?> GetByIdempotencyKeyIncludingDeletedAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    { Reads++; return inner.GetByIdempotencyKeyIncludingDeletedAsync(idempotencyKey, cancellationToken); }

    public Task<GoodsReceipt?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken cancellationToken = default)
    { Reads++; return inner.GetByIdIncludingDeletedAsync(id, cancellationToken); }

    public Task<GoodsReceipt> CreateAsync(GoodsReceipt entity, CancellationToken cancellationToken = default) => inner.CreateAsync(entity, cancellationToken);

    public async Task<GoodsReceipt> CreateDraftAsync(GoodsReceipt entity, CancellationToken cancellationToken = default)
    {
        var created = await inner.CreateDraftAsync(entity, cancellationToken);
        upstream.Log("repo draft");
        return created;
    }

    public Task<bool> UpdateAsync(GoodsReceipt entity, int expectedVersion, CancellationToken cancellationToken = default)
        => inner.UpdateAsync(entity, expectedVersion, cancellationToken);

    public async Task<GoodsReceipt?> TryAcquireClaimAsync(Guid id, int expectedVersion, DateTimeOffset now, DateTimeOffset claimExpiresAt, CancellationToken cancellationToken = default)
    {
        if (BeforeAcquire is { } hook)
        {
            BeforeAcquire = null;
            await hook();
        }

        var claimed = await inner.TryAcquireClaimAsync(id, expectedVersion, now, claimExpiresAt, cancellationToken);
        upstream.Log(claimed is null ? "repo acquire refused" : "repo acquire");
        return claimed;
    }

    public async Task<bool> SaveClaimedAsync(GoodsReceipt entity, int expectedVersion, string claimToken, bool enlistCentralAudit, CancellationToken cancellationToken = default)
    {
        BeforeSave?.Invoke(entity);
        var written = await inner.SaveClaimedAsync(entity, expectedVersion, claimToken, enlistCentralAudit, cancellationToken);
        upstream.Log(written ? "repo save" : "repo save refused");
        return written;
    }

    public async Task<bool> DeleteConditionalAsync(Guid id, int expectedVersion, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        await RunConditionalHook();
        return await inner.DeleteConditionalAsync(id, expectedVersion, now, cancellationToken);
    }

    public async Task<bool> BulkDeleteConditionalAsync(IReadOnlyList<(Guid Id, int ExpectedVersion)> targets, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        await RunConditionalHook();
        return await inner.BulkDeleteConditionalAsync(targets, now, cancellationToken);
    }

    public async Task<bool> ResolveCompensationAsync(Guid id, int expectedVersion, DateTimeOffset now, string resolvedBy, string note, CancellationToken cancellationToken = default)
    {
        await RunConditionalHook();
        return await inner.ResolveCompensationAsync(id, expectedVersion, now, resolvedBy, note, cancellationToken);
    }

    private async Task RunConditionalHook()
    {
        if (BeforeConditionalWrite is { } hook)
        {
            BeforeConditionalWrite = null;
            await hook();
        }
    }
}

/// <summary>
/// One caller (tenant, company, user, token) of the GRN handlers over REAL parts: the production repository on the test
/// replica set, the production HTTP clients against <see cref="FakeUpstream"/>, the production service and handlers.
/// Several harnesses over the same database, upstream and clock are several users / requests.
/// </summary>
public sealed class GrnHarness
{
    public const string Warehouse = "wh-01";
    public const string Location = "loc-A-12-3";
    public const string Item1 = "b1f2c3d4-0000-0000-0000-000000000001";
    public const string Item2 = "b1f2c3d4-0000-0000-0000-000000000002";
    public const string Sku1 = "c3d4e5f6-0000-0000-0000-000000000001";
    public const string LotSku = "c3d4e5f6-0000-0000-0000-00000000000a";

    private readonly IConfiguration _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Inventory:ReferenceBaseUrl"] = "http://gateway.test/" }).Build();

    public GrnHarness(
        IMongoDatabase database, FakeUpstream upstream, ManualTimeProvider clock, Guid tenant, Guid legalEntity, Guid? user = null,
        string token = "Bearer token-user-1", GrnPostingOptions? options = null)
    {
        Database = database;
        Upstream = upstream;
        Clock = clock;
        Tenant = tenant;
        LegalEntity = legalEntity;
        Options = options ?? new GrnPostingOptions();
        Caller = new StubCallContext(legalEntity, user ?? Guid.NewGuid(), token);

        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenant, legalEntity);
        Repository = new HookedGrnRepository(new GrnRepository(database, tenantContext), upstream);

        var http = new HttpClient(upstream, disposeHandler: false) { Timeout = TimeSpan.FromSeconds(Options.RequestTimeoutSeconds) };
        Inventory = new HttpInventoryPostingClient(http, _configuration, Caller);
        Trace = new HttpTraceLotClient(http, _configuration, Caller);
        Locations = new HttpLocationReferenceClient(http, _configuration, Caller);

        // The default world: the receiving location is an Active stockable bin of this company under the warehouse.
        upstream.Locations.TryAdd(Location, new FakeUpstream.Location("Active", true, legalEntity, Warehouse));
    }

    public IMongoDatabase Database { get; }
    public FakeUpstream Upstream { get; }
    public ManualTimeProvider Clock { get; }
    public Guid Tenant { get; }
    public Guid LegalEntity { get; }
    public GrnPostingOptions Options { get; }
    public StubCallContext Caller { get; }
    public HookedGrnRepository Repository { get; }
    public IInventoryPostingClient Inventory { get; }
    public ITraceLotClient Trace { get; }
    public ILocationReferenceClient Locations { get; }

    public IMongoCollection<GoodsReceipt> Collection => Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);

    public GrnInventoryPostingService Service() => GrnTestKit.Service(Repository, Inventory, Trace, Locations, Caller, Clock, Options);

    public Task<Response<GrnResponseDto>> Record(string key, params GrnLineInput[] lines) => Record(key, Location, lines);

    public Task<Response<GrnResponseDto>> Record(string? key, string? location, params GrnLineInput[] lines)
        => new RecordGrnHandler(
                Repository, new FakePurchaseOrderRepository(new List<PurchaseOrder>(), Tenant, LegalEntity), new FakeProductReferenceValidator(new[] { Item1, Item2 }),
                Service(), Caller, Caller, NullLogger<RecordGrnHandler>.Instance)
            .Handle(new RecordGrnCommand(null, Warehouse, location, lines.Length == 0 ? [Line()] : lines.ToList(), null, null, key), default);

    public Task<Response<GrnResponseDto>> Retry(string grnId)
        => new RetryGrnPostingHandler(Repository, Service(), Caller).Handle(new RetryGrnPostingCommand(grnId), default);

    public Task<Response<GrnResponseDto>> Resolve(string grnId, string? note = "kalite kararı verildi; stok kalite süreciyle ele alınacak")
        => new ResolveGrnCompensationHandler(Repository, Caller, Caller, Clock).Handle(new ResolveGrnCompensationCommand(grnId, note), default);

    public Task<Response<GrnResponseDto>> Reverse(string grnId, string? key = "rev-1")
        => new ReverseGrnHandler(Repository, Inventory, Caller, Options, Clock).Handle(new ReverseGrnCommand(grnId, key), default);

    public Task<Response<bool>> Delete(string grnId)
        => new DeleteGrnHandler(Repository, Caller, Clock).Handle(new DeleteGrnCommand(grnId), default);

    public Task<Response<int>> BulkDelete(params string[] grnIds)
        => new BulkDeleteGrnHandler(Repository, Caller, Clock).Handle(new BulkDeleteGrnCommand(grnIds.ToList()), default);

    /// <summary>A line of a SKU that is not lot-controlled (no lot number) unless one is given.</summary>
    public static GrnLineInput Line(
        string itemId = Item1, string skuId = Sku1, string quantity = "100.000", string? lotNumber = null, List<string>? serialIds = null,
        string? poLineId = "3", string toStockStatus = "QUALITY_INSPECTION")
        => new(poLineId, itemId, skuId, "Lsku", lotNumber, serialIds, quantity, "BOX", toStockStatus);

    public static GrnLineInput LotLine(string lotNumber, string quantity = "10") => Line(skuId: LotSku, lotNumber: lotNumber, quantity: quantity);

    /// <summary>A lot-controlled SKU WITHOUT a lot number: INVENTORY refuses the movement with 422 <c>LOT_REQUIRED</c> (a definite rejection).</summary>
    public static GrnLineInput RejectedLine() => Line(skuId: LotSku, lotNumber: null, quantity: "5");

    /// <summary>The stored document, soft-deleted ones included (the tests look past the tenant filter on purpose).</summary>
    public async Task<GoodsReceipt> Stored(string key)
        => await Collection.Find(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.IdempotencyKey == key).SingleAsync();

    public async Task<GoodsReceipt> StoredByGrnId(string grnId)
        => await Collection.Find(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.GrnId == grnId).SingleAsync();

    public Task<long> Count() => Collection.CountDocumentsAsync(x => x.TenantId == Tenant);

    /// <summary>
    /// A document as a pre-FU01 build wrote it: no <c>PostingState</c>, no <c>RequestFingerprint</c>, none of the new members
    /// (they are unset from the BSON after the insert).
    /// </summary>
    public async Task<string> SeedLegacy(string key, GrnStatus status)
    {
        var entity = new GoodsReceipt
        {
            TenantId = Tenant, LegalEntityId = LegalEntity, GrnId = "GRN-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            WarehouseId = Warehouse, LocationId = Location, Status = status, IdempotencyKey = key,
            Lines = [new GrnLine { ItemId = Item1, SkuId = Sku1, Quantity = "100.000", UomId = "BOX", InventoryTransactionId = status == GrnStatus.Draft ? "" : "txn-legacy" }]
        };
        await Collection.InsertOneAsync(entity);
        var raw = Database.GetCollection<BsonDocument>(GrnIndexConfiguration.GrnCollectionName);
        var unset = Builders<BsonDocument>.Update.Unset("PostingState").Unset("RequestFingerprint").Unset("PostingAttempt").Unset("ClaimToken")
            .Unset("ClaimExpiresAt").Unset("ReverseStartedAt").Unset("CompensationBlockedAt").Unset("ResolvedBy").Unset("ResolvedAt").Unset("ResolutionNote");
        await raw.UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", entity.Id.ToString()), unset);
        return entity.GrnId;
    }

    /// <summary>Changes a stored document directly (and bumps its version, as any writer would).</summary>
    public Task Touch(Guid id, Func<UpdateDefinitionBuilder<GoodsReceipt>, UpdateDefinition<GoodsReceipt>> change)
        => Collection.UpdateOneAsync(x => x.Id == id, Builders<GoodsReceipt>.Update.Combine(change(Builders<GoodsReceipt>.Update), Builders<GoodsReceipt>.Update.Inc(x => x.Version, 1)));

    public Task SoftDeleteDirectly(Guid id)
        => Touch(id, u => u.Set(x => x.IsDeleted, true).Set(x => x.DeletedAt, DateTimeOffset.UtcNow));
}
