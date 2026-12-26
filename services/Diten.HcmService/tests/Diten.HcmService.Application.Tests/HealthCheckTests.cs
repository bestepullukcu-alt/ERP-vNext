using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>What /health says follows the database of the service, and nothing else.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class HealthCheckTests
{
    [Fact]
    public async Task The_service_is_healthy_while_its_database_answers_and_unhealthy_when_it_does_not()
    {
        // A server of this test only, because the test stops it.
        var mongo = await DisposableHcmMongo.StartAsync();
        var stopped = false;
        try
        {
            // The other services are at addresses where nothing answers.
            await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_health")
                .With("Gateway:BaseUrl", "http://gateway.invalid")
                .With("AuthService:BaseUrl", "http://auth.invalid");
            var caller = new HcmCaller(service.CreateClient(), token: null);

            var up = await caller.GetAsync("/health");
            Assert.Equal((HttpStatusCode.OK, "{\"status\":\"Healthy\"}"), (up.Status, up.Body));

            stopped = true;
            await mongo.DisposeAsync();

            // The whole body: it names no address and no setting.
            var down = await caller.GetAsync("/health");
            Assert.Equal((HttpStatusCode.ServiceUnavailable, "{\"status\":\"Unhealthy\"}"), (down.Status, down.Body));
        }
        finally
        {
            if (!stopped)
            {
                await mongo.DisposeAsync();
            }
        }
    }
}
