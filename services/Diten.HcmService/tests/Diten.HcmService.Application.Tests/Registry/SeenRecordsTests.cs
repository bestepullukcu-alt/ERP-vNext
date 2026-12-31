using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.DecisionDesk;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-109 — the summary of a request says which records were looked at for the decision, also the ones that cannot be read any more.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class SeenRecordsTests(HcmReplicaSetFixture mongo)
{
    private static async Task<(JsonElement Part, string Body)> SummaryAsync(RegistryWorld world, DecisionDesk desk)
    {
        var summary = await world.Caller(RegistryWorld.WithoutSensitive).GetAsync($"{HcmDrafts.PathOf(desk.Id)}/summary");
        Assert.True(summary.Status == System.Net.HttpStatusCode.OK, summary.Body);
        return (summary.Data.GetProperty("similarPerson"), summary.Body);
    }

    private static string[] Records(JsonElement similarPerson)
        => similarPerson.GetProperty("records").EnumerateArray()
            .Select(record => string.Join('|', record.GetProperty("readable").GetBoolean() ? "read" : "unread",
                record.GetProperty("fullName").GetString() ?? "-",
                record.GetProperty("employeeNumber").GetString() ?? "-",
                record.GetProperty("status").GetString() ?? "-"))
            .ToArray();

    [Fact]
    public async Task Without_a_decision_there_is_nothing_and_the_same_person_is_one_record()
    {
        await using var world = new RegistryWorld(mongo, "hcm_seen_same");
        var former = await FormerAsync(world);
        await FormerAsync(world, "E-2", last: "Görülen");
        var desk = await OpenAsync(world);
        Assert.Equal(JsonValueKind.Null, (await SummaryAsync(world, desk)).Part.ValueKind);

        await desk.DecideAsync(former.Id);

        var (part, body) = await SummaryAsync(world, desk);
        Assert.Equal("SamePerson", part.GetProperty("decision").GetString());
        Assert.Equal(["read|Eski Çalışan|E-1|Cancelled"], Records(part));
        Assert.DoesNotContain(former.Id.ToString("D"), body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("active", "SamePersonAlreadyEmployed", "read|Eski Çalışan|E-1|Active")]
    [InlineData("request", "SamePersonOpenRequest", "read|Eski Çalışan|-|Draft")]
    [InlineData("directory", "SamePersonOpenRequest", "read|Ayşe Can Yılmaz|-|Inactive")]
    public async Task A_person_who_is_not_linked_is_the_one_record(string kind, string decision, string expected)
    {
        await using var world = new RegistryWorld(mongo, "hcm_seen_open");
        Guid key;
        if (kind == "active")
        {
            key = (await world.AddEmployeeAsync("E-1", "Eski", "Çalışan", workEmail: WorkEmail)).Employee.Id;
        }
        else if (kind == "request")
        {
            key = (await world.AddDraftAsync("Eski", "Çalışan", owner: Guid.NewGuid())).Id;
        }
        else
        {
            key = Guid.NewGuid();
            world.Directory.Add("Ayşe Can Yılmaz", "Passive", key);
            var holder = await world.AddDraftAsync("Başka", "İstek", owner: Guid.NewGuid());
            await world.SetRawAsync(HcmCollections.DraftSessions, holder.Id, "WorkEmail", "baska@example.test");
            await world.SetRawAsync(HcmCollections.DraftSessions, holder.Id, "LinkedPersonId", key.ToString("D"));
        }

        var desk = await OpenAsync(world);
        await desk.DecideAsync(key);

        var (part, _) = await SummaryAsync(world, desk);
        Assert.Equal(decision, part.GetProperty("decision").GetString());
        Assert.Equal([expected], Records(part));
    }

    [Fact]
    public async Task A_different_person_names_every_candidate_that_was_seen_and_leaves_none_out()
    {
        await using var world = new RegistryWorld(mongo, "hcm_seen_all");
        var kept = await FormerAsync(world);
        var gone = await FormerAsync(world, "E-2", last: "Silinen");
        await world.AddDraftAsync("Diğer", "İstek", owner: Guid.NewGuid());
        var removed = await world.AddDraftAsync("Silinen", "İstek", owner: Guid.NewGuid());
        world.Directory.Add("Ayşe Can Yılmaz", "Passive");
        var desk = await OpenAsync(world);
        await desk.DecideAsync(null);

        // An employee is read as it is now, not as it was; one that was removed is said to be unreadable, a request too.
        await world.SetRawAsync(HcmCollections.Employees, kept.Id, "LegalLastName", "Yenisoyad");
        await world.SetRawAsync(HcmCollections.Employees, gone.Id, "IsDeleted", BsonBoolean.True);
        await world.SetRawAsync(HcmCollections.DraftSessions, removed.Id, "IsDeleted", BsonBoolean.True);

        var (part, body) = await SummaryAsync(world, desk);
        Assert.Equal("DifferentPerson", part.GetProperty("decision").GetString());
        Assert.Equal(
            ["read|Ayşe Can Yılmaz|-|Inactive", "read|Diğer İstek|-|Draft", "read|Eski Yenisoyad|E-1|Cancelled", "unread|-|-|-", "unread|-|-|-"],
            Records(part));
        Assert.All(part.GetProperty("records").EnumerateArray(), record => Assert.Equal(
            ["employeeNumber", "fullName", "readable", "status"], record.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal)));
        foreach (var never in new[] { "sameEmail", "sameName", "e-1@example.test", "taslak.gizli", "1960-05-06", "1971-07-08", "+90 555", kept.Id.ToString("D"), gone.Id.ToString("D"), removed.Id.ToString("D"), "Silinen" })
        {
            Assert.DoesNotContain(never, body, StringComparison.OrdinalIgnoreCase);
        }

        // Of the person only the directory knew these are kept, and nothing else.
        var stored = Assert.Single((await desk.StoredAsync())["SeenDirectoryCandidates"].AsBsonArray).AsBsonDocument;
        Assert.Equal(["PersonId", "FullName", "Status"], stored.Names);

        // The next decision does not keep them.
        await desk.DecideAsync(kept.Id);
        Assert.False((await desk.StoredAsync()).Contains("SeenDirectoryCandidates"));
    }

    /// <summary>A decision taken before the directory's people were kept, and an id that belongs to another tenant.</summary>
    [Fact]
    public async Task What_was_not_kept_or_is_another_tenants_is_said_to_be_unreadable()
    {
        await using var world = new RegistryWorld(mongo, "hcm_seen_older");
        var elsewhere = Guid.NewGuid();
        var (theirs, _) = await world.AddEmployeeAsync("X-1", "Yabancı", "Çalışan", tenant: elsewhere);
        var request = await world.AddDraftAsync("Yabancı", "İstek", tenant: elsewhere);
        world.Directory.Add("Ayşe Can Yılmaz");
        var desk = await OpenAsync(world);
        await desk.DecideAsync(null);
        await desk.ForgetAsync("SeenDirectoryCandidates");
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", desk.Id.ToString("D")),
            new BsonDocument("$push", new BsonDocument("SeenCandidateKeys", new BsonDocument("$each",
                new BsonArray { theirs.Id.ToString("D"), request.Id.ToString("D") }))));

        var (part, body) = await SummaryAsync(world, desk);

        Assert.Equal(["unread|-|-|-", "unread|-|-|-", "unread|-|-|-"], Records(part));
        Assert.DoesNotContain("Yabancı", body, StringComparison.Ordinal);
    }
}
