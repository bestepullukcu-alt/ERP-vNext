using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

public sealed record CreateEmployeeDraftCommand(EmployeeDraftCreateRequest Request)
    : IRequest<Response<EmployeeDraftCreateResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("Create", nameof(EmployeeDraftSession));

    public string CentralAuditEventName => HcmAuditEventNames.DraftCreated;

    public Guid? CentralAuditEntityId(object? response) => (response as Response<EmployeeDraftCreateResponse>)?.Data?.DraftSessionId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception) => HcmAudit.Classify(response, exception);
}
