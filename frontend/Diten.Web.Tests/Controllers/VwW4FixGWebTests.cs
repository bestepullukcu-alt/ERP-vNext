using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Views.CRM.PharmacyReport;
using Diten.Web.Views.CRM.VisitPresentation;
using Diten.Web.Views.CRM.VisitReport;
using Diten.Web.Views.CRM.VisitWorkspace;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-g — the short (light) unplanned visit, Web side, on the REAL scripts, views and resx: AC-10 the create body
/// and the badge, AC-11 the presentation's short mode, AC-12 the short reports and the completeness fixture shared with the
/// CRM test, AC-13 the texts in seven languages, the renamed duration flag and the page help. Node runs the production
/// scripts; without Node the C# assertions stand alone.
/// </summary>
public sealed partial class VwW4FixEWebTests
{
    private static string[] ClassesIn(string html) => Regex.Matches(html, "class=\"([^\"]*)\"").SelectMany(m => m.Groups[1].Value.Split(' ')).Distinct().ToArray();

    // ═══ AC-10 — the create body, the dialog, the badge ═════════════════════════════════════════════════════════

    [Fact]
    public void FixG_AC10_the_body_carries_light_only_when_it_is_chosen_and_nothing_else_changes()
    {
        var node = RunNode(Require("VisitWorkspace/workspace-core.js", "C") + """
            const P = [{ productId: 'p1', role: 'promo' }];
            const body = (t, light) => C.unplannedBody(t, '2026-10-15', '10:30', 1760522400123, P, light);
            const doctor = { type: 'contact', id: 'c1', linkId: 'l1' }, pharmacy = { type: 'pharmacy', id: 'a7' };
            process.stdout.write(JSON.stringify({
              doctorLight: body(doctor, true), doctorFull: body(doctor, false), doctorBefore: C.unplannedBody(doctor, '2026-10-15', '10:30', 1760522400123, P),
              pharmacyLight: body(pharmacy, true), pharmacyFull: body(pharmacy, false),
              cards: [{ visitDepth: 'light', source: 'unplanned' }, { visitDepth: 'full', source: 'unplanned' }, { source: 'approved' }].map(v => C.cardModel(v, { nowMs: 0 }).light)
            }));
            """);
        if (node is null) { return; }
        var r = JsonDocument.Parse(node).RootElement;
        foreach (var target in new[] { "doctor", "pharmacy" })
        {
            var light = r.GetProperty(target + "Light");
            var full = r.GetProperty(target + "Full");
            Assert.Equal("light", light.GetProperty("visitDepth").GetString());
            Assert.False(full.TryGetProperty("visitDepth", out _), target);                   // not chosen → no field
            Assert.Equal(full.EnumerateObject().Select(p => p.Name + "=" + p.Value.GetRawText()),
                light.EnumerateObject().Where(p => p.Name != "visitDepth").Select(p => p.Name + "=" + p.Value.GetRawText()));
        }
        Assert.Equal(r.GetProperty("doctorBefore").GetRawText(), r.GetProperty("doctorFull").GetRawText());
        Assert.Equal([true, false, false], r.GetProperty("cards").EnumerateArray().Select(x => x.GetBoolean()));
    }

    [Fact]
    public void FixG_AC10_the_dialog_opens_with_the_short_visit_on_and_sends_the_reps_choice()
    {
        var view = View("VisitWorkspace");
        Assert.Contains("<input type=\"checkbox\" class=\"form-check-input\" id=\"vw-unp-light\" checked aria-describedby=\"vw-unp-light-hint\" />", view);
        Assert.Contains("@Localizer[\"UnpLightVisit\"]", view);
        Assert.Contains("@Localizer[\"UnpLightHint\"]", view);
        var js = Script("VisitWorkspace", "visit-workspace.js");
        Assert.Contains("(m.light ? '<span class=\"vw-pchip vw-light-badge\">' + esc(L.LightBadge || '')", js);   // the card
        Assert.Contains("(C.isLight(v) ? '<span class=\"vw-flag vw-light-badge\">", js);                          // the detail panel

        if (Smoke("visit-workspace-unplanned-smoke.js", "true", null) is not { } r) { return; }
        Assert.True(r.GetProperty("lightBeforePick").GetBoolean());
        Assert.Equal("light", r.GetProperty("doctorBody").GetProperty("visitDepth").GetString());
        Assert.True(r.GetProperty("lightOnReopen").GetBoolean());
        Assert.False(r.GetProperty("pharmacyBody").TryGetProperty("visitDepth", out _));        // the rep switched it off
    }

