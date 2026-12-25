using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Roles.Commands;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.Users.Services;
using Diten.AuthService.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Roles.Handlers.CommandHandlers;

public sealed class RevokePermissionCommandHandler : IRequestHandler<RevokePermissionCommand, Response<NoContent>>
{
    private readonly IRoleRepository _roleRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRoleAssignmentVersionService _versionService;
    private readonly ITenantContext _tenantContext;
    private readonly IPermissionRepository _permissionRepository;
    private readonly IRoleAuditRecorder _rbacAudit;
    private readonly IRecoveryCapabilityGuard _recoveryGuard;
    private readonly ICurrentUserAccessor _currentUser;
    private readonly ISessionAccessAuditWriter _sessionAudit;
    private readonly ISessionRevocationWriter _sessionRevocations;
    private readonly ISessionRevocationProbe _probe;
    private readonly ILogger<RevokePermissionCommandHandler> _logger;

    public RevokePermissionCommandHandler(
        IRoleRepository roleRepository,
        IRolePermissionRepository rolePermissionRepository,
        IUserRoleRepository userRoleRepository,
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IRoleAssignmentVersionService versionService,
        ITenantContext tenantContext,
        IPermissionRepository permissionRepository,
        IRoleAuditRecorder rbacAudit,
        IRecoveryCapabilityGuard recoveryGuard,
        ICurrentUserAccessor currentUser,
        ISessionAccessAuditWriter sessionAudit,
        ISessionRevocationWriter sessionRevocations,
        ISessionRevocationProbe probe,
        ILogger<RevokePermissionCommandHandler> logger)
    {
        _recoveryGuard = recoveryGuard;
        _currentUser = currentUser;
        _sessionAudit = sessionAudit;
        _sessionRevocations = sessionRevocations;
        _probe = probe;
        _logger = logger;
        _roleRepository = roleRepository;
        _rolePermissionRepository = rolePermissionRepository;
        _userRoleRepository = userRoleRepository;
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _versionService = versionService;
        _tenantContext = tenantContext;
        _permissionRepository = permissionRepository;
        _rbacAudit = rbacAudit;
    }

