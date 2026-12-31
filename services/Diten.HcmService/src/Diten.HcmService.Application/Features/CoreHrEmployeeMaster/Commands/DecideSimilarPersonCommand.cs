using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

public sealed record DecideSimilarPersonCommand(
    Guid DraftSessionId,
    string? IfMatch,
    EmployeeDraftDecisionRequest Request,
    bool CanViewSensitive = false) : IRequest<Response<EmployeeDraftDecisionResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("Update", nameof(EmployeeDraftSession));

    public string CentralAuditEventName => HcmAuditEventNames.DraftSimilarPersonDecided;

    public Guid? CentralAuditEntityId(object? response) => DraftSessionId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => HcmAudit.Classify(response, exception);
}
