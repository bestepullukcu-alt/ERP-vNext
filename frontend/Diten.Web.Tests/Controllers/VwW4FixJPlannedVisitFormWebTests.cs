using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-j — editing a planned visit must not silently drop its content journey. The REAL form.js runs in Node on a
/// fake page (Js/planned-visit-form-smoke.js) whose selects behave like the browser's: a value that is not listed empties
/// the select, a disabled control is not posted. Every assertion reads what the form shows and what it would post.
/// </summary>
public sealed class VwW4FixJPlannedVisitFormWebTests
{
    private const string J1 = "aaaaaaaa-0000-0000-0000-000000000001"; // the stored journey
    private const string J2 = "aaaaaaaa-0000-0000-0000-000000000002";
    private const string S1 = "bbbbbbbb-0000-0000-0000-000000000001"; // the stored stage
    private const string S2 = "bbbbbbbb-0000-0000-0000-000000000002";
    private const string S9 = "bbbbbbbb-0000-0000-0000-000000000009"; // a stage of J2

    [Fact] // AC-7
    public void Unreadable_journey_list_shows_and_posts_the_stored_values()
    {
        var r = Smoke("unreadable");
        foreach (var why in new[] { "forbidden", "offline", "html" })
        {
            var s = r.GetProperty(why);
            AssertField(s, "journey", J1, "Planned journey", disabled: true);
            AssertField(s, "stage", S1, "Planned stage", disabled: true);
            AssertPosted(s, J1, S1, "strategy");
        }

        // the names cannot be read either: "unknown" is written, never the id; the values still go
        var noNames = r.GetProperty("noNames");
        AssertField(noNames, "journey", J1, "Unknown", disabled: true);
        AssertField(noNames, "stage", S1, "Unknown", disabled: true);
        AssertPosted(noNames, J1, S1, "strategy");

        // a new visit has nothing to keep: empty and closed
        var create = r.GetProperty("create");
        AssertField(create, "journey", "", "Select", disabled: true);
        AssertPosted(create, "", "", "");
    }

    [Fact] // AC-8
    public void Unpublished_journey_stays_selected_and_can_be_changed_or_cleared()
    {
        var r = Smoke("unpublished");
        foreach (var name in new[] { "opened", "emptyList" })
        {
            var s = r.GetProperty(name);
            AssertField(s, "journey", J1, "Planned journey", disabled: false);
            AssertField(s, "stage", S1, "Planned stage", disabled: false);
            AssertPosted(s, J1, S1, "strategy");
        }

        Assert.Equal(new[] { "", J1, J2 }, Options(r.GetProperty("opened"), "journey"));

        var other = r.GetProperty("other");
        AssertField(other, "journey", J2, "Two", disabled: false);
        Assert.Equal(new[] { "", S9 }, Options(other, "stage"));
        AssertPosted(other, J2, "", "manual");
        AssertPosted(r.GetProperty("otherStage"), J2, S9, "manual");
        AssertPosted(r.GetProperty("cleared"), "", "", "");
        Assert.Equal(new[] { "" }, Options(r.GetProperty("cleared"), "stage"));
        AssertPosted(r.GetProperty("back"), J1, "", "manual");
        Assert.Equal(new[] { "", S1 }, Options(r.GetProperty("back"), "stage"));
    }

    [Fact] // AC-9
    public void Unreadable_stage_list_keeps_the_stored_stage_of_the_stored_journey_only()
    {
        var r = Smoke("stages");
        var opened = r.GetProperty("opened");
        AssertField(opened, "journey", J1, "One", disabled: false);
        AssertField(opened, "stage", S1, "Planned stage", disabled: true);
        AssertPosted(opened, J1, S1, "strategy");

        var other = r.GetProperty("other");
        AssertField(other, "stage", "", "Select", disabled: false);
        AssertPosted(other, J2, "", "manual");

        var unreadable = r.GetProperty("otherUnreadable");
        Assert.Equal(new[] { "" }, Options(unreadable, "stage"));
        AssertPosted(unreadable, J2, "", "manual");

        var late = r.GetProperty("late");
        Assert.Equal(new[] { "", S9 }, Options(late, "stage"));
        AssertPosted(late, J2, "", "manual");
    }

