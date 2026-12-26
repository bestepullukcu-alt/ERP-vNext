using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Services;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Handlers.CommandHandlers;

/// <summary>MOD-0280-FU02 — adds a leave type. Only the unique index says that a code is taken. Of two simultaneous creates
/// with one code the loser usually reads that index and gets the duplicate answer; if it loses the write itself through every
/// attempt, it gets the conflict answer instead. Nothing of it is stored either way.</summary>
public sealed class CreateLeaveTypeHandler : IRequestHandler<CreateLeaveTypeCommand, Response<LeaveTypeDto>>
{
    private readonly ILeaveTypeRepository _types;
    private readonly LeaveWriteTransaction _transaction;
    private readonly ICurrentUserContext _currentUser;
    private readonly ITenantContext _tenantContext;

    public CreateLeaveTypeHandler(
        ILeaveTypeRepository types, LeaveWriteTransaction transaction, ICurrentUserContext currentUser, ITenantContext tenantContext)
    {
        _types = types;
        _transaction = transaction;
        _currentUser = currentUser;
        _tenantContext = tenantContext;
    }

    public async Task<Response<LeaveTypeDto>> Handle(CreateLeaveTypeCommand request, CancellationToken ct)
    {
        var body = request.Request;
        var type = LeaveType.Create(
            request.EntityId,
            _tenantContext.TenantId,
            body.Code!,
            body.LabelText!.Trim(),
            LeaveTypeRules.CategoryOf(body.Category),
            body.ReducesBalance!.Value,
            body.RequiresApproval ?? true,
            body.MaxDaysPerRequest,
            body.CarryOverLimitDays,
            _currentUser.UserId.ToString());

        var outcome = await _transaction.RunAsync(type, (session, token) => _types.TryCreateAsync(session, type, token), ct);
        if (outcome != LeaveWriteOutcome.Written)
        {
            var duplicate = Response<LeaveTypeDto>.Fail(
                "A leave type with this code already exists.", 409, LeaveReasonCodes.TypeCodeDuplicate, request.CorrelationId);
            return LeaveTypeResponses.NotWritten(outcome, duplicate, request.CorrelationId);
        }

        request.Audit.Record(LeaveEvents.TypeCreated, before: null, LeaveTypeAudit.CreatedFields(type));
        return Response<LeaveTypeDto>.Success(LeaveTypeRules.ToDto(type), 201, request.CorrelationId);
    }
}
