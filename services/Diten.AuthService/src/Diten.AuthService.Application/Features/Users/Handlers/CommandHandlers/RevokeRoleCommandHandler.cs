using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.Users.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Users.Handlers.CommandHandlers;

public sealed class RevokeRoleCommandHandler : IRequestHandler<RevokeRoleCommand, Response<NoContent>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRoleAssignmentVersionService _versionService;
    private readonly ITenantContext _tenantContext;
    private readonly IUserAuditRecorder _userAudit;
    private readonly IRecoveryCapabilityGuard _recoveryGuard;
    private readonly ICurrentUserAccessor _currentUser;
    private readonly ISessionAccessAuditWriter _sessionAudit;
    private readonly ISessionRevocationWriter _sessionRevocations;
    private readonly ILogger<RevokeRoleCommandHandler> _logger;

    public RevokeRoleCommandHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUserRoleRepository userRoleRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IRoleAssignmentVersionService versionService,
        ITenantContext tenantContext,
        IUserAuditRecorder userAudit,
        IRecoveryCapabilityGuard recoveryGuard,
        ILogger<RevokeRoleCommandHandler> logger,
        ICurrentUserAccessor currentUser,
        ISessionAccessAuditWriter sessionAudit,
        ISessionRevocationWriter sessionRevocations)
    {
        _currentUser = currentUser;
        _sessionAudit = sessionAudit;
        _sessionRevocations = sessionRevocations;
        _recoveryGuard = recoveryGuard;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userRoleRepository = userRoleRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _versionService = versionService;
        _tenantContext = tenantContext;
        _userAudit = userAudit;
        _logger = logger;
    }

    public async Task<Response<NoContent>> Handle(RevokeRoleCommand request, CancellationToken ct)
    {
        // BL-521 FIX6 item 13 (D') — the user is asked for FIRST, as the assignment does. Before, a revoke answered 204 for any
        // id — a user that does not exist included — and closed the user's refresh path; a tenant actor could therefore strip
        // the roles of, and end the sessions of, an account it cannot see. Now an id that is not a user of this tenant — and,
        // for a tenant actor, a platform account (the repository does not show one) — is 404 like any absent user, so the answer
        // cannot tell the two apart.
        var user = await _userRepository.GetByIdAndTenantAsync(request.UserId, _tenantContext.TenantId, ct);
        if (user is null)
        {
            return RoleErrorCodes.Refuse<NoContent>(RoleErrorCodes.UserRoleUserNotFound, "User not found.", 404);
        }

        // FIX-USERROLE-REVOKE-SYSTEMROLE — no system-role block: removing a user↔role assignment only NARROWS
        // the user's effective permissions (no escalation), and AssignRoleCommandHandler is itself unguarded, so
        // the revoke must be symmetric. The role is still loaded for the audit's roleName below.
        var role = await _roleRepository.GetByIdAndTenantAsync(request.RoleId, _tenantContext.TenantId, ct);

        // WP-USERS-ROLES-SMALL-02 — a revoke only narrows, but it can narrow the tenant's last ACTIVE holder of
        // auth.users.create to nothing. Refused before the assignment, the version and the sessions are touched.
        if (await _recoveryGuard.WouldLeaveNoActiveHolderAsync(
                _tenantContext.TenantId, new RecoveryCapabilityChange.RevokeUserRole(request.UserId, request.RoleId), ct))
        {
            return RoleErrorCodes.Refuse<NoContent>(RoleErrorCodes.UserRoleRevokeLastSteward,
                "Removing this role would leave the tenant with no active account that can create users.", 409);
        }

        // MOD-0360-FU02 DL-1 (AC-13, SQ-6, R4-2) — the attempt row (this handler's own field, K2: before any write;
        // unwritable → 503) and the opening "role-revoked" record come BEFORE the assignment is removed: a failure there
        // leaves the role, the version and the sessions as they were.
        var tenantId = _tenantContext.TenantId;
        var attemptId = Guid.NewGuid();
        SessionRevocationRun revocation;
        try
        {
            await _sessionAudit.WriteAttemptOnceAsync(
                SessionRevocationAuditEvents.UserAttempt(attemptId, tenantId, _currentUser.UserId, request.UserId,
                    SessionRevocationReasons.RoleRevoked, SessionRevocationCommands.RevokeRole), ct);
            revocation = await _sessionRevocations.OpenAsync(new SessionRevocationStart(
                attemptId, tenantId, _currentUser.UserId, SessionRevocationReasons.RoleRevoked, SessionRevocationCommands.RevokeRole, [request.UserId]), ct);
        }
        catch (Exception exception) when (exception is SessionAccessAuditUnavailableException or SessionRevocationUnavailableException)
        {
            _logger.LogWarning(exception, "Role revoke refused before any write: the revocation could not be recorded. UserId={UserId}", request.UserId);
            return SessionRevocationRefusals.NothingChanged<NoContent>();
        }

        try
        {
            await _userRoleRepository.RevokeAsync(request.UserId, request.RoleId, tenantId, ct);

            // FU13 — bump the tenant role-assignment version so cached authorization snapshots are invalidated at once.
            await _versionService.IncrementAsync(tenantId, ct);
        }
        catch (Exception exception) when (!(exception is OperationCanceledException && ct.IsCancellationRequested))
        {
            // The opening record stays (safe side: the user signs in again and keeps whatever the store kept).
            _logger.LogWarning(exception, "Role revoke failed after the opening revocation record. UserId={UserId}", request.UserId);
            return SessionRevocationRefusals.Incomplete<NoContent>();
        }

        // AG-STEP-010 / MOD-0018-FU13 Group B (OD-FU13-01): removing a role narrows the user's effective permissions,
        // so close the refresh path immediately — a still-valid refresh token must not re-mint an access token that
        // carries the now-removed grant. MOD-0360-FU02 DL-1 — with the reason "role-revoked" (presenting an ended key
        // again ends no other session, AC-13 / AC-33), then the closing record, the second scan and the outcome row. If a
        // step fails the role removal stands (no rollback) and the command answers 503; the opening record already rejects
        // the access tokens minted before it, and a retry runs the whole flow again (no early return here).
        var sessionsClosed = true;
        try
        {
            await _sessionRevocations.EndSessionsAndCloseAsync(revocation, ct);
        }
        catch (SessionRevocationUnavailableException exception)
        {
            _logger.LogWarning(exception, "Role revoked; ending the sessions did not complete. UserId={UserId}", request.UserId);
            sessionsClosed = false;
        }

        // FEAT-AUDIT-RBAC — a role was removed from a user (roleName best-effort; role may be a stale id).
        // BL-456 — the same row as before, now through the user audit recorder so it also reaches Platform's log.
        await _userAudit.RecordAsync(UserAuditEvents.RoleRemoved, _tenantContext.TenantId, request.UserId,
            new Dictionary<string, object?> { ["roleId"] = request.RoleId, ["roleName"] = role?.Name }, ct);

        return sessionsClosed ? Response<NoContent>.Success(204) : SessionRevocationRefusals.Incomplete<NoContent>();
    }
}
