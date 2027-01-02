using System.Text.RegularExpressions;
using Diten.Web.Models.Wizard;
using Diten.Web.Tests.Traceability;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Diten.Web.Tests.Wizard;

/// <summary>MOD-0251 AC-26, the shared step list: the real Razor render of <c>Views/Shared/Components/Wizard/_StepList.cshtml</c>.</summary>
public sealed class StepListTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string View = "/Views/Shared/Components/Wizard/_StepList.cshtml";
    private readonly WebApplicationFactory<Program> _factory;

    public StepListTests(WebApplicationFactory<Program> factory) => _factory = factory;

    private Task<string> Render(StepListViewModel model) => TraceViewRenderer.RenderAsync(_factory, View, model);

    private static StepListViewModel List(params StepListItem[] steps) => new()
    {
        Id = "sample-steps", AriaLabel = "L:Steps", CompletedText = "L:Completed", ErrorText = "L:HasError", Steps = steps
    };

    private static StepListItem Step(string key, bool active = false, bool completed = false, bool hasError = false, string? status = null) => new()
    {
        Key = key, Title = "L:" + key, TargetId = "pane-" + key, Active = active, Completed = completed, HasError = hasError, StatusText = status
    };

    // One step's markup: from its wrapper to the next one.
    private static string Part(string html, string key)
    {
        var parts = Regex.Split(html, "(?=<div class=\"step[ \"])");
        return parts.Single(part => part.Contains($"data-step-key=\"{key}\"", StringComparison.Ordinal));
    }

    private static List<string> Classes(string html, string attribute)
        => Regex.Matches(html, $"<[a-z]+[^>]*\\s{attribute}(=\"[^\"]*\")?[^>]*>")
            .Select(tag => Regex.Match(tag.Value, "class=\"([^\"]*)\"").Groups[1].Value)
            .ToList();

    private static bool Hidden(string classes) => classes.Split(' ').Contains("d-none");

    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    public async Task Numbers_the_steps_in_their_order_without_a_gap(int count)
    {
        var html = await Render(List(Enumerable.Range(1, count).Select(i => Step("s" + (count - i))).ToArray()));

        var numbers = Regex.Matches(html, "<span class=\"bs-stepper-circle[^\"]*\">\\s*(\\d+)").Select(m => int.Parse(m.Groups[1].Value)).ToList();
        // The number keeps its size beside a long text, so the texts of the steps start on one line.
        Assert.Equal(numbers.Count, Regex.Matches(html, "<span class=\"bs-stepper-circle flex-shrink-0 ").Count);
        Assert.Equal(Enumerable.Range(1, count), numbers);
    }

    [Fact]
    public async Task Says_which_step_is_selected()
    {
        var html = await Render(List(Step("person"), Step("job", active: true), Step("review")));

        Assert.Matches("role=\"tablist\" aria-label=\"L:Steps\"", html);
        var tabs = Regex.Matches(html, "<button[^>]*role=\"tab\"[^>]*>").Select(m => m.Value).ToList();
        Assert.Equal(3, tabs.Count);
        Assert.Equal(new[] { "false", "true", "false" }, tabs.Select(tab => Regex.Match(tab, "aria-selected=\"([^\"]*)\"").Groups[1].Value));
        Assert.Contains("id=\"pane-job-trigger\"", tabs[1]);
        Assert.Contains("aria-controls=\"pane-job\"", tabs[1]);
        Assert.Contains("class=\"step active\" data-target=\"#pane-job\"", html);
    }

    [Fact]
    public async Task Selects_the_first_step_where_none_is_marked()
    {
        var html = await Render(List(Step("person"), Step("job")));

        Assert.Single(Regex.Matches(html, "aria-selected=\"true\""));
        Assert.Contains("aria-selected=\"true\"", Part(html, "person"));
    }

    // The summary below lg of one step: from its own mark to the next summary or the end of the part.
    private static string Summary(string html, string key)
    {
        var parts = Regex.Split(html, "(?=<div class=\"d-lg-none px-3 pb-3)");
        return System.Net.WebUtility.HtmlDecode(parts.Single(part => part.Contains($"data-step-summary=\"{key}\"", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Keeps_the_numbers_in_one_row_below_lg()
    {
        var html = await Render(List(Enumerable.Range(1, 7).Select(i => Step("s" + i, active: i == 1)).ToArray()));

        var row = Regex.Match(html, "<div class=\"(bs-stepper-header[^\"]*)\"").Groups[1].Value.Split(' ');
        Assert.Contains("flex-row", row);
        Assert.Contains("flex-nowrap", row);
        Assert.DoesNotContain("flex-wrap", row);
        Assert.Contains("flex-lg-column", row);
        // No label stands beside a number below lg, so every number has the same place: no padding above or below it.
        Assert.All(Regex.Matches(html, "<span class=\"(bs-stepper-label[^\"]*)\"").Select(m => m.Groups[1].Value.Split(' ')), label =>
        {
            Assert.Contains("d-none", label);
            Assert.Contains("d-lg-grid", label);
        });
        Assert.All(Regex.Matches(html, "<button[^>]*class=\"(step-trigger[^\"]*)\"").Select(m => m.Groups[1].Value.Split(' ')),
            trigger => Assert.Contains("py-0", trigger));
    }

    [Fact]
    public async Task Says_the_chosen_step_once_below_the_row()
    {
        var html = await Render(List(Step("person"), Step("job", active: true, status: "L:Decision"), Step("review")));

        Assert.False(Hidden(Classes(html, "data-step-summary")[1]));
        Assert.True(Hidden(Classes(html, "data-step-summary")[0]));
        Assert.True(Hidden(Classes(html, "data-step-summary")[2]));
        var chosen = Summary(html, "job");
        Assert.Contains("2 / 3 · L:job", chosen);
        Assert.Contains("data-required-section-badge=\"job\"", chosen);
        Assert.Contains("L:Decision", chosen);
        // A tab list holds tabs only: the summaries stand after it.
        Assert.True(html.IndexOf("data-step-summary", StringComparison.Ordinal) > html.LastIndexOf("role=\"tab\"", StringComparison.Ordinal));
        Assert.Matches("</button>\\s*</div>\\s*</div>\\s*<div class=\"d-lg-none px-3 pb-3", html);
        // The chosen step's name is not said twice: the tab says it, the summary's name line is kept from a screen reader.
        Assert.Matches("<span class=\"d-block fw-medium text-heading\" aria-hidden=\"true\">2 / 3", chosen);
        // The count stands nowhere else below lg, so it is read: nothing around it is hidden from a screen reader.
        Assert.Single(Regex.Matches(chosen, "aria-hidden=\"true\">2 / 3"));
        Assert.Contains("<span data-required-section-badge=\"job\"></span>", chosen);
        // The tab keeps its name for a screen reader, the chosen one too.
        Assert.All(new[] { "person", "job", "review" }, key => Assert.Contains($"<span class=\"visually-hidden d-lg-none\">L:{key}", Part(html, key)));
    }

    [Fact]
    public async Task Says_the_place_the_way_the_page_gives_it()
    {
        var model = List(Step("person"), Step("job", active: true));
        var other = new StepListViewModel
        {
            Id = model.Id, AriaLabel = model.AriaLabel, CompletedText = model.CompletedText, ErrorText = model.ErrorText,
            PositionFormat = "L:Place-{0}-{1}-{2}", Steps = model.Steps
        };

        var html = await Render(other);

        Assert.Contains("L:Place-2-2-L:job", Summary(html, "job"));
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public async Task Draws_the_tick_the_error_mark_and_the_second_state_each_on_its_own(bool completed, bool hasError, bool status)
    {
        var html = await Render(List(Step("person", active: true, completed: completed, hasError: hasError, status: status ? "L:Decision" : null)));

        // The tick and the error mark are each drawn and said; the error mark's picture is for narrow screens only.
        var done = Classes(html, "data-required-section-done");
        var error = Classes(html, "data-required-section-error");
        var state = Classes(html, "data-step-status");
        // On the label, for the screen reader and, for the tick and the second state, in the summary.
        Assert.Equal(3, done.Count);
        Assert.Equal(2, error.Count);
        Assert.Equal(3, state.Count);
        Assert.All(done, c => Assert.Equal(!completed, Hidden(c)));
        Assert.All(error, c => Assert.Equal(!hasError, Hidden(c)));
        Assert.All(state, c => Assert.Equal(!status, Hidden(c)));
        Assert.Contains("d-lg-none", error[0].Split(' '));
        Assert.Single(Regex.Matches(html, "class=\"visually-hidden[^\"]*\" data-required-section-done=\"person\">L:Completed<"));
        Assert.Single(Regex.Matches(html, "class=\"visually-hidden[^\"]*\" data-required-section-error=\"person\">L:HasError<"));
        if (status) Assert.Contains("bg-label-secondary", state[0].Split(' '));
    }

    [Fact]
    public async Task Writes_no_text_of_its_own()
    {
        var html = await Render(List(Step("person", active: true, status: "L:Decision"), Step("job", completed: true, hasError: true)));

        var said = Regex.Replace(html, "<[^>]+>", " ").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        // The marks between the number, the count and the name are those of the format the page gave.
        Assert.All(said, word => Assert.True(word.StartsWith("L:", StringComparison.Ordinal) || int.TryParse(word, out _) || word is "/" or "&#xB7;", word));
    }

    /// <summary>The counter's vitest reads this file as the list the view draws; a change of the view must change the file.</summary>
    [Fact]
    public async Task Is_the_markup_the_counter_is_tested_against()
    {
        var html = await Render(List(
            new() { Key = "person", Title = "L:Person", Description = "L:PersonText", TargetId = "pane-person" },
            new() { Key = "job", Title = "L:Job", TargetId = "pane-job", StatusText = "L:Decision", StatusTone = StepStatusTone.Warning },
            new() { Key = "review", Title = "L:Review", TargetId = "pane-review" }));

        var file = File.ReadAllText(Path.Combine(TraceViewRenderer.RepoRoot(), "frontend", "Diten.Web.Tests", "Wizard", "Fixtures", "step-list.html"));
        static string Flat(string text) => Regex.Replace(text, "\\s+", " ").Replace("> <", "><").Trim();
        Assert.Equal(Flat(file), Flat(html));
    }
}
