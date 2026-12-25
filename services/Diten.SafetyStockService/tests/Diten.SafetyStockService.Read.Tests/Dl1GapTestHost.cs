using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Persistence;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>One outgoing HTTP request of the service under test: the named client, the verb and the absolute address.</summary>
internal sealed record OutboundCall(string Client, string Method, Uri Uri);

/// <summary>
/// MOD-0191 WP-MOD0191-DL1-TEST-GAPS (T-6): the real <c>Program</c> host on the test replica set. The production Mongo
/// stores are registered exactly as <c>Program.cs</c> registers them (same classes, same lifetimes) on a context bound to
/// the owned loopback replica set; before the first request the host asserts that binding (loopback, port 27022–49151,
/// <c>rs-mod0191</c>, the Mongo store types) — anything else is a red test, never a skip. Every outgoing HTTP request of every
/// named client goes through a recording primary handler that answers the MDM company check and the Product Master SKU read
/// and refuses everything else (404), so no request leaves the process.
/// </summary>
internal sealed class Dl1GapHost : IDisposable
{
    public const string MdmHost = "mdm.dl1-gap.test";
    public const string ProductMasterHost = "product-master.dl1-gap.test";
    public const string Route = "/api/v1/safety-stock/policies";

    public static readonly string[] AuthorPermissions =
    [
        "safety-stock.policies.create", "safety-stock.policies.update", "safety-stock.policies.submit",
        "safety-stock.policies.read", "safety-stock.quantities.activate"
    ];
    public static readonly string[] ReviewerPermissions = ["safety-stock.policies.review", "safety-stock.policies.read"];

    private readonly WebApplicationFactory<Program> _factory;

    static Dl1GapHost() => Environment.SetEnvironmentVariable("JwtSettings__Secret", TestJwtSecret.Value);

