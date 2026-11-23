using Microsoft.Extensions.Primitives;

namespace Diten.ApiGateway.Authentication;

public static class AuthTokenCookies
{
    private const string AccessTokenCookie = "access_token";

    public static string? GetAccessToken(HttpRequest request) => GetChunkedCookie(request, AccessTokenCookie);

    /*
     * GW-HDR-01 (Beste 2026-11-23) — once the token travels as "Authorization: Bearer", the access-token cookies
     * (access_token and its chunks access_tokenC1..CN) are dropped from the Cookie header, so Ocelot no longer
     * forwards the token TWICE (~2 x 42 KB for the tenant admin -> 431 at the 64 KB ceiling of the services).
     *
     * Measured before the removal (2026-11-23): no service behind the gateway reads access_token / refresh_token /
     * auth_ticket from cookies (Auth refresh and logout take the refresh token in the body; services authenticate
     * from the Authorization header). Only the gateway itself reads the cookie: the promotion middleware,
     * GatewayJwtAuthenticationHandler and TenantResolutionMiddleware. The removal therefore runs AFTER those and
     * right BEFORE Ocelot (Program.cs).
     *
     * Every other cookie (refresh_token, .AspNetCore.Culture, antiforgery, ...) stays as it was, in order.
     * Without an Authorization header nothing changes. The token is never logged.
     */
    public static void RemoveAccessTokenCookiesWhenAuthorized(HttpRequest request)
    {
        if (!request.Headers.ContainsKey("Authorization") || !request.Headers.TryGetValue("Cookie", out var cookieHeader))
        {
            return;
        }

        var stripped = StripAccessTokenCookies(cookieHeader);
        if (stripped is null)
        {
            return;
        }

        if (stripped.Value.Count == 0)
        {
            request.Headers.Remove("Cookie");
        }
        else
        {
            request.Headers.Cookie = stripped.Value;
        }
    }

    /// <summary>
    /// The Cookie header without the access-token cookies, or <c>null</c> when there was nothing to remove (the header
    /// is then left exactly as it arrived). An empty result means no cookie is left.
    /// </summary>
    public static StringValues? StripAccessTokenCookies(StringValues cookieHeader)
    {
        var removedAny = false;
        var kept = new List<string>(cookieHeader.Count);
        foreach (var headerValue in cookieHeader)
        {
            if (string.IsNullOrEmpty(headerValue))
            {
                continue;
            }

            var keptParts = new List<string>();
            foreach (var part in headerValue.Split(';'))
            {
                var trimmed = part.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                var separator = trimmed.IndexOf('=');
                var name = (separator < 0 ? trimmed : trimmed[..separator]).Trim();
                if (IsAccessTokenCookieName(name))
                {
                    removedAny = true;
                    continue;
                }

                keptParts.Add(trimmed);
            }

            if (keptParts.Count > 0)
            {
                kept.Add(string.Join("; ", keptParts));
            }
        }

        return removedAny ? new StringValues(kept.ToArray()) : (StringValues?)null;
    }

    // Case-insensitive, like the lookup that reads them (request.Cookies ignores case).
    private static bool IsAccessTokenCookieName(string name)
    {
        if (string.Equals(name, AccessTokenCookie, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        const string chunkPrefix = AccessTokenCookie + "C";
        if (name.Length <= chunkPrefix.Length || !name.StartsWith(chunkPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        for (var index = chunkPrefix.Length; index < name.Length; index++)
        {
            if (!char.IsAsciiDigit(name[index]))
            {
                return false;
            }
        }

        return true;
    }

    private static string? GetChunkedCookie(HttpRequest request, string cookieName)
    {
        if (!request.Cookies.TryGetValue(cookieName, out var value) || string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (!value.StartsWith("chunks-", StringComparison.OrdinalIgnoreCase))
        {
            return value;
        }

        if (!int.TryParse(value["chunks-".Length..], out var chunkCount) || chunkCount <= 0)
        {
            return null;
        }

        var chunks = new string[chunkCount];
        for (var index = 1; index <= chunkCount; index++)
        {
            if (!request.Cookies.TryGetValue($"{cookieName}C{index}", out var chunk) || string.IsNullOrEmpty(chunk))
            {
                return null;
            }

            chunks[index - 1] = chunk;
        }

        return string.Concat(chunks);
    }
}
