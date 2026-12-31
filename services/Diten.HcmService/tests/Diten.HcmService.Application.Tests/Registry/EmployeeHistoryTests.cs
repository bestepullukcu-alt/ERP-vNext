using System.Net;
using System.Text.Json;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Diten.HcmService.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using Xunit;
using static Diten.HcmService.Application.Tests.TestInfrastructure.RegistryWorld;

namespace Diten.HcmService.Application.Tests.Registry;

/// <summary>AC-92, Ek-11 and Ek-12 — the history, and the four reads that open a sensitive value.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeHistoryTests(HcmReplicaSetFixture mongo)
{
    private const string Code = "HCM_PROTECTED_FIELD_UNREADABLE";

    public static TheoryData<string> Tampers => new() { "record", "tenant", "field", "version", "no-version", "byte", "old-new" };

    public static TheoryData<string> NotText => new() { "number", "object", "array" };

    /// <summary>Ek-12 (a): the time decides, whatever the version, the id and the order of writing say.</summary>
    [Fact]
    public async Task The_newest_row_is_first_on_every_page()
    {
        await using var world = new RegistryWorld(mongo, "hcm_history_time");
        var draft = await world.AddDraftAsync("Yapay", "İstek");
        var moment = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero);
        // Written in an order, with versions and ids, that all disagree with the time.
        var rows = new (int Minute, int Version, int Id)[] { (2, 1, 5), (5, 2, 1), (1, 5, 6), (4, 3, 3), (3, 4, 4), (6, 0, 2) };
        foreach (var (minute, version, id) in rows)
        {
            await world.AddHistoryAsync(draft.Id, null, moment.AddMinutes(minute), version, id: Numbered(id));
        }

        var first = await TimesAsync(world.Caller(), $"{Employees}/drafts/{draft.Id:D}/history?length=4");
        var second = await TimesAsync(world.Caller(), $"{Employees}/drafts/{draft.Id:D}/history?start=4&length=4");

        Assert.Equal([6, 5, 4, 3], first.Select(at => at.Minute));
        Assert.Equal([2, 1], second.Select(at => at.Minute));
    }

    /// <summary>Ek-12 (b): at the same instant the higher version is first, then the id.</summary>
    [Fact]
    public async Task At_the_same_instant_the_higher_version_comes_first()
    {
        await using var world = new RegistryWorld(mongo, "hcm_history_version");
        var draft = await world.AddDraftAsync("Yapay", "İstek");
        var moment = new DateTimeOffset(2026, 5, 1, 12, 0, 0, TimeSpan.Zero).AddTicks(7);
        // The lower version has the higher id and is written last, so only the version puts 2 on top.
        await world.AddHistoryAsync(draft.Id, null, moment, 2, id: Numbered(1));
        await world.AddHistoryAsync(draft.Id, null, moment, 1, id: Numbered(9));

        var answer = await world.Caller().GetAsync($"{Employees}/drafts/{draft.Id:D}/history");
        var rows = (await ReadAsync(world, draft.Id)).Select(row => row.Version).ToArray();

        Assert.Equal(2, answer.Data.GetProperty("items").GetArrayLength());
        Assert.Equal([2, 1], rows);
    }

    /// <summary>Ek-12 (c): the row of an edit carries the version the request got by it.</summary>
    [Fact]
    public async Task The_rows_of_two_edits_carry_the_versions_of_the_request()
    {
        await using var world = new RegistryWorld(mongo, "hcm_history_edits");
        var owner = world.Service.Caller(world.Tenant, world.User, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, etag) = await owner.OpenAsync();
        var first = await owner.PatchAsync(id, etag, new { idempotencyKey = "a", legalFirstName = "Bir" });
        await owner.PatchAsync(id, first.Data.GetProperty("eTag").GetString(), new { idempotencyKey = "b", legalFirstName = "İki" });

        Assert.Equal([3, 2, 1], (await ReadAsync(world, id)).Select(row => row.Version));
    }

    [Fact]
    public async Task The_history_of_an_employee_holds_the_rows_of_the_request_it_came_from()
    {
        await using var world = new RegistryWorld(mongo, "hcm_history_both");
        var draft = await world.AddDraftAsync("Yapay", "İstek");
        var (employee, _) = await world.AddEmployeeAsync("E-1", "Yapay", "İstek", fromDraft: draft.Id);
        var other = await world.AddDraftAsync("Başka", "İstek");
        await world.AddHistoryAsync(draft.Id, null, DateTimeOffset.UtcNow.AddDays(-2));
        await world.AddHistoryAsync(null, employee.Id, DateTimeOffset.UtcNow.AddDays(-1));
        await world.AddHistoryAsync(other.Id, null, DateTimeOffset.UtcNow);

        var history = await world.Caller().GetAsync($"{Employees}/{employee.Id:D}/history");

        Assert.Equal(2, history.Data.GetProperty("total").GetInt64());
        Assert.Equal(2, history.Data.GetProperty("items").GetArrayLength());
    }

    /// <summary>AC-92: every way a value can be moved or changed, on all four reads that open it.</summary>
    [Theory]
    [MemberData(nameof(Tampers))]
    public async Task A_moved_or_changed_value_is_500_on_every_read_that_opens_it(string tamper)
    {
        await using var world = new RegistryWorld(mongo, $"hcm_tamper_{tamper.Replace('-', '_')}");
        var scene = await SceneAsync(world);
        var donor = await SceneAsync(world);

        foreach (var (collection, record, path) in new[]
                 {
                     (HcmCollections.Employees, scene.Employee, "Protected"),
                     (HcmCollections.DraftSessions, scene.Draft, "Protected")
                 })
        {
            var own = (await world.RawAsync(collection, record))["Protected"].AsBsonDocument;
            var other = (await world.RawAsync(collection, collection == HcmCollections.Employees ? donor.Employee : donor.Draft))["Protected"].AsBsonDocument;
            await TamperAsync(world, collection, record, path, tamper == "old-new" ? "record" : tamper, own, other);
        }

        var row = (await world.RawAsync(HcmCollections.ChangeHistory, scene.HistoryRow))["Changes"][0].AsBsonDocument;
        var otherRow = (await world.RawAsync(HcmCollections.ChangeHistory, donor.HistoryRow))["Changes"][0].AsBsonDocument;
        switch (tamper)
        {
            case "record":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "Changes.0.NewValue", otherRow["NewValue"]);
                break;
            case "field":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "Changes.0.Field", "PersonalEmail");
                break;
            case "version":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "EncryptionKeyVersion", "k9");
                break;
            case "no-version":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "EncryptionKeyVersion", BsonNull.Value);
                break;
            case "byte":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "Changes.0.NewValue", Flip(row["NewValue"].AsString));
                break;
            case "old-new":
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "Changes.0.NewValue", row["OldValue"]);
                break;
            case "tenant":
                // The values were sealed for another tenant.
                await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "Changes.0.NewValue",
                    (await ForeignHistoryAsync(world))["Changes"][0]["NewValue"]);
                break;
        }

        var before = await SnapshotAsync(world, scene);
        foreach (var (address, request) in scene.Reads)
        {
            var answer = await world.Caller().GetAsync(address);
            Assert.True(answer.Status == HttpStatusCode.InternalServerError, $"{address}: {answer.Status} {answer.Body}");
            Assert.Equal([Code], answer.Errors);
            if (request)
            {
                Assert.Equal(["eTag", "requestStatus"], answer.Data.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal));
            }
            else
            {
                Assert.Equal(JsonValueKind.Null, answer.Data.ValueKind);
            }

            Assert.DoesNotContain("1984", answer.Body, StringComparison.Ordinal);
            Assert.DoesNotContain("@example.test", answer.Body, StringComparison.Ordinal);
        }

        Assert.Equal(before, await SnapshotAsync(world, scene));
        AssertLogHoldsNoValue(world);
    }

    /// <summary>Ek-11: a value that is not even text is the same error; nothing else is affected and nothing is rewritten.</summary>
    [Theory]
    [MemberData(nameof(NotText))]
    public async Task A_value_that_is_not_text_is_the_same_500_and_leaves_the_document_as_it_is(string kind)
    {
        await using var world = new RegistryWorld(mongo, $"hcm_nottext_{kind}");
        BsonValue wrong = kind switch
        {
            "number" => new BsonInt32(12345),
            "object" => new BsonDocument("secret", "nesne-degeri"),
            _ => new BsonArray { "dizi-degeri" }
        };

        foreach (var target in new[] { "value", "keyVersion", "history-old", "history-new" })
        {
            var scene = await SceneAsync(world);
            switch (target)
            {
                case "value":
                    // All three, so that none of them depends on a reading that is not guarded.
                    foreach (var field in new[] { "DateOfBirth", "PersonalEmail", "MobilePhone" })
                    {
                        await world.SetRawAsync(HcmCollections.Employees, scene.Employee, $"Protected.{field}", wrong);
                        await world.SetRawAsync(HcmCollections.DraftSessions, scene.Draft, $"Protected.{field}", wrong);
                    }

                    break;
                case "keyVersion":
                    await world.SetRawAsync(HcmCollections.Employees, scene.Employee, "Protected.EncryptionKeyVersion", wrong);
                    await world.SetRawAsync(HcmCollections.DraftSessions, scene.Draft, "Protected.EncryptionKeyVersion", wrong);
                    await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow, "EncryptionKeyVersion", wrong);
                    break;
                default:
                    await world.SetRawAsync(HcmCollections.ChangeHistory, scene.HistoryRow,
                        target == "history-old" ? "Changes.0.OldValue" : "Changes.0.NewValue", wrong);
                    break;
            }

            var before = await SnapshotAsync(world, scene);
            // A history fault is only met by the two history reads; a record fault by the profile and the summary.
            var broken = scene.Reads.Where((_, index) => target switch
            {
                "value" => index is 0 or 2,
                "keyVersion" => true,
                _ => index is 1 or 3
            });
            foreach (var (address, request) in broken)
            {
                var answer = await world.Caller().GetAsync(address);
                Assert.True(answer.Status == HttpStatusCode.InternalServerError, $"{target} {address}: {answer.Status} {answer.Body}");
                Assert.Equal([Code], answer.Errors);
                Assert.DoesNotContain("12345", answer.Body, StringComparison.Ordinal);
                Assert.DoesNotContain("degeri", answer.Body, StringComparison.Ordinal);
                if (!request)
                {
                    Assert.Equal(JsonValueKind.Null, answer.Data.ValueKind);
                }
            }

            foreach (var (address, _) in scene.Reads)
            {
                Assert.Equal(HttpStatusCode.OK, (await world.Caller(WithoutSensitive).GetAsync(address)).Status);
            }

            Assert.Equal(HttpStatusCode.OK, (await world.Caller().GetAsync(Employees)).Status);
            Assert.Equal(before, await SnapshotAsync(world, scene));
        }

        AssertLogHoldsNoValue(world);
    }

    [Fact]
    public async Task Reading_and_writing_a_draft_never_turns_a_value_that_is_not_text_into_another()
    {
        await using var world = new RegistryWorld(mongo, "hcm_nottext_write");
        var draft = await world.AddDraftAsync("Yapay", "Taslak");
        await world.SetRawAsync(HcmCollections.DraftSessions, draft.Id, "Protected.MobilePhone", new BsonInt32(4242));

        await world.InUnitOfWorkAsync(async (services, token) =>
        {
            var repository = services.GetRequiredService<IEmployeeDraftSessionRepository>();
            var read = (await repository.GetByIdAsync(world.Tenant, draft.Id, token))!;
            read.WorkMode = "full-time";
            await repository.ReplaceAsync(read, read.Version, token);
        });

        var stored = await world.RawAsync(HcmCollections.DraftSessions, draft.Id);
        Assert.Equal("full-time", stored["WorkMode"].AsString);
        Assert.Equal(new BsonInt32(4242), stored["Protected"]["MobilePhone"]);
    }

    private sealed record Scene(Guid Employee, Guid Draft, Guid HistoryRow, (string Address, bool OfRequest)[] Reads);

    /// <summary>An employee that came from a request, with one history row holding an encrypted old and new value.</summary>
    private static async Task<Scene> SceneAsync(RegistryWorld world)
    {
        var draft = await world.AddDraftAsync("Yapay", "İstek");
        var (employee, _) = await world.AddEmployeeAsync($"E-{Guid.NewGuid():N}", "Yapay", "İstek", fromDraft: draft.Id);
        var row = await world.AddHistoryAsync(draft.Id, null, DateTimeOffset.UtcNow, changes:
            [new EmployeeFieldChange { Field = "DateOfBirth", OldValue = "1984-01-01", NewValue = "1984-02-02" }]);
        return new Scene(employee.Id, draft.Id, row.Id,
        [
            ($"{Employees}/{employee.Id:D}", false),
            ($"{Employees}/{employee.Id:D}/history", false),
            ($"{Employees}/drafts/{draft.Id:D}/summary", true),
            ($"{Employees}/drafts/{draft.Id:D}/history", true)
        ]);
    }

    private static async Task<BsonDocument> ForeignHistoryAsync(RegistryWorld world)
    {
        var row = await world.AddHistoryAsync(Guid.NewGuid(), null, DateTimeOffset.UtcNow, tenant: Guid.NewGuid(), changes:
            [new EmployeeFieldChange { Field = "DateOfBirth", OldValue = "1984-03-03", NewValue = "1984-04-04" }]);
        return await world.RawAsync(HcmCollections.ChangeHistory, row.Id);
    }

    private static async Task TamperAsync(
        RegistryWorld world, string collection, Guid id, string path, string tamper, BsonDocument own, BsonDocument other)
    {
        switch (tamper)
        {
            case "record":
                await world.SetRawAsync(collection, id, $"{path}.PersonalEmail", other["PersonalEmail"]);
                break;
            case "tenant":
                var foreignTenant = Guid.NewGuid();
                var foreign = await world.AddDraftAsync("Yabancı", "Kayıt", tenant: foreignTenant);
                await world.SetRawAsync(collection, id, $"{path}.PersonalEmail",
                    (await world.RawAsync(HcmCollections.DraftSessions, foreign.Id))["Protected"]["PersonalEmail"]);
                break;
            case "field":
                await world.SetRawAsync(collection, id, $"{path}.PersonalEmail", own["MobilePhone"]);
                break;
            case "version":
                await world.SetRawAsync(collection, id, $"{path}.EncryptionKeyVersion", "k9");
                break;
            case "no-version":
                await world.SetRawAsync(collection, id, $"{path}.EncryptionKeyVersion", BsonNull.Value);
                break;
            case "byte":
                await world.SetRawAsync(collection, id, $"{path}.PersonalEmail", Flip(own["PersonalEmail"].AsString));
                break;
        }
    }

    private static string Flip(string value)
    {
        var bytes = Convert.FromBase64String(value);
        bytes[^1] ^= 1;
        return Convert.ToBase64String(bytes);
    }

    private static async Task<string> SnapshotAsync(RegistryWorld world, Scene scene)
        => string.Concat(
            (await world.RawAsync(HcmCollections.Employees, scene.Employee)).ToJson(),
            (await world.RawAsync(HcmCollections.DraftSessions, scene.Draft)).ToJson(),
            (await world.RawAsync(HcmCollections.ChangeHistory, scene.HistoryRow)).ToJson());

    private static void AssertLogHoldsNoValue(RegistryWorld world)
    {
        var text = world.Service.Logs.Text;
        // Nor a key of the field protection, as it is set or as bytes written another way.
        var keys = HcmTestKeys.OfThisRun.Values.OfType<string>().Where(value => value.Length >= 32)
            .SelectMany(value => new[] { value, Convert.ToHexString(Convert.FromBase64String(value)) })
            .ToArray();
        Assert.NotEmpty(keys);
        foreach (var absent in new[] { "1984-0", "@example.test", "nesne-degeri", "dizi-degeri", "12345" }.Concat(keys))
        {
            Assert.DoesNotContain(absent, text, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Contains(world.Service.Logs.Entries, entry => entry.Level == LogLevel.Error && entry.Message.Contains("Record=", StringComparison.Ordinal));
    }

    private static Guid Numbered(int number) => Guid.Parse($"00000000-0000-0000-0000-{number:D12}");

    private static async Task<List<DateTimeOffset>> TimesAsync(HcmCaller caller, string address)
        => (await caller.GetAsync(address)).Data.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("occurredAtUtc").GetDateTimeOffset())
            .ToList();

    private static async Task<IReadOnlyList<EmployeeChangeHistory>> ReadAsync(RegistryWorld world, Guid draft)
    {
        IReadOnlyList<EmployeeChangeHistory> rows = [];
        await world.InUnitOfWorkAsync(async (services, token) =>
            rows = (await services.GetRequiredService<IEmployeeChangeHistoryRepository>().ListPageAsync(world.Tenant, null, [draft], 0, 50, token)).Items);
        return rows;
    }
}
