using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;
using PeriodEntity = Diten.CrmService.Domain.Entities.CyclePeriod;

namespace Diten.CrmService.Application.Tests.VisitPlanning;

[CollectionDefinition(nameof(VisitPlanCyclePeriodsApiCollection), DisableParallelization = true)]
public sealed class VisitPlanCyclePeriodsApiCollection;

/*
 * MOD-0155-FU10 DL-3 (K-FU10-15; AC-26…AC-29) — GET api/crm/visit-plan/cycle-periods through THE REAL CRM HOST (Program.cs:
 * JWT bearer, tenant resolution, permission policies, MVC, the pipeline) on a test-owned mongod: signed tokens, real HTTP,
 * the real period and session stores. Only the user directory (another service) is a fake that always answers. The scope
 * checks read the RAW response text, never the DTO. The rep's keys are the pack's own list (§17.5), not a copy.
 */
[Collection(nameof(VisitPlanCyclePeriodsApiCollection))]
public sealed class VisitPlanCyclePeriodsApiTests : IClassFixture<VisitPlanCyclePeriodsApiFactory>, IAsyncLifetime
{
    private const string Url = "/api/crm/visit-plan/cycle-periods";
    private const string SelectorUrl = "/api/crm/cycle-periods/selector";
    private const string ReadKey = "crm.visit-plan.read";
    private const string TerritoryKey = "crm.territory.read";

    private static readonly string[] Fields = ["cyclePeriodId", "cycleCode", "cycleName", "startDate", "endDate", "cycleStatus"];

    private readonly VisitPlanCyclePeriodsApiFactory _factory;

    public VisitPlanCyclePeriodsApiTests(VisitPlanCyclePeriodsApiFactory factory) => _factory = factory;

    public Task InitializeAsync() => _factory.SeedAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // ---------- AC-26 ----------

    [Fact]
    public async Task Row_has_exactly_six_fields()
    {
        var data = (await ReadAsync(Url, ReadKey)).GetProperty("data");

        Assert.Equal(new[] { "items", "totalCount" }, Names(data));
        var rows = data.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(VisitPlanCyclePeriodsApiFactory.Slots.Length, rows.Count);
        Assert.Equal(rows.Count, data.GetProperty("totalCount").GetInt32());
        Assert.All(rows, r => Assert.Equal(Fields.OrderBy(n => n, StringComparer.Ordinal), Names(r)));
    }

    public static TheoryData<string> ScopeTraces() => new()
    {
        "scopeType", "scopeRef", "countryScope", "legalEntityId", "businessUnitId", "campaignCount", "plannedVisitCount",
        "hasCapacity", "description", "legal-entity:D", "legal-entity:N", "business-unit"
    };

