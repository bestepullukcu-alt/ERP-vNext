using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Text.RegularExpressions;
using Diten.Web;
using Diten.Web.Controllers.CRM;
using Diten.Web.Models.CRM;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using AccountIndex = Diten.Web.Views.CRM.Accounts.AccountIndex;

namespace Diten.Web.Tests.Controllers;

/// <summary>
/// CRM-ACC-LBL — the Accounts screens show account type / status as the label in the UI language
/// (<c>attributes.label_&lt;lang&gt;</c>, else the value's label), never the raw code; an unknown code or an unavailable
/// reference set falls back to the code. Measured on the production code: the shared option builder, the REAL
/// <see cref="AccountsController"/> (<c>/lookups</c> + <c>Details</c>) and the list / details scripts as shipped.
/// </summary>
public sealed class AccountReferenceLabelsTests
{
    private const string Gateway = "http://gateway.test";
    private const string Tenant = "97c50000-0000-0000-0000-000000000001";
    private static readonly Guid AccountId = Guid.Parse("a0000000-0000-0000-0000-0000000000a1");

    /// <summary>"pharmacy" carries label_tr; "clinic" has only its main label; "archived" is inactive (never offered).</summary>
    private const string AccountTypeValues =
        """{"isSuccessful":true,"data":{"setCode":"account-type","versionNumber":1,"items":[""" +
        """{"code":"pharmacy","label":"Pharmacy","isActive":true,"sortOrder":1,"attributes":{"label_tr":"Eczane"}},""" +
        """{"code":"clinic","label":"Clinic","isActive":true,"sortOrder":1}]}}""";

    private const string AccountStatusValues =
        """{"isSuccessful":true,"data":{"setCode":"account-status","versionNumber":1,"items":[""" +
        """{"code":"active","label":"Active","isActive":true,"sortOrder":1,"attributes":{"label_tr":"Aktif"}},""" +
        """{"code":"archived","label":"Archived","isActive":false,"sortOrder":2,"attributes":{"label_tr":"Arşiv"}}]}}""";

    // ============================================================ a) / b) the one option builder

    [Fact]
    public void A_value_with_label_tr_is_Turkish_in_tr_and_the_main_label_in_en()
    {
        var items = Items(AccountTypeValues);

        var tr = ReferenceOptionLabels.ToOptions(items, CultureInfo.GetCultureInfo("tr-TR"));
        var en = ReferenceOptionLabels.ToOptions(items, CultureInfo.GetCultureInfo("en-US"));

        Assert.Equal("Eczane", tr.Single(o => o.Value == "pharmacy").Text);
        Assert.Equal("Pharmacy", en.Single(o => o.Value == "pharmacy").Text);
    }

    [Fact]
    public void A_value_without_label_tr_shows_its_main_label_in_tr()
    {
        var tr = ReferenceOptionLabels.ToOptions(Items(AccountTypeValues), CultureInfo.GetCultureInfo("tr-TR"));

        Assert.Equal("Clinic", tr.Single(o => o.Value == "clinic").Text);
    }

    [Fact]
    public void Options_are_ordered_by_sort_order_then_by_the_label_in_the_ui_language()
    {
        var items = Items(AccountTypeValues);

        // Same sortOrder, so the label decides: en → Clinic < Pharmacy; with label_tr "Bir Eczane" the tr order flips
        // (Bir Eczane < Clinic) — sorting by the main label would keep clinic first.
        var flipped = Items(AccountTypeValues.Replace("\"Eczane\"", "\"Bir Eczane\"", StringComparison.Ordinal));

        Assert.Equal(["clinic", "pharmacy"], ReferenceOptionLabels.ToOptions(items, CultureInfo.GetCultureInfo("en-US")).Select(o => o.Value));
        Assert.Equal(["pharmacy", "clinic"], ReferenceOptionLabels.ToOptions(flipped, CultureInfo.GetCultureInfo("tr-TR")).Select(o => o.Value));
    }

    [Fact]
    public void An_unknown_code_or_a_missing_map_stays_the_code()
    {
        var map = ReferenceOptionLabels.ToMap([new ReferenceOptionViewModel("pharmacy", "Eczane")]);

        Assert.Equal("Eczane", ReferenceOptionLabels.LabelOf(map, "pharmacy"));
        Assert.Equal("hospital", ReferenceOptionLabels.LabelOf(map, "hospital"));
        Assert.Equal("pharmacy", ReferenceOptionLabels.LabelOf(null, "pharmacy"));
        Assert.Equal(string.Empty, ReferenceOptionLabels.LabelOf(map, null));
    }

    // ============================================================ c) /lookups on the real controller

    [Theory]
    [InlineData("tr-TR", "Eczane", "Aktif")]
    [InlineData("en-US", "Pharmacy", "Active")]
    public async Task Lookups_text_carries_the_label_in_the_ui_language(string culture, string pharmacy, string active)
    {
        using var _ = new UiCulture(culture);
        var controller = Controller(ReferenceGateway(), "crm.account.read");

        var json = JsonOf(await controller.Lookups());

        Assert.Equal(pharmacy, TextOf(json.GetProperty("accountTypes"), "pharmacy"));
        Assert.Equal("Clinic", TextOf(json.GetProperty("accountTypes"), "clinic"));
        Assert.Equal(active, TextOf(json.GetProperty("statuses"), "active"));
    }

