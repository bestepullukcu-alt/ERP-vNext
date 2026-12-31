using Diten.Platform.Domain.Entities.Tasks;

namespace Diten.Platform.Domain.Repositories;

/// <summary>
/// MOD-0024-FU04 — which tasks an agent connector may see, in one place. A task is visible when it belongs to the
/// request's tenant, is not deleted, is not a subtask, and was created by the caller; finished and cancelled tasks are
/// included. Separate from <see cref="ITaskItemRepository"/>: the reads of the existing screens do not change.
/// </summary>
public interface IAgentTaskReader
{
    /// <summary>
    /// The next visible tasks in id order. The order means nothing, but it never changes, so paging loses nothing.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListAsync(Guid callerUserId, Guid? afterId, int limit, CancellationToken ct = default);

    /// <summary>
    /// The subtasks of tasks already read through this reader, the DELETED ones included: deleting a subtask changes its
    /// parent. Never handed out one by one.
    /// </summary>
    Task<IReadOnlyList<TaskItem>> ListSubtasksIncludingDeletedAsync(
        IReadOnlyCollection<Guid> parentIds, CancellationToken ct = default);

    /// <summary>The task, or null when it is not visible — for whatever reason.</summary>
    Task<TaskItem?> GetAsync(Guid callerUserId, Guid id, CancellationToken ct = default);
}
