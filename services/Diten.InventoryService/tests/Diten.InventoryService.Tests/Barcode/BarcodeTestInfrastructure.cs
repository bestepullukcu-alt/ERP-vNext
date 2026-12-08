using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.Traceability.Ports;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Domain.Traceability.Enums;
using Diten.InventoryService.Domain.Traceability.Rules;
using Diten.InventoryService.Persistence.Barcode;
using Diten.InventoryService.Persistence.Traceability;
using Diten.InventoryService.Tests.TestInfrastructure;
using Diten.InventoryService.Tests.Warehouse;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.Barcode;

/// <summary>
/// The REAL host for MOD-0182 (Program.cs, real middleware, real MediatR pipeline with the central-audit behaviour, real Mongo repositories
/// and the real MOD-0178 / MOD-0181 / MOD-0174 code on the suite's own replica set) on top of <see cref="WarehouseApiFactory"/>. It opens
/// ONLY seams around production code and changes no decision: MOD-0182's own clock, the product stub's GTINs, a barrier before a barcode
/// transaction and before a PIN-counter write (the concurrency cases), a failing warehouse-data read (503) and a log collector. The
/// <c>wms_barcode_*</c> records of its tenants are removed on dispose.
/// </summary>
public sealed class BarcodeApiFactory : WarehouseApiFactory
{
    private readonly ConcurrentBag<Guid> _barcodeTenants = [];

    /// <summary>MOD-0182's own clock (only this one moves).</summary>
    public MovableClock BarcodeClock { get; } = new();

    /// <summary>The SKU → GTIN view of PRODUCT-MASTER (MOD-0174's port).</summary>
    public StubTraceSkuDirectory Skus { get; } = new();

    /// <summary>tenant → runs before each barcode transaction of that tenant (a barrier for the concurrency cases).</summary>
    public ConcurrentDictionary<Guid, Func<Task>> BeforeBarcodeTransaction { get; } = new();

    /// <summary>tenant → runs before each PIN-try RESERVATION of that tenant, i.e. after the handler read the PIN record (a barrier for the concurrent cases).</summary>
    public ConcurrentDictionary<Guid, Func<Task>> BeforePinIncrement { get; } = new();

    /// <summary>DL-3: tenant → runs INSIDE the confirmation's transaction just before the scan-session binding is written (a barrier for AC-43).</summary>
    public ConcurrentDictionary<Guid, Func<Task>> BeforeSessionConsume { get; } = new();

    /// <summary>DL-3: tenant → runs INSIDE the confirmation's transaction right after the binding was written (a throw aborts it — AC-42, S-42b).</summary>
    public ConcurrentDictionary<Guid, Func<Task>> AfterSessionConsume { get; } = new();

    /// <summary>tenants whose MOD-0178 / MOD-0181 / LOCATION reads fail (503 <c>BARCODE_INVENTORY_UNAVAILABLE</c>).</summary>
    public ConcurrentDictionary<Guid, bool> ContextDown { get; } = new();

    /// <summary>Every log line the host wrote (AC-19: no PIN, key or code in it).</summary>
    public CapturingLoggerProvider Logs { get; } = new();

    public void TrackBarcodeTenant(Guid tenant)
    {
        _barcodeTenants.Add(tenant);
        TrackWarehouseTenant(tenant);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton(new BarcodeTime(BarcodeClock));
            services.AddSingleton<ITraceSkuDirectory>(Skus);
            services.AddSingleton<ILoggerProvider>(Logs);
            services.AddScoped<BarcodeRepository>();
            services.AddScoped<IBarcodeRepository>(sp => SeamedBarcodeRepository.Wrap(sp.GetRequiredService<BarcodeRepository>(),
                sp.GetRequiredService<ITenantContext>(), this));
            services.AddScoped<ScanContextReader>();
            services.AddScoped<IScanContextReader>(sp => SeamedScanContextReader.Wrap(sp.GetRequiredService<ScanContextReader>(),
                sp.GetRequiredService<ITenantContext>(), this));
            services.AddScoped<ScanSessionGate>();
            services.AddScoped<IScanSessionGate>(sp => SeamedScanSessionGate.Wrap(sp.GetRequiredService<ScanSessionGate>(),
                sp.GetRequiredService<ITenantContext>(), this));
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_barcodeTenants.IsEmpty)
        {
            var tenants = new BsonArray(_barcodeTenants.Select(t => t.ToString()));
            foreach (var name in BarcodeCollections.All)
            {
                Collection(name).DeleteMany(new BsonDocument("TenantId", new BsonDocument("$in", tenants)));
            }
        }