    [Fact]
    public async Task Lookups_are_empty_not_an_error_when_the_reference_set_is_unavailable()
    {
        using var _ = new UiCulture("tr-TR");
        var controller = Controller(new RecordingGateway(_ => (HttpStatusCode.ServiceUnavailable, "{}")), "crm.account.read");

        var json = JsonOf(await controller.Lookups());

        Assert.Equal(0, json.GetProperty("accountTypes").GetArrayLength());
        Assert.Equal(0, json.GetProperty("statuses").GetArrayLength());
    }

    // ============================================================ Details (server-side) — same helper

    [Fact]
    public async Task Details_model_gives_type_and_status_labels_in_the_ui_language()
    {
        using var _ = new UiCulture("tr-TR");
        var controller = Controller(ReferenceGateway(), "crm.account.read");

        var model = OverviewOf(await controller.Details(AccountId));

        Assert.Equal("Eczane", model.AccountTypeLabel(model.Account!.AccountType));
        Assert.Equal("Aktif", model.AccountStatusLabel(model.Account.Status));
        Assert.Equal("Clinic", model.AccountTypeLabel(model.Children.Single().AccountType));
        Assert.Equal("unknown-status", model.AccountStatusLabel(model.Children.Single().Status));
    }

    [Fact]
    public async Task Details_shows_the_codes_when_the_reference_sets_are_unavailable()
    {
        using var _ = new UiCulture("tr-TR");
        var controller = Controller(ReferenceGateway(sets: (HttpStatusCode.ServiceUnavailable, "{}")), "crm.account.read");

        var model = OverviewOf(await controller.Details(AccountId));

        Assert.Equal("pharmacy", model.AccountTypeLabel(model.Account!.AccountType));
        Assert.Equal("active", model.AccountStatusLabel(model.Account.Status));
    }

    [Fact]
    public void Details_views_render_type_and_status_through_the_model_labels()
    {
        var details = File.ReadAllText(Path.Combine(AccountsViews(), "Details.cshtml"));
        var related = File.ReadAllText(Path.Combine(AccountsViews(), "_RelatedAccountsDataTable.cshtml"));
        var detailsJs = File.ReadAllText(Path.Combine(AccountsScripts(), "details.js"));

        Assert.DoesNotMatch(@">@(account|child)\.(AccountType|Status)<", details);
        Assert.Contains("@Model.AccountTypeLabel(account.AccountType)", details, StringComparison.Ordinal);
        Assert.Contains("@Model.AccountStatusLabel(account.Status)", details, StringComparison.Ordinal);
        Assert.Contains("@Model.AccountTypeLabel(child.AccountType)", details, StringComparison.Ordinal);
        Assert.Contains("@Model.AccountStatusLabel(child.Status)", details, StringComparison.Ordinal);
        Assert.Contains("relatedAccountTypeLabel = Model.AccountTypeLabel(r.RelatedAccountType)", related, StringComparison.Ordinal);
        Assert.Contains("dash(row.relatedAccountTypeLabel || row.relatedAccountType)", detailsJs, StringComparison.Ordinal);
    }

    // ============================================================ d) list script (static, the file as shipped)

    [Fact]
    public void List_shows_labels_from_the_lookups_answer_while_search_and_sort_values_stay_the_code()
    {
        var js = File.ReadAllText(Path.Combine(AccountsScripts(), "index.js"));

        // The maps come from the SAME /lookups answer that fills the filter chips (one request).
        Assert.Single(Regex.Matches(js, @"fetch\('/CRM/Accounts/lookups'"));
        var lookups = Block(js, "const loadLookupOptions");
        Assert.Contains("referenceLabels.accountType = toLabelMap(data?.accountTypes)", lookups, StringComparison.Ordinal);
        Assert.Contains("referenceLabels.status = toLabelMap(data?.statuses)", lookups, StringComparison.Ordinal);
        Assert.Matches(@"toLabelMap = \(items\)[\s\S]{0,200}item\.value[\s\S]{0,120}item\.text", js);
        // Unknown code → the code itself.
        Assert.Matches(@"const labelOf = \(map, code\) => \{[\s\S]{0,120}\|\| code;", js);

        var type = ColumnDef(js, 4);
        Assert.Contains("type === 'display' && data", type, StringComparison.Ordinal);
        Assert.Contains("labelOf(referenceLabels.accountType, data)", type, StringComparison.Ordinal);
        Assert.Contains(": (data ?? '')", type, StringComparison.Ordinal);
        Assert.DoesNotContain(">${data}<", type, StringComparison.Ordinal);

        var status = ColumnDef(js, 6);
        Assert.Contains("type === 'display' && data", status, StringComparison.Ordinal);
        Assert.Contains("labelOf(referenceLabels.status, data)", status, StringComparison.Ordinal);
        Assert.Contains("statusBadgeClass(data)", status, StringComparison.Ordinal);
        Assert.Contains(": (data ?? '')", status, StringComparison.Ordinal);
        Assert.DoesNotContain(">${data}<", status, StringComparison.Ordinal);

        // Rows drawn before the answer arrived are re-rendered from their data (no new request).
        Assert.Matches(@"await loadLookupOptions\(\);[\s\S]{0,200}api\.rows\(\)\.invalidate\('data'\)", js);
    }

