using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

public sealed record PatchEmployeeDraftCommand(
    Guid DraftSessionId,
    string? IfMatch,
    EmployeeDraftPatchRequest Request,
    bool CanViewSensitive = false) : IRequest<Response<EmployeeDraftResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("Update", nameof(EmployeeDraftSession));

    public string CentralAuditEventName => HcmAuditEventNames.DraftUpdated;

    public Guid? CentralAuditEntityId(object? response) => DraftSessionId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => HcmAudit.Classify(response, exception);
}
