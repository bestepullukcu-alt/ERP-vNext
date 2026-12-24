using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Application.Tests.VisitReport;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.CrmService.Application.Tests.Fu01;

[CollectionDefinition(nameof(Fu01ApiCollection), DisableParallelization = true)]
public sealed class Fu01ApiCollection;

/*
 * MOD-0149-FU01 DL-1 (K-FC-14) — PUT api/crm/accounts/{id} through THE REAL CRM HOST (Program.cs: JWT bearer, tenant
 * resolution, permission policies, MVC, the pipeline behaviors incl. central audit), signed tokens, real HTTP. Exactly four
 * seams are swapped (§17.1): the account store (a versioned fake) and the three reference-data readers (one permissive set).
 */
[Collection(nameof(Fu01ApiCollection))]
public sealed class AccountUpdateVersionApiTests : IClassFixture<Fu01ApiFactory>
{
    private const string UpdateKey = "crm.account.update";
    private const string ReadKey = "crm.account.read";

    private readonly Fu01ApiFactory _factory;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Fu01VersionedAccounts _accounts = new();

    public AccountUpdateVersionApiTests(Fu01ApiFactory factory)
    {
        _factory = factory;
        _factory.Accounts = _accounts;
    }

    [Fact]
    public async Task Put_returns_account_id_and_new_version()
    {
        var account = _accounts.Seed(_tenant, version: 3);

        var first = await PutAsync(account.Id, expectedVersion: 3);
        var firstBody = await Json(first);
        var second = await PutAsync(account.Id, expectedVersion: firstBody.GetProperty("data").GetProperty("version").GetInt32());
        var secondBody = await Json(second);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal((account.Id.ToString("D"), 4), Data(firstBody));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal((account.Id.ToString("D"), 5), Data(secondBody));
    }

    [Fact]
    public async Task Returned_version_equals_the_version_read_back()
    {
        var account = _accounts.Seed(_tenant, version: 3);

        var put = await Json(await PutAsync(account.Id, expectedVersion: 3));
        var get = await _factory.SendAsync(HttpMethod.Get, $"/api/crm/accounts/{account.Id}", _factory.Token(_tenant, ReadKey), _tenant);
        var read = await Json(get);

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.Equal(read.GetProperty("data").GetProperty("version").GetInt32(), put.GetProperty("data").GetProperty("version").GetInt32());
        Assert.Equal(4, _accounts.Peek(account.Id).Version);
    }

    [Theory]
    [InlineData("stale", HttpStatusCode.Conflict, "account_version_conflict")]
    [InlineData("missing-version", HttpStatusCode.BadRequest, "account_expected_version_required")]
    [InlineData("deleted", HttpStatusCode.NotFound, "account_not_found")]
    [InlineData("other-tenant", HttpStatusCode.NotFound, "account_not_found")]
    public async Task Errors_keep_null_data(string what, HttpStatusCode status, string code)
    {
        var otherTenant = Guid.NewGuid();
        var account = what switch
        {
            "deleted" => _accounts.Seed(_tenant, version: 6, deleted: true),
            "other-tenant" => _accounts.Seed(otherTenant, version: 77),
            _ => _accounts.Seed(_tenant, version: 6)
        };
        var before = JsonSerializer.Serialize(_accounts.Peek(account.Id));

        var response = await PutAsync(account.Id, what switch { "stale" => 5, "missing-version" => null, _ => account.Version });
        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var body = doc.RootElement;

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal(code, body.GetProperty("errors")[1].GetString());
        Assert.Equal(((int)status, false), (body.GetProperty("statusCode").GetInt32(), body.GetProperty("isSuccessful").GetBoolean()));
        Assert.Equal(before, JsonSerializer.Serialize(_accounts.Peek(account.Id)));               // nothing written
        Assert.DoesNotContain("77", raw);                                                       // another tenant's version never leaks
        Assert.DoesNotContain(otherTenant.ToString("D"), raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Put_body_has_exactly_the_contract_fields()
    {
        var account = _accounts.Seed(_tenant, version: 0);

        var response = await PutAsync(account.Id, expectedVersion: 0);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal($$"""{"data":{"accountId":"{{account.Id:D}}","version":1},"errors":null,"statusCode":200,"isSuccessful":true}""",
            await response.Content.ReadAsStringAsync());
    }

    private Task<HttpResponseMessage> PutAsync(Guid id, int? expectedVersion)
        => _factory.SendAsync(HttpMethod.Put, $"/api/crm/accounts/{id}", _factory.Token(_tenant, UpdateKey), _tenant,
            Fu01ApiFactory.AccountEdit(expectedVersion));

    private static (string?, int) Data(JsonElement body)
        => (body.GetProperty("data").GetProperty("accountId").GetString(), body.GetProperty("data").GetProperty("version").GetInt32());

    private static async Task<JsonElement> Json(HttpResponseMessage response)
        => JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone();
}

/// <summary>
/// Hosts the real CRM Api for FU01 (the <c>AccountLookupApiFactory</c> pattern: settings as process variables while the host
/// is built, a test-owned mongod because the host creates its indexes at registration, a test signing key, the tenant and
/// the permissions in the test token). Exactly four seams are replaced (§17.1): <see cref="IAccountRepository"/> and the
/// reference-data trio, all three answered by one permissive set (production casts the readers from the validator).
/// </summary>
public sealed class Fu01ApiFactory : WebApplicationFactory<Program>
{
    public const string Issuer = "diten-auth-service";
    public const string Audience = "diten-erp";

    private static readonly object EnvironmentGate = new();
    private readonly DisposableCrmMongod _mongod = new();
    private readonly FakeVisitReasonSet _referenceData = FakeVisitReasonSet.Permissive();

    public string Secret { get; } = "crm-fu01-tests-only-signing-key-" + Guid.NewGuid().ToString("N");

    public IAccountRepository Accounts { get; set; } = new Fu01VersionedAccounts();

    private Dictionary<string, string?> Settings => new(StringComparer.Ordinal)
    {
        ["ASPNETCORE_ENVIRONMENT"] = "Testing",
        ["Mongo__ConnectionString"] = _mongod.ConnectionString,
        ["Mongo__DatabaseName"] = "crm_fu01_api_tests",
        ["JwtSettings__Secret"] = Secret,
        ["JwtSettings__Issuer"] = Issuer,
        ["JwtSettings__Audience"] = Audience,
        ["CentralAudit__DispatcherEnabled"] = "false",
        ["PlatformRegistration__BaseUrl"] = string.Empty,
        ["PlatformRegistration__InternalApiKey"] = string.Empty
    };

    public static object AccountEdit(int? expectedVersion) => new
    {
        accountName = "Eczane FU01",
        accountType = "pharmacy",
        status = "active",
        cityRef = "istanbul",
        expectedVersion
    };

    public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, string? token, Guid? tenantHeader, object? body = null)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(method, url);
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (tenantHeader is { } tenant)
        {
            request.Headers.Add("X-Tenant-Id", tenant.ToString());
        }

        if (body is not null)
        {
            request.Content = new StringContent(body as string ?? JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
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
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret)), SecurityAlgorithms.HmacSha256)
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        lock (EnvironmentGate)
        {
            var settings = Settings;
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
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddScoped<IAccountRepository>(_ => Accounts);
            // MOD-0149-FU02 §17.2 — this suite's subject is the version, not the row visibility.
            services.AddScoped<Diten.CrmService.Application.Features.Account.Visibility.IAccountVisibility>(_ => Diten.CrmService.Application.Tests.RowVisibility.AllSeeingAccountVisibility.Instance);
            services.AddSingleton<IReferenceDataValidator>(_referenceData);
            services.AddSingleton<IReferenceMetadataReader>(_referenceData);
            services.AddSingleton<IReferenceDataCatalogReader>(_referenceData);
        });
    }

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
}

