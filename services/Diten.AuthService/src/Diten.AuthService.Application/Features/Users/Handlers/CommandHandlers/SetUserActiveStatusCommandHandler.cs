using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.Users.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Users.Handlers.CommandHandlers;

// Admin enable/disable, tenant-scoped. Disabling revokes refresh tokens so live sessions terminate.
public sealed class SetUserActiveStatusCommandHandler : IRequestHandler<SetUserActiveStatusCommand, Response<NoContent>>
{
    /// <summary>
    /// YOU CANNOT SWITCH YOURSELF OFF — owner finding, control round 2026-09-24. Deactivation revokes every refresh
    /// token of the account, so an administrator who deactivated their own account was signed out on the spot with no
    /// way back in from that seat. Same shape as <see cref="DeleteUserCommandHandler.SelfDeleteCode"/>: refused with a
    /// code the screen can translate, before anything is written. SAP (SU01) and Oracle Fusion refuse the same act.
    /// </summary>
    public const string SelfDeactivateCode = UserErrorCodes.DeactivateSelf;

    /// <summary>WP-USERS-ROLES-SMALL-02 — switching off the last ACTIVE account that can create users (shared rule:
    /// <see cref="IRecoveryCapabilityGuard"/>). The edit form's Active switch answers with the same code.</summary>
    public const string LastStewardCode = UserErrorCodes.DeactivateLastSteward;

    private readonly IUserRepository _userRepository;
    private readonly IRecoveryCapabilityGuard _recoveryGuard;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserAccessor _currentUser;
    private readonly IUserAuditRecorder _audit;
    private readonly IUserQuotaClient _quota;
    private readonly ISessionAccessAuditWriter _sessionAudit;
    private readonly ISessionRevocationWriter _sessionRevocations;
    private readonly ILogger<SetUserActiveStatusCommandHandler> _logger;

