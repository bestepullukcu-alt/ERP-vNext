using System.Text.RegularExpressions;
using Diten.Web.Models.PreviewField;
using Diten.Web.Tests.Traceability;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Diten.Web.Tests.PreviewField;

/// <summary>MOD-0251 DL-10, the shared read-only card: the real Razor render of <c>Views/Shared/Components/PreviewField</c>.</summary>
public sealed class PreviewCardTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string View = "/Views/Shared/Components/PreviewField/_PreviewCard.cshtml";
    private readonly WebApplicationFactory<Program> _factory;

    public PreviewCardTests(WebApplicationFactory<Program> factory) => _factory = factory;

    private Task<string> Render(PreviewCardViewModel model) => TraceViewRenderer.RenderAsync(_factory, View, model);

    private static PreviewFieldViewModel Field(string id, string? value = "L:Value") => new()
    {
        Id = id, Icon = "bx-envelope", Label = "L:Label", Value = value, EmptyText = "L:None"
    };

    private static PreviewCardViewModel Card(params PreviewFieldViewModel[] fields) => new() { Title = "L:Title", Fields = fields };

    private static PreviewFieldViewModel Link(string value) => new()
    {
        Id = "web", Icon = "bx-link", Label = "L:Web", Value = value, EmptyText = "L:None", IsLink = true
    };

    [Fact]
    public async Task Is_plain_where_no_option_is_given()
    {
        var html = await Render(Card(Field("mail"), Field("phone", value: null)));

        Assert.Contains("class=\"card backbone-preview-section mb-4\"", html);
        Assert.Contains("<h6 class=\"card-section-title mb-0\">L:Title</h6>", html);
        Assert.Contains("<span id=\"mail\">L:Value</span></div>", html);
        Assert.Contains("class=\"backbone-preview-field\" data-preview-field=\"mail\"", html);
        Assert.Contains("class=\"backbone-preview-field backbone-preview-field-muted\" data-preview-field=\"phone\"", html);
        Assert.Contains("<span id=\"phone\">L:None</span></div>", html);
        Assert.Equal(2, Regex.Matches(html, "<i class=\"bx bx-envelope\" aria-hidden=\"true\"></i>").Count);
        Assert.Equal(2, Regex.Matches(html, "<div class=\"col-12\">").Count);
        foreach (var option in new[] { "col-md-6", "card-section-desc", "<button", "badge", "<a ", "backbone-preview-description", "ms-1", "style=" })
            Assert.DoesNotContain(option, html);
    }

    [Fact]
    public async Task Draws_the_title_glyph_and_the_line_under_the_title()
    {
        var glyph = await Render(new() { Title = "L:Title", Icon = "bx-user", Fields = [Field("a")] });
        Assert.Contains("<h6 class=\"card-section-title mb-0\"><i class=\"bx bx-user\" aria-hidden=\"true\"></i>L:Title</h6>", glyph);
        Assert.DoesNotContain("card-section-desc", glyph);

        var described = await Render(new() { Title = "L:Title", Description = "L:About", Fields = [Field("a")] });
        Assert.Matches("<h6 class=\"card-section-title mb-1\">L:Title</h6>\\s*<div class=\"card-section-desc\">L:About</div>", described);
    }

    [Theory]
    [InlineData(true, "<button type=\"button\" class=\"btn btn-sm btn-label-primary\" id=\"fix\">L:Fix</button>")]
    [InlineData(false, "<span class=\"badge bg-label-primary\" id=\"fix\">L:Fix</span>")]
    public async Task Draws_a_button_or_a_badge_at_the_end_of_the_title(bool button, string expected)
    {
        var corner = new PreviewCardCorner { Id = "fix", Text = "L:Fix", IsButton = button, Tone = PreviewCardTone.Primary };

        var html = await Render(new() { Title = "L:Title", Corner = corner, Fields = [Field("a")] });

        Assert.Contains(expected, html);
    }

    [Fact]
    public async Task Puts_fields_in_two_columns_from_md_up_and_a_full_width_field_across()
    {
        var wide = new PreviewFieldViewModel { Id = "w", Icon = "bx-note", Label = "L:Label", Value = "L:Value", EmptyText = "L:None", FullWidth = true };

        var html = await Render(new() { Title = "L:Title", Columns = 2, Fields = [Field("a"), wide] });

        Assert.Single(Regex.Matches(html, "<div class=\"col-12 col-md-6\">"));
        Assert.Single(Regex.Matches(html, "<div class=\"col-12\">"));
    }

    [Fact]
    public async Task Puts_a_quiet_addition_beside_the_value_and_outside_what_a_page_writes()
    {
        var field = new PreviewFieldViewModel { Id = "a", Icon = "bx-time", Label = "L:Label", Value = "L:Value", EmptyText = "L:None", Suffix = "L:Extra" };

        var html = await Render(Card(field));

        Assert.Contains("<span id=\"a\">L:Value</span><span class=\"backbone-preview-label ms-1\">L:Extra</span></div>", html);
    }

    [Fact]
    public async Task Keeps_the_lines_of_a_many_lined_value()
    {
        var field = new PreviewFieldViewModel { Id = "n", Icon = "bx-note", Label = "L:Label", Value = "L:One\nL:Two", EmptyText = "L:None", Multiline = true };

        var html = await Render(Card(field));

        Assert.Matches("<div class=\"backbone-preview-description\"><span id=\"n\">L:One(\n|&#xA;)L:Two</span></div>", html);
    }

    [Theory]
    [InlineData("L:Value")]
    [InlineData(null)]
    public async Task Fades_a_closed_field_and_changes_nothing_else(string? value)
    {
        var closedField = new PreviewFieldViewModel { Id = "a", Icon = "bx-envelope", Label = "L:Label", Value = value, EmptyText = "L:None", IsClosed = true };

        var open = await Render(Card(Field("a", value)));
        var closed = await Render(Card(closedField));

        Assert.DoesNotContain("opacity", open);
        Assert.Single(Regex.Matches(closed, " opacity-50\" data-preview-field=\"a\""));
        Assert.Equal(open, closed.Replace(" opacity-50", string.Empty));
    }

    [Fact]
    public async Task Draws_an_empty_many_lined_field_like_any_empty_field()
    {
        var many = new PreviewFieldViewModel { Id = "n", Icon = "bx-envelope", Label = "L:Label", EmptyText = "L:None", Multiline = true };

        Assert.Equal(await Render(Card(Field("n", value: null))), await Render(Card(many)));
    }

    [Theory]
    [InlineData("https://example.org/a", "https://example.org/a")]
    [InlineData("http://example.org/", "http://example.org/")]
    [InlineData("  HTTPS://example.org/a  ", "https://example.org/a")]
    public async Task Links_a_web_address(string value, string href)
    {
        var html = await Render(Card(Link(value)));

        Assert.Contains($"<a class=\"text-break\" dir=\"ltr\" href=\"{href}\" target=\"_blank\" rel=\"noopener noreferrer\">", html);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("data:text/html,x")]
    [InlineData("ftp://example.org/")]
    [InlineData("mailto:someone@example.org")]
    [InlineData("file:///etc/hosts")]
    [InlineData("/relative/path")]
    [InlineData("//example.org/x")]
    [InlineData("example.org")]
    public async Task Leaves_any_other_address_as_text(string value)
    {
        var html = await Render(Card(Link(value)));

        Assert.DoesNotContain("<a ", html);
        Assert.Contains($"<span id=\"web\">{System.Text.Encodings.Web.HtmlEncoder.Default.Encode(value)}</span>", html);
    }

    [Fact]
    public async Task Writes_values_and_names_as_text_never_as_markup()
    {
        var field = new PreviewFieldViewModel { Id = "a", Icon = "bx-x", Label = "<b>L:Label</b>", Value = "<img src=x onerror=alert(1)>", EmptyText = "L:None", Suffix = "<i>s</i>" };

        var html = await Render(new() { Title = "<script>t</script>", Fields = [field] });

        foreach (var markup in new[] { "<img", "<b>", "<script", "<i>s" }) Assert.DoesNotContain(markup, html);
        Assert.Contains("&lt;img src=x onerror=alert(1)&gt;", html);
    }

    [Fact]
    public async Task Leaves_out_an_empty_field_only_where_asked()
    {
        var hidden = new PreviewFieldViewModel { Id = "gone", Icon = "bx-x", Label = "L:Gone", Value = "  ", EmptyText = "L:None", HideWhenEmpty = true };

        var html = await Render(Card(Field("a"), hidden, Field("kept", value: null)));

        Assert.DoesNotContain("data-preview-field=\"gone\"", html);
        Assert.Contains("data-preview-field=\"kept\"", html);
    }

    [Fact]
    public async Task Is_not_drawn_where_no_field_is_left()
    {
        var hidden = new PreviewFieldViewModel { Id = "gone", Icon = "bx-x", Label = "L:Gone", EmptyText = "L:None", HideWhenEmpty = true };
        var corner = new PreviewCardCorner { Id = "fix", Text = "L:Fix", IsButton = true };

        Assert.Equal(string.Empty, (await Render(new() { Title = "L:Title", Corner = corner, Fields = [hidden] })).Trim());
        Assert.Equal(string.Empty, (await Render(new() { Title = "L:Title" })).Trim());
    }

    [Fact]
    public async Task Writes_no_text_of_its_own()
    {
        var html = await Render(new()
        {
            Title = "L:Title", Description = "L:About", Columns = 2, Corner = new() { Id = "c", Text = "L:Fix" },
            Fields = [Field("a"), Field("b", value: null)]
        });

        var said = Regex.Replace(html, "<[^>]+>", " ").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Assert.All(said, word => Assert.StartsWith("L:", word));
    }
}
