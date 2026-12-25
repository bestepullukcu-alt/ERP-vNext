using Diten.BuildingBlocks.Security.Secrets;
using Diten.HcmService.Api.Security;
using Diten.HcmService.Application;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;
using Diten.HcmService.Persistence.Startup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.LocalSeed;

/// <summary>
/// Writes two employees of today through the repository of the service, and one draft and one employee of the older form as raw
/// documents. Every name is artificial, and the older records carry no sensitive value: the service would not start on them.
/// </summary>
public static class EmployeeSeeder
{
    private const string FirstNumber = "LS-0001";

    public static async Task RunAsync(
        LocalSeedTarget target,
        IConfiguration environment,
        Guid tenantId,
        TextWriter output,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(output);

        await using var provider = Services(target, environment);
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;

        // What the service itself checks before it writes.
        await services.GetRequiredService<HcmDatabaseInitializer>().InitializeAsync(cancellationToken);

        var employees = services.GetRequiredService<IEmployeeRepository>();
        if (await employees.EmployeeNumberExistsAsync(tenantId, FirstNumber, cancellationToken))
        {
            throw new LocalSeedRefusedException("This tenant already has the artificial employees in this database.");
        }

        var protector = services.GetRequiredService<IEmployeeFieldProtector>();
        await services.GetRequiredService<IHcmUnitOfWork>().ExecuteAsync(
            async (_, token) =>
            {
                foreach (var (employee, employment) in Today(tenantId, protector))
                {
                    await employees.AddWithEmploymentAsync(employee, employment, token);
                }

                return true;
            },
            cancellationToken);

        var database = services.GetRequiredService<IMongoDatabase>();
        foreach (var (collection, document) in OlderRecords.For(tenantId))
        {
            await database.GetCollection<BsonDocument>(collection).InsertOneAsync(document, cancellationToken: cancellationToken);
        }

        await output.WriteLineAsync("Written: 2 employees with an employment; older form: 1 draft, 1 employee, 1 employment.");
    }

    private static ServiceProvider Services(LocalSeedTarget target, IConfiguration environment)
    {
        var configuration = new ConfigurationBuilder()
            .AddConfiguration(environment)
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = target.ConnectionString,
                ["Mongo:DatabaseName"] = target.DatabaseName
            })
            .Build();

        // Production is the mode in which the secret store reads only environment variables.
        var host = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Production });
        return new ServiceCollection()
            .AddLogging()
            .AddSingleton<IConfiguration>(configuration)
            .AddApplication()
            .AddPersistence(configuration)
            .AddSecretsProvider(configuration, host.Environment, options => options.ServiceName = "Diten.HcmService")
            .AddSingleton<IEmployeeProtectionKeyRing, SecretsEmployeeProtectionKeyRing>()
            .BuildServiceProvider();
    }

    private static IEnumerable<(Employee Employee, EmploymentRecord Employment)> Today(Guid tenantId, IEmployeeFieldProtector protector)
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow);
        yield return Pair(tenantId, protector, FirstNumber, "Deneme", "Bir", day.AddYears(-1), EmploymentStatuses.Active);
        yield return Pair(tenantId, protector, "LS-0002", "Deneme", "İki", day.AddDays(14), EmploymentStatuses.Pending);
    }

    private static (Employee Employee, EmploymentRecord Employment) Pair(
        Guid tenantId,
        IEmployeeFieldProtector protector,
        string number,
        string firstName,
        string lastName,
        DateOnly start,
        string status)
    {
        var employee = new Employee
        {
            TenantId = tenantId,
            PersonId = Guid.NewGuid(),
            EmployeeNumber = number,
            LegalFirstName = firstName,
            LegalLastName = lastName,
            WorkEmail = $"{number.ToLowerInvariant()}@example.test"
        };
        var values = new EmployeeSensitiveValues(new DateOnly(1990, 1, 1), $"ozel.{number.ToLowerInvariant()}@example.test", "+90 555 000 00 00");
        employee.ReplaceSensitiveValues(values, protector.Seal(EmployeeProtectedRecord.Employee(tenantId, employee.Id), values));

        var employment = new EmploymentRecord
        {
            TenantId = tenantId,
            EmployeeId = employee.Id,
            LegalEntityId = Guid.NewGuid(),
            OrganizationUnitId = Guid.NewGuid(),
            PositionId = Guid.NewGuid(),
            StartDate = start,
            WorkerType = "permanent",
            ContractType = "indefinite",
            WorkMode = "full-time",
            ActivatedAtUtc = status == EmploymentStatuses.Active ? DateTimeOffset.UtcNow : null
        };
        employment.ChangeStatus(status);
        return (employee, employment);
    }
}