        base.Dispose(disposing);
    }
}

/// <summary>The production repository behind a pass-through proxy; only a barrier before a transaction / a PIN increment can be staged.</summary>
public class SeamedBarcodeRepository : DispatchProxy
{
    private IBarcodeRepository _inner = null!;
    private ITenantContext _tenant = null!;
    private BarcodeApiFactory _factory = null!;

    public static IBarcodeRepository Wrap(IBarcodeRepository inner, ITenantContext tenant, BarcodeApiFactory factory)
    {
        var proxy = Create<IBarcodeRepository, SeamedBarcodeRepository>();
        var seam = (SeamedBarcodeRepository)(object)proxy;
        seam._inner = inner;
        seam._tenant = tenant;
        seam._factory = factory;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name == nameof(IBarcodeRepository.InTransactionAsync) && _factory.BeforeBarcodeTransaction.TryGetValue(_tenant.TenantId, out var before))
            return After(before, () => (Task<BarcodeWriteOutcome>)targetMethod.Invoke(_inner, args)!);
        if (targetMethod.Name == nameof(IBarcodeRepository.ReservePinAttemptAsync) && _factory.BeforePinIncrement.TryGetValue(_tenant.TenantId, out var gate))
            return After(gate, () => (Task<int?>)targetMethod.Invoke(_inner, args)!);
        return targetMethod.Invoke(_inner, args);
    }

    private static async Task<T> After<T>(Func<Task> before, Func<Task<T>> work)
    {
        await before();
        return await work();
    }
}

/// <summary>DL-3: the production scan-session gate behind a pass-through proxy; only a hook around the binding write can be staged.</summary>
public class SeamedScanSessionGate : DispatchProxy
{
    private IScanSessionGate _inner = null!;
    private ITenantContext _tenant = null!;
    private BarcodeApiFactory _factory = null!;

    public static IScanSessionGate Wrap(IScanSessionGate inner, ITenantContext tenant, BarcodeApiFactory factory)
    {
        var proxy = Create<IScanSessionGate, SeamedScanSessionGate>();
        var seam = (SeamedScanSessionGate)(object)proxy;
        seam._inner = inner;
        seam._tenant = tenant;
        seam._factory = factory;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name != nameof(IScanSessionGate.ConsumeAsync)) return targetMethod.Invoke(_inner, args);
        _factory.BeforeSessionConsume.TryGetValue(_tenant.TenantId, out var before);
        _factory.AfterSessionConsume.TryGetValue(_tenant.TenantId, out var after);
        return Around(before, () => (Task)targetMethod.Invoke(_inner, args)!, after);
    }

    private static async Task Around(Func<Task>? before, Func<Task> work, Func<Task>? after)
    {
        if (before is not null) await before();
        await work();
        if (after is not null) await after();
    }
}

/// <summary>The production reader behind a pass-through proxy; only an outage can be staged.</summary>
public class SeamedScanContextReader : DispatchProxy
{
    private IScanContextReader _inner = null!;
    private ITenantContext _tenant = null!;
    private BarcodeApiFactory _factory = null!;

    public static IScanContextReader Wrap(IScanContextReader inner, ITenantContext tenant, BarcodeApiFactory factory)
    {
        var proxy = Create<IScanContextReader, SeamedScanContextReader>();
        var seam = (SeamedScanContextReader)(object)proxy;
        seam._inner = inner;
        seam._tenant = tenant;
        seam._factory = factory;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (_factory.ContextDown.ContainsKey(_tenant.TenantId)) throw new BarcodeStoreUnavailableException("warehouse data down (test seam)");
        return targetMethod!.Invoke(_inner, args);
    }
}

