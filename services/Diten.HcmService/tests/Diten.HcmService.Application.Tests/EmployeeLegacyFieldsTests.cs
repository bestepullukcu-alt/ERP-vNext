using System.Net;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>Ek-3 — the five fields an employee no longer has: still read from an older record, never written to a new one.</summary>
[Collection(HcmHostCollection.Name)]
public sealed class EmployeeLegacyFieldsTests(HcmReplicaSetFixture mongo) : IAsyncLifetime
{
    private const string Database = "hcm_legacy_fields";
    private const string Path = "/api/v1/hcm/employees";
    private static readonly string[] LegacyFields = ["EmployeeStatus", "WorkerType", "EmploymentType", "HireDate", "TerminationDate"];

    private readonly HcmApiFactory _service = new(mongo.ConnectionString, Database);
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public async Task An_older_employee_is_listed_filtered_by_state_and_opened()
    {
        var caller = Caller();
        var id = Guid.NewGuid();
        await Db.GetCollection<BsonDocument>(HcmCollections.Employees).InsertOneAsync(new BsonDocument
        {
            { "_id", id.ToString("D") },
            { "TenantId", _tenant.ToString("D") },
            { "PersonId", Guid.NewGuid().ToString("D") },
            { "EmployeeNumber", "E-ESKI" },
            { "LegalFirstName", "Yapay" },
            { "LegalLastName", "Eski" },
            { "EmployeeStatus", "active" },
            { "WorkerType", "employee" },
            { "EmploymentType", "full_time" },
            { "SensitivityLevel", "standard" },
            { "CreatedBy", Guid.NewGuid().ToString("D") },
            { "Version", 1 },
            { "ETag", "\"1\"" },
            { "IsDeleted", false }
        });
        // Its employment is of the older form too: no open mark, and a lower-case state.
        await Db.GetCollection<BsonDocument>(HcmCollections.EmploymentRecords).InsertOneAsync(new BsonDocument
        {
            { "_id", Guid.NewGuid().ToString("D") },
            { "TenantId", _tenant.ToString("D") },
            { "EmployeeId", id.ToString("D") },
            { "PositionId", Guid.NewGuid().ToString("D") },
            { "ContractType", "permanent" },
            { "EmploymentStatus", "active" },
            { "Version", 1 },
            { "IsDeleted", false }
        });
        await AddTodayAsync();

        var all = await caller.GetAsync(Path);
        var active = await caller.GetAsync($"{Path}?status=Active");
        var profile = await caller.GetAsync($"{Path}/{id:D}");

        Assert.Equal(2, all.Data.GetProperty("total").GetInt32());
        var row = Assert.Single(active.Data.GetProperty("items").EnumerateArray());
        Assert.Equal("E-ESKI", row.GetProperty("employeeNumber").GetString());
        Assert.Equal("Active", row.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, profile.Status);
        Assert.Equal("Active", profile.Data.GetProperty("status").GetString());
    }

    [Fact]
    public async Task A_new_employee_has_none_of_them_and_its_state_is_that_of_the_employment()
    {
        var caller = Caller();
        var employee = await AddTodayAsync();

        var stored = (await Db.DocumentAsync(HcmCollections.Employees, employee.Id))!;
        Assert.All(LegacyFields, field => Assert.False(stored.Contains(field), field));

        // The state and the date of a new employee are those of the employment.
        var row = Assert.Single((await caller.GetAsync(Path)).Data.GetProperty("items").EnumerateArray());
        Assert.Equal("PendingStart", row.GetProperty("status").GetString());
        Assert.Equal("2027-01-01", row.GetProperty("startDate").GetString());
        var profile = (await caller.GetAsync($"{Path}/{employee.Id:D}")).Data;
        Assert.Equal("PendingStart", profile.GetProperty("status").GetString());
        Assert.Equal("2027-01-01", profile.GetProperty("startDate").GetString());
    }

    [Fact]
    public async Task An_employee_and_the_employment_are_stored_together_or_not_at_all()
    {
        _ = Caller();
        using var scope = _service.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmployeeRepository>();
        var (employee, employment) = Today();

        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.AddWithEmploymentAsync(employee, employment, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => repository.AddWithEmploymentAsync(employee, Today().Employment, CancellationToken.None));
        await Assert.ThrowsAsync<InvalidDataException>(() => scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync<bool>(
            async (_, token) =>
            {
                await repository.AddWithEmploymentAsync(employee, employment, token);
                throw new InvalidDataException("stopped after the write");
            },
            CancellationToken.None));

        Assert.Equal(0, await Db.CountAsync(HcmCollections.Employees, _tenant));
        Assert.Equal(0, await Db.CountAsync(HcmCollections.EmploymentRecords, _tenant));
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync() => await _service.DisposeAsync();

    private IMongoDatabase Db => mongo.Client.GetDatabase(Database);

    private HcmCaller Caller()
        => _service.Caller(_tenant, null, "mod0251.employee.search", "mod0251.employee.view", "mod0251.employee.read-tenant-wide");

    private async Task<Employee> AddTodayAsync()
    {
        using var scope = _service.Services.CreateScope();
        var (employee, employment) = Today();
        await scope.ServiceProvider.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                await scope.ServiceProvider.GetRequiredService<IEmployeeRepository>().AddWithEmploymentAsync(employee, employment, token);
                return true;
            },
            CancellationToken.None);
        return employee;
    }

    private (Employee Employee, EmploymentRecord Employment) Today()
    {
        var employee = new Employee { TenantId = _tenant, PersonId = Guid.NewGuid(), EmployeeNumber = "E-YENI", LegalFirstName = "Yapay", LegalLastName = "Yeni" };
        var employment = new EmploymentRecord { TenantId = _tenant, EmployeeId = employee.Id, PositionId = Guid.NewGuid(), StartDate = new DateOnly(2027, 1, 1) };
        employment.ChangeStatus(EmploymentStatuses.Pending);
        return (employee, employment);
    }
}