    // ═══ AC-11 — the presentation's short mode ══════════════════════════════════════════════════════════════════

    [Fact]
    public void FixG_AC11_a_short_visit_shows_no_slide_side_and_captures_nothing_until_the_presentation_is_opened()
    {
        if (PresentationSmoke("light") is not { } r) { return; }
        var rep = r.GetProperty("rep").GetString()!;
        Assert.True(r.GetProperty("shortClass").GetBoolean());                                  // the doctor's screen is hidden by it
        Assert.Equal("", r.GetProperty("slide").GetString());
        Assert.Contains(".vp-short .vp-doc { display: none; }", Script("VisitPresentation", "visit-presentation.css"));
        foreach (var drawn in new[] { "vp-nav", "vp-mini", "vp-strip" }) { Assert.DoesNotContain(drawn, ClassesIn(rep)); }
        Assert.DoesNotContain("İşaretler", rep);
        Assert.Contains("Kısa ziyaret — sunum zorunlu değil.", rep);
        Assert.Contains("Notlar", rep);
        Assert.Contains("data-field=\"note\"", rep);
        Assert.Contains("data-act=\"finish\"", rep);
        Assert.Contains("Ziyareti bitir", rep);
        Assert.Contains("data-act=\"open-presentation\"", rep);
        AssertNothingPresented(r.GetProperty("captureBody"), "Uğradım");

        // "open the presentation" → today's page, today's records
        var opened = r.GetProperty("repOpened").GetString()!;
        Assert.False(r.GetProperty("shortClassAfter").GetBoolean());
        foreach (var drawn in new[] { "vp-nav", "vp-mini", "vp-strip" }) { Assert.Contains(drawn, ClassesIn(opened)); }
        Assert.Contains("İşaretler", opened);
        Assert.DoesNotContain("open-presentation", opened);
        Assert.Contains("Gece idrarı", r.GetProperty("slideOpened").GetString());
        var timing = Assert.Single(r.GetProperty("captureOpened").GetProperty("productTimings").EnumerateArray());
        Assert.Equal(3, timing.GetProperty("seconds").GetInt32());                              // only the seconds after it was opened
        Assert.Single(r.GetProperty("captureOpened").GetProperty("slideTimings").EnumerateArray());
    }

    [Fact]
    public void FixG_AC11_the_short_visit_finishes_without_the_presentation_and_a_presented_one_goes_on()
    {
        if (PresentationSmoke("lightFinish") is not { } r) { return; }
        AssertNothingPresented(r.GetProperty("finishBody"), "Uğradım");
        Assert.Contains("Ziyaret bitti", r.GetProperty("summary").GetString());                 // today's summary + the report button
        Assert.Contains("data-act=\"report\"", r.GetProperty("summary").GetString());
        Assert.False(r.GetProperty("shortClassAfter").GetBoolean());

        var resumed = PresentationSmoke("lightResumed")!.Value;                                 // stored seconds are never lost
        Assert.False(resumed.GetProperty("shortClass").GetBoolean());
        Assert.Contains("vp-nav", ClassesIn(resumed.GetProperty("rep").GetString()!));
        Assert.Equal(42, Assert.Single(resumed.GetProperty("captureBody").GetProperty("productTimings").EnumerateArray()).GetProperty("seconds").GetInt32());

        var full = PresentationSmoke("add")!.Value;                                             // a full visit: unchanged
        Assert.DoesNotContain("open-presentation", full.GetProperty("rep").GetString());
    }

    private static void AssertNothingPresented(JsonElement body, string note)
    {
        foreach (var list in new[] { "productTimings", "slideTimings", "marks", "personalNotes" }) { Assert.Empty(body.GetProperty(list).EnumerateArray()); }
        Assert.Equal(note, body.GetProperty("note").GetString());
    }

    // ═══ AC-12 — the short reports ══════════════════════════════════════════════════════════════════════════════

