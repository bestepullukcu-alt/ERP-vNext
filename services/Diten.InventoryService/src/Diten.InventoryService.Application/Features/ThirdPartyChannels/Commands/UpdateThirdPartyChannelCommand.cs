using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>updateThirdPartyChannel</c> — name, warehouses and the secret-free API settings; the type and the inbound key id never change.</summary>
public sealed record UpdateThirdPartyChannelCommand(Guid ChannelId, ThirdPartyChannelFormInput Form, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyChannelDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Update, ThirdPartyCentralAudit.Channel);
    public Guid? CentralAuditEntityId(object? response) => ChannelId;
}
