using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

namespace Diten.Platform.McpServer.Tests;

/// <summary>
/// MOD-0024-FU04 §8 — how the process starts and what is inside it. AC-2 and AC-34 start the REAL process: environment
/// variables, the exit code and the bound address are what an operator meets. AC-31, AC-32 read the build output.
/// </summary>
public sealed partial class StartupTests
{
    private static readonly string[] CleanedVariables =
    [
        "ASPNETCORE_ENVIRONMENT", "DOTNET_ENVIRONMENT", "ASPNETCORE_URLS", "DOTNET_URLS", "URLS",
        "ASPNETCORE_HTTP_PORTS", "ASPNETCORE_HTTPS_PORTS"
    ];

    private static Dictionary<string, string> Good => new()
    {
        ["ASPNETCORE_ENVIRONMENT"] = "Test",
        ["McpServer__ListenPort"] = "0",
        ["McpServer__PlatformBaseUrl"] = "http://127.0.0.1:9"
    };

    // ---- AC-2 ----

    [Theory]
    [InlineData(null, "Production")]
    [InlineData("Production", "Production")]
    [InlineData("Staging", "Staging")]
    [InlineData("Prod", "Prod")]
    public async Task Outside_Development_and_Test_the_process_does_not_start_and_says_why(string? environment, string named)
    {
        var settings = Good;
        settings.Remove("ASPNETCORE_ENVIRONMENT");
        if (environment is not null)
        {
            settings["ASPNETCORE_ENVIRONMENT"] = environment;
        }

        await using var process = McpProcess.Start(settings);
        await process.RefusedAsync($"'{named}'", "ASPNETCORE_ENVIRONMENT");
    }

    [Theory]
    [InlineData("Development")]
    [InlineData("Test")]
    public async Task In_Development_and_Test_it_starts_on_the_loopback_address_it_reports(string environment)
    {
        var settings = Good;
        settings["ASPNETCORE_ENVIRONMENT"] = environment;
        await using var process = McpProcess.Start(settings);

        var addresses = await process.ListeningAsync();

        var address = new Uri(Assert.Single(addresses));
        Assert.Equal("127.0.0.1", address.Host);
        Assert.NotEqual(0, address.Port);
        Assert.Equal("/mcp", address.AbsolutePath);

        // The address is real: the process answers there, and nothing listens on that port on another interface.
        using var client = new HttpClient();
        using var answer = await client.PostAsync(address, new StringContent("{}"));
        Assert.Equal(HttpStatusCode.Unauthorized, answer.StatusCode);
        var listeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
            .Where(listener => listener.Port == address.Port).ToList();
        Assert.All(listeners, listener => Assert.Equal(IPAddress.Loopback, listener.Address));
    }

    // ---- AC-34 ----

    [Theory]
    [InlineData("McpServer__ListenPort", "", "McpServer:ListenPort")]
    [InlineData("McpServer__ListenPort", "abc", "McpServer:ListenPort")]
    [InlineData("McpServer__PlatformBaseUrl", "", "McpServer:PlatformBaseUrl")]
    [InlineData("McpServer__PlatformBaseUrl", "http://192.0.2.10:8080", "McpServer:PlatformBaseUrl")]
    [InlineData("McpServer__PlatformBaseUrl", "http://platform.example", "McpServer:PlatformBaseUrl")]
    [InlineData("McpServer__PlatformBaseUrl", "http://127.0.0.1:9/x", "McpServer:PlatformBaseUrl")]
    [InlineData("ASPNETCORE_URLS", "http://127.0.0.1:0", "ASPNETCORE_URLS")]
    [InlineData("ASPNETCORE_HTTP_PORTS", "0", "ASPNETCORE_HTTP_PORTS")]
    [InlineData("ASPNETCORE_HTTPS_PORTS", "0", "ASPNETCORE_HTTPS_PORTS")]
    [InlineData("Kestrel__Endpoints__Http__Url", "http://127.0.0.1:0", "Kestrel:Endpoints")]
    [InlineData("APP_POOL_ID", "havuz", "APP_POOL_ID")]
    [InlineData("ASPNETCORE_IIS_HTTPAUTH", "anonymous;", "ASPNETCORE_IIS_HTTPAUTH")]
    [InlineData("ASPNETCORE_IIS_PHYSICAL_PATH", "C:/x", "ASPNETCORE_IIS_PHYSICAL_PATH")]
    [InlineData("ASPNETCORE_PORT", "0", "ASPNETCORE_PORT")]
    [InlineData("ASPNETCORE_TOKEN", "x", "ASPNETCORE_TOKEN")]
    [InlineData("ASPNETCORE_APPL_PATH", "/x", "ASPNETCORE_APPL_PATH")]
    public async Task One_wrong_setting_beside_good_ones_stops_the_start_and_is_named(string variable, string value, string named)
    {
        var settings = Good;
        settings[variable] = value;
        await using var process = McpProcess.Start(settings);
        await process.RefusedAsync(named);
    }

