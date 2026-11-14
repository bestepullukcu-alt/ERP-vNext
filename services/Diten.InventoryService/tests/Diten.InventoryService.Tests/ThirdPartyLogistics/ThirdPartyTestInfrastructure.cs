using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Rules;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;
using Diten.InventoryService.Persistence;
using Diten.InventoryService.Persistence.ThirdPartyLogistics;
using Diten.InventoryService.Tests.TestInfrastructure;
using Diten.InventoryService.Tests.Warehouse;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.ThirdPartyLogistics;

/// <summary>
/// The REAL host for MOD-0179 (Program.cs, real middleware, real MediatR pipeline with the central-audit behaviour, the real Mongo
/// repository and LOCATION reader on the suite's own replica set). It opens ONLY seams around production code and changes no decision:
/// MOD-0179's own clock, the FAKE business-partner directory (the MOD-0049-FU01 client is DL-4 — pack §4.10, WP B-2), a FAKE secret
/// resolver that returns a sentinel value (WP B-3: the scans prove the value goes nowhere), a barrier before a 3PL transaction (the
/// concurrency cases) and a log collector. The <c>wms_tpl_*</c> records of its tenants are removed on dispose.
/// </summary>
public sealed class ThirdPartyApiFactory : InventoryApiFactory
{
    /// <summary>What the fake resolver returns for every stored reference — it must appear in NO answer, log line, audit row or document.</summary>
    public const string SecretSentinel = "TPL-SENTINEL-SECRET-4b1d9e7a5c-do-not-leak";

    private readonly ConcurrentBag<Guid> _tenants = [];

    /// <summary>MOD-0179's own clock (only this one moves).</summary>
    public MovableClock ThirdPartyClock { get; } = new();

    /// <summary>The fake MDM: (tenant, business partner id) → what MOD-0049-FU01 would answer.</summary>
    public ConcurrentDictionary<(Guid Tenant, Guid Id), BusinessPartnerView> BusinessPartners { get; } = new();

    /// <summary>tenants whose business-partner master cannot be reached (503 <c>TPL_MDM_UNAVAILABLE</c>).</summary>
    public ConcurrentDictionary<Guid, bool> MdmDown { get; } = new();

    /// <summary>tenant → runs before each 3PL transaction of that tenant (a barrier for the concurrency cases).</summary>
    public ConcurrentDictionary<Guid, Func<Task>> BeforeTransaction { get; } = new();

    /// <summary>Every log line the host wrote (AC-9: no secret value in it).</summary>
    public CapturingLoggerProvider Logs { get; } = new();

    public void TrackThirdPartyTenant(Guid tenant)
    {
        _tenants.Add(tenant);
        TrackTenant(tenant);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(new ThirdPartyTime(ThirdPartyClock));
            services.AddSingleton<ILoggerProvider>(Logs);
            services.AddScoped<IBusinessPartnerDirectory>(sp => new FakeBusinessPartnerDirectory(this, sp.GetRequiredService<ITenantContext>()));
            services.AddSingleton<IThirdPartySecretResolver>(new SentinelSecretResolver());
            services.AddScoped<ThirdPartyRepository>();
            services.AddScoped<IThirdPartyRepository>(sp => SeamedThirdPartyRepository.Wrap(sp.GetRequiredService<ThirdPartyRepository>(),
                sp.GetRequiredService<ITenantContext>(), this));
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_tenants.IsEmpty)
        {
            var tenants = new BsonArray(_tenants.Select(t => t.ToString()));
            foreach (var name in ThirdPartyLogisticsCollections.All)
            {
                Collection(name).DeleteMany(new BsonDocument("TenantId", new BsonDocument("$in", tenants)));
            }
        }

        base.Dispose(disposing);
    }
}

