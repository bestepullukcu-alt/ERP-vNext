using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>updateThirdPartyMapping</c> — the partner value of an active mapping.</summary>
public sealed record UpdateThirdPartyMappingCommand(Guid MappingId, string? PartnerValue, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyMappingDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Update, ThirdPartyCentralAudit.Mapping);
    public Guid? CentralAuditEntityId(object? response) => MappingId;
}
