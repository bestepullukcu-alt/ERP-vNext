using System.Security.Cryptography;
using System.Text;
using Diten.AuthService.Api.Controllers.Common;
using Diten.AuthService.Application.Features.SessionRevocation.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Diten.AuthService.Api.Controllers;

/// <summary>
/// MOD-0360-FU02 DL-1 (AC-6, AC-44; SQ-5) — the internal revocation feed the Gateway polls (DL-2). It is guarded by its OWN
/// key, <c>TokenRevocationFeed:ApiKey</c>, sent in <see cref="FeedKeyHeader"/>: not the shared internal key of the other
/// <c>/internal/*</c> routes, and never a user token. An empty or missing configured key answers 401 to every call (no
/// default value exists). The comparison is constant-time; the key is never logged. <c>/internal</c> is not routed by the
/// Gateway.
///
/// <para>Each record carries only <c>id</c>, <c>tenantId</c>, <c>userId</c>, <c>sessionId</c>, <c>notBeforeUtc</c> and
/// <c>createdAtUtc</c>; the envelope carries only <c>items</c> and <c>nextAfter</c> (empty on the last page).</para>
/// </summary>
[Route("internal/token-revocations")]
public sealed class InternalTokenRevocationsController : CustomBaseController
{
    public const string FeedKeyHeader = "X-Token-Revocation-Feed-Key";
    public const string FeedKeySetting = "TokenRevocationFeed:ApiKey";

    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public InternalTokenRevocationsController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? since,
        [FromQuery] bool all,
        [FromQuery] string? after,
        [FromQuery] int? limit,
        CancellationToken ct)
    {
        if (!FeedKeyMatches(Request.Headers[FeedKeyHeader].FirstOrDefault()))
        {
            return Unauthorized(new { message = "internal authentication failed" });
        }

        var result = await _mediator.Send(new GetTokenRevocationsQuery(since, all, after, limit), ct);
        return result.IsSuccessful && result.Data is not null
            ? Ok(result.Data)
            : CreateActionResultInstance(result);
    }

    private bool FeedKeyMatches(string? presented)
    {
        var configured = _configuration[FeedKeySetting];
        if (string.IsNullOrWhiteSpace(configured) || string.IsNullOrEmpty(presented))
        {
            return false;
        }

        // Fixed-length digests: the comparison takes the same time whatever the presented key's length or content.
        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(configured));
        var actual = SHA256.HashData(Encoding.UTF8.GetBytes(presented));
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}
