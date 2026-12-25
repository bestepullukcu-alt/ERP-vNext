using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Domain.Repositories;

/// <summary>The change history is only added to and read.</summary>
public interface IEmployeeChangeHistoryRepository
{
    Task AppendAsync(EmployeeChangeHistory history, CancellationToken cancellationToken);

    Task<IReadOnlyList<EmployeeChangeHistory>> ListByDraftSessionAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken);
}
