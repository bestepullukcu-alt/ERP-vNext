using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Domain.Enums;
using MediatR;

namespace Diten.Platform.Application.Features.Leave.Commands;

/// <summary>MOD-0280-FU02 — adds a leave type. The id is made here, so the audit record names it before the handler runs.</summary>
public sealed record CreateLeaveTypeCommand(CreateLeaveTypeRequest Request, string CorrelationId)
    : IRequest<Response<LeaveTypeDto>>, IAuditableCommand, IAuditMetadataProvider
{
    public Guid EntityId { get; } = Guid.NewGuid();

    public LeaveAuditState Audit { get; } = new();

    public AuditRequestMetadata GetAuditMetadata() => new(
        LeaveModule.AuditCategoryValue, AuditOperation.Create, "LeaveType",
        EntityId: EntityId, SourceModule: LeaveModule.AuditSourceModule,
        CorrelationId: LeaveModule.Correlation(CorrelationId),
        BeforeState: Audit.Before, AfterState: Audit.After, Metadata: Audit.Metadata);
}
