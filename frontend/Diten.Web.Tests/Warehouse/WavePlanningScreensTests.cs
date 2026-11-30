using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Diten.Web.Models.Warehouse;
using Diten.Web.Tests.Traceability;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0180 DL-4 — the wave screens rendered by the REAL Razor views (pack §8.15, §9, §11; AC-41 RTL half, AC-42, AC-47 markup half):
/// <list type="bullet">
/// <item>UAS-001 (AC-42): without its page key a screen draws <c>_AccessDenied</c> and NOTHING else — no heading, card, filter, table, skeleton,
/// tab, panel or button; no redirect;</item>
/// <item>every control whose key the reader lacks is ABSENT (not disabled): the Draft form, "Serbest bırak", "İptal", "Kalan görevleri geri çek";
/// there is no delete anywhere (G-0180-01);</item>
/// <item>status, risk and progress are an icon AND a word — never colour alone (AC-47; the live look is measured in the live tour);</item>
/// <item>the shell turns <c>ar</c> right-to-left on every screen.</item>
/// </list>
/// Display decisions only — InventoryService's [HasPermission] and state rules stay the authority (UAS-001 §4).
/// </summary>
public sealed class WavePlanningScreensTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Dashboard = "/Views/Warehouse/Waves/Index.cshtml";
    private const string Detail = "/Views/Warehouse/Waves/Details.cshtml";
    private const string Planner = "/Views/Warehouse/WavePlanner/Index.cshtml";
    private const string Queue = "/Views/Warehouse/WaveExceptions/Index.cshtml";
    private const string WaveId = "b1111111-0000-0000-0000-000000000001";
    private static readonly string Web = TraceViewRenderer.WebRoot;

    // What a page must not draw for a reader without its key (heading, cards, filter, table, skeleton, tabs, panels, buttons, selector, scripts).
    private static readonly string[] Skeleton =
    [
        "inlineFilterHost", "skeleton-loader", "data-dt-data-mode", "<h5 class=\"mb-0", "offcanvasDetailsPreview", "offcanvasCreateEdit", "dt-waves", "dt-waveexceptions",
        "data-wv-kpi", "wd-body", "wd-tabs", "wd-btn-", "wvReasonModal", "wdReasonModal", "inventory-company-selector", "Waves/index.js", "Waves/details.js",
        "WavePlanner/planner.js", "WaveExceptions/index.js", "wp-board", "formWave", "btnWaveSettings", "offcanvasWaveSettings", "Waves/settings.js"
    ];

    // (view, the page's own key, a key that is NOT the page's)
    public static TheoryData<string, string, string> Pages => new()
    {
        { Dashboard, WavePermissionKeys.Read, WavePermissionKeys.ExceptionsRead },
        { Detail, WavePermissionKeys.Read, WavePermissionKeys.ExceptionsRead },
        { Planner, WavePermissionKeys.Read, WavePermissionKeys.ExceptionsRead },
        { Queue, WavePermissionKeys.ExceptionsRead, WavePermissionKeys.Read }
    };

    /// <summary>S-42: draw the page for a reader without its key → red.</summary>
    [Theory]
    [MemberData(nameof(Pages))]
    public async Task AC42_UAS001_without_the_page_key_only_the_access_explanation_is_drawn(string view, string pageKey, string otherKey)
    {
        // every wave key except the page's own, and MOD-0178's keys: none of them opens the page
        var others = new[] { otherKey, WavePermissionKeys.Create, WavePermissionKeys.Update, WavePermissionKeys.Cancel, WavePermissionKeys.Release, WavePermissionKeys.Recall,
            WavePermissionKeys.ExceptionsResolve, WavePermissionKeys.SettingsConfigure, WarehousePermissionKeys.PickTasksRead }.Where(k => k != pageKey).ToArray();
        var html = await RenderAsync(view, "en", false, others);

        Assert.Contains("diten-access-denied", html, StringComparison.Ordinal);
        foreach (var marker in Skeleton) Assert.False(html.Contains(marker, StringComparison.Ordinal), $"{view} draws {marker} for a reader without its key");
        Assert.DoesNotContain("Forbidden", html, StringComparison.Ordinal);
        Assert.DoesNotContain("location.href", html, StringComparison.Ordinal); // no redirect
    }

    [Fact]
    public async Task A_read_only_wave_reader_gets_the_list_and_the_cards_but_no_write_control()
    {
        var html = await RenderAsync(Dashboard, "en", false, WavePermissionKeys.Read);

        Assert.Contains("dt-waves", html, StringComparison.Ordinal);
        Assert.Contains("data-dt-data-mode=\"server\"", html, StringComparison.Ordinal);
        Assert.Contains("data-dt-standard=\"v2\"", html, StringComparison.Ordinal);
        Assert.Equal(["releasedToday", "open", "atRisk", "avgCompletionMinutes7d", "openExceptions"], Regex.Matches(html, "data-wv-kpi=\"(\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Contains("id=\"oc-btn-open\"", html, StringComparison.Ordinal);                     // the detail page is a read
        foreach (var marker in new[] { "offcanvasCreateEdit", "formWave", "btnSuggestOrders", "oc-btn-cancel", "oc-btn-edit", "oc-btn-release", "oc-btn-recall", "wvReasonModal" })
            Assert.False(html.Contains(marker, StringComparison.Ordinal), $"a read-only reader gets {marker}");
    }

    [Fact]
    public async Task A_planner_gets_the_eight_field_form_and_release_and_cancel_and_no_recall_and_nobody_gets_a_delete()
    {
        var html = await RenderAsync(Dashboard, "en", false, WavePermissionKeys.Read, WavePermissionKeys.Create, WavePermissionKeys.Update, WavePermissionKeys.Cancel,
            WavePermissionKeys.Release);

        foreach (var marker in new[] { "formWave", "btnSuggestOrders", "oc-btn-cancel", "oc-btn-edit", "oc-btn-release", "wvReasonModal" }) Assert.Contains(marker, html, StringComparison.Ordinal);
        Assert.DoesNotContain("oc-btn-recall", html, StringComparison.Ordinal);                     // recall is the shift supervisor's key
        Assert.Equal(["wvWarehouse", "wvType", "wvCutoff", "wvShipTo", "wvMaxOrders", "wvMaxLines", "wvResponsible", "wvNote"],
            Regex.Matches(Between(html, "id=\"formWave\"", "</form>"), "<(?:input|select|textarea)[^>]*\\sid=\"(wv\\w+)\"").Select(m => m.Groups[1].Value));   // 8 fields (pack §4.1)
        Assert.Contains("type=\"datetime-local\" id=\"wvCutoff\"", html, StringComparison.Ordinal);    // a wall-clock minute: the zone is the warehouse's, never the browser's
        // BL-586: Save answers Enter; the consequential confirmation needs the chord
        Assert.Matches("<button[^>]*data-dt-primary=\"enter\"[^>]*id=\"btnSaveWave\"", html);
        Assert.Matches("<button[^>]*id=\"wvReasonConfirm\"[^>]*data-dt-primary=\"chord\"", html);
        // G-0180-01: nothing is deleted — no key, no bin icon, no bulk bar
        foreach (var marker in new[] { "waves.delete", "bulk-delete", "bulkActionBar", "dt-checkboxes" }) Assert.DoesNotContain(marker, html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_shift_supervisor_gets_recall_with_its_reason_dialog_and_no_form()
    {
        var html = await RenderAsync(Dashboard, "tr", false, WavePermissionKeys.Read, WavePermissionKeys.Recall);

        foreach (var marker in new[] { "oc-btn-recall", "wvReasonModal", "wvReason" }) Assert.Contains(marker, html, StringComparison.Ordinal);
        foreach (var marker in new[] { "formWave", "oc-btn-cancel", "oc-btn-edit", "oc-btn-release" }) Assert.DoesNotContain(marker, html, StringComparison.Ordinal);
        Assert.Contains("Kalan Görevleri Geri Çek", html, StringComparison.Ordinal);
        Assert.Contains("minlength=\"10\" maxlength=\"500\"", html, StringComparison.Ordinal);       // the reason: 10–500 (the service owns the rule)
    }

    [Fact]
    public async Task The_dashboard_filters_are_the_listWaves_parameters_with_the_warehouse_first_and_the_risk_filter()
    {
        var html = await RenderAsync(Dashboard, "tr", false, WavePermissionKeys.Read);
        var filter = Between(html, "id=\"filterForm\"", "</form>");

        Assert.Equal(["filterWarehouse", "filterStatus", "filterType", "filterCutoffFrom", "filterCutoffTo", "filterRisk"],
            Regex.Matches(filter, "<(?:input|select)[^>]*\\sid=\"(filter\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Equal(WaveProxy.Statuses, Regex.Matches(Between(filter, "id=\"filterStatus\"", "</select>"), "<option value=\"(\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Contains("<option value=\"true\">Riskli olanlar</option>", filter, StringComparison.Ordinal);

        // No horizontal overflow (live tour 2026-11-19, 800 px): the bar wraps, and every chip — the unit that wraps — holds exactly ONE control and
        // no visible label, so no chip is wider than one field. S-LT1: put the two cutoff dates back into one chip → red.
        Assert.Matches("class=\"dt-filter-bar[^\"]*\\bflex-wrap\\b", filter);
        var chips = Regex.Matches(filter, "<div class=\"filter-chip[^\"]*\">(.*?)</div>", RegexOptions.Singleline).Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(6, chips.Count);
        Assert.All(chips, chip => Assert.Single(Regex.Matches(chip, "<(?:input|select)\\b")));
        Assert.DoesNotContain("<label", filter, StringComparison.Ordinal);
        Assert.DoesNotContain("flex-nowrap", filter, StringComparison.Ordinal);
        Assert.Matches("<input type=\"date\" id=\"filterCutoffFrom\"[^>]*aria-label=\"Kesim başlangıcı\"[^>]*title=\"Kesim başlangıcı\"", filter);
        Assert.Matches("<input type=\"date\" id=\"filterCutoffTo\"[^>]*aria-label=\"Kesim bitişi\"[^>]*title=\"Kesim bitişi\"", filter);
        Assert.Contains("Bu depoda", await ScriptWordAsync("EmptyList", "tr"), StringComparison.Ordinal);      // "Bu depoda henüz dalga yok."
        Assert.Contains("id=\"wv-warehouse-required\"", html, StringComparison.Ordinal);
        Assert.Contains("id=\"wv-list-error\"", html, StringComparison.Ordinal);
    }

    /// <summary>AC-47 (markup half): status and risk are an icon AND a word on the list, the quick view and the detail page.</summary>
    [Fact]
    public async Task AC47_status_risk_and_cards_carry_an_icon_and_a_word_never_colour_alone()
    {
        var html = await RenderAsync(Dashboard, "en", false, WavePermissionKeys.Read);
        Assert.Equal(5, Regex.Matches(Between(html, "id=\"wv-kpis\"", "id=\"wv-warehouse-required\""), "<i class=\"bx [^\"]+\" aria-hidden=\"true\"></i>").Count);

        foreach (var script in new[] { "index.js", "details.js" })
        {
            var source = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "Waves", script));
            var looks = Regex.Match(source, @"const statusLook = \{(.*?)\};", RegexOptions.Singleline).Groups[1].Value;
            foreach (var status in WaveProxy.Statuses) Assert.Matches($@"{status}: \['\w+', 'bx-[\w-]+'\]", looks);    // every status has its own icon
            Assert.Contains("W(`Wave.Status.${status}`)", source, StringComparison.Ordinal);                             // … and its word
            Assert.Matches(@"bx-error[^`]*\$\{esc\(W\('Wave\.Risk\.AtRisk'\)\)\}|badge\('danger', 'bx-error', W\('Wave\.Risk\.AtRisk'\)\)", source);
            Assert.DoesNotContain("window.confirm", source, StringComparison.Ordinal);                                    // the premium dialog only
        }

        var detail = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "Waves", "details.js"));
        foreach (var look in new[] { "orderLook", "stateLook", "taskLook" }) Assert.Matches($@"const {look} = \{{[^;]*'bx-[\w-]+'", detail);
        Assert.Contains("aria-current=\"step\"", detail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_detail_page_draws_the_head_the_four_tabs_and_each_action_only_behind_its_key()
    {
        var reader = await RenderAsync(Detail, "en", false, WavePermissionKeys.Read);
        Assert.Contains($"data-wave-id=\"{WaveId}\"", reader, StringComparison.Ordinal);
        Assert.Equal(["wd-tab-orders", "wd-tab-tasks", "wd-tab-load", "wd-tab-events"], Regex.Matches(reader, "<button class=\"nav-link[^\"]*\" id=\"(wd-tab-\\w+)\"").Select(m => m.Groups[1].Value));
        foreach (var marker in new[] { "wd-statusline", "wd-cutoff-warehouse", "wd-cutoff-user", "wd-countdown", "wd-progress", "wd-orders", "wd-tasks", "wd-zones", "wd-pickers", "wd-events",
                     "wd-conflict", "wd-error" })
            Assert.Contains($"id=\"{marker}\"", reader, StringComparison.Ordinal);
        foreach (var marker in new[] { "wd-btn-release", "wd-btn-cancel", "wd-btn-recall", "wdReasonModal", "formWaveDetail", "wd-link-picktasks" })
            Assert.False(reader.Contains(marker, StringComparison.Ordinal), $"a read-only reader gets {marker}");

        var planner = await RenderAsync(Detail, "en", false, WavePermissionKeys.Read, WavePermissionKeys.Release, WavePermissionKeys.Cancel);
        foreach (var marker in new[] { "wd-btn-release", "wd-btn-cancel", "wdReasonModal", "formWaveDetail" }) Assert.Contains(marker, planner, StringComparison.Ordinal);
        Assert.DoesNotContain("wd-btn-recall", planner, StringComparison.Ordinal);
        Assert.Matches("<button[^>]*id=\"wdReasonConfirm\"[^>]*data-dt-primary=\"chord\"", planner);

        // X-7: the link to MOD-0178's Toplama Görevleri — filtered by this wave — only for a reader of that page
        var picker = await RenderAsync(Detail, "en", false, WavePermissionKeys.Read, WarehousePermissionKeys.PickTasksRead);
        Assert.Contains($"href=\"/Warehouse/PickTasks?waveId={WaveId}\"", picker, StringComparison.Ordinal);
    }

    /// <summary>X-7 (AC-50, the screen half): MOD-0178's Pick Tasks page shows the "Dalga" column and the wave filter; its script reads the wave of a link.</summary>
    [Fact]
    public async Task X7_the_pick_tasks_page_has_the_wave_column_last_and_the_wave_filter()
    {
        var html = await RenderAsync("/Views/Warehouse/PickTasks/Index.cshtml", "tr", false, WarehousePermissionKeys.PickTasksRead);

        var headers = Regex.Matches(Between(html, "id=\"dt-picktasks\"", "</thead>"), "<th[^>]*>\\s*([^<]+?)\\s*</th>").Select(m => m.Groups[1].Value.Trim()).Where(h => h.Length > 0).ToList();
        Assert.Contains("Dalga", headers);
        Assert.True(headers.IndexOf("Dalga") > headers.IndexOf("Atanan"), "the wave column comes after the assignee: saved views keep their column order");
        var filter = Between(html, "id=\"filterForm\"", "</form>");
        Assert.Equal(["filterStatus", "filterWarehouse", "filterAssignee", "filterWave"], Regex.Matches(filter, "<select[^>]*\\sid=\"(filter\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Contains("<option value=\"\">Bütün dalgalar</option>", filter, StringComparison.Ordinal);

        var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "PickTasks", "index.js"));
        Assert.Contains("{ id: 'filterWave', key: 'waveId', kind: 'text' }", script, StringComparison.Ordinal);
        Assert.Contains("{ data: 'wave', name: 'wave', defaultContent: '' }", script, StringComparison.Ordinal);
        Assert.Contains("params.get('waveId')", script, StringComparison.Ordinal);                                        // the link from the wave's detail page
        Assert.Contains("/Warehouse/PickTasks?waveId=${encodeURIComponent(wave.waveId)}", script, StringComparison.Ordinal);
    }

    /// <summary>The queue: a server list for its reader; the ACTION form (3 fields, no creation) only for the resolver; the links only behind their keys.</summary>
    [Fact]
    public async Task The_exception_queue_draws_the_list_for_a_reader_and_the_action_form_only_for_the_resolver()
    {
        var reader = await RenderAsync(Queue, "tr", false, WavePermissionKeys.ExceptionsRead);
        Assert.Contains("dt-waveexceptions", reader, StringComparison.Ordinal);
        Assert.Contains("data-dt-data-mode=\"server\"", reader, StringComparison.Ordinal);
        Assert.Contains("data-dt-standard=\"v2\"", reader, StringComparison.Ordinal);
        var filter = Between(reader, "id=\"filterForm\"", "</form>");
        Assert.Equal(["filterWarehouse", "filterStatus", "filterKind"], Regex.Matches(filter, "<select[^>]*\\sid=\"(filter\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Equal(WaveProxy.ExceptionKinds, Regex.Matches(Between(filter, "id=\"filterKind\"", "</select>"), "<option value=\"(\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Equal(WaveProxy.ExceptionStatuses, Regex.Matches(Between(filter, "id=\"filterStatus\"", "</select>"), "<option value=\"(\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Contains("Stok yok", filter, StringComparison.Ordinal);                               // the kinds in the reader's language
        foreach (var marker in new[] { "offcanvasCreateEdit", "formWaveException", "btnApplyWaveException", "oc-btn-resolve", "oc-link-wave", "oc-link-task", "oc-link-stock", "bulkActionBar",
                     "dt-checkboxes" })
            Assert.False(reader.Contains(marker, StringComparison.Ordinal), $"a queue reader gets {marker}");

        var resolver = await RenderAsync(Queue, "en", false, WavePermissionKeys.ExceptionsRead, WavePermissionKeys.ExceptionsResolve);
        foreach (var marker in new[] { "formWaveException", "oc-btn-resolve" }) Assert.Contains(marker, resolver, StringComparison.Ordinal);
        var form = Between(resolver, "id=\"formWaveException\"", "</form>");
        // the action form: the three actions (one radio group), the optional target, the reason — nothing that creates an exception
        Assert.Equal(WaveProxy.ExceptionActions, Regex.Matches(form, "<input class=\"form-check-input\" type=\"radio\" name=\"wxAction\"[^>]*value=\"(\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Equal(["wxTarget", "wxReason"], Regex.Matches(form, "<(?:select|textarea)[^>]*\\sid=\"(wx\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Contains("minlength=\"10\" maxlength=\"500\"", form, StringComparison.Ordinal);
        Assert.Matches("<button[^>]*data-dt-primary=\"chord\"[^>]*id=\"btnApplyWaveException\"", resolver);       // BL-586: a consequential act needs the chord
        Assert.DoesNotContain("kind", Regex.Replace(form, "wx\\w+", string.Empty), StringComparison.OrdinalIgnoreCase);    // no field chooses a kind: nothing is created here

        // each link only for the reader of the page it opens
        var linked = await RenderAsync(Queue, "en", false, WavePermissionKeys.ExceptionsRead, WavePermissionKeys.Read, WarehousePermissionKeys.PickTasksRead,
            Diten.Web.Models.Inventory.InventoryPermissionKeys.Read);
        foreach (var marker in new[] { "id=\"oc-link-wave\"", "id=\"oc-link-task\"", "id=\"oc-link-stock\"" }) Assert.Contains(marker, linked, StringComparison.Ordinal);
        Assert.Contains("href=\"/StockMovements\"", linked, StringComparison.Ordinal);                 // stock is corrected on its own screen, never here

        var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "WaveExceptions", "index.js"));
        foreach (var kind in WaveProxy.ExceptionKinds) Assert.Matches($@"{kind}: \['\w+', 'bx-[\w-]+'\]", script);     // AC-47: every kind has an icon … and its word
        Assert.Contains("W(`WaveException.Kind.${kind}`)", script, StringComparison.Ordinal);
        Assert.Contains("data ? `<span class=\"font-monospace\">${esc(data)}</span>` : '—'", script, StringComparison.Ordinal);   // CutoffMissed: no order — "—"
        Assert.DoesNotContain("window.confirm", script, StringComparison.Ordinal);
    }

    /// <summary>The planner is a board, not a DataTable (Q-19): two columns, an aria-live result line, and the write controls only for update.</summary>
    [Fact]
    public async Task The_planner_draws_the_board_for_a_reader_and_the_keyboard_hints_and_the_antiforgery_form_only_for_an_editor()
    {
        var reader = await RenderAsync(Planner, "tr", false, WavePermissionKeys.Read);
        foreach (var marker in new[] { "id=\"wp-board\"", "id=\"wp-candidates\"", "id=\"wp-waves\"", "id=\"wp-warehouse\"", "id=\"wp-search\"", "id=\"wp-shipto\"", "id=\"wp-error\"",
                     "id=\"wp-readonly\"", "data-can-update=\"false\"" })
            Assert.Contains(marker, reader, StringComparison.Ordinal);
        Assert.Matches("<p id=\"wp-live\"[^>]*role=\"status\"[^>]*aria-live=\"polite\"", reader);                // every result is read out
        Assert.Contains("Dalgaya girmemiş siparişler", reader, StringComparison.Ordinal);
        foreach (var marker in new[] { "formWavePlanner", "wp-hint-wide", "wp-hint-narrow", "data-dt-data-mode", "skeleton-loader" })
            Assert.False(reader.Contains(marker, StringComparison.Ordinal), $"a read-only planner reader gets {marker}");

        var editor = await RenderAsync(Planner, "tr", false, WavePermissionKeys.Read, WavePermissionKeys.Update);
        foreach (var marker in new[] { "formWavePlanner", "wp-hint-wide", "wp-hint-narrow", "data-can-update=\"true\"", "Shift+Enter", "Delete" })
            Assert.Contains(marker, editor, StringComparison.Ordinal);
        Assert.DoesNotContain("wp-readonly", editor, StringComparison.Ordinal);

        var page = await RenderAsync(Planner, "en", true, WavePermissionKeys.Read, WavePermissionKeys.Update);
        foreach (var asset in new[] { "css/Warehouse/waveplanner.css", "WavePlanner/index.l10n.js", "WavePlanner/planner.js", "WavePlanner/index.js", "waveplanner-l10n" })
            Assert.Contains(asset, page, StringComparison.Ordinal);
        Assert.True(page.IndexOf("WavePlanner/planner.js", StringComparison.Ordinal) < page.IndexOf("WavePlanner/index.js", StringComparison.Ordinal), "planner.js must load before index.js");
    }

    [Theory]
    [InlineData("ar", "rtl")]
    [InlineData("en", "ltr")]
    [InlineData("tr", "ltr")]
    [InlineData("zh", "ltr")]
    public async Task AC41_the_shell_turns_only_arabic_right_to_left_on_every_wave_screen(string culture, string direction)
    {
        foreach (var row in Pages)
        {
            var html = await RenderAsync((string)row[0], culture, true, (string)row[1]);
            Assert.Matches($"<html lang=\"{culture}\"[^>]*dir=\"{direction}\"", html);
        }
    }

    /// <summary>The detail page hands the browser its whole resx as Words — in the page's language (no hardcoded or fallback text in the script).</summary>
    [Fact]
    public async Task The_detail_pages_l10n_payload_carries_its_words_in_the_pages_language()
    {
        var html = await RenderAsync(Detail, "tr", true, WavePermissionKeys.Read);
        var json = Regex.Match(html, "<script id=\"waves-l10n\" type=\"application/json\">(.*?)</script>", RegexOptions.Singleline);
        Assert.True(json.Success, "the detail page renders no waves-l10n payload");
        using var payload = System.Text.Json.JsonDocument.Parse(System.Net.WebUtility.HtmlDecode(json.Groups[1].Value));
        var words = payload.RootElement.GetProperty("words");
        Assert.Equal("Dalga Ayrıntısı", words.GetProperty("WaveDetailTitle").GetString());
        Assert.Equal("Kayıt değişti, yenileyin.", words.GetProperty("Wave.Error.WAVE_CONFLICT").GetString());
        Assert.Equal("Sevke hazır", words.GetProperty("Wave.ShipStatus.ReadyToShip").GetString());
        Assert.Contains("Waves/details.js", html, StringComparison.Ordinal);
        Assert.Contains("ViewData[\"PageCode\"] = \"WAVEDETAIL\";", File.ReadAllText(Path.Combine(Web, "Views", "Warehouse", "Waves", "Details.cshtml")), StringComparison.Ordinal);
    }

    // ── the warehouse's wave setting (FU-0180-SETTINGS-UI): its own key draws the button and the panel ───────────────────

    private static readonly string[] SettingsMarkers = ["btnWaveSettings", "offcanvasWaveSettings", "formWaveSettings", "btnSaveWaveSettings", "Waves/settings.js", "btnOpenWaveSettings"];

    [Fact]
    public async Task Without_the_configure_key_there_is_no_settings_button_no_panel_and_no_script_whatever_else_the_reader_holds()
    {
        var html = await RenderAsync(Dashboard, "en", true, WavePermissionKeys.Read, WavePermissionKeys.Create, WavePermissionKeys.Update, WavePermissionKeys.Cancel,
            WavePermissionKeys.Release, WavePermissionKeys.Recall, WavePermissionKeys.ExceptionsRead, WavePermissionKeys.ExceptionsResolve);

        Assert.Contains("formWave", html, StringComparison.Ordinal);
        foreach (var marker in SettingsMarkers) Assert.False(html.Contains(marker, StringComparison.Ordinal), $"a reader without the configure key gets {marker}");
    }

    /// <summary>S-ST5: draw the panel without asking for the configure key → the test above is red.</summary>
    [Fact]
    public async Task The_configure_key_draws_the_settings_button_and_the_panel_with_the_settings_fields_and_the_reason()
    {
        var html = await RenderAsync(Dashboard, "tr", true, WavePermissionKeys.Read, WavePermissionKeys.SettingsConfigure);

        Assert.Matches("<button[^>]*id=\"btnWaveSettings\"[^>]*>.*?Dalga Ayarı</button>", html);
        Assert.Contains(">Depo dalga ayarı</h5>", html, StringComparison.Ordinal);
        var form = Between(html, "id=\"formWaveSettings\"", "</form>");
        // draft §3.4 WaveWarehouseSettings: the warehouse (shown), the five members a user writes, and the reason — nothing else
        Assert.Equal(["wsWarehouse", "wsManaged", "wsTimeZone", "wsRiskMinutes", "wsRiskPercent", "wsPendingMinutes", "wsReason"],
            Regex.Matches(form, "<(?:input|select|textarea)[^>]*\\sid=\"(ws\\w+)\"").Select(m => m.Groups[1].Value));
        Assert.Matches("<input[^>]*id=\"wsWarehouse\"[^>]*readonly", form);                                  // the dashboard's warehouse: shown, not chosen here
        Assert.Contains("__RequestVerificationToken", form, StringComparison.Ordinal);                        // this reader has no other form on the page
        Assert.Matches("<input[^>]*id=\"wsRiskMinutes\"[^>]*min=\"1\" max=\"1440\"", form);
        Assert.Matches("<input[^>]*id=\"wsRiskPercent\"[^>]*min=\"1\" max=\"100\"", form);
        Assert.Matches("<textarea[^>]*id=\"wsReason\"[^>]*minlength=\"10\" maxlength=\"500\"", form);
        Assert.Matches("<button[^>]*data-dt-primary=\"chord\"[^>]*id=\"btnSaveWaveSettings\"", html);      // BL-586: switching wave management is consequential
        Assert.Contains("id=\"wsResult\"", html, StringComparison.Ordinal);                                  // where the pendingRelease answer is written
        Assert.True(html.IndexOf("Waves/settings.js", StringComparison.Ordinal) < html.IndexOf("Waves/index.js", StringComparison.Ordinal), "settings.js must load before index.js");
        // this reader may not create a wave: no wave form, so no link from its refusal either
        foreach (var marker in new[] { "formWave\"", "btnOpenWaveSettings", "offcanvasCreateEdit" }) Assert.DoesNotContain(marker, html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_wave_form_offers_the_way_to_the_setting_only_to_a_reader_who_may_configure()
    {
        var planner = await RenderAsync(Dashboard, "tr", false, WavePermissionKeys.Read, WavePermissionKeys.Create, WavePermissionKeys.SettingsConfigure);
        Assert.Matches("<button[^>]*id=\"btnOpenWaveSettings\"[^>]*class=\"[^\"]*d-none[^\"]*\"[^>]*>.*?Dalga Ayarını Aç</button>", planner);   // hidden until WAVE_SETTINGS_REQUIRED

        var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "Waves", "index.js"));
        Assert.Contains("answer.json?.error?.code !== 'WAVE_SETTINGS_REQUIRED'", script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("tr", "Saat dilimi", "Dalga yönetimi açık")]
    [InlineData("ar", "المنطقة الزمنية", "إدارة الموجات مفعّلة")]
    [InlineData("zh", "时区", "已开启波次管理")]
    public async Task The_settings_panel_is_drawn_in_the_pages_language(string culture, string zone, string managed)
    {
        var html = await RenderAsync(Dashboard, culture, false, WavePermissionKeys.Read, WavePermissionKeys.SettingsConfigure);
        Assert.Contains(zone, html, StringComparison.Ordinal);
        Assert.Contains(managed, html, StringComparison.Ordinal);
        // the script's words travel in the page's language too (the l10n payload carries the whole family)
        var english = await ScriptWordAsync("Settings.SelectWarehouse", "en");
        var word = await ScriptWordAsync("Settings.SelectWarehouse", culture);
        Assert.Equal("Select a warehouse first.", english);
        Assert.False(string.IsNullOrWhiteSpace(word));
        Assert.NotEqual(english, word);
        if (culture == "tr") Assert.Equal("Önce bir depo seçin.", word);
        Assert.NotEqual(await ScriptWordAsync("Settings.Stop.RoundBudgetReached", "en"), await ScriptWordAsync("Settings.Stop.RoundBudgetReached", culture));
    }

    /// <summary>
    /// Live tour 2026-11-19: each screen asks for a warehouse in its OWN words — the dashboard and the planner's right column for waves, the planner's
    /// left column for orders, the queue for exceptions. S-LT2: take Planner.SelectWarehouseOrders out of a language → the family test is red.
    /// </summary>
    [Fact]
    public async Task Each_screen_asks_for_a_warehouse_in_its_own_words()
    {
        var dashboard = await RenderAsync(Dashboard, "tr", false, WavePermissionKeys.Read);
        Assert.Contains("Dalgaları görmek için bir depo seçin.", dashboard, StringComparison.Ordinal);
        Assert.DoesNotContain("Dalgalarını", dashboard, StringComparison.Ordinal);

        var queue = await RenderAsync(Queue, "tr", false, WavePermissionKeys.ExceptionsRead);
        Assert.Contains("İstisnaları görmek için bir depo seçin.", queue, StringComparison.Ordinal);
        Assert.DoesNotContain("Dalgaları görmek", queue, StringComparison.Ordinal);

        string Word(string family, string folder, string lang, string key) =>
            System.Xml.Linq.XDocument.Load(Path.Combine(Web, "Resources", "Views", "Warehouse", folder, $"{family}.{lang}.resx")).Root!.Elements("data")
                .Single(d => (string)d.Attribute("name")! == key).Element("value")!.Value;
        Assert.Equal("Siparişleri görmek için bir depo seçin.", Word("WavePlannerIndex", "WavePlanner", "tr", "Planner.SelectWarehouseOrders"));
        Assert.Equal("Dalgaları görmek için bir depo seçin.", Word("WavePlannerIndex", "WavePlanner", "tr", "SelectWarehouse"));
        foreach (var lang in new[] { "en", "tr", "fr", "es", "zh", "ar", "ru" })
        {
            // three different sentences in every language: orders, waves, exceptions
            var three = new[] { Word("WavePlannerIndex", "WavePlanner", lang, "Planner.SelectWarehouseOrders"), Word("WavePlannerIndex", "WavePlanner", lang, "SelectWarehouse"),
                Word("WaveExceptionsIndex", "WaveExceptions", lang, "SelectWarehouse") };
            Assert.Equal(3, three.Distinct(StringComparer.Ordinal).Count());
            Assert.Equal(Word("WavesIndex", "Waves", lang, "SelectWarehouse"), three[1]);
        }

        var planner = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "WavePlanner", "planner.js"));
        Assert.Contains("W('Planner.EmptyCandidates') : W('Planner.SelectWarehouseOrders')", planner, StringComparison.Ordinal);
        Assert.Contains("W('Planner.EmptyWaves') : W('SelectWarehouse')", planner, StringComparison.Ordinal);
    }

    private async Task<string> ScriptWordAsync(string key, string culture)
    {
        var html = await RenderAsync(Dashboard, culture, true, WavePermissionKeys.Read);
        var json = Regex.Match(html, "<script id=\"waves-l10n\" type=\"application/json\">(.*?)</script>", RegexOptions.Singleline);
        Assert.True(json.Success, "the dashboard renders no waves-l10n payload");
        using var payload = System.Text.Json.JsonDocument.Parse(System.Net.WebUtility.HtmlDecode(json.Groups[1].Value));
        return payload.RootElement.GetProperty("words").GetProperty(key).GetString() ?? string.Empty;
    }

    // ── MOD-0180 DL-5: the performance page (WAVEKPIS; pack §8.16, AC-54) ────────────────────────────────

    // What the performance page must not draw for a reader without warehouse.waves.kpis.read.
    private static readonly string[] KpiSkeleton =
    [
        "wk-filter", "wk-warehouse", "wk-from", "wk-show", "wk-export", "wk-body", "wk-chart-", "wk-table-", "wk-error", "<h5 class=\"mb-0", "inventory-company-selector",
        "WaveKpis/index.js", "apexcharts.js", "wavekpis-l10n"
    ];

    private static readonly string[] KpiMembers = ["releasedCount", "avgCompletionMinutes", "cutoffHitRate", "linesPerPickerHour"];

    /// <summary>
    /// AC-54 UAS-001 (S-54: remove the check from the Web <c>WaveKpisController</c>'s page action → the reader below sees the skeleton and this
    /// is red): the REAL page action runs for the reader and the view is drawn with what the action decided. Without the page's key — whatever
    /// else the reader holds, the CSV key included — only the access explanation is drawn: no heading, no filter, no chart, no table, no CSV
    /// button, no script, and nobody is sent to another address.
    /// </summary>
    [Fact]
    public async Task AC54_UAS001_without_kpis_read_the_performance_page_draws_only_the_access_explanation()
    {
        var html = await RenderKpisAsync("en", WavePermissionKeys.Read, WavePermissionKeys.Create, WavePermissionKeys.Update, WavePermissionKeys.Cancel, WavePermissionKeys.Release,
            WavePermissionKeys.Recall, WavePermissionKeys.ExceptionsRead, WavePermissionKeys.ExceptionsResolve, WavePermissionKeys.SettingsConfigure, WavePermissionKeys.KpisExport);

        Assert.Contains("diten-access-denied", html, StringComparison.Ordinal);
        foreach (var marker in KpiSkeleton) Assert.False(html.Contains(marker, StringComparison.Ordinal), $"the performance page draws {marker} for a reader without its key");
        Assert.DoesNotContain("Forbidden", html, StringComparison.Ordinal);
        Assert.DoesNotContain("location.href", html, StringComparison.Ordinal); // no redirect
    }

    /// <summary>A view that is drawn WITHOUT the page action's decision draws nothing either (the view fails closed).</summary>
    [Fact]
    public async Task The_performance_view_draws_nothing_when_no_page_action_decided_even_for_the_kpi_reader()
    {
        var html = await RenderAsync("/Views/Warehouse/WaveKpis/Index.cshtml", "en", false, WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport);

        Assert.Contains("diten-access-denied", html, StringComparison.Ordinal);
        foreach (var marker in KpiSkeleton) Assert.False(html.Contains(marker, StringComparison.Ordinal), $"the performance view draws {marker} without the action's decision");
    }

    /// <summary>
    /// The page for its reader (pack §8.16, §11): the filter (warehouse required, two days, the wave type), and for EACH of the four series a
    /// chart and — right under it — a table with a caption, a day column and the value column; the chart is hidden from assistive technology,
    /// the table region is reachable from the keyboard. The CSV button is drawn only for warehouse.waves.kpis.export (absent, not disabled).
    /// </summary>
    [Fact]
    public async Task The_performance_page_draws_the_filter_and_a_chart_with_its_table_for_each_of_the_four_series_and_the_csv_button_only_for_its_key()
    {
        var reader = await RenderKpisAsync("en", WavePermissionKeys.KpisRead);                        // the page body
        var exporter = await RenderKpisAsync("en", WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport);
        var whole = await RenderKpisAsync("en", true, WavePermissionKeys.KpisRead);                   // in the shell: the scripts section too

        Assert.DoesNotContain("diten-access-denied", reader, StringComparison.Ordinal);
        foreach (var marker in new[] { "id=\"wk-warehouse\"", "id=\"wk-from\"", "id=\"wk-to\"", "id=\"wk-type\"", "id=\"wk-show\"", "data-wk-max-days=\"92\"", "id=\"wk-error\"",
                     "aria-live=\"polite\"", "<option value=\"Cargo\">", "<option value=\"Manual\">" })
            Assert.Contains(marker, reader, StringComparison.Ordinal);
        Assert.Equal(2, Regex.Matches(reader, "<input type=\"date\"").Count);
        foreach (var member in KpiMembers)
        {
            var section = Between(reader, $"data-wk-series=\"{member}\"", "</section>");
            Assert.Contains($"id=\"wk-chart-{member}\" aria-hidden=\"true\"", section, StringComparison.Ordinal);
            Assert.Contains($"<table class=\"table table-sm mb-0\" id=\"wk-table-{member}\">", section, StringComparison.Ordinal);
            Assert.Contains("<caption", section, StringComparison.Ordinal);
            Assert.Equal(2, Regex.Matches(section, "<th scope=\"col\"").Count);
            Assert.Contains($"tabindex=\"0\" role=\"region\" aria-labelledby=\"wk-title-{member}\"", section, StringComparison.Ordinal);
            Assert.True(section.IndexOf($"wk-chart-{member}", StringComparison.Ordinal) < section.IndexOf($"wk-table-{member}", StringComparison.Ordinal), "the table follows its chart");
        }

        Assert.Equal(4, Regex.Matches(reader, "data-wk-series=\"").Count);
        Assert.DoesNotContain("data-dt-standard", reader, StringComparison.Ordinal);                     // not a list screen: plain tables, no DataTable
        Assert.DoesNotContain("wk-export", reader, StringComparison.Ordinal);                             // no CSV button without the CSV key
        Assert.Contains("id=\"wk-export\"", exporter, StringComparison.Ordinal);
        Assert.DoesNotContain("disabled", Between(exporter, "id=\"wk-export\"", ">"), StringComparison.Ordinal);

        // the vendored chart library, loaded from this origin — no CDN, no new library
        var scripts = Regex.Matches(whole, "<script[^>]*src=\"([^\"]+)\"").Select(m => m.Groups[1].Value).ToList();
        Assert.Contains(scripts, s => s.Contains("/assets/vendor/libs/apex-charts/apexcharts.js", StringComparison.Ordinal));
        Assert.Contains(scripts, s => s.Contains("/assets/js/Warehouse/WaveKpis/index.js", StringComparison.Ordinal));
        Assert.DoesNotContain(scripts.Where(s => s.Contains("WaveKpis", StringComparison.Ordinal) || s.Contains("apex", StringComparison.Ordinal)), s => s.Contains("//", StringComparison.Ordinal));
        Assert.Contains("ViewData[\"PageCode\"] = \"WAVEKPIS\";", File.ReadAllText(Path.Combine(Web, "Views", "Warehouse", "WaveKpis", "Index.cshtml")), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("ar", "rtl", "أداء الموجات", "تنزيل CSV")]
    [InlineData("tr", "ltr", "Dalga Performansı", "CSV İndir")]
    [InlineData("zh", "ltr", "波次绩效", "下载 CSV")]
    [InlineData("en", "ltr", "Wave Performance", "Download CSV")]
    public async Task The_performance_page_is_drawn_in_the_pages_language_and_only_arabic_turns_right_to_left(string culture, string direction, string title, string button)
    {
        var html = await RenderKpisAsync(culture, true, WavePermissionKeys.KpisRead, WavePermissionKeys.KpisExport);
        var text = System.Net.WebUtility.HtmlDecode(html);

        Assert.Matches($"<html lang=\"{culture}\"[^>]*dir=\"{direction}\"", html);
        Assert.Contains($"<h5 class=\"mb-0\">{title}</h5>", text, StringComparison.Ordinal);
        Assert.Contains(button, text, StringComparison.Ordinal);
        var json = Regex.Match(html, "<script id=\"wavekpis-l10n\" type=\"application/json\">(.*?)</script>", RegexOptions.Singleline);
        Assert.True(json.Success, "the performance page renders no wavekpis-l10n payload");
        using var payload = System.Text.Json.JsonDocument.Parse(System.Net.WebUtility.HtmlDecode(json.Groups[1].Value));
        Assert.Equal(title, payload.RootElement.GetProperty("words").GetProperty("WaveKpisTitle").GetString());
    }

    private Task<string> RenderKpisAsync(string culture, params string[] permissions) => RenderKpisAsync(culture, false, permissions);

    /// <summary>Runs the REAL page action of the Web <c>WaveKpisController</c> for a reader with these keys and draws the view with the action's ViewData.</summary>
    private async Task<string> RenderKpisAsync(string culture, bool mainPage, params string[] permissions)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        try
        {
            using var scope = factory.Services.CreateScope();
            var services = scope.ServiceProvider;
            var claims = new List<Claim>
            {
                new("tenantId", Guid.NewGuid().ToString()), new("tenant_id", Guid.NewGuid().ToString()), new("actor_type", "tenant_user"),
                new("sub", Guid.NewGuid().ToString()), new("legal_entity_id", Guid.NewGuid().ToString())
            };
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));
            var httpContext = new DefaultHttpContext { RequestServices = services, User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
            httpContext.Request.Scheme = "https";
            httpContext.Request.Host = new HostString("tenant.test");
            httpContext.Request.Path = "/Warehouse/WaveKpis";
            services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

            var configuration = Microsoft.Extensions.Configuration.MemoryConfigurationBuilderExtensions.AddInMemoryCollection(
                new Microsoft.Extensions.Configuration.ConfigurationBuilder(), new Dictionary<string, string?> { ["GatewayUrl"] = "http://gateway.test" }).Build();
            var controller = new Diten.Web.Controllers.WaveKpisController(new HttpClient(), configuration, services.GetRequiredService<Diten.Web.Services.IPermissionSnapshot>(),
                services.GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<Diten.Web.Views.Warehouse.WaveKpis.WaveKpisIndex>>(),
                Microsoft.Extensions.Logging.Abstractions.NullLogger<Diten.Web.Controllers.WaveKpisController>.Instance)
            {
                ControllerContext = new ControllerContext { HttpContext = httpContext }
            };
            var decided = Assert.IsType<ViewResult>(controller.Index());
            var viewPath = decided.ViewName!.TrimStart('~');

            var engine = services.GetRequiredService<IRazorViewEngine>();
            var found = engine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: mainPage);
            if (!found.Success) throw new InvalidOperationException($"Could not load {viewPath}.");
            var actionContext = new ActionContext(httpContext, new RouteData { Values = { ["controller"] = "WaveKpis", ["action"] = "Index" } },
                new ActionDescriptor(), new ModelStateDictionary());
            var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState);
            foreach (var entry in decided.ViewData) viewData[entry.Key] = entry.Value;
            var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
            await using var writer = new StringWriter();
            await found.View.RenderAsync(new ViewContext(actionContext, found.View, viewData, tempData, writer, new HtmlHelperOptions()));
            return writer.ToString();
        }
        finally
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        }
    }

    private static string Between(string html, string start, string end)
    {
        var from = html.IndexOf(start, StringComparison.Ordinal);
        Assert.True(from >= 0, $"no {start}");
        var to = html.IndexOf(end, from, StringComparison.Ordinal);
        return to < 0 ? html[from..] : html[from..to];
    }

    private async Task<string> RenderAsync(string viewPath, string culture, bool mainPage, params string[] permissions)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        try
        {
            using var scope = factory.Services.CreateScope();
            var services = scope.ServiceProvider;
            // The token names its company, so the page needs no selector and makes no MDM call while rendering (W-0173-02).
            var claims = new List<Claim>
            {
                new("tenantId", Guid.NewGuid().ToString()), new("tenant_id", Guid.NewGuid().ToString()), new("actor_type", "tenant_user"),
                new("sub", Guid.NewGuid().ToString()), new("legal_entity_id", Guid.NewGuid().ToString())
            };
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));
            var httpContext = new DefaultHttpContext { RequestServices = services, User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
            httpContext.Request.Scheme = "https";
            httpContext.Request.Host = new HostString("tenant.test");
            httpContext.Request.Path = "/Warehouse/Waves";
            services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

            var engine = services.GetRequiredService<IRazorViewEngine>();
            var found = engine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: mainPage);
            if (!found.Success) throw new InvalidOperationException($"Could not load {viewPath}.");
            var actionContext = new ActionContext(httpContext, new RouteData { Values = { ["controller"] = "Waves", ["action"] = "Index" } },
                new ActionDescriptor(), new ModelStateDictionary());
            var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState) { ["WaveId"] = WaveId };
            var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
            await using var writer = new StringWriter();
            await found.View.RenderAsync(new ViewContext(actionContext, found.View, viewData, tempData, writer, new HtmlHelperOptions()));
            return writer.ToString();
        }
        finally
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        }
    }
}
