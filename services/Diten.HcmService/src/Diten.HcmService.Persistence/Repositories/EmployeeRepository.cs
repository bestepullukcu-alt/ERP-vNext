using System.Runtime.CompilerServices;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly IMongoCollection<Employee> _employees;
    private readonly IMongoCollection<EmploymentRecord> _employmentRecords;
    private readonly HcmSessionContext _sessionContext;

    public EmployeeRepository(IMongoDatabase database, HcmSessionContext sessionContext)
    {
        _sessionContext = sessionContext;
        _employees = database.GetCollection<Employee>(HcmCollections.Employees);
        _employmentRecords = database.GetCollection<EmploymentRecord>(HcmCollections.EmploymentRecords);
    }

    public async Task<bool> EmployeeNumberExistsAsync(
        Guid tenantId,
        string employeeNumber,
        CancellationToken cancellationToken)
    {
        var filter = Builders<Employee>.Filter.And(
            Builders<Employee>.Filter.Eq(employee => employee.TenantId, tenantId),
            Builders<Employee>.Filter.Eq(employee => employee.EmployeeNumber, employeeNumber),
            Builders<Employee>.Filter.Eq(employee => employee.IsDeleted, false));

        return await _employees.CountDocumentsAsync(filter, cancellationToken: cancellationToken) > 0;
    }

    public async Task<EmployeeRegistryPage> SearchRegistryAsync(
        Guid tenantId,
        EmployeeRegistryCriteria criteria,
        CancellationToken cancellationToken)
    {
        var options = new AggregateOptions
        {
            AllowDiskUse = true,
            // Turkish letter order for names; other sorts keep the binary order.
            Collation = criteria.Order == EmployeeRegistryOrder.FullName ? new Collation("tr") : null
        };
        var result = await (await _employees
                .AggregateAsync<BsonDocument>(EmployeeRegistryPipeline.Build(tenantId, criteria), options, cancellationToken))
            .SingleAsync(cancellationToken);

        return new EmployeeRegistryPage(
            result["Items"].AsBsonArray.Select(item => ToRow(item.AsBsonDocument, criteria.UserId.ToString("D"))).ToArray(),
            Count(result["Total"]),
            Count(result["Filtered"]),
            result["Companies"].AsBsonArray.Select(company => Id(company.AsBsonDocument, "_id")).OfType<Guid>().ToArray());
    }

    public async Task<IReadOnlyList<PositionHolder>> ListActiveHoldersAsync(
        Guid tenantId,
        IReadOnlyCollection<Guid> positionIds,
        CancellationToken cancellationToken)
    {
        var builder = Builders<EmploymentRecord>.Filter;
        var records = await _employmentRecords
            .Find(builder.And(
                builder.Eq(record => record.TenantId, tenantId),
                builder.Eq(record => record.IsDeleted, false),
                builder.In(record => record.PositionId, positionIds),
                OpenEmployment.Filter(),
                builder.In(record => record.EmploymentStatus, new[] { EmploymentStatuses.Active, EmploymentStatuses.LegacyActive })))
            .ToListAsync(cancellationToken);
        if (records.Count == 0)
        {
            return [];
        }

        var employees = await _employees
            .Find(Builders<Employee>.Filter.And(
                Builders<Employee>.Filter.Eq(employee => employee.TenantId, tenantId),
                Builders<Employee>.Filter.Eq(employee => employee.IsDeleted, false),
                Builders<Employee>.Filter.In(employee => employee.Id, records.Select(record => record.EmployeeId))))
            .Project(employee => new { employee.Id, employee.LegalFirstName, employee.LegalMiddleName, employee.LegalLastName })
            .ToListAsync(cancellationToken);
        var names = employees.ToDictionary(
            employee => employee.Id,
            employee => string.Join(
                ' ',
                new[] { employee.LegalFirstName, employee.LegalMiddleName, employee.LegalLastName }
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Select(value => value!.Trim())));

        return records
            .Where(record => names.ContainsKey(record.EmployeeId))
            .Select(record => new PositionHolder(record.PositionId, record.EmployeeId, names[record.EmployeeId], record.StartDate))
            .ToArray();
    }

    public async IAsyncEnumerable<Employee> FindSimilarAsync(Guid tenantId, SimilarPersonCriteria criteria, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var builder = Builders<Employee>.Filter;
        var matches = new List<FilterDefinition<Employee>>();
        if (criteria.Emails.Count > 0)
        {
            matches.Add(builder.In(employee => employee.WorkEmail, criteria.Emails));
        }

        if (criteria.EmailDigests.Count > 0)
        {
            matches.Add(builder.In("Protected.PersonalEmailDigest", criteria.EmailDigests));
        }

        if (criteria.BirthDigests.Count > 0)
        {
            matches.Add(builder.In("Protected.DateOfBirthDigest", criteria.BirthDigests));
        }

        if (matches.Count == 0)
        {
            yield break;
        }

        using var cursor = await Find(builder.And(OfTenant(tenantId), builder.Or(matches))).ToCursorAsync(cancellationToken);
        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var employee in cursor.Current)
            {
                yield return employee;
            }
        }
    }

    public async Task<IReadOnlyList<Employee>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
        => employeeIds.Count == 0
            ? []
            : await Find(Builders<Employee>.Filter.And(
                    OfTenant(tenantId),
                    Builders<Employee>.Filter.In(employee => employee.Id, employeeIds)))
                .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Employee>> ListByPersonIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken)
        => personIds.Count == 0
            ? []
            : await Find(Builders<Employee>.Filter.And(
                    OfTenant(tenantId),
                    Builders<Employee>.Filter.In(employee => employee.PersonId, personIds)))
                .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<EmploymentRecord>> ListEmploymentsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
    {
        if (employeeIds.Count == 0)
        {
            return [];
        }

        var builder = Builders<EmploymentRecord>.Filter;
        return await FindEmployments(builder.And(
                builder.Eq(record => record.TenantId, tenantId),
                builder.Eq(record => record.IsDeleted, false),
                builder.In(record => record.EmployeeId, employeeIds)))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlySet<Guid>> ListHeldPositionsAsync(Guid tenantId, IReadOnlyCollection<Guid> positionIds, CancellationToken cancellationToken)
    {
        if (positionIds.Count == 0)
        {
            return new HashSet<Guid>();
        }

        var builder = Builders<EmploymentRecord>.Filter;
        var held = await FindEmployments(builder.And(
                builder.Eq(record => record.TenantId, tenantId),
                builder.Eq(record => record.IsDeleted, false),
                builder.In(record => record.PositionId, positionIds),
                OpenEmployment.Filter()))
            .Project(record => record.PositionId)
            .ToListAsync(cancellationToken);
        return held.ToHashSet();
    }

    private static FilterDefinition<Employee> OfTenant(Guid tenantId)
        => Builders<Employee>.Filter.And(
            Builders<Employee>.Filter.Eq(employee => employee.TenantId, tenantId),
            Builders<Employee>.Filter.Eq(employee => employee.IsDeleted, false));

    private IFindFluent<Employee, Employee> Find(FilterDefinition<Employee> filter)
        => _sessionContext.Session is { } session ? _employees.Find(session, filter) : _employees.Find(filter);

    private IFindFluent<EmploymentRecord, EmploymentRecord> FindEmployments(FilterDefinition<EmploymentRecord> filter)
        => _sessionContext.Session is { } session ? _employmentRecords.Find(session, filter) : _employmentRecords.Find(filter);

    private static long Count(BsonValue counted)
        => counted.AsBsonArray.Count == 0 ? 0 : counted.AsBsonArray[0]["Count"].ToInt64();

    private static EmployeeRegistryRow ToRow(BsonDocument item, string caller)
        => new(
            item["Request"].AsBoolean,
            Guid.Parse(item["_id"].AsString),
            item["Number"].AsString,
            item["Name"].AsString,
            Id(item, "Company"),
            Id(item, "Unit"),
            Id(item, "Position"),
            Day(item, "Start"),
            item["Status"].AsString,
            item.TryGetValue("Version", out var version) && version.IsNumeric ? version.ToInt32() : 1,
            // Only whether the draft is the caller's own leaves the repository, never whose it is.
            item["Status"].AsString == EmployeeRegistryStatuses.Draft
            && item.TryGetValue("Owner", out var owner) && owner.IsString && owner.AsString == caller);

    private static Guid? Id(BsonDocument item, string name)
        => item.TryGetValue(name, out var value) && value.IsString && Guid.TryParse(value.AsString, out var id) && id != Guid.Empty
            ? id
            : null;

    private static DateOnly? Day(BsonDocument item, string name)
    {
        if (!item.TryGetValue(name, out var value) || value.IsBsonNull)
        {
            return null;
        }

        // Read with the same serializer the record was written with.
        return BsonSerializer.Deserialize<StoredDay>(new BsonDocument(nameof(StoredDay.Value), value)).Value;
    }

    private sealed class StoredDay
    {
        public DateOnly Value { get; set; }
    }

    public async Task<EmployeeDetailRecord?> GetDetailAsync(
        Guid tenantId,
        Guid employeeId,
        CancellationToken cancellationToken)
    {
        var employeeFilter = Builders<Employee>.Filter.And(
            Builders<Employee>.Filter.Eq(employee => employee.TenantId, tenantId),
            Builders<Employee>.Filter.Eq(employee => employee.Id, employeeId),
            Builders<Employee>.Filter.Eq(employee => employee.IsDeleted, false));

        var employee = await _employees
            .Find(employeeFilter)
            .FirstOrDefaultAsync(cancellationToken);

        if (employee is null)
        {
            return null;
        }

        var employmentFilter = Builders<EmploymentRecord>.Filter.And(
            Builders<EmploymentRecord>.Filter.Eq(record => record.TenantId, tenantId),
            Builders<EmploymentRecord>.Filter.Eq(record => record.EmployeeId, employeeId),
            Builders<EmploymentRecord>.Filter.Eq(record => record.IsDeleted, false));

        var employmentRecords = await _employmentRecords
            .Find(employmentFilter)
            .SortByDescending(record => record.StartDate)
            .ThenByDescending(record => record.Id)
            .ToListAsync(cancellationToken);

        return new EmployeeDetailRecord(employee, employmentRecords);
    }

    public async Task AddWithEmploymentAsync(
        Employee employee,
        EmploymentRecord employment,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(employment);
        if (employment.TenantId != employee.TenantId || employment.EmployeeId != employee.Id)
        {
            throw new ArgumentException("The employment belongs to another employee.", nameof(employment));
        }

        var session = _sessionContext.RequireSession();
        await _employees.InsertOneAsync(session, employee, cancellationToken: cancellationToken);
        await _employmentRecords.InsertOneAsync(session, employment, cancellationToken: cancellationToken);
    }
}
