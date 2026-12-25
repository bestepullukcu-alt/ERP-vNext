using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;

namespace Diten.AuthService.Application.Features.Auth.Services;

/// <summary>
/// BL-529 — A SESSION IS ISSUED ONLY AGAINST THE PASSWORD IT WAS CHECKED AGAINST. A sign-in or a refresh reads the account,
/// checks it, and only then writes the new refresh token; an administrator's reset (or any password change) that ends
/// every session can fall between the two — it revokes what exists, and the token written a moment later would live on.
/// So after the new token is written the account is read AGAIN: if its password hash is no longer the one read at the
/// start, the new token is revoked at once and the caller answers 401.
/// <para>Not the security stamp (that is separate work): an access token already issued still runs to its expiry.</para>
/// <para>MOD-0360-FU02 DL-1 — the TENANT overload (<see cref="StillValidAsync(IUserRepository, IRefreshTokenRepository,
/// ITokenRevocationRepository, TenantSessionIssue, CancellationToken)"/>) also refuses when the account is no longer active
/// or no longer exists, and when a revocation record of the user (or of this session) was written since the handler started
/// (less 5 s for clock skew between Auth instances). The platform callers keep the password-only overload.</para>
/// </summary>
public static class IssuedSessionGuard
{
    /// <summary>The clock skew tolerated between Auth instances (pack §5: <c>NotBeforeUtc ≥ handler start − 5 s</c>).</summary>
    public static readonly TimeSpan RecordWindow = TimeSpan.FromSeconds(5);

    public static async Task<bool> StillValidAsync(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        Guid userId,
        Guid tenantId,
        string passwordHashAtRead,
        string issuedRefreshToken,
        CancellationToken ct)
    {
        var current = await users.GetByIdAndTenantAsync(userId, tenantId, ct);
        if (current is not null && string.Equals(current.PasswordHash, passwordHashAtRead, StringComparison.Ordinal))
        {
            return true;
        }

        // FIX3 — conditional (only if still live) and with its own reason: a sweep that ended the token first keeps its
        // time and its "admin-reset".
        await refreshTokens.RevokeIfLiveAsync(issuedRefreshToken, Common.SessionRevocationReasons.PasswordChanged, ct);
        return false;
    }

    /// <summary>
    /// MOD-0360-FU02 DL-1 (AC-34, AC-43, AC-46) — the tenant issuers' guard, run after the new refresh key is written.
    /// Refuses (and ends the new key, only if still live) when:
    /// <list type="number">
    /// <item>the account is gone or switched off (<see cref="IssuedSessionVerdict.AccountEnded"/>);</item>
    /// <item>its password hash is not the one the issuer read (<see cref="IssuedSessionVerdict.PasswordChanged"/>, BL-529);</item>
    /// <item>a user-level record, or one of this session, with <c>NotBeforeUtc ≥ handler start − 5 s</c> exists — the password
    /// reasons excepted, whose race the hash check closes (<see cref="IssuedSessionVerdict.Revoked"/>). A refused refresh
    /// rewrites the <c>rotated</c> reason of the key it rotated with the record's reason, so presenting that key again is not
    /// read as theft (r3 bilgi 1).</item>
    /// </list>
    /// </summary>
    public static async Task<IssuedSessionVerdict> StillValidAsync(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        ITokenRevocationRepository revocations,
        TenantSessionIssue issue,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(issue);

        var (verdict, reason) = await JudgeAsync(users, revocations, issue, ct);
        if (verdict == IssuedSessionVerdict.Valid)
        {
            return verdict;
        }

        // Conditional (only if still live): a sweep that ended the new key first keeps its own time and reason.
        await refreshTokens.RevokeIfLiveAsync(issue.IssuedRefreshToken, reason, ct);

        if (verdict == IssuedSessionVerdict.Revoked && issue.RotatedFromRefreshToken is { } rotatedFrom)
        {
            // The key this refresh rotated is "rotated" now; its reuse would end every session of the user (theft). It was
            // ended by the record, not by a thief: it carries the record's reason (needs the tenant context — the refresh
            // handler sets it to the token's own tenant before it gets here).
            var rotated = await refreshTokens.GetByTokenAsync(rotatedFrom, ct);
            if (rotated is { RevokedAt: not null } && !SessionRevocationReasons.IsNotTheft(rotated.RevokedReason))
            {
                rotated.Revoke(rotated.ReplacedByTokenHash, rotated.RevokedByIp, reason);
                await refreshTokens.UpdateAsync(rotated, ct);
            }
        }

        return verdict;
    }

    private static async Task<(IssuedSessionVerdict Verdict, string Reason)> JudgeAsync(
        IUserRepository users,
        ITokenRevocationRepository revocations,
        TenantSessionIssue issue,
        CancellationToken ct)
    {
        var current = await users.GetByIdAndTenantAsync(issue.UserId, issue.TenantId, ct);
        if (current is null)
        {
            return (IssuedSessionVerdict.AccountEnded, SessionRevocationReasons.Deleted);
        }

        if (!current.IsActive)
        {
            return (IssuedSessionVerdict.AccountEnded, SessionRevocationReasons.Deactivated);
        }

        if (!string.Equals(current.PasswordHash, issue.PasswordHashAtRead, StringComparison.Ordinal))
        {
            return (IssuedSessionVerdict.PasswordChanged, SessionRevocationReasons.PasswordChanged);
        }

        var record = await revocations.FindBlockingAsync(
            issue.TenantId,
            issue.UserId,
            issue.SessionId,
            issue.HandlerStartedUtc - RecordWindow,
            SessionRevocationReasons.CoveredByPasswordCheck,
            ct);
        return record is null
            ? (IssuedSessionVerdict.Valid, string.Empty)
            : (IssuedSessionVerdict.Revoked, record.Reason);
    }
}

/// <summary>What a tenant issuer just did, as the guard needs it.</summary>
/// <param name="SessionId">The session of the new key (<c>RefreshToken.SessionId</c>, the access token's <c>sid</c>).</param>
/// <param name="HandlerStartedUtc">The issuer's clock when its handler started.</param>
/// <param name="RotatedFromRefreshToken">A refresh only: the presented (now rotated) key, to rewrite its reason on a record refusal.</param>
public sealed record TenantSessionIssue(
    Guid UserId,
    Guid TenantId,
    Guid SessionId,
    string PasswordHashAtRead,
    string IssuedRefreshToken,
    DateTime HandlerStartedUtc,
    string? RotatedFromRefreshToken = null);

public enum IssuedSessionVerdict
{
    Valid,

    /// <summary>The account is deleted or switched off.</summary>
    AccountEnded,

    /// <summary>The password changed since the issuer read the account (BL-529).</summary>
    PasswordChanged,

    /// <summary>A revocation record of the user (or of this session) was written since the issuer started.</summary>
    Revoked
}
