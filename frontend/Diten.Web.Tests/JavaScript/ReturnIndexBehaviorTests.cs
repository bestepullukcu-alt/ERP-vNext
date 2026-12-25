using System.Text.RegularExpressions;
using Xunit;

namespace Diten.Web.Tests.JavaScript;

// MOD-0186 Returns — static behaviour contract of index.js / index.l10n.js (pack §32.3–§32.9; RU-01…RU-03, RU-08…RU-10,
// RU-16…RU-21, RU-24, RU-29, RU-SCR-01…05). Runtime behaviour is covered by the Playwright scenarios for the Mac lane
// (Q65b). Built and run by R-2 (2026-10-04).
public sealed class ReturnIndexBehaviorTests
{
    private readonly string _script = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Returns/index.js");
    private readonly string _l10n = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Returns/index.l10n.js");

    private static readonly string[] PublishedCodes =
    [
        "INVALID_REQUEST", "RETURN_NOT_FOUND", "SHIPMENT_NOT_FOUND", "SHIPMENT_LINE_NOT_FOUND", "INVALID_RETURN_TRANSITION",
        "DISPOSITION_REQUIRED", "INVALID_RETURN_QUANTITY", "RETURN_QUANTITY_EXCEEDED", "RETURN_UOM_MISMATCH", "DUPLICATE_RETURN_LINE",
        "SHIPMENT_NOT_RETURNABLE", "IDEMPOTENCY_KEY_REUSED", "RETURN_SOURCE_CHANGED",
        "RETURN_SHIPMENT_ROOT_INVALID", "DEPENDENCY_RESPONSE_INVALID", "RETURN_SHIPMENT_ROOT_UNAVAILABLE",
        "REFERENCE_STATE_UNAVAILABLE", "DEPENDENCY_UNAVAILABLE", "PERSISTENCE_UNAVAILABLE", "INTERNAL_ERROR"
    ];

    [Fact]
    public void Uses_only_the_same_origin_adapter_and_no_browser_storage_or_timer()
    {
        Assert.Contains("const endpoint = '/SupplyChain/Returns/api';", _script);
        foreach (var forbidden in new[] { ":5000", ":5061", "/api/shipment-bundle", "Authorization", "X-Tenant-Id", "X-Legal-Entity-Id",
                     // R-2 (SHIPMENT-BUNDLE 3.2.0): legalEntityId is no longer forbidden here — it is the query
                     // key the page must send, since the company now arrives with the request. tenantId stays
                     // forbidden: the tenant is still read from the token alone and never from the page.
                     "tenantId", "lifecycleCorrelationId", "localStorage", "sessionStorage", "indexedDB", "document.cookie",
                     "setTimeout", "setInterval" })
        {
            Assert.DoesNotContain(forbidden, _script);
        }
    }

    [Fact]
    public void List_query_is_limited_to_shipmentId_and_single_status()
    {
        var sets = Regex.Matches(_script, @"params\.set\('(?<name>\w+)'").Select(m => m.Groups["name"].Value).ToHashSet();
        Assert.Equal(new HashSet<string> { "shipmentId", "status", "legalEntityId" }, sets);
        Assert.DoesNotContain("pageSize", _script);
        Assert.DoesNotContain("multiple", Read("frontend/Diten.Web/Views/SupplyChain/Returns/_Filter.cshtml"));
    }

    [Fact]
    public void Uses_bounded_datatables_v2_profile()
    {
        Assert.Contains("new DataTable(tableEl, window.DtDefaults.create({", _script);
        Assert.Contains("serverSide: false", _script);
        Assert.Contains("stateSave: false", _script);
        Assert.Contains("personalizationClient", _script);
        Assert.DoesNotContain("dt-checkboxes", _script);
        Assert.DoesNotContain("createCrudTable", _script); // no bulk wiring
        Assert.Contains("dt-export-collection-btn", _script); // export collection is filtered out
    }

