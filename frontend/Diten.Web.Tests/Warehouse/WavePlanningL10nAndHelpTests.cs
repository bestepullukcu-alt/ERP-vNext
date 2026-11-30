using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services.Help;
using Diten.Web.Tests.Controllers;
using Diten.Web.Tests.Traceability;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0180 DL-4 — localization and the explicit layout of the wave screens, measured on the real files (pack §9, §11; AC-39, AC-41; tenant
/// module → 7 languages):
/// <list type="bullet">
/// <item>each screen family has the SAME key set in en, tr, fr, es, zh, ar, ru; no value is empty, none of the six repeats the English text,
/// the format holes match;</item>
/// <item>every key a view, a controller or a script reads is in all seven — the scripts' literal <c>W('…')</c> keys and their enumerated
/// <c>W(`Prefix.${…}`)</c> families, the error text of every code (<see cref="WaveErrorMessages.AllKeys"/>) and of every exception kind;</item>
/// <item>action texts are Title Case in English;</item>
/// <item>AC-39: every page view names the tenant shell itself; no partial sets a layout;</item>
/// <item>AC-48 (Web half): the nav keys of the four manifest pages are in SharedResource in all seven;</item>
/// <item>AC-49: <c>Help.WAVES</c> (4 steps + Immediate), <c>Help.WAVEDETAIL</c> (3 steps + a note), <c>Help.WAVEPLANNER</c> (3 steps + a note) and
/// <c>Help.WAVEEXCEPTIONS</c> (3 steps + Immediate) in all seven, one catalog icon per step, the related pages' sentences, no tour; the shell panel
/// draws them.</item>
/// </list>
/// </summary>
public sealed class WavePlanningL10nAndHelpTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly string Web = TraceViewRenderer.WebRoot;
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    // (view folder, resource marker) — one row per screen family
    private static readonly (string Folder, string Marker)[] FamilyList =
    [
        ("Waves", "WavesIndex"),
        ("Waves", "WavesDetails"),
        ("WavePlanner", "WavePlannerIndex"),
        ("WaveExceptions", "WaveExceptionsIndex"),
        ("WaveKpis", "WaveKpisIndex")              // DL-5
    ];

    public static TheoryData<string, string> Families
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var (folder, marker) in FamilyList) data.Add(folder, marker);
            return data;
        }
    }

    // The enumerations the scripts and views read by prefix (the service's enum values, draft §3).
    private static readonly IReadOnlyDictionary<string, string[]> Enumerations = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["Wave.Status."] = [.. WaveProxy.Statuses],
        ["Wave.Type."] = [.. WaveProxy.WaveTypes],
        ["Wave.LimitWarning."] = ["MaxOrders", "MaxLines"],
        // DL-5: the four daily series of the performance page (draft WaveKpiSeries.days[])
        ["Kpi.Series."] = ["Released", "AvgCompletion", "CutoffHitRate", "LinesPerPickerHour"],
        ["Kpi.Hint."] = ["Released", "AvgCompletion", "CutoffHitRate", "LinesPerPickerHour"],
        // FU-0180-SETTINGS-UI: why a pending-order round stopped (WaveRules.Stop*; draft §3.9 PendingRelease.stopReason)
        ["Settings.Stop."] = ["ConnectionError", "RepeatedOrderErrors", "NewStuckLimit", "Reopened", "RoundBudgetReached", "ListFullSkipLimit"],
        ["Planner.Ineligible."] = ["AllocationPending"],
        ["WaveException.Status."] = [.. WaveProxy.ExceptionStatuses],
        ["WaveException.Kind."] = [.. WaveProxy.ExceptionKinds],
        ["WaveException.Meaning."] = [.. WaveProxy.ExceptionKinds],
        ["WaveException.Action."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.ActionHint."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.Saved."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.Resolution."] = [.. WaveProxy.ExceptionActions, "SystemCleared"],
        ["Wave.OrderState."] = ["Planned", "Issued", "Withdrawn", "Excluded", "Removed", "OrderCancelled"],
        ["Wave.TaskStatus."] = ["Open", "InProgress", "Completed", "Cancelled"],
        ["Wave.Event."] =
        [
            "Created", "Updated", "OrdersAdded", "OrdersRemoved", "Cancelled", "ReleaseStarted", "Released", "ReleaseAborted", "OrderExcluded", "PickingStarted",
            "RemainingRecalled", "OrderWithdrawn", "OrderMoved", "OrderCancelledUpstream", "Completed", "PartiallyCompleted", "ExceptionRaised", "ExceptionResolved",
            "ExceptionIgnored", "ExceptionCleared"
        ]
    };

    // Keys a script builds from two variables (`${prefix}${value}`) — the scan cannot see them, so the family must carry them by name.
    private static readonly IReadOnlyDictionary<string, string[]> Composed = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["WavesDetails"] =
        [
            "Wave.PickStatus.NotStarted", "Wave.PickStatus.InProgress", "Wave.PickStatus.Done", "Wave.PackStatus.Pending", "Wave.PackStatus.Packed",
            "Wave.ShipStatus.Pending", "Wave.ShipStatus.ReadyToShip", "Wave.ShipStatus.Shipped"
        ],
        // DL-5: the value formats and the filter's refusals are read through a variable (series.wrap, filter.error, the controller's constants)
        ["WaveKpisIndex"] =
        [
            "Kpi.MinutesValue", "PercentValue", "Kpi.TableCaption", "WaveKpi.Error.RangeTooLarge", "WaveKpi.Error.RangeInvalid", "WaveKpi.Error.WarehouseRequired"
        ]
    };

    private static Dictionary<string, string> Rows(string path) =>
        XDocument.Load(path).Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static Dictionary<string, Dictionary<string, string>> Family(string folder, string marker) =>
        Languages.ToDictionary(l => l, l => Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", folder, $"{marker}.{l}.resx")));

    /// <summary>A value that is only numbers, units, percent signs or placeholders may equal the English one.</summary>
    private static bool Neutral(string value) => Regex.IsMatch(value, @"^[\d{}\s:/.,–\-%]*$");

    /// <summary>The files whose words a family carries.</summary>
    private static IEnumerable<string> Sources(string marker)
    {
        var views = Path.Combine(Web, "Views", "Warehouse");
        var js = Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse");
        return marker switch
        {
            "WavesIndex" => Directory.GetFiles(Path.Combine(views, "Waves"), "*.cshtml").Where(f => !f.EndsWith("Details.cshtml", StringComparison.Ordinal))
                .Append(Path.Combine(js, "Waves", "index.js")).Append(Path.Combine(js, "Waves", "settings.js")).Append(Path.Combine(Web, "Controllers", "WavesController.cs")),
            "WavesDetails" => [Path.Combine(views, "Waves", "Details.cshtml"), Path.Combine(js, "Waves", "details.js")],
            "WavePlannerIndex" => Directory.GetFiles(Path.Combine(views, "WavePlanner"), "*.cshtml")
                .Append(Path.Combine(js, "WavePlanner", "index.js")).Append(Path.Combine(js, "WavePlanner", "planner.js"))
                .Append(Path.Combine(Web, "Controllers", "WavePlannerController.cs")),
            "WaveExceptionsIndex" => Directory.GetFiles(Path.Combine(views, "WaveExceptions"), "*.cshtml")
                .Append(Path.Combine(js, "WaveExceptions", "index.js")).Append(Path.Combine(Web, "Controllers", "WaveExceptionsController.cs")),
            "WaveKpisIndex" => Directory.GetFiles(Path.Combine(views, "WaveKpis"), "*.cshtml")
                .Append(Path.Combine(js, "WaveKpis", "index.js")).Append(Path.Combine(Web, "Controllers", "WaveKpisController.cs")),
            _ => throw new ArgumentOutOfRangeException(nameof(marker), marker, "unknown family")
        };
    }

    private static List<string> UsedKeys(string marker)
    {
        var keys = new List<string>(Composed.GetValueOrDefault(marker) ?? []);
        foreach (var file in Sources(marker))
        {
            var text = File.ReadAllText(file);
            keys.AddRange(Regex.Matches(text, @"(?<!Shared)Localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"_localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"""((?:Wave|Planner|WaveException)\.Saved\.\w+)""").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"\bW\('([^']+)'\)").Select(m => m.Groups[1].Value));
            foreach (Match prefix in Regex.Matches(text, @"(?:\bW\(`|[Ll]ocalizer\["")([A-Za-z.]+\.)(?:\$\{|""\s*\+)"))
            {
                Assert.True(Enumerations.TryGetValue(prefix.Groups[1].Value, out var values), $"{file}: enumerated prefix {prefix.Groups[1].Value} is not known to this test");
                keys.AddRange(values!.Select(v => prefix.Groups[1].Value + v));
            }
        }

        return keys.Distinct(StringComparer.Ordinal).ToList();
    }

    /// <summary>S-41: delete one key from a family's <c>ru</c> file → red.</summary>
    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_the_family_has_one_key_set_in_all_seven_languages_and_no_english_left_behind(string folder, string marker)
    {
        var family = Family(folder, marker);
        var en = family["en"];
        Assert.True(en.Count > (marker == "WaveKpisIndex" ? 70 : 90), $"{marker}: only {en.Count} keys");   // the performance page is one filter and four series
        foreach (var lang in Languages)
        {
            Assert.Equal(en.Keys.Order(StringComparer.Ordinal), family[lang].Keys.Order(StringComparer.Ordinal));
            Assert.All(family[lang], kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), $"{lang}: {kv.Key} is empty"));
            if (lang == "en") continue;
            var same = family[lang].Where(kv => kv.Value == en[kv.Key] && !Neutral(kv.Value)).Select(kv => kv.Key).ToList();
            Assert.True(same.Count == 0, $"{lang} repeats the English text: {string.Join(", ", same)}");
        }

        foreach (var (key, value) in en)
        {
            var holes = Regex.Matches(value, @"\{\d\}").Select(m => m.Value).Order().ToList();
            foreach (var lang in Languages) Assert.Equal(holes, Regex.Matches(family[lang][key], @"\{\d\}").Select(m => m.Value).Order().ToList());
        }
    }

    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_every_key_a_view_a_controller_or_a_script_reads_is_there_with_every_error_text(string folder, string marker)
    {
        var family = Family(folder, marker);
        var used = UsedKeys(marker);
        Assert.True(used.Count > (marker == "WaveKpisIndex" ? 30 : 40), $"{marker}: only {used.Count} keys read — the scan is broken");
        foreach (var lang in Languages)
        {
            var missing = used.Concat(WaveErrorMessages.AllKeys).Distinct().Where(k => !family[lang].ContainsKey(k)).ToList();
            Assert.True(missing.Count == 0, $"{marker}.{lang} lacks: {string.Join(", ", missing)}");
        }
    }

    /// <summary>The screens say what the pack says (§8.12, §8.15): the two sentences every screen owes its reader, word for word in Turkish.</summary>
    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_the_conflict_and_the_unreachable_sentences_are_the_packs(string folder, string marker)
    {
        var tr = Family(folder, marker)["tr"];
        Assert.Equal("Kayıt değişti, yenileyin.", tr["Wave.Error.WAVE_CONFLICT"]);
        Assert.Equal("Kayıt değişti, yenileyin.", tr["Wave.Error.Conflict"]);
        Assert.Equal("Stok servisine ulaşılamadı.", tr["Wave.Error.ServiceUnavailable"]);
        Assert.Equal("Stok servisine ulaşılamadı.", tr["Wave.Error.WAVE_INVENTORY_UNAVAILABLE"]);
        Assert.Contains("Yöneticinizden yetki isteyin", tr["Wave.Error.NoPermission"], StringComparison.Ordinal);
    }

    [Fact]
    public void AC41_action_texts_are_title_case_in_english()
    {
        foreach (var (folder, marker) in FamilyList)
        {
            foreach (var (key, value) in Family(folder, marker)["en"].Where(kv => kv.Key.Contains(".Action.", StringComparison.Ordinal)))
            {
                var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2 && char.IsLetter(w[0]));
                Assert.All(words, w => Assert.True(char.IsUpper(w[0]), $"{marker}: {key} = \"{value}\" is not Title Case"));
            }
        }
    }

    /// <summary>S-39: remove the <c>Layout</c> line from <c>Waves/Index.cshtml</c> → red.</summary>
    [Fact]
    public void AC39_every_page_view_names_the_tenant_shell_explicitly_and_the_partials_set_no_layout()
    {
        var folders = FamilyList.Select(f => f.Folder).Distinct().ToList();
        var files = folders.SelectMany(folder => Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", folder), "*.cshtml")).ToList();
        var pages = files.Where(f => !Path.GetFileName(f).StartsWith('_')).Select(f => Path.GetFileName(Path.GetDirectoryName(f)) + "/" + Path.GetFileName(f))
            .Order(StringComparer.Ordinal).ToList();
        Assert.Equal(ExpectedPages.Where(p => folders.Contains(p.Split('/')[0])).Order(StringComparer.Ordinal), pages);
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            // a partial that set a layout would draw the shell a second time inside the page (the MOD-0178 AC-21 rule)
            if (Path.GetFileName(file).StartsWith('_')) Assert.DoesNotMatch(@"\bLayout\s*=", source);
            else Assert.True(Regex.IsMatch(source, @"^\s*Layout = ""_LayoutTenantShell"";", RegexOptions.Multiline), $"{Path.GetFileName(file)} does not name the tenant shell");
        }
    }

    private static readonly string[] ExpectedPages =
        ["Waves/Details.cshtml", "Waves/Index.cshtml", "WavePlanner/Index.cshtml", "WaveExceptions/Index.cshtml", "WaveKpis/Index.cshtml"];

    // ── AC-48 (Web half) ─────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC48_the_manifest_nav_keys_are_in_all_seven_languages()
    {
        var en = Rows(Path.Combine(Web, "Resources", "SharedResource.en.resx"));
        string[] keys = ["Nav.Module.WAVEPLANNING", "Nav.Page.WAVES", "Nav.Page.WAVEDETAIL", "Nav.Page.WAVEPLANNER", "Nav.Page.WAVEEXCEPTIONS", "Perm.Entity.WAVES",
            "Perm.Entity.WAVESEXCEPTIONS", "Perm.Entity.WAVESSETTINGS"];
        foreach (var lang in Languages)
        {
            var shared = Rows(Path.Combine(Web, "Resources", $"SharedResource.{lang}.resx"));
            foreach (var key in keys)
            {
                Assert.False(string.IsNullOrWhiteSpace(shared.GetValueOrDefault(key)), $"{lang}: {key}");
                if (lang != "en" && key.StartsWith("Nav.Page.", StringComparison.Ordinal)) Assert.NotEqual(en[key], shared[key]);
            }
        }

        Assert.Equal("Dalga Panosu", Rows(Path.Combine(Web, "Resources", "SharedResource.tr.resx"))["Nav.Page.WAVES"]);
        // every page view says which page it is — the shell's menu highlight and the "?" panel read it
        foreach (var (view, code) in new[] { ("Waves/Index.cshtml", "WAVES"), ("Waves/Details.cshtml", "WAVEDETAIL"), ("WavePlanner/Index.cshtml", "WAVEPLANNER"),
                     ("WaveExceptions/Index.cshtml", "WAVEEXCEPTIONS") })
            Assert.Contains($"ViewData[\"PageCode\"] = \"{code}\";", File.ReadAllText(Path.Combine([Web, "Views", "Warehouse", .. view.Split('/')])), StringComparison.Ordinal);
    }

    // ── MOD-0180 DL-5: AC-54 (the performance page) and AC-56 (its permission row) ───────────────────────

    /// <summary>
    /// AC-54 (S-54b: remove the <c>Layout</c> line from <c>WaveKpis/Index.cshtml</c> → red): the performance page is its OWN page — it names the
    /// tenant shell itself, its partials set no layout, it says which page it is, and its menu word is in SharedResource in all seven languages.
    /// </summary>
    [Fact]
    public void AC54_the_performance_page_names_the_tenant_shell_itself_and_its_menu_word_is_in_all_seven_languages()
    {
        var folder = Path.Combine(Web, "Views", "Warehouse", "WaveKpis");
        var views = Directory.GetFiles(folder, "*.cshtml").Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(["Index.cshtml", "_Filter.cshtml", "_IndexL10n.cshtml"], views);                     // pack §11: one page, a filter, the words — no _DataTable
        var page = File.ReadAllText(Path.Combine(folder, "Index.cshtml"));
        Assert.True(Regex.IsMatch(page, @"^\s*Layout = ""_LayoutTenantShell"";", RegexOptions.Multiline), "WaveKpis/Index.cshtml does not name the tenant shell");
        Assert.Contains("ViewData[\"PageCode\"] = \"WAVEKPIS\";", page, StringComparison.Ordinal);
        foreach (var partial in views.Where(v => v!.StartsWith('_'))) Assert.DoesNotMatch(@"\bLayout\s*=", File.ReadAllText(Path.Combine(folder, partial!)));

        var en = Rows(Path.Combine(Web, "Resources", "SharedResource.en.resx"));
        foreach (var lang in Languages)
        {
            var shared = Rows(Path.Combine(Web, "Resources", $"SharedResource.{lang}.resx"));
            Assert.False(string.IsNullOrWhiteSpace(shared.GetValueOrDefault("Nav.Page.WAVEKPIS")), $"{lang}: Nav.Page.WAVEKPIS");
            if (lang != "en") Assert.NotEqual(en["Nav.Page.WAVEKPIS"], shared["Nav.Page.WAVEKPIS"]);
        }

        Assert.Equal("Dalga Performansı", Rows(Path.Combine(Web, "Resources", "SharedResource.tr.resx"))["Nav.Page.WAVEKPIS"]);
    }

    /// <summary>
    /// AC-56 (Web half; the vitest ledger test is the judge — S-56): the Role Permissions row of <c>warehouse.waves.kpis.*</c> has its name in
    /// all seven languages. Only the ROW name is new: its verbs (<c>read</c>, <c>export</c>) were in the bridge already.
    /// </summary>
    [Fact]
    public void AC56_the_role_permissions_row_of_the_kpi_keys_is_named_in_all_seven_languages()
    {
        var en = Rows(Path.Combine(Web, "Resources", "SharedResource.en.resx"));
        foreach (var lang in Languages)
        {
            var shared = Rows(Path.Combine(Web, "Resources", $"SharedResource.{lang}.resx"));
            Assert.False(string.IsNullOrWhiteSpace(shared.GetValueOrDefault("Perm.Entity.WAVESKPIS")), $"{lang}: Perm.Entity.WAVESKPIS");
            if (lang != "en") Assert.NotEqual(en["Perm.Entity.WAVESKPIS"], shared["Perm.Entity.WAVESKPIS"]);
        }
    }

    /// <summary>The page's own refusals and the CSV button, word for word in Turkish (pack §8.16: at most 92 days).</summary>
    [Fact]
    public void The_performance_page_says_the_92_day_rule_and_its_refusals_in_its_own_words()
    {
        var tr = Family("WaveKpis", "WaveKpisIndex")["tr"];
        Assert.Equal("Aralık en çok 92 gün olabilir.", tr[Diten.Web.Controllers.WaveKpisController.RangeTooLargeKey]);
        Assert.Equal("Bir depo seçin.", tr[Diten.Web.Controllers.WaveKpisController.WarehouseRequiredKey]);
        Assert.Equal("CSV İndir", tr["Kpi.Action.ExportCsv"]);
        Assert.Equal("Performansı görmek için bir depo seçin.", tr["SelectWarehouse"]);
        Assert.Equal(92, Diten.Web.Controllers.WaveKpisController.MaxRangeDays);
        foreach (var lang in Languages)
        {
            var family = Family("WaveKpis", "WaveKpisIndex")[lang];
            Assert.Contains("92", family[Diten.Web.Controllers.WaveKpisController.RangeTooLargeKey], StringComparison.Ordinal);
            Assert.Contains("92", family["RangeHint"], StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(family[Diten.Web.Controllers.WaveKpisController.RangeInvalidKey]));
        }
    }

    // ── AC-49 ────────────────────────────────────────────────────────────────────────────────────────────

    // page code, steps, has Immediate, the note key (or null)
    public static readonly TheoryData<string, int, bool, string?> HelpPages = new()
    {
        { "WAVES", 4, true, null },
        { "WAVEDETAIL", 3, false, "ProgressSource" },
        { "WAVEPLANNER", 3, false, "GreyOrders" },
        { "WAVEEXCEPTIONS", 3, true, null },
        { "WAVEKPIS", 2, false, null }             // DL-5 (pack §25): choose the warehouse and the dates, download the CSV
    };

    /// <summary>S-49: delete <c>Help.WAVES.Step2</c> from <c>PageHelpResource.zh.resx</c> → red.</summary>
    [Theory]
    [MemberData(nameof(HelpPages))]
    public void AC49_the_page_help_has_purpose_audience_and_titled_steps_in_all_seven_languages_and_no_tour(string code, int steps, bool immediate, string? note)
    {
        var en = Rows(Path.Combine(Web, "Resources", "PageHelpResource.en.resx"));
        foreach (var lang in Languages)
        {
            var help = Rows(Path.Combine(Web, "Resources", $"PageHelpResource.{lang}.resx"));
            var parts = new[] { "Purpose", "Audience" }.Concat(Enumerable.Range(1, steps).SelectMany(n => new[] { $"Step{n}", $"Step{n}Title" })).ToList();
            if (immediate) parts.Add("Immediate");
            if (note is not null) parts.Add("Note." + note);
            parts.AddRange((PageHelpCatalog.RelatedCodes.GetValueOrDefault(code) ?? []).Select(related => "Related." + related));
            foreach (var part in parts)
            {
                var key = $"Help.{code}.{part}";
                Assert.False(string.IsNullOrWhiteSpace(help.GetValueOrDefault(key)), $"{lang}: {key}");
                if (lang != "en") Assert.True(help[key] != en[key], $"{lang}: {key} repeats the English text");
            }

            Assert.False(help.ContainsKey($"Help.{code}.Step{steps + 1}"), $"{lang}: Help.{code} has more than {steps} steps");
            Assert.Equal(immediate, help.ContainsKey($"Help.{code}.Immediate"));
            // exactly the keys of pack §25 — no Tour key, nothing left over
            Assert.Equal(parts.Select(p => $"Help.{code}.{p}").Order(StringComparer.Ordinal),
                help.Keys.Where(k => k.StartsWith($"Help.{code}.", StringComparison.Ordinal)).Order(StringComparer.Ordinal));
        }

        for (var n = 1; n <= steps; n++) Assert.NotEqual(PageHelpCatalog.DefaultStepIcon, PageHelpCatalog.StepIcon(code, n));
        Assert.Equal(PageHelpCatalog.DefaultStepIcon, PageHelpCatalog.StepIcon(code, steps + 1));
    }

    [Fact]
    public void AC49_the_dashboard_points_at_the_planner_and_the_queue_and_the_help_says_what_the_pack_says()
    {
        Assert.Equal(["WAVEPLANNER", "WAVEEXCEPTIONS"], PageHelpCatalog.RelatedCodes["WAVES"]);
        foreach (var code in new[] { "WAVEDETAIL", "WAVEPLANNER", "WAVEEXCEPTIONS" }) Assert.False(PageHelpCatalog.RelatedCodes.ContainsKey(code), $"{code} names related pages");
        var tr = Rows(Path.Combine(Web, "Resources", "PageHelpResource.tr.resx"));
        Assert.Equal("Serbest bırakılan dalga iptal edilmez; kalan görevler gerekçeyle geri çekilir.", tr["Help.WAVES.Immediate"]);
        Assert.Equal("Siparişi çıkarmak açık görevlerini iptal eder.", tr["Help.WAVEEXCEPTIONS.Immediate"]);
        Assert.Equal("İlerleme Toplama Görevleri'nden okunur.", tr["Help.WAVEDETAIL.Note.ProgressSource"]);
        Assert.Equal("Gri siparişlerin rezervasyonu bitmedi.", tr["Help.WAVEPLANNER.Note.GreyOrders"]);
    }

    [Theory]
    [MemberData(nameof(HelpPages))]
    public async Task AC49_the_shell_panel_draws_the_pages_purpose_and_its_step_cards(string code, int steps, bool immediate, string? note)
    {
        _ = immediate;
        _ = note;
        var page = await LayoutRenderer.RenderAsync(factory, "/Views/MasterDataManagement/Lskus/Index.cshtml", "Lskus", "mdm.lskus.read",
            new Dictionary<string, object?> { ["PageCode"] = code });
        var start = page.IndexOf("id=\"diten-help-panel\"", StringComparison.Ordinal);
        Assert.True(start >= 0, $"{code}: no help panel");
        var panel = page[start..];
        Assert.Contains("data-diten-help-purpose", panel, StringComparison.Ordinal);
        Assert.DoesNotContain("data-diten-help-preparing", panel, StringComparison.Ordinal);
        Assert.Equal(steps, Regex.Matches(panel, "data-diten-help-step=\"").Count);
    }
}
