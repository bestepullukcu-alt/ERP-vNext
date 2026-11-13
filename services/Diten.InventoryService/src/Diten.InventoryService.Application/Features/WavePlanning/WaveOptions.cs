using Diten.InventoryService.Domain.WavePlanning.Rules;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Application.Features.WavePlanning;

/// <summary>MOD-0180 settings (<c>Warehouse:Wave</c>; pack §8.6, §8.8). Checked at start — an out-of-range value stops the host.</summary>
public sealed class WaveOptions
{
    public const string SectionName = "Warehouse:Wave";

    /// <summary>The recovery lock of a release (pack §8.6 step 3): the maintenance service completes a Releasing wave only after it.</summary>
    public int ReleaseLeaseSeconds { get; set; } = WaveRules.DefaultReleaseLeaseSeconds;

    /// <summary>The interval of the reconcile loop (pack §8.8, Q-11 = A); in DL-2 it sends the release recovery only.</summary>
    public int ReconcileSeconds { get; set; } = 60;

    /// <summary>Off: the maintenance loops do not start (their single-round methods still work when called).</summary>
    public bool MaintenanceEnabled { get; set; } = true;

    /// <summary>How many expired releases one reconcile round completes.</summary>
    public int MaintenanceBatchSize { get; set; } = 200;

    // ── pending orders of a warehouse that is not wave managed (pack §8.19) ──

    /// <summary>The interval of the pending-order loop (its own loop — a long round never delays the reconcile loop).</summary>
    public int PendingReleaseSeconds { get; set; } = 60;

    /// <summary>Orders per batch (the first round in the switch-off request is one batch).</summary>
    public int PendingReleaseBatch { get; set; } = 200;

    /// <summary>Pick tasks per batch; the batch's first order is processed even when it alone is larger.</summary>
    public int PendingReleaseTaskBudget { get; set; } = 2000;

    /// <summary>Batches per warehouse in one maintenance round.</summary>
    public int PendingReleaseMaxBatchesPerTour { get; set; } = 50;

    public int PendingReleaseStuckMax { get; set; } = 1000;

    /// <summary>Stuck orders retried per warehouse in one round.</summary>
    public int PendingReleaseStuckRetryPerTour { get; set; } = 50;

    /// <summary>Consecutive order-specific failures of orders not yet stuck that stop a batch.</summary>
    public int PendingReleaseMaxConsecutiveErrors { get; set; } = 3;

    public int PendingReleaseMaxNewStuckPerBatch { get; set; } = 10;

    /// <summary>Connection-class stops of one order (each with an earlier answered call in the same round) before it is treated as stuck.</summary>
    public int PendingReleaseConnectionStopsBeforeStuck { get; set; } = 3;

    /// <summary>Orders skipped per warehouse per round while the stuck list is full.</summary>
    public int PendingReleaseListFullSkipsPerTour { get; set; } = 200;

    /// <summary>Consecutive failures of one order after which one Error line is logged.</summary>
    public int PendingReleaseAlertAfter { get; set; } = 5;
}

public sealed class WaveOptionsValidator : IValidateOptions<WaveOptions>
{
    public ValidateOptionsResult Validate(string? name, WaveOptions options)
    {
        var failures = new List<string>();
        if (options.ReleaseLeaseSeconds is < 10 or > 3600) failures.Add("Warehouse:Wave:ReleaseLeaseSeconds must be 10-3600.");
        if (options.ReconcileSeconds is < 1 or > 3600) failures.Add("Warehouse:Wave:ReconcileSeconds must be 1-3600.");
        if (options.MaintenanceBatchSize is < 1 or > 1000) failures.Add("Warehouse:Wave:MaintenanceBatchSize must be 1-1000.");
        if (options.PendingReleaseSeconds is < 1 or > 3600) failures.Add("Warehouse:Wave:PendingReleaseSeconds must be 1-3600.");
        if (options.PendingReleaseBatch is < 1 or > 1000) failures.Add("Warehouse:Wave:PendingReleaseBatch must be 1-1000.");
        foreach (var (name2, value) in new[]
                 {
                     ("PendingReleaseTaskBudget", options.PendingReleaseTaskBudget), ("PendingReleaseMaxBatchesPerTour", options.PendingReleaseMaxBatchesPerTour),
                     ("PendingReleaseStuckMax", options.PendingReleaseStuckMax), ("PendingReleaseStuckRetryPerTour", options.PendingReleaseStuckRetryPerTour),
                     ("PendingReleaseMaxConsecutiveErrors", options.PendingReleaseMaxConsecutiveErrors),
                     ("PendingReleaseMaxNewStuckPerBatch", options.PendingReleaseMaxNewStuckPerBatch),
                     ("PendingReleaseConnectionStopsBeforeStuck", options.PendingReleaseConnectionStopsBeforeStuck),
                     ("PendingReleaseListFullSkipsPerTour", options.PendingReleaseListFullSkipsPerTour), ("PendingReleaseAlertAfter", options.PendingReleaseAlertAfter)
                 })
        {
            if (value < 1) failures.Add($"Warehouse:Wave:{name2} must be at least 1.");
        }
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
