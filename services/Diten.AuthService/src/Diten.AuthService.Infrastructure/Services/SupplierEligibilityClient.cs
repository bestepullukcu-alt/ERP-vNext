using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.AuthService.Infrastructure.Services;

/// <summary>
/// MOD-0360-FU01 — where the supplier eligibility read goes. The address is the GATEWAY's and comes from configuration
/// only (<c>SupplierEligibility:GatewayBaseUrl</c>): there is no default, no port in code. Unset = the read is
/// unavailable (the binding commands answer 503 and write nothing).
/// </summary>
public sealed class SupplierEligibilityOptions
{
    public const string SectionName = "SupplierEligibility";

    public string GatewayBaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 5;
}

/// <summary>
/// MOD-0360-FU01 (D6) — <see cref="ISupplierEligibilityClient"/> over MOD-0140's
/// <c>GET /api/suppliers/{supplierId}/eligibility</c>, through the Gateway, with the bearer token of the administrator
/// making the current request and <c>X-Legal-Entity-Id</c> = the binding's legal entity.
///
/// <para>TWO SHAPES ARE READ (owner decision 2026-11-17 "zarf ↔ sözleşme",
/// <c>docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md</c>; simplified when MOD-0140's
/// §20 decision lands):</para>
/// <list type="bullet">
/// <item>the CONTRACT's (<c>docs/analysis/contracts/supplier.openapi.yaml</c> 1.3.0 / 1.4.0 — the eligibility surface is
/// the same): a 200 body is <c>SupplierEligibility</c>; an error body is <c>Error</c> —
/// <c>{ error: { code, message, correlationId }, contractVersion }</c> — and the code is <c>error.code</c>;</item>
/// <item>MOD-0140's response ENVELOPE as Procurement serves it today (<c>Response&lt;T&gt;</c>:
/// <c>{ data, statusCode, isSuccessful, errors[] }</c>): a 200 is read from <c>data</c> only when
/// <c>isSuccessful</c> is true, and an error code is <c>errors[0]</c> (a string, or an object's <c>code</c>).</item>
/// </list>
/// <para>Either way the 200 must be a COMPLETE <c>SupplierEligibility</c> (all required members present).</para>
///
/// <para>CLOSED ON EVERYTHING ELSE. Found: 200 + complete body + a canonical <c>SUP-</c> id + relationshipExists.
/// UnknownSupplier: 404 with code UNKNOWN_SUPPLIER / UNKNOWN_LEGAL_ENTITY. Forbidden: 403. Unavailable:
/// 503, any 5xx, a timeout, a connection failure, 401, a 404 whose code cannot be read, a 200 that is incomplete, not
/// canonical, or says the relationship does not exist, a redirect, no address configured, no bearer to forward.</para>
///
/// <para>The bearer token is never logged: the client's own messages carry no header value, and the typed client's
/// request logging redacts <c>Authorization</c> (<see cref="Register"/>).</para>
/// </summary>
public sealed class SupplierEligibilityClient : ISupplierEligibilityClient
{
    public const string LegalEntityHeader = "X-Legal-Entity-Id";
    public const string CorrelationIdHeader = "X-Correlation-Id";
    public const string UnknownSupplierCode = "UNKNOWN_SUPPLIER";
    public const string UnknownLegalEntityCode = "UNKNOWN_LEGAL_ENTITY";
    public const string CanonicalCodePrefix = "SUP-";
    public const string UnavailableLogEvent = "supplier_eligibility_unavailable";

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly SupplierEligibilityOptions _options;
    private readonly ILogger<SupplierEligibilityClient> _logger;