/// <summary>
/// The fake MOD-0049-FU01 directory (shape of <c>business-partner-read-v1.0-proposal.md</c>; not binding — DL-4 is): the caller's TENANT
/// only (another tenant's business partner is unknown), an outage per tenant. It makes no decision of MOD-0179's.
/// </summary>
public sealed class FakeBusinessPartnerDirectory(ThirdPartyApiFactory factory, ITenantContext tenant) : IBusinessPartnerDirectory
{
    public Task<IReadOnlyList<BusinessPartnerView>> ListAsync(string role, string status, CancellationToken cancellationToken = default)
    {
        Guard();
        return Task.FromResult<IReadOnlyList<BusinessPartnerView>>(factory.BusinessPartners.Where(p => p.Key.Tenant == tenant.TenantId).Select(p => p.Value)
            .Where(p => p.Status == status && p.Roles.Contains(role)).OrderBy(p => p.Code, StringComparer.Ordinal).ToList());
    }

    public Task<BusinessPartnerView?> GetAsync(Guid businessPartnerId, CancellationToken cancellationToken = default)
    {
        Guard();
        return Task.FromResult(factory.BusinessPartners.TryGetValue((tenant.TenantId, businessPartnerId), out var partner) ? partner : null);
    }

    private void Guard()
    {
        if (factory.MdmDown.ContainsKey(tenant.TenantId)) throw new BusinessPartnerDirectoryUnavailableException("MDM down (test seam)");
    }
}

/// <summary>The fake resolver of WP B-3: every STORED reference resolves to the sentinel — so a leak of a resolved value is visible to the scans.</summary>
public sealed class SentinelSecretResolver : IThirdPartySecretResolver
{
    public Task<string?> ResolveAsync(ThirdPartyChannel channel, string secretName, CancellationToken cancellationToken = default)
        => Task.FromResult(channel.SecretRefs.Any(r => r.Name == secretName) ? ThirdPartyApiFactory.SecretSentinel : null);
}

/// <summary>The production repository behind a pass-through proxy; only a barrier before a transaction can be staged.</summary>
public class SeamedThirdPartyRepository : DispatchProxy
{
    private IThirdPartyRepository _inner = null!;
    private ITenantContext _tenant = null!;
    private ThirdPartyApiFactory _factory = null!;

    public static IThirdPartyRepository Wrap(IThirdPartyRepository inner, ITenantContext tenant, ThirdPartyApiFactory factory)
    {
        var proxy = Create<IThirdPartyRepository, SeamedThirdPartyRepository>();
        var seam = (SeamedThirdPartyRepository)(object)proxy;
        seam._inner = inner;
        seam._tenant = tenant;
        seam._factory = factory;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name == nameof(IThirdPartyRepository.InTransactionAsync) && _factory.BeforeTransaction.TryGetValue(_tenant.TenantId, out var before))
            return After(before, () => (Task<ThirdPartyWriteOutcome>)targetMethod.Invoke(_inner, args)!);
        return targetMethod.Invoke(_inner, args);
    }

    private static async Task<T> After<T>(Func<Task> before, Func<Task<T>> work)
    {
        await before();
        return await work();
    }
}

/// <summary>
/// One isolated 3PL world: a fresh tenant + company + users, a site in the REAL LOCATION collection, external warehouses with their
/// stockable locations, business partners in the fake MDM. Every <c>/api/warehouse/third-party-logistics/*</c> answer is checked against
/// the 3PL-BUNDLE draft (<see cref="ThirdPartyDraftContractHandler"/>) and its body is kept in <see cref="Bodies"/> (the secret scan).
/// </summary>
public sealed class ThirdPartyScenario
{
    public const string Base = "/api/warehouse/third-party-logistics";
    public const string PartnersRead = "warehouse.third-party-logistics.partners.read";
    public const string PartnersCreate = "warehouse.third-party-logistics.partners.create";
    public const string PartnersUpdate = "warehouse.third-party-logistics.partners.update";
    public const string PartnersActivate = "warehouse.third-party-logistics.partners.activate";
    public const string PartnersDeactivate = "warehouse.third-party-logistics.partners.deactivate";
    public const string ChannelsRead = "warehouse.third-party-logistics.channels.read";
    public const string ChannelsConfigure = "warehouse.third-party-logistics.channels.configure";
    public const string MappingsRead = "warehouse.third-party-logistics.mappings.read";
    public const string MappingsUpdate = "warehouse.third-party-logistics.mappings.update";
    public const string SettingsRead = "warehouse.third-party-logistics.settings.read";
    public const string SettingsConfigure = "warehouse.third-party-logistics.settings.configure";
    public const string Reason = "Sozlesme askida - TPL-2026-179";

