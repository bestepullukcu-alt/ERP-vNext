using System.Net.Http.Json;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Directory;

/// <summary>
/// E-mail addresses from AuthService's internal address, which leaves a deactivated user out. Whoever is not answered stays
/// unknown: a position such a user sits on stays taken. The addresses are never logged.
/// </summary>
public sealed class AuthUserContactClient(
    HttpClient httpClient,
    IConfiguration configuration,
    ITenantContext tenantContext,
    ILogger<AuthUserContactClient> logger) : IUserContactClient
{
    private const string InternalKeyHeader = "X-Internal-Api-Key";
    private const int ChunkSize = 100;

    public async Task<IReadOnlyDictionary<Guid, string>> ResolveEmailsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        var emails = new Dictionary<Guid, string>();
        var wanted = userIds.Where(id => id != Guid.Empty).Distinct().ToArray();
        var baseUrl = configuration["AuthService:BaseUrl"];
        var key = configuration["AuthService:InternalApiKey"];
        if (wanted.Length == 0 || tenantContext.TenantId is not { } tenantId)
        {
            return emails;
        }

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key))
        {
            logger.LogWarning("User e-mail addresses are not read: the AuthService address or key is not set.");
            return emails;
        }

        foreach (var chunk in wanted.Chunk(ChunkSize))
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"{baseUrl.TrimEnd('/')}/internal/users/contacts?tenantId={tenantId:D}&ids={string.Join(',', chunk)}");
                request.Headers.Add(InternalKeyHeader, key);
                using var response = await httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("User e-mail addresses were refused. StatusCode={StatusCode}", (int)response.StatusCode);
                    continue;
                }

                foreach (var entry in await response.Content.ReadFromJsonAsync<List<Contact>>(cancellationToken) ?? [])
                {
                    if (chunk.Contains(entry.Id) && !string.IsNullOrWhiteSpace(entry.Email))
                    {
                        emails[entry.Id] = entry.Email;
                    }
                }
            }
            catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException or UriFormatException
                                              or InvalidOperationException or NotSupportedException
                                              || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                logger.LogWarning("User e-mail addresses are unavailable. ErrorType={ErrorType}", exception.GetType().FullName);
            }
        }

        return emails;
    }

    private sealed record Contact(Guid Id, string? Email);
}
