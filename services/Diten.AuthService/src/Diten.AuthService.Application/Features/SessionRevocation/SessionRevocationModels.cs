using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;

namespace Diten.AuthService.Application.Features.SessionRevocation;

/// <summary>MOD-0360-FU02 §21 — the names the session access history (trail <c>auth-oturum-erisim-gecmisi</c>) writes.</summary>
public static class SessionRevocationAuditEvents
{
    /// <summary>The event of every row of the trail: the attempt (before any write) and its outcome (reason, ended keys).</summary>
    public const string SessionsRevoked = "auth.user.sessions-revoked";

    /// <summary>The meta-audit request type of a read of the access history (central log, <c>IsMetaAudit</c>).</summary>
    public const string AccessHistoryReadRequestType = "auth.user.access-history-read";

    public const string PhaseAttempt = "attempt";
    public const string PhaseOutcome = "outcome";

    public const string UserEntityType = "User";
    public const string RolePermissionEntityType = "RolePermission";

    /// <summary>The attempt row of a command that ends the sessions of one account (pack §21). Ids, reason and command only.</summary>
    public static SessionAccessAuditEntry UserAttempt(Guid attemptId, Guid tenantId, Guid? actorUserId, Guid userId, string reason, string command) =>
        new(attemptId, attemptId, SessionsRevoked, tenantId, actorUserId, UserEntityType, userId, [userId],
            new Dictionary<string, object?> { ["command"] = command, ["reason"] = reason });

    /// <summary>The attempt row of a permission revoke: about the role, shown in the history of every visible holder.</summary>
    public static SessionAccessAuditEntry RolePermissionAttempt(
        Guid attemptId, Guid tenantId, Guid? actorUserId, Guid roleId, Guid permissionId, IReadOnlyCollection<Guid> holders, string command) =>
        new(attemptId, attemptId, SessionsRevoked, tenantId, actorUserId, RolePermissionEntityType, roleId, holders.Distinct().ToArray(),
            new Dictionary<string, object?>
            {
                ["command"] = command,
                ["reason"] = SessionRevocationReasons.PermissionRevoked,
                ["roleId"] = roleId,
                ["permissionId"] = permissionId,
                ["holders"] = holders.Count
            });
}

/// <summary>The command names the trail's rows carry (<c>details.command</c>).</summary>
public static class SessionRevocationCommands
{
    public const string SetUserActiveStatus = "SetUserActiveStatusCommand";
    public const string UpdateUser = "UpdateUserCommand";
    public const string DeleteUser = "DeleteUserCommand";
    public const string RevokeRole = "RevokeRoleCommand";
    public const string RevokePermission = "RevokePermissionCommand";
    public const string AdminResetPassword = "AdminResetPasswordCommand";
}

/// <summary>
/// The answers of the changed commands when a step of the sequential flow fails (pack §13 DL-1). Technical English beside
/// no new code: the Web falls back to the message (no new user-visible text in DL-1).
/// </summary>
public static class SessionRevocationRefusals
{
    /// <summary>The attempt row or an opening record could not be written: nothing of the command was changed.</summary>
    public static Response<T> NothingChanged<T>() =>
        Response<T>.Fail("The change could not be recorded safely; nothing was changed. Try again.", 503);

    /// <summary>The business write or a step after it failed: what was written stands, on the safe side; a retry finishes it.</summary>
    public static Response<T> Incomplete<T>() =>
        Response<T>.Fail("The change could not be completed safely. Try again.", 503);
}

/// <summary>The revocation store (or the audit store behind it) could not take a step. The command answers 503.</summary>
public sealed class SessionRevocationUnavailableException : Exception
{
    public SessionRevocationUnavailableException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

/// <summary>What a command asks the revocation flow to do: end the sessions of <see cref="UserIds"/> for <see cref="Reason"/>.</summary>
/// <param name="AttemptId">The id of the attempt row the command already wrote (its own <c>ISessionAccessAuditWriter</c> field).</param>
public sealed record SessionRevocationStart(
    Guid AttemptId,
    Guid TenantId,
    Guid? ActorUserId,
    string Reason,
    string Command,
    IReadOnlyCollection<Guid> UserIds);

/// <summary>One run of the flow: the accounts whose opening record is written, and the keys ended so far per account.</summary>
public sealed class SessionRevocationRun
{
    private readonly List<Guid> _users = [];
    private readonly Dictionary<Guid, long> _ended = [];

    internal SessionRevocationRun(SessionRevocationStart start) => Start = start;

    public SessionRevocationStart Start { get; }

    /// <summary>The accounts with an opening record, in the order they were opened.</summary>
    public IReadOnlyList<Guid> Users => _users;

    /// <summary>Live refresh keys ended per account (the key revocation and the second scan together).</summary>
    public IReadOnlyDictionary<Guid, long> Ended => _ended;

    public long TotalEnded => _ended.Values.Sum();

    internal bool Has(Guid userId) => _users.Contains(userId);

    internal void Opened(Guid userId)
    {
        _users.Add(userId);
        _ended[userId] = 0;
    }

    /// <summary>Counts keys a caller ended itself with the run's reason (AdminPasswordReset ends them in its own step).</summary>
    public void CountEnded(Guid userId, long keys)
    {
        if (!_ended.ContainsKey(userId)) throw new InvalidOperationException("The account has no opening record in this run.");
        _ended[userId] += keys;
    }
}

/// <summary>
/// MOD-0360-FU02 DL-1 — THE SEQUENTIAL WRITE of a revocation (SQ-22, no transaction; pack §21 "Deneme satırının yeri (r6)").
/// The command writes the attempt row itself, through its own <see cref="ISessionAccessAuditWriter"/> field, and hands the
/// attempt id here. The order: opening record → [the business write, in the caller] → the live refresh keys ended with the
/// reason → closing record → second key scan → outcome row. Each step falls to the safe side (pack §13): a failure before
/// the business write changes nothing of the command; one after it leaves records that end more, never less.
/// </summary>
public interface ISessionRevocationWriter
{
    /// <summary>Writes a user-level opening record per account (before the business write).</summary>
    /// <exception cref="SessionRevocationUnavailableException">A record could not be written.</exception>
    Task<SessionRevocationRun> OpenAsync(SessionRevocationStart start, CancellationToken ct);