    [Fact]
    public void FixG_AC12_the_pages_missing_answers_are_the_shared_fixtures()
    {
        var fixture = Path.GetFullPath(Path.Combine(WebRoot(), "..", "..", "services", "Diten.CrmService", "tests", "Diten.CrmService.Application.Tests",
            "VisitWorkspace", "Fixtures", "vw-w4-fix-g-missing.json"));
        using var doc = JsonDocument.Parse(File.ReadAllText(fixture));
        var node = RunNode(Require("VisitReport/report-core.js", "R") + Require("PharmacyReport/report-pharmacy-core.js", "P")
            + "const f = JSON.parse(require('fs').readFileSync('" + fixture.Replace("\\", "/") + "', 'utf8'));\n" + """
            const row = m => m.section + '|' + (m.productId || '') + '|' + m.field;
            process.stdout.write(JSON.stringify(f.cases.map(c => ({ sales: c.sentSales ? P.sentBody(c.body, c.light).pharmacy.sales.map(r => r.gskuId) : [], missing: (c.kind === 'pharmacy'
              ? P.missing(c.body, { competitorsListed: c.pharmacyCompetitorsListed, light: c.light })
              : R.missing(c.body, { kind: c.kind, light: c.light, plannedProductIds: c.planned, duePotentialProductIds: c.due, indicationProductIds: null,
                  totalDue: c.totalDue, competitorListedProductIds: c.competitorsListed }, {})).map(row) }))));
            """);
        if (node is null) { return; }
        var results = JsonDocument.Parse(node).RootElement.EnumerateArray().ToList();
        var cases = doc.RootElement.GetProperty("cases").EnumerateArray().ToList();
        Assert.True(cases.Count >= 11);
        for (var i = 0; i < cases.Count; i++)
        {
            var expected = cases[i].GetProperty("missing").EnumerateArray().Select(x => x.GetString()!).Order(StringComparer.Ordinal);
            var actual = results[i].GetProperty("missing").EnumerateArray().Select(x => x.GetString()!).Order(StringComparer.Ordinal).ToArray();
            Assert.True(expected.SequenceEqual(actual), cases[i].GetProperty("name").GetString() + " → " + string.Join(", ", actual));
            if (!cases[i].TryGetProperty("sentSales", out var sent)) { continue; }                  // F-6 — the sales rows the sent report keeps
            Assert.Equal(sent.EnumerateArray().Select(x => x.GetString()), results[i].GetProperty("sales").EnumerateArray().Select(x => x.GetString()));
        }

        Assert.Equal(3, cases.Count(c => c.TryGetProperty("sentSales", out _)));
    }

    /// <summary>F-8c — a product's name is text on the short report's products step and on its summary, never markup.</summary>
    [Fact]
    public void FixG_F8c_a_product_name_is_escaped_on_the_short_report()
    {
        if (ReportSmoke("lightMarkup") is not { } r) { return; }
        foreach (var drawn in new[] { "products", "summaryMissing", "summary" })
        {
            var html = r.GetProperty(drawn).GetString()!;
            Assert.DoesNotContain("<img", html);
            Assert.Contains("&lt;img src=x onerror=alert(1)&gt; &amp; Ürofleks", html);
        }
    }

    /// <summary>F-8d — a short visit whose execution carries only a mark (no seconds) goes on with the presentation; the mark is sent again.</summary>
    [Fact]
    public void FixG_F8d_a_short_visit_with_only_a_mark_opens_with_the_presentation()
    {
        if (PresentationSmoke("lightMarked") is not { } r) { return; }
        Assert.False(r.GetProperty("shortClass").GetBoolean());
        Assert.Contains("vp-nav", ClassesIn(r.GetProperty("rep").GetString()!));
        Assert.Equal("interested", Assert.Single(r.GetProperty("captureBody").GetProperty("marks").EnumerateArray()).GetProperty("interest").GetString());
    }

