using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.WaveExceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0180 DL-4 — Dalga İstisna Kuyruğu (WAVEEXCEPTIONS; pack §8.10, §8.15, §11): the exceptions the reconcile round found, and the three actions a
// shift supervisor takes on them (remove the order / move it to the next wave / ignore — each with a reason of 10–500). An exception is never
// created here and stock is never corrected here (the row links to MOD-0178's task instead). Same-origin proxy → Gateway 5000
// /api/warehouse/waves/exceptions; reads need warehouse.waves.exceptions.read, the action warehouse.waves.exceptions.resolve.
[Authorize]
[Route("Warehouse/WaveExceptions")]
public sealed class WaveExceptionsController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/WaveExceptions";
    private const string Base = WaveProxy.Base + "/exceptions";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<WaveExceptionsIndex> _localizer;
    private readonly ILogger<WaveExceptionsController> _logger;

    public WaveExceptionsController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<WaveExceptionsIndex> localizer, ILogger<WaveExceptionsController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.waves.exceptions.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // List adapter: repo server-mode wire → listWaveExceptions (warehouseId required: without one the queue is an empty page that says so).
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsRead)) return Refuse(403, null, null);
        if (WarehouseProxy.Paging(Request.Query) is not { } paging) return Refuse(400, "VALIDATION_ERROR", null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        if (filters.Length == 0)
            return Json(new { data = new { items = Array.Empty<object>(), total = 0, filteredTotal = 0 }, draw = paging.Draw, warehouseRequired = true, contractVersion = WaveProxy.ContractVersion });
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var reply = await gateway.GetAsync($"{Base}?page={paging.Page}&pageSize={paging.PageSize}{filters}", ct);
        if (!reply.IsSuccess) return Failed("list", reply);
        var page = WaveProxy.Node(reply);
        var rows = WaveProxy.Items(page);
        var people = await WaveProxy.PeopleAsync(gateway, rows.Select(r => WaveProxy.Text(r["resolution"], "by")), ct);
        foreach (var row in rows) Decorate(row, people);
        var total = page?["total"]?.GetValue<long>() ?? rows.Count;
        return Json(new { data = new { items = rows, total, filteredTotal = total }, draw = paging.Draw, warehouseRequired = false, contractVersion = WaveProxy.ContractVersion });
    }

    // Server export (BL-452; owner decision 2026-11-18): every matching exception as CSV - the same filters as the queue, read from
    // listWaveExceptions in pages of 200, at most WarehouseCsv.MaxRows (413 beyond). Without a warehouse the queue is empty, and so is the file
    // (its header only). The read key of the page is the key of the file; no new service endpoint, no new permission.
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsRead)) return Refuse(403, null, null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);

        var rows = new List<JsonObject>();
        if (filters.Length > 0)
        {
            var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
            if (gateway is null) return Refuse(401, null, null);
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

            var people = await WaveProxy.PeopleAsync(gateway, rows.Select(r => WaveProxy.Text(r["resolution"], "by")), ct);
            foreach (var row in rows) Decorate(row, people);
        }

        string W(string key) => _localizer[key].Value;
        var header = new[] { "ColWave", "ColOrder", "ColLine", "ColKind", "ColDetected", "ColStatus", "ColResolvedBy" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            WaveProxy.Text(r, "waveNumber"), WaveProxy.Text(r, "outboundNumber"), r["lineSeq"]?.ToString(), W("WaveException.Kind." + WaveProxy.Text(r, "kind")),
            WaveProxy.Text(r, "detectedAt"), W("WaveException.Status." + WaveProxy.Text(r, "status")), Resolver(r["resolution"] as JsonObject, W)
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"wave-exceptions-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    private const int ExportPageSize = 200;

    /// <summary>Who closed the exception, as the queue's column says it: nobody yet = empty; the reconcile round = "Sistem"; a person = the name.</summary>
    private static string? Resolver(JsonObject? resolution, Func<string, string> word)
    {
        if (resolution is null) return null;
        if (WaveProxy.Text(resolution, "action") == "SystemCleared" || WaveProxy.Text(resolution, "by") is null) return word("ActorSystem");
        return WaveProxy.Text(resolution, "byName") ?? word("NameUnknown");
    }

    /// <summary>The queue filters as the query tail (<c>&amp;…</c>); empty without a warehouse; null when a value is outside the contract.</summary>
    public static string? ListQuery(IQueryCollection source)
    {
        var warehouse = WarehouseProxy.Single(source["warehouseId"]);
        if (warehouse is null) return string.Empty;
        if (!WarehouseProxy.TryId(warehouse, out var warehouseId)) return null;
        var query = new List<string> { "warehouseId=" + warehouseId };
        foreach (var status in source["status"].Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            if (!WaveProxy.ExceptionStatuses.Contains(status!, StringComparer.Ordinal)) return null;
            query.Add("status=" + status);
        }

        foreach (var kind in source["kind"].Where(s => !string.IsNullOrWhiteSpace(s)))
        {
            if (!WaveProxy.ExceptionKinds.Contains(kind!, StringComparer.Ordinal)) return null;
            query.Add("kind=" + kind);
        }

        var wave = WarehouseProxy.Single(source["waveId"]);
        if (wave is not null)
        {
            if (!WarehouseProxy.TryId(wave, out var waveId)) return null;
            query.Add("waveId=" + waveId);
        }

        return "&" + string.Join('&', query);
    }

    // QuickView / the action form: the exception (+ its ETag) with the resolver's name and the actions its kind allows.
    [HttpGet("exception/{id}")]
    public async Task<IActionResult> Detail(string id, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var exceptionId)) return Refuse(404, "WAVE_EXCEPTION_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{exceptionId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (WaveProxy.Node(reply) is not JsonObject exception) return Refuse(503, null, reply.CorrelationId);
        Decorate(exception, await WaveProxy.PeopleAsync(gateway, [WaveProxy.Text(exception["resolution"], "by")], ct));
        return Json(new { exception, etag = WaveProxy.ETag(reply, exception), contractVersion = WaveProxy.ContractVersion });
    }

    // "Sonraki dalgaya taşı" — the targets: the warehouse's Draft waves, earliest cutoff first (D-13: the first one is the default). The read is the
    // service's listWaves (warehouse.waves.read); a resolver without that key gets no list and says so (the service then picks the default target).
    [HttpGet("targets")]
    public async Task<IActionResult> Targets([FromQuery] string? warehouseId, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsResolve)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var warehouse)) return Refuse(400, "VALIDATION_ERROR", null);
        if (!_permissions.Has(WavePermissionKeys.Read)) return Json(new { items = Array.Empty<object>(), available = false });
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{WaveProxy.Base}?warehouseId={warehouse}&status=Draft&page=1&pageSize=200", ct);
        if (!reply.IsSuccess) return Json(new { items = Array.Empty<object>(), available = false });
        return Json(new
        {
            items = WaveProxy.Items(WaveProxy.Node(reply)).Select(w => new
            {
                value = WaveProxy.Text(w, "waveId"), text = WaveProxy.Text(w, "number"), cutoffLocal = WaveProxy.Text(w, "cutoffLocal"), cutoffAtUtc = WaveProxy.Text(w, "cutoffAtUtc")
            }),
            available = true
        });
    }

    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsRead)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    // The one write of the screen: remove the order / move it to the next wave (+ an optional target) / ignore — a reason every time (pack §8.10).
    [HttpPost("resolve/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resolve(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.ExceptionsResolve)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var exceptionId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)
            || !WaveProxy.ExceptionActions.Contains(model.Action ?? string.Empty, StringComparer.Ordinal))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key, ["action"] = model.Action };
        if (!string.IsNullOrWhiteSpace(model.TargetWaveId))
        {
            if (model.Action != "MoveToNextWave" || !WarehouseProxy.TryId(model.TargetWaveId, out var target)) return Refuse(400, "VALIDATION_ERROR", null);
            body["targetWaveId"] = target;
        }

        if (!string.IsNullOrWhiteSpace(model.Reason)) body["reason"] = model.Reason.Trim(); // the service owns WAVE_REASON_REQUIRED (10–500)
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, $"{Base}/{exceptionId}/resolve", body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed("resolve", reply);
        var result = WaveProxy.Node(reply);
        var exception = result?["exception"];
        return Json(new
        {
            success = true, id = WaveProxy.Text(exception, "exceptionId"), status = WaveProxy.Text(exception, "status"), etag = WaveProxy.ETag(reply, exception),
            targetWaveNumber = WaveProxy.Text(result?["targetWave"], "number"), message = _localizer["WaveException.Saved." + model.Action].Value
        });
    }

    private static void Decorate(JsonObject row, IReadOnlyDictionary<string, string> people)
    {
        if (row["resolution"] is JsonObject resolution) WaveProxy.Name(resolution, people, "by");
        var open = WaveProxy.Text(row, "status") == "Open";
        var kind = WaveProxy.Text(row, "kind") ?? string.Empty;
        row["allowedActions"] = new JsonArray((open ? WaveProxy.AllowedActions.GetValueOrDefault(kind) ?? [] : [])
            .Where(a => a == "Ignore" || WaveProxy.Text(row, "outboundId") is not null).Select(a => (JsonNode?)JsonValue.Create(a)).ToArray());
        row["etag"] = $"W/\"{row["version"]}\"";
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Wave exception {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId, reply.Error?.Details);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId, object? details = null) =>
        WaveProxy.Error(status, code, _localizer[WaveErrorMessages.KeyFor(code, status)].Value, correlationId, details);
}