    public static readonly string[] AllKeys =
    [
        PartnersRead, PartnersCreate, PartnersUpdate, PartnersActivate, PartnersDeactivate, ChannelsRead, ChannelsConfigure, MappingsRead, MappingsUpdate,
        SettingsRead, SettingsConfigure
    ];

    private readonly HttpClient _http;
    private readonly Dictionary<Guid, Location> _warehouses = [];
    private readonly Location _site;
    private int _seq;

    public ThirdPartyScenario(ThirdPartyApiFactory factory, Guid? tenant = null)
    {
        Factory = factory;
        Tenant = tenant ?? Guid.NewGuid();
        factory.TrackThirdPartyTenant(Tenant);
        _http = factory.CreateDefaultClient(new ThirdPartyDraftContractHandler(Bodies));
        Admin = TokenFor(User, AllKeys, "Deniz Entegrasyon");
        _site = LocationSeed.Node(Tenant, LegalEntity, LocationType.Site, "SITE-" + Suffix(), null);
        LocationSeed.Insert(factory.Database, _site);
    }

    public ThirdPartyApiFactory Factory { get; }

    public Guid Tenant { get; }

    public Guid LegalEntity { get; } = Guid.NewGuid();

    public Guid User { get; } = Guid.NewGuid();

    /// <summary>Holds every MOD-0179 key.</summary>
    public string Admin { get; }

    /// <summary>Every response body this scenario received (the secret scan reads it).</summary>
    public ConcurrentQueue<string> Bodies { get; } = new();

    private static string Suffix() => Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

    public string TokenFor(Guid user, string[] permissions, string? name = null, Guid? tenant = null, Guid? legalEntity = null)
        => TestTokens.Mint(tenant ?? Tenant, legalEntity ?? LegalEntity, user, permissions,
            name is null ? null : [new System.Security.Claims.Claim("name", name)]);

    public static string NewKey() => "tpl-" + Guid.NewGuid().ToString("N");

    // ── LOCATION (real documents) and the fake MDM ────────────────────────────────────────────────────────

    /// <summary>
    /// A warehouse of the company in LOCATION: external-integrated (or internal) with <paramref name="stockLocations"/> ACTIVE stockable
    /// storage locations under it. <paramref name="legalEntity"/> puts it into another company of the tenant.
    /// </summary>
    public Guid Warehouse(bool external = true, int stockLocations = 1, LocationStatus status = LocationStatus.Active, Guid? legalEntity = null)
    {
        var company = legalEntity ?? LegalEntity;
        var parent = company == LegalEntity ? _site : LocationSeed.Node(Tenant, company, LocationType.Site, "SITE-" + Suffix(), null);
        var warehouse = LocationSeed.Node(Tenant, company, LocationType.Warehouse, "WH-" + Suffix(), parent, status: status);
        warehouse.OperatingMode = external ? LocationHierarchyRules.OperatingModeExternalIntegrated : LocationHierarchyRules.OperatingModeInternal;
        var nodes = new List<Location> { warehouse };
        if (company != LegalEntity) nodes.Add(parent);
        for (var i = 0; i < stockLocations; i++)
            nodes.Add(LocationSeed.Node(Tenant, company, LocationType.StorageLocation, "SL-" + Suffix(), warehouse, stockable: true));
        LocationSeed.Insert(Factory.Database, [.. nodes]);
        _warehouses[warehouse.Id] = warehouse;
        return warehouse.Id;
    }

    /// <summary>One more ACTIVE stockable location under an existing warehouse (the "second location opened after linking" case).</summary>
    public Guid AddStockLocation(Guid warehouseId, bool stockable = true, LocationStatus status = LocationStatus.Active)
    {
        var node = LocationSeed.Node(Tenant, LegalEntity, LocationType.StorageLocation, "SL-" + Suffix(), _warehouses[warehouseId], stockable, status);
        LocationSeed.Insert(Factory.Database, node);
        return node.Id;
    }

