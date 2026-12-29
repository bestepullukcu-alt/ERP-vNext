using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Infrastructure.Directory;
using Diten.HcmService.Infrastructure.Platform;
using Diten.HcmService.Infrastructure.ReferenceValidation;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>One service on its own database, with the directories faked behind the real clients, and writers for records.</summary>
internal sealed class RegistryWorld : IAsyncDisposable
{
    public const string Search = "mod0251.employee.search";
    public const string View = "mod0251.employee.view";
    public const string Sensitive = "mod0251.employee.view_sensitive";
    public const string History = "mod0251.employee.view_status_history";
    public const string Wide = "mod0251.employee.read-tenant-wide";

    public const string Employees = "/api/v1/hcm/employees";

    public static readonly string[] Everything = [Search, View, Sensitive, History, Wide];
    public static readonly string[] WithoutSensitive = [Search, View, History, Wide];

    private readonly HcmReplicaSetFixture _mongo;
    private readonly string _database;
    private CountingProtector? _protector;

    public RegistryWorld(HcmReplicaSetFixture mongo, string name)
    {
        _mongo = mongo;
        _database = $"{name}_{Guid.NewGuid():N}"[..Math.Min(60, name.Length + 17)];
        Service = new HcmApiFactory(mongo.ConnectionString, _database)
            .With("AuthService:BaseUrl", "http://auth.invalid")
            .With("AuthService:InternalApiKey", Guid.NewGuid().ToString("N"))
            .With(FakeDirectory.Settings(Directory))
            .WithServices(services =>
            {
                services.AddHttpClient<IDirectoryClient, GatewayDirectoryClient>().ConfigurePrimaryHttpMessageHandler(() => Upstream);
                services.AddHttpClient<IUserNameClient, AuthUserNameClient>().ConfigurePrimaryHttpMessageHandler(() => Upstream);
                services.AddHttpClient<IUserContactClient, AuthUserContactClient>().ConfigurePrimaryHttpMessageHandler(() => Upstream);
                services.AddHttpClient<ICompanyTimeZoneClient, PlatformCompanyTimeZoneClient>().ConfigurePrimaryHttpMessageHandler(() => Upstream);
                services.AddHttpClient<IReferenceValidationClient, GatewayReferenceValidationClient>().ConfigurePrimaryHttpMessageHandler(() => Upstream);
                Directory.Register(services);
                services.AddSingleton<IEmployeeFieldProtector>(provider => _protector ??= new CountingProtector(
                    ActivatorUtilities.CreateInstance<EmployeeFieldProtector>(provider)));
            });
        Upstream.Returns(FakeUpstream.Units, Array.Empty<object>());
        Upstream.Returns(FakeUpstream.Positions, Array.Empty<object>());
        Upstream.Returns(FakeUpstream.Names, Array.Empty<object>());
        Upstream.Answers[FakeUpstream.Names] = (200, "[]");
        Upstream.Returns(FakeUpstream.Assignments, Array.Empty<object>());
        Upstream.Answers[FakeUpstream.Contacts] = (200, "[]");
    }

    public HcmApiFactory Service { get; }

    public FakeUpstream Upstream { get; } = new();

    /// <summary>The token service and the person search.</summary>
    public FakeDirectory Directory { get; } = new();

    public Guid Tenant { get; } = Guid.NewGuid();

    public Guid User { get; } = Guid.NewGuid();

    public IMongoDatabase Db => _mongo.Client.GetDatabase(_database);

    public int Opened => _protector?.Opened ?? 0;

    /// <summary>The protector the service itself uses.</summary>
    public CountingProtector ServiceProtector
    {
        get
        {
            _ = Service.CreateClient();
            return (CountingProtector)Service.Services.GetRequiredService<IEmployeeFieldProtector>();
        }
    }

    public HcmCaller Caller(params string[] permissions) => Service.Caller(Tenant, User, permissions.Length == 0 ? Everything : permissions);

    private IEmployeeFieldProtector Protector => HcmTestKeys.ProtectorOf(HcmTestKeys.OfThisRun);

    public async Task<(Employee Employee, EmploymentRecord Employment)> AddEmployeeAsync(
        string number,
        string firstName,
        string lastName,
        Guid? tenant = null,
        Guid? unit = null,
        Guid? position = null,
        DateOnly? start = null,
        string status = EmploymentStatuses.Active,
        EmployeeSensitiveValues? values = null,
        Guid? fromDraft = null,
        Guid? legalEntity = null,
        Guid? id = null,
        string? workEmail = null)
    {
        var owner = tenant ?? Tenant;
        var employee = new Employee
        {
            Id = id ?? Guid.NewGuid(),
            TenantId = owner,
            PersonId = Guid.NewGuid(),
            EmployeeNumber = number,
            LegalFirstName = firstName,
            LegalLastName = lastName,
            WorkEmail = workEmail
        };
        var sensitive = values ?? new EmployeeSensitiveValues(new DateOnly(1980, 3, 4), $"gizli.{number.ToLowerInvariant()}@example.test", "+90 555 111 22 33");
        employee.ReplaceSensitiveValues(sensitive, Protector.Seal(EmployeeProtectedRecord.Employee(owner, employee.Id), sensitive));
        var employment = new EmploymentRecord
        {
            TenantId = owner,
            EmployeeId = employee.Id,
            DraftSessionId = fromDraft,
            LegalEntityId = legalEntity ?? Guid.NewGuid(),
            OrganizationUnitId = unit ?? Guid.NewGuid(),
            PositionId = position ?? Guid.NewGuid(),
            StartDate = start ?? new DateOnly(2026, 1, 1),
            WorkerType = "permanent",
            ContractType = "indefinite",
            WorkMode = "full-time"
        };
        employment.ChangeStatus(status);
        await InUnitOfWorkAsync((services, token) => services.GetRequiredService<IEmployeeRepository>().AddWithEmploymentAsync(employee, employment, token));
        return (employee, employment);
    }

