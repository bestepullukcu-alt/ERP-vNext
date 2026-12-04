using System.Globalization;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services.Help;
using Diten.Web.Tests.Controllers;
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
/// MOD-0182 DL-2 — the four barcode screens measured on the REAL files and the REAL Razor views (pack §9, §11, §25; tenant module → 7 languages):
/// <list type="bullet">
/// <item>AC-31: every page view of MOD-0182 names <c>_LayoutTenantShell</c> itself; a partial sets no layout;</item>
/// <item>AC-33: each screen family has the SAME key set in en, tr, fr, es, zh, ar, ru, no empty value, no English left in the other six, the
/// format holes match; every key a view, a controller or a script reads — and every error key — is there; the nav keys are in SharedResource;
/// the shell turns <c>ar</c> right-to-left;</item>
/// <item>AC-34 (UAS-001): without the page's key only the access explanation is drawn — no heading, filter, table, form, card or script; no
/// redirect; a control whose key the reader lacks is ABSENT;</item>
/// <item>AC-35 / AC-36 / AC-37 static halves: the 24-hour label, no "offline" card, no delete, the PIN fields <c>autocomplete="off"</c>;</item>
/// <item>AC-39: each page's help (§25) in all seven, one catalog icon per step, no tour; the shell panel draws it.</item>
/// </list>
/// Display decisions only — InventoryService's [HasPermission] stays the authority (UAS-001 §4).
/// </summary>
public sealed class BarcodeL10nAndHelpTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly string Web = TraceViewRenderer.WebRoot;
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly string[] Modules = ["ScanEvents", "ScanDevices", "BarcodeSettings", "SupervisorPin", "LabelTemplates", "LabelPrints"];

    /// <summary>Every MOD-0182 view folder that exists — the later slices' pages (LabelTemplates, LabelPrints, ScanTrace) join this scan as they arrive.</summary>
    private static readonly string[] AllModules = ["ScanEvents", "ScanDevices", "BarcodeSettings", "SupervisorPin", "LabelTemplates", "LabelPrints", "ScanTrace"];

    public static readonly TheoryData<string> Families = new() { "ScanEvents", "ScanDevices", "BarcodeSettings", "SupervisorPin", "LabelTemplates", "LabelPrints" };

    // The enumerations the scripts and views read by prefix (the contract's enum values, SCAN-BUNDLE §3 / §6).
    private static readonly IReadOnlyDictionary<string, string[]> Enumerations = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["Barcode.Outcome."] = [.. BarcodeProxy.Outcomes],
        ["Barcode.Reason."] = ["UNREADABLE", "UNKNOWN_BARCODE", "WRONG_PRODUCT", "PRODUCT_NOT_VERIFIABLE", "WRONG_LOCATION", "DIFFERENT_LOT", "LOT_EXPIRED", "LOT_RECALLED",
            "LOT_DATA_MISMATCH", "SERIAL_DUPLICATE", "DEVICE_PENDING", "DEVICE_BLOCKED", "DEVICE_WRONG_WAREHOUSE", "CONTEXT_CLOSED"],
        ["Barcode.Context."] = [.. BarcodeProxy.ContextKinds],
        ["Barcode.Step."] = ["Location", "Product", "Lot", "Serial", "Package"],
        ["Barcode.Source."] = ["Scanner", "Camera", "Rfid", "Manual"],
        ["Barcode.ManualReason."] = ["ScannerFault", "DamagedBarcode", "NoLabel", "NoCameraPermission", "Other"],
        ["Barcode.Attempt."] = ["PinInvalid", "LockSet", "Locked"],
        ["Barcode.Task."] = ["Putaway", "Pick", "Pack", "Count"],
        ["Barcode.DeviceStatus."] = [.. BarcodeProxy.DeviceStatuses],
        ["Barcode.DeviceType."] = [.. BarcodeProxy.DeviceTypes],
        ["Barcode.Platform."] = [.. BarcodeProxy.Platforms],
        ["Barcode.Health."] = ["silent", "lowBattery", "pinLock"],
        ["Field."] = [.. Diten.Web.Controllers.BarcodeSettingsController.Fields.Select(f => f.Name)],
        ["Hint."] = [.. Diten.Web.Controllers.BarcodeSettingsController.Fields.Select(f => f.Name)],
        // DL-4 (SCAN-BUNDLE §3.14–§3.17): the label screens' enums
        ["Label.Type."] = [.. BarcodeProxy.LabelTypes],
        ["Label.Size."] = [.. BarcodeProxy.LabelSizes],
        ["Label.Field."] = [.. BarcodeProxy.AllLabelFields],
        ["Label.Status."] = [.. BarcodeProxy.TemplateStatuses],
        ["Label.Scope."] = [.. BarcodeProxy.SourceScopes],
        ["Label.ScopeLine."] = [.. BarcodeProxy.SourceScopes],
        ["Label.ReprintReason."] = [.. BarcodeProxy.ReprintReasons],
        ["Label.Language."] = [.. BarcodeProxy.LabelLanguages],
        ["Label.LocationType."] = ["Warehouse", "StorageLocation", "Zone", "Bin"]
    };

    /// <summary>
    /// Words that ARE the same in another language (a product name, an abbreviation, a cognate) — named one by one, per language; anything else
    /// that repeats the English text is a missing translation.
    /// </summary>
    private static readonly HashSet<string> SameAsEnglish = new(StringComparer.Ordinal)
    {
        "*:FieldGtin", "*:FieldSscc", "*:Barcode.Platform.Android", "*:Barcode.Platform.iOS", "fr:Actions", "fr:ColType", "tr:FieldPlatform", "es:ManualBadge",
        // DL-4: GS1 names, millimetre sizes, a language's own name (a language picker names each language in itself), the "KB" unit, French "zone"
        "*:Label.Field.Gtin", "*:Label.Field.Sscc", "*:Label.Size.100x150", "*:Label.Size.100x50", "*:Label.Size.50x25", "*:FileSizeValue",
        "*:Label.Language.en", "*:Label.Language.tr", "*:Label.Language.fr", "*:Label.Language.es", "*:Label.Language.zh", "*:Label.Language.ar", "*:Label.Language.ru",
        "fr:Label.LocationType.Zone"
    };

    private static Dictionary<string, string> Rows(string path) =>
        XDocument.Load(path).Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static Dictionary<string, Dictionary<string, string>> Family(string module) =>
        Languages.ToDictionary(l => l, l => Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", module, $"{module}Index.{l}.resx")));

    /// <summary>A value that is only numbers, units, percent signs or placeholders may equal the English one.</summary>
    private static bool Neutral(string value) => Regex.IsMatch(value, @"^[\d{}\s:/.,–\-%]*$");

    // every script of the page (DL-4: LabelPrints has preview.js beside index.js)
    private static IEnumerable<string> Sources(string module) =>
        Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", module), "*.cshtml")
            .Concat(Directory.GetFiles(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", module), "*.js"))
            .Append(Path.Combine(Web, "Controllers", $"{module}Controller.cs"));

    private static List<string> UsedKeys(string module)
    {
        var keys = new List<string>();
        foreach (var file in Sources(module))
        {
            var text = File.ReadAllText(file);
            keys.AddRange(Regex.Matches(text, @"(?<!Shared)Localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"_localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"""(Barcode\.Saved\.\w+)""").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"\bW\('([^']+)'\)").Select(m => m.Groups[1].Value));
            foreach (Match choice in Regex.Matches(text, @"\bW\([^()]*\? '([^']+)' : '([^']+)'\)")) keys.AddRange([choice.Groups[1].Value, choice.Groups[2].Value]);
            // the CSV export's column headers: new[] { "ColTime", … }.Select(W)
            foreach (Match header in Regex.Matches(text, @"new\[\] \{ (""Col\w+""(?:, ""Col\w+"")*) \}\.Select\(W\)"))
                keys.AddRange(Regex.Matches(header.Groups[1].Value, @"""(\w+)""").Select(m => m.Groups[1].Value));
            foreach (Match prefix in Regex.Matches(text, @"(?:\bW\(`|Localizer\[""|\bW\("")([A-Za-z.]+\.)(?:\$\{|""\s*\+)"))
            {
                Assert.True(Enumerations.TryGetValue(prefix.Groups[1].Value, out var values), $"{file}: enumerated prefix {prefix.Groups[1].Value} is not known to this test");
                keys.AddRange(values!.Select(v => prefix.Groups[1].Value + v));
            }
        }

        return keys.Distinct(StringComparer.Ordinal).ToList();
    }

    // ── AC-33 ────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(Families))]
    public void AC33_the_family_has_one_key_set_in_all_seven_languages_and_no_english_left_behind(string module)
    {
        var family = Family(module);
        var en = family["en"];
        Assert.True(en.Count >= 45, $"{module}: only {en.Count} keys");
        foreach (var lang in Languages)
        {
            Assert.Equal(en.Keys.Order(StringComparer.Ordinal), family[lang].Keys.Order(StringComparer.Ordinal));
            Assert.All(family[lang], kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), $"{lang}: {kv.Key} is empty"));
            if (lang == "en") continue;
            var same = family[lang].Where(kv => kv.Value == en[kv.Key] && !Neutral(kv.Value) && !SameAsEnglish.Contains($"{lang}:{kv.Key}") && !SameAsEnglish.Contains($"*:{kv.Key}"))
                .Select(kv => kv.Key).ToList();
            Assert.True(same.Count == 0, $"{module}.{lang} repeats the English text: {string.Join(", ", same)}");
        }

        foreach (var (key, value) in en)
        {
            var holes = Regex.Matches(value, @"\{\d\}").Select(m => m.Value).Order().ToList();
            foreach (var lang in Languages) Assert.Equal(holes, Regex.Matches(family[lang][key], @"\{\d\}").Select(m => m.Value).Order().ToList());
        }

        // the standard keys of a module's resx (localization-standard §2)
        Assert.True(en.ContainsKey($"{module}Title"), $"{module}Title");
        Assert.True(en.ContainsKey("PageDescription"));
    }

    [Theory]
    [MemberData(nameof(Families))]
    public void AC33_every_key_a_view_a_controller_or_a_script_reads_is_there_with_every_error_text(string module)
    {
        var family = Family(module);
        var used = UsedKeys(module);
        Assert.True(used.Count >= 12, $"{module}: only {used.Count} keys read — the scan is broken");
        foreach (var lang in Languages)
        {
            var missing = used.Concat(BarcodeErrorMessages.AllKeys).Distinct().Where(k => !family[lang].ContainsKey(k)).ToList();
            Assert.True(missing.Count == 0, $"{module}.{lang} lacks: {string.Join(", ", missing)}");
        }
    }

    [Fact]
    public void AC33_the_marker_classes_match_the_resource_files_and_action_texts_are_title_case_in_english()
    {
        foreach (var module in Modules)
        {
            Assert.Contains($"public sealed class {module}Index;", File.ReadAllText(Path.Combine(Web, "Views", "Warehouse", module, $"{module}Index.cs")), StringComparison.Ordinal);
            Assert.Equal(Languages.Order(), Directory.GetFiles(Path.Combine(Web, "Resources", "Views", "Warehouse", module), $"{module}Index.*.resx")
                .Select(f => Path.GetFileName(f).Split('.')[1]).Order());
            foreach (var (key, value) in Family(module)["en"].Where(kv => kv.Key.StartsWith("Barcode.Action.", StringComparison.Ordinal) || kv.Key.StartsWith("AddNew", StringComparison.Ordinal)))
            {
                var words = value.Split([' ', '-'], StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2);
                Assert.All(words, w => Assert.True(char.IsUpper(w[0]), $"{module}: {key} = \"{value}\" is not Title Case"));
            }
        }
    }

    [Fact]
    public void AC33_AC35_the_nav_keys_are_in_all_seven_languages_and_the_dashboard_label_says_the_last_24_hours()
    {
        foreach (var lang in Languages)
        {
            var shared = Rows(Path.Combine(Web, "Resources", $"SharedResource.{lang}.resx"));
            foreach (var key in new[] { "Nav.Module.BARCODERFID", "Nav.Page.SCANEVENTS", "Nav.Page.SCANDEVICES", "Nav.Page.BARCODESETTINGS", "Nav.Page.SUPERVISORPIN",
                         "Nav.Page.LABELTEMPLATES", "Nav.Page.LABELPRINTS", "Perm.Entity.BARCODELABELTEMPLATES", "Perm.Entity.BARCODELABELPRINTS" })
                Assert.False(string.IsNullOrWhiteSpace(shared.GetValueOrDefault(key)), $"{lang}: {key}");
            // AC-35: the cards' window label, in every language, names 24 (hours) — not "today"
            Assert.Contains("24", Family("ScanEvents")[lang]["Kpi.Window"], StringComparison.Ordinal);
        }

        Assert.Equal("Last 24 hours", Family("ScanEvents")["en"]["Kpi.Window"]);
        Assert.Equal("Son 24 saat", Family("ScanEvents")["tr"]["Kpi.Window"]);
    }

    // ── AC-39 ────────────────────────────────────────────────────────────────────────────────────────────

    public static readonly TheoryData<string, int, bool, string> Pages = new()
    {
        { "SCANEVENTS", 3, true, "ScanEvents" },
        { "SCANDEVICES", 3, true, "ScanDevices" },
        { "BARCODESETTINGS", 2, false, "BarcodeSettings" },
        { "SUPERVISORPIN", 2, true, "SupervisorPin" },
        { "LABELTEMPLATES", 3, false, "LabelTemplates" },
        { "LABELPRINTS", 4, true, "LabelPrints" }
    };

    [Theory]
    [MemberData(nameof(Pages))]
    public void AC39_the_page_help_has_purpose_audience_and_titled_steps_in_all_seven_languages_and_no_tour(string code, int steps, bool immediate, string module)
    {
        foreach (var lang in Languages)
        {
            var help = Rows(Path.Combine(Web, "Resources", $"PageHelpResource.{lang}.resx"));
            var parts = new[] { "Purpose", "Audience" }.Concat(Enumerable.Range(1, steps).SelectMany(n => new[] { $"Step{n}", $"Step{n}Title" }));
            foreach (var part in parts) Assert.False(string.IsNullOrWhiteSpace(help.GetValueOrDefault($"Help.{code}.{part}")), $"{lang}: Help.{code}.{part}");
            Assert.False(help.ContainsKey($"Help.{code}.Step{steps + 1}"), $"{lang}: Help.{code} has more than {steps} steps");
            Assert.Equal(immediate, help.ContainsKey($"Help.{code}.Immediate"));
            Assert.All(help.Keys.Where(k => k.StartsWith($"Help.{code}.", StringComparison.Ordinal)),
                k => Assert.Matches($@"^Help\.{code}\.(Purpose|Audience|Immediate|Step[1-5](Title)?|Related\.[A-Z]+)$", k)); // no Tour key (pack §25)
            foreach (var related in PageHelpCatalog.RelatedCodes.GetValueOrDefault(code) ?? [])
                Assert.False(string.IsNullOrWhiteSpace(help.GetValueOrDefault($"Help.{code}.Related.{related}")), $"{lang}: Help.{code}.Related.{related}");
            if (lang == "en") continue;
            var en = Rows(Path.Combine(Web, "Resources", "PageHelpResource.en.resx"));
            Assert.All(help.Where(kv => kv.Key.StartsWith($"Help.{code}.", StringComparison.Ordinal)), kv => Assert.NotEqual(en[kv.Key], kv.Value));
        }

        for (var n = 1; n <= steps; n++) Assert.NotEqual(PageHelpCatalog.DefaultStepIcon, PageHelpCatalog.StepIcon(code, n));
        Assert.Equal(PageHelpCatalog.DefaultStepIcon, PageHelpCatalog.StepIcon(code, steps + 1));
        Assert.Contains($"ViewData[\"PageCode\"] = \"{code}\";", File.ReadAllText(Path.Combine(Web, "Views", "Warehouse", module, "Index.cshtml")), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task AC39_the_shell_panel_draws_the_pages_purpose_and_its_step_cards(string code, int steps, bool immediate, string module)
    {
        _ = immediate;
        var page = await LayoutRenderer.RenderAsync(factory, "/Views/MasterDataManagement/Lskus/Index.cshtml", "Lskus", "mdm.lskus.read",
            new Dictionary<string, object?> { ["PageCode"] = code });
        var start = page.IndexOf("id=\"diten-help-panel\"", StringComparison.Ordinal);
        Assert.True(start >= 0, $"{code}: no help panel ({module})");
        var panel = page[start..];
        Assert.Contains("data-diten-help-purpose", panel, StringComparison.Ordinal);
        Assert.DoesNotContain("data-diten-help-preparing", panel, StringComparison.Ordinal);
        Assert.Equal(steps, Regex.Matches(panel, "data-diten-help-step=\"").Count);
    }

    // ── AC-31 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC31_every_page_view_of_the_module_names_the_tenant_shell_explicitly_and_the_partials_set_no_layout()
    {
        var folders = AllModules.Select(m => Path.Combine(Web, "Views", "Warehouse", m)).Where(Directory.Exists).ToList();
        foreach (var module in Modules) Assert.Contains(Path.Combine(Web, "Views", "Warehouse", module), folders); // the four DL-2 folders exist
        var files = folders.SelectMany(folder => Directory.GetFiles(folder, "*.cshtml")).ToList();
        var pages = files.Where(f => !Path.GetFileName(f).StartsWith('_')).ToList();
        Assert.True(pages.Count >= 4, $"only {pages.Count} page views");
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            // a partial that set a layout would draw the shell a second time inside the page (the MOD-0178 AC-21 rule)
            if (Path.GetFileName(file).StartsWith('_')) Assert.DoesNotMatch(@"\bLayout\s*=", source);
            else Assert.True(Regex.IsMatch(source, @"^\s*Layout = ""_LayoutTenantShell"";", RegexOptions.Multiline), $"{file} does not name the tenant shell");
        }

        // pack §11 file lists: ScanEvents has NO create/edit form (G-0182-01); the two form pages are not DataTables
        Assert.Equal(["Index.cshtml", "_DataTable.cshtml", "_DetailsQuickView.cshtml", "_Filter.cshtml", "_IndexL10n.cshtml"], ViewNames("ScanEvents"));
        Assert.Equal(["Index.cshtml", "_CreateEditOffcanvas.cshtml", "_DataTable.cshtml", "_DetailsQuickView.cshtml", "_Filter.cshtml", "_IndexL10n.cshtml"], ViewNames("ScanDevices"));
        Assert.Equal(["Index.cshtml", "_IndexL10n.cshtml"], ViewNames("BarcodeSettings"));
        Assert.Equal(["Index.cshtml", "_IndexL10n.cshtml"], ViewNames("SupervisorPin"));
        // DL-4 (WP §1.1 "Ekranlar"): both label pages are full Golden Slim lists with a form and a side panel
        foreach (var module in new[] { "LabelTemplates", "LabelPrints" })
            Assert.Equal(["Index.cshtml", "_CreateEditOffcanvas.cshtml", "_DataTable.cshtml", "_DetailsQuickView.cshtml", "_Filter.cshtml", "_IndexL10n.cshtml"], ViewNames(module));
    }

    private static List<string> ViewNames(string module) =>
        Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", module), "*.cshtml").Select(Path.GetFileName).Order(StringComparer.Ordinal).ToList()!;

    // ── AC-34 (UAS-001) ──────────────────────────────────────────────────────────────────────────────────

    // What a page must not draw for a reader without its key (heading, cards, filter, table, skeleton, panels, forms, buttons, selector, scripts).
    private static readonly string[] Skeleton =
        ["inlineFilterHost", "skeleton-loader", "data-dt-data-mode", "<h5 class=\"mb-0\"", "offcanvasDetailsPreview", "offcanvasCreateEdit", "offcanvasDeviceReason",
         "dt-scanevents", "dt-scandevices", "data-se-kpi", "formScanDevice", "formDeviceReason", "formBarcodeSettings", "formSupervisorPin", "sp-status", "bs-card",
         "inventory-company-selector", "ScanEvents/index.js", "ScanDevices/index.js", "BarcodeSettings/index.js", "SupervisorPin/index.js", "type=\"password\"",
         "dt-labeltemplates", "dt-labelprints", "formLabelTemplate", "formLabelPrint", "LabelTemplates/index.js", "LabelPrints/index.js", "LabelPrints/preview.js"];

    public static readonly TheoryData<string, string[]> WithoutTheKey = new()
    {
        // every OTHER barcode key does not open the page
        { "ScanEvents", [BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.SettingsRead, BarcodePermissionKeys.ScanOverridesApprove] },
        { "ScanDevices", [BarcodePermissionKeys.ScanEventsRead, BarcodePermissionKeys.DevicesCreate, BarcodePermissionKeys.DevicesUpdate, BarcodePermissionKeys.DevicesDeactivate] },
        { "BarcodeSettings", [BarcodePermissionKeys.SettingsConfigure, BarcodePermissionKeys.DevicesRead] },
        { "SupervisorPin", [BarcodePermissionKeys.ScanEventsRead, BarcodePermissionKeys.SettingsRead, BarcodePermissionKeys.DevicesRead] },
        { "LabelTemplates", [BarcodePermissionKeys.LabelPrintsRead, BarcodePermissionKeys.LabelTemplatesCreate, BarcodePermissionKeys.LabelTemplatesUpdate,
            BarcodePermissionKeys.LabelTemplatesDeactivate, BarcodePermissionKeys.DevicesRead] },
        { "LabelPrints", [BarcodePermissionKeys.LabelTemplatesRead, BarcodePermissionKeys.LabelPrintsCreate, BarcodePermissionKeys.ScanEventsRead] }
    };

    [Theory]
    [MemberData(nameof(WithoutTheKey))]
    public async Task AC34_UAS001_without_the_page_key_only_the_access_explanation_is_drawn(string module, string[] otherKeys)
    {
        var html = await RenderAsync(module, "en", otherKeys);

        Assert.Contains("diten-access-denied", html, StringComparison.Ordinal);
        foreach (var marker in Skeleton) Assert.False(html.Contains(marker, StringComparison.Ordinal), $"{module} draws {marker} for a reader without its key");
        Assert.DoesNotContain("Forbidden", html, StringComparison.Ordinal);
        Assert.DoesNotContain("location.href", html, StringComparison.Ordinal); // no redirect
    }

    [Fact]
    public async Task AC34_a_control_whose_key_the_reader_lacks_is_absent()
    {
        // devices.read only: the list and the side panel — no form, no reason panel (Engelle / Yeniden etkinleştir)
        var reader = await RenderAsync("ScanDevices", "en", BarcodePermissionKeys.DevicesRead);
        Assert.Contains("dt-scandevices", reader, StringComparison.Ordinal);
        Assert.Contains("offcanvasDetailsPreview", reader, StringComparison.Ordinal);
        foreach (var marker in new[] { "offcanvasCreateEdit", "formScanDevice", "offcanvasDeviceReason", "formDeviceReason", "btnConfirmDeviceReason" })
            Assert.False(reader.Contains(marker, StringComparison.Ordinal), $"a read-only device reader gets {marker}");

        // devices.deactivate adds the reason panel; devices.create adds the form
        var blocker = await RenderAsync("ScanDevices", "en", BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.DevicesDeactivate);
        Assert.Contains("formDeviceReason", blocker, StringComparison.Ordinal);
        Assert.DoesNotContain("formScanDevice", blocker, StringComparison.Ordinal);
        Assert.Matches("<button[^>]*data-dt-primary=\"chord\"[^>]*id=\"btnConfirmDeviceReason\"", blocker); // BL-586: a block is consequential
        var registrar = await RenderAsync("ScanDevices", "en", BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.DevicesCreate);
        Assert.Contains("formScanDevice", registrar, StringComparison.Ordinal);
        Assert.DoesNotContain("formDeviceReason", registrar, StringComparison.Ordinal);

        // the script draws each row action only for its key (the server-side half is above; the browser half is the vitest barcode-screens test)
        var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "ScanDevices", "index.js"));
        Assert.Contains("visible: canDeactivate() && full.status === 'Active'", script, StringComparison.Ordinal);
        Assert.Contains("can('warehouse.barcode.devices.deactivate')", script, StringComparison.Ordinal);

        // settings.read without settings.configure: the values read-only, no save button
        var settingsReader = await RenderAsync("BarcodeSettings", "en", BarcodePermissionKeys.SettingsRead);
        Assert.Contains("formBarcodeSettings", settingsReader, StringComparison.Ordinal);
        Assert.Contains("data-can-configure=\"false\"", settingsReader, StringComparison.Ordinal);
        Assert.DoesNotContain("btnSaveBarcodeSettings", settingsReader, StringComparison.Ordinal);
        Assert.Equal(6, Regex.Matches(settingsReader, "data-setting=\"[a-zA-Z]+\"[^>]*disabled").Count);
        var configurer = await RenderAsync("BarcodeSettings", "en", BarcodePermissionKeys.SettingsRead, BarcodePermissionKeys.SettingsConfigure);
        Assert.Contains("btnSaveBarcodeSettings", configurer, StringComparison.Ordinal);
        Assert.Equal(0, Regex.Matches(configurer, "data-setting=\"[a-zA-Z]+\"[^>]*disabled").Count);
    }

    [Fact]
    public async Task AC34_a_label_control_whose_key_the_reader_lacks_is_absent()
    {
        // label-templates.read only: the list and the side panel — no form
        var reader = await RenderAsync("LabelTemplates", "en", BarcodePermissionKeys.LabelTemplatesRead);
        Assert.Contains("dt-labeltemplates", reader, StringComparison.Ordinal);
        Assert.Contains("offcanvasDetailsPreview", reader, StringComparison.Ordinal);
        foreach (var marker in new[] { "offcanvasCreateEdit", "formLabelTemplate", "btnSaveLabelTemplate" })
            Assert.False(reader.Contains(marker, StringComparison.Ordinal), $"a read-only template reader gets {marker}");
        var editor = await RenderAsync("LabelTemplates", "en", BarcodePermissionKeys.LabelTemplatesRead, BarcodePermissionKeys.LabelTemplatesUpdate);
        Assert.Contains("formLabelTemplate", editor, StringComparison.Ordinal);

        // the script draws activate / deactivate only for their keys (the browser half is the vitest barcode-screens test)
        var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "LabelTemplates", "index.js"));
        Assert.Contains("visible: canDeactivate() && full.status === 'Active'", script, StringComparison.Ordinal);
        Assert.Contains("can('warehouse.barcode.label-templates.deactivate')", script, StringComparison.Ordinal);

        // label-prints.read only: the jobs and their PDF — no "Yeni basım" panel, no preview, no print button
        var jobs = await RenderAsync("LabelPrints", "en", BarcodePermissionKeys.LabelPrintsRead);
        Assert.Contains("dt-labelprints", jobs, StringComparison.Ordinal);
        foreach (var marker in new[] { "offcanvasCreateEdit", "formLabelPrint", "btnPrintLabels", "data-preview" })
            Assert.False(jobs.Contains(marker, StringComparison.Ordinal), $"a read-only print reader gets {marker}");

        // AC-52 (server half): the print button is drawn DISABLED — the preview enables it (preview.js; vitest barcode-screens)
        var printer = await RenderAsync("LabelPrints", "en", BarcodePermissionKeys.LabelPrintsRead, BarcodePermissionKeys.LabelPrintsCreate);
        Assert.Matches("<button[^>]*data-print-button[^>]*id=\"btnPrintLabels\"[^>]*disabled", printer);
        Assert.Contains("data-preview", printer, StringComparison.Ordinal);
    }

    [Fact]
    public void AC33_every_label_source_reason_has_its_sentence_in_all_seven_languages()
    {
        var family = Family("LabelPrints");
        foreach (var lang in Languages)
            foreach (var reason in Diten.Web.Controllers.LabelPrintsController.SourceReasons)
                Assert.False(string.IsNullOrWhiteSpace(family[lang].GetValueOrDefault($"Label.SourceReason.{reason}")), $"{lang}: Label.SourceReason.{reason}");
        foreach (var key in new[] { "Label.Saved.Printed", "Label.Saved.Reprinted" })
            Assert.All(Languages, lang => Assert.True(family[lang].ContainsKey(key), $"{lang}: {key}"));
    }

    [Fact]
    public void FIX01_the_pdf_language_note_is_in_all_seven_languages_with_both_language_holes()
    {
        // WP-0182-DL4-FIX-01 (KK-12, RR-1 = B): "the PDF's words are drawn in {0}; the language chosen is {1}" — the page's own language
        var family = Family("LabelPrints");
        var english = family["en"].GetValueOrDefault("PdfLanguageNote");
        Assert.False(string.IsNullOrWhiteSpace(english), "en: PdfLanguageNote");
        foreach (var lang in Languages)
        {
            var note = family[lang].GetValueOrDefault("PdfLanguageNote");
            Assert.False(string.IsNullOrWhiteSpace(note), $"{lang}: PdfLanguageNote");
            Assert.Contains("{0}", note, StringComparison.Ordinal);
            Assert.Contains("{1}", note, StringComparison.Ordinal);
            if (lang != "en") Assert.NotEqual(english, note);
            // the two holes are filled with the language names the page already has
            foreach (var code in BarcodeProxy.LabelLanguages) Assert.True(family[lang].ContainsKey($"Label.Language.{code}"), $"{lang}: Label.Language.{code}");
        }

        // the scripts read it (the preview panel and the job panel share preview.js's one sentence)
        var preview = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "LabelPrints", "preview.js"));
        Assert.Contains("W('PdfLanguageNote')", preview, StringComparison.Ordinal);
    }

    // ── AC-35, AC-36, AC-37 (what the views draw) ────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_AC36_AC37_the_pages_draw_their_contract()
    {
        // AC-35: four cards (no "offline pending"), the 24-hour label, a required warehouse, a server-mode list with no selection and no form
        var events = await RenderAsync("ScanEvents", "tr", BarcodePermissionKeys.ScanEventsRead);
        Assert.Equal(4, Regex.Matches(events, "data-se-kpi=\"").Count);
        Assert.Contains("Son 24 saat", events, StringComparison.Ordinal);
        Assert.DoesNotMatch("(?i)offline|çevrimdışı", events);
        Assert.Contains("data-dt-data-mode=\"server\"", events, StringComparison.Ordinal);
        Assert.Matches("<select id=\"filterWarehouse\"[^>]*required", events);
        foreach (var marker in new[] { "offcanvasCreateEdit", "dt-checkboxes", "bulkActionBar" }) Assert.DoesNotContain(marker, events, StringComparison.Ordinal);

        // AC-36: no delete control and no key field anywhere on the device page; the pairing block is there for the registrar
        var devices = await RenderAsync("ScanDevices", "en", BarcodePermissionKeys.DevicesRead, BarcodePermissionKeys.DevicesCreate, BarcodePermissionKeys.DevicesUpdate,
            BarcodePermissionKeys.DevicesActivate, BarcodePermissionKeys.DevicesDeactivate);
        Assert.DoesNotMatch("(?i)data-bulk-action|bulkActionBar|deviceKey|device-key|dt-checkboxes", devices);
        foreach (var view in Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", "ScanDevices"), "*.cshtml"))
            Assert.DoesNotMatch("(?i)bx-trash|BulkDelete|deviceKey|Key = .delete", Regex.Replace(File.ReadAllText(view), "@[*].*?[*]@", string.Empty, RegexOptions.Singleline));
        Assert.Equal(2, Regex.Matches(devices, "data-pairing-qr").Count);
        Assert.Matches("<textarea id=\"deviceReason\"[^>]*minlength=\"10\"[^>]*required", devices);
        foreach (var module in new[] { "ScanEvents", "ScanDevices" })
        {
            var script = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", module, "index.js"));
            Assert.DoesNotMatch(@"(?i)key: 'delete'|bulkDelete|/delete/|/bulk", script);
            Assert.Contains($"const endpoint = '/Warehouse/{module}/api';", script, StringComparison.Ordinal);
            // same-origin proxy only; nothing kept in web storage (the file's header comment names what the script does NOT call — code only)
            var code = string.Join('\n', script[(script.IndexOf("'use strict';", StringComparison.Ordinal) + 1)..].Split('\n').Where(l => !l.TrimStart().StartsWith("//", StringComparison.Ordinal)));
            Assert.DoesNotMatch("5067|/api/warehouse|localStorage|sessionStorage", code);
        }

        // AC-37: the PIN fields are autocomplete="off" passwords inside an autocomplete="off" form; nothing names another user
        var pin = await RenderAsync("SupervisorPin", "en", BarcodePermissionKeys.ScanOverridesApprove);
        Assert.Matches("<form id=\"formSupervisorPin\"[^>]*autocomplete=\"off\"", pin);
        var fields = Regex.Matches(pin, "<input[^>]*data-pin[^>]*>").Select(m => m.Value).ToList();
        Assert.Equal(2, fields.Count);
        Assert.All(fields, f => { Assert.Contains("type=\"password\"", f); Assert.Contains("autocomplete=\"off\"", f); Assert.DoesNotContain(" name=", f); });
        Assert.DoesNotMatch("(?i)userId|supervisorUserId", pin);
        var pinScript = File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "SupervisorPin", "index.js"));
        Assert.DoesNotMatch(@"console\.(log|info|debug|warn|error)|localStorage|sessionStorage", pinScript);
    }

    [Theory]
    [InlineData("ScanEvents", BarcodePermissionKeys.ScanEventsRead)]
    [InlineData("ScanDevices", BarcodePermissionKeys.DevicesRead)]
    [InlineData("BarcodeSettings", BarcodePermissionKeys.SettingsRead)]
    [InlineData("SupervisorPin", BarcodePermissionKeys.ScanOverridesApprove)]
    [InlineData("LabelTemplates", BarcodePermissionKeys.LabelTemplatesRead)]
    [InlineData("LabelPrints", BarcodePermissionKeys.LabelPrintsRead)]
    public async Task AC33_the_page_speaks_arabic_and_its_markup_has_no_physical_left_or_right(string module, string key)
    {
        var arabic = await RenderAsync(module, "ar", key);
        Assert.Contains(Family(module)["ar"][$"{module}Title"], arabic, StringComparison.Ordinal);
        Assert.DoesNotContain(Family(module)["en"]["PageDescription"], arabic, StringComparison.Ordinal);
        foreach (var file in Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", module), "*.cshtml")
                     .Concat(Directory.GetFiles(Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", module), "*.js")))
        {
            // RTL (localization-standard §5): logical spacing only — ms-/me-/ps-/pe-, text-start/-end; no ml-/mr-/pl-/pr-, no float/text left/right
            Assert.DoesNotMatch(@"\b(ml|mr|pl|pr)-\d\b|\bfloat-(left|right)\b|\btext-(left|right)\b|margin-(left|right)|padding-(left|right)", File.ReadAllText(file));
        }

        // the tenant shell turns ar right-to-left for every page it wraps
        Assert.Contains("rtl", File.ReadAllText(Path.Combine(Web, "Views", "Shared", "_LayoutTenantShell.cshtml")), StringComparison.Ordinal);
    }

    private async Task<string> RenderAsync(string module, string culture, params string[] permissions)
    {
        var viewPath = $"/Views/Warehouse/{module}/Index.cshtml";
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
            httpContext.Request.Path = $"/Warehouse/{module}";
            services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

            var engine = services.GetRequiredService<IRazorViewEngine>();
            var found = engine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: false);
            if (!found.Success) throw new InvalidOperationException($"Could not load {viewPath}.");
            var actionContext = new ActionContext(httpContext, new RouteData { Values = { ["controller"] = module, ["action"] = "Index" } },
                new ActionDescriptor(), new ModelStateDictionary());
            var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState);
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
