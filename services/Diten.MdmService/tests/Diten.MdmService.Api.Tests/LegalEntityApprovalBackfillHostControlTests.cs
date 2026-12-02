using System.Net;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MDM-0220-DL1 acceptance control (instruction v1.6): the shared MdmHttpHost serves its health endpoint and its own
/// mongod answers. It uses no Legal Entity endpoint, no backfill and no audit record, so in every sabotage run of this
/// project it must pass — a red here means the host or its mongod, not the sabotage.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityApprovalBackfillHostControlTests(MdmHttpHost host)
{
    [Fact]
    public async Task Shared_host_serves_health_from_its_own_mongod()
    {
        var health = await host.Client(null).GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);

        var client = host.Factory.Services.GetRequiredService<IMongoClient>();
        Assert.Equal(new MongoUrl(host.MongoConnectionString).Server.Port, client.Settings.Servers.Single().Port);
        var ping = await client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
        Assert.Equal(1, ping["ok"].ToInt32());
    }
}
