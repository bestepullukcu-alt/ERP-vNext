using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.Web.Views.CRM.PharmacyReport;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-f — the pharmacy report's optional stock quantity per SKU on the REAL scripts, resx and style sheet: the body
/// carries it (empty = null) and the completeness never asks it; a whole number 0–100 000 or an error; the page draws one
/// number box per stock row (writable / read-only) and the summary counts the given ones; the texts in seven languages.
/// </summary>
public sealed partial class VwW4PharmacyThresholdsWebTests
{
    private static readonly string[] QuantityKeys = ["StockQuantity", "ErrStockQuantity", "SumStockQuantity"];

    [Fact]
    public void FixF_AC5_the_body_carries_the_quantity_and_a_new_row_opens_empty_and_it_is_never_missing()
    {
        var node = RunNode(PharmacyCore() + """
            const draft = C.draftOf({ body: { pharmacy: { stock: [{ gskuId: 'G1', levelCode: 'low', quantity: 24 }, { gskuId: 'G2', levelCode: 'low', quantity: 0 }, { gskuId: 'G3', levelCode: null }] } } });
            const sent = C.requestBody('PV1', draft, 1).pharmacy;
            const seeded = C.seedRows(draft.pharmacy, [{ id: 'G1', productId: 'P1' }, { id: 'G4', productId: 'P1' }], ['P1']);
            const added = C.addGsku(draft.pharmacy, 'G5');
            console.log(JSON.stringify({
              sent: sent.stock, seeded: seeded.stock, added: added.stock,
              missing: C.missing({ general: { visitKindCode: 'in_person', metRoleCode: 'x' }, pharmacy: sent, safety: { adverseEvent: false } }, {})
            }));
            """);
        if (node is null) return;
        var r = JsonDocument.Parse(node).RootElement;
        Assert.Equal(["G1=24", "G2=0", "G3=null"], Quantities(r.GetProperty("sent")));
        Assert.Equal(["G1=24", "G2=0", "G3=null", "G4=null"], Quantities(r.GetProperty("seeded"))); // the rep's number kept
        Assert.Equal(["G1=24", "G2=0", "G3=null", "G5=null"], Quantities(r.GetProperty("added")));
        var only = Assert.Single(r.GetProperty("missing").EnumerateArray());                        // the LEVEL, never the quantity
        Assert.Equal(("G3", "stock.levelCode"), (only.GetProperty("productId").GetString(), only.GetProperty("field").GetString()));
    }

    [Fact]
    public void FixF_AC6_a_quantity_is_a_whole_number_0_to_100000_or_an_error()
    {
        var node = RunNode(PharmacyCore() + """
            console.log(JSON.stringify({ max: C.MAX_STOCK_QUANTITY, bad: ['-1', '1.5', '100001', 'abc'].map(C.stockQtyOf),
              good: ['0', '100000', ' 24 '].map(C.stockQtyOf), empty: ['', null].map(C.stockQtyOf), boxes: C.boxesOf('-1') }));
            """);
        if (node is null) return;
        var r = JsonDocument.Parse(node).RootElement;
        Assert.Equal(100000, r.GetProperty("max").GetInt32());
        Assert.All(r.GetProperty("bad").EnumerateArray(), x =>
        {
            Assert.Equal(JsonValueKind.Null, x.GetProperty("value").ValueKind);
            Assert.Equal("ErrStockQuantity", x.GetProperty("error").GetString());
        });
        Assert.Equal([0, 100000, 24], r.GetProperty("good").EnumerateArray().Select(x => x.GetProperty("value").GetInt32()).ToArray());
        Assert.All(r.GetProperty("good").EnumerateArray().Concat(r.GetProperty("empty").EnumerateArray()),
            x => Assert.Equal(JsonValueKind.Null, x.GetProperty("error").ValueKind));
        Assert.All(r.GetProperty("empty").EnumerateArray(), x => Assert.Equal(JsonValueKind.Null, x.GetProperty("value").ValueKind));
        Assert.Equal("ErrBoxes", r.GetProperty("boxes").GetProperty("error").GetString()); // the sales box keeps its own text
    }

