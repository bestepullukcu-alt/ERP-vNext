using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Web.Models.MasterData;
using Diten.Web.Views.MasterData.BusinessPartners;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers.MasterData;

/// <summary>
/// MOD-0049-FU01 DL-2 — Business Partner master screen (Master Data → Business Partners): the four pages and the
/// same-origin proxy the browser talks to. MdmService ([Authorize] + [HasPermission]) stays the authoritative guard; the
/// checks here are the page's own gate (UAS-001) and nothing more.
///
/// <list type="bullet">
/// <item>Every business call leaves from the SERVER through Gateway 5000; the browser never sees port 5059, the Gateway
/// or a token. The reader's interface language goes with every call (<c>Accept-Language</c>).</item>
/// <item>An MDM refusal is passed to the browser AS IT IS (<c>errorCodes[{ code }]</c>): the page's shared refusal bridge
/// (diten-refusal.js) says the sentence stored under <c>Error.{CODE}</c>. This controller therefore names no refusal
/// localizer to the base class.</item>
/// <item>A refusal this application makes itself (no permission, Gateway unreachable, a tenant id in the body) is
/// answered in the reader's language and marked <c>local: true</c>.</item>
/// <item>There is no DELETE action and no role action (C-5): a partner is deactivated; roles are given on create.</item>
/// <item>Neither the token nor a request / response body is logged (the base class logs method and path only).</item>
/// </list>
/// </summary>
[Authorize]
[Route("MasterData/BusinessPartners")]
public sealed class BusinessPartnersController : MasterDataGatewayController
{
    public const string ReadPermission = "mdm.business-partners.read";
    public const string CreatePermission = "mdm.business-partners.create";
    public const string UpdatePermission = "mdm.business-partners.update";
    public const string DeactivatePermission = "mdm.business-partners.deactivate";
    public const string ActivatePermission = "mdm.business-partners.activate";
    public const string ExportPermission = "mdm.business-partners.export";

    private const string ServicePath = "/api/mdm/business-partners";
    private const string CountriesPath = "/api/lookups/reference/countries";
    private const string ViewRoot = "~/Views/MasterData/BusinessPartners";

    /// <summary>BUSINESS-PARTNER-READ: pageSize is 1..100.</summary>
    internal const int MaxPageSize = 100;
    private const int DefaultPageSize = 25;

    /// <summary>The columns MDM sorts by; any other sort key is not forwarded.</summary>
    internal static readonly IReadOnlyList<string> SortableColumns = ["code", "shortName", "legalName", "status", "updatedAt"];

    private static readonly string[] ListFilters = ["role", "status", "search", "countryCode"];

    private readonly IStringLocalizer<BusinessPartnersIndex> _localizer;

    public BusinessPartnersController(
        HttpClient httpClient,
        IConfiguration configuration,
        IStringLocalizer<BusinessPartnersIndex> localizer,
        ILogger<BusinessPartnersController> logger)
        : base(httpClient, configuration, logger)
    {
        _localizer = localizer;
    }

    // ── pages ─────────────────────────────────────────────────────────────────────────────────────────────────────

    [HttpGet("")]
    public IActionResult Index()
    {
        if (!HasAnyPermission(ReadPermission))
        {
            return Denied("Index", null);
        }

        ViewData["CanCreate"] = HasAnyPermission(CreatePermission);
        ViewData["CanUpdate"] = HasAnyPermission(UpdatePermission);
        ViewData["CanDeactivate"] = HasAnyPermission(DeactivatePermission);
        ViewData["CanActivate"] = HasAnyPermission(ActivatePermission);
        ViewData["CanExport"] = HasAnyPermission(ExportPermission);
        return View($"{ViewRoot}/Index.cshtml");
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        if (!HasAnyPermission(CreatePermission))
        {
            return Denied("Create", new BusinessPartnerFormViewModel());
        }

        return View($"{ViewRoot}/Create.cshtml", new BusinessPartnerFormViewModel());
    }

