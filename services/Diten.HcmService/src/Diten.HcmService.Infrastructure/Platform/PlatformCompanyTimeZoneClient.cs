using System.Text.Json;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Platform;

/// <summary>
/// The Platform's internal time zone address, with the key between services. An answer that is refused, broken or names a
/// zone this machine does not know is "not read"; the caller then says the day cannot be judged.
/// </summary>
public sealed class PlatformCompanyTimeZoneClient(
    HttpClient httpClient,
    IConfiguration configuration,
    ILogger<PlatformCompanyTimeZoneClient> logger) : ICompanyTimeZoneClient
{
    private const string InternalKeyHeader = "X-Internal-Api-Key";

    public async Task<TimeZoneInfo?> ReadAsync(Guid tenantId, Guid legalEntityId, CancellationToken cancellationToken)
    {
        var baseUrl = configuration["PlatformService:BaseUrl"];
        var key = configuration["PlatformService:InternalApiKey"];
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key))
        {
            logger.LogWarning("The company time zone is not read: the Platform address or key is not set.");
            return null;
        }

        try
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get,
                $"{baseUrl.TrimEnd('/')}/api/internal/tenants/{tenantId:D}/time-zone?legalEntityId={legalEntityId:D}");
            request.Headers.Add(InternalKeyHeader, key);
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("The company time zone was refused. StatusCode={StatusCode}", (int)response.StatusCode);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object
                || !root.TryGetProperty("isSuccessful", out var successful) || successful.ValueKind != JsonValueKind.True
                || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
                || !data.TryGetProperty("timeZoneId", out var zoneId) || zoneId.ValueKind != JsonValueKind.String)
            {
                logger.LogWarning("The company time zone answer cannot be read.");
                return null;
            }

            var name = zoneId.GetString();
            if (string.IsNullOrWhiteSpace(name) || !TimeZoneInfo.TryFindSystemTimeZoneById(name, out var zone))
            {
                logger.LogWarning("The company time zone is not known to this machine.");
                return null;
            }

            return zone;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException or UriFormatException
                                          or InvalidOperationException
                                          || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // Only the type name: the text of the error can hold an address.
            logger.LogWarning("The company time zone is unavailable. ErrorType={ErrorType}", exception.GetType().FullName);
            return null;
        }
    }
}