    [Fact]
    public void Omits_unsupported_surfaces()
    {
        // r10 §35.3 / §35.5: the Details link and the receiving pickers are allowed now; the pickers go through this module's
        // own adapter (endpoint), never to an Inventory or Warehouse service path.
        foreach (var token in new[] { "method: 'DELETE'", "method: 'PUT'", "method: 'PATCH'", "/bulk", "/upload", "/import",
                     "js-edit-item", "delete-record", "/inventory", "/api/warehouse", "/api/locations", "remaining" })
        {
            Assert.DoesNotContain(token, _script);
        }
        Assert.Contains("`${endpoint}/warehouses", _script);
        Assert.Contains("`${endpoint}/locations?parentId=", _script);
        Assert.Contains("/SupplyChain/Returns/Details/", _script);
    }

    // RB-4: no UUID text input remains for the shipment on the form or the list filter (restoring one turns this red).
    [Fact]
    public void Rb4_No_uuid_text_input_remains_for_the_shipment()
    {
        var form = Read("frontend/Diten.Web/Views/SupplyChain/Returns/_CreateEditOffcanvas.cshtml");
        var filter = Read("frontend/Diten.Web/Views/SupplyChain/Returns/_Filter.cshtml");
        Assert.Matches("<select id=\"returnShipmentId\"", form);
        Assert.Matches("<select id=\"filterShipmentId\"", filter);
        Assert.DoesNotMatch("<input[^>]*id=\"(returnShipmentId|filterShipmentId)\"", form + filter);
        Assert.DoesNotContain("btnResolveShipment", form + _script);
    }

    // RB-6: the location stays disabled until a warehouse is chosen and is cleared whenever the warehouse changes.
    [Fact]
    public void Rb6_Location_is_cleared_and_disabled_with_the_warehouse()
    {
        Assert.Contains("window.jQuery(warehouse).on('change', resetLocation);", _script);
        Assert.Contains("if (location) { setOption(location, '', ''); location.disabled = !warehouse; }", _script);
        Assert.Contains("aria-required=\"true\" disabled></select>", Read("frontend/Diten.Web/Views/SupplyChain/Returns/Index.cshtml"));
    }

    // VER F-5: the customer column is always declared at one index and saved views store columns by name.
    [Fact]
    public void VerF5_Saved_views_store_columns_by_name_and_the_customer_column_never_moves()
    {
        Assert.Contains("{ data: 'customer', orderable: false, searchable: false, visible: permissions.canReadCustomers, render: renderCustomer },", _script);
        Assert.Contains("const VIEW_COLUMNS = ['rmaNumber', 'customer', 'shipmentId', 'status'];", _script);
        Assert.Contains("layout: 'r10',", _script);
        Assert.Contains("const named = view.layout === 'r10' && view.columns && typeof view.columns === 'object';", _script);
        Assert.DoesNotContain("columnVisibility:", _script);
    }

    // MOD-0186 r10 RB-24: no picker writes an id as option text; ids ride only in the option value. Rendering row.id (or
    // node.id) as text turns this red.
    [Fact]
    public void No_picker_shows_an_id_as_its_text()
    {
        var texts = System.Text.RegularExpressions.Regex.Matches(_script, @"\btext:\s*([^,}]+)").Select(m => m.Groups[1].Value.Trim()).ToList();
        Assert.True(texts.Count >= 4, string.Join(" | ", texts));
        Assert.All(texts, text => Assert.DoesNotMatch(@"\b(row|node)\.(id|shipmentId)\b|\bid\b(?!:)", text));
        Assert.Contains("option.textContent = text || t('NameUnavailable');", _script);
    }

    [Fact]
    public void Quick_view_reads_the_loaded_row_and_never_fetches_by_id()
    {
        var quickView = Slice(_script, "const openQuickView", "// ─── Create");
        Assert.DoesNotContain("fetch(", quickView);
        Assert.Contains("rowsById.get(returnId)", quickView);
        Assert.Contains("textContent", quickView);
    }

