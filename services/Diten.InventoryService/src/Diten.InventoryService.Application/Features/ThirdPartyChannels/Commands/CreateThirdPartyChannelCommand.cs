using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>createThirdPartyChannel</c> (pack §4.2, AC-4, AC-9) — a channel of a partner, without any secret; v1.0 creates API channels only.</summary>
public sealed record CreateThirdPartyChannelCommand(ThirdPartyChannelFormInput Form, string IdempotencyKey)
    : IRequest<Response<ThirdPartyChannelDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Create, ThirdPartyCentralAudit.Channel);
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ThirdPartyChannelDto>(response)?.ChannelId);
}