    public SupplierEligibilityClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IOptions<SupplierEligibilityOptions> options,
        ILogger<SupplierEligibilityClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// The ONE registration of this client: the address and timeout from configuration, no redirect followed (the
    /// request carries the administrator's bearer), and the <c>Authorization</c> header redacted in the HTTP client's
    /// own request logging.
    /// </summary>
    public static IHttpClientBuilder Register(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SupplierEligibilityOptions>(configuration.GetSection(SupplierEligibilityOptions.SectionName));
        return services.AddHttpClient<ISupplierEligibilityClient, SupplierEligibilityClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<SupplierEligibilityOptions>>().Value;
                if (Uri.TryCreate(options.GatewayBaseUrl, UriKind.Absolute, out var gateway))
                {
                    client.BaseAddress = gateway;
                }

                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(options.TimeoutSeconds, 1, 30));
            })
            .WithoutRedirects()
            .RedactLoggedHeaders(["Authorization", LegalEntityHeader]);
    }

    public async Task<SupplierEligibilityReading> GetAsync(Guid legalEntityId, string supplierCode, CancellationToken ct)
    {
        if (_httpClient.BaseAddress is null)
        {
            return Unavailable("the Gateway address is not configured");
        }

        var bearer = ReadBearer();
        if (bearer is null)
        {
            return Unavailable("the request carries no bearer token to forward");
        }

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get, $"/api/suppliers/{Uri.EscapeDataString(supplierCode.Trim())}/eligibility");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
            request.Headers.TryAddWithoutValidation(LegalEntityHeader, legalEntityId.ToString("D"));
            request.Headers.TryAddWithoutValidation(CorrelationIdHeader, ResolveCorrelationId());
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            using var response = await _httpClient.SendAsync(request, ct);
            var body = await response.Content.ReadAsStringAsync(ct);

            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    return ReadEligibility(body) is { } facts
                        ? SupplierEligibilityReading.Found(facts)
                        : Unavailable("200 without a complete, canonical SupplierEligibility body");

                case HttpStatusCode.NotFound:
                    return ReadErrorCode(body) is UnknownSupplierCode or UnknownLegalEntityCode
                        ? SupplierEligibilityReading.UnknownSupplier
                        : Unavailable("404 without a contract error code");

                case HttpStatusCode.Forbidden:
                    return SupplierEligibilityReading.Forbidden;

                default:
                    return Unavailable($"answered {(int)response.StatusCode}");
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            // Unreachable, timed out (HttpClient.Timeout is a TaskCanceledException the caller did not ask for), reset:
            // never "eligible". Only the caller's own cancellation passes through.
            return Unavailable(exception.GetType().Name);
        }
    }

    /// <summary>
    /// The contract's <c>SupplierEligibility</c> — the body itself, or the <c>data</c> of a successful MOD-0140
    /// envelope: every REQUIRED member must be present (a nullable one may be null); <c>supplierId</c> must be a
    /// canonical SUP- code and <c>relationshipExists</c> true ("always true on this endpoint"). Anything else is not an
    /// answer.
    /// </summary>
    public static SupplierEligibilityFacts? ReadEligibility(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;
            if (IsEnvelope(root))
            {
                // A 200 envelope is an answer only when it says so and carries the object.
                if (!root.TryGetProperty("isSuccessful", out var successful) || successful.ValueKind != JsonValueKind.True) return null;
                if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object) return null;
                root = data;
            }

            if (!root.TryGetProperty("supplierId", out var supplierId) || supplierId.ValueKind != JsonValueKind.String) return null;
            if (!root.TryGetProperty("supplierMasterId", out var supplierMasterId)) return null;
            if (!root.TryGetProperty("relationshipExists", out var relationshipExists) || !IsBoolean(relationshipExists)) return null;
            if (!root.TryGetProperty("status", out var status) || !IsStringOrNull(status)) return null;
            if (!root.TryGetProperty("onboardingStatus", out var onboardingStatus) || !IsStringOrNull(onboardingStatus)) return null;
            if (!root.TryGetProperty("purchasingEnabled", out var purchasingEnabled) || !IsBooleanOrNull(purchasingEnabled)) return null;
            if (!root.TryGetProperty("eligibleForTransactions", out var eligible) || !IsBoolean(eligible)) return null;

            var code = supplierId.GetString();
            if (string.IsNullOrWhiteSpace(code) || !code.StartsWith(CanonicalCodePrefix, StringComparison.Ordinal)) return null;
            if (!relationshipExists.GetBoolean()) return null;

            Guid? masterId = null;
            if (supplierMasterId.ValueKind == JsonValueKind.String)
            {
                if (!Guid.TryParse(supplierMasterId.GetString(), out var parsed)) return null;
                masterId = parsed;
            }
            else if (supplierMasterId.ValueKind != JsonValueKind.Null)
            {
                return null;
            }

            return new SupplierEligibilityFacts(
                code,
                masterId,
                true,
                status.ValueKind == JsonValueKind.Null ? null : status.GetString(),
                onboardingStatus.ValueKind == JsonValueKind.Null ? null : onboardingStatus.GetString(),
                purchasingEnabled.ValueKind == JsonValueKind.Null ? null : purchasingEnabled.GetBoolean(),
                eligible.GetBoolean());
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// The error code: the contract's <c>Error</c> body (<c>error.code</c>), or a failed MOD-0140 envelope
    /// (<c>errors[0]</c> — a string, or an object's <c>code</c>). A body of any other shape has no code.
    /// </summary>
    public static string? ReadErrorCode(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;

            if (root.TryGetProperty("error", out var error)
                && error.ValueKind == JsonValueKind.Object
                && error.TryGetProperty("code", out var contractCode)
                && contractCode.ValueKind == JsonValueKind.String)
            {
                return contractCode.GetString();
            }

            if (!IsEnvelope(root)
                || !root.TryGetProperty("isSuccessful", out var successful) || successful.ValueKind != JsonValueKind.False
                || !root.TryGetProperty("errors", out var errors) || errors.GetArrayLength() == 0)
            {
                return null;
            }

            var first = errors[0];
            return first.ValueKind switch
            {
                JsonValueKind.String => first.GetString(),
                JsonValueKind.Object when first.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.String => code.GetString(),
                _ => null
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>MOD-0140's <c>Response&lt;T&gt;</c> envelope: a boolean <c>isSuccessful</c> and an <c>errors</c> array.</summary>
    private static bool IsEnvelope(JsonElement root) =>
        root.TryGetProperty("isSuccessful", out var successful) && IsBoolean(successful)
        && root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Array;

    private static bool IsBoolean(JsonElement value) => value.ValueKind is JsonValueKind.True or JsonValueKind.False;
    private static bool IsBooleanOrNull(JsonElement value) => IsBoolean(value) || value.ValueKind == JsonValueKind.Null;
    private static bool IsStringOrNull(JsonElement value) => value.ValueKind is JsonValueKind.String or JsonValueKind.Null;

    private string? ReadBearer()
    {
        string? header = _httpContextAccessor.HttpContext?.Request.Headers.Authorization;
        if (string.IsNullOrWhiteSpace(header)) return null;

        const string scheme = "Bearer ";
        if (!header.StartsWith(scheme, StringComparison.OrdinalIgnoreCase)) return null;
        var token = header[scheme.Length..].Trim();
        return token.Length == 0 ? null : token;
    }

    private string ResolveCorrelationId()
    {
        var context = _httpContextAccessor.HttpContext;
        var existing = context?.Request.Headers[CorrelationIdHeader].FirstOrDefault();
        return !string.IsNullOrWhiteSpace(existing) ? existing : context?.TraceIdentifier ?? Guid.NewGuid().ToString("N");
    }

    private SupplierEligibilityReading Unavailable(string why)
    {
        // The reason is a status or an exception TYPE: never a header, a body, an address or a token.
        _logger.LogWarning("{Event}: the supplier eligibility read is not available ({Reason}); nothing is written.", UnavailableLogEvent, why);
        return SupplierEligibilityReading.Unavailable;
    }
}
