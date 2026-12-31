using System.Net;
using System.Text.Json;
using Diten.CrmService.Application.Features.Knowledge.Content;
using Diten.CrmService.Infrastructure.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.CrmService.Infrastructure.Knowledge;

/// <summary>
/// MOD-0162-FU06 — <see cref="IControlledDocumentFileReader"/> over the Platform's internal version endpoints, called
/// directly (they are not on the Gateway) with the shared internal key. The caller's token is never sent: the Platform
/// refuses these endpoints to a user, and CRM has already decided. Facts: 5 s in all with one retry on 502 / 503 / 504.
/// Content: 10 s for the headers only; the body has no time limit and is not buffered. A redirect is never followed
/// (DependencyInjection): the key would go with it.
/// </summary>
public sealed class PlatformControlledDocumentFileReader : IControlledDocumentFileReader
{
    private const string InternalApiKeyHeader = "X-Internal-Api-Key";

    /// <summary>The code the Platform's endpoint puts in the body of its own "not found". A 404 without it is somebody
    /// else's: an older Platform that has no such route.</summary>
    private const string PlatformNotFoundCode = "NOT_FOUND_NON_LEAKAGE";
    private static readonly TimeSpan VersionTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan ContentHeadersTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(75);

    private readonly HttpClient _http;
    private readonly string _key;
    private readonly ILogger<PlatformControlledDocumentFileReader> _logger;

    public PlatformControlledDocumentFileReader(HttpClient http, IConfiguration configuration,
        IOptions<AuthServiceOptions> auth, ILogger<PlatformControlledDocumentFileReader> logger)
    {
        _http = http;
        _key = auth.Value.InternalApiKey ?? string.Empty;
        _logger = logger;
        _http.BaseAddress = new Uri((configuration["PlatformService:BaseUrl"] ?? "http://localhost:5057").TrimEnd('/') + "/");
        _http.Timeout = Timeout.InfiniteTimeSpan; // each call sets its own limit; a large body must not be cut
    }

    public async Task<(ControlledDocumentFileOutcome Outcome, ControlledDocumentFileVersion? Version)> GetVersionAsync(
        Guid tenantId, Guid documentId, Guid versionId, CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(VersionTimeout);
        try
        {
            var response = await SendAsync(Path(tenantId, documentId, versionId, content: false), null, limit.Token);
            if (response?.StatusCode is HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout)
            {
                response.Dispose();
                await Task.Delay(RetryDelay, limit.Token);
                response = await SendAsync(Path(tenantId, documentId, versionId, content: false), null, limit.Token);
            }

            using (response)
            {
                if (response is not { StatusCode: HttpStatusCode.OK })
                {
                    return (await RefusedAsync(response, limit.Token), null);
                }

                using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(limit.Token));
                var data = body.RootElement.GetProperty("data");
                return (ControlledDocumentFileOutcome.Ok, new ControlledDocumentFileVersion(
                    data.GetProperty("documentId").GetGuid(),
                    data.GetProperty("versionId").GetGuid(),
                    data.GetProperty("versionStatus").GetString() ?? string.Empty,
                    data.GetProperty("documentStatus").GetString() ?? string.Empty,
                    data.GetProperty("checksum").GetString() ?? string.Empty));
            }
        }
        catch (Exception ex) when (IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning("knowledge.file.platform_unreachable {Type}", ex.GetType().Name);
            return (ControlledDocumentFileOutcome.Unavailable, null);
        }
    }

    public async Task<ControlledDocumentFileContent> OpenContentAsync(
        Guid tenantId, Guid documentId, Guid versionId, string? range, CancellationToken cancellationToken)
    {
        // Disposed here unless the body is handed over: an open body still observes it, and only the caller's own
        // cancellation may stop that one.
        var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        HttpResponseMessage? response = null;
        var handedOver = false;
        try
        {
            limit.CancelAfter(ContentHeadersTimeout);
            response = await SendAsync(Path(tenantId, documentId, versionId, content: true), range, limit.Token);
            if (response is not { StatusCode: HttpStatusCode.OK or HttpStatusCode.PartialContent })
            {
                return new ControlledDocumentFileContent(response is { StatusCode: HttpStatusCode.RequestedRangeNotSatisfiable }
                    ? ControlledDocumentFileOutcome.RangeNotSatisfiable
                    : await RefusedAsync(response, limit.Token));
            }

            limit.CancelAfter(Timeout.InfiniteTimeSpan);
            var headers = response.Content.Headers;
            var content = new ControlledDocumentFileContent(
                ControlledDocumentFileOutcome.Ok,
                await response.Content.ReadAsStreamAsync(cancellationToken),
                headers.ContentLength,
                response.StatusCode == HttpStatusCode.PartialContent ? headers.ContentRange?.ToString() : null,
                response);
            handedOver = true;
            return content;
        }
        catch (Exception ex) when (IsFailure(ex, cancellationToken))
        {
            _logger.LogWarning("knowledge.file.platform_unreachable {Type}", ex.GetType().Name);
            return new ControlledDocumentFileContent(ControlledDocumentFileOutcome.Unavailable);
        }
        finally
        {
            if (!handedOver)
            {
                response?.Dispose();
                limit.Dispose();
            }
        }
    }

    /// <summary>The Platform's answer, headers only; null when no internal key is configured.</summary>
    private async Task<HttpResponseMessage?> SendAsync(string path, string? range, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_key))
        {
            _logger.LogWarning("knowledge.file.no_internal_key");
            return null;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.TryAddWithoutValidation(InternalApiKeyHeader, _key);
        if (range is not null)
        {
            request.Headers.TryAddWithoutValidation("Range", range);
        }

        return await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }

    /// <summary>Not found only when the Platform says so itself; every other refusal is "cannot reach".</summary>
    private async Task<ControlledDocumentFileOutcome> RefusedAsync(
        HttpResponseMessage? response, CancellationToken cancellationToken)
    {
        if (response is { StatusCode: HttpStatusCode.NotFound } && await IsPlatformNotFoundAsync(response, cancellationToken))
        {
            return ControlledDocumentFileOutcome.NotFound;
        }

        if (response is not null)
        {
            _logger.LogWarning("knowledge.file.platform_refused Status={Status}", (int)response.StatusCode);
        }

        return ControlledDocumentFileOutcome.Unavailable;
    }

    private static async Task<bool> IsPlatformNotFoundAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            return body.RootElement.ValueKind == JsonValueKind.Object
                   && body.RootElement.TryGetProperty("reason_code", out var code)
                   && code.ValueKind == JsonValueKind.String
                   && code.ValueEquals(PlatformNotFoundCode);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>Unreachable, too slow or unreadable — but the caller's own cancellation is not a Platform failure.</summary>
    private static bool IsFailure(Exception ex, CancellationToken caller)
        => !caller.IsCancellationRequested
           && ex is HttpRequestException or OperationCanceledException or IOException or JsonException
               or KeyNotFoundException or InvalidOperationException or FormatException;

    private static string Path(Guid tenantId, Guid documentId, Guid versionId, bool content)
        => $"api/internal/document-management/controlled-documents/{documentId:D}/versions/{versionId:D}"
           + (content ? "/content" : string.Empty) + $"?tenantId={tenantId:D}&sourceModule=CRM";
}