    [Theory]
    [MemberData(nameof(ScopeTraces))]
    public async Task Response_never_carries_scope(string wanted)
    {
        var text = wanted switch
        {
            "legal-entity:D" => VisitPlanCyclePeriodsApiFactory.LegalEntity.ToString("D"),
            "legal-entity:N" => VisitPlanCyclePeriodsApiFactory.LegalEntity.ToString("N"),
            "business-unit" => VisitPlanCyclePeriodsApiFactory.BusinessUnit,
            _ => wanted
        };

        var raw = await RawAsync(Url, ReadKey);

        Assert.Contains("cyclePeriodId", raw, StringComparison.Ordinal); // rows did come back
        Assert.DoesNotContain(text, raw, StringComparison.OrdinalIgnoreCase);
        if (wanted.Contains(':') || wanted is "scopeType" or "legalEntityId" or "business-unit")
        {
            // the same store does carry it: the selector answers it, so the check above is not vacuous
            Assert.True(wanted == "legal-entity:N"
                || (await RawAsync(SelectorUrl, TerritoryKey)).Contains(text, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public async Task Rows_equal_the_selector_rows_in_the_same_order()
    {
        var rows = (await ReadAsync(Url, ReadKey)).GetProperty("data").GetProperty("items").EnumerateArray().ToList();
        var selector = (await ReadAsync(SelectorUrl, TerritoryKey)).GetProperty("data").GetProperty("items").EnumerateArray().ToList();

        Assert.Equal(VisitPlanCyclePeriodsApiFactory.Slots.Length, selector.Count);
        Assert.Equal(selector.Select(Six), rows.Select(Six));
        Assert.All(rows, r => Assert.All(Fields, f => Assert.False(string.IsNullOrWhiteSpace(r.GetProperty(f).GetString()), f)));

        // the order is measured, not assumed: year descending, sequence ascending — and not the insertion order
        var order = selector.Select(r => (Year: r.GetProperty("year").GetInt32(), Sequence: r.GetProperty("sequenceInYear").GetInt32())).ToList();
        Assert.Equal(order.OrderByDescending(o => o.Year).ThenBy(o => o.Sequence), order);
        Assert.NotEqual(VisitPlanCyclePeriodsApiFactory.Slots.Select(_factory.IdOf).ToList(), rows.Select(Id));
    }

    // ---------- AC-27 ----------

    public static TheoryData<string> Slots()
    {
        var data = new TheoryData<string>();
        foreach (var slot in VisitPlanCyclePeriodsApiFactory.Slots)
        {
            data.Add(slot);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Slots))]
    public async Task Every_seeded_period_is_listed(string period)
    {
        var row = Assert.Single(
            (await ReadAsync(Url, ReadKey)).GetProperty("data").GetProperty("items").EnumerateArray(),
            r => Id(r) == _factory.IdOf(period));

        Assert.Equal(period.Split('/')[0], row.GetProperty("cycleStatus").GetString());
    }

    [Fact]
    public async Task Rep_without_territory_key_opens_a_plan_for_every_open_listed_period()
    {
        var keys = RepKeys();
        Assert.DoesNotContain(TerritoryKey, keys);
        var token = _factory.Token(VisitPlanCyclePeriodsApiFactory.Tenant, keys);

        var list = await _factory.SendAsync(HttpMethod.Get, Url, token, VisitPlanCyclePeriodsApiFactory.Tenant);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        var today = DateTime.UtcNow.Date;
        var open = (await Json(list)).GetProperty("data").GetProperty("items").EnumerateArray()
            .Where(r => r.GetProperty("cycleStatus").GetString() != CyclePeriodStatuses.Closed
                        && r.GetProperty("endDate").GetDateTimeOffset().UtcDateTime.Date >= today)
            .Select(Id).ToList();
        // draft and active × current and future × four scopes
        Assert.Equal(16, open.Count);

        foreach (var period in open)
        {
            var created = await _factory.SendAsync(HttpMethod.Post, "/api/crm/visit-plan/sessions", token, VisitPlanCyclePeriodsApiFactory.Tenant, new
            {
                cyclePeriodId = period,
                selectedAccountIds = Array.Empty<Guid>(),
                selectedPharmacyIds = Array.Empty<Guid>(),
                selectedContacts = Array.Empty<object>()
            });
            Assert.True(created.StatusCode == HttpStatusCode.Created, $"{_factory.SlotOf(period)}: {(int)created.StatusCode} {await created.Content.ReadAsStringAsync()}");
        }
    }

    // ---------- AC-28 ----------

    [Fact]
    public async Task Foreign_period_is_absent_and_present_for_its_owner()
    {
        var mine = await RawAsync(Url, ReadKey);
        var theirs = await RawAsync(Url, ReadKey, VisitPlanCyclePeriodsApiFactory.OtherTenant);

        Assert.DoesNotContain(_factory.ForeignPeriod.ToString("D"), mine, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(_factory.ForeignPeriod.ToString("D"), theirs, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(_factory.IdOf(VisitPlanCyclePeriodsApiFactory.Slots[0]).ToString("D"), theirs, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Deleted_period_is_absent()
        => Assert.DoesNotContain(_factory.DeletedPeriod.ToString("D"), await RawAsync(Url, ReadKey), StringComparison.OrdinalIgnoreCase);

    // ---------- AC-29 ----------

    [Fact]
    public async Task Without_key_is_403()
    {
        foreach (var keys in new[] { Array.Empty<string>(), [TerritoryKey, "crm.visit-plan.generate"] })
        {
            var response = await _factory.SendAsync(
                HttpMethod.Get, Url, _factory.Token(VisitPlanCyclePeriodsApiFactory.Tenant, keys), VisitPlanCyclePeriodsApiFactory.Tenant);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }

    [Fact]
    public async Task Without_token_is_401()
        => Assert.Equal(HttpStatusCode.Unauthorized,
            (await _factory.SendAsync(HttpMethod.Get, Url, token: null, VisitPlanCyclePeriodsApiFactory.Tenant)).StatusCode);

    [Theory]
    [InlineData("/api/crm/cycle-periods")]
    [InlineData("/api/crm/cycle-periods/selector")]
    [InlineData("/api/crm/cycle-periods/scope-options")]
    [InlineData("/api/crm/campaigns")]
    [InlineData("/api/crm/segments")]
    [InlineData("/api/crm/visit-frequency-policies")]
    public async Task Rep_token_is_still_403(string endpoint)
    {
        var response = await _factory.SendAsync(
            HttpMethod.Get, endpoint, _factory.Token(VisitPlanCyclePeriodsApiFactory.Tenant, RepKeys()), VisitPlanCyclePeriodsApiFactory.Tenant);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------- helpers ----------

    private async Task<string> RawAsync(string url, string key, Guid? tenant = null)
    {
        var of = tenant ?? VisitPlanCyclePeriodsApiFactory.Tenant;
        var response = await _factory.SendAsync(HttpMethod.Get, url, _factory.Token(of, key), of);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync();
    }

    private async Task<JsonElement> ReadAsync(string url, string key)
    {
        using var doc = JsonDocument.Parse(await RawAsync(url, key));
        return doc.RootElement.Clone();
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response)
    {
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return doc.RootElement.Clone();
    }

    private static string[] Names(JsonElement element)
        => element.EnumerateObject().Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal).ToArray();

    private static Guid Id(JsonElement row) => row.GetProperty("cyclePeriodId").GetGuid();

    private static string Six(JsonElement row) => string.Join('|', Fields.Select(f => f + "=" + row.GetProperty(f).GetRawText()));

    /// <summary>The rep's 21 keys, read from the pack's §17.5 block; a missing file, block or key fails the test.</summary>
    private static string[] RepKeys()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (!File.Exists(Path.Combine(dir.FullName, "AGENTS.md")))
            {
                continue;
            }

            var pack = File.ReadAllLines(Path.Combine(
                dir.FullName, "execution", "domains", "commercial-suite", "module-packs", "MOD-0155-FU10-rep-visit-provenance-gate.md"));
            var start = Array.FindIndex(pack, l => l.Trim() == "[anahtarlar 21]");
            Assert.True(start > 0, "the pack's key list was not found");
            var keys = pack.Skip(start + 1).TakeWhile(l => l.Trim().Length > 0).Select(l => l.Trim()).ToArray();
            Assert.Equal(21, keys.Length);
            return keys;
        }

        throw new InvalidOperationException("The repository root was not found above the test binaries.");
    }
}

/// <summary>Hosts the real CRM Api on a test-owned mongod (the <c>AccountLookupApiFactory</c> pattern) and seeds, once, one
/// period per status × time × scope, a deleted one and one of another tenant.</summary>
public sealed class VisitPlanCyclePeriodsApiFactory : WebApplicationFactory<Program>
{
    public static readonly Guid Tenant = Guid.NewGuid();
    public static readonly Guid OtherTenant = Guid.NewGuid();
    public static readonly Guid LegalEntity = Guid.NewGuid();
    public const string BusinessUnit = "zz-hospital-unit";

    /// <summary>status / time / scope — 3 × 3 × 4 = 36 periods.</summary>
    public static readonly string[] Slots =
        (from status in new[] { CyclePeriodStatuses.Draft, CyclePeriodStatuses.Active, CyclePeriodStatuses.Closed }
         from time in new[] { "past", "current", "future" }
         from scope in new[]
         {
             CyclePeriodScopeTypes.Tenant, CyclePeriodScopeTypes.Country, CyclePeriodScopeTypes.LegalEntity, CyclePeriodScopeTypes.BusinessUnit
         }
         select $"{status}/{time}/{scope}").ToArray();

    private const string Issuer = "diten-auth-service";
    private const string Audience = "diten-erp";
    private static readonly object EnvironmentGate = new();
    private readonly DisposableCrmMongod _mongod = new();
    private readonly string _secret = "crm-visit-plan-periods-tests-only-signing-key-" + Guid.NewGuid().ToString("N");
    private readonly Dictionary<string, Guid> _ids = Slots.ToDictionary(s => s, _ => Guid.NewGuid(), StringComparer.Ordinal);
    private readonly SemaphoreSlim _seedGate = new(1, 1);
    private bool _seeded;

    public Guid DeletedPeriod { get; } = Guid.NewGuid();

    public Guid ForeignPeriod { get; } = Guid.NewGuid();

    public Guid IdOf(string slot) => _ids[slot];

    public string SlotOf(Guid id) => _ids.FirstOrDefault(x => x.Value == id).Key ?? id.ToString("D");

    public async Task SeedAsync()
    {
        await _seedGate.WaitAsync();
        try
        {
            if (_seeded)
            {
                return;
            }

            using var scope = Services.CreateScope();
            var store = scope.ServiceProvider.GetRequiredService<ICyclePeriodRepository>();
            for (var i = 0; i < Slots.Length; i++)
            {
                await store.InsertAsync(Period(_ids[Slots[i]], Tenant, Slots[i], i), default);
            }

            var deleted = Period(DeletedPeriod, Tenant, Slots[16], 90);
            deleted.IsDeleted = true;
            deleted.DeletedAt = DateTime.UtcNow;
            await store.InsertAsync(deleted, default);
            await store.InsertAsync(Period(ForeignPeriod, OtherTenant, Slots[16], 91), default);
            _seeded = true;
        }
        finally
        {
            _seedGate.Release();
        }
    }

    private static PeriodEntity Period(Guid id, Guid tenant, string slot, int number)
    {
        var parts = slot.Split('/', 3);
        var today = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);
        var (from, to) = parts[1] switch { "past" => (-90, -31), "current" => (-10, 20), _ => (40, 70) };
        return new PeriodEntity
        {
            Id = id,
            TenantId = tenant,
            CycleCode = $"P-{number:D2}",
            CycleName = $"Dönem {number:D2}",
            // years and sequences run against the insertion order, so an unsorted answer differs
            Year = 2025 + number % 3,
            SequenceInYear = 100 - number,
            StartDate = today.AddDays(from),
            EndDate = today.AddDays(to),
            ScopeType = parts[2],
            CountryScope = parts[2] == CyclePeriodScopeTypes.Country ? "TR" : null,
            LegalEntityId = parts[2] == CyclePeriodScopeTypes.LegalEntity ? LegalEntity : null,
            BusinessUnitId = parts[2] == CyclePeriodScopeTypes.BusinessUnit ? BusinessUnit : null,
            Description = "scope note",
            CycleStatus = parts[0]
        };
    }

    public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, string? token, Guid tenant, object? body = null)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Add("X-Tenant-Id", tenant.ToString());
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (body is not null)
        {
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
        }

        var response = await client.SendAsync(request);
        await response.Content.LoadIntoBufferAsync();
        return response;
    }

    public string Token(Guid tenant, params string[] permissions)
    {
        var claims = new Dictionary<string, object> { ["sub"] = Guid.NewGuid().ToString(), ["tenant_id"] = tenant.ToString() };
        if (permissions.Length > 0)
        {
            claims["permission"] = permissions;
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret)), SecurityAlgorithms.HmacSha256)
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        lock (EnvironmentGate)
        {
            var settings = new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["ASPNETCORE_ENVIRONMENT"] = "Testing",
                ["Mongo__ConnectionString"] = _mongod.ConnectionString,
                ["Mongo__DatabaseName"] = "crm_visit_plan_cycle_periods_api_tests",
                ["JwtSettings__Secret"] = _secret,
                ["JwtSettings__Issuer"] = Issuer,
                ["JwtSettings__Audience"] = Audience,
                ["CentralAudit__DispatcherEnabled"] = "false",
                ["PlatformRegistration__BaseUrl"] = string.Empty,
                ["PlatformRegistration__InternalApiKey"] = string.Empty
            };
            var previous = settings.Keys.ToDictionary(k => k, Environment.GetEnvironmentVariable);
            foreach (var (key, value) in settings)
            {
                Environment.SetEnvironmentVariable(key, value);
            }

            try
            {
                return base.CreateHost(builder);
            }
            finally
            {
                foreach (var (key, value) in previous)
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }
    }

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        => builder.ConfigureTestServices(services => services.AddScoped<IUserDisplayNameResolver, AnsweringUserDirectory>());

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _mongod.Dispose();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        _mongod.Dispose();
    }

    private sealed class AnsweringUserDirectory : IUserDisplayNameResolver
    {
        public Task<IReadOnlyDictionary<Guid, string>> ResolveAsync(
            IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyDictionary<Guid, string>>(userIds.Distinct().ToDictionary(id => id, _ => "Test Rep"));
    }
}
