using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Diten.Web.Models.HCM.Employees;
using Diten.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Web.Controllers.HCM;

[Authorize]
[Route("HCM/Employees")]
public sealed class EmployeesController : Controller
{
    private const string SearchPermission = "mod0251.employee.search";
    private const string ViewPermission = "mod0251.employee.view";
    private const string DraftPermission = "mod0251.employee.create_draft";
    private const string SensitivePermission = "mod0251.employee.view_sensitive";
    private const string HistoryPermission = "mod0251.employee.view_status_history";
    private const string TenantWidePermission = "mod0251.employee.read-tenant-wide";
    private const string CancelAnyPermission = "mod0251.employee.cancel-any-draft";
    private const string LegalEntityReadPermission = "mdm.legal-entities.read";
    private const string TenantHeaderName = "X-Tenant-Id";
    private const string CorrelationHeaderName = "X-Correlation-Id";
    // Fields that do not work yet are drawn, closed, only where this is set; unset means hidden.
    private const string PendingFieldsSetting = "FeatureFlags:ShowPendingEmployeeFields";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _gatewayUrl;
    private readonly ILogger<EmployeesController> _logger;
    private readonly bool _showPendingFields;

    public EmployeesController(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<EmployeesController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _gatewayUrl = configuration["GatewayUrl"]?.TrimEnd('/') ?? "http://localhost:5000";
        _logger = logger;
        _showPendingFields = configuration.GetValue(PendingFieldsSetting, false);
    }

    // UAS-001: the page itself answers 403; the view reads the same claims and draws nothing but the refusal.
    [HttpGet("")]
    public IActionResult Index()
    {
        RefuseUnless(SearchPermission);
        ViewData["CanViewEmployees"] = HasPermission(ViewPermission);
        ViewData["ShowPendingFields"] = _showPendingFields;
        return View("~/Views/HCM/Employees/Index.cshtml");
    }

    [HttpGet("Details/{employeeId:guid}")]
    public IActionResult Details(Guid employeeId)
    {
        RefuseUnless(ViewPermission);
        ViewData["EmployeeId"] = employeeId.ToString("D");
        ViewData["CanViewSensitive"] = HasPermission(SensitivePermission);
        ViewData["CanViewHistory"] = HasPermission(HistoryPermission);
        ViewData["ShowPendingFields"] = _showPendingFields;
        return View("~/Views/HCM/Employees/Details.cshtml");
    }

    [HttpGet("Requests/{draftSessionId:guid}")]
    public IActionResult RequestSummary(Guid draftSessionId)
    {
        RefuseUnless(ViewPermission);
        ViewData["DraftSessionId"] = draftSessionId.ToString("D");
        ViewData["CanViewHistory"] = HasPermission(HistoryPermission);
        return View("~/Views/HCM/Employees/Request.cshtml");
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        RefuseUnless(DraftPermission);
        return View("~/Views/HCM/Employees/Create.cshtml", new EmployeeFormViewModel { ShowPendingFields = _showPendingFields });
    }

    [HttpGet("Edit/{draftSessionId:guid}")]
    public IActionResult Edit(Guid draftSessionId)
    {
        RefuseUnless(DraftPermission);
        return View("~/Views/HCM/Employees/Edit.cshtml", new EmployeeFormViewModel { DraftSessionId = draftSessionId, ShowPendingFields = _showPendingFields });
    }

