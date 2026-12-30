using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>One replica set for all in-process service tests. A test isolates itself by its tenant, or by a fixed database name of its own.</summary>
public sealed class HcmReplicaSetFixture : IAsyncLifetime
{
    private DisposableHcmMongo? _mongo;

    /// <summary>For a test that makes a database command fail; it starts a fixture of its own.</summary>
    public bool AcceptsFaults { get; init; }

    public string ConnectionString => Mongo.ConnectionString;

    public IMongoClient Client { get; private set; } = null!;

    private DisposableHcmMongo Mongo => _mongo ?? throw new InvalidOperationException("The replica set was not started.");

    public async Task InitializeAsync()
    {
        _mongo = await (AcceptsFaults ? DisposableHcmMongo.StartWithFaultsAsync() : DisposableHcmMongo.StartAsync());
        Client = new MongoClient(_mongo.ConnectionString);
    }

    public async Task DisposeAsync()
    {
        if (_mongo is not null)
        {
            await _mongo.DisposeAsync();
        }
    }
}
