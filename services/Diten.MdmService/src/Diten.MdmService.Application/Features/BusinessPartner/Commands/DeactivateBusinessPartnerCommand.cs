using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Commands;

// Active → Inactive, with a reason (10..500) and the version the decision was made on. An inactive partner is read-only;
// consumers stop offering it for new links and keep the links they have (§8.2).
public sealed record DeactivateBusinessPartnerCommand(
    Guid BusinessPartnerId, BusinessPartnerStatusChangeRequest Request, string? Actor = null, string? CorrelationId = null)
    : IRequest<Response<NoContent>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => new(
        Category: AuditCategory.MasterData, Operation: AuditOperation.Deactivate,
        EntityType: BusinessPartnerAudit.EntityType, SourceModule: BusinessPartnerAudit.SourceModule);
}
