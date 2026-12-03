using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.LabelTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-4 — Etiket Şablonları (LABELTEMPLATES) — pack §8.9, §11, §14: tenant shell MVC controller, route /Warehouse/LabelTemplates.
// Same door as the other barcode screens (Gateway 5000 /api/warehouse/barcode/label-templates…, the page's Accept-Language). Every write is
// [ValidateAntiForgeryToken] and checks its own warehouse.barcode.label-templates.* key before the Gateway. There is NO delete (pack §8.9): a
// template is deactivated, and a deactivated template is no longer the default of its kind.
[Authorize]
[Route("Warehouse/LabelTemplates")]
public sealed class LabelTemplatesController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/LabelTemplates";
    private const string Base = BarcodeProxy.Base + "/label-templates";

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<LabelTemplatesIndex> _localizer;
    private readonly ILogger<LabelTemplatesController> _logger;

    public LabelTemplatesController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<LabelTemplatesIndex> localizer, ILogger<LabelTemplatesController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.label-templates.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // List adapter: repo server-mode wire → listLabelTemplates (labelType*, status*, q?).
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelTemplatesRead)) return Refuse(403, null, null);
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
        foreach (var (name, allowed) in new[] { ("labelType", BarcodeProxy.LabelTypes), ("status", BarcodeProxy.TemplateStatuses) })
        {
            foreach (var value in source[name].SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
            {
                if (!allowed.Contains(value, StringComparer.Ordinal)) return null;
                query += $"&{name}={value}";
            }
        }

        var search = WarehouseProxy.Single(source["q"]);
        if (search is not null)
        {
            if (search.Length > 80) return null;
            query += "&q=" + Uri.EscapeDataString(search);
        }

        return query;
    }

    // Server export (BL-452): every matching template as CSV — the same filters as the list, at most WarehouseCsv.MaxRows (413 beyond).
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelTemplatesRead)) return Refuse(403, null, null);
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
        var header = new[] { "ColName", "ColType", "ColSize", "ColFields", "ColDefault", "ColStatus", "ColUpdated" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            T(r, "name"), W("Label.Type." + T(r, "labelType")), W("Label.Size." + T(r, "size")),
            string.Join(" | ", (r["humanReadableFields"] as JsonArray ?? []).Select(f => W("Label.Field." + f?.GetValue<string>()))),
            r["isDefault"]?.GetValue<bool>() == true ? W("DefaultYes") : string.Empty, W("Label.Status." + T(r, "status")),
            T(r, "updatedAt") ?? T(r, "createdAt")
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"label-templates-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // The side panel and the edit form: the template with its ETag.
    [HttpGet("template/{id}")]
    public async Task<IActionResult> Template(string id, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelTemplatesRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var templateId)) return Refuse(404, "LABEL_TEMPLATE_NOT_FOUND", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Base}/{templateId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject template) return Refuse(503, null, reply.CorrelationId);
        return Content(new JsonObject { ["template"] = Row(template) }.ToJsonString(), "application/json");
    }

    // ── writes (draft §4.4) ────────────────────────────────────────────────────────────────────────────────

    // Create (createLabelTemplate): the kind is chosen once; its fields come from the kind's list (pack §8.9).
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] LabelTemplateWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelTemplatesCreate)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !BarcodeProxy.LabelTypes.Contains(model.LabelType ?? string.Empty, StringComparer.Ordinal)
            || Shape(model, model.LabelType!) is not { } body)
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        body["labelType"] = model.LabelType;
        return await WriteAsync("create", Base, body, key, null, "Label.Saved.TemplateCreated", ct);
    }

    // Edit (updateLabelTemplate, If-Match): name, size, fields, default, note; the kind never changes. The proxy reads the kind from the
    // stored template so the fields are checked against the right list.
    [HttpPost("edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, [FromBody] LabelTemplateWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelTemplatesUpdate)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var templateId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch)
            || model.LabelType is not null)
            return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var current = await gateway.GetAsync($"{Base}/{templateId}", ct);
        if (!current.IsSuccess) return Failed("update", current);
        if (BarcodeProxy.Text(BarcodeProxy.Node(current), "labelType") is not { } labelType || Shape(model, labelType) is not { } body)
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        return await WriteAsync("update", $"{Base}/{templateId}/update", body, key, model.IfMatch, "Label.Saved.TemplateUpdated", ct);
    }

    [HttpPost("activate/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(string id, [FromBody] LabelTemplateWriteRequest? model, CancellationToken ct)
        => TransitionAsync(id, model, "activate", BarcodePermissionKeys.LabelTemplatesActivate, "Label.Saved.TemplateActivated", ct);

    [HttpPost("deactivate/{id}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(string id, [FromBody] LabelTemplateWriteRequest? model, CancellationToken ct)
        => TransitionAsync(id, model, "deactivate", BarcodePermissionKeys.LabelTemplatesDeactivate, "Label.Saved.TemplateDeactivated", ct);

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<IActionResult> TransitionAsync(string id, LabelTemplateWriteRequest? model, string verb, string permission, string savedKey, CancellationToken ct)
    {
        if (!_permissions.Has(permission)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var templateId) || model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || !WarehouseProxy.IsETag(model.IfMatch))
            return Refuse(400, "VALIDATION_ERROR", null);
        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        return await WriteAsync(verb, $"{Base}/{templateId}/{verb}", new Dictionary<string, object?> { ["idempotencyKey"] = key }, key, model.IfMatch, savedKey, ct);
    }

    /// <summary>The editable members after the proxy's checks (name 2..80, a size, 1..8 distinct fields of the kind, note ≤ 500), or null.</summary>
    public static Dictionary<string, object?>? Shape(LabelTemplateWriteRequest model, string labelType)
    {
        var name = model.Name?.Trim();
        if (name is not { Length: >= 2 and <= 80 }) return null;
        if (!BarcodeProxy.LabelSizes.Contains(model.Size ?? string.Empty, StringComparer.Ordinal)) return null;
        var fields = model.HumanReadableFields ?? [];
        var allowed = BarcodeProxy.LabelFields.GetValueOrDefault(labelType) ?? [];
        if (fields.Count is < 1 or > 8 || fields.Distinct(StringComparer.Ordinal).Count() != fields.Count || fields.Any(f => !allowed.Contains(f, StringComparer.Ordinal)))
            return null;
        var note = string.IsNullOrWhiteSpace(model.Note) ? null : model.Note.Trim();
        if (note is { Length: > 500 }) return null;
        var body = new Dictionary<string, object?> { ["name"] = name, ["size"] = model.Size, ["humanReadableFields"] = fields.ToArray() };
        if (model.IsDefault is { } isDefault) body["isDefault"] = isDefault;
        if (note is not null) body["note"] = note;
        return body;
    }

    /// <summary>The page's template row — the closed set of members the screen reads (no user id is drawn: the row carries names).</summary>
    public static JsonObject Row(JsonObject t)
    {
        var row = new JsonObject();
        foreach (var name in new[] { "templateId", "name", "labelType", "size", "humanReadableFields", "isDefault", "status", "note", "createdByName", "createdAt",
                     "updatedAt", "version" })
            if (t[name] is { } value) row[name] = value.DeepClone();
        if (row["version"] is { } version) row["etag"] = $"W/\"{version}\"";
        return row;
    }

    private async Task<IActionResult> WriteAsync(string operation, string path, object body, string key, string? ifMatch, string savedKey, CancellationToken ct)
    {
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, path, body, key, ifMatch, ct);
        if (!reply.IsSuccess) return Failed(operation, reply);
        var answer = new JsonObject { ["success"] = true, ["message"] = _localizer[savedKey].Value };
        if (BarcodeProxy.Node(reply) is JsonObject template) answer["template"] = Row(template);
        return Content(answer.ToJsonString(), "application/json");
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Label template {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        return Refuse(reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);
}
