using System.Diagnostics;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Diten.Web.Controllers.CRM;
using Diten.Web.Models.CRM;
using Diten.Web.Views.CRM.VisitPresentation;
using Diten.Web.Views.CRM.VisitReport;
using Diten.Web.Views.CRM.VisitWorkspace;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-e — extra products on a visit, Web side, on the REAL controllers, views, resx and scripts:
/// (8) the unplanned-visit body (the account-contact-link target, the products in order with their roles, at most 5; the
/// pharmacy body unchanged) and the shared extra-product rules; (9) the presentation without slides (no navigation,
/// preview, strip or Marks tab; "+ add product" on a running approved / unplanned visit, never on a draft one; the empty
/// capture) and the add → re-read flow; (10) the report's "+ unplanned product presented" under General when there is
/// no product step, under the last product otherwise, searchable, and the "extra product" tag; (11) the two new proxies
/// with ALL the CRM endpoint's keys, the bodiless-204 trap and a refusal passed on by its status code. Node runs the
/// production scripts; without Node the C# assertions stand alone.
/// </summary>
public sealed partial class VwW4FixEWebTests
{
    private const string GatewayUrl = "http://gateway.test";
    private const string Id = "11111111-1111-1111-1111-111111111111";
    private static readonly Guid TenantId = Guid.Parse("97c59330-dbc4-4665-b29c-0c26dbb5cc93");
    private static readonly string[] Cultures = ["", "en", "tr", "fr", "es", "zh", "ar", "ru"];

    // ═══ Acceptance 8 — the unplanned-visit body and the extra-product rules ════════════════════════════════════

    [Fact]
    public void A8_the_unplanned_body_sends_the_link_target_and_the_products_and_the_pharmacy_body_is_unchanged()
    {
        var node = RunNode(Require("VisitWorkspace/workspace-core.js", "C") + """
            const P = [{ productId: 'p1', role: 'promo' }, { productId: 'p2', role: 'non-promo' }, { productId: 'p3', role: 'promo' }];
            const seven = ['a','b','c','d','e','f','g'].map(x => ({ productId: x, role: 'non-promo' }));
            process.stdout.write(JSON.stringify({
              link: C.unplannedBody({ type: 'contact', id: 'c1', linkId: 'l1' }, '2026-10-15', '10:30', 1760522400123, P),
              noLink: C.unplannedBody({ type: 'contact', id: 'c1', linkId: null }, '2026-10-15', null, 1760522400123, []),
              plain: C.unplannedBody('c1', '2026-10-15', null, 1760522400123),
              many: C.unplannedBody({ type: 'contact', id: 'c1' }, '2026-10-15', null, 1760522400123, seven),
              pharmacy: C.unplannedBody({ type: 'pharmacy', id: 'a7', linkId: 'l9' }, '2026-10-15', '09:00', 1760522400123, P),
              pharmacyBefore: C.unplannedBody({ type: 'pharmacy', id: 'a7' }, '2026-10-15', '09:00', 1760522400123),
              max: C.UNPLANNED_MAX_PRODUCTS
            }));
            """);
        if (node is null) { return; }
        var r = JsonDocument.Parse(node).RootElement;
        var link = r.GetProperty("link");
        Assert.Equal("account-contact-link", link.GetProperty("targetType").GetString());
        Assert.Equal("l1", link.GetProperty("targetId").GetString());
        Assert.False(link.TryGetProperty("accountId", out _));                       // the CRM derives the institution
        Assert.True(link.GetProperty("unplanned").GetBoolean());
        Assert.Equal(new[] { "p1:promo", "p2:non-promo", "p3:promo" },             // order and roles as chosen
            link.GetProperty("products").EnumerateArray().Select(p => p.GetProperty("productId").GetString() + ":" + p.GetProperty("role").GetString()));

        var noLink = r.GetProperty("noLink");                                         // no institution → the contact target, as before
        Assert.Equal(("contact", "c1"), (noLink.GetProperty("targetType").GetString(), noLink.GetProperty("targetId").GetString()));
        Assert.False(noLink.TryGetProperty("products", out _));                       // no products → no field
        Assert.Equal(r.GetProperty("plain").GetRawText(), noLink.GetRawText());

        Assert.Equal(5, r.GetProperty("max").GetInt32());
        Assert.Equal(5, r.GetProperty("many").GetProperty("products").GetArrayLength());

        // the pharmacy body is byte-for-byte the W4-FIX-c body: no link, no products
        Assert.Equal(r.GetProperty("pharmacyBefore").GetRawText(), r.GetProperty("pharmacy").GetRawText());
        Assert.Equal("pharmacy", r.GetProperty("pharmacy").GetProperty("targetType").GetString());
    }

