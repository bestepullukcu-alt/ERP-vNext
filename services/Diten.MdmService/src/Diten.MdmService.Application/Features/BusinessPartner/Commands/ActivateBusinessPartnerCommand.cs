using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Commands;

// Inactive → Active, with a reason (10..500) and the version the decision was made on — the only write an inactive
// partner accepts (Q-6).
public sealed record ActivateBusinessPartnerCommand(
    Guid BusinessPartnerId, BusinessPartnerStatusChangeRequest Request, string? Actor = null, string? CorrelationId = null)
    : IRequest<Response<NoContent>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => new(
        Category: AuditCategory.MasterData, Operation: AuditOperation.Activate,
        EntityType: BusinessPartnerAudit.EntityType, SourceModule: BusinessPartnerAudit.SourceModule);
}
