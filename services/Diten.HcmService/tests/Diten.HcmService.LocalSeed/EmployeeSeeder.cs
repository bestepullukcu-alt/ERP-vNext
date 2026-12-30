using Diten.BuildingBlocks.Security.Secrets;
using Diten.HcmService.Api.Security;
using Diten.HcmService.Application;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Startup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.LocalSeed;

/// <summary>
/// Writes employees and requests of today through the repositories of the service, and one draft and one employee of the older
/// form as raw documents. Every name is artificial, and the older records carry no sensitive value: the service would not start
/// on them. Two companies, several units, all five states of the list, one person twice (a cancelled employment and a new
/// request), and history rows. For the hiring form: a former employee whose name has the Turkish letters and an open request of
/// a colleague, both found by the similar-person check, and one position that is held and one that was left. The company,
/// unit and position ids name nothing in another module.
/// </summary>
public static class EmployeeSeeder
{
    private const string FirstNumber = "LS-0001";

    public static async Task RunAsync(
        LocalSeedTarget target,
        IConfiguration environment,
        Guid tenantId,
        Guid userId,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(output);

        await using var provider = Services(target, environment);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;

        // What the service itself checks before it writes.
        await services.GetRequiredService<HcmDatabaseInitializer>().InitializeAsync(cancellationToken);

        var employees = services.GetRequiredService<IEmployeeRepository>();
        if (await employees.EmployeeNumberExistsAsync(tenantId, FirstNumber, cancellationToken))
        {
            throw new LocalSeedRefusedException("This tenant already has the artificial employees in this database.");
        }

        var protector = services.GetRequiredService<IEmployeeFieldProtector>();
        var drafts = services.GetRequiredService<IEmployeeDraftSessionRepository>();
        var history = services.GetRequiredService<IEmployeeChangeHistoryRepository>();
        await services.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                var written = Today(tenantId, protector).ToArray();
                foreach (var (employee, employment) in written)
                {
                    await employees.AddWithEmploymentAsync(employee, employment, token);
                }

                var requests = Requests(tenantId, userId, written[^1].Employee, protector).ToArray();
                await drafts.AddAsync(OpenRequestOfAColleague(tenantId, protector), token);
                foreach (var draft in requests)
                {
                    await drafts.AddAsync(draft, token);
                }

                foreach (var row in History(tenantId, userId, written[0].Employee, requests, protector))
                {
                    await history.AppendAsync(row, token);
                }

                return true;
            },
            cancellationToken);

        var database = services.GetRequiredService<IMongoDatabase>();
        foreach (var (collection, document) in OlderRecords.For(tenantId))
        {
            await database.GetCollection<BsonDocument>(collection).InsertOneAsync(document, cancellationToken: cancellationToken);
        }

        await output.WriteLineAsync("Written: 5 employees with an employment, 4 requests, 3 history rows; older form: 1 draft, 1 employee, 1 employment.");
        await output.WriteLineAsync($"Position held by an employment: {HeldPosition:D}; position that was left: {LeftPosition:D}.");
    }

    private static ServiceProvider Services(LocalSeedTarget target, IConfiguration environment)
    {
        var configuration = new ConfigurationBuilder()
            .AddConfiguration(environment)
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = target.ConnectionString,
                ["Mongo:DatabaseName"] = target.DatabaseName
            })
            .Build();

        // Production is the mode in which the secret store reads only environment variables.
        var host = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Production });
        return new ServiceCollection()
            .AddLogging()
            .AddSingleton<IConfiguration>(configuration)
            .AddApplication()
            .AddPersistence(configuration)
            .AddSecretsProvider(configuration, host.Environment, options => options.ServiceName = "Diten.HcmService")
            .AddSingleton<IEmployeeProtectionKeyRing, SecretsEmployeeProtectionKeyRing>()
            .BuildServiceProvider();
    }

    private static readonly Guid FirstCompany = Guid.NewGuid();
    private static readonly Guid SecondCompany = Guid.NewGuid();
    private static readonly Guid FirstUnit = Guid.NewGuid();
    private static readonly Guid SecondUnit = Guid.NewGuid();
    private static readonly Guid HeldPosition = Guid.NewGuid();
    private static readonly Guid LeftPosition = Guid.NewGuid();

    private static IEnumerable<(Employee Employee, EmploymentRecord Employment)> Today(Guid tenantId, IEmployeeFieldProtector protector)
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow);
        yield return Pair(tenantId, protector, FirstNumber, "Deneme", "Bir", day.AddYears(-1), EmploymentStatuses.Active, FirstCompany, FirstUnit);
        yield return Pair(tenantId, protector, "LS-0002", "Deneme", "İki", day.AddDays(14), EmploymentStatuses.Pending, SecondCompany, SecondUnit);
        yield return Pair(tenantId, protector, "LS-0004", "IŞIK", "ÖZGÜR", day.AddYears(-2), EmploymentStatuses.Cancelled, FirstCompany, FirstUnit, LeftPosition);
        yield return Pair(tenantId, protector, "LS-0005", "Deneme", "Dolu", day.AddYears(-3), EmploymentStatuses.Active, FirstCompany, FirstUnit, HeldPosition);
        yield return Pair(tenantId, protector, "LS-0003", "Deneme", "Üç", day.AddDays(-30), EmploymentStatuses.Cancelled, FirstCompany, SecondUnit);
    }

    private static (Employee Employee, EmploymentRecord Employment) Pair(
        Guid tenantId,
        IEmployeeFieldProtector protector,
        string number,
        string firstName,
        string lastName,
        DateOnly start,
        string status,
        Guid company,
        Guid unit,
        Guid? position = null)
    {
        var employee = new Employee
        {
            TenantId = tenantId,
            PersonId = Guid.NewGuid(),
            EmployeeNumber = number,
            LegalFirstName = firstName,
            LegalLastName = lastName,
            WorkEmail = $"{number.ToLowerInvariant()}@example.test"
        };
        var values = new EmployeeSensitiveValues(new DateOnly(1990, 1, 1), $"ozel.{number.ToLowerInvariant()}@example.test", "+90 555 000 00 00");
        employee.ReplaceSensitiveValues(values, protector.Seal(EmployeeProtectedRecord.Employee(tenantId, employee.Id), values));

        var employment = new EmploymentRecord
        {
            TenantId = tenantId,
            EmployeeId = employee.Id,
            LegalEntityId = company,
            OrganizationUnitId = unit,
            PositionId = position ?? Guid.NewGuid(),
            StartDate = start,
            WorkerType = "permanent",
            ContractType = "indefinite",
            WorkMode = "full-time",
            ActivatedAtUtc = status == EmploymentStatuses.Active ? DateTimeOffset.UtcNow : null
        };
        employment.ChangeStatus(status);
        return (employee, employment);
    }

    /// <summary>A draft of the given user, a request that waits for their approval, and a cancelled one.</summary>
    private static IEnumerable<EmployeeDraftSession> Requests(Guid tenantId, Guid userId, Employee returning, IEmployeeFieldProtector protector)
    {
        var colleague = Guid.NewGuid();
        var draft = Request(tenantId, userId, EmployeeDraftRequestStatus.Draft, "Deneme", "Taslak", protector);
        // The same person as an employee whose employment was cancelled: the list shows both.
        draft.LinkedPersonId = returning.PersonId;
        draft.LegalFirstName = returning.LegalFirstName;
        draft.LegalLastName = returning.LegalLastName;
        yield return draft;

        var pending = Request(tenantId, colleague, EmployeeDraftRequestStatus.PendingApproval, "Deneme", "Bekleyen", protector);
        pending.SubmissionNo = 1;
        pending.SubmittedAtUtc = DateTimeOffset.UtcNow;
        pending.CandidateUserIds = [userId];
        yield return pending;

        var cancelled = Request(tenantId, colleague, EmployeeDraftRequestStatus.Cancelled, "Deneme", "İptal", protector);
        cancelled.IsOpen = false;
        yield return cancelled;
    }

    /// <summary>A request of another user that is still open: the person it names cannot be chosen as "the same person".</summary>
    private static EmployeeDraftSession OpenRequestOfAColleague(Guid tenantId, IEmployeeFieldProtector protector)
        => Request(tenantId, Guid.NewGuid(), EmployeeDraftRequestStatus.Draft, "Yapay", "Aday", protector);

    private static EmployeeDraftSession Request(
        Guid tenantId,
        Guid owner,
        EmployeeDraftRequestStatus status,
        string firstName,
        string lastName,
        IEmployeeFieldProtector protector)
    {
        var draft = new EmployeeDraftSession
        {
            TenantId = tenantId,
            OwnerUserId = owner,
            RequestStatus = status,
            CreateIdempotencyKeyHash = Guid.NewGuid().ToString("N"),
            LegalEntityId = FirstCompany,
            OrganizationUnitId = FirstUnit,
            PositionId = Guid.NewGuid(),
            PlannedStartDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30),
            WorkerType = "permanent",
            LegalFirstName = firstName,
            LegalLastName = lastName,
            ContractType = "indefinite",
            WorkMode = "full-time"
        };
        var values = new EmployeeSensitiveValues(new DateOnly(1991, 2, 2), "ozel.istek@example.test", "+90 555 000 00 01");
        draft.ReplaceSensitiveValues(values, protector.Seal(EmployeeProtectedRecord.Draft(tenantId, draft.Id), values));
        return draft;
    }

    private static IEnumerable<EmployeeChangeHistory> History(
        Guid tenantId,
        Guid userId,
        Employee employee,
        IReadOnlyList<EmployeeDraftSession> requests,
        IEmployeeFieldProtector protector)
    {
        foreach (var draft in requests.Take(2))
        {
            var row = new EmployeeChangeHistory
            {
                TenantId = tenantId,
                DraftSessionId = draft.Id,
                EventCode = "hcm.employee-draft.created",
                ActorUserId = userId,
                Version = 1,
                OccurredAtUtc = DateTimeOffset.UtcNow.AddHours(-2)
            };
            row.EncryptionKeyVersion = protector.CurrentEncryptionKeyVersion;
            row.Changes.Add(new EmployeeFieldChange { Field = nameof(EmployeeDraftSession.LegalFirstName), NewValue = draft.LegalFirstName });
            row.Changes.Add(new EmployeeFieldChange
            {
                Field = EmployeeSensitiveFieldNames.DateOfBirth,
                NewValue = protector.SealHistoryValue(
                    EmployeeProtectedRecord.History(tenantId, row.Id), EmployeeSensitiveFieldNames.DateOfBirth, EmployeeHistorySlot.New, "1991-02-02")
            });
            yield return row;
        }

        yield return new EmployeeChangeHistory
        {
            TenantId = tenantId,
            EmployeeId = employee.Id,
            EventCode = "hcm.employee.updated",
            ActorUserId = userId,
            Version = 2,
            Changes = [new EmployeeFieldChange { Field = nameof(Employee.WorkEmail), OldValue = null, NewValue = employee.WorkEmail }]
        };
    }
}
