using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// A mongod of the test's own: a fresh process on a free port at or above 27022, with a temporary dbpath, removed when the
/// test ends (owner 'Evet, düzelt' 2026-11-06). The repository test used to connect to the SHARED developer mongod on
/// 27017. CI has none there, so the project never ran in CI; locally it opened a database on the shared server. The
/// binary comes from DITEN_TEST_MONGOD (set by CI's install step), then the usual Mac / Linux paths. Tests never
/// download MongoDB. Copied from Platform's DisposableStandaloneMongo (the same port rule and Windows guard).
///
/// <para>The service writes in Mongo transactions, so the server is a single-member replica set that is already primary
/// when it is handed out. <see cref="StartStandaloneAsync"/> gives the server the service must refuse to start on.</para>
/// </summary>
public sealed class DisposableHcmMongo : IAsyncDisposable
{
    private const string ReplicaSetName = "rshcm";
    private const int MaximumAttempts = 100;
    private static readonly TimeSpan AttemptDelay = TimeSpan.FromMilliseconds(100);

    private readonly Process _process;
    private readonly string _root;

    private DisposableHcmMongo(Process process, string root, int port)
    {
        _process = process;
        _root = root;
        Port = port;
    }

    public int Port { get; }

    public string ConnectionString => $"mongodb://127.0.0.1:{Port}/?directConnection=true";

    /// <summary>A single-member replica set, primary and ready for transactions.</summary>
    public static Task<DisposableHcmMongo> StartAsync(CancellationToken ct = default) => StartAsync(replicaSet: true, faults: false, ct);

    /// <summary>The same, and a test can make a command of it fail (<see cref="HcmMongoFaults"/>).</summary>
    public static Task<DisposableHcmMongo> StartWithFaultsAsync(CancellationToken ct = default) => StartAsync(replicaSet: true, faults: true, ct);

    /// <summary>A server without a replica set: transactions are not possible on it.</summary>
    public static Task<DisposableHcmMongo> StartStandaloneAsync(CancellationToken ct = default) => StartAsync(replicaSet: false, faults: false, ct);

    private static async Task<DisposableHcmMongo> StartAsync(bool replicaSet, bool faults, CancellationToken ct)
    {
        var binary = new[] { Environment.GetEnvironmentVariable("DITEN_TEST_MONGOD"), "/opt/homebrew/bin/mongod", "/usr/local/bin/mongod", "/opt/local/bin/mongod", "/usr/bin/mongod" }
            .FirstOrDefault(path => !string.IsNullOrWhiteSpace(path) && File.Exists(path))
            ?? throw new InvalidOperationException("A local mongod binary is required (DITEN_TEST_MONGOD); tests never download MongoDB.");
        var port = ReservePort();
        var root = Path.Combine(Path.GetTempPath(), "diten-hcm-mongo-" + Guid.NewGuid().ToString("N"));
        var data = Path.Combine(root, "data");
        Directory.CreateDirectory(data);
        var start = new ProcessStartInfo { FileName = binary, UseShellExecute = false, CreateNoWindow = true };
        foreach (var argument in new[] { "--dbpath", data, "--port", port.ToString(), "--bind_ip", "127.0.0.1" })
            start.ArgumentList.Add(argument);
        // Unix-domain sockets do not exist in mongod's Windows build; the option is rejected there (exit code 2).
        if (!OperatingSystem.IsWindows())
        {
            start.ArgumentList.Add("--nounixsocket");
        }
        if (replicaSet)
        {
            start.ArgumentList.Add("--replSet");
            start.ArgumentList.Add(ReplicaSetName);
        }
        if (faults)
        {
            start.ArgumentList.Add("--setParameter");
            start.ArgumentList.Add("enableTestCommands=1");
        }
        // mongod writes its log to stdout; without a file it would fill the test output.
        start.ArgumentList.Add("--logpath");
        start.ArgumentList.Add(Path.Combine(root, "mongod.log"));
        var process = Process.Start(start) ?? throw new InvalidOperationException("Failed to start the test's mongod.");
        var settings = MongoClientSettings.FromConnectionString($"mongodb://127.0.0.1:{port}/?directConnection=true");
        settings.ServerSelectionTimeout = TimeSpan.FromMilliseconds(500);
        var client = new MongoClient(settings);
        try
        {
            var admin = client.GetDatabase("admin");
            await WaitUntilAsync(process, "accept connections", async () =>
            {
                await admin.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), cancellationToken: ct);
                return true;
            }, ct);

            if (replicaSet)
            {
                await admin.RunCommandAsync<BsonDocument>(new BsonDocument("replSetInitiate", new BsonDocument
                {
                    { "_id", ReplicaSetName },
                    { "members", new BsonArray { new BsonDocument { { "_id", 0 }, { "host", $"127.0.0.1:{port}" } } } }
                }), cancellationToken: ct);

                await WaitUntilAsync(process, "become the primary", async () =>
                {
                    var hello = await admin.RunCommandAsync<BsonDocument>(new BsonDocument("hello", 1), cancellationToken: ct);
                    return hello.GetValue("isWritablePrimary", false).ToBoolean();
                }, ct);
            }

            return new DisposableHcmMongo(process, root, port);
        }
        catch
        {
            if (!process.HasExited) process.Kill();
            process.Dispose();
            if (Directory.Exists(root)) Directory.Delete(root, true);
            throw;
        }
    }

    public ValueTask DisposeAsync()
    {
        try
        {
            if (!_process.HasExited) { _process.Kill(); _process.WaitForExit(TimeSpan.FromSeconds(5)); }
        }
        finally
        {
            _process.Dispose();
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }
        return ValueTask.CompletedTask;
    }

    private static async Task WaitUntilAsync(Process process, string goal, Func<Task<bool>> reached, CancellationToken ct)
    {
        for (var attempt = 0; attempt < MaximumAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();
            if (process.HasExited) throw new InvalidOperationException($"The test's mongod exited with {process.ExitCode}.");
            try
            {
                if (await reached()) return;
            }
            catch (Exception exception) when (exception is MongoException or TimeoutException)
            {
                // Not ready yet; the next attempt asks again.
            }

            await Task.Delay(AttemptDelay, ct);
        }

        throw new TimeoutException($"The test's mongod did not {goal}.");
    }

    private static int ReservePort()
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            if (port >= 27022) return port;
        }
        throw new InvalidOperationException("Could not reserve a Mongo test port >= 27022.");
    }
}
