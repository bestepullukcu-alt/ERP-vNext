using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>activateThirdPartyPartner</c> (pack §8.2) — Suspended → Active; the reason is required.</summary>
public sealed record ActivateThirdPartyPartnerCommand(Guid PartnerId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyPartnerDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.LifecycleTransition, ThirdPartyCentralAudit.Partner);
    public Guid? CentralAuditEntityId(object? response) => PartnerId;
}