    /// <summary>F-2 — opening records for accounts found after the business write (the run's union grows).</summary>
    /// <exception cref="SessionRevocationUnavailableException">A record could not be written.</exception>
    Task OpenMoreAsync(SessionRevocationRun run, IReadOnlyCollection<Guid> userIds, CancellationToken ct);

    /// <summary>After the business write: every opened account's live keys ended with the reason, then <see cref="CloseAsync"/>.</summary>
    /// <exception cref="SessionRevocationUnavailableException">A step could not be written.</exception>
    Task<long> EndSessionsAndCloseAsync(SessionRevocationRun run, CancellationToken ct);

    /// <summary>Closing record per account → second key scan → outcome row per account. For a caller that ended the keys itself.</summary>
    /// <exception cref="SessionRevocationUnavailableException">A step could not be written.</exception>
    Task<long> CloseAsync(SessionRevocationRun run, CancellationToken ct);
}

/// <summary>The points of the sequential flow and of the token issuers where a test can stop the clock of the world.</summary>
public enum SessionRevocationProbePoint
{
    /// <summary>The revocation flow wrote its opening record(s) and returns to the caller (the business write comes next).</summary>
    AfterOpeningRecord,

    /// <summary>The revocation flow is about to end the live keys (the business write is done).</summary>
    BeforeKeyRevocation,

    /// <summary>The revocation flow is about to write its closing record(s) (the keys are ended).</summary>
    BeforeClosingRecord,

    /// <summary>The revocation flow is about to run its second key scan (the closing records are written).</summary>
    BeforeSecondScan,

    /// <summary>A token issuer read and checked the account and is about to mint (sign-in, MFA, refresh, forced change).</summary>
    IssuerAfterAccountRead,

    /// <summary>A refresh rotated the presented key and has not yet written the new one (AC-43).</summary>
    IssuerAfterRotation,

    /// <summary>A token issuer wrote its new key and is about to run the issued-session guard.</summary>
    IssuerBeforeGuard,

    /// <summary>F-2 — a permission revoke read the role's holders and opened their records; the grant is removed next (the
    /// probe's user id is the role id).</summary>
    PermissionRevokeBeforeDelete
}

/// <summary>
/// TEST HOOK (AC-34, AC-43 race vectors). Production registers <see cref="NoSessionRevocationProbe"/>, which does nothing;
/// nothing in configuration or in a request can replace it — only a test host's own service registration. The name and the
/// member deliberately carry no writer verb: a probe changes no state.
/// </summary>
public interface ISessionRevocationProbe
{
    Task ReachedAsync(SessionRevocationProbePoint point, Guid tenantId, Guid userId, CancellationToken ct);
}

/// <summary>The production probe: returns at once.</summary>
public sealed class NoSessionRevocationProbe : ISessionRevocationProbe
{
    public static readonly NoSessionRevocationProbe Instance = new();

    public Task ReachedAsync(SessionRevocationProbePoint point, Guid tenantId, Guid userId, CancellationToken ct) => Task.CompletedTask;
}

/// <summary>One record of the internal feed (AC-6): these six fields and nothing else — no reason, no e-mail, no name.</summary>
public sealed record TokenRevocationFeedItem(
    Guid Id,
    Guid TenantId,
    Guid UserId,
    Guid? SessionId,
    DateTime NotBeforeUtc,
    DateTime CreatedAtUtc);

/// <summary>One page of the internal feed: the records and the opaque cursor of the next page (empty on the last page).</summary>
public sealed record TokenRevocationFeedPage(IReadOnlyList<TokenRevocationFeedItem> Items, string? NextAfter);

/// <summary>Rules of the internal feed (pack §12).</summary>
public static class TokenRevocationFeedRules
{
    public const int DefaultLimit = 1000;
    public const int MaxLimit = 5000;
}

/// <summary>One attempt in a user's access history, oldest first; an attempt with no outcome row is <c>Unresolved</c>.</summary>
public sealed record UserAccessHistoryEntryDto(
    Guid AttemptId,
    string EventName,
    Guid? ActorUserId,
    DateTimeOffset AttemptedAt,
    string Outcome,
    DateTimeOffset? ResolvedAt,
    IReadOnlyDictionary<string, object?> Details,
    IReadOnlyList<UserAccessHistoryRowDto> Results);

public sealed record UserAccessHistoryRowDto(
    Guid AuditId,
    string EventName,
    string Phase,
    string EntityType,
    Guid EntityId,
    DateTimeOffset OccurredAt,
    IReadOnlyDictionary<string, object?> Details);

public static class UserAccessHistoryOutcomes
{
    public const string Succeeded = "Succeeded";
    public const string Unresolved = "Unresolved";
}

/// <summary>
/// MOD-0360-FU02 DL-1 — what <c>AdminPasswordReset.ResetAsync</c> needs to close a revocation run its caller opened (the
/// attempt row and the opening record written before the reset's first conditional write). Only the users-screen reset
/// passes one; the other reset paths pass nothing and behave as before.
/// </summary>
public sealed record AdminResetSessionRevocation(ISessionRevocationWriter Writer, SessionRevocationRun Run);
