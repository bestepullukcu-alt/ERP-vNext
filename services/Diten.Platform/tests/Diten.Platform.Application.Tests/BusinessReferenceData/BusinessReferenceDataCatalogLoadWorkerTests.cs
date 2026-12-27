using Diten.Platform.API.Services.BusinessReferenceData;
using Diten.Platform.Application.Features.BusinessReferenceData.Services;
using Diten.Platform.Infrastructure.Persistence.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace Diten.Platform.Application.Tests.BusinessReferenceData;

// The worker loads every *.json catalog beside CatalogPath in name order. One file that throws must not stop the files
// after it: the verified GSKU catalog (refused by the generic loader by design) sorts before treasury-reference.json,
// which carries currency-minor-units, so a stop there left the pricing currency list empty (503).
public sealed class BusinessReferenceDataCatalogLoadWorkerTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "brd-worker-" + Guid.NewGuid().ToString("N"));

    public BusinessReferenceDataCatalogLoadWorkerTests()
    {
        Directory.CreateDirectory(_dir);
        foreach (var name in new[] { "a-crm.json", "m-gsku.json", "t-treasury.json" })
        {
            File.WriteAllText(Path.Combine(_dir, name), "{}");
        }
    }

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch (IOException) { }
    }

    [Theory]
    [InlineData("VERIFIED_GSKU_CATALOG_CONTRACT_REQUIRED")]
    [InlineData("VERIFIED_MARKET_CATALOG_CONTRACT_REQUIRED")]
    [InlineData("catalog_parse_failed")]
    public async Task A_file_that_throws_does_not_stop_the_files_after_it(string failure)
    {
        var loaded = new List<string>();
        var loader = new Mock<IBusinessReferenceDataCatalogLoaderService>();
        loader.Setup(l => l.LoadFromFileAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .Returns((string file, Guid _, string _, IReadOnlyList<string> _, CancellationToken _) =>
            {
                var name = Path.GetFileName(file);
                if (name == "m-gsku.json")
                {
                    throw new InvalidOperationException(failure);
                }

                loaded.Add(name);
                return Task.FromResult(new BusinessReferenceDataCatalogLoadSummary { FilePath = file });
            });

        await RunWorkerAsync(loader.Object);

        Assert.Equal(new[] { "a-crm.json", "t-treasury.json" }, loaded);
    }

    private async Task RunWorkerAsync(IBusinessReferenceDataCatalogLoaderService loader)
    {
        var services = new ServiceCollection();
        services.AddSingleton(loader);
        using var provider = services.BuildServiceProvider();

        var options = Options.Create(new BusinessReferenceDataCatalogLoadOptions
        {
            Enabled = true,
            CatalogPath = Path.Combine(_dir, "a-crm.json"),
            TenantId = "11111111-1111-1111-1111-111111111111",
            RequiredSetCodes = ["currency-minor-units"]
        });

        var worker = new BusinessReferenceDataCatalogLoadWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            options,
            NullLogger<BusinessReferenceDataCatalogLoadWorker>.Instance);

        await worker.StartAsync(CancellationToken.None);
        await worker.ExecuteTask!;
        await worker.StopAsync(CancellationToken.None);
    }
}
