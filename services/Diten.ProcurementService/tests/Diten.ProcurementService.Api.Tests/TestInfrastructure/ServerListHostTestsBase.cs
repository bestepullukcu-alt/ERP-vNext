using System.IdentityModel.Tokens.Jwt;
using System.IO.Compression;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.TestInfrastructure;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 — the REAL Procurement host for the server-mode list tests: <see cref="ProcurementApiFactory"/>'s
/// settings plus the export cap seam (<c>ListExport:MaxRows</c>, which may only LOWER the building block's 50 000 — the
/// packs' "sınır, yapı bloğunun sabitini test için düşüren ayarla ölçülür").
/// </summary>
public sealed class ServerListApiFactory(ProcurementMongoReplicaSet mongo, int? exportMaxRows = null) : WebApplicationFactory<Program>
{
    private const string Issuer = "procurement-list-tests";
    private static readonly string Secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private Dictionary<string, string?> Settings => new()
    {
        ["Mongo:ConnectionString"] = mongo.ConnectionString,
        ["Mongo:DatabaseName"] = ProcurementMongoReplicaSet.DatabaseName,
        ["JwtSettings:Secret"] = Secret,
        ["JwtSettings:Issuer"] = Issuer,
        ["JwtSettings:Audience"] = Issuer,
        ["Inventory:Mode"] = "Mock",
        ["CentralAudit:DispatcherEnabled"] = "false",
        ["PlatformRegistration:InternalApiKey"] = "",
        ["PlatformRegistration:BaseUrl"] = "",
        ["TenantResolution:DevBypassEnabled"] = "false",
        ["ListExport:MaxRows"] = exportMaxRows?.ToString(System.Globalization.CultureInfo.InvariantCulture)
    };

    public IMongoDatabase Database => mongo.Client.GetDatabase(ProcurementMongoReplicaSet.DatabaseName);

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(Settings));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(Settings));
    }

    public HttpClient ClientFor(Guid tenant, Guid company, params string[] permissions)
    {
        var claims = new List<Claim> { new("tenant_id", tenant.ToString()), new("sub", Guid.NewGuid().ToString()), new("name", "List Tester") };
        claims.AddRange(permissions.Select(p => new Claim("permission", p)));
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(Issuer, Issuer, claims, expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)));

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString());
        client.DefaultRequestHeaders.Add("X-Legal-Entity-Id", company.ToString());
        return client;
    }
}

