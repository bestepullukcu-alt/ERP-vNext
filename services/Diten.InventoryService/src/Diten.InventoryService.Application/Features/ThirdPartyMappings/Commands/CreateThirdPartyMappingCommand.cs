using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>createThirdPartyMapping</c> (pack §4.3, AC-11) — our value ⇄ the partner value for a product, a warehouse or a stock status.</summary>
public sealed record CreateThirdPartyMappingCommand(ThirdPartyMappingFormInput Form, string IdempotencyKey)
    : IRequest<Response<ThirdPartyMappingDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Create, ThirdPartyCentralAudit.Mapping);
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ThirdPartyMappingDto>(response)?.MappingId);
}
