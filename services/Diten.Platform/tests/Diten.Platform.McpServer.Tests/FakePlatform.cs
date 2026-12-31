using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.McpServer.Tests;

internal sealed record PlatformCall(
    string Method, string Path, IReadOnlyDictionary<string, string> Query, string Authorization, string RequestNumber,
    bool HasTenantHeader);

/// <summary>
/// Stands in Platform's place on a real Kestrel at 127.0.0.1:0. It answers from the contract samples unless a test says
/// otherwise, and remembers every call. It cannot check a token's signature: that is measured on the real Platform line.
/// </summary>
internal sealed class FakePlatform : IAsyncDisposable
{
    public const string Root = "/api/v1/agent-work-items";

    private readonly WebApplication _app;
    private readonly ConcurrentQueue<PlatformCall> _calls = new();

    private FakePlatform(WebApplication app) => _app = app;

    public string Url { get; private set; } = "";
    public IReadOnlyList<PlatformCall> Calls => [.. _calls];
    public IReadOnlyList<PlatformCall> AccessCalls => [.. _calls.Where(call => call.Path == Root + "/access")];
    public IReadOnlyList<PlatformCall> DataCalls => [.. _calls.Where(call => call.Path != Root + "/access")];

    /// <summary>What <c>…/access</c> answers; the sample 200 unless replaced.</summary>
    public Func<HttpContext, Task> Access { get; set; } = context => AnswerAsync(context, ContractSample.Read("access"));

    /// <summary>What the three data endpoints answer; the matching sample unless replaced.</summary>
    public Func<HttpContext, Task> Data { get; set; } = context => AnswerAsync(context, ContractSample.Read(
        context.Request.Path.Value switch
        {
            Root => "search",
            Root + "/reference" => "reference",
            _ => "get-done"
        }));

    public static async Task<FakePlatform> StartAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.WebHost.ConfigureKestrel(kestrel => kestrel.Limits.MaxRequestHeadersTotalSize = 256 * 1024);
        builder.Logging.ClearProviders();
        var app = builder.Build();
        var platform = new FakePlatform(app);
        app.Run(platform.HandleAsync);
        await app.StartAsync();
        platform.Url = app.Services.GetRequiredService<IServer>().Features
            .GetRequiredFeature<IServerAddressesFeature>().Addresses.Single();
        return platform;
    }

    public static async Task AnswerAsync(HttpContext context, ContractSample sample)
        => await AnswerAsync(context, sample.Status, sample.Body.ToJsonString());

    public static async Task AnswerAsync(HttpContext context, int status, string body)
    {
        context.Response.StatusCode = status;
        if (status != StatusCodes.Status204NoContent)
        {
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(body);
        }
    }

    private Task HandleAsync(HttpContext context)
    {
        var request = context.Request;
        _calls.Enqueue(new PlatformCall(
            request.Method,
            request.Path.Value!,
            request.Query.ToDictionary(pair => pair.Key, pair => pair.Value.ToString(), StringComparer.Ordinal),
            request.Headers.Authorization.ToString(),
            request.Headers["X-Correlation-Id"].ToString(),
            request.Headers.ContainsKey("X-Tenant-Id")));
        return request.Path.Value == Root + "/access" ? Access(context) : Data(context);
    }

    public async ValueTask DisposeAsync()
    {
        using var stopping = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        await _app.StopAsync(stopping.Token);
        await _app.DisposeAsync();
    }
}
