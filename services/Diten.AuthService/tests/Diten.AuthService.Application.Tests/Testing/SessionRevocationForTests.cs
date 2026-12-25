using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.SessionRevocation.Services;
using Diten.AuthService.Domain.Entities;

namespace Diten.AuthService.Application.Tests.Testing;

/// <summary>
/// MOD-0360-FU02 DL-1 — in-memory doubles of the session-revocation stores, for handler tests that construct a changed
/// handler directly. The flow itself is the REAL <see cref="SessionRevocationWriter"/> over these doubles and the test's own
/// refresh-key store; the Mongo stores are tested against a real (owned) Mongo in the SessionRevocation folder.
/// </summary>
internal static class SessionRevocationForTests
{
    public static SessionRevocationWriter Writer(
        IRefreshTokenRepository refreshTokens,
        InMemoryTokenRevocations? revocations = null,
        RecordingSessionAccessAudit? audit = null,
        TimeProvider? clock = null,
        ISessionRevocationProbe? probe = null)
        => new(
            revocations ?? new InMemoryTokenRevocations(),
            refreshTokens,
            audit ?? new RecordingSessionAccessAudit(),
            probe ?? NoSessionRevocationProbe.Instance,
            clock ?? TimeProvider.System);
}

/// <summary>A refresh-key store with no live keys that records which accounts the flow ended (and with which reason).</summary>
internal sealed class EndedSessionsForTests : IRefreshTokenRepository
{
    private readonly object _gate = new();
    private readonly List<(Guid UserId, Guid TenantId, string Reason)> _ended = [];

    public IReadOnlyList<(Guid UserId, Guid TenantId, string Reason)> Ended
    {
        get { lock (_gate) return _ended.ToArray(); }
    }

    public Task<long> RevokeLiveSessionsAsync(Guid userId, Guid tenantId, string reason, CancellationToken ct)
    {
        lock (_gate) _ended.Add((userId, tenantId, reason));
        return Task.FromResult(0L);
    }

    public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct) => Task.FromResult<RefreshToken?>(null);
    public Task CreateAsync(RefreshToken refreshToken, CancellationToken ct) => throw new NotSupportedException();
    public Task UpdateAsync(RefreshToken refreshToken, CancellationToken ct) => throw new NotSupportedException();
    public Task RevokeAsync(string token, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> RevokeIfLiveAsync(string token, string reason, CancellationToken ct) => throw new NotSupportedException();
    public Task<long> RevokeAllByUserAsync(Guid userId, Guid tenantId, CancellationToken ct) => throw new NotSupportedException();
    public Task<bool> TryRotateAsync(Guid tokenId, string replacedByTokenHash, string? revokedByIp, CancellationToken ct) => throw new NotSupportedException();
}

/// <summary>The administrator who acts (or nobody), for handlers that now stamp the actor on their trail rows.</summary>
internal sealed class ActorForTests(Guid? userId) : ICurrentUserAccessor
{
    public static readonly Guid Administrator = Guid.Parse("0360f002-0000-4000-8000-0000000000ad");

    public Guid? UserId => userId;

    public static ActorForTests Admin() => new(Administrator);
}

/// <summary>The revocation records, in memory, with the store's filters (tenant, user, session, threshold, reasons).</summary>
internal sealed class InMemoryTokenRevocations : ITokenRevocationRepository
{
    private readonly object _gate = new();
    private readonly List<TokenRevocation> _records = [];

    /// <summary>When set, every write throws (the store is down).</summary>
    public Exception? FailWritesWith { get; set; }

    public IReadOnlyList<TokenRevocation> Records
    {
        get { lock (_gate) return _records.ToArray(); }
    }

    public Task CreateAsync(TokenRevocation revocation, CancellationToken ct)
    {
        if (FailWritesWith is not null) throw FailWritesWith;
        lock (_gate) _records.Add(revocation);
        return Task.CompletedTask;
    }

    public Task<TokenRevocation?> FindBlockingAsync(
        Guid tenantId, Guid userId, Guid sessionId, DateTime notBeforeAtLeastUtc, IReadOnlySet<string> ignoredReasons, CancellationToken ct)
    {
        lock (_gate)
        {
            return Task.FromResult(_records
                .Where(r => r.TenantId == tenantId && r.UserId == userId && r.NotBeforeUtc >= notBeforeAtLeastUtc
                            && (r.SessionId == null || r.SessionId == sessionId) && !ignoredReasons.Contains(r.Reason))
                .OrderByDescending(r => r.NotBeforeUtc)
                .FirstOrDefault());
        }
    }

    public Task<IReadOnlyList<TokenRevocation>> ReadFeedPageAsync(
        DateTime? sinceUtc, DateTime unexpiredAtUtc, TokenRevocationCursor? after, int limit, CancellationToken ct)
    {
        lock (_gate)
        {
            IEnumerable<TokenRevocation> rows = sinceUtc is { } since
                ? _records.Where(r => r.CreatedAtUtc >= since)
                : _records.Where(r => r.ExpiresAtUtc > unexpiredAtUtc);
            if (after is { } c)
            {
                rows = rows.Where(r => r.CreatedAtUtc > c.CreatedAtUtc || (r.CreatedAtUtc == c.CreatedAtUtc && r.Id.CompareTo(c.Id) > 0));
            }

            return Task.FromResult<IReadOnlyList<TokenRevocation>>(rows.OrderBy(r => r.CreatedAtUtc).ThenBy(r => r.Id).Take(limit).ToArray());
        }
    }
}

/// <summary>The session access history rows, in memory; create-if-absent by id like the real writer.</summary>
internal sealed class RecordingSessionAccessAudit : ISessionAccessAuditWriter
{
    private readonly object _gate = new();
    private readonly List<(string Phase, SessionAccessAuditEntry Entry)> _rows = [];

    /// <summary>When true, the attempt row cannot be written (the K2 refusal).</summary>
    public bool FailAttempts { get; set; }

    /// <summary>When true, the outcome row cannot be written (the flow's last step).</summary>
    public bool FailOutcomes { get; set; }

    public IReadOnlyList<SessionAccessAuditEntry> Attempts
    {
        get { lock (_gate) return _rows.Where(r => r.Phase == SessionRevocationAuditEvents.PhaseAttempt).Select(r => r.Entry).ToArray(); }
    }

    public IReadOnlyList<SessionAccessAuditEntry> Outcomes
    {
        get { lock (_gate) return _rows.Where(r => r.Phase == SessionRevocationAuditEvents.PhaseOutcome).Select(r => r.Entry).ToArray(); }
    }

    public Task<bool> WriteAttemptOnceAsync(SessionAccessAuditEntry attempt, CancellationToken ct)
        => Write(SessionRevocationAuditEvents.PhaseAttempt, attempt, FailAttempts);

    public Task<bool> WriteOutcomeOnceAsync(SessionAccessAuditEntry outcome, CancellationToken ct)
        => Write(SessionRevocationAuditEvents.PhaseOutcome, outcome, FailOutcomes);

    private Task<bool> Write(string phase, SessionAccessAuditEntry entry, bool fail)
    {
        if (fail) throw new SessionAccessAuditUnavailableException("The audit store is down (test).");
        lock (_gate)
        {
            if (_rows.Any(r => r.Entry.AuditId == entry.AuditId)) return Task.FromResult(false);
            _rows.Add((phase, entry));
            return Task.FromResult(true);
        }
    }
}
