using System.Net;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.CentralAudit;

/// <summary>AC-3 — a command does not wait for Platform; its row waits, and is delivered once when Platform is back.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class AuditDeliveryTests(HcmReplicaSetFixture mongo)
{
    private const string Database = "hcm_audit_delivery";

    [Fact]
    public async Task While_Platform_is_down_the_command_succeeds_and_the_row_is_delivered_once_later()
    {
        var platform = new ScriptedPlatform { Answer = HttpStatusCode.ServiceUnavailable };
        // The dispatcher is run by hand here, so that the test decides when a delivery is tried.
        await using var service = new HcmApiFactory(mongo.ConnectionString, Database)
            .With("PlatformRegistration:BaseUrl", "http://platform.invalid")
            .With("PlatformRegistration:InternalApiKey", Guid.NewGuid().ToString("N"))
            .With("CentralAudit:DispatcherEnabled", "false")
            .WithServices(services => services.AddHttpClient(PlatformCentralAuditClient.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => platform));
        var tenant = Guid.NewGuid();

        await service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();
        var dispatcher = service.Services.GetRequiredService<CentralAuditDispatcher>();
        await dispatcher.RunOnceAsync(CancellationToken.None);

        var waiting = Assert.Single(await Db.AuditRowsAsync(tenant));
        Assert.Equal(nameof(CentralAuditOutboxStatus.PendingV2), waiting["Status"].AsString);
        Assert.Equal(1, waiting["Attempts"].ToInt32());

        platform.Answer = HttpStatusCode.Accepted;
        await MakeDueAsync(waiting);
        await dispatcher.RunOnceAsync(CancellationToken.None);
        await MakeDueAsync(waiting);
        await dispatcher.RunOnceAsync(CancellationToken.None);

        var delivered = Assert.Single(await Db.AuditRowsAsync(tenant));
        Assert.Equal(nameof(CentralAuditOutboxStatus.Delivered), delivered["Status"].AsString);
        var accepted = Assert.Single(platform.Accepted);
        Assert.Contains("hcm.employee-draft.created", accepted, StringComparison.Ordinal);
    }

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private Task MakeDueAsync(BsonDocument row)
        => Db.GetCollection<BsonDocument>(CentralAuditOutboxRecord.CollectionName).UpdateOneAsync(
            new BsonDocument("_id", row["_id"]),
            new BsonDocument("$set", new BsonDocument("NextAttemptAtUtc", new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc))));

    private sealed class ScriptedPlatform : HttpMessageHandler
    {
        public HttpStatusCode Answer { get; set; }

        public List<string> Accepted { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (Answer == HttpStatusCode.Accepted)
            {
                Accepted.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
            }

            return new HttpResponseMessage(Answer) { Content = new StringContent("{}") };
        }
    }
}