    [Fact]
    public void The_settings_files_in_the_repository_hold_no_port_no_connection_string_and_no_key()
    {
        var folder = SourceFolder();
        Assert.Equal(["appsettings.json"], Directory.GetFiles(folder, "*.json").Select(Path.GetFileName));
        Assert.False(Directory.Exists(Path.Combine(folder, "Properties")));

        var values = Flatten(JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "appsettings.json")))!, "")
            .ToDictionary(pair => pair.Key, pair => pair.Value);
        Assert.Equal(
            [
                "Logging:LogLevel:Default", "Logging:LogLevel:Microsoft.AspNetCore", "Logging:LogLevel:ModelContextProtocol",
                "McpServer:ListenPort", "McpServer:PlatformBaseUrl"
            ],
            values.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("", values["McpServer:ListenPort"]);
        Assert.Equal("", values["McpServer:PlatformBaseUrl"]);
    }

    private static IEnumerable<KeyValuePair<string, string>> Flatten(JsonNode node, string prefix) => node is JsonObject branch
        ? branch.SelectMany(pair => Flatten(pair.Value!, prefix.Length == 0 ? pair.Key : $"{prefix}:{pair.Key}"))
        : [new(prefix, node.ToString())];

    // ---- AC-31, AC-32: thin ----

    [Fact]
    public void The_build_output_holds_no_other_Diten_assembly_no_database_no_queue_and_the_pinned_json_package()
    {
        var libraries = JsonNode.Parse(File.ReadAllText(
                Path.Combine(AppContext.BaseDirectory, "Diten.Platform.McpServer.deps.json")))!["libraries"]!
            .AsObject().Select(pair => pair.Key.Split('/')).ToDictionary(parts => parts[0], parts => parts[1]);

        Assert.Equal(["Diten.Platform.McpServer"], libraries.Keys.Where(name => name.StartsWith("Diten", StringComparison.OrdinalIgnoreCase)));
        Assert.DoesNotContain(libraries.Keys, name =>
            new[] { "MongoDB", "Hangfire", "MassTransit", "RabbitMQ", "Quartz" }.Any(part => name.StartsWith(part, StringComparison.OrdinalIgnoreCase)));
        Assert.Equal("2.4.1", libraries["ModelContextProtocol.AspNetCore"]);
        Assert.True(Version.Parse(libraries["System.Text.Json"]) >= new Version(10, 0, 16), libraries["System.Text.Json"]);
    }

    [Fact]
    public async Task Nothing_of_ours_runs_in_the_background_and_the_tools_depend_only_on_the_closed_list()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        Assert.DoesNotContain(server.Services.GetServices<IHostedService>(),
            job => job.GetType().Assembly == typeof(Program).Assembly);

        // The registered tools, not a list written here: a tool added later is measured too.
        var methods = server.Services.GetServices<McpServerTool>()
            .Select(tool => tool.Metadata.OfType<System.Reflection.MethodInfo>().Single()).ToList();
        Assert.NotEmpty(methods);
        Type[] services = [typeof(PlatformAgentWorkClient), typeof(WorkCenterMcpMapper), typeof(McpRequestNumber)];
        Type[] arguments = [typeof(string), typeof(string[]), typeof(int?), typeof(Guid), typeof(CancellationToken)];
        Assert.All(methods.Select(method => method.DeclaringType!).Distinct(), type => Assert.All(
            type.GetConstructors().SelectMany(constructor => constructor.GetParameters()),
            parameter => Assert.Contains(parameter.ParameterType, services)));
        Assert.All(methods.SelectMany(method => method.GetParameters()),
            parameter => Assert.Contains(parameter.ParameterType, services.Concat(arguments)));
    }

    private static string SourceFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var candidate = Path.Combine(folder.FullName, "services", "Diten.Platform", "src", "Diten.Platform.McpServer");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new DirectoryNotFoundException("The MCP project was not found above the test output.");
    }

    /// <summary>The real process, started as an operator starts it. Always stopped by its own handle.</summary>
    private sealed partial class McpProcess : IAsyncDisposable
    {
        private readonly Process _process;
        private readonly ConcurrentQueue<string> _output = new();

        private McpProcess(Process process) => _process = process;

        private string Output => string.Join('\n', _output);

        public static McpProcess Start(Dictionary<string, string> settings)
        {
            var start = new ProcessStartInfo(Environment.ProcessPath is { } host && Path.GetFileNameWithoutExtension(host) == "dotnet" ? host : "dotnet")
            {
                WorkingDirectory = AppContext.BaseDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            start.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "Diten.Platform.McpServer.dll"));
            foreach (var variable in CleanedVariables)
            {
                start.Environment.Remove(variable);
            }

            foreach (var (name, value) in settings)
            {
                start.Environment[name] = value;
            }

            var process = new McpProcess(new Process { StartInfo = start });
            process._process.OutputDataReceived += (_, line) => process._output.Enqueue(line.Data ?? "");
            process._process.ErrorDataReceived += (_, line) => process._output.Enqueue(line.Data ?? "");
            process._process.Start();
            process._process.BeginOutputReadLine();
            process._process.BeginErrorReadLine();
            return process;
        }

        /// <summary>It ended by itself, with an error, and named what is wrong.</summary>
        public async Task RefusedAsync(params string[] named)
        {
            using var patience = new CancellationTokenSource(TimeSpan.FromSeconds(20));
            try
            {
                await _process.WaitForExitAsync(patience.Token);
            }
            catch (OperationCanceledException)
            {
                Assert.Fail("The process did not stop. " + Output);
            }

            _process.WaitForExit();
            Assert.Equal(1, _process.ExitCode);
            Assert.All(named, text => Assert.Contains(text, Output));
            Assert.DoesNotContain("is listening on", Output, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<IReadOnlyList<string>> ListeningAsync()
        {
            for (var i = 0; i < 200; i++)
            {
                var found = Address().Matches(Output).Select(match => match.Groups[1].Value).ToList();
                if (found.Count > 0 || _process.HasExited)
                {
                    Assert.False(_process.HasExited, Output);
                    return found;
                }

                await Task.Delay(100);
            }

            Assert.Fail("The process reported no address. " + Output);
            return [];
        }

        [GeneratedRegex(@"The MCP server is listening on (\S+)")]
        private static partial Regex Address();

        public async ValueTask DisposeAsync()
        {
            if (!_process.HasExited)
            {
                _process.Kill();
                await _process.WaitForExitAsync();
            }

            _process.Dispose();
        }
    }
}
