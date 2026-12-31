using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// WP-VW-W4-FIX-k — the "new plan" drawer offers only open periods and translates the server's two period refusals, on
/// the REAL <c>new-plan.js</c> (Js/new-plan-smoke.js runs it in Node), the real bridge and the real resx. Without Node the
/// C# assertions stand alone.
/// </summary>
public sealed class VwW4FixKNewPlanWebTests
{
    private const string Key = "NewPlanPeriodNotOpen";
    private static readonly string[] Cultures = ["", "en", "tr", "fr", "es", "zh", "ar", "ru"];

    // AC-8
    [Fact]
    public void The_drawer_does_not_offer_a_closed_period()
    {
        if (Smoke("offer") is not { } r) { return; }
        var offered = Strings(r.GetProperty("before").GetProperty("offered"));

        Assert.DoesNotContain("closed", offered);
        Assert.DoesNotContain("ended", offered);
        Assert.Equal(new[] { "active", "draft", "future", "lastday" }, offered.OrderBy(x => x, StringComparer.Ordinal));
    }

    // AC-9
    [Theory]
    [InlineData("notfound")]
    [InlineData("notopen")]
    public void The_drawer_translates_a_refused_period_and_reloads(string scenario)
    {
        if (Smoke(scenario) is not { } r) { return; }
        var before = r.GetProperty("before");
        var after = r.GetProperty("after");

        Assert.Equal("p1", before.GetProperty("selected").GetString());
        Assert.False(before.GetProperty("saveDisabled").GetBoolean());

        // one clear sentence, never the raw code
        Assert.True(after.GetProperty("errorShown").GetBoolean());
        Assert.Equal(Resx("tr")[Key], after.GetProperty("error").GetString());

        // the periods are read again: the refused one is gone. The next one has not begun, so it is offered but not chosen
        // for the person (MOD-0155-FU10 DL-3) and the save button waits for a choice
        Assert.Equal(1, before.GetProperty("periodReads").GetInt32());
        Assert.Equal(2, after.GetProperty("periodReads").GetInt32());
        Assert.Equal(new[] { "p2" }, Strings(after.GetProperty("offered")));
        Assert.Equal(string.Empty, after.GetProperty("selected").GetString());
        Assert.True(after.GetProperty("saveDisabled").GetBoolean());

        // the drawer stays open and nobody is sent away
        Assert.Equal((1, 0), (r.GetProperty("shown").GetInt32(), r.GetProperty("hidden").GetInt32()));
        Assert.Equal(JsonValueKind.Null, r.GetProperty("assigned").ValueKind);
        Assert.False(after.GetProperty("existsShown").GetBoolean());
    }

    [Fact]
    public void An_existing_plan_and_any_other_refusal_answer_as_before()
    {
        if (Smoke("exists") is not { } exists) { return; }
        Assert.True(exists.GetProperty("after").GetProperty("existsShown").GetBoolean());
        Assert.False(exists.GetProperty("after").GetProperty("errorShown").GetBoolean());
        Assert.Equal("/CRM/VisitPlanning/Details/plan-1", exists.GetProperty("goto").GetString());
        Assert.Equal(1, exists.GetProperty("after").GetProperty("periodReads").GetInt32());

        var other = Smoke("other")!.Value.GetProperty("after");
        Assert.Equal("invalid_week · Some other refusal.", other.GetProperty("error").GetString());
        Assert.Equal(1, other.GetProperty("periodReads").GetInt32());
    }

    // E4 F-2: the refusal stays on the screen until the person makes another choice, then it goes
    [Theory]
    [InlineData("other", "vp-np-period")]
    [InlineData("notopen", "vp-np-period")]
    [InlineData("notfound", "vp-np-period")]
    [InlineData("other", "vp-np-week")]
    public void Another_choice_clears_the_refusal(string scenario, string select)
    {
        if (Smoke(scenario, select) is not { } r) { return; }
        Assert.True(r.GetProperty("after").GetProperty("errorShown").GetBoolean());

        var chosen = r.GetProperty("chosen");
        Assert.False(chosen.GetProperty("errorShown").GetBoolean());
        Assert.Equal(string.Empty, chosen.GetProperty("error").GetString());
        Assert.False(chosen.GetProperty("saveDisabled").GetBoolean());
        Assert.Equal(r.GetProperty("after").GetProperty("periodReads").GetInt32(), chosen.GetProperty("periodReads").GetInt32());
    }

    // AC-10 (with the existing key-parity tests)
    [Fact]
    public void The_refused_period_text_is_on_the_bridge_and_in_every_language()
    {
        Assert.Contains($"{Key} = Localizer[\"{Key}\"].Value",
            File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", "VisitPlanning", "_IndexL10n.cshtml")));

        var texts = Cultures.ToDictionary(c => c, c => Resx(c).GetValueOrDefault(Key) ?? string.Empty);
        Assert.All(texts, t => Assert.False(string.IsNullOrWhiteSpace(t.Value), $"'{t.Key}'"));
        Assert.Equal("Bu dönem kapanmış ya da bitmiş. Başka bir dönem seçin.", texts["tr"]);
        Assert.Equal(texts["en"], texts[""]);
        Assert.Equal(7, texts.Values.Distinct(StringComparer.Ordinal).Count()); // seven languages, no copied text
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static string[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString()!).ToArray();

    /// <summary>Runs the smoke with the Turkish texts; null when Node is not on the machine.</summary>
    private static JsonElement? Smoke(string scenario, string select = "vp-np-period")
    {
        var smoke = Path.Combine(WebRoot(), "..", "Diten.Web.Tests", "Js", "new-plan-smoke.js");
        var scripts = Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", "VisitPlanning").Replace("\\", "/");
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
        };
        // the drawer's own texts only: the whole resx is longer than a Windows command line may be
        var texts = Resx("tr").Where(t => t.Key is Key or "WeekNumberLabel").ToDictionary(t => t.Key, t => t.Value);
        foreach (var argument in new[] { smoke, scripts, scenario, JsonSerializer.Serialize(texts), select })
        {
            start.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000);
            Assert.True(process.ExitCode == 0, error);
            var root = JsonDocument.Parse(output).RootElement.Clone();
            Assert.False(root.TryGetProperty("crash", out var crash), crash.ToString());
            return root;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }

    private static Dictionary<string, string> Resx(string culture)
        => XDocument.Load(Path.Combine(WebRoot(), "Resources", "Views", "CRM", "VisitPlanning",
                "VisitPlanningIndex" + (culture.Length == 0 ? "" : "." + culture) + ".resx"))
            .Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty, StringComparer.Ordinal);

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }
}
