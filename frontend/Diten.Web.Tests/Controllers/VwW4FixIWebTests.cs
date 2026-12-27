using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-i — a weekend visit is visible in the Visit Workspace, on the REAL scripts in Node with a fixed clock
/// (Js/vw-w4-fix-i-weekend-smoke.js; its calendar stub turns like the vendored FullCalendar). K-i1: Saturday / Sunday
/// open only when the shown week (the month's grid) holds a weekend visit or today is a weekend day in it; K-i2: before
/// the reader's filters; K-i3: Today shows a weekend today; K-i4: a drop on a weekend day sends nothing and goes back.
/// </summary>
public sealed class VwW4FixIWebTests
{
    private const string Saturday = "2026-12-26";
    private static readonly string[] WorkWeek = ["2026-12-21", "2026-12-22", "2026-12-23", "2026-12-24", "2026-12-25"];
    private static readonly string[] FullWeek = [.. WorkWeek, Saturday, "2026-12-27"];
    private static readonly string[] NextWorkWeek = ["2026-12-28", "2026-12-29", "2026-12-30", "2026-12-31", "2027-01-01"];

    [Fact]
    public void AC0_the_pure_rule_reads_the_visits_the_range_and_today()
    {
        if (RunNode($$"""
            const C = require('{{Crm()}}/VisitWorkspace/workspace-core.js');
            const week = C.weekRange('2026-12-21'), v = d => [{ plannedDate: d }];
            process.stdout.write(JSON.stringify({
              week, aug: C.monthGrid('2026-08-12'), feb: C.monthGrid('2027-02-15'),
              rule: [C.showWeekend(v('2026-12-26'), week, '2026-12-23'), C.showWeekend(v('2026-12-27'), week, '2026-12-23'), C.showWeekend([], week, '2026-12-26'), C.showWeekend([], week, '2026-12-27'),
                C.showWeekend(v('2026-12-25'), week, '2026-12-23'), C.showWeekend(v('2026-12-20'), week, '2026-12-19'), C.showWeekend(v('2027-01-02'), week, '2027-01-02'), C.showWeekend(null, week, '2026-12-23')] }));
            """) is not { } r) { return; }
        Assert.Equal("""{"from":"2026-12-21","to":"2026-12-27"}""", r.GetProperty("week").GetRawText());
        Assert.Equal("""{"from":"2026-07-27","to":"2026-09-06"}""", r.GetProperty("aug").GetRawText()); // 42 days: the read's limit
        Assert.Equal("""{"from":"2027-02-01","to":"2027-03-14"}""", r.GetProperty("feb").GetRawText());
        Assert.Equal(new[] { true, true, true, true, false, false, false, false }, r.GetProperty("rule").EnumerateArray().Select(x => x.GetBoolean()));
    }

    [Fact]
    public void AC1_a_week_with_a_saturday_visit_opens_the_weekend_and_draws_the_card()
    {
        if (Smoke("weekendVisit") is not { } r) { return; }
        Assert.Equal(FullWeek, Columns(r, "first"));
        Assert.Contains(Cards(r, "first"), c => c.Contains("Dr. " + Saturday, StringComparison.Ordinal));
        Assert.Equal(NextWorkWeek, Columns(r, "next")); // the next week has none: closed again
        Assert.Equal(FullWeek, Columns(r, "back"));
    }

    [Fact]
    public void AC2_no_weekend_visit_and_a_weekday_today_keep_monday_to_friday()
    {
        if (Smoke("weekdayOnly") is not { } r) { return; }
        Assert.Equal(WorkWeek, Columns(r, "first"));
        Assert.Single(Cards(r, "first"));
        Assert.Equal(WorkWeek, Columns(r, "again"));
        // set once at the start; the later draws do not set an unchanged value again
        Assert.Equal(new[] { false }, r.GetProperty("again").GetProperty("sets").EnumerateArray().Select(x => x.GetBoolean()));
    }

    [Fact]
    public void AC3_a_weekend_today_without_a_visit_opens_this_week_only()
    {
        if (Smoke("todaySaturday") is not { } r || Smoke("todaySunday") is not { } sunday) { return; }
        Assert.Equal(FullWeek, Columns(r, "first"));
        Assert.Equal(NextWorkWeek, Columns(r, "next"));
        Assert.Equal(FullWeek, Columns(sunday, "first"));
    }

