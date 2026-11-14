using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>createThirdPartyPartner</c> (pack §4.1, AC-2, AC-3, AC-61) — link an MDM business partner and its external warehouses.</summary>
public sealed record CreateThirdPartyPartnerCommand(ThirdPartyPartnerFormInput Form, string IdempotencyKey)
    : IRequest<Response<ThirdPartyPartnerDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Create, ThirdPartyCentralAudit.Partner);
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ThirdPartyPartnerDto>(response)?.PartnerId);
}