    [Fact]
    public void A8_the_extra_product_rules_lock_the_plan_cap_at_five_and_pick_the_institution()
    {
        var node = RunNode(Require("VisitWorkspace/extra-products-core.js", "X") + """
            const add = (chips, n, unplanned) => { let c = chips; for (let i = 0; i < n; i++) { c = X.addChip(c, { productId: 'p' + i, productName: 'P' + i }, unplanned).chips; } return c; };
            const unp = add([], 5, true);
            const content = [{ productId: 'a', productName: 'A', role: 'promo', source: 'play' }, { productId: 'e', productName: 'E', role: 'non-promo', source: 'rep-extra' }];
            const full = X.chipsOf(content, 'full'), append = X.chipsOf(content, 'append');
            process.stdout.write(JSON.stringify({
              unpRoles: unp.map(c => c.role),
              sixth: X.addChip(unp, { productId: 'p9' }, true).refused,
              duplicate: X.addChip(unp, { productId: 'p0' }, true).refused,
              plannedRole: X.addChip(full, { productId: 'z' }, false).chips[2].role,
              fullLocks: full.map(c => c.locked), appendLocks: append.map(c => c.locked),
              removePlan: X.removeChip(full, 'a').length, removeExtraFull: X.removeChip(full, 'e').length, removeExtraAppend: X.removeChip(append, 'e').length,
              roleOnPlan: X.setRole(full, 'a', 'non-promo')[0].role, roleOnExtra: X.setRole(full, 'e', 'promo')[1].role, roleWhileRunning: X.setRole(append, 'e', 'promo')[1].role,
              body: X.productsBody(X.addChip(full, { productId: 'z' }, false).chips),
              unchanged: X.changed(full, X.chipsOf(content, 'full')),
              modes: ['draft', 'planned', 'today', 'in_progress', 'reported', 'report_missing', 'missed', 'cancelled', 'not_done', 'expired']
                .map(w => X.editMode({ plannedVisitId: 'v', workStatus: w })),
              draftPlan: X.editMode({ plannedVisitId: 'v', workStatus: 'planned', planStatus: 'draft' }),
              preview: X.editMode({ plannedVisitId: null, workStatus: 'planned' }),
              none: X.linkChoice([]).mode, onlyEnded: X.linkChoice([{ linkId: 'l0', status: 'ended' }]).mode,
              one: X.linkChoice([{ linkId: 'l1', status: 'active' }, { linkId: 'l0', status: 'inactive' }]),
              two: X.linkChoice([{ linkId: 'l1', status: 'active' }, { linkId: 'l2', status: 'Active' }])
            }));
            """);
        if (node is null) { return; }
        var r = JsonDocument.Parse(node).RootElement;
        string[] S(string k) => r.GetProperty(k).EnumerateArray().Select(x => x.ValueKind == JsonValueKind.Null ? "null" : x.ToString()).ToArray();
        Assert.Equal(new[] { "promo", "non-promo", "non-promo", "non-promo", "non-promo" }, S("unpRoles")); // §0.6 unplanned
        Assert.Equal("max", r.GetProperty("sixth").GetString());
        Assert.Equal("duplicate", r.GetProperty("duplicate").GetString());
        Assert.Equal("non-promo", r.GetProperty("plannedRole").GetString());                                 // §0.6 planned visit
        Assert.Equal(new[] { "True", "False" }, S("fullLocks"));                                              // §0.3 plan locked
        Assert.Equal(new[] { "True", "True" }, S("appendLocks"));                                             // §0.7 in progress: add only
        Assert.Equal((2, 1, 2), (r.GetProperty("removePlan").GetInt32(), r.GetProperty("removeExtraFull").GetInt32(), r.GetProperty("removeExtraAppend").GetInt32()));
        Assert.Equal(("promo", "promo", "non-promo"), (r.GetProperty("roleOnPlan").GetString(), r.GetProperty("roleOnExtra").GetString(), r.GetProperty("roleWhileRunning").GetString()));
        Assert.Equal(new[] { "e", "z" }, r.GetProperty("body").EnumerateArray().Select(p => p.GetProperty("productId").GetString()));  // only extras
        Assert.False(r.GetProperty("unchanged").GetBoolean());
        Assert.Equal(new[] { "null", "full", "full", "append", "null", "null", "null", "null", "null", "null" }, S("modes"));
        Assert.Equal(JsonValueKind.Null, r.GetProperty("draftPlan").ValueKind);
        Assert.Equal(JsonValueKind.Null, r.GetProperty("preview").ValueKind);
        Assert.Equal(("none", "none"), (r.GetProperty("none").GetString(), r.GetProperty("onlyEnded").GetString()));
        Assert.Equal(("auto", "l1"), (r.GetProperty("one").GetProperty("mode").GetString(), r.GetProperty("one").GetProperty("linkId").GetString()));
        Assert.Equal("choose", r.GetProperty("two").GetProperty("mode").GetString());
        Assert.Equal(JsonValueKind.Null, r.GetProperty("two").GetProperty("linkId").ValueKind);              // the rep must pick
    }

