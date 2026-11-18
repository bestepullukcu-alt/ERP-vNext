using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Persistence.WavePlanning;

/// <summary>
/// MOD-0180's background service (pack §5 Persistence row, §8.8; AC-12). It only ever SENDS wave commands through <see cref="IMediator"/> — it
/// opens no transaction of its own and it never creates a wave (no periodic wave building, D-1): the commands it may send are
/// <c>CompleteWaveReleaseCommand</c>, <c>ReleasePendingOrdersCommand</c> (DL-2) and <c>ReconcileWaveCommand</c> (DL-3) — an architecture test
/// pins that list. The reconcile round (<see cref="RunReconcileOnceAsync"/>, every <c>Warehouse:Wave:ReconcileSeconds</c>) completes the
/// releases that stayed Releasing after their recovery lock passed: per wave a fresh scope in the wave's tenant + company with the release
/// request's user as actor and a new correlation id. One wave's failure never stops the others.
/// <para>The pending-order round (<see cref="RunPendingReleaseOnceAsync"/>, its OWN loop, every <c>Warehouse:Wave:PendingReleaseSeconds</c>;
/// pack §8.19 step 4) opens the pending orders of the warehouses whose wave management is off. A round is made of passes: at the start of
/// EVERY pass the closed warehouses are read again, and each one that has something to try gets ONE batch
/// (<c>ReleasePendingOrdersCommand</c>), in tenant, company, warehouse order — a crowded warehouse never starves the others, a warehouse
/// closed during the round joins the next pass. A warehouse leaves the round at 50 batches or on a stop the batch reports; a round ends
/// when a pass sent nothing. The next round starts after this one has ended.</para>
/// <para>The loops do not start when <c>Warehouse:Wave:MaintenanceEnabled</c> is false; the single-round methods are what the tests drive.</para>
/// </summary>
public sealed class WaveMaintenanceHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly WaveOptions _options;
    private readonly WaveTime _clock;
    private readonly ILogger<WaveMaintenanceHostedService> _logger;

    public WaveMaintenanceHostedService(IServiceScopeFactory scopeFactory, IOptions<WaveOptions> options, WaveTime clock, ILogger<WaveMaintenanceHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _clock = clock;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
        => !_options.MaintenanceEnabled
            ? Task.CompletedTask
            : Task.WhenAll(
                LoopAsync("reconcile", _options.ReconcileSeconds, ct => RunReconcileOnceAsync(ct), stoppingToken),
                LoopAsync("pending-order", _options.PendingReleaseSeconds, ct => RunPendingReleaseOnceAsync(ct), stoppingToken));

    /// <summary>One of the two independent loops: a round, then the wait — a long round never delays the other loop.</summary>
    private async Task LoopAsync(string name, int seconds, Func<CancellationToken, Task<int>> round, CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(seconds));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await round(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "MOD-0180 wave {Loop} round failed; the next round retries.", name);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // host shutdown
        }
    }

    /// <summary>
    /// One pending-order round (the method the tests drive). Returns how many commands it sent; <paramref name="onlyTenants"/> narrows the
    /// scan (the shared test database).
    /// </summary>
    public async Task<int> RunPendingReleaseOnceAsync(CancellationToken cancellationToken = default, IReadOnlyCollection<Guid>? onlyTenants = null)
    {
        var tour = new WavePendingTour(maintenance: true);
        var sent = 0;
        while (!cancellationToken.IsCancellationRequested)
        {
            // every pass reads the closed warehouses again: one closed during the round joins it here
            IReadOnlyList<WaveClosedWarehouseRow> rows;
            using (var scan = _scopeFactory.CreateScope())
            {
                rows = await scan.ServiceProvider.GetRequiredService<IWaveMaintenanceScan>().ClosedWarehousesAsync(onlyTenants, cancellationToken);
            }

            var sentInPass = 0;
            foreach (var row in rows)
            {
                var state = tour.For(new WavePendingWarehouseKey(row.TenantId, row.LegalEntityId, row.WarehouseId));
                // "opened again" is not kept: a warehouse closed again during the round is in the scan again and goes on where it was
                if (state.Stopped is not null && state.Stopped != Diten.InventoryService.Domain.WavePlanning.Rules.WaveRules.StopReopened) continue;
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(row.TenantId, row.LegalEntityId, row.ActorUserId);
                    scope.ServiceProvider.GetRequiredService<ICorrelationContext>().Set(Guid.NewGuid());
                    if (!await scope.ServiceProvider.GetRequiredService<PendingOrderReleaseEngine>().HasWorkAsync(row.WarehouseId, tour, cancellationToken)) continue;
                    if (state.Batches >= _options.PendingReleaseMaxBatchesPerTour)
                    {
                        state.Stopped = Diten.InventoryService.Domain.WavePlanning.Rules.WaveRules.StopRoundBudgetReached;
                        _logger.LogInformation("wms.wave.pending_release_stopped {warehouseId} {stopReason}", row.WarehouseId, state.Stopped);
                        continue;
                    }

                    state.Stopped = null;
                    await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new ReleasePendingOrdersCommand(row.WarehouseId, tour), cancellationToken);
                    sent++;
                    sentInPass++;
                }
                catch (Exception ex) when (!(ex is OperationCanceledException && cancellationToken.IsCancellationRequested))
                {
                    state.Stopped = Diten.InventoryService.Domain.WavePlanning.Rules.WaveRules.StopConnectionError;
                    _logger.LogError(ex, "wms.wave.pending_release_failed {WarehouseId} tenant {TenantId} company {LegalEntityId}", row.WarehouseId, row.TenantId,
                        row.LegalEntityId);
                }
            }

            if (sentInPass == 0) break;
        }

        using (var end = _scopeFactory.CreateScope())
        {
            end.ServiceProvider.GetRequiredService<WavePendingReleaseMemory>().EndTour(tour);
        }

        return sent;
    }

    /// <summary>
    /// One reconcile round (the method the tests drive): the release recovery, then the open waves. Returns how many commands it sent
    /// that wrote (a recovery always counts);
    /// <paramref name="onlyTenants"/> narrows the scan (the shared test database).
    /// </summary>
    public async Task<int> RunReconcileOnceAsync(CancellationToken cancellationToken = default, IReadOnlyCollection<Guid>? onlyTenants = null)
    {
        IReadOnlyList<WaveMaintenanceRow> rows;
        using (var scan = _scopeFactory.CreateScope())
        {
            rows = await scan.ServiceProvider.GetRequiredService<IWaveMaintenanceScan>()
                .ExpiredReleasesAsync(_clock.Now(), _options.MaintenanceBatchSize, onlyTenants, cancellationToken);
        }

        var sent = 0;
        foreach (var row in rows)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(row.TenantId, row.LegalEntityId, row.ActorUserId);
                scope.ServiceProvider.GetRequiredService<ICorrelationContext>().Set(Guid.NewGuid());
                await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new CompleteWaveReleaseCommand(row.WaveId), cancellationToken);
                sent++;
            }
            catch (Exception ex) when (!(ex is OperationCanceledException && cancellationToken.IsCancellationRequested))
            {
                _logger.LogError(ex, "wms.wave.release_recovery_failed {WaveId} tenant {TenantId} company {LegalEntityId}", row.WaveId, row.TenantId, row.LegalEntityId);
            }
        }

        // DL-3 (pack §8.8): every open wave (Released / Picking) is reconciled with what MOD-0178 stores now — one command per wave, in
        // the wave's own scope. A wave with nothing to write costs reads only; it is counted here only when the command wrote.
        IReadOnlyList<WaveMaintenanceRow> open;
        using (var scan = _scopeFactory.CreateScope())
        {
            open = await scan.ServiceProvider.GetRequiredService<IWaveMaintenanceScan>().OpenWavesAsync(onlyTenants, cancellationToken);
        }

        foreach (var row in open)
        {
            if (cancellationToken.IsCancellationRequested) break;
            try
            {
                using var scope = _scopeFactory.CreateScope();
                scope.ServiceProvider.GetRequiredService<ITenantContext>().SetScope(row.TenantId, row.LegalEntityId, row.ActorUserId);
                scope.ServiceProvider.GetRequiredService<ICorrelationContext>().Set(Guid.NewGuid());
                var answer = await scope.ServiceProvider.GetRequiredService<IMediator>().Send(new ReconcileWaveCommand(row.WaveId), cancellationToken);
                if (answer.Data is { Written: true }) sent++;
            }
            catch (Exception ex) when (!(ex is OperationCanceledException && cancellationToken.IsCancellationRequested))
            {
                _logger.LogError(ex, "wms.wave.reconcile_failed {WaveId} tenant {TenantId} company {LegalEntityId}", row.WaveId, row.TenantId, row.LegalEntityId);
            }
        }

        return sent;
    }
}
