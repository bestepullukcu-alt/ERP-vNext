using Diten.HcmService.Application.Common;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Diten.HcmService.LocalSeed;

/// <summary>
/// <c>seed &lt;tenant id&gt; [&lt;user id&gt;]</c> writes artificial records, the draft and the waiting approval for that user; <c>count-legacy</c> only reads and prints counts. The address, the
/// database name and the keys come from environment variables, under the names the service uses.
/// </summary>
public static class LocalSeedProgram
{
    private const int Done = 0;
    private const int Refused = 1;

    public static async Task<int> Main(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);
        var configuration = new ConfigurationBuilder().AddEnvironmentVariables().Build();
        try
        {
            var target = LocalSeedTarget.From(configuration);
            switch (args)
            {
                case ["seed", var tenant] when Guid.TryParse(tenant, out var tenantId) && tenantId != Guid.Empty:
                    await EmployeeSeeder.RunAsync(target, configuration, tenantId, Guid.NewGuid(), Console.Out, CancellationToken.None);
                    return Done;
                case ["seed", var tenant, var user] when Guid.TryParse(tenant, out var tenantId) && tenantId != Guid.Empty
                                                        && Guid.TryParse(user, out var userId) && userId != Guid.Empty:
                    await EmployeeSeeder.RunAsync(target, configuration, tenantId, userId, Console.Out, CancellationToken.None);
                    return Done;
                case ["count-legacy"]:
                    await LegacyCounter.RunAsync(target, Console.Out, CancellationToken.None);
                    return Done;
                default:
                    return Refuse("Usage: seed <tenant id> [<user id>] | count-legacy");
            }
        }
        catch (Exception exception) when (exception is LocalSeedRefusedException or HcmStartupException)
        {
            return Refuse(exception.Message);
        }
        catch (Exception exception) when (exception is MongoException or TimeoutException)
        {
            // The text of a driver error can hold the address or a stored value.
            return Refuse($"The database refused the work. Error type: {exception.GetType().Name}");
        }
    }

    private static int Refuse(string reason)
    {
        Console.Error.WriteLine(reason);
        return Refused;
    }
}