    public async Task<Response<NoContent>> Handle(RevokePermissionCommand request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId;

        // Role lookup is kept for the audit roleName below. FIX-ROLEPERM-REVOKE-SYSTEMROLE — the blanket
        // "cannot remove from a system role" 403 was removed: it was redundant with (and broader than) the S-GUARD
        // below, wrongly blocking removal of MANUAL grants on a system role (assign was allowed but revoke was not —
        // the same asymmetry fixed for user↔role in FIX-USERROLE-REVOKE-SYSTEMROLE). The S-GUARD is the authoritative
        // protection: System/Module baseline grants stay locked (409) on ANY role, Manual grants are removable.
        var role = await _roleRepository.GetByIdAndTenantAsync(request.RoleId, tenantId, ct);

        // S-GUARD (bridge integrity): only Manual grants may be removed through the API. System
        // (baseline) and Module (entitlement-sourced) grants are provisioning-managed — a manual
        // delete here would corrupt the entitlement→permission bridge (a removed System grant is lost
        // until re-provisioning; a Module grant must only be removed by the entitlement consumer when
        // its module is disabled). This mirrors the S2 revoke spec on the AuthService side.
        var grants = await _rolePermissionRepository.GetByRoleAsync(request.RoleId, tenantId, ct);
        var target = grants.FirstOrDefault(g => g.PermissionId == request.PermissionId);
        if (target is null)
            return Response<NoContent>.Success(204); // idempotent: nothing to remove
        if (target.GrantSource != GrantSource.Manual)
            return RoleErrorCodes.Refuse<NoContent>(RoleErrorCodes.PermissionGrantManaged, "System/Module grants are provisioning-managed and cannot be manually removed.", 409);

        // WP-USERS-ROLES-SMALL-02 — the key is read BEFORE the write now (it used to be read after, for the audit only):
        // taking auth.users.create from a role must not leave the tenant with no ACTIVE account that can create users. An
        // unknown key is not auth.users.create — the rule lets it through and the flow goes on as before.
        var permission = await _permissionRepository.GetByIdAsync(request.PermissionId, ct);
        if (await _recoveryGuard.WouldLeaveNoActiveHolderAsync(
                tenantId, new RecoveryCapabilityChange.RevokeRolePermission(request.RoleId, permission?.Key), ct))
        {
            return RoleErrorCodes.Refuse<NoContent>(RoleErrorCodes.PermissionRevokeLastSteward,
                "Removing this permission would leave the tenant with no active account that can create users.", 409);
        }

        // AG-STEP-010 / MOD-0018-FU13 Group C (OD-FU13-01, B-Option 1): removing a permission from a role narrows the
        // effective permissions of EVERY user holding that role, so the refresh path of each holder is closed — a still-
        // valid refresh token must not re-mint an access token carrying the removed grant.
        //
        // BL-521 FIX7 item 3 - A TENANT ACTOR'S CALL DOES NOT END A PLATFORM ACCOUNT'S SESSIONS. The role may be held by a
        // platform administrator too (the platform tenant is also a business tenant); when the caller is a tenant actor that
        // account is not part of what it sees or acts on (IUserRepository.VisibleUserIdsAsync), so its refresh tokens are left
        // alone - a tenant administrator must not be able to log a platform administrator out by editing a role.
        //
        // MOD-0360-FU02 DL-1 (AC-13, R4-2) — the visible holders are read BEFORE the grant is removed; the attempt row (this
        // handler's own field, K2: before any write; unwritable → 503, nothing changes) and one opening "permission-revoked"
        // record per holder come before the delete too.
        var holders = await _userRoleRepository.GetUserIdsByRoleAsync(request.RoleId, tenantId, ct);
        var affected = (await _userRepository.VisibleUserIdsAsync(tenantId, holders, ct)).Distinct().ToArray();
        var attemptId = Guid.NewGuid();
        SessionRevocationRun revocation;
        try
        {
            await _sessionAudit.WriteAttemptOnceAsync(
                SessionRevocationAuditEvents.RolePermissionAttempt(attemptId, tenantId, _currentUser.UserId, request.RoleId,
                    request.PermissionId, affected, SessionRevocationCommands.RevokePermission), ct);
            revocation = await _sessionRevocations.OpenAsync(new SessionRevocationStart(
                attemptId, tenantId, _currentUser.UserId, SessionRevocationReasons.PermissionRevoked,
                SessionRevocationCommands.RevokePermission, affected), ct);
        }
        catch (Exception exception) when (exception is SessionAccessAuditUnavailableException or SessionRevocationUnavailableException)
        {
            _logger.LogWarning(exception, "Permission revoke refused before any write: the revocation could not be recorded. RoleId={RoleId}", request.RoleId);
            return SessionRevocationRefusals.NothingChanged<NoContent>();
        }

        await _probe.ReachedAsync(SessionRevocationProbePoint.PermissionRevokeBeforeDelete, tenantId, request.RoleId, ct);

        try
        {
            await _rolePermissionRepository.RevokeAsync(request.RoleId, request.PermissionId, tenantId, ct);

            // FU13 — bump the tenant role-assignment version so every holder's cached snapshot is invalidated at once.
            await _versionService.IncrementAsync(tenantId, ct);
        }
        catch (Exception exception) when (!(exception is OperationCanceledException && ct.IsCancellationRequested))
        {
            // The opening records stay (safe side: the holders sign in again).
            _logger.LogWarning(exception, "Permission revoke failed after the opening revocation records. RoleId={RoleId}", request.RoleId);
            return SessionRevocationRefusals.Incomplete<NoContent>();
        }

        // F-2 (r6) — the visible holders are read again after the delete: an account given the role between the first read
        // and the delete gets its own record, its live keys ended and the closing record + second scan (the union). Then
        // every holder's live keys are ended with the reason (sequential; a failure is not swallowed: 503, the removal
        // stands, no rollback; the records already reject the access tokens minted before them).
        var sessionsClosed = true;
        try
        {
            var holdersAfter = await _userRoleRepository.GetUserIdsByRoleAsync(request.RoleId, tenantId, ct);
            var affectedAfter = await _userRepository.VisibleUserIdsAsync(tenantId, holdersAfter, ct);
            await _sessionRevocations.OpenMoreAsync(revocation, affectedAfter.Distinct().ToArray(), ct);
            await _sessionRevocations.EndSessionsAndCloseAsync(revocation, ct);
        }
        catch (Exception exception) when (!(exception is OperationCanceledException && ct.IsCancellationRequested))
        {
            _logger.LogWarning(exception, "Permission revoked; ending the holders' sessions did not complete. RoleId={RoleId}", request.RoleId);
            sessionsClosed = false;
        }

        // FEAT-AUDIT-RBAC — a permission was revoked from a role (permissionKey resolved best-effort above, for readability).
        // WP-ROLES-CLOSE-01 — the same local row, now also forwarded to Platform's central audit log.
        await _rbacAudit.RecordAsync(RoleAuditEvents.PermissionRevoked, tenantId, request.RoleId,
            new Dictionary<string, object?> { ["roleName"] = role?.Name, ["permissionId"] = request.PermissionId, ["permissionKey"] = permission?.Key }, ct);

        return sessionsClosed ? Response<NoContent>.Success(204) : SessionRevocationRefusals.Incomplete<NoContent>();
    }
}
