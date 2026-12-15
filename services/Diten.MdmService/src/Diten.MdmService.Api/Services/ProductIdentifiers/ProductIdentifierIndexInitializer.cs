using System.Diagnostics.Metrics;
using Diten.MdmService.Persistence.Repositories;
using MongoDB.Driver;

namespace Diten.MdmService.Api.Services.ProductIdentifiers;

/// <summary>
/// MOD-0290-FU07 DL-1 (K-15, N-4) — at start-up: the identifier ledger's indexes (the (TenantId, Gtin) unique index
/// first — the IndexOnce pattern the ledger's writes ask), then, once they exist, the GTIN migration. The
/// ProductStockBehaviourIndexInitializer pattern: it NEVER fails the start (every exception is logged by type and
/// counted), the start waits at most <see cref="StartWait"/>, a failed index build is tried again every
/// <see cref="RetryInterval"/>; until it succeeds the ledger refuses its writes with the named 503 and the migration
/// does not run (<c>mdm.product_identifiers.gtin_index_missing</c> is 1).
/// </summary>
public sealed class ProductIdentifierIndexInitializer : IHostedService, IDisposable
{
    public const string MeterName = "Diten.MdmService.ProductIdentifiers.Index";

    private static readonly Meter Meter = new(MeterName);
    private static int _missing = 1;
    private static readonly ObservableGauge<int> Missing = Meter.CreateObservableGauge(
        "mdm.product_identifiers.gtin_index_missing", () => Volatile.Read(ref _missing), "{index}",
        "1 while the identifier ledger's (TenantId, Gtin) unique index is not built (ledger writes are refused).");
    private static readonly Counter<long> Failed = Meter.CreateCounter<long>(
        "mdm.product_identifiers.start_failed", "{attempt}", "Ledger index builds or migration runs that failed, by error type.");

    private readonly Func<CancellationToken, Task<bool>> _build;
    private readonly Func<CancellationToken, Task> _migrate;
    private readonly ILogger<ProductIdentifierIndexInitializer> _logger;
    private readonly CancellationTokenSource _stopping = new();
    private Task? _running;

    public ProductIdentifierIndexInitializer(
        IServiceScopeFactory scopes,
        ProductIdentifierMigrationRunner runner,
        ILogger<ProductIdentifierIndexInitializer> logger)
        : this(async cancellationToken =>
            {
                await using var scope = scopes.CreateAsyncScope();
                return await ProductIdentifierRepository.EnsureIndexesAsync(
                    scope.ServiceProvider.GetRequiredService<IMongoDatabase>(), cancellationToken);
            },
            async cancellationToken => await runner.RunAsync(cancellationToken),
            logger)
    {
    }

    /// <summary>The build and the migration are replaceable (a test makes either fail).</summary>
    public ProductIdentifierIndexInitializer(
        Func<CancellationToken, Task<bool>> build,
        Func<CancellationToken, Task> migrate,
        ILogger<ProductIdentifierIndexInitializer> logger)
    {
        _build = build;
        _migrate = migrate;
        _logger = logger;
    }

    public TimeSpan StartWait { get; init; } = TimeSpan.FromSeconds(10);
    public TimeSpan RetryInterval { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>The background work (tests await it).</summary>
    public Task Running => _running ?? Task.CompletedTask;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _ = Missing;
        Volatile.Write(ref _missing, 1);
        _running = RunAsync(_stopping.Token);
        try
        {
            await _running.WaitAsync(StartWait, cancellationToken);
        }
        catch (TimeoutException)
        {
            _logger.LogWarning("The identifier ledger's index / GTIN migration is still running after {Wait}; the service starts and it goes on.", StartWait);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // The host is stopping before it started; the background work stops with StopAsync.
        }
    }

    private async Task RunAsync(CancellationToken stopping)
    {
        while (!stopping.IsCancellationRequested)
        {
            try
            {
                if (await _build(stopping))
                {
                    Volatile.Write(ref _missing, 0);
                    break;
                }
                Failed.Add(1, new KeyValuePair<string, object?>("error", "IndexNotReady"));
                _logger.LogWarning("The identifier ledger's GTIN index is not ready; retrying in {Interval}.", RetryInterval);
            }
            catch (OperationCanceledException) when (stopping.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                Failed.Add(1, new KeyValuePair<string, object?>("error", exception.GetType().Name));
                _logger.LogWarning(exception, "The identifier ledger's index could not be built ({Error}); retrying in {Interval}.",
                    exception.GetType().Name, RetryInterval);
            }
            try
            {
                await Task.Delay(RetryInterval, stopping);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
        if (stopping.IsCancellationRequested) return;
        try
        {
            await _migrate(stopping);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !stopping.IsCancellationRequested)
        {
            // K-17: the migration never stops the start; the next start runs it again.
            Failed.Add(1, new KeyValuePair<string, object?>("error", exception.GetType().Name));
            _logger.LogWarning(exception, "The GTIN migration failed ({Error}); it runs again at the next start.",
                exception.GetType().Name);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _stopping.CancelAsync();
        if (_running is not null)
            await Task.WhenAny(_running, Task.Delay(Timeout.Infinite, cancellationToken));
    }

    public void Dispose() => _stopping.Dispose();
}
