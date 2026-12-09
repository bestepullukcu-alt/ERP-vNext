using Diten.ProcurementService.Api.Tests.Grn.Fu01;
using Diten.ProcurementService.Api.Tests.Sourcing;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;
using Diten.ProcurementService.Application.Features.Grn.Handlers.QueryHandlers;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Application.Features.Grn.Queries;
using Diten.ProcurementService.Application.Features.Grn.Services;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Infrastructure.Clients;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using Diten.Shared.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 — the PRODUCTION <see cref="GrnRepository"/> with test hooks for the purchase-order link (test project
/// only; FU01's own <see cref="HookedGrnRepository"/> is not changed). One instance is one request's repository: a hook
/// runs between two steps of that request.
/// </summary>
public sealed class PoLinkHookedGrnRepository(IGrnRepository inner) : IGrnRepository
{
    private int _keyReads;
    private int _orderSaves;

    /// <summary>Runs after the n-th (1-based) "by key, deleted included" read returned — e.g. after FU01's step 2.</summary>
    public Func<int, Task>? AfterKeyRead { get; set; }

    /// <summary>True → the n-th (1-based) "by key, deleted included" read answers null (the re-read finds nothing).</summary>
    public Func<int, bool>? HideKeyRead { get; set; }

    /// <summary>One-shot: after rule (a) / (b), before the guard version is read.</summary>
    public Func<Task>? BeforeGuardRead { get; set; }

    /// <summary>One-shot: after the guard version and the count were read, before the guarded transaction.</summary>
    public Func<Task>? BeforeGuardedDraft { get; set; }

    /// <summary>Every final write with the order (n = 1, 2, …): runs before the transaction (after the status was computed).</summary>
    public Func<int, Task>? BeforeOrderSave { get; set; }

    public int GuardedDrafts { get; private set; }

    public int OrderSaves => _orderSaves;

    public Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(string? poId = null, GrnStatus? status = null, CancellationToken cancellationToken = default)
        => inner.GetAllAsync(poId, status, cancellationToken);

    public Task<GoodsReceipt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => inner.GetByIdAsync(id, cancellationToken);

    public Task<GoodsReceipt?> GetByGrnIdAsync(string grnId, CancellationToken cancellationToken = default) => inner.GetByGrnIdAsync(grnId, cancellationToken);

    public Task<GoodsReceipt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        => inner.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);

    public async Task<GoodsReceipt?> GetByIdempotencyKeyIncludingDeletedAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        var n = Interlocked.Increment(ref _keyReads);
        var found = HideKeyRead?.Invoke(n) == true ? null : await inner.GetByIdempotencyKeyIncludingDeletedAsync(idempotencyKey, cancellationToken);
        if (AfterKeyRead is { } hook)
        {
            await hook(n);
        }

        return found;
    }

    public Task<GoodsReceipt?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken cancellationToken = default)
        => inner.GetByIdIncludingDeletedAsync(id, cancellationToken);

    public Task<GoodsReceipt> CreateAsync(GoodsReceipt entity, CancellationToken cancellationToken = default) => inner.CreateAsync(entity, cancellationToken);

    public Task<GoodsReceipt> CreateDraftAsync(GoodsReceipt entity, CancellationToken cancellationToken = default) => inner.CreateDraftAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(GoodsReceipt entity, int expectedVersion, CancellationToken cancellationToken = default)
        => inner.UpdateAsync(entity, expectedVersion, cancellationToken);

    public Task<GoodsReceipt?> TryAcquireClaimAsync(Guid id, int expectedVersion, DateTimeOffset now, DateTimeOffset claimExpiresAt, CancellationToken cancellationToken = default)
        => inner.TryAcquireClaimAsync(id, expectedVersion, now, claimExpiresAt, cancellationToken);

    public Task<bool> SaveClaimedAsync(GoodsReceipt entity, int expectedVersion, string claimToken, bool enlistCentralAudit, CancellationToken cancellationToken = default)
        => inner.SaveClaimedAsync(entity, expectedVersion, claimToken, enlistCentralAudit, cancellationToken);

    public Task<bool> DeleteConditionalAsync(Guid id, int expectedVersion, DateTimeOffset now, CancellationToken cancellationToken = default)
        => inner.DeleteConditionalAsync(id, expectedVersion, now, cancellationToken);

    public Task<bool> BulkDeleteConditionalAsync(IReadOnlyList<(Guid Id, int ExpectedVersion)> targets, DateTimeOffset now, CancellationToken cancellationToken = default)
        => inner.BulkDeleteConditionalAsync(targets, now, cancellationToken);

    public Task<bool> ResolveCompensationAsync(Guid id, int expectedVersion, DateTimeOffset now, string resolvedBy, string note, CancellationToken cancellationToken = default)
        => inner.ResolveCompensationAsync(id, expectedVersion, now, resolvedBy, note, cancellationToken);

    public async Task<int?> GetReceiptGuardVersionAsync(string poId, CancellationToken cancellationToken = default)
    {
        if (BeforeGuardRead is { } hook)
        {
            BeforeGuardRead = null;
            await hook();
        }

        return await inner.GetReceiptGuardVersionAsync(poId, cancellationToken);
    }

    public async Task<GoodsReceipt> CreateDraftWithReceiptGuardAsync(GoodsReceipt entity, GrnReceiptGuardWrite guard, CancellationToken cancellationToken = default)
    {
        if (BeforeGuardedDraft is { } hook)
        {
            BeforeGuardedDraft = null;
            await hook();
        }

        GuardedDrafts++;
        return await inner.CreateDraftWithReceiptGuardAsync(entity, guard, cancellationToken);
    }

    public async Task<bool> SaveClaimedWithPurchaseOrderAsync(
        GoodsReceipt entity, int expectedVersion, string claimToken, GrnPurchaseOrderStatusWrite purchaseOrder, CancellationToken cancellationToken = default)
    {
        var n = Interlocked.Increment(ref _orderSaves);
        if (BeforeOrderSave is { } hook)
        {
            await hook(n);
        }

        return await inner.SaveClaimedWithPurchaseOrderAsync(entity, expectedVersion, claimToken, purchaseOrder, cancellationToken);
    }
}