/// <summary>A registered device as a test holds it: its id, its key (the first answer's) and its number.</summary>
public sealed record TestDevice(string Id, string Key, string Number, JsonElement Json)
{
    public string ETag => $"W/\"{Json.GetProperty("version").GetInt32()}\"";
}

/// <summary>
/// One isolated barcode world on top of a MOD-0178 putaway world (<see cref="PutawayScenario"/>: company <c>GMG</c>, a warehouse with a
/// Receiving zone and the bins R-01 / A-01 / B-01, a lot-controlled SKU, the REAL ledger): the SKU's GTIN in the product stub, a REGISTERED
/// MOD-0174 lot, a worker, a supervisor and a device admin with their own tokens. Every <c>/api/warehouse/barcode/*</c> answer is checked
/// against the SCAN-BUNDLE draft (<see cref="BarcodeDraftContractHandler"/>).
/// </summary>
public sealed class BarcodeScenario
{
    public const string ScansCreate = "warehouse.barcode.scans.create";
    public const string ScanEventsRead = "warehouse.barcode.scan-events.read";
    public const string Approve = "warehouse.barcode.scan-overrides.approve";
    public const string DevicesRead = "warehouse.barcode.devices.read";
    public const string DevicesCreate = "warehouse.barcode.devices.create";
    public const string DevicesUpdate = "warehouse.barcode.devices.update";
    public const string DevicesActivate = "warehouse.barcode.devices.activate";
    public const string DevicesDeactivate = "warehouse.barcode.devices.deactivate";
    public const string SettingsRead = "warehouse.barcode.settings.read";
    public const string SettingsConfigure = "warehouse.barcode.settings.configure";
    public const string Reason = "Cihaz kayip - DEV-2026-182";
    public const string Gtin = "08699512340407";
    public const string Pin = "4827";
    public const char Gs = '\u001D';

    public static readonly string[] AllKeys =
    [
        ScansCreate, ScanEventsRead, Approve, DevicesRead, DevicesCreate, DevicesUpdate, DevicesActivate, DevicesDeactivate, SettingsRead, SettingsConfigure
    ];

    private readonly HttpClient _http;
    private int _installSeq;
    private bool _ready;

    public BarcodeScenario(BarcodeApiFactory factory, string companyCode = "GMG", string? gtin = Gtin)
        : this(factory, new PutawayScenario(factory, lotControlled: true, companyCode: companyCode), gtin)
    {
    }

    /// <summary>DL-3: the barcode world on top of an existing MOD-0178 scenario (an outbound flow's — real pick tasks).</summary>
    public BarcodeScenario(BarcodeApiFactory factory, PutawayScenario p, string? gtin = Gtin)
    {
        Factory = factory;
        P = p;
        factory.TrackBarcodeTenant(Tenant);
        factory.Skus.Add(P.Sku, SkuLevel.Lsku, P.Item, gtin);
        _http = factory.CreateDefaultClient(new BarcodeDraftContractHandler());
        Admin = TokenFor(User, AllKeys);
        Worker = TokenFor(WorkerId, [ScansCreate, DevicesCreate], "Ayse Calisan");
        Supervisor = TokenFor(SupervisorId, [ScansCreate, ScanEventsRead, Approve, DevicesRead], "Mehmet Sorumlu");
    }

    public BarcodeApiFactory Factory { get; }

    /// <summary>The MOD-0178 world underneath (real putaway tasks, real ledger).</summary>
    public PutawayScenario P { get; }

    public Guid Tenant => P.Tenant;

    public Guid LegalEntity => P.LegalEntity;

    public Guid User => P.User;

    public Guid Warehouse => P.Warehouse;

    public Guid Warehouse2 => P.Inventory.Warehouse2Node.Id;

    public Guid WorkerId { get; } = Guid.NewGuid();

    public Guid SupervisorId { get; } = Guid.NewGuid();

    /// <summary>Holds every MOD-0182 key.</summary>
    public string Admin { get; }