    [Fact]
    public void Create_body_is_built_from_typed_text_in_contract_order()
    {
        var lines = Slice(_script, "const selectedLines", "const buildCreateBody");
        Assert.Contains("shipmentLineNumber: row.dataset.lineNumber", lines);
        Assert.Contains("quantity: row.querySelector('.js-line-quantity')?.value ?? ''", lines);
        Assert.Contains("uomId: row.dataset.uomId", lines);
        var build = Slice(_script, "const buildCreateBody", "const submitCreate");
        foreach (var forbidden in new[] { ".trim(", "toUpperCase", "parseFloat", "Number(", "toFixed", "replace(" })
        {
            Assert.DoesNotContain(forbidden, build + lines);
        }

        Assert.True(build.IndexOf("shipmentId", StringComparison.Ordinal) < build.IndexOf("reasonCode", StringComparison.Ordinal));
        Assert.True(build.IndexOf("reasonCode", StringComparison.Ordinal) < build.IndexOf("lines:", StringComparison.Ordinal));
        Assert.True(build.IndexOf("lines:", StringComparison.Ordinal) < build.IndexOf("evidenceReferenceIds", StringComparison.Ordinal));
        Assert.Contains("if (evidence.length) body.evidenceReferenceIds = evidence;", build);
    }

    [Fact]
    public void Resolve_has_a_stale_response_guard_and_leaves_no_shipment_data_on_failure()
    {
        var resolve = Slice(_script, "const resolveShipment", "const selectedLines");
        Assert.Contains("const isCurrent = () => sequence === resolveSequence && input.value === requested;", resolve);
        Assert.True(Regex.Matches(resolve, @"if \(!isCurrent\(\)\) return;").Count >= 3);
        var clear = Slice(_script, "const clearResolvedShipment", "const renderLines");
        Assert.Contains("resolveSequence += 1;", clear);
        Assert.Contains("getElementById('returnLinesBody')?.replaceChildren();", clear);
    }

    [Fact]
    public void Line_rows_are_written_with_text_only_and_keep_unique_accessible_names()
    {
        var render = Slice(_script, "const renderLines", "const openCreate");
        Assert.DoesNotContain("innerHTML", render);
        Assert.Contains(".textContent = ", render);
        Assert.Contains("select.id = `returnLineSelect_", render);
        Assert.Contains("quantity.id = `returnLineQuantity_", render);
        Assert.Contains("setAttribute('aria-label'", render);
    }

    [Fact]
    public void Intent_keeps_key_and_body_for_retry_and_blocks_after_key_reuse_or_root_mismatch()
    {
        // R-2 (MODULE-RECIPE 3.1): one key per opened form. The draft pinned a key re-minted per payload, which is the
        // defect Q371 measured (an edited retry after an unknown commit created a second record).
        Assert.Contains("createIntent = { key: uuid(), bodyText: null, blocked: false, blockedFailure: null };", _script);
        Assert.Contains("transitionIntent = { returnId, key: uuid(), bodyText: null, blocked: false, blockedFailure: null };", _script);
        Assert.DoesNotContain("createIntent.bodyText !== bodyText", _script);
        Assert.DoesNotContain("transitionIntent.bodyText !== bodyText", _script);
        Assert.Contains("'Idempotency-Key': key", _script);
        // MOD-0186 r12 §36 RR-9: only a reused key spends the intent; CORRELATION_ROOT_MISMATCH is no longer a Returns code.
        Assert.Contains("if (failure.code === 'IDEMPOTENCY_KEY_REUSED') {", _script);
        Assert.DoesNotContain("CORRELATION_ROOT_MISMATCH", _script);
        Assert.Contains("intent.blocked = true;", _script);
        Assert.Contains("if (createPending)", _script);
        Assert.Contains("if (transitionPending)", _script);
        Assert.Contains("result?.idempotentReplay === true", _script);
    }

    [Fact]
    public void Transition_sends_only_the_fields_listed_for_the_target_and_confirms_through_the_shared_wrapper()
    {
        var build = Slice(_script, "const buildTransitionBody", "const closeTransition");
        Assert.Contains("if (target === 'Dispositioned') body.dispositionCode", build);
        Assert.Contains("if (INVENTORY_REFERENCE_TARGETS.has(target))", build);
        Assert.Contains("if (reference !== '') body.inventoryTransactionReferenceId = reference;", build);
        Assert.DoesNotContain(".trim(", build);
        Assert.Contains("const INVENTORY_REFERENCE_TARGETS = new Set(['Dispositioned']);", _script);
        Assert.Contains("const DANGEROUS_TARGETS = new Set(['Rejected', 'Cancelled']);", _script);
        Assert.Contains("window.showConfirm?.(", _script);
        Assert.DoesNotContain("Swal.fire", _script);
        Assert.DoesNotMatch(new Regex(@"(?<![\w.])(alert|confirm|prompt)\("), _script.Replace("showConfirm", string.Empty));
        Assert.DoesNotContain("onclick=", _script);
        Assert.Contains("shipmentId=${encodeURIComponent(context.shipmentId)}", _script);
    }

