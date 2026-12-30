using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Startup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>The production persistence registration without the web host.</summary>
internal static class HcmDatabase
{
    public static ServiceProvider Provider(string connectionString, string database, IEmployeeProtectionKeyRing keyRing)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = connectionString,
                ["Mongo:DatabaseName"] = database
            })
            .Build();
        return new ServiceCollection()
            .AddPersistence(configuration)
            .AddLogging()
            .AddSingleton(keyRing)
            .AddSingleton<IEmployeeFieldProtector, EmployeeFieldProtector>()
            .BuildServiceProvider();
    }

    /// <summary>What the service does to the database when it starts.</summary>
    public static async Task InitializeAsync(string connectionString, string database, IEmployeeProtectionKeyRing keyRing)
    {
        await using var provider = Provider(connectionString, database, keyRing);
        using var scope = provider.CreateScope();
        await scope.ServiceProvider.GetRequiredService<HcmDatabaseInitializer>().InitializeAsync(CancellationToken.None);
    }
}
