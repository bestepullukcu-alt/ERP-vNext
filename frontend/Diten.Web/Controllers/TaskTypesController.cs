using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.Web.Models;
using Diten.Web.Models.TaskTypes;
using Diten.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;

namespace Diten.Web.Controllers;

/// <summary>
/// DCP-005 slice 1 — the TASK TYPE management surface.
///
/// <para>A copy of <see cref="TaskFieldDefinitionsController"/>'s shape, deliberately: the two configuration
/// screens in this module have to read as one product, so the page flow (list → full-page create/edit →
/// details), the gateway plumbing and the error handling are the sibling's rather than re-invented.</para>
///
/// <para>Route lives UNDER Tasks so the surface it configures owns it.</para>
///
/// <para>⚠ <b>There is no Delete action here, and its absence is the design.</b> A type that has been used is
/// part of the identity of every task opened under it, so it is RETIRED — the same rule folders and controlled
/// documents follow, and the reason the server exposes no delete route either.</para>
/// </summary>
[Authorize]
[Route("Tasks/TaskTypes")]
public sealed class TaskTypesController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly string _gatewayUrl;
    private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
    private readonly IStringLocalizer<Diten.Web.Views.Tasks.TaskTypes.TaskTypesIndex> _localizer;
    private readonly ILogger<TaskTypesController> _logger;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public TaskTypesController(
        HttpClient httpClient,
        IConfiguration configuration,
        IStringLocalizer<SharedResource> sharedLocalizer,
        IStringLocalizer<Diten.Web.Views.Tasks.TaskTypes.TaskTypesIndex> localizer,
        ILogger<TaskTypesController> logger)
    {
        _httpClient = httpClient;
        _gatewayUrl = configuration["GatewayUrl"]
            ?? throw new InvalidOperationException("GatewayUrl configuration is required.");
        _sharedLocalizer = sharedLocalizer;
        _localizer = localizer;
        _logger = logger;
    }

    private const string ApiPath = "/api/v1/tasks/task-types";
    private const string ViewRoot = "~/Views/Tasks/TaskTypes";

    [HttpGet("")]
    public IActionResult Index() => View($"{ViewRoot}/Index.cshtml");

    [HttpGet("Create")]
    public async Task<IActionResult> Create()
    {
        var model = new TaskTypeEditViewModel();
        model.SystemOutcomes = await LoadSystemOutcomesAsync();
        await ApplyCodePreviewAsync(model);
        return View($"{ViewRoot}/Create.cshtml", model);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] TaskTypeEditViewModel model)
    {
        /*
         * ⚠ RELOADED ON EVERY RE-RENDER, not only on the first GET. The catalogue is not posted back — codes and
         * resource keys are code-owned — so a form redisplayed after a validation failure would lose its picker
         * and silently offer only custom outcomes. Same class of omission as the GroupDocumentsText rehydration.
         */
        model.SystemOutcomes = await LoadSystemOutcomesAsync();

        // MOD-0040-FU02 DL-4 — the code input's state is not posted either: it is read again, so a redisplayed form
        // still knows whether a typed code is demanded and what the placeholder is.
        await ApplyCodePreviewAsync(model);
        if (model.CodeRequired
            && (string.IsNullOrWhiteSpace(model.Code) || string.IsNullOrWhiteSpace(model.CodeReason)))
        {
            // Q-25 B — no group prefix, so no system code: the form asks for both before the server has to refuse.
            ModelState.AddModelError(string.Empty, _localizer["RecordCodeManualRequired"].Value);
        }

        if (!ModelState.IsValid)
            return View($"{ViewRoot}/Create.cshtml", model);

        if (!AddAuthHeaders())
        {
            ModelState.AddModelError(string.Empty, _sharedLocalizer["Unauthorized"].Value);
            return View($"{ViewRoot}/Create.cshtml", model);
        }

        try
        {
            var response = await _httpClient.PostAsJsonAsync($"{_gatewayUrl}{ApiPath}", ToCreatePayload(model), _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                // Kural 4 v2 (sahip 2026-09-15) — create never refuses for a document reason; the response is
                // 201 either way, and CARRIES whether it landed active.
                var payload = await response.Content.ReadFromJsonAsync<GatewayResponse<CreateTaskTypeResultApiModel>>(_jsonOptions);
                TempData["SuccessMessage"] = BuildCreateSuccessMessage(
                    payload?.Data,
                    _sharedLocalizer["RecordCreated"].Value,
                    _localizer["InfoTaskTypeSavedInactiveUnverified"].Value,
                    _localizer["InfoTaskTypeSavedInactiveBlockedDocuments"].Value);
                return RedirectToAction(nameof(Index));
            }

            AddGatewayErrorsToModelState(await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Task type create failed.");
            AddGatewayErrorsToModelState(BuildExceptionErrors(ex));
        }

        return View($"{ViewRoot}/Create.cshtml", model);
    }

    /// <summary>
    /// WP-DM-DCP005-KURAL4-UI-01 (sahip 2026-09-15) — create's own message picks itself from the SUCCESSFUL
    /// response body, not from a ModelState error: <see cref="CreateTaskTypeResultApiModel.IsActive"/> false
    /// means "saved, but look" — either specific documents blocked it, or the register could not be reached at
    /// all (<see cref="CreateTaskTypeResultApiModel.EffectivenessUnavailable"/>), and those are DIFFERENT
    /// sentences (one names the problem, the other says "try again"). Pure strings in, pure string out — no
    /// localizer dependency, so this is testable without standing up DI.
    /// </summary>
    internal static string BuildCreateSuccessMessage(
        CreateTaskTypeResultApiModel? data, string recordCreatedText, string unverifiedText, string blockedDocumentsText)
    {
        if (data is null || data.IsActive)
        {
            return recordCreatedText;
        }

        if (data.EffectivenessUnavailable)
        {
            return unverifiedText;
        }

        var blocking = data.BlockingDocuments is { Count: > 0 } ? string.Join(", ", data.BlockingDocuments) : null;
        return blocking is null ? blockedDocumentsText : $"{blockedDocumentsText} {blocking}";
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 (Q-25 B) — the code preview's answer, as the create form's state. Pure values in, pure value
    /// out (measured by reflection, like the payload builders):
    /// <list type="bullet">
    /// <item>409 <c>GROUP_PREFIX_MISSING</c> / <c>GROUP_PREFIX_MISMATCH</c> — no system code can be given: the code and
    /// its reason are REQUIRED, no placeholder, the <c>RecordCodeManualRequired</c> warning;</item>
    /// <item>200 — the code is optional and the suggested code is the placeholder;</item>
    /// <item>anything else (503, another refusal) — the code stays optional with no placeholder; the save shows the
    /// server's own answer.</item>
    /// </list>
    /// </summary>
    private static TaskTypeCodeFormState ToCodeFormState(int statusCode, string? reasonCode, string? suggestedCode)
    {
        if (statusCode == StatusCodes.Status409Conflict
            && reasonCode is "GROUP_PREFIX_MISSING" or "GROUP_PREFIX_MISMATCH")
        {
            return new TaskTypeCodeFormState(CodeRequired: true, Placeholder: null, WarningKey: "RecordCodeManualRequired");
        }

        return statusCode == StatusCodes.Status200OK && !string.IsNullOrWhiteSpace(suggestedCode)
            ? new TaskTypeCodeFormState(CodeRequired: false, Placeholder: suggestedCode, WarningKey: null)
            : new TaskTypeCodeFormState(CodeRequired: false, Placeholder: null, WarningKey: null);
    }

    /// <summary>Reads the code preview and writes its form state onto the model. A preview that cannot be read is "anything else".</summary>
    private async Task ApplyCodePreviewAsync(TaskTypeEditViewModel model)
    {
        var state = ToCodeFormState(0, null, null);
        if (AddAuthHeaders())
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_gatewayUrl}{ApiPath}/code-preview");
                var payload = await ReadEnvelopeAsync<TaskTypeCodePreviewApiModel>(response);
                state = ToCodeFormState((int)response.StatusCode, payload?.ReasonCode, payload?.Data?.SuggestedCode);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Task type code preview could not be read; the code stays optional with no placeholder.");
            }
        }

        model.CodeRequired = state.CodeRequired;
        model.SuggestedCode = state.Placeholder;
    }

    /// <summary>
    /// The type's code history onto the model: the rows, or — 404 <c>RECORD_CODE_NOT_ASSIGNED</c> — the fact that the code
    /// predates the record-code service. Anything else leaves both empty; the screen then draws neither.
    /// </summary>
    private async Task ApplyCodeHistoryAsync(TaskTypeEditViewModel model, Guid id)
    {
        if (!AddAuthHeaders())
            return;

        try
        {
            var response = await _httpClient.GetAsync($"{_gatewayUrl}{ApiPath}/{id}/code-history");
            var payload = await ReadEnvelopeAsync<List<TaskTypeCodeHistoryRow>>(response);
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
            _logger.LogWarning(ex, "Task type code history could not be read for {TaskTypeId}.", id);
        }
    }

    /// <summary>The Platform envelope of a response, success or refusal; null when the body is not one.</summary>
    private async Task<GatewayResponse<T>?> ReadEnvelopeAsync<T>(HttpResponseMessage response)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<GatewayResponse<T>>(_jsonOptions);
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// MOD-0040-FU02 DL-4 — the "change the code" section of the edit screen. A reasoned change is its own request: the
    /// ordinary edit below still sends the code read-only and the server still refuses a different one there.
    /// </summary>
    [HttpPost("Edit/{id:guid}/Code")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeCode(Guid id, [FromForm] TaskTypeCodeChangeForm form)
    {
        if (!AddAuthHeaders())
        {
            TempData["ErrorMessage"] = _sharedLocalizer["Unauthorized"].Value;
            return RedirectToAction(nameof(Edit), new { id });
        }

        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{_gatewayUrl}{ApiPath}/{id}/code", ToCodeChangePayload(form), _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = _sharedLocalizer["RecordUpdated"].Value;
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["ErrorMessage"] = string.Join(" ", await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Task type code change failed for {TaskTypeId}.", id);
            TempData["ErrorMessage"] = string.Join(" ", BuildExceptionErrors(ex));
        }

        return RedirectToAction(nameof(Edit), new { id });
    }

    /// <summary>The code change as the API reads it: the code and version the page was drawn with, the new code, the reason.</summary>
    private static object ToCodeChangePayload(TaskTypeCodeChangeForm form) => new
    {
        expectedCurrentCode = form.ExpectedCurrentCode ?? string.Empty,
        newCode = form.NewCode ?? string.Empty,
        reason = form.Reason ?? string.Empty,
        expectedVersion = form.ExpectedVersion
    };

    [HttpGet("Edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id)
    {
        var detail = await LoadApiModelAsync(id);
        if (detail is not null)
        {
            detail.SystemOutcomes = await LoadSystemOutcomesAsync();
            await ApplyCodeHistoryAsync(detail, id);
        }

        if (detail is null)
        {
            TempData["ErrorMessage"] = _sharedLocalizer["GatewayError"].Value;
            return RedirectToAction(nameof(Index));
        }

        return View($"{ViewRoot}/Edit.cshtml", detail);
    }

    [HttpGet("Details/{id:guid}")]
    public async Task<IActionResult> Details(Guid id)
    {
        var detail = await LoadApiModelAsync(id);
        if (detail is null)
        {
            TempData["ErrorMessage"] = _sharedLocalizer["GatewayError"].Value;
            return RedirectToAction(nameof(Index));
        }

        await ApplyCodeHistoryAsync(detail, id);
        return View($"{ViewRoot}/Details.cshtml", detail);
    }

    [HttpPost("Edit/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [FromForm] TaskTypeEditViewModel model)
    {
        model.Id = id;
        model.SystemOutcomes = await LoadSystemOutcomesAsync();
        // Not posted: read again so a redisplayed edit form still draws its code section the same way.
        await ApplyCodeHistoryAsync(model, id);
        if (!ModelState.IsValid)
            return View($"{ViewRoot}/Edit.cshtml", model);

        if (!AddAuthHeaders())
        {
            ModelState.AddModelError(string.Empty, _sharedLocalizer["Unauthorized"].Value);
            return View($"{ViewRoot}/Edit.cshtml", model);
        }

        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{_gatewayUrl}{ApiPath}/{id}", ToUpdatePayload(model), _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = _sharedLocalizer["RecordUpdated"].Value;
                return RedirectToAction(nameof(Index));
            }

            AddGatewayErrorsToModelState(await ExtractGatewayErrorsAsync(response));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Task type edit failed for {DefinitionId}.", id);
            AddGatewayErrorsToModelState(BuildExceptionErrors(ex));
        }

        return View($"{ViewRoot}/Edit.cshtml", model);
    }

    private async Task<TaskTypeEditViewModel?> LoadApiModelAsync(Guid id)
    {
        if (!AddAuthHeaders())
            return null;

        var response = await _httpClient.GetAsync($"{_gatewayUrl}{ApiPath}/{id}");
        if (!response.IsSuccessStatusCode)
            return null;

        var payload = await response.Content
            .ReadFromJsonAsync<GatewayResponse<TaskTypeEditViewModel>>(_jsonOptions);

        /*
         * ⚠ THE TEXTAREA HAS TO BE REHYDRATED FROM THE LIST, and leaving this out was silent data loss.
         *
         * The API answers with `groupDocuments` (a list); the form edits `groupDocumentsText` (one UID per
         * line). Nothing derived the second from the first, so the edit form opened EMPTY on a type that had
         * governing documents — and the save is a full replace, so pressing Save without touching the field
         * deleted them. No error, no diff, 302 and a success message. FOUND LIVE on 2026-08-26 while setting up
         * slice 3, on a type carrying two documents.
         *
         * Same shape as the BL-024 field-preservation defect: the write path was right, the READ path never
         * handed it what it needed to preserve.
         */
        if (payload?.Data is { } model)
        {
            if (model.GroupDocuments is { Count: > 0 })
            {
                model.GroupDocumentsText = string.Join(Environment.NewLine, model.GroupDocuments);
            }

            /*
             * ⚠ A JSON `null` OVERWRITES A PROPERTY INITIALISER — it does not leave the default in place.
             *
             * The API emits the dictionary as a list and never as null, so this looks unnecessary today. It is
             * not: `TaskTypeDto.ClosureOutcomes` is a NULLABLE parameter, so one older service, one cached
             * response or one future change that omits it would deserialize null onto this list — and the form
             * enumerates it unconditionally. That is a 500 on the edit screen for a field the user never touched.
             *
             * Empty is also the honest reading: a type with no dictionary asks nothing when a task closes.
             */
            model.ClosureOutcomes ??= [];
        }

        return payload?.Data;
    }

    /// <summary>
    /// The SYSTEM closure outcomes the picker offers.
    ///
    /// <para><b>An empty list is a DEGRADED form, not a broken one.</b> If the gateway cannot answer, the editor
    /// still opens and still saves — the administrator simply gets no system outcomes to pick from and can only
    /// write their own. Refusing to render the page would take away the type's OTHER fields over a list that is
    /// optional by design; the log line says what was lost.</para>
    /// </summary>
    private async Task<IReadOnlyList<TaskTypeClosureOutcomeViewModel>> LoadSystemOutcomesAsync()
    {
        if (!AddAuthHeaders())
        {
            return [];
        }

        try
        {
            var response = await _httpClient.GetAsync($"{_gatewayUrl}{ApiPath}/closure-outcome-catalog");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Closure outcome catalogue unavailable ({Status}); the type editor offers custom outcomes only.",
                    (int)response.StatusCode);
                return [];
            }

            var payload = await response.Content
                .ReadFromJsonAsync<GatewayResponse<List<TaskTypeClosureOutcomeViewModel>>>(_jsonOptions);
            return payload?.Data ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Closure outcome catalogue could not be read; offering custom outcomes only.");
            return [];
        }
    }

    /// <summary>
    /// The create payload. Documents arrive as one UID per line and are split here; the server de-duplicates
    /// and drops blanks, so a stray empty line is corrected rather than refused.
    /// </summary>
    private static object ToCreatePayload(TaskTypeEditViewModel model) => new
    {
        // MOD-0040-FU02 DL-4 — a blank code is sent as null (the service gives the system code); the reason travels
        // only with a typed code, because the server refuses a reason that comes with none.
        code = Nullable(model.Code),
        codeReason = string.IsNullOrWhiteSpace(model.Code) ? null : Nullable(model.CodeReason),
        name = model.Name,
        description = Nullable(model.Description),
        recordClass = model.RecordClass,
        gqmsDomain = Nullable(model.GqmsDomain),
        functionCode = Nullable(model.FunctionCode),
        isQualityEvent = model.IsQualityEvent,
        reviewMeetingRequirement = Nullable(model.ReviewMeetingRequirement),
        groupDocuments = SplitDocuments(model.GroupDocumentsText),
        localDocuments = (object?)null,
        closureOutcomes = ClosureOutcomesPayload(model),
        requiresDeliverableOnCompletion = model.RequiresDeliverableOnCompletion
    };

    /// <summary>
    /// The update payload DOES carry the code — and that is the opposite of the sibling's choice, on purpose.
    ///
    /// <para>The field definition omits its code so the form cannot even try to change it. A task type sends
    /// the one it displayed, and the server compares: a differing code is REFUSED with a message rather than
    /// silently discarded. The difference matters because a type's code is read aloud, printed on records and
    /// typed into the counterparty's spreadsheets — if a client ever does send a different one, the person
    /// needs to be told, not quietly ignored.</para>
    /// </summary>
    private static object ToUpdatePayload(TaskTypeEditViewModel model) => new
    {
        code = model.Code,
        name = model.Name,
        description = Nullable(model.Description),
        recordClass = model.RecordClass,
        gqmsDomain = Nullable(model.GqmsDomain),
        functionCode = Nullable(model.FunctionCode),
        isQualityEvent = model.IsQualityEvent,
        reviewMeetingRequirement = Nullable(model.ReviewMeetingRequirement),
        groupDocuments = SplitDocuments(model.GroupDocumentsText),
        localDocuments = (object?)null,
        closureOutcomes = ClosureOutcomesPayload(model),
        requiresDeliverableOnCompletion = model.RequiresDeliverableOnCompletion,
        // WP-PSS-MOD0024-TASK-TYPE-CONCURRENCY-01 (BL-375) — the version this SAME model was hydrated with on
        // the GET that drew this form (a hidden field, see TaskTypeEditViewModel.Version).
        expectedVersion = model.Version
    };

    /// <summary>
    /// The closure outcome dictionary — or NULL, meaning "do not touch it".
    ///
    /// <para>⚠ <b>THE NULL IS THE POINT, and getting it wrong deletes a tenant's configuration silently.</b> The
    /// API distinguishes the two on purpose: <c>null</c> is "not asking", <c>[]</c> is "clear it". An update is a
    /// FULL REPLACE everywhere else on this record, so before the form drew this section, sending <c>[]</c> would
    /// have wiped a dictionary on every save from this screen — a 302 and a success message, exactly like the
    /// <c>GroupDocumentsText</c> defect found live on 2026-08-26.</para>
    ///
    /// <para>So the answer comes from the FORM, not from the list being empty. The section posts a hidden marker
    /// when it renders; without it this returns null and the stored dictionary survives untouched. With it, the
    /// posted rows are the truth — including none of them, which is a real instruction to clear.</para>
    ///
    /// <para>Rows with no code are dropped rather than refused: a repeater's freshly added, never-filled row is a
    /// half-typed thought, not a validation failure. The server refuses a code it cannot accept.</para>
    /// </summary>
    private static object? ClosureOutcomesPayload(TaskTypeEditViewModel model)
    {
        if (!model.ClosureOutcomesSubmitted)
        {
            return null;
        }

        return (model.ClosureOutcomes ?? [])
            .Where(outcome => !string.IsNullOrWhiteSpace(outcome.Code))
            .Select((outcome, index) => new
            {
                code = outcome.Code,
                /*
                 * EXACTLY ONE LABEL SOURCE. A system row carries the resource key and no text; a tenant row
                 * carries text and no key. The server refuses both at once (OutcomeLabelAmbiguousMessage), so a
                 * row that somehow carried both is normalised HERE to the system half — the key is the stronger
                 * claim, because it is bound to a translation this product ships.
                 */
                labelResourceKey = Nullable(outcome.LabelResourceKey),
                labelText = string.IsNullOrWhiteSpace(outcome.LabelResourceKey)
                    ? Nullable(outcome.LabelText)
                    : null,
                disposition = outcome.Disposition,
                // ⭐ Read off THIS row. A global flag cannot express "Rejected asks why, Approved does not".
                requiresReason = outcome.RequiresReason,
                /*
                 * Fall back to the ROW'S POSITION when no explicit order was typed. The alternative — every row
                 * at 0 — makes the server's tie-breaker (code, alphabetical) the real order, so a list an
                 * administrator arranged deliberately would come back rearranged.
                 */
                sortOrder = outcome.SortOrder == 0 ? (index + 1) * 10 : outcome.SortOrder
            })
            .ToList();
    }

    /// <summary>One UID per line — the document PICKER is slice 2, and there is nothing to pick from yet.</summary>
    private static string[] SplitDocuments(string? text) => string.IsNullOrWhiteSpace(text)
        ? []
        : text.Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static string? Nullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private void AddGatewayErrorsToModelState(IEnumerable<string> errors)
    {
        foreach (var error in errors)
            ModelState.AddModelError(string.Empty, error);
    }

    private List<string> BuildExceptionErrors(Exception ex)
    {
        var message = ex.GetBaseException().Message;
        if (string.IsNullOrWhiteSpace(message))
            message = _sharedLocalizer["GatewayError"].Value;

        return [message];
    }

    /*
     * ── THE RULE, IN THE READER'S LANGUAGE (DCP-005 slice 1) ──────────────────────────────────────────
     *
     * MEASURED live: tampering with the read-only code field and submitting produced the server's refusal
     * verbatim — "A task type's code cannot be changed after it is created…" — in English, on a Turkish form.
     * The refusal was CORRECT; the sentence was not translatable.
     *
     * The service keeps its English message (a service holding seven translations of a rule is a second place
     * for the rule to live) and adds a STABLE CODE. This maps the code; an unmapped one falls through to the
     * server's own words rather than to silence, so a new rule is visibly untranslated instead of invisible.
     */
    private static readonly Dictionary<string, string> ReasonCodeMessages = new(StringComparer.Ordinal)
    {
        ["TASK_TYPE_CODE_IMMUTABLE"] = "ErrorCodeImmutable",
        ["TASK_TYPE_CODE_TAKEN"] = "ErrorCodeTaken",
        ["TASK_TYPE_CLASSIFICATION_INVALID"] = "ErrorClassificationInvalid",
        ["TASK_TYPE_FUNCTION_CODE_INVALID"] = "ErrorFunctionCodeInvalid",
        ["TASK_TYPE_REVIEW_MEETING_REQUIREMENT_INVALID"] = "ErrorReviewMeetingRequirementInvalid",
        // WP-PSS-MOD0024-TASK-TYPE-CONCURRENCY-01 (BL-375) — the SAME code TaskFieldDefinition's own edit gets
        // on a stale write (TaskReasonCodes.ConcurrencyConflict is not a new code, per YAPMA).
        ["TASK_CONCURRENCY_CONFLICT"] = "ErrorConcurrencyConflict",
        // WP-DM-DCP005-KURAL4-UI-01 (Kural 4 v2, sahip 2026-09-15) — reached ONLY from editing an ALREADY-ACTIVE
        // type's bound documents (create never fails with this code any more, and /active is a separate client-JS
        // surface — see index.js's OWN mapping of the identical wire code to a DIFFERENT sentence, "bu tür aktif
        // edilemez" vs. this edit-time "bu türe bağlanamaz"). Same reason code, two contexts, two sentences —
        // deliberately not one shared key, because "cannot activate" and "cannot attach to an active type" are
        // different facts to the reader even though the server answers both with task_type_enable_blocked_documents.
        ["task_type_enable_blocked_documents"] = "ErrorTaskTypeActiveDocumentBlocked",
        // Shared with index.js's own /active mapping — identical wording either way ("could not verify, try again"
        // is the same sentence whether it was activation or an edit that could not reach the register).
        ["task_type_enable_register_unavailable"] = "ErrorTaskTypeEnableRegisterUnavailable",
        // MOD-0040-FU02 DL-4 — the record-code service's refusals (create with / without a typed code, the reasoned
        // code change, the preview). Its English sentence is never shown for these.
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
        ["RECORD_CODE_UNAVAILABLE"] = "RecordCodeUnavailable",
        ["GROUP_PREFIX_MISSING"] = "RecordCodeGroupPrefixMissing",
        ["GROUP_PREFIX_MISMATCH"] = "RecordCodeGroupPrefixMismatch",
        ["RECORD_CODE_TENANT_NOT_ACTIVE"] = "RecordCodeTenantNotActive"
    };

    private async Task<List<string>> ExtractGatewayErrorsAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return [_sharedLocalizer["Unauthorized"].Value];

        try
        {
            var payload = await response.Content.ReadFromJsonAsync<GatewayResponse<object>>(_jsonOptions);
            if (payload?.ReasonCode is { } code && ReasonCodeMessages.TryGetValue(code, out var key))
                return [_localizer[key].Value];

            var errors = payload?.Errors?.Where(e => !string.IsNullOrWhiteSpace(e)).ToList();
            if (errors?.Count > 0)
                return errors;
        }
        catch { }

        // BL-398 — ASP.NET's OWN 400 (a body that never reached a handler) is a ProblemDetails, not the
        // Platform envelope; unread, its raw JSON was printed on the page. Shared reader, see
        // GatewayProblemDetailsReader.
        var raw = await response.Content.ReadAsStringAsync();
        if (GatewayProblemDetailsReader.TryReadErrors(raw, out var problemErrors))
            return problemErrors.Count > 0 ? problemErrors : [_sharedLocalizer["GatewayError"].Value];

        return [string.IsNullOrWhiteSpace(raw) ? _sharedLocalizer["GatewayError"].Value : raw];
    }

    private bool AddAuthHeaders()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        var token = Diten.Web.Services.Auth.AuthTokenCookies.GetAccessToken(Request);
        if (!string.IsNullOrWhiteSpace(token))
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (_httpClient.DefaultRequestHeaders.Contains("X-Tenant-Id"))
            _httpClient.DefaultRequestHeaders.Remove("X-Tenant-Id");

        var tenantId = GetTenantId();
        if (string.IsNullOrWhiteSpace(tenantId))
            return false;

        _httpClient.DefaultRequestHeaders.Add("X-Tenant-Id", tenantId);
        return true;
    }

    private string? GetTenantId() =>
        User.Claims.FirstOrDefault(x =>
            x.Type == "tenantId" ||
            x.Type == "tenant_id" ||
            x.Type.EndsWith("/tenantId", StringComparison.OrdinalIgnoreCase))?.Value;
}
