using System.Net;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Servers;
using Xunit;

namespace Diten.HcmService.Application.Tests.Renewal;

/// <summary>AC-88 — an attempt of the renewal that a passing error of the database stopped leaves no audit row; the job tries again.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class RenewalStoreErrorTests
{
    [Fact]
    public async Task A_lost_connection_leaves_no_row_and_the_next_attempt_finishes()
    {
        var mongo = new HcmReplicaSetFixture { AcceptsFaults = true };
        await mongo.InitializeAsync();
        try
        {
            var world = await new RenewalWorld(mongo, "hcm_renewal_store_error").WriteOlderRecordsAsync();
            await mongo.Client.FailNextAsync("update", 1, HcmMongoFaults.ConnectionBreaks);
            await using (var stopped = world.Service(renew: true).With("CentralAudit:DispatcherEnabled", "false"))
            {
                Assert.Null(stopped.StartError());
                await RenewalWorld.WaitForAsync(stopped.Logs, "is tried again");
                Assert.Contains("ErrorType=MongoConnectionException", stopped.Logs.Text, StringComparison.Ordinal);
            }

            Assert.Empty(await world.RenewalRowsAsync());

            await world.RenewAsync();

            var rows = await world.RenewalRowsAsync();
            Assert.Equal(3, rows.Count);
            Assert.All(rows, row => Assert.True(row.IsSuccess(), row.ToJson()));
        }
        finally
        {
            await mongo.DisposeAsync();
        }
    }

    /// <summary>
    /// The commit is never answered. It may be stored or not, so no row may say that it failed; one line says what is known. The
    /// audit library drops the row of a command that threw, also when it was stored with the records.
    /// </summary>
    [Theory]
    [InlineData(true, 3)]
    [InlineData(false, 6)]
    public async Task A_commit_that_is_never_answered_leaves_a_line_that_says_so(bool isStored, int times)
    {
        var mongo = new HcmReplicaSetFixture { AcceptsFaults = true };
        await mongo.InitializeAsync();
        try
        {
            var world = await new RenewalWorld(mongo, $"hcm_renewal_unknown_{(isStored ? "stored" : "lost")}").WriteOlderRecordsAsync();

            // The driver itself sends a commit once more when the connection breaks.
            await mongo.Client.FailNextAsync("commitTransaction", times, isStored ? HcmMongoFaults.AnswerIsLost : HcmMongoFaults.ConnectionBreaks);
            string line;
            await using (var stopped = world.Service(renew: true).With("CentralAudit:DispatcherEnabled", "false"))
            {
                Assert.Null(stopped.StartError());
                await RenewalWorld.WaitForAsync(stopped.Logs, "is tried again");
                line = Assert.Single(RenewalWorld.Lines(stopped.Logs, LogLevel.Warning, "It is not known whether")).Message;
                Assert.Empty(RenewalWorld.Lines(stopped.Logs, LogLevel.Information, "Field protection renewed."));
                Assert.DoesNotContain(RenewalWorld.Values.PersonalEmail!, stopped.Logs.Text, StringComparison.Ordinal);
                Assert.DoesNotContain(world.DraftId.ToString("D"), line, StringComparison.Ordinal);
            }

            Assert.Contains(" Collection=DraftSessions Records=2 From=k1 To=k2 CorrelationId=", line, StringComparison.Ordinal);
            Assert.Equal(isStored ? "k2" : "k1", (await world.DraftAsync(world.DraftId))["Protected"]["EncryptionKeyVersion"].AsString);
            var rows = await world.RenewalRowsAsync();
            if (isStored)
            {
                var row = Assert.Single(rows);
                Assert.Equal("Abandoned", row["Status"].AsString);
                Assert.Contains($" CorrelationId={row["CorrelationId"].AsString} ", line, StringComparison.Ordinal);
            }
            else
            {
                Assert.Empty(rows);
                Assert.DoesNotContain(Guid.Empty.ToString("D"), line, StringComparison.Ordinal);
            }

            // The next attempt reads from the records what is left to do.
            await mongo.Client.EndOpenTransactionsAsync();
            await world.RenewAsync();

            Assert.Equal("k2", (await world.DraftAsync(world.DraftId))["Protected"]["EncryptionKeyVersion"].AsString);
            Assert.Equal(3, (await world.RenewalRowsAsync()).Count);
        }
        finally
        {
            await mongo.DisposeAsync();
        }
    }

    [Fact]
    public void Only_an_error_that_can_pass_is_transient()
    {
        var errors = new HcmStoreErrors();
        var connection = new ConnectionId(new ServerId(new ClusterId(), new DnsEndPoint("mongo.invalid", 27099)));
        var labelled = new MongoException("made by a test");
        labelled.AddErrorLabel("TransientTransactionError");
        var unknown = new MongoException("made by a test");
        unknown.AddErrorLabel("UnknownTransactionCommitResult");

        Assert.All(
            new Exception[] { new TimeoutException(), new MongoConnectionException(connection, "x"), new MongoExecutionTimeoutException(connection, "x"), labelled },
            error => Assert.True(errors.IsTransient(error), error.GetType().Name));
        Assert.All(
            new Exception[] { new MongoAuthenticationException(connection, "x"), new MongoException("x"), unknown, new HcmCommitResultUnknownException("x"), new InvalidOperationException(), new FormatException() },
            error => Assert.False(errors.IsTransient(error), error.GetType().Name));
    }
}
