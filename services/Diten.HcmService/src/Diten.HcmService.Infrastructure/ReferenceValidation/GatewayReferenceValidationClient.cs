using System.Net.Http.Json;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.ReferenceValidation;

/// <summary>
/// Validates the four draft references through the Gateway. An HTTP success status is not a valid
/// reference: the provider's envelope is read and the answer must be about the id that was asked for. A negative, missing
/// or malformed body inside HTTP 200 is a blocked result (fail closed). Reason codes are the ones the screen already knows.
/// </summary>
public sealed class GatewayReferenceValidationClient : IReferenceValidationClient
{
    private const string TenantHeaderName = "X-Tenant-Id";
    private const string AuthorizationHeaderName = "Authorization";

    private const string ReasonNotFound = "not_found_or_tenant_mismatch";
    private const string ReasonStale = "stale_or_deprecated";
    private const string ReasonRejected = "provider_rejected";
    private const string ReasonUnavailable = "dependency_unavailable";

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<GatewayReferenceValidationClient> _logger;

    public GatewayReferenceValidationClient(
        HttpClient httpClient,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor,
        ITenantContext tenantContext,
        ILogger<GatewayReferenceValidationClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _tenantContext = tenantContext;
        _logger = logger;

        var gatewayBaseUrl = configuration["Gateway:BaseUrl"] ?? "http://localhost:5000";
        _httpClient.BaseAddress = new Uri(gatewayBaseUrl);
    }

    public Task<ReferenceValidationItem> ValidatePersonAsync(string? personId, CancellationToken cancellationToken)
        => ValidateAsync("person", personId, "MOD-0288", HttpMethod.Post, id => "/api/v1/platform/persons/lookup-validation", cancellationToken);

    public Task<ReferenceValidationItem> ValidateOrganizationUnitAsync(string? organizationUnitId, CancellationToken cancellationToken)
        => ValidateAsync("organization_unit", organizationUnitId, "MOD-0288", HttpMethod.Get, id => $"/api/platform/organization-units/{id:D}", cancellationToken);

    public Task<ReferenceValidationItem> ValidatePositionAsync(string? positionId, CancellationToken cancellationToken)
        => ValidateAsync("position", positionId, "MOD-0288", HttpMethod.Get, id => $"/api/platform/positions/{id:D}", cancellationToken);

    public Task<ReferenceValidationItem> ValidateLegalEntityAsync(string? legalEntityId, CancellationToken cancellationToken)
        => ValidateAsync("legal_entity", legalEntityId, "MDM", HttpMethod.Get, id => $"/api/legal-entities/{id:D}/lookup-validation", cancellationToken);

    private async Task<ReferenceValidationItem> ValidateAsync(
        string referenceType,
        string? referenceId,
        string provider,
        HttpMethod method,
        Func<Guid, string> buildPath,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(referenceId))
        {
            return Missing(referenceType, provider);
        }

        // An id that is not a Guid names nothing any provider holds, and is never put into a request path.
        if (!Guid.TryParse(referenceId.Trim(), out var requestedId))
        {
            return Blocked(referenceType, referenceId, provider, ReasonNotFound);
        }

