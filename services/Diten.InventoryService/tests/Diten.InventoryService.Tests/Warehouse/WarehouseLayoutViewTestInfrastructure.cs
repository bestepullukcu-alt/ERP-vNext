using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Persistence;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU02 DL-1 — the REAL host of <see cref="WarehouseApiFactory"/> (Program.cs, the scope middleware, the MediatR pipeline with the
/// validator, the production <see cref="WarehouseLayoutReads"/> on the suite's own replica set). The reader is wrapped by
/// <see cref="CountingLayoutReader"/>, which only COUNTS the calls per tenant and method (AC-8 / AC-9: "the reader is not called") and changes
/// no answer.
/// </summary>
public class LayoutViewApiFactory : WarehouseApiFactory
{
    public LayoutViewApiFactory()
        : this(new Dictionary<string, string>())
    {
    }

    protected LayoutViewApiFactory(IReadOnlyDictionary<string, string> settings)
        : base(settings)
    {
    }

    /// <summary>(tenant, reader method) → calls.</summary>
    public ConcurrentDictionary<(Guid Tenant, string Method), int> LayoutReads { get; } = new();

    public int Reads(Guid tenant, string? method = null)
        => LayoutReads.Where(r => r.Key.Tenant == tenant && (method is null || r.Key.Method == method)).Sum(r => r.Value);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddScoped<WarehouseLayoutReads>();
            services.AddScoped<IWarehouseLayoutReader>(sp => new CountingLayoutReader(sp.GetRequiredService<WarehouseLayoutReads>(),
                sp.GetRequiredService<ITenantContext>(), this));
        });
    }
}

/// <summary>AC-9: a host whose <c>Warehouse:LayoutView:MaxBins</c> is 3 — the threshold is read from the option, not a constant.</summary>
public sealed class SmallThresholdLayoutViewApiFactory() : LayoutViewApiFactory(new Dictionary<string, string> { ["Warehouse:LayoutView:MaxBins"] = "3" });

/// <summary>Counts every reader call of the caller's tenant; delegates unchanged.</summary>
public sealed class CountingLayoutReader(WarehouseLayoutReads inner, ITenantContext tenant, LayoutViewApiFactory factory) : IWarehouseLayoutReader
{
    private void Count(string method) => factory.LayoutReads.AddOrUpdate((tenant.TenantId, method), 1, (_, n) => n + 1);

    public Task<LayoutNode?> WarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        Count(nameof(WarehouseAsync));
        return inner.WarehouseAsync(warehouseId, cancellationToken);
    }

    public Task<LayoutNode?> ZoneAsync(Guid warehouseId, Guid zoneId, CancellationToken cancellationToken = default)
    {
        Count(nameof(ZoneAsync));
        return inner.ZoneAsync(warehouseId, zoneId, cancellationToken);
    }

    public Task<long> CountBinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default)
    {
        Count(nameof(CountBinsAsync));
        return inner.CountBinsAsync(root, statuses, cancellationToken);
    }

    public Task<IReadOnlyList<LayoutScope>> ScopesAsync(Guid warehouseId, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default)
    {
        Count(nameof(ScopesAsync));
        return inner.ScopesAsync(warehouseId, statuses, cancellationToken);
    }

    public Task<IReadOnlyList<LayoutNode>> BinsAsync(Guid root, IReadOnlyCollection<LocationStatus> statuses, CancellationToken cancellationToken = default)
    {
        Count(nameof(BinsAsync));
        return inner.BinsAsync(root, statuses, cancellationToken);
    }

    public Task<IReadOnlyList<LayoutNode>> NonBinNodesAsync(Guid root, CancellationToken cancellationToken = default)
    {
        Count(nameof(NonBinNodesAsync));
        return inner.NonBinNodesAsync(root, cancellationToken);
    }

    public Task<IReadOnlyList<Guid>> TreeAsync(Guid warehouseId, CancellationToken cancellationToken = default)
    {
        Count(nameof(TreeAsync));
        return inner.TreeAsync(warehouseId, cancellationToken);
    }

    public Task<IReadOnlyList<LayoutOccupancy>> OccupancyAsync(IReadOnlyCollection<Guid> locationIds, bool stockDetail, CancellationToken cancellationToken = default)
    {
        Count(nameof(OccupancyAsync));
        return inner.OccupancyAsync(locationIds, stockDetail, cancellationToken);
    }

    public Task<long> CountStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default)
    {
        Count(nameof(CountStockOutsideTreeAsync));
        return inner.CountStockOutsideTreeAsync(warehouseId, tree, cancellationToken);
    }

    public Task<bool> HasStockOutsideTreeAsync(Guid warehouseId, IReadOnlyCollection<Guid> tree, CancellationToken cancellationToken = default)
    {
        Count(nameof(HasStockOutsideTreeAsync));
        return inner.HasStockOutsideTreeAsync(warehouseId, tree, cancellationToken);
    }
}

/// <summary>
/// One isolated world per test: a fresh tenant + company + user, Site → Warehouse written as REAL <c>inventory_locations</c> documents (the
/// <see cref="LocationSeed"/> fixture), nodes and balance rows added by the test. The balance rows are fixture documents written straight into
/// the projection's collection with the service's own BSON mapping (the layout view only reads them; zero, empty-warehouse and foreign rows
/// cannot be made through the ledger API). Other tenants a test writes are tracked for clean-up (DB-010).
/// </summary>
public sealed class LayoutWorld
{
    public const string LayoutKey = "warehouse.layout-view.read";
    public const string StockRead = "inventory.stock.read";

