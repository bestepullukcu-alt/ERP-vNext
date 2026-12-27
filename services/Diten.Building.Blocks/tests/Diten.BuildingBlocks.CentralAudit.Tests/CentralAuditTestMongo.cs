using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.BuildingBlocks.CentralAudit.Tests;

[CollectionDefinition(Name)]
public sealed class CentralAuditMongoCollection : ICollectionFixture<CentralAuditTestMongo>
{
    public const string Name = "CentralAuditTestMongo";
}

/// <summary>
/// MOD-0021-FU03 DL-2 — the library's OWN single-member replica set (pattern: Platform <c>DisposableMongoReplicaSet</c>):
/// <c>mongod</c> from <c>DITEN_TEST_MONGOD</c> (CI sets it; the usual install paths otherwise) on a free 127.0.0.1 port
/// (≥ 27022 — never the developer's 27017), a temporary dbpath, stopped by its own process at the end. No mongod → the
/// tests are RED, never skipped: the rolling-deploy, refusal and enlistment rules are measured on real transactions.
/// </summary>
public sealed class CentralAuditTestMongo : IAsyncLifetime
{
    private const int MinimumPort = 27022;
    private const string ReplicaSet = "rsca";
    private Process? _process;
    private string? _root;

    public string ConnectionString { get; private set; } = string.Empty;

    public IMongoClient Client { get; private set; } = null!;

    public int Port { get; private set; }

    public IMongoDatabase CreateDatabase() => Client.GetDatabase("diten_central_audit_test_" + Guid.NewGuid().ToString("N"));

    /// <summary>A client of its own over the same replica set (e.g. with a command listener).</summary>
    public IMongoClient CreateClient(Action<MongoClientSettings> configure)
    {
        var settings = MongoClientSettings.FromConnectionString(ConnectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
        configure(settings);
        return new MongoClient(settings);
    }

    public async Task InitializeAsync()
    {
        var binary = ResolveMongod();
        Port = FreePort();
        _root = Path.Combine(Path.GetTempPath(), "diten-central-audit-rs-" + Guid.NewGuid().ToString("N"));
        var data = Path.Combine(_root, "data");
        Directory.CreateDirectory(data);

        var start = new ProcessStartInfo { FileName = binary, UseShellExecute = false, CreateNoWindow = true };
        foreach (var argument in new[]
                 {
                     "--dbpath", data, "--port", Port.ToString(System.Globalization.CultureInfo.InvariantCulture),
                     "--bind_ip", "127.0.0.1", "--replSet", ReplicaSet, "--logpath", Path.Combine(_root, "mongod.log")
                 })
        {
            start.ArgumentList.Add(argument);
        }

        if (!OperatingSystem.IsWindows())
        {
            start.ArgumentList.Add("--nounixsocket");
        }

        _process = Process.Start(start) ?? throw new InvalidOperationException("the test-owned mongod did not start");

        var direct = new MongoClient(new MongoClientSettings
        {
            Server = new MongoServerAddress("127.0.0.1", Port),
            DirectConnection = true,
            ServerSelectionTimeout = TimeSpan.FromMilliseconds(500)
        });
        await RetryAsync(() => direct.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1)), "accept connections");
        await direct.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("replSetInitiate", new BsonDocument
        {
            { "_id", ReplicaSet },
            { "members", new BsonArray { new BsonDocument { { "_id", 0 }, { "host", $"127.0.0.1:{Port}" } } } }
        }));

        ConnectionString = $"mongodb://127.0.0.1:{Port}/?replicaSet={ReplicaSet}&directConnection=true";
        Client = CreateClient(_ => { });
        await RetryAsync(async () =>
        {
            var hello = await Client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("hello", 1));
            if (!hello.TryGetValue("isWritablePrimary", out var primary) || !primary.ToBoolean())
            {
                throw new TimeoutException("no primary yet");
            }

            return hello;
        }, "elect a primary");
        Console.WriteLine($"CENTRAL_AUDIT_TEST_MONGO_START port={Port} pid={_process.Id}");
    }

    public Task DisposeAsync()
    {
        if (_process is { } process)
        {
            var pid = process.Id;
            if (!process.HasExited)
            {
                // Only the exact child this fixture started — never a process found by name.
                process.Kill();
                process.WaitForExit(TimeSpan.FromSeconds(10));
            }

            process.Dispose();
            Console.WriteLine($"CENTRAL_AUDIT_TEST_MONGO_STOP port={Port} pid={pid}");
        }

        try
        {
            if (_root is not null && Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
        catch (IOException)
        {
            // Best effort after the process is gone.
        }

        return Task.CompletedTask;
    }

    private async Task RetryAsync<T>(Func<Task<T>> attempt, string what)
    {
        for (var i = 0; i < 200; i++)
        {
            if (_process!.HasExited)
            {
                throw new InvalidOperationException($"the test-owned mongod exited with code {_process.ExitCode}");
            }

            try
            {
                await attempt();
                return;
            }
            catch (Exception exception) when (exception is MongoException or TimeoutException)
            {
                await Task.Delay(100);
            }
        }

        throw new TimeoutException($"the test-owned mongod did not {what}");
    }

    private static string ResolveMongod()
    {
        var candidates = new[]
        {
            Environment.GetEnvironmentVariable("DITEN_TEST_MONGOD"),
            "/opt/homebrew/bin/mongod",
            "/usr/local/bin/mongod",
            "/opt/local/bin/mongod",
            "/usr/bin/mongod"
        };
        return candidates.FirstOrDefault(path => !string.IsNullOrWhiteSpace(path) && File.Exists(path))
               ?? throw new InvalidOperationException(
                   "A local mongod is required (DITEN_TEST_MONGOD); the central-audit Mongo tests are never skipped.");
    }

    private static int FreePort()
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            if (port >= MinimumPort)
            {
                return port;
            }
        }

        throw new InvalidOperationException($"no free local port >= {MinimumPort}");
    }
}

