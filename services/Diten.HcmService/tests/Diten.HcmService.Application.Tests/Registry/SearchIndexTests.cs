using System.Collections.Concurrent;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Events;
using Xunit;
using Xunit.Abstractions;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>
/// AC-99 — each search by an id reads the matching records through its own index, not all records of the tenant. The command the
/// repository sends is listened to and explained, so the condition measured here is the one that runs.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class SearchIndexTests(HcmReplicaSetFixture mongo, ITestOutputHelper output) : IAsyncLifetime
{
    private const string DatabaseName = "hcm_search_index";
    private const int Unrelated = 250;

    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Other = Guid.NewGuid();
    private static readonly Guid Person = Guid.NewGuid();
    private static readonly Guid Employee = Guid.NewGuid();
    private static readonly Guid Position = Guid.NewGuid();
    private static readonly Guid Owner = Guid.NewGuid();
    private const string KeyHash = "the-key-that-is-looked-for";

    private readonly ConcurrentQueue<BsonDocument> _sent = new();

    private IMongoDatabase Db => mongo.Client.GetDatabase(DatabaseName);

    public async Task InitializeAsync()
    {
        await mongo.Client.DropDatabaseAsync(DatabaseName);
        await HcmDatabase.InitializeAsync(mongo.ConnectionString, DatabaseName, HcmTestKeys.Ring("k1", "k1"));

        // Two that match, one of them closed or without the newer marks; a deleted one with the same id; many others.
        await InsertAsync(HcmCollections.EmploymentRecords,
            [Employment(Tenant, Employee, Position, open: true), Employment(Tenant, Employee, Position, open: null), Employment(Tenant, Employee, Position, open: false, deleted: true)],
            tenant => Employment(tenant, Guid.NewGuid(), Guid.NewGuid(), open: true),
            Employment(Other, Employee, Position, open: true));
        await InsertAsync(HcmCollections.Employees,
            [EmployeeOf(Tenant, Person), EmployeeOf(Tenant, Person), EmployeeOf(Tenant, Person, deleted: true)],
            tenant => EmployeeOf(tenant, Guid.NewGuid()),
            EmployeeOf(Other, Person));
        await InsertAsync(HcmCollections.DraftSessions,
            [
                Draft(Tenant, Employee, null, open: true), Draft(Tenant, Employee, null, open: null), Draft(Tenant, Employee, null, open: null, deleted: true),
                Draft(Tenant, null, Person, open: true), Draft(Tenant, null, Person, open: null), Draft(Tenant, null, Person, open: null, deleted: true),
                Draft(Tenant, null, null, open: true, owner: Owner, key: KeyHash)
            ],
            // The owner of the repeated key has many requests, so that finding them by the owner alone is not enough.
            tenant => Draft(tenant, Guid.NewGuid(), Guid.NewGuid(), open: true, owner: Owner),
            Draft(Other, Employee, Person, open: true),
            Draft(Other, null, null, open: true, owner: Owner, key: KeyHash));
    }

    public Task DisposeAsync() => mongo.Client.DropDatabaseAsync(DatabaseName);

    [Fact]
    public Task The_employments_of_employees_are_read_through_their_index()
        => AssertPlanAsync(
            async () => Assert.Equal(2, (await Employees().ListEmploymentsAsync(Tenant, [Employee], CancellationToken.None)).Count),
            HcmCollections.EmploymentRecords, 2, ("ix_employment_employee", "EmployeeId"));

    [Fact]
    public Task The_employments_of_positions_are_read_through_their_index()
        => AssertPlanAsync(
            async () => Assert.Equal([Position], await Employees().ListHeldPositionsAsync(Tenant, [Position], CancellationToken.None)),
            HcmCollections.EmploymentRecords, 2, ("ix_employment_position", "PositionId"));

    [Fact]
    public Task The_employees_of_persons_are_read_through_their_index()
        => AssertPlanAsync(
            async () => Assert.Equal(2, (await Employees().ListByPersonIdsAsync(Tenant, [Person], CancellationToken.None)).Count),
            HcmCollections.Employees, 2, ("ix_employee_person", "PersonId"));

    [Fact]
    public Task The_requests_linked_to_an_employee_or_a_person_are_read_through_both_indexes()
        => AssertPlanAsync(
            async () => Assert.Equal(4, (await Drafts().ListOpenLinkedAsync(Tenant, Guid.NewGuid(), [Employee], [Person], CancellationToken.None)).Count),
            HcmCollections.DraftSessions, 4, ("ix_draft_linked_employee", "LinkedEmployeeId"), ("ix_draft_linked_person", "LinkedPersonId"));

    /// <summary>With a key that is new, which is every ordinary creation, nothing is read at all.</summary>
    [Theory]
    [InlineData(KeyHash, 1)]
    [InlineData("a-key-nobody-used", 0)]
    public Task The_request_of_a_repeated_key_is_read_through_the_unique_index(string key, int matching)
        => AssertPlanAsync(
            async () => Assert.Equal(matching == 1, await Drafts().GetByCreateIdempotencyKeyAsync(Tenant, Owner, key, CancellationToken.None) is not null),
            HcmCollections.DraftSessions, matching, ("ux_draft_owner_create_key", "OwnerUserId"), ("ux_draft_owner_create_key", "CreateIdempotencyKeyHash"));

    [Fact]
    public async Task A_key_of_another_owner_or_another_tenant_is_not_found()
    {
        var own = await Drafts().GetByCreateIdempotencyKeyAsync(Tenant, Owner, KeyHash, CancellationToken.None);
        Assert.Equal((Tenant, Owner), (own!.TenantId, own.OwnerUserId));

        Assert.Null(await Drafts().GetByCreateIdempotencyKeyAsync(Tenant, Guid.NewGuid(), KeyHash, CancellationToken.None));
        Assert.Null(await Drafts().GetByCreateIdempotencyKeyAsync(Guid.NewGuid(), Owner, KeyHash, CancellationToken.None));
        var theirs = await Drafts().GetByCreateIdempotencyKeyAsync(Other, Owner, KeyHash, CancellationToken.None);
        Assert.Equal(Other, theirs!.TenantId);
    }

    private async Task AssertPlanAsync(Func<Task> search, string collection, int matching, params (string Index, string Field)[] expected)
    {
        await search();
        var sent = Assert.Single(_sent);
        Assert.Equal(collection, sent["find"].AsString);
        var command = new BsonDocument(sent.Elements.Where(element => element.Name is "find" or "filter" or "projection" or "sort" or "limit"));

        var explained = await Db.RunCommandAsync<BsonDocument>(new BsonDocument { { "explain", command }, { "verbosity", "executionStats" } });

        var plan = Documents(explained["queryPlanner"]["winningPlan"]).ToArray();
        var scans = plan.Where(stage => stage.GetValue("stage", "") == "IXSCAN").ToArray();
        var read = explained["executionStats"]["totalDocsExamined"].ToInt64();
        output.WriteLine($"{collection}: {string.Join(" + ", scans.Select(scan => $"{scan["indexName"]} {scan["indexBounds"]}"))}; records read: {read}");

        Assert.DoesNotContain(plan, stage => stage.GetValue("stage", "") == "COLLSCAN");
        Assert.Equal(expected.Select(item => item.Index).Distinct().Order(StringComparer.Ordinal), scans.Select(scan => scan["indexName"].AsString).Order(StringComparer.Ordinal));
        foreach (var (index, field) in expected)
        {
            var bounds = scans.Single(scan => scan["indexName"] == index)["indexBounds"];
            Assert.All(new[] { "TenantId", field }, name => Assert.DoesNotContain(bounds[name].AsBsonArray, bound => bound.AsString.Contains("MinKey", StringComparison.Ordinal)));
        }

        Assert.Equal(matching, read);
    }

    private static IEnumerable<BsonDocument> Documents(BsonValue value)
        => value switch
        {
            BsonDocument document => document.Elements.SelectMany(element => Documents(element.Value)).Prepend(document),
            BsonArray array => array.SelectMany(Documents),
            _ => []
        };

    private EmployeeRepository Employees() => new(Listened(), new HcmSessionContext());

    private EmployeeDraftSessionRepository Drafts() => new(Listened(), new HcmSessionContext());

    /// <summary>The same database through a client that keeps the searches it sends.</summary>
    private IMongoDatabase Listened()
    {
        var settings = MongoClientSettings.FromConnectionString(mongo.ConnectionString);
        settings.ClusterConfigurator = cluster => cluster.Subscribe<CommandStartedEvent>(started =>
        {
            if (started.CommandName == "find")
            {
                _sent.Enqueue(started.Command.DeepClone().AsBsonDocument);
            }
        });
        return new MongoClient(settings).GetDatabase(DatabaseName);
    }

    private Task InsertAsync(string collection, BsonDocument[] looked, Func<Guid, BsonDocument> unrelated, params BsonDocument[] ofTheOtherTenant)
        => Db.GetCollection<BsonDocument>(collection).InsertManyAsync(
            [.. looked, .. ofTheOtherTenant, .. Enumerable.Range(0, Unrelated).Select(_ => unrelated(Tenant)), .. Enumerable.Range(0, Unrelated).Select(_ => unrelated(Other))]);

    private static BsonDocument Record(Guid tenant, bool deleted)
        => new() { { "_id", Text(Guid.NewGuid()) }, { "TenantId", Text(tenant) }, { "IsDeleted", deleted }, { "Version", 1 } };

    private static BsonDocument Employment(Guid tenant, Guid employee, Guid position, bool? open, bool deleted = false)
    {
        var record = Record(tenant, deleted);
        record.Add("EmployeeId", Text(employee));
        record.Add("PositionId", Text(position));
        // An older record has no open mark; its state says that it is current.
        record.Add("EmploymentStatus", open is null ? EmploymentStatuses.LegacyActive : open.Value ? EmploymentStatuses.Active : EmploymentStatuses.Cancelled);
        return Marked(record, open);
    }

    private static BsonDocument EmployeeOf(Guid tenant, Guid person, bool deleted = false)
    {
        var record = Record(tenant, deleted);
        record.Add("PersonId", Text(person));
        record.Add("EmployeeNumber", Guid.NewGuid().ToString("N"));
        return record;
    }

    private static BsonDocument Draft(Guid tenant, Guid? employee, Guid? person, bool? open, bool deleted = false, Guid? owner = null, string? key = null)
    {
        var record = Record(tenant, deleted);
        record.Add("OwnerUserId", Text(owner ?? Guid.NewGuid()));
        record.Add("CreateIdempotencyKeyHash", key ?? Guid.NewGuid().ToString("N"));
        record.Add("RequestStatus", nameof(EmployeeDraftRequestStatus.Draft));
        if (employee is { } employeeId)
        {
            record.Add("LinkedEmployeeId", Text(employeeId));
        }

        // The driver stores an empty person as null.
        record.Add("LinkedPersonId", person is { } personId ? Text(personId) : BsonNull.Value);
        return Marked(record, open);
    }

    private static BsonDocument Marked(BsonDocument record, bool? open)
    {
        if (open is { } mark)
        {
            record.Add("IsOpen", mark);
        }

        return record;
    }

    private static string Text(Guid id) => id.ToString("D");
}
