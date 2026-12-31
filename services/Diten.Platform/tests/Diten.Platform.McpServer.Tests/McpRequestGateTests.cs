using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;

namespace Diten.Platform.McpServer.Tests;

/// <summary>MOD-0024-FU04 §10 — what a request meets before a tool. AC-1, AC-3, AC-4, AC-15, AC-34 (proxy headers), AC-64, AC-67.</summary>
public sealed class McpRequestGateTests
{
    private const string Bearer = "Bearer " + McpServerHost.Token;

    public static TheoryData<string, string> EveryPathAndMessage()
    {
        var rows = new TheoryData<string, string>();
        foreach (var path in new[] { "/mcp", "/MCP", "/mcp/", "/mcp/x" })
        {
            foreach (var message in new[] { "initialize", "tools/list", "tools/call" })
            {
                rows.Add(path, message);
            }
        }

        return rows;
    }

    private static string Body(string message) => message switch
    {
        "initialize" => McpServerHost.Initialize,
        "tools/call" => McpServerHost.Message(message, new { name = "workitem_search", arguments = new { } }),
        _ => McpServerHost.Message(message)
    };

    // ---- AC-3: no token, or a token Platform does not accept ----

    [Theory]
    [MemberData(nameof(EveryPathAndMessage))]
    public async Task Without_a_token_every_request_gets_401_and_Platform_is_not_asked(string path, string message)
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var authorization in new[] { null, "Bearer ", "Basic dXlkdXJtYQ==" })
        {
            foreach (var headers in new[] { Array.Empty<(string, string)>(), [("X-Tenant-Id", Guid.NewGuid().ToString())] })
            {
                var answer = await server.SendAsync(HttpMethod.Post, path, Body(message), authorization, headers);

                Assert.Equal(HttpStatusCode.Unauthorized, answer.Status);
                Assert.Equal("Bearer", answer.Headers.WwwAuthenticate.ToString());
            }
        }

        Assert.Empty(platform.Calls);
    }

    /// <summary>Platform answers an expired or badly signed token with 401, or with 400 when its default tenant is off.</summary>
    [Theory]
    [MemberData(nameof(EveryPathAndMessage))]
    public async Task A_token_Platform_refuses_gets_401_on_every_request(string path, string message)
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var status in new[] { 401, 400 })
        {
            platform.Access = context => FakePlatform.AnswerAsync(context, status, """{"title":"no"}""");
            var answer = await server.SendAsync(HttpMethod.Post, path, Body(message));

            Assert.Equal(HttpStatusCode.Unauthorized, answer.Status);
            Assert.Equal("Bearer", answer.Headers.WwwAuthenticate.ToString());
        }

        Assert.Empty(platform.DataCalls);
    }

    [Fact]
    public async Task A_path_that_is_not_under_mcp_is_404_and_Platform_is_not_asked()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var path in new[] { "/", "/mcpx", "/health", "/.well-known/oauth-protected-resource/mcp" })
        {
            Assert.Equal(HttpStatusCode.NotFound, (await server.SendAsync(HttpMethod.Post, path, McpServerHost.Initialize)).Status);
        }

        Assert.Empty(platform.Calls);
    }

    // ---- AC-1, AC-4, AC-64: every answer of …/access except a readable 200 is a refusal ----

    public static TheoryData<string, int, string, int, string> RefusedAnswers() => new()
    {
        { "no content", 204, "", 503, "PLATFORM_UNAVAILABLE" },
        { "accepted", 202, Sample("access"), 503, "PLATFORM_UNAVAILABLE" },
        { "bad request", 400, """{"title":"Tenant is required."}""", 401, "UNAUTHORIZED" },
        { "unauthorized", 401, "", 401, "UNAUTHORIZED" },
        { "tenant not allowed", 403, Sample("access-tenant-not-allowed"), 403, "TENANT_NOT_ALLOWED" },
        { "not local", 403, Sample("access-tenant-not-allowed").Replace("TENANT_NOT_ALLOWED", "LOCAL_ONLY"), 403, "LOCAL_ONLY" },
        { "wrong actor", 403, """{"title":"Forbidden","status":403}""", 403, "ACCESS_DENIED" },
        { "closed", 404, """{"data":{},"statusCode":404,"isSuccessful":false,"errors":["Not found."],"reason_code":null,"correlation_id":null}""", 404, "NOT_FOUND" },
        { "too many", 429, "{}", 503, "PLATFORM_UNAVAILABLE" },
        { "error", 500, "{}", 503, "PLATFORM_UNAVAILABLE" },
        { "tenant unreadable", 503, Sample("access-tenant-lookup-unavailable"), 503, "TENANT_LOOKUP_UNAVAILABLE" },
        { "other 503", 503, "{}", 503, "PLATFORM_UNAVAILABLE" },
        { "200 not json", 200, "<html>", 503, "PLATFORM_UNAVAILABLE" },
        { "200 empty", 200, "", 503, "PLATFORM_UNAVAILABLE" },
        { "200 no data", 200, Sample("access-tenant-not-allowed").Replace("\"data\":{}", "\"data\":null"), 503, "PLATFORM_UNAVAILABLE" },
        { "200 other shape", 200, "{}", 503, "PLATFORM_UNAVAILABLE" },
        { "200 unknown field", 200, Sample("access").Replace("\"environment\"", "\"surroundings\""), 503, "PLATFORM_UNAVAILABLE" }
    };

    private static string Sample(string name) => ContractSample.Read(name).Body.ToJsonString();

    [Theory]
    [MemberData(nameof(RefusedAnswers))]
    public async Task Only_a_readable_200_lets_the_request_in(
        string answerOfPlatform, int platformStatus, string platformBody, int status, string code)
    {
        _ = answerOfPlatform;
        await using var platform = await FakePlatform.StartAsync();
        platform.Access = context => FakePlatform.AnswerAsync(context, platformStatus, platformBody);
        await using var server = await McpServerHost.StartAsync(platform.Url);

        foreach (var message in new[] { "initialize", "tools/list", "tools/call" })
        {
            var answer = await server.SendAsync(HttpMethod.Post, "/mcp", Body(message));

            Assert.Equal(status, (int)answer.Status);
            Assert.Equal(code, answer.Code);
        }

        Assert.Equal(3, platform.AccessCalls.Count);
        Assert.Empty(platform.DataCalls);
    }

    [Fact]
    public async Task A_redirect_is_a_refusal_and_is_never_followed()
    {
        await using var trap = await FakePlatform.StartAsync();
        await using var platform = await FakePlatform.StartAsync();
        Func<HttpContext, Task> redirect = context =>
        {
            context.Response.StatusCode = 302;
            context.Response.Headers.Location = trap.Url + context.Request.Path;
            return Task.CompletedTask;
        };
        platform.Access = redirect;
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var refused = await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, refused.Status);
        Assert.Equal("PLATFORM_UNAVAILABLE", refused.Code);

        await using var open = await FakePlatform.StartAsync();
        open.Data = redirect;
        await using var second = await McpServerHost.StartAsync(open.Url);
        Assert.Equal("INTERNAL_ERROR", (await second.CallAsync("workitem_search")).Code);

        Assert.Empty(trap.Calls);
    }

    [Fact]
    public async Task When_Platform_is_down_the_process_runs_and_answers_503_without_the_internal_address()
    {
        var platform = await FakePlatform.StartAsync();
        var url = platform.Url;
        await platform.DisposeAsync();
        await using var server = await McpServerHost.StartAsync(url);

        var answer = await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, answer.Status);
        Assert.Equal("PLATFORM_UNAVAILABLE", answer.Code);
        Assert.DoesNotContain("127.0.0.1", answer.Body);
        Assert.DoesNotContain(new Uri(url).Port.ToString(), answer.Body.Replace((string)JsonNode.Parse(answer.Body)!["request_number"]!, ""));
    }

    [Fact]
    public async Task Ten_seconds_without_an_answer_is_503()
    {
        await using var platform = await FakePlatform.StartAsync();
        platform.Access = context => Task.Delay(TimeSpan.FromSeconds(30), context.RequestAborted);
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var answer = await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, answer.Status);
        Assert.Equal("PLATFORM_UNAVAILABLE", answer.Code);
        Assert.InRange(clock.Elapsed.TotalSeconds, 9, 20);
        Assert.DoesNotContain("127.0.0.1", answer.Body);
    }

    [Fact]
    public async Task Platform_gets_the_callers_token_and_the_request_number_and_no_tenant_header()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/call"));

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        var number = Assert.Single(answer.Headers.GetValues("X-Correlation-Id"));
        Assert.Equal(2, platform.Calls.Count);
        Assert.All(platform.Calls, call =>
        {
            Assert.Equal(Bearer, call.Authorization);
            Assert.Equal(number, call.RequestNumber);
            Assert.False(call.HasTenantHeader);
        });
    }

    /// <summary>AC-64 — a token that carries a tenant must not become an X-Tenant-Id header either.</summary>
    [Fact]
    public async Task The_tenant_in_the_token_is_not_copied_into_a_header()
    {
        static string Part(string json) => Convert.ToBase64String(Encoding.UTF8.GetBytes(json)).TrimEnd('=');
        var token = $"{Part("""{"alg":"HS256"}""")}.{Part($$"""{"tenant_id":"{{Guid.NewGuid()}}"}""")}.aW16YQ";
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        await server.CallAsync("workitem_search", authorization: "Bearer " + token);

        Assert.Equal(2, platform.Calls.Count);
        Assert.All(platform.Calls, call => Assert.False(call.HasTenantHeader));
    }

    // ---- AC-4, AC-15, AC-34: what the transport refuses itself ----

    [Theory]
    [InlineData("X-Tenant-Id", "0f040000-0000-4000-8000-000000000001", 400, "TENANT_HEADER_NOT_ALLOWED")]
    [InlineData("X-Forwarded-For", "127.0.0.1", 403, "LOCAL_ONLY")]
    [InlineData("Forwarded", "for=127.0.0.1", 403, "LOCAL_ONLY")]
    [InlineData("Origin", "http://localhost", 403, "ORIGIN_NOT_ALLOWED")]
    public async Task A_header_that_does_not_belong_here_is_refused_without_asking_Platform(
        string header, string value, int status, string code)
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var answer = await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"), Bearer, (header, value));

        Assert.Equal(status, (int)answer.Status);
        Assert.Equal(code, answer.Code);
        Assert.Empty(platform.Calls);
    }

    [Fact]
    public async Task A_batch_is_400_and_a_body_over_64_KB_is_413_and_nothing_runs()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var batch = await server.SendAsync(HttpMethod.Post, "/mcp", $" \n[{Body("tools/call")}]");
        Assert.Equal(HttpStatusCode.BadRequest, batch.Status);
        Assert.Equal("BATCH_NOT_ALLOWED", batch.Code);

        var padded = Body("tools/list").PadRight((64 * 1024) + 1);
        var large = await server.SendAsync(HttpMethod.Post, "/mcp", padded);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, large.Status);

        // Non-vacuity: the same message, one character shorter, is answered.
        Assert.Equal(HttpStatusCode.OK, (await server.SendAsync(HttpMethod.Post, "/mcp", padded[..(64 * 1024)])).Status);
        Assert.Empty(platform.DataCalls);
    }

    [Fact]
    public async Task Get_is_405_and_a_40_KB_token_is_not_431()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, (await server.SendAsync(HttpMethod.Get, "/mcp", null)).Status);

        var wide = "Bearer " + new string('a', 40 * 1024);
        Assert.Equal(HttpStatusCode.OK, (await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"), wide)).Status);
        Assert.Equal(wide, platform.Calls[^1].Authorization);
    }

    // ---- AC-67: the identity belongs to the request ----

    [Fact]
    public async Task Two_users_at_the_same_time_each_get_their_own_answer()
    {
        await using var platform = await FakePlatform.StartAsync();
        var access = new Meeting();
        var data = new Meeting();
        platform.Access = async context =>
        {
            await access.ArriveAsync(context.Request.Headers.Authorization.ToString());
            await FakePlatform.AnswerAsync(context, ContractSample.Read("access"));
        };
        platform.Data = async context =>
        {
            var token = context.Request.Headers.Authorization.ToString();
            await data.ArriveAsync(token);
            await FakePlatform.AnswerAsync(context, ContractSample.Read("get-done")
                .With(body => body["data"]!["item"]!["title"] = "işi açan " + token));
        };
        await using var server = await McpServerHost.StartAsync(platform.Url);

        var id = new { id = Guid.NewGuid() };
        var first = server.CallAsync("workitem_get", id, "Bearer birinci");
        await access.FirstArrived.WaitAsync(TimeSpan.FromSeconds(30));
        var second = server.CallAsync("workitem_get", id, "Bearer ikinci");
        var answers = await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(60));

        Assert.Equal("işi açan Bearer birinci", (string?)answers[0].Json["item"]!["title"]);
        Assert.Equal("işi açan Bearer ikinci", (string?)answers[1].Json["item"]!["title"]);
        Assert.Equal(4, platform.Calls.Count);
        var byRequest = platform.Calls.GroupBy(call => call.RequestNumber).ToList();
        Assert.Equal(2, byRequest.Count);
        Assert.All(byRequest, calls => Assert.Single(calls.Select(call => call.Authorization).Distinct()));
    }

    /// <summary>The first caller waits until the second one is here too, so the two requests really overlap.</summary>
    private sealed class Meeting
    {
        private readonly TaskCompletionSource _first = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource _both = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _arrived;

        public Task FirstArrived => _first.Task;

        public async Task ArriveAsync(string who)
        {
            _ = who;
            if (Interlocked.Increment(ref _arrived) == 1)
            {
                _first.SetResult();
                await _both.Task.WaitAsync(TimeSpan.FromSeconds(8));
            }
            else
            {
                _both.TrySetResult();
            }
        }
    }

    [Fact]
    public async Task The_answer_of_access_is_not_kept()
    {
        await using var platform = await FakePlatform.StartAsync();
        await using var server = await McpServerHost.StartAsync(platform.Url);

        Assert.Equal(HttpStatusCode.OK, (await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"))).Status);
        Assert.Equal(HttpStatusCode.OK, (await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"))).Status);
        Assert.Equal(2, platform.AccessCalls.Count);

        platform.Access = context => FakePlatform.AnswerAsync(context, ContractSample.Read("access-tenant-not-allowed"));
        Assert.Equal(HttpStatusCode.Forbidden, (await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"))).Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await server.SendAsync(HttpMethod.Post, "/mcp", Body("tools/list"), "Bearer baska")).Status);
    }
}