    public async Task<EmployeeDraftSession> AddDraftAsync(
        string firstName,
        string lastName,
        EmployeeDraftRequestStatus status = EmployeeDraftRequestStatus.Draft,
        Guid? owner = null,
        Guid? tenant = null,
        Guid? unit = null,
        Guid? position = null,
        Guid[]? candidates = null,
        Guid? legalEntity = null,
        DateOnly? start = null,
        EmployeeSensitiveValues? values = null)
    {
        var draft = new EmployeeDraftSession
        {
            TenantId = tenant ?? Tenant,
            OwnerUserId = owner ?? User,
            RequestStatus = status,
            CreateIdempotencyKeyHash = Guid.NewGuid().ToString("N"),
            LegalFirstName = firstName,
            LegalLastName = lastName,
            OrganizationUnitId = unit,
            PositionId = position,
            LegalEntityId = legalEntity,
            PlannedStartDate = start ?? new DateOnly(2027, 3, 1),
            WorkerType = "intern",
            ContractType = "fixed-term",
            ContractEndDate = new DateOnly(2027, 12, 31),
            WorkMode = "part-time",
            WorkEmail = "is.adresi@example.test",
            CandidateUserIds = candidates?.ToList()
        };
        var sensitive = values ?? new EmployeeSensitiveValues(new DateOnly(1971, 7, 8), "taslak.gizli@example.test", "+90 555 444 55 66");
        draft.ReplaceSensitiveValues(sensitive, Protector.Seal(EmployeeProtectedRecord.Draft(draft.TenantId, draft.Id), sensitive));
        // As the service leaves a draft whose owner wrote the date.
        draft.DateOfBirthSource = DraftValueSource.User;
        await InUnitOfWorkAsync((services, token) => services.GetRequiredService<IEmployeeDraftSessionRepository>().AddAsync(draft, token));
        return draft;
    }

    /// <summary>A history row; a change of a sensitive field is sealed for this row.</summary>
    public async Task<EmployeeChangeHistory> AddHistoryAsync(
        Guid? draftSessionId,
        Guid? employeeId,
        DateTimeOffset at,
        int version = 1,
        Guid? actor = null,
        Guid? id = null,
        Guid? tenant = null,
        params EmployeeFieldChange[] changes)
    {
        var row = new EmployeeChangeHistory
        {
            Id = id ?? Guid.NewGuid(),
            TenantId = tenant ?? Tenant,
            DraftSessionId = draftSessionId,
            EmployeeId = employeeId,
            EventCode = "hcm.employee-draft.updated",
            OccurredAtUtc = at,
            Version = version,
            ActorUserId = actor ?? User
        };
        var record = EmployeeProtectedRecord.History(row.TenantId, row.Id);
        foreach (var change in changes)
        {
            if (!EmployeeSensitiveFieldNames.Contains(change.Field))
            {
                row.Changes.Add(change);
                continue;
            }

            row.EncryptionKeyVersion = Protector.CurrentEncryptionKeyVersion;
            row.Changes.Add(new EmployeeFieldChange
            {
                Field = change.Field,
                OldValue = change.OldValue is null ? null : Protector.SealHistoryValue(record, change.Field, EmployeeHistorySlot.Old, change.OldValue),
                NewValue = change.NewValue is null ? null : Protector.SealHistoryValue(record, change.Field, EmployeeHistorySlot.New, change.NewValue)
            });
        }

        await InUnitOfWorkAsync((services, token) => services.GetRequiredService<IEmployeeChangeHistoryRepository>().AppendAsync(row, token));
        return row;
    }

    public Task InsertRawAsync(string collection, BsonDocument document)
        => Db.GetCollection<BsonDocument>(collection).InsertOneAsync(document);

    public Task<BsonDocument> RawAsync(string collection, Guid id)
        => Db.GetCollection<BsonDocument>(collection).Find(new BsonDocument("_id", id.ToString("D"))).SingleAsync();

    public Task SetRawAsync(string collection, Guid id, string field, BsonValue value)
        => Db.GetCollection<BsonDocument>(collection)
            .UpdateOneAsync(new BsonDocument("_id", id.ToString("D")), new BsonDocument("$set", new BsonDocument(field, value)));

    public async Task InUnitOfWorkAsync(Func<IServiceProvider, CancellationToken, Task> work)
    {
        _ = Service.CreateClient();
        using var scope = Service.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                await work(scope.ServiceProvider, token);
                return true;
            },
            CancellationToken.None);
    }

    public ValueTask DisposeAsync() => Service.DisposeAsync();

    /// <summary>The body of the Platform's position list.</summary>
    public static object Position(Guid id, string name, Guid? reportsTo = null, bool archived = false)
        => new { id, name, reportsToPositionId = reportsTo, isArchived = archived };

    public static object Unit(Guid id, string name) => new { id, name };
}
