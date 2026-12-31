using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Views.CRM.PharmacyReport;
using Diten.Web.Views.CRM.VisitEvidenceSettings;
using Diten.Web.Views.CRM.VisitPresentation;
using Diten.Web.Views.CRM.VisitReport;
using Diten.Web.Views.CRM.VisitWorkspace;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-n — the hand-written CRM searches on the REAL page scripts and resx (Js/vw-w4-fix-n-search-smoke.js releases
/// the answers by hand): a slow answer of an older text never draws, the rows of the text before are gone at once, a failed
/// search is not "nothing found", and the unplanned visit is saved for the name on the screen. Also the start dialog of a
/// short visit and a pharmacy's own words and single name. Without Node the C# assertions stand alone.
/// </summary>
public sealed class VwW4FixNSearchRaceWebTests
{
    private const string Workspace = "VisitWorkspace/VisitWorkspaceIndex";
    private const string Report = "PharmacyReport/PharmacyReportIndex";
    private const string Presentation = "VisitPresentation/VisitPresentationIndex";
    private const string Planning = "VisitPlanning/VisitPlanningIndex";

    // ═══ one race, every search box ═════════════════════════════════════════════════════════════════════════════

    [Theory]
    // scenario, texts, "searching", the failed text, the empty text ("" = the box says nothing of its own)
    [InlineData("unplanned", Workspace, "Aranıyor…", "Arama tamamlanamadı", "Doktor bulunamadı.")]
    [InlineData("pharmacy", Workspace, "Aranıyor…", "Arama tamamlanamadı", "Eczane bulunamadı.")]
    [InlineData("products", Workspace, "Aranıyor…", "Ürünler okunamadı", "Eşleşen ürün yok.")]
    [InlineData("extra", Workspace, "", "Ürünler okunamadı", "Eşleşen ürün yok.")]
    [InlineData("reportGsku", Report, "Aranıyor…", "Arama tamamlanamadı", "Sonuç yok.")]
    [InlineData("reportContact", Report, "Aranıyor…", "Arama tamamlanamadı", "Sonuç yok.")]
    [InlineData("reps", "VisitEvidenceSettings/VisitEvidenceSettingsIndex", "Aranıyor…", "Liste okunamadı", "Temsilci seçin")]
    [InlineData("reportAdd", "VisitReport/VisitReportIndex", "Yükleniyor…", "Bu liste okunamadı.", "Eşleşen ürün yok.")]
    [InlineData("accounts", "VisitPlanning/VisitPlanningIndex", "", "Hesaplar okunamadı", "Eşleşen hesap yok.")]
    [InlineData("picker", "VisitPlanning/VisitPlanningIndex", "", "Ürün listesi şu anda okunamıyor.", "Aramaya uyan ürün yok.")]
    [InlineData("claims", "Claims/ClaimsForm", "Yükleniyor…", "dependency_unavailable", "Eşleşen okunabilir belge yok.")]
    [InlineData("path", "KnowledgePaths/KnowledgePathStudio", "Yükleniyor…", "failed", "Eşleşen kayıt yok.")]
    public void Only_the_last_search_draws_and_the_rows_before_are_gone_at_once(string scenario, string texts, string searching, string failed, string none)
    {
        if (Smoke(scenario, texts) is not { } r) { return; }
        string S(string name) => r.GetProperty(name).GetString()!;

        Assert.Contains("BIRINCI", S("first"));
        Assert.DoesNotContain("BIRINCI", S("typed"));                 // before the new search is even sent
        Assert.Contains(searching, S("typed"));
        Assert.Equal(3, r.GetProperty("sent").GetInt32());            // a pending search never holds the next one back
        foreach (var old in new[] { "BIRINCI", "IKINCI" }) { Assert.DoesNotContain(old, S("lateBeforeLast")); }
        Assert.Contains("UCUNCU", S("last"));
        Assert.DoesNotContain("IKINCI", S("last"));
        Assert.Contains(failed, S("failed"));
        if (scenario != "reps") { Assert.DoesNotContain(none, S("failed")); }
        Assert.DoesNotContain("UCUNCU", S("failed"));
        Assert.Contains(none, S("none"));
        Assert.DoesNotContain(failed, S("none"));
    }

    // ═══ the unplanned visit: the saved id is the shown name ════════════════════════════════════════════════════

    [Theory]
    [InlineData("unplanned", "DR HARZADIN")]
    [InlineData("pharmacy", "HARZADIN ECZANESI")]
    public void The_unplanned_visit_is_saved_for_the_name_on_the_screen(string scenario, string name)
    {
        if (Smoke(scenario, Workspace) is not { } r) { return; }
        string S(string key) => r.GetProperty(key).GetString()!;
        bool B(string key) => r.GetProperty(key).GetBoolean();

        Assert.True(B("staleSaveDisabled"));                          // a row that is no longer listed cannot be picked
        Assert.Equal(name, S("pickedBox"));
        Assert.Contains("aria-current=\"true\"", S("picked"));
        Assert.Single(Regex.Matches(S("picked"), "<button"));         // the chosen row alone
        Assert.False(B("pickedSaveDisabled"));
        Assert.Equal(name, S("afterLateBox"));                        // the older answer arrives after the pick: nothing moves
        Assert.Equal(S("picked"), S("afterLate"));
        Assert.Equal("id-HARZADIN", S("savedId"));
        Assert.True(B("retypedSaveDisabled"));                        // another text: nothing is chosen any more
        Assert.DoesNotContain("HARZADIN", S("retyped"));
        Assert.DoesNotContain("ESKI", S("otherType"));                // the answer of the other target type
    }

    [Fact]
    public void A_chosen_rep_stays_the_selected_one_and_a_document_off_the_screen_is_not_chosen()
    {
        if (Smoke("reps", "VisitEvidenceSettings/VisitEvidenceSettingsIndex") is not { } reps) { return; }
        foreach (var key in new[] { "pickedWhileSearching", "pickedAfterAnswer" })
        {
            Assert.Matches("value=\"rep-AYSE\" selected", reps.GetProperty(key).GetString()!);
        }

        var claims = Smoke("claims", "Claims/ClaimsForm")!.Value;
        Assert.False(claims.GetProperty("nextAfterPick").GetBoolean());
        Assert.True(claims.GetProperty("nextAfterTyping").GetBoolean());

        Assert.DoesNotContain("ESKI", Smoke("extra", Workspace)!.Value.GetProperty("reopened").GetString()!);
        foreach (var scenario in new[] { "reportGsku", "reportContact" })
        {
            Assert.Equal("Son ", Smoke(scenario, Report)!.Value.GetProperty("boxAsTyped").GetString()); // the text is left as typed
        }
    }

    // ═══ the start of a short visit; a pharmacy's name once ═════════════════════════════════════════════════════

    [Fact]
    public void A_short_visit_starts_the_visit_not_the_presentation_and_a_pharmacy_is_named_once()
    {
        var view = View("VisitWorkspace");
        Assert.Contains("id=\"vw-e3-begin-icon\"", view);
        Assert.Contains("<span id=\"vw-e3-begin-label\">@Localizer[\"E3Begin\"]</span>", view);

        if (Smoke("start", Workspace) is not { } r) { return; }
        var full = r.GetProperty("full");
        Assert.Equal("Sunumu başlat", full.GetProperty("begin").GetString());
        Assert.Contains("bx-slideshow", full.GetProperty("icon").GetString());
        Assert.Contains("sunum açılır", full.GetProperty("band").GetString());
        Assert.Contains("Örnek Hastanesi", full.GetProperty("target").GetString());
        Assert.Contains("Örnek Hastanesi", full.GetProperty("card").GetString());

        // running: a full visit goes back to its presentation, a short one has none — it goes back to the visit
        Assert.Contains("Sunuma dön", r.GetProperty("fullRunning").GetString());
        Assert.Contains("Ziyarete dön", r.GetProperty("lightRunning").GetString());
        Assert.DoesNotContain("unuma dön", r.GetProperty("lightRunning").GetString());
        Assert.Contains("Ziyareti bitir", r.GetProperty("lightRunning").GetString());

        var light = r.GetProperty("light");
        Assert.Equal("Ziyareti başlat", light.GetProperty("begin").GetString());
        Assert.DoesNotContain("bx-slideshow", light.GetProperty("icon").GetString());
        Assert.Contains("kısa ziyaret ekranı açılır", light.GetProperty("band").GetString());
        Assert.DoesNotContain("sunum", light.GetProperty("band").GetString());
        Assert.Single(Regex.Matches(light.GetProperty("target").GetString()!, "ÖRNEK ECZANESİ"));
        Assert.Single(Regex.Matches(light.GetProperty("card").GetString()!, "ÖRNEK ECZANESİ"));
    }

    [Fact]
    public void The_presentation_page_of_a_pharmacy_speaks_of_the_pharmacy_and_a_doctor_page_is_unchanged()
    {
        if (Smoke("visitDoctor", Presentation) is not { } doctor) { return; }
        Assert.StartsWith("Örnek Hastanesi · başladı ", doctor.GetProperty("line").GetString());
        Assert.Contains("doktor görmez", doctor.GetProperty("note").GetString());
        foreach (var text in new[] { "Dr. Ada Örnek · Örnek Hastanesi · ", "Doktor onayı", "Görüşmeyi onaylıyorum (doktor)" })
        {
            Assert.Contains(text, doctor.GetProperty("summary").GetString());
        }

        var pharmacy = Smoke("visitPharmacy", Presentation)!.Value;
        Assert.StartsWith("Başladı ", pharmacy.GetProperty("line").GetString());
        Assert.Contains("eczane görmez", pharmacy.GetProperty("note").GetString());
        var summary = pharmacy.GetProperty("summary").GetString()!;
        Assert.Single(Regex.Matches(summary, "ÖRNEK ECZANESİ"));
        foreach (var text in new[] { "Eczane onayı", "eczane onayı istiyor", "Görüşmeyi onaylıyorum (eczane yetkilisi)" }) { Assert.Contains(text, summary); }
        Assert.DoesNotContain("oktor", summary);

        var sample = Smoke("visitPharmacySample", Presentation)!.Value.GetProperty("summary").GetString()!;
        Assert.Contains("eczane yetkilisinin imzası gerekir", sample); // the same rule (a sample asks for a signature), its own words
        Assert.DoesNotContain("oktor", sample);

        Assert.StartsWith("Başladı ", Smoke("visitNoAccount", Presentation)!.Value.GetProperty("line").GetString()); // no " · başladı"
    }

    [Fact]
    public void Later_names_the_server_s_last_moment_in_local_time_and_invents_none()
    {
        if (Smoke("visitDoctor", Presentation) is not { } doctor) { return; }
        var summary = doctor.GetProperty("summary").GetString()!;
        Assert.Contains("En geç: 18 Eki 2026 02:59 · takvime döner", summary); // a moment, not a day (N-6): 2026-10-17T23:59:59Z in Istanbul
        Assert.DoesNotContain("48", summary);

        var none = Smoke("visitNoDeadline", Presentation)!.Value.GetProperty("summary").GetString()!;
        Assert.Contains("takvime döner", none);
        Assert.DoesNotContain("En geç", none);
        Assert.All(new[] { "", "en", "tr", "fr", "es", "zh", "ar", "ru" }, c => Assert.DoesNotContain("48", Resx(Presentation, c)["LaterHint"] + Resx(Presentation, c)["LaterHintUntil"]));
    }

    [Fact]
    public void No_part_of_a_pharmacy_s_presentation_page_says_doctor()
    {
        if (Smoke("tabletDoctor", Presentation) is not { } doctor) { return; }
        var rep = doctor.GetProperty("before").GetProperty("rep").GetString()!;
        foreach (var text in new[] { "Doktor moduna geç", "Doktorun gördüğü", "Bu doktor için" }) { Assert.Contains(text, rep); }
        Assert.Equal(JsonValueKind.Null, doctor.GetProperty("before").GetProperty("area").ValueKind); // the view's own name stays

        var pharmacy = Smoke("tabletPharmacy", Presentation)!.Value;
        rep = pharmacy.GetProperty("before").GetProperty("rep").GetString()!;
        foreach (var text in new[] { "Eczane moduna geç", "Eczanenin gördüğü", "Bu eczane için" }) { Assert.Contains(text, rep); }
        Assert.Equal("Eczane ekranı", pharmacy.GetProperty("before").GetProperty("area").GetString());
        Assert.DoesNotContain("oktor", pharmacy.GetRawText().Replace("\"scenario\":\"tabletPharmacy\"", ""));

        var desktop = Smoke("visitPharmacy", Presentation)!.Value.GetProperty("before").GetProperty("hint").GetString();
        Assert.Equal("Eczane ekranı · temsilci notları görünmez", desktop);
        // the PIN-open button is not reached by the scenario: no text that names the doctor is read past personText
        var script = File.ReadAllText(Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", "VisitPresentation", "visit-presentation.js"));
        Assert.DoesNotMatch(@"\bL\.(DoctorScreen|DoctorScreenHint|BackToDoctor|DoctorMode|DoctorSees|ForThisDoctor)\b", script);
    }

    // ═══ another institution is opened (N-1); one save per dialog (N-3) ═════════════════════════════════════════

    [Fact]
    public void An_institution_shows_and_saves_only_its_own_doctors()
    {
        if (Smoke("doctors", Planning) is not { } r) { return; }
        Assert.Equal("Yükleniyor…", r.GetProperty("waiting").GetString());
        Assert.Equal("{\"accounts\":[],\"contacts\":0}", r.GetProperty("earlySaved").GetRawText()); // N-7: "select all" with nothing loaded chooses nothing
        Assert.Contains("DR A0", r.GetProperty("first").GetString());
        Assert.Equal("", r.GetProperty("opening").GetString());            // the doctors of the one before are gone at the click
        Assert.Equal("Yükleniyor…", r.GetProperty("hint").GetString());
        Assert.Equal("", r.GetProperty("count").GetString());
        Assert.False(r.GetProperty("staleTicked").GetBoolean());
        Assert.Contains("DR B0", r.GetProperty("second").GetString());
        Assert.DoesNotContain("DR A0", r.GetProperty("second").GetString());
        Assert.True(r.GetProperty("ownTicked").GetBoolean());
        Assert.Equal(["B|doc-B0|link-B0"], r.GetProperty("saved").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.Equal(["doc-B0"], r.GetProperty("allSaved").GetProperty("contacts").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.Contains("DR A0", r.GetProperty("back").GetString());
        Assert.Equal("", r.GetProperty("backHint").GetString());

        var late = Smoke("doctorsLate", Planning)!.Value;
        Assert.Contains("DR B0", late.GetProperty("table").GetString());
        Assert.DoesNotContain("DR A", late.GetProperty("table").GetString());
        Assert.Equal("1", late.GetProperty("count").GetString());          // not the five of the institution before
        Assert.Contains("ECZANE B0", late.GetProperty("pharmacies").GetString());
        Assert.DoesNotContain("ECZANE A", late.GetProperty("pharmacies").GetString());
        Assert.Equal("1", late.GetProperty("pharmacyCount").GetString());
        Assert.Contains("DR B0", late.GetProperty("afterQuick").GetString());
        Assert.DoesNotContain("DR B1", late.GetProperty("afterQuick").GetString()); // the answer of the filter left behind
    }

    [Fact]
    public void An_unplanned_visit_is_saved_once_and_an_old_answer_leaves_the_new_dialog_open()
    {
        if (Smoke("saveTwice", Workspace) is not { } r) { return; }
        Assert.True(r.GetProperty("savingDisabled").GetBoolean());
        Assert.True(r.GetProperty("savingDisabledAfterSync").GetBoolean());
        Assert.Equal(1, r.GetProperty("sent").GetInt32());
        Assert.False(r.GetProperty("newDisabled").GetBoolean());
        Assert.Equal(0, r.GetProperty("hiddenByOld").GetArrayLength());
        Assert.Equal(1, r.GetProperty("toastOfOld").GetArrayLength());     // the rep still hears that the first one is saved
        Assert.Equal("DR Iki", r.GetProperty("newBox").GetString());
        Assert.False(r.GetProperty("errorInNew").GetBoolean());
        Assert.Equal(2, r.GetProperty("toasts").GetInt32());               // … or that it was refused
        Assert.True(r.GetProperty("stillSaving").GetBoolean());            // an old answer does not open the button of the new save
        Assert.Equal(["vw-unplanned-modal"], r.GetProperty("hiddenByOwn").EnumerateArray().Select(x => x.GetString()!).ToArray());
        // closed while the save is on its way: the answer is a toast, not a line in a dialog nobody sees
        Assert.Equal([Resx(Workspace, "tr")["ActionFailed"]], r.GetProperty("closedToasts").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.False(r.GetProperty("closedBox").GetBoolean());
        Assert.False(r.GetProperty("reopenedDisabled").GetBoolean());
        Assert.Equal([Resx(Workspace, "tr")["Saved"]], r.GetProperty("closedSaved").EnumerateArray().Select(x => x.GetString()!).ToArray());
    }

    [Fact]
    public void The_products_of_a_visit_are_saved_once_and_an_old_answer_leaves_the_new_dialog_open()
    {
        if (Smoke("extraTwice", Workspace) is not { } r) { return; }
        Assert.True(r.GetProperty("savingDisabled").GetBoolean());
        Assert.Equal(1, r.GetProperty("sent").GetInt32());
        Assert.Equal(0, r.GetProperty("hiddenByOld").GetArrayLength());
        Assert.Equal(1, r.GetProperty("toastOfOld").GetInt32());
        Assert.Contains("DR v2", r.GetProperty("target").GetString());
        Assert.False(r.GetProperty("errorInNew").GetBoolean());
        Assert.Equal(1, r.GetProperty("toastOfRefused").GetInt32());
        Assert.True(r.GetProperty("stillSaving").GetBoolean());
        Assert.True(r.GetProperty("ownError").GetBoolean());
        Assert.True(r.GetProperty("againEnabled").GetBoolean());
        Assert.Equal(["vw-xp-modal"], r.GetProperty("hiddenByOwn").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.Equal(["v1", "v2", "v3", "v3"], r.GetProperty("bodies").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.Equal([Resx(Workspace, "tr")["ActionFailed"]], r.GetProperty("closedToasts").EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.False(r.GetProperty("closedBox").GetBoolean());
    }

    // ═══ the texts ══════════════════════════════════════════════════════════════════════════════════════════════

    [Fact]
    public void Every_new_text_is_on_the_page_and_translated_in_seven_languages()
    {
        var keys = new (string File, string[] Keys, string[]? Script)[]
        {
            (Workspace, ["UnpSearching", "UnpSearchFailed", "UnpPharmacyNoMatches", "E3BeginLight", "AlertText_today_start_light", "Action_visit"], VisitWorkspaceIndex.ScriptKeys),
            (Report, ["Searching", "SearchFailed", "SearchNone"], PharmacyReportIndex.ScriptKeys),
            ("VisitEvidenceSettings/VisitEvidenceSettingsIndex", ["LookSearching"], VisitEvidenceSettingsIndex.ScriptKeys),
            ("VisitPlanning/VisitPlanningIndex", ["AccountsReadFailed"], null),
            (Presentation, ["VisitNotePlaceholderPharmacy", "SignatureTitleApprovalPharmacy", "SignatureTitleSamplePharmacy", "SignatureTextApprovalPharmacy",
                "SignatureTextSamplePharmacy", "ConfirmVisitPharmacy", "SignedPharmacy", "StartedLineNoAccount",
                "DoctorScreenPharmacy", "DoctorScreenHintPharmacy", "BackToDoctorPharmacy", "DoctorModePharmacy", "DoctorSeesPharmacy", "ForThisDoctorPharmacy", "LaterHintUntil"], VisitPresentationIndex.ScriptKeys)
        };
        foreach (var (file, names, script) in keys)
        {
            var english = Resx(file, "en");
            foreach (var name in names)
            {
                if (script is not null) { Assert.Contains(name, script); }
                Assert.Equal(english[name], Resx(file, "")[name]);
                foreach (var culture in new[] { "tr", "fr", "es", "zh", "ar", "ru" })
                {
                    var value = Resx(file, culture)[name];
                    Assert.False(string.IsNullOrWhiteSpace(value), culture + ":" + name);
                    Assert.NotEqual(english[name], value);
                    Assert.Equal(english[name].Contains("{0}"), value.Contains("{0}"));
                    if (culture == "ar") { Assert.Matches("[\\u0600-\\u06ff]", value); }
                    if (culture == "ru") { Assert.Matches("[\\u0400-\\u04ff]", value); }
                    if (culture == "zh") { Assert.Matches("[\\u4e00-\\u9fff]", value); }
                }
            }
        }

        Assert.Contains("E3Begin", VisitWorkspaceIndex.ScriptKeys);   // the script writes the label back on a full visit
        Assert.Contains("AccountsReadFailed = Localizer[\"AccountsReadFailed\"].Value",
            File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", "VisitPlanning", "_IndexL10n.cshtml")));
    }

    // ═══ helpers ════════════════════════════════════════════════════════════════════════════════════════════════

    private static JsonElement? Smoke(string scenario, string texts)
    {
        var web = WebRoot();
        var file = Path.Combine(Path.GetTempPath(), "vwfn-" + Guid.NewGuid().ToString("N") + ".json");
        var tr = Resx(texts, "tr");
        string[]? published = texts switch                            // a page gives its script these texts only
        {
            Workspace => VisitWorkspaceIndex.ScriptKeys, Report => PharmacyReportIndex.ScriptKeys, Presentation => VisitPresentationIndex.ScriptKeys,
            "VisitReport/VisitReportIndex" => VisitReportIndex.ScriptKeys, "VisitEvidenceSettings/VisitEvidenceSettingsIndex" => VisitEvidenceSettingsIndex.ScriptKeys, _ => null
        };
        if (published is not null) { tr = tr.Where(t => published.Contains(t.Key)).ToDictionary(t => t.Key, t => t.Value, StringComparer.Ordinal); }
        else { tr.TryAdd("Loading", "Yükleniyor…"); }                // the shared texts
        File.WriteAllText(file, JsonSerializer.Serialize(tr), new UTF8Encoding(false));
        try
        {
            var start = new ProcessStartInfo("node") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8 };
            start.ArgumentList.Add(Path.Combine(Path.GetDirectoryName(web)!, "Diten.Web.Tests", "Js", "vw-w4-fix-n-search-smoke.js"));
            start.ArgumentList.Add(Path.Combine(web, "wwwroot", "assets", "js", "CRM"));
            start.ArgumentList.Add(scenario);
            start.ArgumentList.Add(file);
            start.Environment["TZ"] = "Europe/Istanbul";                       // the last day is told in the reader's own time
            using var process = Process.Start(start);
            if (process is null) { return null; }
            var error = process.StandardError.ReadToEndAsync();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(30000);
            Assert.True(process.ExitCode == 0, error.Result);
            var root = JsonDocument.Parse(output).RootElement.Clone();
            Assert.False(root.TryGetProperty("crash", out var crash), crash.ToString());
            return root;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // Node is not on the machine
        }
        finally
        {
            File.Delete(file);
        }
    }

    private static string View(string folder) => File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", folder, "Index.cshtml"));

    private static Dictionary<string, string> Resx(string file, string culture)
        => XDocument.Load(Path.Combine(WebRoot(), "Resources", "Views", "CRM", file + (culture.Length == 0 ? "" : "." + culture) + ".resx")).Root!
            .Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }
}
