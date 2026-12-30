using System.Globalization;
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

/// <summary>
/// AC-85 — the same for a draft, an employee and a history row, written and read by the service's own repositories and opened by
/// its own protector. Only a draft has an endpoint that opens the values so far.
/// </summary>
[Collection(HcmHostCollection.Name)]
public sealed class ProtectedBindingStoreTests(HcmReplicaSetFixture mongo)
{
    private const string Draft = "draft";
    private const string Employee = "employee";
    private const string History = "history";
    private const string NewSlot = "Changes.0.NewValue";

    private static readonly EmployeeSensitiveValues Values = new(new DateOnly(1987, 11, 23), "yapay@example.test", "+90 555 010");
    private static readonly EmployeeSensitiveValues Older = new(new DateOnly(1980, 1, 1), "eski@example.test", "+90 555 020");

    private readonly Guid _tenant = Guid.NewGuid();

    public static TheoryData<string, string> Tampers
    {
        get
        {
            var cases = new TheoryData<string, string>();
            foreach (var kind in new[] { Draft, Employee, History })
            {
                foreach (var tamper in new[] { "record", "tenant", "field", "version", "no-version", "byte" })
                {
                    cases.Add(kind, tamper);
                }
            }

            cases.Add(History, "old-to-new");
            cases.Add(History, "new-to-old");
            return cases;
        }
    }

    [Theory]
    [MemberData(nameof(Tampers))]
    public async Task A_moved_or_changed_value_does_not_open(string kind, string tamper)
    {
        // One database for each case: a record left with an unknown key version would stop the next start.
        var db = mongo.Client.GetDatabase($"hcm_binding_store_{kind}_{tamper.Replace('-', '_')}");
        await using var service = new HcmApiFactory(mongo.ConnectionString, db.DatabaseNamespace.DatabaseName);
        var id = await WriteAsync(service, kind);
        var other = await WriteAsync(service, kind);
        var collection = kind switch
        {
            Draft => HcmCollections.DraftSessions,
            Employee => HcmCollections.Employees,
            _ => HcmCollections.ChangeHistory
        };
        Assert.Equal(Values, await OpenAsync(service, kind, _tenant, id));

        var own = (await db.DocumentAsync(collection, id))!;
        var isHistory = kind == History;
        var email = isHistory ? NewSlot : "Protected.PersonalEmail";
        var version = isHistory ? "EncryptionKeyVersion" : "Protected.EncryptionKeyVersion";
        var (target, value) = tamper switch
        {
            "record" => (email, At((await db.DocumentAsync(collection, other))!, email)),
            "tenant" => ("TenantId", Guid.NewGuid().ToString("D")),
            "field" => (email, At(own, isHistory ? "Changes.1.NewValue" : "Protected.MobilePhone")),
            "version" => (version, "k9"),
            "no-version" => (version, BsonNull.Value),
            "byte" => (email, OneByteChanged(At(own, email).AsString)),
            "old-to-new" => (NewSlot, At(own, "Changes.0.OldValue")),
            "new-to-old" => ("Changes.0.OldValue", At(own, NewSlot)),
            _ => throw new ArgumentOutOfRangeException(nameof(tamper))
        };
        Assert.NotEqual(At(own, target), value);
        await db.GetCollection<BsonDocument>(collection).UpdateOneAsync(
            new BsonDocument("_id", id.ToString("D")),
            new BsonDocument("$set", new BsonDocument(target, value)));
        var tampered = (await db.DocumentAsync(collection, id))!;

        var error = await Assert.ThrowsAsync<EmployeeProtectedFieldUnreadableException>(
            () => OpenAsync(service, kind, Guid.Parse(tampered["TenantId"].AsString), id));

        Assert.Equal(id, error.RecordId);
        Assert.Equal(
            tamper is "version" or "no-version" ? EmployeeProtectedFieldUnreadableException.UnknownKeyVersion : EmployeeProtectedFieldUnreadableException.AuthenticationFailed,
            error.ErrorKind);
        if (tamper is not ("tenant" or "version" or "no-version"))
        {
            var slot = !isHistory ? string.Empty : tamper == "new-to-old" ? "|old" : "|new";
            Assert.Equal("PersonalEmail" + slot, error.Field);
        }

        Assert.All(new[] { Values.PersonalEmail!, Older.PersonalEmail! }, clear => Assert.DoesNotContain(clear, error.ToString(), StringComparison.Ordinal));
        Assert.Equal(tampered, await db.DocumentAsync(collection, id));
    }

