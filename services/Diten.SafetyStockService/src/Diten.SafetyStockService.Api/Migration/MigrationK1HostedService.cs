using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using MediatR;

namespace Diten.SafetyStockService.Api.Migration;

/// <summary>
/// MOD-0191 §23.3 (K1): runs the one-time migration at service start, before the server starts listening (hosted services
/// start ahead of the web host). A failure is logged and the service still starts: while the marker is not Completed every
/// manual-quantity write and the effective read answer 503, and the next start retries. Counts only — no quantity, no
/// personal data in the log.
/// </summary>
public sealed class MigrationK1HostedService(IServiceScopeFactory scopes, ILogger<MigrationK1HostedService> logger)
    : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopes.CreateScope();
            var result = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new MigrateApprovedQuantitiesCommand(), cancellationToken);
            if (result.Health == MigrationK1Health.CompletedWithHeldSeries)
                logger.LogWarning("Safety stock migration K1 completed with {HeldSeries} held series ({HeldRecords} records); converted {Converted}.",
                    result.HeldSeriesCount, result.HeldRecordCount, result.ConvertedCount);
            else
                logger.LogInformation("Safety stock migration K1 state {State}; converted {Converted}.",
                    result.Health, result.ConvertedCount);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            logger.LogError(exception, "Safety stock migration K1 did not complete; manual quantity reads and writes stay unavailable until it does.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
