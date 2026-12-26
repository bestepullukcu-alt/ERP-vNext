using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Driver;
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
            // The other services are at addresses where nothing answers. The driver gives up on a server sooner than the
            // check does, with an error whose text names the server: the log must not repeat it. The delivery of the audit
            // records is off, because the shared library writes its errors with their own text.
            await using var service = new HcmApiFactory(mongo.ConnectionString + "&serverSelectionTimeoutMS=2000", "hcm_health")
                .With("CentralAudit:DispatcherEnabled", "false")
                .With("Gateway:BaseUrl", "http://gateway.invalid")
                .With("AuthService:BaseUrl", "http://auth.invalid");
            var caller = new HcmCaller(service.CreateClient(), token: null);

            var up = await caller.GetAsync("/health");
            Assert.Equal((HttpStatusCode.OK, "{\"status\":\"Healthy\"}"), (up.Status, up.Body));

            var port = mongo.Port;
            stopped = true;
            await mongo.DisposeAsync();

            // The whole body: it names no address and no setting. Asked twice, so that the second answer comes after the
            // driver has noticed that the server is gone.
            for (var asked = 0; asked < 2; asked++)
            {
                var down = await caller.GetAsync("/health");
                Assert.Equal((HttpStatusCode.ServiceUnavailable, "{\"status\":\"Unhealthy\"}"), (down.Status, down.Body));
            }

            Assert.Contains("The database did not answer the health check.", service.Logs.Text, StringComparison.Ordinal);
            Assert.DoesNotContain("127.0.0.1", service.Logs.Text, StringComparison.Ordinal);
            Assert.DoesNotContain($":{port}", service.Logs.Text, StringComparison.Ordinal);
            Assert.DoesNotContain("mongodb://", service.Logs.Text, StringComparison.Ordinal);
        }
        finally
        {
            if (!stopped)
            {
                await mongo.DisposeAsync();
            }
        }
    }

    [Fact]
    public async Task A_database_that_takes_the_connection_and_says_nothing_is_given_up_on()
    {
        var silent = new TcpListener(IPAddress.Loopback, 0);
        silent.Start();
        using var stop = new CancellationTokenSource();
        var held = new ConcurrentBag<TcpClient>();
        var accepting = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    // Kept open and never answered.
                    held.Add(await silent.AcceptTcpClientAsync(stop.Token));
                }
            }
            catch (Exception exception) when (exception is OperationCanceledException or SocketException)
            {
                // The test is over.
            }
        });
        try
        {
            var port = ((IPEndPoint)silent.LocalEndpoint).Port;
            var database = new MongoClient($"mongodb://127.0.0.1:{port}/?directConnection=true").GetDatabase("hcm_health_silent");
            var probe = new HcmDatabaseProbe(database, NullLogger<HcmDatabaseProbe>.Instance);

            // The driver alone would wait thirty seconds.
            var clock = Stopwatch.StartNew();
            Assert.False(await probe.AnswersAsync(CancellationToken.None));

            Assert.True(clock.Elapsed < TimeSpan.FromSeconds(10), $"The check waited {clock.Elapsed}.");
            Assert.NotEmpty(held);
        }
        finally
        {
            stop.Cancel();
            silent.Stop();
            await accepting;
            foreach (var connection in held)
            {
                connection.Dispose();
            }
        }
    }
}