    private readonly HttpClient _client;

    public LayoutWorld(LayoutViewApiFactory factory, Guid? tenant = null, Guid? company = null)
    {
        Factory = factory;
        Tenant = tenant ?? Guid.NewGuid();
        Company = company ?? Guid.NewGuid();
        factory.TrackWarehouseTenant(Tenant);
        _client = factory.CreateDefaultClient(new WmsContractHandler()); // validates the answer once the CT step freezes the path (AC-12)
        Site = Add(LocationType.Site, "SITE-" + Suffix(), null);
        Warehouse = Add(LocationType.Warehouse, "WH-" + Suffix(), Site);
        Keyed = Token(LayoutKey, StockRead);
        Unkeyed = Token(LayoutKey);
    }

    public LayoutViewApiFactory Factory { get; }

    public Guid Tenant { get; }

    public Guid Company { get; }

    public Guid User { get; } = Guid.NewGuid();

    public Location Site { get; }

    public Location Warehouse { get; }

    /// <summary><c>warehouse.layout-view.read</c> + <c>inventory.stock.read</c>.</summary>
    public string Keyed { get; }

    /// <summary><c>warehouse.layout-view.read</c> only (AA-17: no stock detail).</summary>
    public string Unkeyed { get; }

    public string Token(params string[] permissions) => TestTokens.Mint(Tenant, Company, User, permissions);

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    // ── fixture ──────────────────────────────────────────────────────────────────────────────────────────

    public Location Add(LocationType type, string code, Location? parent, LocationStatus status = LocationStatus.Active, bool? stockable = null,
        bool deleted = false)
    {
        var node = LocationSeed.Node(Tenant, Company, type, code, parent, stockable, status);
        node.IsDeleted = deleted;
        LocationSeed.Insert(Factory.Database, node);
        return node;
    }

    public Location Bin(string code, Location parent, LocationStatus status = LocationStatus.Active) => Add(LocationType.Bin, code, parent, status);

    /// <summary>A balance row of this world (or of <paramref name="tenant"/> / <paramref name="company"/>) — any field the test needs.</summary>
    public InventoryBalance Balance(Guid? location, Guid? warehouse, decimal onHand, Guid? sku = null, string uom = "EA", string? lot = null,
        StockStatus status = StockStatus.Available, Guid? tenant = null, Guid? company = null, SkuLevel level = SkuLevel.Lsku)
    {
        if (tenant is { } t && t != Tenant) Factory.TrackWarehouseTenant(t);
        var row = new InventoryBalance
        {
            Id = Guid.NewGuid(), TenantId = tenant ?? Tenant, LegalEntityId = company ?? Company, Version = 1,
            ItemId = Guid.NewGuid(), SkuId = sku ?? Guid.NewGuid(), SkuLevel = level, WarehouseId = warehouse?.ToString("D"),
            LocationId = location?.ToString("D"), LotId = lot, StockStatus = status, OnHand = onHand, Available = onHand, BaseUomId = uom
        };
        InventoryBsonMappings.Register();
        Factory.Database.GetCollection<InventoryBalance>(InventoryCollections.Balances).InsertOne(row);
        return row;
    }

    /// <summary>Every document of this tenant in every collection of the database (AC-10: the call writes nothing anywhere).</summary>
    public IReadOnlyDictionary<string, long> Footprint()
    {
        var filter = new BsonDocument("TenantId", Tenant.ToString("D"));
        return Factory.Database.ListCollectionNames().ToList().Order(StringComparer.Ordinal)
            .ToDictionary(n => n, n => Factory.Collection(n).CountDocuments(filter));
    }

    // ── calls ────────────────────────────────────────────────────────────────────────────────────────────

    public static string Query(Guid warehouse, Guid? zone = null, bool? includeInactive = null)
    {
        var q = $"/api/warehouse/layout-view?warehouseId={warehouse:D}";
        if (zone is { } z) q += $"&zoneId={z:D}";
        if (includeInactive is { } i) q += $"&includeInactive={(i ? "true" : "false")}";
        return q;
    }

    public Task<HttpResponseMessage> GetAsync(string pathAndQuery, string? token = null, Action<HttpRequestMessage>? configure = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, pathAndQuery);
        var effective = token ?? Keyed;
        if (effective.Length > 0) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", effective);
        configure?.Invoke(request);
        return _client.SendAsync(request);
    }

    public async Task<JsonElement> ViewAsync(Guid? zone = null, bool? includeInactive = null, string? token = null)
        => await WarehouseScenario.Expect(GetAsync(Query(Warehouse.Id, zone, includeInactive), token), 200);

    // ── answer helpers ───────────────────────────────────────────────────────────────────────────────────

    public static JsonElement Node(JsonElement view, string list, Location node)
        => view.GetProperty(list).EnumerateArray().Single(e => e.GetProperty("id").GetString() == node.Id.ToString("D"));

    public static bool Has(JsonElement element, string member) => element.TryGetProperty(member, out _);

    public static string[] Codes(JsonElement view, string list) => view.GetProperty(list).EnumerateArray().Select(e => e.GetProperty("code").GetString()!).ToArray();

    public static long Count(JsonElement view, string member) => view.GetProperty("counts").GetProperty(member).GetInt64();
}