/// <summary>
/// One request (tenant, company, user) of the GRN handlers with the DL-6 purchase-order link wired as the host wires it:
/// the production <see cref="GrnRepository"/> (hooked) and <see cref="PurchaseOrderRepository"/> on the test replica set, the
/// production HTTP clients against <see cref="FakeUpstream"/>, the production service and handlers.
/// </summary>
public sealed class PoLinkHarness
{
    public const string Warehouse = GrnHarness.Warehouse;
    public const string Location = GrnHarness.Location;
    public const string Item1 = GrnHarness.Item1;
    public const string Item2 = GrnHarness.Item2;
    public const string Sku1 = GrnHarness.Sku1;
    public const string Sku2 = "c3d4e5f6-0000-0000-0000-000000000002";

    private readonly IConfiguration _configuration = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Inventory:ReferenceBaseUrl"] = "http://gateway.test/" }).Build();

    public PoLinkHarness(IMongoClient client, IMongoDatabase database, FakeUpstream upstream, ManualTimeProvider clock, Guid tenant, Guid legalEntity, Guid user)
    {
        Client = client;
        Database = database;
        Upstream = upstream;
        Clock = clock;
        Tenant = tenant;
        LegalEntity = legalEntity;
        Caller = new StubCallContext(legalEntity, user, "Bearer token-po-link");

        var tenantContext = new TenantContext();
        tenantContext.SetTenant(tenant, legalEntity);
        Repository = new PoLinkHookedGrnRepository(new GrnRepository(database, tenantContext));
        Orders = new PurchaseOrderRepository(database, tenantContext);

        var http = new HttpClient(upstream, disposeHandler: false) { Timeout = TimeSpan.FromSeconds(Options.RequestTimeoutSeconds) };
        Inventory = new HttpInventoryPostingClient(http, _configuration, Caller);
        Trace = new HttpTraceLotClient(http, _configuration, Caller);
        Locations = new HttpLocationReferenceClient(http, _configuration, Caller);
        upstream.Locations.TryAdd(Location, new FakeUpstream.Location("Active", true, legalEntity, Warehouse));
    }

