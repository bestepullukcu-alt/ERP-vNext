using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Commands;

/// <summary>
/// MOD-0142-FU01 (r4, F-3@bdea9ecf): continue a half-way GRN from the record itself (no body; §8.2 step 2c).
/// §21: <c>Create</c> · <c>GoodsReceipt</c>, only when it ends <c>Posted</c> — a GRN's first successful record belongs to
/// whichever command finishes it; the actor is the user who retried.
/// </summary>
public sealed record RetryGrnPostingCommand(string GrnId) : IRequest<Response<GrnResponseDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => GrnCentralAudit.Of("Create");

    public Guid? CentralAuditEntityId(object? response) => (response as Response<GrnResponseDto>)?.Data?.Id;
}
