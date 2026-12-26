using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-7 and AC-8 — a draft does not expire, and every change of it leaves a row that nothing changes afterwards.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftHistoryTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_draft_history";

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);

    [Fact]
    public async Task Every_change_leaves_a_row_with_the_old_and_the_new_value()
    {
        var (tenant, user) = (Guid.NewGuid(), Guid.NewGuid());
        var caller = _service.Caller(tenant, user, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync();
        var first = await caller.PatchAsync(id, etag, new { idempotencyKey = "p1", legalFirstName = "Yapay", plannedStartDate = "2027-01-31" });
        var second = await caller.PatchAsync(id, first.Data.GetProperty("eTag").GetString(), new { idempotencyKey = "p2", legalFirstName = "Örnek", plannedStartDate = (string?)null });
        Assert.Equal(HttpStatusCode.OK, second.Status);

        var rows = await RowsAsync(tenant);
        Assert.Equal(3, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal(id.ToString("D"), row["DraftSessionId"].AsString);
            Assert.Equal(user.ToString("D"), row["ActorUserId"].AsString);
        });
        Assert.Equal(
            ["hcm.employee-draft.created", "hcm.employee-draft.updated", "hcm.employee-draft.updated"],
            rows.Select(row => row["EventCode"].AsString));
        Assert.Equal([("RequestStatus", null, "Draft")], Changes(rows[0]));
        Assert.Equal([("PlannedStartDate", null, "2027-01-31"), ("LegalFirstName", null, "Yapay")], Changes(rows[1]));
        Assert.Equal([("PlannedStartDate", "2027-01-31", null), ("LegalFirstName", "Yapay", "Örnek")], Changes(rows[2]));
    }

    [Fact]
    public async Task A_draft_opened_31_days_ago_is_still_edited()
    {
        var tenant = Guid.NewGuid();
        var caller = _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await caller.OpenAsync();
        var opened = DateTimeOffset.UtcNow.AddDays(-31);
        await Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", id.ToString("D")),
            new BsonDocument("$set", new BsonDocument
            {
                { "CreatedAt", new BsonArray { opened.Ticks, 0 } },
                { "UpdatedAt", new BsonArray { opened.Ticks, 0 } }
            }));

        var edited = await caller.PatchAsync(id, etag, new { idempotencyKey = "late", legalFirstName = "Yapay" });

        Assert.Equal(HttpStatusCode.OK, edited.Status);
        Assert.Equal(opened.Date, edited.Data.GetProperty("createdAt").GetDateTimeOffset().Date);
    }

    /// <summary>The repository can add and read. The renewal of the keys has its own interface and touches only encrypted values.</summary>
    [Fact]
    public void The_history_repository_has_no_member_that_changes_or_deletes()
        => Assert.Equal(
            [nameof(IEmployeeChangeHistoryRepository.AppendAsync), nameof(IEmployeeChangeHistoryRepository.ListByDraftSessionAsync),
             nameof(IEmployeeChangeHistoryRepository.ListPageAsync)],
            typeof(IEmployeeChangeHistoryRepository).GetMethods(BindingFlags.Public | BindingFlags.Instance).Select(method => method.Name).Order());

    /// <summary>
    /// Reads the production source: a file that names the history collection, in either of its two ways, or its record may not
    /// also call a Mongo write that changes or removes. The two files that may are named here with the reason.
    /// </summary>
    [Fact]
    public void No_production_code_changes_or_deletes_a_history_row()
    {
        var source = Path.Combine(RepositoryRoot(), "services", "Diten.HcmService", "src");
        var files = Directory.GetFiles(source, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(file => Regex.IsMatch(File.ReadAllText(file), @"HcmCollections\.ChangeHistory|EmployeeProtectedCollection\.ChangeHistory|IMongoCollection<EmployeeChangeHistory>|hcm_employee_change_history"))
            .ToArray();
        Assert.NotEmpty(files);

        var writers = files
            .Where(file => Regex.IsMatch(File.ReadAllText(file), @"\b(Update|Replace|Delete|FindOneAnd\w+|BulkWrite)(One|Many)?(Async)?\s*[(<]|DropCollection"))
            .Select(Path.GetFileName)
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(AllowedWriters, writers);
    }

    /// <summary>The renewal of the keys: it replaces encrypted values and the name of their key version, through an interface of its own.</summary>
    private static readonly string[] AllowedWriters = ["EmployeeProtectionRenewalRepository.cs"];

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private async Task<List<BsonDocument>> RowsAsync(Guid tenant)
        => await Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("TenantId", tenant.ToString("D")))
            .Sort(HcmOutbox.InsertOrder)
            .ToListAsync();

    private static (string, string?, string?)[] Changes(BsonDocument row)
        => row["Changes"].AsBsonArray.Select(change => (
            change["Field"].AsString,
            change["OldValue"].IsBsonNull ? null : change["OldValue"].AsString,
            change["NewValue"].IsBsonNull ? null : change["NewValue"].AsString)).ToArray();

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AGENTS.md")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("The repository root was not found.");
    }
}
