using Diten.Platform.Domain.Entities.Leave;

namespace Diten.Platform.Domain.Repositories;

// MOD-0280-FU02 — the leave module's own storage seams, all in this one file. Every read is limited to the tenant of the
// server context and to live rows, so another tenant's id is simply "not found". Nothing here deletes: a type is
// deactivated. A duplicate key becomes a return value in the implementation; the driver's exception type stays there.

/// <summary>Raw storage for <see cref="LeaveType"/>. Every write happens inside the caller's Platform transaction.</summary>
public interface ILeaveTypeRepository
{
    Task<LeaveType?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>One page of the tenant's types by code; inactive ones only when asked for.</summary>
    Task<IReadOnlyList<LeaveType>> ListAsync(bool includeInactive, int page, int pageSize, CancellationToken ct = default);

    /// <summary>How many types the same filter matches.</summary>
    Task<long> CountAsync(bool includeInactive, CancellationToken ct = default);

    /// <summary><c>false</c> when the unique (tenant, code) index refused the type; the caller aborts its transaction.</summary>
    Task<bool> TryCreateAsync(IPlatformTransactionSession session, LeaveType type, CancellationToken ct = default);

    /// <summary><c>false</c>, and nothing written, unless the type in hand was read at <paramref name="expectedVersion"/>
    /// and is still stored at it.</summary>
    Task<bool> UpdateAsync(IPlatformTransactionSession session, LeaveType type, int expectedVersion, CancellationToken ct = default);
}