    [HttpPost("drafts/api")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CreateDraft()
        => WriteAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts");

    [HttpPatch("drafts/api/{draftSessionId:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PatchDraft(Guid draftSessionId)
        => WriteAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}", HttpMethod.Patch);

    [HttpGet("drafts/api/{draftSessionId:guid}")]
    public Task<IActionResult> GetDraft(Guid draftSessionId)
        => ReadAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}");

    [HttpGet("drafts/api/{draftSessionId:guid}/options")]
    public Task<IActionResult> GetDraftOptions(Guid draftSessionId)
        => ReadAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/options");

    [HttpGet("drafts/api/{draftSessionId:guid}/check")]
    public Task<IActionResult> CheckDraft(Guid draftSessionId)
        => ReadAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/check");

    [HttpPost("drafts/api/{draftSessionId:guid}/similar-person-decision")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> DecideSimilarPerson(Guid draftSessionId)
        => WriteAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/similar-person-decision");

    [HttpPost("drafts/api/{draftSessionId:guid}/cancel")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CancelDraft(Guid draftSessionId)
        => WriteAsync(DraftPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/cancel");

    /// <summary>The cancellation by the owner of the process, from the request summary.</summary>
    [HttpPost("drafts/api/{draftSessionId:guid}/cancel-any")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> CancelAnyDraft(Guid draftSessionId)
        => WriteAsync(CancelAnyPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/cancel-any");

    [HttpGet("reference-api/legal-entities")]
    public Task<IActionResult> SearchLegalEntities(
        [FromQuery] string? query,
        [FromQuery] bool? referenceable,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (!CanChooseLegalEntity())
        {
            return Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status403Forbidden, new { message = "Permission denied." }));
        }

        var parameters = new Dictionary<string, string?>
        {
            ["query"] = string.IsNullOrWhiteSpace(query) ? null : query.Trim(),
            ["referenceable"] = (referenceable ?? true).ToString().ToLowerInvariant(),
            ["page"] = Math.Max(1, page).ToString(),
            ["pageSize"] = Math.Clamp(pageSize <= 0 ? 20 : pageSize, 1, 100).ToString()
        };

        return ProxyJsonGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/legal-entities{BuildQuery(parameters)}", readBody: false);
    }

    [HttpGet("reference-api/legal-entities/{legalEntityId:guid}/lookup-validation")]
    public Task<IActionResult> ValidateLegalEntityReference(Guid legalEntityId)
    {
        if (!CanChooseLegalEntity())
        {
            return Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status403Forbidden, new { message = "Permission denied." }));
        }

        return ProxyJsonGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/legal-entities/{legalEntityId:D}/lookup-validation", readBody: false);
    }

    [HttpGet("api")]
    public Task<IActionResult> SearchEmployees(
        [FromQuery] string? search,
        [FromQuery] string[]? status,
        [FromQuery] string[]? organizationUnitId,
        [FromQuery] string[]? legalEntityId,
        [FromQuery] string? view,
        [FromQuery] string? start,
        [FromQuery] string? length,
        [FromQuery] string? orderBy,
        [FromQuery] string? orderDir)
    {
        // The values are forwarded as sent: the service validates them and answers 400.
        var parameters = new List<KeyValuePair<string, string?>>
        {
            new("search", search),
            new("view", view),
            new("start", start),
            new("length", length),
            new("orderBy", orderBy),
            new("orderDir", orderDir)
        };
        parameters.AddRange((status ?? []).Select(value => new KeyValuePair<string, string?>("status", value)));
        parameters.AddRange((organizationUnitId ?? []).Select(value => new KeyValuePair<string, string?>("organizationUnitId", value)));
        parameters.AddRange((legalEntityId ?? []).Select(value => new KeyValuePair<string, string?>("legalEntityId", value)));

        return ReadAsync(SearchPermission, $"{_gatewayUrl}/api/v1/hcm/employees{BuildQuery(parameters)}");
    }

    /// <summary>The options of the unit filter; Platform answers whether the reader may list the units.</summary>
    [HttpGet("api/organization-units")]
    public Task<IActionResult> OrganizationUnits()
        => ReadAsync(SearchPermission, $"{_gatewayUrl}/api/platform/organization-units");

    [HttpGet("api/{employeeId:guid}")]
    public Task<IActionResult> GetEmployee(Guid employeeId)
        => ReadAsync(ViewPermission, $"{_gatewayUrl}/api/v1/hcm/employees/{employeeId:D}");

    [HttpGet("api/{employeeId:guid}/history")]
    public Task<IActionResult> GetEmployeeHistory(Guid employeeId, [FromQuery] int start = 0, [FromQuery] int length = 20)
        => ReadAsync(
            HistoryPermission,
            $"{_gatewayUrl}/api/v1/hcm/employees/{employeeId:D}/history?start={start}&length={length}");

    [HttpGet("requests/api/{draftSessionId:guid}/summary")]
    public Task<IActionResult> GetRequestSummary(Guid draftSessionId)
        => ReadAsync(ViewPermission, $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/summary");

    [HttpGet("requests/api/{draftSessionId:guid}/history")]
    public Task<IActionResult> GetRequestHistory(Guid draftSessionId, [FromQuery] int start = 0, [FromQuery] int length = 20)
        => ReadAsync(
            HistoryPermission,
            $"{_gatewayUrl}/api/v1/hcm/employees/drafts/{draftSessionId:D}/history?start={start}&length={length}");

    /// <summary>A screen read: the permission of the answer and the tenant-wide one, then the Gateway.</summary>
    private Task<IActionResult> ReadAsync(string permission, string targetUrl)
    {
        if (!HasPermission(permission) || !HasPermission(TenantWidePermission))
        {
            return Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status403Forbidden, new { message = "Permission denied." }));
        }

        return ProxyJsonGatewayAsync(HttpMethod.Get, targetUrl, readBody: false);
    }

    /// <summary>A change from a screen: the permission of the action and the tenant-wide one, then the body as sent.</summary>
    private Task<IActionResult> WriteAsync(string permission, string targetUrl, HttpMethod? method = null)
    {
        if (!HasPermission(permission) || !HasPermission(TenantWidePermission))
        {
            return Task.FromResult<IActionResult>(StatusCode(StatusCodes.Status403Forbidden, new { message = "Permission denied." }));
        }

        return ProxyJsonGatewayAsync(method ?? HttpMethod.Post, targetUrl, readBody: true);
    }

    private void RefuseUnless(string permission)
    {
        if (!HasPermission(permission) || !HasPermission(TenantWidePermission))
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
        }
    }

