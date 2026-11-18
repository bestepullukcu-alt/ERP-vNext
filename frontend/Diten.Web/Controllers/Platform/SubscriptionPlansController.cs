using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace Diten.Web.Controllers.Platform;

[Route("Platform/SubscriptionPlans")]
public sealed class SubscriptionPlansController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
    private readonly IStringLocalizer<Diten.Web.Views.Platform.SubscriptionPlans.SubscriptionPlansIndex> _localizer;
    private readonly ILogger<SubscriptionPlansController> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public SubscriptionPlansController(
        HttpClient httpClient,
        IConfiguration configuration,
        IStringLocalizer<SharedResource> sharedLocalizer,
        IStringLocalizer<Diten.Web.Views.Platform.SubscriptionPlans.SubscriptionPlansIndex> localizer,
        ILogger<SubscriptionPlansController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"] ?? "http://localhost:5000";
        _sharedLocalizer = sharedLocalizer;
        _localizer = localizer;
        _logger = logger;
    }

    [HttpGet("")]
    public IActionResult Index() => View("~/Views/Platform/SubscriptionPlans/Index.cshtml");

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        await LoadCurrencyOptionsAsync();
        // MOD-0040-FU02 DL-4 — the code is optional on create; the placeholder is the code the service suggests now.
        var model = new SubscriptionPlanEditViewModel { SuggestedCode = await LoadSuggestedCodeAsync() };
        return View("~/Views/Platform/SubscriptionPlans/Create.cshtml", model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] SubscriptionPlanEditViewModel model)
    {
        // Not posted: read again so a redisplayed form still shows the suggestion.
        model.SuggestedCode = await LoadSuggestedCodeAsync();
        if (!ModelState.IsValid)
        {
            await LoadCurrencyOptionsAsync(model.Currency);
            return View("~/Views/Platform/SubscriptionPlans/Create.cshtml", model);
        }

        SyncDefaultQuotasJson(model);
        if (!TryValidateQuotas(model))
        {
            await LoadCurrencyOptionsAsync(model.Currency);
            return View("~/Views/Platform/SubscriptionPlans/Create.cshtml", model);
        }

        AddAuthHeader();
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_gatewayUrl}/api/platform/subscription-plans", ToPayload(model), _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                var created = await response.Content.ReadFromJsonAsync<GatewayResponse<Guid>>(_jsonOptions);
                var planId = created?.Data ?? Guid.Empty;
                if (planId != Guid.Empty && model.IsActive)
                {
                    var entitlementResult = await SaveEntitlementsAsync(planId, model.EntitlementMappingsJson);
                    if (!entitlementResult.Succeeded)
                    {
                        TempData["ErrorMessage"] = string.Join(" ", entitlementResult.Errors);
                        return RedirectToAction(nameof(Edit), new { id = planId });
                    }
                }

                TempData["SuccessMessage"] = _sharedLocalizer["RecordCreated"].Value;
                return RedirectToAction(nameof(Index));
            }

            AddGatewayErrorsToModelState(await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SubscriptionPlans create failed.");
            ModelState.AddModelError(string.Empty, _sharedLocalizer["GatewayError"].Value);
        }

        await LoadCurrencyOptionsAsync(model.Currency);
        return View("~/Views/Platform/SubscriptionPlans/Create.cshtml", model);
    }

    [HttpGet("Edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var detail = await LoadApiModelAsync(id);
        if (detail is null)
        {
            TempData["ErrorMessage"] = _sharedLocalizer["GatewayError"].Value;
            return RedirectToAction(nameof(Index));
        }

        var model = ToEditModel(detail);
        await ApplyCodeHistoryAsync(model, id);
        await LoadCurrencyOptionsAsync(model.Currency);
        return View("~/Views/Platform/SubscriptionPlans/Edit.cshtml", model);
    }

    [HttpPost("Edit/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [FromForm] SubscriptionPlanEditViewModel model)
    {
        model.Id = id;
        // Not posted: read again so a redisplayed edit form still draws the code history (or the legacy-code note).
        await ApplyCodeHistoryAsync(model, id);
        if (string.IsNullOrWhiteSpace(model.Code))
        {
            // F-2 — an update without a code is refused by the server as before; the form says so first.
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.Code), _sharedLocalizer["FieldRequired"].Value);
        }

        if (!ModelState.IsValid)
        {
            await LoadCurrencyOptionsAsync(model.Currency);
            return View("~/Views/Platform/SubscriptionPlans/Edit.cshtml", model);
        }

        SyncDefaultQuotasJson(model);
        if (!TryValidateQuotas(model))
        {
            await LoadCurrencyOptionsAsync(model.Currency);
            return View("~/Views/Platform/SubscriptionPlans/Edit.cshtml", model);
        }

        AddAuthHeader();
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{_gatewayUrl}/api/platform/subscription-plans/{id}", ToPayload(model), _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                var entitlementResult = model.IsActive
                    ? await SaveEntitlementsAsync(id, model.EntitlementMappingsJson)
                    : EntitlementSaveResult.Success();
                if (!entitlementResult.Succeeded)
                {
                    AddGatewayErrorsToModelState(entitlementResult.Errors);
                    await LoadCurrencyOptionsAsync(model.Currency);
                    return View("~/Views/Platform/SubscriptionPlans/Edit.cshtml", model);
                }

                TempData["SuccessMessage"] = _sharedLocalizer["RecordUpdated"].Value;
                return RedirectToAction(nameof(Index));
            }

            AddGatewayErrorsToModelState(await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SubscriptionPlans edit failed for {SubscriptionPlanId}.", id);
            ModelState.AddModelError(string.Empty, _sharedLocalizer["GatewayError"].Value);
        }

        await LoadCurrencyOptionsAsync(model.Currency);
        return View("~/Views/Platform/SubscriptionPlans/Edit.cshtml", model);
    }

    [HttpGet("api")]
    public Task<IActionResult> ListProxy()
    {
        var targetUrl = $"{_gatewayUrl}/api/platform/subscription-plans{Request.QueryString}";
        return ProxyGatewayAsync(HttpMethod.Get, targetUrl);
    }

    [HttpGet("api/summary")]
    public Task<IActionResult> SummaryProxy()
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/subscription-plans/summary");
    }

    [HttpGet("api/{id:guid}")]
    public Task<IActionResult> DetailProxy(Guid id)
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/subscription-plans/{id}");
    }

    [HttpGet("api/{id:guid}/features")]
    public Task<IActionResult> PlanFeaturesProxy(Guid id)
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/subscription-plans/{id}/features");
    }

    [HttpPut("api/{id:guid}/features")]
    public Task<IActionResult> UpdatePlanFeaturesProxy(Guid id)
    {
        return ProxyGatewayAsync(HttpMethod.Put, $"{_gatewayUrl}/api/platform/subscription-plans/{id}/features", readBody: true);
    }

    [HttpGet("api/features/catalog")]
    public Task<IActionResult> FeatureCatalogProxy()
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/subscription-features{Request.QueryString}");
    }

    [HttpGet("api/features/categories")]
    public Task<IActionResult> FeatureCategoriesProxy()
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/feature-categories{Request.QueryString}");
    }

    [HttpGet("api/module-catalog")]
    public Task<IActionResult> ModuleCatalogProxy()
    {
        return ProxyGatewayAsync(HttpMethod.Get, $"{_gatewayUrl}/api/platform/module-catalog{Request.QueryString}");
    }

    [HttpPost("api/{id:guid}/activate")]
    public Task<IActionResult> ActivateProxy(Guid id)
    {
        return ProxyGatewayAsync(HttpMethod.Post, $"{_gatewayUrl}/api/platform/subscription-plans/{id}/activate");
    }

    [HttpPost("api/{id:guid}/deactivate")]
    public Task<IActionResult> DeactivateProxy(Guid id)
    {
        return ProxyGatewayAsync(HttpMethod.Post, $"{_gatewayUrl}/api/platform/subscription-plans/{id}/deactivate");
    }

    private async Task<SubscriptionPlanDetailApiModel?> LoadApiModelAsync(Guid id)
    {
        AddAuthHeader();
        var response = await _httpClient.GetAsync($"{_gatewayUrl}/api/platform/subscription-plans/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var payload = await response.Content.ReadFromJsonAsync<GatewayResponse<SubscriptionPlanDetailApiModel>>(_jsonOptions);
        return payload?.Data;
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — the system code a new plan would get if none is typed (<c>PLN-…</c>): a suggestion, never
    /// reserved. Null when it could not be read — the form then shows no placeholder and the code stays optional.
    /// </summary>
    private async Task<string?> LoadSuggestedCodeAsync()
    {
        AddAuthHeader();
        try
        {
            var response = await _httpClient.GetAsync($"{_gatewayUrl}/api/platform/subscription-plans/code-preview");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var payload = await response.Content.ReadFromJsonAsync<GatewayResponse<CodePreviewApiModel>>(_jsonOptions);
            return string.IsNullOrWhiteSpace(payload?.Data?.SuggestedCode) ? null : payload!.Data!.SuggestedCode;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Subscription plan code preview could not be read; no placeholder is shown.");
            return null;
        }
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — the plan's code history onto the model: the rows, or — 404 <c>RECORD_CODE_NOT_ASSIGNED</c> —
    /// the fact that its code was given before the record-code service (the seeded plans included). Such a code CAN be
    /// changed (F-1 c): the screen shows the legacy note in place of the table, and the input stays editable.
    /// </summary>
    private async Task ApplyCodeHistoryAsync(SubscriptionPlanEditViewModel model, Guid id)
    {
        AddAuthHeader();
        try
        {
            var response = await _httpClient.GetAsync($"{_gatewayUrl}/api/platform/subscription-plans/{id}/code-history");
            GatewayResponse<List<PlanCodeHistoryRow>>? payload = null;
            try
            {
                payload = await response.Content.ReadFromJsonAsync<GatewayResponse<List<PlanCodeHistoryRow>>>(_jsonOptions);
            }
            catch (Exception ex) when (ex is JsonException or NotSupportedException)
            {
                // Not the Platform envelope: neither rows nor the legacy answer.
            }

            if (response.IsSuccessStatusCode)
            {
                model.CodeHistory = payload?.Data ?? [];
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound && payload?.ReasonCode == "RECORD_CODE_NOT_ASSIGNED")
            {
                model.CodeIsLegacy = true;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Subscription plan code history could not be read for {SubscriptionPlanId}.", id);
        }
    }

    private async Task LoadCurrencyOptionsAsync(string? selectedCurrency = null)
    {
        var currencies = await LoadCurrencyLookupAsync();
        var normalizedSelected = selectedCurrency?.Trim().ToUpperInvariant();
        ViewData["CurrencyOptions"] = currencies
            .OrderBy(x => x.Name)
            .Select(x => new SelectListItem
            {
                Value = x.Code,
                Text = $"{x.Code} - {x.Name}",
                Selected = string.Equals(x.Code, normalizedSelected, StringComparison.OrdinalIgnoreCase)
            })
            .ToList();
    }

    private async Task<List<CurrencyLookupApiModel>> LoadCurrencyLookupAsync()
    {
        try
        {
            AddAuthHeader();
            var response = await _httpClient.GetAsync($"{_gatewayUrl}/api/lookups/currencies");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Currency lookups returned {StatusCode} for SubscriptionPlans form.", (int)response.StatusCode);
                return [];
            }

            var content = await response.Content.ReadAsStringAsync();
            var currencies = DeserializeCurrencyLookup(content);
            if (currencies is { Count: > 0 })
            {
                return currencies
                    .Where(x => !string.IsNullOrWhiteSpace(x.Code))
                    .Select(x =>
                    {
                        var code = x.Code.Trim().ToUpperInvariant();
                        return x with
                        {
                            Code = code,
                            Value = string.IsNullOrWhiteSpace(x.Value) ? code : x.Value.Trim()
                        };
                    })
                    .ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Currency lookups could not be loaded for SubscriptionPlans form.");
        }

        return [];
    }

    private List<CurrencyLookupApiModel> DeserializeCurrencyLookup(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return [];
        }

        using var document = JsonDocument.Parse(content);
        if (document.RootElement.ValueKind == JsonValueKind.Array)
        {
            return JsonSerializer.Deserialize<List<CurrencyLookupApiModel>>(document.RootElement.GetRawText(), _jsonOptions) ?? [];
        }

        if (document.RootElement.ValueKind == JsonValueKind.Object
            && (document.RootElement.TryGetProperty("data", out var data)
                || document.RootElement.TryGetProperty("Data", out data))
            && data.ValueKind == JsonValueKind.Array)
        {
            return JsonSerializer.Deserialize<List<CurrencyLookupApiModel>>(data.GetRawText(), _jsonOptions) ?? [];
        }

        return [];
    }

    private async Task<IActionResult> ProxyGatewayAsync(HttpMethod method, string targetUrl, string? jsonBody = null, bool readBody = false)
    {
        AddAuthHeader();
        using var request = new HttpRequestMessage(method, targetUrl);
        if (readBody)
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            jsonBody = await reader.ReadToEndAsync();
        }

        if (jsonBody is not null)
        {
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
        }

        var response = await _httpClient.SendAsync(request);
        if (Diten.Web.Controllers.ProxyAuthFailure.IsAuthFailure(response.StatusCode))
        {
            Diten.Web.Controllers.ProxyAuthFailure.ClearAuthCookies(Response);
            return StatusCode((int)response.StatusCode, Diten.Web.Controllers.ProxyAuthFailure.PlatformLoginPayload());
        }

        var content = await response.Content.ReadAsStringAsync();
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";
        return new ContentResult
        {
            Content = content,
            ContentType = contentType,
            StatusCode = (int)response.StatusCode
        };
    }

    private void AddAuthHeader()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        var token = Diten.Web.Services.Auth.AuthTokenCookies.GetAccessToken(Request);
        if (!string.IsNullOrWhiteSpace(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (_httpClient.DefaultRequestHeaders.Contains("X-Tenant-Id"))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Tenant-Id");
        }
    }

    private async Task<EntitlementSaveResult> SaveEntitlementsAsync(Guid planId, string? mappingsJson)
    {
        if (string.IsNullOrWhiteSpace(mappingsJson))
        {
            return EntitlementSaveResult.Success();
        }

        PlanFeatureMappingsPayload? payload;
        try
        {
            var mappings = JsonSerializer.Deserialize<List<PlanFeatureMappingPayload>>(mappingsJson, _jsonOptions);
            payload = new PlanFeatureMappingsPayload
            {
                Mappings = mappings?
                    .Where(x => x.FeatureDefinitionId != Guid.Empty)
                    .GroupBy(x => x.FeatureDefinitionId)
                    .Select(x => x.Last())
                    .ToList() ?? []
            };
        }
        catch
        {
            return EntitlementSaveResult.Failure([_sharedLocalizer["ValidationFailed"].Value]);
        }

        if (payload.Mappings.Count == 0)
        {
            return EntitlementSaveResult.Success();
        }

        try
        {
            AddAuthHeader();
            var response = await _httpClient.PutAsJsonAsync($"{_gatewayUrl}/api/platform/subscription-plans/{planId}/features", payload, _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                return EntitlementSaveResult.Success();
            }

            return EntitlementSaveResult.Failure(await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SubscriptionPlans entitlement save failed for {SubscriptionPlanId}.", planId);
            return EntitlementSaveResult.Failure([_sharedLocalizer["GatewayError"].Value]);
        }
    }

    private void AddGatewayErrorsToModelState(IEnumerable<string> errors)
    {
        foreach (var error in errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — the record-code service's refusals, said in the reader's language: a mapped
    /// <c>reason_code</c> shows its resx sentence and never the service's English one. An unmapped code falls through to
    /// today's behaviour.
    /// </summary>
    private static readonly Dictionary<string, string> ReasonCodeMessages = new(StringComparer.Ordinal)
    {
        ["RECORD_CODE_REASON_REQUIRED"] = "RecordCodeReasonRequired",
        ["RECORD_CODE_MANUAL_FORMAT_INVALID"] = "RecordCodeManualFormatInvalid",
        ["RECORD_CODE_PATTERN_RESERVED"] = "RecordCodePatternReserved",
        ["RECORD_CODE_TAKEN"] = "RecordCodeTaken",
        ["RECORD_CODE_ALREADY_ASSIGNED"] = "RecordCodeAlreadyAssigned",
        ["RECORD_CODE_CONFLICT"] = "RecordCodeConflict",
        ["RECORD_CODE_LOCKED"] = "RecordCodeLocked",
        ["RECORD_CODE_UNCHANGED"] = "RecordCodeUnchanged",
        ["RECORD_CODE_IMMUTABLE"] = "RecordCodeImmutable",
        ["RECORD_CODE_COLLISION"] = "RecordCodeCollision",
        ["RECORD_CODE_NOT_ASSIGNED"] = "RecordCodeNotAssigned",
        ["RECORD_CODE_REQUEST_INVALID"] = "RecordCodeRequestInvalid",
        ["RECORD_CODE_PERMISSION_MISSING"] = "RecordCodePermissionMissing",
        ["RECORD_CODE_FORBIDDEN"] = "RecordCodeForbidden",
        ["RECORD_CODE_UNAVAILABLE"] = "RecordCodeUnavailable"
    };

    private async Task<List<string>> ExtractGatewayErrorsAsync(HttpResponseMessage response)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<GatewayResponse<object>>(_jsonOptions);
            if (payload?.ReasonCode is { } reasonCode && ReasonCodeMessages.TryGetValue(reasonCode, out var key))
            {
                return [_localizer[key].Value];
            }

            if (payload?.Errors.Count > 0)
            {
                return payload.Errors;
            }
        }
        catch { }

        var raw = await response.Content.ReadAsStringAsync();
        return [string.IsNullOrWhiteSpace(raw) ? _sharedLocalizer["GatewayError"].Value : raw];
    }

    private static SubscriptionPlanEditViewModel ToEditModel(SubscriptionPlanDetailApiModel model) => new()
    {
        Id = model.Id,
        Code = model.Code,
        Name = model.Name,
        Description = model.Description,
        IsActive = model.IsActive,
        IsDefault = model.IsDefault,
        SortOrder = model.SortOrder,
        PriceMonthly = model.PriceMonthly,
        PriceYearly = model.PriceYearly,
        Currency = model.Currency,
        IsTrialPlan = model.IsTrialPlan,
        TrialDurationDays = model.TrialDurationDays,
        DefaultQuotasJson = model.DefaultQuotasJson,
        UsersMax = GetQuota(model.DefaultQuotas, QuotaKeys.UsersMax),
        StorageGbMax = GetQuota(model.DefaultQuotas, QuotaKeys.StorageGbMax),
        ApiCallsPerMonth = GetQuota(model.DefaultQuotas, QuotaKeys.ApiCallsPerMonth),
        ModulesMax = GetQuota(model.DefaultQuotas, QuotaKeys.ModulesMax),
        IncludedFeaturesText = model.IncludedFeaturesText,
        IncludedModuleKeysText = model.IncludedModuleKeysText
    };

    private static SubscriptionPlanSavePayload ToPayload(SubscriptionPlanEditViewModel model) => new()
    {
        // MOD-0040-FU02 DL-4 — a blank code is sent as null (create: the service gives PLN-…; update: the server refuses
        // it as before). The reason travels only with a code: on create with the typed one, on update when it changes.
        Code = string.IsNullOrWhiteSpace(model.Code) ? null : model.Code,
        CodeReason = string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.CodeReason) ? null : model.CodeReason,
        Name = model.Name,
        Description = model.Description,
        IsActive = model.IsActive,
        IsDefault = model.IsDefault,
        SortOrder = model.SortOrder,
        PriceMonthly = model.PriceMonthly,
        PriceYearly = model.PriceYearly,
        Currency = model.Currency,
        IsTrialPlan = model.IsTrialPlan,
        TrialDurationDays = model.TrialDurationDays,
        DefaultQuotas = ParseQuotas(model.DefaultQuotasJson),
        IncludedFeatures = SplitLines(model.IncludedFeaturesText),
        IncludedModuleKeys = SplitLines(model.IncludedModuleKeysText)
    };

    private static IReadOnlyDictionary<string, decimal>? ParseQuotas(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            return dict is null || dict.Count == 0 ? null : dict;
        }
        catch
        {
            return null;
        }
    }

    private void SyncDefaultQuotasJson(SubscriptionPlanEditViewModel model)
    {
        if (model.UsersMax is < 0 || model.StorageGbMax is < 0 || model.ApiCallsPerMonth is < 0 || model.ModulesMax is < 0)
        {
            return;
        }

        var quotas = new Dictionary<string, decimal>();
        AddQuota(quotas, QuotaKeys.UsersMax, model.UsersMax);
        AddQuota(quotas, QuotaKeys.StorageGbMax, model.StorageGbMax);
        AddQuota(quotas, QuotaKeys.ApiCallsPerMonth, model.ApiCallsPerMonth);
        AddQuota(quotas, QuotaKeys.ModulesMax, model.ModulesMax);
        model.DefaultQuotasJson = quotas.Count == 0
            ? null
            : JsonSerializer.Serialize(quotas, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }

    private bool TryValidateQuotas(SubscriptionPlanEditViewModel model)
    {
        var valid = true;
        if (model.UsersMax is < 0)
        {
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.UsersMax), _sharedLocalizer["ValidationFailed"].Value);
            valid = false;
        }

        if (model.StorageGbMax is < 0)
        {
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.StorageGbMax), _sharedLocalizer["ValidationFailed"].Value);
            valid = false;
        }

        if (model.ApiCallsPerMonth is < 0)
        {
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.ApiCallsPerMonth), _sharedLocalizer["ValidationFailed"].Value);
            valid = false;
        }

        if (model.ModulesMax is < 0)
        {
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.ModulesMax), _sharedLocalizer["ValidationFailed"].Value);
            valid = false;
        }

        return valid && TryValidateQuotasJson(model.DefaultQuotasJson);
    }

    private bool TryValidateQuotasJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return true;
        }

        try
        {
            JsonSerializer.Deserialize<Dictionary<string, decimal>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
            return true;
        }
        catch
        {
            ModelState.AddModelError(nameof(SubscriptionPlanEditViewModel.DefaultQuotasJson), _sharedLocalizer["ValidationFailed"].Value);
            return false;
        }
    }

    private static void AddQuota(IDictionary<string, decimal> quotas, string key, decimal? value)
    {
        if (value.HasValue)
        {
            quotas[key] = value.Value;
        }
    }

    private static decimal? GetQuota(IReadOnlyDictionary<string, decimal>? quotas, string key)
    {
        if (quotas is null)
        {
            return null;
        }

        return quotas.TryGetValue(key, out var value) ? value : null;
    }

    private static IReadOnlyList<string> SplitLines(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return [];
        }

        return raw
            .Split(['\r', '\n', ','], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public sealed class SubscriptionPlanEditViewModel
    {
        public Guid? Id { get; set; }

        /// <summary>
        /// MOD-0040-FU02 DL-4 — optional on create (blank takes the system code), still required on edit (F-2). Nullable
        /// so the framework does not imply the requirement for the create form.
        /// </summary>
        public string? Code { get; set; } = string.Empty;

        /// <summary>Why a code was typed (create) or is being changed (edit); its length rule (10–500) is the server's.</summary>
        public string? CodeReason { get; set; }

        /// <summary>The code the service would give if none is typed — the create input's placeholder. Never posted.</summary>
        public string? SuggestedCode { get; set; }

        /// <summary>Every code the plan held, oldest first. Null when it could not be read. Never posted.</summary>
        public IReadOnlyList<PlanCodeHistoryRow>? CodeHistory { get; set; }

        /// <summary>The plan's code was given before the record-code service: no history yet, and it can still be changed.</summary>
        public bool CodeIsLegacy { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDefault { get; set; }
        public int? SortOrder { get; set; }
        public decimal? PriceMonthly { get; set; }
        public decimal? PriceYearly { get; set; }
        public string? Currency { get; set; }
        public bool IsTrialPlan { get; set; }
        public int? TrialDurationDays { get; set; }

        // Free-form text inputs for MVP; backend treats as structured dictionary/list.
        public string? DefaultQuotasJson { get; set; }
        public decimal? UsersMax { get; set; }
        public decimal? StorageGbMax { get; set; }
        public decimal? ApiCallsPerMonth { get; set; }
        public decimal? ModulesMax { get; set; }
        public string? IncludedFeaturesText { get; set; }
        public string? IncludedModuleKeysText { get; set; }
        public string? EntitlementMappingsJson { get; set; }
    }

    /// <summary>One row of a plan's code history as the record-code service returns it. Origin and status are CODE values.</summary>
    public sealed class PlanCodeHistoryRow
    {
        public string Code { get; set; } = string.Empty;
        public string? Origin { get; set; }
        public string? Status { get; set; }
        public string? Reason { get; set; }
        public DateTime ClaimedAtUtc { get; set; }
        public Guid ClaimedBy { get; set; }
        public DateTime? RetiredAtUtc { get; set; }
        public Guid? RetiredBy { get; set; }
        public string? ReplacedByCode { get; set; }
    }

    private sealed class CodePreviewApiModel
    {
        public string? SuggestedCode { get; init; }
        public bool IsReserved { get; init; }
    }

    private sealed class SubscriptionPlanSavePayload
    {
        public string? Code { get; init; }
        public string? CodeReason { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public bool IsActive { get; init; }
        public bool IsDefault { get; init; }
        public int? SortOrder { get; init; }
        public decimal? PriceMonthly { get; init; }
        public decimal? PriceYearly { get; init; }
        public string? Currency { get; init; }
        public bool IsTrialPlan { get; init; }
        public int? TrialDurationDays { get; init; }
        public IReadOnlyDictionary<string, decimal>? DefaultQuotas { get; init; }
        public IReadOnlyList<string> IncludedFeatures { get; init; } = [];
        public IReadOnlyList<string> IncludedModuleKeys { get; init; } = [];
    }

    private sealed class PlanFeatureMappingsPayload
    {
        public IReadOnlyList<PlanFeatureMappingPayload> Mappings { get; init; } = [];
    }

    private sealed class PlanFeatureMappingPayload
    {
        public Guid FeatureDefinitionId { get; init; }
        public string AvailabilityStatus { get; init; } = "NotAvailable";
        public DateTimeOffset? EffectiveFromUtc { get; init; }
        public DateTimeOffset? EffectiveToUtc { get; init; }
        public byte[]? RowVersion { get; init; }
    }

    private sealed record EntitlementSaveResult(bool Succeeded, IReadOnlyList<string> Errors)
    {
        public static EntitlementSaveResult Success() => new(true, []);
        public static EntitlementSaveResult Failure(IReadOnlyList<string> errors) => new(false, errors.Count == 0 ? [] : errors);
    }

    private sealed class SubscriptionPlanDetailApiModel
    {
        public Guid Id { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
        public bool IsActive { get; init; }
        public bool IsDefault { get; init; }
        public int SortOrder { get; init; }
        public decimal? PriceMonthly { get; init; }
        public decimal? PriceYearly { get; init; }
        public string? Currency { get; init; }
        public bool IsTrialPlan { get; init; }
        public int? TrialDurationDays { get; init; }
        public Dictionary<string, decimal>? DefaultQuotas { get; init; }
        public List<string>? IncludedFeatures { get; init; }
        public List<string>? IncludedModuleKeys { get; init; }

        public string DefaultQuotasJson => DefaultQuotas is null ? string.Empty : JsonSerializer.Serialize(DefaultQuotas, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        public string IncludedFeaturesText => IncludedFeatures is null ? string.Empty : string.Join(Environment.NewLine, IncludedFeatures);
        public string IncludedModuleKeysText => IncludedModuleKeys is null ? string.Empty : string.Join(Environment.NewLine, IncludedModuleKeys);
    }

    private sealed class GatewayResponse<T>
    {
        public bool IsSuccessful { get; init; }
        public T? Data { get; init; }
        public List<string> Errors { get; init; } = [];
        public int StatusCode { get; init; }

        /// <summary>The stable refusal code (MOD-0040-FU02 DL-4: mapped to a resx sentence by <c>ReasonCodeMessages</c>).</summary>
        [System.Text.Json.Serialization.JsonPropertyName("reason_code")]
        public string? ReasonCode { get; init; }
    }

    private sealed record CurrencyLookupApiModel(string Code, string Name, string? Value = null);

    private static class QuotaKeys
    {
        public const string UsersMax = "users.max";
        public const string StorageGbMax = "storage.gb.max";
        public const string ApiCallsPerMonth = "api.calls.per.month";
        public const string ModulesMax = "modules.max";
    }
}
