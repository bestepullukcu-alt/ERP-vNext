using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Traceability;
using Diten.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Web.Models.Warehouse;

/// <summary>MOD-0181 permission keys the three DL-4 screens gate on (pack §14) — defined by InventoryService (<c>CycleCountPermissions</c>).</summary>
public static class CycleCountPermissionKeys
{
    public const string CountsRead = "cycle-count.counts.read";
    public const string CountsCreate = "cycle-count.counts.create";
    public const string CountsUpdate = "cycle-count.counts.update";
    public const string CountsBulkDelete = "cycle-count.counts.bulk-delete";
    public const string CountsCancel = "cycle-count.counts.cancel";
    public const string CountsRecord = "cycle-count.counts.record";
    public const string VariancesRead = "cycle-count.variances.read";
    public const string VariancesApprove = "cycle-count.variances.approve";
    public const string VariancesReject = "cycle-count.variances.reject";
    public const string VariancesRecount = "cycle-count.variances.recount";
    public const string VariancesPost = "cycle-count.variances.post";
    public const string VariancesResolve = "cycle-count.variances.resolve";

    // DL-5 (pack §14; AC-44, AC-50): the Evidence Pack log / download and the export
    public const string EvidenceRead = "cycle-count.evidence.read";
    public const string EvidenceExport = "cycle-count.evidence.export";
}

/// <summary>
/// The one door from the two cycle-count MVC proxies to Gateway 5000 (pack §11, §15): cookie bearer + <c>X-Tenant-Id</c>, the selected company as
/// <c>X-Legal-Entity-Id</c> for a token without one (W-0173-02), <c>Idempotency-Key</c> / <c>If-Match</c> on the writes and — pack §11 (r6, SB2/F-3) —
/// the page's <c>Accept-Language</c> on EVERY request (the service's error sentences and DL-5's evidence language rest on it; emsal
/// <c>CrmGatewayProxy</c>). The browser never calls 5067 or the Gateway.
/// </summary>
public sealed class CycleCountGatewayClient
{
    private readonly HttpClient _http;
    private readonly string _gatewayUrl;
    private readonly string? _accessToken;
    private readonly string _tenantId;
    private readonly Guid? _company;
    private readonly bool _companyRequired;
    private readonly string? _language;

    public CycleCountGatewayClient(HttpClient http, string gatewayUrl, string? accessToken, string tenantId, Guid? company, bool companyRequired, string? language)
    {
        _http = http;
        _gatewayUrl = gatewayUrl.TrimEnd('/');
        _accessToken = accessToken;
        _tenantId = tenantId;
        _company = company;
        _companyRequired = companyRequired;
        _language = language;
    }

    public Task<GatewayReply> GetAsync(string pathAndQuery, CancellationToken ct) => SendAsync(HttpMethod.Get, pathAndQuery, null, null, null, ct);

