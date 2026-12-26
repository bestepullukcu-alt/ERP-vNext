using Diten.HcmService.Application.Common;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence.Mapping;
using Diten.HcmService.Persistence.Repositories;
using Diten.HcmService.Persistence.Startup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        HcmClassMaps.Register();

        var connectionString = configuration["Mongo:ConnectionString"]
            ?? throw new InvalidOperationException("Configuration error: 'Mongo:ConnectionString' is missing.");
        var databaseName = configuration["Mongo:DatabaseName"]
            ?? throw new InvalidOperationException("Configuration error: 'Mongo:DatabaseName' is missing.");

        services.AddSingleton<IMongoClient>(_ => CreateClient(connectionString));
        services.AddScoped<IMongoDatabase>(provider => provider.GetRequiredService<IMongoClient>().GetDatabase(databaseName));
        services.AddSingleton<IHcmStoreErrors, HcmStoreErrors>();
        services.AddScoped<HcmSessionContext>();
        services.AddScoped<IHcmUnitOfWork, HcmUnitOfWork>();
        services.AddScoped<IEmployeeDraftSessionRepository, EmployeeDraftSessionRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeChangeHistoryRepository, EmployeeChangeHistoryRepository>();
        services.AddScoped<IEmployeeProtectionRenewalRepository, EmployeeProtectionRenewalRepository>();
        services.AddScoped<ProtectedDataInspector>();
        services.AddScoped<ProtectionKeyChecker>();
        services.AddScoped<HcmDatabaseInitializer>();
        services.AddScoped<HcmDatabaseProbe>();

        return services;
    }

    /// <summary>The driver repeats the connection text in its error, so the error is replaced by the name of the setting.</summary>
    private static MongoClient CreateClient(string connectionString)
    {
        try
        {
            return new MongoClient(MongoClientSettings.FromConnectionString(connectionString));
        }
        catch (Exception exception) when (exception is MongoException or FormatException or ArgumentException)
        {
            throw new HcmStartupException("The setting 'Mongo:ConnectionString' is not a usable connection string.", exception);
        }
    }
}