    [HttpGet("Edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        if (!HasAnyPermission(UpdatePermission))
        {
            return Denied("Edit", new BusinessPartnerFormViewModel { IsEdit = true });
        }

        var (partner, status) = await LoadPartnerAsync(id, cancellationToken);
        var model = new BusinessPartnerFormViewModel { IsEdit = true };
        if (partner is null)
        {
            return Unavailable("Edit", model, status);
        }

        // MDM shows the tax number in clear only to a holder of the update key. If it still arrives masked, MDM does
        // not agree that this reader may edit: saving the form would write the mask over the number. Nothing is drawn.
        if (partner.IsTaxNumberMasked)
        {
            return Denied("Edit", model);
        }

        model.Partner = partner;
        // An inactive partner is read-only (Q-6): the page says so and draws no form. MDM answers 409 regardless.
        model.IsInactive = !partner.IsActive;
        return View($"{ViewRoot}/Edit.cshtml", model);
    }

    [HttpGet("Details/{id:guid}")]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        if (!HasAnyPermission(ReadPermission))
        {
            return Denied("Details", null);
        }

        var (partner, status) = await LoadPartnerAsync(id, cancellationToken);
        if (partner is null)
        {
            return Unavailable("Details", new BusinessPartnerPageViewModel(), status);
        }

        return View($"{ViewRoot}/Details.cshtml", new BusinessPartnerPageViewModel
        {
            Partner = partner,
            CanUpdate = partner.IsActive && HasAnyPermission(UpdatePermission),
            CanDeactivate = partner.IsActive && HasAnyPermission(DeactivatePermission),
            CanActivate = !partner.IsActive && HasAnyPermission(ActivatePermission)
        });
    }

    // ── same-origin browser proxy (allowlist only) ────────────────────────────────────────────────────────────────

    /// <summary>
    /// The register's page. The list component sends start / length / search / orderBy / orderDir and the applied
    /// filters; MDM reads page / pageSize, and this answers in the component's shape.
    /// </summary>
    [HttpGet("api")]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        if (RequireOwn(ReadPermission) is { } denied)
        {
            return denied;
        }

        var response = await SendAsync(HttpMethod.Get, $"{ServicePath}?{BuildListQuery(Request.Query)}", null, ct);
        if (response is null || !response.IsSuccessStatusCode)
        {
            return await RelayToBrowserAsync(response, ct);
        }

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        if (!document.RootElement.TryGetProperty("data", out var page) || page.ValueKind != JsonValueKind.Object
            || !page.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array
            || !page.TryGetProperty("totalCount", out var count) || !count.TryGetInt64(out var total))
        {
            // A page without a count is a broken answer, not an empty register.
            return OwnRefusal(StatusCodes.Status502BadGateway, "Refusal_GatewayUnavailable");
        }