    public IMongoClient Client { get; }
    public IMongoDatabase Database { get; }
    public FakeUpstream Upstream { get; }
    public ManualTimeProvider Clock { get; }
    public Guid Tenant { get; }
    public Guid LegalEntity { get; }
    public StubCallContext Caller { get; }
    public GrnPostingOptions Options { get; } = new();
    public PoLinkHookedGrnRepository Repository { get; }
    public IPurchaseOrderRepository Orders { get; }
    public IInventoryPostingClient Inventory { get; }
    public ITraceLotClient Trace { get; }
    public ILocationReferenceClient Locations { get; }

    public IMongoCollection<GoodsReceipt> Grns => Database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);

    public IMongoCollection<PurchaseOrder> PurchaseOrders => Database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    public IMongoCollection<GrnPoReceiptGuard> Guards => Database.GetCollection<GrnPoReceiptGuard>(GrnIndexConfiguration.ReceiptGuardCollectionName);

    public GrnInventoryPostingService Service()
        => new(Repository, Inventory, Trace, Locations, Caller, Options, Clock, NullLogger<GrnInventoryPostingService>.Instance, Orders);

    public Task<Response<GrnResponseDto>> Record(string key, string? poId, params GrnLineInput[] lines)
        => new RecordGrnHandler(Repository, Orders, new FakeProductReferenceValidator(new[] { Item1, Item2 }), Service(), Caller, Caller,
                NullLogger<RecordGrnHandler>.Instance)
            .Handle(new RecordGrnCommand(poId, Warehouse, Location, lines.ToList(), null, null, key), default);

    public Task<Response<GrnResponseDto>> Reverse(string grnId, string key = "rev-1")
        => new ReverseGrnHandler(Repository, Inventory, Caller, Options, Clock, Orders).Handle(new ReverseGrnCommand(grnId, key), default);

    public Task<Response<GrnResponseDto>> Retry(string grnId)
        => new RetryGrnPostingHandler(Repository, Service(), Caller).Handle(new RetryGrnPostingCommand(grnId), default);

    public Task<Response<GrnPoLinesDto>> PoLines(string poId)
        => new GetGrnPoLinesHandler(Orders, Repository, Caller).Handle(new GetGrnPoLinesQuery(poId), default);

    /// <summary>A line against an order line (non-lot SKU: no TRACE call).</summary>
    public static GrnLineInput Line(string? poLineId, string quantity, string itemId = Item1, string skuId = Sku1, string uomId = "BOX")
        => new(poLineId, itemId, skuId, "Lsku", null, null, quantity, uomId, "QUALITY_INSPECTION");

    /// <summary>An order written straight into the store, as MOD-0141 would have written it.</summary>
    public async Task<PurchaseOrder> SeedOrder(string poId, PoStatus status, params PoLine[] lines)
        => await SeedOrderFor(Tenant, LegalEntity, poId, status, lines);

    public async Task<PurchaseOrder> SeedOrderFor(Guid tenant, Guid legalEntity, string poId, PoStatus status, params PoLine[] lines)
    {
        var order = new PurchaseOrder
        {
            TenantId = tenant, LegalEntityId = legalEntity, PoId = poId, SupplierId = "SUP-1", Status = status, Currency = "EUR",
            Lines = lines.Length == 0 ? [OrderLine("1", "10")] : lines.ToList(), Version = 3, UpdatedAt = DateTimeOffset.UtcNow
        };
        await PurchaseOrders.InsertOneAsync(order);
        return order;
    }

    public static PoLine OrderLine(string poLineId, string quantity, string itemId = Item1, string? skuId = Sku1, string uomId = "BOX")
        => new() { PoLineId = poLineId, ItemId = itemId, SkuId = skuId, Quantity = quantity, UomId = uomId, UnitPrice = "1", LineAmount = quantity };

    public Task<PurchaseOrder> Order(string poId) => OrderFor(Tenant, LegalEntity, poId);

    public Task<PurchaseOrder> OrderFor(Guid tenant, Guid legalEntity, string poId)
        => PurchaseOrders.Find(x => x.TenantId == tenant && x.LegalEntityId == legalEntity && x.PoId == poId).SingleAsync();

    /// <summary>A change MOD-0141 would make (cancel / close …): status + version, straight into the store.</summary>
    public Task SetOrderStatus(string poId, PoStatus status)
        => PurchaseOrders.UpdateOneAsync(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.PoId == poId,
            Builders<PurchaseOrder>.Update.Set(x => x.Status, status).Inc(x => x.Version, 1));

    /// <summary>Any other writer of the order: version + 1 (a real version conflict for whoever read it before).</summary>
    public Task BumpOrderVersion(string poId)
        => PurchaseOrders.UpdateOneAsync(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.PoId == poId,
            Builders<PurchaseOrder>.Update.Inc(x => x.Version, 1));

    public Task<List<GoodsReceipt>> StoredAll() => Grns.Find(x => x.TenantId == Tenant).ToListAsync();

    public async Task<GoodsReceipt?> Stored(string key)
        => await Grns.Find(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.IdempotencyKey == key).SingleOrDefaultAsync();

    public async Task<GrnPoReceiptGuard?> Guard(string poId)
        => await Guards.Find(x => x.TenantId == Tenant && x.LegalEntityId == LegalEntity && x.PoId == poId).SingleOrDefaultAsync();

    /// <summary>A receipt written straight into the store (tenant + company of this harness), e.g. an in-flight Draft.</summary>
    public async Task<GoodsReceipt> SeedReceipt(string poId, GrnStatus status, GrnPostingState? state, params (string? PoLineId, string Quantity)[] lines)
    {
        var receipt = new GoodsReceipt
        {
            TenantId = Tenant, LegalEntityId = LegalEntity, GrnId = "GRN-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(), PoId = poId,
            WarehouseId = Warehouse, LocationId = Location, Status = status, PostingState = state, IdempotencyKey = "seed-" + Guid.NewGuid().ToString("N"),
            RequestFingerprint = "seed",
            Lines = lines.Select(l => new GrnLine
            {
                PoLineId = l.PoLineId, ItemId = Item1, SkuId = Sku1, Quantity = l.Quantity, UomId = "BOX",
                InventoryTransactionId = status == GrnStatus.Draft && state == GrnPostingState.NotStarted ? "" : "txn-" + Guid.NewGuid().ToString("N")[..6]
            }).ToList()
        };
        await Grns.InsertOneAsync(receipt);
        return receipt;
    }
}

