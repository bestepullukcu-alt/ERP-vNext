using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.McpServer.Tests;

internal sealed record HttpAnswer(HttpStatusCode Status, string Body, HttpResponseHeaders Headers)
{
    /// <summary>The <c>code</c> of a refusal at the HTTP level.</summary>
    public string? Code => JsonNode.Parse(Body)?["code"]?.GetValue<string>();
}

/// <summary>The result of <c>tools/call</c>.</summary>
internal sealed record ToolAnswer(bool IsError, string Text, JsonElement? Structured)
{
    public JsonNode Json => JsonNode.Parse(Text)!;
    public string? Code => (string?)Json["code"];
    public string? Field => (string?)Json["field"];
    public string? Rule => (string?)Json["rule"];
}

/// <summary>
/// The production application (<see cref="Program.Build"/>) on its real Kestrel at 127.0.0.1:0, with its production HTTP
/// handler, asking <see cref="FakePlatform"/>. The log is captured at the most verbose level the settings can ask for.
/// </summary>
internal sealed class McpServerHost : IAsyncDisposable
{
    public const string Token = "uydurma-belirtec-degeri-9f3c";

    private readonly WebApplication _app;
    private readonly HttpClient _client = new(new SocketsHttpHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(40) };

    private McpServerHost(WebApplication app, LogCapture logs)
    {
        _app = app;
        Logs = logs;
    }

    public LogCapture Logs { get; }
    public IServiceProvider Services => _app.Services;
    public IReadOnlyList<string> Addresses { get; private set; } = [];

    public static async Task<McpServerHost> StartAsync(string platformUrl, Action<WebApplicationBuilder>? configure = null)
    {
        var logs = new LogCapture();
        var app = Program.Build(
            [
                "--environment=Test", "--McpServer:ListenPort=0", $"--McpServer:PlatformBaseUrl={platformUrl}",
                "--Logging:LogLevel:Default=Trace", "--Logging:LogLevel:ModelContextProtocol=Trace"
            ],
            builder =>
            {
                builder.Logging.ClearProviders();
                builder.Logging.AddProvider(logs);
                configure?.Invoke(builder);
            });
        var host = new McpServerHost(app, logs);
        await app.StartAsync();
        host.Addresses = [.. app.Services.GetRequiredService<IServer>().Features
            .GetRequiredFeature<IServerAddressesFeature>().Addresses];
        return host;
    }

    public async Task<HttpAnswer> SendAsync(
        HttpMethod method, string path, string? body, string? authorization = "Bearer " + Token,
        params (string Name, string Value)[] headers)
    {
        using var request = new HttpRequestMessage(method, Addresses.Single() + path);
        if (body is not null)
        {
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        }

        request.Headers.TryAddWithoutValidation("Accept", "application/json, text/event-stream");
        if (authorization is not null)
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }

        foreach (var (name, value) in headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        using var response = await _client.SendAsync(request);
        return new HttpAnswer(response.StatusCode, await response.Content.ReadAsStringAsync(), response.Headers);
    }

    public static string Message(string method, object? parameters = null)
        => JsonSerializer.Serialize(new { jsonrpc = "2.0", id = 1, method, @params = parameters ?? new { } });

    public static string Initialize => Message("initialize", new
    {
        protocolVersion = "2025-11-25",
        capabilities = new { },
        clientInfo = new { name = "test", version = "1" }
    });

    /// <summary>The <c>result</c> of one JSON-RPC message that was answered 200.</summary>
    public async Task<JsonNode> RpcAsync(string method, object? parameters = null, string authorization = "Bearer " + Token)
    {
        var answer = await SendAsync(HttpMethod.Post, "/mcp", Message(method, parameters), authorization);
        Assert.True(answer.Status == HttpStatusCode.OK, $"{(int)answer.Status} {answer.Body}");
        var json = answer.Body.Split('\n').FirstOrDefault(line => line.StartsWith("data:", StringComparison.Ordinal))?[5..] ?? answer.Body;
        var message = JsonNode.Parse(json)!;
        Assert.True(message["result"] is not null, json);
        return message["result"]!;
    }

    public async Task<ToolAnswer> CallAsync(string tool, object? arguments = null, string authorization = "Bearer " + Token)
    {
        var result = await RpcAsync("tools/call", new { name = tool, arguments = arguments ?? new { } }, authorization);
        var structured = result["structuredContent"];
        return new ToolAnswer(
            result["isError"]?.GetValue<bool>() ?? false,
            (string)Assert.Single(result["content"]!.AsArray())!["text"]!,
            structured is null ? null : JsonSerializer.Deserialize<JsonElement>(structured.ToJsonString()));
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        using var stopping = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        await _app.StopAsync(stopping.Token);
        await _app.DisposeAsync();
    }
}

/// <summary>Everything the process logged, scopes and exceptions included.</summary>
internal sealed class LogCapture : ILoggerProvider, ISupportExternalScope
{
    private readonly ConcurrentQueue<string> _lines = new();
    private IExternalScopeProvider _scopes = new LoggerExternalScopeProvider();

    public IReadOnlyList<string> Lines => [.. _lines];
    public string All => string.Join('\n', _lines);

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);
    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopes = scopeProvider;
    public void Dispose() { }

    private sealed class Logger(LogCapture owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => owner._scopes.Push(state);
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            var scopes = new StringBuilder();
            owner._scopes.ForEachScope((scope, text) => text.Append(scope is IEnumerable<KeyValuePair<string, object>> pairs
                ? string.Join(',', pairs.Select(pair => $"{pair.Key}={pair.Value}"))
                : scope?.ToString()).Append(' '), scopes);
            owner._lines.Enqueue($"{logLevel} {category} [{scopes}] {formatter(state, exception)} {exception}");
        }
    }
}
