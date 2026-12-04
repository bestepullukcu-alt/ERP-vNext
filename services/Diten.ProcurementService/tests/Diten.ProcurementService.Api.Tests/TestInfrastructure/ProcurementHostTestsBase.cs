using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Infrastructure.Authorization;
using Diten.ProcurementService.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.TestInfrastructure;

/// <summary>
/// One HTTP endpoint of a module, as its controller declares it (<paramref name="Method"/>, <paramref name="Route"/> —
/// the controller's <c>[Route]</c> joined with the action's template — and the <c>[HasPermission]</c> key), plus how to
/// call it so that it SUCCEEDS (<paramref name="Arrange"/> seeds what the call needs and returns the concrete call).
/// </summary>
public sealed record HostEndpoint(string Method, string Route, string Permission, Func<Task<HostCall>> Arrange)
{
    public override string ToString() => $"{Method} {Route} [{Permission}]";
}

/// <summary>A concrete call of an endpoint: the path, the JSON body (null = none), the expected success status, the key.</summary>
public sealed record HostCall(string Path, object? Body, HttpStatusCode Success, string? IdempotencyKey = null);

/// <summary>
/// WP-PROC-COMMON-01 DL-3 (Parça D; the packs' DL-4: AC-D1…AC-D5) — the rules every Procurement module's endpoints must
/// hold, measured on the REAL host (<see cref="ProcurementApiFactory"/>: the real <c>Program.cs</c>, the real JWT and
/// <c>[HasPermission]</c> check, the real tenant middleware) over the test replica set (<see cref="ProcurementMongoReplicaSet"/>,
/// real Mongo — no fake repository). Each module's class (in its module folder) lists its endpoints with the permission
/// key read from its controller and says how to call each one; the permission rules are written once, here. The tenant /
/// company isolation and soft-delete rules are module-specific and live in the module classes, with the helpers below.
/// <para>
/// Isolation set-up: the record belongs to <see cref="Tenant"/> / <see cref="Company"/>. The stranger of another tenant
/// uses the SAME company id (<see cref="OtherTenantClient"/> — only <c>TenantId</c> tells them apart); the stranger of
/// another company uses the same tenant (<see cref="OtherCompanyClient"/> — only <c>LegalEntityId</c> tells them apart).
/// Both hold every permission of the module, so a 404 can only come from the scope filter.
/// </para>
/// </summary>
public abstract class ProcurementHostTestsBase(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    protected readonly Guid Tenant = Guid.NewGuid();
    protected readonly Guid Company = Guid.NewGuid();
    protected readonly Guid OtherTenant = Guid.NewGuid();
    protected readonly Guid OtherCompany = Guid.NewGuid();
    protected readonly Guid User = Guid.NewGuid();
    protected ProcurementApiFactory Factory = null!;
    private int _sequence;

    /// <summary>The module's controllers: every action they declare must be a row of <see cref="Endpoints"/>.</summary>
    protected abstract Type[] Controllers { get; }

    /// <summary>The permission matrix: every endpoint of the module with its key and a successful call.</summary>
    protected abstract IReadOnlyList<HostEndpoint> Endpoints { get; }

    protected IMongoDatabase Database => Factory.Database;

    protected string[] ModulePermissions => Endpoints.Select(e => e.Permission).Distinct(StringComparer.Ordinal).ToArray();

    // ------------------------------------------------------------------------------------------------------- lifecycle
    public async Task InitializeAsync()
    {
        await PrepareDatabaseAsync(await mongo.FreshDatabaseAsync());
        Factory = new ProcurementApiFactory(mongo, "PerLegalEntity");
        _ = Factory.Server;
    }

    public Task DisposeAsync()
    {
        Factory.Dispose();
        return Task.CompletedTask;
    }

    /// <summary>Builds what the module needs before the host starts (e.g. a collection's own indexes); nothing by default.</summary>
    protected virtual Task PrepareDatabaseAsync(IMongoDatabase database) => Task.CompletedTask;

    // --------------------------------------------------------------------------------------------------------- clients
    /// <summary>The record owner's user (tenant <see cref="Tenant"/>, company <see cref="Company"/>) with exactly these permissions.</summary>
    protected HttpClient Owner(params string[] permissions) => Factory.ClientFor(Tenant, Company, User, permissions);

    /// <summary>The owner with every permission of the module.</summary>
    protected HttpClient Operator() => Owner(ModulePermissions);

    /// <summary>Another tenant's user, SAME company id, every permission of the module.</summary>
    protected HttpClient OtherTenantClient() => Factory.ClientFor(OtherTenant, Company, Guid.NewGuid(), ModulePermissions);

    /// <summary>Same tenant, another company's user, every permission of the module.</summary>
    protected HttpClient OtherCompanyClient() => Factory.ClientFor(Tenant, OtherCompany, Guid.NewGuid(), ModulePermissions);

    protected IEnumerable<(string Who, HttpClient Client)> Strangers()
    {
        yield return ("another tenant (same company id)", OtherTenantClient());
        yield return ("another company (same tenant)", OtherCompanyClient());
    }

    /// <summary>A short unique suffix for codes and keys within one test.</summary>
    protected string Next(string prefix) => $"{prefix}-{Interlocked.Increment(ref _sequence):D4}";

    // ------------------------------------------------------------------------------------------------------------ HTTP
    protected static async Task<HttpResponseMessage> Send(HttpClient client, string method, string path, object? body = null, string? idempotencyKey = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Web);
        }

        if (idempotencyKey is not null)
        {
            request.Headers.Add("Idempotency-Key", idempotencyKey);
        }

        return await client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> CallAs(HttpClient client, HostEndpoint endpoint, HostCall call) =>
        Send(client, endpoint.Method, call.Path, call.Body, call.IdempotencyKey);

    protected static async Task<JsonElement> Data(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"expected {(int)expected}, got {(int)response.StatusCode} {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("data");
    }

    protected static async Task AssertStatus(HttpResponseMessage response, HttpStatusCode expected, string what)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == expected, $"{what}: expected {(int)expected}, got {(int)response.StatusCode} {text}");
    }

    /// <summary>The <paramref name="key"/> values of <c>data.items</c> (legacy cursor list and server-mode page alike).</summary>
    protected static async Task<List<string>> ListCodes(HttpResponseMessage response, string key)
    {
        var data = await Data(response);
        return data.GetProperty("items").EnumerateArray().Select(i => i.GetProperty(key).GetString()!).ToList();
    }

    /// <summary>The code in the legacy list AND in the server-mode page of <paramref name="listPath"/> (or neither).</summary>
    protected static async Task<(bool Legacy, bool Server)> Listed(HttpClient client, string listPath, string key, string code)
    {
        var legacy = await ListCodes(await client.GetAsync(listPath), key);
        var separator = listPath.Contains('?') ? '&' : '?';
        var server = await ListCodes(await client.GetAsync($"{listPath}{separator}start=0&length=500"), key);
        return (legacy.Contains(code), server.Contains(code));
    }

    /// <summary>A known supplier of <paramref name="tenant"/> / <paramref name="company"/> (PerLegalEntity model), status Active.</summary>
    protected async Task<string> SeedSupplierAsync(Guid? tenant = null, Guid? company = null)
    {
        var code = Next("SUP");
        await Database.GetCollection<Supplier>(SupplierIndexConfiguration.CollectionName).InsertOneAsync(new Supplier
        {
            SupplierId = code,
            Name = "Host Test Supplier " + code,
            Status = SupplierStatus.Active,
            TenantId = tenant ?? Tenant,
            LegalEntityId = company ?? Company
        });
        return code;
    }

    /// <summary>The stored document by its <see cref="EntityBase.Id"/>, whatever its scope or deleted flag (the test reads Mongo directly).</summary>
    protected async Task<T> StoredAsync<T>(string collection, Guid id) where T : EntityBase =>
        await Database.GetCollection<T>(collection).Find(Builders<T>.Filter.Eq(x => x.Id, id)).SingleAsync();

    /// <summary>AC-D3: the document is still in the collection, flagged deleted with a time — never removed.</summary>
    protected async Task AssertSoftDeletedAsync<T>(string collection, Guid id) where T : EntityBase
    {
        var stored = await Database.GetCollection<T>(collection).Find(Builders<T>.Filter.Eq(x => x.Id, id)).SingleOrDefaultAsync();
        Assert.True(stored is not null, $"{typeof(T).Name} {id} was removed from '{collection}' (hard delete) — soft delete keeps the document");
        Assert.True(stored!.IsDeleted, $"{typeof(T).Name} {id} is not flagged IsDeleted");
        Assert.NotNull(stored.DeletedAt);
    }

    /// <summary>AC-D2: the stranger's call left the record exactly as it was (same version, not deleted).</summary>
    protected async Task AssertUntouchedAsync<T>(string collection, T before) where T : EntityBase
    {
        var after = await StoredAsync<T>(collection, before.Id);
        Assert.False(after.IsDeleted, $"{typeof(T).Name} {before.Id} was deleted by another tenant / company");
        Assert.Equal(before.Version, after.Version);
    }

    // ===================================================================================================== AC-D1
    [Fact]
    public void Every_endpoint_the_controllers_declare_is_in_the_matrix_with_its_HasPermission_key()
    {
        var declared = new List<string>();
        foreach (var controller in Controllers)
        {
            var prefix = controller.GetCustomAttribute<RouteAttribute>()?.Template ?? string.Empty;
            foreach (var action in controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                foreach (var verb in action.GetCustomAttributes<HttpMethodAttribute>())
                {
                    var route = string.IsNullOrEmpty(verb.Template) ? prefix : $"{prefix}/{verb.Template}";
                    var keys = action.GetCustomAttributes<HasPermissionAttribute>().Select(a => a.Policy!["Permission:".Length..]).ToList();
                    var permission = keys.Count == 1 ? keys[0] : $"<{keys.Count} [HasPermission] on {controller.Name}.{action.Name}>";
                    declared.AddRange(verb.HttpMethods.Select(m => $"{m} {route} [{permission}]"));
                }
            }
        }

        var matrix = Endpoints.Select(e => e.ToString()).ToList();
        Assert.Equal(declared.Order(StringComparer.Ordinal).ToList(), matrix.Order(StringComparer.Ordinal).ToList());
    }

    [Fact]
    public async Task Without_its_permission_every_endpoint_is_403_and_without_a_token_401()
    {
        var failures = new List<string>();
        var anonymous = Factory.CreateClient();
        anonymous.DefaultRequestHeaders.Add("X-Tenant-Id", Tenant.ToString());
        anonymous.DefaultRequestHeaders.Add("X-Legal-Entity-Id", Company.ToString());

        foreach (var endpoint in Endpoints)
        {
            var call = await endpoint.Arrange();
            var allButIt = Owner(ModulePermissions.Where(p => p != endpoint.Permission).Append("procurement.suppliers.read").ToArray());
            var none = Owner();
            foreach (var (who, client, expected) in new[]
                     {
                         ("every other permission of the module", allButIt, HttpStatusCode.Forbidden),
                         ("no permission", none, HttpStatusCode.Forbidden),
                         ("no token", anonymous, HttpStatusCode.Unauthorized)
                     })
            {
                var response = await CallAs(client, endpoint, call);
                if (response.StatusCode != expected)
                {
                    failures.Add($"{endpoint} with {who}: expected {(int)expected}, got {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
                }
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    [Fact]
    public async Task With_only_its_permission_every_endpoint_succeeds()
    {
        var failures = new List<string>();
        foreach (var endpoint in Endpoints)
        {
            var call = await endpoint.Arrange();
            var response = await CallAs(Owner(endpoint.Permission), endpoint, call);
            if (response.StatusCode != call.Success)
            {
                failures.Add($"{endpoint} {call.Path}: expected {(int)call.Success}, got {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
            }
        }

        Assert.True(failures.Count == 0, string.Join(Environment.NewLine, failures));
    }

    // ===================================================================================================== AC-D4
    [Fact]
    public void The_host_reads_and_writes_the_tests_own_replica_set_outside_the_reserved_ports()
    {
        var client = Factory.Services.GetRequiredService<IMongoClient>();
        var servers = client.Settings.Servers.ToList();
        Assert.Single(servers);
        Assert.Equal("127.0.0.1", servers[0].Host);
        Assert.Equal(mongo.Port, servers[0].Port);
        Assert.True(ProcurementMongoReplicaSet.PortPolicy.IsAllowed(servers[0].Port), $"port {servers[0].Port}");
        Assert.False(servers[0].Port is >= 27017 and <= 27021);
        Assert.True(servers[0].Port < 49152);
        Assert.False(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DITEN_TEST_MONGOD")));
    }
}
