using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums.Tasks;

namespace Diten.Platform.Application.Features.Tasks.Services;

/// <summary>
/// MOD-0024-FU04 §4 — the ONE vocabulary an agent connector reads for a task's state and priority. The ownership rule is
/// not written again: it is read from <see cref="ITaskAssignmentResolver"/>.
/// </summary>
public static class AgentTaskStateResolver
{
    public const string Pending = "pending";
    public const string PendingAcceptance = "pending_acceptance";
    public const string Pool = "pool";
    public const string Planned = "planned";
    public const string InProgress = "in_progress";
    public const string Waiting = "waiting";
    public const string WaitingForReview = "waiting_for_review";
    public const string Done = "done";
    public const string Declined = "declined";
    public const string Cancelled = "cancelled";

    public static readonly IReadOnlyList<string> States =
    [
        Pending, PendingAcceptance, Pool, Planned, InProgress, Waiting, WaitingForReview, Done, Declined, Cancelled
    ];

    public static readonly IReadOnlyList<string> Priorities =
        [.. new[] { TaskPriority.Low, TaskPriority.Medium, TaskPriority.High }.Select(Resolve)];

    /// <summary>The first row that matches wins; the order of the rows is part of the contract.</summary>
    public static string Resolve(TaskItem task, TaskAssignmentProjection assignment)
    {
        ArgumentNullException.ThrowIfNull(task);
        ArgumentNullException.ThrowIfNull(assignment);

        if (task.Lifecycle == TaskLifecycle.Done)
        {
            return Done;
        }

        // A request that is addressed to nobody: with a reason it was declined, without one it was withdrawn.
        var addressedToNobody = task.AssignmentTarget == TaskAssignmentTarget.Offered
            && task.AssigneeUserId is null
            && task.OfferedToUserId is null;
        if (addressedToNobody && task.OfferDeclineReason is not null)
        {
            return Declined;
        }

        if (task.Lifecycle == TaskLifecycle.Cancelled)
        {
            return Cancelled;
        }

        switch (assignment.AdmissionState)
        {
            case "pendingClaim":
                return Pool;
            case "pendingAcceptance":
            case "pendingOffer":
                return PendingAcceptance;
        }

        if (addressedToNobody)
        {
            return Pending;
        }

        return task.Lifecycle switch
        {
            TaskLifecycle.Open => Pending,
            TaskLifecycle.Planned => Planned,
            TaskLifecycle.InProgress => InProgress,
            TaskLifecycle.Waiting => Waiting,
            TaskLifecycle.PendingReview => WaitingForReview,
            _ => throw new InvalidOperationException($"Unmapped TaskLifecycle: {task.Lifecycle}")
        };
    }

    public static string Resolve(TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "low",
        TaskPriority.Medium => "medium",
        TaskPriority.High => "high",
        _ => throw new InvalidOperationException($"Unmapped TaskPriority: {priority}")
    };
}
