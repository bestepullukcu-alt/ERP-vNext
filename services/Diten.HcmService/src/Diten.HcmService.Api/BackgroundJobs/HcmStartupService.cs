using Diten.HcmService.Application.Common;
using Diten.HcmService.Persistence.Startup;

namespace Diten.HcmService.Api.BackgroundJobs;

/// <summary>
/// Prepares the database before anything else of the service runs. It is registered before every other hosted service, because
/// they start in that order. When something does not hold the reason is logged and the service does not start.
/// </summary>
public sealed class HcmStartupService(
    IServiceScopeFactory scopeFactory,
    ProtectionRenewalStatus renewalStatus,
    ILogger<HcmStartupService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = scopeFactory.CreateScope();
            await scope.ServiceProvider.GetRequiredService<HcmDatabaseInitializer>().InitializeAsync(cancellationToken);
            await renewalStatus.WarnIfForgottenAsync(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The error itself is not passed on: every provider, and the host too, would print its text, and the text of a driver
            // error can hold the address of the database.
            var refusal = exception as HcmStartupException ?? new HcmStartupException("The database cannot be prepared.", exception);
            logger.LogCritical("HCM does not start: {Reason} Error type: {ErrorType}", refusal.Message, refusal.CauseType ?? "none");
            throw refusal;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
