using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers.MasterData;
using Diten.Web.Models.MasterData;
using Diten.Web.Views.MasterData.BusinessPartners;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.MasterData;

/// <summary>
/// MOD-0049-FU01 DL-2 (WP-0049-FU01-DL2) — the Business Partner screen, measured on the shipped files and the production
/// web code: the real views executed by the application's own Razor engine, the real controller with the Gateway as a
/// recording handler, the real resx / script files read from the repository.
///
/// AC-17 layout · AC-18 Compact file set · AC-19 seven languages · AC-20 UAS-001 and permission-drawn actions ·
/// AC-21 no code input, countries only from the proxy, masked badge · AC-23 page help · AC-24 same-origin proxy,
/// anti-forgery, Accept-Language · CT-1 refusal map (19 codes) · K-5 the application's own refusals · K-10 inactive edit.
/// </summary>
public sealed class BusinessPartnersViewTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Gateway = "https://gateway-fixture.invalid";
    private const string Read = BusinessPartnersController.ReadPermission;
    private const string Create = BusinessPartnersController.CreatePermission;
    private const string Update = BusinessPartnersController.UpdatePermission;
    private const string Deactivate = BusinessPartnersController.DeactivatePermission;
    private const string Activate = BusinessPartnersController.ActivatePermission;
    private const string Export = BusinessPartnersController.ExportPermission;
    private const string ViewRoot = "~/Views/MasterData/BusinessPartners";

    private static readonly string Web = Traceability.TraceViewRenderer.WebRoot;
    private static readonly string Repo = Path.GetFullPath(Path.Combine(Web, "..", ".."));
    private static readonly string Views = Path.Combine(Web, "Views", "MasterData", "BusinessPartners");
    private static readonly string Scripts = Path.Combine(Web, "wwwroot", "assets", "js", "MasterData", "BusinessPartners");
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly string[] Pages = ["Index.cshtml", "Create.cshtml", "Edit.cshtml", "Details.cshtml"];
    private static readonly string[] Partials = ["_Form.cshtml", "_ContactOffcanvas.cshtml", "_Filter.cshtml", "_DataTable.cshtml", "_IndexL10n.cshtml"];
    private static readonly Guid PartnerId = Guid.Parse("7a7a7a7a-1111-2222-3333-444444444444");

    private static string ViewText(string name) => File.ReadAllText(Path.Combine(Views, name));
    private static string ScriptText(string name) => File.ReadAllText(Path.Combine(Scripts, name));

    private static Dictionary<string, string> Rows(string path) => XDocument.Load(path).Root!.Elements("data")
        .ToDictionary(x => (string)x.Attribute("name")!, x => (string?)x.Element("value") ?? string.Empty, StringComparer.Ordinal);

    private static Dictionary<string, string> Screen(string language) =>
        Rows(Path.Combine(Web, "Resources", "Views", "MasterData", "BusinessPartners", $"BusinessPartnersIndex.{language}.resx"));

    /// <summary>MDM's own list of refusal codes, read from its source (the Web project does not reference MDM).</summary>
    private static List<string> MdmCodes()
    {
        var source = File.ReadAllText(Path.Combine(Repo, "services", "Diten.MdmService", "src", "Diten.MdmService.Application",
            "Features", "BusinessPartner", "BusinessPartnerModels.cs"));
        var body = source[source.IndexOf("public static class BusinessPartnerErrorCodes", StringComparison.Ordinal)..];
        body = body[..body.IndexOf("private static readonly IReadOnlyDictionary", StringComparison.Ordinal)];
        return Regex.Matches(body, "public const string \\w+ = \"([A-Z_]+)\";").Select(x => x.Groups[1].Value).ToList();
    }

    // ── AC-17 — layout ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC17_every_page_names_the_tenant_shell_and_no_partial_names_a_layout()
    {
        Assert.All(Pages, page => Assert.Matches(@"(?m)^\s*Layout = ""_LayoutTenantShell"";\s*$", ViewText(page)));
        Assert.All(Partials, partial => Assert.DoesNotMatch(@"\bLayout\s*=", ViewText(partial)));
    }

    // ── AC-18 — the Compact file set ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC18_the_view_and_script_folders_hold_exactly_the_compact_file_set()
    {
        string[] expectedViews =
        [
            "BusinessPartnersIndex.cs", "Create.cshtml", "Details.cshtml", "Edit.cshtml", "Index.cshtml",
            "_ContactOffcanvas.cshtml", "_DataTable.cshtml", "_Filter.cshtml", "_Form.cshtml", "_IndexL10n.cshtml"
        ];
        Assert.Equal(expectedViews.Order(StringComparer.Ordinal),
            Directory.GetFiles(Views).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.Equal(new[] { "form.js", "index.js", "index.l10n.js" },
            Directory.GetFiles(Scripts).Select(Path.GetFileName).Order(StringComparer.Ordinal));

        // Compact: create / edit are pages. No panel, no quick view, no bulk bar inside the register.
        var index = ViewText("Index.cshtml");
        Assert.DoesNotContain("offcanvas", index, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("_BulkActionBar", index, StringComparison.Ordinal);
    }

    [Fact]
    public void AC18_the_table_is_the_list_shell_in_server_mode_without_selection()
    {
        var table = ViewText("_DataTable.cshtml");
        Assert.Contains("~/Views/Shared/Components/DataTable/_ListShell.cshtml", table, StringComparison.Ordinal);
        Assert.Matches(@"DataMode = ""server""", table);
        Assert.Matches(@"HasSelection = false", table);
        var script = ScriptText("index.js");
        Assert.Contains("const endpoint = '/MasterData/BusinessPartners/api';", script, StringComparison.Ordinal);
        Assert.Matches(@"export:\s*\{\s*mode:\s*'server',\s*url:", script);
        Assert.Contains("dataMode: 'server'", script, StringComparison.Ordinal);
    }

    // ── AC-19 — seven languages ───────────────────────────────────────────────────────────────────────────────────

    /// <summary>Words that are the same in two languages (and, for the export words, are MDM's own values).</summary>
    private static readonly HashSet<(string Language, string Key)> SameAsEnglish = [("es", "Roles"), ("fr", "Actions")];

    [Fact]
    public void AC19_the_screen_has_one_key_set_in_seven_languages_none_empty_none_left_in_english()
    {
        var english = Screen("en");
        Assert.NotEmpty(english);
        foreach (var language in Languages)
        {
            var rows = Screen(language);
            Assert.True(english.Keys.Order(StringComparer.Ordinal).SequenceEqual(rows.Keys.Order(StringComparer.Ordinal)),
                $"{language}: missing [{string.Join(", ", english.Keys.Except(rows.Keys))}] extra [{string.Join(", ", rows.Keys.Except(english.Keys))}]");
            Assert.All(rows, row => Assert.False(string.IsNullOrWhiteSpace(row.Value), $"{language}: {row.Key} is empty"));
            if (language == "en") continue;
            var leftInEnglish = rows.Where(row => row.Value == english[row.Key] && !SameAsEnglish.Contains((language, row.Key)))
                .Select(row => row.Key).ToList();
            Assert.True(leftInEnglish.Count == 0, $"{language}: left in English [{string.Join(", ", leftInEnglish)}]");
        }
    }

    [Fact]
    public void AC19_every_key_a_view_the_controller_or_the_bridge_reads_is_in_the_screen_resources()
    {
        var used = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in Pages.Concat(Partials))
        {
            var text = ViewText(name);
            foreach (Match match in Regex.Matches(text, @"(?<![A-Za-z])Localizer\[""([^""{}]+)""\]")) used.Add(match.Groups[1].Value);
            foreach (Match match in Regex.Matches(text, @"\? ""([A-Za-z_]+)"" : ""([A-Za-z_]+)""\]"))
            {
                used.Add(match.Groups[1].Value);
                used.Add(match.Groups[2].Value);
            }
        }

        // The bridge hands the scripts every word of the screen's resources, by name (ui-compliance CI-11).
        Assert.Contains("Localizer.GetAllStrings(true)", ViewText("_IndexL10n.cshtml"), StringComparison.Ordinal);
        Assert.True(used.Count > 60, "the key scan found too little — the views changed shape");

        var controller = File.ReadAllText(Path.Combine(Web, "Controllers", "MasterData", "BusinessPartnersController.cs"));
        foreach (Match match in Regex.Matches(controller, @"""(Refusal_[A-Za-z]+)""")) used.Add(match.Groups[1].Value);
        Assert.Contains("Refusal_Forbidden", used);

        foreach (var status in BusinessPartnerVocabulary.Statuses) used.Add($"Status_{status}");
        foreach (var role in BusinessPartnerVocabulary.Roles) used.Add($"Role_{role}");
        foreach (var type in BusinessPartnerVocabulary.ContactTypes) used.Add($"ContactType_{type}");
        foreach (var eventType in new[] { "created", "updated", "deactivated", "activated" }) used.Add($"Event_{eventType}");
        foreach (var code in BusinessPartnerErrorKeys.Codes) used.Add(BusinessPartnerErrorKeys.KeyOf(code));

        foreach (var language in Languages)
        {
            var rows = Screen(language);
            var missing = used.Where(key => !rows.ContainsKey(key)).Order(StringComparer.Ordinal).ToList();
            Assert.True(missing.Count == 0, $"{language}: read but not in the resources [{string.Join(", ", missing)}]");
        }
    }

    [Fact]
    public void AC19_nav_permission_role_status_contact_type_and_error_words_are_in_seven_languages()
    {
        Assert.Equal(["Integration", "Operations", "Finance", "Other"], BusinessPartnerVocabulary.ContactTypes);
        var english = Screen("en");
        var englishShared = Rows(Path.Combine(Web, "Resources", "SharedResource.en.resx"));
        string[] shared = ["Nav.Module.BUSINESSPARTNERMASTER", "Nav.Page.BUSINESSPARTNERS", "Perm.Entity.BUSINESSPARTNERS"];
        foreach (var language in Languages)
        {
            var sharedRows = Rows(Path.Combine(Web, "Resources", $"SharedResource.{language}.resx"));
            Assert.All(shared, key => Assert.False(string.IsNullOrWhiteSpace(sharedRows.GetValueOrDefault(key)), $"{language}: {key}"));
            if (language != "en") Assert.All(shared, key => Assert.NotEqual(englishShared[key], sharedRows[key]));

            var rows = Screen(language);
            Assert.False(string.IsNullOrWhiteSpace(rows["Role_ThirdPartyLogistics"]), $"{language}: role label");
            if (language != "zh") Assert.Contains("3PL", rows["Role_ThirdPartyLogistics"], StringComparison.Ordinal);
            foreach (var code in BusinessPartnerErrorKeys.Codes)
            {
                var key = BusinessPartnerErrorKeys.KeyOf(code);
                Assert.False(string.IsNullOrWhiteSpace(rows.GetValueOrDefault(key)), $"{language}: {key}");
                if (language != "en") Assert.NotEqual(english[key], rows[key]);
            }
        }
    }

    [Fact]
    public void AC19_the_views_hold_no_fixed_user_text()
    {
        foreach (var name in Pages.Concat(Partials))
        {
            var markup = Regex.Replace(ViewText(name), @"@\*[\s\S]*?\*@", string.Empty);
            markup = Regex.Replace(markup, @"<script[\s\S]*?</script>", string.Empty);
            var fixedText = Regex.Matches(markup, @">([^<>@{}]*[A-Za-z]{3,}[^<>@{}]*)<")
                .Select(x => x.Groups[1].Value.Trim()).Where(x => x != "&nbsp;").ToList();
            Assert.True(fixedText.Count == 0, $"{name}: text outside the resources [{string.Join(" | ", fixedText)}]");
        }

        // The scripts say only what the resources hold: no sentence is written in them.
        foreach (var script in new[] { "index.js", "form.js" })
        {
            Assert.DoesNotMatch(@"showToast\?\.\(\s*['""`]", ScriptText(script));
            Assert.DoesNotContain("window.confirm", ScriptText(script), StringComparison.Ordinal);
            Assert.DoesNotMatch(@"(?<![.\w])confirm\(", ScriptText(script));
            Assert.DoesNotMatch(@"(?<![.\w])alert\(", ScriptText(script));
        }
    }

    // ── AC-20 — UAS-001 and permission-drawn actions ──────────────────────────────────────────────────────────────

    public static readonly TheoryData<string, string> PagePermissions = new()
    {
        { "Index", Read }, { "Details", Read }, { "Create", Create }, { "Edit", Update }
    };

    [Theory]
    [MemberData(nameof(PagePermissions))]
    public async Task AC20_without_its_permission_a_page_draws_only_the_access_denied_surface(string page, string permission)
    {
        // A signed-in reader who holds every OTHER key of the module, but not this page's.
        var others = new[] { Read, Create, Update, Deactivate, Activate, Export }.Where(x => x != permission).ToArray();
        var html = await RenderAsync($"{ViewRoot}/{page}.cshtml", ModelFor(page), others);

        Assert.Contains("diten-access-denied", html, StringComparison.Ordinal);
        foreach (var drawn in new[]
                 {
                     "inlineFilterHost", "filterForm", "businessPartnerRegister", "dt-businesspartners", "skeleton",
                     "businessPartnerForm", "businessPartnerDetails", "<h5 class=\"mb-0\"", "<button", "<table", "<select", "<input", "<form"
                 })
        {
            Assert.DoesNotContain(drawn, html, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task AC20_with_read_the_register_is_drawn()
    {
        var html = await RenderAsync($"{ViewRoot}/Index.cshtml", null, [Read]);
        Assert.DoesNotContain("diten-access-denied", html, StringComparison.Ordinal);
        Assert.Contains("inlineFilterHost", html, StringComparison.Ordinal);
        Assert.Contains("dt-businesspartners", html, StringComparison.Ordinal);
        Assert.Contains("data-dt-standard=\"v2\"", html, StringComparison.Ordinal);
        Assert.Contains("data-dt-data-mode=\"server\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AC20_a_page_request_without_the_permission_is_a_403_view_never_a_redirect()
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{}");
        var controller = Controller(wire, [Export]);

        IActionResult[] results =
        [
            controller.Index(),
            await controller.Details(PartnerId, CancellationToken.None),
            controller.Create(),
            await controller.Edit(PartnerId, CancellationToken.None)
        ];

        Assert.All(results, result =>
        {
            var view = Assert.IsType<ViewResult>(result);
            Assert.StartsWith(ViewRoot, view.ViewName, StringComparison.Ordinal);
            Assert.Equal(true, view.ViewData["AccessDenied"]);
        });
        Assert.Equal(StatusCodes.Status403Forbidden, controller.Response.StatusCode);
        Assert.Empty(wire.Requests); // nothing was read on behalf of a reader who may not see it
    }

    [Theory]
    [InlineData(Create, "data-can-create")]
    [InlineData(Update, "data-can-update")]
    [InlineData(Deactivate, "data-can-deactivate")]
    [InlineData(Activate, "data-can-activate")]
    [InlineData(Export, "data-can-export")]
    public async Task AC20_the_register_offers_an_action_only_with_its_permission(string permission, string attribute)
    {
        async Task<string> Drawn(params string[] held)
        {
            var controller = Controller(new RecordingHandler(HttpStatusCode.OK, "{}"), held);
            var view = Assert.IsType<ViewResult>(controller.Index());
            return await RenderAsync($"{ViewRoot}/Index.cshtml", null, held, viewData =>
            {
                foreach (var entry in view.ViewData) viewData[entry.Key] = entry.Value;
            });
        }

        Assert.Contains($"{attribute}=\"false\"", await Drawn(Read), StringComparison.Ordinal);
        Assert.Contains($"{attribute}=\"true\"", await Drawn(Read, permission), StringComparison.Ordinal);

        // …and the script draws from those flags only: New, the export entries and each row action.
        var script = ScriptText("index.js");
        Assert.Contains("const canExport = flag('can-export');", script, StringComparison.Ordinal);
        Assert.Contains("exportPermitted: canExport", script, StringComparison.Ordinal);
        Assert.Contains("addNewText: canCreate ? L().AddNew : ''", script, StringComparison.Ordinal);
        Assert.Contains("if (active && canUpdate)", script, StringComparison.Ordinal);
        Assert.Contains("if (active && canDeactivate)", script, StringComparison.Ordinal);
        Assert.Contains("if (!active && canActivate)", script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Active", true)]
    [InlineData("Inactive", false)]
    public async Task AC20_the_details_page_offers_edit_and_deactivate_only_on_an_active_partner_and_only_with_the_keys(string status, bool active)
    {
        var all = new[] { Read, Update, Deactivate, Activate };
        var controller = Controller(new RecordingHandler(HttpStatusCode.OK, PartnerJson(status)), all);
        var model = Assert.IsType<BusinessPartnerPageViewModel>(
            Assert.IsType<ViewResult>(await controller.Details(PartnerId, CancellationToken.None)).Model);
        Assert.Equal(active, model.CanUpdate);
        Assert.Equal(active, model.CanDeactivate);
        Assert.Equal(!active, model.CanActivate);

        var html = await RenderAsync($"{ViewRoot}/Details.cshtml", model, all);
        Assert.Equal(active, html.Contains("btnEditBusinessPartner", StringComparison.Ordinal));
        Assert.Equal(active, html.Contains("data-status-action=\"deactivate\"", StringComparison.Ordinal));
        Assert.Equal(!active, html.Contains("data-status-action=\"activate\"", StringComparison.Ordinal));

        // A reader with read only gets none of the three.
        var readOnly = Controller(new RecordingHandler(HttpStatusCode.OK, PartnerJson(status)), [Read]);
        var readModel = Assert.IsType<ViewResult>(await readOnly.Details(PartnerId, CancellationToken.None)).Model;
        var readHtml = await RenderAsync($"{ViewRoot}/Details.cshtml", readModel, [Read]);
        Assert.DoesNotContain("btnEditBusinessPartner", readHtml, StringComparison.Ordinal);
        Assert.DoesNotContain("data-status-action", readHtml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AC20_the_roles_tab_is_read_only()
    {
        var all = new[] { Read, Create, Update, Deactivate, Activate, Export };
        var controller = Controller(new RecordingHandler(HttpStatusCode.OK, PartnerJson("Active")), all);
        var model = Assert.IsType<ViewResult>(await controller.Details(PartnerId, CancellationToken.None)).Model;
        var html = await RenderAsync($"{ViewRoot}/Details.cshtml", model, all);

        var start = html.IndexOf("id=\"bpTabRoles\"", StringComparison.Ordinal);
        var end = html.IndexOf("id=\"bpTabHistory\"", StringComparison.Ordinal);
        Assert.True(start > 0 && end > start, "the Roles pane was not found before the History pane");
        var pane = html[start..end];

        Assert.Contains("data-roles-readonly=\"true\"", pane, StringComparison.Ordinal);
        Assert.Contains("3PL Partner", pane, StringComparison.Ordinal); // the role is listed…
        Assert.Contains("data-bp-time=\"2026-11-01T09:30:00.0000000Z\"", pane, StringComparison.Ordinal); // …with when it was given
        foreach (var control in new[] { "<button", "<a ", "<form", "<input", "<select", "<textarea", "data-row-action", "data-bs-toggle=\"modal\"" })
        {
            Assert.DoesNotContain(control, pane, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void AC20_the_controller_has_no_delete_and_no_role_action()
    {
        var actions = typeof(BusinessPartnersController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        Assert.DoesNotContain(actions, action => action.GetCustomAttributes<HttpDeleteAttribute>().Any());
        var templates = actions.SelectMany(action => action.GetCustomAttributes<HttpMethodAttribute>()).Select(x => x.Template ?? string.Empty).ToList();
        Assert.DoesNotContain(templates, template => template.Contains("role", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(actions, action => action.Name.Contains("Role", StringComparison.Ordinal) || action.Name.Contains("Delete", StringComparison.Ordinal));
        foreach (var script in new[] { "index.js", "form.js" })
        {
            Assert.DoesNotMatch(@"method:\s*'DELETE'", ScriptText(script));
            Assert.DoesNotMatch(@"/roles\b", ScriptText(script));
        }
    }

    // ── AC-21 — the form ──────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Create", new[] { "__RequestVerificationToken", "addressLine", "city", "countryCode", "district", "legalName", "postalCode", "roles", "shortName", "taxNumber" })]
    [InlineData("Edit", new[] { "__RequestVerificationToken", "addressLine", "city", "countryCode", "district", "legalName", "postalCode", "shortName", "taxNumber" })]
    public async Task AC21_the_form_has_exactly_its_fields_and_no_code_input(string page, string[] expected)
    {
        var permission = page == "Create" ? Create : Update;
        var model = new BusinessPartnerFormViewModel { IsEdit = page == "Edit", Partner = Partner("Active") };
        var html = await RenderAsync($"{ViewRoot}/{page}.cshtml", model, [permission]);
        var form = html[html.IndexOf("<form id=\"businessPartnerForm\"", StringComparison.Ordinal)..html.IndexOf("</form>", StringComparison.Ordinal)];

        var names = Regex.Matches(form, @"<(?:input|select|textarea)\b[^>]*?\bname=""([^""]+)""").Select(x => x.Groups[1].Value)
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(expected, names);
        var ids = Regex.Matches(form, @"<(?:input|select|textarea)\b[^>]*?\bid=""([^""]+)""").Select(x => x.Groups[1].Value).ToList();
        Assert.DoesNotContain(ids, id => id.EndsWith("Code", StringComparison.Ordinal) && id != "bpPostalCode");

        // On edit the code is TEXT (read-only); on create it is not there at all.
        Assert.Equal(page == "Edit", form.Contains("id=\"businessPartnerCodeText\">GMG-BPT-000042<", StringComparison.Ordinal));
        // Every field with an icon uses the shared field wrapper; the country select has no option but the placeholder.
        Assert.Equal(1, Regex.Matches(form[form.IndexOf("id=\"bpCountry\"", StringComparison.Ordinal)..form.IndexOf("</select>", form.IndexOf("id=\"bpCountry\"", StringComparison.Ordinal), StringComparison.Ordinal)], "<option").Count);
    }

    [Fact]
    public void AC21_the_country_list_comes_only_from_the_proxy()
    {
        var script = ScriptText("form.js");
        Assert.Contains("fetch(`${endpoint}/countries`", script, StringComparison.Ordinal);
        Assert.Contains("showFieldError('countryCode', L().CountriesUnavailable)", script, StringComparison.Ordinal);
        Assert.Contains("select.disabled = true;", script, StringComparison.Ordinal);

        foreach (var name in new[] { "form.js", "index.js", "index.l10n.js" })
        {
            var code = Regex.Replace(ScriptText(name), @"/\*[\s\S]*?\*/", string.Empty);
            code = Regex.Replace(code, @"(?m)(^|[^:])//.*$", "$1");
            // A country list in any shape: two-letter codes in quotes, as array items or as object keys / values.
            Assert.DoesNotMatch(@"['""`][A-Z]{2}['""`]\s*[,:\]]", code);
            Assert.DoesNotMatch(@"\b(code|value|countryCode)\s*:\s*['""`][A-Z]{2}['""`]", code);
            Assert.DoesNotMatch(@"(?i)\b(countries|countryList|countryOptions)\s*=\s*[\[{]", code);
        }

        // …and the views hold none either.
        Assert.DoesNotMatch(@"<option value=""[A-Z]{2}""", ViewText("_Form.cshtml") + ViewText("_Filter.cshtml"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC21_a_masked_tax_number_carries_the_masked_badge(bool masked)
    {
        var partner = Partner("Active");
        partner.IsTaxNumberMasked = masked;
        partner.TaxNumber = masked ? "6140•••••21" : "61400000021";
        var html = await RenderAsync($"{ViewRoot}/Details.cshtml", new BusinessPartnerPageViewModel { Partner = partner }, [Read]);

        Assert.Equal(masked, html.Contains("id=\"businessPartnerTaxMasked\"", StringComparison.Ordinal));
        Assert.Equal(!masked, html.Contains("61400000021", StringComparison.Ordinal));
    }

    // ── AC-23 — page help ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC23_the_page_help_has_purpose_audience_four_titled_steps_and_immediate_in_seven_languages_and_no_tour()
    {
        string[] parts = ["Purpose", "Audience", "Step1Title", "Step1", "Step2Title", "Step2", "Step3Title", "Step3", "Step4Title", "Step4", "Immediate"];
        var english = Rows(Path.Combine(Web, "Resources", "PageHelpResource.en.resx"));
        foreach (var language in Languages)
        {
            var help = Rows(Path.Combine(Web, "Resources", $"PageHelpResource.{language}.resx"));
            foreach (var part in parts)
            {
                var key = $"Help.BUSINESSPARTNERS.{part}";
                Assert.False(string.IsNullOrWhiteSpace(help.GetValueOrDefault(key)), $"{language}: {key}");
                if (language != "en") Assert.NotEqual(english[key], help[key]);
            }

            var keys = help.Keys.Where(key => key.StartsWith("Help.BUSINESSPARTNERS.", StringComparison.Ordinal)).ToList();
            Assert.Equal(parts.Length, keys.Count); // no fifth step, no tour, no related page yet (MOD-0179's screen is not there)
        }

        // Each of the four pages names the page code the help is stored under.
        Assert.All(Pages, page => Assert.Contains("ViewData[\"PageCode\"] = \"BUSINESSPARTNERS\";", ViewText(page), StringComparison.Ordinal));
    }

    // ── AC-24 — same-origin proxy, anti-forgery, Accept-Language ──────────────────────────────────────────────────

    [Fact]
    public void AC24_the_scripts_talk_only_to_the_same_origin_proxy()
    {
        foreach (var name in new[] { "index.js", "form.js", "index.l10n.js" })
        {
            var script = ScriptText(name);
            foreach (var forbidden in new[] { "localhost", "127.0.0.1", "5059", "5000", "http://", "https://", "window.API", "/api/mdm" })
            {
                Assert.DoesNotContain(forbidden, script, StringComparison.OrdinalIgnoreCase);
            }

            // Every address a script fetches starts at the proxy's own endpoint constant.
            Assert.All(Regex.Matches(script, @"fetch\(\s*([^,\)]+)").Select(x => x.Groups[1].Value.Trim()),
                target => Assert.Matches(@"^(`\$\{endpoint\}|endpoint\b|isEdit\()", target));
        }

        Assert.Contains("const endpoint = '/MasterData/BusinessPartners/api';", ScriptText("form.js"), StringComparison.Ordinal);
    }

    public static readonly TheoryData<string> WriteActions = new()
    {
        nameof(BusinessPartnersController.CreatePartner), nameof(BusinessPartnersController.UpdatePartner),
        nameof(BusinessPartnersController.Deactivate), nameof(BusinessPartnersController.Activate)
    };

    [Theory]
    [MemberData(nameof(WriteActions))]
    public void AC24_every_write_action_validates_the_anti_forgery_token(string action)
    {
        var method = typeof(BusinessPartnersController).GetMethod(action)!;
        Assert.NotEmpty(method.GetCustomAttributes<ValidateAntiForgeryTokenAttribute>());
    }

    [Fact]
    public void AC24_the_write_actions_are_exactly_those_four()
    {
        var writes = typeof(BusinessPartnersController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any(x => x.HttpMethods.Any(verb => verb != "GET")))
            .Select(method => method.Name).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(((IEnumerable<object[]>)WriteActions).Select(x => (string)x[0]).Order(StringComparer.Ordinal), writes);
    }

    public static readonly TheoryData<string, string, string> ProxyCalls = new()
    {
        { "List", "GET", "/api/mdm/business-partners?page=1&pageSize=25" },
        { "Detail", "GET", $"/api/mdm/business-partners/{PartnerId}" },
        { "History", "GET", $"/api/mdm/business-partners/{PartnerId}/history" },
        { "Export", "GET", "/api/mdm/business-partners/export?format=csv" },
        { "Countries", "GET", "/api/lookups/reference/countries" },
        { "CreatePartner", "POST", "/api/mdm/business-partners" },
        { "UpdatePartner", "PUT", $"/api/mdm/business-partners/{PartnerId}" },
        { "Deactivate", "POST", $"/api/mdm/business-partners/{PartnerId}/deactivate" },
        { "Activate", "POST", $"/api/mdm/business-partners/{PartnerId}/activate" }
    };

    [Theory]
    [MemberData(nameof(ProxyCalls))]
    public async Task AC24_every_proxy_call_goes_to_the_gateway_with_the_interface_language(string action, string method, string path)
    {
        using var culture = new CultureScope("tr");
        var wire = new RecordingHandler(HttpStatusCode.OK, "{\"data\":{\"items\":[],\"totalCount\":0}}");
        var controller = Controller(wire, [Read, Create, Update, Deactivate, Activate, Export], action == "Export" ? "?format=csv" : string.Empty);

        await InvokeAsync(controller, action);

        var request = Assert.Single(wire.Requests);
        Assert.Equal(method, request.Method);
        Assert.Equal($"{Gateway}{path}", request.Url);
        Assert.Equal("tr", request.Headers.GetValueOrDefault("Accept-Language"));
        Assert.Equal("Bearer synthetic-business-partner", request.Headers.GetValueOrDefault("Authorization"));
        Assert.False(string.IsNullOrWhiteSpace(request.Headers.GetValueOrDefault("X-Tenant-Id")));
    }

    [Fact]
    public async Task AC24_the_page_reads_carry_the_interface_language_too()
    {
        using var culture = new CultureScope("fr");
        var wire = new RecordingHandler(HttpStatusCode.OK, PartnerJson("Active"));
        var controller = Controller(wire, [Read, Update]);

        await controller.Details(PartnerId, CancellationToken.None);
        await controller.Edit(PartnerId, CancellationToken.None);

        Assert.Equal(2, wire.Requests.Count);
        Assert.All(wire.Requests, request => Assert.Equal("fr", request.Headers.GetValueOrDefault("Accept-Language")));
    }

    // ── the register's wire ───────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("?start=50&length=25&search=Asp%201&orderBy=shortName&orderDir=desc&draw=7&role=ThirdPartyLogistics&status=Active&countryCode=TR&columns%5B0%5D%5Bdata%5D=id",
        "page=3&pageSize=25&role=ThirdPartyLogistics&status=Active&search=Asp%201&countryCode=TR&orderBy=shortName&orderDir=desc")]
    [InlineData("?start=0&length=500", "page=1&pageSize=100")]
    [InlineData("?start=-5&length=0", "page=1&pageSize=25")]
    [InlineData("?orderBy=tenantId&orderDir=desc", "page=1&pageSize=25")]
    [InlineData("?orderBy=city", "page=1&pageSize=25")]
    [InlineData("?orderBy=updatedAt&orderDir=sideways", "page=1&pageSize=25&orderBy=updatedAt&orderDir=asc")]
    public async Task The_list_request_becomes_MDMs_paged_query(string query, string expected)
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{\"data\":{\"items\":[],\"totalCount\":0,\"page\":1,\"pageSize\":25}}");
        await Controller(wire, [Read], query).List(CancellationToken.None);
        Assert.Equal($"{Gateway}/api/mdm/business-partners?{expected}", Assert.Single(wire.Requests).Url);
    }

    [Fact]
    public async Task The_page_becomes_the_list_components_envelope_and_a_page_without_a_count_is_a_failure()
    {
        var wire = new RecordingHandler(HttpStatusCode.OK,
            "{\"isSuccessful\":true,\"data\":{\"items\":[{\"id\":\"11111111-1111-1111-1111-111111111111\",\"code\":\"GMG-BPT-000001\"}],\"totalCount\":41,\"page\":1,\"pageSize\":25}}");
        using var body = JsonDocument.Parse(Assert.IsType<ContentResult>(await Controller(wire, [Read]).List(CancellationToken.None)).Content!);
        var data = body.RootElement.GetProperty("data");
        Assert.Equal("GMG-BPT-000001", Assert.Single(data.GetProperty("items").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal(41, data.GetProperty("total").GetInt64());
        Assert.Equal(41, data.GetProperty("filteredTotal").GetInt64());

        var broken = await Controller(new RecordingHandler(HttpStatusCode.OK, "{\"data\":{\"items\":[]}}"), [Read]).List(CancellationToken.None);
        Assert.Equal(StatusCodes.Status502BadGateway, Assert.IsType<ObjectResult>(broken).StatusCode);
    }

    [Fact]
    public async Task The_export_passes_the_filters_format_and_columns_and_the_file_is_never_cached()
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, string.Empty, _ =>
        {
            var content = new ByteArrayContent([0x41, 0x2C, 0x42]);
            content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("text/csv");
            content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("attachment") { FileName = "\"business-partners-20261114.csv\"" };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
        });
        var controller = Controller(wire, [Export], "?format=csv&columns=code,shortName&status=Active&start=10&length=5&orderBy=code&orderDir=asc");

        var file = Assert.IsType<FileContentResult>(await controller.Export(CancellationToken.None));

        Assert.Equal($"{Gateway}/api/mdm/business-partners/export?format=csv&columns=code%2CshortName&status=Active&orderBy=code&orderDir=asc",
            Assert.Single(wire.Requests).Url);
        Assert.Equal("business-partners-20261114.csv", file.FileDownloadName);
        Assert.Equal("no-store", controller.Response.Headers.CacheControl.ToString());
    }

    // ── K-5 — refusals ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K5_an_MDM_refusal_reaches_the_browser_as_MDM_sent_it()
    {
        const string refusal = "{\"data\":null,\"statusCode\":409,\"isSuccessful\":false,\"errors\":[\"The business partner has changed since it was loaded.\"],\"errorCodes\":[{\"code\":\"MDM_BP_VERSION_CONFLICT\"}]}";
        var wire = new RecordingHandler(HttpStatusCode.Conflict, refusal);

        var result = await Controller(wire, [Update]).UpdatePartner(PartnerId, Body("{\"legalName\":\"A\",\"expectedVersion\":1}"), CancellationToken.None);

        var relayed = Assert.IsType<ContentResult>(result);
        Assert.Equal(StatusCodes.Status409Conflict, relayed.StatusCode);
        Assert.Equal(refusal, relayed.Content);
        Assert.Equal("{\"legalName\":\"A\",\"expectedVersion\":1}", Assert.Single(wire.Requests).Body);
    }

    public static TheoryData<string> AllProxyActions()
    {
        var data = new TheoryData<string>();
        foreach (var row in (IEnumerable<object[]>)ProxyCalls) data.Add((string)row[0]);
        return data;
    }

    [Theory]
    [MemberData(nameof(AllProxyActions))]
    public async Task K5_without_the_permission_a_proxy_answers_403_in_the_readers_language_and_calls_nothing(string action)
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{}");
        var result = await InvokeAsync(Controller(wire, ["mdm.brands.read"]), action);

        AssertOwnRefusal(result, StatusCodes.Status403Forbidden, "Refusal_Forbidden");
        Assert.Empty(wire.Requests);
    }

    [Theory]
    [InlineData(Create, true)]
    [InlineData(Update, true)]
    [InlineData(Read, false)]
    public async Task The_country_list_answers_to_the_create_or_the_update_key(string permission, bool allowed)
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{\"data\":[]}");
        var result = await Controller(wire, [permission]).Countries(CancellationToken.None);
        Assert.Equal(allowed ? 1 : 0, wire.Requests.Count);
        Assert.Equal(allowed ? StatusCodes.Status200OK : StatusCodes.Status403Forbidden,
            allowed ? Assert.IsType<ContentResult>(result).StatusCode : Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task K5_an_unreachable_gateway_is_502_in_the_readers_language()
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{}", _ => throw new HttpRequestException("connection refused"));
        var controller = Controller(wire, [Read, Deactivate]);

        AssertOwnRefusal(await controller.List(CancellationToken.None), StatusCodes.Status502BadGateway, "Refusal_GatewayUnavailable");
        AssertOwnRefusal(await controller.Deactivate(PartnerId, Body("{\"reason\":\"no longer used\",\"expectedVersion\":2}"), CancellationToken.None),
            StatusCodes.Status502BadGateway, "Refusal_GatewayUnavailable");
    }

    [Theory]
    [InlineData("{\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"legalName\":\"A\"}")]
    [InlineData("{\"TenantID\":\"x\"}")]
    public async Task K5_a_body_that_names_a_tenant_is_refused_here_and_never_forwarded(string body)
    {
        var wire = new RecordingHandler(HttpStatusCode.OK, "{}");
        var result = await Controller(wire, [Create]).CreatePartner(Body(body), CancellationToken.None);

        AssertOwnRefusal(result, StatusCodes.Status400BadRequest, "Refusal_TenantIdNotAllowed");
        Assert.Empty(wire.Requests);
    }

    [Fact]
    public void K5_the_controller_names_no_refusal_localizer_and_writes_no_english_sentence()
    {
        var source = File.ReadAllText(Path.Combine(Web, "Controllers", "MasterData", "BusinessPartnersController.cs"));
        Assert.DoesNotContain("RefusalLocalizer =>", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Permission denied", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Gateway unavailable", source, StringComparison.Ordinal);
        // The base class's own English answers are not reachable: its permission / body helpers are not used.
        Assert.DoesNotContain("ProxyGetAsync(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("ProxyJsonAsync(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("RequireJson(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("ToProxyResultAsync(", source, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"_logger|Log(Information|Warning|Error|Debug)\(", source); // no token / body logging of its own
    }

    // ── CT-1 — the refusal map ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CT1_the_refusal_map_names_a_sentence_for_every_code_MDM_can_answer_with()
    {
        var mdm = MdmCodes();
        Assert.Equal(19, mdm.Count);
        Assert.Equal(mdm.Order(StringComparer.Ordinal), BusinessPartnerErrorKeys.Codes.Order(StringComparer.Ordinal));

        var script = ScriptText("index.l10n.js");
        var map = Regex.Match(script, @"window\.BusinessPartnerErrorKeys = \{([\s\S]*?)\};").Groups[1].Value;
        var entries = Regex.Matches(map, @"^\s*([A-Z_]+): '([^']+)',?\s*$", RegexOptions.Multiline)
            .ToDictionary(x => x.Groups[1].Value, x => x.Groups[2].Value, StringComparer.Ordinal);
        Assert.Equal(mdm.Order(StringComparer.Ordinal), entries.Keys.Order(StringComparer.Ordinal));
        Assert.All(entries, entry => Assert.Equal($"Error.{entry.Key}", entry.Value));

        // …and the page hands the scripts every one of those sentences.
        var html = await RenderAsync($"{ViewRoot}/_IndexL10n.cshtml", null, [Read]);
        var json = html[(html.IndexOf('>', html.IndexOf("businesspartners-l10n", StringComparison.Ordinal)) + 1)..html.IndexOf("</script>", StringComparison.Ordinal)];
        using var labels = JsonDocument.Parse(json);
        var keys = labels.RootElement.EnumerateObject().ToDictionary(x => char.ToUpperInvariant(x.Name[0]) + x.Name[1..], x => x.Value.GetString(), StringComparer.Ordinal);
        Assert.All(mdm, code => Assert.False(string.IsNullOrWhiteSpace(keys.GetValueOrDefault($"Error.{code}")), $"Error.{code} is not handed to the scripts"));
        Assert.False(string.IsNullOrWhiteSpace(keys.GetValueOrDefault("ErrorOccurred")));
    }

    [Fact]
    public void CT1_the_scripts_say_a_refusal_only_through_the_shared_bridge()
    {
        foreach (var name in new[] { "index.js", "form.js" })
        {
            var script = ScriptText(name);
            Assert.Contains("window.DitenRefusal", script, StringComparison.Ordinal);
            Assert.Contains("window.BusinessPartnerErrorKeys", script, StringComparison.Ordinal);
            // MDM's `errors` (technical English) is never read by a script of this screen.
            Assert.DoesNotMatch(@"\.errors\b|\.Errors\b|\['errors'\]", script);
        }

        Assert.All(Pages, page => Assert.Contains("~/assets/js/shared/diten-refusal.js", ViewText(page), StringComparison.Ordinal));
    }

    // ── K-10 and the pages that cannot be read ────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K10_the_edit_page_of_an_inactive_partner_draws_the_sentence_and_the_way_to_details_but_no_form()
    {
        var controller = Controller(new RecordingHandler(HttpStatusCode.OK, PartnerJson("Inactive")), [Update, Read]);
        var view = Assert.IsType<ViewResult>(await controller.Edit(PartnerId, CancellationToken.None));
        var model = Assert.IsType<BusinessPartnerFormViewModel>(view.Model);
        Assert.True(model.IsInactive);

        var html = await RenderAsync($"{ViewRoot}/Edit.cshtml", model, [Update, Read]);
        Assert.Contains("id=\"businessPartnerInactive\"", html, StringComparison.Ordinal);
        Assert.Contains(Screen("en")["Error.MDM_BP_INACTIVE"], html, StringComparison.Ordinal);
        Assert.Contains($"/MasterData/BusinessPartners/Details/{PartnerId}", html, StringComparison.Ordinal);
        Assert.DoesNotContain("businessPartnerForm", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<input", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Details", HttpStatusCode.NotFound, StatusCodes.Status404NotFound, "Error.MDM_BP_NOT_FOUND")]
    [InlineData("Edit", HttpStatusCode.NotFound, StatusCodes.Status404NotFound, "Error.MDM_BP_NOT_FOUND")]
    [InlineData("Details", HttpStatusCode.ServiceUnavailable, StatusCodes.Status502BadGateway, "L:Refusal_GatewayUnavailable")]
    public async Task A_partner_that_cannot_be_read_is_said_in_the_readers_language_and_nothing_of_it_is_drawn(
        string page, HttpStatusCode fromMdm, int expectedStatus, string expectedKey)
    {
        var wire = new RecordingHandler(fromMdm, "{\"isSuccessful\":false,\"errors\":[\"Business partner not found.\"],\"errorCodes\":[{\"code\":\"MDM_BP_NOT_FOUND\"}]}");
        var controller = Controller(wire, [Read, Update]);
        var view = Assert.IsType<ViewResult>(page == "Details"
            ? await controller.Details(PartnerId, CancellationToken.None)
            : await controller.Edit(PartnerId, CancellationToken.None));

        Assert.Equal(expectedStatus, controller.Response.StatusCode);
        Assert.Equal(expectedKey, view.ViewData["LoadError"]); // the fixture localizer answers with the key it was asked for

        var html = await RenderAsync($"{ViewRoot}/{page}.cshtml", view.Model, [Read, Update], viewData => viewData["LoadError"] = "SENTENCE");
        Assert.Contains("id=\"businessPartnerLoadError\">SENTENCE<", html, StringComparison.Ordinal);
        Assert.DoesNotContain("Business partner not found.", html, StringComparison.Ordinal);
        Assert.DoesNotContain("businessPartnerDetails", html, StringComparison.Ordinal);
        Assert.DoesNotContain("businessPartnerForm", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_edit_whose_tax_number_arrives_masked_is_refused_rather_than_saved_over_the_mask()
    {
        var json = PartnerJson("Active").Replace("\"isTaxNumberMasked\":false", "\"isTaxNumberMasked\":true", StringComparison.Ordinal);
        var controller = Controller(new RecordingHandler(HttpStatusCode.OK, json), [Update]);
        var view = Assert.IsType<ViewResult>(await controller.Edit(PartnerId, CancellationToken.None));
        Assert.Equal(StatusCodes.Status403Forbidden, controller.Response.StatusCode);
        Assert.Equal(true, view.ViewData["AccessDenied"]);
    }

    // ── FIX-03 (Beste 2026-11-23) — Work Center tabs, history timeline, contacts DataTable + side panel ──────────────

    private async Task<string> DetailsHtml()
    {
        var all = new[] { Read, Update, Deactivate, Activate };
        var controller = Controller(new RecordingHandler(HttpStatusCode.OK, PartnerJson("Active")), all);
        var model = Assert.IsType<ViewResult>(await controller.Details(PartnerId, CancellationToken.None)).Model;
        return await RenderAsync($"{ViewRoot}/Details.cshtml", model, all);
    }

    [Fact]
    public async Task FIX03_the_details_tabs_are_the_work_center_tab_strip()
    {
        var html = await DetailsHtml();

        Assert.Contains("class=\"card wcn-detail-tabcard\"", html, StringComparison.Ordinal);
        Assert.Contains("class=\"nav nav-pills gap-2 flex-wrap mb-0 wcn-tabs wcn-detail-tabstrip\" role=\"tablist\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("nav-tabs", html, StringComparison.Ordinal);
        Assert.DoesNotContain("data-bs-toggle=\"tab\"", html, StringComparison.Ordinal);

        foreach (var pane in new[] { "General", "Contacts", "Roles", "History" })
        {
            // One Work Center pill per pane, with its icon, pointing at a pane that names it back.
            Assert.Matches($@"<button type=""button"" class=""nav-link border shadow-none wc-tab-compact d-inline-flex align-items-center[^""]*"" role=""tab"" id=""bpTab{pane}Button""\s+data-bs-toggle=""pill"" data-bs-target=""#bpTab{pane}"" aria-controls=""bpTab{pane}""", html);
            Assert.Contains($"id=\"bpTab{pane}\" role=\"tabpanel\" aria-labelledby=\"bpTab{pane}Button\"", html, StringComparison.Ordinal);
        }
        Assert.Equal(4, Regex.Matches(html, "wc-tab-compact").Count);
        Assert.Equal(4, Regex.Matches(html, "<i class=\"bx bx-[a-z-]+ wc-tab-icon me-md-1\" aria-hidden=\"true\"></i>").Count);
        // The counts are the bare Work Center count, never a badge.
        Assert.Contains("<span class=\"wcn-audit-count ms-1\">1</span>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task FIX03_the_history_tab_is_the_activity_timeline_and_has_no_comment_box()
    {
        var html = await DetailsHtml();
        var pane = html[html.IndexOf("id=\"bpTabHistory\" role=\"tabpanel\"", StringComparison.Ordinal)..];

        Assert.Contains("<ul class=\"wcn-audit\" id=\"bpHistoryTimeline\"", pane, StringComparison.Ordinal);
        Assert.Contains("id=\"bpHistoryStatus\"", pane, StringComparison.Ordinal);
        foreach (var gone in new[] { "<table", "<textarea", "<form", "<input", "<button", "bpHistoryBody" })
        {
            Assert.DoesNotContain(gone, pane, StringComparison.Ordinal);
        }

        var script = ScriptText("index.js");
        foreach (var part in new[] { "class=\"wcn-audit-item\"", "wcn-audit-avatar", "wcn-audit-author", "wcn-audit-text", "wcn-audit-meta", "new Intl.RelativeTimeFormat(" })
        {
            Assert.Contains(part, script, StringComparison.Ordinal);
        }
        Assert.Contains("fetch(`${endpoint}/${encodeURIComponent(id)}/history`", script, StringComparison.Ordinal);
    }

    // ── WEB-ACTOR-NAME-01 (Beste 2026-11-23) — the history names its people (the Web's door reads the label, MDM is unchanged) ──

    private const string NamedActor = "3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c";
    private const string OtherTenantActor = "5d1b2e3f-0a4c-4d6e-8f7a-9b0c1d2e3f4a";
    private const string ForbiddenActor = "6e2c3f4a-1b5d-4e7f-9a8b-0c1d2e3f4a5b";

    private static RecordingHandler HistoryWire(Func<string, HttpResponseMessage>? auth = null) => new(HttpStatusCode.OK, string.Empty, request =>
    {
        var url = request.RequestUri!.OriginalString;
        HttpResponseMessage Json(HttpStatusCode status, string body) => new(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        if (url.EndsWith("/history", StringComparison.Ordinal))
        {
            return Json(HttpStatusCode.OK, $$"""
                {"data":[
                  {"eventType":"updated","actor":"{{NamedActor}}","occurredAt":"2026-11-23T09:00:00Z","changedFields":["City"]},
                  {"eventType":"created","actor":" {{NamedActor.ToUpperInvariant()}} ","occurredAt":"2026-11-20T09:00:00Z"},
                  {"eventType":"activated","actor":"{{OtherTenantActor}}","occurredAt":"2026-11-19T09:00:00Z"},
                  {"eventType":"deactivated","actor":"{{ForbiddenActor}}","occurredAt":"2026-11-18T09:00:00Z"},
                  {"eventType":"updated","actor":"system","occurredAt":"2026-11-17T09:00:00Z"}
                ]}
                """);
        }

        if (auth is not null) return auth(url);
        if (url.EndsWith($"/api/users/{NamedActor}/display-label", StringComparison.Ordinal))
            return Json(HttpStatusCode.OK, $$$"""{"data":{"userId":"{{{NamedActor}}}","displayLabel":"Ayşe Yılmaz","labelState":"Named"}}""");
        if (url.EndsWith($"/api/users/{ForbiddenActor}/display-label", StringComparison.Ordinal))
            return Json(HttpStatusCode.Forbidden, """{"isSuccessful":false,"errors":["forbidden"]}""");
        return Json(HttpStatusCode.NotFound, """{"isSuccessful":false,"errors":["not found"]}"""); // another tenant's user = a missing user
    });

    private static JsonElement[] HistoryEntries(IActionResult result)
    {
        var content = Assert.IsType<ContentResult>(result);
        Assert.Equal(200, content.StatusCode);
        return JsonDocument.Parse(content.Content!).RootElement.GetProperty("data").EnumerateArray().ToArray();
    }

    [Fact]
    public async Task ACTORNAME_the_history_door_names_each_distinct_actor_id_once_with_the_callers_token()
    {
        var wire = HistoryWire();
        var entries = HistoryEntries(await Controller(wire, [Read]).History(PartnerId, CancellationToken.None));

        // MDM's answer, in MDM's order; the named id (twice, once in another spelling) gets the name, nothing else does
        Assert.Equal(["updated", "created", "activated", "deactivated", "updated"], entries.Select(e => e.GetProperty("eventType").GetString()));
        Assert.Equal("Ayşe Yılmaz", entries[0].GetProperty("actorName").GetString());
        Assert.Equal("Ayşe Yılmaz", entries[1].GetProperty("actorName").GetString());
        Assert.All(entries.Skip(2), e => Assert.False(e.TryGetProperty("actorName", out _)));
        Assert.Equal(NamedActor, entries[0].GetProperty("actor").GetString()); // the trail itself is not rewritten

        // one MDM read, then one label read per DISTINCT id (never for "system"), each with the reader's token and tenant
        Assert.Equal($"{Gateway}/api/mdm/business-partners/{PartnerId}/history", wire.Requests[0].Url);
        var labels = wire.Requests.Skip(1).ToList();
        Assert.Equal(
            new[] { NamedActor, OtherTenantActor, ForbiddenActor }.Select(id => $"{Gateway}/api/users/{id}/display-label").Order(StringComparer.Ordinal),
            labels.Select(r => r.Url).Order(StringComparer.Ordinal));
        Assert.All(labels, r =>
        {
            Assert.Equal("GET", r.Method);
            Assert.Equal("Bearer synthetic-business-partner", r.Headers.GetValueOrDefault("Authorization"));
            Assert.Equal(wire.Requests[0].Headers.GetValueOrDefault("X-Tenant-Id"), r.Headers.GetValueOrDefault("X-Tenant-Id"));
        });
    }

    [Fact]
    public async Task ACTORNAME_when_no_name_can_be_read_the_history_is_answered_unnamed_and_never_fails()
    {
        var down = HistoryWire(_ => throw new HttpRequestException("auth down"));
        var entries = HistoryEntries(await Controller(down, [Read]).History(PartnerId, CancellationToken.None));
        Assert.Equal(5, entries.Length);
        Assert.All(entries, e => Assert.False(e.TryGetProperty("actorName", out _)));

        var unnamed = HistoryWire(url => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"data":{"userId":"x","displayLabel":null,"labelState":"Unnamed"}}""", Encoding.UTF8, "application/json")
        });
        Assert.All(HistoryEntries(await Controller(unnamed, [Read]).History(PartnerId, CancellationToken.None)),
            e => Assert.False(e.TryGetProperty("actorName", out _)));
    }

    [Fact]
    public async Task ACTORNAME_a_refused_history_is_relayed_as_before_and_no_name_is_read()
    {
        var wire = new RecordingHandler(HttpStatusCode.NotFound, """{"isSuccessful":false,"errorCodes":[{"code":"business_partner_not_found"}]}""");
        var result = await Controller(wire, [Read]).History(PartnerId, CancellationToken.None);
        Assert.Equal(404, Assert.IsAssignableFrom<Microsoft.AspNetCore.Mvc.Infrastructure.IStatusCodeActionResult>(result).StatusCode);
        Assert.Single(wire.Requests);

        var denied = new RecordingHandler(HttpStatusCode.OK, "{}");
        Assert.Equal(403, Assert.IsAssignableFrom<Microsoft.AspNetCore.Mvc.Infrastructure.IStatusCodeActionResult>(await Controller(denied, ["mdm.brands.read"]).History(PartnerId, CancellationToken.None)).StatusCode);
        Assert.Empty(denied.Requests);
    }

    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    public async Task FIX03_the_contacts_are_a_standard_client_datatable_edited_in_a_side_panel(string page)
    {
        var permission = page == "Create" ? Create : Update;
        var model = new BusinessPartnerFormViewModel { IsEdit = page == "Edit", Partner = Partner("Active") };
        var html = await RenderAsync($"{ViewRoot}/{page}.cshtml", model, [permission]);

        // The table: the shared list shell (card, skeleton, v2, client mode), no selection, an actions column.
        Assert.Contains("<table id=\"dt-businesspartner-contacts\" data-dt-standard=\"v2\" data-dt-data-mode=\"client\" class=\"datatables-businesspartner-contacts table border-top\">", html, StringComparison.Ordinal);
        Assert.DoesNotContain("dt-checkboxes-select-all", html, StringComparison.Ordinal);
        Assert.DoesNotContain("businessPartnerContactTemplate", html, StringComparison.Ordinal);

        // The panel: Golden Slim's offcanvas, its primary answering Enter (BL-586), AFTER the partner's form.
        var formEnd = html.IndexOf("</form>", html.IndexOf("<form id=\"businessPartnerForm\"", StringComparison.Ordinal), StringComparison.Ordinal);
        var panel = html.IndexOf("<div class=\"offcanvas offcanvas-end\" tabindex=\"-1\" id=\"offcanvasBusinessPartnerContact\"", StringComparison.Ordinal);
        Assert.True(panel > formEnd && formEnd > 0, "the contact panel is missing or sits inside the partner's form");
        var panelHtml = html[panel..];
        Assert.Contains("class=\"offcanvas-footer backbone-offcanvas-actions border-top p-4", panelHtml, StringComparison.Ordinal);
        Assert.Matches("<button data-dt-primary=\"enter\" type=\"button\" id=\"btnSaveContact\" class=\"btn btn-primary\">", panelHtml);
        foreach (var field in new[] { "bpContactType", "bpContactName", "bpContactEmail", "bpContactPhone" })
        {
            Assert.Matches($"<(input|select)[^>]*id=\"{field}\"", panelHtml);
        }
        Assert.Equal(4, Regex.Matches(panelHtml, "class=\"diten-field\"").Count);
        Assert.DoesNotMatch(@"<(?:input|select|textarea)\b[^>]*\bname=", panelHtml);

        // The script: the shared list component in client mode, the panel, and the same contact shape in the request.
        var script = ScriptText("form.js");
        Assert.Contains("await window.DitenDataTable.createList({", script, StringComparison.Ordinal);
        Assert.DoesNotContain("createCrudTable(", script, StringComparison.Ordinal); // ui-compliance CI-4
        Assert.Contains("dataMode: 'client'", script, StringComparison.Ordinal);
        Assert.Contains("window.bootstrap.Offcanvas.getOrCreateInstance(contactPanel())", script, StringComparison.Ordinal);
        Assert.Contains("contacts: contacts.map(readContact)", script, StringComparison.Ordinal);
    }

    [Fact]
    public void FIX03_the_new_words_are_in_seven_languages()
    {
        string[] keys = ["TabsLabel", "EditContact", "ContactPanelNote", "HistoryActorUnknown"];
        var english = Screen("en");
        foreach (var language in Languages)
        {
            var rows = Screen(language);
            foreach (var key in keys)
            {
                Assert.False(string.IsNullOrWhiteSpace(rows.GetValueOrDefault(key)), $"{language}: {key}");
                if (language != "en") Assert.NotEqual(english[key], rows[key]);
            }
        }
    }

    // ── helpers ───────────────────────────────────────────────────────────────────────────────────────────────────

    private static object? ModelFor(string page) => page switch
    {
        "Details" => new BusinessPartnerPageViewModel { Partner = Partner("Active"), CanUpdate = true, CanDeactivate = true },
        "Create" => new BusinessPartnerFormViewModel(),
        "Edit" => new BusinessPartnerFormViewModel { IsEdit = true, Partner = Partner("Active") },
        _ => null
    };

    private static BusinessPartnerDetailViewModel Partner(string status) =>
        JsonSerializer.Deserialize<PartnerEnvelope>(PartnerJson(status), new JsonSerializerOptions(JsonSerializerDefaults.Web))!.Data!;

    private sealed record PartnerEnvelope(BusinessPartnerDetailViewModel? Data);

    private static string PartnerJson(string status) => """
        {"isSuccessful":true,"statusCode":200,"data":{"id":"__ID__","code":"GMG-BPT-000042","legalName":"Aspen Lojistik A.S.",
        "shortName":"Aspen 3PL","displayName":"Aspen 3PL","countryCode":"TR","city":"Istanbul","taxNumberMasked":"6140•••••21",
        "status":"__STATUS__","roles":[{"role":"ThirdPartyLogistics","assignedAt":"2026-11-01T09:30:00+00:00"}],"version":3,
        "updatedAt":"2026-11-02T10:00:00+00:00","taxNumber":"61400000021","isTaxNumberMasked":false,
        "address":{"countryCode":"TR","city":"Istanbul","district":"Tuzla","addressLine":"Liman Cd. 1","postalCode":"34940"},
        "contacts":[{"contactId":"99999999-1111-2222-3333-444444444444","type":"Operations","name":"Ops Desk","email":"ops@aspen.example","phone":"+90 216 000 00 00"}],
        "statusReason":null,"statusChangedAt":null,"createdAt":"2026-11-01T09:30:00+00:00"}}
        """.Replace("__ID__", PartnerId.ToString("D"), StringComparison.Ordinal).Replace("__STATUS__", status, StringComparison.Ordinal);

    private static JsonElement Body(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static void AssertOwnRefusal(IActionResult result, int status, string key)
    {
        var refusal = Assert.IsType<ObjectResult>(result);
        Assert.Equal(status, refusal.StatusCode);
        // The fixture localizer answers "L:{key}" — a sentence from the resources, not a constant of the controller.
        Assert.Equal($"{{\"success\":false,\"errors\":[\"L:{key}\"],\"local\":true}}", JsonSerializer.Serialize(refusal.Value));
    }

    private static async Task<IActionResult> InvokeAsync(BusinessPartnersController controller, string action)
    {
        var body = Body("{\"reason\":\"no longer used by us\",\"expectedVersion\":2}");
        return action switch
        {
            "List" => await controller.List(CancellationToken.None),
            "Detail" => await controller.Detail(PartnerId, CancellationToken.None),
            "History" => await controller.History(PartnerId, CancellationToken.None),
            "Export" => await controller.Export(CancellationToken.None),
            "Countries" => await controller.Countries(CancellationToken.None),
            "CreatePartner" => await controller.CreatePartner(body, CancellationToken.None),
            "UpdatePartner" => await controller.UpdatePartner(PartnerId, body, CancellationToken.None),
            "Deactivate" => await controller.Deactivate(PartnerId, body, CancellationToken.None),
            "Activate" => await controller.Activate(PartnerId, body, CancellationToken.None),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, null)
        };
    }

    private static BusinessPartnersController Controller(RecordingHandler wire, string[] permissions, string query = "")
    {
        var context = new DefaultHttpContext { User = Principal(permissions) };
        // Synthetic fixture credential: only seen by the recording handler, never sent to a network.
        context.Request.Headers.Cookie = "access_token=synthetic-business-partner";
        context.Request.QueryString = new QueryString(query);
        return new BusinessPartnersController(new HttpClient(wire),
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build(),
            new KeyLocalizer(), NullLogger<BusinessPartnersController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, new NullTempDataProvider())
        };
    }

    private static ClaimsPrincipal Principal(IEnumerable<string> permissions)
    {
        var claims = new List<Claim>
        {
            new("tenant_id", Guid.NewGuid().ToString("D")),
            new("actor_type", "tenant_user"),
            new("sub", Guid.NewGuid().ToString("D"))
        };
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "fixture"));
    }

    /// <summary>Executes a view of the application with its own Razor engine (the body only — no layout).</summary>
    private async Task<string> RenderAsync(string path, object? model, string[] permissions, Action<ViewDataDictionary>? configure = null)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var httpContext = new DefaultHttpContext { RequestServices = services, User = Principal(permissions) };
        services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

        var engine = services.GetRequiredService<IRazorViewEngine>();
        var view = engine.GetView(executingFilePath: null, viewPath: path, isMainPage: true);
        var page = engine.GetPage(executingFilePath: null, pagePath: path).Page
            ?? throw new InvalidOperationException($"Could not load {path}.");
        var actionContext = new ActionContext(httpContext,
            new RouteData { Values = { ["controller"] = "BusinessPartners", ["action"] = "Index" } },
            new ActionDescriptor(), new ModelStateDictionary());
        var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState)
        {
            Model = model
        };
        configure?.Invoke(viewData);
        var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
        await using var writer = new StringWriter();
        var viewContext = new ViewContext(actionContext, view.View!, viewData, tempData, writer, new HtmlHelperOptions())
        {
            ExecutingFilePath = path
        };
        page.ViewContext = viewContext;
        services.GetRequiredService<IRazorPageActivator>().Activate(page, viewContext);
        await page.ExecuteAsync();
        return writer.ToString();
    }

    /// <summary>Answers "L:{key}" for a refusal sentence and the bare key for anything else, like a resource would by name.</summary>
    private sealed class KeyLocalizer : IStringLocalizer<BusinessPartnersIndex>
    {
        public LocalizedString this[string name] => new(name, name.StartsWith("Refusal_", StringComparison.Ordinal) ? $"L:{name}" : name);
        public LocalizedString this[string name, params object[] arguments] => this[name];
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }

    private sealed class NullTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }

    private sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
        private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

        public CultureScope(string name)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _culture;
            CultureInfo.CurrentUICulture = _uiCulture;
        }
    }

    private sealed record Recorded(string Method, string Url, Dictionary<string, string> Headers, string? Body);

    private sealed class RecordingHandler(
        HttpStatusCode status, string body, Func<HttpRequestMessage, HttpResponseMessage>? respond = null) : HttpMessageHandler
    {
        public List<Recorded> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(new Recorded(
                request.Method.Method,
                request.RequestUri!.OriginalString,
                request.Headers.ToDictionary(x => x.Key, x => string.Join(",", x.Value), StringComparer.OrdinalIgnoreCase),
                request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken)));
            return respond is not null
                ? respond(request)
                : new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }
}