    private async Task<Guid> WriteAsync(HcmApiFactory service, string kind)
    {
        using var scope = service.Services.CreateScope();
        var protector = scope.ServiceProvider.GetRequiredService<IEmployeeFieldProtector>();
        var id = Guid.NewGuid();
        await scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                switch (kind)
                {
                    case Draft:
                        var draft = new EmployeeDraftSession { Id = id, TenantId = _tenant, OwnerUserId = Guid.NewGuid(), CreateIdempotencyKeyHash = id.ToString("N") };
                        draft.ReplaceSensitiveValues(Values, protector.Seal(EmployeeProtectedRecord.Draft(_tenant, id), Values));
                        await scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>().AddAsync(draft, token);
                        break;
                    case Employee:
                        var employee = new Employee { Id = id, TenantId = _tenant, PersonId = Guid.NewGuid(), EmployeeNumber = id.ToString("N") };
                        employee.ReplaceSensitiveValues(Values, protector.Seal(EmployeeProtectedRecord.Employee(_tenant, id), Values));
                        var employment = new EmploymentRecord { TenantId = _tenant, EmployeeId = id, PositionId = Guid.NewGuid(), StartDate = new DateOnly(2027, 1, 1) };
                        employment.ChangeStatus(EmploymentStatuses.Pending);
                        await scope.ServiceProvider.GetRequiredService<IEmployeeRepository>().AddWithEmploymentAsync(employee, employment, token);
                        break;
                    default:
                        await scope.ServiceProvider.GetRequiredService<IEmployeeChangeHistoryRepository>().AppendAsync(HistoryRow(protector, id), token);
                        break;
                }

                return true;
            },
            CancellationToken.None);
        return id;
    }

    /// <summary>Reads the record with the repository a request would use, and opens every sensitive value it holds.</summary>
    private static async Task<EmployeeSensitiveValues> OpenAsync(HcmApiFactory service, string kind, Guid tenant, Guid id)
    {
        using var scope = service.Services.CreateScope();
        var protector = scope.ServiceProvider.GetRequiredService<IEmployeeFieldProtector>();
        switch (kind)
        {
            case Draft:
                var draft = await scope.ServiceProvider.GetRequiredService<IEmployeeDraftSessionRepository>().GetByIdAsync(tenant, id, CancellationToken.None);
                return protector.Open(EmployeeProtectedRecord.Draft(draft!.TenantId, draft.Id), draft.Protected);
            case Employee:
                var detail = await scope.ServiceProvider.GetRequiredService<IEmployeeRepository>().GetDetailAsync(tenant, id, CancellationToken.None);
                return protector.Open(EmployeeProtectedRecord.Employee(detail!.Employee.TenantId, detail.Employee.Id), detail.Employee.Protected);
            default:
                var row = Assert.Single(await scope.ServiceProvider.GetRequiredService<IEmployeeChangeHistoryRepository>()
                    .ListByDraftSessionAsync(tenant, id, CancellationToken.None));
                var place = EmployeeProtectedRecord.History(row.TenantId, row.Id);
                string Open(string field, EmployeeHistorySlot slot)
                {
                    var change = row.Changes.Single(item => item.Field == field);
                    return protector.OpenHistoryValue(place, field, slot, row.EncryptionKeyVersion, (slot == EmployeeHistorySlot.Old ? change.OldValue : change.NewValue)!);
                }

                Assert.Equal(Older.PersonalEmail, Open("PersonalEmail", EmployeeHistorySlot.Old));
                Assert.Equal(Older.MobilePhone, Open("MobilePhone", EmployeeHistorySlot.Old));
                return new EmployeeSensitiveValues(
                    DateOnly.ParseExact(Open("DateOfBirth", EmployeeHistorySlot.New), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    Open("PersonalEmail", EmployeeHistorySlot.New),
                    Open("MobilePhone", EmployeeHistorySlot.New));
        }
    }

    /// <summary>A row with an old and a new value of each field; it names itself as its draft, so that it is found by its own id.</summary>
    private EmployeeChangeHistory HistoryRow(IEmployeeFieldProtector protector, Guid id)
    {
        var place = EmployeeProtectedRecord.History(_tenant, id);
        EmployeeFieldChange Change(string field, string older, string newer) => new()
        {
            Field = field,
            OldValue = protector.SealHistoryValue(place, field, EmployeeHistorySlot.Old, older),
            NewValue = protector.SealHistoryValue(place, field, EmployeeHistorySlot.New, newer)
        };

        return new EmployeeChangeHistory
        {
            Id = id,
            TenantId = _tenant,
            DraftSessionId = id,
            EventCode = "DraftSaved",
            EncryptionKeyVersion = protector.CurrentEncryptionKeyVersion,
            Changes =
            [
                Change("PersonalEmail", Older.PersonalEmail!, Values.PersonalEmail!),
                Change("MobilePhone", Older.MobilePhone!, Values.MobilePhone!),
                Change("DateOfBirth", "1980-01-01", "1987-11-23")
            ]
        };
    }

    private static BsonValue At(BsonDocument document, string path)
        => path.Split('.').Aggregate((BsonValue)document, (value, part) => value is BsonArray items ? items[int.Parse(part, CultureInfo.InvariantCulture)] : value[part]);

    private static string OneByteChanged(string value)
    {
        var bytes = Convert.FromBase64String(value);
        bytes[20] ^= 1;
        return Convert.ToBase64String(bytes);
    }
}
