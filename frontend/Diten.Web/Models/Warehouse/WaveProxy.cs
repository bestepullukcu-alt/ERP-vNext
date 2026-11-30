using System.Security.Claims;
using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Quarantine;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Web.Models.Warehouse;

/// <summary>MOD-0180 permission keys the DL-4 screens gate on (pack §14) — defined by InventoryService (<c>WavePermissions</c>).</summary>
public static class WavePermissionKeys
{
    public const string Read = "warehouse.waves.read";
    public const string Create = "warehouse.waves.create";
    public const string Update = "warehouse.waves.update";
    public const string Cancel = "warehouse.waves.cancel";
    public const string Release = "warehouse.waves.release";
    public const string Recall = "warehouse.waves.recall";
    public const string ExceptionsRead = "warehouse.waves.exceptions.read";
    public const string ExceptionsResolve = "warehouse.waves.exceptions.resolve";

    /// <summary>The warehouse's wave setting (pack §4.5; Q-6 = B: its own key). It gates the settings panel of the Wave Dashboard.</summary>
    public const string SettingsConfigure = "warehouse.waves.settings.configure";

    /// <summary>DL-5 (pack §14): the performance page and its series.</summary>
    public const string KpisRead = "warehouse.waves.kpis.read";

    /// <summary>DL-5 (pack §14): the CSV of the series — its own key; the page's key does not open the file.</summary>
    public const string KpisExport = "warehouse.waves.kpis.export";
}

/// <summary>
/// What the wave proxies share (pack §11): the door to Gateway 5000 <c>/api/warehouse/waves…</c> — the cycle-count door reused as is
/// (cookie bearer, <c>X-Tenant-Id</c>, the selected company as <c>X-Legal-Entity-Id</c>, <c>Idempotency-Key</c> / <c>If-Match</c> and the page's
/// <c>Accept-Language</c> on EVERY request) — the body reads, the names of the user ids and the contract-shaped refusal. The browser never calls
/// 5067 or the Gateway; a proxy never writes a tenant or a company into a body or a query (the service resolves both from the token and the header).
/// </summary>
public static class WaveProxy
{
    public const string Base = "/api/warehouse/waves";
    public const string ContractVersion = "v1";

    public static readonly IReadOnlyList<string> Statuses = ["Draft", "Releasing", "Released", "Picking", "Completed", "PartiallyCompleted", "Cancelled"];
    public static readonly IReadOnlyList<string> WaveTypes = ["Cargo", "Customer", "Region", "Manual"];
    public static readonly IReadOnlyList<string> ExceptionKinds =
        ["ShortPick", "StockMissing", "LotUnderRecall", "CutoffMissed", "TaskWaitingLong", "OrderCancelledInWave", "OrderNotIssuable"];
    public static readonly IReadOnlyList<string> ExceptionStatuses = ["Open", "Resolved", "Ignored"];
    public static readonly IReadOnlyList<string> ExceptionActions = ["RemoveOrder", "MoveToNextWave", "Ignore"];

