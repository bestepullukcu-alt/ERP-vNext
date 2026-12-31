using System.Net;
using System.Text.Json;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Middleware;
using Diten.Platform.Application.Features.WorkingHours;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.TimeEntry;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.WorkingHours;

/// <summary>One disposable mongod for this class (never the shared 27017); isolation inside it is by TenantId.</summary>
public sealed class TenantTimeZoneMongoFixture : IAsyncLifetime
{
    private DisposableStandaloneMongo? _mongo;

    public IPlatformDbContext DbContext { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        PlatformTestSerializers.Register();
        _mongo = await DisposableStandaloneMongo.StartAsync();
        var database = _mongo.CreateDatabase();
        DbContext = new PlatformDbContext(_mongo.Client, database);
        await PlatformSchemaManifest.ApplyAsync(database, [SchemaProfile.TimeEntry]);
    }

    public async Task DisposeAsync()
    {
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }
}

/// <summary>
/// MOD-0024 DL-1, pack §23 D4-1 / D4-2 — <c>GET /api/internal/tenants/{tenantId}/time-zone</c> on the wire: the real
/// route, controller, MediatR handler, tenant-resolution middleware and Mongo repositories. "Could not be read" is a
/// real read failure (a stored value of the wrong BSON type), not a double.
/// </summary>
public sealed class TenantTimeZoneInternalHttpMongoTests : IClassFixture<TenantTimeZoneMongoFixture>, IDisposable
{
    private const string TestKey = "test-only-internal-key-m24dl1";
    private const string Istanbul = "Europe/Istanbul";
    private const string NewYork = "America/New_York";
    private const string Madrid = "Europe/Madrid";

    private readonly IPlatformDbContext _db;
    private readonly TestServer _server;

    public TenantTimeZoneInternalHttpMongoTests(TenantTimeZoneMongoFixture fixture)
    {
        _db = fixture.DbContext;
        _server = CreateServer(TestKey);
    }

    public void Dispose() => _server.Dispose();

    // ── D4-1 — the source and the zone in every step of the chain ────────────────────────────────────────────────