/// <summary>One seeded list record: its code, its status (enum name), whose it is, and whether it is soft-deleted.</summary>
public sealed record ServerListSeed(string Code, string Status, Guid Tenant, Guid Company, bool Deleted, int Index);

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (the packs' DL-5: AC-C3, AC-C5, AC-C7 and their §17 SC sabotages) — the server-mode list and
/// export rules every Procurement list must hold, measured on the REAL host over the test replica set (real Mongo, real
/// permission check, real tenant middleware). Each list's test class (in its module folder) says what its records look
/// like; the rules are written once, here.
/// </summary>
public abstract class ServerListHostTestsBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid Company = Guid.NewGuid();
    protected ServerListApiFactory Factory = null!;
    protected ProcurementMongoReplicaSet Mongo => mongo;

    // ------------------------------------------------------------------------------------------- what a list declares
    protected abstract string ListPath { get; }
    protected abstract string ExportPath { get; }
    protected abstract string ReadPermission { get; }

    /// <summary>The item's code field in the list JSON and its export column key.</summary>
    protected abstract string CodeKey { get; }

    /// <summary>The code of the <paramref name="index"/>-th seeded record (codes sort in index order).</summary>
    protected abstract string CodeOf(int index);

    /// <summary>The legacy cursor of the <paramref name="index"/>-th record (the list's default order key).</summary>
    protected virtual string CursorOf(int index) => CodeOf(index);

    /// <summary>The repeated status filter (<c>statuses</c>; the exception queue: <c>status</c>).</summary>
    protected abstract string StatusesParam { get; }

    /// <summary>The single filter that may not travel with the repeated one, as <c>name=value</c> (null = the list has none).</summary>
    protected abstract string? SingleStatusPair { get; }

    /// <summary>Three distinct status names of the list's enum.</summary>
    protected abstract string[] Statuses { get; }

    /// <summary>The export whitelist in the screen's order.</summary>
    protected abstract string[] ExportKeys { get; }

    /// <summary>The screen resx (under frontend/Diten.Web/Resources/) and key of the code column's header.</summary>
    protected abstract (string Resx, string Key) CodeHeader { get; }

    /// <summary>Keys that look like columns but are not sort keys (always includes a made-up one).</summary>
    protected virtual string[] NonOrderKeys => ["tenantId"];

    protected abstract Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds);

    // ------------------------------------------------------------------------------------------------------- lifecycle
    public async Task InitializeAsync()
    {
        await mongo.FreshDatabaseAsync();
        Factory = new ServerListApiFactory(mongo);
        _ = Factory.Server;
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    protected HttpClient Reader() => Factory.ClientFor(Tenant, Company, ReadPermission);

    protected Task SeedAsync(int count, Func<int, string>? status = null, Guid? tenant = null, Guid? company = null, bool deleted = false, int from = 1) =>
        InsertAsync(Factory.Database, Enumerable.Range(from, count)
            .Select(i => new ServerListSeed(CodeOf(i), status?.Invoke(i) ?? Statuses[0], tenant ?? Tenant, company ?? Company, deleted, i)).ToList());

    protected static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    protected static List<string> Codes(JsonElement page, string key) =>
        page.GetProperty("items").EnumerateArray().Select(i => i.GetProperty(key).GetString()!).ToList();

    protected static async Task<List<string[]>> CsvAsync(HttpResponseMessage response)
    {
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{(int)response.StatusCode} {Encoding.UTF8.GetString(bytes)}");
        Assert.StartsWith("text/csv", response.Content.Headers.ContentType?.MediaType ?? string.Empty);
        var text = Encoding.UTF8.GetString(bytes).TrimStart('﻿');
        return text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Select(ParseCsvLine).ToList();
    }

    private static string[] ParseCsvLine(string line)
    {
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < line.Length; i++)
        {
            var ch = line[i];
            if (quoted)
            {
                if (ch == '"' && i + 1 < line.Length && line[i + 1] == '"') { cell.Append('"'); i++; }
                else if (ch == '"') quoted = false;
                else cell.Append(ch);
            }
            else if (ch == '"') quoted = true;
            else if (ch == ',') { cells.Add(cell.ToString()); cell.Clear(); }
            else cell.Append(ch);
        }

        cells.Add(cell.ToString());
        return cells.ToArray();
    }

    protected static async Task AssertRefusedAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, $"expected {(int)status}, got {(int)response.StatusCode} {text}");
        Assert.Contains(code, text, StringComparison.Ordinal);
    }

    protected static string ScreenWord(string resx, string key, string lang)
    {
        var path = Path.Combine(SupplierRepoRoot(), "frontend", "Diten.Web", "Resources", $"{resx}.{lang}.resx");
        return XDocument.Load(path).Root!.Elements("data").Single(d => (string)d.Attribute("name")! == key).Element("value")!.Value;
    }

    private static string SupplierRepoRoot() => Suppliers.Contract.SupplierContractChecks.RepoRoot;

    // ================================================================================================ AC-C3 / AC-C7
    [Fact]
    public async Task Parameterless_call_keeps_todays_cursor_page()
    {
        await SeedAsync(51);
        var page = await DataAsync(await Reader().GetAsync(ListPath));
        Assert.Equal(50, page.GetProperty("items").GetArrayLength());
        Assert.Equal(CursorOf(50), page.GetProperty("nextCursor").GetString());
        Assert.True(page.TryGetProperty("contractVersion", out _));
        Assert.False(page.TryGetProperty("total", out _));
    }

    [Fact]
    public async Task Server_mode_reaches_the_51st_record_with_total_and_filtered_total()
    {
        await SeedAsync(51);
        var reader = Reader();
        var first = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=50&draw=3"));
        Assert.Equal(50, first.GetProperty("items").GetArrayLength());
        Assert.Equal(51, first.GetProperty("total").GetInt64());
        Assert.Equal(51, first.GetProperty("filteredTotal").GetInt64());
        Assert.False(first.TryGetProperty("nextCursor", out _));

        var second = await DataAsync(await reader.GetAsync($"{ListPath}?start=50&length=50"));
        Assert.Equal([CodeOf(51)], Codes(second, CodeKey));
    }

    [Fact]
    public async Task Counts_and_rows_are_scoped_to_the_tenant_and_the_company_and_skip_deleted_records()
    {
        await SeedAsync(3);
        await SeedAsync(2, tenant: Guid.NewGuid(), from: 4);        // another tenant, SAME company id: only TenantId tells them apart
        await SeedAsync(2, company: Guid.NewGuid(), from: 6);       // same tenant, another company
        await SeedAsync(1, deleted: true, from: 8);                  // soft-deleted

        var page = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=500"));
        Assert.Equal(3, page.GetProperty("total").GetInt64());
        Assert.Equal(3, page.GetProperty("filteredTotal").GetInt64());
        Assert.Equal([CodeOf(1), CodeOf(2), CodeOf(3)], Codes(page, CodeKey));
    }

    [Fact]
    public async Task Repeated_status_filter_applies_every_value_beyond_the_first_50()
    {
        // 60 records: index % 3 → Statuses[0], [1], [2]. The first two together, and records past 50 are among them.
        await SeedAsync(60, i => Statuses[i % 3]);
        var selected = new[] { Statuses[0], Statuses[1] };
        var expected = Enumerable.Range(1, 60).Where(i => selected.Contains(Statuses[i % 3])).Select(CodeOf).ToList();
        var page = await DataAsync(await Reader().GetAsync(
            $"{ListPath}?start=0&length=500&{StatusesParam}={Statuses[0]}&{StatusesParam}={Statuses[1]}&orderBy={CodeKey}"));
        Assert.Equal(60, page.GetProperty("total").GetInt64());
        Assert.Equal(expected.Count, page.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(expected, Codes(page, CodeKey));
        Assert.Contains(expected, c => string.CompareOrdinal(c, CodeOf(50)) > 0);
    }

    [Fact]
    public async Task Single_and_repeated_filter_together_and_unknown_values_are_400()
    {
        await SeedAsync(2);
        var reader = Reader();
        if (SingleStatusPair is { } single)
            Assert.Equal(HttpStatusCode.BadRequest, (await reader.GetAsync($"{ListPath}?start=0&length=10&{single}&{StatusesParam}={Statuses[0]}")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await reader.GetAsync($"{ListPath}?start=0&length=10&{StatusesParam}=NoSuchStatus")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await reader.GetAsync($"{ListPath}?start=0&length=10&{StatusesParam}=99")).StatusCode);
    }

    [Fact]
    public async Task OrderBy_outside_the_whitelist_bad_orderDir_and_length_out_of_range_are_400()
    {
        await SeedAsync(2);
        var reader = Reader();
        foreach (var key in NonOrderKeys)
            await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&orderBy={key}"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&orderBy={CodeKey}&orderDir=sideways"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=0"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=501"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        Assert.Equal(HttpStatusCode.OK, (await reader.GetAsync($"{ListPath}?start=0&length=500")).StatusCode);
    }

    [Fact]
    public async Task Cursor_together_with_start_or_length_is_400()
    {
        await SeedAsync(2);
        var reader = Reader();
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&cursor={CodeOf(1)}"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?length=10&cursor={CodeOf(1)}"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
    }

    [Fact]
    public async Task Order_by_the_code_descending_and_search_as_case_insensitive_plain_text()
    {
        await SeedAsync(12);
        var reader = Reader();
        var desc = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=3&orderBy={CodeKey}&orderDir=desc"));
        Assert.Equal([CodeOf(12), CodeOf(11), CodeOf(10)], Codes(desc, CodeKey));

        var needle = CodeOf(11).ToLowerInvariant();
        var found = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&search={Uri.EscapeDataString(needle)}"));
        Assert.Equal([CodeOf(11)], Codes(found, CodeKey));
        Assert.Equal(12, found.GetProperty("total").GetInt64());
        Assert.Equal(1, found.GetProperty("filteredTotal").GetInt64());

        var pattern = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&search={Uri.EscapeDataString(".*")}"));
        Assert.Equal(0, pattern.GetProperty("filteredTotal").GetInt64());
    }

    [Fact]
    public async Task Without_the_read_permission_the_list_and_the_export_are_403()
    {
        var other = Factory.ClientFor(Tenant, Company, "procurement.something.read");
        Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync($"{ListPath}?start=0&length=10")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync($"{ExportPath}?format=csv")).StatusCode);
    }

    // ===================================================================================================== AC-C5
    [Fact]
    public async Task Export_writes_every_matching_row_in_the_requested_columns_and_order()
    {
        await SeedAsync(51);
        var reader = Reader();
        var all = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv"));
        Assert.Equal(52, all.Count);                                   // header + 51 rows, page size irrelevant
        Assert.Equal(ExportKeys.Length, all[0].Length);

        var reversed = ExportKeys.Reverse().ToArray();
        var picked = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv&columns={string.Join(',', reversed)}&orderBy={CodeKey}&orderDir=desc"));
        Assert.Equal(reversed.Length, picked[0].Length);
        Assert.Equal(CodeOf(51), picked[1][Array.IndexOf(reversed, CodeKey)]);
        Assert.Equal(CodeOf(1), picked[^1][Array.IndexOf(reversed, CodeKey)]);
    }

    [Fact]
    public async Task Export_xlsx_is_a_spreadsheet_file()
    {
        await SeedAsync(3);
        var response = await Reader().GetAsync($"{ExportPath}?format=xlsx");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
        using var zip = new ZipArchive(new MemoryStream(await response.Content.ReadAsByteArrayAsync()));
        Assert.Contains(zip.Entries, e => e.FullName.StartsWith("xl/worksheets/", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Export_refuses_an_unknown_column_and_an_unknown_format_and_a_bad_order()
    {
        await SeedAsync(2);
        var reader = Reader();
        await AssertRefusedAsync(await reader.GetAsync($"{ExportPath}?format=csv&columns={CodeKey},tenantId"), HttpStatusCode.BadRequest, "EXPORT_COLUMNS_INVALID");
        await AssertRefusedAsync(await reader.GetAsync($"{ExportPath}?format=pdf"), HttpStatusCode.BadRequest, "EXPORT_FORMAT_INVALID");
        await AssertRefusedAsync(await reader.GetAsync($"{ExportPath}?format=csv&orderBy={NonOrderKeys[0]}"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");
    }

    [Fact]
    public async Task Export_beyond_the_cap_is_413_and_no_file()
    {
        Factory.Dispose();
        Factory = new ServerListApiFactory(Mongo, exportMaxRows: 10);
        _ = Factory.Server;
        await SeedAsync(11);
        var reader = Reader();
        var refused = await reader.GetAsync($"{ExportPath}?format=csv");
        await AssertRefusedAsync(refused, HttpStatusCode.RequestEntityTooLarge, "EXPORT_TOO_LARGE");
        Assert.DoesNotContain("text/csv", refused.Content.Headers.ContentType?.MediaType ?? string.Empty);

        // narrowed to the cap → the file
        var narrowed = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv&search={Uri.EscapeDataString(CodeOf(1))}"));
        Assert.Equal(2, narrowed.Count);
    }

    [Fact]
    public async Task Export_holds_no_other_tenant_no_other_company_and_no_deleted_record()
    {
        await SeedAsync(2);
        await SeedAsync(2, tenant: Guid.NewGuid(), from: 3);
        await SeedAsync(2, company: Guid.NewGuid(), from: 5);
        await SeedAsync(1, deleted: true, from: 7);
        var rows = await CsvAsync(await Reader().GetAsync($"{ExportPath}?format=csv&columns={CodeKey}"));
        Assert.Equal([CodeOf(1), CodeOf(2)], rows.Skip(1).Select(r => r[0]).ToList());
    }

    [Fact]
    public async Task Export_headers_follow_the_request_culture_and_equal_the_screen_words()
    {
        await SeedAsync(1);
        foreach (var lang in new[] { "tr", "ar", "en" })
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{ExportPath}?format=csv&columns={CodeKey}");
            request.Headers.AcceptLanguage.ParseAdd(lang);
            var rows = await CsvAsync(await Reader().SendAsync(request));
            Assert.Equal(ScreenWord(CodeHeader.Resx, CodeHeader.Key, lang), rows[0][0]);
        }
    }

    [Fact]
    public async Task Export_neutralises_a_formula_looking_cell()
    {
        await InsertAsync(Factory.Database, [new ServerListSeed("=HYPERLINK(\"x\")", Statuses[0], Tenant, Company, false, 1)]);
        var rows = await CsvAsync(await Reader().GetAsync($"{ExportPath}?format=csv&columns={CodeKey}"));
        Assert.Equal("'=HYPERLINK(\"x\")", rows[1][0]);
    }
}
