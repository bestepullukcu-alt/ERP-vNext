using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.Auth.Commands;
using Diten.AuthService.Application.Features.Auth.Services;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Auth.Handlers.CommandHandlers;

public sealed class VerifyMfaCommandHandler : IRequestHandler<VerifyMfaCommand, Response<AuthResponse>>
{
    private const string TenantActorType = "tenant_user";

    private readonly IMfaChallengeService _mfaChallengeService;
    private readonly ITenantLoginSettingsClient _tenantLoginSettingsClient;
    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;
    private readonly ITenantEffectivePermissionResolver _effectivePermissionResolver;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IAuthAuditService _authAuditService;
    private readonly ITokenRevocationRepository _tokenRevocations;
    private readonly ISessionRevocationProbe _probe;
    private readonly TimeProvider _clock;
    private readonly ILogger<VerifyMfaCommandHandler> _logger;

    public VerifyMfaCommandHandler(
        IMfaChallengeService mfaChallengeService,
        ITenantLoginSettingsClient tenantLoginSettingsClient,
        IUserRepository userRepository,
        IUserRoleRepository userRoleRepository,
        IRoleRepository roleRepository,
        IRolePermissionRepository rolePermissionRepository,
        ITenantEffectivePermissionResolver effectivePermissionResolver,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        IRefreshTokenRepository refreshTokenRepository,
        IAuthAuditService authAuditService,
        ILogger<VerifyMfaCommandHandler> logger,
        ITokenRevocationRepository tokenRevocations,
        ISessionRevocationProbe probe,
        TimeProvider clock)
    {
        _tokenRevocations = tokenRevocations;
        _probe = probe;
        _clock = clock;
        _mfaChallengeService = mfaChallengeService;
        _tenantLoginSettingsClient = tenantLoginSettingsClient;
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _roleRepository = roleRepository;
        _rolePermissionRepository = rolePermissionRepository;
        _effectivePermissionResolver = effectivePermissionResolver;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _refreshTokenRepository = refreshTokenRepository;
        _authAuditService = authAuditService;
        _logger = logger;
    }

