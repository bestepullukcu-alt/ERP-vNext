using System.Text;
using Diten.ApiGateway.Authentication;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Diten.ApiGateway.Tests;

/// <summary>
/// GW-HDR-01 (Beste 2026-11-23) — the gateway promotes the access_token cookie to "Authorization: Bearer"; it must then
/// stop the same token travelling downstream a second time in the Cookie header (~2 x 42 KB → 431 at a service's 64 KB
/// ceiling). Only access_token and access_tokenC1..CN go; every other cookie stays, in order.
/// </summary>
public sealed class AccessTokenCookieStripTests
{
    private const string Cookies =
        "access_token=chunks-3; access_tokenC1=aaa; access_tokenC2=bbb; access_tokenC3=ccc; refresh_token=r-1; .AspNetCore.Culture=c%3Dtr%7Cuic%3Dtr";

    [Fact]
    public void With_Authorization_only_the_access_token_cookies_are_removed_and_the_rest_keep_their_order()
    {
        var request = NewRequest(Cookies, authorization: "Bearer aaabbbccc");

        AuthTokenCookies.RemoveAccessTokenCookiesWhenAuthorized(request);

        Assert.Equal("refresh_token=r-1; .AspNetCore.Culture=c%3Dtr%7Cuic%3Dtr", request.Headers.Cookie.ToString());
        Assert.Equal("Bearer aaabbbccc", request.Headers.Authorization.ToString());
    }

    [Fact]
    public void Without_Authorization_the_Cookie_header_is_untouched()
    {
        var request = NewRequest(Cookies, authorization: null);

        AuthTokenCookies.RemoveAccessTokenCookiesWhenAuthorized(request);

        Assert.Equal(Cookies, request.Headers.Cookie.ToString());
    }

    [Fact]
    public void Interleaved_cookies_keep_their_order_and_lookalike_names_stay()
    {
        var request = NewRequest(
            "a=1; access_token=chunks-2; antiforgery=x; access_tokenC1=p; access_tokenC2=q; access_tokenCx=keep; my_access_token=keep; z=9",
            authorization: "Bearer pq");

        AuthTokenCookies.RemoveAccessTokenCookiesWhenAuthorized(request);

        Assert.Equal("a=1; antiforgery=x; access_tokenCx=keep; my_access_token=keep; z=9", request.Headers.Cookie.ToString());
    }

    [Fact]
    public void When_only_access_token_cookies_were_sent_the_Cookie_header_disappears()
    {
        var request = NewRequest("access_token=chunks-1; access_tokenC1=abc", authorization: "Bearer abc");

        AuthTokenCookies.RemoveAccessTokenCookiesWhenAuthorized(request);

        Assert.False(request.Headers.ContainsKey("Cookie"));
    }

    [Fact]
    public void With_no_access_token_cookie_the_header_is_left_exactly_as_it_arrived()
    {
        const string original = "refresh_token=r-1;.AspNetCore.Culture=c%3Den";
        var request = NewRequest(original, authorization: "Bearer caller-own");

        AuthTokenCookies.RemoveAccessTokenCookiesWhenAuthorized(request);

        Assert.Equal(original, request.Headers.Cookie.ToString());
    }

    private static HttpRequest NewRequest(string cookie, string? authorization)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers.Cookie = cookie;
        if (authorization is not null)
        {
            context.Request.Headers.Authorization = authorization;
        }

        return context.Request;
    }
}

/// <summary>
/// GW-HDR-01 end to end, through the REAL gateway (its own Program.cs with Ocelot and the shipped ocelot.json; only the
/// network is stood in by <see cref="DownstreamSink"/>): a ~42 KB token carried as chunked cookies reaches the
/// downstream service ONCE — in Authorization, not in the Cookie header — and the forwarded headers fit under 64 KB.
/// </summary>
[Collection(GatewayProgramCollection.Name)]
public sealed class AccessTokenCookieForwardingTests
{
    private const int ServiceHeaderCeiling = 64 * 1024;

    [Fact]
    public async Task A_42_KB_cookie_token_reaches_downstream_once_in_Authorization_and_under_the_64_KB_ceiling()
    {
        // Not a signed token, only its size matters here: the route is public and the gateway promotes the cookie
        // to Authorization whether or not the token validates.
        var token = BuildTokenLikeString(42 * 1024);
        const int chunkSize = 3800; // below the browser's 4 KB per-cookie limit, as the Web chunks it
        var chunks = Enumerable.Range(0, (token.Length + chunkSize - 1) / chunkSize)
            .Select(i => token.Substring(i * chunkSize, Math.Min(chunkSize, token.Length - i * chunkSize)))
            .ToList();
        var cookie = new StringBuilder($"access_token=chunks-{chunks.Count}");
        for (var i = 0; i < chunks.Count; i++)
        {
            cookie.Append($"; access_tokenC{i + 1}={chunks[i]}");
        }

        cookie.Append("; refresh_token=r-1; .AspNetCore.Culture=c%3Dtr%7Cuic%3Dtr");

        await using var gateway = await GatewayProgramHost.StartAsync();
        var client = gateway.Server.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/platform-auth/probe");
        request.Headers.TryAddWithoutValidation("Cookie", cookie.ToString());
        using var response = await client.SendAsync(request);

        var sent = Assert.Single(gateway.Downstream.TakeAll());

        // the token, once, as Authorization
        Assert.Equal("Bearer " + token, Assert.Single(sent.Headers.GetValues("Authorization")));

        // no access-token cookie downstream; the other cookies still travel
        var forwardedCookie = string.Join("; ", sent.Headers.TryGetValues("Cookie", out var values) ? values : []);
        Assert.DoesNotContain("access_token", forwardedCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("refresh_token=r-1", forwardedCookie);
        Assert.Contains(".AspNetCore.Culture=c%3Dtr%7Cuic%3Dtr", forwardedCookie);

        // the token appears once in everything forwarded, and the whole header block fits the service ceiling
        var headerBlock = HeaderBlock(sent);
        Assert.Equal(1, CountOccurrences(headerBlock, token));
        Assert.True(
            Encoding.ASCII.GetByteCount(headerBlock) < ServiceHeaderCeiling,
            $"forwarded headers are {Encoding.ASCII.GetByteCount(headerBlock)} bytes; the service ceiling is {ServiceHeaderCeiling}");
    }

    private static string BuildTokenLikeString(int length)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
        var builder = new StringBuilder(length);
        for (var i = 0; i < length; i++)
        {
            builder.Append(i % 1000 == 500 ? '.' : alphabet[(i * 7 + i / 64) % alphabet.Length]);
        }

        return builder.ToString();
    }

    private static string HeaderBlock(HttpRequestMessage request)
    {
        var builder = new StringBuilder();
        var all = request.Headers.AsEnumerable();
        if (request.Content is not null)
        {
            all = all.Concat(request.Content.Headers);
        }

        foreach (var header in all)
        {
            foreach (var value in header.Value)
            {
                builder.Append(header.Key).Append(": ").Append(value).Append("\r\n");
            }
        }

        return builder.ToString();
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        for (var index = haystack.IndexOf(needle, StringComparison.Ordinal);
             index >= 0;
             index = haystack.IndexOf(needle, index + needle.Length, StringComparison.Ordinal))
        {
            count++;
        }

        return count;
    }
}