    [Fact]
    public void A8_the_workspace_page_wires_the_institution_read_the_picker_and_the_products_into_the_body()
    {
        var js = Script("VisitWorkspace", "visit-workspace.js");
        Assert.Contains("get('/contacts/' + encodeURIComponent(contactId) + '/accounts')", js);
        Assert.Contains("C.unplannedBody(target, todayYmd(), el('vw-unp-time').value || null, Date.now(), products, el('vw-unp-light').checked)", js); // WP-VW-W4-FIX-g — + the short-visit choice
        Assert.Contains("'/planned-visits/' + encodeURIComponent(id) + '/extra-products'", js);
        Assert.Contains("L.NoInstitution", js);                                                  // never a bare "—" for no institution
        Assert.DoesNotContain("F.bidi(v.accountDisplayName || '—')", js);
        var view = View("VisitWorkspace");
        Assert.Contains("id=\"vw-unp-account\"", view);
        Assert.Contains("id=\"vw-unp-products\"", view);
        Assert.Contains("id=\"vw-detail-edit-products\"", view);
        Assert.Contains("id=\"vw-xp-modal\"", view);
        var page = view.IndexOf("~/assets/js/CRM/VisitWorkspace/visit-workspace.js", StringComparison.Ordinal);
        Assert.InRange(view.IndexOf("~/assets/js/CRM/VisitWorkspace/extra-products-core.js", StringComparison.Ordinal), 0, page);  // the rules first
        Assert.InRange(view.IndexOf("~/assets/js/CRM/VisitWorkspace/extra-products.js", StringComparison.Ordinal), 0, page);       // then the picker
    }

    // ═══ Acceptance 9 — the presentation: empty state, "+ add product", the empty capture ══════════════════════

    [Fact]
    public void A9_without_slides_the_remote_draws_no_navigation_preview_strip_or_marks_and_offers_add_product()
    {
        if (PresentationSmoke("empty") is not { } r) { return; }
        var rep = r.GetProperty("rep").GetString()!;
        Assert.DoesNotContain("vp-nav", rep);
        Assert.DoesNotContain("data-act=\"prev\"", rep);
        Assert.DoesNotContain("data-act=\"next\"", rep);
        Assert.DoesNotContain("data-act=\"skip\"", rep);
        Assert.DoesNotContain("vp-mini", rep);                                   // the preview
        Assert.DoesNotContain("vp-strip", rep);                                  // the product time strip
        Assert.DoesNotContain("data-tab=\"marks\"", rep);                        // the Marks tab
        Assert.Contains("data-act=\"add-product\"", rep);                        // unplanned + in progress
        Assert.Contains("data-tab=\"notes\"", rep);
        Assert.Contains("data-tab=\"note\"", rep);
        Assert.Contains("data-act=\"finish\"", rep);
        Assert.Contains("Bu ziyarette sunulacak onaylı içerik yok.", rep);       // the empty text stays
        var capture = r.GetProperty("captureBody");
        Assert.Equal(0, capture.GetProperty("productTimings").GetArrayLength());
        Assert.Equal(0, capture.GetProperty("slideTimings").GetArrayLength());
        Assert.Equal(0, capture.GetProperty("marks").GetArrayLength());
    }

