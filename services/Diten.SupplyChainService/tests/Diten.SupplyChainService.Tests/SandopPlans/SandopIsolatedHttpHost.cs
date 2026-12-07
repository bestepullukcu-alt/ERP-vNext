using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Xunit;
using Diten.SupplyChainService.Tests.Common;

namespace Diten.SupplyChainService.Tests.SandopPlans;

/// <summary>
/// MOD-0190 DL-4 (pack §27.12 r9b/r9c): every class that builds <see cref="SandopIsolatedHttpHost"/> sits in this one
/// collection, never in parallel (pattern CompositionRootGuardTests.cs:32-38) — the host writes process environment
/// variables while it is built.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class SandopIsolatedHostCollection
{
    public const string Name = "Sandop isolated HTTP host";
}

/// <summary>
/// MOD-0190 DL-4 (pack §27.12): the real Program.cs host on its own database. S&amp;OP is composed by Program.cs's own path
/// (DemandFixtures:*, ölçüm 34) — AddSandopPersistence() is NOT called here (it would register S&amp;OP twice, and without
/// the seed /health/sandop-schema would not be mapped, ölçüm 33). Without a seed (<c>withDemandSeed: false</c>) S&amp;OP
/// is not composed at all (AC-SG12 (f3)). The Mongo client carries <see cref="AppName"/> so a fail point can be scoped to
/// this host alone. Program.cs reads Mongo, JwtSettings and DemandFixtures while it registers services, so they are given
/// as environment variables too; the previous values are saved first and restored in <c>finally</c>, also when building
/// the host throws (r9c). The shared Common/SandopCapacityHttpHost is not used and not changed.
/// </summary>
public sealed class SandopIsolatedHttpHost : WebApplicationFactory<Program>
{
    public const string SharedDatabase = "DitenSupplyChain_Mod0190_Test";
    private const string Secret = "sandop-isolated-host-signing-key-0123456789abcdef";
    public const string Checksum = "sha256:ee56d4f9a3c8";

    public string DatabaseName { get; }
    public string AppName { get; }
    public Guid Tenant { get; }
    public Guid LegalEntity { get; }
    public Guid Actor { get; } = Guid.NewGuid();
    public CapturedLogs Logs { get; } = new();
    private readonly Dictionary<string, string?> _settings;

    public SandopIsolatedHttpHost(string databaseName, string appName, Guid tenant, Guid legalEntity, bool withDemandSeed = true, int retryBaseDelayMilliseconds = 10)
    {
        if (string.IsNullOrWhiteSpace(databaseName) || databaseName == SharedDatabase)
            throw new ArgumentException("The isolated host needs its own database name.", nameof(databaseName));
        DatabaseName = databaseName; AppName = appName; Tenant = tenant; LegalEntity = legalEntity;
        _settings = new Dictionary<string, string?>
        {
            ["Mongo:ConnectionString"] = new MongoUrlBuilder(Uri) { ApplicationName = appName }.ToString(),
            ["Mongo:DatabaseName"] = databaseName,
            ["SandopSchema:RetryBaseDelayMilliseconds"] = retryBaseDelayMilliseconds.ToString(),
            ["DemandFixtures:Enabled"] = withDemandSeed ? "true" : "false",
            ["DemandFixtures:TenantId"] = withDemandSeed ? tenant.ToString() : null,
            ["DemandFixtures:LegalEntityId"] = withDemandSeed ? legalEntity.ToString() : null,
            ["DemandFixtures:PlanId"] = withDemandSeed ? "dp-2027" : null,
            ["DemandFixtures:Version"] = withDemandSeed ? "3" : null,
            ["DemandFixtures:Checksum"] = withDemandSeed ? Checksum : null
        };
        foreach (var (key, value) in AuthServiceToken.JwtSettings(Secret)) _settings[key] = value;
    }

    public static string Uri => Environment.GetEnvironmentVariable("MVP6_MOD0190_MONGO_URI")
        ?? throw new InvalidOperationException("Set lane-local MVP6_MOD0190_MONGO_URI; operational 27017 is forbidden.");

    /// <summary>Builds and starts the host (hosted services included: the S&amp;OP schema install runs here).</summary>
    public SandopIsolatedHttpHost Start()
    {
        var previous = _settings.Keys.ToDictionary(k => k, k => Environment.GetEnvironmentVariable(k.Replace(":", "__")));
        try
        {
            foreach (var (key, value) in _settings) Environment.SetEnvironmentVariable(key.Replace(":", "__"), value);
            _ = Services; // builds and starts the host
        }
        finally
        {
            foreach (var (key, value) in previous) Environment.SetEnvironmentVariable(key.Replace(":", "__"), value);
        }
        return this;
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(c => c.AddInMemoryCollection(_settings));
        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(_settings));
        builder.ConfigureServices(s => s.StubLegalEntityValidation());
        // Program.cs logs through Serilog (UseSerilog replaces the logger factory), so a provider added with ConfigureLogging
        // sees nothing; the test host's factory writes to the capture instead (the console output is not needed here).
        builder.ConfigureTestServices(s => s.AddSingleton<ILoggerFactory>(_ => new LoggerFactory([Logs])));
    }

    /// <summary>The database name the host was configured with and the one its container resolves (AC-SG11 (f), AC-SG12 (e)).</summary>
    public string ConfiguredDatabaseName => Services.GetRequiredService<IConfiguration>()["Mongo:DatabaseName"]!;
    public IMongoDatabase Database => Services.GetRequiredService<IMongoDatabase>();

    public string Token(IEnumerable<string> permissions) => AuthServiceToken.Mint(Secret, Tenant, Actor, permissions);

    public async Task<SandopCapacityHttpHost.Reply> Send(string method, string path, JsonNode? body = null, string? token = null, string? idempotencyKey = null)
    {
        using var client = CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey ?? "k-" + Guid.NewGuid());
        request.Headers.TryAddWithoutValidation("X-Tenant-Id", Tenant.ToString());
        request.Headers.TryAddWithoutValidation("X-Legal-Entity-Id", LegalEntity.ToString());
        request.Headers.TryAddWithoutValidation("X-Correlation-Id", Guid.NewGuid().ToString());
        if (body is not null) request.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        using var response = await client.SendAsync(request);
        return new SandopCapacityHttpHost.Reply((int)response.StatusCode, await response.Content.ReadAsStringAsync(), null);
    }

    /// <summary>Every log line the host writes, for the schema install's Error / Warning assertions.</summary>
    public sealed class CapturedLogs : ILoggerProvider
    {
        public ConcurrentQueue<(string Category, LogLevel Level, string Message)> Entries { get; } = new();
        public ILogger CreateLogger(string categoryName) => new Logger(categoryName, Entries);
        public void Dispose() { }
        public IReadOnlyList<(string Category, LogLevel Level, string Message)> From(string category) =>
            Entries.Where(e => e.Category == category).ToList();

        private sealed class Logger(string category, ConcurrentQueue<(string, LogLevel, string)> sink) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                sink.Enqueue((category, logLevel, formatter(state, exception)));
        }
    }
}
