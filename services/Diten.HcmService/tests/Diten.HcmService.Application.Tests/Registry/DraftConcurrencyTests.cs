using System.Net;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>Ek-3 — two requests at once: one of them holds, none ends in an error of the service, one row says what happened.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftConcurrencyTests(HcmReplicaSetFixture mongo)
{
    private const string View = "mod0251.employee.view";
    private const string Updated = "hcm.employee-draft.updated";
    private const string Decided = "hcm.employee-draft.similar-person-decided";
    private const string Cancelled = "hcm.employee-draft.cancelled";
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, View, Wide];

    private static HcmCaller Me(RegistryWorld world) => world.Caller(Owner);

    /// <summary>The token of an owner of the process: cancelling asks for an e-mail in it.</summary>
    private static HcmCaller Canceller(RegistryWorld world)
        => new(world.Service.CreateClient(), HcmTestToken.Create(world.Service.SigningKey,
        [
            new("sub", world.User.ToString("D")),
            new("tenant_id", world.Tenant.ToString("D")),
            new("email", "iptal.eden@example.test"),
            new("permission", HcmDrafts.DraftPermission),
            new("permission", Wide)
        ]));

    private static async Task<(Guid Id, string ETag)> OpenAsync(RegistryWorld world, string key = "open")
    {
        var (id, eTag) = await Me(world).OpenAsync(key);
        var saved = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = $"fill-{key}", legalFirstName = "Yapay", legalLastName = "Aday" });
        Assert.True(saved.Status == HttpStatusCode.OK, $"{saved.Status}: {saved.Body}");
        return (id, saved.Data.GetProperty("eTag").GetString()!);
    }

    private static Task<HcmResult> DecideAsync(RegistryWorld world, Guid draftId, string eTag, Guid chosen, Guid[] seen, string key = "decide")
        => Me(world).SendAsync(
            HttpMethod.Post,
            $"{HcmDrafts.PathOf(draftId)}/similar-person-decision",
            new { idempotencyKey = key, decision = "SamePerson", candidateKey = chosen, seenCandidateKeys = seen },
            eTag);

    private static async Task<Guid[]> SeenAsync(RegistryWorld world, Guid draftId)
        => (await Me(world).GetAsync($"{HcmDrafts.PathOf(draftId)}/check")).Data.GetProperty("candidates")
            .EnumerateArray().Select(candidate => candidate.GetProperty("key").GetGuid()).ToArray();

    private static async Task<(int History, int Audit)> RowsAsync(RegistryWorld world, string eventName)
        => ((int)await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
                .CountDocumentsAsync(new BsonDocument { { "TenantId", world.Tenant.ToString("D") }, { "EventCode", eventName } }),
            (await world.Db.AuditRowsAsync(world.Tenant)).Count(row => row.IsSuccess() && row["EventName"].AsString == eventName));

    /// <summary>Runs the other request after this one has read the draft and before it writes.</summary>
    private static Func<HcmResult> Between(RegistryWorld world, Func<Task<HcmResult>> other, bool insideTheUnitOfWork = false)
    {
        HcmResult? answer = null;
        void Run() => answer = Task.Run(other).GetAwaiter().GetResult();
        world.ServiceProtector.BeforeNextOpen = insideTheUnitOfWork
            ? () => world.ServiceProtector.BeforeNextOpen = Run
            : Run;
        return () => Assert.IsType<HcmResult>(answer);
    }

    [Fact]
    public async Task A_cancellation_in_the_middle_of_an_edit_wins_and_the_edit_leaves_nothing()
    {
        await using var world = new RegistryWorld(mongo, "hcm_cc_cancel");
        var (id, eTag) = await OpenAsync(world);
        var before = await RowsAsync(world, Updated);

        var other = Between(world, () => Canceller(world).SendAsync(
            HttpMethod.Post, $"{HcmDrafts.PathOf(id)}/cancel", new { idempotencyKey = "c", reason = "Yanlış kayıt" }, eTag));
        var edit = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = "e", workerType = "intern" });

        Assert.True(other().Status == HttpStatusCode.OK, $"{other().Status}: {other().Body}");
        Assert.True(edit.Status == HttpStatusCode.Conflict, $"{edit.Status}: {edit.Body}");
        Assert.Equal((1, 1), await RowsAsync(world, Cancelled));
        Assert.Equal(before, await RowsAsync(world, Updated));
    }

    [Fact]
    public async Task Of_two_edits_of_one_version_only_one_is_kept()
    {
        await using var world = new RegistryWorld(mongo, "hcm_cc_edit");
        var (id, eTag) = await OpenAsync(world);
        var (history, audit) = await RowsAsync(world, Updated);

        var other = Between(world, () => Me(world).PatchAsync(id, eTag, new { idempotencyKey = "second", workerType = "permanent" }));
        var edit = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = "first", workerType = "intern" });

        Assert.True(other().Status == HttpStatusCode.OK, $"{other().Status}: {other().Body}");
        Assert.True(edit.Status == HttpStatusCode.Conflict, $"{edit.Status}: {edit.Body}");
        Assert.Equal("permanent", (await world.RawAsync(HcmCollections.DraftSessions, id))["WorkerType"].AsString);
        Assert.Equal((history + 1, audit + 1), await RowsAsync(world, Updated));
    }

    [Fact]
    public async Task The_same_decision_twice_at_once_is_taken_once()
    {
        await using var world = new RegistryWorld(mongo, "hcm_cc_decide");
        var person = Guid.NewGuid();
        world.Directory.Add("Yapay Aday", "Active", person);
        var (id, eTag) = await OpenAsync(world);
        var seen = await SeenAsync(world, id);

        var other = Between(world, () => DecideAsync(world, id, eTag, person, seen), insideTheUnitOfWork: true);
        var first = await DecideAsync(world, id, eTag, person, seen);

        Assert.True(other().Status == HttpStatusCode.OK, $"{other().Status}: {other().Body}");
        Assert.True(first.Status == HttpStatusCode.OK, $"{first.Status}: {first.Body}");
        Assert.Equal((1, 1), await RowsAsync(world, Decided));
    }

    [Fact]
    public async Task Two_drafts_cannot_take_one_person_at_once()
    {
        await using var world = new RegistryWorld(mongo, "hcm_cc_person");
        var person = Guid.NewGuid();
        world.Directory.Add("Yapay Aday", "Active", person);
        var mine = await OpenAsync(world, "one");
        var theirs = await OpenAsync(world, "two");
        var seenByMine = await SeenAsync(world, mine.Id);
        var seenByTheirs = await SeenAsync(world, theirs.Id);

        var other = Between(world, () => DecideAsync(world, theirs.Id, theirs.ETag, person, seenByTheirs, "two"), insideTheUnitOfWork: true);
        var first = await DecideAsync(world, mine.Id, mine.ETag, person, seenByMine, "one");

        Assert.True(other().Status == HttpStatusCode.OK, $"{other().Status}: {other().Body}");
        Assert.True(first.Status == HttpStatusCode.Conflict, $"{first.Status}: {first.Body}");
        var linked = await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
            .CountDocumentsAsync(new BsonDocument { { "TenantId", world.Tenant.ToString("D") }, { "LinkedPersonId", person.ToString("D") } });
        Assert.Equal(1, linked);
        Assert.Equal((1, 1), await RowsAsync(world, Decided));
    }

    [Fact]
    public async Task Two_drafts_cannot_take_one_employee_without_a_person_at_once()
    {
        await using var world = new RegistryWorld(mongo, "hcm_cc_employee");
        var employee = (await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", status: Diten.HcmService.Domain.Entities.EmploymentStatuses.Cancelled,
            workEmail: "is.adresi@example.test")).Employee;
        await world.Db.GetCollection<BsonDocument>(HcmCollections.Employees)
            .UpdateOneAsync(new BsonDocument("_id", employee.Id.ToString("D")), new BsonDocument("$set", new BsonDocument("PersonId", Guid.Empty.ToString("D"))));
        var mine = await WithEmailAsync(world, await OpenAsync(world, "one"), "one");
        var theirs = await WithEmailAsync(world, await OpenAsync(world, "two"), "two");
        var seenByMine = await SeenAsync(world, mine.Id);
        var seenByTheirs = await SeenAsync(world, theirs.Id);

        var other = Between(world, () => DecideAsync(world, theirs.Id, theirs.ETag, employee.Id, seenByTheirs, "two"), insideTheUnitOfWork: true);
        var first = await DecideAsync(world, mine.Id, mine.ETag, employee.Id, seenByMine, "one");

        Assert.True(other().Status == HttpStatusCode.OK, $"{other().Status}: {other().Body}");
        Assert.True(first.Status == HttpStatusCode.Conflict, $"{first.Status}: {first.Body}");
        var linked = await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
            .CountDocumentsAsync(new BsonDocument { { "TenantId", world.Tenant.ToString("D") }, { "LinkedEmployeeId", employee.Id.ToString("D") } });
        Assert.Equal(1, linked);
        Assert.Equal((1, 1), await RowsAsync(world, Decided));
    }

    private static async Task<(Guid Id, string ETag)> WithEmailAsync(RegistryWorld world, (Guid Id, string ETag) draft, string key)
    {
        var saved = await Me(world).PatchAsync(draft.Id, draft.ETag, new { idempotencyKey = $"mail-{key}", workEmail = "is.adresi@example.test" });
        Assert.True(saved.Status == HttpStatusCode.OK, $"{saved.Status}: {saved.Body}");
        return (draft.Id, saved.Data.GetProperty("eTag").GetString()!);
    }
}
