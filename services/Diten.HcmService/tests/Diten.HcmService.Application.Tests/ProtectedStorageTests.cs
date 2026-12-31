using System.Globalization;
using System.Net;
using System.Text;
using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>AC-84 and AC-87 — what the whole database holds after real requests, read as raw documents.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class ProtectedStorageTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_protected_storage";
    private const string Email = "yapay.kisi@example.test";
    private const string ChangedEmail = "baska@example.test";
    private const string Phone = "+90 555 010 20 30";
    private static readonly DateOnly BirthDate = new(1987, 11, 23);
    private static readonly DateOnly ChangedBirthDate = new(1988, 1, 2);

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);

    [Fact]
    public async Task No_collection_and_no_index_holds_a_sensitive_value_in_the_clear()
    {
        var tenant = Guid.NewGuid();
        var caller = _service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, saved) = await SaveAsync(caller, "a");

        // A change and an emptied field, so that the history holds old values as well.
        var changed = await caller.PatchAsync(id, saved.Data.GetProperty("eTag").GetString(), new
        {
            idempotencyKey = "change",
            personalEmail = ChangedEmail,
            mobilePhone = (string?)null,
            dateOfBirth = ChangedBirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        });
        Assert.Equal(HttpStatusCode.OK, changed.Status);

        var employee = await AddEmployeeAsync(tenant);
        var stored = (await Db.DocumentAsync(HcmCollections.Employees, employee))!["Protected"].AsBsonDocument;
        Assert.All(new[] { "DateOfBirth", "PersonalEmail", "MobilePhone" }, field => Assert.False(string.IsNullOrEmpty(stored[field].AsString)));

        var history = await Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory)
            .Find(new BsonDocument("TenantId", tenant.ToString("D"))).ToListAsync();
        var sensitive = history.SelectMany(row => row["Changes"].AsBsonArray).Select(change => change.AsBsonDocument)
            .Where(change => change["Field"].AsString is "DateOfBirth" or "PersonalEmail" or "MobilePhone").ToArray();
        Assert.Equal(6, sensitive.Length);
        Assert.Equal(3, sensitive.Count(change => !change["OldValue"].IsBsonNull));
        Assert.All(history.Skip(1), row => Assert.Equal("k1", row["EncryptionKeyVersion"].AsString));

        var scanned = new List<string>();
        foreach (var name in await (await Db.ListCollectionNamesAsync()).ToListAsync())
        {
            var collection = Db.GetCollection<BsonDocument>(name);
            foreach (var document in await collection.Find(new BsonDocument()).ToListAsync())
            {
                AssertHoldsNoClearValue(document, name);
                scanned.Add(name);
            }

            foreach (var index in await (await collection.Indexes.ListAsync()).ToListAsync())
            {
                AssertHoldsNoClearValue(index, name);
                Assert.DoesNotContain("DateOfBirth", index["key"].AsBsonDocument.Names);
            }
        }

        Assert.All(
            new[]
            {
                HcmCollections.DraftSessions, HcmCollections.Employees, HcmCollections.EmploymentRecords,
                HcmCollections.ChangeHistory, HcmCollections.ProtectionKeys, CentralAuditOutboxRecord.CollectionName
            },
            name => Assert.Contains(name, scanned));
    }

    [Fact]
    public async Task The_owner_reads_back_exactly_what_was_written()
    {
        var caller = _service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, _) = await SaveAsync(caller, "a");

        var read = (await caller.GetAsync(HcmDrafts.PathOf(id))).Data;

        Assert.Equal("1987-11-23", read.GetProperty("dateOfBirth").GetString());
        Assert.Equal(Email, read.GetProperty("personalEmail").GetString());
        Assert.Equal(Phone, read.GetProperty("mobilePhone").GetString());
    }

    [Fact]
    public async Task The_same_value_is_encrypted_differently_but_found_by_the_same_digest_inside_one_tenant_only()
    {
        var (tenant, other) = (Guid.NewGuid(), Guid.NewGuid());
        var first = await ProtectedAsync(tenant, " Yapay.Kisi@Example.test ");
        var second = await ProtectedAsync(tenant, Email);
        var elsewhere = await ProtectedAsync(other, Email);

        foreach (var field in new[] { "DateOfBirth", "PersonalEmail", "MobilePhone" })
        {
            Assert.NotEqual(first[field].AsString, second[field].AsString);
        }

        foreach (var digest in new[] { "DateOfBirthDigest", "PersonalEmailDigest" })
        {
            Assert.Equal(first[digest].AsString, second[digest].AsString);
            Assert.NotEqual(first[digest].AsString, elsewhere[digest].AsString);
        }

        // Nobody is searched by phone, so it has no digest.
        Assert.False(first.Contains("MobilePhoneDigest"));
    }

    /// <summary>One record carries one key version, so a change of one value encrypts all of them again; an unrelated change none.</summary>
    [Fact]
    public async Task One_changed_sensitive_value_renews_all_and_another_field_renews_none()
    {
        var caller = _service.Caller(Guid.NewGuid(), null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);
        var (id, saved) = await SaveAsync(caller, "a");
        var before = (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Protected"].AsBsonDocument;

        var named = await caller.PatchAsync(id, saved.Data.GetProperty("eTag").GetString(), new { idempotencyKey = "n", legalFirstName = "Yapay" });
        Assert.Equal(before, (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Protected"].AsBsonDocument);

        await caller.PatchAsync(id, named.Data.GetProperty("eTag").GetString(), new { idempotencyKey = "m", mobilePhone = "1234567" });
        var after = (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Protected"].AsBsonDocument;
        Assert.NotEqual(before["DateOfBirth"].AsString, after["DateOfBirth"].AsString);
        Assert.NotEqual(before["PersonalEmail"].AsString, after["PersonalEmail"].AsString);
        Assert.Equal(before["DateOfBirthDigest"].AsString, after["DateOfBirthDigest"].AsString);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    /// <summary>An employee with the three values, written by the service's own repository.</summary>
    private async Task<Guid> AddEmployeeAsync(Guid tenant)
    {
        using var scope = _service.Services.CreateScope();
        var employee = new Employee { TenantId = tenant, PersonId = Guid.NewGuid(), EmployeeNumber = "E-1", LegalFirstName = "Yapay", LegalLastName = "Kişi" };
        var values = new EmployeeSensitiveValues(BirthDate, Email, Phone);
        employee.ReplaceSensitiveValues(
            values,
            scope.ServiceProvider.GetRequiredService<IEmployeeFieldProtector>().Seal(EmployeeProtectedRecord.Employee(tenant, employee.Id), values));
        var employment = new EmploymentRecord { TenantId = tenant, EmployeeId = employee.Id, PositionId = Guid.NewGuid(), StartDate = new DateOnly(2027, 1, 1) };
        employment.ChangeStatus(EmploymentStatuses.Pending);

        await scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                await scope.ServiceProvider.GetRequiredService<IEmployeeRepository>().AddWithEmploymentAsync(employee, employment, token);
                return true;
            },
            CancellationToken.None);
        return employee.Id;
    }

    private async Task<BsonDocument> ProtectedAsync(Guid tenant, string email)
    {
        var (id, _) = await SaveAsync(_service.Caller(tenant, null, HcmDrafts.DraftPermission, HcmDrafts.WidePermission), "a", email);
        return (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!["Protected"].AsBsonDocument;
    }

    private static async Task<(Guid Id, HcmResult Saved)> SaveAsync(HcmCaller caller, string key, string email = Email)
    {
        var (id, etag) = await caller.OpenAsync(key);
        var saved = await caller.PatchAsync(id, etag, new
        {
            idempotencyKey = "save",
            dateOfBirth = BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            personalEmail = email,
            mobilePhone = Phone
        });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);
        return (id, saved);
    }

    /// <summary>The first values and the ones they were changed to: the record itself holds the second ones.</summary>
    private static DateOnly[] BirthDates => [BirthDate, ChangedBirthDate];

    private static IEnumerable<string> ClearTexts
        => BirthDates.SelectMany(day => new[] { "yyyy-MM-dd", "dd.MM.yyyy", "yyyyMMdd" }
                .Select(format => day.ToString(format, CultureInfo.InvariantCulture)))
            .Concat([Email, ChangedEmail, Phone, "555 010"]);

    private static long[] NumbersOf(DateOnly day)
        =>
        [
            day.DayNumber,
            (day.Year * 10000) + (day.Month * 100) + day.Day,
            day.ToDateTime(TimeOnly.MinValue).Ticks,
            new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero).ToUnixTimeSeconds()
        ];

    /// <summary>Looks for the values as text, as base64 of the text, as a date, and as the numbers a day can be stored as.</summary>
    private static void AssertHoldsNoClearValue(BsonValue value, string where)
    {
        switch (value)
        {
            case BsonDocument document:
                foreach (var element in document)
                {
                    AssertHoldsNoClearValue(element.Value, $"{where}.{element.Name}");
                }

                Assert.DoesNotContain(BirthDates, day =>
                    document.TryGetValue("Year", out var year) && year == day.Year
                    && document.TryGetValue("Month", out var month) && month == day.Month);
                break;
            case BsonArray array:
                foreach (var item in array)
                {
                    AssertHoldsNoClearValue(item, where);
                }

                break;
            case BsonDateTime date:
                Assert.False(BirthDates.Contains(DateOnly.FromDateTime(date.ToUniversalTime())), $"{where} holds a birth date");
                break;
            case BsonString text:
                foreach (var clear in ClearTexts)
                {
                    Assert.False(text.Value.Contains(clear, StringComparison.OrdinalIgnoreCase), $"{where} holds a clear value");
                    var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(clear)).TrimEnd('=')[..^1];
                    Assert.False(text.Value.Contains(encoded, StringComparison.Ordinal), $"{where} holds a clear value in base64");
                }

                break;
            case BsonInt32 or BsonInt64 or BsonDouble:
                var number = value.ToInt64();
                Assert.False(BirthDates.SelectMany(NumbersOf).Contains(number), $"{where} holds a birth date as a number");
                break;
        }
    }
}