    [Fact]
    public void Lifecycle_and_eligibility_mirror_the_backend()
    {
        Assert.Contains("InTransit: ['Received'],", _script);
        Assert.Contains("Authorized: ['InTransit', 'Cancelled'],", _script);
        Assert.Contains("const ELIGIBLE_SHIPMENT_STATUSES = new Set(['Delivered', 'Closed']);", _script);
        // R-2 (MODULE-RECIPE 3.4): local wall clock in a datetime-local field, UTC on the wire, non-existent times rejected.
        Assert.Contains("const parseLocalInput = (raw) =>", _script);
        Assert.Contains("occurredAt: when ? when.toISOString() : ''", _script);
        Assert.Contains("t('OccurredAtInvalid')", _script);
        Assert.DoesNotContain("nowWithOffset", _script);
    }

    [Fact]
    public void Every_published_code_is_mapped_to_a_localized_key()
    {
        foreach (var code in PublishedCodes)
        {
            Assert.Matches(new Regex($@"\b{code}: 'Err\w+'"), _script);
        }

        Assert.Contains("const INVALID_REQUEST_NOTICE = Object.freeze({ 401: 'NoticeSessionEnded', 403: 'NoticeForbidden', 415: 'NoticeUnsupportedMedia' });", _script);
    }

    [Fact]
    public void No_hard_coded_user_text_in_script()
    {
        // Visible text comes from window.L10n only; string literals passed to showToast/showConfirm are forbidden.
        Assert.DoesNotMatch(new Regex(@"showToast\?\.\('[A-Za-z]"), _script);
        Assert.DoesNotMatch(new Regex(@"showConfirm\?\.\('[A-Za-z]"), _script);
        Assert.DoesNotMatch(new Regex(@"textContent = '[A-Za-z]"), _script);
        Assert.Contains("const requiredKeys", _l10n);
        Assert.Contains("'ErrPersistenceUnavailable'", _l10n);
        Assert.Contains("document.getElementById('returns-l10n')", _l10n);
    }

    // ── Q160: UI checklist r2 FAILs UI-PM-03/05/06/07/09/10 (each fails on the v1 script) ──────────────────────────────

    [Fact]
    public void Ajax_option_is_not_an_async_function()
    {
        // UI-PM-03 (D-01): DataTables 2 keeps the ajax function's return value as its jqXHR and calls .abort() on reload.
        Assert.Contains("ajax: (data, callback) => { void loadReturns(data, callback); },", _script);
        Assert.DoesNotContain("ajax: loadReturns", _script);
    }

    [Fact]
    public void Skeleton_state_overrides_the_shared_display_none_and_survives_the_first_empty_draw()
    {
        // UI-PM-05 (D1, CU-05): backbone-custom.css sets .backbone-skeleton { display: none }; the d-none toggle alone never shows it.
        var state = Slice(_script, "const setListState", "if (state === 'error' && failure)");
        Assert.Contains("listState = state;", state);
        Assert.Contains("skeleton.style.display = state === 'skeleton' ? 'block' : 'none';", state);
        Assert.Contains("skeleton.classList.toggle('d-none', state !== 'skeleton');", state);
        // UI-PM-06 (D1, CU-05): the shared DtDefaults drawCallback fades the skeleton out on DataTables' empty first draw.
        Assert.Contains("window.jQuery?.(skeleton).stop(true);", state);
        Assert.Contains("if (listState === 'skeleton') setListState('skeleton');", Slice(_script, "drawCallback: function", "}));"));
    }

