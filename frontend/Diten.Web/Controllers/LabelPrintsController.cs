using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Views.Warehouse.LabelPrints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers;

// MOD-0182 DL-4 — Etiket Basımları (LABELPRINTS) — pack §8.9, §8.10, §11, §14: tenant shell MVC controller, route /Warehouse/LabelPrints.
// Same door as the other barcode screens (Gateway 5000 /api/warehouse/barcode/label-…, the page's Accept-Language). The preview and the print
// are [ValidateAntiForgeryToken] and need warehouse.barcode.label-prints.create; the job list, the job and its PDF need label-prints.read.
// The server never reaches a printer (Q-5 = A): the PDF passes through to the browser untouched (its bytes, type and X-Content-SHA256) and
// the browser prints it. A print job is insert-only: there is no edit, no delete — a reprint is a new job that names the earlier one.
[Authorize]
[Route("Warehouse/LabelPrints")]
public sealed class LabelPrintsController : Controller
{
    private const string ViewRoot = "~/Views/Warehouse/LabelPrints";
    private const string Prints = BarcodeProxy.Base + "/label-prints";
    private const string Previews = BarcodeProxy.Base + "/label-previews";
    private const string Templates = BarcodeProxy.Base + "/label-templates";

    /// <summary>The LABEL_SOURCE_INVALID reasons (SCAN-BUNDLE §4.4) the page words one by one; another reason falls back to the code's text.</summary>
    public static readonly IReadOnlyList<string> SourceReasons =
    [
        "TypeNotInThisSlice", "TemplateNotFound", "TemplateInactive", "TemplateTypeMismatch", "LocationNotFound", "NotALabelableBin", "NoBinsBelow",
        "TooManyLabels", "NotCode128", "ReprintOfNotFound", "ReprintOfOtherType"
    ];

    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IPermissionSnapshot _permissions;
    private readonly IStringLocalizer<LabelPrintsIndex> _localizer;
    private readonly ILogger<LabelPrintsController> _logger;

    public LabelPrintsController(HttpClient httpClient, IConfiguration configuration, IPermissionSnapshot permissions,
        IStringLocalizer<LabelPrintsIndex> localizer, ILogger<LabelPrintsController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _permissions = permissions;
        _localizer = localizer;
        _logger = logger;
    }

