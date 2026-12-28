using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Users.Services;
using MediatR;

namespace Diten.AuthService.Application.Features.SessionRevocation.Queries;

/// <summary>
/// MOD-0360-FU02 DL-1 (AC-35) — the session access history of one user (trail <c>auth-oturum-erisim-gecmisi</c>), oldest
/// attempt first; an attempt with no outcome row reads as <c>Unresolved</c>. Reading it is itself recorded in the central
/// audit log (meta-audit); when that cannot be recorded the history is not shown (503).
/// </summary>
public sealed record GetUserAccessHistoryQuery(Guid TenantId, Guid Id) : IRequest<Response<IReadOnlyList<UserAccessHistoryEntryDto>>>;

/// <summary>
/// Tenant: the rows are read with the caller's tenant. A user of another tenant has no rows there and no account there,
/// so it answers the same 404 body as an id that never existed (<see cref="UserErrorCodes.NotFoundRefusal{T}"/>). A
/// deleted user's history stays readable (its rows exist; that is what the delete's own trail is for).
/// </summary>
public sealed class GetUserAccessHistoryQueryHandler
    : IRequestHandler<GetUserAccessHistoryQuery, Response<IReadOnlyList<UserAccessHistoryEntryDto>>>
{
    // Platform AuditOperation.Execute / AuditOutcome.Succeeded (mirrored like FU01 does; no Platform reference).
    private const int OperationExecute = 15;
    private const int OutcomeSucceeded = 1;

    private readonly IUserRepository _users;
    private readonly ISessionAccessAuditReader _history;
    private readonly IPlatformAuditForwarder _centralAudit;

    public GetUserAccessHistoryQueryHandler(IUserRepository users, ISessionAccessAuditReader history, IPlatformAuditForwarder centralAudit)
    {
        _users = users;
        _history = history;
        _centralAudit = centralAudit;
    }

    public async Task<Response<IReadOnlyList<UserAccessHistoryEntryDto>>> Handle(GetUserAccessHistoryQuery request, CancellationToken ct)
    {
        var rows = await _history.GetUserHistoryAsync(request.TenantId, request.Id, ct);
        if (rows.Count == 0 && await _users.GetByIdAndTenantAsync(request.Id, request.TenantId, ct) is null)
        {
            return UserErrorCodes.NotFoundRefusal<IReadOnlyList<UserAccessHistoryEntryDto>>();
        }

        var delivered = await _centralAudit.TryForwardAsync(new PlatformAuditEvent(
            SessionRevocationAuditEvents.AccessHistoryReadRequestType,
            request.TenantId,
            SessionRevocationAuditEvents.UserEntityType,
            request.Id,
            OperationExecute,
            OutcomeSucceeded,
            new Dictionary<string, object?> { ["rows"] = rows.Count },
            IsMetaAudit: true), ct);
        if (!delivered)
        {
            // The read would leave no trace: the history is not shown (fail closed).
            return Response<IReadOnlyList<UserAccessHistoryEntryDto>>.Fail(
                "The history read could not be recorded in the audit log; the history is not shown.", 503);
        }

        return Response<IReadOnlyList<UserAccessHistoryEntryDto>>.Success(Group(rows));
    }

    /// <summary>
    /// One entry per attempt, oldest first. An outcome row with no attempt row of its own (F-2: a holder found after the
    /// permission was removed is in the outcome rows, not in the attempt row's subjects) still forms an entry, so every row
    /// the user's history holds is shown.
    /// </summary>
    public static IReadOnlyList<UserAccessHistoryEntryDto> Group(IReadOnlyList<SessionAccessAuditRecord> rows)
    {
        var entries = new List<UserAccessHistoryEntryDto>();
        foreach (var group in rows.GroupBy(row => row.AttemptId))
        {
            var attempt = group
                .Where(row => row.Phase == SessionRevocationAuditEvents.PhaseAttempt)
                .OrderBy(row => row.OccurredAt)
                .FirstOrDefault();
            var results = group
                .Where(row => row.Phase != SessionRevocationAuditEvents.PhaseAttempt)
                .OrderBy(row => row.OccurredAt)
                .ToArray();
            var head = attempt ?? results[0];
            var outcome = results.Any(row => row.Phase == SessionRevocationAuditEvents.PhaseOutcome)
                ? UserAccessHistoryOutcomes.Succeeded
                : UserAccessHistoryOutcomes.Unresolved;

            entries.Add(new UserAccessHistoryEntryDto(
                group.Key,
                head.EventName,
                head.ActorUserId,
                head.OccurredAt,
                outcome,
                results.Length == 0 ? null : results[^1].OccurredAt,
                head.Details,
                results.Select(row => new UserAccessHistoryRowDto(
                    row.AuditId, row.EventName, row.Phase, row.EntityType, row.EntityId, row.OccurredAt, row.Details)).ToArray()));
        }

        return entries.OrderBy(entry => entry.AttemptedAt).ToArray();
    }
}