    /// <summary>
    /// DL-5: a binary answer (the Evidence Pack file) — its bytes, media type, download name and <c>X-Content-SHA256</c>; a refusal comes back as
    /// <see cref="GatewayFile.Refusal"/> (the JSON error envelope, read as text). Same headers as <see cref="SendAsync"/> (tenant, company, language).
    /// </summary>
    public async Task<GatewayFile> GetFileAsync(string pathAndQuery, CancellationToken ct)
    {
        if (_companyRequired && _company is null)
            return new GatewayFile(null, null, null, null, new GatewayReply(403, JsonSerializer.Serialize(new { error = new { code = InventoryGatewayClient.CompanyNotSelected } }), null));

        using var request = new HttpRequestMessage(HttpMethod.Get, _gatewayUrl + pathAndQuery);
        if (_company is not null) request.Headers.Add(CompanySelection.LegalEntityHeader, _company.Value.ToString("D"));
        if (!string.IsNullOrWhiteSpace(_accessToken)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        request.Headers.Add("X-Tenant-Id", _tenantId);
        if (!string.IsNullOrWhiteSpace(_language)) request.Headers.TryAddWithoutValidation("Accept-Language", _language);
        try
        {
            using var response = await _http.SendAsync(request, ct);
            response.Headers.TryGetValues("X-Correlation-Id", out var correlation);
            if (!response.IsSuccessStatusCode)
                return new GatewayFile(null, null, null, null,
                    new GatewayReply((int)response.StatusCode, await response.Content.ReadAsStringAsync(ct), correlation?.FirstOrDefault()));
            response.Headers.TryGetValues("X-Content-SHA256", out var sha);
            return new GatewayFile(await response.Content.ReadAsByteArrayAsync(ct), response.Content.Headers.ContentType?.ToString(),
                response.Content.Headers.ContentDisposition?.FileNameStar ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"'), sha?.FirstOrDefault(), null);
        }
        catch (HttpRequestException)
        {
            return new GatewayFile(null, null, null, null, GatewayReply.Unreachable);
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return new GatewayFile(null, null, null, null, GatewayReply.Unreachable);
        }
    }

    public async Task<GatewayReply> SendAsync(HttpMethod method, string pathAndQuery, object? body, string? idempotencyKey, string? ifMatch, CancellationToken ct)
    {
        var scoped = pathAndQuery.StartsWith("/api/warehouse", StringComparison.Ordinal) || pathAndQuery.StartsWith("/api/locations", StringComparison.Ordinal);
        if (scoped && _companyRequired && _company is null)
            return new GatewayReply(403, JsonSerializer.Serialize(new { error = new { code = InventoryGatewayClient.CompanyNotSelected } }), null);

        using var request = new HttpRequestMessage(method, _gatewayUrl + pathAndQuery);
        if (scoped && _company is not null) request.Headers.Add(CompanySelection.LegalEntityHeader, _company.Value.ToString("D"));
        if (!string.IsNullOrWhiteSpace(_accessToken)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        request.Headers.Add("X-Tenant-Id", _tenantId);
        if (!string.IsNullOrWhiteSpace(_language)) request.Headers.TryAddWithoutValidation("Accept-Language", _language);
        if (idempotencyKey is not null) request.Headers.Add("Idempotency-Key", idempotencyKey);
        if (ifMatch is not null) request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        if (body is not null) request.Content = JsonContent.Create(body, options: InventoryGatewayClient.Json);

        try
        {
            using var response = await _http.SendAsync(request, ct);
            var text = await response.Content.ReadAsStringAsync(ct);
            response.Headers.TryGetValues("X-Correlation-Id", out var correlation);
            return new GatewayReply((int)response.StatusCode, text, correlation?.FirstOrDefault()) { ETag = response.Headers.ETag?.ToString() };
        }
        catch (HttpRequestException)
        {
            return GatewayReply.Unreachable;
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return GatewayReply.Unreachable;
        }
    }
}

/// <summary>What the two cycle-count controllers share: the Gateway door (with the page language), the body reads and the contract-shaped refusal.</summary>
/// <summary>
/// DL-4 FIX-01 / FIX-02 — the names the cycle-count screens show instead of ids (CT live measurement, owner Beste 2026-11-12): a lot's NUMBER read in
/// batch from the lot register (MOD-0174 <c>GET /api/trace/lots?skuId&amp;skuLevel</c>, <c>trace.lots.read</c>) — one call per distinct SKU, never one
/// per row; and a SKU's code when only its id is known (the count's SKU filter — PRODUCT-MASTER answers a SKU by id + level, so the levels are tried
/// in turn). What cannot be read is simply absent: a screen says so in words and never falls back to the id.
/// </summary>
public static class CycleCountNames
{
    public static readonly IReadOnlyList<string> SkuLevels = ["Lsku", "Gsku", "FinishedGood", "Item"];

    public static async Task<IReadOnlyDictionary<string, string>> LotNumbersAsync(HttpClient http, string gatewayUrl, HttpRequest request, ClaimsPrincipal user,
        IPermissionSnapshot permissions, IEnumerable<(string? LotId, string? SkuId, string? Level)> lots, CancellationToken ct)
    {
        var rows = lots.Where(l => !string.IsNullOrWhiteSpace(l.LotId)).ToList();
        var wanted = rows.Select(l => l.LotId!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (wanted.Count == 0 || !permissions.Has(TracePermissionKeys.LotsRead)) return new Dictionary<string, string>();
        var trace = TraceGatewayClient.For(http, gatewayUrl, request, user);
        if (trace is null) return new Dictionary<string, string>();
        var skus = rows.Select(l => (Sku: l.SkuId, l.Level)).Where(s => WarehouseProxy.TryId(s.Sku, out _) && !string.IsNullOrWhiteSpace(s.Level)).Distinct().ToList();
        var replies = await Task.WhenAll(skus.Select(s =>
            trace.GetAsync($"/api/trace/lots?skuId={Uri.EscapeDataString(s.Sku!)}&skuLevel={Uri.EscapeDataString(s.Level!)}&page=1&pageSize=200", ct)));
        var numbers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var reply in replies.Where(r => r.IsSuccess))
        foreach (var lot in reply.Read<LotListDto>()?.Items ?? [])
            if (lot.LotId is { } id && wanted.Contains(id) && !string.IsNullOrWhiteSpace(lot.LotNumber)) numbers[id] = lot.LotNumber!;
        return numbers;
    }

    public static async Task<IReadOnlyDictionary<string, string>> SkuCodesAsync(InventoryGatewayClient? inventory, IEnumerable<string?> skuIds, CancellationToken ct)
    {
        var ids = skuIds.Where(id => WarehouseProxy.TryId(id, out _)).Select(id => id!).Distinct(StringComparer.OrdinalIgnoreCase).Take(50).ToList();
        var codes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (inventory is null || ids.Count == 0) return codes;
        var found = await Task.WhenAll(ids.Select(async id =>
        {
            foreach (var level in SkuLevels)
            {
                var reply = await inventory.GetAsync($"/api/product-master/skus/{Uri.EscapeDataString(id)}?level={level}", ct);
                if (!reply.IsSuccess) continue;
                try
                {
                    using var doc = JsonDocument.Parse(reply.Body);
                    if (doc.RootElement.TryGetProperty("canonicalCode", out var code) && code.ValueKind == JsonValueKind.String && code.GetString() is { Length: > 0 } text)
                        return (Id: id, Code: (string?)text);
                }
                catch (JsonException)
                {
                    // an unreadable answer is no name
                }
            }

            return (Id: id, Code: (string?)null);
        }));
        foreach (var (id, code) in found)
            if (code is not null) codes[id] = code;
        return codes;
    }
}

/// <summary>DL-5: one binary answer — the bytes with their media type, name and declared SHA-256, or the refusal.</summary>
public sealed record GatewayFile(byte[]? Content, string? ContentType, string? FileName, string? Sha256, GatewayReply? Refusal);

public static class CycleCountProxy
{
    /// <summary>The door for this request, or null when the principal carries no tenant. The page's <c>Accept-Language</c> travels on.</summary>
    public static CycleCountGatewayClient? Gateway(HttpClient http, string gatewayUrl, HttpRequest request, ClaimsPrincipal user)
    {
        var tenantId = user.Claims.FirstOrDefault(x => x.Type == "tenantId" || x.Type == "tenant_id" || x.Type.EndsWith("/tenantId", StringComparison.OrdinalIgnoreCase))?.Value;
        if (string.IsNullOrWhiteSpace(tenantId)) return null;
        var tokenHasCompany = CompanySelection.TokenLegalEntity(user) is not null;
        return new CycleCountGatewayClient(http, gatewayUrl, Diten.Web.Services.Auth.AuthTokenCookies.GetAccessToken(request), tenantId,
            tokenHasCompany ? null : CompanySelection.SelectedCompany(request, user), companyRequired: !tokenHasCompany, Language(request));
    }

    /// <summary>The page language: the request's culture (the shell's language choice), else its own Accept-Language header.</summary>
    public static string? Language(HttpRequest request)
    {
        var culture = request.HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>()?.RequestCulture.UICulture.Name;
        if (!string.IsNullOrWhiteSpace(culture)) return culture;
        var header = request.Headers.AcceptLanguage.ToString();
        return string.IsNullOrWhiteSpace(header) ? null : header;
    }

    public static JsonNode? Node(GatewayReply reply)
    {
        if (string.IsNullOrWhiteSpace(reply.Body)) return null;
        try { return JsonNode.Parse(reply.Body); }
        catch (JsonException) { return null; }
    }

    public static string? Text(JsonNode? node, string name) => node?[name] is JsonValue v && v.TryGetValue<string>(out var s) ? s : null;

    /// <summary>A refusal in the contract's <c>Error</c> shape, with the message already in the reader's language.</summary>
    public static IActionResult Error(int status, string? code, string message, string? correlationId, object? details = null) =>
        new JsonResult(new { error = new { code = code ?? "ERROR", message, details, correlationId }, contractVersion = "v1" })
        { StatusCode = status == 0 ? StatusCodes.Status503ServiceUnavailable : status };
}

/// <summary>
/// WMS-COUNT-BUNDLE / INVENTORY error code → resx key (pack §8.14 "hata kodlarının UI metinleri 7 dilde"; AC-37). The code is never the message and
/// "403" / "Forbidden" never reach the reader (UAS-001 §5). Unknown codes fall back by HTTP status. Both screen families carry every key.
/// </summary>
public static class CycleCountErrorMessages
{
    public static readonly IReadOnlyList<string> Codes =
    [
        "COUNT_NOT_FOUND", "COUNT_LINE_NOT_FOUND", "COUNT_CONFLICT", "COUNT_INVALID_STATE", "COUNT_SCOPE_EMPTY", "COUNT_SCOPE_TOO_LARGE", "COUNT_SCOPE_OVERLAP",
        "COUNT_SCOPE_NODE_INVALID", "COUNT_ASSIGNEE_INVALID", "COUNT_ASSIGNEE_DIRECTORY_UNAVAILABLE", "COUNT_SNAPSHOT_DRIFT", "COUNT_LINES_UNCOUNTED",
        "COUNT_QUANTITY_INVALID", "COUNT_SELF_APPROVAL_FORBIDDEN", "COUNT_LOT_UNKNOWN", "COUNT_LOT_REQUIRED", "COUNT_SERIAL_NOT_POSTABLE", "COUNT_REASON_REQUIRED",
        "COUNT_RECOUNT_LIMIT", "COUNT_COMPANY_CODE_INVALID", "COUNT_RECORD_CODE_UNAVAILABLE", "COUNT_INVENTORY_UNAVAILABLE", "COUNT_ADJUSTMENT_INTEGRITY",
        "COUNT_LINE_OUT_OF_SCOPE", "COUNT_LINE_DUPLICATE",
        // DL-5 (draft §5.3)
        "COUNT_EVIDENCE_NOT_FOUND", "COUNT_EVIDENCE_INTEGRITY",
        // passed through from INVENTORY / the platform (draft §5.2)
        "IDEMPOTENCY_KEY_REUSED", "INVALID_REQUEST", "UNKNOWN_LOCATION", "UNKNOWN_ITEM", "SKU_ITEM_MISMATCH", "SKU_LEVEL_NOT_STOCKABLE", "LOT_NOT_ALLOWED",
        "PRODUCT_MASTER_UNAVAILABLE", "PRODUCT_MASTER_DATA_INCOMPLETE", "LEGAL_ENTITY_MASTER_UNAVAILABLE", "INSUFFICIENT_STOCK", "LOT_BLOCKED", "LOT_EXPIRED",
        "SERIAL_COUNT_MISMATCH", "VALIDATION_ERROR", InventoryGatewayClient.CompanyNotSelected
    ];

    public const string NoPermission = "CycleCount.Error.NoPermission";
    public const string SessionExpired = "CycleCount.Error.SessionExpired";
    public const string ServiceUnavailable = "CycleCount.Error.ServiceUnavailable";
    public const string NotFound = "CycleCount.Error.NotFound";
    public const string Conflict = "CycleCount.Error.Conflict";
    public const string Invalid = "CycleCount.Error.Invalid";
    public const string Generic = "CycleCount.Error.Generic";

    /// <summary>Every key this class can return — the parity test asserts each is in all seven files of every cycle-count family.</summary>
    public static IEnumerable<string> AllKeys =>
        Codes.Select(c => "CycleCount.Error." + c).Concat([NoPermission, SessionExpired, ServiceUnavailable, NotFound, Conflict, Invalid, Generic]);

    /// <summary>
    /// MOD-0182 DL-3 D-2 (b) (CCC-86, XMC-001) — the scan-session gate's refusal of a count entry / found line in a scan-required warehouse
    /// (INVENTORY 422; a BARCODE code that WMS-COUNT-BUNDLE 1.4.0 borrows, CCC-35 (a)). Only the count sheet meets it and only the CountSheet family
    /// carries <see cref="SheetScanSessionKeys"/>, so the code is NOT in <see cref="Codes"/> (that list binds every cycle-count family); the
    /// controller reads its sentence from the CountSheet family (<see cref="IsSheetCode"/>). CCC-96: <c>_CONSUMED</c> and <c>_INVALID</c> too, their
    /// text carried word for word from the service's BarcodeText (<c>Error.BARCODE_SESSION_CONSUMED</c>, <c>Error.BARCODE_SESSION_INVALID.Gate</c>).
    /// </summary>
    public static readonly IReadOnlyList<string> SheetScanSessionCodes =
    [
        "BARCODE_SESSION_REQUIRED",
        "BARCODE_SESSION_CONSUMED",
        "BARCODE_SESSION_INVALID"
    ];

    /// <summary>The CountSheet family's scan-session error keys.</summary>
    public static IEnumerable<string> SheetScanSessionKeys => SheetScanSessionCodes.Select(c => "CycleCount.Error." + c);

    /// <summary>True for a code whose sentence lives only in the CountSheet family.</summary>
    public static bool IsSheetCode(string? code) => code is not null && SheetScanSessionCodes.Contains(code, StringComparer.Ordinal);

    public static string KeyFor(string? code, int status)
    {
        if (code is not null && Codes.Contains(code, StringComparer.Ordinal)) return "CycleCount.Error." + code;
        if (IsSheetCode(code)) return "CycleCount.Error." + code;
        return status switch
        {
            401 => SessionExpired,
            403 => NoPermission,
            404 => NotFound,
            409 or 412 => Conflict,
            400 or 422 => Invalid,
            0 or 502 or 503 or 504 => ServiceUnavailable,
            _ => Generic
        };
    }
}

/// <summary>The body every cycle-count write of the two screens sends to its same-origin proxy (the form scripts fill it; no asp-for binding).</summary>
public sealed class CycleCountWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? IfMatch { get; set; }

    // the Draft form (8 fields, pack §4.1)
    public string? WarehouseId { get; set; }
    public string? CountType { get; set; }
    public bool Blind { get; set; }
    public List<string>? ScopeLocationIds { get; set; }
    public List<string>? ScopeSkuIds { get; set; }
    public string? PlannedDate { get; set; }
    public string? AssignedTo { get; set; }
    public string? Note { get; set; }

    // the sheet (entry / found line)
    public string? CountedQuantity { get; set; }
    public string? ScanRef { get; set; }
    public string? LocationId { get; set; }
    public string? ItemId { get; set; }
    public string? SkuId { get; set; }
    public string? SkuLevel { get; set; }
    public string? LotId { get; set; }

    // decisions
    public string? Reason { get; set; }
    public string? Decision { get; set; }
    public List<string>? LineIds { get; set; }
    public List<CycleCountBulkItem>? Items { get; set; }
}

public sealed class CycleCountBulkItem
{
    public string? Id { get; set; }
    public int Version { get; set; }
}

/// <summary>DL-5: the body of the Evidence Pack export request the form script sends to its same-origin proxy (no asp-for binding).</summary>
public sealed class CountEvidenceWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? CountId { get; set; }
    public string? Format { get; set; }
}
