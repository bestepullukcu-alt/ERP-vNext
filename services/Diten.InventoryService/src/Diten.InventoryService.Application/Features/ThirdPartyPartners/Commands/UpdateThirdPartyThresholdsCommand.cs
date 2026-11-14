using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Commands;

/// <summary>3PL-BUNDLE §4.1 <c>updateThirdPartyThresholds</c> (pack §4.1.1, M-2; AC-19) — the partner's delay thresholds, every member named.</summary>
public sealed record UpdateThirdPartyThresholdsCommand(Guid PartnerId, ThirdPartyThresholdsInput Thresholds, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ThirdPartyPartnerDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => ThirdPartyCentralAudit.For(ThirdPartyCentralAudit.Update, ThirdPartyCentralAudit.Partner);
    public Guid? CentralAuditEntityId(object? response) => PartnerId;
}