    // UAS-001: the view draws _AccessDenied (and nothing else) without warehouse.barcode.label-prints.read — no redirect.
    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    // List adapter: repo server-mode wire → listLabelPrintJobs (labelType*, reprint?, q?).
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsRead)) return Refuse(403, null, null);
        if (WarehouseProxy.Paging(Request.Query) is not { } paging) return Refuse(400, "VALIDATION_ERROR", null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var reply = await gateway.GetAsync($"{Prints}?page={paging.Page}&pageSize={paging.PageSize}{filters}", ct);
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
        foreach (var value in source["labelType"].SelectMany(v => (v ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)))
        {
            if (!BarcodeProxy.LabelTypes.Contains(value, StringComparer.Ordinal)) return null;
            query += "&labelType=" + value;
        }

        var reprint = WarehouseProxy.Single(source["reprint"]);
        if (reprint is not null)
        {
            if (reprint is not ("true" or "false")) return null;
            query += "&reprint=" + reprint;
        }

        var search = WarehouseProxy.Single(source["q"]);
        if (search is not null)
        {
            if (search.Length > 80) return null;
            query += "&q=" + Uri.EscapeDataString(search);
        }

        return query;
    }

    // Server export (BL-452): every matching job as CSV — the same filters as the list, at most WarehouseCsv.MaxRows (413 beyond).
    [HttpGet("export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsRead)) return Refuse(403, null, null);
        if (ListQuery(Request.Query) is not { } filters) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);

        var rows = new List<JsonObject>();
        for (var page = 1; ; page++)
        {
            var reply = await gateway.GetAsync($"{Prints}?page={page}&pageSize=200{filters}", ct);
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
        var header = new[] { "ColNumber", "ColType", "ColTemplate", "ColSources", "ColLabels", "ColReprint", "ColCreatedBy", "ColCreatedAt" }.Select(W);
        var lines = rows.Select(r => new[]
        {
            T(r, "number"), W("Label.Type." + T(r, "labelType")), T(r, "templateName"),
            string.Join(" | ", (r["sources"] as JsonArray ?? []).Select(s => T(s, "locationCode"))), r["labelCount"]?.ToString(),
            r["isReprint"]?.GetValue<bool>() == true ? $"{T(r, "reprintOfNumber")} · {W("Label.ReprintReason." + T(r, "reprintReasonCode"))}" : string.Empty,
            T(r, "createdByName"), T(r, "createdAt")
        });
        return File(WarehouseCsv.Write(header, lines), "text/csv; charset=utf-8", $"label-prints-{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // The side panel: the job.
    [HttpGet("job/{id}")]
    public async Task<IActionResult> Job(string id, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var jobId)) return Refuse(404, "LABEL_PRINT_NOT_FOUND", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Prints}/{jobId}", ct);
        if (!reply.IsSuccess) return Failed("get", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject job) return Refuse(503, null, reply.CorrelationId);
        return Content(new JsonObject { ["job"] = Row(job) }.ToJsonString(), "application/json");
    }

    // The PDF (getLabelPrintJobFile): the stored bytes, untouched, with their hash — opened in the browser, which prints it.
    [HttpGet("file/{id}")]
    public async Task<IActionResult> Download(string id, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsRead)) return Refuse(403, null, null);
        if (!WarehouseProxy.TryId(id, out var jobId)) return Refuse(404, "LABEL_PRINT_NOT_FOUND", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var file = await gateway.GetFileAsync($"{Prints}/{jobId}/file", ct);
        if (file.Refusal is { } refusal) return Failed("file", refusal);
        if (file.Sha256 is { } sha) Response.Headers["X-Content-SHA256"] = sha;
        Response.Headers.CacheControl = "no-store";
        // WP-0182-DL4-FIX-01 (KK-12 (2)): the browser takes the bytes as the declared PDF, never sniffs them as something else
        Response.Headers.XContentTypeOptions = "nosniff";
        // inline: the browser's own viewer opens it and prints it (no file name → no forced download)
        return File(file.Content!, "application/pdf");
    }

    // Form picker: the ACTIVE templates of a kind (listLabelTemplates) — the default first.
    [HttpGet("templates")]
    public async Task<IActionResult> TemplateOptions([FromQuery] string? labelType, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsCreate)) return Refuse(403, null, null);
        if (!BarcodeProxy.PrintableLabelTypes.Contains(labelType ?? string.Empty, StringComparer.Ordinal)) return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.GetAsync($"{Templates}?page=1&pageSize=200&labelType={labelType}&status=Active", ct);
        if (!reply.IsSuccess) return Json(new { items = Array.Empty<object>(), available = false });
        var items = (BarcodeProxy.Node(reply)?["items"] as JsonArray ?? []).OfType<JsonObject>()
            .OrderByDescending(t => t["isDefault"]?.GetValue<bool>() == true).ThenBy(t => BarcodeProxy.Text(t, "name"), StringComparer.CurrentCultureIgnoreCase)
            .Select(t => new
            {
                value = BarcodeProxy.Text(t, "templateId"), text = BarcodeProxy.Text(t, "name"), size = BarcodeProxy.Text(t, "size"),
                isDefault = t["isDefault"]?.GetValue<bool>() == true
            });
        return Json(new { items, available = true });
    }

    // Form picker: the company's ACTIVE locations (LOCATION master search) — a shelf for "Single", a warehouse / zone / storage location for "Below".
    [HttpGet("locations")]
    public async Task<IActionResult> Locations([FromQuery] string? q, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsCreate)) return Refuse(403, null, null);
        var term = q?.Trim();
        if (term is { Length: > 80 }) return Refuse(400, "VALIDATION_ERROR", null);
        var inventory = InventoryProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (inventory is null) return Refuse(401, null, null);
        var path = "/api/locations/search?page=1&pageSize=50&status=Active&type=Warehouse&type=StorageLocation&type=Zone&type=Bin"
                   + (string.IsNullOrEmpty(term) ? string.Empty : "&search=" + Uri.EscapeDataString(term));
        var reply = await inventory.GetAsync(path, ct);
        if (!reply.IsSuccess) return Json(new { items = Array.Empty<object>(), available = false });
        JsonNode? body;
        try { body = JsonNode.Parse(reply.Body); } catch (System.Text.Json.JsonException) { body = null; }
        var items = (body?["items"] as JsonArray ?? []).OfType<JsonObject>()
            .Where(l => BarcodeProxy.Text(l, "locationId") is not null)
            .Select(l =>
            {
                var code = BarcodeProxy.Text(l, "code") ?? string.Empty;
                var name = BarcodeProxy.Text(l, "name");
                var type = BarcodeProxy.Text(l, "type") ?? string.Empty;
                return new
                {
                    value = BarcodeProxy.Text(l, "locationId"),
                    text = string.IsNullOrWhiteSpace(name) || string.Equals(name, code, StringComparison.OrdinalIgnoreCase) ? code : $"{code} · {name}",
                    type
                };
            });
        return Json(new { items, available = true });
    }

    // ── writes (draft §4.4) ────────────────────────────────────────────────────────────────────────────────

    // Preview (previewLabel): writes nothing — the first label's PNG (base64) and its lines in the label's language, and the label count.
    [HttpPost("preview")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Preview([FromBody] LabelPrintWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsCreate)) return Refuse(403, null, null);
        if (model is null || Shape(model) is not { } body || model.ReprintOfJobId is not null || model.ReprintReasonCode is not null || model.ReprintNote is not null)
            return Refuse(400, "VALIDATION_ERROR", null);
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, Previews, body, null, null, ct);
        if (!reply.IsSuccess) return Failed("preview", reply);
        if (BarcodeProxy.Node(reply) is not JsonObject preview) return Refuse(503, null, reply.CorrelationId);
        var answer = new JsonObject();
        foreach (var name in new[] { "labelType", "templateId", "templateVersion", "size", "labelCount", "barcodeContent", "imagePng", "fields", "language", "pdfLanguage" })
            if (preview[name] is { } value) answer[name] = value.DeepClone();
        return Content(answer.ToJsonString(), "application/json");
    }

    // Print (createLabelPrintJob): the job + its PDF are stored by the service; the answer is the job (the page then opens its PDF).
    // A reprint names the earlier job and a reason (Other needs a note of 10..500).
    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] LabelPrintWriteRequest? model, CancellationToken ct)
    {
        if (!_permissions.Has(BarcodePermissionKeys.LabelPrintsCreate)) return Refuse(403, null, null);
        if (model is null || !WarehouseProxy.IsKey(model.IdempotencyKey) || Shape(model) is not { } body) return Refuse(400, "VALIDATION_ERROR", null);
        var reprint = model.ReprintOfJobId is not null || model.ReprintReasonCode is not null || model.ReprintNote is not null;
        if (reprint)
        {
            if (!WarehouseProxy.TryId(model.ReprintOfJobId, out var earlier)) return Refuse(400, "VALIDATION_ERROR", null);
            // no reason → the service's own 422 LABEL_REPRINT_REASON_REQUIRED (AC-50); a reason off the list → 400 here
            if (model.ReprintReasonCode is not null && !BarcodeProxy.ReprintReasons.Contains(model.ReprintReasonCode, StringComparer.Ordinal))
                return Refuse(400, "VALIDATION_ERROR", null);
            var note = string.IsNullOrWhiteSpace(model.ReprintNote) ? null : model.ReprintNote.Trim();
            if (note is { Length: > 500 } || (model.ReprintReasonCode == "Other" && note is not { Length: >= 10 })) return Refuse(400, "LABEL_REPRINT_REASON_REQUIRED", null);
            body["isReprint"] = true;
            body["reprintOfJobId"] = earlier;
            if (model.ReprintReasonCode is not null) body["reprintReasonCode"] = model.ReprintReasonCode;
            if (note is not null) body["reprintNote"] = note;
        }

        var key = Guid.Parse(model.IdempotencyKey!).ToString("D");
        body["idempotencyKey"] = key;
        var gateway = BarcodeProxy.Gateway(_httpClient, _gatewayUrl, Request, User);
        if (gateway is null) return Refuse(401, null, null);
        var reply = await gateway.SendAsync(HttpMethod.Post, Prints, body, key, null, ct);
        if (!reply.IsSuccess) return Failed("create", reply);
        var answer = new JsonObject { ["success"] = true, ["message"] = _localizer[reprint ? "Label.Saved.Reprinted" : "Label.Saved.Printed"].Value };
        if (BarcodeProxy.Node(reply) is JsonObject job) answer["job"] = Row(job);
        return Content(answer.ToJsonString(), "application/json");
    }

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>The members the preview and the print share after the proxy's checks (kind, template, 1..500 sources, 1..20 copies, language), or null.</summary>
    public static Dictionary<string, object?>? Shape(LabelPrintWriteRequest model)
    {
        if (!BarcodeProxy.LabelTypes.Contains(model.LabelType ?? string.Empty, StringComparer.Ordinal)) return null;
        if (!WarehouseProxy.TryId(model.TemplateId, out var template)) return null;
        var sources = model.Sources ?? [];
        if (sources.Count is < 1 or > 500) return null;
        var list = new List<Dictionary<string, object?>>();
        foreach (var source in sources)
        {
            if (source is null || !WarehouseProxy.TryId(source.LocationId, out var location)) return null;
            if (source.Scope is not null && !BarcodeProxy.SourceScopes.Contains(source.Scope, StringComparer.Ordinal)) return null;
            var row = new Dictionary<string, object?> { ["locationId"] = location };
            if (source.Scope is not null) row["scope"] = source.Scope;
            list.Add(row);
        }

        if (model.Copies is { } copies && copies is < 1 or > 20) return null;
        if (model.Language is not null && !BarcodeProxy.LabelLanguages.Contains(model.Language, StringComparer.Ordinal)) return null;
        var body = new Dictionary<string, object?> { ["labelType"] = model.LabelType, ["templateId"] = template, ["sources"] = list };
        if (model.Copies is { } c) body["copies"] = c;
        if (model.Language is not null) body["language"] = model.Language;
        return body;
    }

    /// <summary>The page's job row — the closed set of members the screen reads (the creator by name; no user id is drawn).</summary>
    public static JsonObject Row(JsonObject j)
    {
        var row = new JsonObject();
        foreach (var name in new[] { "jobId", "number", "labelType", "templateId", "templateVersion", "templateName", "size", "sources", "copies", "labelCount",
                     "language", "pdfLanguage", "isReprint", "reprintOfJobId", "reprintOfNumber", "reprintReasonCode", "reprintNote", "fileSha256", "fileSize", "createdByName",
                     "createdAt" })
            if (j[name] is { } value) row[name] = value.DeepClone();
        return row;
    }

    private IActionResult Failed(string operation, GatewayReply reply)
    {
        _logger.LogWarning("Label print {Operation} refused with {Status} {Code} (correlation {CorrelationId}).",
            operation, reply.StatusCode, reply.Error?.Code, reply.Error?.CorrelationId ?? reply.CorrelationId);
        var code = reply.Error?.Code;
        var correlation = reply.Error?.CorrelationId ?? reply.CorrelationId;
        // LABEL_SOURCE_INVALID carries details.reason (and details.id): the reader gets that reason's sentence, not the code's
        if (code == "LABEL_SOURCE_INVALID" && SourceReason(reply) is { } reason)
            return BarcodeProxy.Error(reply.StatusCode, code, _localizer["Label.SourceReason." + reason].Value, correlation, new { reason });
        return Refuse(reply.StatusCode, code, correlation);
    }

    private static string? SourceReason(GatewayReply reply)
    {
        var reason = BarcodeProxy.Text(BarcodeProxy.Node(reply)?["error"]?["details"], "reason");
        return reason is not null && SourceReasons.Contains(reason, StringComparer.Ordinal) ? reason : null;
    }

    private IActionResult Refuse(int status, string? code, string? correlationId) =>
        BarcodeProxy.Error(status, code, _localizer[BarcodeErrorMessages.KeyFor(code, status)].Value, correlationId);
}