    [Fact]
    public async Task A_company_with_a_zone_answers_its_own_zone()
    {
        var tenant = await SeedTenantAsync();
        var company = await SeedCompanyAsync(tenant, Madrid);

        AssertZone(await GetAsync(tenant, company), tenant, company, Madrid, "legal-entity");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task A_company_row_with_no_value_answers_the_tenant_setting(string? written)
    {
        var tenant = await SeedTenantAsync();
        var company = await SeedCompanyAsync(tenant, written);

        AssertZone(await GetAsync(tenant, company), tenant, company, Istanbul, "tenant-setting");
    }

    [Fact]
    public async Task An_unknown_company_and_no_company_both_answer_the_tenant_setting()
    {
        var tenant = await SeedTenantAsync();
        var unknown = Guid.NewGuid();

        AssertZone(await GetAsync(tenant, unknown), tenant, unknown, Istanbul, "tenant-setting");
        AssertZone(await GetAsync(tenant, null), tenant, null, Istanbul, "tenant-setting");
    }

    [Fact]
    public async Task An_empty_tenant_setting_answers_the_tenant_default()
    {
        var tenant = await SeedTenantAsync(setting: "");
        var company = await SeedCompanyAsync(tenant, null);

        AssertZone(await GetAsync(tenant, company), tenant, company, NewYork, "tenant-default");
    }

    [Fact]
    public async Task With_no_tenant_value_at_all_the_answer_is_utc()
    {
        var tenant = await SeedTenantAsync(setting: "", profileDefault: "");

        AssertZone(await GetAsync(tenant, null), tenant, null, TimeZoneInfo.Utc.Id, "utc-fallback");
    }

    /// <summary>The strict "exactly as the server names it" rule is for company values only.</summary>
    [Fact]
    public async Task The_tenant_values_keep_the_lenient_reading()
    {
        var tenant = await SeedTenantAsync(setting: $"  {Istanbul} ");

        AssertZone(await GetAsync(tenant, null), tenant, null, Istanbul, "tenant-setting");
    }

    // ── D4-2 — unreadable is 503, never a quiet tenant zone ──────────────────────────────────────────────────────

    [Fact]
    public async Task A_failing_tenant_read_is_503()
    {
        var tenant = await SeedTenantAsync();
        await Tenants.UpdateOneAsync(
            Builders<Tenant>.Filter.Eq(x => x.Id, tenant),
            new BsonDocument("$set", new BsonDocument("DefaultTimezone", 5)));

        AssertUnreadable(await GetAsync(tenant, null));
    }

    [Fact]
    public async Task A_failing_company_setting_read_is_503()
    {
        var tenant = await SeedTenantAsync();
        var company = await SeedCompanyAsync(tenant, Madrid);
        await _db.Database.GetCollection<BsonDocument>(PlatformCollections.TimeEntryLegalEntitySettings).UpdateManyAsync(
            Builders<BsonDocument>.Filter.Eq("LegalEntityId", new BsonBinaryData(company, GuidRepresentation.Standard)),
            new BsonDocument("$set", new BsonDocument("TimeZoneId", 5)));

        AssertUnreadable(await GetAsync(tenant, company));
        // Only the company's row is broken: the same tenant still answers when no company is asked for.
        AssertZone(await GetAsync(tenant, null), tenant, null, Istanbul, "tenant-setting");
    }

    [Theory]
    [InlineData("Mars/Olympus")]
    [InlineData("Turkey Standard Time")]
    [InlineData("europe/madrid")]
    [InlineData(" Europe/Madrid")]
    public async Task A_written_company_value_the_server_does_not_recognise_is_503(string written)
    {
        var tenant = await SeedTenantAsync();
        // Straight into the repository: the settings endpoint refuses such a value.
        var company = await SeedCompanyAsync(tenant, written);

        AssertUnreadable(await GetAsync(tenant, company));
    }

    [Fact]
    public async Task Another_tenants_row_for_the_same_company_id_is_not_used()
    {
        var mine = await SeedTenantAsync();
        var theirs = await SeedTenantAsync();
        var company = await SeedCompanyAsync(theirs, Madrid);

        AssertZone(await GetAsync(mine, company), mine, company, Istanbul, "tenant-setting");
        // The row is there, for its own tenant.
        AssertZone(await GetAsync(theirs, company), theirs, company, Madrid, "legal-entity");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("wrong-key")]
    public async Task Without_the_right_key_the_answer_is_401(string? key)
    {
        var tenant = await SeedTenantAsync();
        var company = await SeedCompanyAsync(tenant, Madrid);

        var answer = await SendAsync(_server, tenant, company, key);

        Assert.Equal(HttpStatusCode.Unauthorized, answer.Status);
        Assert.DoesNotContain("Europe/", answer.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task With_no_key_configured_the_endpoint_is_closed()
    {
        var tenant = await SeedTenantAsync();
        using var unconfigured = CreateServer(null);

        var answer = await SendAsync(unconfigured, tenant, null, TestKey);

        Assert.Equal(HttpStatusCode.Unauthorized, answer.Status);
    }

    [Fact]
    public async Task An_unknown_or_deleted_tenant_is_404()
    {
        var deleted = await SeedTenantAsync();
        await Tenants.UpdateOneAsync(
            Builders<Tenant>.Filter.Eq(x => x.Id, deleted),
            Builders<Tenant>.Update.Set(x => x.IsDeleted, true));

        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(Guid.NewGuid(), null)).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(Guid.NewGuid(), Guid.NewGuid())).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(deleted, null)).Status);
    }

    // ── Seeds, requests, assertions ──────────────────────────────────────────────────────────────────────────────

    private IMongoCollection<Tenant> Tenants => _db.Database.GetCollection<Tenant>(PlatformCollections.Tenants);

    private async Task<Guid> SeedTenantAsync(string setting = Istanbul, string profileDefault = NewYork)
    {
        var id = Guid.NewGuid();
        await Tenants.InsertOneAsync(new Tenant
        {
            Id = id,
            Code = $"TZ-{id:N}",
            Slug = $"tz-{id:N}",
            Name = "Time zone test",
            DisplayName = "Time zone test",
            Domain = $"{id:N}.test",
            Status = TenantStatus.Active,
            DefaultTimezone = profileDefault,
            Settings = new TenantSettings { Timezone = setting }
        });
        return id;
    }

    private async Task<Guid> SeedCompanyAsync(Guid tenant, string? timeZoneId)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        var legalEntityId = Guid.NewGuid();
        Assert.True(await new LegalEntityTimeSettingRepository(_db, context).TryCreateAsync(
            new LegalEntityTimeSetting { TenantId = tenant, LegalEntityId = legalEntityId, TimeZoneId = timeZoneId }));
        return legalEntityId;
    }

    private Task<(HttpStatusCode Status, string Body)> GetAsync(Guid tenant, Guid? legalEntityId)
        => SendAsync(_server, tenant, legalEntityId, TestKey);

    private static async Task<(HttpStatusCode Status, string Body)> SendAsync(
        TestServer server, Guid tenant, Guid? legalEntityId, string? key)
    {
        var path = $"/api/internal/tenants/{tenant}/time-zone"
                   + (legalEntityId is { } id ? $"?legalEntityId={id}" : string.Empty);
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (key is not null)
        {
            request.Headers.TryAddWithoutValidation("X-Internal-Api-Key", key);
        }

        using var client = server.CreateClient();
        using var response = await client.SendAsync(request);
        return (response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private static void AssertZone(
        (HttpStatusCode Status, string Body) answer, Guid tenant, Guid? legalEntityId, string zone, string source)
    {
        Assert.True(answer.Status == HttpStatusCode.OK, $"{(int)answer.Status} {answer.Body}");
        using var document = JsonDocument.Parse(answer.Body);
        var data = document.RootElement.GetProperty("data");

        Assert.Equal(
            ["legalEntityId", "source", "tenantId", "timeZoneId"],
            data.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(source, data.GetProperty("source").GetString());
        Assert.Equal(zone, data.GetProperty("timeZoneId").GetString());
        Assert.Equal(tenant, data.GetProperty("tenantId").GetGuid());
        var company = data.GetProperty("legalEntityId");
        Assert.Equal(legalEntityId, company.ValueKind == JsonValueKind.Null ? null : company.GetGuid());
    }

    private static void AssertUnreadable((HttpStatusCode Status, string Body) answer)
    {
        Assert.Equal(HttpStatusCode.ServiceUnavailable, answer.Status);
        Assert.DoesNotContain("timeZoneId", answer.Body, StringComparison.Ordinal);
    }

    /// <summary>The real controller, handler, repositories and tenant-resolution middleware; the key is in memory only.</summary>
    private TestServer CreateServer(string? configuredKey) => new(new WebHostBuilder()
        .UseEnvironment("Test")
        .ConfigureAppConfiguration(configuration => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["AuthService:InternalApiKey"] = configuredKey }))
        .ConfigureServices(services =>
        {
            services.AddRouting();
            services.AddLogging();
            services.AddScoped<ITenantContext, TenantContext>();
            services.AddSingleton(_db);
            services.AddScoped<ITenantRegistryRepository, TenantRegistryRepository>();
            services.AddScoped<ILegalEntityTimeSettingRepository, LegalEntityTimeSettingRepository>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetTenantTimeZoneQuery).Assembly));
            services.AddControllers().AddApplicationPart(typeof(InternalTenantStatusController).Assembly);
        })
        .Configure(app =>
        {
            app.UseRouting();
            app.UseTenantResolution();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }));
}
