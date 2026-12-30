using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.LocalSeed;

/// <summary>The tool writes only to a temporary database on this computer, and what it writes is what the service reads.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class LocalSeedToolTests(HcmReplicaSetFixture mongo)
{
    private static readonly Dictionary<string, string?> NoKeys = [];

    [Theory]
    [InlineData("mongodb://db.example.test:27022", "hcm_tmp_refused")]
    [InlineData("mongodb://127.0.0.1:27022,db.example.test:27022/?replicaSet=rs", "hcm_tmp_refused")]
    [InlineData("mongodb+srv://db.example.test", "hcm_tmp_refused")]
    [InlineData("not an address", "hcm_tmp_refused")]
    [InlineData("mongodb://127.0.0.1:27022", "DitenERP")]
    [InlineData("mongodb://127.0.0.1:27022", "hcm_tmp_")]
    [InlineData("mongodb://127.0.0.1:27022", "")]
    public async Task Any_other_address_or_database_name_is_refused(string connectionString, string database)
    {
        foreach (var arguments in new string[][] { ["seed", Guid.NewGuid().ToString()], ["count-legacy"] })
        {
            var run = await LocalSeedRun.StartAsync(connectionString, database, NoKeys, arguments);

            Assert.Equal(1, run.ExitCode);
            Assert.Contains("The setting 'Mongo:", run.Errors, StringComparison.Ordinal);
            Assert.DoesNotContain("db.example.test", run.Errors + run.Output, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Without_the_keys_of_the_service_nothing_is_written()
    {
        const string name = "hcm_tmp_no_keys";

        var run = await LocalSeedRun.StartAsync(mongo.ConnectionString, name, NoKeys, "seed", Guid.NewGuid().ToString());

        Assert.Equal(1, run.ExitCode);
        Assert.Contains("Hcm:EmployeeProtection:EncryptionKeys", run.Errors, StringComparison.Ordinal);
        Assert.Equal(0, await Employees(name).CountDocumentsAsync(new BsonDocument()));
    }

    [Fact]
    public async Task The_service_starts_on_the_written_records_and_lists_them()
    {
        const string name = "hcm_tmp_seeded";
        var tenant = Guid.NewGuid();

        var run = await LocalSeedRun.StartAsync(mongo.ConnectionString, name, HcmTestKeys.OfThisRun, "seed", tenant.ToString());
        Assert.True(run.ExitCode == 0, run.Errors);

        await using var service = new HcmApiFactory(mongo.ConnectionString, name);
        var caller = service.Caller(tenant, null, "mod0251.employee.search", "mod0251.employee.read-tenant-wide");
        var list = await caller.GetAsync("/api/v1/hcm/employees?length=50");
        Assert.Equal(HttpStatusCode.OK, list.Status);
        var rows = list.Data.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(
            ["", "", "", "LS-0001", "LS-0002", "LS-0003", "LS-0004", "LS-0005", "LS-ESKI-0001"],
            rows.Select(row => row.GetProperty("employeeNumber").GetString()).Order(StringComparer.Ordinal));
        Assert.Equal(
            ["Active", "Active", "Active", "Cancelled", "Cancelled", "Draft", "Draft", "PendingApproval", "PendingStart"],
            rows.Select(row => row.GetProperty("status").GetString()).Order(StringComparer.Ordinal));
        var cancelled = await caller.GetAsync("/api/v1/hcm/employees?status=Cancelled");
        Assert.Equal(3, cancelled.Data.GetProperty("items").GetArrayLength());

        var again = await LocalSeedRun.StartAsync(mongo.ConnectionString, name, HcmTestKeys.OfThisRun, "seed", tenant.ToString());
        Assert.Equal(1, again.ExitCode);
        Assert.Equal(6, await Employees(name).CountDocumentsAsync(new BsonDocument()));
    }

    private IMongoCollection<BsonDocument> Employees(string database)
        => mongo.Client.GetDatabase(database).GetCollection<BsonDocument>(HcmCollections.Employees);
}