/// <summary>Shared set-up of the DL-6 tests on the test replica set: fresh database, the GRN + guard + order indexes.</summary>
public abstract class PoLinkMongoTestBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid LeA = Guid.NewGuid();
    protected readonly Guid LeB = Guid.NewGuid();
    protected readonly Guid User1 = Guid.NewGuid();
    protected readonly FakeUpstream Upstream = new();
    protected readonly ManualTimeProvider Clock = new();
    protected IMongoDatabase Database = null!;
    protected PoLinkHarness H = null!;

    protected ProcurementMongoReplicaSet Mongo => mongo;

    public async Task InitializeAsync()
    {
        Database = await mongo.FreshDatabaseAsync();
        await CreatePoLinkIndexesAsync(Database);
        H = Harness();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    /// <summary>
    /// Only the three collections DL-6 touches get their production index models (the GRN's, the receipt guard's unique
    /// tenant + company + poId index, the order's) — not the platform schema (MongoTestDatabaseGuardTests).
    /// </summary>
    public static async Task CreatePoLinkIndexesAsync(IMongoDatabase database)
    {
        await database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName).Indexes.CreateManyAsync(GrnIndexConfiguration.BuildGrn());
        await database.GetCollection<GrnPoReceiptGuard>(GrnIndexConfiguration.ReceiptGuardCollectionName).Indexes.CreateManyAsync(GrnIndexConfiguration.BuildReceiptGuard());
        await database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).Indexes.CreateManyAsync(RequisitionPoIndexConfiguration.BuildPurchaseOrder());
    }

    /// <summary>Another request (its own repository and hooks) of the same or another caller.</summary>
    protected PoLinkHarness Harness(Guid? le = null, Guid? tenant = null)
        => new(mongo.Client, Database, Upstream, Clock, tenant ?? Tenant, le ?? LeA, User1);
}
