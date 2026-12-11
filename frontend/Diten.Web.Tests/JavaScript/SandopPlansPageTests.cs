using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers;
using Xunit;

namespace Diten.Web.Tests.JavaScript;

// MOD-0190 S&OP tenant UI (G6, 2026-10-18) — the page contract measured against the production files: the bridge and
// its loader list the same keys (F-1), the seven resx files carry the same complete keys, every key a script reads is
// bridged, the error map covers every code the adapter can answer, every workspace call is scoped and a missing scope
// fails closed, and the views draw nothing for a reader without permission (UAS-001).
public sealed class SandopPlansPageTests
{
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly HashSet<string> SameWord = new(StringComparer.Ordinal) { "fr:RefSource" };
    private readonly string _bridge = Read("frontend/Diten.Web/Views/SupplyChain/SandopPlans/_IndexL10n.cshtml");
    private readonly string _loader = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SandopPlans/index.l10n.js");
    private readonly string _index = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SandopPlans/index.js");
    private readonly string _details = Read("frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SandopPlans/details.js");
    private readonly string _indexView = Read("frontend/Diten.Web/Views/SupplyChain/SandopPlans/Index.cshtml");
    private readonly string _detailsView = Read("frontend/Diten.Web/Views/SupplyChain/SandopPlans/Details.cshtml");

    private IReadOnlyList<string> BridgeKeys => Regex.Matches(_bridge, "\\[\"([A-Za-z]+)\"\\] = ").Select(m => m.Groups[1].Value).ToList();
    private IReadOnlyList<string> ModuleBridgeKeys => Regex.Matches(_bridge, "\\[\"([A-Za-z]+)\"\\] = Localizer\\[").Select(m => m.Groups[1].Value).ToList();

