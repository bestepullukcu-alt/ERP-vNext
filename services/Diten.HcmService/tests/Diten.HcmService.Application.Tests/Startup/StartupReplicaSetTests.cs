using System.Net;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Startup;

/// <summary>AC-78 — the service starts only on a database that takes transactions, and says why when it does not start.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class StartupReplicaSetTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task On_a_server_without_a_replica_set_the_service_does_not_start_and_creates_nothing()
    {
        await using var standalone = await DisposableHcmMongo.StartStandaloneAsync();
        await using var service = new HcmApiFactory(standalone.ConnectionString, "hcm_standalone");

        Assert.IsType<HcmStartupException>(service.StartError());

        AssertReason(service.Logs, "MongoDB is not a replica set", standalone.Port);
        var databases = await (await new MongoClient(standalone.ConnectionString).ListDatabaseNamesAsync()).ToListAsync();
        Assert.DoesNotContain("hcm_standalone", databases);
    }

    [Fact]
    public async Task When_the_server_cannot_be_reached_the_reason_holds_no_address()
    {
        // Port 1 is never a MongoDB server; the short timeout ends the driver's search.
        await using var service = new HcmApiFactory(
            "mongodb://127.0.0.1:1/?directConnection=true&serverSelectionTimeoutMS=300", "hcm_unreachable");

        Assert.IsType<HcmStartupException>(service.StartError());

        AssertReason(service.Logs, "MongoDB cannot be reached", 1);
    }

    [Fact]
    public async Task A_connection_text_that_cannot_be_read_is_not_repeated()
    {
        await using var service = new HcmApiFactory("not-a-connection-text", "hcm_unreadable");

        Assert.IsType<HcmStartupException>(service.StartError());

        Assert.Contains("Mongo:ConnectionString", service.Logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("not-a-connection-text", service.Logs.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task On_a_replica_set_every_collection_and_index_is_there_and_the_first_write_succeeds()
    {
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_first_start");

        await service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission).OpenAsync();

        var database = mongo.Client.GetDatabase("hcm_first_start");
        var indexes = new SortedDictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var collection in await (await database.ListCollectionNamesAsync()).ToListAsync())
        {
            var found = await (await database.GetCollection<BsonDocument>(collection).Indexes.ListAsync()).ToListAsync();
            indexes[collection] = found.Select(index => index["name"].AsString).Where(name => name != "_id_").Order(StringComparer.Ordinal).ToArray();
        }

        Assert.Equal(
            ["ix_draft_date_of_birth_digest", "ix_draft_key_versions", "ix_draft_linked_employee", "ix_draft_linked_person", "ix_draft_list_tr",
             "ix_draft_personal_email_digest", "ix_draft_status_owner", "ix_draft_work_email", "ux_draft_open_employee", "ux_draft_open_person", "ux_draft_owner_create_key"],
            indexes["hcm_employee_draft_sessions"]);
        Assert.Equal(
            ["ix_employee_date_of_birth_digest", "ix_employee_key_versions", "ix_employee_list_tr", "ix_employee_person", "ix_employee_personal_email_digest",
             "ix_employee_work_email", "ux_employee_number"],
            indexes["hcm_employees"]);
        Assert.Equal(
            ["ix_employment_employee", "ix_employment_list_tr", "ix_employment_organization_unit", "ix_employment_position", "ix_employment_status_start",
             "ux_employment_open_employee", "ux_employment_open_position"],
            indexes["hcm_employment_records"]);
        Assert.Equal(["ix_history_draft_time", "ix_history_employee_time", "ix_history_key_version"], indexes["hcm_employee_change_history"]);
        Assert.Equal(["ux_protection_key_kind_version"], indexes["hcm_employee_protection_keys"]);
        Assert.DoesNotContain("hcm_employee_external_operations", indexes.Keys);
    }

    [Fact]
    public async Task A_second_start_on_the_same_database_changes_nothing()
    {
        var keys = HcmTestKeys.Settings();
        for (var start = 0; start < 2; start++)
        {
            await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_second_start").With(keys);
            Assert.Equal(HttpStatusCode.OK, (await service.Caller(Guid.NewGuid()).GetAsync("/health")).Status);
        }
    }

    private static void AssertReason(CapturedLogs logs, string reason, int port)
    {
        Assert.Contains(logs.Entries, entry => entry.Level == LogLevel.Critical && entry.Message.Contains(reason, StringComparison.Ordinal));
        Assert.DoesNotContain("127.0.0.1", logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain($":{port}", logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("mongodb://", logs.Text, StringComparison.Ordinal);
    }
}
