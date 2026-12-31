using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-22, AC-90, AC-94 and Ek-4 — whether the person being hired is one of the candidates.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftDecisionTests(HcmReplicaSetFixture mongo)
{
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, Wide];
    private static readonly string[] OwnerSeesSensitive = [HcmDrafts.DraftPermission, Wide, Sensitive, History];
    private const string WorkEmail = "is.adresi@example.test";
    private static readonly DateOnly Born = new(1960, 5, 6);

    private static HcmCaller Me(RegistryWorld world) => world.Caller(Owner);

    private static string Code(HcmResult result)
    {
        using var body = JsonDocument.Parse(result.Body);
        return body.RootElement.GetProperty("errors")[0].GetString()!;
    }

    private static async Task<(Guid Id, string ETag)> OpenAsync(RegistryWorld world, object? fields = null)
    {
        var (id, eTag) = await Me(world).OpenAsync();
        var body = fields ?? new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", workEmail = WorkEmail };
        var saved = await Me(world).PatchAsync(id, eTag, body);
        Assert.True(saved.Status == HttpStatusCode.OK, $"{saved.Status}: {saved.Body}");
        return (id, saved.Data.GetProperty("eTag").GetString()!);
    }

    /// <summary>A former employee with the same work e-mail: a candidate that can be chosen.</summary>
    private static async Task<Employee> FormerAsync(RegistryWorld world, DateOnly? born = null, string number = "E-1")
        => (await world.AddEmployeeAsync(number, "Eski", "Çalışan", status: EmploymentStatuses.Cancelled, workEmail: WorkEmail,
            values: new EmployeeSensitiveValues(born ?? Born, "eski@example.test", "+90 555 000 00 09"))).Employee;

    private static async Task<HcmResult> DecideAsync(RegistryWorld world, Guid draftId, string eTag, string decision, Guid? chosen,
        IEnumerable<Guid> seen, string key = "decide", string[]? permissions = null)
        => await world.Caller(permissions ?? Owner).SendAsync(
            HttpMethod.Post,
            $"{HcmDrafts.PathOf(draftId)}/similar-person-decision",
            new { idempotencyKey = key, decision, candidateKey = chosen, seenCandidateKeys = seen.ToArray() },
            eTag);

    private static JsonElement DraftOf(HcmResult result)
    {
        Assert.True(result.Status == HttpStatusCode.OK, $"{result.Status}: {result.Body}");
        return result.Data.GetProperty("draft");
    }

    private static async Task<JsonElement> ReadAsync(RegistryWorld world, Guid draftId, string[]? permissions = null)
        => (await world.Caller(permissions ?? Owner).GetAsync(HcmDrafts.PathOf(draftId))).Data;

    private static Task<BsonDocument> StoredAsync(RegistryWorld world, Guid draftId) => world.RawAsync(HcmCollections.DraftSessions, draftId);

    private static async Task<(BsonDocument Draft, long History, long Audit)> StateAsync(RegistryWorld world, Guid draftId)
        => (await StoredAsync(world, draftId),
            await world.Db.CountAsync(HcmCollections.ChangeHistory, world.Tenant),
            (await world.Db.AuditRowsAsync(world.Tenant)).Count(row => row.IsSuccess() && row["EventName"].AsString == "hcm.employee-draft.similar-person-decided"));

    [Fact]
    public async Task The_same_employee_gives_the_name_and_the_birth_date_sealed_again_for_the_draft()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_same");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id]));

        Assert.Equal("SamePerson", draft.GetProperty("similarPersonDecision").GetString());
        Assert.Equal("Eski", draft.GetProperty("legalFirstName").GetString());
        Assert.True(draft.GetProperty("nameLocked").GetBoolean());
        Assert.True(draft.GetProperty("dateOfBirthLocked").GetBoolean());
        // The owner never wrote that date and may not see sensitive values: it is only said that there is one.
        Assert.True(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        Assert.Equal(JsonValueKind.Null, draft.GetProperty("dateOfBirth").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await ReadAsync(world, id)).GetProperty("dateOfBirth").ValueKind);
        Assert.Equal("1960-05-06", (await ReadAsync(world, id, OwnerSeesSensitive)).GetProperty("dateOfBirth").GetString());

        var stored = await StoredAsync(world, id);
        Assert.Equal(former.Id.ToString("D"), stored["LinkedEmployeeId"].AsString);
        Assert.Equal(former.PersonId.ToString("D"), stored["LinkedPersonId"].AsString);
        Assert.Equal("SamePerson", stored["SimilarPersonDecision"].AsString);
        // The seen candidates speak only for "a different person".
        Assert.False(stored.Contains("SeenCandidateKeys"));
        var theirs = await world.RawAsync(HcmCollections.Employees, former.Id);
        Assert.NotEqual(theirs["Protected"]["DateOfBirth"], stored["Protected"]["DateOfBirth"]);
        Assert.Equal(theirs["Protected"]["DateOfBirthDigest"], stored["Protected"]["DateOfBirthDigest"]);

        var rows = await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("EventCode", "hcm.employee-draft.similar-person-decided")).ToListAsync();
        var fields = Assert.Single(rows)["Changes"].AsBsonArray.Select(change => change["Field"].AsString).ToArray();
        Assert.Contains("SimilarPersonDecision", fields);
        Assert.Contains("DateOfBirth", fields);
        Assert.DoesNotContain("SeenCandidateKeys", fields);
        Assert.DoesNotContain("IsOpen", fields);
        Assert.DoesNotContain("1960-05-06", rows[0].ToJson(), StringComparison.Ordinal);
        Assert.Equal(1, (await StateAsync(world, id)).Audit);
    }

    [Fact]
    public async Task The_owners_own_date_is_not_locked_when_the_record_has_none()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_nodob");
        var (former, _) = await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", status: EmploymentStatuses.Cancelled, workEmail: WorkEmail,
            values: new EmployeeSensitiveValues(null, null, null));
        var (id, eTag) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", workEmail = WorkEmail, dateOfBirth = "1960-05-06" });

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id]));

        Assert.True(draft.GetProperty("nameLocked").GetBoolean());
        Assert.False(draft.GetProperty("dateOfBirthLocked").GetBoolean());
        Assert.False(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        Assert.Equal("1960-05-06", draft.GetProperty("dateOfBirth").GetString());
        var corrected = await Me(world).PatchAsync(id, draft.GetProperty("eTag").GetString()!, new { idempotencyKey = "fix", dateOfBirth = "1961-05-06" });
        Assert.True(corrected.Status == HttpStatusCode.OK, corrected.Body);
    }

    [Fact]
    public async Task A_birth_date_the_owner_wrote_is_still_returned_after_the_same_person_decision()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_typed");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", workEmail = WorkEmail, dateOfBirth = "1960-05-06" });

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id]));

        Assert.False(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        Assert.Equal("1960-05-06", draft.GetProperty("dateOfBirth").GetString());
    }

    [Fact]
    public async Task A_locked_field_cannot_be_changed_and_the_others_can()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_locked");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id])).GetProperty("eTag").GetString();
        var before = await StateAsync(world, id);

        foreach (var (field, body) in new (string, object)[]
        {
            ("name", new { idempotencyKey = "n", legalLastName = "Başka" }),
            ("middle", new { idempotencyKey = "m", legalMiddleName = "Ara" }),
            ("birth", new { idempotencyKey = "b", dateOfBirth = "1999-01-01" })
        })
        {
            var refused = await Me(world).PatchAsync(id, next, body);
            Assert.True(refused.Status == HttpStatusCode.Conflict, $"{field}: {refused.Status}");
            Assert.Equal("HCM_CONFLICT", Code(refused));
        }

        Assert.Equal(before, await StateAsync(world, id));
        var other = await Me(world).PatchAsync(id, next, new { idempotencyKey = "w", workerType = "intern", legalLastName = "Çalışan" });
        Assert.True(other.Status == HttpStatusCode.OK, other.Body);
        Assert.True(other.Data.GetProperty("dateOfBirthOnRecord").GetBoolean());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_locked_date_of_birth_is_refused_when_it_is_sent_whatever_it_holds(bool seesSensitive)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_sent");
        var permissions = seesSensitive ? OwnerSeesSensitive : Owner;
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id], permissions: permissions)).GetProperty("eTag").GetString();
        var before = await StateAsync(world, id);

        foreach (var (field, body) in new (string, object)[]
        {
            ("birth, the same", new { idempotencyKey = "s", dateOfBirth = "1960-05-06" }),
            ("birth, another", new { idempotencyKey = "o", dateOfBirth = "1999-01-01" }),
            ("birth, taken away", (object)new { idempotencyKey = "t", dateOfBirth = (string?)null })
        })
        {
            var refused = await world.Caller(permissions).PatchAsync(id, next, body);
            Assert.True(refused.Status == HttpStatusCode.Conflict, $"{field}: {refused.Status}");
            Assert.Equal("HCM_CONFLICT", Code(refused));
        }

        Assert.Equal(before, await StateAsync(world, id));
    }

    [Fact]
    public async Task A_hidden_date_is_refused_when_it_is_sent_also_when_nothing_locks_it()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_hidden_sent");
        var (id, next) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", dateOfBirth = "1960-05-06" });
        // A draft older than the mark: nobody knows whose date it holds, and no link locks it.
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
            .UpdateOneAsync(new BsonDocument("_id", id.ToString("D")), new BsonDocument("$unset", new BsonDocument("DateOfBirthSource", "")));
        Assert.True((await ReadAsync(world, id)).GetProperty("dateOfBirthOnRecord").GetBoolean());
        var before = await StateAsync(world, id);

        foreach (var (key, value) in new[] { ("s", "1960-05-06"), ("o", "1999-01-01") })
        {
            var refused = await Me(world).PatchAsync(id, next, new { idempotencyKey = key, dateOfBirth = value });
            Assert.True(refused.Status == HttpStatusCode.Conflict, $"{value}: {refused.Status}");
        }

        Assert.Equal(before, await StateAsync(world, id));
    }

    [Fact]
    public async Task A_different_person_takes_the_link_away_and_empties_a_birth_date_the_owner_never_wrote()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_back");
        var former = await FormerAsync(world);
        foreach (var permissions in new[] { Owner, OwnerSeesSensitive })
        {
            var (id, eTag) = await OpenAsync(world);
            var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id], permissions: permissions)).GetProperty("eTag").GetString()!;
            var seen = (await world.Caller(permissions).GetAsync($"{HcmDrafts.PathOf(id)}/check")).Data.GetProperty("candidates")
                .EnumerateArray().Select(c => c.GetProperty("key").GetGuid()).ToArray();

            var draft = DraftOf(await DecideAsync(world, id, next, "DifferentPerson", null, seen, "again", permissions));

            Assert.False(draft.GetProperty("nameLocked").GetBoolean());
            Assert.False(draft.GetProperty("dateOfBirthLocked").GetBoolean());
            Assert.Null(draft.GetProperty("dateOfBirth").GetString());
            var stored = await StoredAsync(world, id);
            Assert.False(stored.Contains("LinkedEmployeeId") && !stored["LinkedEmployeeId"].IsBsonNull);
            Assert.False(stored.Contains("LinkedPersonId") && !stored["LinkedPersonId"].IsBsonNull);
            Assert.Equal("DifferentPerson", stored["SimilarPersonDecision"].AsString);
            Assert.Equal(seen.Select(key => key.ToString("D")).Order(), stored["SeenCandidateKeys"].AsBsonArray.Select(key => key.AsString).Order());
            // The second pass must not meet the first request as a candidate.
            await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
                .UpdateOneAsync(new BsonDocument("_id", id.ToString("D")), new BsonDocument("$set", new BsonDocument("RequestStatus", "Cancelled")));
            await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
                .DeleteManyAsync(new BsonDocument("_id", id.ToString("D")));
        }
    }

    private static async Task<Guid[]> CandidatesAsync(RegistryWorld world, Guid draftId, string[] permissions)
        => (await world.Caller(permissions).GetAsync($"{HcmDrafts.PathOf(draftId)}/check")).Data.GetProperty("candidates")
            .EnumerateArray().Select(candidate => candidate.GetProperty("key").GetGuid()).ToArray();

    [Theory]
    [InlineData("directory", false)]
    [InlineData("directory", true)]
    [InlineData("other-employee", false)]
    [InlineData("other-employee", true)]
    [InlineData("employee-without-date", false)]
    [InlineData("employee-without-date", true)]
    [InlineData("same-employee", false)]
    [InlineData("same-employee", true)]
    [InlineData("different", false)]
    [InlineData("different", true)]
    public async Task A_date_taken_from_one_record_does_not_follow_the_next_decision(string target, bool seesSensitive)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_switch");
        var permissions = seesSensitive ? OwnerSeesSensitive : Owner;
        var first = await FormerAsync(world);
        var other = await FormerAsync(world, new DateOnly(1971, 2, 3), "E-2");
        var undated = (await world.AddEmployeeAsync("E-3", "Eski", "Çalışan", status: EmploymentStatuses.Cancelled, workEmail: WorkEmail,
            values: new EmployeeSensitiveValues(null, "tarihsiz@example.test", null))).Employee;
        var listed = Guid.NewGuid();
        world.Directory.Add("Eski Çalışan", "Passive", listed);
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", first.Id,
            await CandidatesAsync(world, id, permissions), permissions: permissions)).GetProperty("eTag").GetString()!;
        Guid? chosen = target switch
        {
            "directory" => listed,
            "other-employee" => other.Id,
            "employee-without-date" => undated.Id,
            "same-employee" => first.Id,
            _ => null
        };

        var decided = await DecideAsync(world, id, next, chosen is null ? "DifferentPerson" : "SamePerson", chosen,
            await CandidatesAsync(world, id, permissions), "again", permissions);

        // Expected: what the caller reads, and whether the answer only says that the record has a date.
        var (date, onRecord) = target switch
        {
            "other-employee" => (seesSensitive ? "1971-02-03" : null, !seesSensitive),
            "same-employee" => (seesSensitive ? "1960-05-06" : null, !seesSensitive),
            _ => ((string?)null, false)
        };
        foreach (var draft in new[] { DraftOf(decided), await ReadAsync(world, id, permissions) })
        {
            Assert.Equal(date, draft.GetProperty("dateOfBirth").GetString());
            Assert.Equal(onRecord, draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        }

        var check = await world.Caller(permissions).GetAsync($"{HcmDrafts.PathOf(id)}/check");
        Assert.DoesNotContain("1960-05-06", check.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("1971-02-03", check.Body, StringComparison.Ordinal);
        if (!seesSensitive)
        {
            Assert.DoesNotContain("1960-05-06", decided.Body, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task A_date_the_owner_wrote_stays_through_a_change_of_decision()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_keep");
        var former = await FormerAsync(world);
        var listed = Guid.NewGuid();
        world.Directory.Add("Eski Çalışan", "Passive", listed);
        var (id, eTag) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", workEmail = WorkEmail, dateOfBirth = "1960-05-06" });
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, await CandidatesAsync(world, id, Owner))).GetProperty("eTag").GetString()!;

        var draft = DraftOf(await DecideAsync(world, id, next, "SamePerson", listed, await CandidatesAsync(world, id, Owner), "again"));

        Assert.Equal("1960-05-06", draft.GetProperty("dateOfBirth").GetString());
        Assert.False(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
    }

    [Fact]
    public async Task A_copied_date_goes_with_the_link_also_for_an_owner_who_saw_it()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_lost");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id], permissions: OwnerSeesSensitive)).GetProperty("eTag").GetString()!;
        DraftOf(await DecideAsync(world, id, next, "DifferentPerson", null, await CandidatesAsync(world, id, OwnerSeesSensitive), "again", OwnerSeesSensitive));

        var draft = await ReadAsync(world, id);

        Assert.Equal(JsonValueKind.Null, draft.GetProperty("dateOfBirth").ValueKind);
        // An empty date is not a hidden one: the owner writes it again.
        Assert.False(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        Assert.False((await StoredAsync(world, id))["Protected"].ToJson().Contains("\"DateOfBirth\" : \"", StringComparison.Ordinal));
    }

    [Fact]
    public async Task A_person_of_the_directory_locks_the_name_only()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_directory");
        var person = Guid.NewGuid();
        world.Directory.Add("Yapay Aday", "Passive", person);
        var (id, eTag) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", dateOfBirth = "1999-01-02" });

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", person, [person]));

        Assert.True(draft.GetProperty("nameLocked").GetBoolean());
        Assert.False(draft.GetProperty("dateOfBirthLocked").GetBoolean());
        Assert.Equal("1999-01-02", draft.GetProperty("dateOfBirth").GetString());
        var stored = await StoredAsync(world, id);
        Assert.Equal(person.ToString("D"), stored["LinkedPersonId"].AsString);
        var changed = await Me(world).PatchAsync(id, draft.GetProperty("eTag").GetString(), new { idempotencyKey = "b", dateOfBirth = "1999-01-03" });
        Assert.True(changed.Status == HttpStatusCode.OK, changed.Body);
    }

    [Theory]
    [InlineData("current", "SamePersonAlreadyEmployed")]
    [InlineData("legacy", "SamePersonAlreadyEmployed")]
    [InlineData("request", "SamePersonOpenRequest")]
    public async Task A_person_with_an_open_employment_or_request_is_decided_on_but_not_linked(string kind, string decision)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_taken");
        Guid chosen;
        if (kind == "request")
        {
            chosen = (await world.AddDraftAsync("Yapay", "Aday", owner: Guid.NewGuid())).Id;
        }
        else
        {
            var (employee, record) = await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", workEmail: WorkEmail);
            chosen = employee.Id;
            if (kind == "legacy")
            {
                await world.Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).UpdateOneAsync(
                    new BsonDocument("_id", record.Id.ToString("D")),
                    new BsonDocument { { "$set", new BsonDocument("EmploymentStatus", "active") }, { "$unset", new BsonDocument("IsOpen", "") } });
            }
        }

        var (id, eTag) = await OpenAsync(world);

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", chosen, [chosen]));

        Assert.Equal(decision, draft.GetProperty("similarPersonDecision").GetString());
        AssertNotTakenOver(draft, await StoredAsync(world, id), chosen);
    }

    /// <summary>The draft keeps its own values and is linked to nobody; only the id of the chosen candidate is kept.</summary>
    private static void AssertNotTakenOver(JsonElement draft, BsonDocument stored, Guid chosen)
    {
        Assert.Equal("Yapay", draft.GetProperty("legalFirstName").GetString());
        Assert.Equal("Aday", draft.GetProperty("legalLastName").GetString());
        Assert.False(draft.GetProperty("nameLocked").GetBoolean());
        Assert.False(draft.GetProperty("dateOfBirthLocked").GetBoolean());
        Assert.False(draft.GetProperty("dateOfBirthOnRecord").GetBoolean());
        Assert.True(stored.GetValue("LinkedEmployeeId", BsonNull.Value).IsBsonNull);
        Assert.True(stored.GetValue("LinkedPersonId", BsonNull.Value).IsBsonNull);
        Assert.Equal(chosen.ToString("D"), stored["SimilarPersonCandidateKey"].AsString);
        Assert.False(stored.Contains("SeenCandidateKeys"));
    }

    [Fact]
    public async Task A_list_that_changed_is_answered_with_the_list_there_is_now_and_nothing_is_written()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_list");
        var first = await FormerAsync(world);
        var second = await FormerAsync(world, new DateOnly(1970, 1, 1), "E-2");
        var (id, eTag) = await OpenAsync(world);
        var before = await StateAsync(world, id);

        var refused = await DecideAsync(world, id, eTag, "DifferentPerson", null, [first.Id]);

        Assert.Equal(HttpStatusCode.Conflict, refused.Status);
        Assert.Equal("HCM_CONFLICT", Code(refused));
        Assert.Equal(
            new[] { first.Id, second.Id }.Order(),
            refused.Data.GetProperty("candidates").EnumerateArray().Select(c => c.GetProperty("key").GetGuid()).Order());
        Assert.DoesNotContain("example.test", refused.Body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("1970", refused.Body, StringComparison.Ordinal);
        Assert.Equal(before, await StateAsync(world, id));
    }

    [Fact]
    public async Task A_different_person_holds_until_an_unseen_candidate_appears()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_holds");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "DifferentPerson", null, [former.Id])).GetProperty("eTag").GetString();

        async Task<string> DecisionAsync()
            => (await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check")).Data.GetProperty("decision").GetProperty("state").GetString()!;

        Assert.Equal("differentPerson", await DecisionAsync());
        // The seen list is stored on the draft; the history says the decision and nothing about who was on the screen.
        var rows = await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("EventCode", "hcm.employee-draft.similar-person-decided")).ToListAsync();
        var fields = Assert.Single(rows)["Changes"].AsBsonArray.Select(change => change["Field"].AsString).ToArray();
        Assert.Equal(["SimilarPersonDecision"], fields);
        Assert.DoesNotContain(former.Id.ToString("D"), rows[0]["Changes"].ToJson(), StringComparison.Ordinal);
        var saved = await Me(world).PatchAsync(id, next, new { idempotencyKey = "w", workerType = "intern" });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        Assert.Equal("differentPerson", await DecisionAsync());

        await FormerAsync(world, new DateOnly(1970, 1, 1), "E-2");
        Assert.Equal("required", await DecisionAsync());
    }

    [Fact]
    public async Task With_a_hundred_and_one_people_of_the_name_all_are_candidates_and_a_decision_makes_the_search_settled()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_101");
        for (var i = 0; i < 101; i++)
        {
            world.Directory.Add("Yapay Aday");
        }

        var (id, eTag) = await OpenAsync(world);
        var keys = world.Directory.People.Select(p => p.Id).ToArray();

        DraftOf(await DecideAsync(world, id, eTag, "DifferentPerson", null, keys));

        var check = await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check");
        Assert.Equal("differentPerson", check.Data.GetProperty("decision").GetProperty("state").GetString());
    }

    [Theory]
    [InlineData("empty")]
    [InlineData("twice")]
    [InlineData("long")]
    [InlineData("unseen")]
    [InlineData("word")]
    public async Task A_list_that_is_not_a_list_of_candidates_is_refused_and_nothing_is_written(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_bad");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var before = await StateAsync(world, id);
        Guid[] seen = kind switch
        {
            "empty" => [former.Id, Guid.Empty],
            "twice" => [former.Id, former.Id],
            "long" => [former.Id, .. Enumerable.Range(0, 3000).Select(_ => Guid.NewGuid())],
            _ => [former.Id]
        };

        var refused = await DecideAsync(world, id, eTag, kind == "word" ? "Maybe" : "SamePerson", kind == "unseen" ? Guid.NewGuid() : former.Id, seen);

        Assert.Equal(HttpStatusCode.BadRequest, refused.Status);
        Assert.Equal(before, await StateAsync(world, id));
    }

    [Theory]
    [InlineData(503, HttpStatusCode.ServiceUnavailable)]
    [InlineData(403, HttpStatusCode.ServiceUnavailable)]
    public async Task Without_a_search_nothing_is_decided(int status, HttpStatusCode expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_down");
        var former = await FormerAsync(world);
        world.Directory.SearchStatus = status;
        var (id, eTag) = await OpenAsync(world);
        var before = await StateAsync(world, id);

        var refused = await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id]);

        Assert.Equal(expected, refused.Status);
        Assert.Equal(before, await StateAsync(world, id));
    }

    [Theory]
    [InlineData("records")]
    [InlineData("directory")]
    public async Task Over_the_limit_the_decision_is_refused_and_nothing_is_written(string scope)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_limit");
        var other = await world.AddDraftAsync("Yapay", "Aday", owner: Guid.NewGuid());
        Guid[] seen = [other.Id];
        if (scope == "records")
        {
            var stored = await StoredAsync(world, other.Id);
            await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).InsertManyAsync(Enumerable.Range(1, 1000).Select(i =>
            {
                var copy = (BsonDocument)stored.DeepClone();
                copy["_id"] = Guid.NewGuid().ToString("D");
                copy["CreateIdempotencyKeyHash"] = $"copy-{i}";
                return copy;
            }));
        }
        else
        {
            for (var i = 0; i < 1001; i++)
            {
                world.Directory.Add("Yapay Aday");
            }
        }

        var (id, eTag) = await OpenAsync(world);
        var before = await StateAsync(world, id);

        var refused = await DecideAsync(world, id, eTag, "DifferentPerson", null, seen);

        Assert.Equal(HttpStatusCode.Conflict, refused.Status);
        Assert.Equal("PERSON_SEARCH_LIMIT_EXCEEDED", Code(refused));
        Assert.Equal(before, await StateAsync(world, id));
    }

    [Fact]
    public async Task A_repeated_decision_answers_again_without_a_second_row()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_replay");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        DraftOf(await DecideAsync(world, id, eTag, "DifferentPerson", null, [former.Id]));
        var before = await StateAsync(world, id);
        var searches = world.Directory.Searches.Count;

        DraftOf(await DecideAsync(world, id, eTag, "DifferentPerson", null, [former.Id]));

        Assert.Equal(before, await StateAsync(world, id));
        Assert.Equal(searches, world.Directory.Searches.Count);
    }

    [Fact]
    public async Task A_draft_that_is_not_a_draft_takes_neither_a_change_nor_a_decision_even_with_an_applied_key()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_cancelled");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        await CancelRawAsync(world, id);
        var stored = await StoredAsync(world, id);
        var current = $"\"{stored["Version"].AsInt32}\"";
        var before = await StateAsync(world, id);

        var changed = await Me(world).PatchAsync(id, current, new { idempotencyKey = "new", workerType = "intern" });
        // The key of the change that was applied while it was a draft.
        var replayed = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = "fill", workerType = "intern" });
        var decided = await DecideAsync(world, id, current, "DifferentPerson", null, [former.Id]);

        foreach (var refused in new[] { changed, replayed, decided })
        {
            Assert.Equal(HttpStatusCode.Conflict, refused.Status);
            Assert.Equal("HCM_CONFLICT", Code(refused));
        }

        Assert.Equal(before, await StateAsync(world, id));
    }

    /// <summary>
    /// The limit counts the matches, after the names are compared. A thousand of them behind as many other names of the same
    /// day are all found: the database gives the rows in no promised order, so a query cut at any count would lose some.
    /// </summary>
    [Theory]
    [InlineData("requests")]
    [InlineData("employees")]
    public async Task Other_names_of_the_same_day_are_passed_over_and_a_thousand_matches_are_all_found(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_others");
        var (id, _) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", dateOfBirth = "1960-05-06" });
        var matches = kind == "requests"
            ? await CopyDraftAsync(world, id, others: 1001, matching: 1000)
            : await CopyEmployeeAsync(world, others: 1001, matching: 1000);

        var check = await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check");

        Assert.True(check.Status == HttpStatusCode.OK, check.Body);
        Assert.Equal("ok", check.Data.GetProperty("search").GetProperty("state").GetString());
        Assert.Equal(matches.Order(), check.Data.GetProperty("candidates").EnumerateArray().Select(c => c.GetProperty("key").GetGuid()).Order());
    }

    [Theory]
    [InlineData("requests")]
    [InlineData("employees")]
    public async Task The_search_stops_at_the_first_match_past_the_limit(string kind)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_stop");
        var (id, _) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday", dateOfBirth = "1960-05-06" });
        _ = kind == "requests"
            ? await CopyDraftAsync(world, id, others: 0, matching: 1005)
            : await CopyEmployeeAsync(world, others: 0, matching: 1005);

        var check = await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check");

        Assert.Equal("limitExceeded", check.Data.GetProperty("search").GetProperty("state").GetString());
        Assert.Equal(1001, check.Data.GetProperty("candidates").GetArrayLength());
    }

    [Fact]
    public async Task The_owners_date_written_after_a_removed_copy_is_returned_by_that_write()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_rewrite");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var same = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id]));
        var other = DraftOf(await DecideAsync(world, id, same.GetProperty("eTag").GetString()!, "DifferentPerson", null, [former.Id], "again"));
        Assert.Equal(JsonValueKind.Null, other.GetProperty("dateOfBirth").ValueKind);

        var written = await Me(world).PatchAsync(id, other.GetProperty("eTag").GetString()!, new { idempotencyKey = "own", dateOfBirth = "1990-01-02" });

        Assert.True(written.Status == HttpStatusCode.OK, written.Body);
        Assert.False(written.Data.GetProperty("dateOfBirthOnRecord").GetBoolean(), written.Body);
        Assert.Equal("1990-01-02", written.Data.GetProperty("dateOfBirth").GetString());
    }

    /// <summary>Copies of the request with other owners: first those of another name, then the matching ones.</summary>
    private static async Task<Guid[]> CopyDraftAsync(RegistryWorld world, Guid draftId, int others, int matching)
    {
        var mine = await StoredAsync(world, draftId);
        var ids = Enumerable.Range(0, others + matching).Select(_ => Guid.NewGuid()).ToArray();
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).InsertManyAsync(ids.Select((copyId, i) =>
        {
            var copy = (BsonDocument)mine.DeepClone();
            copy["_id"] = copyId.ToString("D");
            copy["OwnerUserId"] = Guid.NewGuid().ToString("D");
            copy["CreateIdempotencyKeyHash"] = $"copy-{i}";
            copy["LegalLastName"] = i < others ? "Başkası" : "Aday";
            return copy;
        }));
        return ids[others..];
    }

    private static async Task<Guid[]> CopyEmployeeAsync(RegistryWorld world, int others, int matching)
    {
        // Stored once by the service itself, under a name that is not asked for; the rest are copies of that record.
        var (first, _) = await world.AddEmployeeAsync("E-0", "Yapay", "Tohum", status: EmploymentStatuses.Cancelled,
            values: new EmployeeSensitiveValues(new DateOnly(1960, 5, 6), null, null));
        var collection = world.Db.GetCollection<BsonDocument>(HcmCollections.Employees);
        var stored = await collection.Find(new BsonDocument("_id", first.Id.ToString("D"))).SingleAsync();
        var ids = Enumerable.Range(0, others + matching).Select(_ => Guid.NewGuid()).ToArray();
        await collection.InsertManyAsync(ids.Select((copyId, i) =>
        {
            var copy = (BsonDocument)stored.DeepClone();
            copy["_id"] = copyId.ToString("D");
            copy["PersonId"] = Guid.NewGuid().ToString("D");
            copy["EmployeeNumber"] = $"E-{i + 1}";
            copy["LegalLastName"] = i < others ? "Başkası" : "Aday";
            return copy;
        }));
        return ids[others..];
    }

    [Theory]
    [InlineData("stale", HttpStatusCode.Conflict)]
    [InlineData("none", HttpStatusCode.BadRequest)]
    public async Task A_decision_needs_the_version_that_was_read(string version, HttpStatusCode expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_version");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        var changed = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = "later", workerType = "intern" });
        Assert.True(changed.Status == HttpStatusCode.OK, changed.Body);
        var before = await StateAsync(world, id);

        var refused = await DecideAsync(world, id, version == "stale" ? eTag : null!, "SamePerson", former.Id, [former.Id]);

        Assert.True(refused.Status == expected, $"{refused.Status}: {refused.Body}");
        Assert.Equal(before, await StateAsync(world, id));
    }

    [Theory]
    [InlineData("found")]
    [InlineData("not-found-any-more")]
    public async Task The_same_person_is_no_longer_available_once_they_are_employed_again(string search)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_later");
        var (former, record) = await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", status: EmploymentStatuses.Cancelled, workEmail: WorkEmail,
            values: new EmployeeSensitiveValues(null, null, null));
        var (id, eTag) = await OpenAsync(world);
        var next = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", former.Id, [former.Id])).GetProperty("eTag").GetString();
        if (search == "not-found-any-more")
        {
            var moved = await Me(world).PatchAsync(id, next, new { idempotencyKey = "mail", workEmail = "baska.adres@example.test" });
            Assert.True(moved.Status == HttpStatusCode.OK, moved.Body);
        }

        await world.Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).UpdateOneAsync(
            new BsonDocument("_id", record.Id.ToString("D")),
            new BsonDocument("$set", new BsonDocument { { "EmploymentStatus", EmploymentStatuses.Active }, { "IsOpen", true } }));

        var check = await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check");

        Assert.Equal("samePersonUnavailable", check.Data.GetProperty("decision").GetProperty("state").GetString());
        Assert.False(check.Data.GetProperty("ready").GetBoolean());
    }

    [Fact]
    public async Task A_person_of_the_directory_that_another_request_holds_is_decided_on_but_not_linked()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_held");
        var person = Guid.NewGuid();
        world.Directory.Add("Yapay Aday", "Active", person);
        var other = await world.AddDraftAsync("Başka", "İstek", owner: Guid.NewGuid());
        await world.SetRawAsync(HcmCollections.DraftSessions, other.Id, "LinkedPersonId", person.ToString("D"));
        var (id, eTag) = await OpenAsync(world, new { idempotencyKey = "fill", legalFirstName = "Yapay", legalLastName = "Aday" });
        var check = await Me(world).GetAsync($"{HcmDrafts.PathOf(id)}/check");
        Assert.False(Assert.Single(check.Data.GetProperty("candidates").EnumerateArray().ToArray()).GetProperty("selectable").GetBoolean());

        var draft = DraftOf(await DecideAsync(world, id, eTag, "SamePerson", person, [person]));

        Assert.Equal("SamePersonOpenRequest", draft.GetProperty("similarPersonDecision").GetString());
        AssertNotTakenOver(draft, await StoredAsync(world, id), person);
    }

    /// <summary>The store itself does not write over a request that is no longer a draft, whatever version is expected.</summary>
    [Fact]
    public async Task The_update_condition_holds_the_status_besides_the_version()
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_filter");
        var draft = await world.AddDraftAsync("Yapay", "Aday");
        await CancelRawAsync(world, draft.Id);
        var stored = await StoredAsync(world, draft.Id);
        var written = true;

        await world.InUnitOfWorkAsync(async (services, token) =>
        {
            var repository = services.GetRequiredService<IEmployeeDraftSessionRepository>();
            var read = (await repository.GetByIdAsync(world.Tenant, draft.Id, token))!;
            var version = read.Version;
            read.RequestStatus = EmployeeDraftRequestStatus.Draft;
            read.WorkMode = "full-time";
            read.Touch("x", world.User);
            written = await repository.ReplaceAsync(read, version, token);
        });

        Assert.False(written);
        Assert.Equal(stored, await StoredAsync(world, draft.Id));
    }

    [Theory]
    [InlineData("patch")]
    [InlineData("decision-search")]
    [InlineData("decision-write")]
    public async Task A_cancellation_that_comes_between_reading_and_writing_wins(string race)
    {
        await using var world = new RegistryWorld(mongo, "hcm_dec_race");
        var former = await FormerAsync(world);
        var (id, eTag) = await OpenAsync(world);
        BsonDocument? cancelled = null;
        void Cancel()
        {
            CancelRawAsync(world, id).GetAwaiter().GetResult();
            cancelled = StoredAsync(world, id).GetAwaiter().GetResult();
        }

        HcmResult result;
        if (race == "decision-search")
        {
            world.Directory.BeforeSearch = () =>
            {
                world.Directory.BeforeSearch = null;
                Cancel();
                return Task.CompletedTask;
            };
            result = await DecideAsync(world, id, eTag, "DifferentPerson", null, [former.Id]);
        }
        else if (race == "decision-write")
        {
            // The first opening is before the unit of work, the second inside it, after the draft was read there.
            world.ServiceProtector.BeforeNextOpen = () => world.ServiceProtector.BeforeNextOpen = Cancel;
            result = await DecideAsync(world, id, eTag, "DifferentPerson", null, [former.Id]);
        }
        else
        {
            world.ServiceProtector.BeforeNextOpen = Cancel;
            result = await Me(world).PatchAsync(id, eTag, new { idempotencyKey = "race", workerType = "intern" });
        }

        Assert.NotNull(cancelled);
        Assert.Equal(HttpStatusCode.Conflict, result.Status);
        Assert.Equal(cancelled, await StoredAsync(world, id));
        Assert.Equal(0, (await StateAsync(world, id)).Audit);
    }

    /// <summary>What a cancellation leaves, written beside the service.</summary>
    private static Task CancelRawAsync(RegistryWorld world, Guid draftId)
        => world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", draftId.ToString("D")),
            new BsonDocument
            {
                { "$set", new BsonDocument { { "RequestStatus", "Cancelled" }, { "IsOpen", false } } },
                { "$inc", new BsonDocument("Version", 1) }
            });
}
