using System.Globalization;

namespace Diten.Platform.McpServer;

/// <summary>What the process needs to start: where it listens (127.0.0.1 only) and which Platform it asks.</summary>
public sealed record McpServerSettings(int ListenPort, Uri PlatformBaseUrl);

/// <summary>The process refuses to start. The message names the setting that has to change.</summary>
public sealed class McpServerStartupException(string message) : Exception(message);

/// <summary>
/// MOD-0024-FU04 §8 — decides, before anything listens, whether this process may start. It starts only in Development
/// or Test, only on the loopback port it was given, and only against a loopback Platform. Every other way of choosing
/// an address (ASPNETCORE_URLS, HTTP_PORTS, HTTPS_PORTS, Kestrel:Endpoints, IIS) stops the start instead of being
/// silently ignored.
/// </summary>
public static class McpServerStartupGuard
{
    public const string ListenPortKey = "McpServer:ListenPort";
    public const string PlatformBaseUrlKey = "McpServer:PlatformBaseUrl";

    private static readonly string[] AllowedEnvironments = ["Development", "Test"];

    /// <summary>Another way to choose the listening address → the name the operator knows it by.</summary>
    private static readonly (string Key, string Name)[] AddressSettings =
    [
        ("urls", "ASPNETCORE_URLS"),
        ("http_ports", "ASPNETCORE_HTTP_PORTS"),
        ("https_ports", "ASPNETCORE_HTTPS_PORTS")
    ];

    /// <summary>The variables IIS (in-process and out-of-process) hands to the worker.</summary>
    private static readonly string[] IisVariables =
    [
        "APP_POOL_ID",
        "ASPNETCORE_IIS_HTTPAUTH",
        "ASPNETCORE_IIS_PHYSICAL_PATH",
        "ASPNETCORE_PORT",
        "ASPNETCORE_TOKEN",
        "ASPNETCORE_APPL_PATH"
    ];

    public static McpServerSettings Check(
        IConfiguration configuration,
        string environmentName,
        Func<string, string?> environmentVariable)
    {
        if (!AllowedEnvironments.Contains(environmentName, StringComparer.OrdinalIgnoreCase))
        {
            throw new McpServerStartupException(
                $"The environment is '{environmentName}' (an environment that is not named counts as Production). "
                + "This process starts only in Development or Test: set ASPNETCORE_ENVIRONMENT.");
        }

        foreach (var (key, name) in AddressSettings)
        {
            if (!string.IsNullOrWhiteSpace(configuration[key]))
            {
                throw new McpServerStartupException(
                    $"{name} is set. The listening address is chosen only by {ListenPortKey}: remove {name}.");
            }
        }

        if (configuration.GetSection("Kestrel:Endpoints").GetChildren().Any())
        {
            throw new McpServerStartupException(
                $"Kestrel:Endpoints is set. The listening address is chosen only by {ListenPortKey}: remove Kestrel:Endpoints.");
        }

        foreach (var variable in IisVariables)
        {
            if (!string.IsNullOrEmpty(environmentVariable(variable)))
            {
                throw new McpServerStartupException(
                    $"{variable} is set, so the process is running under IIS. It runs only as a local process.");
            }
        }

        return new McpServerSettings(ReadListenPort(configuration), ReadPlatformBaseUrl(configuration));
    }

    private static int ReadListenPort(IConfiguration configuration)
    {
        var text = configuration[ListenPortKey];
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new McpServerStartupException(
                $"{ListenPortKey} is empty. Give the port to listen on, or 0 to let the operating system choose a free one.");
        }

        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var port) || port > ushort.MaxValue)
        {
            throw new McpServerStartupException($"{ListenPortKey} must be a whole number from 0 to 65535.");
        }

        return port;
    }

    private static Uri ReadPlatformBaseUrl(IConfiguration configuration)
    {
        var text = configuration[PlatformBaseUrlKey];
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new McpServerStartupException($"{PlatformBaseUrlKey} is empty. Give the address of the local Platform.");
        }

        if (!Uri.TryCreate(text, UriKind.Absolute, out var url)
            || (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps)
            || url.AbsolutePath != "/"
            || url.Query.Length > 0
            || url.Fragment.Length > 0
            || url.UserInfo.Length > 0)
        {
            throw new McpServerStartupException(
                $"{PlatformBaseUrlKey} must be an http(s) address without a path, a query or a user name.");
        }

        if (!url.IsLoopback)
        {
            throw new McpServerStartupException(
                $"{PlatformBaseUrlKey} is not a local address. The caller's token is sent there, so it must be on this machine.");
        }

        return url;
    }
}