    [Fact]
    public void A9_a_draft_visit_has_no_add_product()
    {
        if (PresentationSmoke("emptyDraft") is not { } r) { return; }
        var rep = r.GetProperty("rep").GetString()!;
        Assert.DoesNotContain("data-act=\"add-product\"", rep);
        Assert.DoesNotContain("vp-nav", rep);

        var node = RunNode(Require("VisitPresentation/presentation-core.js", "C") + """
            const run = { status: 'started' };
            process.stdout.write(JSON.stringify([
              C.canAddProduct({ planStatus: 'confirmed', isDraft: false }, run),
              C.canAddProduct({ planStatus: 'planned', source: 'unplanned' }, run),
              C.canAddProduct({ planStatus: 'draft' }, run),
              C.canAddProduct({ isDraft: true }, run),
              C.canAddProduct({ planStatus: 'confirmed', isCancelled: true }, run),
              C.canAddProduct({ planStatus: 'confirmed' }, { status: 'finished' }),
              C.canAddProduct(null, run)
            ]));
            """);
        if (node is null) { return; }
        Assert.Equal("[true,true,false,false,false,false,false]", node);
    }

    [Fact]
    public void A9_add_product_appends_rereads_keeps_the_timers_marks_and_notes_and_moves_to_the_new_product()
    {
        if (PresentationSmoke("add") is not { } r) { return; }
        var rep = r.GetProperty("rep").GetString()!;
        Assert.Contains("vp-nav", rep);                                           // with slides: unchanged
        Assert.Contains("data-act=\"add-product\"", rep);
        Assert.True(r.GetProperty("addOpen").GetBoolean());
        var chips = r.GetProperty("pickerChips").EnumerateArray().ToArray();
        Assert.True(Assert.Single(chips).GetProperty("locked").GetBoolean());      // the plan product is locked
        Assert.Equal("/CRM/VisitWorkspace/api/planned-visits/pv1/extra-products", r.GetProperty("putUrl").GetString());
        var sent = Assert.Single(r.GetProperty("putBody").GetProperty("products").EnumerateArray().ToArray());
        Assert.Equal(("bbbbbbbb-0000-0000-0000-00000000000b", "non-promo"), (sent.GetProperty("productId").GetString(), sent.GetProperty("role").GetString()));
        Assert.True(r.GetProperty("addClosed").GetBoolean());
        Assert.Equal(2, r.GetProperty("rereads").GetInt32());                      // the presentation is read again
        Assert.Equal("2 / 2", r.GetProperty("slideNo").GetString());               // the rep is on the new product
        Assert.Contains("Almiba", r.GetProperty("slideAfter").GetString());
        Assert.Contains("vp-extra-tag", r.GetProperty("repAfter").GetString());   // the tag in the REP panel
        Assert.DoesNotContain("ekstra", r.GetProperty("slideAfter").GetString()); // never on the doctor's screen
        Assert.Equal(r.GetProperty("totalBefore").GetString(), r.GetProperty("totalAfter").GetString()); // the timers stay

        var capture = r.GetProperty("captureBody");
        var timings = capture.GetProperty("productTimings").EnumerateArray().ToDictionary(t => t.GetProperty("productId").GetString()!, t => t.GetProperty("seconds").GetInt32());
        Assert.Equal(42, timings["aaaaaaaa-0000-0000-0000-00000000000a"]);
        Assert.True(timings.ContainsKey("bbbbbbbb-0000-0000-0000-00000000000b"));
        Assert.Equal("aaaaaaaa-0000-0000-0000-00000000000a", Assert.Single(capture.GetProperty("marks").EnumerateArray().ToArray()).GetProperty("productId").GetString());
        Assert.Equal("Ziyaret notu", capture.GetProperty("note").GetString());
        Assert.Equal("kendi notum", Assert.Single(capture.GetProperty("personalNotes").EnumerateArray().ToArray()).GetProperty("text").GetString());
    }

