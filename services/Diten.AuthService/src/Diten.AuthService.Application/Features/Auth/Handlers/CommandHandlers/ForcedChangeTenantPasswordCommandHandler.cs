using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Auth.Services;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.Auth.Commands;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Auth.Handlers.CommandHandlers;

/// <summary>
/// FIX-TENANT-MUSTCHANGEPW — tenant counterpart of PlatformAuthController's forced change. Verifies the current
/// password, enforces the tenant password policy, clears <see cref="User.MustChangePassword"/>, revokes existing
/// refresh tokens, and issues fresh tokens (so the re-issued tenant token no longer carries pwd_change_required).
/// </summary>
public sealed class ForcedChangeTenantPasswordCommandHandler
    : IRequestHandler<ForcedChangeTenantPasswordCommand, Response<AuthResponse>>
{
    private const string TenantActorType = "tenant_user";

    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;
    private readonly ITenantEffectivePermissionResolver _effectivePermissionResolver;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IPasswordPolicyService _passwordPolicyService;
    private readonly ITenantLoginSettingsClient _tenantLoginSettingsClient;
    private readonly ITenantAdminActivationClient _tenantAdminActivationClient;
    private readonly IAuthAuditService _authAuditService;
    private readonly ITokenRevocationRepository _tokenRevocations;
    private readonly ISessionRevocationProbe _probe;
    private readonly TimeProvider _clock;
    private readonly ILogger<ForcedChangeTenantPasswordCommandHandler> _logger;

    // MOD-0022 E1 — revokes KS-3 e-signature windows; optional so direct constructions stay valid (DI always supplies it).
    private readonly IESignReauthTicketService? _eSignTickets;

    public ForcedChangeTenantPasswordCommandHandler(
        IUserRepository userRepository,
        IUserRoleRepository userRoleRepository,
        IRoleRepository roleRepository,
        IRolePermissionRepository rolePermissionRepository,
        ITenantEffectivePermissionResolver effectivePermissionResolver,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IPasswordPolicyService passwordPolicyService,
        ITenantLoginSettingsClient tenantLoginSettingsClient,
        ITenantAdminActivationClient tenantAdminActivationClient,
        IAuthAuditService authAuditService,
        ILogger<ForcedChangeTenantPasswordCommandHandler> logger,
        ITokenRevocationRepository tokenRevocations,
        ISessionRevocationProbe probe,
        TimeProvider clock,
        IESignReauthTicketService? eSignTickets = null)
    {
        _tokenRevocations = tokenRevocations;
        _probe = probe;
        _clock = clock;
        _eSignTickets = eSignTickets;
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _roleRepository = roleRepository;
        _rolePermissionRepository = rolePermissionRepository;
        _effectivePermissionResolver = effectivePermissionResolver;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _passwordPolicyService = passwordPolicyService;
        _tenantLoginSettingsClient = tenantLoginSettingsClient;
        _tenantAdminActivationClient = tenantAdminActivationClient;
        _authAuditService = authAuditService;
        _logger = logger;
    }

    public async Task<Response<AuthResponse>> Handle(ForcedChangeTenantPasswordCommand request, CancellationToken ct)
    {
        // MOD-0360-FU02 DL-1 — the guard compares revocation records with the moment this change began (AC-34).
        var startedAtUtc = _clock.GetUtcNow().UtcDateTime;
        var user = await _userRepository.GetByIdAndTenantAsync(request.UserId, request.TenantId, ct);

        // BL-521 FIX6 item 13 (A') — this door mints a tenant token and a refresh row, so it refuses a platform account like the
        // sign-in door does, with its own generic 401: no password is checked, nothing is changed, nothing is minted.
        if (user is { IsPlatformAccount: true })
        {
            // FIX7 item 5 - one warning (event code, door, tenant id - no e-mail, no user id); the answer is the same 401.
            TenantDoorPlatformAccountRefusal.Log(_logger, TenantDoorPlatformAccountRefusal.ForcedChangeDoor, request.TenantId);
        }

        if (user is null || !user.IsActive || user.IsPlatformAccount)
        {
            return Response<AuthResponse>.Fail("Unauthorized.", [new ResponseError(AuthRefusalCodes.SessionEnded)], 401);
        }

        if (!await _passwordHasher.VerifyAsync(request.CurrentPassword, user.PasswordHash, ct))
        {
            return Response<AuthResponse>.Fail("Current password is incorrect.", [new ResponseError(AuthRefusalCodes.CurrentPasswordIncorrect)], 401);
        }

        await _probe.ReachedAsync(SessionRevocationProbePoint.IssuerAfterAccountRead, request.TenantId, user.Id, ct);

        // Enforce the tenant password policy (throws ValidationException → 400 via the pipeline, like the platform flow).
        await _passwordPolicyService.ValidateTenantPasswordAsync(request.TenantId, user.Id, request.NewPassword, "tenant_forced_change", ct);

        var verifiedHash = user.PasswordHash;
        var state = _userRepository.CaptureState(user);
        user.UpdatePassword(await _passwordHasher.HashAsync(request.NewPassword, ct));
        user.ClearPasswordChangeRequirement(); // MustChangePassword → false
        // BL-529 FIX2 — only over the password just verified (never over a reset that landed meanwhile).
        if (!await _userRepository.TryWriteChangesAsync(user, state, request.TenantId, new UserWriteCondition(PasswordHash: verifiedHash), ct))
        {
            return ChangePasswordCommandHandler.PasswordChangedMeanwhile<AuthResponse>();
        }
        await _refreshTokenRepository.RevokeLiveSessionsAsync(user.Id, request.TenantId, SessionRevocationReasons.PasswordChanged, ct);
        if (_eSignTickets is not null) await _eSignTickets.RevokeWindowsAsync(request.TenantId, user.Id, "forced_password_changed", ct);
        await _authAuditService.WriteAsync("tenant_forced_password_changed", user.Id, request.TenantId, "{}", ct);

        // FIX-TENANT-ADMIN-INVITE-ACTIVATION (Part B) — the invited admin has now completed its forced first-login
        // change; tell Platform to flip the matching TenantAdminUser Invited → Active. Best-effort: an unreachable
        // Platform must NOT fail the password change (idempotent + no-op for non-admin tenant_users on the Platform side).
        try
        {
            await _tenantAdminActivationClient.NotifyActivatedAsync(user.Email, request.TenantId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Tenant admin activation callback failed (non-blocking). UserId={UserId} TenantId={TenantId}", user.Id, request.TenantId);
        }

        var authResponse = await BuildAuthResponseAsync(user, request, startedAtUtc, ct);
        return authResponse is null
            ? LoginCommandHandler.SessionEnded()
            : Response<AuthResponse>.Success(authResponse);
    }

    // MOD-0360-FU02 DL-1 (AC-34) — null when the issued-session guard refused the session just written: the account was
    // switched off or deleted, its password changed again, or a revocation record was written since this change began.
    private async Task<AuthResponse?> BuildAuthResponseAsync(User user, ForcedChangeTenantPasswordCommand request, DateTime startedAtUtc, CancellationToken ct)
    {
        var settings = await _tenantLoginSettingsClient.GetAsync(request.TenantId, ct);

        var roles = (await _userRoleRepository.GetRolesByUserAsync(user.Id, request.TenantId, ct))
            ?.Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray()
            ?? [];

        var roleIds = await ResolveRoleIdsAsync(roles, request.TenantId, ct);
        var rolePermissions = (await _rolePermissionRepository.GetPermissionsByRolesAsync(roleIds, request.TenantId, ct))
            ?.Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray()
            ?? [];
        var permissions = await _effectivePermissionResolver.ResolveAsync(
            request.TenantId,
            rolePermissions,
            ct);

        // MustChangePassword is now cleared, so the re-issued token carries pwd_change_required=false.
        // MOD-0360-FU02 DL-1 (AC-3) — the access token names its session (sid) and the second it was issued in (iat).
        var sessionId = Guid.NewGuid();
        var accessToken = _tokenService.GenerateTenantSessionAccessToken(
            user, roles, permissions, settings.SessionTimeoutMinutes, sessionId, _clock.GetUtcNow());
        var refreshTokenStr = _tokenService.GenerateRefreshToken();
        var refreshTokenHash = _refreshTokenHasher.Hash(refreshTokenStr);
        var refreshExpiresAt = DateTime.UtcNow.AddDays(request.RememberMe ? 30 : settings.RefreshTokenLifetimeDays);

        var refreshToken = new RefreshToken(
            user.Id,
            refreshTokenHash,
            refreshExpiresAt,
            request.RequestIp,
            request.TenantId,
            TenantActorType,
            request.UserAgent,
            sessionId);
        // BL-529 FIX3 — the session is bound to the password it was opened with (SessionPasswordBinding).
        SessionPasswordBinding.Bind(refreshToken, _refreshTokenHasher, user);
        await _refreshTokenRepository.CreateAsync(refreshToken, ct);

        // MOD-0360-FU02 DL-1 (pack §5) — this door now runs the issued-session guard like the other tenant issuers: the
        // account read at the start may have been switched off, deleted or revoked while the change ran.
        await _probe.ReachedAsync(SessionRevocationProbePoint.IssuerBeforeGuard, request.TenantId, user.Id, ct);
        var verdict = await IssuedSessionGuard.StillValidAsync(
            _userRepository,
            _refreshTokenRepository,
            _tokenRevocations,
            new TenantSessionIssue(user.Id, request.TenantId, sessionId, user.PasswordHash, refreshTokenStr, startedAtUtc),
            ct);
        if (verdict != IssuedSessionVerdict.Valid)
        {
            _logger.LogWarning("Forced password change refused its new session: {Verdict}. UserId={UserId}", verdict, user.Id);
            return null;
        }

        return new AuthResponse(
            accessToken,
            refreshTokenStr,
            refreshExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.IsActive, roles, user.TenantId),
            RequiresPasswordChange: false);
    }

    private async Task<List<Guid>> ResolveRoleIdsAsync(IEnumerable<string> roleNames, Guid tenantId, CancellationToken ct)
    {
        var roleIds = new List<Guid>();
        foreach (var roleName in roleNames.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var role = await _roleRepository.GetByNameAndTenantAsync(roleName, tenantId, ct);
            if (role is not null)
            {
                roleIds.Add(role.Id);
            }
        }

        return roleIds;
    }
}