    private async Task<IActionResult> ProxyJsonGatewayAsync(HttpMethod method, string targetUrl, bool readBody)
    {
        // The answers carry personal data: no browser and no proxy between keeps a copy of them.
        Response.Headers.CacheControl = "no-store";
        if (!TryCreateTenantRequest(method, targetUrl, out var request))
        {
            return Unauthorized(new { message = "Unauthorized" });
        }

        try
        {
            using (request)
            {
                if (readBody)
                {
                    using var reader = new StreamReader(Request.Body, Encoding.UTF8);
                    var body = await reader.ReadToEndAsync(HttpContext.RequestAborted);
                    request.Content = new StringContent(body, Encoding.UTF8, Request.ContentType ?? "application/json");
                }

                if (Request.Headers.TryGetValue("If-Match", out var ifMatch))
                {
                    request.Headers.TryAddWithoutValidation("If-Match", ifMatch.ToArray());
                }

                var client = _httpClientFactory.CreateClient();
                using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, HttpContext.RequestAborted);
                var content = await response.Content.ReadAsStringAsync(HttpContext.RequestAborted);
                if ((int)response.StatusCode >= StatusCodes.Status500InternalServerError)
                {
                    // The path only: a query carries what the reader searched for.
                    _logger.LogError(
                        "HCM proxy got {StatusCode} for {Method} {Path}.", (int)response.StatusCode, method, PathOf(targetUrl));
                }

                return new ContentResult
                {
                    Content = content,
                    ContentType = response.Content.Headers.ContentType?.ToString() ?? "application/json",
                    StatusCode = (int)response.StatusCode
                };
            }
        }
        catch (OperationCanceledException) when (HttpContext.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // No exception object: its text can carry the whole address, query included.
            _logger.LogError("HCM proxy failed for {Method} {Path}: {ErrorType}.", method, PathOf(targetUrl), ex.GetType().Name);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "HCM draft dependency unavailable." });
        }
    }

    private bool TryCreateTenantRequest(HttpMethod method, string targetUrl, out HttpRequestMessage request)
    {
        request = new HttpRequestMessage(method, targetUrl);
        var token = Diten.Web.Services.Auth.AuthTokenCookies.GetAccessToken(Request) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token) || !TryResolveTenantId(token, out var tenantId))
        {
            request.Dispose();
            request = null!;
            return false;
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.TryAddWithoutValidation(TenantHeaderName, tenantId.ToString("D"));
        request.Headers.TryAddWithoutValidation(CorrelationHeaderName, ResolveCorrelationId());
        if (Request.Headers.TryGetValue("Accept-Language", out var acceptLanguage))
        {
            request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage.ToString());
        }

        return true;
    }

    /// <summary>The company is looked up and checked only by the hiring form, so it needs the form's permission too.</summary>
    private bool CanChooseLegalEntity() => HasPermission(DraftPermission) && HasPermission(LegalEntityReadPermission);

    private bool HasPermission(string permission) => PermissionClaims.HasPermission(User, permission);

    private string ResolveCorrelationId()
    {
        if (Request.Headers.TryGetValue(CorrelationHeaderName, out var correlationId) &&
            !string.IsNullOrWhiteSpace(correlationId.ToString()))
        {
            return correlationId.ToString();
        }

        return HttpContext.TraceIdentifier;
    }

    private static bool TryResolveTenantId(string token, out Guid tenantId)
    {
        tenantId = Guid.Empty;
        try
        {
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var claimValue = FindClaim(jwt.Claims, "tenant_id", "tenantId");
            return Guid.TryParse(claimValue, out tenantId) && tenantId != Guid.Empty && jwt.ValidTo > DateTime.UtcNow;
        }
        catch
        {
            return false;
        }
    }

    private static string? FindClaim(IEnumerable<Claim> claims, params string[] claimTypes)
    {
        foreach (var claimType in claimTypes)
        {
            var value = claims.FirstOrDefault(claim =>
                string.Equals(claim.Type, claimType, StringComparison.OrdinalIgnoreCase) ||
                claim.Type.EndsWith($"/{claimType}", StringComparison.OrdinalIgnoreCase))?.Value;

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }
        }

        return null;
    }

    private static string PathOf(string targetUrl)
    {
        var end = targetUrl.IndexOf('?', StringComparison.Ordinal);
        var address = end < 0 ? targetUrl : targetUrl[..end];
        return Uri.TryCreate(address, UriKind.Absolute, out var uri) ? uri.AbsolutePath : string.Empty;
    }

    private static string BuildQuery(IEnumerable<KeyValuePair<string, string?>> parameters)
    {
        var pairs = parameters
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
            .Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}")
            .ToArray();

        return pairs.Length == 0 ? string.Empty : $"?{string.Join("&", pairs)}";
    }
}
