using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.BarcodeSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-2 — Barkod Ayarları (BARCODESETTINGS) — pack §4.4, §8.14, §11: tenant shell MVC controller, route /Warehouse/BarcodeSettings.
// One record per company; the form writes the WHOLE setting with If-Match (a stale form is refused 409 — no silent overwrite). The read needs
// warehouse.barcode.settings.read, the write warehouse.barcode.settings.configure and [ValidateAntiForgeryToken].
[Authorize]
[Route("Warehouse/BarcodeSettings")]
public sealed class BarcodeSettingsController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/BarcodeSettings";
    private const string Base = BarcodeProxy.Base + "/settings";

    /// <summary>The setting's members with their ranges (pack §4.4; SCAN-BUNDLE §3.9) — the form's fields, in order.</summary>
    public static readonly IReadOnlyList<(string Name, int Min, int Max)> Fields =
    [
        ("silentDeviceHours", 1, 720), ("lowBatteryPercent", 1, 90), ("pinMaxAttempts", 1, 10), ("pinLockMinutes", 1, 1440), ("pinValidityDays", 1, 365),
        ("scanSessionMaxMinutes", 1, 480)
    ];

    /// <summary>MOD-0182 DL-3 (CCC-37 (a)) — at most this many "scan required" warehouses (the service refuses more with 400).</summary>
    public const int MaxScanRequiredWarehouses = 200;

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<BarcodeSettingsIndex> _localizer;
    private readonly ILogger<BarcodeSettingsController> _logger;

    public BarcodeSettingsController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<BarcodeSettingsIndex> localizer, ILogger<BarcodeSettingsController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.settings.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // The company's setting (defaults and version 0 while there is no record) with the ETag the save sends back.
    [HttpGet("data")]
    public async Task<IActionResult> Data(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.SettingsRead)) return Refuse(403, null, null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync(Base, ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject settings) return Refuse(503, null, reply.CorrelationId);
        return Content(new JsonObject { ["settings"] = settings.DeepClone(), ["etag"] = reply.ETag ?? $"W/\"{settings["version"]}\"" }.ToJsonString(), "application/json");
    }

    // MOD-0182 DL-3 (CCC-37 (a)) — the "scan required warehouses" picker: the company's active warehouses (LOCATION master).
    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.SettingsRead)) return Refuse(403, null, null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var result = await new LocationPickerSource(inventory).ActiveWarehousesAsync(ct);
        return Json(new { items = result.Items.Select(o => new { value = o.Value, text = o.Text }), available = result.Available });
    }

    // The whole setting, with If-Match (updateBarcodeSettings).
    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] BarcodeSettingsWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.SettingsConfigure)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)) return Refuse(400, "VALIDATION_ERROR", null);
        int?[] values = [model.SilentDeviceHours, model.LowBatteryPercent, model.PinMaxAttempts, model.PinLockMinutes, model.PinValidityDays, model.ScanSessionMaxMinutes];
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        var body = new Dictionary<string, object?> { ["idempotencyKey"] = key };
        for (var i = 0; i < Fields.Count; i++)
        {
            if (values[i] is not { } value || value < Fields[i].Min || value > Fields[i].Max) return Refuse(400, "VALIDATION_ERROR", null);
            body[Fields[i].Name] = value;
        }

        // DL-3: the list is optional (not sent keeps the stored list); sent, it is written whole — distinct uuids, at most 200.
        if (model.ScanRequiredWarehouseIds is { } scanRequired)
        {
            if (scanRequired.Count > MaxScanRequiredWarehouses) return Refuse(400, "VALIDATION_ERROR", null);
            var ids = new List<string>(scanRequired.Count);
            foreach (var raw in scanRequired)
            {
                if (!Guid.TryParseExact(raw?.Trim(), "D", out var id) || id == Guid.Empty) return Refuse(400, "VALIDATION_ERROR", null);
                var text = id.ToString("D");
                if (!ids.Contains(text, StringComparer.Ordinal)) ids.Add(text);
            }

            body["scanRequiredWarehouseIds"] = ids;
        }

        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, $"{Base}/update", body, key, model.IfMatch, ct);
        if (!reply.IsSuccess) return Failed("update", reply);
        var settings = BarcodeProxy.Node(reply) as JsonObject ?? new JsonObject();
        return Content(new JsonObject
        {
            ["success"] = true, ["settings"] = settings.DeepClone(), ["etag"] = reply.ETag ?? $"W/\"{settings["version"]}\"",
            ["message"] = _localizer["Barcode.Saved.Settings"].Value
        }.ToJsonString(), "application/json");
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Barcode settings {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);
}
