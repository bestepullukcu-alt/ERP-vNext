using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>openThirdPartyChannel</c> (pack §8.2, M-16) — Closed → Open; the reason is required.</summary>
public sealed record OpenThirdPartyChannelCommand(Guid ChannelId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyChannelDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.LifecycleTransition, ThirdPartyCentralAudit.Channel);
    public Guid? CentralAuditEntityId(object? response) => ChannelId;
}