    // ═══ Acceptance 10 — the report: the control's place, the search, the extra tag ════════════════════════════

    [Fact]
    public void A10_without_a_product_step_the_searchable_control_is_under_general_and_moves_under_the_added_product()
    {
        if (ReportSmoke("noproducts") is not { } r) { return; }
        Assert.Contains("id=\"vr-add-search\"", r.GetProperty("general").GetString());
        Assert.Equal("/api/products?search=tutu&pageSize=20&pageNumber=1", Assert.Single(r.GetProperty("searchCalls").EnumerateArray().ToArray()).GetString());
        Assert.Contains("data-act=\"add-product\"", r.GetProperty("results").GetString());
        Assert.Contains("Tutukon", r.GetProperty("results").GetString());
        Assert.Contains("Tutukon", r.GetProperty("afterAdd").GetString());                  // the new step opened
        Assert.Contains("id=\"vr-add-search\"", r.GetProperty("afterAdd").GetString());     // now under the last product
        Assert.DoesNotContain("vr-add-search", r.GetProperty("generalAfter").GetString());  // and no longer under General
    }

    [Fact]
    public void A10_with_a_product_step_the_control_is_only_under_the_last_product()
    {
        if (ReportSmoke("doctor") is not { } r) { return; }
        Assert.DoesNotContain("vr-add-search", r.GetProperty("general").GetString());
        Assert.Contains("id=\"vr-add-search\"", r.GetProperty("productA").GetString());

        var node = RunNode(Require("VisitReport/report-core.js", "C") + """
            const one = [{ productId: 'a' }], two = [{ productId: 'a' }, { productId: 'b' }];
            process.stdout.write(JSON.stringify([
              C.addProductAt({ key: 'general' }, []), C.addProductAt({ key: 'safety' }, []),
              C.addProductAt({ key: 'general' }, one), C.addProductAt({ productId: 'a' }, one),
              C.addProductAt({ productId: 'a' }, two), C.addProductAt({ productId: 'b' }, two),
              C.sectionTag({ extra: true, unplanned: true }), C.sectionTag({ unplanned: true }), C.sectionTag({})
            ]));
            """);
        if (node is null) { return; }
        Assert.Equal("[true,false,false,true,false,true,\"extra\",\"unplanned\",null]", node);
    }

    [Fact]
    public void A10_an_extra_section_carries_the_extra_product_tag()
    {
        if (ReportSmoke("extra") is not { } r) { return; }
        var product = r.GetProperty("product").GetString()!;
        Assert.Contains("vr-extra", product);
        Assert.Contains("ekstra ürün", product);
        Assert.DoesNotContain("<select class=\"form-select vr-w-auto\" id=\"vr-add-product\"", product); // the 100-row select is gone
    }

    [Fact]
    public async Task A10_the_report_product_proxy_hands_the_search_to_the_mdm_selector()
    {
        var gateway = new Gateway(HttpStatusCode.OK, "{\"data\":{\"items\":[]}}");
        var controller = new VisitReportController(new HttpClient(gateway), Config(), NullLogger<VisitReportController>.Instance);
        controller.ControllerContext = Context([VisitReportController.ProductRead]);
        controller.ControllerContext.HttpContext.Request.QueryString = new QueryString("?search=tutu&pageSize=20&pageNumber=1");
        await controller.Products(CancellationToken.None);
        Assert.Equal(GatewayUrl + "/api/global-products/selector?search=tutu&pageSize=20&pageNumber=1", Assert.Single(gateway.Requests).Uri);
    }

    // ═══ Acceptance 11 — the two new proxies: ALL the CRM keys, the 204 trap, a refusal by its status ═════════

    public static TheoryData<string, string, string, string[]> NewProxies => new()
    {
        { "ContactAccounts", "GET", "/api/crm/contacts/" + Id + "/accounts", new[] { "crm.account-contact.read" } },
        { "ExtraProducts", "PUT", "/api/crm/planned-visits/" + Id + "/extra-products", new[] { "crm.planned-visit.manage" } }
    };

