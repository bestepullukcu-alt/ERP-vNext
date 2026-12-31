using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Domain.Repositories;

public interface IEmployeeRepository
{
    Task<bool> EmployeeNumberExistsAsync(
        Guid tenantId,
        string employeeNumber,
        CancellationToken cancellationToken);

    /// <summary>One page of employees and of requests that are not approved yet, as one list.</summary>
    Task<EmployeeRegistryPage> SearchRegistryAsync(
        Guid tenantId,
        EmployeeRegistryCriteria criteria,
        CancellationToken cancellationToken);

    /// <summary>
    /// The employees who hold one of these positions with a current, active employment. One query for all the positions.
    /// </summary>
    Task<IReadOnlyList<PositionHolder>> ListActiveHoldersAsync(
        Guid tenantId,
        IReadOnlyCollection<Guid> positionIds,
        CancellationToken cancellationToken);

    Task<EmployeeDetailRecord?> GetDetailAsync(
        Guid tenantId,
        Guid employeeId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Employees of the tenant that share an e-mail or a date of birth digest; the caller compares the names. The rows are
    /// read as they are asked for, so a caller that has enough stops the reading.
    /// </summary>
    IAsyncEnumerable<Employee> FindSimilarAsync(Guid tenantId, SimilarPersonCriteria criteria, CancellationToken cancellationToken);

    Task<IReadOnlyList<Employee>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<Employee>> ListByPersonIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<EmploymentRecord>> ListEmploymentsAsync(Guid tenantId, IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken);

    /// <summary>Which of these positions a current employment holds.</summary>
    Task<IReadOnlySet<Guid>> ListHeldPositionsAsync(Guid tenantId, IReadOnlyCollection<Guid> positionIds, CancellationToken cancellationToken);

    /// <summary>Adds an employee together with the employment; only inside a unit of work.</summary>
    Task AddWithEmploymentAsync(
        Employee employee,
        EmploymentRecord employment,
        CancellationToken cancellationToken);
}

public sealed record EmployeeRegistryCriteria(
    string? Search,
    IReadOnlyList<string> Statuses,
    IReadOnlyList<Guid> OrganizationUnitIds,
    IReadOnlyList<Guid> LegalEntityIds,
    EmployeeRegistryView View,
    Guid UserId,
    int Start,
    int Length,
    EmployeeRegistryOrder Order,
    bool Descending);

public enum EmployeeRegistryView
{
    All,
    MyDrafts,
    AwaitingMyApproval,
    StartingSoon
}

public enum EmployeeRegistryOrder
{
    FullName,
    EmployeeNumber,
    StartDate,
    Status
}

/// <summary>The states a row of the list can have; a value outside them is shown empty.</summary>
public static class EmployeeRegistryStatuses
{
    public const string Draft = "Draft";
    public const string PendingApproval = "PendingApproval";
    public const string PendingStart = "PendingStart";
    public const string Active = "Active";
    public const string Cancelled = "Cancelled";

    public static readonly IReadOnlyList<string> All = [Draft, PendingApproval, PendingStart, Active, Cancelled];
}

/// <param name="IsRequest">A hiring request; otherwise an employee.</param>
public sealed record EmployeeRegistryRow(
    bool IsRequest,
    Guid Id,
    string EmployeeNumber,
    string FullName,
    Guid? LegalEntityId,
    Guid? OrganizationUnitId,
    Guid? PositionId,
    DateOnly? StartDate,
    string Status,
    int Version,
    bool IsOwnDraft = false);

/// <param name="LegalEntityIds">The companies of the whole list, whatever is searched, filtered, viewed or paged.</param>
public sealed record EmployeeRegistryPage(
    IReadOnlyList<EmployeeRegistryRow> Items,
    long Total,
    long FilteredTotal,
    IReadOnlyList<Guid> LegalEntityIds);

public sealed record PositionHolder(Guid PositionId, Guid EmployeeId, string FullName, DateOnly StartDate);

public sealed record EmployeeDetailRecord(
    Employee Employee,
    IReadOnlyList<EmploymentRecord> EmploymentRecords);

/// <param name="Emails">The entered e-mail addresses in lower case; matched against the open work e-mail.</param>
/// <param name="EmailDigests">The digests of those addresses, under every configured key version.</param>
/// <param name="BirthDigests">The digests of the entered date of birth, under every configured key version.</param>
public sealed record SimilarPersonCriteria(
    IReadOnlyList<string> Emails,
    IReadOnlyList<string> EmailDigests,
    IReadOnlyList<string> BirthDigests);
