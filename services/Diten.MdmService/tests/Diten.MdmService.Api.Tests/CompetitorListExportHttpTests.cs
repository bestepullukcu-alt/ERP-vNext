using System.Net;
using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// WP-MDM-COMP-UI — the competitor products list contract (§NE 1, E2-1 at the HTTP door) and the server export (§NE 2, E2-4)
/// on the production stack (MdmHttpHost: the real controller, permission policy, pipeline, handlers, repositories and class
/// maps over a throwaway replica set). Each test makes its own tenant; the rows are written straight to the store.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class CompetitorListExportHttpTests(MdmHttpHost host)
{
    private const string Read = "mdm.competitor-products.read";
    private const string Manage = "mdm.competitor-products.manage";

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();
    private readonly Guid _tutukon = Guid.NewGuid();
    private readonly Guid _uroflex = Guid.NewGuid();

    private IMongoCollection<CompetitorProduct> Competitors => host.Database.GetCollection<CompetitorProduct>("mdm_competitor_products");

    private HttpClient Reader(Guid? tenant = null) => host.Client(host.Token(tenant ?? _tenant, _user, Read));

    private async Task SeedAsync(int extraActive = 0)
    {
        await host.Database.GetCollection<GlobalProduct>("mdm_global_products").InsertManyAsync(
        [
            new GlobalProduct { Id = _tutukon, TenantId = _tenant, CanonicalCode = "TUTU" + _tenant.ToString("N")[..6], GlobalProductName = "TUTUKON", GlobalProductNameNormalized = "tutukon-" + _tenant.ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved },
            // the same product id in ANOTHER tenant never names a row of this one
            new GlobalProduct { Id = _uroflex, TenantId = Guid.NewGuid(), CanonicalCode = "UROF" + _tenant.ToString("N")[..6], GlobalProductName = "BAŞKA KİRACI", GlobalProductNameNormalized = "urof-" + _tenant.ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved }
        ]);
        var rows = new List<CompetitorProduct>
        {
            Row(_tenant, "Vastarel MR", "Servier", "active", [Price("TR", 186.3m), Price("AE", 42m, "AED")], ["Vastarel"], [_tutukon, _uroflex], "modified-release-tablet"),
            Row(_tenant, "Koronex 100", "Medira İlaç", "inactive", [Price("TR", 120m)], [], [_tutukon], "tablet"),
            Row(_tenant, "Tamsulin", "Atlas Generik", "active", [Price("AZ", 9.8m, "AZN")], [], [_tutukon], "modified-release-capsule"),
            Row(_tenant, "Birleşik", "Atlas", "merged", [Price("TR", 1m)], [], [_tutukon], null),
            Row(_tenant, "Önerilen", "Atlas", "proposed", [Price("TR", 1m)], [], [_tutukon], null),
            Row(Guid.NewGuid(), "Başka Kiracının Kaydı", "Servier", "active", [Price("TR", 5m)], [], [_tutukon], null)
        };
        for (var i = 0; i < extraActive; i++)
        {
            rows.Add(Row(_tenant, $"Ek Kayıt {i:D3}", "Toplu", "active", [Price("TR", 10m + i)], [], [_tutukon], "tablet"));
        }

        await Competitors.InsertManyAsync(rows);
    }

    // ── §NE 1 at the HTTP door (E2-1) ──

    [Fact]
    public async Task A_contract_call_answers_filteredTotal_and_the_legacy_call_does_not()
    {
        await SeedAsync(extraActive: 12);
        var client = Reader();

        var contract = await ReadDataAsync(await client.GetAsync("/api/mdm/competitor-products?start=0&length=10&orderBy=name&orderDir=asc&draw=3"));
        var legacy = await ReadDataAsync(await client.GetAsync("/api/mdm/competitor-products?page=1&pageSize=25"));

        Assert.Equal(10, contract.GetProperty("items").GetArrayLength());
        Assert.Equal(16, contract.GetProperty("total").GetInt32());          // 15 active / inactive + 1 merged, the proposal left out
        Assert.Equal(15, contract.GetProperty("filteredTotal").GetInt32());
        Assert.Equal(new[] { "items", "total", "page", "pageSize", "filteredTotal" }, contract.EnumerateObject().Select(p => p.Name));
        Assert.Equal(new[] { "items", "total", "page", "pageSize" }, legacy.EnumerateObject().Select(p => p.Name));
        Assert.Equal(15, legacy.GetProperty("total").GetInt32());
    }

    [Theory]
    [InlineData("start=0&length=10&orderBy=x")]
    [InlineData("start=0&length=501")]
    [InlineData("start=0&length=10&orderDir=up")]
    public async Task A_contract_call_the_list_cannot_honour_is_a_400(string query)
    {
        var response = await Reader().GetAsync("/api/mdm/competitor-products?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("competitor_list_query_invalid", await response.Content.ReadAsStringAsync());
    }

    // ── §NE 2 — the export (E2-4) ──

    [Fact]
    public async Task The_csv_is_every_matching_row_of_this_tenant_in_the_readers_language_with_our_products_by_name()
    {
        await SeedAsync();
        var request = new HttpRequestMessage(HttpMethod.Get,
            "/api/mdm/competitor-products/export?format=csv&market=TR&orderBy=name&orderDir=desc"
            + "&columns=name,company,formCode,competesWithGlobalProductIds,countryPrices,pricedCount,status");
        request.Headers.Add("Accept-Language", "tr");

        var response = await Reader().SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.StartsWith("text/csv", response.Content.Headers.ContentType?.ToString());
        Assert.Contains("no-store", response.Headers.CacheControl?.ToString());
        var lines = Encoding.UTF8.GetString(await response.Content.ReadAsByteArrayAsync()).TrimStart('﻿')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(x => x.TrimEnd('\r')).ToList();
        Assert.Equal("Rakip ürün,Firma,Form,Ürünlerimiz,Ülkeler,Fiyatlı ülke,Durum", lines[0]);
        Assert.Equal(3, lines.Count);                                          // TR only, active / inactive, this tenant
        Assert.StartsWith("Vastarel MR,Servier,değiştirilmiş salımlı tablet,", lines[1]);
        Assert.Contains("TUTUKON, Adı bilinmeyen ürün", lines[1]);             // another tenant's product is never named here
        Assert.Contains("\"TR, AE\",2,Aktif", lines[1]);
        Assert.StartsWith("Koronex 100,Medira İlaç,tablet,TUTUKON,TR,1,Pasif", lines[2]);
        Assert.DoesNotContain(lines, l => l.Contains("Başka Kiracının", StringComparison.Ordinal) || l.Contains("BAŞKA KİRACI", StringComparison.Ordinal));
    }

    [Fact]
    public async Task The_xlsx_carries_every_matching_row_beyond_one_screen_page_with_every_column_when_none_is_named()
    {
        await SeedAsync(extraActive: 30);

        var response = await Reader().GetAsync("/api/mdm/competitor-products/export?format=xlsx&search=ek%20kay");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var workbook = new XLWorkbook(new MemoryStream(await response.Content.ReadAsByteArrayAsync()));
        var sheet = workbook.Worksheets.First();
        Assert.Equal(new[] { "Competitor product", "Other names", "Company", "Active ingredient", "Form", "Strength / dose", "ATC code",
            "Our products", "Countries", "Priced countries", "Status", "Last change" }, sheet.Row(1).CellsUsed().Select(c => c.GetString()));
        Assert.Equal(31, sheet.RowsUsed().Count());                             // the header + 30 rows (a screen page is 10–100)
    }

    [Theory]
    [InlineData("format=pdf", "EXPORT_FORMAT_INVALID")]
    [InlineData("format=csv&columns=name,secretColumn", "EXPORT_COLUMNS_INVALID")]
    [InlineData("format=csv&orderBy=aliases", "competitor_list_query_invalid")]
    public async Task An_export_the_server_cannot_honour_is_a_400_with_its_code(string query, string code)
    {
        var response = await Reader().GetAsync("/api/mdm/competitor-products/export?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(code, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Reading_the_list_is_the_key_of_its_export_and_nothing_less()
    {
        var reader = await Reader().GetAsync("/api/mdm/competitor-products/export?format=csv");
        var manager = await host.Client(host.Token(_tenant, _user, Manage)).GetAsync("/api/mdm/competitor-products/export?format=csv");

        Assert.Equal(HttpStatusCode.OK, reader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, manager.StatusCode);
    }

    [Fact]
    public async Task An_export_of_more_than_50000_rows_is_a_413_and_no_file()
    {
        var tenant = Guid.NewGuid();
        var rows = Enumerable.Range(0, 50_001).Select(i => Row(tenant, $"Cap {i:D6}", "Cap", "active", [], [], [], null));
        await Competitors.InsertManyAsync(rows, new InsertManyOptions { IsOrdered = false });

        var response = await Reader(tenant).GetAsync("/api/mdm/competitor-products/export?format=csv");

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Contains("EXPORT_TOO_LARGE", await response.Content.ReadAsStringAsync());
    }

    // ── helpers ──

    private static async Task<JsonElement> ReadDataAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("data").Clone();
    }

    private static CompetitorCountryPrice Price(string market, decimal price, string currency = "TRY") => new()
    {
        MarketCode = market, BoxPrice = price, CurrencyCode = currency, ReimbursementStatusCode = "reimbursed",
        ValidFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    private static CompetitorProduct Row(Guid tenant, string name, string company, string status, List<CompetitorCountryPrice> prices,
        List<string> aliases, List<Guid> ours, string? form) => new()
    {
        TenantId = tenant,
        Name = name,
        NormalizedKey = (company + "|" + name + "|" + Guid.NewGuid().ToString("N")).ToLowerInvariant(),
        Company = company,
        Aliases = aliases,
        ActiveIngredients = ["trimetazidin"],
        FormCode = form,
        Strength = "35 mg",
        AtcCode = "C01EB15",
        CompetesWithGlobalProductIds = ours,
        Status = status,
        CountryPrices = prices,
        ProposedBy = status == "proposed" ? "u-rep" : null,
        CreatedBy = "u-seed",
        Version = 0
    };
}
