using System.Net;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests.Renewal;

/// <summary>
/// One database whose records were written under <c>k1</c>, and services that already write with <c>k2</c>: a draft with its
/// history through the real endpoints, a deleted draft and an employee beside them.
/// </summary>
internal sealed class RenewalWorld(HcmReplicaSetFixture mongo, string databaseName)
{
    public const string FinishLine = "The renewal of the field protection is finished";
    public const string ForgottenLine = "the renewal is off";

    public static readonly EmployeeSensitiveValues Values = new(new DateOnly(1987, 11, 23), "yapay@example.test", "+90 555 000 00 07");

    public Dictionary<string, string?> OlderKeys { get; } = HcmTestKeys.Settings();

    public Dictionary<string, string?> NewKeys { get; private set; } = [];

    public Guid Tenant { get; } = Guid.NewGuid();

    public Guid Owner { get; } = Guid.NewGuid();

    public Guid DraftId { get; private set; }

    public Guid DeletedDraftId { get; private set; }

    public Guid EmployeeId { get; private set; }

    public IMongoDatabase Db => mongo.Client.GetDatabase(databaseName);

    public async Task<RenewalWorld> WriteOlderRecordsAsync()
    {
        NewKeys = HcmTestKeys.WithNewVersion(OlderKeys);
        await using var service = new HcmApiFactory(mongo.ConnectionString, databaseName).With(OlderKeys);
        var caller = Caller(service);
        (DraftId, var etag) = await caller.OpenAsync();
        var saved = await caller.PatchAsync(DraftId, etag, new { idempotencyKey = "p1", dateOfBirth = "1980-01-01", personalEmail = Values.PersonalEmail, mobilePhone = Values.MobilePhone });
        saved = await caller.PatchAsync(DraftId, saved.Data.GetProperty("eTag").GetString(), new { idempotencyKey = "p2", dateOfBirth = "1987-11-23" });
        Assert.True(saved.Status == HttpStatusCode.OK, saved.Body);

        DeletedDraftId = (await AddDraftsAsync(1, draft => draft.IsDeleted = true)).Single();
        var employee = new Employee { TenantId = Tenant, EmployeeNumber = "E-1" };
        employee.ReplaceSensitiveValues(Values, Protector(OlderKeys).Seal(EmployeeProtectedRecord.Employee(Tenant, employee.Id), Values));
        await Db.GetCollection<Employee>(HcmCollections.Employees).InsertOneAsync(employee);
        EmployeeId = employee.Id;
        return this;
    }

    /// <summary>Drafts of the same tenant and owner under the given keys, the older ones when none are given.</summary>
    public async Task<IReadOnlyList<Guid>> AddDraftsAsync(int count, Action<EmployeeDraftSession>? change = null, IReadOnlyDictionary<string, string?>? keys = null)
    {
        var protector = Protector(keys ?? OlderKeys);
        var drafts = Enumerable.Range(0, count).Select(_ =>
        {
            var draft = new EmployeeDraftSession { TenantId = Tenant, OwnerUserId = Owner, CreateIdempotencyKeyHash = Guid.NewGuid().ToString("N") };
            draft.ReplaceSensitiveValues(Values, protector.Seal(EmployeeProtectedRecord.Draft(Tenant, draft.Id), Values));
            change?.Invoke(draft);
            return draft;
        }).ToArray();
        await Db.GetCollection<EmployeeDraftSession>(HcmCollections.DraftSessions).InsertManyAsync(drafts);
        return drafts.Select(draft => draft.Id).ToArray();
    }

    /// <summary>Changes one byte of an encrypted value of a draft.</summary>
    public async Task BreakAsync(Guid draftId)
    {
        var bytes = Convert.FromBase64String((await DraftAsync(draftId))["Protected"]["PersonalEmail"].AsString);
        bytes[20] ^= 1;
        await Db.GetCollection<BsonDocument>(HcmCollections.DraftSessions).UpdateOneAsync(
            new BsonDocument("_id", draftId.ToString("D")),
            new BsonDocument("$set", new BsonDocument("Protected.PersonalEmail", Convert.ToBase64String(bytes))));
    }

    public HcmApiFactory Service(bool renew, IReadOnlyDictionary<string, string?>? keys = null)
        => new HcmApiFactory(mongo.ConnectionString, databaseName)
            .With(keys ?? NewKeys)
            .With(EmployeeProtectionSettings.RenewalEnabled, renew ? "true" : null);

    public HcmCaller Caller(HcmApiFactory service) => service.Caller(Tenant, Owner, HcmDrafts.DraftPermission, HcmDrafts.WidePermission);

    /// <summary>Starts a service that renews, waits until it says that it is finished, and returns its log.</summary>
    public async Task<CapturedLogs> RenewAsync(IReadOnlyDictionary<string, string?>? keys = null)
    {
        await using var service = Service(renew: true, keys);
        Assert.Null(service.StartError());
        await WaitForAsync(service.Logs, FinishLine);
        return service.Logs;
    }

    public static async Task WaitForAsync(CapturedLogs logs, string line)
    {
        for (var i = 0; i < 400 && !logs.Entries.Any(entry => entry.Message.Contains(line, StringComparison.Ordinal)); i++)
        {
            await Task.Delay(50);
        }

        Assert.Contains(line, logs.Text, StringComparison.Ordinal);
    }

    public async Task<BsonDocument> DraftAsync(Guid id) => (await Db.DocumentAsync(HcmCollections.DraftSessions, id))!;

    public async Task<BsonDocument> EmployeeAsync() => (await Db.DocumentAsync(HcmCollections.Employees, EmployeeId))!;

    public Task<List<BsonDocument>> HistoryAsync()
        => Db.GetCollection<BsonDocument>(HcmCollections.ChangeHistory).Find(new BsonDocument("TenantId", Tenant.ToString("D")))
            .Sort(new BsonDocument("_id", 1)).ToListAsync();

    public async Task<IReadOnlyList<BsonDocument>> RenewalRowsAsync()
        => (await Db.AuditRowsAsync(Tenant)).Where(row => row["EventName"].AsString == "hcm.employee.protection-renewed").ToArray();

    /// <summary>The id of the record of the first use of a key, as an audit row names it.</summary>
    public async Task<string> KeyCheckIdAsync(EmployeeProtectionKeyKind kind, string version)
        => (await Db.GetCollection<BsonDocument>(HcmCollections.ProtectionKeys)
            .Find(new BsonDocument { { "KeyKind", kind.ToString() }, { "KeyVersion", version } }).SingleAsync())["_id"].AsString;

    /// <summary>The line of the same batch as the row, without the correlation id they share.</summary>
    public static string LineOf(BsonDocument row, IEnumerable<CapturedLogs.Entry> lines)
    {
        var end = $" CorrelationId={row["CorrelationId"].AsString}";
        var line = Assert.Single(lines, entry => entry.Message.Contains(end, StringComparison.Ordinal)).Message;
        return line[..line.IndexOf(end, StringComparison.Ordinal)];
    }

    public static IEmployeeFieldProtector Protector(IReadOnlyDictionary<string, string?> keys) => HcmTestKeys.ProtectorOf(keys);

    public static IReadOnlyList<CapturedLogs.Entry> Lines(CapturedLogs logs, LogLevel level, string text)
        => logs.Entries.Where(entry => entry.Level == level && entry.Message.Contains(text, StringComparison.Ordinal)).ToArray();
}
