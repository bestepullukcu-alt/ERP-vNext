using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Application.Features.Users.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.AuthService.Application.Features.Users.Handlers.CommandHandlers;

/// <summary>
/// ⚠ A TENANT MUST NOT BE ABLE TO LOCK ITSELF OUT (2026-09-23, found in live testing).
///
/// <para>This handler had no guard of any kind: one line, soft-delete, 204. During a from-scratch test the owner
/// deleted every account in the tenant — including their own and the administrator's — and then could not log in
/// at all. Nothing in the product refused, warned, or even noticed; the screen reported success each time.</para>
///
/// <para>Two refusals close that door, and they are deliberately different questions:</para>
/// <list type="bullet">
///   <item><b>Yourself.</b> Deleting the account you are signed in with is never what someone means to do, and
///   the damage is immediate. This one needs no counting.</item>
///   <item><b>The last person who can create users.</b> Recovery from any other deletion runs through someone who
///   can add an account back. When that capability reaches zero the tenant is finished — there is no screen left
///   that can undo it. So the LAST holder of <c>auth.users.create</c> cannot be removed.</item>
/// </list>
///
/// <para>SAP and Oracle both refuse to remove the final administrator for the same reason; it is the one delete
/// whose blast radius is the whole tenant. The check counts the CAPABILITY rather than a role NAME, because a
/// tenant may call its administrator role anything at all.</para>
///
/// <para>⚠ AND IT COUNTS LIVE HOLDERS, not assignments. A role row pointing at a soft-deleted user is not a
/// person who can log in; counting those would let the tenant delete its last real administrator while the
/// guard congratulated itself.</para>
/// </summary>
public sealed class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Response<NoContent>>
{
    /// <summary>The capability that makes recovery possible: whoever holds it can put an account back.</summary>
    public const string RecoveryPermission = RecoveryCapabilityGuard.RecoveryPermission;

    public const string SelfDeleteCode = UserErrorCodes.DeleteSelf;
    public const string LastStewardCode = UserErrorCodes.DeleteLastSteward;

    private readonly IUserRepository _userRepository;
    private readonly IRecoveryCapabilityGuard _recoveryGuard;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserAccessor _currentUser;
    private readonly IUserAuditRecorder _audit;
    private readonly ISessionAccessAuditWriter _sessionAudit;
    private readonly ISessionRevocationWriter _sessionRevocations;
    private readonly ILogger<DeleteUserCommandHandler> _logger;

    public DeleteUserCommandHandler(
        IUserRepository userRepository,
        IRecoveryCapabilityGuard recoveryGuard,
        ITenantContext tenantContext,
        ICurrentUserAccessor currentUser,
        IUserAuditRecorder audit,
        ILogger<DeleteUserCommandHandler> logger,
        ISessionAccessAuditWriter sessionAudit,
        ISessionRevocationWriter sessionRevocations)
    {
        _sessionAudit = sessionAudit;
        _sessionRevocations = sessionRevocations;
        _userRepository = userRepository;
        _recoveryGuard = recoveryGuard;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
        _audit = audit;
        _logger = logger;
    }

    public async Task<Response<NoContent>> Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var tenantId = _tenantContext.TenantId;

        // Deleting something that is not there used to answer 204 — a success for work nobody did.
        var target = await _userRepository.GetByIdAndTenantAsync(request.Id, tenantId, ct);
        if (target is null)
        {
            return UserErrorCodes.NotFoundRefusal<NoContent>();
        }

        if (_currentUser.UserId == request.Id)
        {
            return Response<NoContent>.Fail(
                "You cannot delete the account you are signed in with.",
                [new ResponseError(SelfDeleteCode)],
                409);
        }

        // WP-USERS-ROLES-SMALL-02 — the shared last-steward rule; since this round only ACTIVE other holders keep the
        // tenant alive (an inactive one cannot put an account back), a deliberate tightening of the BL-558 guard.
        if (await _recoveryGuard.WouldLeaveNoActiveHolderAsync(tenantId, new RecoveryCapabilityChange.RemoveUser(request.Id), ct))
        {
            return Response<NoContent>.Fail(
                "This is the last account that can create users; deleting it would leave the tenant with no way back in.",
                [new ResponseError(LastStewardCode)],
                409);
        }

        // MOD-0360-FU02 DL-1 (AC-2, AC-10) — the delete ends the sessions too (it used to leave them refreshing until the next
        // read of the account), through the sequential flow: the attempt row (this handler's own field, K2: before any write;
        // unwritable → 503, nothing changes) → the opening "deleted" record → the soft delete → the live keys ended as
        // "deleted" → closing record → second scan → outcome row.
        var attemptId = Guid.NewGuid();
        SessionRevocationRun revocation;
        try
        {
            await _sessionAudit.WriteAttemptOnceAsync(
                SessionRevocationAuditEvents.UserAttempt(attemptId, tenantId, _currentUser.UserId, request.Id,
                    SessionRevocationReasons.Deleted, SessionRevocationCommands.DeleteUser), ct);
            revocation = await _sessionRevocations.OpenAsync(new SessionRevocationStart(
                attemptId, tenantId, _currentUser.UserId, SessionRevocationReasons.Deleted, SessionRevocationCommands.DeleteUser, [request.Id]), ct);
        }
        catch (Exception exception) when (exception is SessionAccessAuditUnavailableException or SessionRevocationUnavailableException)
        {
            _logger.LogWarning(exception, "Delete refused before any write: the revocation could not be recorded. Id={Id}", request.Id);
            return SessionRevocationRefusals.NothingChanged<NoContent>();
        }

        try
        {
            await _userRepository.SoftDeleteAsync(request.Id, tenantId, ct);
        }
        catch (Exception exception) when (!(exception is OperationCanceledException && ct.IsCancellationRequested))
        {
            // The opening record stays (safe side: the user signs in again); the account is not deleted (pack §13).
            _logger.LogWarning(exception, "Delete failed after the opening revocation record. Id={Id}", request.Id);
            return SessionRevocationRefusals.Incomplete<NoContent>();
        }

        _logger.LogInformation("User soft-deleted. Id={Id} TenantId={TenantId}", request.Id, tenantId);

        var sessionsClosed = true;
        try
        {
            await _sessionRevocations.EndSessionsAndCloseAsync(revocation, ct);
        }
        catch (SessionRevocationUnavailableException exception)
        {
            // The account is deleted and its record stands: the refresh refuses a deleted account anyway (pack §13).
            _logger.LogWarning(exception, "User deleted; ending the sessions did not complete. Id={Id}", request.Id);
            sessionsClosed = false;
        }
        // BL-459 F1 — no quota call: users.max is Platform's live count of Active + Invited users, and a deleted user
        // simply leaves it. (A release here used to give back seats that were never taken.)

        // BL-456 — the status the account had when it went (Active / Inactive / Invited): the one fact the row loses.
        await _audit.RecordAsync(UserAuditEvents.Deleted, tenantId, request.Id,
            new Dictionary<string, object?> { ["previousStatus"] = UserLifecycle.StatusOf(target) }, ct);
        return sessionsClosed ? Response<NoContent>.Success(204) : SessionRevocationRefusals.Incomplete<NoContent>();
    }
}