    [Fact]
    public void AC4_a_filter_that_hides_the_weekend_visit_leaves_the_columns_open()
    {
        if (Smoke("filtered") is not { } r) { return; }
        Assert.Equal(FullWeek, Columns(r, "first"));
        Assert.Empty(Cards(r, "first"));
        Assert.Equal(FullWeek, Columns(r, "changed"));
        Assert.Equal(r.GetProperty("first").GetProperty("sets").GetArrayLength(), r.GetProperty("changed").GetProperty("sets").GetArrayLength());
    }

    // The order (open, then Today) decides the DAY view only: a closed day view jumps to Monday. The week and the month
    // stay on today's week / month either way; there these cases pin that today's column is open after Today.
    [Theory]
    [InlineData("todayButtonWeek", Saturday, "week")]
    [InlineData("todayButtonDay", Saturday, "day")]
    [InlineData("todayButtonMonth", "2026-10-31", "month")]
    public void AC5_today_shows_a_weekend_today(string scenario, string today, string view)
    {
        if (Smoke(scenario) is not { } r) { return; }
        Assert.DoesNotContain(today, Columns(r, "away"));
        Assert.Contains(today, Columns(r, "today"));
        Assert.Equal(view, r.GetProperty("today").GetProperty("view").GetString());
        if (view == "day") { Assert.Equal(new[] { today }, Columns(r, "today")); }
        if (view == "month") { Assert.Contains("2026-10-01", Columns(r, "today")); }
    }

    [Fact]
    public void AC5_the_day_view_goes_back_from_monday_into_an_open_weekend()
    {
        if (Smoke("dayBack") is not { } r) { return; }
        Assert.Equal(new[] { "2026-12-28" }, Columns(r, "monday"));
        Assert.Equal(new[] { "2026-12-27" }, Columns(r, "sunday"));
        Assert.Equal(new[] { Saturday }, Columns(r, "saturday"));
        Assert.Single(Cards(r, "saturday"));
    }

    [Theory]
    [InlineData("mondayBack", "2026-12-28,2026-12-25,2026-12-28")] // this week is open (2 January), the one before is closed
    [InlineData("saturdayBack", "2026-12-26,2026-12-25,2026-12-24,2026-12-23,2026-12-22,2026-12-21,2026-12-18")]
    [InlineData("sundayNext", "2026-12-27,2026-12-28,2026-12-27")] // out of an open weekend: Monday, not Tuesday
    [InlineData("fridayNext", "2026-12-25,2026-12-28,2026-12-25")] // a closed weekend is stepped over both ways, as before
    public void The_day_view_steps_over_a_closed_weekend_and_into_an_open_one(string scenario, string days)
    {
        if (Smoke(scenario) is not { } r) { return; }
        Assert.Equal(days, string.Join(",", r.GetProperty("days").EnumerateArray().Select(x => x.GetString())));
    }

    [Fact]
    public void The_week_chosen_on_the_phone_list_stays_when_the_page_turns_wide_again()
    {
        if (Smoke("phoneAndBack") is not { } r) { return; }
        Assert.Equal(new[] { "2027-01-04", "2027-01-05", "2027-01-06", "2027-01-07", "2027-01-08" }, Columns(r, "back"));
        Assert.Equal("4 Oca – 8 Oca 2027", r.GetProperty("back").GetProperty("title").GetString());
    }

