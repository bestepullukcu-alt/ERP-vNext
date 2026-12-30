using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Platform;

/// <summary>A token of the service for one tenant, or why there is none.</summary>
/// <param name="Temporary">True when asking again may help.</param>
public sealed record ServiceTokenResult(string? Token, bool Temporary);

public interface IPersonDirectoryTokenProvider
{
    Task<ServiceTokenResult> GetAsync(Guid tenantId, CancellationToken cancellationToken);

    /// <summary>Drops the kept token of a tenant, when the directory refused it.</summary>
    void Forget(Guid tenantId);
}

/// <summary>
/// Asks AuthService for a service token of one tenant and keeps it until shortly before it ends. The token is checked before
/// it is used; neither it nor the secret is ever logged.
/// </summary>
public sealed class PersonDirectoryTokenProvider(
    IHttpClientFactory clients,
    PersonDirectoryOptions options,
    TimeProvider clock,
    ILogger<PersonDirectoryTokenProvider> logger) : IPersonDirectoryTokenProvider
{
    public const string HttpClientName = "PersonDirectoryToken";
    public const string ClientIdHeader = "X-Service-Client-Id";
    public const string ClientSecretHeader = "X-Service-Client-Secret";
    private const string IssuePath = "/api/internal/v1/auth/service-tokens/issue";
    private const int MaximumResponseBytes = 16 * 1024;
    private static readonly TimeSpan Budget = TimeSpan.FromSeconds(2);

    private readonly ConcurrentDictionary<Guid, (string Token, DateTimeOffset ExpiresAt)> _cache = new();
    private readonly SemaphoreSlim _gate = new(1, 1);

    public void Forget(Guid tenantId) => _cache.TryRemove(tenantId, out _);

    public async Task<ServiceTokenResult> GetAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!options.CanAskForToken || tenantId == Guid.Empty)
        {
            logger.LogWarning("No service token is asked for: the settings of the person directory are not complete.");
            return new(null, Temporary: false);
        }

        if (Kept(tenantId) is { } kept)
        {
            return new(kept, false);
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (Kept(tenantId) is { } again)
            {
                return new(again, false);
            }

            return await AcquireAsync(tenantId, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    private string? Kept(Guid tenantId)
        => _cache.TryGetValue(tenantId, out var entry) && entry.ExpiresAt > clock.GetUtcNow().AddSeconds(options.RefreshSkewSeconds)
            ? entry.Token
            : null;

    private async Task<ServiceTokenResult> AcquireAsync(Guid tenantId, CancellationToken callerToken)
    {
        using var budget = CancellationTokenSource.CreateLinkedTokenSource(callerToken);
        budget.CancelAfter(Budget);
        try
        {
            var (status, result) = await IssueAsync(tenantId, options.ActiveClientSecret!, budget.Token);
            if (status == HttpStatusCode.Unauthorized && options.PreviousClientSecret is { } previous
                && options.PreviousClientSecretValidUntilUtc is { } until && clock.GetUtcNow() < until)
            {
                (status, result) = await IssueAsync(tenantId, previous, budget.Token);
            }

            if (result is { } token)
            {
                _cache[tenantId] = token;
                return new(token.Token, false);
            }

            var temporary = status is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests || (int)status >= 500;
            logger.LogWarning("A service token was refused. StatusCode={StatusCode}", (int)status);
            return new(null, temporary);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException
                                          || (exception is OperationCanceledException && !callerToken.IsCancellationRequested))
        {
            logger.LogWarning("A service token is unavailable. ErrorType={ErrorType}", exception.GetType().FullName);
            return new(null, true);
        }
    }

    /// <summary>A status other than 200 gives no token; a 200 that does not hold exactly a usable token gives none either.</summary>
    private async Task<(HttpStatusCode Status, (string Token, DateTimeOffset ExpiresAt)? Token)> IssueAsync(
        Guid tenantId,
        string secret,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(options.AuthBaseUrl!), IssuePath));
        request.Headers.TryAddWithoutValidation(ClientIdHeader, options.ClientId);
        request.Headers.TryAddWithoutValidation(ClientSecretHeader, secret);
        request.Content = JsonContent.Create(new { tenantId, audience = options.Audience });
        using var response = await clients.CreateClient(HttpClientName)
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            return (response.StatusCode, null);
        }

        var bytes = await ReadBoundedAsync(response.Content, cancellationToken);
        var token = bytes is null || !string.Equals(response.Content.Headers.ContentType?.MediaType, "application/json", StringComparison.OrdinalIgnoreCase)
            ? null
            : Read(bytes, tenantId);
        if (token is null)
        {
            logger.LogWarning("The service token answer cannot be used.");
        }

        return (response.StatusCode, token);
    }

    private (string Token, DateTimeOffset ExpiresAt)? Read(byte[] utf8, Guid tenantId)
    {
        try
        {
            using var document = JsonDocument.Parse(utf8);
            var root = document.RootElement;
            if (!Holds(root, "data", "statusCode", "isSuccessful", "errors", "errorCodes")
                || !root.GetProperty("isSuccessful").GetBoolean() || root.GetProperty("statusCode").GetInt32() != 200)
            {
                return null;
            }

            var data = root.GetProperty("data");
            if (!Holds(data, "accessToken", "tokenType", "expiresIn", "expiresAtUtc")
                || data.GetProperty("tokenType").GetString() != "Bearer" || data.GetProperty("expiresIn").GetInt32() != 300)
            {
                return null;
            }

            var token = data.GetProperty("accessToken").GetString();
            var expiresAt = data.GetProperty("expiresAtUtc").GetDateTimeOffset();
            if (string.IsNullOrWhiteSpace(token) || expiresAt <= clock.GetUtcNow().AddSeconds(options.RefreshSkewSeconds)
                || !ClaimsMatch(token, tenantId))
            {
                return null;
            }

            return (token, expiresAt);
        }
        catch (Exception exception) when (exception is JsonException or FormatException or InvalidOperationException or KeyNotFoundException)
        {
            return null;
        }
    }

    /// <summary>The token is the Auth service's to verify; here only what it says about itself is checked.</summary>
    private bool ClaimsMatch(string token, Guid tenantId)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return false;
        }

        using var header = JsonDocument.Parse(Decode(parts[0]));
        using var payload = JsonDocument.Parse(Decode(parts[1]));
        var claims = payload.RootElement;
        return header.RootElement.GetProperty("alg").GetString() == "RS256"
               && claims.GetProperty("service_name").GetString() == options.ServiceName
               && claims.GetProperty("tenant_id").GetString() == tenantId.ToString("D")
               && claims.GetProperty("iss").GetString() == options.ExpectedIssuer
               && claims.GetProperty("aud").GetString() == options.Audience
               && claims.GetProperty("exp").GetInt64() > clock.GetUtcNow().ToUnixTimeSeconds();
    }

    private static bool Holds(JsonElement value, params string[] names)
        => value.ValueKind == JsonValueKind.Object
           && value.EnumerateObject().Select(property => property.Name).Order(StringComparer.Ordinal).SequenceEqual(names.Order(StringComparer.Ordinal));

    private static byte[] Decode(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(padded.PadRight(padded.Length + ((4 - (padded.Length % 4)) % 4), '='));
    }

    private static async Task<byte[]?> ReadBoundedAsync(HttpContent content, CancellationToken cancellationToken)
    {
        await using var stream = await content.ReadAsStreamAsync(cancellationToken);
        using var output = new MemoryStream();
        var buffer = new byte[2048];
        int read;
        while ((read = await stream.ReadAsync(buffer, cancellationToken)) > 0)
        {
            if (output.Length + read > MaximumResponseBytes)
            {
                return null;
            }

            output.Write(buffer, 0, read);
        }

        return output.ToArray();
    }
}
