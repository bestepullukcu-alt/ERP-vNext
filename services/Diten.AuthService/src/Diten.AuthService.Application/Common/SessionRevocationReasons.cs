namespace Diten.AuthService.Application.Common;

/// <summary>
/// BL-529 FIX3 — the <c>RevokedReason</c>s that mean "this session ended because the password changed". A token revoked
/// for one of them that is presented again is a stale tab, not a stolen token: it gets 401 and nothing else (the reuse
/// detection that ends every other session is for "rotated" and the rest).
/// <para>MOD-0360-FU02 DL-1 (AC-33) — the set is widened to every reason an administrator, a lifecycle door or the owner
/// ends a session for: <see cref="NotTheft"/>. Only <c>rotated</c> (and a token revoked without a reason, or for a
/// reason outside the set) is still a theft signal. The ten <see cref="Recorded"/> reasons are the closed set a
/// <c>TokenRevocation</c> record may carry (pack §4); <see cref="PasswordChanged"/> is a refresh-token reason only.</para>
/// </summary>
public static class SessionRevocationReasons
{
    /// <summary>An administrator reset the password (AdminPasswordReset).</summary>
    public const string AdminReset = "admin-reset";

    /// <summary>The owner changed or set the password, or a session issued against the old one was caught afterwards.</summary>
    public const string PasswordChanged = "password-changed";

    /// <summary>MOD-0360-FU02 — an administrator switched the account off (list switch or edit form).</summary>
    public const string Deactivated = "deactivated";

    /// <summary>MOD-0360-FU02 — an administrator deleted the account.</summary>
    public const string Deleted = "deleted";

    /// <summary>MOD-0360-FU02 (DL-3) — the owner set a new password through a self-service reset link.</summary>
    public const string PasswordReset = "password-reset";

    /// <summary>MOD-0360-FU02 — a role was taken from the user.</summary>
    public const string RoleRevoked = "role-revoked";

    /// <summary>MOD-0360-FU02 — a permission was taken from a role the user holds.</summary>
    public const string PermissionRevoked = "permission-revoked";

    /// <summary>MOD-0360-FU02 (DL-4) — the owner ended one of their sessions.</summary>
    public const string UserRevoked = "user-revoked";

    /// <summary>MOD-0360-FU02 (DL-4) — the owner ended all of their sessions.</summary>
    public const string UserRevokedAll = "user-revoked-all";

    /// <summary>MOD-0360-FU02 (DL-4) — an administrator ended the user's sessions.</summary>
    public const string AdminRevoked = "admin-revoked";

    /// <summary>MOD-0360-FU02 (DL-4) — the owner signed out.</summary>
    public const string Logout = "logout";

    /// <summary>The closed set a <c>TokenRevocation</c> record carries (pack §4 <c>Reason</c>).</summary>
    public static readonly IReadOnlySet<string> Recorded = new HashSet<string>(StringComparer.Ordinal)
    {
        Deactivated, Deleted, PasswordReset, AdminReset, RoleRevoked, PermissionRevoked, UserRevoked, UserRevokedAll, AdminRevoked, Logout
    };

    /// <summary>
    /// The record reasons the issued-session guard does NOT act on: a password reason's race is closed by the password-hash
    /// check (the session is bound to the hash it read), so the first sign-in with the new password is not refused (R3-2).
    /// </summary>
    public static readonly IReadOnlySet<string> CoveredByPasswordCheck = new HashSet<string>(StringComparer.Ordinal)
    {
        PasswordReset, AdminReset
    };

    /// <summary>AC-33 — a token revoked for one of these and presented again is refused (401 AUTH_SESSION_ENDED) and nothing
    /// else happens. <c>rotated</c> is not here: its reuse still ends every session of the user.</summary>
    public static readonly IReadOnlySet<string> NotTheft = new HashSet<string>(Recorded, StringComparer.Ordinal)
    {
        PasswordChanged
    };

    public static bool EndedByPasswordChange(string? reason)
        => string.Equals(reason, AdminReset, StringComparison.Ordinal)
           || string.Equals(reason, PasswordChanged, StringComparison.Ordinal);

    /// <summary>AC-33 — whether a revoked token presented again is a stale tab (true) rather than a theft signal.</summary>
    public static bool IsNotTheft(string? reason) => reason is not null && NotTheft.Contains(reason);
}
