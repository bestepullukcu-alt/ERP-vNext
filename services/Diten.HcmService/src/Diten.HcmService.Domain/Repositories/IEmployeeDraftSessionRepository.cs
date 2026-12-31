using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Domain.Repositories;

public interface IEmployeeDraftSessionRepository
{
    Task<EmployeeDraftSession?> GetByIdAsync(Guid tenantId, Guid draftSessionId, CancellationToken cancellationToken);
    Task<EmployeeDraftSession?> GetByCreateIdempotencyKeyAsync(Guid tenantId, Guid ownerUserId, string idempotencyKeyHash, CancellationToken cancellationToken);
    /// <summary>Open requests (not approved, not cancelled) other than one, that share an e-mail or a date of birth digest.</summary>
    IAsyncEnumerable<EmployeeDraftSession> FindOpenSimilarAsync(Guid tenantId, Guid exceptDraftId, SimilarPersonCriteria criteria, CancellationToken cancellationToken);

    /// <summary>Open requests other than one that are linked to one of these employees or persons.</summary>
    Task<IReadOnlyList<EmployeeDraftSession>> ListOpenLinkedAsync(Guid tenantId, Guid exceptDraftId, IReadOnlyCollection<Guid> employeeIds, IReadOnlyCollection<Guid> personIds, CancellationToken cancellationToken);

    /// <summary>The requests with these ids, whatever their status.</summary>
    Task<IReadOnlyList<EmployeeDraftSession>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> draftSessionIds, CancellationToken cancellationToken);

    Task AddAsync(EmployeeDraftSession draftSession, CancellationToken cancellationToken);
    Task<bool> ReplaceAsync(EmployeeDraftSession draftSession, int expectedVersion, CancellationToken cancellationToken);
}