    [Theory]
    [MemberData(nameof(NewProxies))]
    public async Task A11_each_new_proxy_reaches_its_crm_path_only_with_all_its_keys(string action, string verb, string path, string[] keys)
    {
        var (gateway, controller) = Workspace(keys);
        Assert.Equal(200, Status(await Invoke(controller, action)));
        var sent = Assert.Single(gateway.Requests);
        Assert.Equal((verb, GatewayUrl + path, TenantId.ToString()), (sent.Method, sent.Uri, sent.Tenant));
        if (verb == "PUT") { Assert.Contains("\"products\"", sent.Body); }                         // the body goes through

        // every OTHER workspace key, without this one → 403, nothing reaches the gateway
        var others = new[] { "crm.visit-report.read", "crm.visit-plan.read", "crm.visit-report.record", "crm.visit-plan.apply",
            "crm.planned-visit.manage", "crm.contact.read", "crm.account.read", "crm.account-contact.read" };
        foreach (var missing in keys)
        {
            var (shortGateway, shortController) = Workspace(others.Where(k => k != missing).ToArray());
            Assert.Equal(403, Status(await Invoke(shortController, action)));
            Assert.Empty(shortGateway.Requests);
        }
    }

    [Theory]
    [MemberData(nameof(NewProxies))]
    public async Task A11_a_bodiless_204_stays_bodiless_and_a_crm_refusal_keeps_its_status(string action, string verb, string path, string[] keys)
    {
        _ = (verb, path);
        var (_, c204) = Workspace(keys, new Gateway(HttpStatusCode.NoContent, null));
        Assert.Equal(204, Assert.IsType<StatusCodeResult>(await Invoke(c204, action)).StatusCode);   // never a 500 / a made-up body

        // #547 may change the CRM's 403 body: the page reads the STATUS, so any body shape stays a 403
        foreach (var body in new[] { "{\"message\":\"Permission denied.\"}", "{\"errors\":[\"forbidden\"],\"data\":null}", "" })
        {
            var (_, c403) = Workspace(keys, new Gateway(HttpStatusCode.Forbidden, body));
            Assert.Equal(403, Status(await Invoke(c403, action)));
        }
        var (_, c409) = Workspace(keys, new Gateway(HttpStatusCode.Conflict, "{\"errors\":[\"planned_visit_extra_products_locked_in_progress\"]}"));
        var refused = Assert.IsType<ContentResult>(await Invoke(c409, action));
        Assert.Equal(409, refused.StatusCode);
        Assert.Contains("planned_visit_extra_products_locked_in_progress", refused.Content);
    }

    [Fact]
    public void A11_the_pages_open_the_new_controls_only_with_their_keys()
    {
        var all = new[] { "crm.visit-report.read", "crm.visit-plan.read", "crm.planned-visit.manage", "crm.account-contact.read" };
        var (_, full) = Workspace(all);
        var m = Assert.IsType<VisitWorkspaceIndexViewModel>(Assert.IsType<ViewResult>(full.Index()).Model);
        Assert.True(m.CanReadContactAccounts);
        Assert.True(m.CanEditProducts);
        var (_, noLink) = Workspace(all.Where(k => k != "crm.account-contact.read").ToArray());
        Assert.False(Assert.IsType<VisitWorkspaceIndexViewModel>(Assert.IsType<ViewResult>(noLink.Index()).Model).CanReadContactAccounts);
        var (_, noManage) = Workspace(all.Where(k => k != "crm.planned-visit.manage").ToArray());
        Assert.False(Assert.IsType<VisitWorkspaceIndexViewModel>(Assert.IsType<ViewResult>(noManage.Index()).Model).CanEditProducts);

        VisitPresentationIndexViewModel Presentation(params string[] keys)
        {
            var c = new VisitPresentationController(new HttpClient(new Gateway(HttpStatusCode.OK, "{}")), Config(), NullLogger<VisitPresentationController>.Instance)
            {
                ControllerContext = Context(keys)
            };
            return Assert.IsType<VisitPresentationIndexViewModel>(Assert.IsType<ViewResult>(c.Index(Guid.Parse(Id), null)).Model);
        }
        Assert.True(Presentation("crm.visit-report.read", "crm.visit-execution.read", "crm.planned-visit.manage", "crm.visit-plan.read").CanAddProducts);
        Assert.False(Presentation("crm.visit-report.read", "crm.visit-execution.read", "crm.visit-plan.read").CanAddProducts);
        Assert.False(Presentation("crm.visit-report.read", "crm.visit-execution.read", "crm.planned-visit.manage").CanAddProducts);

        var view = View("VisitPresentation");
        Assert.Contains("data-can-add-products=", view);
        Assert.Contains("data-extra-products-url=\"/CRM/VisitWorkspace/api/planned-visits\"", view);
        Assert.Contains("id=\"vp-add\"", view);
    }

