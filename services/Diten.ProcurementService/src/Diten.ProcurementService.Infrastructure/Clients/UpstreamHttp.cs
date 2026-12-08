using System.Net;
using System.Text.Json;
using Diten.ProcurementService.Application.Common;
using Microsoft.AspNetCore.Http;

namespace Diten.ProcurementService.Infrastructure.Clients;

/// <summary>
/// MOD-0142-FU01 §8.1 — what the three Gateway clients (INVENTORY, TRACE, LOCATION) share: the request headers and the
/// reading of an answer. Headers on EVERY call: <c>Authorization</c> = the incoming request's token as it came,
/// <c>X-Legal-Entity-Id</c> = the GRN's legal entity, <c>X-Correlation-Id</c> = one UUID for the whole request;
/// <c>Idempotency-Key</c> on the writes. <c>X-Tenant-Id</c> is NOT sent (the precedent's review F-8: the tenant is in the token).
/// </summary>
internal static class UpstreamHttp
{
    public static HttpRequestMessage Request(HttpMethod method, Uri root, string relative, IUpstreamCallContext context, string? idempotencyKey = null)
    {
        var message = new HttpRequestMessage(method, new Uri(root, relative));
        if (!string.IsNullOrWhiteSpace(context.Authorization))
        {
            message.Headers.TryAddWithoutValidation("Authorization", context.Authorization);
        }

        message.Headers.Add("X-Legal-Entity-Id", context.LegalEntityId.ToString("D"));
        message.Headers.Add("X-Correlation-Id", context.CorrelationId.ToString("D"));
        if (idempotencyKey is not null)
        {
            message.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
        }

        return message;
    }

    /// <summary><c>Inventory:ReferenceBaseUrl</c> — validated at start-up (AC-30); a bad value here is a programming error.</summary>
    public static Uri Root(string? referenceBaseUrl)
        => Uri.TryCreate(referenceBaseUrl, UriKind.Absolute, out var root) && root.Scheme is "http" or "https"
            ? root
            : throw new InvalidOperationException("Configuration error: 'Inventory:ReferenceBaseUrl' must be an absolute http/https URL.");

    /// <summary>The error envelope <c>{ error: { code, details: { recordNumber } } }</c>; nulls when it is not one.</summary>
    public static (string? Code, string? RecordNumber) Error(string text)
    {
        try
        {
            using var body = JsonDocument.Parse(text);
            if (body.RootElement.ValueKind == JsonValueKind.Object
                && body.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
            {
                var code = error.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString() : null;
                string? record = null;
                if (error.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object
                    && details.TryGetProperty("recordNumber", out var r) && r.ValueKind == JsonValueKind.String)
                {
                    record = r.GetString();
                }

                return (string.IsNullOrWhiteSpace(code) ? null : code, record);
            }
        }
        catch (JsonException)
        {
        }

        return (null, null);
    }

    /// <summary>
    /// §13 — the class of a non-2xx answer of a WRITE: 422 / 400 / 403 definite rejection; 401 nothing processed; 503 WITH the
    /// upstream's envelope nothing processed; everything else (409, 500, 502, 504, a 503 without the envelope, a 3xx) may
    /// have been processed — uncertain.
    /// </summary>
    public static UpstreamOutcomeKind Classify(HttpStatusCode status, string? code) => status switch
    {
        HttpStatusCode.UnprocessableEntity or HttpStatusCode.BadRequest or HttpStatusCode.Forbidden => UpstreamOutcomeKind.Rejected,
        HttpStatusCode.Unauthorized => UpstreamOutcomeKind.Unauthorized,
        HttpStatusCode.ServiceUnavailable when code is not null => UpstreamOutcomeKind.Unavailable,
        _ => UpstreamOutcomeKind.Uncertain
    };
}

/// <summary>
/// The scoped <see cref="IUpstreamCallContext"/> of an HTTP request: token and language from the request, the legal entity
/// from the resolved tenant context, and ONE correlation id (the caller's <c>X-Correlation-Id</c> when it is a UUID,
/// otherwise generated once for this request).
/// </summary>
public sealed class HttpUpstreamCallContext(IHttpContextAccessor http, ITenantContext tenant) : IUpstreamCallContext
{
    private Guid? _correlationId;

    public string? Authorization => http.HttpContext?.Request.Headers.Authorization.ToString() is { Length: > 0 } value ? value : null;

    public Guid LegalEntityId => tenant.LegalEntityId;

    public Guid CorrelationId => _correlationId ??=
        Guid.TryParse(http.HttpContext?.Request.Headers["X-Correlation-Id"].ToString(), out var id) && id != Guid.Empty ? id : Guid.NewGuid();

    public string? Language => http.HttpContext?.Request.Headers.AcceptLanguage.ToString() is { Length: > 0 } value ? value : null;
}
