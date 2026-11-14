using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>updateThirdPartyPartner</c> — the warehouses, the responsible user and the contract note (the whole form).</summary>
public sealed record UpdateThirdPartyPartnerCommand(Guid PartnerId, ThirdPartyPartnerFormInput Form, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyPartnerDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Update, ThirdPartyCentralAudit.Partner);
    public Guid? CentralAuditEntityId(object? response) => PartnerId;
}