    /// <summary>Pack §8.10 — the actions a kind allows (the service stays the authority; the screen only offers what can succeed).</summary>
    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> AllowedActions = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["ShortPick"] = ["Ignore"],
        ["StockMissing"] = ["RemoveOrder", "MoveToNextWave", "Ignore"],
        ["LotUnderRecall"] = ["RemoveOrder", "MoveToNextWave", "Ignore"],
        ["CutoffMissed"] = ["Ignore"],
        ["TaskWaitingLong"] = ["RemoveOrder", "MoveToNextWave", "Ignore"],
        ["OrderCancelledInWave"] = ["Ignore"],
        ["OrderNotIssuable"] = ["MoveToNextWave", "Ignore"]
    };

    public static CycleCountGatewayClient? Gateway(HttpClient http, string gatewayUrl, HttpRequest request, ClaimsPrincipal user) =>
        CycleCountProxy.Gateway(http, gatewayUrl, request, user);

    public static JsonNode? Node(GatewayReply reply) => CycleCountProxy.Node(reply);

    public static string? Text(JsonNode? node, string name) => CycleCountProxy.Text(node, name);

    public static List<JsonObject> Items(JsonNode? page) => (page?["items"] as JsonArray ?? []).OfType<JsonObject>().ToList();

    public static string ETag(GatewayReply reply, JsonNode? record) => reply.ETag ?? $"W/\"{record?["version"]}\"";

    /// <summary>A refusal in the contract's <c>Error</c> shape, with the message already in the reader's language.</summary>
    public static IActionResult Error(int status, string? code, string message, string? correlationId, object? details = null) =>
        CycleCountProxy.Error(status, code, message, correlationId, details);

    /// <summary>
    /// DL-5 (pack §11): a file the service writes (the KPI CSV) passed through to the browser AS IT ARRIVES — the answer's headers are read, then
    /// its body is copied stream to stream, never held in memory. The request goes through the same door as every wave read: cookie bearer,
    /// <c>X-Tenant-Id</c>, the selected company as <c>X-Legal-Entity-Id</c> for a token without one, and the page's <c>Accept-Language</c> (the
    /// service words the file's header row with it). Null = the file was sent; otherwise the refusal (nothing was written to the response).
    /// </summary>
    public static async Task<GatewayReply?> StreamFileAsync(HttpClient http, string gatewayUrl, HttpRequest request, ClaimsPrincipal user, string pathAndQuery,
        HttpResponse target, string fallbackFileName, CancellationToken ct)
    {
        var tenantId = user.Claims.FirstOrDefault(x => x.Type == "tenantId" || x.Type == "tenant_id" || x.Type.EndsWith("/tenantId", StringComparison.OrdinalIgnoreCase))?.Value;
        if (string.IsNullOrWhiteSpace(tenantId)) return new GatewayReply(401, string.Empty, null);
        var tokenHasCompany = CompanySelection.TokenLegalEntity(user) is not null;
        var company = tokenHasCompany ? null : CompanySelection.SelectedCompany(request, user);
        if (!tokenHasCompany && company is null)
            return new GatewayReply(403, System.Text.Json.JsonSerializer.Serialize(new { error = new { code = InventoryGatewayClient.CompanyNotSelected } }), null);

        using var message = new HttpRequestMessage(HttpMethod.Get, gatewayUrl.TrimEnd('/') + pathAndQuery);
        if (company is not null) message.Headers.Add(CompanySelection.LegalEntityHeader, company.Value.ToString("D"));
        var accessToken = Diten.Web.Services.Auth.AuthTokenCookies.GetAccessToken(request);
        if (!string.IsNullOrWhiteSpace(accessToken)) message.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        message.Headers.Add("X-Tenant-Id", tenantId);
        if (CycleCountProxy.Language(request) is { Length: > 0 } language) message.Headers.TryAddWithoutValidation("Accept-Language", language);

        try
        {
            using var response = await http.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, ct);
            response.Headers.TryGetValues("X-Correlation-Id", out var correlation);
            if (!response.IsSuccessStatusCode)
                return new GatewayReply((int)response.StatusCode, await response.Content.ReadAsStringAsync(ct), correlation?.FirstOrDefault());

            var disposition = response.Content.Headers.ContentDisposition;
            var name = disposition?.FileNameStar ?? disposition?.FileName?.Trim('"');
            target.StatusCode = StatusCodes.Status200OK;
            target.ContentType = response.Content.Headers.ContentType?.ToString() ?? "text/csv; charset=utf-8";
            target.Headers.ContentDisposition = new System.Net.Mime.ContentDisposition { FileName = string.IsNullOrWhiteSpace(name) ? fallbackFileName : name }.ToString();
            await using var source = await response.Content.ReadAsStreamAsync(ct);
            await source.CopyToAsync(target.Body, ct);
            return null;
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

    /// <summary>The display names of the given user ids (AuthService lookup through the same door); an id it cannot name is absent.</summary>
    public static async Task<IReadOnlyDictionary<string, string>> PeopleAsync(CycleCountGatewayClient gateway, IEnumerable<string?> ids, CancellationToken ct)
    {
        var distinct = ids.OfType<string>().Where(id => id.Length > 0).Distinct().ToList();
        if (distinct.Count == 0) return new Dictionary<string, string>();
        return await QuarantinePeople.ResolveAsync(distinct, async (path, token) =>
        {
            var reply = await gateway.GetAsync(path, token);
            return (reply.StatusCode, reply.Body);
        }, ct);
    }

    /// <summary>Writes <c>{member}Name</c> next to each user id member the directory could name — never the id in a display member.</summary>
    public static void Name(JsonObject row, IReadOnlyDictionary<string, string> people, params string[] members)
    {
        foreach (var member in members)
            if (Text(row, member) is { } user && people.GetValueOrDefault(user) is { } name)
                row[member.EndsWith("UserId", StringComparison.Ordinal) ? member[..^6] + "Name" : member + "Name"] = name;
    }

    /// <summary>A local wall-clock minute (<c>yyyy-MM-ddTHH:mm</c>) — the form's cutoff; the warehouse's zone is the service's business (pack §8.4).</summary>
    public static bool IsLocalMinute(string? value) =>
        value is { Length: 16 } && DateTime.TryParseExact(value, "yyyy-MM-dd'T'HH:mm", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out _);
}

