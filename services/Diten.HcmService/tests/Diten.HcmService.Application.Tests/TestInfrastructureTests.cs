using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>The tools the other tests stand on: a server that takes transactions, one that does not, and the real service in process.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class TestInfrastructureTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task The_default_server_commits_a_transaction()
    {
        var collection = mongo.Client.GetDatabase("hcm_test_infrastructure").GetCollection<BsonDocument>("probe");
        await collection.InsertOneAsync(new BsonDocument("_id", "outside"));

        using var session = await mongo.Client.StartSessionAsync();
        session.StartTransaction();
        await collection.InsertOneAsync(session, new BsonDocument("_id", "inside"));
        await session.CommitTransactionAsync();

        Assert.Equal(2, await collection.CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty));
    }

    [Fact]
    public async Task The_standalone_server_has_no_replica_set_name()
    {
        await using var standalone = await DisposableHcmMongo.StartStandaloneAsync();
        var hello = await new MongoClient(standalone.ConnectionString)
            .GetDatabase("admin")
            .RunCommandAsync<BsonDocument>(new BsonDocument("hello", 1));

        Assert.False(hello.Contains("setName"));
    }

    [Fact]
    public async Task The_service_answers_in_process_and_checks_the_signed_token()
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_test_infrastructure");
        var tenant = Guid.NewGuid();
        var searcher = service.Caller(tenant, null, "mod0251.employee.search");
        var stranger = service.Caller(tenant);

        Assert.Equal(HttpStatusCode.OK, (await searcher.GetAsync("/health")).Status);
        Assert.Equal(HttpStatusCode.OK, (await searcher.GetAsync("/api/v1/hcm/employees", tenant)).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await stranger.GetAsync("/api/v1/hcm/employees", tenant)).Status);
    }
}
