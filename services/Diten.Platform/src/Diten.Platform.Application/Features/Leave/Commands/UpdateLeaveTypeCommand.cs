using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Domain.Enums;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Commands;

/// <summary>MOD-0280-FU02 — edits a type's label, balance, approval and limits; never its code, category or unit.</summary>
public sealed record UpdateLeaveTypeCommand(Guid Id, UpdateLeaveTypeRequest Request, string CorrelationId)
    : IRequest<Response<LeaveTypeDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public LeaveAuditState Audit { get; } = new();

    public AuditRequestMetadata GetAuditMetadata() => new(
        LeaveModule.AuditCategoryValue, AuditOperation.Update, "LeaveType",
        EntityId: Id, SourceModule: LeaveModule.AuditSourceModule,
        CorrelationId: LeaveModule.Correlation(CorrelationId),
        BeforeState: Audit.Before, AfterState: Audit.After, Metadata: Audit.Metadata);
}
