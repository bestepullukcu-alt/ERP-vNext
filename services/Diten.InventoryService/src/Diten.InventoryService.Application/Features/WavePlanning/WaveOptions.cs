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
}

public sealed class WaveOptionsValidator : IValidateOptions<WaveOptions>
{
    public ValidateOptionsResult Validate(string? name, WaveOptions options)
    {
        var failures = new List<string>();
        if (options.ReleaseLeaseSeconds is < 10 or > 3600) failures.Add("Warehouse:Wave:ReleaseLeaseSeconds must be 10-3600.");
        if (options.ReconcileSeconds is < 1 or > 3600) failures.Add("Warehouse:Wave:ReconcileSeconds must be 1-3600.");
        if (options.MaintenanceBatchSize is < 1 or > 1000) failures.Add("Warehouse:Wave:MaintenanceBatchSize must be 1-1000.");
        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