    // ═══ the texts: 7 languages (+ the neutral file), never the key, Turkish with its letters ══════════════════

    public static TheoryData<string, string, string> NewTexts()
    {
        var data = new TheoryData<string, string, string>();
        void Add(string folder, string file, IEnumerable<string> keys) { foreach (var k in keys) { data.Add(folder, file, k); } }
        string[] xp = ["XpSearch", "XpNone", "XpExtra", "XpRole", "XpRemove", "XpLocked", "XpLockedExtra", "XpMax", "XpDuplicate", "XpNoMatches", "XpSearchFailed", "XpNoContent", "XpSeveralJourneys"];
        string[] err = ["Err_planned_visit_extra_products_draft", "Err_planned_visit_extra_products_closed", "Err_planned_visit_extra_products_locked_in_progress",
            "Err_planned_visit_extra_products_in_plan", "Err_planned_visit_extra_products_too_many", "Err_planned_visit_extra_products_duplicate", "Err_planned_visit_concurrency_conflict"];
        Add("VisitWorkspace", "VisitWorkspaceIndex", xp.Concat(err).Concat(["NoInstitution", "UnpAccountPick", "UnpAccountNone", "XpHintFull", "XpHintAppend", "XpSaved",
            "Err_planned_visit_products_too_many", "UnpAccountLabel", "UnpProductsLabel", "EditProducts", "XpEditTitle"]));
        Add("VisitPresentation", "VisitPresentationIndex", xp.Concat(err).Concat(["AddProduct", "AddProductTitle", "AddProductHint", "AddProductSave", "ProductsAdded"]));
        Add("VisitReport", "VisitReportIndex", ["ExtraTag", "AddUnplannedSearch", "AddUnplannedNoMatch"]);
        return data;
    }

    [Theory]
    [MemberData(nameof(NewTexts))]
    public void L10n_every_new_text_is_listed_and_present_in_every_language(string folder, string file, string key)
    {
        var listed = folder switch
        {
            "VisitWorkspace" => VisitWorkspaceIndex.ScriptKeys.Concat(VisitWorkspaceIndex.ViewKeys),
            "VisitPresentation" => VisitPresentationIndex.ScriptKeys.Concat(VisitPresentationIndex.ViewKeys),
            _ => VisitReportIndex.ScriptKeys.Concat(VisitReportIndex.ViewKeys)
        };
        Assert.Contains(key, listed);
        foreach (var culture in Cultures)
        {
            Assert.True(Resx(folder, file, culture).TryGetValue(key, out var value), file + "." + culture + " lacks " + key);
            Assert.False(string.IsNullOrWhiteSpace(value), file + "." + culture + ":" + key);
            Assert.NotEqual(key, value);
        }
        Assert.NotEqual(Resx(folder, file, "en")[key], Resx(folder, file, "tr")[key]);
        Assert.Equal(Resx(folder, file, "")[key], Resx(folder, file, "en")[key]);
    }