/// <summary>
/// A database-like account store with the versioned write: like production (<c>AccountRepository.ReplaceIfVersionAsync</c>)
/// it advances the PASSED account's version to <c>expectedVersion + 1</c> on success and leaves it on failure (§17.1, tur 3
/// F-13). Deep copies, the version filter atomic under a lock (<c>AccountEditTests.CopyingAccounts</c>' equivalent).
/// </summary>
public sealed class Fu01VersionedAccounts : IAccountRepository
{
    private readonly object _gate = new();
    private readonly List<Account> _items = new();

    private static Account Copy(Account a) => JsonSerializer.Deserialize<Account>(JsonSerializer.Serialize(a))!;

    public Account Seed(Guid tenant, int version, bool deleted = false)
    {
        var account = new Account
        {
            TenantId = tenant, AccountName = "Eczane Şifa", AccountCode = "ACC-2026-000901", AccountType = "pharmacy", Status = "active",
            CityRef = "istanbul", Version = version, IsDeleted = deleted, CreatedAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero)
        };
        lock (_gate) _items.Add(Copy(account));
        return account;
    }

    public Account Peek(Guid id)
    {
        lock (_gate) return Copy(_items.Single(a => a.Id == id));
    }

    public Task<Account?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        lock (_gate) return Task.FromResult(_items.Where(a => a.TenantId == tenantId && a.Id == id && !a.IsDeleted).Select(Copy).FirstOrDefault());
    }

    public Task<bool> ReplaceIfVersionAsync(Account account, int expectedVersion, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            var index = _items.FindIndex(a => a.Id == account.Id && a.TenantId == account.TenantId && !a.IsDeleted && a.Version == expectedVersion);
            if (index < 0)
            {
                return Task.FromResult(false);
            }

            account.Version = expectedVersion + 1;
            _items[index] = Copy(account);
            return Task.FromResult(true);
        }
    }

    public Task UpdateAsync(Account account, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            account.Version++;
            _items[_items.FindIndex(a => a.Id == account.Id && a.TenantId == account.TenantId)] = Copy(account);
        }

        return Task.CompletedTask;
    }

    public Task InsertAsync(Account account, CancellationToken cancellationToken)
    {
        lock (_gate) _items.Add(Copy(account));
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByCodeAsync(Guid tenantId, string accountCode, Guid? excludeId, CancellationToken cancellationToken)
    {
        lock (_gate) return Task.FromResult(_items.Any(a => a.TenantId == tenantId && !a.IsDeleted && a.AccountCode == accountCode && a.Id != excludeId));
    }

    public Task<Account?> GetByCodeAsync(Guid tenantId, string accountCode, CancellationToken cancellationToken) => throw new NotImplementedException();

    public Task<(IReadOnlyList<Account> Items, long Total, long UnfilteredTotal)> ListAsync(Guid tenantId, string? search, int page, int pageSize,
        string? sortBy, string? sortDir, IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? accountTypes,
        IReadOnlyCollection<Guid>? accountIdScope, CancellationToken cancellationToken) => throw new NotImplementedException();

    public Task<IReadOnlyList<Account>> GetChildrenAsync(Guid tenantId, Guid parentId, CancellationToken cancellationToken) => throw new NotImplementedException();

    public Task<bool> WouldCreateCycleAsync(Guid tenantId, Guid accountId, Guid candidateParentId, CancellationToken cancellationToken) => throw new NotImplementedException();
}