    // ============================================================ helpers

    private static IReadOnlyList<PublishedValueItemModel> Items(string json)
        => JsonSerializer.Deserialize<GatewayResponse<PublishedValuesModel>>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))!
            .Data!.Items!;

    private static RecordingGateway ReferenceGateway((HttpStatusCode, string)? sets = null) => new(uri =>
    {
        if (uri.Contains("/account-type/", StringComparison.Ordinal))
            return sets ?? (HttpStatusCode.OK, AccountTypeValues);
        if (uri.Contains("/account-status/", StringComparison.Ordinal))
            return sets ?? (HttpStatusCode.OK, AccountStatusValues);
        if (uri.EndsWith($"/api/crm/accounts/{AccountId}/overview", StringComparison.Ordinal))
            return (HttpStatusCode.OK, $$$"""
                {"isSuccessful":true,"data":{
                  "account":{"id":"{{{AccountId}}}","accountName":"Merkez Eczanesi","accountCode":"A-1","accountType":"pharmacy","status":"active"},
                  "children":[{"id":"{{{Guid.NewGuid()}}}","accountName":"Şube","accountCode":"A-2","accountType":"clinic","status":"unknown-status"}]}}
                """);
        return (HttpStatusCode.NotFound, "{}");
    });

    private static AccountsController Controller(RecordingGateway gateway, params string[] permissions)
    {
        var controller = new AccountsController(new HttpClient(gateway), new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = Gateway }).Build(),
            new KeyLocalizer<SharedResource>(), new KeyLocalizer<AccountIndex>(), NullLogger<AccountsController>.Instance);
        var claims = new List<Claim> { new("tenantId", Tenant) };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
        };
        return controller;
    }

    private static AccountOverviewViewModel OverviewOf(IActionResult result)
        => Assert.IsType<AccountOverviewViewModel>(Assert.IsType<ViewResult>(result).Model);

    private static JsonElement JsonOf(IActionResult result)
        => JsonDocument.Parse(JsonSerializer.Serialize(Assert.IsType<JsonResult>(result).Value)).RootElement;

    private static string? TextOf(JsonElement options, string value)
        => options.EnumerateArray().Single(o => o.GetProperty("value").GetString() == value).GetProperty("text").GetString();

    /// <summary>The <c>{ targets: N, … }</c> column definition of the Accounts grid.</summary>
    private static string ColumnDef(string js, int target)
    {
        var match = Regex.Match(js, $@"targets: {target},[\s\S]*?\n\s*\}},?\r?\n");
        Assert.True(match.Success, $"columnDefs target {target} not found");
        return match.Value;
    }

    private static string Block(string js, string start)
    {
        var from = js.IndexOf(start, StringComparison.Ordinal);
        Assert.True(from >= 0, start);
        var to = js.IndexOf("\n    };", from, StringComparison.Ordinal);
        return js[from..to];
    }

    /// <summary>The repo root (the folder holding AGENTS.md): above the test output, else above this source file — the
    /// output may live outside the repo (<c>--artifacts-path</c>).</summary>
    private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string sourceFile = "")
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Path.GetDirectoryName(sourceFile) ?? string.Empty })
        {
            var current = string.IsNullOrEmpty(start) ? null : new DirectoryInfo(start);
            while (current is not null && !File.Exists(Path.Combine(current.FullName, "AGENTS.md")))
            {
                current = current.Parent;
            }

            if (current is not null)
                return current.FullName;
        }

        Assert.Fail("Repo root (AGENTS.md) not found.");
        return string.Empty;
    }

    private static string AccountsViews() => Path.Combine(RepoRoot(), "frontend", "Diten.Web", "Views", "CRM", "Accounts");

    private static string AccountsScripts()
        => Path.Combine(RepoRoot(), "frontend", "Diten.Web", "wwwroot", "assets", "js", "CRM", "Accounts");

    private sealed class UiCulture : IDisposable
    {
        private readonly CultureInfo _previous = CultureInfo.CurrentUICulture;

        public UiCulture(string name) => CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);

        public void Dispose() => CultureInfo.CurrentUICulture = _previous;
    }

    private sealed class RecordingGateway(Func<string, (HttpStatusCode Status, string Body)> route) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var (status, body) = route(request.RequestUri!.AbsoluteUri);
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class KeyLocalizer<T> : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, name);
        public LocalizedString this[string name, params object[] arguments] => new(name, name);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }
}