    public async Task<Response<AuthResponse>> Handle(VerifyMfaCommand request, CancellationToken ct)
    {
        // MOD-0360-FU02 DL-1 — the guard compares revocation records with the moment this verification began (AC-34).
        var startedAtUtc = _clock.GetUtcNow().UtcDateTime;
        MfaChallenge challenge;
        try
        {
            challenge = await _mfaChallengeService.VerifyAsync(request.ChallengeId, request.Code, ct);
        }
        catch
        {
            return Response<AuthResponse>.Fail("Invalid verification code.", [new ResponseError(AuthRefusalCodes.InvalidVerificationCode)], 401);
        }

        var settings = await _tenantLoginSettingsClient.GetAsync(challenge.TenantId, ct);
        var user = await _userRepository.GetByIdAndTenantAsync(challenge.UserId, challenge.TenantId, ct);
        // BL-521 FIX6 item 13 (A') — a platform account is not given a tenant token here either (see LoginCommandHandler): a
        // challenge of one — created before the tenant door refused such accounts — is answered like a wrong code.
        if (user is { IsPlatformAccount: true })
        {
            // FIX7 item 5 - one warning (event code, door, tenant id - no e-mail, no user id); the answer is the same 401.
            TenantDoorPlatformAccountRefusal.Log(_logger, TenantDoorPlatformAccountRefusal.MfaVerifyDoor, challenge.TenantId);
        }

        if (user is null || !user.IsActive || user.IsPlatformAccount)
        {
            return Response<AuthResponse>.Fail("Invalid verification code.", [new ResponseError(AuthRefusalCodes.InvalidVerificationCode)], 401);
        }

        // BL-529 FIX2 — the code proves the second factor, not the password: if the password changed since the password
        // step (an administrator's reset), the sign-in that began with the old password ends here.
        if (!_mfaChallengeService.IsBoundToCurrentPassword(challenge, user))
        {
            await _authAuditService.WriteAsync("tenant_login_mfa_password_changed", user.Id, challenge.TenantId, "{}", ct);
            return Response<AuthResponse>.Fail("Invalid verification code.", [new ResponseError(AuthRefusalCodes.InvalidVerificationCode)], 401);
        }

        await _probe.ReachedAsync(SessionRevocationProbePoint.IssuerAfterAccountRead, challenge.TenantId, user.Id, ct);

        var roles = (await _userRoleRepository.GetRolesByUserAsync(user.Id, challenge.TenantId, ct))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var roleIds = await ResolveRoleIdsAsync(roles, challenge.TenantId, ct);
        var rolePermissions = (await _rolePermissionRepository.GetPermissionsByRolesAsync(roleIds, challenge.TenantId, ct))
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var permissions = await _effectivePermissionResolver.ResolveAsync(
            challenge.TenantId,
            rolePermissions,
            ct);

        // MOD-0360-FU02 DL-1 (AC-3) — the access token names its session (sid) and the second it was issued in (iat).
        var sessionId = Guid.NewGuid();
        var accessToken = _tokenService.GenerateTenantSessionAccessToken(
            user, roles, permissions, settings.SessionTimeoutMinutes, sessionId, _clock.GetUtcNow());
        var refreshTokenStr = _tokenService.GenerateRefreshToken();
        var refreshTokenHash = _refreshTokenHasher.Hash(refreshTokenStr);
        var refreshExpiresAt = DateTime.UtcNow.AddDays(settings.RefreshTokenLifetimeDays);
        var refreshToken = new RefreshToken(
            user.Id,
            refreshTokenHash,
            refreshExpiresAt,
            request.RequestIp,
            challenge.TenantId,
            TenantActorType,
            request.UserAgent,
            sessionId);
        // BL-529 FIX3 — the session is bound to the password it was opened with (SessionPasswordBinding).
        SessionPasswordBinding.Bind(refreshToken, _refreshTokenHasher, user);
        await _refreshTokenRepository.CreateAsync(refreshToken, ct);

        // BL-529 — the same rule as the password sign-in: a reset that landed meanwhile revokes the token just written,
        // and only the sign-in's own fields are written (never the whole account, which could undo that reset).
        // MOD-0360-FU02 DL-1 — and so does a switch-off, a deletion or a revocation record since the verification began.
        await _probe.ReachedAsync(SessionRevocationProbePoint.IssuerBeforeGuard, challenge.TenantId, user.Id, ct);
        var verdict = await IssuedSessionGuard.StillValidAsync(
            _userRepository,
            _refreshTokenRepository,
            _tokenRevocations,
            new TenantSessionIssue(user.Id, challenge.TenantId, sessionId, user.PasswordHash, refreshTokenStr, startedAtUtc),
            ct);
        if (verdict == IssuedSessionVerdict.PasswordChanged)
        {
            return Response<AuthResponse>.Fail("Invalid verification code.", [new ResponseError(AuthRefusalCodes.InvalidVerificationCode)], 401);
        }

        if (verdict != IssuedSessionVerdict.Valid)
        {
            return LoginCommandHandler.SessionEnded();
        }

        user.RecordLoginSuccess();
        await _userRepository.RecordLoginOutcomeAsync(user, challenge.TenantId, ct);
        await _authAuditService.WriteAsync("tenant_login_mfa_challenge_consumed", user.Id, challenge.TenantId, "{\"channel\":\"email\"}", ct);
        await _authAuditService.WriteAsync("tenant_login_success", user.Id, challenge.TenantId, "{\"mfa\":true}", ct);

        return Response<AuthResponse>.Success(new AuthResponse(
            accessToken,
            refreshTokenStr,
            refreshExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.IsActive, roles, user.TenantId)));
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
