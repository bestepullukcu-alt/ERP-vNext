using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Domain.Repositories;

/// <summary>The change history is only added to and read.</summary>
public interface IEmployeeChangeHistoryRepository
{
    Task AppendAsync(EmployeeChangeHistory history, CancellationToken cancellationToken);

    Task<IReadOnlyList<EmployeeChangeHistory>> ListByDraftSessionAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken);

    /// <summary>
    /// One page of the rows of an employee and of the requests named, newest first: by time, then by version, then by id.
    /// </summary>
    Task<EmployeeHistoryPage> ListPageAsync(
        Guid tenantId,
        Guid? employeeId,
        IReadOnlyCollection<Guid> draftSessionIds,
        int start,
        int length,
        CancellationToken cancellationToken);
}

public sealed record EmployeeHistoryPage(IReadOnlyList<EmployeeChangeHistory> Items, long Total);
