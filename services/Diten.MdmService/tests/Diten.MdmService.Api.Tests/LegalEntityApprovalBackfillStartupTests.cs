using System.Net;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Kit = Diten.MdmService.Api.Tests.LegalEntityApprovalBackfillHttpKit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T7 (MDM-0220-DL1) — no DRAFT window, through the shipped host (MdmHttpHost, Program.cs as shipped):
/// AC-T6 row 1 is seeded on the host's own mongod BEFORE the host is built (MdmHttpHost.ConfigureMoreServices runs while
/// the host is being built, i.e. before Program.cs reaches its start-up call), so the host's first answer shows whether
/// the backfill ran before serving. Each test builds its own derived host; the class runs in the MDM HTTP collection
/// because the host's settings travel as process environment variables.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class LegalEntityApprovalBackfillStartupTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid User = Guid.NewGuid();

    [Fact]
    public async Task First_answer_after_start_is_approved()
    {
        var row = Kit.NewRow(Tenant, 4, null); // AC-T6 row 1: Active, element absent
        var host = new SeededHost(row, rejectReceipts: false);
        try
        {
            await StartAsync(host);

            var client = host.Client(host.Token(Tenant, User, Kit.Read));
            var first = await client.GetAsync($"/api/legal-entities/{row.Id}/lookup-validation");
            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
            Assert.Equal("APPROVED", (await Envelope.ReadAsync(first)).GetProperty("data").GetProperty("approvalStatus").GetString());

            var list = await client.GetAsync("/api/legal-entities/lookup");
            Assert.Equal(HttpStatusCode.OK, list.StatusCode);
            var item = Assert.Single((await Envelope.ReadAsync(list)).GetProperty("data").EnumerateArray(),
                x => x.GetProperty("legalEntityId").GetGuid() == row.Id);
            Assert.Equal("APPROVED", item.GetProperty("approvalStatus").GetString());
        }
        finally
        {
            await host.DisposeAsync();
        }
    }

    [Fact]
    public async Task Store_failure_at_start_stops_the_host()
    {
        var row = Kit.NewRow(Tenant, 4, null);
        // The failure is injected at the database: the receipts collection refuses every insert, so the store's first
        // transfer fails on the server (no hook in production code).
        var host = new SeededHost(row, rejectReceipts: true);
        try
        {
            var failure = await Record.ExceptionAsync(() => StartAsync(host));

            Assert.True(host.Seeded, "the seed did not run: the failure is not the store's");
            Assert.NotNull(failure);
            Assert.Contains("LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED", failure!.ToString());
            // The host never started: there is no server to answer anything, 200 or otherwise.
            Assert.Throws<InvalidOperationException>(() => host.Factory);
        }
        finally
        {
            await host.DisposeAsync();
        }
    }

    [Fact]
    public async Task Derived_host_mongod_answers_ping()
    {
        // Control (instruction v1.6): the same derived host class, no seed; it starts and its own mongod answers.
        var host = new SeededHost(null, rejectReceipts: false);
        try
        {
            await StartAsync(host);

            var ping = await host.Factory.Services.GetRequiredService<IMongoClient>().GetDatabase("admin")
                .RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1));
            Assert.Equal(1, ping["ok"].ToInt32());
            var health = await host.Client(null).GetAsync("/health");
            Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        }
        finally
        {
            await host.DisposeAsync();
        }
    }

    /// <summary>
    /// Starts the derived host. When it fails before its own mongod answered (the seed step never ran), that is the
    /// mongod, not the product: the failure is named OWNED_TEST_MONGO_DERIVED_HOST_UNAVAILABLE.
    /// </summary>
    private static async Task StartAsync(SeededHost host)
    {
        try
        {
            await host.InitializeAsync();
        }
        catch (Exception exception) when (!host.Pinged)
        {
            throw new InvalidOperationException(
                "OWNED_TEST_MONGO_DERIVED_HOST_UNAVAILABLE: the derived host's own mongod did not start or answer.", exception);
        }
    }

    /// <summary>MdmHttpHost (unchanged) with one addition: before the host is built, its own mongod is pinged and the
    /// row is written there — synchronously, on the connection string the host itself will take.</summary>
    private sealed class SeededHost(Kit.Row? row, bool rejectReceipts) : MdmHttpHost
    {
        public bool Pinged { get; private set; }
        public bool Seeded { get; private set; }

        protected override void ConfigureMoreServices(IServiceCollection services)
        {
            var settings = MongoClientSettings.FromConnectionString(MongoConnectionString);
            var database = new MongoClient(settings).GetDatabase(DatabaseName);
            database.Client.GetDatabase("admin").RunCommand<BsonDocument>(new BsonDocument("ping", 1));
            Pinged = true;
            if (rejectReceipts)
            {
                database.CreateCollection("mdm_legal_entity_approval_backfill_receipts", new CreateCollectionOptions<BsonDocument>
                {
                    Validator = Builders<BsonDocument>.Filter.Exists("MDM0220DL1TestRejectsEveryReceipt", true),
                    ValidationAction = DocumentValidationAction.Error,
                    ValidationLevel = DocumentValidationLevel.Strict
                });
            }

            if (row is not null)
            {
                Kit.InsertAsync(database, row).GetAwaiter().GetResult();
                Seeded = true;
            }
        }
    }
}