        try
        {
            using var request = new HttpRequestMessage(method, buildPath(requestedId));
            if (method == HttpMethod.Post)
            {
                request.Content = JsonContent.Create(new { personIds = new[] { requestedId } });
            }

            ForwardContextHeaders(request);
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            return await ToValidationItemAsync(referenceType, referenceId, requestedId, provider, response, cancellationToken);
        }
        catch (Exception exception) when (exception is HttpRequestException || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // Only the type name: the text of the error can hold an address.
            _logger.LogWarning(
                "Reference validation dependency unavailable for {ReferenceType}. ErrorType={ErrorType}",
                referenceType,
                exception.GetType().FullName);
            return Unavailable(referenceType, referenceId, provider);
        }
    }

    private void ForwardContextHeaders(HttpRequestMessage request)
    {
        // The tenant of the verified token, never the text the caller sent as a header.
        if (_tenantContext.TenantId is { } tenantId)
        {
            request.Headers.Add(TenantHeaderName, tenantId.ToString("D"));
        }

        if (_httpContextAccessor.HttpContext is not { } httpContext)
        {
            return;
        }

        if (httpContext.Request.Headers.TryGetValue(AuthorizationHeaderName, out var authorizationHeader))
        {
            request.Headers.TryAddWithoutValidation(AuthorizationHeaderName, authorizationHeader.ToArray());
        }
    }

    private async Task<ReferenceValidationItem> ToValidationItemAsync(
        string referenceType,
        string referenceId,
        Guid requestedId,
        string provider,
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            var reasonCode = response.StatusCode switch
            {
                System.Net.HttpStatusCode.NotFound => ReasonNotFound,
                System.Net.HttpStatusCode.Forbidden => "permission_denied",
                System.Net.HttpStatusCode.Unauthorized => "permission_denied",
                System.Net.HttpStatusCode.Gone => ReasonStale,
                // A gateway or provider that cannot answer (502, 503, 504) is unreachable, not a "no": same reason code as the
                // thrown-exception path below. 400, 500 and every other status stay a rejection.
                System.Net.HttpStatusCode.BadGateway
                    or System.Net.HttpStatusCode.ServiceUnavailable
                    or System.Net.HttpStatusCode.GatewayTimeout => ReasonUnavailable,
                _ => ReasonRejected
            };

            return Blocked(referenceType, referenceId, provider, reasonCode);
        }

        // HTTP 200 is not yet "valid": the envelope must say so, and about the id that was asked for.
        JsonDocument? document = null;
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var verdict = Judge(referenceType, requestedId, document.RootElement, out var metadata);
            return verdict is null
                ? new ReferenceValidationItem(referenceType, referenceId, "valid", true, provider, null, metadata)
                : Blocked(referenceType, referenceId, provider, verdict);
        }
        catch (JsonException)
        {
            return Blocked(referenceType, referenceId, provider, ReasonRejected);
        }
        finally
        {
            document?.Dispose();
        }
    }

    /// <summary>Null means referenceable; otherwise the reason code of the refusal.</summary>
    private static string? Judge(string referenceType, Guid requestedId, JsonElement root, out IReadOnlyDictionary<string, string> metadata)
    {
        metadata = new Dictionary<string, string>();

        if (root.ValueKind != JsonValueKind.Object
            || !TryGetProperty(root, "isSuccessful", out var successful)
            || successful.ValueKind != JsonValueKind.True
            || !TryGetProperty(root, "data", out var data)
            || data.ValueKind != JsonValueKind.Object)
        {
            return ReasonRejected;
        }

        return referenceType switch
        {
            "person" => JudgePerson(requestedId, data, out metadata),
            "legal_entity" => JudgeLegalEntity(requestedId, data, out metadata),
            "organization_unit" => JudgeDirectoryEntry(requestedId, data, "id", ["Active"], out metadata),
            "position" => JudgeDirectoryEntry(requestedId, data, "id", ["Active"], out metadata),
            _ => ReasonRejected
        };
    }

    private static string? JudgePerson(Guid requestedId, JsonElement data, out IReadOnlyDictionary<string, string> metadata)
    {
        metadata = new Dictionary<string, string>();

        if (!TryGetProperty(data, "results", out var results) || results.ValueKind != JsonValueKind.Array)
        {
            return ReasonRejected;
        }

        foreach (var result in results.EnumerateArray())
        {
            if (result.ValueKind != JsonValueKind.Object || !IdEquals(result, "personId", requestedId))
            {
                continue;
            }

            if (!IsTrue(result, "referenceable"))
            {
                return ReasonNotFound;
            }

            metadata = SafeMetadata(result, "displayName", "status");
            return null;
        }

        // The provider answered, but not about this person.
        return ReasonNotFound;
    }

    private static string? JudgeLegalEntity(Guid requestedId, JsonElement data, out IReadOnlyDictionary<string, string> metadata)
    {
        metadata = new Dictionary<string, string>();

        if (!IdEquals(data, "legalEntityId", requestedId))
        {
            return ReasonNotFound;
        }

        if (!IsTrue(data, "referenceable"))
        {
            return ReasonNotFound;
        }

        metadata = SafeMetadata(data, "displayName", "code");
        return null;
    }

    /// <summary>
    /// Organization unit and position answers carry no <c>referenceable</c> field, so
    /// the rule is: the id matches, not archived, status Active, and an <c>effectiveTo</c> that has not passed. A future
    /// <c>effectiveFrom</c> is not refused here.
    /// </summary>
    private static string? JudgeDirectoryEntry(
        Guid requestedId,
        JsonElement data,
        string idProperty,
        string[] referenceableStatuses,
        out IReadOnlyDictionary<string, string> metadata)
    {
        metadata = new Dictionary<string, string>();

        if (!IdEquals(data, idProperty, requestedId))
        {
            return ReasonNotFound;
        }

        // Explicit false only; absent or any other type is a malformed answer.
        if (!TryGetProperty(data, "isArchived", out var archived)
            || archived.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            return ReasonRejected;
        }

        if (archived.ValueKind == JsonValueKind.True)
        {
            return ReasonStale;
        }

        if (!TryGetProperty(data, "status", out var status) || status.ValueKind != JsonValueKind.String)
        {
            return ReasonRejected;
        }

        if (!referenceableStatuses.Contains(status.GetString(), StringComparer.OrdinalIgnoreCase))
        {
            return ReasonStale;
        }

        if (TryGetProperty(data, "effectiveTo", out var effectiveTo) && effectiveTo.ValueKind != JsonValueKind.Null)
        {
            if (effectiveTo.ValueKind != JsonValueKind.String || !effectiveTo.TryGetDateTimeOffset(out var until))
            {
                return ReasonRejected;
            }

            if (until < DateTimeOffset.UtcNow)
            {
                return ReasonStale;
            }
        }

        metadata = SafeMetadata(data, "name", "code", "status");
        return null;
    }

    private static IReadOnlyDictionary<string, string> SafeMetadata(JsonElement source, params string[] keys)
    {
        var metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var key in keys)
        {
            if (TryGetProperty(source, key, out var value)
                && value.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(value.GetString()))
            {
                metadata[key] = value.GetString()!;
            }
        }

        return metadata;
    }

    private static bool IdEquals(JsonElement source, string property, Guid expected)
        => TryGetProperty(source, property, out var value)
           && value.ValueKind == JsonValueKind.String
           && Guid.TryParse(value.GetString(), out var actual)
           && actual == expected;

    private static bool IsTrue(JsonElement source, string property)
        => TryGetProperty(source, property, out var value) && value.ValueKind == JsonValueKind.True;

    private static bool TryGetProperty(JsonElement source, string name, out JsonElement value)
    {
        if (source.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in source.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }

        value = default;
        return false;
    }

    private static ReferenceValidationItem Missing(string referenceType, string provider)
        => new(referenceType, string.Empty, "missing", false, provider, "missing_reference", new Dictionary<string, string>());

    private static ReferenceValidationItem Blocked(string referenceType, string referenceId, string provider, string reasonCode)
        => new(referenceType, referenceId, "blocked", false, provider, reasonCode, new Dictionary<string, string>());

    private static ReferenceValidationItem Unavailable(string referenceType, string referenceId, string provider)
        => Blocked(referenceType, referenceId, provider, ReasonUnavailable);
}