        return new ContentResult
        {
            StatusCode = StatusCodes.Status200OK,
            ContentType = "application/json",
            Content = JsonSerializer.Serialize(new
            {
                success = true,
                data = new { items = items.Clone(), total, filteredTotal = total }
            }, JsonOptions)
        };
    }

    internal static string BuildListQuery(IQueryCollection query)
    {
        var length = int.TryParse(query["length"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedLength)
                     && parsedLength > 0
            ? Math.Min(parsedLength, MaxPageSize)
            : DefaultPageSize;
        var start = int.TryParse(query["start"].ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedStart)
                    && parsedStart > 0
            ? parsedStart
            : 0;
        var parts = new List<string>
        {
            $"page={((start / length) + 1).ToString(CultureInfo.InvariantCulture)}",
            $"pageSize={length.ToString(CultureInfo.InvariantCulture)}"
        };
        AddFiltersAndOrder(parts, query);
        return string.Join("&", parts);
    }

    /// <summary>The export's query: the list's own filters and order, the format and the columns. Never a page.</summary>
    internal static string BuildExportQuery(IQueryCollection query)
    {
        var parts = new List<string>();
        foreach (var key in new[] { "format", "columns" })
        {
            foreach (var raw in query[key])
            {
                var value = raw?.Trim() ?? string.Empty;
                if (value.Length > 0)
                {
                    parts.Add($"{key}={Uri.EscapeDataString(value)}");
                }
            }
        }

        AddFiltersAndOrder(parts, query);
        return string.Join("&", parts);
    }

    private static void AddFiltersAndOrder(List<string> parts, IQueryCollection query)
    {
        foreach (var key in ListFilters)
        {
            var value = query[key].ToString().Trim();
            if (value.Length > 0)
            {
                parts.Add($"{key}={Uri.EscapeDataString(value)}");
            }
        }

        var orderBy = query["orderBy"].ToString().Trim();
        if (SortableColumns.Contains(orderBy, StringComparer.Ordinal))
        {
            var descending = string.Equals(query["orderDir"].ToString().Trim(), "desc", StringComparison.OrdinalIgnoreCase);
            parts.Add($"orderBy={orderBy}");
            parts.Add($"orderDir={(descending ? "desc" : "asc")}");
        }
    }

    [HttpGet("api/{id:guid}")]
    public Task<IActionResult> Detail(Guid id, CancellationToken ct)
        => ForwardAsync(HttpMethod.Get, $"{ServicePath}/{id}", null, ct, ReadPermission);

    /// <summary>
    /// The partner's history as MDM answered it — plus, WEB-ACTOR-NAME-01 (Beste 2026-11-23), <c>actorName</c> on every entry whose
    /// actor is a user id the READER's tenant can name. MDM's trail carries only the id; the name is read here, in this one read,
    /// through the Web's existing per-id label resolver (<see cref="Diten.Web.Models.Quarantine.QuarantinePeople.ResolveAsync"/>:
    /// AuthService <c>GET /api/users/{id}/display-label</c>, the CALLER's token, tenant-scoped — another tenant's user is the same
    /// 404 —, at most 40 distinct ids, label only, no e-mail). An id that does not resolve (the reader lacks AuthService's
    /// <c>auth.users.lookup</c>, 404, AuthService down) gets no name: the page says "unknown user" and never draws the id. Nothing
    /// else in MDM's body changes; a refusal is relayed exactly as before.
    /// </summary>
    [HttpGet("api/{id:guid}/history")]
    public async Task<IActionResult> History(Guid id, CancellationToken ct)
    {
        if (RequireOwn(ReadPermission) is { } denied)
        {
            return denied;
        }

        var response = await SendAsync(HttpMethod.Get, $"{ServicePath}/{id}/history", null, ct);
        if (response is null || !response.IsSuccessStatusCode)
        {
            return await RelayToBrowserAsync(response, ct);
        }

        var body = await response.Content.ReadAsStringAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(body);
        }
        catch (JsonException)
        {
            root = null;
        }

        if (root?["data"] is not JsonArray entries)
        {
            return new ContentResult { StatusCode = (int)response.StatusCode, ContentType = contentType, Content = body };
        }

        static string? ActorId(JsonObject entry)
            => entry["actor"] is JsonValue value && value.TryGetValue<string>(out var actor) && Guid.TryParse(actor.Trim(), out var user)
                ? user.ToString("D")
                : null;

        var rows = entries.OfType<JsonObject>().ToList();
        var ids = rows.Select(ActorId).OfType<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (ids.Count > 0)
        {
            var names = await Diten.Web.Models.Quarantine.QuarantinePeople.ResolveAsync(ids, async (path, token) =>
            {
                using var label = await SendAsync(HttpMethod.Get, path, null, token);
                return label is null ? (0, string.Empty) : ((int)label.StatusCode, await label.Content.ReadAsStringAsync(token));
            }, ct);
            foreach (var row in rows)
            {
                if (ActorId(row) is { } actor && names.TryGetValue(actor, out var name))
                {
                    row["actorName"] = name;
                }
            }
        }

        return new ContentResult { StatusCode = (int)response.StatusCode, ContentType = "application/json; charset=utf-8", Content = root.ToJsonString() };
    }

    /// <summary>
    /// The register's server export (BL-452): every matching row as CSV / XLSX, written by MDM in the reader's language.
    /// A refusal (413 EXPORT_TOO_LARGE, 400, 403) comes back as MDM's JSON, never as a partial file.
    /// </summary>
    [HttpGet("api/export")]
    public async Task<IActionResult> Export(CancellationToken ct)
    {
        if (RequireOwn(ExportPermission) is { } denied)
        {
            return denied;
        }

        var response = await SendAsync(HttpMethod.Get, $"{ServicePath}/export?{BuildExportQuery(Request.Query)}", null, ct);
        if (response is null || !response.IsSuccessStatusCode)
        {
            return await RelayToBrowserAsync(response, ct);
        }

        var content = await response.Content.ReadAsByteArrayAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                       ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                       ?? "business-partners";
        // A tenant's register file is never kept by a browser or a shared cache.
        Response.Headers.CacheControl = "no-store";
        return File(content, contentType, fileName);
    }

    /// <summary>The country choice of the form (ISO list, Platform). No list is kept here or in the page.</summary>
    [HttpGet("api/countries")]
    public Task<IActionResult> Countries(CancellationToken ct)
        => ForwardAsync(HttpMethod.Get, CountriesPath, null, ct, CreatePermission, UpdatePermission);

    [HttpPost("api")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreatePartner([FromBody] JsonElement body, CancellationToken ct)
        => ForwardAsync(HttpMethod.Post, ServicePath, body, ct, CreatePermission);

    [HttpPut("api/{id:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> UpdatePartner(Guid id, [FromBody] JsonElement body, CancellationToken ct)
        => ForwardAsync(HttpMethod.Put, $"{ServicePath}/{id}", body, ct, UpdatePermission);

    [HttpPost("api/{id:guid}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(Guid id, [FromBody] JsonElement body, CancellationToken ct)
        => ForwardAsync(HttpMethod.Post, $"{ServicePath}/{id}/deactivate", body, ct, DeactivatePermission);

    [HttpPost("api/{id:guid}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(Guid id, [FromBody] JsonElement body, CancellationToken ct)
        => ForwardAsync(HttpMethod.Post, $"{ServicePath}/{id}/activate", body, ct, ActivatePermission);

    // ── helpers ───────────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>One permitted call to MDM, answered to the browser as MDM answered it.</summary>
    private async Task<IActionResult> ForwardAsync(
        HttpMethod method, string path, JsonElement? body, CancellationToken ct, string permission, params string[] alternatives)
    {
        if (RequireOwn(permission, alternatives) is { } denied)
        {
            return denied;
        }

        // The tenant is resolved on the server; a body that names one is refused here rather than forwarded.
        if (body is { ValueKind: JsonValueKind.Object } sent
            && sent.EnumerateObject().Any(x => string.Equals(x.Name, "tenantId", StringComparison.OrdinalIgnoreCase)))
        {
            return OwnRefusal(StatusCodes.Status400BadRequest, "Refusal_TenantIdNotAllowed");
        }

        return await RelayToBrowserAsync(await SendAsync(method, path, body, ct), ct);
    }

    /// <summary>Every call to the Gateway carries the language the reader's interface is in (AC-24).</summary>
    private Task<HttpResponseMessage?> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        var language = CultureInfo.CurrentUICulture.Name;
        if (language.Length == 0)
        {
            language = Request.Headers.AcceptLanguage.ToString();
        }

        return SendGatewayAsync(method, path, body, ct, request =>
        {
            if (language.Length > 0)
            {
                request.Headers.TryAddWithoutValidation("Accept-Language", language);
            }
        });
    }

    private async Task<IActionResult> RelayToBrowserAsync(HttpResponseMessage? response, CancellationToken ct)
        => response is null
            ? OwnRefusal(StatusCodes.Status502BadGateway, "Refusal_GatewayUnavailable")
            : await RelayAsync(response, ct);

    private IActionResult? RequireOwn(string permission, params string[] alternatives)
        => HasAnyPermission([permission, .. alternatives]) ? null : OwnRefusal(StatusCodes.Status403Forbidden, "Refusal_Forbidden");

    /// <summary>A refusal this application makes itself: one sentence in the reader's language, marked <c>local</c>.</summary>
    private ObjectResult OwnRefusal(int statusCode, string key)
        => new(new { success = false, errors = new[] { _localizer[key].Value }, local = true }) { StatusCode = statusCode };

    /// <summary>The page's own 403 (UAS-001): the view draws the access-denied surface inside the shell. No redirect.</summary>
    private ViewResult Denied(string view, object? model)
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        ViewData["AccessDenied"] = true;
        return View($"{ViewRoot}/{view}.cshtml", model);
    }

    /// <summary>
    /// The partner could not be read: not there (or another tenant's — the same answer), or MDM could not be reached.
    /// The page says which, in the reader's language, and draws nothing of the record.
    /// </summary>
    private ViewResult Unavailable(string view, object model, HttpStatusCode? status)
    {
        var notFound = status == HttpStatusCode.NotFound;
        Response.StatusCode = notFound ? StatusCodes.Status404NotFound : StatusCodes.Status502BadGateway;
        ViewData["LoadError"] = notFound
            ? _localizer[BusinessPartnerErrorKeys.KeyOf("MDM_BP_NOT_FOUND")].Value
            : _localizer["Refusal_GatewayUnavailable"].Value;
        return View($"{ViewRoot}/{view}.cshtml", model);
    }

    private async Task<(BusinessPartnerDetailViewModel? Partner, HttpStatusCode? Status)> LoadPartnerAsync(
        Guid id, CancellationToken cancellationToken)
    {
        var response = await SendAsync(HttpMethod.Get, $"{ServicePath}/{id}", null, cancellationToken);
        if (response is null)
        {
            return (null, null);
        }

        if (!response.IsSuccessStatusCode)
        {
            return (null, response.StatusCode);
        }

        try
        {
            var envelope = await response.Content.ReadFromJsonAsync<Envelope<BusinessPartnerDetailViewModel>>(JsonOptions, cancellationToken);
            return (envelope?.Data, envelope?.Data is null ? null : response.StatusCode);
        }
        catch (JsonException)
        {
            return (null, null);
        }
    }

    private sealed record Envelope<T>(T? Data);
}
