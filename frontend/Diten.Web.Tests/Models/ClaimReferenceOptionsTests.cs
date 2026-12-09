using System.Text.Json;
using System.Text.Json.Nodes;
using Diten.Web.Models.SupplyChain.Claims;
using Xunit;

namespace Diten.Web.Tests.Models;

// WP-0187-BRD-01 §5.1 T-8 (AC-3, AC-5; PS-4, PS-5, PS-6): the pure projection of a Reference Data published-values answer to
// the browser's { state, items: [ { code, label } ] } list for the MOD-0187 "New claim" reason and currency selects.
public sealed class ClaimReferenceOptionsTests
{
    private static string Published(params string[] items) =>
        $"{{\"data\":{{\"setCode\":\"s\",\"versionNumber\":1,\"items\":[{string.Join(',', items)}]}}}}";

    private static string Item(string code, string label, int sort = 0, bool active = true, string? attributes = null) =>
        $"{{\"code\":\"{code}\",\"label\":\"{label}\",\"isActive\":{(active ? "true" : "false")},\"sortOrder\":{sort},\"attributes\":{attributes ?? "null"}}}";

    private const string Labels = "{\"label_tr\":\"Kayıp gönderi\",\"label_fr\":\"Envoi perdu\",\"label_ar\":\"  \"}";

    [Theory]
    [InlineData("tr", "Kayıp gönderi")]
    [InlineData("fr", "Envoi perdu")]
    [InlineData("FR", "Envoi perdu")]
    [InlineData("es", "Lost shipment")] // no label_es → label
    [InlineData("ar", "Lost shipment")] // blank label_ar → label
    [InlineData("en", "Lost shipment")]
    [InlineData(null, "Lost shipment")]
    public void Label_follows_the_ui_language_then_the_label(string? language, string expected)
    {
        var list = ClaimReferenceOptions.Project(Published(Item("LOST", "Lost shipment", attributes: Labels)), language, currency: false);
        Assert.Equal(ClaimReferenceOptions.Ok, list.State);
        Assert.Equal(expected, Assert.Single(list.Items).Label);
    }

    [Fact]
    public void Only_active_rows_with_a_code_ordered_by_sort_then_code_and_each_code_once()
    {
        var list = ClaimReferenceOptions.Project(Published(
            Item("B", "b", 20), Item("A", "a", 20), Item("Z", "z", 10), Item("OLD", "old", 1, active: false),
            Item(" ", "blank", 0), Item("a", "a again", 30), "{\"code\":\"NOFLAG\",\"label\":\"no flag\",\"sortOrder\":0}"),
            "en", currency: false);
        Assert.Equal(new[] { "Z", "A", "B" }, list.Items.Select(i => i.Code).ToArray());
    }

    [Fact]
    public void Currency_codes_must_be_three_upper_case_letters()
    {
        var list = ClaimReferenceOptions.Project(Published(
            Item("EUR", "Euro"), Item("usd", "lower"), Item("EURO", "four"), Item("TR", "two"), Item("US1", "digit"), Item("TRY", "Turkish Lira")),
            "en", currency: true);
        Assert.Equal(new[] { "EUR", "TRY" }, list.Items.Select(i => i.Code).ToArray());

        // the reason list does not apply the currency pattern
        var reasons = ClaimReferenceOptions.Project(Published(Item("usd", "lower"), Item("EURO", "four")), "en", currency: false);
        Assert.Equal(new[] { "EURO", "usd" }, reasons.Items.Select(i => i.Code).ToArray());
    }

    [Fact]
    public void Repeated_codes_are_kept_once_whatever_their_case()
    {
        var list = ClaimReferenceOptions.Project(Published(Item("LOST", "first", 10), Item("lost", "second", 20), Item("Lost", "third", 30)),
            "en", currency: false);
        var item = Assert.Single(list.Items);
        Assert.Equal("LOST", item.Code);
        Assert.Equal("first", item.Label);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("{\"data\":null}")]
    [InlineData("{\"data\":{\"items\":{}}}")]
    public void An_unreadable_answer_is_unavailable_with_no_items(string? body)
    {
        var list = ClaimReferenceOptions.Project(body, "en", currency: false);
        Assert.Equal(ClaimReferenceOptions.Unavailable, list.State);
        Assert.Empty(list.Items);
    }

    [Fact]
    public void The_browser_shape_is_state_and_code_label_items_only()
    {
        var json = ClaimReferenceOptions.Project(Published(Item("EUR", "Euro", attributes: "{\"label_tr\":\"Avro\"}")), "tr", currency: true)
            .ToJson().ToJsonString();
        using var document = JsonDocument.Parse(json);
        Assert.Equal(new[] { "state", "items" }, document.RootElement.EnumerateObject().Select(p => p.Name).ToArray());
        var item = Assert.Single(document.RootElement.GetProperty("items").EnumerateArray());
        Assert.Equal(new[] { "code", "label" }, item.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal("Avro", item.GetProperty("label").GetString());
        Assert.Equal("{\"state\":\"unavailable\",\"items\":[]}", ClaimReferenceOptions.OptionList.NotAvailable.ToJson().ToJsonString());
    }

    [Fact]
    public void Label_for_reads_a_row_directly()
    {
        var row = JsonNode.Parse("{\"label\":\"Other\",\"attributes\":{\"label_ru\":\"Прочее\"}}")!.AsObject();
        Assert.Equal("Прочее", ClaimReferenceOptions.LabelFor(row, "ru"));
        Assert.Equal("Other", ClaimReferenceOptions.LabelFor(row, "zh"));
    }
}
