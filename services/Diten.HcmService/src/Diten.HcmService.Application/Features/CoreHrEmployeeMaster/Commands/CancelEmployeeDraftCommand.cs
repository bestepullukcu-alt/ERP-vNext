using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

/// <param name="AnyOwner">True at the address of the process owner, which asks for its own permission.</param>
public sealed record CancelEmployeeDraftCommand(
    Guid DraftSessionId,
    string? IfMatch,
    EmployeeDraftCancelRequest Request,
    bool AnyOwner) : IRequest<Response<EmployeeDraftCancelResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("LifecycleTransition", nameof(EmployeeDraftSession));

    public string CentralAuditEventName => HcmAuditEventNames.DraftCancelled;

    public Guid? CentralAuditEntityId(object? response) => DraftSessionId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => HcmAudit.Classify(response, exception);
}
