using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>
/// AC-95 — an encrypted text that is gone while its digest is still there is a loss, not a field nobody filled in: it stops
/// every reading of the values, and the renewal leaves the record as it is and names it.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class MissingProtectedTextTests(HcmReplicaSetFixture mongo)
{
    private const string Email = "kayip@example.test";
    private const string Phone = "+90 555 321 00 11";
    private const string FinishLine = "The renewal of the field protection is finished";
    private static readonly DateOnly Born = new(1977, 8, 9);
    private static readonly string[] Owner = [HcmDrafts.DraftPermission, View, Sensitive, Wide];

    private static readonly EmployeeSensitiveValues Full = new(Born, Email, Phone);
    private static readonly EmployeeSensitiveValues OnlyBirth = new(Born, null, null);
    private static readonly EmployeeSensitiveValues OnlyPhone = new(null, null, Phone);

    /// <summary>A record whose text of one field was taken away beside the service.</summary>
    private sealed record Damaged(string Collection, Guid Id, string Field);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_lost_text_stops_every_reading_and_the_renewal_leaves_and_names_the_record(bool fieldRemoved)
    {
        await using var world = new RegistryWorld(mongo, "hcm_lost_text");
        var damaged = new List<Damaged>();
        foreach (var (values, field) in new[] { (Full, "DateOfBirth"), (Full, "PersonalEmail"), (OnlyBirth, "DateOfBirth") })
        {
            damaged.Add(new(HcmCollections.DraftSessions, (await world.AddDraftAsync("Yapay", "Taslak", values: values)).Id, field));
            damaged.Add(new(HcmCollections.Employees, await EmployeeAsync(world, values), field));
        }

        Guid[] soundDrafts = [(await world.AddDraftAsync("Yapay", "Telefonlu", values: OnlyPhone)).Id, (await world.AddDraftAsync("Yapay", "Boş", values: EmployeeSensitiveValues.Empty)).Id];
        Guid[] soundEmployees = [await EmployeeAsync(world, OnlyPhone), await EmployeeAsync(world, EmployeeSensitiveValues.Empty)];

        // A draft that was linked to an employee while the date was still there, and one to an employee who never had one.
        var linked = await LinkedDraftAsync(world, Full, "bagli@example.test");
        var linkedWithoutDate = await LinkedDraftAsync(world, OnlyPhone, "tarihsiz@example.test");
        damaged.Add(new(HcmCollections.Employees, linked.EmployeeId, "DateOfBirth"));

        foreach (var record in damaged)
        {
            await TakeTextAwayAsync(world, record, fieldRemoved);
        }

        var before = await RawAsync(world, damaged);
        Assert.All(damaged.Zip(before), pair => Assert.True(pair.Second["Protected"][$"{pair.First.Field}Digest"].IsString));

        await AssertEveryReadingIsRefusedAsync(world, damaged);
        await AssertSoundRecordsAreReadAsync(world, soundDrafts, soundEmployees);
        await AssertLockAsync(world.Caller(Owner), linked.DraftId, locked: true, "a");
        await AssertLockAsync(world.Caller(Owner), linkedWithoutDate.DraftId, locked: false, "a");
        Assert.Equal(before, await RawAsync(world, damaged));

        var newKeys = HcmTestKeys.WithNewVersion(HcmTestKeys.OfThisRun);
        CapturedLogs logs;
        await using (var renewing = Service(world, newKeys).With(EmployeeProtectionSettings.RenewalEnabled, "true"))
        {
            Assert.Null(renewing.StartError());
            await WaitForAsync(renewing.Logs, FinishLine);
            logs = renewing.Logs;
        }

        Assert.Equal(before, await RawAsync(world, damaged));
        var warnings = logs.Entries.Where(entry => entry.Level == LogLevel.Warning && entry.Message.Contains("keeps its older key", StringComparison.Ordinal)).ToArray();
        Assert.Equal(damaged.Count, warnings.Length);
        Assert.All(damaged, record =>
        {
            var warning = Assert.Single(warnings, entry => entry.Message.Contains(record.Id.ToString("D"), StringComparison.Ordinal));
            Assert.Contains($"Field={record.Field} KeyVersion=k1 Error=MissingValue", warning.Message, StringComparison.Ordinal);
        });
        AssertHoldsNoValue(logs.Text);
        Assert.Contains(
            "hcm_employee_draft_sessions: 3, hcm_employees: 4, hcm_employee_change_history: 0",
            Assert.Single(logs.Entries, entry => entry.Message.Contains(FinishLine, StringComparison.Ordinal)).Message,
            StringComparison.Ordinal);

        foreach (var (collection, id) in new[]
                 {
                     (HcmCollections.DraftSessions, soundDrafts[0]), (HcmCollections.Employees, soundEmployees[0]),
                     (HcmCollections.DraftSessions, linked.DraftId), (HcmCollections.Employees, linkedWithoutDate.EmployeeId)
                 })
        {
            var fields = (await world.RawAsync(collection, id))["Protected"];
            Assert.Equal(("k2", "k2"), (fields["EncryptionKeyVersion"].AsString, fields["DigestKeyVersion"].AsString));
        }

        await using (var renewed = Service(world, newKeys))
        {
            await AssertLockAsync(renewed.Caller(world.Tenant, world.User, Owner), linked.DraftId, locked: true, "b");
        }

        // The records that were left still need the older key, so it cannot be taken out.
        await using var early = Service(world, new Dictionary<string, string?>(newKeys) { [$"{EmployeeProtectionSettings.EncryptionKeys}:k1"] = null });
        Assert.IsType<HcmStartupException>(early.StartError());
    }

    /// <summary>The separate run: who may not see the values never opens them, so a loss does not stop them either.</summary>
    [Fact]
    public async Task The_list_and_the_profile_without_the_values_are_answered_and_nothing_is_opened()
    {
        await using var world = new RegistryWorld(mongo, "hcm_lost_text_list");
        foreach (var field in new[] { "DateOfBirth", "PersonalEmail" })
        {
            await TakeTextAwayAsync(world, new(HcmCollections.DraftSessions, (await world.AddDraftAsync("Yapay", "Taslak", values: Full)).Id, field), fieldRemoved: false);
            await TakeTextAwayAsync(world, new(HcmCollections.Employees, await EmployeeAsync(world, Full), field), fieldRemoved: false);
        }

        var list = await world.Caller(Search, Wide).GetAsync($"{Employees}?length=100");
        Assert.True(list.Status == HttpStatusCode.OK, list.Body);
        var rows = list.Data.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(4, rows.Length);
        AssertHoldsNoValue(list.Body);
        Assert.Equal(0, world.Opened);

        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetGuid();
            var address = row.GetProperty("kind").GetString() == "employee" ? $"{Employees}/{id:D}" : $"{Employees}/drafts/{id:D}/summary";
            var profile = await world.Caller(View, Wide).GetAsync(address);
            Assert.True(profile.Status == HttpStatusCode.OK, $"{address}: {profile.Body}");
            Assert.True(profile.Data.GetProperty("sensitiveHidden").GetBoolean());
            AssertHoldsNoValue(profile.Body);
        }

        Assert.Equal(0, world.Opened);
        Assert.DoesNotContain("cannot be read", world.Service.Logs.Text, StringComparison.Ordinal);
    }

    /// <summary>A digest that is not a text says nothing about its value; the renewal must not make a new one over it.</summary>
    [Theory]
    [InlineData("DateOfBirth")]
    [InlineData("PersonalEmail")]
    public async Task A_digest_that_is_not_a_text_keeps_the_record_out_of_the_renewal(string field)
    {
        await using var world = new RegistryWorld(mongo, "hcm_lost_digest");
        var draft = await world.AddDraftAsync("Yapay", "Taslak", values: Full);
        await world.SetRawAsync(HcmCollections.DraftSessions, draft.Id, $"Protected.{field}Digest", 5);
        using var scope = world.Service.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmployeeProtectionRenewalRepository>();

        var error = await Assert.ThrowsAsync<EmployeeProtectedFieldUnreadableException>(() => repository.ReadFieldsAsync(
            EmployeeProtectedCollection.DraftSessions, new EmployeeProtectedRecordReference(world.Tenant, draft.Id), CancellationToken.None));

        Assert.Equal((field, "MalformedValue", draft.Id), (error.Field, error.ErrorKind, error.RecordId));
    }

    private static async Task AssertEveryReadingIsRefusedAsync(RegistryWorld world, IReadOnlyList<Damaged> damaged)
    {
        var protector = HcmTestKeys.ProtectorOf(HcmTestKeys.OfThisRun);
        using var scope = world.Service.Services.CreateScope();
        foreach (var record in damaged)
        {
            var isDraft = record.Collection == HcmCollections.DraftSessions;
            var error = isDraft
                ? await OpenErrorAsync(async () => (EmployeeProtectedRecord.Draft(world.Tenant, record.Id),
                    (await scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>().GetByIdAsync(world.Tenant, record.Id, CancellationToken.None))!.Protected))
                : await OpenErrorAsync(async () => (EmployeeProtectedRecord.Employee(world.Tenant, record.Id),
                    (await scope.ServiceProvider.GetRequiredService<IEmployeeRepository>().GetDetailAsync(world.Tenant, record.Id, CancellationToken.None))!.Employee.Protected));
            Assert.Equal((record.Field, "k1", "MissingValue"), (error.Field, error.KeyVersion, error.ErrorKind));

            var caller = world.Caller(Owner);
            HcmResult[] answers = isDraft
                ?
                [
                    await caller.GetAsync(HcmDrafts.PathOf(record.Id)),
                    await caller.GetAsync($"{HcmDrafts.PathOf(record.Id)}/summary"),
                    await caller.PatchAsync(record.Id, "\"1\"", new { idempotencyKey = "edit", legalFirstName = "Yeni" })
                ]
                : [await caller.GetAsync($"{Employees}/{record.Id:D}")];
            foreach (var answer in answers)
            {
                Assert.True(answer.Status == HttpStatusCode.InternalServerError, $"{record}: {answer.Status} {answer.Body}");
                Assert.Equal(["HCM_PROTECTED_FIELD_UNREADABLE"], answer.Errors);
                AssertHoldsNoValue(answer.Body);
                if (isDraft)
                {
                    Assert.Equal(["eTag", "requestStatus"], answer.Data.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
                }
                else
                {
                    Assert.Equal(JsonValueKind.Null, answer.Data.ValueKind);
                }
            }

            var lines = world.Service.Logs.Entries
                .Where(entry => entry.Message.Contains("A protected field cannot be read", StringComparison.Ordinal) && entry.Message.Contains(record.Id.ToString("D"), StringComparison.Ordinal))
                .ToArray();
            Assert.Equal(answers.Length, lines.Length);
            Assert.All(lines, line => Assert.Contains($"Field={record.Field} KeyVersion=k1 Error=MissingValue", line.Message, StringComparison.Ordinal));
        }

        AssertHoldsNoValue(world.Service.Logs.Text);

        async Task<EmployeeProtectedFieldUnreadableException> OpenErrorAsync(Func<Task<(EmployeeProtectedRecord Record, EmployeeProtectedFields? Fields)>> read)
        {
            var (place, fields) = await read();
            return Assert.Throws<EmployeeProtectedFieldUnreadableException>(() => protector.Open(place, fields));
        }
    }

    private static async Task AssertSoundRecordsAreReadAsync(RegistryWorld world, Guid[] drafts, Guid[] employees)
    {
        foreach (var (id, phone) in new[] { (drafts[0], Phone), (drafts[1], null) })
        {
            var draft = await world.Caller(Owner).GetAsync(HcmDrafts.PathOf(id));
            Assert.True(draft.Status == HttpStatusCode.OK, draft.Body);
            Assert.Equal((null, null, phone), Read(draft.Data));
        }

        foreach (var (id, phone) in new[] { (employees[0], Phone), (employees[1], null) })
        {
            var profile = await world.Caller(Owner).GetAsync($"{Employees}/{id:D}");
            Assert.True(profile.Status == HttpStatusCode.OK, profile.Body);
            Assert.Equal((null, null, phone), Read(profile.Data.GetProperty("sensitive")));
        }

        static (string?, string?, string?) Read(JsonElement item)
            => (item.GetProperty("dateOfBirth").GetString(), item.GetProperty("personalEmail").GetString(), item.GetProperty("mobilePhone").GetString());
    }

    /// <summary>Read by an owner who may see the values, so that nothing but the lock refuses the change.</summary>
    private static async Task AssertLockAsync(HcmCaller owner, Guid draftId, bool locked, string key)
    {
        var draft = await owner.GetAsync(HcmDrafts.PathOf(draftId));
        Assert.True(draft.Status == HttpStatusCode.OK, draft.Body);
        Assert.Equal(locked, draft.Data.GetProperty("dateOfBirthLocked").GetBoolean());
        var changed = await owner.PatchAsync(draftId, draft.Data.GetProperty("eTag").GetString(), new { idempotencyKey = $"lock-{key}", dateOfBirth = "1999-01-01" });
        Assert.True(changed.Status == (locked ? HttpStatusCode.Conflict : HttpStatusCode.OK), $"{changed.Status}: {changed.Body}");
    }

    private static async Task<Guid> EmployeeAsync(RegistryWorld world, EmployeeSensitiveValues values)
        => (await world.AddEmployeeAsync($"L-{Guid.NewGuid():N}", "Yapay", "Çalışan", values: values)).Employee.Id;

    /// <summary>A draft with a date of its own that says "the same person" as a former employee with these values.</summary>
    private static async Task<(Guid DraftId, Guid EmployeeId)> LinkedDraftAsync(RegistryWorld world, EmployeeSensitiveValues values, string workEmail)
    {
        var (employee, _) = await world.AddEmployeeAsync($"L-{Guid.NewGuid():N}", "Eski", "Çalışan", status: EmploymentStatuses.Cancelled, workEmail: workEmail, values: values);
        var owner = world.Caller(Owner);
        var (id, eTag) = await owner.OpenAsync(workEmail);
        var saved = await owner.PatchAsync(id, eTag, new { idempotencyKey = "fill", legalFirstName = "Bağlı", legalLastName = "Taslak", workEmail, dateOfBirth = "1990-02-03" });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        var decided = await owner.SendAsync(
            HttpMethod.Post,
            $"{HcmDrafts.PathOf(id)}/similar-person-decision",
            new { idempotencyKey = "decide", decision = "SamePerson", candidateKey = employee.Id, seenCandidateKeys = new[] { employee.Id } },
            saved.Data.GetProperty("eTag").GetString());
        Assert.True(decided.Status == HttpStatusCode.OK, decided.Body);
        return (id, employee.Id);
    }

    private static Task TakeTextAwayAsync(RegistryWorld world, Damaged record, bool fieldRemoved)
        => fieldRemoved
            ? world.Db.GetCollection<BsonDocument>(record.Collection).UpdateOneAsync(
                new BsonDocument("_id", record.Id.ToString("D")),
                new BsonDocument("$unset", new BsonDocument($"Protected.{record.Field}", 1)))
            : world.SetRawAsync(record.Collection, record.Id, $"Protected.{record.Field}", BsonNull.Value);

    private static async Task<IReadOnlyList<BsonDocument>> RawAsync(RegistryWorld world, IEnumerable<Damaged> records)
    {
        var documents = new List<BsonDocument>();
        foreach (var record in records)
        {
            documents.Add(await world.RawAsync(record.Collection, record.Id));
        }

        return documents;
    }

    /// <summary>Another service on the same database, with other keys.</summary>
    private HcmApiFactory Service(RegistryWorld world, IReadOnlyDictionary<string, string?> keys)
        => new HcmApiFactory(mongo.ConnectionString, world.Db.DatabaseNamespace.DatabaseName).With(keys);

    private static async Task WaitForAsync(CapturedLogs logs, string line)
    {
        for (var i = 0; i < 400 && !logs.Entries.Any(entry => entry.Message.Contains(line, StringComparison.Ordinal)); i++)
        {
            await Task.Delay(50);
        }
    }

    private static void AssertHoldsNoValue(string text)
    {
        foreach (var value in new[] { Email, Phone, "1977-08-09", "1990-02-03" })
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }
}
