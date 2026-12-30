using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Infrastructure.Platform;

/// <summary>
/// The directory search of the Platform, called there directly with the service's token. The name is in the body of a POST,
/// never in an address, a header or a log line. Every page is read, up to the limit of the settings.
/// </summary>
public sealed class PlatformPersonDirectorySearch(
    HttpClient httpClient,
    PersonDirectoryOptions options,
    PersonSearchLimits limits,
    IPersonDirectoryTokenProvider tokens,
    ILogger<PlatformPersonDirectorySearch> logger) : IPersonDirectorySearch
{
    public const string LimitCode = "PERSON_SEARCH_LIMIT_EXCEEDED";

    public async Task<PersonSearchResult> SearchExactAsync(Guid tenantId, string name, CancellationToken cancellationToken)
    {
        var people = new List<DirectoryPerson>();
        if (!options.CanSearch)
        {
            logger.LogWarning("The person directory is not searched: its address is not set.");
            return new(PersonSearchState.Refused, people);
        }

        string? after = null;
        for (var page = 1; ; page++)
        {
            var read = await ReadPageAsync(tenantId, name, after, cancellationToken);
            if (read.Page is null)
            {
                return new(read.State, people);
            }

            people.AddRange(read.Page.People);
            if (!read.Page.HasMore)
            {
                return new(PersonSearchState.Ok, people);
            }

            if (page >= limits.MaximumPages)
            {
                // Told to the operators without the name.
                logger.LogError("{Code}: the directory holds more people of one name than the service reads. TenantId={TenantId} Limit={Limit}",
                    LimitCode, tenantId, limits.MaximumPeople);
                return new(PersonSearchState.LimitExceeded, people);
            }

            after = read.Page.NextAfter;
        }
    }

    /// <summary>One page, with one repetition when the failure may pass.</summary>
    private async Task<(Page? Page, PersonSearchState State)> ReadPageAsync(Guid tenantId, string name, string? after, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            var (page, state) = await AskAsync(tenantId, name, after, cancellationToken);
            if (page is not null || state != PersonSearchState.Temporary || attempt > 1 || cancellationToken.IsCancellationRequested)
            {
                return (page, state);
            }
        }
    }

    private async Task<(Page? Page, PersonSearchState State)> AskAsync(Guid tenantId, string name, string? after, CancellationToken cancellationToken)
    {
        try
        {
            using var pageTime = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            pageTime.CancelAfter(limits.PageTimeout);
            var token = await tokens.GetAsync(tenantId, pageTime.Token);
            if (token.Token is null)
            {
                return (null, token.Temporary ? PersonSearchState.Temporary : PersonSearchState.Refused);
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(new Uri(options.PlatformBaseUrl!), options.SearchPath));
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
            request.Content = JsonContent.Create(new
            {
                query = name,
                includeInactive = true,
                take = PersonSearchLimits.PageSize,
                match = "exact",
                after
            });
            using var response = await httpClient.SendAsync(request, pageTime.Token);
            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    tokens.Forget(tenantId);
                }

                logger.LogError("The person directory refused the search. StatusCode={StatusCode}", (int)response.StatusCode);
                return (null, PersonSearchState.Refused);
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("The person directory did not answer. StatusCode={StatusCode}", (int)response.StatusCode);
                return (null, PersonSearchState.Temporary);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(pageTime.Token);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: pageTime.Token);
            return Read(document.RootElement, after) is { } page
                ? (page, PersonSearchState.Ok)
                : (null, PersonSearchState.Temporary);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or IOException or InvalidOperationException
                                          or OperationCanceledException)
        {
            // The caller decides from its own token whether the whole time ran out. Only the type name is logged.
            logger.LogWarning("The person directory is unavailable. ErrorType={ErrorType}", exception.GetType().FullName);
            return (null, PersonSearchState.Temporary);
        }
    }

    /// <summary>Nothing when the answer is not a page: that is an outage, never an empty directory.</summary>
    private static Page? Read(JsonElement root, string? after)
    {
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("isSuccessful", out var successful) || successful.ValueKind != JsonValueKind.True
            || !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Array
            || !data.TryGetProperty("hasMore", out var hasMore) || hasMore.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
        {
            return null;
        }

        var people = new List<DirectoryPerson>();
        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object
                || !item.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || !Guid.TryParse(id.GetString(), out var personId)
                || !item.TryGetProperty("displayName", out var displayName) || displayName.ValueKind != JsonValueKind.String
                || !item.TryGetProperty("status", out var status) || status.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            people.Add(new DirectoryPerson(personId, displayName.GetString()!, string.Equals(status.GetString(), "Active", StringComparison.OrdinalIgnoreCase)));
        }

        var next = data.TryGetProperty("nextAfter", out var nextAfter) && nextAfter.ValueKind == JsonValueKind.String ? nextAfter.GetString() : null;
        return hasMore.ValueKind == JsonValueKind.True && (string.IsNullOrEmpty(next) || next == after)
            ? null
            : new Page(people, hasMore.ValueKind == JsonValueKind.True, next);
    }

    private sealed record Page(IReadOnlyList<DirectoryPerson> People, bool HasMore, string? NextAfter);
}
