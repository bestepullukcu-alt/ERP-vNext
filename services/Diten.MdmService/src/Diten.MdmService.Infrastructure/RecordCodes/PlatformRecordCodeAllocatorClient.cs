using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.RecordCodes;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Diten.MdmService.Infrastructure.RecordCodes;

/// <summary>
/// RCS-001 — the HTTP adapter of MdmService's one record-code port: RECORD-CODE-ALLOCATE
/// (<c>POST /api/internal/record-codes/allocate</c> on Platform, service to service, on behalf of a user).
/// <list type="bullet">
/// <item>Identity (contract §1): the Mdm consumer credential (id + secret + audience headers) and the caller's own
/// bearer token, forwarded. No tenant header is sent — the tenant is the token's.</item>
/// <item>Fail closed (D59/1): not configured, no user token, a timeout, a broken connection, an unreadable or
/// unsuccessful answer are all "no code". Nothing is made up locally.</item>
/// <item>A 429 / 503 / transport failure is tried once more with the SAME idempotency key (contract §8) — a new key would
/// be a new code.</item>
/// </list>
/// The credential values are never logged.
/// </summary>
public sealed class PlatformRecordCodeAllocatorClient : IRecordCodeAllocator
{
    private const string RelativePath = "api/internal/record-codes/allocate";
    private const string CredentialIdHeader = "X-Record-Code-Credential-Id";
    private const string CredentialSecretHeader = "X-Record-Code-Credential";
    private const string AudienceHeader = "X-Record-Code-Audience";
    private const string Audience = "TRUSTED_RECORD_CODE_ALLOCATE";
    private const int Attempts = 2;

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly RecordCodeAllocatorOptions _options;
    private readonly ILogger<PlatformRecordCodeAllocatorClient> _logger;

    public PlatformRecordCodeAllocatorClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IOptions<RecordCodeAllocatorOptions> options,
        ILogger<PlatformRecordCodeAllocatorClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// The composition root's one line: the options (section <see cref="RecordCodeAllocatorOptions.SectionName"/>; the
    /// base address falls back to the Platform address module self-registration already uses) and the typed client.
    /// </summary>
    public static IServiceCollection Register(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RecordCodeAllocatorOptions>(configuration.GetSection(RecordCodeAllocatorOptions.SectionName));
        services.PostConfigure<RecordCodeAllocatorOptions>(options =>
        {
            if (options.PlatformBaseAddress is null
                && Uri.TryCreate(configuration["PlatformRegistration:BaseUrl"], UriKind.Absolute, out var platform))
            {
                options.PlatformBaseAddress = platform;
            }
        });
        services.AddHttpContextAccessor();
        services.AddHttpClient<IRecordCodeAllocator, PlatformRecordCodeAllocatorClient>();
        return services;
    }

    public async Task<RecordCodeAllocation> AllocateAsync(
        RecordCodePrefixScope prefixScope,
        Guid? legalEntityId,
        string recordType,
        string idempotencyKey,
        CancellationToken cancellationToken = default)
    {
        if (_options.PlatformBaseAddress is not { IsAbsoluteUri: true } platform
            || _options.Timeout <= TimeSpan.Zero
            || string.IsNullOrWhiteSpace(_options.CredentialIdentifier)
            || string.IsNullOrEmpty(_options.CredentialSecret))
        {
            _logger.LogError("Record code allocation refused: the RecordCodeAllocator port is not configured.");
            return RecordCodeAllocation.Unreachable;
        }

        var inbound = _httpContextAccessor.HttpContext?.Request.Headers.Authorization.FirstOrDefault();
        if (!AuthenticationHeaderValue.TryParse(inbound, out var delegated)
            || !string.Equals(delegated.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(delegated.Parameter))
        {
            // The service allocates on behalf of a user; without the user's token there is nobody to allocate for.
            return RecordCodeAllocation.Unreachable;
        }

        var endpoint = new Uri(new Uri(platform.AbsoluteUri.TrimEnd('/') + "/"), RelativePath);
        var body = new AllocateRequest(recordType, prefixScope.ToString(), legalEntityId, idempotencyKey);
        var last = RecordCodeAllocation.Unreachable;
        for (var attempt = 1; attempt <= Attempts; attempt++)
        {
            last = await SendAsync(endpoint, delegated, body, cancellationToken);
            if (last.IsSuccessful || last.StatusCode is not (0 or 429 or 503) || attempt == Attempts) break;
            await Task.Delay(TimeSpan.FromMilliseconds(200 * attempt), cancellationToken);
        }

        return last;
    }

    private async Task<RecordCodeAllocation> SendAsync(
        Uri endpoint, AuthenticationHeaderValue delegated, AllocateRequest body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        request.Headers.Authorization = delegated;
        request.Headers.TryAddWithoutValidation(CredentialIdHeader, _options.CredentialIdentifier);
        request.Headers.TryAddWithoutValidation(CredentialSecretHeader, _options.CredentialSecret);
        request.Headers.TryAddWithoutValidation(AudienceHeader, Audience);
        request.Content = JsonContent.Create(body);

        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(_options.Timeout);
        try
        {
            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseContentRead, budget.Token);
            var status = (int)response.StatusCode;
            AllocateEnvelope? envelope = null;
            try
            {
                envelope = await response.Content.ReadFromJsonAsync<AllocateEnvelope>(cancellationToken: budget.Token);
            }
            catch (Exception exception) when (exception is System.Text.Json.JsonException or NotSupportedException)
            {
                // Not the envelope (e.g. the two ProblemDetails answers): the status alone decides.
            }

            if (status == 200 && envelope is { IsSuccessful: true, Data.Code: { Length: > 0 } code })
            {
                return RecordCodeAllocation.Allocated(code);
            }

            _logger.LogWarning(
                "Record code allocation got {StatusCode} {ReasonCode} from Platform.", status, envelope?.ReasonCode ?? "none");
            // A 200 that is not a successful, filled envelope is not a code (D132/2): treated as unreachable.
            return status == 200 ? RecordCodeAllocation.Unreachable : RecordCodeAllocation.Refused(status, envelope?.ReasonCode);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is OperationCanceledException or HttpRequestException or IOException)
        {
            _logger.LogWarning(exception, "Record code allocation could not reach Platform.");
            return RecordCodeAllocation.Unreachable;
        }
    }

    private sealed record AllocateRequest(
        [property: JsonPropertyName("recordType")] string RecordType,
        [property: JsonPropertyName("prefixScope")] string PrefixScope,
        [property: JsonPropertyName("legalEntityId")] Guid? LegalEntityId,
        [property: JsonPropertyName("idempotencyKey")] string IdempotencyKey);

    private sealed record AllocateEnvelope(
        [property: JsonPropertyName("data")] AllocateData? Data,
        [property: JsonPropertyName("isSuccessful")] bool IsSuccessful,
        [property: JsonPropertyName("reason_code")] string? ReasonCode);

    private sealed record AllocateData([property: JsonPropertyName("code")] string? Code);
}

/// <summary>
/// Configuration of the record-code port. The credential is an environment secret (never in the repository); without
/// it the port is "not wired" and every allocation fails closed.
/// </summary>
public sealed class RecordCodeAllocatorOptions
{
    public const string SectionName = "RecordCodeAllocator";

    public Uri? PlatformBaseAddress { get; set; }

    /// <summary>One attempt's budget. Platform's own request budget is 5 s.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(6);

    public string? CredentialIdentifier { get; set; }
    public string? CredentialSecret { get; set; }
}
