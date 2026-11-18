using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.WavePlanner;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0180 DL-4 — Dalga Planlayıcı (WAVEPLANNER; pack §8.15, §11 — a board, not a DataTable, Q-19): the eligible orders on one side, the Draft waves
// on the other. Drag-and-drop and the "Ekle" button / the keyboard all end in the SAME two writes here (add-orders / remove-orders — the service's
// addWaveOrders / removeWaveOrders, key warehouse.waves.update, If-Match = the wave's ETag). Same-origin proxy → Gateway 5000 /api/warehouse/waves;
// the browser never calls the service. Reads need warehouse.waves.read.
[Authorize]
[Route("Warehouse/WavePlanner")]
public sealed class WavePlannerController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/WavePlanner";
    private const string Base = WaveProxy.Base;

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<WavePlannerIndex> _localizer;
    private readonly ILogger<WavePlannerController> _logger;

    public WavePlannerController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<WavePlannerIndex> localizer, ILogger<WavePlannerController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.waves.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // The left list: the warehouse's eligible outbounds (+ the Allocating ones, eligible = false — drawn grey, never addable).
    [HttpGet("candidates")]
    public async Task<IActionResult> Candidates([FromQuery] string? warehouseId, [FromQuery] string? q, [FromQuery] string? shipTo, [FromQuery] int page, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var warehouse)) return Refuse(400, "VALIDATION_ERROR", null);
        var query = $"warehouseId={warehouse}&page={Math.Max(1, page)}&pageSize=100";
        if (Trimmed(q) is { } search) query += "&q=" + Uri.EscapeDataString(search);
        if (Trimmed(shipTo) is { } destination) query += "&shipTo=" + Uri.EscapeDataString(destination);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/candidates?{query}", ct);
        if (!reply.IsSuccess) return Failed("candidates", reply);
        var body = WaveProxy.Node(reply);
        return Json(new { items = WaveProxy.Items(body), total = body?["total"]?.GetValue<long>() ?? 0 });
    }

    // The right side: the warehouse's Draft waves (earliest cutoff first), each with its ETag for the next write.
    [HttpGet("waves")]
    public async Task<IActionResult> Waves([FromQuery] string? warehouseId, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(warehouseId, out var warehouse)) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}?warehouseId={warehouse}&status=Draft&page=1&pageSize=200", ct);
        if (!reply.IsSuccess) return Failed("waves", reply);
        var body = WaveProxy.Node(reply);
        var waves = WaveProxy.Items(body);
        foreach (var wave in waves) wave["etag"] = $"W/\"{wave["version"]}\"";
        return Json(new { items = waves, total = body?["total"]?.GetValue<long>() ?? waves.Count });
    }

    // A wave card's orders: the Planned memberships of the Draft wave.
    [HttpGet("orders/{id}")]
    public async Task<IActionResult> Orders(string id, CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId)) return Refuse(404, "WAVE_NOT_FOUND", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{waveId}/orders?state=Planned&page=1&pageSize=200", ct);
        if (!reply.IsSuccess) return Failed("orders", reply);
        var body = WaveProxy.Node(reply);
        return Json(new { items = WaveProxy.Items(body), total = body?["total"]?.GetValue<long>() ?? 0 });
    }

    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Read)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    // "Ekle" / Enter / a drop on a wave card — one write, whatever the gesture (AC-45).
    [HttpPost("add-orders/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AddOrders(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
        => OrdersAsync("add-orders", id, model, true, w => $"{Base}/{w}/orders", "Planner.Saved.Added", ct);

    // "Çıkar" / Delete on a card's order.
    [HttpPost("remove-orders/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveOrders(string id, [FromBody] WaveWriteRequest? model, CancellationToken ct)
        => OrdersAsync("remove-orders", id, model, false, w => $"{Base}/{w}/orders/remove", "Planner.Saved.Removed", ct);

    private async Task<IActionResult> OrdersAsync(string operation, string id, WaveWriteRequest? model, bool adding, Func<string, string> path, string savedKey,
        CancellationToken ct)
    {
        if (!_permissions.Has(WavePermissionKeys.Update)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var waveId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        if (WavesController.OrdersBody(model, key, adding) is not { } body) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = WaveProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, path(waveId), body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var result = WaveProxy.Node(reply);
        var wave = result?["wave"] as JsonObject;
        if (wave is not null) wave["etag"] = WaveProxy.ETag(reply, wave);
        return Json(new { success = true, wave, orders = result?["orders"] ?? new JsonArray(), message = _localizer[savedKey].Value });
    }

    private static string? Trimmed(string? value)
    {
        var text = value?.Trim();
        return string.IsNullOrEmpty(text) ? null : text.Length > 100 ? text[..100] : text;
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Wave planner {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId, reply.Error?.Details);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId, object? details = null) =>
        WaveProxy.Error(status, code, _localizer[WaveErrorMessages.KeyFor(code, status)].Value, correlationId, details);
}
