using System.Globalization;
using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.ScanEvents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-2 — Okutma Olayları (SCANEVENTS, Scan Event Monitor) — pack §8.14, §11: tenant shell MVC controller, route /Warehouse/ScanEvents.
// The browser talks only to this same-origin controller; it calls Gateway 5000 /api/warehouse/barcode/scan-events… (cookie bearer, X-Tenant-Id,
// the company header and the PAGE's Accept-Language). Read-only: a scan event is insert-only, so there is no write, no form and no delete
// (G-0182-01). Every action checks warehouse.barcode.scan-events.read before the Gateway.
[Authorize]
[Route("Warehouse/ScanEvents")]
public sealed class ScanEventsController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/ScanEvents";
    private const string Base = BarcodeProxy.Base + "/scan-events";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<ScanEventsIndex> _localizer;
    private readonly ILogger<ScanEventsController> _logger;

    public ScanEventsController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<ScanEventsIndex> localizer, ILogger<ScanEventsController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.scan-events.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // List adapter: repo server-mode wire → listScanEvents. The warehouse is required (pack §8.14): without one the list is empty and says so.
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        if (WarehouseProxy.Paging(Request.Query) is not { } paging) return Refuse(400, "VALIDATION_ERROR", null);
        if (WarehouseProxy.Single(Request.Query["warehouseId"]) is null)
            return Json(new { data = new { items = Array.Empty<object>(), total = 0, filteredTotal = 0 }, draw = paging.Draw, warehouseRequired = true, contractVersion = "v1" });
        if (ListQuery(Request.Query, DateTime.UtcNow) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var reply = await gateway.GetAsync($"{Base}?page={paging.Page}&pageSize={paging.PageSize}{filters}", ct);
        if (!reply.IsSuccess) return Failed("list", reply);
        var page = BarcodeProxy.Node(reply);
        var rows = (page?["items"] as JsonArray ?? []).OfType<JsonObject>().ToList();
        await DecorateAsync(rows, ct);
        var total = page?["total"]?.GetValue<long>() ?? rows.Count;
        return Json(new { data = new { items = rows, total, filteredTotal = total }, draw = paging.Draw, contractVersion = "v1" });
    }

    /// <summary>
    /// The list filters as the SCAN-BUNDLE query tail (<c>&amp;…</c>), or null when one is outside the contract: a canonical warehouse (required),
    /// a day range of at most <see cref="BarcodeProxy.MaxListDays"/> days (the page sends dates; a missing range is the last 24 hours — the
    /// service's default), canonical user / device ids and the contract's enums.
    /// </summary>
    public static string? ListQuery(IQueryCollection source, DateTime utcNow)
    {
        if (!WarehouseProxy.TryId(WarehouseProxy.Single(source["warehouseId"]), out var warehouse)) return null;
        var query = "&warehouseId=" + warehouse;

        var fromRaw = WarehouseProxy.Single(source["from"]);
        var toRaw = WarehouseProxy.Single(source["to"]);
        if (fromRaw is not null || toRaw is not null)
        {
            if (!Day(fromRaw, out var from) || !Day(toRaw, out var to) || from > to) return null;
            var start = from;
            var end = to.AddDays(1).AddSeconds(-1); // the whole last day
            if (end > utcNow) end = utcNow;
            if (end < start || end - start > TimeSpan.FromDays(BarcodeProxy.MaxListDays)) return null;
            query += $"&from={Wire(start)}&to={Wire(end)}";
        }

        foreach (var (name, target) in new[] { ("userId", "userId"), ("deviceId", "deviceId") })
        {
            var value = WarehouseProxy.Single(source[name]);
            if (value is null) continue;
            if (!WarehouseProxy.TryId(value, out var id)) return null;
            query += $"&{target}={id}";
        }

        foreach (var (name, allowed) in new[] { ("outcome", BarcodeProxy.Outcomes), ("contextKind", BarcodeProxy.ContextKinds) })
        {
            foreach (var value in source[name].SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
            {
                if (!allowed.Contains(value, StringComparer.Ordinal)) return null;
                query += $"&{name}={value}";
            }
        }

        foreach (var name in new[] { "overridden", "manual" })
        {
            var value = WarehouseProxy.Single(source[name]);
            if (value is null) continue;
            if (value is not ("true" or "false")) return null;
            query += $"&{name}={value}";
        }

        return query;
    }

    private static bool Day(string? raw, out DateTime day)
        => DateTime.TryParseExact(raw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out day);

    private static string Wire(DateTime value) => Uri.EscapeDataString(value.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture));

    // The cards (pack §8.14, AC-35): the service's window is the last 24 hours back from the call — its from / to travel on to the page.
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] string? warehouseId, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var warehouse)) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/dashboard?warehouseId={warehouse}", ct);
        if (!reply.IsSuccess) return Failed("dashboard", reply);
        var cards = BarcodeProxy.Node(reply) as JsonObject ?? new JsonObject();
        cards.Remove("warehouseId"); // the page shows the warehouse by its name, never by id
        return Content(new JsonObject { ["dashboard"] = cards.DeepClone() }.ToJsonString(), "application/json");
    }

    // The row detail (side panel): the event with its override and its override attempts (pack §8.5 visibility).
    [HttpGet("detail/{id}")]
    public async Task<IActionResult> Detail(string id, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var scanId)) return Refuse(404, "BARCODE_SCAN_NOT_FOUND", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{scanId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject scan) return Refuse(503, null, reply.CorrelationId);
        await DecorateAsync([scan], ct);
        return Content(new JsonObject { ["scan"] = scan.DeepClone() }.ToJsonString(), "application/json");
    }

    // Server export (BL-452): every matching event as CSV — the same filters as the list, at most WarehouseCsv.MaxRows (413 beyond).
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        if (ListQuery(Request.Query, DateTime.UtcNow) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var rows = new List<JsonObject>();
        for (var page = 1; ; page++)
        {
            var reply = await gateway.GetAsync($"{Base}?page={page}&pageSize=200{filters}", ct);
            if (!reply.IsSuccess) return Failed("export", reply);
            var body = BarcodeProxy.Node(reply);
            var total = body?["total"]?.GetValue<long>() ?? 0;
            if (total > WarehouseCsv.MaxRows) return Refuse(413, null, reply.CorrelationId);
            var items = (body?["items"] as JsonArray ?? []).OfType<JsonObject>().ToList();
            rows.AddRange(items);
            if (items.Count < 200 || rows.Count >= total) break;
        }

        await DecorateAsync(rows, ct);
        string W(string key) => _localizer[key].Value;
        string? T(JsonNode? node, string name) => BarcodeProxy.Text(node, name);
        var header = new[] { "ColTime", "ColUser", "ColDevice", "ColWarehouse", "ColContext", "ColValue", "ColOutcome", "ColReason", "ColOverride", "ColManual" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            T(r, "receivedAt"), T(r, "userName"), $"{T(r, "deviceName")} ({T(r, "deviceNumber")})", T(r, "warehouseName"),
            W("Barcode.Context." + T(r["context"], "kind")), T(r, "rawValue"), W("Barcode.Outcome." + T(r, "outcome")),
            T(r, "reasonCode") is { } reason ? W("Barcode.Reason." + reason) : null, T(r["override"], "supervisorName"),
            r["manual"] is JsonObject manual ? W("Barcode.ManualReason." + T(manual, "reasonCode")) : null
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"scan-events-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // Filter pickers: the company's active warehouses (LOCATION master), its scan devices and the tenant's users.
    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    [HttpGet("devices")]
    public async Task<IActionResult> Devices([FromQuery] string? q, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        // the device list is its own key: a reader without it filters without the device picker
        if (!_permissions.Has(BarcodePermissionKeys.DevicesRead)) return Json(new { items = Array.Empty<object>(), available = false });
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var search = string.IsNullOrWhiteSpace(q) ? string.Empty : "&q=" + Uri.EscapeDataString(q.Trim().Length > 80 ? q.Trim()[..80] : q.Trim());
        var reply = await gateway.GetAsync($"{BarcodeProxy.Base}/devices?page=1&pageSize=50{search}", ct);
        if (!reply.IsSuccess) return Json(new { items = Array.Empty<object>(), available = false });
        var items = (BarcodeProxy.Node(reply)?["items"] as JsonArray ?? []).OfType<JsonObject>()
            .Select(d => new { value = BarcodeProxy.Text(d, "deviceId"), text = $"{BarcodeProxy.Text(d, "name")} · {BarcodeProxy.Text(d, "number")}" });
        return Json(new { items, available = true });
    }

    [HttpGet("people")]
    public async Task<IActionResult> People([FromQuery] string? q, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.ScanEventsRead)) return Refuse(403, null, null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync(BarcodeProxy.PeopleSearchPath(q), ct);
        return reply.IsSuccess
            ? Content(new JsonObject { ["items"] = BarcodeProxy.PeopleOptions(reply.Body), ["available"] = true }.ToJsonString(), "application/json")
            : Json(new { items = Array.Empty<object>(), available = false });
    }

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Names instead of ids (AC-35 "ekranda GUID yok"): the warehouse's name; the bound task as a link target by its kind. The ids the page
    /// does not need (session, user, device, warehouse, the resolved ids) are taken off the row.
    /// </summary>
    private async Task DecorateAsync(IReadOnlyList<JsonObject> rows, CancellationToken ct)
    {
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        var warehouses = await BarcodeProxy.WarehouseNamesAsync(inventory, rows.Select(r => BarcodeProxy.Text(r, "warehouseId")), ct);
        foreach (var row in rows) Shape(row, warehouses);
    }

    public static void Shape(JsonObject row, IReadOnlyDictionary<string, string> warehouses)
    {
        if (BarcodeProxy.Text(row, "warehouseId") is { } warehouse && warehouses.TryGetValue(warehouse, out var name)) row["warehouseName"] = name;
        if (row["context"] is JsonObject context && BarcodeProxy.Text(context, "refId") is { } refId && WarehouseProxy.TryId(refId, out var task))
        {
            var link = BarcodeProxy.Text(context, "kind") switch
            {
                "Putaway" => "/Warehouse/PutawayTasks",
                "Pick" => "/Warehouse/PickTasks",
                "Pack" => "/Warehouse/PickTasks",
                "Count" => $"/Warehouse/CycleCounts/Sheet/{task}",
                _ => null
            };
            if (link is not null) row["taskUrl"] = link;
        }

        foreach (var id in new[] { "sessionId", "userId", "deviceId", "warehouseId" }) row.Remove(id);
        if (row["context"] is JsonObject bound) bound.Remove("refId");
        if (row["resolved"] is JsonObject resolved)
            foreach (var id in new[] { "locationId", "skuId", "itemId", "lotId", "packageId" }) resolved.Remove(id);
        if (row["override"] is JsonObject approved)
            foreach (var id in new[] { "supervisorUserId", "deviceId" }) approved.Remove(id);
        foreach (var attempt in (row["overrideAttempts"] as JsonArray ?? []).OfType<JsonObject>())
            foreach (var id in new[] { "scanId", "deviceId", "attemptedBy", "supervisorUserId" }) attempt.Remove(id);
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Scan event {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);
}
