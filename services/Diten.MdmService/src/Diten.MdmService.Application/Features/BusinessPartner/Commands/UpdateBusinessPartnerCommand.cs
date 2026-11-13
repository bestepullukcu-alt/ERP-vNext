using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Commands;

// See CreateBusinessPartnerCommand for the two trails. The edit is conditional on Request.ExpectedVersion, is refused on
// an inactive partner (Q-6) and cannot change Code or Roles (C-5).
public sealed record UpdateBusinessPartnerCommand(
    Guid BusinessPartnerId, BusinessPartnerWriteRequest Request, string? Actor = null, string? CorrelationId = null)
    : IRequest<Response<NoContent>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => new(
        Category: AuditCategory.MasterData, Operation: AuditOperation.Update,
        EntityType: BusinessPartnerAudit.EntityType, SourceModule: BusinessPartnerAudit.SourceModule);
}
