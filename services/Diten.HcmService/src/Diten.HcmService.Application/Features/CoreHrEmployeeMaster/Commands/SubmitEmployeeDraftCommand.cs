using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

public sealed record SubmitEmployeeDraftCommand(
    Guid DraftSessionId,
    string? IfMatch,
    DraftSubmitRequest Request) : IRequest<Response<DraftSubmitResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("LifecycleTransition", nameof(EmployeeDraftSession));

    public string CentralAuditEventName => HcmAuditEventNames.DraftSubmissionRequested;

    public Guid? CentralAuditEntityId(object? response) => DraftSessionId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => HcmAudit.Classify(response, exception);
}
