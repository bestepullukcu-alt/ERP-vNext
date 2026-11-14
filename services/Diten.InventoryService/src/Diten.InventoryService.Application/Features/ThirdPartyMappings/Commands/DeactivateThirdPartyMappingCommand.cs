using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>deactivateThirdPartyMapping</c> (pack §2.3 rule 6) — Active → Inactive; a mapping is never deleted.</summary>
public sealed record DeactivateThirdPartyMappingCommand(Guid MappingId, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyMappingDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.LifecycleTransition, ThirdPartyCentralAudit.Mapping);
    public Guid? CentralAuditEntityId(object? response) => MappingId;
}
