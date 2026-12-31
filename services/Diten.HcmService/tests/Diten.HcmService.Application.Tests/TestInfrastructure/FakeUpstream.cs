using System.Collections.Concurrent;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>
/// Stands in for the Gateway and AuthService; the clients that call it are the real ones. Each address answers what the test
/// sets, and every request is kept.
/// </summary>
internal sealed class FakeUpstream : HttpMessageHandler
{
    public const string Units = "/api/platform/organization-units";
    public const string Positions = "/api/platform/positions";
    public const string LegalEntities = "/api/legal-entities/";
    public const string Names = "/internal/users/display-names";
    public const string Assignments = "/api/platform/position-assignments";
    public const string Contacts = "/internal/users/contacts";

    public static string TimeZoneOf(Guid tenantId) => $"/api/internal/tenants/{tenantId:D}/time-zone";

    public ConcurrentQueue<(string Path, string Query, string? Authorization)> Requests { get; } = new();

    /// <summary>Per path: the status and the body. A status of zero throws, as an unreachable server does.</summary>
    public Dictionary<string, (int Status, string Body)> Answers { get; } = new(StringComparer.Ordinal);

    public void Returns(string path, object data, int status = 200)
        => Answers[path] = (status, JsonSerializer.Serialize(new { data, statusCode = status, isSuccessful = status < 300 }));

    public void Fails(string path, int status) => Answers[path] = (status, "{}");

    public void TimesOut(string path) => Answers[path] = (-1, string.Empty);

    /// <summary>Runs before an answer is given; a test uses it to hold a request back.</summary>
    public Func<string, Task>? Before { get; set; }

    public int CallsTo(string path) => Requests.Count(request => request.Path.StartsWith(path, StringComparison.Ordinal));

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var path = request.RequestUri!.AbsolutePath;
        Requests.Enqueue((path, request.RequestUri.Query, request.Headers.Authorization?.ToString()));
        if (Before is { } before)
        {
            await before(path);
        }

        // An answer for one address with its query comes before the answer for the address alone.
        var answer = Answers.TryGetValue(path + request.RequestUri.Query, out var exact) ? exact
            : Answers.TryGetValue(path, out var set) ? set : (404, "{}");
        return answer.Item1 switch
        {
            0 => throw new HttpRequestException("unreachable upstream-secret-address"),
            -1 => throw new TaskCanceledException("timed out"),
            _ => new HttpResponseMessage((HttpStatusCode)answer.Item1)
            {
                Content = new StringContent(answer.Item2, Encoding.UTF8, "application/json")
            }
        };
    }
}
