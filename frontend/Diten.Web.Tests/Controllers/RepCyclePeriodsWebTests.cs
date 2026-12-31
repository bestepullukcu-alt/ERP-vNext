using System.Diagnostics;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.Web.Controllers.CRM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0155-FU10 DL-3 (K-FU10-15, K-FU10-19; AC-30) — Visit Planning reads the periods from the rep's own CRM endpoint and
/// has no country field. The REAL <c>new-plan.js</c> (Js/new-plan-smoke.js) and <c>form.js</c> (inline below) run in Node;
/// without Node the text and controller assertions stand alone.
/// </summary>
public sealed class RepCyclePeriodsWebTests
{
    private const string GatewayUrl = "http://gateway.test";

    [Fact]
    public async Task Period_proxy_calls_the_visit_plan_path()
    {
        var (gateway, controller) = Arrange("crm.visit-plan.read");
        await controller.CyclePeriods(default);
        Assert.Equal([$"{GatewayUrl}/api/crm/visit-plan/cycle-periods"], gateway.Requests);

        var (silent, denied) = Arrange();
        Assert.Equal(403, ((ObjectResult)await denied.CyclePeriods(default)).StatusCode);
        Assert.Empty(silent.Requests);
    }

    [Fact]
    public void No_scope_options_proxy()
    {
        Assert.Null(typeof(VisitPlanningController).GetMethod("ScopeOptions"));
        var source = File.ReadAllText(Path.Combine(WebRoot(), "Controllers", "CRM", "VisitPlanningController.cs"));
        Assert.DoesNotContain("scope-options", source);
        Assert.DoesNotContain("/api/crm/cycle-periods", source);
    }

    [Fact]
    public void Planning_scripts_and_views_carry_no_country()
    {
        var scripts = Directory.GetFiles(ScriptDir(), "*.js", SearchOption.AllDirectories);
        Assert.True(scripts.Length > 5, "the planning scripts were not found");
        Assert.All(scripts, path =>
        {
            var js = File.ReadAllText(path);
            foreach (var gone in new[] { "/scope-options", "scopeType", "countryScope" })
            {
                Assert.False(js.Contains(gone, StringComparison.OrdinalIgnoreCase), $"{Path.GetFileName(path)}: {gone}");
            }
        });

        foreach (var name in new[] { "_NewPlanDrawer.cshtml", "_Form.cshtml" })
        {
            var view = View(name);
            foreach (var gone in new[] { "vp-country", "vp-np-country", "Localizer[\"Country\"]", "CountrySelfHint", "SelectCountryFirst" })
            {
                Assert.False(view.Contains(gone, StringComparison.Ordinal), $"{name}: {gone}");
            }
        }

        // the period field itself is open from the start
        Assert.DoesNotContain("disabled", Regex.Match(View("_Form.cshtml"), "<select id=\"vp-period\"[^>]*>").Value);
    }

    [Fact]
    public void Edit_form_lists_periods_without_a_country()
    {
        var js = File.ReadAllText(Path.Combine(ScriptDir(), "form.js"));
        Assert.DoesNotContain("vp-country", js);
        Assert.Contains("renderPeriods();", js);

        if (RunForm("edit") is not { } edit) { return; }
        Assert.Equal(["", "p1", "p2", "p3"], Strings(edit.GetProperty("offered")));
        Assert.Equal("p2", edit.GetProperty("selected").GetString());   // the plan's own (closed) period is shown
        Assert.False(edit.GetProperty("disabled").GetBoolean());
        Assert.NotEqual(0, edit.GetProperty("weeks").GetInt32());
        Assert.DoesNotContain(Strings(edit.GetProperty("calls")), c => c.Contains("scope-options", StringComparison.Ordinal));

        var create = RunForm("create")!.Value;
        Assert.Equal(["", "p1", "p2", "p3"], Strings(create.GetProperty("offered")));
        Assert.Equal(string.Empty, create.GetProperty("selected").GetString());
        Assert.False(create.GetProperty("disabled").GetBoolean());
    }

    [Theory]
    [InlineData("single", "p1")]   // exactly one open period covers today
    [InlineData("several", "")]    // two cover it: it may be another country's
    [InlineData("future", "")]     // none has begun
    public void New_plan_preselects_only_a_single_current_period(string scenario, string selected)
    {
        if (RunDrawer(scenario) is not { } r) { return; }
        var before = r.GetProperty("before");
        var chosen = selected.Length > 0;

        Assert.Equal(selected, before.GetProperty("selected").GetString());
        Assert.Equal(!chosen, before.GetProperty("blankFirst").GetBoolean());
        Assert.Equal(chosen, before.GetProperty("hintShown").GetBoolean());
        Assert.Equal(!chosen, before.GetProperty("saveDisabled").GetBoolean());
        Assert.DoesNotContain(Strings(r.GetProperty("calls")), c => c.Contains("scope-options", StringComparison.Ordinal));

        // the person's own choice opens the button; "active period selected" is not said about it
        var picked = r.GetProperty("picked");
        Assert.Equal(Strings(before.GetProperty("offered"))[^1], picked.GetProperty("selected").GetString());
        Assert.False(picked.GetProperty("saveDisabled").GetBoolean());
        Assert.False(picked.GetProperty("hintShown").GetBoolean());
    }

