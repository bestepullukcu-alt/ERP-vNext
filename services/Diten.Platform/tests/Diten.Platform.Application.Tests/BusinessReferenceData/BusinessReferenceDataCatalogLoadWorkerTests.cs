using Diten.Platform.API.Services.BusinessReferenceData;
using Diten.Platform.Application.Features.BusinessReferenceData.Services;
using Diten.Platform.Infrastructure.Persistence.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Diten.Platform.Application.Tests.BusinessReferenceData;

// BRD live tour 02 B-5 — the catalog load worker isolates each seed file: one failing file is logged by name and the
// loop moves on; cancellation still stops the loop. The loader is a Moq fake; no Mongo is used.
public sealed class BusinessReferenceDataCatalogLoadWorkerTests : IDisposable
{
    private const string FirstFile = "a-failing-catalog.json";
    private const string SecondFile = "b-good-catalog.json";

    private readonly string _dir;
    private readonly string _firstPath;
    private readonly string _secondPath;

    public BusinessReferenceDataCatalogLoadWorkerTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), "brd-worker-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
        _firstPath = Path.Combine(_dir, FirstFile);
        _secondPath = Path.Combine(_dir, SecondFile);
        File.WriteAllText(_firstPath, "{}");
        File.WriteAllText(_secondPath, "{}");
    }

    public void Dispose()
    {
        if (Directory.Exists(_dir))
        {
            Directory.Delete(_dir, recursive: true);
        }
    }

    [Fact]
    public async Task Failing_first_file_does_not_stop_the_second_file_from_loading()
    {
        var loader = new Mock<IBusinessReferenceDataCatalogLoaderService>(MockBehavior.Strict);
        SetupLoad(loader, _firstPath).ThrowsAsync(new InvalidOperationException("VERIFIED_GSKU_CATALOG_CONTRACT_REQUIRED"));
        SetupLoad(loader, _secondPath).ReturnsAsync(new BusinessReferenceDataCatalogLoadSummary { FilePath = _secondPath });
        var logger = new CapturingLogger();

        await RunWorkerAsync(loader.Object, logger, CancellationToken.None);

        VerifyLoad(loader, _firstPath, Times.Once());
        VerifyLoad(loader, _secondPath, Times.Once());
        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Information
            && e.Message.Contains("catalog load completed", StringComparison.Ordinal)
            && e.Message.Contains("file=" + SecondFile, StringComparison.Ordinal));
        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Information
            && e.Message.Contains("files_total=2", StringComparison.Ordinal)
            && e.Message.Contains("files_failed=1", StringComparison.Ordinal));
        Assert.DoesNotContain(logger.Entries, e => e.Message.Contains("catalog load worker failed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Failing_file_is_logged_as_error_with_its_file_name_and_exception()
    {
        var failure = new InvalidOperationException("VERIFIED_GSKU_CATALOG_CONTRACT_REQUIRED");
        var loader = new Mock<IBusinessReferenceDataCatalogLoaderService>(MockBehavior.Strict);
        SetupLoad(loader, _firstPath).ThrowsAsync(failure);
        SetupLoad(loader, _secondPath).ReturnsAsync(new BusinessReferenceDataCatalogLoadSummary { FilePath = _secondPath });
        var logger = new CapturingLogger();

        await RunWorkerAsync(loader.Object, logger, CancellationToken.None);

        var error = Assert.Single(logger.Entries, e => e.Level == LogLevel.Error);
        Assert.Contains(FirstFile, error.Message, StringComparison.Ordinal);
        Assert.Same(failure, error.Exception);
    }

    [Fact]
    public async Task Cancellation_during_a_file_stops_the_loop()
    {
        using var cts = new CancellationTokenSource();
        var loader = new Mock<IBusinessReferenceDataCatalogLoaderService>(MockBehavior.Strict);
        SetupLoad(loader, _firstPath).Returns(() =>
        {
            cts.Cancel();
            return Task.FromException<BusinessReferenceDataCatalogLoadSummary>(new OperationCanceledException(cts.Token));
        });
        SetupLoad(loader, _secondPath).ReturnsAsync(new BusinessReferenceDataCatalogLoadSummary { FilePath = _secondPath });
        var logger = new CapturingLogger();

        await RunWorkerAsync(loader.Object, logger, cts.Token);

        VerifyLoad(loader, _firstPath, Times.Once());
        VerifyLoad(loader, _secondPath, Times.Never());
        Assert.Contains(logger.Entries, e => e.Message.Contains("catalog load worker cancelled", StringComparison.Ordinal));
        Assert.DoesNotContain(logger.Entries, e => e.Level == LogLevel.Error);
    }

    [Fact]
    public async Task Blocked_conflicts_are_still_totalled_and_fail_the_run_when_configured()
    {
        var conflicted = new BusinessReferenceDataCatalogLoadSummary { FilePath = _secondPath };
        conflicted.BlockedConflicts.Add("set=X value=Y conflict");
        var loader = new Mock<IBusinessReferenceDataCatalogLoaderService>(MockBehavior.Strict);
        SetupLoad(loader, _firstPath).ThrowsAsync(new InvalidOperationException("boom"));
        SetupLoad(loader, _secondPath).ReturnsAsync(conflicted);
        var logger = new CapturingLogger();

        await RunWorkerAsync(loader.Object, logger, CancellationToken.None);

        Assert.Contains(logger.Entries, e => e.Level == LogLevel.Error
            && e.Message.Contains("catalog load worker failed", StringComparison.Ordinal)
            && e.Exception is InvalidOperationException { Message: "business_reference_data_catalog_load_blocked_conflicts" });
    }

    private async Task RunWorkerAsync(IBusinessReferenceDataCatalogLoaderService loader, CapturingLogger logger, CancellationToken ct)
    {
        var services = new ServiceCollection();
        services.AddScoped(_ => loader);
        using var provider = services.BuildServiceProvider();
        var options = Options.Create(new BusinessReferenceDataCatalogLoadOptions
        {
            Enabled = true,
            CatalogPath = _dir,
            TenantId = "00000000-0000-0000-0000-000000000001",
            ActorId = "test-actor",
            FailOnBlockedConflicts = true,
            RequiredSetCodes = ["TEST_SET"]
        });
        var worker = new BusinessReferenceDataCatalogLoadWorker(
            provider.GetRequiredService<IServiceScopeFactory>(), options, logger);

        await worker.StartAsync(ct);
        await worker.ExecuteTask!;
    }

    private static Moq.Language.Flow.ISetup<IBusinessReferenceDataCatalogLoaderService, Task<BusinessReferenceDataCatalogLoadSummary>> SetupLoad(
        Mock<IBusinessReferenceDataCatalogLoaderService> loader, string path) =>
        loader.Setup(l => l.LoadFromFileAsync(path, It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()));

    private static void VerifyLoad(Mock<IBusinessReferenceDataCatalogLoaderService> loader, string path, Times times) =>
        loader.Verify(l => l.LoadFromFileAsync(path, It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()), times);

    private sealed record LogEntry(LogLevel Level, string Message, Exception? Exception);

    private sealed class CapturingLogger : ILogger<BusinessReferenceDataCatalogLoadWorker>
    {
        private readonly List<LogEntry> _entries = [];

        public IReadOnlyList<LogEntry> Entries
        {
            get
            {
                lock (_entries)
                {
                    return _entries.ToList();
                }
            }
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            lock (_entries)
            {
                _entries.Add(new LogEntry(logLevel, formatter(state, exception), exception));
            }
        }
    }
}
