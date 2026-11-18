using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Models.Warehouse;
using Diten.Web.Tests.Traceability;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0180 DL-4 — localization and the explicit layout of the wave screens, measured on the real files (pack §9, §11; AC-39, AC-41; tenant
/// module → 7 languages):
/// <list type="bullet">
/// <item>each screen family has the SAME key set in en, tr, fr, es, zh, ar, ru; no value is empty, none of the six repeats the English text,
/// the format holes match;</item>
/// <item>every key a view, a controller or a script reads is in all seven — the scripts' literal <c>W('…')</c> keys and their enumerated
/// <c>W(`Prefix.${…}`)</c> families, the error text of every code (<see cref="WaveErrorMessages.AllKeys"/>) and of every exception kind;</item>
/// <item>action texts are Title Case in English;</item>
/// <item>AC-39: every page view names the tenant shell itself; no partial sets a layout.</item>
/// </list>
/// </summary>
public sealed class WavePlanningL10nAndHelpTests
{
    private static readonly string Web = TraceViewRenderer.WebRoot;
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    // (view folder, resource marker) — one row per screen family
    private static readonly (string Folder, string Marker)[] FamilyList =
    [
        ("Waves", "WavesIndex"),
        ("Waves", "WavesDetails"),
        ("WavePlanner", "WavePlannerIndex"),
        ("WaveExceptions", "WaveExceptionsIndex")
    ];

    public static TheoryData<string, string> Families
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var (folder, marker) in FamilyList) data.Add(folder, marker);
            return data;
        }
    }

    // The enumerations the scripts and views read by prefix (the service's enum values, draft §3).
    private static readonly IReadOnlyDictionary<string, string[]> Enumerations = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["Wave.Status."] = [.. WaveProxy.Statuses],
        ["Wave.Type."] = [.. WaveProxy.WaveTypes],
        ["Wave.LimitWarning."] = ["MaxOrders", "MaxLines"],
        ["Planner.Ineligible."] = ["AllocationPending"],
        ["WaveException.Status."] = [.. WaveProxy.ExceptionStatuses],
        ["WaveException.Kind."] = [.. WaveProxy.ExceptionKinds],
        ["WaveException.Meaning."] = [.. WaveProxy.ExceptionKinds],
        ["WaveException.Action."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.ActionHint."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.Saved."] = [.. WaveProxy.ExceptionActions],
        ["WaveException.Resolution."] = [.. WaveProxy.ExceptionActions, "SystemCleared"],
        ["Wave.OrderState."] = ["Planned", "Issued", "Withdrawn", "Excluded", "Removed", "OrderCancelled"],
        ["Wave.TaskStatus."] = ["Open", "InProgress", "Completed", "Cancelled"],
        ["Wave.Event."] =
        [
            "Created", "Updated", "OrdersAdded", "OrdersRemoved", "Cancelled", "ReleaseStarted", "Released", "ReleaseAborted", "OrderExcluded", "PickingStarted",
            "RemainingRecalled", "OrderWithdrawn", "OrderMoved", "OrderCancelledUpstream", "Completed", "PartiallyCompleted", "ExceptionRaised", "ExceptionResolved",
            "ExceptionIgnored", "ExceptionCleared"
        ]
    };

    // Keys a script builds from two variables (`${prefix}${value}`) — the scan cannot see them, so the family must carry them by name.
    private static readonly IReadOnlyDictionary<string, string[]> Composed = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["WavesDetails"] =
        [
            "Wave.PickStatus.NotStarted", "Wave.PickStatus.InProgress", "Wave.PickStatus.Done", "Wave.PackStatus.Pending", "Wave.PackStatus.Packed",
            "Wave.ShipStatus.Pending", "Wave.ShipStatus.ReadyToShip", "Wave.ShipStatus.Shipped"
        ]
    };

    private static Dictionary<string, string> Rows(string path) =>
        XDocument.Load(path).Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static Dictionary<string, Dictionary<string, string>> Family(string folder, string marker) =>
        Languages.ToDictionary(l => l, l => Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", folder, $"{marker}.{l}.resx")));

    /// <summary>A value that is only numbers, units, percent signs or placeholders may equal the English one.</summary>
    private static bool Neutral(string value) => Regex.IsMatch(value, @"^[\d{}\s:/.,–\-%]*$");

    /// <summary>The files whose words a family carries.</summary>
    private static IEnumerable<string> Sources(string marker)
    {
        var views = Path.Combine(Web, "Views", "Warehouse");
        var js = Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse");
        return marker switch
        {
            "WavesIndex" => Directory.GetFiles(Path.Combine(views, "Waves"), "*.cshtml").Where(f => !f.EndsWith("Details.cshtml", StringComparison.Ordinal))
                .Append(Path.Combine(js, "Waves", "index.js")).Append(Path.Combine(Web, "Controllers", "WavesController.cs")),
            "WavesDetails" => [Path.Combine(views, "Waves", "Details.cshtml"), Path.Combine(js, "Waves", "details.js")],
            "WavePlannerIndex" => Directory.GetFiles(Path.Combine(views, "WavePlanner"), "*.cshtml")
                .Append(Path.Combine(js, "WavePlanner", "index.js")).Append(Path.Combine(js, "WavePlanner", "planner.js"))
                .Append(Path.Combine(Web, "Controllers", "WavePlannerController.cs")),
            "WaveExceptionsIndex" => Directory.GetFiles(Path.Combine(views, "WaveExceptions"), "*.cshtml")
                .Append(Path.Combine(js, "WaveExceptions", "index.js")).Append(Path.Combine(Web, "Controllers", "WaveExceptionsController.cs")),
            _ => throw new ArgumentOutOfRangeException(nameof(marker), marker, "unknown family")
        };
    }

    private static List<string> UsedKeys(string marker)
    {
        var keys = new List<string>(Composed.GetValueOrDefault(marker) ?? []);
        foreach (var file in Sources(marker))
        {
            var text = File.ReadAllText(file);
            keys.AddRange(Regex.Matches(text, @"(?<!Shared)Localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"_localizer\[""([^""]+)""\]").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"""((?:Wave|Planner|WaveException)\.Saved\.\w+)""").Select(m => m.Groups[1].Value));
            keys.AddRange(Regex.Matches(text, @"\bW\('([^']+)'\)").Select(m => m.Groups[1].Value));
            foreach (Match prefix in Regex.Matches(text, @"(?:\bW\(`|[Ll]ocalizer\["")([A-Za-z.]+\.)(?:\$\{|""\s*\+)"))
            {
                Assert.True(Enumerations.TryGetValue(prefix.Groups[1].Value, out var values), $"{file}: enumerated prefix {prefix.Groups[1].Value} is not known to this test");
                keys.AddRange(values!.Select(v => prefix.Groups[1].Value + v));
            }
        }

        return keys.Distinct(StringComparer.Ordinal).ToList();
    }

    /// <summary>S-41: delete one key from a family's <c>ru</c> file → red.</summary>
    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_the_family_has_one_key_set_in_all_seven_languages_and_no_english_left_behind(string folder, string marker)
    {
        var family = Family(folder, marker);
        var en = family["en"];
        Assert.True(en.Count > 90, $"{marker}: only {en.Count} keys");
        foreach (var lang in Languages)
        {
            Assert.Equal(en.Keys.Order(StringComparer.Ordinal), family[lang].Keys.Order(StringComparer.Ordinal));
            Assert.All(family[lang], kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), $"{lang}: {kv.Key} is empty"));
            if (lang == "en") continue;
            var same = family[lang].Where(kv => kv.Value == en[kv.Key] && !Neutral(kv.Value)).Select(kv => kv.Key).ToList();
            Assert.True(same.Count == 0, $"{lang} repeats the English text: {string.Join(", ", same)}");
        }

        foreach (var (key, value) in en)
        {
            var holes = Regex.Matches(value, @"\{\d\}").Select(m => m.Value).Order().ToList();
            foreach (var lang in Languages) Assert.Equal(holes, Regex.Matches(family[lang][key], @"\{\d\}").Select(m => m.Value).Order().ToList());
        }
    }

    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_every_key_a_view_a_controller_or_a_script_reads_is_there_with_every_error_text(string folder, string marker)
    {
        var family = Family(folder, marker);
        var used = UsedKeys(marker);
        Assert.True(used.Count > 40, $"{marker}: only {used.Count} keys read — the scan is broken");
        foreach (var lang in Languages)
        {
            var missing = used.Concat(WaveErrorMessages.AllKeys).Distinct().Where(k => !family[lang].ContainsKey(k)).ToList();
            Assert.True(missing.Count == 0, $"{marker}.{lang} lacks: {string.Join(", ", missing)}");
        }
    }

    /// <summary>The screens say what the pack says (§8.12, §8.15): the two sentences every screen owes its reader, word for word in Turkish.</summary>
    [Theory]
    [MemberData(nameof(Families))]
    public void AC41_the_conflict_and_the_unreachable_sentences_are_the_packs(string folder, string marker)
    {
        var tr = Family(folder, marker)["tr"];
        Assert.Equal("Kayıt değişti, yenileyin.", tr["Wave.Error.WAVE_CONFLICT"]);
        Assert.Equal("Kayıt değişti, yenileyin.", tr["Wave.Error.Conflict"]);
        Assert.Equal("Stok servisine ulaşılamadı.", tr["Wave.Error.ServiceUnavailable"]);
        Assert.Equal("Stok servisine ulaşılamadı.", tr["Wave.Error.WAVE_INVENTORY_UNAVAILABLE"]);
        Assert.Contains("Yöneticinizden yetki isteyin", tr["Wave.Error.NoPermission"], StringComparison.Ordinal);
    }

    [Fact]
    public void AC41_action_texts_are_title_case_in_english()
    {
        foreach (var (folder, marker) in FamilyList)
        {
            foreach (var (key, value) in Family(folder, marker)["en"].Where(kv => kv.Key.Contains(".Action.", StringComparison.Ordinal)))
            {
                var words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(w => w.Length > 2 && char.IsLetter(w[0]));
                Assert.All(words, w => Assert.True(char.IsUpper(w[0]), $"{marker}: {key} = \"{value}\" is not Title Case"));
            }
        }
    }

    /// <summary>S-39: remove the <c>Layout</c> line from <c>Waves/Index.cshtml</c> → red.</summary>
    [Fact]
    public void AC39_every_page_view_names_the_tenant_shell_explicitly_and_the_partials_set_no_layout()
    {
        var folders = FamilyList.Select(f => f.Folder).Distinct().ToList();
        var files = folders.SelectMany(folder => Directory.GetFiles(Path.Combine(Web, "Views", "Warehouse", folder), "*.cshtml")).ToList();
        var pages = files.Where(f => !Path.GetFileName(f).StartsWith('_')).Select(f => Path.GetFileName(Path.GetDirectoryName(f)) + "/" + Path.GetFileName(f))
            .Order(StringComparer.Ordinal).ToList();
        Assert.Equal(ExpectedPages.Where(p => folders.Contains(p.Split('/')[0])).Order(StringComparer.Ordinal), pages);
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            // a partial that set a layout would draw the shell a second time inside the page (the MOD-0178 AC-21 rule)
            if (Path.GetFileName(file).StartsWith('_')) Assert.DoesNotMatch(@"\bLayout\s*=", source);
            else Assert.True(Regex.IsMatch(source, @"^\s*Layout = ""_LayoutTenantShell"";", RegexOptions.Multiline), $"{Path.GetFileName(file)} does not name the tenant shell");
        }
    }

    private static readonly string[] ExpectedPages = ["Waves/Details.cshtml", "Waves/Index.cshtml", "WavePlanner/Index.cshtml", "WaveExceptions/Index.cshtml"];
}
