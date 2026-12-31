using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Diten.Platform.McpServer;

/// <summary>
/// What Platform answered. <see cref="StatusCode"/> 0 = no answer at all (not reachable, ten seconds passed).
/// <see cref="Data"/> is filled only by a readable 200.
/// </summary>
public sealed record PlatformReply<T>(int StatusCode, T? Data, string? ReasonCode, string? Field, string? Rule)
    where T : class
{
    /// <summary>How long Platform asks to wait (429).</summary>
    public TimeSpan? RetryAfter { get; init; }
}

/// <summary>
/// The only class that calls Platform. It sends the caller's Authorization header and the request number, nothing else:
/// never <c>X-Tenant-Id</c>. Both are written onto each message, never onto the shared client. No retry, no redirect.
/// </summary>
public sealed class PlatformAgentWorkClient(
    HttpClient http, McpCallerToken callerToken, McpRequestNumber requestNumber, ILogger<PlatformAgentWorkClient> logger)
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private const string Root = "api/v1/agent-work-items";

    /// <summary>
    /// The two processes are updated together: a field this process does not know, or does not find, is an error and not a
    /// silently incomplete answer.
    /// </summary>
    private static readonly JsonSerializerOptions StrictJson = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = false,
        NumberHandling = JsonNumberHandling.Strict,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true
    };

    public Task<PlatformReply<AccessAnswer>> AskAccessAsync(CancellationToken ct)
        => GetAsync<AccessAnswer>($"{Root}/access", ct);

    public Task<PlatformReply<ReferenceAnswer>> GetReferenceAsync(CancellationToken ct)
        => GetAsync<ReferenceAnswer>($"{Root}/reference", ct);

    public Task<PlatformReply<WorkItemPageAnswer>> SearchAsync(
        int? pageSize, string? cursor, IReadOnlyList<string>? states, string? changedSince, CancellationToken ct)
    {
        var query = QueryString.Empty;
        if (pageSize is { } size)
        {
            query = query.Add("page_size", size.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        if (cursor is not null)
        {
            query = query.Add("cursor", cursor);
        }

        if (states is not null)
        {
            // An empty list goes out as an empty value: whether that is allowed is Platform's rule.
            query = query.Add("states", string.Join(',', states));
        }

        if (changedSince is not null)
        {
            query = query.Add("changed_since", changedSince);
        }

        return GetAsync<WorkItemPageAnswer>(Root + query, ct);
    }

    public Task<PlatformReply<WorkItemDetailAnswer>> GetWorkItemAsync(Guid id, CancellationToken ct)
        => GetAsync<WorkItemDetailAnswer>($"{Root}/{id:D}", ct);

    private async Task<PlatformReply<T>> GetAsync<T>(string path, CancellationToken ct)
        where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation("Authorization", callerToken.Authorization);
        request.Headers.TryAddWithoutValidation(McpRequestGate.RequestNumberHeader, requestNumber.Value);

        int status;
        byte[] body;
        TimeSpan? retryAfter;
        try
        {
            using var response = await http.SendAsync(request, ct);
            status = (int)response.StatusCode;
            retryAfter = response.Headers.RetryAfter?.Delta;
            body = await response.Content.ReadAsByteArrayAsync(ct);
        }
        catch (Exception failure) when (failure is HttpRequestException or OperationCanceledException && !ct.IsCancellationRequested)
        {
            // The message names the internal address, so only the kind of failure is written.
            logger.LogWarning(
                "Platform did not answer request {RequestNumber}: {Failure}", requestNumber.Value, failure.GetType().Name);
            return new PlatformReply<T>(0, null, null, null, null);
        }

        return status == (int)HttpStatusCode.OK ? ReadData<T>(status, body) : ReadRefusal<T>(status, body) with { RetryAfter = retryAfter };
    }

    private PlatformReply<T> ReadData<T>(int status, byte[] body)
        where T : class
    {
        try
        {
            var envelope = JsonSerializer.Deserialize<PlatformEnvelope<T>>(body, StrictJson);
            return new PlatformReply<T>(status, envelope?.Data, null, null, null);
        }
        catch (JsonException unreadable)
        {
            // The message of a JsonException names the field and its place, never a value of ours (AC-65).
            logger.LogError(
                "Platform's answer to request {RequestNumber} could not be read: {Reason}", requestNumber.Value, unreadable.Message);
            return new PlatformReply<T>(status, null, null, null, null);
        }
    }

    private static PlatformReply<T> ReadRefusal<T>(int status, byte[] body)
        where T : class
    {
        try
        {
            var envelope = JsonSerializer.Deserialize<PlatformEnvelope<RefusalDetail>>(body, StrictJson);
            return new PlatformReply<T>(status, null, envelope?.ReasonCode, envelope?.Data?.Field, envelope?.Data?.Rule);
        }
        catch (JsonException)
        {
            // Not Platform's envelope (e.g. the tenant middleware's problem+json): an answer without a reason code.
            return new PlatformReply<T>(status, null, null, null, null);
        }
    }

    private sealed record PlatformEnvelope<T>
        where T : class
    {
        public required T? Data { get; init; }
        public required int StatusCode { get; init; }
        public required bool IsSuccessful { get; init; }
        public required IReadOnlyList<string> Errors { get; init; }

        [JsonPropertyName("reason_code")]
        public required string? ReasonCode { get; init; }

        [JsonPropertyName("correlation_id")]
        public required string? CorrelationId { get; init; }
    }

    /// <summary>Empty for a refusal that is not about an input (permission, gate): the mapper checks it where it matters.</summary>
    private sealed record RefusalDetail
    {
        [JsonPropertyName("field")]
        public string? Field { get; init; }

        [JsonPropertyName("rule")]
        public string? Rule { get; init; }
    }
}

public static class PlatformAgentWorkClientRegistration
{
    public static IServiceCollection AddPlatformAgentWorkClient(this IServiceCollection services, Uri platformBaseUrl)
    {
        services
            .AddHttpClient<PlatformAgentWorkClient>(http =>
            {
                http.BaseAddress = platformBaseUrl;
                http.Timeout = PlatformAgentWorkClient.Timeout;
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                // The token goes to PlatformBaseUrl and nowhere else.
                AllowAutoRedirect = false,
                UseProxy = false,
                UseCookies = false
            })
            // The factory's own log lines carry the address and, at Trace, the headers.
            .RemoveAllLoggers();
        return services;
    }
}
