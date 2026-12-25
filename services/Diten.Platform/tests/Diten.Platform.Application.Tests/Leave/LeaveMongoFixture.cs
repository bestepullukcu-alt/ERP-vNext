using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>
/// ONE disposable single-node replica set for every MOD-0280-FU02 Mongo test: started on a free port, thrown away at the
/// end. A replica set, because every leave write is a Platform transaction, as in production. Tests are kept apart by
/// tenant id inside one database, and only the leave profile's schema is built.
/// </summary>
public sealed class LeaveMongoFixture : IAsyncLifetime
{
    private DisposableMongoReplicaSet? _mongo;

    public IPlatformDbContext DbContext { get; private set; } = null!;

    public IMongoDatabase Database { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        PlatformTestSerializers.Register();
        _mongo = await DisposableMongoReplicaSet.StartAsync();
        Database = _mongo.CreateDatabase();
        DbContext = new PlatformDbContext(_mongo.Client, Database);
        await PlatformSchemaManifest.ApplyAsync(Database, [SchemaProfile.Leave]);
    }

    public async Task DisposeAsync()
    {
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }
}

[CollectionDefinition(Name)]
public sealed class LeaveMongoCollection : ICollectionFixture<LeaveMongoFixture>
{
    public const string Name = "leave-mongo";
}

/// <summary>The transaction executor's commit boundary, driven by the test: throw before or after a commit attempt.</summary>
public sealed class LeaveFaultProbe : IPlatformTransactionFaultProbe
{
    public Action? Before { get; set; }

    public Action? After { get; set; }

    public Task BeforeCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct)
    {
        Before?.Invoke();
        return Task.CompletedTask;
    }

    public Task AfterCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct)
    {
        After?.Invoke();
        return Task.CompletedTask;
    }
}