    [Fact]
    public void FixG_AC12_the_steps_follow_the_servers_depth_and_a_presented_answer_belongs_to_the_products_step()
    {
        var node = RunNode(Require("VisitReport/report-core.js", "R") + Require("PharmacyReport/report-pharmacy-core.js", "P") + """
            const body = { productSections: [{ productId: 'a' }, { productId: 'b' }] };
            const miss = { section: 'product', productId: 'a', field: 'presented' };
            process.stdout.write(JSON.stringify({
              light: R.steps('doctor', body, {}, true).map(s => s.key), full: R.steps('doctor', body, {}, false).map(s => s.key),
              ctx: [R.contextOf({ visitDepth: 'light' }).light, R.contextOf({ visitDepth: 'full' }).light, R.contextOf({}).light],
              step: [R.stepOf(miss, 'doctor', true), R.stepOf(miss, 'doctor', false)], count: R.missingByStep([miss, miss], 'doctor', true),
              added: [R.addedSection('x', true).presented, R.addedSection('x', false).presented, R.addedSection('x', true).unplanned],
              pharmacy: P.stepsOf(P.isLight({ visitDepth: 'light' })), pharmacyFull: P.stepsOf(P.isLight({ visitDepth: 'full' })),
              gsku: P.addGsku({ stock: [], sales: [] }, 'g1', true), gskuFull: P.addGsku({ stock: [], sales: [] }, 'g1')
            }));
            """);
        if (node is null) { return; }
        var r = JsonDocument.Parse(node).RootElement;
        string[] List(string name) => r.GetProperty(name).EnumerateArray().Select(x => x.ToString()).ToArray();
        Assert.Equal(["general", "products", "safety", "summary"], List("light"));
        Assert.Equal(["general", "p:a", "p:b", "safety", "doctor", "summary"], List("full"));
        Assert.Equal(["True", "False", "False"], List("ctx"));
        Assert.Equal(["products", "p:a"], List("step"));
        Assert.Equal(2, r.GetProperty("count").GetProperty("products").GetInt32());
        Assert.Equal(["True", "", "True"], List("added"));
        Assert.Equal(["general", "stock", "safety", "summary"], List("pharmacy"));
        Assert.Equal(["general", "stock", "order", "market", "safety", "summary"], List("pharmacyFull"));
        Assert.Equal((1, 0), (r.GetProperty("gsku").GetProperty("stock").GetArrayLength(), r.GetProperty("gsku").GetProperty("sales").GetArrayLength()));
        Assert.Equal((1, 1), (r.GetProperty("gskuFull").GetProperty("stock").GetArrayLength(), r.GetProperty("gskuFull").GetProperty("sales").GetArrayLength()));
    }

    [Fact]
    public void FixG_AC12_the_doctor_wizard_asks_was_it_presented_and_sends_the_short_body()
    {
        if (ReportSmoke("light") is not { } r) { return; }
        Assert.Contains("vr-light", r.GetProperty("chips").GetString());
        Assert.Contains("Kısa ziyaret", r.GetProperty("chips").GetString());
        var steps = r.GetProperty("steps").GetString()!;
        Assert.Equal(4, Regex.Matches(steps, "data-act=\"step\"").Count);
        Assert.DoesNotContain("Doktor profili", steps);
        var products = r.GetProperty("products").GetString()!;
        Assert.Contains("Ürofleks", products);
        Assert.Contains("Sunuldu mu?", products);
        Assert.Contains("ekstra ürün", products);
        Assert.Contains("id=\"vr-add-search\"", products);                                      // "+ unplanned product presented"
        Assert.Contains("data-act=\"bool\" data-path=\"productSections.0.presented\" data-value=\"false\"", products);
        Assert.DoesNotContain("vr-groups", products);                                           // no A / B / C sections
        Assert.DoesNotContain("vr-add-search", r.GetProperty("general").GetString());
        Assert.Contains("data-key=\"products\">Ürofleks · sunuldu mu", r.GetProperty("summaryMissing").GetString());
        Assert.True(r.GetProperty("gotoProducts").GetBoolean());
        Assert.Equal(0, r.GetProperty("submitsWhileMissing").GetInt32());
        Assert.Contains("aria-checked=\"true\" class=\"vr-seg-btn active\"", r.GetProperty("answered").GetString());
        Assert.Contains("Tutukon", r.GetProperty("afterAdd").GetString());                      // the added product: on the same step
        Assert.Equal(4, Regex.Matches(r.GetProperty("stepsAfter").GetString()!, "data-act=\"step\"").Count);
        Assert.Contains("Sunulmadı", r.GetProperty("summary").GetString());
        Assert.Contains("Gönderime hazır", r.GetProperty("chipsReady").GetString());
        Assert.Equal(new[] { false, true }, r.GetProperty("submitBody").GetProperty("productSections").EnumerateArray().Select(s => s.GetProperty("presented").GetBoolean()));
        Assert.False(r.GetProperty("submitBody").TryGetProperty("visitDepth", out _));          // the CRM reads the stored visit
        Assert.Equal(0, r.GetProperty("gskuCalls").GetInt32());
    }

    // ═══ AC-13 — the texts ══════════════════════════════════════════════════════════════════════════════════════

