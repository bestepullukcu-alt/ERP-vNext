using System.Net.Http.Json;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Directory;

/// <summary>
/// Display names from AuthService's internal address, which also names a deactivated user. Without the two settings, or when
/// it does not answer, there are no names and the screen says so.
/// </summary>
public sealed class AuthUserNameClient(
    HttpClient httpClient,
    IConfiguration configuration,
    ITenantContext tenantContext,
    ILogger<AuthUserNameClient> logger) : IUserNameClient
{
    private const string InternalKeyHeader = "X-Internal-Api-Key";
    private const int ChunkSize = 100;

    public async Task<IReadOnlyDictionary<Guid, string>> ResolveAsync(
        IReadOnlyCollection<Guid> userIds,
        CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        var wanted = userIds.Where(id => id != Guid.Empty).Distinct().ToArray();
        var baseUrl = configuration["AuthService:BaseUrl"];
        var key = configuration["AuthService:InternalApiKey"];
        if (wanted.Length == 0 || tenantContext.TenantId is not { } tenantId)
        {
            return names;
        }

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key))
        {
            logger.LogWarning("User names are not read: the AuthService address or key is not set.");
            return names;
        }

        foreach (var chunk in wanted.Chunk(ChunkSize))
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"{baseUrl.TrimEnd('/')}/internal/users/display-names?tenantId={tenantId:D}&ids={string.Join(',', chunk)}");
                request.Headers.Add(InternalKeyHeader, key);
                using var response = await httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("User names were refused. StatusCode={StatusCode}", (int)response.StatusCode);
                    continue;
                }

                foreach (var entry in await response.Content.ReadFromJsonAsync<List<UserName>>(cancellationToken) ?? [])
                {
                    if (chunk.Contains(entry.Id) && !string.IsNullOrWhiteSpace(entry.DisplayName))
                    {
                        names[entry.Id] = entry.DisplayName;
                    }
                }
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException or UriFormatException
                                              or InvalidOperationException or NotSupportedException
                                              || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning("User names are unavailable. ErrorType={ErrorType}", exception.GetType().FullName);
            }
        }

        return names;
    }

    private sealed record UserName(Guid Id, string? DisplayName);
}