/// <summary>
/// WMS-WAVE-BUNDLE error code → resx key (draft §5.1 + the §5.2 codes the screens can meet; pack §8.17 — texts in 7 languages, AC-41). The code is
/// never the message and "403" / "Forbidden" never reach the reader (UAS-001 §5). Unknown codes fall back by HTTP status. Every wave screen family
/// carries every key.
/// </summary>
public static class WaveErrorMessages
{
    public static readonly IReadOnlyList<string> Codes =
    [
        "WAVE_NOT_FOUND", "WAVE_EXCEPTION_NOT_FOUND", "WAVE_CONFLICT", "WAVE_INVALID_STATE", "WAVE_SETTINGS_REQUIRED", "WAVE_CUTOFF_INVALID", "WAVE_WAREHOUSE_IMMUTABLE",
        "WAVE_ORDER_NOT_ELIGIBLE", "WAVE_ORDER_IN_OTHER_WAVE", "WAVE_TOO_LARGE", "WAVE_REASON_REQUIRED", "WAVE_COMPANY_CODE_INVALID", "WAVE_RECORD_CODE_UNAVAILABLE",
        "WAVE_INVENTORY_UNAVAILABLE", "WAVE_RESPONSIBLE_INVALID", "WAVE_RESPONSIBLE_DIRECTORY_UNAVAILABLE", "WAVE_EMPTY", "WAVE_ORDERS_INELIGIBLE",
        "WAVE_LIMIT_CONFIRMATION_REQUIRED", "WAVE_RELEASE_IN_PROGRESS", "WAVE_RELEASE_OUTCOME_UNKNOWN", "WAVE_NOTHING_ISSUED", "WAVE_ORDER_STARTED", "WAVE_TARGET_INVALID",
        // passed through from INVENTORY / the platform (draft §5.2)
        "INVALID_REQUEST", "IDEMPOTENCY_KEY_REUSED", "UNKNOWN_LOCATION", "LEGAL_ENTITY_MASTER_UNAVAILABLE", "CROSS_LE_FORBIDDEN", "VALIDATION_ERROR",
        InventoryGatewayClient.CompanyNotSelected
    ];

    public const string NoPermission = "Wave.Error.NoPermission";
    public const string SessionExpired = "Wave.Error.SessionExpired";
    public const string ServiceUnavailable = "Wave.Error.ServiceUnavailable";
    public const string NotFound = "Wave.Error.NotFound";
    public const string Conflict = "Wave.Error.Conflict";
    public const string Invalid = "Wave.Error.Invalid";
    public const string Generic = "Wave.Error.Generic";

    /// <summary>Every key this class can return — the parity test asserts each is in all seven files of every wave family.</summary>
    public static IEnumerable<string> AllKeys =>
        Codes.Select(c => "Wave.Error." + c).Concat([NoPermission, SessionExpired, ServiceUnavailable, NotFound, Conflict, Invalid, Generic]);

    public static string KeyFor(string? code, int status)
    {
        if (code is not null && Codes.Contains(code, StringComparer.Ordinal)) return "Wave.Error." + code;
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

/// <summary>The body every wave write of the three screens sends to its same-origin proxy (the scripts fill it; no asp-for binding).</summary>
public sealed class WaveWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? IfMatch { get; set; }

    // the Draft form (8 fields, pack §4.1)
    public string? WarehouseId { get; set; }
    public string? WaveType { get; set; }
    public string? CutoffLocal { get; set; }
    public string? ShipToFilter { get; set; }
    public int? MaxOrders { get; set; }
    public int? MaxLines { get; set; }
    public string? ResponsibleUserId { get; set; }
    public string? Note { get; set; }

    // release / cancel / recall / orders / exception action
    public bool ConfirmLimitOverride { get; set; }
    public string? Reason { get; set; }
    public List<string>? OutboundIds { get; set; }
    public string? Via { get; set; }
    public string? Action { get; set; }
    public string? TargetWaveId { get; set; }

    // the warehouse's wave setting (draft §3.4 WaveWarehouseSettings; the reason above is required by the service)
    public bool? WaveManaged { get; set; }
    public string? TimeZoneId { get; set; }
    public int? RiskMinutesBeforeCutoff { get; set; }
    public int? RiskProgressPercent { get; set; }
    public int? PendingTaskMinutes { get; set; }
}
