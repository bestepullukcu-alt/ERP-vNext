using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0149-FU02 DL-4 (K-VIS-7; AC-31, AC-33; S-32, S-38): the CRM Accounts and Contacts lists read their own response's
/// <c>data.visibility</c> and show the information banner above the table — <c>unassigned</c> + <c>none</c> →
/// <c>VisibilityNoTerritory</c>, <c>tenant_wide</c> → <c>VisibilityTenantWide</c>, anything else → no banner. The banner
/// text comes only from the page's L10n bridge (<c>_IndexL10n.cshtml</c> → <c>window.L10n</c>); both keys are filled in
/// all seven tenant languages. Every screen is its own test row.
/// </summary>
public sealed class AccountsVisibilityBannerTests
{
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private static readonly string[] BannerKeys = ["VisibilityNoTerritory", "VisibilityTenantWide"];

    // Pack §11.1 — the en and tr texts, verbatim.
    private const string EnNoTerritory =
        "You have no current territory assignment, so no records are shown. Ask your manager to assign you a territory.";
    private const string TrNoTerritory =
        "Güncel bölge atamanız olmadığı için kayıt gösterilmiyor. Yöneticinizden size bölge atamasını isteyin.";
    private const string EnTenantWide =
        "Your company scope could not be determined (you have no primary position, your position has no company, your company is not in master data, or your company group has no valid country), so all records of the tenant are shown. Ask your administrator to complete your position and company data.";
    private const string TrTenantWide =
        "Şirket kapsamınız belirlenemedi (birincil görev yeriniz yok, görev yerinizde şirket yok, şirketiniz ana veride yok ya da şirket grubunuzda geçerli ülke yok); bu yüzden kiracının tüm kayıtları gösteriliyor. Yöneticinizden görev yeri ve şirket bilgilerinizi tamamlamasını isteyin.";

    public static TheoryData<string, string> ScreenLanguages()
    {
        var data = new TheoryData<string, string>();
        foreach (var screen in new[] { "Accounts", "Contacts" })
        {
            foreach (var lang in Languages) data.Add(screen, lang);
        }
        return data;
    }

    // ── S-38 / AC-31: the banner decision ────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void No_territory_banner_only_when_company_scope_none(string screen)
    {
        var result = Probe(screen, """
            const out = {
              unassignedNone: respond({ territoryStatus: 'unassigned', companyScope: 'none', countries: [] }),
              unassignedResolved: respond({ territoryStatus: 'unassigned', companyScope: 'resolved', countries: ['AZ'] }),
              assignedNone: respond({ territoryStatus: 'assigned', companyScope: 'none', countries: [] }),
              assignedResolved: respond({ territoryStatus: 'assigned', companyScope: 'resolved', countries: ['AZ', 'TR'] }),
              keyUnassignedNone: list.bannerKeyFor({ territoryStatus: 'unassigned', companyScope: 'none' }),
              keyUnassignedResolved: list.bannerKeyFor({ territoryStatus: 'unassigned', companyScope: 'resolved' })
            };
            console.log(JSON.stringify(out));
            """);

        AssertShown(result, "unassignedNone", CrmListScriptHarness.NoTerritoryProbe);
        AssertHidden(result, "unassignedResolved");   // the user sees through company countries — no notice even if empty
        AssertHidden(result, "assignedNone");
        AssertHidden(result, "assignedResolved");
        Assert.Equal("VisibilityNoTerritory", result.GetProperty("keyUnassignedNone").GetString());
        Assert.Equal(JsonValueKind.Null, result.GetProperty("keyUnassignedResolved").ValueKind);
    }

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Tenant_wide_banner_when_company_scope_is_tenant_wide(string screen)
    {
        var result = Probe(screen, """
            const out = {
              unassignedTenantWide: respond({ territoryStatus: 'unassigned', companyScope: 'tenant_wide', countries: [] }),
              assignedTenantWide: respond({ territoryStatus: 'assigned', companyScope: 'tenant_wide', countries: [] }),
              key: list.bannerKeyFor({ territoryStatus: 'assigned', companyScope: 'tenant_wide' })
            };
            console.log(JSON.stringify(out));
            """);

        AssertShown(result, "unassignedTenantWide", CrmListScriptHarness.TenantWideProbe);
        AssertShown(result, "assignedTenantWide", CrmListScriptHarness.TenantWideProbe);
        Assert.Equal("VisibilityTenantWide", result.GetProperty("key").GetString());
    }

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Each_response_redecides_and_an_old_server_shows_no_banner(string screen)
    {
        var result = Probe(screen, """
            const out = {
              oldServer: respond(undefined),
              shown: respond({ territoryStatus: 'unassigned', companyScope: 'none', countries: [] }),
              thenResolved: respond({ territoryStatus: 'unassigned', companyScope: 'resolved', countries: ['AZ'] }),
              thenNull: respond(null)
            };
            console.log(JSON.stringify(out));
            """);

        AssertHidden(result, "oldServer");              // no visibility field (old server) → today's behaviour, no banner
        AssertShown(result, "shown", CrmListScriptHarness.NoTerritoryProbe);
        AssertHidden(result, "thenResolved");           // the next draw hides it again
        AssertHidden(result, "thenNull");
    }