    [Fact]
    public void L10n_turkish_keeps_its_letters()
    {
        Assert.Equal("Kurum bilgisi yok", Resx("VisitWorkspace", "VisitWorkspaceIndex", "tr")["NoInstitution"]);
        Assert.Equal("Ürünler (isteğe bağlı)", Resx("VisitWorkspace", "VisitWorkspaceIndex", "tr")["UnpProductsLabel"]);
        Assert.Equal("Ürünleri düzenle", Resx("VisitWorkspace", "VisitWorkspaceIndex", "tr")["EditProducts"]);
        Assert.Equal("Ürün ekle", Resx("VisitPresentation", "VisitPresentationIndex", "tr")["AddProduct"]);
        Assert.Equal("ekstra ürün", Resx("VisitReport", "VisitReportIndex", "tr")["ExtraTag"]);
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────

    private static Task<IActionResult> Invoke(VisitWorkspaceController c, string action) => action switch
    {
        "ContactAccounts" => c.ContactAccounts(Guid.Parse(Id), CancellationToken.None),
        "ExtraProducts" => c.ExtraProducts(Guid.Parse(Id), CancellationToken.None),
        _ => throw new ArgumentOutOfRangeException(nameof(action))
    };

    private static int? Status(IActionResult result) => result switch
    {
        ContentResult c => c.StatusCode,
        ObjectResult o => o.StatusCode ?? 200,
        StatusCodeResult s => s.StatusCode,
        _ => null
    };

    private static (Gateway Gateway, VisitWorkspaceController Controller) Workspace(string[] permissions, Gateway? gateway = null)
    {
        gateway ??= new Gateway(HttpStatusCode.OK, "{\"data\":{}}");
        var controller = new VisitWorkspaceController(new HttpClient(gateway), Config(), NullLogger<VisitWorkspaceController>.Instance)
        {
            ControllerContext = Context(permissions)
        };
        return (gateway, controller);
    }

    private static IConfiguration Config() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = GatewayUrl }).Build();

    private static ControllerContext Context(string[] permissions)
    {
        var claims = new List<Claim> { new("tenantId", TenantId.ToString()) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        http.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"products\":[{\"productId\":\"" + Id + "\",\"role\":\"non-promo\"}]}"));
        return new ControllerContext { HttpContext = http };
    }

    private static JsonElement? PresentationSmoke(string scenario) => Smoke("vw-w4-fix-e-presentation-smoke.js", scenario, null);

    private static JsonElement? ReportSmoke(string scenario) => Smoke("visit-report-smoke.js", scenario, "tr");

    private static JsonElement? Smoke(string file, string scenario, string? lang)
    {
        var smoke = Path.Combine(Path.GetDirectoryName(WebRoot())!, "Diten.Web.Tests", "Js", file).Replace("\\", "/");
        var crm = Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM").Replace("\\", "/");
        var node = RunNode("process.argv[2] = '" + crm + "'; process.argv[3] = '" + scenario + "'; " + (lang is null ? "" : "process.argv[4] = '" + lang + "'; ")
            + "require('" + smoke + "');");
        if (node is null) { return null; }
        var root = JsonDocument.Parse(node).RootElement.Clone();
        Assert.False(root.TryGetProperty("crash", out var crash), crash.ToString());
        return root;
    }

    private static string Require(string relative, string name)
        => "const " + name + " = require('" + Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", relative).Replace("\\", "/") + "');\n";

    /// <summary>Runs <paramref name="code"/> in Node; null when Node is not on the machine (the C# assertions stand alone).</summary>
    private static string? RunNode(string code)
    {
        var temp = Path.Combine(Path.GetTempPath(), "vwfe-" + Guid.NewGuid().ToString("N") + ".js");
        File.WriteAllText(temp, code, new UTF8Encoding(false));
        try
        {
            using var process = Process.Start(new ProcessStartInfo("node", "\"" + temp + "\"")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
            });
            if (process is null) return null;
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000);
            Assert.True(process.ExitCode == 0, error);
            return output;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null;
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private static string Script(string folder, string file)
        => File.ReadAllText(Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", folder, file)).Replace("\r\n", "\n");

    private static string View(string folder)
        => File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", folder, "Index.cshtml")).Replace("\r\n", "\n");

    private static Dictionary<string, string> Resx(string folder, string file, string culture)
        => XDocument.Load(Path.Combine(WebRoot(), "Resources", "Views", "CRM", folder, file + (culture.Length == 0 ? "" : "." + culture) + ".resx")).Root!
            .Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }

    private sealed class Gateway(HttpStatusCode status, string? body) : HttpMessageHandler
    {
        public List<(string Method, string Uri, string? Tenant, string? Body)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add((request.Method.Method, request.RequestUri!.ToString(),
                request.Headers.TryGetValues("X-Tenant-Id", out var t) ? t.Single() : null,
                request.Content is null ? null : await request.Content.ReadAsStringAsync(ct)));
            var response = new HttpResponseMessage(status);
            if (body is not null) { response.Content = new StringContent(body, Encoding.UTF8, "application/json"); }
            return response;
        }
    }
}
