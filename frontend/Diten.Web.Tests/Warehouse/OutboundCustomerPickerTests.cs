using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Diten.Web.Controllers;
using Diten.Web.Models.Warehouse;
using Diten.Web.Services;
using Diten.Web.Services.Auth;
using Diten.Web.Tests.Traceability;
using Diten.Web.Views.Warehouse.OutboundShipments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Diten.Web.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-3 (FU01 pack §8.4, §14, §16 AC-25 … AC-32; WP-0178-FU01-DL3 parts A + B) — the recipient from CRM, measured on the PRODUCTION
/// proxy (<see cref="OutboundShipmentsController"/>) with a Gateway handler and on the REAL Razor views:
/// <list type="bullet">
/// <item>AC-25: <c>customers</c> asks CRM-ACCOUNT-LOOKUP U-3 with the reader's token and <c>billableOnly=true</c>, answers id / name / code only,
/// never CRM's general account endpoints; nothing CRM said reaches a log line (S-FU01-25b, S-FU01-25c);</item>
/// <item>AC-26 / AC-32: <c>customer-ship-to</c> reads the 1.1 U-4 DRAFT (<see cref="Draft"/>) — address list + default, each code with its name in
/// the reader's language; 404 → "not found", every other failure → "address could not be read";</item>
/// <item>AC-28: the drawing gate — no CRM key, the lookup key, both keys — and the proxies' own 403 without a CRM call (S-FU01-28b, S-FU01-28c);</item>
/// <item>AC-29: the Q-12 status read after a SUCCESSFUL edit / release — a warning, never a refusal, never without the key
/// (S-FU01-29b, S-FU01-29c, S-FU01-29e);</item>
/// <item>CT ek: the three <c>WMS_CUSTOMER_*</c> refusals are in the seven languages of the outbound family only (S-FU01-DL3-L10N-WP).</item>
/// </list>
/// </summary>
public sealed class OutboundCustomerPickerTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    /// <summary>
    /// The contract the B part is written against (WP-0178-FU01-DL3 "Ek — B-1 kararı"): CRM-ACCOUNT-LOOKUP 1.1.0 U-4, DRAFT r7 —
    /// <c>docs/analysis/contracts/drafts/crm-account-lookup-v1.1-ship-to-proposal.md</c>, LF sha256
    /// <c>fb75840983bac16b01bcd366e563dd918ae68df1e3261618c98a402f477e363b</c>. When 1.1 freezes the fixtures below are re-read against the frozen text (G-1).
    /// </summary>
    public const string Draft = "crm-account-lookup-v1.1-ship-to-proposal r7 fb75840983bac16b01bcd366e563dd918ae68df1e3261618c98a402f477e363b";

    private const string OutboundCreate = "/Views/Warehouse/OutboundShipments/Create.cshtml";
    private const string OutboundEdit = "/Views/Warehouse/OutboundShipments/Edit.cshtml";
    private const string OutboundDetails = "/Views/Warehouse/OutboundShipments/Details.cshtml";
    private const string OutboundId = "c1111111-0000-0000-0000-000000000001";
    private const string Account = "3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c";
    private const string Key = "d5555555-0000-4000-8000-000000000005";
    private const string Lookup = "/api/crm/accounts/lookup";
    private const string ShipToPath = "/api/crm/accounts/" + Account + "/ship-to";
    private static readonly string Web = TraceViewRenderer.WebRoot;
    private static readonly string[] Languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    private const string Create = WarehousePermissionKeys.OutboundShipmentsCreate;
    private const string Update = WarehousePermissionKeys.OutboundShipmentsUpdate;
    private const string Release = WarehousePermissionKeys.OutboundShipmentsRelease;
    private const string CrmLookup = OutboundShipmentsController.CrmLookupPermission;
    private const string CrmShipTo = OutboundShipmentsController.CrmShipToPermission;

    // What CRM says and must never be written to a log (pack §2 günlük kuralı).
    private const string SecretName = "Ada Hastanesi Gizli";
    private const string SecretCode = "ACC-2026-000042";
    private const string SecretLine = "Gizli Mah. Saklı Cad. No 7";
    private const string SecretPostal = "34710";
    private const string SecretLabel = "Kadıköy şube gizli";

    private static string LookupBody(string version = "crm-account-lookup/1.0") =>
        $$"""{"data":{"items":[{"accountId":"{{Account.ToUpperInvariant()}}","code":"{{SecretCode}}","name":"{{SecretName}}","status":"active","isBillable":true}],"page":1,"pageSize":20,"total":41,"contractVersion":"{{version}}"},"errors":null,"statusCode":200,"isSuccessful":true}""";

    /// <summary>Draft r7 §2.2 — two addresses, the SECOND is the default and carries a postal code and a label.</summary>
    private static string TwoAddresses(string status = "active") =>
        $$"""
        {"data":{"accountId":"{{Account}}","code":"{{SecretCode}}","name":"{{SecretName}}","status":"{{status}}","defaultAddressId":"9b1e4c7a-2d3f-4a5b-8c6d-7e8f9a0b1c2d",
          "addresses":[
            {"addressId":"primary","kind":"primary","label":null,"isDefault":false,"countryRef":"TR","cityRef":"ist","districtRef":"kadikoy","postalCode":null,"addressLine":"Örnek Mah. Örnek Cad. No: 1"},
            {"addressId":"9b1e4c7a-2d3f-4a5b-8c6d-7e8f9a0b1c2d","kind":"delivery","label":"{{SecretLabel}}","isDefault":true,"countryRef":"tr","cityRef":"ank","districtRef":"cankaya","postalCode":"{{SecretPostal}}","addressLine":"{{SecretLine}}"}],
          "contractVersion":"crm-account-lookup/1.1"},"errors":null,"statusCode":200,"isSuccessful":true}
        """;

    /// <summary>Draft r7 §6 S-OK — one address, <c>"primary"</c>, no postal code.</summary>
    private static string OneAddress(string status = "active") =>
        """{"data":{"accountId":"ACCOUNT","code":"CODE","name":"NAME","status":"STATUS","defaultAddressId":"primary","addresses":[{"addressId":"primary","kind":"primary","label":null,"isDefault":true,"countryRef":"tr","cityRef":"ist","districtRef":"kadikoy","postalCode":null,"addressLine":"LINE"}],"contractVersion":"crm-account-lookup/1.1"}}"""
            .Replace("ACCOUNT", Account).Replace("CODE", SecretCode).Replace("NAME", SecretName).Replace("STATUS", status).Replace("LINE", SecretLine);

    /// <summary>Draft r7 §6 S-EMPTY.</summary>
    private static string NoAddress() =>
        """{"data":{"accountId":"ACCOUNT","code":"CODE","name":"NAME","status":"active","defaultAddressId":null,"addresses":[],"contractVersion":"crm-account-lookup/1.1"}}"""
            .Replace("ACCOUNT", Account).Replace("CODE", SecretCode).Replace("NAME", SecretName);

    private static string Set(params (string Code, string Label, string? Tr)[] values) =>
        "{\"data\":{\"items\":[" + string.Join(',', values.Select(v =>
            "{\"code\":\"" + v.Code + "\",\"label\":\"" + v.Label + "\",\"isActive\":true"
            + (v.Tr is null ? "" : ",\"attributes\":{\"label_tr\":\"" + v.Tr + "\"}") + "}")) + "]}}";

    private static FakeGateway WithReferenceData(FakeGateway gateway)
    {
        gateway.On(Reference("country"), 200, Set(("TR", "Turkey", "Türkiye"), ("de", "Germany", "Almanya")));
        gateway.On(Reference("city"), 200, Set(("ist", "Istanbul", "İstanbul"), ("ank", "Ankara", null)));
        gateway.On(Reference("district"), 200, Set(("kadikoy", "Kadikoy", "Kadıköy")));
        return gateway;
    }

    private static string Reference(string set) => $"/api/lookups/reference-data/consumable-sets/{set}/published-values";

    // ── AC-25: customers ─────────────────────────────────────────────────────────────────────────────────

    public static readonly TheoryData<string, string> CustomerActions = new() { { "customers", Create }, { "edit-customers", Update } };

    [Theory]
    [MemberData(nameof(CustomerActions))]
    public async Task AC25_customers_asks_U3_with_the_readers_token_and_billableOnly_and_answers_id_name_code_only(string action, string pageKey)
    {
        var gateway = new FakeGateway();
        gateway.On(Lookup, 200, LookupBody());
        var controller = Outbound(gateway, [pageKey, CrmLookup]);

        var body = Body(await Customers(controller, action, "  ada ", 2));

        var sent = Assert.Single(gateway.Requests);
        Assert.Equal("GET", sent.Method);
        Assert.Equal($"{Lookup}?search=ada&page=2&pageSize=20&billableOnly=true", sent.Path); // S-FU01-25b: Q-2 — only billable (= active) accounts
        Assert.Equal("Bearer user-token", sent.Authorization); // the READER's token — no service identity
        Assert.Equal("66666666-6666-6666-6666-666666666666", sent.Tenant);

        var item = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal(["sub", "text", "value"], item.EnumerateObject().Select(p => p.Name).Order()); // id, name, code — nothing else of the row
        Assert.Equal(Account, item.GetProperty("value").GetString());
        Assert.Equal(SecretName, item.GetProperty("text").GetString());
        Assert.Equal(SecretCode, item.GetProperty("sub").GetString());
        Assert.True(body.GetProperty("hasMore").GetBoolean()); // page 2 × 20 = 40 of 41: one more row follows
    }

    [Fact]
    public async Task AC25_the_page_count_says_whether_more_rows_follow()
    {
        var gateway = new FakeGateway();
        gateway.On(Lookup, 200, LookupBody());
        Assert.True(Body(await Outbound(gateway, [Create, CrmLookup]).Customers("ada", 1, CancellationToken.None)).GetProperty("hasMore").GetBoolean());
        Assert.False(Body(await Outbound(gateway, [Create, CrmLookup]).Customers("ada", 3, CancellationToken.None)).GetProperty("hasMore").GetBoolean());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("a")]
    [InlineData(" a ")]
    public async Task AC25_a_search_under_two_characters_is_refused_and_never_reaches_CRM(string? q)
    {
        var gateway = new FakeGateway();
        var result = Assert.IsType<JsonResult>(await Outbound(gateway, [Create, CrmLookup]).Customers(q, 1, CancellationToken.None));
        Assert.Equal(400, result.StatusCode);
        Assert.Empty(gateway.Requests);
    }

    [Fact]
    public void AC25_the_screen_never_names_CRMs_general_account_key_or_endpoints()
    {
        var files = new[]
        {
            Path.Combine(Web, "Controllers", "OutboundShipmentsController.cs"),
            Path.Combine(Web, "Models", "Warehouse", "OutboundDtos.cs"),
            Path.Combine(Web, "Views", "Warehouse", "OutboundShipments", "_Form.cshtml"),
            Path.Combine(Web, "Views", "Warehouse", "OutboundShipments", "Details.cshtml"),
            Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "OutboundShipments", "form.js"),
            Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "OutboundShipments", "details.js"),
            Path.Combine(Web, "wwwroot", "assets", "js", "Warehouse", "OutboundShipments", "rules.js")
        };
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            Assert.DoesNotContain("crm.account.read", source, StringComparison.OrdinalIgnoreCase);
            // the browser never names the Gateway or CRM (5000 / 5061) — only the same-origin proxy
            if (file.EndsWith(".js", StringComparison.Ordinal) || file.EndsWith(".cshtml", StringComparison.Ordinal))
                Assert.DoesNotMatch(@"/api/crm|localhost:50(00|61)", source);
        }

        // the controller builds exactly two CRM paths: the U-3 lookup and the U-4 ship-to of one account
        var controller = File.ReadAllText(files[0]);
        Assert.Equal(["/lookup?search=", "/{account}/ship-to"],
            Regex.Matches(controller, @"\{CrmAccounts\}(/lookup\?search=|/\{account\}/ship-to)?").Select(m => m.Groups[1].Value).Distinct().Order(StringComparer.Ordinal));
    }

    // ── AC-28: the search fails → "arama yapılamadı"; a missing CRM key → 403, CRM never asked ───────────────────────────────────────────

    public static readonly TheoryData<int, string> SearchFailures = new()
    {
        { 400, "{}" }, { 401, "{}" }, { 403, "{}" }, { 500, "{}" }, { 503, "{}" }, { 0, "" },
        { 200, "not json" }, { 200, """{"data":null}""" }, { 200, LookupBody("crm-account-lookup/2.0") }
    };

    [Theory]
    [MemberData(nameof(SearchFailures))]
    public async Task AC28_every_CRM_search_failure_is_the_one_search_could_not_be_made_answer(int status, string body)
    {
        var gateway = new FakeGateway();
        if (status == 0) gateway.Unreachable(Lookup);
        else gateway.On(Lookup, status, body);

        var result = Assert.IsType<JsonResult>(await Outbound(gateway, [Create, CrmLookup]).Customers("ada", 1, CancellationToken.None));

        Assert.Equal(503, result.StatusCode);
        var error = Body(result).GetProperty("error");
        Assert.Equal(OutboundShipmentsController.CustomerSearchFailed, error.GetProperty("code").GetString());
        Assert.Equal("Customer.SearchFailed", error.GetProperty("message").GetString()); // never a "no permission" text (pack §11)
    }

    public static readonly TheoryData<string, string, string, string> CrmGates = new()
    {
        { "customers", Create, CrmLookup, "Customer.SearchFailed" },
        { "edit-customers", Update, CrmLookup, "Customer.SearchFailed" },
        { "customer-ship-to", Create, CrmShipTo, "Customer.AddressFailed" },       // S-FU01-28c
        { "edit-customer-ship-to", Update, CrmShipTo, "Customer.AddressFailed" }
    };

    /// <summary>AC-28 (d): with every OTHER key (the page key, the other CRM key) a direct call is 403 and CRM is never asked.</summary>
    [Theory]
    [MemberData(nameof(CrmGates))]
    public async Task AC28_d_a_direct_call_without_the_actions_CRM_key_is_403_and_never_reaches_CRM(string action, string pageKey, string crmKey, string word)
    {
        var gateway = WithReferenceData(new FakeGateway());
        gateway.On(Lookup, 200, LookupBody());
        gateway.On(ShipToPath, 200, OneAddress());
        var others = new[] { Create, Update, Release, CrmLookup, CrmShipTo }.Where(k => k != crmKey).ToArray();

        var result = Assert.IsType<JsonResult>(await Invoke(Outbound(gateway, others), action));

        Assert.Equal(403, result.StatusCode);
        Assert.Equal(word, Body(result).GetProperty("error").GetProperty("message").GetString());
        Assert.Empty(gateway.Requests);

        // and with the CRM key but without the PAGE key: the page's own refusal, CRM never asked
        var noPage = Assert.IsType<JsonResult>(await Invoke(Outbound(gateway, [CrmLookup, CrmShipTo, pageKey == Create ? Update : Create]), action));
        Assert.Equal(403, noPage.StatusCode);
        Assert.Equal("Warehouse.Error.NoPermission", Body(noPage).GetProperty("error").GetProperty("message").GetString());
        Assert.Empty(gateway.Requests);
    }

    // ── AC-26 / AC-32: customer-ship-to (U-4 draft r7) ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("customer-ship-to", Create)]
    [InlineData("edit-customer-ship-to", Update)]
    public async Task AC26_ship_to_answers_the_address_list_with_each_code_and_its_name_in_the_readers_language(string action, string pageKey)
    {
        var gateway = WithReferenceData(new FakeGateway());
        gateway.On(ShipToPath, 200, TwoAddresses());

        var body = await InCulture("tr", async () => Body(await Invoke(Outbound(gateway, [pageKey, CrmShipTo]), action)));

        var crm = Assert.Single(gateway.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));
        Assert.Equal(ShipToPath, crm.Path);
        Assert.Equal("Bearer user-token", crm.Authorization);
        Assert.Equal(Account, body.GetProperty("accountId").GetString());
        Assert.Equal(SecretCode, body.GetProperty("code").GetString());
        Assert.Equal(SecretName, body.GetProperty("name").GetString());
        Assert.Equal("9b1e4c7a-2d3f-4a5b-8c6d-7e8f9a0b1c2d", body.GetProperty("defaultAddressId").GetString());
        Assert.False(body.TryGetProperty("status", out _));

        var addresses = body.GetProperty("addresses").EnumerateArray().ToList();
        Assert.Equal(2, addresses.Count);
        var primary = addresses[0];
        Assert.Equal("primary", primary.GetProperty("addressId").GetString());
        Assert.Equal("tr", primary.GetProperty("country").GetProperty("code").GetString());           // lowercase code (frozen Address.country)
        Assert.Equal("Türkiye", primary.GetProperty("country").GetProperty("name").GetString());      // label_tr
        Assert.Equal("ist", primary.GetProperty("city").GetProperty("code").GetString());
        Assert.Equal("İstanbul", primary.GetProperty("city").GetProperty("name").GetString());
        Assert.Equal("kadikoy", primary.GetProperty("district").GetProperty("code").GetString());
        Assert.Equal("Kadıköy", primary.GetProperty("district").GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, primary.GetProperty("postalCode").ValueKind);                // Q-10: the main address has none yet

        var branch = addresses[1];
        Assert.True(branch.GetProperty("isDefault").GetBoolean());
        Assert.Equal(SecretLabel, branch.GetProperty("label").GetString());
        Assert.Equal("Ankara", branch.GetProperty("city").GetProperty("name").GetString());           // no label_tr → the label
        Assert.Equal("cankaya", branch.GetProperty("district").GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, branch.GetProperty("district").GetProperty("name").ValueKind); // AC-32: not in the set → the form writes "Ad okunamadı"
        Assert.Equal(SecretPostal, branch.GetProperty("postalCode").GetString());
        Assert.Equal(SecretLine, branch.GetProperty("addressLine").GetString());

        // the names follow the reader's language
        var english = await InCulture("en", async () => Body(await Invoke(Outbound(gateway, [pageKey, CrmShipTo]), action)));
        Assert.Equal("Turkey", english.GetProperty("addresses")[0].GetProperty("country").GetProperty("name").GetString());
    }

    [Fact]
    public async Task AC26_one_address_and_an_empty_list_are_answers_not_failures()
    {
        var one = WithReferenceData(new FakeGateway());
        one.On(ShipToPath, 200, OneAddress());
        var single = Body(await Outbound(one, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));
        Assert.Equal("primary", Assert.Single(single.GetProperty("addresses").EnumerateArray()).GetProperty("addressId").GetString());
        Assert.Equal("primary", single.GetProperty("defaultAddressId").GetString());

        var none = WithReferenceData(new FakeGateway());
        none.On(ShipToPath, 200, NoAddress());
        var empty = Body(await Outbound(none, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));
        Assert.Empty(empty.GetProperty("addresses").EnumerateArray());
        Assert.Equal(SecretName, empty.GetProperty("name").GetString());
        Assert.DoesNotContain(none.Requests, r => r.Path.Contains("reference-data", StringComparison.Ordinal)); // no code → no set is read
    }

    [Fact]
    public async Task AC32_a_Reference_Data_set_that_cannot_be_read_leaves_the_code_without_a_name()
    {
        var gateway = new FakeGateway(); // no reference-data route: 404 on both paths
        gateway.On(ShipToPath, 200, OneAddress());
        var address = Body(await Outbound(gateway, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None)).GetProperty("addresses")[0];
        Assert.Equal("tr", address.GetProperty("country").GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, address.GetProperty("country").GetProperty("name").ValueKind);
        Assert.Equal(JsonValueKind.Null, address.GetProperty("city").GetProperty("name").ValueKind);
    }

    public static TheoryData<int, string, int, string> ShipToFailures()
    {
        const string other = "aaaaaaaa-7b4d-4e61-9a2c-5d8e0f1a2b3c";
        var data = new TheoryData<int, string, int, string>
        {
            { 404, "{}", 404, OutboundShipmentsController.CustomerNotFound },                                     // no link (S-FU01-26c is the form's)
            { 400, "{}", 503, OutboundShipmentsController.CustomerAddressFailed },
            { 401, "{}", 503, OutboundShipmentsController.CustomerAddressFailed },
            { 403, "{}", 503, OutboundShipmentsController.CustomerAddressFailed },                                // F-2: no "no permission" text
            { 500, "{}", 503, OutboundShipmentsController.CustomerAddressFailed },
            { 503, "{}", 503, OutboundShipmentsController.CustomerAddressFailed },
            { 0, "", 503, OutboundShipmentsController.CustomerAddressFailed },                                    // timeout / unreachable
            { 200, "not json", 503, OutboundShipmentsController.CustomerAddressFailed },
            { 200, OneAddress().Replace(Account, other), 503, OutboundShipmentsController.CustomerAddressFailed }, // another account answered
            { 200, OneAddress().Replace("crm-account-lookup/1.1", "crm-account-lookup/2.0"), 503, OutboundShipmentsController.CustomerAddressFailed },
            { 200, OneAddress().Replace("\"addresses\":[", "\"addressList\":["), 503, OutboundShipmentsController.CustomerAddressFailed },
            { 200, TwoAddresses().Replace("\"isDefault\":false", "\"isDefault\":true"), 503, OutboundShipmentsController.CustomerAddressFailed }, // draft §4: two defaults
            { 200, OneAddress().Replace("\"defaultAddressId\":\"primary\"", "\"defaultAddressId\":\"gone\""), 503, OutboundShipmentsController.CustomerAddressFailed }
        };
        return data;
    }

    [Theory]
    [MemberData(nameof(ShipToFailures))]
    public async Task AC32_ship_to_404_is_not_found_and_every_other_failure_is_the_address_could_not_be_read(int status, string body, int expected, string code)
    {
        var gateway = WithReferenceData(new FakeGateway());
        if (status == 0) gateway.Unreachable(ShipToPath);
        else gateway.On(ShipToPath, status, body);

        var result = Assert.IsType<JsonResult>(await Outbound(gateway, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));

        Assert.Equal(expected, result.StatusCode);
        var error = Body(result).GetProperty("error");
        Assert.Equal(code, error.GetProperty("code").GetString());
        Assert.Equal(expected == 404 ? "Customer.NotFound" : "Customer.AddressFailed", error.GetProperty("message").GetString());
    }

    // ── G-1: the IMPLEMENTED U-4 (CrmService, main #476 = 170cc09a2; MOD-0149 DL-3) ──────────────────────────────────────────────
    // The B part was written against draft r7 (<see cref="Draft"/>). CRM now answers U-4 for real. These cases read the PRODUCER's own source
    // (read only — XMC-001: nothing of CRM is changed here) and push the bytes it writes through the production proxy, so a CRM change to the
    // body's members, its contract version or its "primary" id turns a Web test red instead of a live screen.

    /// <summary>The CRM commit the B part is re-measured against (WP-0178-FU01-DL3 §2.2, owner record 2026-12-03 (01) II-3).</summary>
    public const string Implemented = "CrmService U-4 ship-to, main #476 170cc09a2 (MOD-0149 DL-3)";

    private static readonly string CrmAccountFeature =
        Path.Combine(TraceViewRenderer.RepoRoot(), "services", "Diten.CrmService", "src", "Diten.CrmService.Application", "Features", "Account");

    private static string CrmSource(string file) => File.ReadAllText(Path.Combine(CrmAccountFeature, file));

    private static string Camel(string name) => char.ToLowerInvariant(name[0]) + name[1..];

    /// <summary>The JSON member names of a CRM positional record (System.Text.Json camelCase, as CRM's API writes them), in declaration order.</summary>
    private static string[] ProducerMembers(string record)
    {
        var match = Regex.Match(CrmSource("AccountModels.cs"), @"record\s+" + record + @"\s*\((?<members>[^;]*?)\)\s*;", RegexOptions.Singleline);
        Assert.True(match.Success, $"{record} is not in CRM's AccountModels.cs any more ({Implemented}) — re-read the U-4 body");
        return match.Groups["members"].Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(member => Camel(member.Split(' ', StringSplitOptions.RemoveEmptyEntries).Last())).ToArray();
    }

    private static string ProducerConstant(string name)
    {
        var match = Regex.Match(CrmSource("AccountLookupContract.cs"), @"const\s+string\s+" + name + @"\s*=\s*""(?<value>[^""]*)""");
        Assert.True(match.Success, $"AccountLookupContract.{name} is not in CRM any more ({Implemented})");
        return match.Groups["value"].Value;
    }

    /// <summary>
    /// A U-4 answer built the way CRM builds it: <c>AccountLookupContract.ToShipTo</c> (the main address is the one <c>"primary"</c> entry,
    /// default, label and postal code null; listed only when one of its four fields is filled) inside CRM's <c>Response&lt;T&gt;</c> envelope.
    /// The members are written in the PRODUCER's order and every producer member must have a value here — a member CRM adds fails loudly.
    /// </summary>
    private static string Producer(string status, string? countryRef, string? cityRef, string? districtRef, string? addressLine)
    {
        var primary = ProducerConstant("PrimaryAddress");
        var listed = countryRef is not null || cityRef is not null || districtRef is not null || addressLine is not null;
        var address = new Dictionary<string, object?>
        {
            ["addressId"] = primary, ["kind"] = primary, ["label"] = null, ["isDefault"] = true, ["countryRef"] = countryRef, ["cityRef"] = cityRef,
            ["districtRef"] = districtRef, ["postalCode"] = null, ["addressLine"] = addressLine
        };
        var data = new Dictionary<string, object?>
        {
            ["accountId"] = Account, ["code"] = SecretCode, ["name"] = SecretName, ["status"] = status, ["defaultAddressId"] = listed ? primary : null,
            ["addresses"] = listed ? new[] { ProducerMembers("AccountShipToAddressDto").ToDictionary(m => m, m => address[m]) } : [],
            ["contractVersion"] = ProducerConstant("ShipToContractVersion")
        };
        var ordered = ProducerMembers("AccountShipToDto").ToDictionary(m => m, m => data[m]);
        return JsonSerializer.Serialize(new Dictionary<string, object?> { ["data"] = ordered, ["errors"] = null, ["statusCode"] = 200, ["isSuccessful"] = true });
    }

    [Fact]
    public void G1_the_proxy_reads_exactly_the_members_CRMs_U4_producer_writes()
    {
        static string[] Web(Type type) => type.GetProperties().Select(p => Camel(p.Name)).Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(ProducerMembers("AccountShipToDto").Order(StringComparer.Ordinal), Web(typeof(CrmShipToDto)));
        Assert.Equal(ProducerMembers("AccountShipToAddressDto").Order(StringComparer.Ordinal), Web(typeof(CrmShipToAddressDto)));
        // the envelope CRM writes every answer in (CreateActionResultInstance → Response<T>): the proxy reads its `data`
        Assert.Contains("public T? Data", File.ReadAllText(Path.Combine(TraceViewRenderer.RepoRoot(), "services", "Diten.CrmService", "src",
            "Diten.CrmService.Application", "Common", "Models", "Response.cs")), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("customer-ship-to", Create)]
    [InlineData("edit-customer-ship-to", Update)]
    public async Task G1_the_producers_S_OK_answer_is_read_its_version_and_primary_id_pass_and_the_id_fits_customerAddressId(string action, string pageKey)
    {
        var gateway = WithReferenceData(new FakeGateway());
        gateway.On(ShipToPath, 200, Producer("active", "tr", "ist", "kadikoy", SecretLine));

        var result = await InCulture("tr", () => Invoke(Outbound(gateway, [pageKey, CrmShipTo]), action));

        Assert.Null(Assert.IsType<JsonResult>(result).StatusCode);
        var body = Body(result);
        var primary = ProducerConstant("PrimaryAddress");
        Assert.Equal(primary, body.GetProperty("defaultAddressId").GetString());
        var address = Assert.Single(body.GetProperty("addresses").EnumerateArray());
        Assert.Equal(primary, address.GetProperty("addressId").GetString());
        Assert.Equal("tr", address.GetProperty("country").GetProperty("code").GetString());
        Assert.Equal("Türkiye", address.GetProperty("country").GetProperty("name").GetString());
        Assert.Equal("İstanbul", address.GetProperty("city").GetProperty("name").GetString());
        Assert.Equal("Kadıköy", address.GetProperty("district").GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, address.GetProperty("postalCode").ValueKind);
        Assert.Equal(JsonValueKind.Null, address.GetProperty("label").ValueKind);
        Assert.Equal(SecretLine, address.GetProperty("addressLine").GetString());
        // the form sends this id as customerAddressId; WAREHOUSE-OUTBOUND 1.1.0 takes 1-100 characters (InventoryService OutboundAllocationPlanner)
        Assert.InRange(primary.Length, 1, 100);
    }

    [Fact]
    public async Task G1_the_producers_S_PART_and_S_EMPTY_answers_are_answers_not_failures()
    {
        var part = WithReferenceData(new FakeGateway());
        part.On(ShipToPath, 200, Producer("active", null, "ist", null, null)); // only CityRef filled: still the "primary" entry
        var partial = Body(await Outbound(part, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));
        var address = Assert.Single(partial.GetProperty("addresses").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, address.GetProperty("country").ValueKind);
        Assert.Equal("ist", address.GetProperty("city").GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, address.GetProperty("district").ValueKind);
        Assert.Equal(JsonValueKind.Null, address.GetProperty("addressLine").ValueKind);

        var none = WithReferenceData(new FakeGateway());
        none.On(ShipToPath, 200, Producer("active", null, null, null, null)); // no address field: an empty list, no default
        var empty = Body(await Outbound(none, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));
        Assert.Empty(empty.GetProperty("addresses").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("defaultAddressId").ValueKind);
        Assert.Equal(SecretName, empty.GetProperty("name").GetString());
    }

    [Theory]
    [InlineData("edit")]
    [InlineData("release")]
    public async Task G1_a_status_CRM_stores_outside_active_still_lists_the_address_and_Q12_warns(string action)
    {
        // K-14: the status is not part of CRM's 404 decision — a "draft" account answers 200 with its status as stored
        var shipTo = WithReferenceData(new FakeGateway());
        shipTo.On(ShipToPath, 200, Producer("draft", "tr", "ist", "kadikoy", SecretLine));
        Assert.Single(Body(await Outbound(shipTo, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None)).GetProperty("addresses").EnumerateArray());

        var gateway = Inventory();
        gateway.On(ShipToPath, 200, Producer("draft", "tr", "ist", "kadikoy", SecretLine));
        var result = Assert.IsType<JsonResult>(await Run(Outbound(gateway, [Update, Release, CrmShipTo]), action));
        Assert.Null(result.StatusCode);
        var warning = Body(result).GetProperty("customerWarning");
        Assert.Equal("CustomerNotActive", warning.GetProperty("code").GetString());
        Assert.Equal(SecretCode, warning.GetProperty("accountCode").GetString());
    }

    public static TheoryData<int, string, int, string> ProducerRefusals() => new()
    {
        // U-1's 404 body (missing / soft-deleted / other tenant — one answer): no link
        { 404, """{"data":null,"errors":["Account not found."],"statusCode":404,"isSuccessful":false}""", 404, OutboundShipmentsController.CustomerNotFound },
        // K-11: a token without tenant_id — RequireTokenTenant's problem body, no data
        { 400, """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"Tenant token required","status":400}""", 503, OutboundShipmentsController.CustomerAddressFailed },
        // the key is checked by CRM too (K-13): a reader CRM refuses gets "the address could not be read", never a "no permission" text
        { 403, "", 503, OutboundShipmentsController.CustomerAddressFailed },
        // §7: the store could not be read
        { 503, """{"data":null,"errors":["x"],"statusCode":503,"isSuccessful":false}""", 503, OutboundShipmentsController.CustomerAddressFailed }
    };

    [Theory]
    [MemberData(nameof(ProducerRefusals))]
    public async Task G1_the_producers_refusals_map_to_not_found_or_address_could_not_be_read(int status, string body, int expected, string code)
    {
        var gateway = WithReferenceData(new FakeGateway());
        gateway.On(ShipToPath, status, body);

        var result = Assert.IsType<JsonResult>(await Outbound(gateway, [Create, CrmShipTo]).CustomerShipTo(Account, CancellationToken.None));

        Assert.Equal(expected, result.StatusCode);
        Assert.Equal(code, Body(result).GetProperty("error").GetProperty("code").GetString());
        Assert.DoesNotContain(gateway.Requests, r => r.Path.Contains("reference-data", StringComparison.Ordinal)); // nothing to name
    }

    // ── AC-25 (r3, F-9): nothing CRM said reaches a log line ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC25_no_log_line_of_the_customers_proxy_carries_what_CRM_said()
    {
        var log = new CapturingLogger();
        var ok = new FakeGateway();
        ok.On(Lookup, 200, LookupBody());
        await Outbound(ok, [Create, CrmLookup], log).Customers("ada gizli", 1, CancellationToken.None);
        var down = new FakeGateway();
        down.On(Lookup, 503, """{"error":{"message":"NAME"}}""".Replace("NAME", SecretName), "corr-503");
        await Outbound(down, [Create, CrmLookup], log).Customers("ada gizli", 1, CancellationToken.None);

        Assert.Contains(log.Lines, l => l.Contains("503", StringComparison.Ordinal) && l.Contains("corr-503", StringComparison.Ordinal)); // status + X-Correlation-Id only
        AssertNothingFromCrm(log, "ada gizli");
    }

    [Fact]
    public async Task AC25_no_log_line_of_the_ship_to_proxy_carries_what_CRM_said()
    {
        var log = new CapturingLogger();
        foreach (var (status, body) in new[] { (200, TwoAddresses()), (404, TwoAddresses()), (503, TwoAddresses()), (200, TwoAddresses().Replace("1.1", "9.9")) })
        {
            var gateway = WithReferenceData(new FakeGateway());
            gateway.On(ShipToPath, status, body, "corr-" + status);
            await InCulture("tr", () => Outbound(gateway, [Create, CrmShipTo], log).CustomerShipTo(Account, CancellationToken.None));
        }

        // a failure names the account id, the status and the correlation id — nothing else
        Assert.Contains(log.Lines, l => l.Contains(Account, StringComparison.Ordinal) && l.Contains("404", StringComparison.Ordinal) && l.Contains("corr-404", StringComparison.Ordinal));
        Assert.Contains(log.Lines, l => l.Contains("503", StringComparison.Ordinal));
        AssertNothingFromCrm(log); // S-FU01-25c
    }

    private static void AssertNothingFromCrm(CapturingLogger log, params string[] alsoNot)
    {
        // every address line of the fixtures (the FIRST address too — S-FU01-25c writes that one), the names Reference Data resolved, the codes
        foreach (var secret in new[] { SecretName, SecretCode, SecretLine, "Örnek Mah", SecretPostal, SecretLabel, "Türkiye", "İstanbul", "Kadıköy", "kadikoy", "cankaya" }.Concat(alsoNot))
            Assert.DoesNotContain(log.Lines, l => l.Contains(secret, StringComparison.OrdinalIgnoreCase));
    }

    // ── AC-29: Q-12 — the status read after a successful edit / release ─────────────────────────────────────────────────────

    private static string View(string? customerRef = Account, string status = "Allocated") =>
        "{\"outboundId\":\"" + OutboundId + "\",\"outboundNumber\":\"GMG-OUT-000001\",\"status\":\"" + status + "\",\"version\":4"
        + (customerRef is null ? "" : ",\"customerRef\":\"" + customerRef + "\"") + "}";

    private static FakeGateway Inventory(int status = 200, string? view = null)
    {
        var gateway = new FakeGateway();
        gateway.On($"/api/warehouse/outbound-shipments/{OutboundId}", status, view ?? View());
        return gateway;
    }

    private static OutboundWriteRequest Write() => new()
    {
        IdempotencyKey = Key, IfMatch = "W/\"3\"", Changes = JsonDocument.Parse("""{"note":"x"}""").RootElement
    };

    private static Task<IActionResult> Run(OutboundShipmentsController controller, string action) => action == "edit"
        ? controller.Edit(OutboundId, Write(), CancellationToken.None)
        : controller.Release(OutboundId, Write(), CancellationToken.None);

    public static TheoryData<string, string> Inactive()
    {
        var data = new TheoryData<string, string>();
        foreach (var action in new[] { "edit", "release" })
        foreach (var status in new[] { "suspended", "inactive", "archived", "closed" })
            data.Add(action, status);
        return data;
    }

    [Theory]
    [MemberData(nameof(Inactive))]
    public async Task AC29_Q12_a_successful_edit_or_release_of_an_inactive_account_answers_2xx_with_a_warning(string action, string status)
    {
        var gateway = Inventory();
        gateway.On(ShipToPath, 200, OneAddress(status));

        var result = Assert.IsType<JsonResult>(await Run(Outbound(gateway, [Update, Release, CrmShipTo]), action));

        Assert.Null(result.StatusCode); // 200 — never a refusal (S-FU01-29b)
        var body = Body(result);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(OutboundId, body.GetProperty("id").GetString());
        var warning = body.GetProperty("customerWarning");                                 // S-FU01-29c (release), S-FU01-29e
        Assert.Equal("CustomerNotActive", warning.GetProperty("code").GetString());
        Assert.Equal(SecretCode, warning.GetProperty("accountCode").GetString());
        Assert.Equal(["accountCode", "code"], warning.EnumerateObject().Select(p => p.Name).Order());
        Assert.Single(gateway.Requests, r => r.Path.StartsWith("/api/warehouse", StringComparison.Ordinal)); // InventoryService exactly once — no second WMS call
        var crm = Assert.Single(gateway.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));
        Assert.Equal(ShipToPath, crm.Path);
        Assert.Equal("Bearer user-token", crm.Authorization);
    }

    [Theory]
    [InlineData("edit")]
    [InlineData("release")]
    public async Task AC29_Q12_an_active_account_or_an_unreadable_answer_adds_no_warning(string action)
    {
        var active = Inventory();
        active.On(ShipToPath, 200, OneAddress());
        Assert.False(Body(await Run(Outbound(active, [Update, Release, CrmShipTo]), action)).TryGetProperty("customerWarning", out _));

        foreach (var (status, body) in new[] { (403, "{}"), (404, "{}"), (503, "{}"), (0, ""), (200, "not json"), (200, OneAddress("suspended").Replace("1.1", "2.0")) })
        {
            var gateway = Inventory();
            if (status == 0) gateway.Unreachable(ShipToPath);
            else gateway.On(ShipToPath, status, body);
            var result = Assert.IsType<JsonResult>(await Run(Outbound(gateway, [Update, Release, CrmShipTo]), action));
            Assert.Null(result.StatusCode);
            var answer = Body(result);
            Assert.True(answer.GetProperty("success").GetBoolean(), $"{action} {status}");
            Assert.False(answer.TryGetProperty("customerWarning", out _), $"{action} {status}");
        }
    }

    [Theory]
    [InlineData("edit")]
    [InlineData("release")]
    public async Task AC29_Q12_CRM_is_not_asked_when_the_write_failed_or_the_outbound_has_no_account_or_the_reader_has_no_ship_to_key(string action)
    {
        // InventoryService refused: the refusal goes back as it is, the ship-to is never read
        var refused = Inventory(409, """{"error":{"code":"WMS_OUTBOUND_IMMUTABLE","message":"x"}}""");
        refused.On(ShipToPath, 200, OneAddress("suspended"));
        var failure = Assert.IsType<JsonResult>(await Run(Outbound(refused, [Update, Release, CrmShipTo]), action));
        Assert.Equal(409, failure.StatusCode);
        Assert.DoesNotContain(refused.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));

        // a hand-entered recipient: nothing to read
        var byHand = Inventory(200, View(customerRef: null));
        byHand.On(ShipToPath, 200, OneAddress("suspended"));
        Assert.False(Body(await Run(Outbound(byHand, [Update, Release, CrmShipTo]), action)).TryGetProperty("customerWarning", out _));
        Assert.DoesNotContain(byHand.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));

        // the key case (r3, S-FU01-29e): without crm.account-ship-to.read CRM is never asked — the lookup key is not enough
        var noKey = Inventory();
        noKey.On(ShipToPath, 200, OneAddress("suspended"));
        var answer = Body(await Run(Outbound(noKey, [Update, Release, CrmLookup]), action));
        Assert.True(answer.GetProperty("success").GetBoolean());
        Assert.False(answer.TryGetProperty("customerWarning", out _));
        Assert.DoesNotContain(noKey.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AC29_Q12_a_create_or_a_cancel_never_reads_the_status()
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/outbound-shipments", 201, View());
        gateway.On(ShipToPath, 200, OneAddress("suspended"));
        var controller = Outbound(gateway, [Create, WarehousePermissionKeys.OutboundShipmentsCancel, CrmShipTo]);
        var cancel = Body(await controller.Cancel(OutboundId, new OutboundWriteRequest { IdempotencyKey = Key, IfMatch = "W/\"3\"", Reason = "a reason of ten" }, CancellationToken.None));
        Assert.False(cancel.TryGetProperty("customerWarning", out _));
        Assert.DoesNotContain(gateway.Requests, r => r.Path.StartsWith("/api/crm", StringComparison.Ordinal));
    }

    // ── AC-29 (first sentence): the three CRM refusals of a save keep their own text; the outbound family carries them in 7 languages ─

    [Theory]
    [InlineData(422, "WMS_CUSTOMER_NOT_FOUND")]
    [InlineData(422, "WMS_CUSTOMER_NOT_ACTIVE")]
    [InlineData(503, "WMS_CUSTOMER_DIRECTORY_UNAVAILABLE")]
    public async Task AC29_a_save_refused_about_the_customer_keeps_its_code_and_its_own_text(int status, string code)
    {
        var gateway = new FakeGateway();
        gateway.On("/api/warehouse/outbound-shipments", status, """{"error":{"code":"CODE","message":"x"}}""".Replace("CODE", code));
        var model = new OutboundWriteRequest
        {
            IdempotencyKey = Key, WarehouseId = OutboundId, ShipTo = new OutboundAddressRequest { Name = "Clinic", Country = "tr" }, CustomerRef = Account,
            Lines = [new OutboundLineRequest { OrderLineId = "1", ItemId = OutboundId, SkuId = OutboundId, SkuLevel = "Lsku", UomId = "EA", Quantity = "1" }]
        };

        var result = Assert.IsType<JsonResult>(await Outbound(gateway, [Create]).Create(model, CancellationToken.None));

        Assert.Equal(status, result.StatusCode);
        var error = Body(result).GetProperty("error");
        Assert.Equal(code, error.GetProperty("code").GetString());            // the form offers "Bağlantıyı kaldırıp elle kaydet" on the 503 code
        Assert.Equal("Warehouse.Error." + code, error.GetProperty("message").GetString());
        Assert.Equal(Account, JsonDocument.Parse(gateway.Requests.Single().Body).RootElement.GetProperty("customerRef").GetString());
    }

    /// <summary>CT ek (WP K-1, S-FU01-DL3-L10N-WP): the three codes are the OUTBOUND family's — in all seven languages there, and not an S2 code.</summary>
    [Fact]
    public void The_three_customer_refusals_are_in_all_seven_languages_of_the_outbound_family_and_not_in_the_S2_list()
    {
        Assert.Equal(["WMS_CUSTOMER_DIRECTORY_UNAVAILABLE", "WMS_CUSTOMER_NOT_ACTIVE", "WMS_CUSTOMER_NOT_FOUND"], WarehouseErrorMessages.OutboundCustomerCodes.Order());
        Assert.All(WarehouseErrorMessages.OutboundCustomerCodes, c => Assert.DoesNotContain(c, WarehouseErrorMessages.S2Codes));
        Assert.All(WarehouseErrorMessages.OutboundCustomerCodes, c => Assert.DoesNotContain(c, WarehouseErrorMessages.Codes));
        foreach (var lang in Languages)
        {
            var rows = Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", "OutboundShipments", $"OutboundShipmentsIndex.{lang}.resx"));
            foreach (var key in WarehouseErrorMessages.OutboundCustomerKeys)
                Assert.False(string.IsNullOrWhiteSpace(rows.GetValueOrDefault(key)), $"OutboundShipmentsIndex.{lang}: {key}");
        }

        Assert.Equal("Warehouse.Error.WMS_CUSTOMER_NOT_ACTIVE", WarehouseErrorMessages.KeyForOutbound("WMS_CUSTOMER_NOT_ACTIVE", 422));
        Assert.Equal("Warehouse.Error.WMS_ALLOCATION_FAILED", WarehouseErrorMessages.KeyForOutbound("WMS_ALLOCATION_FAILED", 422)); // the S2 lookup is kept
        Assert.Equal(WarehouseErrorMessages.Invalid, WarehouseErrorMessages.KeyForS2("WMS_CUSTOMER_NOT_ACTIVE", 422));                // PickTasks / Packing never meet it
    }

    /// <summary>Every DL-3 word is in the seven page files; the help's step 4 names the CRM picker conditionally, in every language.</summary>
    [Fact]
    public void The_DL3_words_and_the_page_help_are_in_all_seven_languages()
    {
        var en = Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", "OutboundShipments", "OutboundShipmentsIndex.en.resx"));
        var words = en.Keys.Where(k => k.StartsWith("Customer.", StringComparison.Ordinal) || k == "FieldDistrict").ToList();
        Assert.True(words.Count >= 24, $"only {words.Count} DL-3 words");
        foreach (var lang in Languages)
        {
            var rows = Rows(Path.Combine(Web, "Resources", "Views", "Warehouse", "OutboundShipments", $"OutboundShipmentsIndex.{lang}.resx"));
            foreach (var key in words) Assert.False(string.IsNullOrWhiteSpace(rows.GetValueOrDefault(key)), $"{lang}: {key}");
            var step4 = Rows(Path.Combine(Web, "Resources", $"PageHelpResource.{lang}.resx"))["Help.OUTBOUNDSHIPMENTS.Step4"];
            Assert.Contains("CRM", step4, StringComparison.Ordinal);
            Assert.Contains(rows["Customer.Picker"], step4, StringComparison.Ordinal); // the step names the field as the form labels it
        }

        // no "you have no permission" word for a CRM control: it is simply not drawn (pack §11)
        Assert.DoesNotContain(words, k => k.Contains("Permission", StringComparison.OrdinalIgnoreCase) || k.Contains("Forbidden", StringComparison.OrdinalIgnoreCase));
    }

    // ── AC-28 (a), (b), (c): the drawing gate ──────────────────────────────────────────────────────────────────

    private static readonly string[] PickerIds = ["id=\"CustomerPicker\"", "id=\"customer-picker-block\""];
    private static readonly string[] ShipToIds = ["id=\"CustomerAddress\"", "id=\"customer-address-block\""];
    private static readonly string[] HandFields =
        ["id=\"ShipToName\"", "id=\"ShipToCountry\"", "id=\"ShipToCity\"", "id=\"ShipToDistrict\"", "id=\"ShipToPostalCode\"", "id=\"ShipToLine1\"", "id=\"ShipToLine2\""];

    [Theory]
    [InlineData(OutboundCreate, Create, false)]
    [InlineData(OutboundEdit, Update, true)]
    public async Task AC28_a_without_the_lookup_key_no_CRM_control_is_drawn_and_the_hand_fields_are_open(string view, string pageKey, bool edit)
    {
        // the ship-to key alone draws nothing either: the address list hangs on the picker
        foreach (var keys in new[] { new[] { pageKey }, new[] { pageKey, CrmShipTo } })
        {
            var html = await RenderAsync(view, "tr", keys);
            Assert.Contains("id=\"outboundForm\"", html, StringComparison.Ordinal);
            Assert.All(PickerIds.Concat(ShipToIds), id => Assert.DoesNotContain(id, html, StringComparison.Ordinal)); // S-FU01-28b
            Assert.DoesNotContain("id=\"btnCustomerRefetch\"", html, StringComparison.Ordinal);
            Assert.All(HandFields, id => Assert.Contains(id, html, StringComparison.Ordinal));
            Assert.DoesNotMatch("id=\"ShipTo(Name|Country|City|District|PostalCode|Line1|Line2)\"[^>]*\\sdisabled", html);
            // Create: nothing of CRM at all; Edit: a saved link shows its badge and "Bağlantıyı kaldır" (the removal calls no CRM — pack §8.4 table row 3)
            Assert.Equal(edit, html.Contains("id=\"customer-link\"", StringComparison.Ordinal));
            Assert.Equal(edit, html.Contains("id=\"btnCustomerUnlink\"", StringComparison.Ordinal));
            Assert.Equal(edit, html.Contains("id=\"CustomerRef\"", StringComparison.Ordinal));
        }
    }

    [Theory]
    [InlineData(OutboundCreate, Create)]
    [InlineData(OutboundEdit, Update)]
    public async Task AC28_b_with_the_lookup_key_alone_the_picker_is_drawn_but_no_address_list_and_no_refetch(string view, string pageKey)
    {
        var html = await RenderAsync(view, "tr", pageKey, CrmLookup);
        Assert.All(PickerIds, id => Assert.Contains(id, html, StringComparison.Ordinal));
        Assert.Contains("id=\"btnCustomerUnlink\"", html, StringComparison.Ordinal);
        Assert.Contains("id=\"CustomerRef\"", html, StringComparison.Ordinal);
        Assert.All(ShipToIds, id => Assert.DoesNotContain(id, html, StringComparison.Ordinal));
        Assert.DoesNotContain("id=\"btnCustomerRefetch\"", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(OutboundCreate, Create, false)]
    [InlineData(OutboundEdit, Update, true)]
    public async Task AC28_c_with_both_keys_every_CRM_control_is_drawn(string view, string pageKey, bool edit)
    {
        var html = await RenderAsync(view, "tr", pageKey, CrmLookup, CrmShipTo);
        Assert.All(PickerIds.Concat(ShipToIds), id => Assert.Contains(id, html, StringComparison.Ordinal));
        Assert.Contains("id=\"btnCustomerUnlink\"", html, StringComparison.Ordinal);
        Assert.Contains("id=\"btnSaveUnlinked\"", html, StringComparison.Ordinal);
        Assert.Equal(edit, html.Contains("id=\"btnCustomerRefetch\"", StringComparison.Ordinal)); // "CRM'den yeniden al" is an Edit action
        // the country is a picker (a select), the district has its field, the codes are hidden fields
        Assert.Matches("<select[^>]*id=\"ShipToCountry\"", html);
        Assert.Matches("<input type=\"hidden\" id=\"ShipToCityRef\"", html);
        Assert.Matches("<input type=\"hidden\" id=\"ShipToDistrictRef\"", html);
        // tr words from the real resx; nothing says "no permission"
        Assert.Contains("CRM müşterisi", html, StringComparison.Ordinal);
        Assert.Contains("Teslimat adresi", html, StringComparison.Ordinal);
        Assert.Contains("İlçe", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AC30_Details_draws_the_badge_holder_and_the_district_row_and_no_CRM_control()
    {
        var html = await RenderAsync(OutboundDetails, "tr", WarehousePermissionKeys.OutboundShipmentsRead, CrmLookup, CrmShipTo);
        Assert.Matches("class=\"[^\"]*d-none[^\"]*\" id=\"d-crm-badge\"", html); // hidden until details.js sees a customerRef
        Assert.Contains("id=\"d-shipto-district\"", html, StringComparison.Ordinal);
        Assert.True(html.IndexOf("id=\"d-shipto-city\"", StringComparison.Ordinal) < html.IndexOf("id=\"d-shipto-district\"", StringComparison.Ordinal));
        Assert.True(html.IndexOf("id=\"d-shipto-district\"", StringComparison.Ordinal) < html.IndexOf("id=\"d-shipto-postal\"", StringComparison.Ordinal));
        Assert.DoesNotContain("CustomerPicker", html, StringComparison.Ordinal);
        Assert.DoesNotMatch("d-shipto-(city|district)-ref|cityRef|districtRef", html);
    }

    // ── countries (A-5): Reference Data for hand entry too, no CRM key ────────────────────────────────────────────────

    [Theory]
    [InlineData("countries", Create)]
    [InlineData("edit-countries", Update)]
    public async Task The_country_list_is_Reference_Data_lowercase_code_and_the_name_in_the_readers_language_without_any_CRM_key(string action, string pageKey)
    {
        var gateway = WithReferenceData(new FakeGateway());
        var body = await InCulture("tr", async () => Body(await Invoke(Outbound(gateway, [pageKey]), action)));

        Assert.True(body.GetProperty("available").GetBoolean());
        var items = body.GetProperty("items").EnumerateArray().Select(i => (i.GetProperty("value").GetString(), i.GetProperty("text").GetString())).ToList();
        Assert.Equal([("de", "Almanya"), ("tr", "Türkiye")], items); // lowercase code, label_tr, sorted by name
        Assert.All(gateway.Requests, r => Assert.StartsWith(Reference("country"), r.Path, StringComparison.Ordinal));

        var down = new FakeGateway();
        var none = Body(await Invoke(Outbound(down, [pageKey]), action));
        Assert.False(none.GetProperty("available").GetBoolean()); // the form lets the country be typed
        Assert.Empty(none.GetProperty("items").EnumerateArray());
    }

    // ── plumbing ─────────────────────────────────────────────────────────────────────────────────────────

    private static Task<IActionResult> Customers(OutboundShipmentsController controller, string action, string? q, int page) => action == "customers"
        ? controller.Customers(q, page, CancellationToken.None)
        : controller.EditCustomers(q, page, CancellationToken.None);

    private static Task<IActionResult> Invoke(OutboundShipmentsController controller, string action) => action switch
    {
        "customers" => controller.Customers("ada", 1, CancellationToken.None),
        "edit-customers" => controller.EditCustomers("ada", 1, CancellationToken.None),
        "customer-ship-to" => controller.CustomerShipTo(Account, CancellationToken.None),
        "edit-customer-ship-to" => controller.EditCustomerShipTo(Account, CancellationToken.None),
        "countries" => controller.Countries(CancellationToken.None),
        _ => controller.EditCountries(CancellationToken.None)
    };

    private static async Task<T> InCulture<T>(string culture, Func<Task<T>> run)
    {
        var before = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        try { return await run(); }
        finally { CultureInfo.CurrentUICulture = before; }
    }

    private static Dictionary<string, string> Rows(string path) =>
        XDocument.Load(path).Root!.Elements("data").ToDictionary(d => (string)d.Attribute("name")!, d => d.Element("value")?.Value ?? string.Empty, StringComparer.Ordinal);

    private static JsonElement Body(IActionResult result)
    {
        var json = Assert.IsType<JsonResult>(result);
        return JsonDocument.Parse(JsonSerializer.Serialize(json.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web))).RootElement;
    }

    private static IConfiguration Configuration() =>
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["GatewayUrl"] = "http://gateway.test" }).Build();

    private static ControllerContext Context()
    {
        var claims = new List<Claim>
        {
            new("tenantId", "66666666-6666-6666-6666-666666666666"), new("sub", "55555555-0000-0000-0000-000000000001"),
            new("legal_entity_id", "77777777-7777-7777-7777-777777777777")
        };
        var http = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
        http.Request.Headers.Cookie = $"{AuthTokenCookies.AccessTokenCookie}=user-token";
        return new ControllerContext { HttpContext = http };
    }

    private static OutboundShipmentsController Outbound(FakeGateway gateway, string[] keys, ILogger<OutboundShipmentsController>? logger = null) =>
        new(new HttpClient(gateway), Configuration(), new Permissions(keys), new KeyLocalizer<OutboundShipmentsIndex>(),
            logger ?? new CapturingLogger()) { ControllerContext = Context() };

    private sealed class Permissions(string[] keys) : IPermissionSnapshot
    {
        public bool Has(string permissionKey) => keys.Contains(permissionKey, StringComparer.OrdinalIgnoreCase);
        public IReadOnlyCollection<string> Keys => keys;
    }

    private sealed class KeyLocalizer<T> : IStringLocalizer<T>
    {
        public LocalizedString this[string name] => new(name, name);
        public LocalizedString this[string name, params object[] arguments] => new(name, name);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
    }

    /// <summary>Keeps every formatted log line (and its exception text) so a test can read what was written.</summary>
    private sealed class CapturingLogger : ILogger<OutboundShipmentsController>
    {
        public List<string> Lines { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            lock (Lines) Lines.Add($"{logLevel} {formatter(state, exception)} {exception}");
        }
    }

    /// <summary>Answers by the longest matching path prefix (404 otherwise) and records every request with its token and tenant.</summary>
    private sealed class FakeGateway : HttpMessageHandler
    {
        private List<(string Prefix, int Status, string Body, string? Correlation)> Routes { get; } = [];

        public List<(string Method, string Path, string? Authorization, string? Tenant, string Body)> Requests { get; } = [];

        public void On(string prefix, int status, string body, string? correlation = null) => Routes.Add((prefix, status, body, correlation));

        /// <summary>The Gateway cannot be reached on this path (a timeout / a refused connection).</summary>
        public void Unreachable(string prefix) => Routes.Add((prefix, 0, string.Empty, null));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.PathAndQuery;
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            lock (Requests)
                Requests.Add((request.Method.Method, path, request.Headers.Authorization?.ToString(),
                    request.Headers.TryGetValues("X-Tenant-Id", out var tenant) ? tenant.Single() : null, body));
            var route = Routes.Where(r => path.StartsWith(r.Prefix, StringComparison.Ordinal)).OrderByDescending(r => r.Prefix.Length).FirstOrDefault();
            if (route.Prefix is null) return new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
            if (route.Status == 0) throw new HttpRequestException("unreachable");
            var response = new HttpResponseMessage((HttpStatusCode)route.Status) { Content = new StringContent(route.Body, Encoding.UTF8, "application/json") };
            if (route.Correlation is not null) response.Headers.Add("X-Correlation-Id", route.Correlation);
            return response;
        }
    }

    private async Task<string> RenderAsync(string viewPath, string culture, params string[] permissions)
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        try
        {
            using var scope = factory.Services.CreateScope();
            var services = scope.ServiceProvider;
            // The token names its company, so the page needs no selector and makes no MDM call while rendering (W-0173-02).
            var claims = new List<Claim>
            {
                new("tenantId", Guid.NewGuid().ToString()), new("tenant_id", Guid.NewGuid().ToString()), new("actor_type", "tenant_user"),
                new("sub", Guid.NewGuid().ToString()), new("legal_entity_id", Guid.NewGuid().ToString())
            };
            claims.AddRange(permissions.Select(p => new Claim("permission", p)));
            var httpContext = new DefaultHttpContext { RequestServices = services, User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) };
            httpContext.Request.Scheme = "https";
            httpContext.Request.Host = new HostString("tenant.test");
            httpContext.Request.Path = "/Warehouse/OutboundShipments";
            services.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

            var engine = services.GetRequiredService<IRazorViewEngine>();
            var found = engine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: false);
            if (!found.Success) throw new InvalidOperationException($"Could not load {viewPath}.");
            var actionContext = new ActionContext(httpContext, new RouteData { Values = { ["controller"] = "OutboundShipments", ["action"] = "Index" } },
                new ActionDescriptor(), new ModelStateDictionary());
            var viewData = new ViewDataDictionary(services.GetRequiredService<IModelMetadataProvider>(), actionContext.ModelState)
            {
                Model = new OutboundShipmentFormViewModel { Id = OutboundId },
                ["OutboundId"] = OutboundId
            };
            var tempData = new TempDataDictionary(httpContext, services.GetRequiredService<ITempDataProvider>());
            await using var writer = new StringWriter();
            await found.View.RenderAsync(new ViewContext(actionContext, found.View, viewData, tempData, writer, new HtmlHelperOptions()));
            return writer.ToString();
        }
        finally
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en");
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        }
    }
}