    [Fact] // AC-10
    public void Stored_content_source_changes_only_on_a_user_change()
    {
        var r = Smoke("source");
        AssertField(r.GetProperty("untouched"), "journey", J1, "One", disabled: false);
        AssertField(r.GetProperty("untouched"), "stage", S1, "First", disabled: false);
        AssertPosted(r.GetProperty("untouched"), J1, S1, "strategy");
        AssertPosted(r.GetProperty("stage"), J1, S2, "manual");
        AssertPosted(r.GetProperty("journey"), J2, "", "manual");
        AssertPosted(r.GetProperty("target"), J1, S1, "manual");
        AssertPosted(r.GetProperty("targetType"), J1, S1, "manual");
        AssertPosted(r.GetProperty("cleared"), "", "", "");
        AssertPosted(r.GetProperty("targetWithoutJourney"), "", "", "");
        AssertPosted(r.GetProperty("create"), "", "", "");
        AssertPosted(r.GetProperty("createChosen"), J1, "", "manual");
    }

    [Fact] // AC-11
    public void The_form_never_draws_the_strategy_badge()
    {
        var r = Smoke("badge");
        foreach (var name in new[] { "opening", "strategy", "strategyUnreadable" })
        {
            var s = r.GetProperty(name);
            Assert.Null(s.GetProperty("badge").GetString());
            Assert.DoesNotContain("strategy", s.GetProperty("written").GetString()!, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Equal("Manual", r.GetProperty("manual").GetProperty("badge").GetString());
        Assert.Equal("Manual", r.GetProperty("changed").GetProperty("badge").GetString());
        Assert.Null(r.GetProperty("cleared").GetProperty("badge").GetString());
    }

    [Fact] // AC-12
    public void Submitting_before_the_lists_arrive_posts_the_stored_values()
    {
        var r = Smoke("early");
        foreach (var name in new[] { "atOnce", "waiting" })
        {
            var s = r.GetProperty(name);
            AssertPosted(s, J1, S1, "strategy");
            Assert.Equal("Loading...", s.GetProperty("journey").GetProperty("text").GetString());
            Assert.Equal("Loading...", s.GetProperty("stage").GetProperty("text").GetString());
        }
    }

    private static void AssertField(JsonElement snapshot, string field, string value, string text, bool disabled)
    {
        var f = snapshot.GetProperty(field);
        Assert.Equal((value, text, disabled),
            (f.GetProperty("value").GetString(), f.GetProperty("text").GetString(), f.GetProperty("disabled").GetBoolean()));
    }

    /// <summary>Each of the three fields is posted exactly once, with this value.</summary>
    private static void AssertPosted(JsonElement snapshot, string journey, string stage, string source)
    {
        var post = snapshot.GetProperty("post");
        Assert.Equal(new[] { journey }, Strings(post.GetProperty("journey")));
        Assert.Equal(new[] { stage }, Strings(post.GetProperty("stage")));
        Assert.Equal(new[] { source }, Strings(post.GetProperty("source")));
    }

    private static string?[] Options(JsonElement snapshot, string field) => Strings(snapshot.GetProperty(field).GetProperty("options"));

    private static string?[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString()).ToArray();

    /// <summary>Runs one scenario of the smoke script. Node is required: without it nothing here would be measured.</summary>
    private static JsonElement Smoke(string scenario)
    {
        var web = WebRoot();
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
        };
        start.ArgumentList.Add(Path.Combine(Path.GetDirectoryName(web)!, "Diten.Web.Tests", "Js", "planned-visit-form-smoke.js"));
        start.ArgumentList.Add(Path.Combine(web, "wwwroot", "assets", "js", "CRM", "PlannedVisits", "form.js"));
        start.ArgumentList.Add(scenario);
        using var process = Process.Start(start)!;
        var error = process.StandardError.ReadToEndAsync();
        var output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, error.Result);
        return JsonDocument.Parse(output).RootElement.Clone();
    }

    private static string WebRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "frontend", "Diten.Web");
            if (File.Exists(Path.Combine(candidate, "Diten.Web.csproj"))) { return candidate; }
        }

        throw new DirectoryNotFoundException("frontend/Diten.Web was not found above " + AppContext.BaseDirectory);
    }
}