/// <summary>The service's closed lists (ICentralAuditEventCatalog), as a service registers them.</summary>
internal sealed class TestCatalog(IEnumerable<string>? eventNames = null, IEnumerable<string>? failureReasons = null) : ICentralAuditEventCatalog
{
    public IReadOnlySet<string> EventNames { get; } = new HashSet<string>(eventNames ?? [], StringComparer.Ordinal);

    public IReadOnlySet<string> FailureReasons { get; } = new HashSet<string>(failureReasons ?? [], StringComparer.Ordinal);

    public IReadOnlySet<string> ReadRequestTypes { get; } = new HashSet<string>(StringComparer.Ordinal);
}

/// <summary>The real outbox over a database of the test-owned replica set.</summary>
internal static class MongoOutbox
{
    public static async Task<MongoCentralAuditOutboxStore> CreateAsync(IMongoDatabase database)
    {
        var store = new MongoCentralAuditOutboxStore(database);
        await store.EnsureCreatedAsync(CancellationToken.None);
        return store;
    }

    public static async Task<List<CentralAuditOutboxRecord>> RowsAsync(IMongoDatabase database) =>
        await database.GetCollection<CentralAuditOutboxRecord>(CentralAuditOutboxRecord.CollectionName)
            .Find(FilterDefinition<CentralAuditOutboxRecord>.Empty)
            .SortBy(x => x.CreatedAtUtc)
            .ToListAsync();

    public static CentralAuditOutboxRecord Row(CentralAuditOutboxStatus status, DateTime createdAtUtc, string? eventName = null) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = Harness.Tenant,
        SourceService = "Diten.TestService",
        SourceModule = "widget-catalog",
        Category = "MasterData",
        Operation = "Create",
        EntityType = "Widget",
        RequestType = "CreateWidgetCommand",
        CorrelationId = Guid.NewGuid(),
        OccurredAtUtc = createdAtUtc,
        EventName = eventName,
        Status = status,
        NextAttemptAtUtc = createdAtUtc,
        CreatedAtUtc = createdAtUtc
    };
}

/// <summary>A store whose in-transaction insert fails (the outbox could not be written inside the command's transaction).</summary>
public class FailingEnlistStoreProxy : DispatchProxy
{
    private ICentralAuditOutboxStore _target = null!;

    internal static ICentralAuditOutboxStore Wrap(ICentralAuditOutboxStore target)
    {
        var proxy = Create<ICentralAuditOutboxStore, FailingEnlistStoreProxy>();
        ((FailingEnlistStoreProxy)(object)proxy)._target = target;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == nameof(ICentralAuditOutboxStore.InsertInTransactionAsync))
        {
            return Task.FromException(new InvalidOperationException("outbox down inside the transaction (test)"));
        }

        try
        {
            return targetMethod!.Invoke(_target, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }
}
