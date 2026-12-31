using System.Net;
using Diten.CrmService.Application.Features.Knowledge.Content;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Infrastructure;
using Diten.CrmService.Infrastructure.Auth;
using Diten.CrmService.Infrastructure.Knowledge;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 — the two Platform clients as production registers them, over real loopback HTTP: what the fake
/// handler of the other tests replaces.</summary>
public sealed class KnowledgeFileClientTests
{
    /// <summary>The internal key and the author's token must not travel to an address the Platform's answer names.</summary>
    [Theory]
    [InlineData(301)]
    [InlineData(302)]
    [InlineData(307)]
    [InlineData(308)]
    public async Task Redirect_is_not_followed_and_is_unavailable(int status)
    {
        var elsewhere = 0;
        await using var other = await ServeAsync(http =>
        {
            Interlocked.Increment(ref elsewhere);
            http.Response.StatusCode = 200;
        });
        var asked = 0;
        await using var platform = await ServeAsync(http =>
        {
            Interlocked.Increment(ref asked);
            http.Response.StatusCode = status;
            http.Response.Headers.Location = other.Urls.Single() + http.Request.Path + http.Request.QueryString;
        });
        await using var services = Services(platform.Urls.Single());
        using var scope = services.CreateScope();
        var reader = scope.ServiceProvider.GetRequiredService<IControlledDocumentFileReader>();
        var resolver = scope.ServiceProvider.GetRequiredService<IKnowledgeFileVersionResolver>();
        var (tenant, document, version) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        var facts = await reader.GetVersionAsync(tenant, document, version, default);
        using var content = await reader.OpenContentAsync(tenant, document, version, null, default);
        var resolution = await resolver.ResolveCurrentAsync(document, default);

        Assert.Equal(0, elsewhere);
        Assert.Equal(3, asked);
        Assert.Equal(ControlledDocumentFileOutcome.Unavailable, facts.Outcome);
        Assert.Equal(ControlledDocumentFileOutcome.Unavailable, content.Outcome);
        Assert.Equal((null, KnowledgeReasonCodes.FileDependencyUnavailable), (resolution.Version, resolution.ErrorCode));
    }

    /// <summary>Every way out of OpenContentAsync without a body ends the time limit it started, not only the response.</summary>
    [Theory]
    [InlineData("refused")]
    [InlineData("broken")]
    [InlineData("caller-gone")]
    public async Task Time_limit_is_disposed_when_no_content_is_handed_over(string why)
    {
        var body = new StalledStream(why == "caller-gone" ? null : why == "broken" ? new IOException("cut") : new System.Text.Json.JsonException());
        using var caller = new CancellationTokenSource();
        var reader = new PlatformControlledDocumentFileReader(
            new HttpClient(new Always(new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StreamContent(body) })),
            new ConfigurationBuilder().Build(),
            Options.Create(new AuthServiceOptions { InternalApiKey = "client-tests-key" }),
            NullLogger<PlatformControlledDocumentFileReader>.Instance);

        var open = reader.OpenContentAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, caller.Token);
        if (why == "caller-gone")
        {
            await caller.CancelAsync();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => open);
        }
        else
        {
            using var content = await open;
            Assert.Equal(ControlledDocumentFileOutcome.Unavailable, content.Outcome);
        }

        // The body was read under the limit's own token; a disposed source refuses its wait handle.
        Assert.Throws<ObjectDisposedException>(() => body.Token!.Value.WaitHandle);
    }

    private static ServiceProvider Services(string address)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["PlatformService:BaseUrl"] = address,
            ["Gateway:BaseUrl"] = address,
            ["AuthService:InternalApiKey"] = "client-tests-key"
        }).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }

    private static async Task<WebApplication> ServeAsync(Action<HttpContext> answer)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();
        app.Run(http =>
        {
            answer(http);
            return Task.CompletedTask;
        });
        await app.StartAsync();
        return app;
    }

    private sealed class Always(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(response);
    }
}
