using System.Net;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Features;

namespace Diten.Platform.McpServer;

/// <summary>
/// MOD-0024-FU04 — the thin MCP process: client → this process (<c>/mcp</c>) → Platform
/// (<c>api/v1/agent-work-items</c>). No database, no business rule, no permission rule: Platform decides, this process
/// translates.
/// </summary>
public static class Program
{
    /// <summary>Same budget as Platform: the access token carries one claim per permission and outgrows 32 KB.</summary>
    public const int MaxRequestHeadersSize = 64 * 1024;

    public const int MaxRequestBodySize = 64 * 1024;

    public static async Task<int> Main(string[] args)
    {
        WebApplication app;
        try
        {
            app = Build(args);
        }
        catch (McpServerStartupException refusal)
        {
            await Console.Error.WriteLineAsync($"The MCP server did not start. {refusal.Message}");
            return 1;
        }

        await app.RunAsync();
        return 0;
    }

    /// <summary>The whole process, not yet started. The tests start this same application.</summary>
    public static WebApplication Build(string[] args, Action<WebApplicationBuilder>? configure = null)
    {
        var builder = WebApplication.CreateBuilder(args);
        configure?.Invoke(builder);

        var settings = McpServerStartupGuard.Check(
            builder.Configuration, builder.Environment.EnvironmentName, Environment.GetEnvironmentVariable);

        // The SDK writes whole messages to its log at Trace: never below Warning, whatever the settings say.
        builder.Logging.AddFilter("ModelContextProtocol", LogLevel.Warning);

        builder.WebHost.ConfigureKestrel(kestrel =>
        {
            kestrel.Listen(IPAddress.Loopback, settings.ListenPort);
            kestrel.Limits.MaxRequestHeadersTotalSize = MaxRequestHeadersSize;
            kestrel.Limits.MaxRequestBodySize = MaxRequestBodySize;
            kestrel.AddServerHeader = false;
        });

        builder.Services.AddSingleton<WorkCenterMcpMapper>();
        builder.Services.AddScoped<McpRequestNumber>();
        builder.Services.AddScoped<McpCallerToken>();
        builder.Services.AddPlatformAgentWorkClient(settings.PlatformBaseUrl);
        builder.Services
            .AddMcpServer(options => options.ServerInfo = new() { Name = "diten-work-center", Version = "1.0.0" })
            .WithHttpTransport(transport => transport.Stateless = true)
            .WithWorkCenterTools();

        var app = builder.Build();
        app.UseMiddleware<McpRequestGate>();
        app.MapMcp(McpRequestGate.McpPath);

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            // The address the server REPORTS after binding, not the setting: with ListenPort 0 only this one is real.
            foreach (var address in app.Services.GetRequiredService<IServer>().Features
                         .GetRequiredFeature<IServerAddressesFeature>().Addresses)
            {
                app.Logger.LogInformation("The MCP server is listening on {Address}", address + McpRequestGate.McpPath);
            }
        });

        return app;
    }
}