    public SetUserActiveStatusCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITenantContext tenantContext,
        ICurrentUserAccessor currentUser,
        IUserAuditRecorder audit,
        IUserQuotaClient quota,
        IRecoveryCapabilityGuard recoveryGuard,
        ILogger<SetUserActiveStatusCommandHandler> logger,
        ISessionAccessAuditWriter sessionAudit,
        ISessionRevocationWriter sessionRevocations)
    {
        _sessionAudit = sessionAudit;
        _sessionRevocations = sessionRevocations;
        _userRepository = userRepository;
        _recoveryGuard = recoveryGuard;
        _refreshTokenRepository = refreshTokenRepository;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _audit = audit;
        _quota = quota;
        _logger = logger;
    }

    public async Task<Response<NoContent>> Handle(SetUserActiveStatusCommand request, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAndTenantAsync(request.Id, _tenantContext.TenantId, ct);
        if (user is null) return UserErrorCodes.NotFoundRefusal<NoContent>();

        if (!request.IsActive && _currentUser.UserId == request.Id)
        {
            return Response<NoContent>.Fail(
                "You cannot deactivate the account you are signed in with.",
                [new ResponseError(SelfDeactivateCode)],
                409);
        }

        // WP-AUTH-INVITED-LIFECYCLE-01 — an invited account activates when its owner redeems the set-password link.
        // Activated by an administrator it would read "Active" and still be unable to sign in (placeholder hash).
        if (UserLifecycle.RefusesActivation(user, request.IsActive))
        {
            return UserLifecycle.InvitationPendingRefusal<NoContent>();
        }

        var wasActive = user.IsActive;

        // WP-USERS-ROLES-SMALL-02 — only a REAL active → inactive switch can take the capability away: disabling an account
        // that is already off stays the 204 it was, and switching one ON is never refused here. Before anything is written.
        if (!request.IsActive && wasActive
            && await _recoveryGuard.WouldLeaveNoActiveHolderAsync(
                _tenantContext.TenantId, new RecoveryCapabilityChange.DeactivateUser(user.Id), ct))
        {
            return LastStewardRefusal<NoContent>();
        }

        // BL-459 F1 — an Inactive account holds no seat (users.max counts Active + Invited), so switching one back on
        // takes a seat and asks first; otherwise deactivate → add someone → reactivate would walk past the plan's limit.
        if (request.IsActive && !wasActive)
        {
            var seat = await _quota.TryConsumeUserSeatAsync(_tenantContext.TenantId, $"user-activate:{user.Id:D}", ct);
            if (seat.Outcome == UserQuotaOutcome.LimitExceeded)
            {
                return UserLifecycle.QuotaExceededRefusal<NoContent>(seat.Limit, seat.Current);
            }
        }

        // MOD-0360-FU02 DL-1 (AC-2, AC-10) — a REAL active → inactive switch ends the sessions through the sequential flow:
        // the attempt row (this handler's own field, K2: before any write; unwritable → 503, nothing changes) → the opening
        // revocation record → the account write → the live keys ended as "deactivated" → closing record → second scan →
        // outcome row. Enabling, and disabling an account that is already off, stay as they were (no record: no transition).
        var deactivating = !request.IsActive && wasActive;
        SessionRevocationRun? revocation = null;
        if (deactivating)
        {
            var attemptId = Guid.NewGuid();
            try
            {
                await _sessionAudit.WriteAttemptOnceAsync(
                    SessionRevocationAuditEvents.UserAttempt(attemptId, _tenantContext.TenantId, _currentUser.UserId, user.Id,
                        SessionRevocationReasons.Deactivated, SessionRevocationCommands.SetUserActiveStatus), ct);
                revocation = await _sessionRevocations.OpenAsync(new SessionRevocationStart(
                    attemptId, _tenantContext.TenantId, _currentUser.UserId, SessionRevocationReasons.Deactivated,
                    SessionRevocationCommands.SetUserActiveStatus, [user.Id]), ct);
            }
            catch (Exception exception) when (exception is SessionAccessAuditUnavailableException or SessionRevocationUnavailableException)
            {
                _logger.LogWarning(exception, "Deactivation refused before any write: the revocation could not be recorded. UserId={UserId}", user.Id);
                return SessionRevocationRefusals.NothingChanged<NoContent>();
            }
        }

        var state = _userRepository.CaptureState(user);
        if (request.IsActive)
        {
            // BL-529 FIX3 — the mark moves only on a real switch: enabling an account that is already on changes nothing.
            if (!wasActive) user.ActivateByAdministrator();
        }
        else
        {
            // The kebab's "Disable" is an explicit act, also on a pending invitation (FIX2 item 8): it marks the account,
            // and a pending reset link goes with it (User.DeactivateByAdministrator).
            user.DeactivateByAdministrator();
        }

        // BL-529 FIX3 — the switch, the mark and the link fields only; never a whole-document write from the copy read
        // before the Platform seat call (which put back a password an administrator's reset replaced meanwhile).
        try
        {
            await _userRepository.TryWriteChangesAsync(user, state, _tenantContext.TenantId, UserWriteCondition.None, ct);
        }
        catch (Exception exception) when (revocation is not null && !(exception is OperationCanceledException && ct.IsCancellationRequested))
        {
            // The opening record stays (safe side: the user signs in again); the account stays active (pack §13).
            _logger.LogWarning(exception, "Deactivation write failed after the opening revocation record. UserId={UserId}", user.Id);
            return SessionRevocationRefusals.Incomplete<NoContent>();
        }

        // Disabling must terminate active sessions immediately — with the reason, so presenting an ended key again is a
        // stale tab and not a theft signal (AC-33).
        var sessionsClosed = true;
        if (revocation is not null)
        {
            sessionsClosed = await CloseRevocationAsync(revocation, user.Id, ct);
        }
        else if (!request.IsActive)
        {
            await _refreshTokenRepository.RevokeLiveSessionsAsync(user.Id, _tenantContext.TenantId, SessionRevocationReasons.Deactivated, ct);
        }

        _logger.LogInformation("User active status changed. Id={Id} IsActive={IsActive}", user.Id, request.IsActive);

        // BL-456 — only a real transition is an event; re-sending the current state writes no audit row.
        if (wasActive != request.IsActive)
        {
            await _audit.RecordAsync(
                request.IsActive ? UserAuditEvents.Activated : UserAuditEvents.Deactivated,
                _tenantContext.TenantId, user.Id,
                new Dictionary<string, object?> { ["previousIsActive"] = wasActive, ["isActive"] = request.IsActive }, ct);
        }

        // A step after the account write failed: the account is off and its record stands; a retry ends the keys (pack §13).
        return sessionsClosed ? Response<NoContent>.Success(204) : SessionRevocationRefusals.Incomplete<NoContent>();
    }

    private async Task<bool> CloseRevocationAsync(SessionRevocationRun revocation, Guid userId, CancellationToken ct)
    {
        try
        {
            await _sessionRevocations.EndSessionsAndCloseAsync(revocation, ct);
            return true;
        }
        catch (SessionRevocationUnavailableException exception)
        {
            _logger.LogWarning(exception, "Deactivation written; ending the sessions did not complete. UserId={UserId}", userId);
            return false;
        }
    }

    /// <summary>The refusal both deactivation doors (this kebab and the edit form) answer with.</summary>
    internal static Response<T> LastStewardRefusal<T>() => Response<T>.Fail(
        "Deactivating this account would leave the tenant with no active account that can create users.",
        [new ResponseError(LastStewardCode)],
        409);
}
