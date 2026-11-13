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
/// request's user as actor and a new correlation id. One wave's failure never stops the others. The loop does not start when
/// <c>Warehouse:Wave:MaintenanceEnabled</c> is false; the single-round method is what the tests drive.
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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.MaintenanceEnabled) return;
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(_options.ReconcileSeconds));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await RunReconcileOnceAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.LogError(ex, "MOD-0180 wave reconcile round failed; the next round retries.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            // host shutdown
        }
    }

    /// <summary>
    /// One reconcile round (the method the tests drive): the release recovery. Returns how many commands it sent;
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

        return sent;
    }
}
