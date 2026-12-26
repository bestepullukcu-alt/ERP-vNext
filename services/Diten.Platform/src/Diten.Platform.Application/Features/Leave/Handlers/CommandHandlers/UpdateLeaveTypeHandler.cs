using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Domain.Enums.Leave;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.CommandHandlers;

/// <summary>MOD-0280-FU02 — edits a leave type. The code, the category and the unit are fixed at creation: a body that says
/// something else is refused, never ignored.</summary>
public sealed class UpdateLeaveTypeHandler : IRequestHandler<UpdateLeaveTypeCommand, Response<LeaveTypeDto>>
{
    private readonly ILeaveTypeRepository _types;
    private readonly LeaveWriteTransaction _transaction;
    private readonly ICurrentUserContext _currentUser;

    public UpdateLeaveTypeHandler(ILeaveTypeRepository types, LeaveWriteTransaction transaction, ICurrentUserContext currentUser)
    {
        _types = types;
        _transaction = transaction;
        _currentUser = currentUser;
    }

    public async Task<Response<LeaveTypeDto>> Handle(UpdateLeaveTypeCommand request, CancellationToken ct)
    {
        var body = request.Request;
        var type = await _types.GetByIdAsync(request.Id, ct);
        if (type is null)
        {
            return LeaveTypeResponses.NotFound(request.CorrelationId);
        }

        if (body.Code is not null && !string.Equals(body.Code, type.Code, StringComparison.Ordinal))
        {
            return Refuse("A leave type's code cannot change.", LeaveReasonCodes.TypeCodeImmutable, request);
        }

        // Unlike the code, a missing category or unit is refused too: both are required fields.
        // The locked health category is no accepted word at all, so a stored one cannot be edited through here.
        if (!LeaveTypeRules.TryParseCategory(body.Category, out var category) || category != type.Category)
        {
            return Refuse("A leave type's category cannot change.", LeaveReasonCodes.TypeCategoryLocked, request);
        }

        // Day is the only accepted word, and a stored row with another unit cannot be edited through here.
        if (!string.Equals(body.Unit, LeaveTypeRules.DayUnit, StringComparison.Ordinal) || type.Unit != LeaveUnit.Day)
        {
            return Refuse("A leave type's unit cannot change.", LeaveReasonCodes.TypeUnitUnsupported, request);
        }

        if (body.ExpectedVersion != type.Version)
        {
            return LeaveTypeResponses.Conflict(request.CorrelationId);
        }

        var before = LeaveTypeAudit.EditableFields(type);
        type.LabelText = body.LabelText!.Trim();
        type.ReducesBalance = body.ReducesBalance!.Value;
        type.RequiresApproval = body.RequiresApproval ?? true;
        type.MaxDaysPerRequest = body.MaxDaysPerRequest;
        type.CarryOverLimitDays = body.CarryOverLimitDays;
        type.UpdatedBy = _currentUser.UserId.ToString();

        var outcome = await _transaction.RunAsync(
            type, (session, token) => _types.UpdateAsync(session, type, body.ExpectedVersion.Value, token), ct);
        if (outcome != LeaveWriteOutcome.Written)
        {
            return LeaveTypeResponses.NotWritten(
                outcome, LeaveTypeResponses.Conflict(request.CorrelationId), request.CorrelationId);
        }

        request.Audit.Record(LeaveEvents.TypeUpdated, before, LeaveTypeAudit.EditableFields(type));
        return Response<LeaveTypeDto>.Success(LeaveTypeRules.ToDto(type), correlationId: request.CorrelationId);
    }

    private static Response<LeaveTypeDto> Refuse(string message, string reasonCode, UpdateLeaveTypeCommand request)
        => Response<LeaveTypeDto>.Fail(message, 400, reasonCode, request.CorrelationId);
}