    [Fact]
    public void FixF_AC7_every_stock_row_has_a_number_box_with_its_error_and_the_summary_counts_the_given_ones()
    {
        var r = Smoke("pharmacy-report-smoke.js", PharmacyReportIndex.ScriptKeys, "PharmacyReport", "PharmacyReportIndex", "quantity");
        if (r is null) return;
        var o = r.Value;
        Assert.Equal(JsonValueKind.Null, o.GetProperty("createError").ValueKind);
        var boxes = QuantityBoxes(o.GetProperty("stockHtml").GetString()!);
        Assert.Equal(["G1", "G2", "G3"], boxes.Select(b => Attr(b, "data-gsku")).ToArray());
        Assert.Equal(["24", "0", ""], boxes.Select(b => Attr(b, "value")).ToArray());
        Assert.All(boxes, b =>
        {
            Assert.DoesNotContain("disabled", b);
            Assert.Contains("class=\"ph-input ph-input-num\"", b); // the sales box's control
            Assert.Contains("type=\"number\"", b);
            Assert.Contains("min=\"0\" max=\"100000\" step=\"1\" inputmode=\"numeric\"", b);
            Assert.Equal(("Adet (kutu)", "Adet (kutu)"), (Attr(b, "placeholder"), Attr(b, "aria-label")));
        });

        // -5 → the box red, the text under the row, nothing kept; a redraw keeps both; then 7 → clean
        var bad = o.GetProperty("bad");
        Assert.True(bad.GetProperty("invalid").GetBoolean());
        Assert.True(bad.GetProperty("errorShown").GetBoolean());
        Assert.Equal(JsonValueKind.Null, bad.GetProperty("value").ValueKind);
        var redrawn = bad.GetProperty("redrawn").GetString()!;
        Assert.Contains("ph-input ph-input-num is-invalid", QuantityBoxes(redrawn)[2]);
        Assert.Contains("id=\"ph-qty-err-G3\">0 ile 100.000 arasında tam sayı girin.</span>", redrawn);
        Assert.Contains("class=\"ph-err d-none\" id=\"ph-qty-err-G1\"", redrawn);
        // "1,5": the browser hands a number box's unreadable text over as '' + badInput
        Assert.True(o.GetProperty("badInput").GetProperty("invalid").GetBoolean());
        Assert.True(o.GetProperty("badInput").GetProperty("errorShown").GetBoolean());
        Assert.False(o.GetProperty("cleared").GetProperty("invalid").GetBoolean());
        Assert.False(o.GetProperty("cleared").GetProperty("errorShown").GetBoolean());

        Assert.Contains("Adet girilen: 2 / 3", o.GetProperty("summaryBefore").GetString());
        Assert.Contains("Adet girilen: 3 / 3", o.GetProperty("summaryAfter").GetString());
        Assert.Equal(["G1=24", "G2=0", "G3=7"], Quantities(o.GetProperty("submitBody").GetProperty("pharmacy").GetProperty("stock")));
    }

    [Fact]
    public void FixF_AC7_read_only_the_boxes_are_disabled_with_their_values_and_an_empty_one_reads_a_dash()
    {
        var r = Smoke("pharmacy-report-smoke.js", PharmacyReportIndex.ScriptKeys, "PharmacyReport", "PharmacyReportIndex", "quantity-readonly");
        if (r is null) return;
        var boxes = QuantityBoxes(r.Value.GetProperty("stockHtml").GetString()!);
        Assert.Equal(["24", "0", ""], boxes.Select(b => Attr(b, "value")).ToArray());
        Assert.All(boxes, b => Assert.EndsWith(" disabled>", b));
        Assert.Equal("—", Attr(boxes[2], "placeholder"));
        Assert.Equal(0, r.Value.GetProperty("writes").GetInt32());
        Assert.Equal("24", r.Value.GetProperty("valueAfterInput").GetRawText()); // typing changes nothing
        Assert.Contains("Adet girilen: 2 / 3", r.Value.GetProperty("summaryBefore").GetString());
    }

    [Fact]
    public void FixF_AC7_on_a_phone_the_quantity_and_the_flags_take_their_own_line()
    {
        var sheet = Script("PharmacyReport", "pharmacy-report.css");
        Assert.Contains(".ph-stock-more { display: contents; }", sheet);
        var phone = sheet[sheet.IndexOf("@media (max-width: 575.98px)", StringComparison.Ordinal)..];
        Assert.Matches(@"\.ph-stock-more \{[^}]*display: flex;[^}]*flex-wrap: wrap;[^}]*flex-basis: 100%;", phone);
    }

    [Fact]
    public void FixF_AC8_the_quantity_texts_are_registered_and_exist_in_seven_languages()
    {
        Assert.All(QuantityKeys, k => Assert.Contains(k, PharmacyReportIndex.ScriptKeys));
        foreach (var culture in new[] { "", "en", "tr", "fr", "es", "zh", "ar", "ru" })
        {
            var values = Resx("PharmacyReport", "PharmacyReportIndex", culture);
            foreach (var key in QuantityKeys) Assert.True(values.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v), $"{culture}:{key}");
            Assert.Equal("{0},{1}", Placeholders(values["SumStockQuantity"]));
        }

        // a translation, not the English text copied
        var en = Resx("PharmacyReport", "PharmacyReportIndex", "en");
        foreach (var culture in new[] { "tr", "fr", "es", "zh", "ar", "ru" })
        {
            var values = Resx("PharmacyReport", "PharmacyReportIndex", culture);
            Assert.All(QuantityKeys, k => Assert.NotEqual(en[k], values[k]));
        }

        Assert.Equal("Adet (kutu)", Resx("PharmacyReport", "PharmacyReportIndex", "tr")["StockQuantity"]);
    }

    private static string[] Quantities(JsonElement rows)
        => rows.EnumerateArray().Select(x => x.GetProperty("gskuId").GetString() + "=" + x.GetProperty("quantity").GetRawText()).ToArray();

    private static string[] QuantityBoxes(string html)
        => Regex.Matches(html, "<input [^>]*data-act=\"stock-qty\"[^>]*>").Select(m => m.Value).ToArray();

    private static string Attr(string tag, string name) => Regex.Match(tag, " " + name + "=\"([^\"]*)\"").Groups[1].Value;
}