    [Fact]
    public void Option_label_carries_name_and_code()
    {
        if (RunDrawer("several") is not { } drawer) { return; }
        // two periods of the same name (two countries) stay apart
        Assert.Equal(["Dönem (K-p1)", "Dönem (K-p2)", "Dönem (K-p3)"], Strings(drawer.GetProperty("before").GetProperty("labels")));

        var form = RunForm("create")!.Value;
        Assert.Equal(["", "Dönem (K-p1)", "Dönem (K-p2)", "K-p3"], Strings(form.GetProperty("labels"))); // no name → the code once
    }

    // ── Node ────────────────────────────────────────────────────────────────────────────────────────────────────

    private static JsonElement? RunDrawer(string scenario)
        => Node(Path.Combine(WebRoot(), "..", "Diten.Web.Tests", "Js", "new-plan-smoke.js"), ScriptDir().Replace("\\", "/"), scenario);

    private static JsonElement? RunForm(string mode) => Node("-e", FormSmoke, ScriptDir().Replace("\\", "/"), mode);

    /// <summary>The real form.js over a fake document: three periods without any scope field, a saved plan on the closed one.</summary>
    private const string FormSmoke = """
        const [dir, mode] = process.argv.slice(1);
        const nodes = {};
        const mk = id => {
          let kids = [];
          const n = { id, value: '', disabled: false, dataset: {}, textContent: '', classList: { add() {}, remove() {} },
            addEventListener() {}, querySelectorAll: () => [], appendChild(o) { kids.push(o); } };
          Object.defineProperty(n, 'options', { get: () => kids });
          Object.defineProperty(n, 'innerHTML', { get: () => '', set: v => {
            kids = [...v.matchAll(/<option value="([^"]*)">([^<]*)<\/option>/g)].map(m => ({ value: m[1], textContent: m[2] }));
            n.value = kids.length ? kids[0].value : ''; } });
          return n;
        };
        const el = id => nodes[id] || (nodes[id] = mk(id));
        el('visit-planning-form').dataset = { mode, sessionId: mode === 'edit' ? 's1' : '' };
        global.document = { getElementById: el, createElement: () => ({ value: '', textContent: '' }), body: {} };
        const at = d => { const x = new Date(); x.setHours(0, 0, 0, 0); x.setDate(x.getDate() + d); return x.toISOString(); };
        const row = (id, name, status, from, to) => ({ cyclePeriodId: id, cycleCode: 'K-' + id, cycleName: name, cycleStatus: status, startDate: at(from), endDate: at(to) });
        const calls = [];
        global.fetch = url => {
          calls.push(url);
          let data = { items: [] };
          if (url.endsWith('/cycle-periods')) data = { items: [row('p1', 'Dönem', 'active', -10, 20), row('p2', 'Dönem', 'closed', -60, -30), row('p3', '', 'draft', 30, 60)], totalCount: 3 };
          if (url.endsWith('/sessions/s1')) data = { cyclePeriodId: 'p2', version: 3 };
          return Promise.resolve({ ok: true, status: 200, text: () => Promise.resolve(JSON.stringify({ data })) });
        };
        global.window = { L10n: {}, VisitPlanningFormat: { dayMonth: d => String(d.getDate()), isolate: s => s } };
        require(dir + '/form.js');
        (async () => {
          for (let i = 0; i < 20; i++) { await new Promise(r => setImmediate(r)); }
          const p = el('vp-period');
          process.stdout.write(JSON.stringify({ offered: p.options.map(o => o.value), labels: p.options.map(o => o.textContent),
            selected: p.value, disabled: p.disabled, weeks: el('vp-week-form').options.length, calls }));
        })();
        """;

    private static JsonElement? Node(params string[] arguments)
    {
        var start = new ProcessStartInfo("node")
        {
            RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
        };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(start)!;
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit(30000);
            Assert.True(process.ExitCode == 0 && output.Length > 0, error + output);
            var root = JsonDocument.Parse(output).RootElement.Clone();
            Assert.False(root.TryGetProperty("crash", out var crash), crash.ToString());
            return root;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return null; // Node is not on the machine
        }
    }

    // ── helpers ─────────────────────────────────────────────────────────────────────────────────────────────────

    private static string[] Strings(JsonElement array) => array.EnumerateArray().Select(x => x.GetString()!).ToArray();

    private static string View(string file) => File.ReadAllText(Path.Combine(WebRoot(), "Views", "CRM", "VisitPlanning", file));

    private static string ScriptDir() => Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", "VisitPlanning");

    private static (Gateway, VisitPlanningController) Arrange(params string[] permissions)
    {
        var gateway = new Gateway();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = GatewayUrl }).Build();
        var controller = new VisitPlanningController(new HttpClient(gateway), configuration, NullLogger<VisitPlanningController>.Instance);
        var claims = new List<Claim> { new("tenantId", Guid.NewGuid().ToString()) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
        };
        controller.Request.QueryString = new QueryString("?country=TR");
        return (gateway, controller);
    }

    private static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new InvalidOperationException("repo root not found"), "frontend", "Diten.Web");
    }

    private sealed class Gateway : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add(request.RequestUri!.ToString());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"data\":{\"items\":[],\"totalCount\":0}}", Encoding.UTF8, "application/json")
            });
        }
    }
}
