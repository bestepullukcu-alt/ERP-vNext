using System.Globalization;
using System.Text;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using MediatR;

namespace Diten.AuthService.Application.Features.SessionRevocation.Queries;

/// <summary>
/// MOD-0360-FU02 DL-1 (AC-6, AC-44; pack §12) — one page of the internal revocation feed the Gateway polls. Exactly one of
/// <paramref name="Since"/> (ISO-8601 UTC: every record created at or after it) and <paramref name="All"/> (every record
/// that has not expired); <paramref name="After"/> is the opaque cursor of the previous page; <paramref name="Limit"/>
/// 1–5000, default 1000. The caller (the controller) has already checked the feed key.
/// </summary>
public sealed record GetTokenRevocationsQuery(string? Since, bool All, string? After, int? Limit)
    : IRequest<Response<TokenRevocationFeedPage>>;

public sealed class GetTokenRevocationsQueryHandler : IRequestHandler<GetTokenRevocationsQuery, Response<TokenRevocationFeedPage>>
{
    private readonly ITokenRevocationRepository _revocations;
    private readonly TimeProvider _clock;

    public GetTokenRevocationsQueryHandler(ITokenRevocationRepository revocations, TimeProvider clock)
    {
        _revocations = revocations;
        _clock = clock;
    }

    public async Task<Response<TokenRevocationFeedPage>> Handle(GetTokenRevocationsQuery request, CancellationToken ct)
    {
        var hasSince = !string.IsNullOrWhiteSpace(request.Since);
        if (hasSince == request.All)
        {
            return Response<TokenRevocationFeedPage>.Fail("Give exactly one of 'since' and 'all=true'.", 400);
        }

        DateTime? since = null;
        if (hasSince)
        {
            if (!DateTimeOffset.TryParse(request.Since, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsed))
            {
                return Response<TokenRevocationFeedPage>.Fail("'since' is not an ISO-8601 UTC time.", 400);
            }

            since = parsed.UtcDateTime;
        }

        var limit = request.Limit ?? TokenRevocationFeedRules.DefaultLimit;
        if (limit < 1 || limit > TokenRevocationFeedRules.MaxLimit)
        {
            return Response<TokenRevocationFeedPage>.Fail("'limit' must be between 1 and 5000.", 400);
        }

        TokenRevocationCursor? after = null;
        if (!string.IsNullOrEmpty(request.After))
        {
            if (!TokenRevocationFeedCursor.TryDecode(request.After, out var cursor))
            {
                return Response<TokenRevocationFeedPage>.Fail("'after' is not a cursor of this feed.", 400);
            }

            after = cursor;
        }

        // One more than the page: tells whether a next page exists without a second read.
        var rows = await _revocations.ReadFeedPageAsync(since, _clock.GetUtcNow().UtcDateTime, after, limit + 1, ct);
        var page = rows.Take(limit).ToArray();
        var nextAfter = rows.Count > limit
            ? TokenRevocationFeedCursor.Encode(new TokenRevocationCursor(page[^1].CreatedAtUtc, page[^1].Id))
            : null;

        return Response<TokenRevocationFeedPage>.Success(new TokenRevocationFeedPage(
            page.Select(row => new TokenRevocationFeedItem(row.Id, row.TenantId, row.UserId, row.SessionId, row.NotBeforeUtc, row.CreatedAtUtc)).ToArray(),
            nextAfter));
    }
}

/// <summary>The feed's opaque cursor: base64url of "<c>ticks:id</c>" of the last record of a page.</summary>
public static class TokenRevocationFeedCursor
{
    public static string Encode(TokenRevocationCursor cursor)
    {
        var text = string.Create(CultureInfo.InvariantCulture, $"{cursor.CreatedAtUtc.Ticks}:{cursor.Id:N}");
        return Convert.ToBase64String(Encoding.ASCII.GetBytes(text)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static bool TryDecode(string value, out TokenRevocationCursor cursor)
    {
        cursor = default;
        if (value.Length > 128) return false;
        var base64 = value.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + ((4 - base64.Length % 4) % 4), '=');
        var bytes = new byte[base64.Length];
        if (!Convert.TryFromBase64String(base64, bytes, out var written)) return false;

        var parts = Encoding.ASCII.GetString(bytes, 0, written).Split(':');
        if (parts.Length != 2
            || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var ticks)
            || ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks
            || !Guid.TryParseExact(parts[1], "N", out var id))
        {
            return false;
        }

        cursor = new TokenRevocationCursor(new DateTime(ticks, DateTimeKind.Utc), id);
        return true;
    }
}
