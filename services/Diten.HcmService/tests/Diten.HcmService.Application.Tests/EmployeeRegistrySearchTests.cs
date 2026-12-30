using System.Reflection;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Infrastructure.Authorization;
using Xunit;

namespace Diten.HcmService.Application.Tests;

public sealed class EmployeeRegistrySearchTests
{
    private static readonly Guid TenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid TenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    [Fact]
    public async Task SearchEmployees_UsesTenantContext_AndReturnsSafeRegistryProjection()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(TenantA);
        var repository = new InMemoryEmployeeRepository();
        var employee = Employee(TenantA, "E-001", "Ada", "Lovelace");
        employee.RevealSensitiveValues(new EmployeeSensitiveValues(new DateOnly(1815, 12, 10), "private@example.test", "+1-555-0000"));
        repository.Seed(employee, Employment(employee.TenantId, employee.Id));
        repository.Seed(Employee(TenantB, "E-999", "Cross", "Tenant"), null);
        repository.Seed(Employee(TenantA, "E-002", "Deleted", "Person", isDeleted: true), null);
        var handler = Search(tenantContext, repository);

        var response = await handler.Handle(Query(), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(TenantA, repository.LastTenantId);
        var row = Assert.Single(response.Data!.Items);
        Assert.Equal(employee.Id, row.Id);
        Assert.Equal("Ada Lovelace", row.FullName);
        var json = JsonSerializer.Serialize(row);
        Assert.DoesNotContain("TenantId", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("PersonId", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DateOfBirth", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("PersonalEmail", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Phone", json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("private@example.test", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SearchEmployees_MissingTenant_ReturnsBadRequest()
    {
        var handler = Search(new TenantContext(), new InMemoryEmployeeRepository());

        var response = await handler.Handle(Query(), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(400, response.StatusCode);
    }

    [Fact]
    public void EmployeesController_SearchEndpoint_RequiresEmployeeSearchPermission()
    {
        var method = typeof(Diten.HcmService.Api.Controllers.Hcm.EmployeesController)
            .GetMethod("Search", BindingFlags.Instance | BindingFlags.Public);

        Assert.NotNull(method);
        var permission = Assert.Single(method!.GetCustomAttributes<HasPermissionAttribute>());
        Assert.Equal("mod0251.employee.search", permission.Permission);
    }

    [Fact]
    public async Task GetEmployee_UsesTenantContext_AndReturnsSafeDetailProjection()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(TenantA);
        var repository = new InMemoryEmployeeRepository();
        var employee = Employee(TenantA, "E-010", "Grace", "Hopper");
        employee.LegalMiddleName = "Brewster";
        employee.PreferredName = "Amazing Grace";
        employee.NationalityCode = "US";
        employee.WorkEmail = "grace.hopper@example.test";
        employee.RevealSensitiveValues(new EmployeeSensitiveValues(new DateOnly(1906, 12, 9), "private@example.test", "+1-555-0000"));
        repository.Seed(employee, Employment(employee.TenantId, employee.Id));
        repository.Seed(Employee(TenantB, "E-999", "Cross", "Tenant"), null);
        var handler = Detail(tenantContext, repository);

        var response = await handler.Handle(new GetEmployeeQuery(employee.Id, CanViewSensitive: false), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(TenantA, repository.LastTenantId);
        Assert.Equal(employee.EmployeeNumber, response.Data!.EmployeeNumber);
        Assert.Equal("Grace", response.Data.FirstName);
        Assert.Equal("Brewster", response.Data.MiddleName);
        Assert.Equal("Hopper", response.Data.LastName);
        Assert.Equal("grace.hopper@example.test", response.Data.WorkEmail);
        Assert.True(response.Data.SensitiveHidden);
        Assert.Null(response.Data.Sensitive);

        var json = JsonSerializer.Serialize(response.Data);
        foreach (var absent in new[]
                 {
                     "TenantId", "private@example.test", "+1-555-0000", "1906", "GovernmentIdentifierValue", "PersonId", "PreferredName",
                     "Amazing Grace", "NationalityCode", "SensitivityLevel", "Version", "etag"
                 })
        {
            Assert.DoesNotContain(absent, json, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task GetEmployee_CrossTenant_ReturnsNotFound()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(TenantA);
        var repository = new InMemoryEmployeeRepository();
        var employee = Employee(TenantB, "E-999", "Cross", "Tenant");
        repository.Seed(employee, Employment(employee.TenantId, employee.Id));

        var response = await Detail(tenantContext, repository).Handle(new GetEmployeeQuery(employee.Id, false), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public async Task GetEmployee_SoftDeleted_ReturnsNotFound()
    {
        var tenantContext = new TenantContext();
        tenantContext.SetTenant(TenantA);
        var repository = new InMemoryEmployeeRepository();
        var employee = Employee(TenantA, "E-011", "Deleted", "Person", isDeleted: true);
        repository.Seed(employee, Employment(employee.TenantId, employee.Id));

        var response = await Detail(tenantContext, repository).Handle(new GetEmployeeQuery(employee.Id, false), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Equal(404, response.StatusCode);
    }

    [Fact]
    public void EmployeesController_GetEndpoint_RequiresEmployeeViewPermission()
    {
        var method = typeof(Diten.HcmService.Api.Controllers.Hcm.EmployeesController)
            .GetMethod("Get", BindingFlags.Instance | BindingFlags.Public);

        Assert.NotNull(method);
        var permission = Assert.Single(method!.GetCustomAttributes<HasPermissionAttribute>());
        Assert.Equal("mod0251.employee.view", permission.Permission);
    }

    private static SearchEmployeesHandler Search(TenantContext tenant, IEmployeeRepository repository)
        => new(tenant, new FixedUserContext(Guid.NewGuid()), repository, new NoDirectory());

    private static GetEmployeeHandler Detail(TenantContext tenant, IEmployeeRepository repository)
        => new(tenant, repository, new NoDirectory(), HcmTestKeys.Protector());

    private static SearchEmployeesQuery Query()
        => new(null, [], [], [], null, 0, 10, null, null, false);

    private static Employee Employee(Guid tenantId, string employeeNumber, string firstName, string lastName, bool isDeleted = false)
        => new()
        {
            TenantId = tenantId,
            PersonId = Guid.NewGuid(),
            EmployeeNumber = employeeNumber,
            LegalFirstName = firstName,
            LegalLastName = lastName,
            WorkerType = "employee",
            EmploymentType = "full_time",
            EmployeeStatus = "active",
            SensitivityLevel = "standard",
            HireDate = new DateOnly(2026, 1, 1),
            IsDeleted = isDeleted
        };

    private static EmploymentRecord Employment(Guid tenantId, Guid employeeId)
        => new()
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            LegalEntityId = Guid.Parse("02510000-0000-0000-0000-000000000004"),
            OrganizationUnitId = Guid.NewGuid(),
            PositionId = Guid.NewGuid(),
            StartDate = new DateOnly(2026, 1, 1),
            EmploymentStatus = "active"
        };

    private sealed class InMemoryEmployeeRepository : IEmployeeRepository
    {
        public IAsyncEnumerable<Employee> FindSimilarAsync(Guid tenantId, SimilarPersonCriteria criteria, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<Employee>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<Employee>> ListByPersonIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlyList<EmploymentRecord>> ListEmploymentsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<IReadOnlySet<Guid>> ListHeldPositionsAsync(Guid tenantId, IReadOnlyCollection<Guid> positionIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        private readonly List<EmployeeRegistryEntry> _entries = [];

        public Guid LastTenantId { get; private set; }

        public void Seed(Employee employee, EmploymentRecord? employmentRecord)
        {
            _entries.Add(new EmployeeRegistryEntry(employee, employmentRecord));
        }

        public Task AddWithEmploymentAsync(Employee employee, EmploymentRecord employment, CancellationToken cancellationToken)
            => throw new NotSupportedException();

        public Task<bool> EmployeeNumberExistsAsync(Guid tenantId, string employeeNumber, CancellationToken cancellationToken)
        {
            return Task.FromResult(_entries.Any(entry =>
                entry.Employee.TenantId == tenantId &&
                string.Equals(entry.Employee.EmployeeNumber, employeeNumber, StringComparison.Ordinal) &&
                !entry.Employee.IsDeleted));
        }

        public Task<EmployeeRegistryPage> SearchRegistryAsync(
            Guid tenantId,
            EmployeeRegistryCriteria criteria,
            CancellationToken cancellationToken)
        {
            LastTenantId = tenantId;
            var rows = _entries
                .Where(entry => entry.Employee.TenantId == tenantId && !entry.Employee.IsDeleted)
                .Select(entry => new EmployeeRegistryRow(
                    false,
                    entry.Employee.Id,
                    entry.Employee.EmployeeNumber,
                    $"{entry.Employee.LegalFirstName} {entry.Employee.LegalLastName}",
                    null,
                    null,
                    null,
                    null,
                    string.Empty,
                    1))
                .ToArray();

            return Task.FromResult(new EmployeeRegistryPage(rows, rows.Length, rows.Length, []));
        }

        public Task<IReadOnlyList<PositionHolder>> ListActiveHoldersAsync(
            Guid tenantId,
            IReadOnlyCollection<Guid> positionIds,
            CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<PositionHolder>>([]);

        public Task<EmployeeDetailRecord?> GetDetailAsync(
            Guid tenantId,
            Guid employeeId,
            CancellationToken cancellationToken)
        {
            LastTenantId = tenantId;
            var employee = _entries
                .Select(entry => entry.Employee)
                .FirstOrDefault(candidate =>
                    candidate.TenantId == tenantId &&
                    candidate.Id == employeeId &&
                    !candidate.IsDeleted);

            if (employee is null)
            {
                return Task.FromResult<EmployeeDetailRecord?>(null);
            }

            var records = _entries
                .Select(entry => entry.PrimaryEmploymentRecord)
                .Where(record =>
                    record is not null &&
                    record.TenantId == tenantId &&
                    record.EmployeeId == employeeId &&
                    !record.IsDeleted)
                .Select(record => record!)
                .ToArray();

            return Task.FromResult<EmployeeDetailRecord?>(new EmployeeDetailRecord(employee, records));
        }
    }

    private sealed record EmployeeRegistryEntry(Employee Employee, EmploymentRecord? PrimaryEmploymentRecord);

    private sealed class NoDirectory : IDirectoryClient
    {
        public Task<DirectoryRead<OrganizationUnitEntry>> ReadOrganizationUnitsAsync(CancellationToken cancellationToken)
            => Task.FromResult(DirectoryRead<OrganizationUnitEntry>.Failed(NamedValue.Unavailable));

        public Task<DirectoryRead<PositionEntry>> ReadPositionsAsync(CancellationToken cancellationToken)
            => Task.FromResult(DirectoryRead<PositionEntry>.Failed(NamedValue.Unavailable));

        public Task<DirectoryRead<PositionAssignmentEntry>> ReadPositionAssignmentsAsync(CancellationToken cancellationToken)
            => Task.FromResult(DirectoryRead<PositionAssignmentEntry>.Failed(NamedValue.Unavailable));

        public Task<DirectoryRead<LegalEntityEntry>> ReadLegalEntitiesAsync(CancellationToken cancellationToken)
            => Task.FromResult(DirectoryRead<LegalEntityEntry>.Failed(NamedValue.Unavailable));

        public Task<NamedValue> ReadLegalEntityNameAsync(Guid legalEntityId, CancellationToken cancellationToken)
            => Task.FromResult(new NamedValue(NamedValue.Unavailable));
    }
}
