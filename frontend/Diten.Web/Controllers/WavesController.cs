using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Quarantine;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.Waves;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0180 DL-4 — Dalga Panosu (WAVES) and the wave's detail page (WAVEDETAIL, not in the menu) — pack §8.15, §11: tenant shell MVC controller,
// route /Warehouse/Waves, views under Views/Warehouse/Waves/. The browser talks only to this same-origin controller; it calls Gateway 5000
// /api/warehouse/waves (cookie bearer, X-Tenant-Id, the company header, the page's Accept-Language on every request). Every write is
// [ValidateAntiForgeryToken], carries Idempotency-Key and If-Match on, and is refused here without its own key; InventoryService's [HasPermission]
// and state rules stay the authority (UAS-001 §4). No tenant or company is ever written into a body or a query. There is no delete (G-0180-01).
[Authorize]
[Route("Warehouse/Waves")]
public sealed class WavesController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/Waves";
    private const string Base = WaveProxy.Base;

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<WavesIndex> _localizer;
    private readonly ILogger<WavesController> _logger;

    public WavesController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<WavesIndex> localizer, ILogger<WavesController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: each view draws _AccessDenied (and nothing else) without warehouse.waves.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    [HttpGet("Details/{waveId}")]
    public IActionResult Details(string waveId)
    {
        ViewData["WaveId"] = WarehouseProxy.TryId(waveId, out var id) ? id : string.Empty;
        return View($"{ViewRoot}/Details.cshtml");
    }

    // ── reads ─────────────────────────────────────────────────────────────────────────────────────────────

    // List adapter: repo server-mode wire → listWaves (warehouseId is required by the service: without one the list is an empty page that says so).
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (WarehouseProxy.Paging(Request.Query) is not { } paging) return Refuse(400, "VALIDATION_ERROR", null);
        if (ListQuery(Request.Query, TimeZoneInfo.Utc) is not { } probe) return Refuse(400, "VALIDATION_ERROR", null);
        if (probe.Length == 0)
            return Json(new { data = new { items = Array.Empty<object>(), total = 0, filteredTotal = 0 }, draw = paging.Draw, warehouseRequired = true, contractVersion = WaveProxy.ContractVersion });
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var (filters, refusal) = await FiltersAsync(gateway, probe, "list", ct);
        if (refusal is not null) return refusal;

        var reply = await gateway.GetAsync($"{Base}?page={paging.Page}&pageSize={paging.PageSize}{filters}", ct);
        if (!reply.IsSuccess) return Failed("list", reply);
        var page = WaveProxy.Node(reply);
        var rows = WaveProxy.Items(page);
        var people = await WaveProxy.PeopleAsync(gateway, rows.SelectMany(r => new[] { WaveProxy.Text(r, "responsibleUserId"), WaveProxy.Text(r, "createdBy") }), ct);
        foreach (var row in rows) Decorate(row, people);
        var total = page?["total"]?.GetValue<long>() ?? rows.Count;
        return Json(new { data = new { items = rows, total, filteredTotal = total }, draw = paging.Draw, warehouseRequired = false, contractVersion = WaveProxy.ContractVersion });
    }

    // Server export (BL-452; owner decision 2026-11-18): every matching wave as CSV - the same filters and search as the list (one resolution,
    // FiltersAsync), read from listWaves in pages of 200, at most WarehouseCsv.MaxRows (413 beyond). Without a warehouse the list is empty, and
    // so is the file (its header only). The read key of the page is the key of the file; no new service endpoint, no new permission.
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (ListQuery(Request.Query, TimeZoneInfo.Utc) is not { } probe) return Refuse(400, "VALIDATION_ERROR", null);

        var rows = new List<JsonObject>();
        if (probe.Length > 0)
        {
            var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
            if (gateway is null) return Refuse(401, null, null);
            var (filters, refusal) = await FiltersAsync(gateway, probe, "export", ct);
            if (refusal is not null) return refusal;

            for (var page = 1; ; page++)
            {
                var reply = await gateway.GetAsync($"{Base}?page={page}&pageSize={ExportPageSize}{filters}", ct);
                if (!reply.IsSuccess) return Failed("export", reply);
                var body = WaveProxy.Node(reply);
                var total = body?["total"]?.GetValue<long>() ?? 0;
                if (total > WarehouseCsv.MaxRows) return Refuse(413, null, reply.CorrelationId);
                var items = WaveProxy.Items(body);
                rows.AddRange(items);
                if (items.Count < ExportPageSize || rows.Count >= total) break;
            }

            var people = await WaveProxy.PeopleAsync(gateway, rows.Select(r => WaveProxy.Text(r, "responsibleUserId")), ct);
            foreach (var row in rows) Decorate(row, people);
        }

        string W(string key) => _localizer[key].Value;
        var header = new[] { "ColNumber", "ColStatus", "ColType", "ColCutoff", "ColOrders", "ColPickTasks", "ColResponsible", "ColCreated" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            WaveProxy.Text(r, "number"),
            W("Wave.Status." + WaveProxy.Text(r, "status")) + (r["atRisk"] is JsonValue risk && risk.TryGetValue<bool>(out var atRisk) && atRisk ? " · " + W("Wave.Risk.AtRisk") : string.Empty),
            W("Wave.Type." + WaveProxy.Text(r, "waveType")),
            // the cutoff on the WAREHOUSE's clock with its zone - the same instant for every reader of the file
            string.Join(' ', new[] { WaveProxy.Text(r, "cutoffLocal"), WaveProxy.Text(r, "timeZoneId") }.Where(s => !string.IsNullOrEmpty(s))),
            _localizer["OrdersLinesShort", r["orderCount"]?.ToString() ?? "0", r["lineCount"]?.ToString() ?? "0"].Value,
            r["progress"] is JsonObject progress
                ? _localizer["PickTasksValue", progress["pickTasksDone"]?.ToString() ?? "0", progress["pickTasksTotal"]?.ToString() ?? "0", progress["pickPercent"]?.ToString() ?? "0"].Value
                : null,
            WaveProxy.Text(r, "responsibleUserId") is null ? null : WaveProxy.Text(r, "responsibleName") ?? W("NameUnknown"),
            WaveProxy.Text(r, "createdAt")
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"waves-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    private const int ExportPageSize = 200;

    /// <summary>
    /// The filters the service is asked with - for the list AND for its export. The cutoff range is given in days of the WAREHOUSE's calendar: its
    /// time zone (the warehouse's wave setting) turns them into instants, so the setting is read first when the range is used.
    /// </summary>
    private async Task<(string Filters, IActionResult? Refusal)> FiltersAsync(CycleCountGatewayClient gateway, string probe, string operation, CancellationToken ct)
    {
        if (!HasCutoffDays(Request.Query)) return (probe, null);
        WarehouseProxy.TryId(WarehouseProxy.Single(Request.Query["warehouseId"]), out var warehouseId);
        var settings = await gateway.GetAsync($"{Base}/settings/{warehouseId}", ct);
        if (!settings.IsSuccess) return (probe, Failed(operation, settings));
        return (ListQuery(Request.Query, Zone(WaveProxy.Text(WaveProxy.Node(settings), "timeZoneId"))) ?? probe, null);
    }

    public static bool HasCutoffDays(IQueryCollection source) =>
        WarehouseProxy.Single(source["cutoffFromDay"]) is not null || WarehouseProxy.Single(source["cutoffToDay"]) is not null;

    /// <summary>The warehouse's zone by its IANA id; UTC when the warehouse has none yet or the id is unknown to this host.</summary>
    public static TimeZoneInfo Zone(string? timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId)) return TimeZoneInfo.Utc;
        try { return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId); }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException) { return TimeZoneInfo.Utc; }
    }

    /// <summary>
    /// The list filters as the query tail (<c>&amp;…</c>); empty when no warehouse is chosen (the service requires one — pack §8.1); null when a
    /// value is outside the contract. "Riskli olanlar" is <c>atRisk=true</c> (owner decision K-6: the service filters, then pages). The cutoff
    /// range arrives as two calendar days of the warehouse (<c>cutoffFromDay</c> 00:00 … <c>cutoffToDay</c> 23:59:59 on the clock of
    /// <paramref name="zone"/>) and leaves as the contract's UTC instants.
    /// </summary>
    public static string? ListQuery(IQueryCollection source, TimeZoneInfo zone)
    {
        var warehouse = WarehouseProxy.Single(source["warehouseId"]);
        if (warehouse is null) return string.Empty;
        if (!WarehouseProxy.TryId(warehouse, out var warehouseId)) return null;
        var query = new List<string> { "warehouseId=" + warehouseId };
        foreach (var status in source["status"].Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            if (!WaveProxy.Statuses.Contains(status!, StringComparer.Ordinal)) return null;
            query.Add("status=" + status);
        }

        var type = WarehouseProxy.Single(source["waveType"]);
        if (type is not null)
        {
            if (!WaveProxy.WaveTypes.Contains(type, StringComparer.Ordinal)) return null;
            query.Add("waveType=" + type);
        }

        foreach (var (name, parameter, endOfDay) in new[] { ("cutoffFromDay", "cutoffFrom", false), ("cutoffToDay", "cutoffTo", true) })
        {
            var raw = WarehouseProxy.Single(source[name]);
            if (raw is null) continue;
            if (!DateOnly.TryParseExact(raw, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var day)) return null;
            var local = day.ToDateTime(endOfDay ? new TimeOnly(23, 59, 59) : TimeOnly.MinValue, DateTimeKind.Unspecified);
            if (zone.IsInvalidTime(local)) local = local.AddHours(1);              // a wall-clock minute a daylight-saving jump skips
            var instant = TimeZoneInfo.ConvertTimeToUtc(local, zone).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", System.Globalization.CultureInfo.InvariantCulture);
            query.Add($"{parameter}={Uri.EscapeDataString(instant)}");
        }

        var risk = WarehouseProxy.Single(source["atRisk"]);
        if (risk is not null)
        {
            if (risk is not ("true" or "false")) return null;
            if (risk == "true") query.Add("atRisk=true");
        }

        var search = WarehouseProxy.Single(source["search"]);
        if (search is not null) query.Add("q=" + Uri.EscapeDataString(search.Length > 100 ? search[..100] : search));
        return "&" + string.Join('&', query);
    }

    // KPI cards (pack §8.15): counted at read time by the service — never computed or stored here. A warehouse is required.
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] string? warehouseId, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var id)) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/dashboard?warehouseId={id}", ct);
        return reply.IsSuccess ? Content(reply.Body, "application/json") : Failed("dashboard", reply);
    }

    // The settings panel (FU-0180-SETTINGS-UI): the warehouse's wave setting (+ its ETag; W/"0" while nothing is stored yet) and what the service
    // counts for the warehouse. A read of the page: warehouse.waves.read.
    [HttpGet("settings/{warehouseId}")]
    public async Task<IActionResult> Settings(string warehouseId, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var id)) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/settings/{id}", ct);
        if (!reply.IsSuccess) return Failed("settings", reply);
        if (WaveProxy.Node(reply) is not JsonObject settings) return Refuse(503, null, reply.CorrelationId);
        return Json(new { settings, etag = WaveProxy.ETag(reply, settings), contractVersion = WaveProxy.ContractVersion });
    }

    // QuickView / the detail page's head: the wave (+ its ETag) with the names of its people.
    [HttpGet("wave/{id}")]
    public async Task<IActionResult> Detail(string id, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId)) return Refuse(404, "WAVE_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var reply = await gateway.GetAsync($"{Base}/{waveId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (WaveProxy.Node(reply) is not JsonObject wave) return Refuse(503, null, reply.CorrelationId);
        var people = await WaveProxy.PeopleAsync(gateway,
            new[] { "responsibleUserId", "createdBy", "releasedBy", "cancelledBy" }.Select(n => WaveProxy.Text(wave, n))
                .Concat((wave["recalls"] as JsonArray ?? []).Select(r => WaveProxy.Text(r, "by"))), ct);
        Decorate(wave, people);
        foreach (var recall in (wave["recalls"] as JsonArray ?? []).OfType<JsonObject>()) WaveProxy.Name(recall, people, "by");
        return Json(new { wave, etag = WaveProxy.ETag(reply, wave), contractVersion = WaveProxy.ContractVersion });
    }

    // Detail tab "Siparişler": the memberships with their pick / pack / ship status (computed at read time by the service — owner decision K-5).
    [HttpGet("orders/{id}")]
    public Task<IActionResult> Orders(string id, [FromQuery] int page, CancellationToken ct)
        => PageAsync("orders", id, $"orders?page={Math.Max(1, page)}&pageSize=200", ["addedBy", "closedBy"], ct);

    // Detail tab "Görevler": the wave's pick tasks in route order (MOD-0178's tasks, read only) with the picker's name.
    [HttpGet("tasks/{id}")]
    public Task<IActionResult> Tasks(string id, [FromQuery] int page, CancellationToken ct)
        => PageAsync("tasks", id, $"tasks?page={Math.Max(1, page)}&pageSize=200", ["assigneeUserId"], ct);

    // Detail tab "Olay geçmişi": the wave's insert-only timeline with the actor's name.
    [HttpGet("events/{id}")]
    public Task<IActionResult> Events(string id, [FromQuery] int page, CancellationToken ct)
        => PageAsync("events", id, $"events?page={Math.Max(1, page)}&pageSize=200", ["actorUserId"], ct);

    // Detail tab "Yük": tasks per zone / aisle and per picker.
    [HttpGet("load/{id}")]
    public async Task<IActionResult> Load(string id, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId)) return Refuse(404, "WAVE_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{waveId}/load", ct);
        if (!reply.IsSuccess) return Failed("load", reply);
        var load = WaveProxy.Node(reply) as JsonObject ?? new JsonObject();
        var pickers = (load["pickers"] as JsonArray ?? []).OfType<JsonObject>().ToList();
        var people = await WaveProxy.PeopleAsync(gateway, pickers.Select(p => WaveProxy.Text(p, "userId")), ct);
        foreach (var picker in pickers)
            if (WaveProxy.Text(picker, "userId") is { } user && people.GetValueOrDefault(user) is { } name) picker["name"] = name;
        return Json(new { zones = load["zones"] ?? new JsonArray(), pickers });
    }

    // "Siparişleri öner" (the Draft form): what the service would add — nothing is written by the read.
    [HttpGet("suggestions/{id}")]
    public async Task<IActionResult> Suggestions(string id, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Update)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId)) return Refuse(404, "WAVE_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{waveId}/suggestions", ct);
        return reply.IsSuccess ? Content(reply.Body, "application/json") : Failed("suggestions", reply);
    }

    // Warehouse filter / form field 1: the company's active warehouses (LOCATION master; never a hardcoded list).
    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    // Form field 7 (responsible): AuthService's user lookup — active users of the caller's tenant, label only.
    [HttpGet("people")]
    public async Task<IActionResult> People([FromQuery] string? q, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync(QuarantinePeople.SearchPath(q), ct);
        return reply.IsSuccess
            ? Content(new JsonObject { ["items"] = QuarantinePeople.Options(reply.Body), ["available"] = true }.ToJsonString(), "application/json")
            : Json(new { items = Array.Empty<object>(), available = false });
    }

    // ── writes (pack §11, §14; AC-48: one action per real button) ────────────────────────────────────────

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Create)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || FormBody(model) is not { } body) return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        return await WriteAsync("create", Base, body, key, null, "Wave.Saved.Created", ct);
    }

    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Update)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)
            || FormBody(model) is not { } body)
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim();
        return await WriteAsync("update", $"{Base}/{waveId}/update", body, key, model.IfMatch, "Wave.Saved.Updated", ct);
    }

    // "Serbest bırak" (Draft): the route is computed and MOD-0178 opens the pick tasks; a limit warning needs the reader's explicit confirmation (D-7).
    [HttpPost("release/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Release(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Release)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key };
        if (model.ConfirmLimitOverride) body["confirmLimitOverride"] = true;
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, $"{Base}/{waveId}/release", body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed("release", reply);
        var result = WaveProxy.Node(reply);
        var wave = result?["wave"];
        return Json(new
        {
            success = true, id = WaveProxy.Text(wave, "waveId"), number = WaveProxy.Text(wave, "number"), status = WaveProxy.Text(wave, "status"),
            etag = WaveProxy.ETag(reply, wave), issuedOrderCount = result?["issuedOrderCount"], issuedTaskCount = result?["issuedTaskCount"],
            excludedOrders = result?["excludedOrders"] ?? new JsonArray(), message = _localizer["Wave.Saved.Released"].Value
        });
    }

    // "İptal" (Draft only; a reason of 10–500 — the service owns WAVE_REASON_REQUIRED). The wave is kept as Cancelled — there is no delete.
    [HttpPost("cancel/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Cancel(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
        => ReasonedAsync("cancel", WavePermissionKeys.Cancel, id, model, w => $"{Base}/{w}/cancel", "Wave.Saved.Cancelled", ct);

    // "Kalan görevleri geri çek" (Released | Picking; a reason): started orders stay, a technical failure is a row of the answer (pack §8.9).
    [HttpPost("recall/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recall(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Recall)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key };
        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim();
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, $"{Base}/{waveId}/recall", body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed("recall", reply);
        var result = WaveProxy.Node(reply);
        var wave = result?["wave"];
        int Count(string name) => (result?[name] as JsonArray)?.Count ?? 0;
        return Json(new
        {
            success = true, id = WaveProxy.Text(wave, "waveId"), status = WaveProxy.Text(wave, "status"), etag = WaveProxy.ETag(reply, wave),
            withdrawn = Count("withdrawn"), started = Count("started"), failed = Count("failed"), message = _localizer["Wave.Saved.Recalled"].Value
        });
    }

    // "Siparişleri öner" second half / the detail page: add orders to a Draft wave (all or nothing — the refused rows come back in details.orders).
    [HttpPost("add-orders/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AddOrders(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
        => OrdersAsync("add-orders", id, model, w => $"{Base}/{w}/orders", "Wave.Saved.OrdersAdded", ct);

    [HttpPost("remove-orders/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveOrders(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
        => OrdersAsync("remove-orders", id, model, w => $"{Base}/{w}/orders/remove", "Wave.Saved.OrdersRemoved", ct);

    // The settings panel's one write (pack §4.5, §8.13): the WHOLE setting of the warehouse with a reason, its own key
    // (warehouse.waves.settings.configure), a compare-and-set on the setting's version. Switching wave management off makes the service open the
    // pending orders' tasks in the same request: its pendingRelease travels back inside the setting, untouched.
    [HttpPost("settings/{warehouseId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSettings(string warehouseId, [FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.SettingsConfigure)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var id) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)
            || SettingsBody(model) is not { } body)
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim(); // the service owns WAVE_REASON_REQUIRED (10–500)
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, $"{Base}/settings/{id}/update", body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed("settings-update", reply);
        var settings = WaveProxy.Node(reply);
        return Json(new { success = true, settings, etag = WaveProxy.ETag(reply, settings), message = _localizer["Wave.Saved.Settings"].Value });
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// The warehouse setting (draft §3.4: five members, all of them every time) as the service's body; null when a member is missing or outside
    /// the contract's ranges, or when wave management is on without a time zone (the service's rule, refused here before the Gateway).
    /// </summary>
    public static Dictionary<string, object?>? SettingsBody(WaveWriteRequest model)
    {
        if (model.WaveManaged is not { } managed) return null;
        if (model.RiskMinutesBeforeCutoff is not (>= 1 and <= 1440) || model.RiskProgressPercent is not (>= 1 and <= 100) || model.PendingTaskMinutes is not (>= 1 and <= 1440))
            return null;
        var zone = string.IsNullOrWhiteSpace(model.TimeZoneId) ? null : model.TimeZoneId.Trim();
        if (managed && zone is null) return null;
        if (zone is { Length: > 64 }) return null;
        var body = new Dictionary<string, object?>
        {
            ["waveManaged"] = managed, ["riskMinutesBeforeCutoff"] = model.RiskMinutesBeforeCutoff, ["riskProgressPercent"] = model.RiskProgressPercent,
            ["pendingTaskMinutes"] = model.PendingTaskMinutes
        };
        if (zone is not null) body["timeZoneId"] = zone;
        return body;
    }

    /// <summary>The Draft form (8 fields, pack §4.1) as the service's body; null when a member is outside the contract's shapes.</summary>
    public static Dictionary<string, object?>? FormBody(WaveWriteRequest model)
    {
        if (!WarehouseProxy.TryId(model.WarehouseId, out var warehouse) || !WaveProxy.WaveTypes.Contains(model.WaveType ?? string.Empty, StringComparer.Ordinal)
            || !WaveProxy.IsLocalMinute(model.CutoffLocal?.Trim())) return null;
        if (model.MaxOrders is < 1 || model.MaxLines is < 1) return null;
        var body = new Dictionary<string, object?> { ["warehouseId"] = warehouse, ["waveType"] = model.WaveType, ["cutoffLocal"] = model.CutoffLocal!.Trim() };
        if (!string.IsNullOrWhiteSpace(model.ShipToFilter)) body["shipToFilter"] = model.ShipToFilter.Trim();
        if (model.MaxOrders is { } orders) body["maxOrders"] = orders;
        if (model.MaxLines is { } lines) body["maxLines"] = lines;
        if (!string.IsNullOrWhiteSpace(model.ResponsibleUserId))
        {
            if (!WarehouseProxy.TryId(model.ResponsibleUserId, out var responsible)) return null;
            body["responsibleUserId"] = responsible;
        }

        if (!string.IsNullOrWhiteSpace(model.Note)) body["note"] = model.Note.Trim();
        return body;
    }

    /// <summary>The add / remove body shared with the planner; null when a member is outside the contract's shapes.</summary>
    public static Dictionary<string, object?>? OrdersBody(WaveWriteRequest model, string key, bool adding)
    {
        if (model.OutboundIds is not { Count: > 0 and <= 500 }) return null;
        var ids = new List<string>();
        foreach (var raw in model.OutboundIds)
        {
            if (!WarehouseProxy.TryId(raw, out var id)) return null;
            ids.Add(id);
        }

        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key, ["outboundIds"] = ids };
        if (adding && model.Via is not null)
        {
            if (model.Via is not ("Manual" or "Suggestion")) return null;
            body["via"] = model.Via;
        }

        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim();
        return body;
    }

    private async Task<IActionResult> OrdersAsync(string operation, string id, WaveWriteRequest? model, Func<string, string> path, string savedKey, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Update)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        if (OrdersBody(model, key, operation == "add-orders") is not { } body) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, path(waveId), body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var result = WaveProxy.Node(reply);
        var wave = result?["wave"] as JsonObject;
        if (wave is not null) wave["etag"] = WaveProxy.ETag(reply, wave);
        return Json(new { success = true, wave, orders = result?["orders"] ?? new JsonArray(), etag = WaveProxy.ETag(reply, wave), message = _localizer[savedKey].Value });
    }

    private async Task<IActionResult> ReasonedAsync(string operation, string permission, string id, WaveWriteRequest? model, Func<string, string> path, string savedKey,
        CancellationToken ct)
    {
        if (!_permissions.Has(permission)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key };
        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim(); // the service owns WAVE_REASON_REQUIRED (10–500)
        return await WriteAsync(operation, path(waveId), body, key, model.IfMatch, savedKey, ct);
    }

    private async Task<IActionResult> WriteAsync(string operation, string path, object body, string key, string? ifMatch, string savedKey, CancellationToken ct)
    {
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, path, body, key, ifMatch, ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var wave = WaveProxy.Node(reply);
        return Json(new
        {
            success = true, id = WaveProxy.Text(wave, "waveId"), number = WaveProxy.Text(wave, "number"), status = WaveProxy.Text(wave, "status"),
            etag = WaveProxy.ETag(reply, wave), message = _localizer[savedKey].Value
        });
    }

    private async Task<IActionResult> PageAsync(string operation, string id, string tail, string[] userMembers, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId)) return Refuse(404, "WAVE_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{waveId}/{tail}", ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var body = WaveProxy.Node(reply);
        var rows = WaveProxy.Items(body);
        var people = await WaveProxy.PeopleAsync(gateway, rows.SelectMany(r => userMembers.Select(m => WaveProxy.Text(r, m))), ct);
        foreach (var row in rows) WaveProxy.Name(row, people, userMembers);
        return Json(new { items = rows, total = body?["total"]?.GetValue<long>() ?? rows.Count });
    }

    private static void Decorate(JsonObject row, IReadOnlyDictionary<string, string> people)
    {
        // a name the directory cannot say is LEFT OUT — the script writes the localized "could not be read" word, never the id
        WaveProxy.Name(row, people, "responsibleUserId", "createdBy", "releasedBy", "cancelledBy");
        row["etag"] = $"W/\"{row["version"]}\"";
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Wave {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId, reply.Error?.Details);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId, object? details = null) =>
        WaveProxy.Error(status, code, _localizer[WaveErrorMessages.KeyFor(code, status)].Value, correlationId, details);
}
