using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Common.Interfaces;

/// <summary>The feed cursor: the last row of the previous page (pack §12, compound <c>(CreatedAtUtc, Id)</c>).</summary>
public readonly record struct TokenRevocationCursor(DateTime CreatedAtUtc, Guid Id);

/// <summary>
/// MOD-0360-FU02 DL-1 — the store of <see cref="TokenRevocation"/> records (collection <c>tokenRevocations</c>). Insert and
/// read only: there is no update and no delete member (a record leaves only through its TTL index, SQ-25).
/// <para>Every tenant-scoped member takes the tenant as an explicit parameter; nothing here depends on the ambient tenant
/// context (a refresh can arrive before it is resolved). The feed members are deliberately cross-tenant: the Gateway reads
/// every tenant's records through the internal endpoint.</para>
/// </summary>
public interface ITokenRevocationRepository
{
    /// <summary>Writes one record (single-document insert, no transaction — SQ-22). Failures propagate.</summary>
    Task CreateAsync(TokenRevocation revocation, CancellationToken ct);

    /// <summary>
    /// The newest live record of <paramref name="userId"/> in <paramref name="tenantId"/> that ends a token of
    /// <paramref name="sessionId"/>: user-level (no session) or this session's, with <c>NotBeforeUtc ≥
    /// <paramref name="notBeforeAtLeastUtc"/></c>, and a reason outside <paramref name="ignoredReasons"/>. Null when none.
    /// </summary>
    Task<TokenRevocation?> FindBlockingAsync(
        Guid tenantId,
        Guid userId,
        Guid sessionId,
        DateTime notBeforeAtLeastUtc,
        IReadOnlySet<string> ignoredReasons,
        CancellationToken ct);

    /// <summary>
    /// One page of the feed, ordered by <c>(CreatedAtUtc, Id)</c> ascending and starting strictly after
    /// <paramref name="after"/>: every record with <c>CreatedAtUtc ≥ <paramref name="sinceUtc"/></c> when it is given,
    /// otherwise every record with <c>ExpiresAtUtc &gt; <paramref name="unexpiredAtUtc"/></c>.
    /// </summary>
    Task<IReadOnlyList<TokenRevocation>> ReadFeedPageAsync(
        DateTime? sinceUtc,
        DateTime unexpiredAtUtc,
        TokenRevocationCursor? after,
        int limit,
        CancellationToken ct);
}