    public string WarehouseCode(Guid warehouseId) => _warehouses[warehouseId].Code;

    /// <summary>A business partner in the fake MDM of THIS tenant (active and holding the 3PL role unless said otherwise).</summary>
    public Guid BusinessPartner(string? code = null, string status = ThirdPartyContract.BusinessPartnerActive, string[]? roles = null, string? displayName = null)
    {
        var id = Guid.NewGuid();
        var partnerCode = code ?? "BP-" + Suffix();
        Factory.BusinessPartners[(Tenant, id)] = new BusinessPartnerView(id, partnerCode, displayName ?? "Lojistik " + partnerCode, status,
            roles ?? [ThirdPartyContract.BusinessPartnerRole], "ops@example.test");
        return id;
    }

    // ── HTTP ──────────────────────────────────────────────────────────────────────────────────────────────

    public Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body, string? key, string? ifMatch, string? token = null, string? language = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (key is not null) request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        if (language is not null) request.Headers.TryAddWithoutValidation("Accept-Language", language);
        var effective = token ?? Admin;
        if (effective.Length > 0) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", effective);
        return _http.SendAsync(request);
    }

    public Task<HttpResponseMessage> GetAsync(string path, string? token = null, string? language = null) => Send(HttpMethod.Get, Base + path, null, null, null, token, language);

    /// <summary>POST a keyed body: the key goes into the header and into <c>idempotencyKey</c>.</summary>
    public Task<HttpResponseMessage> Post(string path, Dictionary<string, object?> body, string? key = null, string? ifMatch = null, string? token = null,
        string? language = null)
    {
        var k = key ?? NewKey();
        return Send(HttpMethod.Post, Base + path, new Dictionary<string, object?>(body) { ["idempotencyKey"] = k }, k, ifMatch, token, language);
    }

    public static Task<JsonElement> Expect(Task<HttpResponseMessage> call, int status) => WarehouseScenario.Expect(call, status);

    public static Task<string> ErrorCode(Task<HttpResponseMessage> call, int status) => WarehouseScenario.ErrorCode(call, status);

    public static string ETag(JsonElement record) => $"W/\"{record.GetProperty("version").GetInt32()}\"";

    public static string Id(JsonElement record, string member) => record.GetProperty(member).GetString()!;

    // ── partners ──────────────────────────────────────────────────────────────────────────────────────────

    public Dictionary<string, object?> PartnerBody(Guid businessPartner, params Guid[] warehouses) => new()
    {
        ["businessPartnerId"] = businessPartner.ToString("D"),
        ["warehouseIds"] = warehouses.Select(w => w.ToString("D")).ToArray(),
        ["responsibleUserId"] = User.ToString("D")
    };

    public Dictionary<string, object?> PartnerEditBody(params Guid[] warehouses) => new()
    {
        ["warehouseIds"] = warehouses.Select(w => w.ToString("D")).ToArray(),
        ["responsibleUserId"] = User.ToString("D")
    };

    /// <summary>A linked ACTIVE partner with one valid external warehouse (or the given ones).</summary>
    public async Task<JsonElement> PartnerAsync(params Guid[] warehouses)
    {
        var ids = warehouses.Length > 0 ? warehouses : [Warehouse()];
        return await Expect(Post("/partners", PartnerBody(BusinessPartner(), ids)), 201);
    }

    public async Task<JsonElement> GetPartnerAsync(string partnerId) => await Expect(GetAsync($"/partners/{partnerId}"), 200);

    public async Task<JsonElement> SuspendAsync(JsonElement partner)
        => await Expect(Post($"/partners/{Id(partner, "partnerId")}/suspend", new() { ["reason"] = Reason }, ifMatch: ETag(partner)), 200);

    // ── channels ──────────────────────────────────────────────────────────────────────────────────────────

    public Dictionary<string, object?> ApiSettings(string url = "https://api.partner.example/tpl", string authType = "ApiKey", int timeout = 30) => new()
    {
        ["outboundBaseUrl"] = url, ["authType"] = authType, ["timeoutSeconds"] = timeout
    };

    public Dictionary<string, object?> ChannelBody(JsonElement partner, string? name = null, string type = "Api", Dictionary<string, object?>? api = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["partnerId"] = Id(partner, "partnerId"),
            ["type"] = type,
            ["name"] = name ?? "Kanal " + Interlocked.Increment(ref _seq) + " " + Suffix(),
            ["warehouseIds"] = partner.GetProperty("warehouses").EnumerateArray().Select(w => w.GetProperty("warehouseId").GetString()).ToArray()
        };
        if (type == "Api" || api is not null) body["api"] = api ?? ApiSettings();
        return body;
    }

    public async Task<JsonElement> ChannelAsync(JsonElement partner, string? name = null)
        => await Expect(Post("/channels", ChannelBody(partner, name)), 201);

    public Dictionary<string, object?> ChannelEditBody(JsonElement channel, string? name = null, Dictionary<string, object?>? api = null) => new()
    {
        ["name"] = name ?? channel.GetProperty("name").GetString(),
        ["warehouseIds"] = channel.GetProperty("warehouseIds").EnumerateArray().Select(w => w.GetString()).ToArray(),
        ["api"] = api ?? ApiSettings()
    };

    // ── mappings ──────────────────────────────────────────────────────────────────────────────────────────

    public Dictionary<string, object?> MappingBody(JsonElement partner, string kind, string ourRef, string partnerValue) => new()
    {
        ["partnerId"] = Id(partner, "partnerId"), ["kind"] = kind, ["ourRef"] = ourRef, ["partnerValue"] = partnerValue
    };

    /// <summary>A SKU PRODUCT-MASTER knows (the product stub), with its display code.</summary>
    public Guid Sku(string? code = null)
    {
        var item = Guid.NewGuid();
        var sku = Guid.NewGuid();
        Factory.Products.AddItem(item);
        Factory.Products.AddSku(sku, SkuLevel.Lsku, item);
        Factory.Products.SetDisplay(sku, code ?? "SKU-" + Suffix());
        return sku;
    }

    // ── stored rows ───────────────────────────────────────────────────────────────────────────────────────

    public List<BsonDocument> Stored(string collection)
        => Factory.Collection(collection).Find(new BsonDocument("TenantId", Tenant.ToString("D"))).ToList();

    /// <summary>The central-audit rows of this tenant for one command class (BL-501 outbox, platform-less: nothing is delivered).</summary>
    public List<BsonDocument> CentralRows(string requestType)
        => Factory.Collection("central_audit_outbox").Find(new BsonDocument { ["TenantId"] = Tenant.ToString("D"), ["RequestType"] = requestType }).ToList();

    public List<BsonDocument> CentralRows()
        => Factory.Collection("central_audit_outbox").Find(new BsonDocument("TenantId", Tenant.ToString("D"))).ToList();

    public BsonDocument StoredPartner(string partnerId) => Assert.Single(Stored(ThirdPartyLogisticsCollections.Partners), d => d["_id"].ToString() == partnerId);

    public BsonDocument StoredChannel(string channelId) => Assert.Single(Stored(ThirdPartyLogisticsCollections.Channels), d => d["_id"].ToString() == channelId);

    /// <summary>Test setup of WP B-3: a secret REFERENCE written straight into the store (DL-1 has no command that writes one).</summary>
    public void StoreSecretRef(string channelId, string name)
    {
        InventoryBsonMappings.Register();
        var id = Guid.Parse(channelId);
        var reference = new ThirdPartySecretRef
        {
            Name = name, Ref = $"ThirdPartyLogistics:{Tenant:D}:{id:D}:{name}", RefSetAt = DateTimeOffset.UtcNow, RefSetBy = User
        };
        var result = Factory.Database.GetCollection<ThirdPartyChannel>(ThirdPartyLogisticsCollections.Channels)
            .UpdateOne(Builders<ThirdPartyChannel>.Filter.Eq(x => x.Id, id), Builders<ThirdPartyChannel>.Update.Push(x => x.SecretRefs, reference));
        Assert.Equal(1, result.ModifiedCount);
    }
}