    [Fact]
    public void Bridge_and_loader_list_exactly_the_same_keys()
    {
        var required = Regex.Match(_loader, @"const requiredKeys = \[(.*?)\];", RegexOptions.Singleline).Groups[1].Value;
        var loaderKeys = Regex.Matches(required, "'([A-Za-z]+)'").Select(m => m.Groups[1].Value).ToList();
        Assert.Equal(BridgeKeys, loaderKeys);
        Assert.Equal(BridgeKeys.Count, BridgeKeys.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Seven_resources_carry_every_module_key_with_a_real_value()
    {
        var english = Resx("en");
        foreach (var language in Languages)
        {
            var rows = Resx(language);
            Assert.Equal(english.Keys.OrderBy(k => k, StringComparer.Ordinal), rows.Keys.OrderBy(k => k, StringComparer.Ordinal));
            Assert.All(ModuleBridgeKeys, key => Assert.False(string.IsNullOrWhiteSpace(rows.GetValueOrDefault(key)), $"{language}: {key}"));
            Assert.All(rows, row => Assert.NotEqual(row.Key, row.Value.Trim()));
            // No English placeholder; identical only where the word is genuinely the same (fr "Source").
            if (language != "en") Assert.All(rows.Where(row => !SameWord.Contains($"{language}:{row.Key}")), row => Assert.NotEqual(english[row.Key], row.Value));
        }
    }

    [Fact]
    public void Every_key_a_script_reads_is_bridged()
    {
        var used = Regex.Matches(_index + _details, @"\bt\('([A-Za-z]+)'\)").Select(m => m.Groups[1].Value)
            .Concat(Regex.Matches(_index + _details, @"'(Err[A-Za-z]+|Status[A-Z][A-Za-z]+|Role[A-Z][A-Za-z]+|Decision[A-Z][A-Za-z]+)'").Select(m => m.Groups[1].Value))
            .ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(used);
        Assert.All(used, key => Assert.Contains(key, BridgeKeys));
    }

    [Fact]
    public void The_error_map_covers_every_code_the_adapter_can_answer()
    {
        var published = (HashSet<string>)typeof(SupplyChainSandopPlansController)
            .GetField("PublishedCodes", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!;
        foreach (var script in new[] { _index, _details })
        {
            Assert.All(published, code => Assert.Matches(new Regex($"\\b{code}: 'Err[A-Za-z]+'"), script));
        }
    }

    [Fact]
    public void Every_workspace_call_is_scoped_and_a_missing_scope_fails_closed()
    {
        Assert.Contains("const legalEntityId = host?.dataset.legalEntityId || ''", _details);
        Assert.Contains("const scoped = (path) => `${path}?legalEntityId=${encodeURIComponent(legalEntityId)}`", _details);
        Assert.Contains("fetch(scoped(path), { credentials: 'same-origin', headers: traceHeaders() })", _details);
        Assert.Contains("await fetch(scoped(path), { method: 'POST'", _details);
        Assert.Equal(2, Regex.Matches(_details, @"\bfetch\(").Count);
        Assert.Contains("if (!UUID_PATTERN.test(legalEntityId)) { hideSkeleton(); document.getElementById('planName').textContent = t('WorkspaceTitle'); showAlert('workspaceAlert', t('LegalEntityRequired')); return; }", _details);
        Assert.Contains("data-legal-entity-id=\"@ViewBag.LegalEntityId\"", _detailsView);
        // Both ways into the workspace carry the scope (open by ID and the create redirect).
        Assert.Contains("`${endpoint}/Details/${encodeURIComponent(planId)}?legalEntityId=${encodeURIComponent(legalEntityId)}`", _index);
        Assert.Contains("fetch(withScope(`${endpoint}/api`, legalEntityId)", _index);
    }

    [Fact]
    public void One_idempotency_key_per_opened_form_and_a_reused_key_blocks_it()
    {
        Assert.Contains("createIntent = { key: uuid(), blocked: false };", _index);
        Assert.Contains("mutationHeaders(createIntent.key)", _index);
        Assert.Contains("intents.capture = { key: uuid(), blocked: false };", _details);
        Assert.Contains("intents.signOff = { key: uuid(), blocked: false };", _details);
        Assert.Contains("headers: mutationHeaders(intent.key)", _details);
        Assert.Contains("if (failure.code === 'IDEMPOTENCY_KEY_REUSED') intent.blocked = true;", _details);
        Assert.Contains("if (failure.code === 'IDEMPOTENCY_KEY_REUSED') createIntent.blocked = true;", _index);
    }

    [Fact]
    public void Late_answers_never_overwrite_a_newer_load_and_server_text_is_never_html()
    {
        Assert.Contains("const version = ++loadVersion;", _details);
        Assert.Contains("if (version !== loadVersion) return;", _details);
        Assert.DoesNotContain("innerHTML", _details);
        Assert.DoesNotContain("innerHTML", _index);
    }

    [Fact]
    public void Sign_off_is_final_so_it_asks_once_more_and_status_is_never_sent()
    {
        Assert.Contains("window.showConfirm?.(t('SignOffFinalNote'), execute", _details);
        Assert.DoesNotContain("window.confirm", _details);
        Assert.DoesNotContain("status:", Regex.Match(_details, @"const payload = \{[^}]*\}").Value);
    }

    [Fact]
    public void Browser_holds_no_token_no_scope_header_and_no_direct_service_url()
    {
        foreach (var script in new[] { _index, _details })
        {
            Assert.DoesNotContain("document.cookie", script);
            Assert.DoesNotContain("Authorization", script);
            Assert.DoesNotContain("X-Legal-Entity-Id", script);
            Assert.DoesNotContain("X-Tenant-Id", script);
            Assert.DoesNotContain("localStorage", script);
            Assert.DoesNotContain(":5000", script);
            Assert.DoesNotContain(":5066", script);
            Assert.DoesNotContain("/api/supply-chain/", script);
        }
    }

    [Fact]
    public void Without_read_the_views_draw_only_the_denied_card()
    {
        foreach (var view in new[] { _indexView, _detailsView })
        {
            var gate = view.IndexOf("@if (!Perms.Has(SandopUiPermissions.Read))", StringComparison.Ordinal);
            Assert.True(gate > 0);
            Assert.Contains("<partial name=\"_AccessDenied\"", view[gate..view.IndexOf("return;", gate, StringComparison.Ordinal)]);
            // Nothing of the page (skeleton, surface, script) precedes the gate.
            Assert.DoesNotContain("<div", view[..gate]);
        }
    }

    // G8 M1: the workspace tables are the bounded DataTables v2 profile of pack §23.5, values escaped before DataTables
    // renders them, the empty text from the resx.
    [Fact]
    public void Workspace_tables_are_the_bounded_DataTables_v2_profile()
    {
        Assert.Contains("<table id=\"dt-sandop-snapshots\" data-dt-standard=\"v2\"", _detailsView);
        Assert.Contains("<table id=\"dt-sandop-signoffs\" data-dt-standard=\"v2\"", _detailsView);
        Assert.Contains("window.DtDefaults.create({", _details);
        Assert.Contains("data: [], columns, order, stateSave: false, serverSide: false,", _details);
        Assert.Contains("config.language.emptyTable = t('EmptyState');", _details);   // after create() (G8 NL-1)
        Assert.Contains("topEnd: { features: [{ search:", _details);                    // explicit layout, no toolbar (NL-2)
        Assert.DoesNotContain("buttons:", _details);
        Assert.Contains(".replaceAll('&', '&amp;').replaceAll('<', '&lt;')", _details);
        Assert.Contains("isText(row.comment) && row.comment !== '' ? esc(row.comment) : missingHtml()", _details);
    }

    // G8 M2: no "Loading…" title survives a failed or denied first load; a denied page shows only the denied card.
    [Fact]
    public void A_failed_or_denied_first_load_leaves_no_loading_title()
    {
        Assert.Contains("<div id=\"workspaceHeader\"", _detailsView);
        Assert.Contains("setVisible(document.getElementById('workspaceHeader'), false);", _details);
        Assert.Contains("document.getElementById('planName').textContent = t('WorkspaceTitle');\n        showAlert('workspaceAlert', failure);", _details);
        // network failure, non-404 failure, malformed body — all three replace the title.
        Assert.Equal(3, Regex.Matches(_details, @"showLoadFailure\(").Count);
    }

    // G8 L5e / L6 / §23.8: a mutation's 404 removes the workspace, its 403 closes and hides the action, the duplicate
    // sign-off reloads the list, and the comment mirrors maxLength 2000.
    [Fact]
    public void Mutation_outcomes_and_form_mirrors_follow_the_pack()
    {
        Assert.Contains("if (response.status === 404) { intents[kind] = null; renderSafeNotFound(failure); return; }", _details);
        Assert.Contains("if (button) button.hidden = true;", _details);
        Assert.Contains("'SANDOP_PLAN_STATE_CONFLICT', 'SANDOP_SIGN_OFF_STATE_CONFLICT', 'SIGN_OFF_ALREADY_RECORDED'", _details);
        Assert.Contains("const tooLong = value('signOffComment').length > 2000;", _details);
    }

    // MOD-0190 DL-4 (pack §27.10): a sign-off 403 is the role refusal — that role leaves the choice and the form stays open
    // with the role text; with no role left the action closes with the same text. SIGN_OFF_SAME_ACTOR has its own text.
    [Fact]
    public void A_sign_off_role_refusal_drops_that_role_and_says_so()
    {
        Assert.Contains("if (kind === 'signOff' && dropRole(JSON.parse(body).role)) { showAlert(alertId, t('ErrSignOffRoleForbidden')); return; }", _details);
        Assert.Contains("showAlert('workspaceAlert', kind === 'signOff' ? t('ErrSignOffRoleForbidden') : failure);", _details);
        Assert.Contains("SIGN_OFF_SAME_ACTOR: 'ErrSignOffSameActor',", _details);
        Assert.Contains("@Localizer[\"SignOffCurrentSnapshotNote\"]", Read("frontend/Diten.Web/Views/SupplyChain/SandopPlans/_SignOffOffcanvas.cshtml"));
        foreach (var language in new[] { "en", "tr", "fr", "es", "zh", "ar", "ru" })
        {
            var resx = Resx(language);
            foreach (var key in new[] { "ErrSignOffRoleForbidden", "ErrSignOffSameActor", "SignOffCurrentSnapshotNote" })
            {
                Assert.False(string.IsNullOrWhiteSpace(resx.GetValueOrDefault(key)), $"{language}/{key}");
                if (language != "en") Assert.NotEqual(Resx("en")[key], resx[key]);
            }
        }
    }

    private static Dictionary<string, string> Resx(string language) =>
        XDocument.Load(Path.Combine(Root(), $"frontend/Diten.Web/Resources/Views/SupplyChain/SandopPlans/SandopPlansIndex.{language}.resx"))
            .Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty, StringComparer.Ordinal);

    private static string Read(string path) => File.ReadAllText(Path.Combine(Root(), path));
    private static string Root() { var dir = new DirectoryInfo(AppContext.BaseDirectory); while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "AGENTS.md"))) dir = dir.Parent; return dir?.FullName ?? throw new DirectoryNotFoundException(); }
}