    [Fact]
    public void Transition_surface_takes_keyboard_focus_when_opened()
    {
        // UI-PM-07 (D2, CU-25): opened from a row dropdown item; focus moves into the surface at once and on shown.bs.offcanvas.
        Assert.Contains("const focusTransitionField = () => document.getElementById('transitionTarget')?.focus(", _script);
        var open = Slice(_script, "const openTransition", "const syncTransitionTarget");
        Assert.Matches(new Regex(@"offcanvas\('offcanvasReturnTransition'\)\?\.show\(\);\s*focusTransitionField\(\);"), open);
        Assert.Contains("el.addEventListener('shown.bs.offcanvas', focusTransitionField)", _script);
    }

    [Fact]
    public void Create_surface_returns_focus_to_its_opener_on_close()
    {
        // UI-PM-09 (D4): the create surface is opened from the stable Add control (OD-Q164-09); focus goes back to it on close.
        var open = Slice(_script, "const openCreate", "const closeCreateAsForbidden");
        Assert.Contains("createOpener = document.activeElement", open);
        var hidden = Slice(_script, "el.addEventListener('hidden.bs.offcanvas'", "});");
        Assert.Contains("restoreCreateOpener();", hidden);
        var restore = Slice(_script, "const restoreCreateOpener", "};");
        Assert.Contains("document.querySelector('.add-new')", restore);
        Assert.Contains("target?.focus({ preventScroll: true });", restore);
    }

    [Fact]
    public void Create_surface_keeps_keyboard_focus_after_a_rejected_submit()
    {
        // UI-PM-10 (D5, Q122-D5, CU-25): after a rejected submit focus fell to BODY and Escape did nothing.
        var restore = Slice(_script, "const restoreCreateFocus", "// R-2 (MODULE-RECIPE 3.4");
        Assert.Contains("surface.classList.contains('show')", restore);
        Assert.Contains("surface.classList.contains('hiding')", restore);
        Assert.Contains("if (surface.contains(document.activeElement)) return;", restore);
        Assert.Contains("invalid || (save && !save.disabled ? save : document.getElementById('returnShipmentId'))", restore);
        Assert.Contains("target?.focus({ preventScroll: true });", restore);

        // Focus is restored only after Save has been re-enabled in the create finally block.
        var createFinally = Slice(Slice(_script, "const submitCreate", "const handleCreateFailure"), "} finally {", "\n    };");
        Assert.Matches(new Regex(@"if \(save\) save\.disabled = [^;]+;\s*restoreCreateFocus\(\);"), createFinally);

        // The transition submit is reached only through window.showConfirm (exempt) and stays unchanged.
        Assert.DoesNotContain("restoreCreateFocus", Slice(_script, "const submitTransition", "const handleTransitionFailure"));
        Assert.Contains("window.showConfirm?.(targetLabel(target), () => { void submitTransition(); }", _script);
    }

    private static string Slice(string text, string start, string end)
    {
        var from = text.IndexOf(start, StringComparison.Ordinal);
        Assert.True(from >= 0, start);
        var to = text.IndexOf(end, from, StringComparison.Ordinal);
        Assert.True(to > from, end);
        return text[from..to];
    }

    [Fact]
    public void UsesTheSharedCompanySelectorAndTheListFollowsACreatedReturn()
    {
        var index = Read("frontend/Diten.Web/Views/SupplyChain/Returns/Index.cshtml");
        var script = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Returns/index.js");
        Assert.Contains("CompanySelection.ResolveAsync(", index);
        Assert.Contains("<partial name=\"~/Views/Inventory/Shared/_CompanySelector.cshtml\" model=\"company\" />", index);
        Assert.InRange(index.IndexOf("if (!company.Ready)", StringComparison.Ordinal), 0, index.IndexOf("_DataTable.cshtml", StringComparison.Ordinal));
        Assert.DoesNotContain("filterLegalEntity", Read("frontend/Diten.Web/Views/SupplyChain/Returns/_Filter.cshtml"));
        Assert.DoesNotContain("filterLegalEntity", script);
        Assert.True(script.IndexOf("adoptCompany(createdScope);", StringComparison.Ordinal) > 0);
    }

    private static string Read(string path) => File.ReadAllText(Path.Combine(Root(), path));
    private static string Root() { var dir = new DirectoryInfo(AppContext.BaseDirectory); while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent; return dir?.FullName ?? throw new DirectoryNotFoundException(); }
}