    // ── S-32 / AC-31: no hard-coded text ─────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Banner_text_comes_only_from_the_L10n_bridge(string screen)
    {
        // Without the two bridge keys the banner must stay hidden and empty: any literal fallback text in index.js fails here.
        var output = CrmListScriptHarness.Run(screen, """
            const out = {
              noTerritory: respond({ territoryStatus: 'unassigned', companyScope: 'none', countries: [] }),
              tenantWide: respond({ territoryStatus: 'assigned', companyScope: 'tenant_wide', countries: [] })
            };
            console.log(JSON.stringify(out));
            """, withBannerL10n: false);
        using var json = JsonDocument.Parse(output);
        AssertHidden(json.RootElement, "noTerritory");
        AssertHidden(json.RootElement, "tenantWide");

        // And no translated value of either key is written into the script.
        var script = File.ReadAllText(CrmListScriptHarness.ScriptPath(screen));
        foreach (var lang in Languages)
        {
            var values = ResxValues(screen, lang);
            foreach (var key in BannerKeys)
            {
                Assert.DoesNotContain(values[key], script);
            }
        }
    }

    [Theory]
    [MemberData(nameof(ScreenLanguages))]
    public void Banner_keys_are_filled_in_all_seven_languages(string screen, string lang)
    {
        var values = ResxValues(screen, lang);
        var english = ResxValues(screen, "en");
        foreach (var key in BannerKeys)
        {
            Assert.True(values.TryGetValue(key, out var text) && !string.IsNullOrWhiteSpace(text), $"{screen} {lang}: {key} missing or empty");
            if (lang != "en")
            {
                Assert.NotEqual(english[key], text);   // no English placeholder (localization-standard §1)
            }
        }
    }

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void English_and_Turkish_texts_are_the_pack_texts(string screen)
    {
        var en = ResxValues(screen, "en");
        var tr = ResxValues(screen, "tr");
        Assert.Equal(EnNoTerritory, en["VisibilityNoTerritory"]);
        Assert.Equal(EnTenantWide, en["VisibilityTenantWide"]);
        Assert.Equal(TrNoTerritory, tr["VisibilityNoTerritory"]);
        Assert.Equal(TrTenantWide, tr["VisibilityTenantWide"]);
    }

    [Fact]
    public void No_neutral_resx_is_created()
    {
        Assert.False(File.Exists(Path.Combine(CrmListScriptHarness.WebRoot(), "Resources", "Views", "CRM", "Accounts", "AccountIndex.resx")));
        Assert.False(File.Exists(Path.Combine(CrmListScriptHarness.WebRoot(), "Resources", "Views", "CRM", "Contacts", "ContactIndex.resx")));
    }

    // ── AC-33 and the banner slot in the view ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Index_view_keeps_the_tenant_shell_layout_explicitly(string screen)
    {
        var view = File.ReadAllText(Path.Combine(CrmListScriptHarness.WebRoot(), "Views", "CRM", screen, "Index.cshtml"));
        Assert.Contains("Layout = \"_LayoutTenantShell\";", view);
    }

    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Index_view_has_a_hidden_theme_alert_slot_and_the_bridge_carries_both_keys(string screen)
    {
        var bannerId = screen == "Accounts" ? "accountsVisibilityBanner" : "contactsVisibilityBanner";
        var view = File.ReadAllText(Path.Combine(CrmListScriptHarness.WebRoot(), "Views", "CRM", screen, "Index.cshtml"));
        var match = Regex.Match(view, $"<div id=\"{bannerId}\"(?<attrs>[^>]*)>(?<inner>.*?)</div>", RegexOptions.Singleline);
        Assert.True(match.Success, $"{screen}: banner slot #{bannerId} not found");
        var attrs = match.Groups["attrs"].Value;
        Assert.Matches("class=\"[^\"]*\\balert alert-primary\\b[^\"]*\\bd-none\\b", attrs);   // theme alert, hidden at first
        Assert.DoesNotContain("style=", match.Value);
        Assert.Contains("data-visibility-banner-text", match.Groups["inner"].Value);
        var text = Regex.Replace(match.Groups["inner"].Value, "<[^>]*>|@\\*.*?\\*@", string.Empty, RegexOptions.Singleline);
        Assert.True(string.IsNullOrWhiteSpace(text), $"{screen}: literal text in the banner slot: '{text.Trim()}'");
        Assert.True(view.IndexOf(match.Value, StringComparison.Ordinal) < view.IndexOf($"Views/CRM/{screen}/_DataTable.cshtml", StringComparison.Ordinal),
            $"{screen}: the banner must sit above the table");

        var bridge = File.ReadAllText(Path.Combine(CrmListScriptHarness.WebRoot(), "Views", "CRM", screen, "_IndexL10n.cshtml"));
        foreach (var key in BannerKeys)
        {
            Assert.Contains($"{key} = Localizer[\"{key}\"].Value", bridge);
        }
    }

    // ── helpers ──────────────────────────────────────────────────────────────────────────────────────────────────

    private static JsonElement Probe(string screen, string body)
    {
        var output = CrmListScriptHarness.Run(screen, body);
        return JsonDocument.Parse(output).RootElement.Clone();
    }

    private static void AssertShown(JsonElement result, string name, string expectedText)
    {
        var state = result.GetProperty(name);
        Assert.False(state.GetProperty("hidden").GetBoolean(), $"{name}: banner should be visible");
        Assert.Equal(expectedText, state.GetProperty("text").GetString());
    }

    private static void AssertHidden(JsonElement result, string name)
    {
        var state = result.GetProperty(name);
        Assert.True(state.GetProperty("hidden").GetBoolean(), $"{name}: banner should be hidden");
        Assert.Equal(string.Empty, state.GetProperty("text").GetString());
    }

    private static Dictionary<string, string> ResxValues(string screen, string lang)
    {
        var marker = screen == "Accounts" ? "AccountIndex" : "ContactIndex";
        var doc = XDocument.Load(Path.Combine(CrmListScriptHarness.WebRoot(), "Resources", "Views", "CRM", screen, $"{marker}.{lang}.resx"));
        return doc.Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);
    }
}
