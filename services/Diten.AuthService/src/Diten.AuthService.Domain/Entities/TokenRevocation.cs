namespace Diten.AuthService.Domain.Entities;

/// <summary>
/// MOD-0360-FU02 (pack §4) — "every token of this user (or of this one session) issued before <see cref="NotBeforeUtc"/> is
/// no longer valid". Written by Auth when it ends a tenant user's sessions; read by the Gateway through the internal feed
/// (<c>GET /internal/token-revocations</c>) and by Auth's own issued-session guard.
/// <para>A record lives as long as the longest tenant access token can (1440 min) plus 30 s tolerance and is then removed by
/// the TTL index on <see cref="ExpiresAtUtc"/> — the named exception to soft delete (SQ-25, AC-50). Its audit trail
/// (<c>authAuditLogs</c>) is never removed.</para>
/// </summary>
public sealed class TokenRevocation : EntityBase
{
    /// <summary>The longest tenant access token lifetime (minutes) plus the tolerance: how long a record matters.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(1440) + TimeSpan.FromSeconds(30);

    private TokenRevocation() { }

    private TokenRevocation(Guid tenantId, Guid userId, Guid? sessionId, string reason, DateTime notBeforeUtc, string createdBy)
    {
        TenantId = tenantId;
        UserId = userId;
        SessionId = sessionId;
        Reason = reason;
        NotBeforeUtc = notBeforeUtc;
        CreatedAtUtc = notBeforeUtc;
        ExpiresAtUtc = notBeforeUtc + Lifetime;
        CreatedAt = new DateTimeOffset(notBeforeUtc, TimeSpan.Zero);
        CreatedBy = createdBy;
    }

    public Guid UserId { get; private set; }

    /// <summary>Set → only that session's tokens (<c>sid</c>); null → every token of the user issued before the record.</summary>
    public Guid? SessionId { get; private set; }

    /// <summary>Auth's clock at the write, rounded UP to the millisecond the store keeps (never earlier than the write).</summary>
    public DateTime NotBeforeUtc { get; private set; }

    /// <summary>One of the closed set (pack §4). Never carried by the feed.</summary>
    public string Reason { get; private set; } = string.Empty;

    /// <summary>The feed cursor's first half (with <see cref="EntityBase"/> Id). Equal to <see cref="NotBeforeUtc"/>.</summary>
    public DateTime CreatedAtUtc { get; private set; }

    /// <summary><see cref="NotBeforeUtc"/> + 24 h 30 s; the TTL index removes the record after it.</summary>
    public DateTime ExpiresAtUtc { get; private set; }

    /// <param name="allowedReasons">The closed reason set (the Application layer owns it).</param>
    public static TokenRevocation Create(
        Guid tenantId,
        Guid userId,
        Guid? sessionId,
        string reason,
        DateTime nowUtc,
        string? createdBy,
        IReadOnlySet<string> allowedReasons)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("A tenant is required.", nameof(tenantId));
        if (userId == Guid.Empty) throw new ArgumentException("A user is required.", nameof(userId));
        if (sessionId == Guid.Empty) throw new ArgumentException("A session id, when given, cannot be empty.", nameof(sessionId));
        ArgumentNullException.ThrowIfNull(allowedReasons);
        if (reason is null || !allowedReasons.Contains(reason))
        {
            throw new ArgumentException("The reason is not one of the closed set.", nameof(reason));
        }

        return new TokenRevocation(tenantId, userId, sessionId, reason, RoundUpToMillisecond(nowUtc), createdBy ?? string.Empty);
    }

    /// <summary>The store keeps milliseconds; rounding up keeps the record's instant at or after the real write (safe side).</summary>
    public static DateTime RoundUpToMillisecond(DateTime value)
    {
        var utc = value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value.ToUniversalTime(), DateTimeKind.Utc);
        var remainder = utc.Ticks % TimeSpan.TicksPerMillisecond;
        return remainder == 0 ? utc : new DateTime(utc.Ticks - remainder + TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);
    }
}