    [Fact]
    public void AC6_a_drop_on_a_weekend_day_sends_nothing_and_the_card_goes_back()
    {
        if (Smoke("drops") is not { } r) { return; }
        Assert.Equal(FullWeek, Columns(r, "first")); // the days are visible, so a drop there is possible
        Assert.Equal(0, r.GetProperty("dropSaturday").GetProperty("puts").GetInt32());
        Assert.Equal(0, r.GetProperty("dropSunday").GetProperty("puts").GetInt32());
        foreach (var move in new[] { "moveSaturday", "moveSunday" })
        {
            Assert.Equal(0, r.GetProperty(move).GetProperty("puts").GetInt32());
            Assert.True(r.GetProperty(move).GetProperty("reverted").GetBoolean());
        }
        Assert.False(r.GetProperty("moveThursday").GetProperty("reverted").GetBoolean()); // a weekday works as before
        Assert.Equal(new[] { "2026-12-25", "2026-12-24" }, r.GetProperty("pins").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact]
    public void AC7_the_month_view_applies_the_rule_to_its_own_grid()
    {
        if (Smoke("month") is not { } r || Smoke("monthClosed") is not { } closed) { return; }
        Assert.DoesNotContain("2026-12-12", Columns(r, "first")); // the current week has no weekend visit
        Assert.Contains("2026-12-19", Columns(r, "month"));
        Assert.Contains(Cards(r, "month"), c => c.Contains("1 ziyaret", StringComparison.Ordinal));
        Assert.False(r.GetProperty("week").GetProperty("weekends").GetBoolean());

        Assert.DoesNotContain("2026-12-19", Columns(closed, "month"));
        Assert.Single(Cards(closed, "month"));
    }

    [Fact]
    public void AC7_a_month_that_starts_on_a_saturday_reads_and_shows_that_saturday()
    {
        // with the weekend closed the calendar starts this month on Monday 3 August: 1 August is not even in its range
        if (Smoke("monthStartsOnSaturday") is not { } r) { return; }
        Assert.Contains("2026-08-01", Columns(r, "month"));
        Assert.Single(Cards(r, "month"));
        Assert.Contains("from=2026-07-27&to=2026-09-06", r.GetProperty("reads").EnumerateArray().Select(x => x.GetString()));
    }

    [Fact]
    public void The_phone_list_gets_the_weekend_tabs_by_the_same_rule()
    {
        if (Smoke("list") is not { } r || Smoke("listWeekday") is not { } weekday) { return; }
        Assert.Equal(FullWeek, Tabs(r, "first"));
        Assert.Contains("Dr. " + Saturday, r.GetProperty("saturday").GetProperty("html").GetString());
        Assert.Equal(NextWorkWeek, Tabs(r, "next"));
        Assert.Equal(WorkWeek, Tabs(weekday, "first"));
    }

    [Fact]
    public void The_range_title_ends_on_sunday_while_the_weekend_is_open()
    {
        if (Smoke("weekendVisit") is not { } r || Smoke("weekdayOnly") is not { } weekday || Smoke("list") is not { } list) { return; }
        string Title(JsonElement x, string shot) => x.GetProperty(shot).GetProperty("title").GetString()!;
        Assert.Equal("21 Ara – 27 Ara 2026", Title(r, "first"));
        Assert.Equal("28 Ara – 1 Oca 2027", Title(r, "next")); // closed: Friday, as before
        Assert.Equal("21 Ara – 25 Ara 2026", Title(weekday, "first"));
        Assert.Equal("21 Ara – 27 Ara 2026", Title(list, "first"));
        Assert.Equal("28 Ara – 1 Oca 2027", Title(list, "next"));
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static string[] Strings(JsonElement r, string shot, string name)
        => r.GetProperty(shot).GetProperty(name).EnumerateArray().Select(x => x.GetString()!).ToArray();

    private static string[] Columns(JsonElement r, string shot) => Strings(r, shot, "columns");

    private static string[] Cards(JsonElement r, string shot) => Strings(r, shot, "cards");

    private static string[] Tabs(JsonElement r, string shot) => Strings(r, shot, "tabs");

    private static string Crm() => Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM").Replace("\\", "/");

    private static JsonElement? Smoke(string scenario)
    {
        var smoke = Path.Combine(Path.GetDirectoryName(WebRoot())!, "Diten.Web.Tests", "Js", "vw-w4-fix-i-weekend-smoke.js").Replace("\\", "/");
        return RunNode($"process.argv[2] = '{Crm()}'; process.argv[3] = '{scenario}'; require('{smoke}');");
    }

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }

    private static JsonElement? RunNode(string code)
    {
        var temp = Path.Combine(Path.GetTempPath(), "vw4i-" + Guid.NewGuid().ToString("N") + ".js");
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
            return JsonDocument.Parse(output).RootElement;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // no Node on this machine (the sibling tests' rule)
        }
        finally
        {
            File.Delete(temp);
        }
    }
}
