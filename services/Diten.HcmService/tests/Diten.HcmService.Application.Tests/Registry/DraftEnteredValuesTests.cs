using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.DecisionDesk;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-111 — what the owner had entered comes back when the decision for the same person goes, and is shown to nobody meanwhile.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class DraftEnteredValuesTests(HcmReplicaSetFixture mongo)
{
    private const string Entered = "1990-01-02";
    private const string Recorded = "1960-05-06";
    private static readonly string[] Marks = ["HasEnteredName", "EnteredFirstName", "EnteredMiddleName", "EnteredLastName",
        "HasEnteredDateOfBirth", "EnteredDateOfBirthSource"];

    /// <summary>The three parts of the name; an empty one is a dash.</summary>
    private static string Names(JsonElement draft)
        => string.Join('|', new[] { "legalFirstName", "legalMiddleName", "legalLastName" }.Select(part => draft.GetProperty(part).GetString() ?? "-"));

    private static (string? Date, bool Hidden) Birth(JsonElement draft)
        => (draft.GetProperty("dateOfBirth").GetString(), draft.GetProperty("dateOfBirthOnRecord").GetBoolean());

    /// <summary>Nothing is kept any more, and the draft is linked to nobody.</summary>
    private static void AssertNothingKept(BsonDocument stored)
    {
        Assert.All(Marks, mark => Assert.False(stored.Contains(mark), mark));
        Assert.False(stored["Protected"].IsBsonDocument && stored["Protected"].AsBsonDocument.Contains("EnteredDateOfBirth"));
        Assert.True(stored.GetValue("LinkedEmployeeId", BsonNull.Value).IsBsonNull);
        Assert.True(stored.GetValue("LinkedPersonId", BsonNull.Value).IsBsonNull);
    }

    /// <summary>
    /// While the draft carries the record's name and date, someone found by the owner's own is no candidate. With the owner's
    /// values they are one again, and the decision did not see them.
    /// </summary>
    [Fact]
    public async Task Who_is_found_again_by_the_owners_name_is_asked_about()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_again");
        var former = await FormerAsync(world);
        var (namesake, _) = await world.AddEmployeeAsync("E-2", "Ayşe", "Yılmaz", status: EmploymentStatuses.Cancelled, workEmail: "adas@example.test",
            values: new EmployeeSensitiveValues(DateOnly.Parse(Entered, null), "adas.ozel@example.test", "+90 555 000 00 08"));
        var desk = await OpenAsync(world, Entered);
        Assert.Equal(new HashSet<Guid> { former.Id, namesake.Id }, await CandidatesAsync());
        await desk.DecideAsync(former.Id);
        Assert.Equal(new HashSet<Guid> { former.Id }, await CandidatesAsync());

        Assert.Equal("DifferentPerson", (await desk.DecideAsync(null)).GetProperty("similarPersonDecision").GetString());

        Assert.Equal(new HashSet<Guid> { former.Id, namesake.Id }, await CandidatesAsync());
        Assert.Equal("required", await desk.StateAsync());
        Assert.False((await desk.CheckAsync()).GetProperty("ready").GetBoolean());

        // Now both were seen.
        await desk.DecideAsync(null);
        Assert.Equal("differentPerson", await desk.StateAsync());
        Assert.True((await desk.CheckAsync()).GetProperty("ready").GetBoolean());

        async Task<HashSet<Guid>> CandidatesAsync()
            => (await desk.CheckAsync()).GetProperty("candidates").EnumerateArray().Select(candidate => candidate.GetProperty("key").GetGuid()).ToHashSet();
    }

    [Theory]
    [InlineData("different", true)]
    [InlineData("different", false)]
    [InlineData("employed", true)]
    [InlineData("employed", false)]
    public async Task The_owners_name_and_date_come_back_when_the_same_person_goes(string next, bool dated)
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_back");
        var former = await FormerAsync(world);
        var (employed, _) = await world.AddEmployeeAsync("E-2", "Hâlâ", "Çalışan", workEmail: WorkEmail);
        var desk = await OpenAsync(world, dated ? Entered : null);

        var linked = await desk.DecideAsync(former.Id);

        Assert.Equal("Eski|-|Çalışan", Names(linked));
        Assert.Equal((null, true), Birth(linked));
        Assert.Equal(Recorded, Birth(await desk.ReadAsync(OwnerSeesSensitive)).Date);
        var kept = await desk.StoredAsync();
        Assert.DoesNotContain(Entered, kept.ToJson(), StringComparison.Ordinal);
        Assert.Equal(dated, kept["Protected"].AsBsonDocument.Contains("EnteredDateOfBirth"));
        Assert.True(kept["HasEnteredDateOfBirth"].AsBoolean);

        // A change of another protected value encrypts all of them again, the kept one too.
        await desk.SaveAsync("mobilePhone", "+90 555 765 43 21");
        var back = await desk.DecideAsync(next == "employed" ? employed.Id : null);

        Assert.Equal("Ayşe|Can|Yılmaz", Names(back));
        // It is the owner's own again: seen without the permission, judged and corrected as any other.
        Assert.Equal((dated ? Entered : null, false), Birth(back));
        Assert.False(back.GetProperty("dateOfBirthLocked").GetBoolean());
        Assert.Equal("+90 555 765 43 21", back.GetProperty("mobilePhone").GetString());
        AssertNothingKept(await desk.StoredAsync());
        Assert.False((await desk.CheckAsync()).GetProperty("birthDateRulesHidden").GetBoolean());
        Assert.Equal(("1991-01-02", false), Birth(await desk.SaveAsync("dateOfBirth", "1991-01-02")));

        var decided = await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("EventCode", "hcm.employee-draft.similar-person-decided")).Sort(new BsonDocument("Version", 1)).ToListAsync();
        Assert.Equal(["Eski", "Ayşe"], decided.Select(row => row["Changes"].AsBsonArray
            .Single(change => change["Field"] == "LegalFirstName")["NewValue"].AsString));
    }

    [Fact]
    public async Task A_second_same_person_keeps_what_the_owner_entered_first()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_second");
        var first = await FormerAsync(world);
        var second = await FormerAsync(world, "E-2", new DateOnly(1971, 2, 3), "Kişi");
        var desk = await OpenAsync(world);

        await desk.DecideAsync(first.Id);
        var other = await desk.DecideAsync(second.Id);
        Assert.Equal("Eski|-|Kişi", Names(other));
        Assert.Equal("1971-02-03", Birth(await desk.ReadAsync(OwnerSeesSensitive)).Date);
        var back = await desk.DecideAsync(null);

        Assert.Equal("Ayşe|Can|Yılmaz", Names(back));
        Assert.Equal((Entered, false), Birth(back));
    }

    [Fact]
    public async Task A_date_corrected_while_linked_to_a_person_of_the_directory_stays()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_directory");
        var person = Guid.NewGuid();
        world.Directory.Add("Ayşe Can Yılmaz", "Passive", person);
        var desk = await OpenAsync(world);

        await desk.DecideAsync(person);
        Assert.False((await desk.StoredAsync()).Contains("HasEnteredDateOfBirth"));
        await desk.SaveAsync("dateOfBirth", "1990-01-20");
        var back = await desk.DecideAsync(null);

        Assert.Equal("Ayşe|Can|Yılmaz", Names(back));
        Assert.Equal(("1990-01-20", false), Birth(back));
        AssertNothingKept(await desk.StoredAsync());
    }

    /// <summary>The record lost its date after the decision, so the field is open again: what is written then is the owner's.</summary>
    [Fact]
    public async Task A_date_written_over_the_records_replaces_the_one_that_was_kept()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_over");
        var former = await FormerAsync(world);
        var desk = await OpenAsync(world);
        await desk.DecideAsync(former.Id);
        await world.SetRawAsync(HcmCollections.Employees, former.Id, "Protected", BsonNull.Value);
        desk.Permissions = OwnerSeesSensitive;

        await desk.SaveAsync("dateOfBirth", "1985-05-05");
        var back = await desk.DecideAsync(null);

        Assert.Equal(("1985-05-05", false), Birth(back));
        AssertNothingKept(await desk.StoredAsync());
    }

    /// <summary>A draft older than the mark: its date may be a record's, so it is hidden, and it stays that way after a way there and back.</summary>
    [Fact]
    public async Task A_date_of_unknown_origin_is_hidden_and_comes_back_as_unknown()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_unknown");
        var former = await FormerAsync(world);
        var desk = await OpenAsync(world);
        await desk.ForgetAsync("DateOfBirthSource");

        Assert.Equal((null, true), Birth(await desk.ReadAsync()));
        Assert.Equal((Entered, false), Birth(await desk.ReadAsync(OwnerSeesSensitive)));
        Assert.Equal(HttpStatusCode.Conflict, (await desk.TrySaveAsync("dateOfBirth", Entered)).Status);
        desk.Bodies.Clear();

        await desk.DecideAsync(former.Id);
        var back = await desk.DecideAsync(null);

        Assert.Equal("Ayşe|Can|Yılmaz", Names(back));
        Assert.Equal((null, true), Birth(back));
        Assert.Equal((Entered, false), Birth(await desk.ReadAsync(OwnerSeesSensitive)));
        Assert.All(desk.Bodies, body => Assert.DoesNotContain(Entered, body, StringComparison.Ordinal));
        // Once the owner may write it, it is theirs.
        desk.Permissions = OwnerSeesSensitive;
        await desk.SaveAsync("dateOfBirth", "1990-01-20");
        Assert.Equal(("1990-01-20", false), Birth(await desk.ReadAsync(Owner)));
    }

    /// <summary>Linked before the entered values were kept: nobody knows what the owner had entered, so nothing is given back as theirs.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_link_older_than_the_keeping_leaves_the_name_and_takes_the_date(bool secondCandidate)
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_older");
        var former = await FormerAsync(world);
        var second = await FormerAsync(world, "E-2", new DateOnly(1971, 2, 3), "Kişi");
        var desk = await OpenAsync(world);
        await desk.DecideAsync(former.Id);
        await desk.ForgetAsync([.. Marks, "DateOfBirthSource", "Protected.EnteredDateOfBirth"]);
        Assert.Equal((null, true), Birth(await desk.ReadAsync()));

        if (secondCandidate)
        {
            await desk.DecideAsync(second.Id);
            Assert.All(Marks, mark => Assert.False(desk.StoredAsync().GetAwaiter().GetResult().Contains(mark), mark));
        }

        var back = await desk.DecideAsync(null);

        Assert.Equal(secondCandidate ? "Eski|-|Kişi" : "Eski|-|Çalışan", Names(back));
        Assert.Equal((null, false), Birth(back));
        Assert.Null(Birth(await desk.ReadAsync(OwnerSeesSensitive)).Date);
        AssertNothingKept(await desk.StoredAsync());
        Assert.All(desk.Bodies, body =>
        {
            Assert.DoesNotContain(Recorded, body, StringComparison.Ordinal);
            Assert.DoesNotContain("1971-02-03", body, StringComparison.Ordinal);
        });
        // An empty date is not a hidden one.
        Assert.Equal((Entered, false), Birth(await desk.SaveAsync("dateOfBirth", Entered)));
    }

    [Fact]
    public async Task Where_a_date_came_from_and_what_was_kept_is_said_nowhere()
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_marks");
        var former = await FormerAsync(world);
        var desk = await OpenAsync(world);
        await desk.DecideAsync(former.Id);
        var linkedBodies = desk.Bodies.Count;
        await desk.ReadAsync();
        await desk.CheckAsync();
        var reader = world.Caller();
        foreach (var part in new[] { "summary", "history" })
        {
            desk.Bodies.Add((await reader.GetAsync($"{HcmDrafts.PathOf(desk.Id)}/{part}")).Body);
        }

        // The history does hold the entered date for a reader who may see it; the draft, the check and the summary do not.
        Assert.All(desk.Bodies.Skip(linkedBodies).SkipLast(1), body => Assert.DoesNotContain(Entered, body, StringComparison.Ordinal));
        await desk.DecideAsync(null);

        var rows = await world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory).Find(new BsonDocument()).ToListAsync();
        var audit = await world.Db.AuditRowsAsync(world.Tenant);
        Assert.NotEmpty(audit);
        foreach (var text in desk.Bodies.Concat(rows.Select(row => row.ToJson())).Concat(audit.Select(row => row.ToJson())))
        {
            foreach (var word in new[] { "Entered", "entered-dob", "DateOfBirthSource", "SeenDirectory" })
            {
                Assert.DoesNotContain(word, text, StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    [Theory]
    [InlineData("broken")]
    [InlineData("other-field")]
    public async Task A_kept_date_that_cannot_be_opened_stops_the_decision_and_the_draft_stays(string damage)
    {
        await using var world = new RegistryWorld(mongo, "hcm_ent_broken");
        var former = await FormerAsync(world);
        var desk = await OpenAsync(world);
        await desk.DecideAsync(former.Id);
        var stored = await desk.StoredAsync();
        // The text of the date of birth is bound to its own field: it is not accepted as the kept one.
        await world.SetRawAsync(HcmCollections.DraftSessions, desk.Id, "Protected.EnteredDateOfBirth",
            damage == "broken" ? "bozuk" : stored["Protected"]["DateOfBirth"]);
        var before = await desk.StoredAsync();

        var refused = await world.Caller(Owner).SendAsync(HttpMethod.Post, $"{HcmDrafts.PathOf(desk.Id)}/similar-person-decision",
            new { idempotencyKey = "broken", decision = "DifferentPerson", seenCandidateKeys = new[] { former.Id } }, $"\"{before["Version"].AsInt32}\"");

        Assert.Equal(HttpStatusCode.InternalServerError, refused.Status);
        Assert.Contains("HCM_PROTECTED_FIELD_UNREADABLE", refused.Body, StringComparison.Ordinal);
        Assert.Equal(before, await desk.StoredAsync());
    }
}
