using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// MOD-0149-FU02 DL-4, AC-32 / S-5 (Web half): the CRM Accounts and Contacts lists show the scoped
/// <c>unfilteredTotal</c> as the DataTables "total" (<c>recordsTotal</c>), not the filtered <c>total</c>. Measured on the
/// shipped <c>index.js</c>: the script is loaded in Node, <c>init()</c> runs against stubs, and the real
/// <c>ajax.dataFilter</c> handed to <c>DitenDataTable.createCrudTable</c> reshapes a fake list response.
/// </summary>
public sealed class AccountsIndexTotalsTests
{
    [Theory]
    [InlineData("Accounts")]
    [InlineData("Contacts")]
    public void Records_total_is_the_scoped_unfiltered_total(string screen)
    {
        var output = CrmListScriptHarness.Run(screen, """
            options.ajax.data({ draw: 7, start: 0, length: 25, search: { value: '' } });
            const page = JSON.parse(options.ajax.dataFilter(JSON.stringify({
              succeeded: true,
              data: { items: [{ id: 'a' }, { id: 'b' }, { id: 'c' }], total: 3, unfilteredTotal: 12, page: 1, pageSize: 25,
                      visibility: { territoryStatus: 'assigned', companyScope: 'none', countries: [] } }
            })));
            console.log(JSON.stringify(page));
            """);

        using var json = JsonDocument.Parse(output);
        var page = json.RootElement;
        Assert.Equal(12, page.GetProperty("recordsTotal").GetInt32());     // scoped unfilteredTotal (AC-32)
        Assert.Equal(3, page.GetProperty("recordsFiltered").GetInt32());   // filtered total stays the filtered count
        Assert.Equal(7, page.GetProperty("draw").GetInt32());              // the in-flight draw token is echoed back
        Assert.Equal(3, page.GetProperty("data").GetArrayLength());
    }
}

/// <summary>
/// Loads <c>wwwroot/assets/js/CRM/{Accounts|Contacts}/index.js</c> in Node with DOM / DataTables stubs, runs
/// <c>init()</c>, captures the options passed to <c>window.DitenDataTable.createCrudTable</c> as <c>options</c> and the
/// list object as <c>list</c>, then runs the given test body. The banner element (<c>{screen}VisibilityBanner</c>) is a
/// stub with a real class set; its text holder is reachable as <c>bannerText</c>. Missing Node fails the test (the
/// JavaScript/*NodeTests convention), it never skips silently.
/// </summary>
internal static class CrmListScriptHarness
{
    public const string NoTerritoryProbe = "L10N:VisibilityNoTerritory";
    public const string TenantWideProbe = "L10N:VisibilityTenantWide";

    public static string Run(string screen, string body, bool withBannerL10n = true)
    {
        var script = ScriptPath(screen).Replace("\\", "/");
        var root = screen == "Accounts" ? "AccountsList" : "ContactsList";
        var table = screen == "Accounts" ? ".datatables-accounts" : ".datatables-contacts";
        var bannerId = screen == "Accounts" ? "accountsVisibilityBanner" : "contactsVisibilityBanner";
        var l10n = withBannerL10n
            ? $"{{ Search: 'L10N:Search', VisibilityNoTerritory: '{NoTerritoryProbe}', VisibilityTenantWide: '{TenantWideProbe}' }}"
            : "{ Search: 'L10N:Search' }";

        var code = $$"""
            const fs = require('fs');
            const makeEl = (id, initial) => {
              const classes = new Set(initial || []);
              const el = { id, dataset: {}, textContent: '', children: {},
                classList: {
                  add: (...c) => c.forEach((x) => classes.add(x)),
                  remove: (...c) => c.forEach((x) => classes.delete(x)),
                  toggle: (c, force) => { const on = force === undefined ? !classes.has(c) : !!force; if (on) classes.add(c); else classes.delete(c); return on; },
                  contains: (c) => classes.has(c)
                },
                setAttribute() {}, getAttribute() { return null; }, addEventListener() {},
                querySelector: (sel) => el.children[sel] || null, querySelectorAll: () => [] };
              return el;
            };
            const banner = makeEl('{{bannerId}}', ['alert', 'alert-primary', 'd-none', 'mb-3']);
            const bannerText = makeEl('bannerText');
            banner.children['[data-visibility-banner-text]'] = bannerText;
            const tableEl = makeEl('table');
            const nodes = { '{{bannerId}}': banner };
            let options = null;
            global.window = {
              API: { crm: 'http://gateway.test' },
              L10n: {{l10n}},
              DitenDataTable: { createCrudTable: (o) => { options = o; return { on() {} }; } },
              // Shared table helpers the option object is built with (export button set etc.) — inert here.
              DtDefaults: new Proxy({}, { get: () => () => [] }),
              location: { href: '' }
            };
            global.document = {
              querySelector: (sel) => (sel === '{{table}}' ? tableEl : null),
              querySelectorAll: () => [],
              getElementById: (id) => nodes[id] || null,
              addEventListener() {}
            };
            const source = fs.readFileSync('{{script}}', 'utf8');
            const list = new Function(source + '\n;return {{root}};')();
            const shown = () => ({ hidden: banner.classList.contains('d-none'), text: bannerText.textContent });
            const respond = (visibility) => {
              const data = { items: [], total: 0, unfilteredTotal: 0, page: 1, pageSize: 25 };
              if (visibility !== undefined) data.visibility = visibility;
              options.ajax.dataFilter(JSON.stringify({ succeeded: true, data }));
              return shown();
            };
            (async () => {
              list.init();
              for (let i = 0; i < 5 && !options; i++) await new Promise((r) => setImmediate(r));
              if (!options) throw new Error('createCrudTable was never called');
            {{body}}
            })().catch((e) => { console.error(e && e.stack || e); process.exit(1); });
            """;
        return RunNode(code);
    }

    public static string ScriptPath(string screen) =>
        Path.Combine(WebRoot(), "wwwroot", "assets", "js", "CRM", screen, "index.js");

    public static string WebRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web", "Diten.Web.csproj"))) dir = dir.Parent;
        return Path.Combine(dir?.FullName ?? throw new DirectoryNotFoundException("repo root not found"), "frontend", "Diten.Web");
    }

    private static string RunNode(string code)
    {
        var temp = Path.Combine(Path.GetTempPath(), "crm-list-" + Guid.NewGuid().ToString("N") + ".js");
        File.WriteAllText(temp, code, new UTF8Encoding(false));
        try
        {
            using var process = Process.Start(new ProcessStartInfo("node", "\"" + temp + "\"")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, StandardOutputEncoding = Encoding.UTF8
            }) ?? throw new InvalidOperationException("node could not be started");
            var error = process.StandardError.ReadToEndAsync();
            var output = process.StandardOutput.ReadToEnd();
            Assert.True(process.WaitForExit(30000), "node timed out");
            Assert.True(process.ExitCode == 0, error.Result);
            return output;
        }
        finally
        {
            File.Delete(temp);
        }
    }
}
