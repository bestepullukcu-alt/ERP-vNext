using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.Platform;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>One request the fake server received, as it arrived.</summary>
internal sealed record DirectoryRequest(string Method, string Url, string Headers, string Body);

/// <summary>
/// Stands in for the two servers of the directory search: the token service of AuthService and the person search of the
/// Platform. The clients that call it are the real ones. The people are searched by the whole name, with no letter case.
/// </summary>
internal sealed class FakeDirectory : HttpMessageHandler
{
    public const string TokenPath = "/api/internal/v1/auth/service-tokens/issue";
    public const string SearchPath = "/api/internal/v1/organization-directory/persons/search";
    public const string Issuer = "diten-auth-service";
    public const string Audience = "TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER";
    public const string ServiceName = "Diten.HCM";

    public string ClientId { get; } = "hcm-client-" + Guid.NewGuid().ToString("N");

    public string Secret { get; } = Guid.NewGuid().ToString("N");

    public ConcurrentQueue<DirectoryRequest> Tokens { get; } = new();

    public ConcurrentQueue<DirectoryRequest> Searches { get; } = new();

    public List<(Guid Id, string Name, string Status)> People { get; } = [];

    /// <summary>Set to refuse or break the answers. The status 0 is an unreachable server.</summary>
    public int? TokenStatus { get; set; }

    public int? SearchStatus { get; set; }

    /// <summary>A search whose page number (from 1) is listed here fails with <see cref="SearchStatus"/>; null fails all.</summary>
    public int? FailingPage { get; set; }

    public string? SearchBody { get; set; }

    public int TokenLifetimeSeconds { get; set; } = 300;

    /// <summary>The tenant written into the issued token, when it is not the one that was asked for.</summary>
    public Guid? TokenTenant { get; set; }

    /// <summary>Runs before a search is answered; a test uses it to change something in between.</summary>
    public Func<Task>? BeforeSearch { get; set; }

    public void Add(string name, string status = "Active", Guid? id = null) => People.Add((id ?? Guid.NewGuid(), name, status));

    public static IReadOnlyDictionary<string, string?> Settings(FakeDirectory directory) => new Dictionary<string, string?>
    {
        ["PlatformService:BaseUrl"] = "http://platform.invalid",
        ["PlatformService:InternalApiKey"] = Guid.NewGuid().ToString("N"),
        ["PersonDirectory:AuthBaseUrl"] = "http://auth.invalid",
        ["PersonDirectory:ExpectedIssuer"] = Issuer,
        ["PersonDirectory:ClientId"] = directory.ClientId,
        ["PersonDirectory:ActiveClientSecret"] = directory.Secret
    };

    public void Register(IServiceCollection services)
    {
        services.AddHttpClient(PersonDirectoryTokenProvider.HttpClientName).ConfigurePrimaryHttpMessageHandler(() => this);
        services.AddHttpClient<IPersonDirectorySearch, PlatformPersonDirectorySearch>().ConfigurePrimaryHttpMessageHandler(() => this);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
        var seen = new DirectoryRequest(
            request.Method.Method,
            request.RequestUri!.ToString(),
            string.Join('\n', request.Headers.Concat(request.Content?.Headers ?? Enumerable.Empty<KeyValuePair<string, IEnumerable<string>>>())
                .Select(header => $"{header.Key}: {string.Join(',', header.Value)}")),
            body);
        if (request.RequestUri.AbsolutePath == TokenPath)
        {
            Tokens.Enqueue(seen);
            return await TokenAsync(request, body, cancellationToken);
        }

        Searches.Enqueue(seen);
        if (BeforeSearch is { } before)
        {
            await before().WaitAsync(cancellationToken);
        }

        return await SearchAsync(body, cancellationToken);
    }

    private Task<HttpResponseMessage> TokenAsync(HttpRequestMessage request, string body, CancellationToken cancellationToken)
    {
        if (TokenStatus is { } status)
        {
            return Task.FromResult(Failure(status));
        }

        using var document = JsonDocument.Parse(body);
        var tenant = document.RootElement.GetProperty("tenantId").GetGuid();
        var expires = DateTimeOffset.UtcNow.AddSeconds(TokenLifetimeSeconds);
        var token = string.Join('.',
            Encode(new { alg = "RS256", kid = "k1", typ = "JWT" }),
            Encode(new
            {
                service_name = ServiceName,
                tenant_id = (TokenTenant ?? tenant).ToString("D"),
                iss = Issuer,
                aud = Audience,
                exp = expires.ToUnixTimeSeconds()
            }),
            "signature");
        return Task.FromResult(Json(new
        {
            data = new { accessToken = token, tokenType = "Bearer", expiresIn = 300, expiresAtUtc = expires },
            statusCode = 200,
            isSuccessful = true,
            errors = Array.Empty<string>(),
            errorCodes = Array.Empty<string>()
        }));
    }

    private Task<HttpResponseMessage> SearchAsync(string body, CancellationToken cancellationToken)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        var query = root.GetProperty("query").GetString()!;
        var take = root.GetProperty("take").GetInt32();
        var exact = root.TryGetProperty("match", out var match) && match.GetString() == "exact";
        var withInactive = root.TryGetProperty("includeInactive", out var inactive) && inactive.GetBoolean();
        var after = root.TryGetProperty("after", out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        var page = after is null ? 1 : int.Parse(after, System.Globalization.CultureInfo.InvariantCulture) + 1;

        if (SearchStatus is { } status && (FailingPage is null || FailingPage == page))
        {
            return Task.FromResult(Failure(status));
        }

        if (SearchBody is { } broken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(broken, Encoding.UTF8, "application/json") });
        }

        var found = People
            .Where(person => withInactive || person.Status == "Active")
            .Where(person => exact
                ? Fold(person.Name) == Fold(query)
                : Fold(person.Name).Contains(Fold(query), StringComparison.Ordinal))
            .ToArray();
        var items = found.Skip((page - 1) * take).Take(take).Select(person => new { id = person.Id, displayName = person.Name, status = person.Status }).ToArray();
        var hasMore = found.Length > page * take;
        return Task.FromResult(Json(new
        {
            data = new { items, hasMore, nextAfter = hasMore ? page.ToString(System.Globalization.CultureInfo.InvariantCulture) : null },
            statusCode = 200,
            isSuccessful = true
        }));
    }

    /// <summary>Like the Platform, the letter case and the Turkish letters do not count.</summary>
    private static string Fold(string text)
        => new(text.Trim().Select(c => c switch
        {
            'ı' or 'İ' or 'I' or 'i' => 'i',
            'ş' or 'Ş' => 's',
            'ğ' or 'Ğ' => 'g',
            'ü' or 'Ü' => 'u',
            'ö' or 'Ö' => 'o',
            'ç' or 'Ç' => 'c',
            _ => char.ToLowerInvariant(c)
        }).ToArray());

    private static HttpResponseMessage Failure(int status)
        => status switch
        {
            0 => throw new HttpRequestException("unreachable upstream-secret-address"),
            -1 => throw new TaskCanceledException("timed out"),
            _ => new HttpResponseMessage((HttpStatusCode)status) { Content = new StringContent("{}", Encoding.UTF8, "application/json") }
        };

    private static HttpResponseMessage Json(object value)
        => new(HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(value), Encoding.UTF8, "application/json") };

    private static string Encode(object value)
        => Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(value)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
