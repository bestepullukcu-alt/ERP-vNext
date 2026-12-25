using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.Leave.Services;

/// <summary>MOD-0280-FU02 — the one path activate and deactivate share.</summary>
public sealed class LeaveTypeActivation
{
    private readonly ILeaveTypeRepository _types;
    private readonly LeaveWriteTransaction _transaction;
    private readonly ICurrentUserContext _currentUser;

    public LeaveTypeActivation(ILeaveTypeRepository types, LeaveWriteTransaction transaction, ICurrentUserContext currentUser)
    {
        _types = types;
        _transaction = transaction;
        _currentUser = currentUser;
    }

    public async Task<Response<LeaveTypeDto>> SetActiveAsync(
        Guid id, int? expectedVersion, bool active, LeaveAuditState audit, string eventName, string correlationId, CancellationToken ct)
    {
        var type = await _types.GetByIdAsync(id, ct);
        if (type is null)
        {
            return LeaveTypeResponses.NotFound(correlationId);
        }

        // Before the shortcut below: a caller with an old copy is told so even when the state happens to match.
        if (expectedVersion != type.Version)
        {
            return LeaveTypeResponses.Conflict(correlationId);
        }

        if (type.IsActive == active)
        {
            return Response<LeaveTypeDto>.Success(LeaveTypeRules.ToDto(type), correlationId: correlationId);
        }

        var before = LeaveTypeAudit.StateFields(type);
        type.IsActive = active;
        type.UpdatedBy = _currentUser.UserId.ToString();

        var outcome = await _transaction.RunAsync(
            type, (session, token) => _types.UpdateAsync(session, type, expectedVersion.Value, token), ct);
        if (outcome != LeaveWriteOutcome.Written)
        {
            return LeaveTypeResponses.NotWritten(outcome, LeaveTypeResponses.Conflict(correlationId), correlationId);
        }

        audit.Record(eventName, before, LeaveTypeAudit.StateFields(type));
        return Response<LeaveTypeDto>.Success(LeaveTypeRules.ToDto(type), correlationId: correlationId);
    }
}
