using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers.CRM;
using Diten.Web.Models.CRM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-m — the planned-visit screens show names, never an id or a code. The REAL views are rendered and the REAL
/// scripts run on that HTML in Node (Js/planned-visit-names-smoke.js); what the form would post goes through the REAL
/// controller payload.
/// </summary>
public sealed class VwW4FixMPlannedVisitNamesWebTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string GatewayUrl = "http://gateway.test";
    private const string ReadAll = "crm.planned-visit.read-all";
    private const string PeopleLookup = "platform.meetings.create";
    private const string StoredRep = "eeeeeeee-0000-0000-0000-000000000001";
    private const string OtherRep = "eeeeeeee-0000-0000-0000-000000000002";
    private const string Node = "ffffffff-0000-0000-0000-000000000001";
    private const string Model = "ffffffff-0000-0000-0000-000000000002";
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
    private readonly WebApplicationFactory<Program> _factory;

    public VwW4FixMPlannedVisitNamesWebTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact] // AC-1
    public async Task The_form_picks_the_rep_by_name()
    {
        foreach (var edit in new[] { true, false })
        {
            var html = await FormAsync(edit, ReadAll, PeopleLookup);
            Assert.Contains("id=\"repPicker\"", html);
            foreach (Match field in Regex.Matches(html, "<(?:input|select|textarea)[^>]*name=\"(?:ResourceId|ResourceType)\"[^>]*>"))
            {
                Assert.Contains("type=\"hidden\"", field.Value);
            }

            Assert.DoesNotContain("id=\"resourceType\" class", html);
            Assert.DoesNotContain(StoredRep, VisibleText(html));
        }

        var r = Smoke("rep", await FormAsync(true, ReadAll, PeopleLookup));
        var opened = r.GetProperty("opened");
        Assert.True(opened.GetProperty("picker").GetBoolean());
        Assert.False(opened.GetProperty("nameBox").GetBoolean());
        Assert.Equal(new[] { "Ali Işık" }, Strings(r.GetProperty("shown")));

        // nothing is read until two characters are typed; then only that search is asked
        Assert.Empty(Strings(opened.GetProperty("asked")));
        Assert.Equal("Aramak için en az 2 karakter yazın.", r.GetProperty("short").GetProperty("failure").GetString());
        Assert.Empty(Strings(r.GetProperty("afterShort").GetProperty("asked")));
        Assert.True(r.GetProperty("afterShort").GetProperty("picker").GetBoolean());
        Assert.Equal(new[] { "/CRM/PlannedVisits/api/people?search=ay" }, Strings(r.GetProperty("searched").GetProperty("asked")));
        var line = Assert.Single(r.GetProperty("found").GetProperty("results").EnumerateArray());
        Assert.StartsWith("Ayşe Kaya", line.GetProperty("text").GetString());
        Assert.DoesNotContain("@", line.GetProperty("text").GetString());
    }

    [Fact] // AC-2
    public async Task The_payload_keeps_or_replaces_the_rep()
    {
        var r = Smoke("rep", await FormAsync(true, ReadAll, PeopleLookup));
        AssertSent(r.GetProperty("opened"), StoredRep, "person");
        AssertSent(r.GetProperty("picked"), OtherRep, "user");
        Assert.Equal("Ayşe Kaya", r.GetProperty("picked").GetProperty("name").GetString());
        AssertSent(r.GetProperty("back"), StoredRep, "person"); // the stored rep chosen again is the stored rep
    }

    [Fact] // AC-3
    public async Task Without_read_all_there_is_no_picker_and_no_people()
    {
        var html = await FormAsync(true, PeopleLookup);
        Assert.DoesNotContain("repPicker", html);
        Assert.DoesNotContain("diten-people-search.js", html);
        Assert.Contains("Ali Işık", VisibleText(html));
        var payload = JsonSerializer.SerializeToElement(PlannedVisitsController.ToPayload(
            new PlannedVisitEditViewModel { ResourceId = StoredRep, ResourceType = "person", CanReadAll = false }, false));
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("resourceId").ValueKind);
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("resourceType").ValueKind);

        foreach (var permissions in new[] { new[] { PeopleLookup, "crm.planned-visit.manage" }, [ReadAll], [] })
        {
            var (blocked, denied) = Arrange(permissions);
            Assert.Equal(403, Assert.IsType<ObjectResult>(await denied.People(default)).StatusCode);
            Assert.Empty(blocked.Uris);
        }

        var (gateway, controller) = Arrange(ReadAll, PeopleLookup);
        controller.Request.QueryString = new QueryString("?search=ay");
        await controller.People(default);
        Assert.Equal([$"{GatewayUrl}/api/v1/meetings/lookups/attendees?search=ay"], gateway.Uris);
    }

    [Fact] // AC-4
    public async Task A_failed_people_lookup_keeps_the_rep()
    {
        var r = Smoke("refused", await FormAsync(true, ReadAll, PeopleLookup));
        foreach (var why in new[] { "forbidden", "down", "offline", "html" })
        {
            AssertLocked(r.GetProperty(why), "Ali Işık");
        }

        // "too many searches" is a wait, not an unreadable list: the picker stays and says so
        Assert.True(r.GetProperty("busy").GetProperty("picker").GetBoolean());
        Assert.StartsWith("Kısa sürede", r.GetProperty("busySaid").GetProperty("failure").GetString());
        AssertSent(r.GetProperty("busy"), StoredRep, "person");

        // no lookup permission: the page is drawn with the name only
        var html = await FormAsync(true, ReadAll);
        Assert.DoesNotContain("repPickerField", html);
        AssertLocked(Smoke("plain", html).GetProperty("rep"), "Ali Işık");

        // a rep whose name was never found is not shown by id either
        var unnamed = await FormAsync(true, m => m.ResourceDisplayName = null, ReadAll);
        AssertLocked(Smoke("plain", unnamed).GetProperty("rep"), "Bilinmeyen kişi");
        Assert.DoesNotContain(StoredRep, VisibleText(unnamed));
    }

    [Fact] // AC-5
    public async Task The_territory_is_a_name_and_survives_a_save()
    {
        var create = await FormAsync(false, ReadAll, PeopleLookup);
        Assert.DoesNotContain("TerritoryNodeId", create);
        Assert.DoesNotContain("territoryName", create);

        var r = Smoke("territory", await FormAsync(true, ReadAll, PeopleLookup));
        AssertTerritory(r.GetProperty("read"), "Kadıköy");
        Assert.Equal(new[] { $"/CRM/PlannedVisits/api/territory-nodes?ids={Node}" }, Strings(r.GetProperty("asked")));

        var details = await DetailsAsync();
        Assert.DoesNotContain(Node, VisibleText(details));
        Assert.Equal("Kadıköy", Smoke("territory", details).GetProperty("read").GetProperty("text").GetString());

        var (blocked, denied) = Arrange("crm.planned-visit.read");
        Assert.Equal(403, Assert.IsType<ObjectResult>(await denied.TerritoryNodes(default)).StatusCode);
        Assert.Empty(blocked.Uris);
        var (gateway, controller) = Arrange("crm.territory.read");
        controller.Request.QueryString = new QueryString("?ids=" + Node);
        await controller.TerritoryNodes(default);
        Assert.Equal([$"{GatewayUrl}/api/crm/territory-models/nodes/by-ids?ids={Node}"], gateway.Uris);
    }

    [Fact] // AC-6
    public async Task An_unread_territory_shows_a_dash()
    {
        var form = Smoke("territory", await FormAsync(true, ReadAll, PeopleLookup));
        var details = Smoke("territory", await DetailsAsync());
        foreach (var why in new[] { "forbidden", "offline", "empty", "nameless" })
        {
            AssertTerritory(form.GetProperty(why), "—");
            Assert.Equal("—", details.GetProperty(why).GetProperty("text").GetString());
        }

        // a visit without a territory: a dash, nothing asked, nothing sent
        var none = Smoke("territory", await FormAsync(true, m => m.TerritoryNodeId = null, ReadAll));
        Assert.Equal("—", none.GetProperty("read").GetProperty("text").GetString());
        Assert.Empty(Strings(none.GetProperty("asked")));
    }

    [Fact] // AC-7
    public async Task Codes_are_shown_as_words()
    {
        var form = Smoke("vocab", await FormAsync(false, ReadAll, PeopleLookup));
        Assert.Equal(new[] { "Hesap", "Kişi", "Hesaptaki kişi", "Eczane", "Bilinmiyor" }, Strings(form.GetProperty("targetType")));
        string[] purposes = ["Tıbbi ziyaret", "Ürün bilgilendirme", "Eğitim", "Takip", "Hizmet", "Uyum", "Diğer", "Bilinmiyor"];
        Assert.Equal(purposes, Strings(form.GetProperty("purpose")));
        Assert.Equal(new[] { "Saha ziyareti", "Uzaktan ziyaret", "Telefon", "Dijital tanıtım", "Etkinlik", "Bilinmiyor" }, Strings(form.GetProperty("type")));
        Assert.Equal(new[] { "Taslak", "Planlandı" }, Strings(form.GetProperty("status")));

        var list = Smoke("list", await ListAsync());
        // the form and the list say "unknown" for a code nobody translated, in the cells and in the filters
        Assert.Equal(purposes, Strings(list.GetProperty("purposes")).Skip(1));
        Assert.Equal(new[] { "Hesap", "Kişi", "Hesaptaki kişi", "Eczane", "Bilinmiyor" }, Strings(list.GetProperty("targetTypes")).Skip(1));
        Assert.Equal(new[] { "Taslak", "Planlandı", "Onaylandı", "İptal edildi", "Arşivlendi", "Bilinmiyor" }, Strings(list.GetProperty("statuses")));
        Assert.DoesNotContain("new-", list.GetRawText());
        var cells = list.GetProperty("cells");
        Assert.Equal("Tıbbi ziyaret", cells[0].GetProperty("purpose").GetString());
        Assert.Equal("Bilinmiyor", cells[1].GetProperty("purpose").GetString());
        Assert.Contains($">{Resx("tr")["Consent_allowed"]}<", cells[0].GetProperty("consent").GetString());
        foreach (var column in new[] { "consent", "frequency" }) { Assert.Contains(">Bilinmiyor<", cells[1].GetProperty(column).GetString()); }
        Assert.Contains(">—<", cells[0].GetProperty("frequency").GetString()); // no value is a dash, not "unknown"
        Assert.Contains("Eczane", cells[0].GetProperty("target").GetString());
        Assert.Contains(">Planlandı<", cells[0].GetProperty("status").GetString());

        var known = VisibleText(await DetailsAsync());
        foreach (var word in new[] { "Eczane", "Tıbbi ziyaret", "Saha ziyareti", "Planlandı" }) { Assert.Contains(word, known); }
        Assert.DoesNotContain("medical-visit", known);

        var unknown = VisibleText(await DetailsAsync(d =>
        {
            (d.TargetType, d.VisitPurpose, d.VisitType, d.PlanStatus) = ("new-target", "new-purpose", "new-type", "new-status");
        }));
        // Details says "unknown" in all four places, never the code
        foreach (var code in new[] { "new-target", "new-purpose", "new-type", "new-status" }) { Assert.DoesNotContain(code, unknown); }
        Assert.Equal(4, Regex.Matches(unknown, "Bilinmiyor").Count - Regex.Matches(known, "Bilinmiyor").Count);

        // the lifecycle badge of the edit form reads the same words
        Assert.Contains("Planlandı", VisibleText(await FormAsync(true, ReadAll)));
        var unknownStatus = VisibleText(await FormAsync(true, m => m.PlanStatus = "new-status", ReadAll));
        Assert.DoesNotContain("new-status", unknownStatus);
        Assert.Contains("Bilinmiyor", unknownStatus);
    }

    [Fact] // AC-24 — a representative never sees a campaign: not offered; an older record that has it reads "Other" and keeps it
    public async Task A_campaign_is_no_purpose_to_choose_and_an_older_one_reads_other_and_is_kept()
    {
        string[] offered = ["Tıbbi ziyaret", "Ürün bilgilendirme", "Eğitim", "Takip", "Hizmet", "Uyum", "Diğer", "Bilinmiyor"];
        JsonElement Purpose(string html, string step) => Smoke("purpose", html).GetProperty(step);

        foreach (var html in new[] { await FormAsync(false, ReadAll), await FormAsync(true, m => m.VisitPurpose = "medical-visit", ReadAll) })
        {
            var form = Purpose(html, "opened");
            Assert.Equal(offered, Strings(form.GetProperty("options")));
            Assert.Equal(["medical-visit"], Strings(form.GetProperty("posted")));
        }

        // saved without a touch: the stored code; one "Other" in the list, not two
        var stored = await FormAsync(true, m => m.VisitPurpose = "campaign", ReadAll);
        var opened = Purpose(stored, "opened");
        Assert.Equal(offered.Order(StringComparer.Ordinal), Strings(opened.GetProperty("options")).Order(StringComparer.Ordinal));
        Assert.Equal("Diğer", opened.GetProperty("shown").GetString());
        Assert.Equal(["campaign"], Strings(opened.GetProperty("posted")));
        var changed = Purpose(stored, "changed");
        Assert.Equal("Eğitim", changed.GetProperty("shown").GetString());
        Assert.Equal(["training"], Strings(changed.GetProperty("posted")));

        var list = Smoke("purposeList", await ListAsync(), new
        {
            rows = new[]
            {
                Row("PV-1", StoredRep, null, "account", "campaign", "allowed", null), Row("PV-2", StoredRep, null, "account", "other", "allowed", null),
                Row("PV-3", StoredRep, null, "account", "training", "allowed", null)
            }
        });
        Assert.Equal(new[] { "Diğer", "Diğer", "Eğitim" }, list.GetProperty("cells").EnumerateArray().Select(c => Assert.Single(Strings(c).Distinct())));
        Assert.Equal(new[] { "PV-1", "PV-2" }, Strings(list.GetProperty("byother"))); // the filter finds what the column says
        Assert.Equal(new[] { "PV-3" }, Strings(list.GetProperty("bytraining")));
        Assert.Equal(3, Strings(list.GetProperty("by")).Length);

        var details = VisibleText(await DetailsAsync(d => (d.VisitPurpose, d.Consent!.Purpose) = ("campaign", "campaign")));
        Assert.Equal(2, Regex.Matches(details, "Diğer").Count - Regex.Matches(VisibleText(await DetailsAsync()), "Diğer").Count);

        var word = new Regex("campa|kampany|кампан|حمل|活动推广", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        foreach (var language in Languages)
        {
            var texts = Resx(language);
            Assert.Equal(texts["VisitPurpose_other"], texts["VisitPurpose_campaign"]);
            Assert.DoesNotContain(texts, t => word.IsMatch(t.Value));
        }
    }

    [Fact] // AC-8
    public async Task The_list_shows_and_filters_the_rep_by_name()
    {
        var list = Smoke("list", await ListAsync());
        var cells = list.GetProperty("cells");
        Assert.Equal("Ali Işık", cells[0].GetProperty("rep").GetString());
        Assert.Equal("Ali Işık", cells[0].GetProperty("repSort").GetString());
        Assert.Equal("Bilinmeyen kişi", cells[1].GetProperty("rep").GetString());
        Assert.Equal(new[] { "PV-1" }, Strings(list.GetProperty("byName")));
        Assert.Empty(Strings(list.GetProperty("byId")));
        Assert.Equal(new[] { "PV-2" }, Strings(list.GetProperty("byNoName")));
        Assert.Equal(new[] { "PV-1", "PV-2" }, Strings(list.GetProperty("byNothing")));

        var details = VisibleText(await DetailsAsync());
        Assert.Contains("Ali Işık", details);
        Assert.DoesNotContain(StoredRep, details);
        var unnamed = VisibleText(await DetailsAsync(d => d.Resource.DisplayName = null));
        Assert.Contains("Bilinmeyen kişi", unnamed);
        Assert.DoesNotContain(StoredRep, unnamed);
    }

    /// <summary>The words that are spelled the same in English and in that language.</summary>
    private static readonly Dictionary<string, string[]> SameAsEnglish = new()
    {
        ["fr"] = ["Actions", "VisitCode", "TargetType_contact", "VisitPurpose_service"],
        ["es"] = ["ContentSource_manual", "SelectionMode_manual"]
    };

    [Fact] // AC-9
    public void Every_language_has_its_own_text()
    {
        var english = Resx("en");
        Assert.True(english.Count >= 107);
        foreach (var language in Languages)
        {
            var values = Resx(language);
            Assert.Equal(english.Keys.Order(StringComparer.Ordinal), values.Keys.Order(StringComparer.Ordinal));
            Assert.All(values, v => Assert.False(string.IsNullOrWhiteSpace(v.Value), $"{language}: {v.Key}"));
            if (language == "en") { continue; }
            Assert.Equal(
                SameAsEnglish.GetValueOrDefault(language, []).Order(StringComparer.Ordinal),
                values.Where(v => v.Value == english[v.Key]).Select(v => v.Key).Order(StringComparer.Ordinal));
        }

        var tr = Resx("tr");
        Assert.Equal(("Temsilci", "İçerik yolculuğu", "Planlanan sıra"),
            (tr["ResourceId"], tr["ContentEngagementJourneyId"], tr["SlotSection"]));
    }

    [Fact] // AC-10
    public async Task No_strategy_word_reaches_the_rep()
    {
        var word = new Regex("strat|стратег|策略|战略|戰略|[إا]ستراتيج", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        foreach (var language in Languages)
        {
            Assert.All(Resx(language), v => Assert.False(word.IsMatch(v.Value), $"{language}: {v.Key} = {v.Value}"));
        }

        Assert.Equal("Otomatik", Resx("tr")["ContentSource_strategy"]);
        var details = VisibleText(await DetailsAsync());
        Assert.Contains("Otomatik", details);
        Assert.DoesNotMatch(word, details);
    }

    // ============================================================ the provenance cards, the counter, the status filter

    private static readonly Regex RawCode = new("[a-z]+_[a-z]+|[0-9a-f]{8}-[0-9a-f]{4}", RegexOptions.IgnoreCase);

    [Fact] // AC-11
    public async Task The_provenance_cards_speak_in_sentences_and_never_print_a_code()
    {
        var known = VisibleText(await DetailsAsync(d => Provenance(d, "consent_unknown", "no_matching_consent")));
        foreach (var text in new[]
        {
            "Kişinin onam verip vermediği bilinmiyor.", "Bu ziyaret için onam kaydı yok.", "Yüz yüze ziyaret / Tıbbi ziyaret",
            "Ayda 2 ziyaret", "Çarşamba", "Bu ziyaret için randevu alınması gerekiyor."
        })
        {
            Assert.Contains(text, known);
        }

        Assert.DoesNotMatch(RawCode, known);
        Assert.DoesNotContain("wednesday", known, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Kural-Kampanya", known); // the rule's name can carry its campaign: the rep never sees it

        // codes nobody translated: one general sentence, the code itself nowhere
        var unknown = VisibleText(await DetailsAsync(d =>
        {
            Provenance(d, "brand_new_reason", "another_new_reason");
            d.Consent!.EligibilityStatus = d.Consent.Channel = d.Consent.Purpose = "zz_code";
            d.Frequency!.FrequencyStatus = d.Frequency.PeriodType = "zz_code";
            d.Selection!.SelectionMode = "zz_code";
            d.Availability!.Weekday = "zz_code";
            d.Availability.ReasonCodes = ["zz_code"];
        }));
        Assert.Single(Regex.Matches(unknown, "Onamla ilgili bir not var."));
        Assert.Contains("Uygun saatlerle ilgili bir uyarı var.", unknown);
        Assert.Contains("Belirlenen sürede 2 ziyaret", unknown);
        Assert.DoesNotMatch(RawCode, unknown);
        foreach (var prefix in new[] { "Consent_", "Frequency_", "SelectionMode_" }) { Assert.DoesNotContain(prefix, unknown); }

        // a time outside the available hours is said once, by the warning
        var outside = VisibleText(await DetailsAsync(d =>
        {
            Provenance(d);
            d.Availability!.WithinAvailableWindow = false;
            d.Availability.ReasonCodes = ["outside_preferred_window"];
        }));
        Assert.Contains("Bu bir uyarıdır; ziyareti engellemez.", outside);
        Assert.DoesNotContain("Planlanan saat, uygun saatlerin dışında.", outside);
    }

    [Fact] // AC-12
    public async Task Who_chose_the_visit_is_a_name_or_no_row_at_all()
    {
        // the fixture's caller is StoredRep; the visit's rep is StoredRep too
        Assert.Contains("Seçen kişi", VisibleText(await DetailsAsync(d => Provenance(d))));
        var stranger = VisibleText(await DetailsAsync(d => { Provenance(d); d.Selection!.DecidedBy = OtherRep; }));
        Assert.DoesNotContain("Seçen kişi", stranger);
        Assert.DoesNotContain(OtherRep, stranger);

        PlannedVisitDetailApiModel Visit(string? by, string rep, string? name) =>
            new() { Selection = new() { DecidedBy = by }, Resource = new() { ResourceId = rep, DisplayName = name } };
        var caller = new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", OtherRep), new Claim("name", "Ayşe Kaya")], "fixture"));
        Assert.Equal("Ali Işık", PlannedVisitsController.DecidedByName(Visit(StoredRep.ToUpperInvariant(), StoredRep, "Ali Işık"), caller));
        Assert.Equal("Ayşe Kaya", PlannedVisitsController.DecidedByName(Visit(OtherRep, StoredRep, "Ali Işık"), caller));
        foreach (var visit in new[] { Visit(StoredRep, StoredRep, null), Visit(StoredRep, StoredRep, StoredRep), Visit("system", StoredRep, "Ali Işık"), Visit(null, StoredRep, "Ali Işık"), new PlannedVisitDetailApiModel() })
        {
            Assert.Null(PlannedVisitsController.DecidedByName(visit, caller));
        }
    }

    [Fact] // AC-13 — read from the CRM source: a code added there without a sentence turns this red
    public void Every_reason_the_crm_can_send_has_a_sentence()
    {
        var crm = Path.Combine(WebRoot(), "..", "..", "services", "Diten.CrmService", "src");
        var turkish = Resx("tr");
        foreach (var (file, type, prefix, count) in new[]
        {
            (Path.Combine("Diten.CrmService.Application", "Features", "ConsentPreference", "Evaluation", "ConsentEvaluationContracts.cs"), "ConsentReasonCodes", "ConsentReason_", 23),
            (Path.Combine("Diten.CrmService.Domain", "Entities", "PlannedVisit.cs"), "PlannedVisitAvailabilityReasonCodes", "AvailabilityReason_", 3)
        })
        {
            var source = File.ReadAllText(Path.Combine(crm, file));
            var body = source[source.IndexOf("class " + type, StringComparison.Ordinal)..];
            var codes = Regex.Matches(body[..body.IndexOf("\n}", StringComparison.Ordinal)], "const string \\w+ = \"([^\"]+)\"").Select(m => m.Groups[1].Value).ToList();
            Assert.True(codes.Count >= count, type + ": " + codes.Count);
            Assert.All(codes, c => Assert.True(turkish.ContainsKey(prefix + c), prefix + c));
        }
    }

    [Fact] // AC-14
    public async Task The_required_counter_of_an_opened_visit_counts_the_filled_lists()
    {
        var html = await FormAsync(true, m =>
        {
            (m.TargetId, m.TargetDisplay, m.PlannedDate) = (Guid.NewGuid(), "Örnek", new DateTimeOffset(2026, 12, 30, 0, 0, 0, TimeSpan.Zero));
            (m.VisitPurpose, m.VisitType, m.ContentSource) = ("medical-visit", "field-visit", "strategy");
        });
        var r = Smoke("counter", html);
        Assert.Equal("Zorunlu: 2 / 6", r.GetProperty("opened").GetProperty("first").GetString()); // before the lists are read
        Assert.Equal("Zorunlu: 6 / 6", r.GetProperty("opened").GetProperty("last").GetString());
        Assert.Equal("Zorunlu: 6 / 6", r.GetProperty("unread").GetProperty("last").GetString());
        Assert.Equal(new[] { "strategy" }, Strings(r.GetProperty("contentSource"))); // counting is not a change by the user
    }

    [Fact] // AC-15
    public async Task The_status_filter_says_what_it_filters()
    {
        var r = Smoke("filter", await ListAsync());
        Assert.True(r.GetProperty("styled").GetBoolean());
        Assert.Equal("Durum", r.GetProperty("empty").GetProperty("text").GetString());
        Assert.Equal("", r.GetProperty("empty").GetProperty("count").GetString());
        Assert.Equal("1", r.GetProperty("chosen").GetProperty("count").GetString());
        Assert.True(r.GetProperty("chosen").GetProperty("clear").GetBoolean());
        Assert.Equal("Hedef türü", r.GetProperty("single").GetString());
    }

    // ============================================================ refusals, unknown names, late answers, archived visits

    private static object Refused(int status, params string[] errors) => new { refuse = status, errors };

    [Theory] // AC-16
    [InlineData("confirm")]
    [InlineData("cancel")]
    [InlineData("archive")]
    public async Task A_refused_action_says_a_sentence_never_a_code(string action)
    {
        var refusals = new Dictionary<string, object>
        {
            ["conflict"] = Refused(409, "The plan changed since it was loaded.", "planned_visit_concurrency_conflict"),
            ["consent"] = Refused(409, "Consent is unknown.", "plan_consent_unknown"),
            ["codeFirst"] = Refused(409, "visit_execution_started", "The visit has been started."),
            ["newCode"] = Refused(409, "Something new.", "brand_new_code"),
            ["inherited"] = Refused(400, "toString"),
            ["noList"] = new { refuse = 500, errors = "Server error" },
            ["down"] = 503, ["offline"] = "offline"
        };
        const string general = "error: İşlem sırasında bir hata oluştu.";
        var details = await DetailsAsync(_ => { }, ("CanManage", true), ("CanConfirm", true));
        foreach (var (page, html) in new[] { ("refusedList", await ListAsync()), ("refusedDetails", details) })
        {
            var r = Smoke(page, html, new { refusals, action });
            string Said(string name) => Assert.Single(Strings(r.GetProperty(name)))!;
            Assert.Equal("error: Ziyaret bu arada değişti. Sayfayı yenileyip yeniden deneyin.", Said("conflict"));
            Assert.Equal("error: Kişinin bu ziyaret için onam verip vermediği bilinmiyor; ziyaret onaylanamaz.", Said("consent"));
            Assert.Equal("error: Bu ziyaret başlatılmış; iptal edilemez.", Said("codeFirst"));
            foreach (var name in new[] { "newCode", "inherited", "noList", "down", "offline" }) { Assert.Equal(general, Said(name)); }
            if (page == "refusedList")
            {
                Assert.Equal(general, Said("unreadList"));
                Assert.Equal("error: " + Resx("tr")["ContractUnavailable"], Said("unreadContract"));
            }
        }
    }

    [Fact] // AC-17 — read from the CRM source: a code added to these actions without a sentence turns this red
    public void Every_refusal_of_the_three_actions_has_a_sentence()
    {
        var features = Path.Combine(WebRoot(), "..", "..", "services", "Diten.CrmService", "src", "Diten.CrmService.Application", "Features");
        string Read(params string[] parts) => File.ReadAllText(Path.Combine([features, .. parts]));
        var values = new Dictionary<string, string>();
        foreach (var file in new[] { Read("PlannedVisit", "Contract", "PlannedVisitErrorCodes.cs"), Read("VisitWorkspace", "VisitWorkspaceErrorCodes.cs"), Read("VisitExecution", "VisitExecutionContract.cs") })
        {
            foreach (Match m in Regex.Matches(file, "const string (\\w+) = \"([^\"]+)\"")) { values.TryAdd(m.Groups[1].Value, m.Groups[2].Value); }
        }

        var handlers = string.Join("\n", new[] { "Confirm", "Cancel", "Archive" }.Select(a => Read("PlannedVisit", "Handlers", "CommandHandlers", a + "PlannedVisitHandler.cs")));
        var names = Regex.Matches(handlers, "(?:PlannedVisit|VisitWorkspace)ErrorCodes\\.(\\w+)").Select(m => m.Groups[1].Value)
            .Append("ExecutionStarted").Distinct().Where(n => n != "ReferenceDataUnavailable").ToList(); // that one needs a reason code: these pages send none
        Assert.True(names.Count >= 9, string.Join(", ", names));
        Assert.All(names, n => Assert.True(Resx("tr").ContainsKey("Err_" + values[n]), values[n]));
    }

    [Fact] // AC-18
    public async Task A_target_a_journey_and_a_stage_without_a_name_are_unknown_never_an_id()
    {
        const string target = "abababab-0000-0000-0000-000000000001", other = "abababab-0000-0000-0000-000000000002";
        const string journey = "cdcdcdcd-0000-0000-0000-000000000001", stage = "cdcdcdcd-0000-0000-0000-000000000002";
        var html = await FormAsync(true, m =>
        {
            (m.TargetId, m.TargetDisplay) = (Guid.Parse(target), null);
            (m.ContentEngagementJourneyId, m.ContentEngagementJourneyStageId) = (Guid.Parse(journey), Guid.Parse(stage));
        });
        var r = Smoke("unnamed", html, null, new()
        {
            ["/CRM/PlannedVisits/api/accounts"] = new { items = new[] { new { accountId = other } } },
            ["/CRM/PlannedVisits/api/journeys"] = new { items = new[] { new { journeyId = other } } },
            [$"/CRM/PlannedVisits/api/journeys/{journey}/stages"] = new { items = new[] { new { stageId = other } } }
        });
        Assert.Equal(new[] { "Bilinmeyen hedef", "Bilinmeyen hedef" }, Strings(r.GetProperty("target")).Skip(1));
        Assert.Equal(new[] { "", target, other }, Strings(r.GetProperty("values"))); // the id still travels, as the value
        Assert.Equal(new[] { "Bilinmiyor", "Bilinmiyor" }, Strings(r.GetProperty("journey")).Skip(1));
        Assert.Equal(new[] { "Bilinmiyor", "Bilinmiyor" }, Strings(r.GetProperty("stage")).Skip(1));
        Assert.Equal(Array.Empty<string>(), Strings(r.GetProperty("link")).Skip(1)); // another type: the stored target is gone
    }

    [Fact] // AC-21
    public async Task Another_target_type_empties_the_chosen_target_at_once()
    {
        const string target = "abababab-0000-0000-0000-000000000001";
        var html = await FormAsync(true, m => (m.TargetId, m.TargetDisplay) = (Guid.Parse(target), "Şifa"));
        var r = Smoke("retarget", html, null, new()
        {
            ["/CRM/PlannedVisits/api/accounts"] = new { items = new[] { new { accountId = target, accountName = "Şifa" } } },
            ["/CRM/PlannedVisits/api/contacts"] = new { items = new[] { new { contactId = "c1", displayName = "Örnek Kişi" } } }
        });
        void Step(string name, string chosen, string display, params string[] options)
        {
            var step = r.GetProperty(name);
            Assert.Equal([chosen], Strings(step.GetProperty("target")));
            Assert.Equal([display], Strings(step.GetProperty("name")));
            Assert.Equal(options, Strings(step.GetProperty("options")).Skip(1));
            Assert.Equal([name == "link" ? "targetLinkHint" : "targetHint"], Strings(step.GetProperty("hints"))); // no picker for a link: the hint says so
        }

        Step("opened", target, "Şifa", "Şifa");
        Step("waiting", "", "");               // before the new list has come: the old target cannot be saved with the new type
        Step("contact", "", "", "Örnek Kişi"); // and it is not offered as an extra option
        Step("link", "", "");
        Step("back", "", "", "Şifa");
    }

    [Theory] // AC-22
    [InlineData(409, "{\"errors\":[\"This plan overlaps an active plan (PV-7).\",\"planned_visit_overlap\"]}", "Temsilcinin bu saatte başka bir ziyareti var.")]
    [InlineData(400, "{\"errors\":[\"target_type_mismatch\",\"The target id is a contact, not an account.\"]}", "Hedef, seçilen hedef türüne uymuyor; hedefi yeniden seçin.")]
    [InlineData(400, "{\"errors\":[\"Something new.\",\"brand_new_code\"]}", null)]
    [InlineData(400, "{\"errors\":[\"PLANNED_VISIT_OVERLAP\"]}", null)]
    [InlineData(500, "{\"errors\":[]}", null)]
    [InlineData(500, "{\"title\":\"Server error\"}", null)]
    [InlineData(502, "<html>Bad gateway</html>", null)]
    [InlineData(0, "", null)]
    public async Task A_refused_save_says_one_sentence_on_the_form_never_a_code(int status, string body, string? sentence)
    {
        foreach (var edit in new[] { false, true })
        {
            var (gateway, controller) = Arrange("crm.planned-visit.manage", ReadAll);
            gateway.Answer = () => status == 0 ? throw new HttpRequestException("offline")
                : new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            var model = new PlannedVisitEditViewModel { VisitCode = "PV-1", TargetType = "account", ResourceId = StoredRep, ResourceType = "user", PlanStatus = "draft" };
            var view = Assert.IsType<ViewResult>(edit ? await controller.Edit(Guid.NewGuid(), model, default) : await controller.Create(model, default));

            var html = await RenderAsync("_Form.cshtml", model, [ReadAll], [("FormMode", edit ? "edit" : "create"), .. view.ViewData.Select(x => (x.Key, x.Value))]);
            var said = Regex.Match(html, "<div[^>]*class=\"[^\"]*alert-danger[^\"]*\"[^>]*>([\\s\\S]*?)</div>").Groups[1].Value;
            Assert.Equal(sentence ?? "İşlem sırasında bir hata oluştu.", VisibleText(said).Trim());
        }
    }

    [Fact] // AC-23 — read from the CRM source, like AC-17
    public async Task Every_refusal_of_a_save_has_a_sentence_and_a_form_that_was_not_refused_has_none()
    {
        var features = Path.Combine(WebRoot(), "..", "..", "services", "Diten.CrmService", "src", "Diten.CrmService.Application", "Features", "PlannedVisit");
        string Read(params string[] parts) => File.ReadAllText(Path.Combine([features, .. parts]));
        var values = Regex.Matches(Read("Contract", "PlannedVisitErrorCodes.cs"), "const string (\\w+) = \"([^\"]+)\"").ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        var sources = string.Join("\n", Read("Handlers", "CommandHandlers", "CreatePlannedVisitHandler.cs"), Read("Handlers", "CommandHandlers", "UpdatePlannedVisitHandler.cs"),
            Read("Handlers", "CommandHandlers", "PlannedVisitWriteGuards.cs"), Read("PlannedVisitValidation.cs"), Read("Provenance", "PlannedVisitJourneyProbe.cs"));
        // the unplanned visit's codes (PlannedVisitProductErrorCodes, VisitWorkspaceErrorCodes) are not of this form: it sends neither
        var codes = Regex.Matches(sources, "\\bPlannedVisitErrorCodes\\.(\\w+)").Select(m => values[m.Groups[1].Value]).Distinct().Append("resource_not_caller")
            .Except(["planned_visit_depth_invalid", "planned_visit_depth_unplanned_only"]).ToList(); // nor the depth of an unplanned visit:
        Assert.DoesNotContain("depth", JsonSerializer.Serialize(PlannedVisitsController.ToPayload(new PlannedVisitEditViewModel(), false)), StringComparison.OrdinalIgnoreCase);
        Assert.True(codes.Count >= 20, string.Join(", ", codes));
        Assert.All(codes, c => Assert.True(Resx("tr").ContainsKey("Err_" + c), c));

        var html = await FormAsync(true, ReadAll);
        Assert.DoesNotContain("İşlem sırasında bir hata oluştu.", VisibleText(html[..html.IndexOf("</form>", StringComparison.Ordinal)]));
    }

    [Fact] // AC-19
    public async Task The_late_answer_of_an_older_target_type_is_dropped()
    {
        var r = Smoke("targetRace", await FormAsync(false), null, new()
        {
            ["/CRM/PlannedVisits/api/contacts"] = new { items = new[] { new { contactId = "c1", displayName = "Örnek Kişi" } } }
        });
        Assert.Equal(new[] { "Örnek Kişi" }, Strings(r.GetProperty("chosen")).Skip(1));
        Assert.Equal(new[] { "Örnek Kişi" }, Strings(r.GetProperty("afterLate")).Skip(1));
    }

    [Fact] // AC-20
    public async Task Choosing_the_archived_status_asks_for_the_archived_visits()
    {
        var archivedRows = new[] { new { visitCode = "PV-1", planStatus = "planned" }, new { visitCode = "PV-9", planStatus = "archived" } };
        var r = Smoke("archived", await ListAsync(), new { archivedRows });
        var archived = r.GetProperty("archived");
        Assert.Equal(new[] { "/CRM/PlannedVisits/api/plans?includeArchived=true" }, Strings(archived.GetProperty("asked")));
        Assert.Equal(new[] { "PV-9" }, Strings(archived.GetProperty("rows")));
        Assert.Equal(1, archived.GetProperty("counted").GetInt32()); // one choice by the user, one filter
        Assert.Equal(new[] { "PV-1" }, Strings(r.GetProperty("planned").GetProperty("rows")));
        Assert.Empty(Strings(r.GetProperty("planned").GetProperty("asked")));
        Assert.Equal(2, r.GetProperty("ticked").GetProperty("counted").GetInt32());
    }

    private static void Provenance(PlannedVisitDetailApiModel d, params string[] reasons)
    {
        d.Consent = new() { EligibilityStatus = "unknown", FilterApplied = true, Channel = "visit", Purpose = "medical-visit", ReasonCodes = [.. reasons] };
        d.Frequency = new() { FrequencyStatus = "resolved", SelectedPolicyName = "Kural-Kampanya", RequiredVisitCount = 2, PeriodType = "month" };
        d.Selection = new() { SelectionMode = "manual", DecidedBy = StoredRep };
        d.Availability = new() { Weekday = "wednesday", AvailableStartTime = "09:00", AvailableEndTime = "12:00", WithinAvailableWindow = true, ReasonCodes = ["appointment_required"] };
    }

    // ============================================================ assertions

    /// <summary>What the page would post for the rep, sent through the real payload of a read-all caller.</summary>
    private static void AssertSent(JsonElement rep, string id, string type)
    {
        var payload = JsonSerializer.SerializeToElement(PlannedVisitsController.ToPayload(new PlannedVisitEditViewModel
        {
            CanReadAll = true,
            ResourceId = Assert.Single(Strings(rep.GetProperty("id")))!,
            ResourceType = Assert.Single(Strings(rep.GetProperty("type")))!
        }, true));
        Assert.Equal((id, type), (payload.GetProperty("resourceId").GetString(), payload.GetProperty("resourceType").GetString()));
    }

    private static void AssertLocked(JsonElement rep, string name)
    {
        Assert.False(rep.GetProperty("picker").GetBoolean());
        Assert.True(rep.GetProperty("nameBox").GetBoolean());
        Assert.True(rep.GetProperty("readOnly").GetBoolean());
        Assert.Equal(name, rep.GetProperty("name").GetString());
        AssertSent(rep, StoredRep, "person");
    }

    private static void AssertTerritory(JsonElement place, string text)
    {
        Assert.Equal(text, place.GetProperty("text").GetString());
        Assert.Equal(new[] { Node }, Strings(place.GetProperty("node")));
        Assert.Equal(new[] { Model }, Strings(place.GetProperty("model")));
    }

    private static string?[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString()).ToArray();

    /// <summary>What a reader sees: no script, no markup; the value of a visible input counts, a hidden one does not.</summary>
    private static string VisibleText(string html)
    {
        html = Regex.Replace(html, @"<script\b[\s\S]*?</script>", " ");
        html = Regex.Replace(html, "<input(?![^>]*type=\"hidden\")[^>]*\\svalue=\"([^\"]*)\"[^>]*>", " $1 ");
        return WebUtility.HtmlDecode(Regex.Replace(html, "<[^>]*>", " "));
    }

    // ============================================================ the real pages, in Turkish

    private Task<string> FormAsync(bool edit, params string[] permissions) => FormAsync(edit, _ => { }, permissions);

    private async Task<string> FormAsync(bool edit, Action<PlannedVisitEditViewModel> change, params string[] permissions)
    {
        var model = new PlannedVisitEditViewModel
        {
            VisitCode = "PV-1", TargetType = "account", ResourceId = StoredRep, ResourceType = edit ? "person" : "user", ResourceDisplayName = "Ali Işık",
            PlanStatus = edit ? "planned" : "draft", CanManage = true, CanReadAll = permissions.Contains(ReadAll)
        };
        if (edit)
        {
            (model.PlannedVisitId, model.TerritoryNodeId, model.TerritoryModelId) = (Guid.NewGuid(), Guid.Parse(Node), Guid.Parse(Model));
        }

        change(model);
        return await RenderAsync("_Form.cshtml", model, permissions, ("FormMode", edit ? "edit" : "create"))
            + await RenderAsync("_IndexL10n.cshtml", null, permissions);
    }

    /// <summary>The unchanged page, rendered once: its layout takes seconds without a gateway.</summary>
    private static string? _details;

    private async Task<string> DetailsAsync() => _details ??= await DetailsAsync(_ => { });

    private async Task<string> DetailsAsync(Action<PlannedVisitDetailApiModel> change, params (string Key, object? Value)[] values)
    {
        var model = new PlannedVisitDetailApiModel
        {
            PlannedVisitId = Guid.NewGuid(), VisitCode = "PV-1", TargetType = "pharmacy", TargetId = Guid.NewGuid(), TargetDisplayName = "Şifa",
            PlannedDate = "2026-12-30", Resource = new() { ResourceId = StoredRep, ResourceType = "person", DisplayName = "Ali Işık" },
            VisitPurpose = "medical-visit", VisitType = "field-visit", PlanStatus = "planned", TerritoryNodeId = Guid.Parse(Node),
            Consent = new() { EligibilityStatus = "allowed", FilterApplied = true, Purpose = "medical-visit" },
            Content = new() { JourneyId = Guid.NewGuid(), JourneyDisplayName = "Yolculuk", StageDisplayName = "Bir", ContentSource = "strategy" }
        };
        change(model);
        var html = await RenderAsync("Details.cshtml", model, ["crm.planned-visit.read"], values);
        Assert.Contains("CRM/PlannedVisits/form.js", html); // the script that reads the territory name is on the page
        return html[html.IndexOf("planned-visit-details", StringComparison.Ordinal)..];
    }

    private async Task<string> ListAsync() =>
        await RenderAsync("_Filter.cshtml", null, []) + await RenderAsync("_DataTable.cshtml", null, []) + await RenderAsync("_IndexL10n.cshtml", null, []);

    private async Task<string> RenderAsync(string file, object? model, string[] permissions, params (string Key, object? Value)[] values)
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr");
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var httpContext = new DefaultHttpContext { RequestServices = services, User = Caller(permissions) };
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("tenant.test");
        httpContext.Request.Path = "/CRM/PlannedVisits";
        httpContext.SetEndpoint(new Endpoint(_ => Task.CompletedTask, EndpointMetadataCollection.Empty, "fixture"));
        services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;
        var found = services.GetRequiredService<IRazorViewEngine>().GetView(null, "~/Views/CRM/PlannedVisits/" + file, isMainPage: false);
        Assert.True(found.Success, file);
        var actionContext = new ActionContext(httpContext,
            new RouteData { Values = { ["controller"] = "PlannedVisits", ["action"] = "Index" } }, new ActionDescriptor(), new ModelStateDictionary());
        var metadata = services.GetRequiredService<IModelMetadataProvider>();
        var viewData = model is null
            ? new ViewDataDictionary(metadata, actionContext.ModelState)
            : (ViewDataDictionary)Activator.CreateInstance(typeof(ViewDataDictionary<>).MakeGenericType(model.GetType()), metadata, actionContext.ModelState)!;
        if (model is not null) { viewData.Model = model; }
        foreach (var (key, value) in values) { viewData[key] = value; }
        var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
        await using var writer = new StringWriter();
        await found.View!.RenderAsync(new ViewContext(actionContext, found.View, viewData, tempData, writer, new HtmlHelperOptions()));
        return writer.ToString();
    }

    /// <summary>Runs one scenario of the smoke script on this HTML. Node is required: without it nothing would be measured.</summary>
    private static JsonElement Smoke(string scenario, string html, object? extra = null, Dictionary<string, object>? answers = null)
    {
        var web = WebRoot();
        var utf8 = new UTF8Encoding(false);
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false,
            StandardInputEncoding = utf8, StandardOutputEncoding = utf8, StandardErrorEncoding = utf8
        };
        start.ArgumentList.Add(Path.Combine(Path.GetDirectoryName(web)!, "Diten.Web.Tests", "Js", "planned-visit-names-smoke.js"));
        start.ArgumentList.Add(Path.Combine(web, "wwwroot", "assets", "js"));
        start.ArgumentList.Add(scenario);
        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEndAsync();
        var said = new Dictionary<string, object>(Answers);
        foreach (var (path, answer) in answers ?? []) { said[path] = answer; }
        var input = JsonSerializer.SerializeToNode(extra ?? new { })!.AsObject();
        (input["html"], input["answers"]) = (html, JsonSerializer.SerializeToNode(said));
        process.StandardInput.Write(input.ToJsonString());
        process.StandardInput.Close();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, error.Result);
        return JsonDocument.Parse(output.Result).RootElement.Clone();
    }

    /// <summary>What the proxy answers. <c>stored</c> is not a path: it tells the script which rep the visit was saved with.</summary>
    private static readonly Dictionary<string, object> Answers = new()
    {
        ["stored"] = new { id = StoredRep },
        ["/CRM/PlannedVisits/api/contract"] = new
        {
            isReady = true, features = new { supportsPlannedVisit = true },
            vocabularies = new
            {
                targetTypes = new[] { "account", "contact", "account-contact-link", "pharmacy", "new-target" },
                purposes = new[] { "medical-visit", "product-information", "training", "follow-up", "campaign", "service", "compliance", "other", "new-purpose" },
                visitTypes = new[] { "field-visit", "remote-visit", "phone", "digital-detailing", "event", "new-type" },
                resourceTypes = new[] { "person", "user", "employee" },
                statuses = new[] { "draft", "planned", "confirmed", "cancelled", "archived", "new-status" }
            }
        },
        ["/CRM/PlannedVisits/api/accounts"] = new { items = Array.Empty<object>() },
        ["/CRM/PlannedVisits/api/journeys"] = new { items = Array.Empty<object>() },
        ["/CRM/PlannedVisits/api/people"] = new
        {
            people = new[] { new { userId = OtherRep, displayName = "Ayşe Kaya", positionName = "Saha", organizationUnitName = "TR", email = "a@b.test" } }
        },
        ["/CRM/PlannedVisits/api/territory-nodes"] = new[] { new { id = Node, name = "Kadıköy", modelId = Model, code = "TR-34" } },
        ["/CRM/PlannedVisits/api/plans"] = new
        {
            items = new object[]
            {
                Row("PV-1", StoredRep, "Ali Işık", "pharmacy", "medical-visit", "allowed", null), Row("PV-2", OtherRep, null, "account", "new-purpose", "new-consent", "new-frequency")
            }
        }
    };

    private static object Row(string code, string rep, string? name, string targetType, string purpose, string consentStatus, string? frequencyStatus) => new
    {
        plannedVisitId = Guid.NewGuid(), visitCode = code, targetType, targetDisplayName = "Şifa", plannedDate = "2026-12-30",
        resourceId = rep, resourceType = "user", resourceDisplayName = name, visitPurpose = purpose, planStatus = "planned", version = 1, consentStatus, frequencyStatus
    };

    private static ClaimsPrincipal Caller(string[] permissions) => new(new ClaimsIdentity(
    [
        new Claim("tenantId", "11111111-1111-4111-8111-111111111111"), new Claim("tenant_id", "11111111-1111-4111-8111-111111111111"),
        new Claim("actor_type", "tenant_user"), new Claim("sub", StoredRep), .. permissions.Select(p => new Claim("permission", p))
    ], "fixture"));

    private static (Gateway, PlannedVisitsController) Arrange(params string[] permissions)
    {
        var gateway = new Gateway();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = GatewayUrl }).Build();
        return (gateway, new PlannedVisitsController(new HttpClient(gateway), configuration, NullLogger<PlannedVisitsController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = Caller(permissions) } }
        });
    }

    private static Dictionary<string, string> Resx(string language) =>
        XDocument.Load(Path.Combine(WebRoot(), "Resources", "Views", "CRM", "PlannedVisits", $"PlannedVisitsIndex.{language}.resx")).Root!
            .Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty, StringComparer.Ordinal);

    private static string WebRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "frontend", "Diten.Web");
            if (File.Exists(Path.Combine(candidate, "Diten.Web.csproj"))) { return candidate; }
        }

        throw new DirectoryNotFoundException("frontend/Diten.Web was not found above " + AppContext.BaseDirectory);
    }

    private sealed class Gateway : HttpMessageHandler
    {
        public List<string> Uris { get; } = [];
        public Func<HttpResponseMessage>? Answer { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Uris.Add(request.RequestUri!.ToString());
            if (Answer is { } answer) { return Task.FromResult(answer()); }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"data\":{}}", Encoding.UTF8, "application/json") });
        }
    }
}
