using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using MongoDB.Driver.Core.Configuration;

namespace Diten.HcmService.LocalSeed;

/// <summary>The database the tool may touch: one on this computer whose name says that it is temporary.</summary>
public sealed partial record LocalSeedTarget(string ConnectionString, string DatabaseName)
{
    private const string ConnectionStringSetting = "Mongo:ConnectionString";
    private const string DatabaseNameSetting = "Mongo:DatabaseName";

    /// <exception cref="LocalSeedRefusedException">The address is not local, or the name is not a temporary one.</exception>
    public static LocalSeedTarget From(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var name = configuration[DatabaseNameSetting] ?? string.Empty;
        if (!TemporaryName().IsMatch(name))
        {
            throw new LocalSeedRefusedException($"The setting '{DatabaseNameSetting}' has to be a temporary name: hcm_tmp_ and then lower-case letters, digits or _.");
        }

        return new LocalSeedTarget(LocalAddress(configuration[ConnectionStringSetting]), name);
    }

    private static string LocalAddress(string? connectionString)
    {
        MongoUrlBuilder address;
        try
        {
            address = new MongoUrlBuilder(connectionString);
        }
        catch (Exception exception) when (exception is MongoException or FormatException or ArgumentException)
        {
            throw new LocalSeedRefusedException($"The setting '{ConnectionStringSetting}' is not a usable connection string.");
        }

        var servers = address.Servers?.ToArray() ?? [];
        if (address.Scheme != ConnectionStringScheme.MongoDB || servers.Length != 1 || !IsThisComputer(servers[0].Host))
        {
            throw new LocalSeedRefusedException($"The setting '{ConnectionStringSetting}' has to name one server on this computer.");
        }

        // Without this the driver follows the member list of the replica set, and that list can name another computer.
        address.DirectConnection = true;
        address.ReplicaSetName = null;
        return address.ToString();
    }

    private static bool IsThisComputer(string host)
        => string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase)
           || (IPAddress.TryParse(host.Trim('[', ']'), out var address) && IPAddress.IsLoopback(address));

    [GeneratedRegex("^hcm_tmp_[a-z0-9_]{1,40}\\z", RegexOptions.CultureInvariant)]
    private static partial Regex TemporaryName();
}
