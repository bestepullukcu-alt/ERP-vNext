using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.ScanDevices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-2 — Okutma Cihazları (SCANDEVICES, Device Health) — pack §8.2, §8.14, §11: tenant shell MVC controller, route
// /Warehouse/ScanDevices. Same door as the scan monitor (Gateway 5000 /api/warehouse/barcode/devices…, the page's Accept-Language). Every write
// is [ValidateAntiForgeryToken] and checks its own warehouse.barcode.devices.* key before the Gateway. There is NO delete (G-0182-01): a device
// is blocked with a reason. A Web registration always asks for keyDelivery = Pairing: the device key never reaches the browser — the answer
// carries a one-time pairing code + QR instead, and such an answer is marked Cache-Control: no-store.
[Authorize]
[Route("Warehouse/ScanDevices")]
public sealed partial class ScanDevicesController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/ScanDevices";
    private const string Base = BarcodeProxy.Base + "/devices";

    /// <summary>The Web proxy's key delivery — always (pack §8.2, AC-36): the browser gets a pairing code, never the device key.</summary>
    public const string KeyDelivery = "Pairing";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<ScanDevicesIndex> _localizer;
    private readonly ILogger<ScanDevicesController> _logger;

    public ScanDevicesController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<ScanDevicesIndex> localizer, ILogger<ScanDevicesController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.devices.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // List adapter: repo server-mode wire → listScanDevices (status*, deviceType*, warehouseId?, q?).
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesRead)) return Refuse(403, null, null);
        if (WarehouseProxy.Paging(Request.Query) is not { } paging) return Refuse(400, "VALIDATION_ERROR", null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var reply = await gateway.GetAsync($"{Base}?page={paging.Page}&pageSize={paging.PageSize}{filters}", ct);
        if (!reply.IsSuccess) return Failed("list", reply);
        var page = BarcodeProxy.Node(reply);
        var rows = (page?["items"] as JsonArray ?? []).OfType<JsonObject>().Select(Row).ToList();
        var total = page?["total"]?.GetValue<long>() ?? rows.Count;
        return Json(new { data = new { items = rows, total, filteredTotal = total }, draw = paging.Draw, contractVersion = "v1" });
    }

    /// <summary>The list filters as the SCAN-BUNDLE query tail (<c>&amp;…</c>), or null when one is outside the contract.</summary>
    public static string? ListQuery(IQueryCollection source)
    {
        var query = string.Empty;
        foreach (var (name, allowed) in new[] { ("status", BarcodeProxy.DeviceStatuses), ("deviceType", BarcodeProxy.DeviceTypes) })
        {
            foreach (var value in source[name].SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
            {
                if (!allowed.Contains(value, StringComparer.Ordinal)) return null;
                query += $"&{name}={value}";
            }
        }

        var warehouse = WarehouseProxy.Single(source["warehouseId"]);
        if (warehouse is not null)
        {
            if (!WarehouseProxy.TryId(warehouse, out var id)) return null;
            query += "&warehouseId=" + id;
        }

        var search = WarehouseProxy.Single(source["q"]);
        if (search is not null)
        {
            if (search.Length > 80) return null;
            query += "&q=" + Uri.EscapeDataString(search);
        }

        return query;
    }

    // Server export (BL-452): every matching device as CSV — the same filters as the list, at most WarehouseCsv.MaxRows (413 beyond).
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesRead)) return Refuse(403, null, null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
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

        string W(string key) => _localizer[key].Value;
        string? T(JsonNode? node, string name) => BarcodeProxy.Text(node, name);
        var header = new[] { "ColDevice", "ColNumber", "ColType", "ColWarehouse", "ColLastSeen", "ColLastUser", "ColVersion", "ColBattery", "ColStatus", "ColHealth" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            T(r, "name"), T(r, "number"), W("Barcode.DeviceType." + T(r, "deviceType")), T(r, "warehouseCode"), T(r, "lastSeenAt"), T(r, "lastUserName"),
            T(r, "appVersion"), r["batteryPercent"]?.ToString(), W("Barcode.DeviceStatus." + T(r, "status")),
            string.Join(" | ", new[] { "silent", "lowBattery", "pinLock" }.Where(h => r["health"]?[h]?.GetValue<bool>() == true).Select(h => W("Barcode.Health." + h)))
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"scan-devices-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // The side panel and the edit form: the device with its last override attempts (pack §8.5 visibility) and its ETag.
    [HttpGet("device/{id}")]
    public async Task<IActionResult> Device(string id, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var deviceId)) return Refuse(404, "BARCODE_DEVICE_NOT_FOUND", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{deviceId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject device) return Refuse(503, null, reply.CorrelationId);
        return Content(new JsonObject { ["device"] = Row(device) }.ToJsonString(), "application/json");
    }

    // Form picker: the company's active warehouses (LOCATION master).
    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesRead)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    // ── writes (draft §4.1) ────────────────────────────────────────────────────────────────────────────────

    // Register (registerScanDevice): the device is born Pending; the answer carries the one-time pairing code + QR — never the key.
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] ScanDeviceWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesCreate)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || Name(model.Name) is not { } name
            || !BarcodeProxy.DeviceTypes.Contains(model.DeviceType ?? string.Empty, StringComparer.Ordinal)
            || !BarcodeProxy.Platforms.Contains(model.Platform ?? string.Empty, StringComparer.Ordinal)
            || model.InstallationId is null || !InstallationPattern().IsMatch(model.InstallationId.Trim())
            || !Optional(model.WarehouseId, out var warehouse) || !Note(model.Note, out var note))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?>
        {
            ["idempotencyKey"] = key, ["name"] = name, ["deviceType"] = model.DeviceType, ["platform"] = model.Platform,
            ["installationId"] = model.InstallationId.Trim(), ["keyDelivery"] = KeyDelivery
        };
        if (warehouse is not null) body["warehouseId"] = warehouse;
        if (note is not null) body["note"] = note;
        return await WriteAsync("create", Base, body, key, null, "Barcode.Saved.DeviceCreated", ct);
    }

    // Edit (updateScanDevice, If-Match): the whole editable set — name, warehouse, note; type / platform / installation never change.
    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [FromBody] ScanDeviceWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesUpdate)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var deviceId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)
            || Name(model.Name) is not { } name || !Optional(model.WarehouseId, out var warehouse) || !Note(model.Note, out var note)
            || model.DeviceType is not null || model.Platform is not null || model.InstallationId is not null)
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key, ["name"] = name };
        if (warehouse is not null) body["warehouseId"] = warehouse;
        if (note is not null) body["note"] = note;
        return await WriteAsync("update", $"{Base}/{deviceId}/update", body, key, model.IfMatch, "Barcode.Saved.DeviceUpdated", ct);
    }

    // Approve (Pending → Active) or re-activate (Blocked → Active, a reason of 10..500 — the service decides which; a re-activation answers
    // with a NEW one-time pairing code).
    [HttpPost("activate/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(string id, [FromBody] ScanDeviceWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesActivate)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var deviceId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key };
        if (!string.IsNullOrWhiteSpace(model.Reason))
        {
            if (BarcodeProxy.Reason(model.Reason) is not { } reason) return Refuse(400, "BARCODE_REASON_REQUIRED", null);
            body["reason"] = reason;
        }

        return await WriteAsync("activate", $"{Base}/{deviceId}/activate", body, key, model.IfMatch, "Barcode.Saved.DeviceActivated", ct);
    }

    // Block (Active → Blocked): the reason is required (pack §12, AC-36).
    [HttpPost("deactivate/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id, [FromBody] ScanDeviceWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.DevicesDeactivate)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var deviceId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        if (BarcodeProxy.Reason(model.Reason) is not { } reason) return Refuse(400, "BARCODE_REASON_REQUIRED", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        return await WriteAsync("deactivate", $"{Base}/{deviceId}/deactivate", new Dictionary<string, object?> { ["idempotencyKey"] = key, ["reason"] = reason },
            key, model.IfMatch, "Barcode.Saved.DeviceBlocked", ct);
    }

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────

    private static string? Name(string? raw)
    {
        var name = raw?.Trim();
        return name is { Length: >= 2 and <= 80 } ? name : null;
    }

    private static bool Optional(string? raw, out string? id)
    {
        id = null;
        if (string.IsNullOrWhiteSpace(raw)) return true;
        if (!WarehouseProxy.TryId(raw, out var parsed)) return false;
        id = parsed;
        return true;
    }

    private static bool Note(string? raw, out string? note)
    {
        note = string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();
        return note is null || note.Length <= 500;
    }

    /// <summary>
    /// The page's device row — the closed set of members the screen reads. The device KEY has no member here, and neither has an id the reader
    /// would see as a GUID (warehouse, last user, creator, blocker): the row carries their names.
    /// </summary>
    public static JsonObject Row(JsonObject d)
    {
        var row = new JsonObject();
        foreach (var name in new[] { "deviceId", "number", "name", "deviceType", "platform", "installationId", "warehouseCode", "status", "keySet", "pairingExpiresAt",
                     "pairedAt", "lastSeenAt", "lastUserName", "appVersion", "batteryPercent", "batteryReportedAt", "blockedReason", "blockedAt", "note", "health",
                     "createdByName", "createdAt", "updatedAt", "version" })
            if (d[name] is { } value) row[name] = value.DeepClone();
        if (d["warehouseId"] is { } warehouse) row["warehouseId"] = warehouse.DeepClone(); // the edit form's selected option (never drawn as text)
        if (d["overrideAttempts"] is JsonArray attempts)
        {
            row["overrideAttempts"] = new JsonArray(attempts.OfType<JsonObject>().Select(a =>
            {
                var attempt = new JsonObject();
                foreach (var name in new[] { "attemptedByName", "supervisorName", "result", "lockedUntil", "at" })
                    if (a[name] is { } value) attempt[name] = value.DeepClone();
                return (JsonNode)attempt;
            }).ToArray());
        }

        if (row["version"] is { } version) row["etag"] = $"W/\"{version}\"";
        return row;
    }

    private async Task<IActionResult> WriteAsync(string operation, string path, object body, string key, string? ifMatch, string savedKey, CancellationToken ct)
    {
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, path, body, key, ifMatch, ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var result = BarcodeProxy.Node(reply) as JsonObject ?? new JsonObject();
        var answer = new JsonObject { ["success"] = true, ["message"] = _localizer[savedKey].Value };
        if (result["device"] is JsonObject device) answer["device"] = Row(device);
        // the one-time pairing code + its QR (pack §8.2): shown once in the open panel; the device key is NOT a member of this answer
        if (result["pairing"] is JsonObject pairing)
        {
            answer["pairing"] = new JsonObject
            {
                ["code"] = pairing["code"]?.DeepClone(), ["qrPng"] = pairing["qrPng"]?.DeepClone(), ["expiresAt"] = pairing["expiresAt"]?.DeepClone()
            };
            Response.Headers.CacheControl = "no-store";
        }

        if (BarcodeProxy.Text(result, "pairingCodeNotice") is not null) answer["pairingNotice"] = _localizer["Barcode.Pairing.NotReplayed"].Value;
        return Content(answer.ToJsonString(), "application/json");
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Scan device {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);

    [GeneratedRegex(@"^[A-Za-z0-9._:-]{8,100}$")]
    private static partial Regex InstallationPattern();
}
