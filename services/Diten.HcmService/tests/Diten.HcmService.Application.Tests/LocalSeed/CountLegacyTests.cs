using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.LocalSeed;

/// <summary>AC-89 — the counts of the older records: known numbers, nothing but numbers, and an unchanged database.</summary>
[Collection(HcmHostCollection.Name)]
public sealed partial class CountLegacyTests(HcmReplicaSetFixture mongo)
{
    private const string Database = "hcm_tmp_count_legacy";
    private static readonly Dictionary<string, string?> NoKeys = [];

    private readonly string _first = Guid.NewGuid().ToString("D");
    private readonly string _second = Guid.NewGuid().ToString("D");

    [Fact]
    public async Task Every_count_is_the_known_one_and_the_database_stays_as_it_was()
    {
        // The records of today, which no row counts, come from the service's own repositories.
        await using (var service = new HcmApiFactory(mongo.ConnectionString, Database))
        {
            var caller = service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
            var (id, etag) = await caller.OpenAsync();
            await caller.PatchAsync(id, etag, new { idempotencyKey = "p", dateOfBirth = "1990-03-12", personalEmail = "yapay@example.test", mobilePhone = "+90 555 000 00 00" });
        }

        var seeded = await LocalSeedRun.StartAsync(mongo.ConnectionString, Database, HcmTestKeys.OfThisRun, "seed", _second);
        Assert.True(seeded.ExitCode == 0, seeded.Errors);

        // Two employees of one tenant with the same number cannot be stored beside the index.
        await Db.GetCollection<BsonDocument>(HcmCollections.Employees).Indexes.DropOneAsync("ux_employee_number");
        await AddAsync(HcmCollections.DraftSessions,
            Record(_first, "Steps", new BsonDocument("profile", new BsonDocument("Payload", new BsonDocument("legalFirstName", "Yapay")))),
            Record(_first, "DateOfBirth", new BsonDocument { { "Year", 1990 }, { "Month", 3 }, { "Day", 12 } }),
            Record(_first, "PersonalEmail", "yapay@example.test"),
            Record(_second, "MobilePhone", "+90 555 000 00 00"));
        await AddAsync(HcmCollections.Employees,
            Numbered(_first, "E-1", "DateOfBirth", new BsonDocument { { "Year", 1990 }, { "Month", 3 }, { "Day", 12 } }),
            Numbered(_first, "E-1", "PersonalEmail", "yapay@example.test"),
            Numbered(_second, "E-1", "Phone", "+90 555 000 00 00"),
            Numbered(_second, "E-2", "Phone", string.Empty),
            Numbered(_first, "E-3", "EmployeeStatus", "active"));
        await AddAsync(HcmCollections.ChangeHistory,
            Change("DateOfBirth", "1990-03-12", BsonNull.Value),
            Change("PersonalEmail", BsonNull.Value, "yapay@example.test"),
            Change("Phone", "+90 555 000 00 00", BsonNull.Value),
            Change("LegalFirstName", "Yapay", "Başka"));
        await AddAsync(HcmCollections.EmploymentRecords,
            Record(_first, "EmploymentStatus", "active"),
            Record(_first, "EmploymentStatus", "leave"),
            Record(_first, "EmploymentStatus", "suspended"),
            Record(_first, "EmploymentStatus", "terminated"));
        var before = await ContentAsync();

        var run = await LocalSeedRun.StartAsync(mongo.ConnectionString, Database, NoKeys, "count-legacy");

        Assert.True(run.ExitCode == 0, run.Errors);
        Assert.Equal(
            [
                "older_drafts: total=5 tenants=2",
                "older_drafts_with_filled_steps: total=1 tenants=1",
                "older_employees: total=2 tenants=2",
                "drafts_with_clear_date_of_birth: total=1 tenants=1",
                "drafts_with_clear_personal_email: total=1 tenants=1",
                "drafts_with_clear_mobile_phone: total=1 tenants=1",
                "employees_with_clear_date_of_birth: total=1 tenants=1",
                "employees_with_clear_personal_email: total=1 tenants=1",
                "employees_with_clear_phone: total=1 tenants=1",
                "history_with_clear_date_of_birth: total=1 tenants=1",
                "history_with_clear_personal_email: total=1 tenants=1",
                "history_with_clear_phone: total=1 tenants=1",
                "repeated_employee_numbers: total=1 tenants=1",
                "older_employments: total=5 tenants=2",
                "older_employments_active: total=2 tenants=2",
                "older_employments_leave: total=1 tenants=1",
                "older_employments_suspended: total=1 tenants=1"
            ],
            run.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        Assert.All(run.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries), line => Assert.Matches(CountLine(), line.Trim()));
        Assert.Equal(before, await ContentAsync());
    }

    [Fact]
    public async Task The_query_file_holds_only_steps_that_read()
    {
        var rows = JsonNode.Parse(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "count-legacy.json")))!.AsArray();

        Assert.NotEmpty(rows);
        foreach (var row in rows)
        {
            Assert.Equal(["name", "collection", "pipeline"], row!.AsObject().Select(part => part.Key));
            Assert.All(row["pipeline"]!.AsArray(), step => Assert.Contains(Assert.Single(step!.AsObject()).Key, new[] { "$match", "$project", "$group" }));
            foreach (var writing in new[] { "$out", "$merge", "$function", "$where", "$accumulator" })
            {
                Assert.DoesNotContain($"\"{writing}\"", row.ToJsonString(JsonSerializerOptions.Default), StringComparison.Ordinal);
            }
        }
    }

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private Task AddAsync(string collection, params BsonDocument[] records)
        => Db.GetCollection<BsonDocument>(collection).InsertManyAsync(records);

    private static BsonDocument Record(string tenant, string field, BsonValue value)
        => new() { { "_id", Guid.NewGuid().ToString("D") }, { "TenantId", tenant }, { "IsDeleted", false }, { field, value } };

    private static BsonDocument Numbered(string tenant, string number, string field, BsonValue value)
        => Record(tenant, field, value).Add("EmployeeNumber", number);

    private BsonDocument Change(string field, BsonValue oldValue, BsonValue newValue)
        => Record(_first, "Changes", new BsonArray { new BsonDocument { { "Field", field }, { "OldValue", oldValue }, { "NewValue", newValue } } });

    /// <summary>Every document and every index of the database, as text.</summary>
    private async Task<IReadOnlyList<string>> ContentAsync()
    {
        var content = new List<string>();
        foreach (var name in (await (await Db.ListCollectionNamesAsync()).ToListAsync()).Order(StringComparer.Ordinal))
        {
            var collection = Db.GetCollection<BsonDocument>(name);
            content.AddRange((await collection.Find(new BsonDocument()).Sort("{_id:1}").ToListAsync()).Select(document => $"{name} {document.ToJson()}"));
            content.AddRange((await (await collection.Indexes.ListAsync()).ToListAsync()).Select(index => $"{name} index {index.ToJson()}"));
        }

        return content;
    }

    [GeneratedRegex("^[a-z_]+: total=[0-9]+ tenants=[0-9]+$", RegexOptions.CultureInvariant)]
    private static partial Regex CountLine();
}
