using System.Net;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Renewal;

/// <summary>AC-88 — the renewal moves every record to the current keys, loses no edit and changes nothing else.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class ProtectionRenewalTests(HcmReplicaSetFixture mongo)
{
    [Fact]
    public async Task While_it_is_switched_off_nothing_changes()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_off").WriteOlderRecordsAsync();
        var before = await SnapshotAsync(world);

        await using var service = world.Service(renew: false);
        Assert.Null(service.StartError());
        await Task.Delay(500);

        Assert.Equal(before, await SnapshotAsync(world));
        Assert.Empty(await world.RenewalRowsAsync());

        // A record of the older key is still found by its digests, and still read.
        var protector = RenewalWorld.Protector(world.NewKeys);
        foreach (var document in new[] { await world.DraftAsync(world.DraftId), await world.EmployeeAsync() })
        {
            var stored = document["Protected"].AsBsonDocument;
            Assert.Equal("k1", stored["DigestKeyVersion"].AsString);
            Assert.Contains(stored["DateOfBirthDigest"].AsString, protector.MatchDigests(world.Tenant, EmployeeMatchKind.DateOfBirth, "1987-11-23"));
            Assert.Contains(stored["PersonalEmailDigest"].AsString, protector.MatchDigests(world.Tenant, EmployeeMatchKind.Email, RenewalWorld.Values.PersonalEmail!));
        }

        var read = await world.Caller(service).GetAsync(HcmDrafts.PathOf(world.DraftId));
        Assert.Equal("1987-11-23", read.Data.GetProperty("dateOfBirth").GetString());
    }

    [Fact]
    public async Task Every_record_moves_to_the_new_keys_and_nothing_else_changes()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_all").WriteOlderRecordsAsync();
        var before = await SnapshotAsync(world);

        var logs = await world.RenewAsync();

        var after = await SnapshotAsync(world);
        Assert.Equal(before.Select(WithoutProtection), after.Select(WithoutProtection));
        Assert.DoesNotContain("\"k1\"", string.Join('\n', after.Select(document => document.ToJson())), StringComparison.Ordinal);

        var protector = RenewalWorld.Protector(world.NewKeys);
        var tenant = world.Tenant;
        foreach (var (record, document) in new[]
                 {
                     (EmployeeProtectedRecord.Draft(tenant, world.DraftId), await world.DraftAsync(world.DraftId)),
                     (EmployeeProtectedRecord.Draft(tenant, world.DeletedDraftId), await world.DraftAsync(world.DeletedDraftId)),
                     (EmployeeProtectedRecord.Employee(tenant, world.EmployeeId), await world.EmployeeAsync())
                 })
        {
            var stored = BsonSerializer.Deserialize<EmployeeProtectedFields>(document["Protected"].AsBsonDocument);
            Assert.Equal(("k2", "k2"), (stored.EncryptionKeyVersion, stored.DigestKeyVersion));
            Assert.Equal(RenewalWorld.Values, protector.Open(record, stored));
            Assert.Contains(stored.DateOfBirthDigest, protector.MatchDigests(tenant, EmployeeMatchKind.DateOfBirth, "1987-11-23"));
        }

        var dates = (await world.HistoryAsync())
            .SelectMany(row => row["Changes"].AsBsonArray.Select(change => (Row: row, Change: change.AsBsonDocument)))
            .Where(item => item.Change["Field"] == "DateOfBirth" && !item.Change["OldValue"].IsBsonNull).ToArray();
        var (dateRow, date) = Assert.Single(dates);
        var history = EmployeeProtectedRecord.History(tenant, Guid.Parse(dateRow["_id"].AsString));
        Assert.Equal("1980-01-01", protector.OpenHistoryValue(history, "DateOfBirth", EmployeeHistorySlot.Old, "k2", date["OldValue"].AsString));
        Assert.Equal("1987-11-23", protector.OpenHistoryValue(history, "DateOfBirth", EmployeeHistorySlot.New, "k2", date["NewValue"].AsString));

        // Drafts, employees and history: one batch and one row each, filed under the tenant, done by the system.
        var rows = await world.RenewalRowsAsync();
        Assert.Equal(3, rows.Count);
        var key = await world.Db.GetCollection<BsonDocument>(HcmCollections.ProtectionKeys)
            .Find(new BsonDocument { { "KeyKind", "Encryption" }, { "KeyVersion", "k2" } }).SingleAsync();
        Assert.All(rows, row =>
        {
            Assert.True(row.IsSuccess());
            Assert.Equal("EmployeeProtectionKeyCheck", row["EntityType"].AsString);
            Assert.Equal(key["_id"].AsString, row["EntityId"].AsString);
            Assert.Equal("System", row["ActorType"].AsString);
            Assert.True(row["ActorId"].IsBsonNull);
            Assert.Equal("Update", row["Operation"].AsString);
        });

        // What the row does not say is in the log line of the same batch: collection, count, older and new version.
        var lines = RenewalWorld.Lines(logs, LogLevel.Information, "Field protection renewed.").Select(line => line.Message.TrimEnd()).ToArray();
        Assert.Equal(rows.Count, lines.Length);
        var written = rows.Select(row => Assert.Single(lines, line => line.EndsWith($" CorrelationId={row["CorrelationId"].AsString}", StringComparison.Ordinal)));
        Assert.Equal(
            [
                "Field protection renewed. Collection=ChangeHistory Records=2 From=k1 To=k2",
                "Field protection renewed. Collection=DraftSessions Records=2 From=k1 To=k2",
                "Field protection renewed. Collection=Employees Records=1 From=k1 To=k2"
            ],
            written.Select(line => line[..line.LastIndexOf(" CorrelationId=", StringComparison.Ordinal)]).Order(StringComparer.Ordinal));
        Assert.Equal(rows.Count, rows.Select(row => row["CorrelationId"].AsString).Distinct().Count());
        AssertHoldsNoValueAndNoKey(logs, world);

        // Now the older keys can be taken out.
        var onlyNew = new Dictionary<string, string?>(world.NewKeys)
        {
            [$"{EmployeeProtectionSettings.EncryptionKeys}:k1"] = null,
            [$"{EmployeeProtectionSettings.DigestKeys}:k1"] = null
        };
        await using var service = world.Service(renew: false, onlyNew);
        Assert.Equal("1987-11-23", (await world.Caller(service).GetAsync(HcmDrafts.PathOf(world.DraftId))).Data.GetProperty("dateOfBirth").GetString());
    }

    /// <summary>First only the key of the digests is new, then only that of the encryption: each row and line names the one that changed.</summary>
    [Fact]
    public async Task A_batch_names_the_key_that_changed()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_kind").WriteOlderRecordsAsync();
        var onlyDigest = new Dictionary<string, string?>(world.NewKeys) { [EmployeeProtectionSettings.CurrentEncryptionKeyVersion] = "k1" };

        var logs = await world.RenewAsync(onlyDigest);

        var digestRows = await world.RenewalRowsAsync();
        await AssertBatchesAsync(logs, digestRows, EmployeeProtectionKeyKind.Digest, "DraftSessions Records=2", "Employees Records=1");
        var stored = (await world.DraftAsync(world.DraftId))["Protected"];
        Assert.Equal(("k1", "k2"), (stored["EncryptionKeyVersion"].AsString, stored["DigestKeyVersion"].AsString));

        logs = await world.RenewAsync();

        var encryptionRows = (await world.RenewalRowsAsync()).Skip(digestRows.Count).ToArray();
        await AssertBatchesAsync(logs, encryptionRows, EmployeeProtectionKeyKind.Encryption, "ChangeHistory Records=2", "DraftSessions Records=2", "Employees Records=1");

        async Task AssertBatchesAsync(CapturedLogs written, IReadOnlyList<BsonDocument> rows, EmployeeProtectionKeyKind kind, params string[] batches)
        {
            var key = await world.KeyCheckIdAsync(kind, "k2");
            Assert.All(rows, row => Assert.Equal(key, row["EntityId"].AsString));
            var lines = RenewalWorld.Lines(written, LogLevel.Information, "Field protection renewed.");
            Assert.Equal(batches.Length, lines.Count);
            Assert.Equal(
                batches.Select(batch => $"Field protection renewed. Collection={batch} From=k1 To=k2"),
                rows.Select(row => RenewalWorld.LineOf(row, lines)).Order(StringComparer.Ordinal));
            AssertHoldsNoValueAndNoKey(written, world);
        }
    }

    [Fact]
    public async Task A_batch_that_changed_both_keys_names_the_encryption()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_both").WriteOlderRecordsAsync();
        await AddDraftWithOlderDigestsAsync(world);

        var logs = await world.RenewAsync();

        // Two drafts of both older keys and one that lacks only the new digests are one batch.
        var lines = RenewalWorld.Lines(logs, LogLevel.Information, "Collection=DraftSessions");
        var row = Assert.Single(await world.RenewalRowsAsync(), row => lines.Any(line => line.Message.Contains(row["CorrelationId"].AsString, StringComparison.Ordinal)));
        Assert.Equal("Field protection renewed. Collection=DraftSessions Records=3 From=k1 To=k2", RenewalWorld.LineOf(row, lines));
        Assert.Equal(await world.KeyCheckIdAsync(EmployeeProtectionKeyKind.Encryption, "k2"), row["EntityId"].AsString);
    }

    /// <summary>The draft of the older encryption was saved by its owner in between, so the batch only moved the digests of the other.</summary>
    [Fact]
    public async Task A_record_that_was_left_out_does_not_decide_which_key_the_batch_names()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_left_out").WriteOlderRecordsAsync();
        await AddDraftWithOlderDigestsAsync(world);
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).DeleteOneAsync(new BsonDocument("_id", world.DeletedDraftId.ToString("D")));
        await using var other = world.Service(renew: false);
        var owner = world.Caller(other);
        var version = (await world.DraftAsync(world.DraftId))["Version"].AsInt32;

        var edits = 0;
        await using var renewing = world.Service(renew: true).WithServices(services => services.AddSingleton<IEmployeeFieldProtector>(provider =>
            new HookedProtector(Original(provider), beforeSeal: record =>
            {
                if (record.RecordId == world.DraftId && Interlocked.Increment(ref edits) == 1)
                {
                    var saved = Task.Run(() => owner.PatchAsync(world.DraftId, $"\"{version}\"", new { idempotencyKey = "during", mobilePhone = "+90 777 000 00 00" })).GetAwaiter().GetResult();
                    Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
                }
            })));
        Assert.Null(renewing.StartError());
        await RenewalWorld.WaitForAsync(renewing.Logs, RenewalWorld.FinishLine);

        var lines = RenewalWorld.Lines(renewing.Logs, LogLevel.Information, "Collection=DraftSessions");
        var row = Assert.Single(await world.RenewalRowsAsync(), row => lines.Any(line => line.Message.Contains(row["CorrelationId"].AsString, StringComparison.Ordinal)));
        Assert.Equal("Field protection renewed. Collection=DraftSessions Records=1 From=k1 To=k2", RenewalWorld.LineOf(row, lines));
        Assert.Equal(await world.KeyCheckIdAsync(EmployeeProtectionKeyKind.Digest, "k2"), row["EntityId"].AsString);
    }

    [Fact]
    public async Task A_run_that_broke_off_goes_on_where_it_was_with_one_audit_row_for_each_batch()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_resume").WriteOlderRecordsAsync();
        await world.AddDraftsAsync(118);

        // 120 drafts are two batches; the 101st value read breaks the second one off.
        var opened = 0;
        await using (var broken = world.Service(renew: true).WithServices(services => services.AddSingleton<IEmployeeFieldProtector>(provider =>
                         new HookedProtector(Original(provider), beforeOpen: _ =>
                         {
                             if (Interlocked.Increment(ref opened) == 101)
                             {
                                 throw new InvalidOperationException("broken off");
                             }
                         }))))
        {
            Assert.Null(broken.StartError());
            await RenewalWorld.WaitForAsync(broken.Logs, "is tried again");
        }

        Assert.Equal(20, await OutdatedDraftsAsync(world));
        var rows = await world.RenewalRowsAsync();
        Assert.Single(rows, row => row.IsSuccess());
        Assert.Single(rows, row => !row.IsSuccess()).AssertRefusal("hcm.employee.protection-renewed", "Failed", "HCM_UNEXPECTED");

        await world.RenewAsync();

        Assert.Equal(0, await OutdatedDraftsAsync(world));
        rows = await world.RenewalRowsAsync();
        Assert.Equal(4, rows.Count(row => row.IsSuccess()));

        // Two batches of one collection and one tenant are told apart too, and so is the one that broke off.
        Assert.Equal(rows.Count, rows.Select(row => row["CorrelationId"].AsString).Distinct().Count());
    }

    [Fact]
    public async Task An_edit_of_the_owner_during_the_renewal_is_not_lost()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_edit").WriteOlderRecordsAsync();
        await using var other = world.Service(renew: false);
        var owner = world.Caller(other);
        var version = (await world.DraftAsync(world.DraftId))["Version"].AsInt32;

        // The owner saves between the moment the renewal reads the draft and the moment it writes it.
        var edits = 0;
        await using var renewing = world.Service(renew: true).WithServices(services => services.AddSingleton<IEmployeeFieldProtector>(provider =>
            new HookedProtector(Original(provider), beforeSeal: record =>
            {
                if (record.RecordId == world.DraftId && Interlocked.Increment(ref edits) == 1)
                {
                    var saved = Task.Run(() => owner.PatchAsync(world.DraftId, $"\"{version}\"", new { idempotencyKey = "during", mobilePhone = "+90 777 000 00 00" })).GetAwaiter().GetResult();
                    Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
                }
            })));
        Assert.Null(renewing.StartError());
        await RenewalWorld.WaitForAsync(renewing.Logs, RenewalWorld.FinishLine);

        var read = await owner.GetAsync(HcmDrafts.PathOf(world.DraftId));
        Assert.Equal(1, edits);
        Assert.Equal("+90 777 000 00 00", read.Data.GetProperty("mobilePhone").GetString());
        var stored = await world.DraftAsync(world.DraftId);
        Assert.Equal(version + 1, stored["Version"].AsInt32);
        Assert.Equal("k2", stored["Protected"]["EncryptionKeyVersion"].AsString);
        Assert.Equal(0, await OutdatedDraftsAsync(world));
    }

    private static readonly DateOnly Kept = new(1966, 6, 7);

    /// <summary>A draft that holds the date its owner had entered besides the record's.</summary>
    private static async Task<Guid> AddDraftWithKeptDateAsync(RenewalWorld world, bool alone = false)
        => (await world.AddDraftsAsync(1, draft =>
        {
            var values = (alone ? EmployeeSensitiveValues.Empty : RenewalWorld.Values) with { EnteredDateOfBirth = Kept };
            draft.ReplaceSensitiveValues(values, RenewalWorld.Protector(world.OlderKeys).Seal(EmployeeProtectedRecord.Draft(draft.TenantId, draft.Id), values));
        })).Single();

    private static async Task<EmployeeSensitiveValues> OpenedAsync(RenewalWorld world, Guid draftId)
    {
        var stored = await world.DraftAsync(draftId);
        Assert.Equal("k2", stored["Protected"]["EncryptionKeyVersion"].AsString);
        return RenewalWorld.Protector(world.NewKeys).Open(EmployeeProtectedRecord.Draft(world.Tenant, draftId),
            BsonSerializer.Deserialize<EmployeeProtectedFields>(stored["Protected"].AsBsonDocument));
    }

    /// <summary>MOD-0251 AC-111.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task The_kept_date_of_birth_is_renewed_with_the_others(bool alone)
    {
        var world = await new RenewalWorld(mongo, alone ? "hcm_renewal_kept_alone" : "hcm_renewal_kept").WriteOlderRecordsAsync();
        var draft = await AddDraftWithKeptDateAsync(world, alone);

        await world.RenewAsync();

        Assert.Equal((alone ? EmployeeSensitiveValues.Empty : RenewalWorld.Values) with { EnteredDateOfBirth = Kept }, await OpenedAsync(world, draft));
        Assert.Equal(0, await OutdatedDraftsAsync(world));
    }

    /// <summary>Only the kept date changes between the reading and the writing of the renewal, so only its own condition can notice it.</summary>
    [Fact]
    public async Task A_kept_date_that_changes_during_the_renewal_is_not_written_over()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_kept_edit").WriteOlderRecordsAsync();
        var draft = await AddDraftWithKeptDateAsync(world);
        var changed = new DateOnly(1967, 7, 8);
        var text = RenewalWorld.Protector(world.OlderKeys)
            .Seal(EmployeeProtectedRecord.Draft(world.Tenant, draft), EmployeeSensitiveValues.Empty with { EnteredDateOfBirth = changed })!.EnteredDateOfBirth;
        var edits = 0;
        await using var renewing = world.Service(renew: true).WithServices(services => services.AddSingleton<IEmployeeFieldProtector>(provider =>
            new HookedProtector(Original(provider), beforeSeal: record =>
            {
                if (record.RecordId == draft && Interlocked.Increment(ref edits) == 1)
                {
                    world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOne(
                        new BsonDocument("_id", draft.ToString("D")),
                        new BsonDocument("$set", new BsonDocument("Protected.EnteredDateOfBirth", text)));
                }
            })));
        Assert.Null(renewing.StartError());
        await RenewalWorld.WaitForAsync(renewing.Logs, RenewalWorld.FinishLine);

        Assert.True(edits > 1, "the draft was not read again");
        Assert.Equal(changed, (await OpenedAsync(world, draft)).EnteredDateOfBirth);
    }

    [Theory]
    [InlineData("text")]
    [InlineData("number")]
    public async Task A_draft_whose_kept_date_is_broken_is_left_as_it_is_and_named(string damage)
    {
        var world = await new RenewalWorld(mongo, $"hcm_renewal_kept_{damage}").WriteOlderRecordsAsync();
        var draft = await AddDraftWithKeptDateAsync(world);
        await world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", draft.ToString("D")),
            new BsonDocument("$set", new BsonDocument("Protected.EnteredDateOfBirth", damage == "text" ? "bozuk" : new BsonInt32(5))));
        var before = await world.DraftAsync(draft);

        var logs = await world.RenewAsync();

        Assert.Equal(before, await world.DraftAsync(draft));
        var warning = Assert.Single(RenewalWorld.Lines(logs, LogLevel.Warning, "keeps its older key"));
        Assert.Contains(draft.ToString("D"), warning.Message, StringComparison.Ordinal);
        Assert.Contains("hcm_employee_draft_sessions: 1", Assert.Single(RenewalWorld.Lines(logs, LogLevel.Information, RenewalWorld.FinishLine)).Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_broken_record_is_left_as_it_is_and_named_and_its_key_cannot_be_taken_out()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_broken").WriteOlderRecordsAsync();
        await world.BreakAsync(world.DraftId);
        var before = await world.DraftAsync(world.DraftId);

        var logs = await world.RenewAsync();

        Assert.Equal(before, await world.DraftAsync(world.DraftId));
        Assert.Equal("k2", (await world.DraftAsync(world.DeletedDraftId))["Protected"]["EncryptionKeyVersion"].AsString);
        Assert.Equal("k2", (await world.EmployeeAsync())["Protected"]["EncryptionKeyVersion"].AsString);
        var warning = Assert.Single(RenewalWorld.Lines(logs, LogLevel.Warning, "keeps its older key"));
        Assert.Contains(world.DraftId.ToString("D"), warning.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(RenewalWorld.Values.PersonalEmail!, logs.Text, StringComparison.Ordinal);

        var early = new Dictionary<string, string?>(world.NewKeys) { [$"{EmployeeProtectionSettings.EncryptionKeys}:k1"] = null };
        await using var service = world.Service(renew: false, early);
        Assert.IsType<HcmStartupException>(service.StartError());
    }

    /// <summary>
    /// A value that is not a text, and a version or a tenant that is missing. (A history value that is not a text is not here: the
    /// start already refuses it as a clear one.)
    /// </summary>
    [Fact]
    public async Task Records_that_are_not_in_our_form_are_left_and_named_and_the_others_are_renewed()
    {
        var world = await new RenewalWorld(mongo, "hcm_renewal_form").WriteOlderRecordsAsync();
        await using (var recordsTheNewKeys = world.Service(renew: false))
        {
            Assert.Null(recordsTheNewKeys.StartError());
        }

        var drafts = world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions);
        var noDigestVersion = (await world.AddDraftsAsync(1, keys: world.NewKeys)).Single();
        await SetAsync(drafts, noDigestVersion, new BsonDocument("$set", new BsonDocument("Protected.DigestKeyVersion", BsonNull.Value)));
        var ids = await world.AddDraftsAsync(5);
        await SetAsync(drafts, ids[0], new BsonDocument("$set", new BsonDocument("Protected.PersonalEmail", 5)));
        // Its digests are already of the new key, so only the missing version of the encryption tells that it is not finished.
        await SetAsync(drafts, ids[1], new BsonDocument("$set", new BsonDocument { { "Protected.EncryptionKeyVersion", BsonNull.Value }, { "Protected.DigestKeyVersion", "k2" } }));
        await SetAsync(drafts, ids[2], new BsonDocument("$unset", new BsonDocument("Protected.EncryptionKeyVersion", 1)));
        await SetAsync(drafts, ids[3], new BsonDocument("$unset", new BsonDocument("TenantId", 1)));
        await SetAsync(drafts, ids[4], new BsonDocument("$set", new BsonDocument("TenantId", "not-a-tenant")));

        var history = world.Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory);
        var rows = (await world.HistoryAsync()).Where(row => !row["EncryptionKeyVersion"].IsBsonNull).Select(row => Guid.Parse(row["_id"].AsString)).ToArray();
        Assert.Equal(2, rows.Length);
        await SetAsync(history, rows[0], new BsonDocument("$unset", new BsonDocument("EncryptionKeyVersion", 1)));
        await SetAsync(history, rows[1], new BsonDocument("$set", new BsonDocument("EncryptionKeyVersion", BsonNull.Value)));

        Guid[] broken = [.. ids, .. rows];
        var before = await RawAsync();

        var logs = await world.RenewAsync();

        Assert.Equal(before, await RawAsync());
        Assert.Equal("k2", (await world.DraftAsync(world.DraftId))["Protected"]["EncryptionKeyVersion"].AsString);
        Assert.Equal("k2", (await world.DraftAsync(world.DeletedDraftId))["Protected"]["EncryptionKeyVersion"].AsString);
        Assert.Equal("k2", (await world.EmployeeAsync())["Protected"]["EncryptionKeyVersion"].AsString);
        Assert.Equal("k2", (await world.DraftAsync(noDigestVersion))["Protected"]["DigestKeyVersion"].AsString);
        var warnings = RenewalWorld.Lines(logs, LogLevel.Warning, "keeps its older key");
        Assert.All(broken, id => Assert.Single(warnings, warning => warning.Message.Contains(id.ToString("D"), StringComparison.Ordinal)));
        Assert.Equal(broken.Length, warnings.Count);
        Assert.Contains(
            "hcm_employee_draft_sessions: 5, hcm_employees: 0, hcm_employee_change_history: 2",
            Assert.Single(RenewalWorld.Lines(logs, LogLevel.Information, RenewalWorld.FinishLine)).Message,
            StringComparison.Ordinal);
        Assert.Empty(RenewalWorld.Lines(logs, LogLevel.Warning, "is tried again"));

        async Task<IReadOnlyList<BsonDocument?>> RawAsync()
        {
            var documents = new List<BsonDocument?>();
            foreach (var id in broken)
            {
                documents.Add(await world.Db.DocumentAsync(rows.Contains(id) ? HcmCollections.ChangeHistory : HcmCollections.DraftSessions, id));
            }

            return documents;
        }

        static Task SetAsync(IMongoCollection<BsonDocument> collection, Guid id, BsonDocument change)
            => collection.UpdateOneAsync(new BsonDocument("_id", id.ToString("D")), change);
    }

    /// <summary>A draft that is already encrypted with the new key, but whose digests are still of the older one.</summary>
    private static async Task AddDraftWithOlderDigestsAsync(RenewalWorld world)
    {
        // A service that starts with the new keys records their first use; no record may name a key before that.
        await using (var service = world.Service(renew: false))
        {
            Assert.Null(service.StartError());
        }

        await world.AddDraftsAsync(1, keys: new Dictionary<string, string?>(world.NewKeys) { [EmployeeProtectionSettings.CurrentDigestKeyVersion] = "k1" });
    }

    private static void AssertHoldsNoValueAndNoKey(CapturedLogs logs, RenewalWorld world)
    {
        var keys = world.NewKeys.Where(setting => setting.Key.EndsWith(":k1", StringComparison.Ordinal) || setting.Key.EndsWith(":k2", StringComparison.Ordinal)).ToArray();
        Assert.Equal(4, keys.Length);
        foreach (var clear in new[] { RenewalWorld.Values.PersonalEmail!, RenewalWorld.Values.MobilePhone!, "1987-11-23", "1980-01-01" }.Concat(keys.Select(key => key.Value!)))
        {
            Assert.False(logs.Text.Contains(clear, StringComparison.Ordinal), "the log holds a value or a key");
        }
    }

    private static IEmployeeFieldProtector Original(IServiceProvider provider)
        => new EmployeeFieldProtector(provider.GetRequiredService<IEmployeeProtectionKeyRing>());

    private static Task<long> OutdatedDraftsAsync(RenewalWorld world)
        => world.Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions)
            .CountDocumentsAsync(new BsonDocument("Protected.EncryptionKeyVersion", "k1"));

    private static async Task<IReadOnlyList<BsonDocument>> SnapshotAsync(RenewalWorld world)
        => [await world.DraftAsync(world.DraftId), await world.DraftAsync(world.DeletedDraftId), await world.EmployeeAsync(), .. await world.HistoryAsync()];

    /// <summary>The document without what the renewal may change; everything else has to be the same, the version included.</summary>
    private static BsonDocument WithoutProtection(BsonDocument document)
    {
        var rest = document.DeepClone().AsBsonDocument;
        rest.Remove("Protected");
        rest.Remove("EncryptionKeyVersion");
        foreach (var change in rest.GetValue("Changes", new BsonArray()).AsBsonArray.Where(change => EmployeeSensitiveFieldNames.Contains(change["Field"].AsString)))
        {
            change["OldValue"] = change["OldValue"].IsBsonNull;
            change["NewValue"] = change["NewValue"].IsBsonNull;
        }

        return rest;
    }

    /// <summary>The real protector, with a moment in which the test can do something else.</summary>
    private sealed class HookedProtector(
        IEmployeeFieldProtector protector,
        Action<EmployeeProtectedRecord>? beforeOpen = null,
        Action<EmployeeProtectedRecord>? beforeSeal = null) : IEmployeeFieldProtector
    {
        public string CurrentEncryptionKeyVersion => protector.CurrentEncryptionKeyVersion;

        public EmployeeProtectedFields? Seal(EmployeeProtectedRecord record, EmployeeSensitiveValues values)
        {
            beforeSeal?.Invoke(record);
            return protector.Seal(record, values);
        }

        public EmployeeSensitiveValues Open(EmployeeProtectedRecord record, EmployeeProtectedFields? fields)
        {
            beforeOpen?.Invoke(record);
            return protector.Open(record, fields);
        }

        public string SealHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string value)
            => protector.SealHistoryValue(history, field, slot, value);

        public string OpenHistoryValue(EmployeeProtectedRecord history, string field, EmployeeHistorySlot slot, string? keyVersion, string sealedValue)
            => protector.OpenHistoryValue(history, field, slot, keyVersion, sealedValue);

        public IReadOnlyList<string> MatchDigests(Guid tenantId, EmployeeMatchKind kind, string value)
            => protector.MatchDigests(tenantId, kind, value);
    }
}