    public Dl1GapHost(ManualClock clock, SafetyStockMongoContext context)
    {
        Clock = clock;
        Context = context;
        var calls = Calls;
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<SafetyStockMongoContext>();
            services.RemoveAll<IPolicyAuditAppender>();
            services.RemoveAll<IPolicyMutationStore>();
            services.RemoveAll<IPolicyReadStore>();
            services.RemoveAll<IManualQuantityStore>();
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(clock);
            services.AddSingleton(context);
            services.AddScoped<IPolicyAuditAppender, PolicyAuditAppender>();
            services.AddScoped<IPolicyMutationStore, MongoPolicyMutationStore>();
            services.AddScoped<IPolicyReadStore, MongoPolicyReadStore>();
            services.AddScoped<IManualQuantityStore, ManualQuantityMongoStore>();
            services.Configure<HttpClientFactoryOptions>(nameof(ILegalEntityReferenceValidator),
                options => options.HttpClientActions.Add(client =>
                    client.BaseAddress = new Uri($"http://{MdmHost}/api/mdm/legal-entities/")));
            services.Configure<HttpClientFactoryOptions>(nameof(ISkuBaseUomReader),
                options => options.HttpClientActions.Add(client =>
                    client.BaseAddress = new Uri($"http://{ProductMasterHost}/")));
            services.ConfigureAll<HttpClientFactoryOptions>(options => options.HttpMessageHandlerBuilderActions.Add(
                handler => handler.PrimaryHandler = new RecordingUpstream(handler.Name ?? string.Empty, calls)));
        }));
        AssertBoundToTestReplicaSet();
        Client = _factory.CreateClient();
    }

    public ManualClock Clock { get; }
    public SafetyStockMongoContext Context { get; }
    public HttpClient Client { get; }
    public ConcurrentQueue<OutboundCall> Calls { get; } = new();

    /// <summary>T-6: the service itself (its DI container) is on the owned loopback replica set and on the Mongo stores.</summary>
    private void AssertBoundToTestReplicaSet()
    {
        var bound = _factory.Services.GetRequiredService<SafetyStockMongoContext>();
        Assert.Same(Context, bound);
        var server = Assert.Single(bound.Client.Settings.Servers);
        Assert.Equal("127.0.0.1", server.Host);
        Assert.InRange(server.Port, 27022, 49151);
        Assert.Equal("rs-mod0191", bound.Client.Settings.ReplicaSetName);
        using var scope = _factory.Services.CreateScope();
        Assert.IsType<ManualQuantityMongoStore>(scope.ServiceProvider.GetRequiredService<IManualQuantityStore>());
        Assert.IsType<MongoPolicyMutationStore>(scope.ServiceProvider.GetRequiredService<IPolicyMutationStore>());
        Assert.IsType<MongoPolicyReadStore>(scope.ServiceProvider.GetRequiredService<IPolicyReadStore>());
    }

    public static string Token(Guid tenant, Guid actor, params string[] permissions)
    {
        var claims = new List<Claim> { new("sub", actor.ToString("D")), new("tenant_id", tenant.ToString("D")) };
        claims.AddRange(permissions.Select(permission => new Claim("permission", permission)));
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: "Diten.AuthService", audience: "DitenERP", claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1), expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: new(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(TestJwtSecret.Value)),
                SecurityAlgorithms.HmacSha256)));
    }

    public static HttpRequestMessage Request(HttpMethod method, string path, string token, Guid company,
        object? body = null)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("X-Legal-Entity-Id", company.ToString("D"));
        if (method != HttpMethod.Get)
        {
            request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("N"));
            request.Content = new StringContent(JsonSerializer.Serialize(body ?? new { }), Encoding.UTF8, "application/json");
        }
        return request;
    }

    public async Task<(HttpStatusCode Status, JsonElement Body)> SendAsync(HttpMethod method, string path, string token,
        Guid company, object? body = null)
    {
        using var request = Request(method, path, token, company, body);
        using var response = await Client.SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        var json = string.IsNullOrWhiteSpace(text) ? default : JsonDocument.Parse(text).RootElement.Clone();
        return (response.StatusCode, json);
    }

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
    }

    /// <summary>The only upstreams the service may reach: MDM company check and Product Master SKU read, both GET.</summary>
    private sealed class RecordingUpstream(string client, ConcurrentQueue<OutboundCall> calls) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var uri = request.RequestUri!;
            calls.Enqueue(new(client, request.Method.Method, uri));
            if (request.Method == HttpMethod.Get && uri.Host == MdmHost && uri.Segments.Length >= 2 &&
                uri.Segments[^1] == "lookup-validation" && Guid.TryParse(uri.Segments[^2].TrimEnd('/'), out var company))
                return Json(new { data = new { legalEntityId = company.ToString("D"), referenceable = true } });
            if (request.Method == HttpMethod.Get && uri.Host == ProductMasterHost &&
                Guid.TryParse(uri.Segments[^1], out var sku))
                return Json(new { skuId = sku.ToString("D"), lifecycleStatus = "Active", baseUomId = "EA" });
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        private static Task<HttpResponseMessage> Json(object body) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        });
    }
}

/// <summary>Counts of every record kind one tenant can own; equal before and after a rejected command = zero effect.</summary>
internal sealed record TenantFootprint(long Policies, long Revisions, long PolicyAudit, long PolicyReceipts,
    long Quantities, long QuantityReceipts, string Snapshot)
{
    public static async Task<TenantFootprint> ReadAsync(SafetyStockMongoContext context, Guid tenant)
    {
        var id = tenant.ToString("D");
        var policies = await context.Policies.Find(p => p.TenantId == id).SortBy(p => p.Id).ToListAsync();
        var revisions = await context.Revisions.Find(r => r.TenantId == id).SortBy(r => r.Id).ToListAsync();
        var quantities = await context.ManualQuantities.Find(q => q.TenantId == id).SortBy(q => q.Id).ToListAsync();
        var snapshot = string.Join("|",
            policies.Select(p => $"P:{p.Id}:{p.LegalEntityId}:{p.CurrentRevisionId}:{p.Version}")
                .Concat(revisions.Select(r => $"R:{r.Id}:{r.State}:{r.Version}"))
                .Concat(quantities.Select(q => $"Q:{q.Id}:{q.LegalEntityId}:{q.State}:{q.Version}:{q.Quantity}:{q.PolicyRevisionId}")));
        return new(policies.Count, revisions.Count,
            await context.Audit.CountDocumentsAsync(a => a.TenantId == id),
            await context.Receipts.CountDocumentsAsync(r => r.TenantId == id),
            quantities.Count,
            await context.ManualQuantityReceipts.CountDocumentsAsync(r => r.TenantId == id),
            snapshot);
    }
}
