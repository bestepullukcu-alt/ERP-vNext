using System.Text.RegularExpressions;
using Diten.Web.Controllers;
using Diten.Web.Tests.Traceability;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Diten.Web.Tests.Recall;

/// <summary>
/// MOD-0177 FIX-UI-01 (Beste 2026-11-23, live finding on RC-2026-0004) — Vaka Detayı to the product's standard, measured on the rendered page
/// and on the shipped script (the behaviour — reads, commands, buttons by key — is RecallCaseDetailWebTests' and the Node tests'):
/// <list type="bullet">
/// <item>the tabs are the Work Center detail strip (WorkCenterNext; the strip of MOD-0049-FU01 FIX-03): <c>wcn-detail-tabcard</c> →
/// <c>nav-pills … wcn-tabs wcn-detail-tabstrip</c> → six <c>wc-tab-compact</c> pills, in the pack's order, no <c>nav-tabs</c>;</item>
/// <item>every tab table is the Golden Reference Compact list: the shared <c>_ListShell</c> (placeholder, <c>card-datatable</c>,
/// <c>data-dt-standard="v2"</c>, client mode) driven by <c>DitenDataTable.createList</c> — no hand-written table, no tbody written by the page;</item>
/// <item>the timeline is the Work Center "Activity" list (<c>ul.wcn-audit</c>), not the old <c>ul.timeline</c>, with no comment box;</item>
/// <item>the one new word (the tab strip's name for a screen reader) is in the 7 tenant languages.</item>
/// </list>
/// </summary>
public sealed class RecallCaseFixUi01WebTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string View = "/Views/Recall/CaseDetails.cshtml";
    private const string CaseId = "0b6c2f1e-3d4a-4c5b-9e8f-7a6b5c4d3e2f";
    private static readonly string Web = TraceViewRenderer.WebRoot;
    private static readonly string[] Tables = ["rc-scope-table", "rc-stock-table", "rc-cust-table", "rc-ret-links", "rc-ret-candidates", "rc-eff-table"];
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private static string Code(string source) => Regex.Replace(Regex.Replace(source, @"/\*[\s\S]*?\*/", string.Empty), @"(?m)^\s*//.*$", string.Empty);

    private Task<string> Page() => TraceViewRenderer.RenderAsync(factory, View, CaseId, RecallKeys.CasesRead);

    [Fact]
    public async Task The_tabs_are_the_work_center_detail_strip_in_the_packs_order()
    {
        var html = await Page();
        var strip = Regex.Match(html, @"<div class=""card wcn-detail-tabcard"">[\s\S]*?</ul>").Value;
        Assert.Contains(@"class=""nav nav-pills gap-2 flex-wrap mb-0 wcn-tabs wcn-detail-tabstrip"" role=""tablist"" id=""rc-case-tabs"" aria-label=""Case sections""", strip, StringComparison.Ordinal);
        var tabs = Regex.Matches(strip, @"<button type=""button"" class=""nav-link text-none border shadow-none wc-tab-compact d-inline-flex align-items-center[^""]*"" role=""tab""[\s\S]*?data-rc-tab=""(?<tab>\w+)""")
            .Select(m => m.Groups["tab"].Value).ToArray();
        Assert.Equal(["scope", "stock", "customers", "returns", "effectiveness", "timeline"], tabs);
        Assert.Equal(6, Regex.Matches(strip, @"data-bs-toggle=""pill""").Count);
        Assert.Equal(6, Regex.Matches(strip, @"<i class=""bx bx-[\w-]+ wc-tab-icon me-md-1"" aria-hidden=""true""></i>").Count);
        Assert.Contains(@"<span class=""wcn-audit-count ms-1 d-none"" id=""rc-timeline-count""></span>", strip, StringComparison.Ordinal);
        Assert.DoesNotContain("nav-tabs", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Every_tab_table_is_the_shared_list_shell_in_client_mode()
    {
        var html = await Page();
        foreach (var id in Tables)
        {
            Assert.Matches(new Regex($@"<table id=""{id}"" data-dt-standard=""v2"" data-dt-data-mode=""client"" class=""datatables-{id} table border-top"">\s*<thead>\s*<tr>\s*<th></th>"), html);
        }
        Assert.Equal(Tables.Length, Regex.Matches(html, @"<div id=""skeleton-loader"" class=""dt-skeleton p-4"" data-table-skeleton").Count);
        Assert.Equal(Tables.Length, Regex.Matches(html, @"<div class=""card-datatable table-responsive"">").Count);
        Assert.DoesNotMatch(new Regex(@"<table(?![^>]*data-dt-standard=""v2"")[^>]*>"), html);   // no hand-written table left on the page
        Assert.DoesNotContain("<tbody", Regex.Match(html, @"id=""rc-case""[\s\S]*$").Value, StringComparison.Ordinal);
        // the lists' shared words (search hint, column chooser) in the reader's language, as on Vakalar (WP-MVP1-FIX-LIVE3)
        Assert.Matches(new Regex(@"<script id=""mvp1-list-l10n"" type=""application/json"">\s*\{[^<]*""Search"":""[^""]+"""), html);
    }

    [Fact]
    public void The_script_hands_the_rows_to_the_list_factory_and_writes_no_table_body()
    {
        var script = Code(File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Recall", "case-detail.js")));
        Assert.Contains("window.DitenDataTable.createList({", script, StringComparison.Ordinal);
        Assert.Contains("dataMode: 'client',", script, StringComparison.Ordinal);
        Assert.Contains("ajax: (request, callback) => callback({ data: entry.rows.slice() }),", script, StringComparison.Ordinal);
        foreach (var id in Tables)
        {
            Assert.Contains($"'{id}': {{ pageKey: ", script, StringComparison.Ordinal);
            Assert.Contains($"drawRows('{id}', ", script, StringComparison.Ordinal);
        }
        Assert.DoesNotContain("querySelector('tbody')", script, StringComparison.Ordinal);
        Assert.DoesNotContain("createCrudTable(", script, StringComparison.Ordinal);
        Assert.DoesNotMatch(new Regex(@"DataTable\(\s*\{|new DataTable\("), script);
        Assert.DoesNotContain("style=\"", script, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_timeline_is_the_work_center_activity_list_without_a_comment_box()
    {
        var html = await Page();
        var pane = Regex.Match(html, @"<div class=""tab-pane fade"" id=""rc-tab-timeline""[\s\S]*?</ul>[\s\S]*?</p>").Value;
        Assert.Contains(@"<ul class=""wcn-audit"" id=""rc-timeline"" aria-live=""polite""></ul>", pane, StringComparison.Ordinal);
        Assert.Contains(@"id=""rc-timeline-status""", pane, StringComparison.Ordinal);
        Assert.DoesNotContain("<textarea", pane, StringComparison.Ordinal);
        Assert.DoesNotContain("<form", pane, StringComparison.Ordinal);
        Assert.DoesNotContain(@"class=""timeline", html, StringComparison.Ordinal);
        var script = Code(File.ReadAllText(Path.Combine(Web, "wwwroot", "assets", "js", "Recall", "case-detail.js")));
        Assert.Contains("`<li class=\"wcn-audit-item\" data-rc-tl-entry>${avatar}<div class=\"wcn-audit-body\">`", script, StringComparison.Ordinal);
        Assert.Contains("const who = person(e.actor);", script, StringComparison.Ordinal); // FU-0177-HEAD-NAMES: the name, else "unknown user"
    }

    [Fact]
    public void The_tab_strip_name_is_in_the_seven_tenant_languages()
    {
        Assert.Contains("Recall.CaseTab.Label", Diten.Web.Views.Recall.Recall.Keys);
        var values = Languages.ToDictionary(lang => lang, lang =>
        {
            var resx = File.ReadAllText(Path.Combine(Web, "Resources", "Views", "Recall", $"Recall.{lang}.resx"));
            return Regex.Match(resx, @"<data name=""Recall\.CaseTab\.Label"" xml:space=""preserve""><value>(?<v>[^<]+)</value></data>").Groups["v"].Value;
        });
        Assert.All(Languages, lang => Assert.False(string.IsNullOrWhiteSpace(values[lang]), $"Recall.CaseTab.Label is missing in {lang}"));
        Assert.All(Languages.Where(lang => lang != "en"), lang => Assert.NotEqual(values["en"], values[lang]));
    }
}
