using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Startup;

/// <summary>AC-89 — a sensitive value stored in the clear stops the service; it is neither converted nor deleted.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class StartupPlainValueTests(HcmReplicaSetFixture mongo)
{
    public static TheoryData<string, string, BsonValue> ClearValues => new()
    {
        { "hcm_clear_birth", HcmCollections.Employees, new BsonDocument("DateOfBirth", new BsonDocument { { "Year", 1990 }, { "Month", 3 }, { "Day", 12 } }) },
        { "hcm_clear_email", HcmCollections.Employees, new BsonDocument("PersonalEmail", "yapay@example.test") },
        { "hcm_clear_phone", HcmCollections.Employees, new BsonDocument("Phone", "+90 555 000 00 00") },
        { "hcm_clear_deleted", HcmCollections.Employees, new BsonDocument { { "PersonalEmail", "yapay@example.test" }, { "IsDeleted", true } } },
        { "hcm_clear_draft", HcmCollections.DraftSessions, new BsonDocument("MobilePhone", "+90 555 000 00 00") },
        {
            "hcm_clear_history", HcmCollections.ChangeHistory,
            new BsonDocument("Changes", new BsonArray { new BsonDocument { { "Field", "PersonalEmail" }, { "OldValue", "yapay@example.test" }, { "NewValue", BsonNull.Value } } })
        }
    };

    [Theory]
    [MemberData(nameof(ClearValues))]
    public async Task A_clear_value_stops_the_start_and_only_the_count_is_logged(string database, string collection, BsonValue fields)
    {
        var record = LegacyRecord(fields.AsBsonDocument);
        await Raw(database, collection).InsertOneAsync(record);
        await using var service = new HcmApiFactory(mongo.ConnectionString, database);

        Assert.IsType<HcmStartupException>(service.StartError());

        Assert.Contains(service.Logs.Entries, entry =>
            entry.Level == LogLevel.Critical && entry.Message.Contains($"{collection}: 1", StringComparison.Ordinal));
        Assert.DoesNotContain("yapay@example.test", service.Logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("555 000", service.Logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("1990", service.Logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain(record["_id"].AsString, service.Logs.Text, StringComparison.Ordinal);
        Assert.Equal(record, await Raw(database, collection).Find(new BsonDocument("_id", record["_id"])).SingleAsync());
    }

    [Fact]
    public async Task Empty_fields_of_an_older_employee_do_not_stop_the_start()
    {
        await Raw("hcm_clear_empty", HcmCollections.Employees).InsertOneAsync(LegacyRecord(new BsonDocument
        {
            { "DateOfBirth", BsonNull.Value },
            { "PersonalEmail", BsonNull.Value },
            { "Phone", string.Empty }
        }));
        await using var service = new HcmApiFactory(mongo.ConnectionString, "hcm_clear_empty");

        Assert.Null(service.StartError());
    }

    private static BsonDocument LegacyRecord(BsonDocument fields)
        => new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") },
            { "TenantId", Guid.NewGuid().ToString("D") },
            { "EmployeeNumber", "E-1" },
            { "IsDeleted", false }
        }.Merge(fields, overwriteExistingElements: true);

    private IMongoCollection<BsonDocument> Raw(string database, string collection)
        => mongo.Client.GetDatabase(database).GetCollection<BsonDocument>(collection);
}
