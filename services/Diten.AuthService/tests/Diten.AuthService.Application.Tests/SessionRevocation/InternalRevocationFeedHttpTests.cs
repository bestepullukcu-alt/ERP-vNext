using System.Globalization;
using System.Net;
using System.Text.Json;
using Diten.AuthService.Api.Controllers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-6 — <c>GET /internal/token-revocations</c> answers only with its own feed key (SQ-5): no key, a wrong key,
/// an empty header, the shared internal key → 401 and no record; an empty / blank configured key → 401 for every call. Each
/// record carries exactly id, tenantId, userId, sessionId, notBeforeUtc, createdAtUtc (no e-mail, name or reason); the envelope
/// carries only nextAfter beside the records; <c>since</c> returns every record with createdAtUtc ≥ since.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class InternalRevocationFeedHttpTests
{
    private const string Url = "internal/token-revocations";
    private readonly SessionRevocationTestHost _host;

    public InternalRevocationFeedHttpTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    internal static HttpClient FeedClient(SessionRevocationTestHost host, string? key)
    {
        var client = host.Client();
        if (key is not null) client.DefaultRequestHeaders.TryAddWithoutValidation(InternalTokenRevocationsController.FeedKeyHeader, key);
        return client;
    }

    internal static string Iso(DateTime utc) => utc.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);

    [Fact]
    public async Task A_call_without_the_key_with_a_wrong_key_with_an_empty_header_or_with_the_shared_internal_key_gets_401_and_no_record()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var record = await _host.RecordAsync(account, "user-revoked-all");
        var since = Iso(record.CreatedAtUtc);
        var sharedKey = _host.Factory.Services.GetRequiredService<IConfiguration>()["InternalEventAuth:ApiKey"];

        using var none = FeedClient(_host, null);
        using var wrong = FeedClient(_host, _host.FeedKey + "x");
        using var empty = FeedClient(_host, "");
        using var shared = FeedClient(_host, null);
        shared.DefaultRequestHeaders.TryAddWithoutValidation("X-Internal-Api-Key", string.IsNullOrEmpty(sharedKey) ? _host.FeedKey : sharedKey);

        foreach (var client in new[] { none, wrong, empty, shared })
        {
            using var response = await client.GetAsync($"{Url}?since={Uri.EscapeDataString(since)}");
            var body = await response.Content.ReadAsStringAsync();
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.DoesNotContain(record.Id.ToString(), body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("items", body, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task With_no_configured_key_every_call_gets_401(string? configured)
    {
        var settings = new Dictionary<string, string?>();
        if (configured is not null) settings[InternalTokenRevocationsController.FeedKeySetting] = configured;
        var mediator = new NeverMediator();
        foreach (var presented in new string?[] { null, "", "   ", "anything" })
        {
            var controller = new InternalTokenRevocationsController(mediator, new ConfigurationBuilder().AddInMemoryCollection(settings).Build())
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };
            if (presented is not null) controller.Request.Headers[InternalTokenRevocationsController.FeedKeyHeader] = presented;

            var result = await controller.Get(null, all: true, after: null, limit: null, CancellationToken.None);

            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        Assert.Equal(0, mediator.Calls);
    }

    [Fact]
    public async Task Each_record_carries_only_the_six_fields_and_the_envelope_only_next_after()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var sessionId = Guid.NewGuid();
        var record = await _host.RecordAsync(account, "user-revoked", sessionId);
        using var client = FeedClient(_host, _host.FeedKey);

        using var response = await client.GetAsync($"{Url}?since={Uri.EscapeDataString(Iso(record.CreatedAtUtc))}");

        var body = await SessionRevocationTestHost.JsonAsync(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["items", "nextAfter"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        var item = Assert.Single(body.GetProperty("items").EnumerateArray(), i => i.GetProperty("id").GetGuid() == record.Id);
        Assert.Equal(
            ["createdAtUtc", "id", "notBeforeUtc", "sessionId", "tenantId", "userId"],
            item.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(account.TenantId, item.GetProperty("tenantId").GetGuid());
        Assert.Equal(account.Id, item.GetProperty("userId").GetGuid());
        Assert.Equal(sessionId, item.GetProperty("sessionId").GetGuid());
        Assert.Equal(record.NotBeforeUtc, item.GetProperty("notBeforeUtc").GetDateTime().ToUniversalTime());
        Assert.DoesNotContain(account.Email, body.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("user-revoked", body.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Since_returns_every_record_created_at_or_after_it_and_none_before()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var earlier = await _host.RecordAsync(account, "admin-revoked");
        _host.Clock.Advance(TimeSpan.FromMilliseconds(20));
        var atSince = await _host.RecordAsync(account, "admin-revoked");
        _host.Clock.Advance(TimeSpan.FromMilliseconds(20));
        var later = await _host.RecordAsync(account, "admin-revoked");
        using var client = FeedClient(_host, _host.FeedKey);

        using var response = await client.GetAsync($"{Url}?since={Uri.EscapeDataString(Iso(atSince.CreatedAtUtc))}");

        var body = await SessionRevocationTestHost.JsonAsync(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var mine = body.GetProperty("items").EnumerateArray()
            .Where(i => i.GetProperty("userId").GetGuid() == account.Id).Select(i => i.GetProperty("id").GetGuid()).ToArray();
        Assert.Equal([atSince.Id, later.Id], mine);
        Assert.DoesNotContain(earlier.Id, mine);
    }

    private sealed class NeverMediator : IMediator
    {
        public int Calls { get; private set; }

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Calls++;
            throw new InvalidOperationException("the feed must not be read");
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
        {
            Calls++;
            throw new InvalidOperationException("the feed must not be read");
        }

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
        {
            Calls++;
            throw new InvalidOperationException("the feed must not be read");
        }

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task Publish(object notification, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default) where TNotification : INotification =>
            Task.CompletedTask;
    }
}