    /// <summary>The warehouse worker of pack §14: scans.create + devices.create only.</summary>
    public string Worker { get; }

    /// <summary>The shift supervisor: the worker's keys + scan-events.read + scan-overrides.approve + devices.read.</summary>
    public string Supervisor { get; }

    public string TokenFor(Guid user, string[] permissions, string? name = null, Guid? tenant = null, Guid? legalEntity = null)
        => TestTokens.Mint(tenant ?? Tenant, legalEntity ?? LegalEntity, user, permissions,
            name is null ? null : [new System.Security.Claims.Claim("name", name)]);

    public static string NewKey() => "bc-" + Guid.NewGuid().ToString("N");

    public string NewInstallationId() => $"inst-{Interlocked.Increment(ref _installSeq):D3}-{Guid.NewGuid():N}";

    // ── HTTP ──────────────────────────────────────────────────────────────────────────────────────────────

    public Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body, string? key, string? ifMatch, string? token = null,
        TestDevice? device = null, string? language = null, Action<HttpRequestMessage>? configure = null)
    {
        var request = new HttpRequestMessage(method, path);
        if (body is not null) request.Content = JsonContent.Create(body);
        if (key is not null) request.Headers.TryAddWithoutValidation("Idempotency-Key", key);
        if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        if (language is not null) request.Headers.TryAddWithoutValidation("Accept-Language", language);
        if (device is not null)
        {
            request.Headers.TryAddWithoutValidation("X-Scan-Device-Id", device.Id);
            request.Headers.TryAddWithoutValidation("X-Scan-Device-Key", device.Key);
        }

        var effective = token ?? Admin;
        if (effective.Length > 0) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", effective);
        configure?.Invoke(request);
        return _http.SendAsync(request);
    }

    public Task<HttpResponseMessage> GetAsync(string path, string? token = null, string? language = null) => Send(HttpMethod.Get, path, null, null, null, token, null, language);

    /// <summary>POST a keyed body: the key goes into the header and into <c>idempotencyKey</c>.</summary>
    public Task<HttpResponseMessage> Post(string path, Dictionary<string, object?> body, string? key = null, string? ifMatch = null, string? token = null,
        TestDevice? device = null, string? language = null)
    {
        var k = key ?? NewKey();
        return Send(HttpMethod.Post, path, new Dictionary<string, object?>(body) { ["idempotencyKey"] = k }, k, ifMatch, token, device, language);
    }

    public static Task<JsonElement> Expect(Task<HttpResponseMessage> call, int status) => WarehouseScenario.Expect(call, status);

    public static Task<string> ErrorCode(Task<HttpResponseMessage> call, int status) => WarehouseScenario.ErrorCode(call, status);

    public static string ETag(JsonElement record) => $"W/\"{record.GetProperty("version").GetInt32()}\"";

    // ── devices ───────────────────────────────────────────────────────────────────────────────────────────

    public Dictionary<string, object?> DeviceBody(string? name = null, string? installationId = null, Guid? warehouse = null, string? keyDelivery = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["name"] = name ?? "Telefon " + Guid.NewGuid().ToString("N")[..8],
            ["deviceType"] = "PhoneCamera",
            ["platform"] = "Android",
            ["installationId"] = installationId ?? NewInstallationId()
        };
        if (warehouse is { } w) body["warehouseId"] = w.ToString("D");
        if (keyDelivery is not null) body["keyDelivery"] = keyDelivery;
        return body;
    }

    /// <summary>A device the phone registered itself (Direct): Pending, with its key.</summary>
    public async Task<TestDevice> RegisteredAsync(Guid? warehouse = null, string? token = null, string? installationId = null)
    {
        var answer = await Expect(Post("/api/warehouse/barcode/devices", DeviceBody(installationId: installationId, warehouse: warehouse), token: token ?? Worker), 201);
        var device = answer.GetProperty("device");
        return new TestDevice(device.GetProperty("deviceId").GetString()!, answer.GetProperty("deviceKey").GetString()!, device.GetProperty("number").GetString()!, device);
    }

    /// <summary>A registered AND approved device.</summary>
    public async Task<TestDevice> ActiveDeviceAsync(Guid? warehouse = null)
    {
        var device = await RegisteredAsync(warehouse);
        var approved = await Expect(Post($"/api/warehouse/barcode/devices/{device.Id}/activate", [], ifMatch: device.ETag), 200);
        return device with { Json = approved.GetProperty("device") };
    }

    public async Task<JsonElement> DeviceAsync(string deviceId) => await Expect(GetAsync($"/api/warehouse/barcode/devices/{deviceId}"), 200);

    public async Task<JsonElement> BlockAsync(TestDevice device)
    {
        var current = await DeviceAsync(device.Id);
        return await Expect(Post($"/api/warehouse/barcode/devices/{device.Id}/deactivate", new() { ["reason"] = Reason }, ifMatch: ETag(current)), 200);
    }

    // ── lots and stock ────────────────────────────────────────────────────────────────────────────────────

    /// <summary>A lot REGISTERED in MOD-0174 for the scenario's SKU (staged into the lot store with its real identity key); returns its id.</summary>
    public Guid RegisterLot(string number, DateTimeOffset? expiry = null, LotStatus status = LotStatus.Released, Guid? sku = null, Guid? item = null)
    {
        var id = Guid.NewGuid();
        var normalized = LotIdentityPolicy.NormalizeLotNumber(number);
        Factory.Database.GetCollection<Lot>(TraceCollections.Lots).InsertOne(new Lot
        {
            Id = id, TenantId = Tenant, LegalEntityId = LegalEntity, CreatedAt = DateTimeOffset.UtcNow, Version = 1, ItemId = item ?? P.Item, SkuId = sku ?? P.Sku,
            SkuLevel = SkuLevel.Lsku, LotNumber = normalized, IdentityKey = LotIdentityPolicy.LotKey(Tenant, sku ?? P.Sku, SkuLevel.Lsku, normalized),
            ExpiryDate = expiry, Status = status
        });
        return id;
    }

    /// <summary>Stock of a registered lot on the REAL ledger.</summary>
    public async Task ReceiveAsync(decimal quantity, Guid lotId, Guid? location = null, string? status = null)
    {
        var body = P.Receipt(quantity, location, status);
        body["lotId"] = lotId.ToString("D");
        await P.PostLedgerAsync(body);
    }

    /// <summary>A REAL MOD-0178 putaway task for the lot: stock received at R-01, the task planned to <paramref name="to"/> (null = no suggestion).</summary>
    public async Task<JsonElement> PutawayTaskAsync(Guid lotId, Guid? to, decimal quantity = 5m)
    {
        if (!_ready)
        {
            await P.ReadyAsync(); // the Receiving role on the zone of R-01 (a putaway task starts from a receiving location)
            _ready = true;
        }

        await ReceiveAsync(quantity, lotId);
        var body = P.TaskBody(quantity, to, lotId: lotId.ToString("D"));
        if (to is null) body.Remove("toLocationId");
        return await Expect(P.CreateTaskAsync(body, P.Supervisor), 201);
    }

    /// <summary>The LOCATION code of a bin (what its label carries).</summary>
    public string BinCode(Guid binId)
        => Factory.Collection("inventory_locations").Find(new BsonDocument("_id", binId.ToString("D"))).Single()["Code"].AsString;

    // ── scans ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>A GS1 element string in the raw (FNC1 / GS) form: GTIN, lot, optional expiry and serial — the test's own writer.</summary>
    public static string Gs1(string? gtin = Gtin, string? lot = null, string? expiryYyMmDd = null, string? serial = null)
    {
        var text = string.Empty;
        if (gtin is not null) text += Ai(0, 1) + gtin;
        if (expiryYyMmDd is not null) text += Ai(1, 7) + expiryYyMmDd;
        if (lot is not null) text += Ai(1, 0) + lot + (serial is null ? string.Empty : Gs.ToString());
        if (serial is not null) text += Ai(2, 1) + serial;
        return text;
    }

    private static string Ai(int a, int b) => $"{a}{b}";

    public Dictionary<string, object?> ScanBody(string kind, string step, string rawValue, Guid? refId = null, Guid? sessionId = null, Guid? warehouse = null,
        string source = "Camera", string? lineRef = null)
    {
        var context = new Dictionary<string, object?> { ["kind"] = kind, ["step"] = step };
        if (refId is { } r) context["refId"] = r.ToString("D");
        if (lineRef is not null) context["lineRef"] = lineRef;
        var body = new Dictionary<string, object?>
        {
            ["warehouseId"] = (warehouse ?? Warehouse).ToString("D"), ["source"] = source, ["rawValue"] = rawValue, ["context"] = context
        };
        if (kind != "Query") body["sessionId"] = (sessionId ?? Guid.NewGuid()).ToString("D");
        return body;
    }

    public Task<HttpResponseMessage> ScanRaw(TestDevice? device, Dictionary<string, object?> body, string? key = null, string? token = null, string? language = null)
        => Post("/api/warehouse/barcode/scans", body, key, null, token ?? Worker, device, language);

    public async Task<JsonElement> ScanAsync(TestDevice device, Dictionary<string, object?> body, string? key = null, string? token = null)
        => await Expect(ScanRaw(device, body, key, token), 201);

    // ── PIN and override ──────────────────────────────────────────────────────────────────────────────────

    public Task<HttpResponseMessage> SetPinRaw(string? pin = Pin, string? token = null, string? key = null)
        => Post("/api/warehouse/barcode/supervisor-pin", new() { ["pin"] = pin }, key, null, token ?? Supervisor);

    public async Task<JsonElement> PinSetAsync(string pin = Pin) => await Expect(SetPinRaw(pin), 200);

    public Task<HttpResponseMessage> OverrideRaw(TestDevice? device, string scanId, string? pin = Pin, Guid? supervisor = null, string? key = null, string? token = null,
        string? note = null)
    {
        var body = new Dictionary<string, object?> { ["supervisorUserId"] = (supervisor ?? SupervisorId).ToString("D"), ["pin"] = pin };
        if (note is not null) body["note"] = note;
        return Post($"/api/warehouse/barcode/scans/{scanId}/override", body, key, null, token ?? Worker, device);
    }

    /// <summary>An overridable event: a putaway task planned to A-01, the worker scans B-01 → Warning WRONG_LOCATION.</summary>
    public async Task<(JsonElement Scan, JsonElement Task)> OverridableScanAsync(TestDevice device, Guid? lotId = null)
    {
        var lot = lotId ?? RegisterLot("LOT-" + Guid.NewGuid().ToString("N")[..8]);
        var task = await PutawayTaskAsync(lot, P.A01);
        var scan = await ScanAsync(device, ScanBody("Putaway", "Location", BinCode(P.B01), Guid.Parse(PutawayScenario.TaskId(task))));
        Assert.Equal("Warning", scan.GetProperty("outcome").GetString());
        Assert.Equal("WRONG_LOCATION", scan.GetProperty("reasonCode").GetString());
        Assert.True(scan.GetProperty("overridable").GetBoolean());
        return (scan, task);
    }

    // ── stored rows ───────────────────────────────────────────────────────────────────────────────────────

    public List<BsonDocument> Stored(string collection)
        => Factory.Collection(collection).Find(new BsonDocument("TenantId", Tenant.ToString("D"))).ToList();

    /// <summary>The central-audit rows of this tenant for one command class (BL-501 outbox, platform-less: nothing is delivered).</summary>
    public List<BsonDocument> CentralRows(string requestType)
        => Factory.Collection("central_audit_outbox").Find(new BsonDocument { ["TenantId"] = Tenant.ToString("D"), ["RequestType"] = requestType }).ToList();

    public BsonDocument StoredDevice(string deviceId) => Assert.Single(Stored(BarcodeCollections.Devices), d => d["_id"].ToString() == deviceId);

    public BsonDocument StoredPin(Guid user) => Assert.Single(Stored(BarcodeCollections.SupervisorPins), d => d["UserId"].ToString() == user.ToString("D"));
}
