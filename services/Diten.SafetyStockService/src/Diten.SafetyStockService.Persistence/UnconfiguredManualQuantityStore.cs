using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;

namespace Diten.SafetyStockService.Persistence;

public sealed class UnconfiguredManualQuantityStore : IManualQuantityStore
{
    public Task<ManualQuantityResult> ExecuteAsync(ManualQuantityCommand command,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
        => Task.FromResult(new ManualQuantityResult(ManualQuantityStatus.Unavailable));

    public Task<ManualQuantityResult> ReadEffectiveAsync(EffectiveManualQuantityQuery query,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
        => Task.FromResult(new ManualQuantityResult(ManualQuantityStatus.Unavailable));

    public Task<ManualQuantityResult> ExecuteAsync(ActivateManualQuantityCommand command,
        ActorSeriesScope scope, string baseUomId, CancellationToken ct)
        => Task.FromResult(new ManualQuantityResult(ManualQuantityStatus.Unavailable));

    public Task<MigrationK1Result> ExecuteAsync(MigrateApprovedQuantitiesCommand command, CancellationToken ct)
        => ReadMigrationStatusAsync(ct);

    public Task<MigrationK1Result> ReadMigrationStatusAsync(CancellationToken ct)
        => Task.FromResult(new MigrationK1Result(MigrationK1Health.NotCompleted, 0, 0, 0));
}
