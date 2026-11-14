using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>suspendThirdPartyPartner</c> (pack §8.2) — Active → Suspended; the reason is required.</summary>
public sealed record SuspendThirdPartyPartnerCommand(Guid PartnerId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyPartnerDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.LifecycleTransition, ThirdPartyCentralAudit.Partner);
    public Guid? CentralAuditEntityId(object? response) => PartnerId;
}
