using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.DecisionDesk;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-107 — the same person who is already employed or has an open request: said, not linked, and asked again when that ends.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftOpenPersonTests(HcmReplicaSetFixture mongo)
{
    private const string Employed = "samePersonAlreadyEmployed";
    private const string Requested = "samePersonOpenRequest";

    /// <summary>A candidate who is not free, and what ends that.</summary>
    private static async Task<(Guid Key, Func<Task> End)> TakenAsync(RegistryWorld world, string kind)
    {
        Task EndEmploymentAsync(EmploymentRecord record) => world.Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).UpdateOneAsync(
            new BsonDocument("_id", record.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument { { "EmploymentStatus", EmploymentStatuses.Cancelled }, { "IsOpen", false } }));
        // What a cancellation leaves: the request also gives the person's one open place back.
        Task CancelAsync(Guid draftId) => world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", draftId.ToString("D")),
            new BsonDocument("$set", new BsonDocument { { "RequestStatus", "Cancelled" }, { "IsOpen", false } }));
        async Task<EmployeeDraftSession> RequestOfAsync(Guid? employee)
        {
            var request = await world.AddDraftAsync("Başka", "İstek", owner: Guid.NewGuid());
            // Not a candidate itself: found by the link only.
            await world.SetRawAsync(HcmCollections.DraftSessions, request.Id, "WorkEmail", "baska@example.test");
            await world.SetRawAsync(HcmCollections.DraftSessions, request.Id, "LinkedEmployeeId", employee!.Value.ToString("D"));
            return request;
        }

        switch (kind)
        {
            case "active" or "pending":
                var (employee, record) = await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", workEmail: WorkEmail,
                    status: kind == "active" ? EmploymentStatuses.Active : EmploymentStatuses.Pending);
                return (employee.Id, () => EndEmploymentAsync(record));
            case "both":
                var (person, open) = await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", workEmail: WorkEmail);
                var second = await RequestOfAsync(person.Id);
                return (person.Id, async () =>
                {
                    await EndEmploymentAsync(open);
                    await CancelAsync(second.Id);
                });
            case "former-with-request":
                var former = await FormerAsync(world);
                var linked = await RequestOfAsync(former.Id);
                return (former.Id, () => CancelAsync(linked.Id));
            default:
                var request = await world.AddDraftAsync("Eski", "Çalışan", owner: Guid.NewGuid());
                return (request.Id, () => CancelAsync(request.Id));
        }
    }

    [Theory]
    [InlineData("active", Employed)]
    [InlineData("pending", Employed)]
    [InlineData("both", Employed)]
    [InlineData("former-with-request", Requested)]
    [InlineData("request", Requested)]
    public async Task Who_is_not_free_is_said_and_the_draft_is_neither_linked_nor_ready(string kind, string state)
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_person");
        var (key, end) = await TakenAsync(world, kind);
        var desk = await OpenAsync(world);

        var draft = await desk.DecideAsync(key);

        Assert.Equal(state, JsonNamingPolicy.CamelCase.ConvertName(draft.GetProperty("similarPersonDecision").GetString()!));
        Assert.Equal("Ayşe", draft.GetProperty("legalFirstName").GetString());
        Assert.Equal("1990-01-02", draft.GetProperty("dateOfBirth").GetString());
        Assert.False(draft.GetProperty("nameLocked").GetBoolean());
        var stored = await desk.StoredAsync();
        Assert.True(stored.GetValue("LinkedEmployeeId", BsonNull.Value).IsBsonNull);
        Assert.True(stored.GetValue("LinkedPersonId", BsonNull.Value).IsBsonNull);
        Assert.False(stored.Contains("HasEnteredName"));

        var check = await desk.CheckAsync();
        // Nothing else stands in the way, so only the decision keeps it from being ready.
        Assert.Empty(check.GetProperty("errors").EnumerateArray());
        Assert.Empty(check.GetProperty("missing").EnumerateArray());
        Assert.Empty(check.GetProperty("dependencies").EnumerateArray());
        Assert.False(check.GetProperty("ready").GetBoolean());
        Assert.Equal(state, check.GetProperty("decision").GetProperty("state").GetString());
        Assert.Equal(key, check.GetProperty("decision").GetProperty("candidateKey").GetGuid());

        // The person is free again: the decision is asked for once more, and now the draft can be linked or not.
        await end();
        Assert.Equal("required", await desk.StateAsync());
        Assert.False((await desk.CheckAsync()).GetProperty("ready").GetBoolean());
        if (kind != "request")
        {
            Assert.Equal("SamePerson", (await desk.DecideAsync(key)).GetProperty("similarPersonDecision").GetString());
            Assert.True((await desk.CheckAsync()).GetProperty("ready").GetBoolean());
        }
    }

    [Theory]
    [InlineData("active", Employed)]
    [InlineData("both", Employed)]
    [InlineData("former-with-request", Requested)]
    [InlineData("request", Requested)]
    public async Task The_answer_holds_when_the_person_is_no_candidate_any_more(string kind, string state)
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_gone");
        var (key, end) = await TakenAsync(world, kind);
        var desk = await OpenAsync(world);
        await desk.DecideAsync(key);

        await desk.SaveAsync("workEmail", "yeni.adres@example.test");

        var check = await desk.CheckAsync();
        Assert.Empty(check.GetProperty("candidates").EnumerateArray());
        Assert.Equal(state, check.GetProperty("decision").GetProperty("state").GetString());
        Assert.False(check.GetProperty("ready").GetBoolean());
        await end();
        Assert.Equal("required", await desk.StateAsync());
    }

    [Fact]
    public async Task A_different_person_can_still_be_said_and_takes_the_candidate_away()
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_changed");
        var (key, _) = await TakenAsync(world, "active");
        var desk = await OpenAsync(world);
        await desk.DecideAsync(key);

        var draft = await desk.DecideAsync(null);

        Assert.Equal("DifferentPerson", draft.GetProperty("similarPersonDecision").GetString());
        Assert.False((await desk.StoredAsync()).Contains("SimilarPersonCandidateKey"));
        Assert.True((await desk.CheckAsync()).GetProperty("ready").GetBoolean());
    }

    /// <summary>Two drafts say it of the same person: the one open request a person may have is not touched by either.</summary>
    [Fact]
    public async Task It_does_not_take_the_one_open_request_a_person_may_have()
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_twice");
        var (key, _) = await TakenAsync(world, "active");
        var desk = await OpenAsync(world);
        await desk.DecideAsync(key);
        var other = await OpenAsync(world, key: "second");
        Assert.NotEqual(desk.Id, other.Id);

        Assert.Equal("SamePersonAlreadyEmployed", (await other.DecideAsync(key)).GetProperty("similarPersonDecision").GetString());

        foreach (var decided in new[] { desk, other })
        {
            Assert.Equal(Employed, await decided.StateAsync());
            var stored = await decided.StoredAsync();
            Assert.Equal(key.ToString("D"), stored["SimilarPersonCandidateKey"].AsString);
            Assert.True(stored.GetValue("LinkedEmployeeId", BsonNull.Value).IsBsonNull);
            Assert.True(stored.GetValue("LinkedPersonId", BsonNull.Value).IsBsonNull);
        }
    }

    /// <summary>The kept key is looked up in the caller's tenant only.</summary>
    [Theory]
    [InlineData("employee")]
    [InlineData("request")]
    public async Task The_open_work_of_another_tenants_person_is_not_seen(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_tenant");
        var elsewhere = Guid.NewGuid();
        var key = kind == "employee"
            ? (await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", tenant: elsewhere, workEmail: WorkEmail)).Employee.Id
            : (await world.AddDraftAsync("Eski", "Çalışan", tenant: elsewhere, owner: Guid.NewGuid())).Id;
        var desk = await OpenAsync(world);
        Assert.Empty((await desk.CheckAsync()).GetProperty("candidates").EnumerateArray());
        await world.SetRawAsync(HcmCollections.DraftSessions, desk.Id, "SimilarPersonDecision", "SamePersonAlreadyEmployed");
        await world.SetRawAsync(HcmCollections.DraftSessions, desk.Id, "SimilarPersonCandidateKey", key.ToString("D"));

        Assert.Equal("required", await desk.StateAsync());
    }

    [Theory]
    [InlineData("SamePersonAlreadyEmployed")]
    [InlineData("SamePersonOpenRequest")]
    public async Task The_caller_cannot_say_which_of_the_two_it_is(string decision)
    {
        await using var world = new RegistryWorld(mongo, "hcm_open_word");
        var (key, _) = await TakenAsync(world, "active");
        var desk = await OpenAsync(world);
        var before = await desk.StoredAsync();

        var refused = await world.Caller(Owner).SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(desk.Id)}/similar-person-decision",
            new { idempotencyKey = "word", decision, candidateKey = key, seenCandidateKeys = new[] { key } }, $"\"{before["Version"].AsInt32}\"");

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(before, await desk.StoredAsync());
    }
}