    public static readonly TheoryData<string, string[]> FixGKeys = new()
    {
        { "VisitWorkspace", ["LightBadge", "UnpLightVisit", "UnpLightHint", "Err_planned_visit_depth_invalid", "Err_planned_visit_depth_unplanned_only"] },
        { "VisitPresentation", ["LightVisitText", "OpenPresentation"] },
        { "VisitReport", ["LightBadge", "StepProducts", "PresentedQuestion", "PresentedYes", "PresentedNo", "LightProductsHint", "LightNoProducts", "LightProductAdded", "Field_presented"] },
        { "PharmacyReport", ["LightBadge", "LightStockHint"] }
    };

    [Theory]
    [MemberData(nameof(FixGKeys))]
    public void FixG_AC13_every_new_text_is_in_seven_languages_and_on_the_pages_key_list(string page, string[] keys)
    {
        var listed = page switch
        {
            "VisitWorkspace" => VisitWorkspaceIndex.ScriptKeys.Concat(VisitWorkspaceIndex.ViewKeys),
            "VisitPresentation" => VisitPresentationIndex.ScriptKeys.Concat(VisitPresentationIndex.ViewKeys),
            "VisitReport" => VisitReportIndex.ScriptKeys.Concat(VisitReportIndex.ViewKeys),
            _ => PharmacyReportIndex.ScriptKeys.Concat(PharmacyReportIndex.ViewKeys)
        };
        Assert.Empty(keys.Except(listed));
        var english = Resx(page, page + "Index", "en");
        foreach (var culture in Cultures)
        {
            var texts = Resx(page, page + "Index", culture);
            foreach (var key in keys)
            {
                Assert.True(texts.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value), $"{page} '{culture}' {key}");
                Assert.Equal(Regex.Matches(english[key], "\\{\\d\\}").Count, Regex.Matches(value!, "\\{\\d\\}").Count);
                if (culture is not ("" or "en")) { Assert.NotEqual(english[key], value); }
            }
            if (page == "VisitWorkspace") { Assert.Equal(texts["LightBadge"], texts["UnpLightVisit"]); }
        }
        if (page != "VisitPresentation") { Assert.Equal("Kısa ziyaret", Resx(page, page + "Index", "tr")["LightBadge"]); }
    }

    [Fact]
    public void FixG_AC13_the_duration_flag_is_no_longer_called_a_short_visit_in_any_language()
    {
        Assert.Equal("Kısa süre", Resx("VisitEvidenceFlags", "VisitEvidenceFlagsIndex", "tr")["Flag_short_visit"]);
        Assert.Equal("Kısa süre eşiği", Resx("VisitEvidenceSettings", "VisitEvidenceSettingsIndex", "tr")["F_shortVisitSeconds"]);
        foreach (var culture in Cultures)
        {
            var shortVisit = Resx("VisitWorkspace", "VisitWorkspaceIndex", culture)["LightBadge"];
            var flags = Resx("VisitEvidenceFlags", "VisitEvidenceFlagsIndex", culture);
            var settings = Resx("VisitEvidenceSettings", "VisitEvidenceSettingsIndex", culture);
            var presentation = Resx("VisitPresentation", "VisitPresentationIndex", culture);
            var values = new List<string>
            {
                flags["Flag_short_visit"], settings["F_shortVisitSeconds"], settings["R_shortVisitSeconds"], settings["PvShort"], settings["XRulesHint"],
                presentation["DurationConsistency"], presentation["ShortVisitWarning"]
            };
            if (culture.Length > 0) { values.Add(PageHelp(culture)["Help.CRMVISITEVIDENCEFLAGS.Purpose"]); }
            Assert.All(values, v => Assert.False(string.IsNullOrWhiteSpace(v)));
            Assert.All(values, v => Assert.DoesNotContain(shortVisit, v, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void FixG_AC13_the_page_help_has_a_short_visit_step_that_says_when_what_differs_and_what_counts()
    {
        foreach (var culture in Cultures.Where(c => c.Length > 0))
        {
            var help = PageHelp(culture);
            var page = Resx("VisitWorkspace", "VisitWorkspaceIndex", culture);
            var step = help["Help.VISITWORKSPACE.Step5"];
            Assert.Contains(page["LightBadge"], step);                                          // the choice, in the screen's own words
            Assert.Contains(page["UnplannedVisit"], step);
            Assert.False(string.IsNullOrWhiteSpace(help["Help.VISITWORKSPACE.Step5Title"]));
            Assert.False(help.ContainsKey("Help.VISITWORKSPACE.Step6"));                        // the panel's limit: five steps
        }
        var tr = PageHelp("tr")["Help.VISITWORKSPACE.Step5"];
        foreach (var said in new[] { "sunum zorunlu değildir", "kısa rapor yeter", "sıklık hedefine sayılmaz", "son ziyaret tarihini günceller" }) { Assert.Contains(said, tr); }
        Assert.Contains("“Yapılamadı”", PageHelp("tr")["Help.VISITWORKSPACE.Step4"]);            // "close what did not happen" moved, not lost
    }

    private static Dictionary<string, string> PageHelp(string culture)
        => XDocument.Load(Path.Combine(WebRoot(), "Resources", "PageHelpResource." + culture + ".resx")).Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);
}

public sealed partial class VwW4PharmacyThresholdsWebTests
{
    /// <summary>F-6 on the page: a short pharmacy report whose draft carries a sales row without its trend is sent (and corrected)
    /// without that row; the row with a trend goes.</summary>
    [Fact]
    public void FixG_F6_the_pharmacy_page_sends_a_short_report_without_the_left_over_sales_row()
    {
        if (Smoke("pharmacy-report-smoke.js", PharmacyReportIndex.ScriptKeys, "PharmacyReport", "PharmacyReportIndex", "lightSales") is not { } r) { return; }
        Assert.Equal(JsonValueKind.Null, r.GetProperty("createError").ValueKind);
        Assert.Equal(["G1", "G9"], r.GetProperty("salesRows").EnumerateArray().Select(x => x.GetString()));
        string?[] Sales(JsonElement body) => body.GetProperty("pharmacy").GetProperty("sales").EnumerateArray().Select(x => x.GetProperty("gskuId").GetString()).ToArray();
        Assert.Equal(["G1"], Sales(r.GetProperty("submitBody")));
        Assert.Equal(["G1"], Sales(r.GetProperty("amendBody").GetProperty("v2")));
    }

    [Fact]
    public void FixG_AC12_the_pharmacy_short_report_has_four_steps_no_seeded_row_and_an_optional_stock()
    {
        Assert.Contains("id=\"ph-chip-light\"", File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", "PharmacyReport", "Index.cshtml"), Encoding.UTF8));
        if (Smoke("pharmacy-report-smoke.js", PharmacyReportIndex.ScriptKeys, "PharmacyReport", "PharmacyReportIndex", "light") is not { } r) { return; }
        Assert.Equal(JsonValueKind.Null, r.GetProperty("createError").ValueKind);
        Assert.True(r.GetProperty("badgeShown").GetBoolean());
        Assert.Empty(r.GetProperty("stockRows").EnumerateArray());
        Assert.Empty(r.GetProperty("salesRows").EnumerateArray());
        Assert.Equal(["general", "stock", "safety", "summary"], r.GetProperty("steps").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("general", r.GetProperty("stepAfterMarket").GetString());
        Assert.Equal(("stock", "safety", "summary"), (r.GetProperty("second").GetString(), r.GetProperty("third").GetString(), r.GetProperty("fourth").GetString()));
        Assert.True(r.GetProperty("nextHidden").GetBoolean());
        var stock = r.GetProperty("stockHtml").GetString()!;
        Assert.Contains("İsteğe bağlı: ürün eklerseniz stok düzeyini de seçin.", stock);
        Assert.Contains("id=\"ph-gsku-q\"", stock);
        Assert.DoesNotContain("Satış", r.GetProperty("summaryHtml").GetString());               // no sales / competitor chips
        Assert.Contains("ph-alert-success", r.GetProperty("summaryHtml").GetString());          // complete with no row at all
        Assert.Equal(["G1"], r.GetProperty("rowsAfterAdd").GetProperty("stock").EnumerateArray().Select(x => x.GetString()));
        Assert.Empty(r.GetProperty("rowsAfterAdd").GetProperty("sales").EnumerateArray());
        Assert.Equal(0, r.GetProperty("postsWithoutLevel").GetInt32());
        Assert.Equal("low", Assert.Single(r.GetProperty("submitBody").GetProperty("pharmacy").GetProperty("stock").EnumerateArray()).GetProperty("levelCode").GetString());
        Assert.Equal(0, r.GetProperty("competitorCalls").GetInt32());
    }
}
