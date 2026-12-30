using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>One caller of the service: a token, and per request the headers a browser session would send.</summary>
public sealed class HcmCaller(HttpClient client, string? token)
{
    public async Task<HcmResult> SendAsync(
        HttpMethod method,
        string path,
        object? body = null,
        string? ifMatch = null,
        Guid? headerTenant = null,
        CancellationToken cancellationToken = default,
        string[]? headerTenants = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (headerTenant is { } tenant)
        {
            request.Headers.Add("X-Tenant-Id", tenant.ToString("D"));
        }

        if (headerTenants is not null)
        {
            // As they are: a test can send what is not a tenant, or more than one.
            request.Headers.TryAddWithoutValidation("X-Tenant-Id", headerTenants);
        }

        if (ifMatch is not null)
        {
            request.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        }

        if (body is not null)
        {
            // A string is sent as it is, so a test can send a body that is not JSON.
            var json = body as string ?? JsonSerializer.Serialize(body);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request, cancellationToken);
        return new HcmResult(
            response.StatusCode,
            response.Content.Headers.ContentType?.MediaType,
            await response.Content.ReadAsStringAsync()) { Allow = response.Content.Headers.Allow.Order(StringComparer.Ordinal).ToArray() };
    }

    public Task<HcmResult> GetAsync(string path, Guid? headerTenant = null)
        => SendAsync(HttpMethod.Get, path, headerTenant: headerTenant);
}
